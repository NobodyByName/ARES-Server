using Ares.Common.Game.Content;
using Ares.Common.Game.Raids;
using Ares.Common.Testing;

namespace Ares.Common.Tests;

/// <summary><c>emperor-beacons.json</c> in a content folder.</summary>
public sealed class EmperorBeaconContentTests : IDisposable
{
    private readonly string _directory = Path.Combine(Path.GetTempPath(), "ares-emperor-beacons-" + Guid.NewGuid().ToString("N"));

    public void Dispose()
    {
        if (Directory.Exists(_directory))
        {
            Directory.Delete(_directory, recursive: true);
        }
    }

    [Fact]
    public void The_shipped_rules_call_ARCs_and_shut_an_empty_panel()
    {
        Assert.Contains(AresContent.EmperorBeaconsFile, AresContent.FileNames);
        Assert.Equal(new EmperorBeaconRules(CallSeconds: 60, ShutsWhenEmptied: true, DebrisHeight: 20000), ShippedContent.Value.EmperorBeacons);
    }

    [Fact]
    public void An_operator_keeps_empty_panels_open() => Assert.False(With("\"shutWhenEmptied\": true", "\"shutWhenEmptied\": false").EmperorBeacons.ShutsWhenEmptied);

    [Theory]
    [InlineData("\"callSeconds\": 60", "\"callSeconds\": -1", "panels.callSeconds")]
    [InlineData("\"callSeconds\": 60", "\"callSeconds\": 60, \"extra\": 1", "")]
    [InlineData("\"fallHeight\": 20000", "\"fallHeight\": 0", "debris.fallHeight")]
    public void Values_out_of_range_are_refused(string find, string replacement, string message)
    {
        AresContentException error = Assert.Throws<AresContentException>(() => With(find, replacement));
        Assert.Contains(AresContent.EmperorBeaconsFile, error.Message, StringComparison.Ordinal);
        Assert.Contains(message, error.Message, StringComparison.Ordinal);
    }

    // The shipped content with a change in the file.
    private AresContent With(string find, string replacement)
    {
        ShippedContent.CopyTo(_directory);
        string path = Path.Combine(_directory, AresContent.EmperorBeaconsFile);
        string text = File.ReadAllText(path);
        Assert.Contains(find, text, StringComparison.Ordinal);
        File.WriteAllText(path, text.Replace(find, replacement, StringComparison.Ordinal));
        return AresContent.Load(_directory);
    }
}
