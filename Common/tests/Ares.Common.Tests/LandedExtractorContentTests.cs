using Ares.Common.Game.Content;
using Ares.Common.Game.Raids;
using Ares.Common.Testing;

namespace Ares.Common.Tests;

/// <summary><c>landed-extractors.json</c> in a content folder.</summary>
public sealed class LandedExtractorContentTests : IDisposable
{
    private readonly string _directory = Path.Combine(Path.GetTempPath(), "ares-landed-extractors-" + Guid.NewGuid().ToString("N"));

    public void Dispose()
    {
        if (Directory.Exists(_directory))
        {
            Directory.Delete(_directory, recursive: true);
        }
    }

    [Fact]
    public void The_shipped_rules_call_the_ARCs()
    {
        Assert.Contains(AresContent.LandedExtractorsFile, AresContent.FileNames);
        Assert.Equal(new LandedExtractorRules(
                new ArcWaveRules(Enabled: true, MinDelaySeconds: 4, MaxDelaySeconds: 6, Spacing: 200, Height: 300, Awareness: 204, RoamRadius: 2500), WaveDistance: 1500, ShutdownSeconds: 5),
            ShippedContent.Value.LandedExtractors);
    }

    [Fact]
    public void An_operator_turns_the_ARCs_off() => Assert.False(With("\"enabled\": true", "\"enabled\": false").LandedExtractors.Waves.Enabled);

    [Theory]
    [InlineData("\"min\": 4", "\"min\": -1", "waves.delaySeconds")]
    [InlineData("\"spacing\": 200", "\"spacing\": 0", "waves.spacing")]
    [InlineData("\"awareness\": 204", "\"awareness\": 1000", "waves.awareness")]
    [InlineData("\"waveDistance\": 1500", "\"waveDistance\": -1", "waveDistance")]
    [InlineData("\"shutdownSeconds\": 5", "\"shutdownSeconds\": -1", "shutdownSeconds")]
    [InlineData("\"enabled\": true", "\"enabled\": true, \"extra\": 1", "")]
    public void Values_out_of_range_are_refused(string find, string replacement, string message)
    {
        AresContentException error = Assert.Throws<AresContentException>(() => With(find, replacement));
        Assert.Contains(AresContent.LandedExtractorsFile, error.Message, StringComparison.Ordinal);
        Assert.Contains(message, error.Message, StringComparison.Ordinal);
    }

    // The shipped content with a change in the file.
    private AresContent With(string find, string replacement)
    {
        ShippedContent.CopyTo(_directory);
        string path = Path.Combine(_directory, AresContent.LandedExtractorsFile);
        string text = File.ReadAllText(path);
        Assert.Contains(find, text, StringComparison.Ordinal);
        File.WriteAllText(path, text.Replace(find, replacement, StringComparison.Ordinal));
        return AresContent.Load(_directory);
    }
}
