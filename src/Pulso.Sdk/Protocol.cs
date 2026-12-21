using System.Net.Security;
using System.Text.Json;

namespace Pulso.Sdk;

internal sealed class Snapshot
{
    internal PulsoDeck Deck { get; }
    internal string Version { get; } = Guid.NewGuid().ToString("N");
    internal byte[] Packet { get; }

    internal Snapshot(PulsoDeck deck, string name)
    {
        ArgumentNullException.ThrowIfNull(deck);
        Deck = deck;
        // Never serialize the public button object over the network. The ID belongs to the host.
        Packet = Wire.Encode(new
        {
            type = "deck", version = Version, pc = name,
            pages = deck.Pages.Select(page => new
            {
                name = page.Name,
                tiles = page.Buttons.Select(b => new
                {
                    label = b?.Label ?? "", icon = b?.Icon ?? "plus", color = (int)(b?.Color ?? PulsoColor.Silver),
                    empty = b is null, repeat = b?.Repeat ?? false
                })
            })
        });
        if (Packet.Length > 98304) throw new ArgumentException("Layout is too large for the Android client.", nameof(deck));
    }
}

// Bounded UTF-8 lines. Preserve extra bytes if TCP coalesces several requests.
internal sealed class Wire(SslStream stream, CancellationToken lifetime)
{
    internal static readonly byte[] Ok = Encode(new { type = "ok" });
    internal static readonly byte[] Denied = Encode(new { type = "denied" });
    internal static readonly byte[] Compare = Encode(new { type = "compare" });
    internal static readonly byte[] Failed = Encode(new { type = "error", message = "La acción no se pudo completar." });
    private readonly byte[] _buffer = new byte[1024];
    private int _count;

    internal static byte[] Encode<T>(T value)
    {
        var bytes = JsonSerializer.SerializeToUtf8Bytes(value);
        Array.Resize(ref bytes, bytes.Length + 1);
        bytes[^1] = (byte)'\n';
        return bytes;
    }

    internal async Task SendAsync(byte[] message)
    {
        using var cts = CancellationTokenSource.CreateLinkedTokenSource(lifetime);
        cts.CancelAfter(TimeSpan.FromSeconds(5));
        await stream.WriteAsync(message, cts.Token).ConfigureAwait(false);
    }

    internal async Task<JsonElement> ReadAsync()
    {
        using var cts = CancellationTokenSource.CreateLinkedTokenSource(lifetime);
        cts.CancelAfter(TimeSpan.FromSeconds(10));
        while (true)
        {
            var end = Array.IndexOf(_buffer, (byte)'\n', 0, _count);
            if (end >= 0)
            {
                var packet = JsonSerializer.Deserialize<JsonElement>(_buffer.AsSpan(0, end));
                _count -= end + 1;
                Buffer.BlockCopy(_buffer, end + 1, _buffer, 0, _count);
                if (packet.ValueKind != JsonValueKind.Object) throw new InvalidDataException();
                return packet;
            }
            if (_count == _buffer.Length) throw new InvalidDataException("Packet too large.");
            var n = await stream.ReadAsync(_buffer.AsMemory(_count), cts.Token).ConfigureAwait(false);
            if (n == 0) throw new EndOfStreamException();
            _count += n;
        }
    }

    internal static string Field(JsonElement packet, string key) =>
        packet.TryGetProperty(key, out var value) && value.ValueKind == JsonValueKind.String
            ? value.GetString()! : throw new InvalidDataException("Missing string field.");

    internal static int Number(JsonElement packet, string key) =>
        packet.TryGetProperty(key, out var value) && value.ValueKind == JsonValueKind.Number &&
        value.TryGetInt32(out int number) ? number : throw new InvalidDataException("Missing integer field.");
}
