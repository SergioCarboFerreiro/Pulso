using System.Net;
using System.Net.Security;
using System.Net.Sockets;
using System.Security.Authentication;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Pulso.Sdk;
using Xunit;

namespace Pulso.Tests;

public class ServerTests
{
    private static PulsoDeck Layout(string id = "private-action") =>
        new(new PulsoPage("Test", new PulsoButton(id, "Activar", "play", PulsoColor.Lime)));

    [Fact]
    public async Task RequiresLocalBindingAndApproval()
    {
        await using var server = new PulsoServer(Layout());
        Assert.Throws<ArgumentException>(() => server.Start(IPAddress.Any, 0));
        Assert.Throws<InvalidOperationException>(() => server.OpenPairing());
        var endpoint = server.Start(IPAddress.Loopback, 0);
        await using var client = await Phone.Connect(endpoint);
        Assert.Equal("denied", Kind(await client.Begin()));
        Assert.False(server.IsPaired);
        Assert.False(server.IsConnected);
    }

    [Fact]
    public async Task RejectsDeclinedRequest()
    {
        await using var server = new PulsoServer(Layout());
        var ep = server.Start(IPAddress.Loopback, 0);
        server.ConfirmPairingAsync = (_, _) => Task.FromResult(false);
        server.OpenPairing();
        await using var phone = await Phone.Connect(ep);
        Assert.Equal("compare", Kind(await phone.Begin()));
        Assert.Equal("denied", Kind(await phone.Receive()));
        Assert.False(server.IsPaired);
    }

    [Fact]
    public async Task CancellingPairingDoesNotGrantAccess()
    {
        await using var server = new PulsoServer(Layout());
        var ep = server.Start(IPAddress.Loopback, 0);
        server.ConfirmPairingAsync = async (_, cancel) => { await Task.Delay(-1, cancel); return true; };
        server.OpenPairing();
        await using var phone = await Phone.Connect(ep);
        Assert.Equal("compare", Kind(await phone.Begin()));
        server.ClosePairing();
        Assert.Equal("denied", Kind(await phone.Receive()));
        Assert.False(server.IsPaired);
    }

    [Fact]
    public async Task MatchesAndroidProtocolAndIgnoresStaleTaps()
    {
        await using var server = new PulsoServer(Layout());
        await using var phone = await Phone.Connect(server.Start(IPAddress.Loopback, 0));
        var events = new List<string>();
        server.ButtonPressed += press => { events.Add(press.Id); server.UpdateDeck(Layout("changed")); };
        var first = await phone.Pair(server);
        Assert.DoesNotContain("private-action", first.ToString());
        var tiles = first.GetProperty("pages")[0].GetProperty("tiles");
        Assert.Equal(12, tiles.GetArrayLength());
        Assert.False(tiles[0].GetProperty("empty").GetBoolean());
        Assert.True(tiles[11].GetProperty("empty").GetBoolean());
        var old = Version(first);
        Assert.Equal("ok", Kind(await phone.Tap(old, 11)));
        Assert.Equal("ok", Kind(await phone.Tap(old, -1)));
        Assert.Empty(events);
        var next = await phone.Tap(old, 0);
        Assert.Equal("deck", Kind(next));
        Assert.NotEqual(old, Version(next));
        Assert.Equal(new[] { "private-action" }, events);
        Assert.Equal(Version(next), Version(await phone.Tap(old, 0)));
        Assert.Single(events);
        server.UpdateDeck(Layout("another"));
        var result = await phone.Send(new { type = "ping", version = Version(next) });
        Assert.Equal("deck", Kind(result));
        Assert.NotEqual(Version(next), Version(result));
    }

