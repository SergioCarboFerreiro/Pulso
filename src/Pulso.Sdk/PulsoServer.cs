using System.Net;
using System.Net.NetworkInformation;
using System.Net.Security;
using System.Net.Sockets;
using System.Security.Authentication;
using System.Security.Cryptography;
using System.Text.Json;

namespace Pulso.Sdk;

/// <summary>A request for local approval. Check Code against the client's display before accepting.</summary>
/// <param name="Device">Untrusted display name supplied by the device.</param>
/// <param name="Code">Eight uppercase hexadecimal characters.</param>
public sealed record PulsoPairing(string Device, string Code);

/// <summary>Single-device TLS host compatible with the Pulso v1 Android client.</summary>
public sealed class PulsoServer : IAsyncDisposable
{
    /// <summary>The port used by the Android client.</summary>
    public const int DefaultPort = 42573;

    private readonly object _gate = new();
    private readonly HostIdentity _identity;
    private readonly string _name;
    private readonly CancellationTokenSource _stop = new();
    private readonly List<Task> _sessions = [];
    private Snapshot _current;
    private TcpListener? _listener;
    private TcpClient? _active;
    private Task? _acceptLoop;
    private Task? _shutdown;
    private DateTimeOffset _deadline;
    private CancellationTokenSource? _pending;

    /// <summary>Creates a host with a fresh identity. Call Start to listen.</summary>
    public PulsoServer(PulsoDeck deck, string name = "Pulso")
    {
        _name = TextRules.Require(name, 40, nameof(name));
        _current = new Snapshot(deck, _name);
        _identity = HostIdentity.Create();
    }

    private PulsoServer(PulsoDeck deck, string name, string state, string password)
    {
        _name = TextRules.Require(name, 40, nameof(name));
        _current = new Snapshot(deck, _name);
        _identity = HostIdentity.Restore(state, password);
    }

    /// <summary>Restores a saved local identity. Never load a third party's state.</summary>
    public static PulsoServer Restore(PulsoDeck deck, string state, string password, string name = "Pulso") =>
        new(deck, name, state, password);

    /// <summary>
    /// Exports the password-protected private certificate and optional token digest.
    /// Keep the entire state private and store it separately from the password.
    /// </summary>
    public string ExportState(string password)
    {
        lock (_gate)
        {
            ObjectDisposedException.ThrowIf(_shutdown is not null, this);
            return _identity.Export(password);
        }
    }

    /// <summary>Whether a client is trusted, including while it is offline.</summary>
    public bool IsPaired { get { lock (_gate) return _identity.Digest is not null; } }

    /// <summary>Whether the trusted client currently has a live session.</summary>
    public bool IsConnected { get { lock (_gate) return _active is not null; } }

    /// <summary>
    /// Required for pairing. Return true only after a local user compares both displays.
    /// The callback has up to 75 seconds and should honor cancellation.
    /// </summary>
    public Func<PulsoPairing, CancellationToken, Task<bool>>? ConfirmPairingAsync { get; set; }

    /// <summary>Called serially on a worker thread. Dispatch UI changes to your UI thread.</summary>
    public event Action<PulsoPress>? ButtonPressed;

    /// <summary>Raised after successful pairing. Export the state here to remember the client.</summary>
    public event Action? Paired;

    /// <summary>Reports local handler errors. Exception text is not sent to the client.</summary>
    public event Action<Exception>? Error;

    /// <summary>Lists IPv4 addresses of active private networks. Loopback can be selected explicitly.</summary>
    public static IReadOnlyList<IPAddress> LocalAddresses() =>
        Networks().Select(n => n.Address).Distinct().ToArray();

    private static IEnumerable<UnicastIPAddressInformation> Networks()
    {
        foreach (var adapter in NetworkInterface.GetAllNetworkInterfaces())
        {
            if (adapter.OperationalStatus != OperationalStatus.Up) continue;
            foreach (var entry in adapter.GetIPProperties().UnicastAddresses)
            {
                if (entry.Address.AddressFamily != AddressFamily.InterNetwork || entry.PrefixLength < 1)
                    continue;
                var b = entry.Address.GetAddressBytes();
                if (b[0] == 10 || b[0] == 192 && b[1] == 168 || b[0] == 172 && b[1] is >= 16 and <= 31)
                    yield return entry;
            }
        }
    }

