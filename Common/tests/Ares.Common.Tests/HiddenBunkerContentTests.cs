using Ares.Common.Game.Content;
using Ares.Common.Game.Raids;
using Ares.Common.Testing;

namespace Ares.Common.Tests;

/// <summary><c>hidden-bunker.json</c> in a content folder.</summary>
public sealed class HiddenBunkerContentTests : IDisposable
{
    private readonly string _directory = Path.Combine(Path.GetTempPath(), "ares-hidden-bunker-" + Guid.NewGuid().ToString("N"));

    public void Dispose()
    {
        if (Directory.Exists(_directory))
        {
            Directory.Delete(_directory, recursive: true);
        }
    }

    [Fact]
    public void The_shipped_rules_send_the_waves()
    {
        Assert.Contains(AresContent.HiddenBunkerFile, AresContent.FileNames);
        Assert.Equal(new HiddenBunkerRules(
                new ArcWaveRules(Enabled: true, MinDelaySeconds: 4, MaxDelaySeconds: 6, Spacing: 200, Height: 300, Awareness: 204, RoamRadius: 2500), DownloadNoise: true),
            ShippedContent.Value.HiddenBunker);
    }

    [Fact]
    public void An_operator_turns_the_waves_off() => Assert.False(With("\"enabled\": true", "\"enabled\": false").HiddenBunker.Waves.Enabled);

    [Fact]
    public void An_operator_makes_downloads_silent() =>
        Assert.False(With("\"downloadNoise\": true", "\"downloadNoise\": false").HiddenBunker.DownloadNoise);

    [Theory]
    [InlineData("\"min\": 4", "\"min\": -1", "waves.delaySeconds")]
    [InlineData("\"max\": 6", "\"max\": 3", "waves.delaySeconds")]
    [InlineData("\"spacing\": 200", "\"spacing\": 0", "waves.spacing")]
    [InlineData("\"height\": 300", "\"height\": -1", "waves.height")]
    [InlineData("\"roamRadius\": 2500", "\"roamRadius\": 0", "waves.roamRadius")]
    [InlineData("\"awareness\": 204", "\"awareness\": 1000", "waves.awareness")]
    [InlineData("\"enabled\": true", "\"enabled\": true, \"extra\": 1", "")]
    public void Values_out_of_range_are_refused(string find, string replacement, string message)
    {
        AresContentException error = Assert.Throws<AresContentException>(() => With(find, replacement));
        Assert.Contains(AresContent.HiddenBunkerFile, error.Message, StringComparison.Ordinal);
        Assert.Contains(message, error.Message, StringComparison.Ordinal);
    }

    // The shipped content with a change in the file.
    private AresContent With(string find, string replacement)
    {
        ShippedContent.CopyTo(_directory);
        string path = Path.Combine(_directory, AresContent.HiddenBunkerFile);
        string text = File.ReadAllText(path);
        Assert.Contains(find, text, StringComparison.Ordinal);
        File.WriteAllText(path, text.Replace(find, replacement, StringComparison.Ordinal));
        return AresContent.Load(_directory);
    }
}
