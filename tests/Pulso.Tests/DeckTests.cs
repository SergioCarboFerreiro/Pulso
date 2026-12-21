using Pulso.Sdk;
using Xunit;

namespace Pulso.Tests;

public class DeckTests
{
    [Fact]
    public void PreservesSlotsAndCopiesInputs()
    {
        PulsoButton?[] buttons = [null, new("next", "Siguiente", "skip-forward")];
        PulsoPage[] pages = [new("Inicio", buttons)];
        var deck = new PulsoDeck(pages);
        buttons[1] = null;
        pages[0] = new("Cambio");
        Assert.Equal("Inicio", deck.Pages[0].Name);
        Assert.Equal(12, deck.Pages[0].Buttons.Count);
        Assert.Null(deck.Resolve(0, 0));
        Assert.Equal("next", deck.Resolve(0, 1)?.Id);
        Assert.Null(deck.Resolve(0, 11));
        Assert.Null(deck.Resolve(-1, 0));
        Assert.Null(deck.Resolve(0, -1));
        Assert.Null(deck.Resolve(0, 12));
        Assert.Null(deck.Resolve(1, 1));
    }

    [Fact]
    public void ValidatesClientLimits()
    {
        Assert.Throws<ArgumentException>(() => new PulsoDeck());
        Assert.Throws<ArgumentException>(() => new PulsoDeck(Enumerable.Repeat(new PulsoPage("A"), 13).ToArray()));
        Assert.Throws<ArgumentOutOfRangeException>(() => new PulsoPage("A", new PulsoButton?[13]));
        Assert.Throws<ArgumentException>(() => new PulsoButton("", "Hey"));
        Assert.Throws<ArgumentException>(() => new PulsoButton("id", new string('a', 25)));
        Assert.Throws<ArgumentException>(() => new PulsoButton("id", "Hey", "../outside"));
        Assert.Throws<ArgumentOutOfRangeException>(() => new PulsoButton("id", "Hey", color: (PulsoColor)8));
        Assert.Equal(182, PulsoIcons.All.Distinct().Count());
    }

    [Fact]
    public void LayoutRoundTrip()
    {
        var deck = new PulsoDeck(new PulsoPage("Edición", null,
            new PulsoButton("repeat", "Repetir", "repeat", PulsoColor.Teal, true)));
        string json = deck.ToJson();
        var copy = PulsoDeck.FromJson(json);
        Assert.Equal(json, copy.ToJson());
        Assert.Equal(deck.Resolve(0, 1), copy.Resolve(0, 1));
        Assert.Throws<System.Text.Json.JsonException>(() => PulsoDeck.FromJson("""{"format":9,"pages":[]}"""));
        Assert.Throws<System.Text.Json.JsonException>(() => PulsoDeck.FromJson(
            json.Replace("\"id\":", "\"unexpected\": 1, \"id\":")));
    }
}
