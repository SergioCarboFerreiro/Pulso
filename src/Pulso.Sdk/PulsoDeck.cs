using System.Text.Json;
using System.Text.Json.Serialization;

namespace Pulso.Sdk;

/// <summary>Palette used by the Pulso v1 client.</summary>
public enum PulsoColor
{
    /// <summary>Lime green.</summary>
    Lime,
    /// <summary>Sky blue.</summary>
    Blue,
    /// <summary>Amber.</summary>
    Amber,
    /// <summary>Coral red.</summary>
    Coral,
    /// <summary>Violet.</summary>
    Violet,
    /// <summary>Turquoise.</summary>
    Teal,
    /// <summary>Pink.</summary>
    Pink,
    /// <summary>Silver.</summary>
    Silver
}

/// <summary>A declarative button. The ID is local to the host and never sent to the phone.</summary>
public sealed record PulsoButton
{
    /// <summary>A stable ID chosen by the integrating application.</summary>
    public string Id { get; }
    /// <summary>Short caption on the button.</summary>
    public string Label { get; }
    /// <summary>An identifier in <see cref="PulsoIcons.All"/>.</summary>
    public string Icon { get; }
    /// <summary>Button tint.</summary>
    public PulsoColor Color { get; }
    /// <summary>Request repeated taps when the user holds the button.</summary>
    public bool Repeat { get; }

    /// <summary>Creates a button with no executable command attached.</summary>
    public PulsoButton(string id, string label, string icon = "circle-dot",
        PulsoColor color = PulsoColor.Lime, bool repeat = false)
    {
        Id = TextRules.Require(id, 64, nameof(id));
        Label = TextRules.Require(label, 24, nameof(label));
        if (!PulsoIcons.Valid.Contains(icon))
            throw new ArgumentException("Unknown icon. See PulsoIcons.All.", nameof(icon));
        if (!Enum.IsDefined(color)) throw new ArgumentOutOfRangeException(nameof(color));
        Icon = icon;
        Color = color;
        Repeat = repeat;
    }
}

/// <summary>One fixed grid of twelve slots. An empty slot is represented by null.</summary>
public sealed class PulsoPage
{
    /// <summary>Number of slots per page.</summary>
    public const int Capacity = 12;
    /// <summary>Visible tab title.</summary>
    public string Name { get; }
    /// <summary>Slots in reading order, padded with nulls.</summary>
    public IReadOnlyList<PulsoButton?> Buttons { get; }

    /// <summary>Creates a page, keeping the supplied slot positions.</summary>
    public PulsoPage(string name, params PulsoButton?[] buttons)
    {
        ArgumentNullException.ThrowIfNull(buttons);
        Name = TextRules.Require(name, 20, nameof(name));
        if (buttons.Length > Capacity)
            throw new ArgumentOutOfRangeException(nameof(buttons), "A page holds up to twelve buttons.");
        var copy = new PulsoButton?[Capacity];
        buttons.CopyTo(copy, 0);
        Buttons = Array.AsReadOnly(copy);
    }
}

/// <summary>A validated local action. Both indices are zero-based.</summary>
/// <param name="Page">Page index.</param>
/// <param name="Index">Position on the page.</param>
/// <param name="Button">The button defined by the host, never by the client.</param>
public sealed record PulsoPress(int Page, int Index, PulsoButton Button)
{
    /// <summary>The action ID registered by the host.</summary>
    public string Id => Button.Id;
}

/// <summary>An immutable, portable layout. It contains no host credentials or callbacks.</summary>
public sealed class PulsoDeck
{
    /// <summary>Maximum number of pages in Pulso v1.</summary>
    public const int MaxPages = 12;
    /// <summary>Ordered pages of this layout.</summary>
    public IReadOnlyList<PulsoPage> Pages { get; }

    /// <summary>Creates a layout with between one and twelve pages.</summary>
    public PulsoDeck(params PulsoPage[] pages)
    {
        ArgumentNullException.ThrowIfNull(pages);
        if (pages.Length is < 1 or > MaxPages || pages.Any(p => p is null))
            throw new ArgumentException("Supply between one and twelve pages.", nameof(pages));
        Pages = Array.AsReadOnly((PulsoPage[])pages.Clone());
    }

    /// <summary>Maps a touch to an action. Invalid or empty slots return null.</summary>
    public PulsoPress? Resolve(int page, int index)
    {
        if ((uint)page >= Pages.Count || (uint)index >= PulsoPage.Capacity) return null;
        return Pages[page].Buttons[index] is { } button ? new(page, index, button) : null;
    }

    private sealed record PageData(string Name, PulsoButton?[] Buttons);
    private sealed record LayoutData(int Format, PageData[] Pages);
    private static readonly JsonSerializerOptions Json = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow,
        Converters = { new JsonStringEnumConverter<PulsoColor>(allowIntegerValues: false) },
        WriteIndented = true,
        MaxDepth = 10
    };

    /// <summary>Exports a portable layout with action IDs, independent of the wire format.</summary>
    public string ToJson() => JsonSerializer.Serialize(
        new LayoutData(1, Pages.Select(p => new PageData(p.Name, p.Buttons.ToArray())).ToArray()), Json);

    /// <summary>Parses and validates a layout produced by <see cref="ToJson"/>.</summary>
    public static PulsoDeck FromJson(string json)
    {
        ArgumentNullException.ThrowIfNull(json);
        if (json.Length > 256 * 1024) throw new JsonException("Layout exceeds the size limit.");
        var model = JsonSerializer.Deserialize<LayoutData>(json, Json);
        if (model is not { Format: 1, Pages: not null } || model.Pages.Any(p => p?.Buttons is null))
            throw new JsonException("Expected a Pulso layout in format 1.");
        return new PulsoDeck(model.Pages.Select(p => new PulsoPage(p.Name, p.Buttons)).ToArray());
    }
}

internal static class TextRules
{
    internal static string Require(string value, int limit, string parameter)
    {
        if (string.IsNullOrWhiteSpace(value) || value.Length > limit || value.Any(char.IsControl))
            throw new ArgumentException($"Expected 1 to {limit} characters without control codes.", parameter);
        return value;
    }
}