    [Fact]
    public async Task ReconnectsWithRestoredIdentityAndRevokesClient()
    {
        var password = Convert.ToHexString(RandomNumberGenerator.GetBytes(24));
        string state, token, thumbprint;
        await using (var original = new PulsoServer(Layout()))
        {
            await using var phone = await Phone.Connect(original.Start(IPAddress.Loopback, 0));
            await phone.Pair(original);
            token = phone.Token!;
            thumbprint = phone.Thumbprint;
            state = original.ExportState(password);
            Assert.DoesNotContain(token, state);
        }
        await using var restored = PulsoServer.Restore(Layout(), state, password);
        Assert.True(restored.IsPaired);
        var ep = restored.Start(IPAddress.Loopback, 0);
        await using (var other = await Phone.Connect(ep))
            Assert.Equal("denied", Kind(await other.Send(new { type = "login", token = "wrong" })));
        await using var known = await Phone.Connect(ep);
        Assert.Equal(thumbprint, known.Thumbprint);
        Assert.Equal("deck", Kind(await known.Send(new { type = "login", token })));
        Assert.True(restored.IsConnected);
        restored.ForgetDevice();
        Assert.False(restored.IsConnected);
        Assert.False(restored.IsPaired);
        await using var forgotten = await Phone.Connect(ep);
        Assert.Equal("denied", Kind(await forgotten.Send(new { type = "login", token })));
    }

    [Fact]
    public async Task HandlerErrorsStayLocal()
    {
        await using var server = new PulsoServer(Layout());
        Exception? error = null;
        server.Error += ex => error = ex;
        server.ButtonPressed += _ => throw new InvalidOperationException("private message");
        await using var phone = await Phone.Connect(server.Start(IPAddress.Loopback, 0));
        var deck = await phone.Pair(server);
        var result = await phone.Tap(Version(deck), 0);
        Assert.Equal("error", Kind(result));
        Assert.DoesNotContain("private message", result.ToString());
        Assert.Equal("private message", error?.Message);
        Assert.Equal("ok", Kind(await phone.Send(new { type = "ping", version = Version(deck) })));
    }

    private static string Kind(JsonElement e) => e.GetProperty("type").GetString()!;
    private static string Version(JsonElement e) => e.GetProperty("version").GetString()!;

    // Test peer, limited to a freshly created loopback server. Mirrors the Android v1 flow.
    private sealed class Phone(TcpClient tcp, SslStream tls) : IAsyncDisposable
    {
        private readonly StreamReader _reader = new(tls, Encoding.UTF8, leaveOpen: true);
        private readonly byte[] _nonce = RandomNumberGenerator.GetBytes(32);
        internal string? Token { get; private set; }
        internal string Thumbprint => Convert.ToHexString(SHA256.HashData(tls.RemoteCertificate!.GetRawCertData()));
        internal static async Task<Phone> Connect(IPEndPoint ep)
        {
            Assert.True(IPAddress.IsLoopback(ep.Address));
            var client = new TcpClient();
            await client.ConnectAsync(ep);
            var ssl = new SslStream(client.GetStream(), false, (_, cert, _, errors) =>
                cert?.Subject == "CN=Pulso" && errors == SslPolicyErrors.RemoteCertificateChainErrors);
            await ssl.AuthenticateAsClientAsync(new SslClientAuthenticationOptions
            {
                TargetHost = "Pulso", EnabledSslProtocols = SslProtocols.Tls12
            }).WaitAsync(TimeSpan.FromSeconds(6));
            return new(client, ssl);
        }

        internal Task<JsonElement> Begin() => Send(new { type = "pair", name = "Test", nonce = _nonce });
        internal Task<JsonElement> Tap(string version, int index) => Send(new { type = "tap", version, index, page = 0 });

        internal async Task<JsonElement> Pair(PulsoServer server)
        {
            var hash = SHA256.HashData(tls.RemoteCertificate!.GetRawCertData().Concat(_nonce).ToArray());
            server.ConfirmPairingAsync = (request, _) =>
                Task.FromResult(request.Code == Convert.ToHexString(hash, 0, 4));
            server.OpenPairing();
            Assert.Equal("compare", Kind(await Begin()));
            var approved = await Receive();
            Assert.Equal("approved", Kind(approved));
            Token = approved.GetProperty("token").GetString();
            var view = await Send(new { type = "saved" });
            Assert.Equal("deck", Kind(view));
            return view;
        }

        internal async Task<JsonElement> Send(object message)
        {
            await tls.WriteAsync(Encoding.UTF8.GetBytes(JsonSerializer.Serialize(message) + "\n"));
            return await Receive();
        }

        internal async Task<JsonElement> Receive() =>
            JsonSerializer.Deserialize<JsonElement>((await _reader.ReadLineAsync().WaitAsync(TimeSpan.FromSeconds(6)))!);

        public async ValueTask DisposeAsync()
        {
            _reader.Dispose();
            await tls.DisposeAsync();
            tcp.Dispose();
        }
    }
}
