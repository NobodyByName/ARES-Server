using Ares.Common.Game.Content;
using Ares.Common.Game.Raids;
using Ares.Common.Testing;
using Ares.Structs.Game.World;

namespace Ares.Common.Tests;

/// <summary><c>extraction-capsules.json</c> in a content folder.</summary>
public sealed class ExtractionCapsuleContentTests : IDisposable
{
    private readonly string _directory = Path.Combine(Path.GetTempPath(), "ares-extraction-capsules-" + Guid.NewGuid().ToString("N"));

    public void Dispose()
    {
        if (Directory.Exists(_directory))
        {
            Directory.Delete(_directory, recursive: true);
        }
    }

    [Fact]
    public void The_shipped_rules_keep_the_times_of_the_game()
    {
        Assert.Contains(AresContent.ExtractionCapsulesFile, AresContent.FileNames);
        ExtractionCapsuleRules rules = ShippedContent.Value.ExtractionCapsules;
        Assert.Equal(new ExtractionCapsuleRules(PodProtection: true, Noise: true, DepartureNoiseSeconds: 10), rules);
        Assert.Equal(SyntheticMultiProbes.Model, rules.Timed(SyntheticMultiProbes.Model));
        Assert.Null(rules.Timed(null));
    }

    [Fact]
    public void The_operators_departure_times_replace_those_of_the_game()
    {
        ExtractionCapsuleRules rules = With("\"openSeconds\": null", "\"openSeconds\": 60").ExtractionCapsules;
        MultiProbeModel model = SyntheticMultiProbes.Model;
        Assert.Equal(model with { OpenSeconds = 60 }, rules.Timed(model));
        rules = rules with { FirstPlayerSeconds = 1, GraceSeconds = 2, GreatestGraceSeconds = 3 };
        Assert.Equal(model with { OpenSeconds = 60, EarlyDepartureSeconds = 1, GraceSeconds = 2, MaxGraceSeconds = 3 }, rules.Timed(model));
    }

    [Theory]
    [InlineData("\"openSeconds\": null", "\"openSeconds\": -1", "departure.openSeconds")]
    [InlineData("\"firstPlayerSeconds\": null", "\"firstPlayerSeconds\": -1", "departure.firstPlayerSeconds")]
    [InlineData("\"graceSeconds\": null", "\"graceSeconds\": -1", "departure.graceSeconds")]
    [InlineData("\"greatestGraceSeconds\": null", "\"greatestGraceSeconds\": -1", "departure.greatestGraceSeconds")]
    [InlineData("\"departureSeconds\": 10", "\"departureSeconds\": -1", "noise.departureSeconds")]
    [InlineData("\"departureSeconds\": 10", "\"departureSeconds\": null", "")]
    [InlineData("\"podProtection\": true", "\"podProtection\": true, \"extra\": 1", "")]
    public void Values_out_of_range_are_refused(string find, string replacement, string message)
    {
        AresContentException error = Assert.Throws<AresContentException>(() => With(find, replacement));
        Assert.Contains(AresContent.ExtractionCapsulesFile, error.Message, StringComparison.Ordinal);
        Assert.Contains(message, error.Message, StringComparison.Ordinal);
    }

    // The shipped content with a change in the file.
    private AresContent With(string find, string replacement)
    {
        ShippedContent.CopyTo(_directory);
        string path = Path.Combine(_directory, AresContent.ExtractionCapsulesFile);
        string text = File.ReadAllText(path);
        Assert.Contains(find, text, StringComparison.Ordinal);
        File.WriteAllText(path, text.Replace(find, replacement, StringComparison.Ordinal));
        return AresContent.Load(_directory);
    }
}
