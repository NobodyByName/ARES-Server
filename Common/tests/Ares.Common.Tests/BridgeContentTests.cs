using Ares.Common.Game.Content;
using Ares.Common.Game.Raids;
using Ares.Common.Testing;

namespace Ares.Common.Tests;

/// <summary><c>bridges.json</c> in a content folder.</summary>
public sealed class BridgeContentTests : IDisposable
{
    private readonly string _directory = Path.Combine(Path.GetTempPath(), "ares-bridges-" + Guid.NewGuid().ToString("N"));

    public void Dispose()
    {
        if (Directory.Exists(_directory))
        {
            Directory.Delete(_directory, recursive: true);
        }
    }

    [Fact]
    public void The_shipped_levers_work_both_ways()
    {
        Assert.Contains(AresContent.BridgesFile, AresContent.FileNames);
        Assert.Equal(new BridgeRules(CanBeRaised: true, LeverSeconds: 3), ShippedContent.Value.Bridges);
    }

    [Fact]
    public void An_operator_keeps_bridges_down() => Assert.False(With("\"canBeRaised\": true", "\"canBeRaised\": false").Bridges.CanBeRaised);

    [Theory]
    [InlineData("\"leverSeconds\": 3", "\"leverSeconds\": 0", "leverSeconds")]
    [InlineData("\"leverSeconds\": 3", "\"leverSeconds\": 601", "leverSeconds")]
    [InlineData("\"canBeRaised\": true", "\"canBeRaised\": true, \"extra\": 1", "")]
    public void Values_out_of_range_are_refused(string find, string replacement, string message)
    {
        AresContentException error = Assert.Throws<AresContentException>(() => With(find, replacement));
        Assert.Contains(AresContent.BridgesFile, error.Message, StringComparison.Ordinal);
        Assert.Contains(message, error.Message, StringComparison.Ordinal);
    }

    // The shipped content with a change in the file.
    private AresContent With(string find, string replacement)
    {
        ShippedContent.CopyTo(_directory);
        string path = Path.Combine(_directory, AresContent.BridgesFile);
        string text = File.ReadAllText(path);
        Assert.Contains(find, text, StringComparison.Ordinal);
        File.WriteAllText(path, text.Replace(find, replacement, StringComparison.Ordinal));
        return AresContent.Load(_directory);
    }
}
