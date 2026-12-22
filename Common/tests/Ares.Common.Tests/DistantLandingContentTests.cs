using Ares.Common.Game.Content;
using Ares.Common.Game.Raids;
using Ares.Common.Testing;

namespace Ares.Common.Tests;

/// <summary><c>distant-landings.json</c> in a content folder.</summary>
public sealed class DistantLandingContentTests : IDisposable
{
    private readonly string _directory = Path.Combine(Path.GetTempPath(), "ares-distant-landings-" + Guid.NewGuid().ToString("N"));

    public void Dispose()
    {
        if (Directory.Exists(_directory))
        {
            Directory.Delete(_directory, recursive: true);
        }
    }

    [Fact]
    public void The_shipped_landings_start_early_enough_to_hit_at_their_time()
    {
        Assert.Contains(AresContent.DistantLandingsFile, AresContent.FileNames);
        Assert.Equal(new DistantLandingRules(true, 16.5, true, 180, 240, true, 25), ShippedContent.Value.DistantLandings);
    }

    [Theory]
    [InlineData("\"startEarlySeconds\": 16.5", "\"startEarlySeconds\": -1", "startEarlySeconds")]
    [InlineData("\"greatestTiltDegrees\": 25", "\"greatestTiltDegrees\": 91", "greatestTiltDegrees")]
    [InlineData("\"deathDelaySeconds\": 0", "\"deathDelaySeconds\": -1", "deathDelaySeconds")]
    [InlineData("\"min\": 180", "\"min\": -1", "secondFlightSeconds")]
    [InlineData("\"max\": 240", "\"max\": 179", "secondFlightSeconds")]
    [InlineData("\"max\": 240", "\"max\": 240, \"extra\": 1", "")]
    public void Values_out_of_range_are_refused(string find, string replacement, string message)
    {
        ShippedContent.CopyTo(_directory);
        string path = Path.Combine(_directory, AresContent.DistantLandingsFile);
        string text = File.ReadAllText(path);
        Assert.Contains(find, text, StringComparison.Ordinal);
        File.WriteAllText(path, text.Replace(find, replacement, StringComparison.Ordinal));

        AresContentException error = Assert.Throws<AresContentException>(() => AresContent.Load(_directory));
        Assert.Contains(AresContent.DistantLandingsFile, error.Message, StringComparison.Ordinal);
        Assert.Contains(message, error.Message, StringComparison.Ordinal);
    }
}