    /// <summary>
    /// Listen on one assigned private IPv4 address or 127.0.0.1. Only same-subnet peers are admitted.
    /// Use port zero for a temporary test port. Each server can start once.
    /// </summary>
    public IPEndPoint Start(IPAddress address, int port = DefaultPort)
    {
        ArgumentNullException.ThrowIfNull(address);
        int prefix = address.Equals(IPAddress.Loopback) ? 8 :
            Networks().FirstOrDefault(n => n.Address.Equals(address))?.PrefixLength
            ?? throw new ArgumentException("Choose a local private IPv4 address or loopback.", nameof(address));
        var bytes = address.GetAddressBytes();
        for (int bit = prefix; bit < 32; bit++) bytes[bit / 8] &= (byte)~(128 >> (bit % 8));
        var network = new System.Net.IPNetwork(new IPAddress(bytes), prefix);
        lock (_gate)
        {
            ObjectDisposedException.ThrowIf(_shutdown is not null, this);
            if (_listener is not null) throw new InvalidOperationException("The server has already started.");
            var listener = new TcpListener(address, port);
            try { listener.Start(6); }
            catch { listener.Stop(); throw; }
            _listener = listener;
            _acceptLoop = Task.Run(() => ServeAsync(listener, network, _stop.Token));
            return (IPEndPoint)listener.LocalEndpoint;
        }
    }

    /// <summary>Enable local confirmation of a new device for three minutes by default.</summary>
    public void OpenPairing(TimeSpan? duration = null)
    {
        var window = duration ?? TimeSpan.FromMinutes(3);
        if (window <= TimeSpan.Zero || window > TimeSpan.FromMinutes(10))
            throw new ArgumentOutOfRangeException(nameof(duration));
        lock (_gate)
        {
            ObjectDisposedException.ThrowIf(_shutdown is not null, this);
            if (_identity.Digest is not null) throw new InvalidOperationException("Forget the paired device first.");
            if (ConfirmPairingAsync is null) throw new InvalidOperationException("Set ConfirmPairingAsync first.");
            _deadline = DateTimeOffset.UtcNow + window;
        }
    }

    /// <summary>Disable pairing and reject any pending confirmation.</summary>
    public void ClosePairing()
    {
        lock (_gate) CancelPending();
    }

    private void CancelPending()
    {
        _deadline = default;
        if (_pending is not null) _ = _pending.CancelAsync();
    }

    /// <summary>Revoke the current device. Delete or replace any saved copy of the old state.</summary>
    public void ForgetDevice()
    {
        lock (_gate)
        {
            CancelPending();
            _identity.Digest = null;
            _active?.Dispose();
            _active = null;
        }
    }

    /// <summary>Atomically replaces the layout. The next ping or tap refreshes the client.</summary>
    public void UpdateDeck(PulsoDeck deck)
    {
        var next = new Snapshot(deck, _name);
        lock (_gate)
        {
            ObjectDisposedException.ThrowIf(_shutdown is not null, this);
            _current = next;
        }
    }

    private async Task ServeAsync(TcpListener listener, System.Net.IPNetwork network, CancellationToken cancel)
    {
        try
        {
            while (!cancel.IsCancellationRequested)
            {
                var client = await listener.AcceptTcpClientAsync(cancel).ConfigureAwait(false);
                _sessions.RemoveAll(t => t.IsCompleted);
                if (_sessions.Count >= 6 || client.Client.RemoteEndPoint is not IPEndPoint peer ||
                    !network.Contains(peer.Address))
                {
                    client.Dispose();
                    continue;
                }
                _sessions.Add(Task.Run(() => SessionAsync(client, cancel)));
            }
        }
        catch (Exception ex) when (cancel.IsCancellationRequested &&
            ex is OperationCanceledException or SocketException or ObjectDisposedException) { }
        catch (Exception ex) { Report(ex); }
    }

    private void Report(Exception ex)
    {
        try { Error?.Invoke(ex); }
        catch (Exception handlerError) { System.Diagnostics.Debug.WriteLine(handlerError); }
    }

    private async Task<bool> PairAsync(Wire wire, JsonElement hello, CancellationToken cancel)
    {
        var nonce = Convert.FromBase64String(Wire.Field(hello, "nonce"));
        if (nonce.Length != 32) return false;
        var name = new string(Wire.Field(hello, "name").Where(c => !char.IsControl(c) &&
            char.GetUnicodeCategory(c) != System.Globalization.UnicodeCategory.Format).Take(36).ToArray()).Trim();
        var digest = SHA256.HashData(_identity.Certificate.RawData.Concat(nonce).ToArray());
        var request = new PulsoPairing(name.Length > 0 ? name : "Android", Convert.ToHexString(digest, 0, 4));
        using var approval = CancellationTokenSource.CreateLinkedTokenSource(cancel);
        var confirm = ConfirmPairingAsync;
        lock (_gate)
        {
            var left = _deadline - DateTimeOffset.UtcNow;
            if (confirm is null || left <= TimeSpan.Zero || _pending is not null || _identity.Digest is not null)
                return false;
            _pending = approval;
            approval.CancelAfter(left < TimeSpan.FromSeconds(75) ? left : TimeSpan.FromSeconds(75));
        }
        try
        {
            await wire.SendAsync(Wire.Compare).ConfigureAwait(false);
            try
            {
                var approved = Task.Run(() => confirm(request, approval.Token), approval.Token);
                if (!await approved.WaitAsync(approval.Token).ConfigureAwait(false)) return false;
            }
            catch (OperationCanceledException) { return false; }
            catch (Exception ex) { Report(ex); return false; }

            var token = Convert.ToBase64String(RandomNumberGenerator.GetBytes(32));
            await wire.SendAsync(Wire.Encode(new { type = "approved", token })).ConfigureAwait(false);
            if (Wire.Field(await wire.ReadAsync().ConfigureAwait(false), "type") != "saved") return false;
            lock (_gate)
            {
                if (approval.IsCancellationRequested || DateTimeOffset.UtcNow >= _deadline) return false;
                _identity.Digest = HostIdentity.TokenHash(token);
                _deadline = default;
            }
            try { Paired?.Invoke(); } catch (Exception ex) { Report(ex); }
            return true;
        }
        finally
        {
            lock (_gate) _pending = null;
        }
    }

