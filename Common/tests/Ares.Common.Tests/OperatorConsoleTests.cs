using Ares.Common.Terminal;

namespace Ares.Common.Tests;

/// <summary>How the operator console completes words that have descriptions.</summary>
public sealed class OperatorConsoleTests
{
    private const string Idle = "LIVE | help";

    [Fact]
    public void Cycling_shows_each_described_completion_and_editing_clears_it()
    {
        using TestConsole console = new();
        Type(console, "grant DA_");

        Key(console, ConsoleKey.Tab);
        Assert.Contains("> grant DA_OI_\e[0m", console.Render(120, 24), StringComparison.Ordinal);
        Assert.Contains(Idle, console.Render(120, 24), StringComparison.Ordinal);
        Key(console, ConsoleKey.Tab);
        Assert.Contains("Tab 1/3 | DA_OI_Bag: Bandit", console.Render(120, 24), StringComparison.Ordinal);
        Key(console, ConsoleKey.Tab);
        Assert.Contains("Tab 2/3 | DA_OI_Outfit: Nessuno", console.Render(120, 24), StringComparison.Ordinal);
        Key(console, ConsoleKey.Tab);
        Assert.Contains("> grant DA_OI_Plain\e[0m", console.Render(120, 24), StringComparison.Ordinal);
        Assert.Contains(Idle, console.Render(120, 24), StringComparison.Ordinal);
        Key(console, ConsoleKey.Tab, shift: true);
        Assert.Contains("Tab 2/3 | DA_OI_Outfit: Nessuno", console.Render(120, 24), StringComparison.Ordinal);
        Key(console, ConsoleKey.Backspace);
        Assert.Contains(Idle, console.Render(120, 24), StringComparison.Ordinal);
    }

    [Fact]
    public void Typed_text_also_matches_descriptions_and_inserts_the_completion_itself()
    {
        using TestConsole console = new();
        Type(console, "grant nessu");

        Key(console, ConsoleKey.Tab);

        string frame = console.Render(120, 24);
        Assert.Contains("> grant DA_OI_Outfit\e[0m", frame, StringComparison.Ordinal);
        Assert.Contains("Tab 1/1 | DA_OI_Outfit: Nessuno", frame, StringComparison.Ordinal);
    }

    private static void Type(TestConsole console, string text)
    {
        foreach (char character in text)
        {
            console.HandleKey(new ConsoleKeyInfo(character, ConsoleKey.NoName, false, false, false), () => { }, 24);
        }
    }

    private static void Key(TestConsole console, ConsoleKey key, bool shift = false) =>
        console.HandleKey(new ConsoleKeyInfo('\0', key, shift, false, false), () => { }, 24);

    // A console with one command whose argument completes from three names, two of them described.
    private sealed class TestConsole() : OperatorConsole("Test", "1", "plain", TextWriter.Null, null)
    {
        private static readonly Dictionary<string, string?> s_names = new(StringComparer.Ordinal)
        {
            ["DA_OI_Bag"] = "Bandit",
            ["DA_OI_Outfit"] = "Nessuno",
            ["DA_OI_Plain"] = null,
        };

        protected override string ActivityLine => "idle";

        protected override IReadOnlyList<ConsoleCommand> Commands =>
        [
            new("grant", ["grant <name>  Grant a test item"], (_, _, _) => { },
                Complete: preceding => preceding.Length == 1 ? [.. s_names.Keys] : [],
                Describe: (_, name) => s_names.GetValueOrDefault(name)),
        ];
    }
}