    private async Task SessionAsync(TcpClient client, CancellationToken cancel)
    {
        using var registration = cancel.Register(client.Dispose);
        try
        {
            client.NoDelay = true;
            using var stream = new SslStream(client.GetStream(), false);
            using (var handshake = CancellationTokenSource.CreateLinkedTokenSource(cancel))
            {
                handshake.CancelAfter(TimeSpan.FromSeconds(8));
                await stream.AuthenticateAsServerAsync(new SslServerAuthenticationOptions
                {
                    ServerCertificate = _identity.Certificate,
                    EnabledSslProtocols = SslProtocols.Tls12 | SslProtocols.Tls13
                }, handshake.Token).ConfigureAwait(false);
            }

            var wire = new Wire(stream, cancel);
            var first = await wire.ReadAsync().ConfigureAwait(false);
            var kind = Wire.Field(first, "type");
            bool accepted = kind == "pair" && await PairAsync(wire, first, cancel).ConfigureAwait(false);
            Snapshot view;
            lock (_gate)
            {
                if (kind == "login") accepted = _identity.Verify(Wire.Field(first, "token"));
                if (_identity.Digest is null || cancel.IsCancellationRequested) accepted = false;
                if (accepted)
                {
                    _active?.Dispose();
                    _active = client;
                }
                view = _current;
            }
            if (!accepted)
            {
                await wire.SendAsync(Wire.Denied).ConfigureAwait(false);
                return;
            }

            await wire.SendAsync(view.Packet).ConfigureAwait(false);
            long? lastTick = null;
            while (!cancel.IsCancellationRequested)
            {
                var request = await wire.ReadAsync().ConfigureAwait(false);
                var type = Wire.Field(request, "type");
                if (type is not ("ping" or "tap")) return;
                var version = Wire.Field(request, "version");
                PulsoPress? press = null;
                lock (_gate)
                {
                    if (_active != client || cancel.IsCancellationRequested) return;
                    view = _current;
                    if (type == "tap" && version == view.Version)
                        press = view.Deck.Resolve(Wire.Number(request, "page"), Wire.Number(request, "index"));
                }

                var reply = Wire.Ok;
                if (press is not null && (lastTick is null || Environment.TickCount64 - lastTick >= 60))
                {
                    lastTick = Environment.TickCount64;
                    try { ButtonPressed?.Invoke(press); }
                    catch (Exception ex) { Report(ex); reply = Wire.Failed; }
                }

                // A callback may change the layout while handling the press.
                lock (_gate)
                {
                    if (_active != client) return;
                    if (reply == Wire.Ok && version != _current.Version) reply = _current.Packet;
                }
                await wire.SendAsync(reply).ConfigureAwait(false);
            }
        }
        catch (Exception ex) when (ex is IOException or InvalidDataException or SocketException or
            OperationCanceledException or AuthenticationException or ObjectDisposedException or
            JsonException or FormatException) { /* A closed or malformed client affects only its own session. */ }
        catch (Exception ex) { Report(ex); }
        finally
        {
            client.Dispose();
            lock (_gate) if (_active == client) _active = null;
        }
    }

    /// <summary>Stops accepting clients, disconnects the active device and releases TLS resources.</summary>
    public ValueTask DisposeAsync()
    {
        lock (_gate)
        {
            _shutdown ??= Task.Run(ShutdownAsync);
            return new ValueTask(_shutdown);
        }
    }

    private async Task ShutdownAsync()
    {
        await _stop.CancelAsync().ConfigureAwait(false);
        _listener?.Stop();
        if (_acceptLoop is not null) await _acceptLoop.ConfigureAwait(false);
        await Task.WhenAll(_sessions).ConfigureAwait(false);
        _identity.Dispose();
        _stop.Dispose();
    }
}
