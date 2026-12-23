using Ares.Common.Game.Content;
using Ares.Common.Game.Raids;
using Ares.Common.Testing;

namespace Ares.Common.Tests;

/// <summary><c>map-conditions.json</c> in a content folder.</summary>
public sealed class MapConditionContentTests : IDisposable
{
    private readonly string _directory = Path.Combine(Path.GetTempPath(), "ares-map-conditions-" + Guid.NewGuid().ToString("N"));

    public void Dispose()
    {
        if (Directory.Exists(_directory))
        {
            Directory.Delete(_directory, recursive: true);
        }
    }

    [Fact]
    public void The_shipped_schedule_changes_every_hour_and_leaves_plain_raids_in_between()
    {
        MapConditionSchedule schedule = ShippedContent.Value.MapConditions;

        Assert.Contains(AresContent.MapConditionsFile, AresContent.FileNames);
        Assert.Equal(TimeSpan.FromHours(1), schedule.Turn);
        Assert.Equal(7, schedule.Maps.Count);
        foreach (MapConditionRotations rotations in schedule.Maps.Values)
        {
            Assert.Contains(null, rotations.Regular);
            Assert.Contains("NightRaid", rotations.Optional);

            // The client drops the second card of a map when both have the same condition.
            Assert.Empty(rotations.Regular.OfType<string>().Intersect(rotations.Optional.OfType<string>()));
        }
    }

    [Theory]
    [InlineData("\"turnMinutes\": 60", "\"turnMinutes\": 0", "turnMinutes")]
    [InlineData("\"turnMinutes\": 60", "\"turnMinutes\": 10081", "turnMinutes")]
    [InlineData("\"optional\": [\"NightRaid\"]", "\"optional\": [\" \"]", "MountainCompound")]
    [InlineData("\"turnMinutes\": 60", "\"turnMinutes\": 60, \"extra\": 1", "")]
    public void Values_out_of_range_are_refused(string find, string replacement, string message)
    {
        ShippedContent.CopyTo(_directory);
        string path = Path.Combine(_directory, AresContent.MapConditionsFile);
        string text = File.ReadAllText(path);
        Assert.Contains(find, text, StringComparison.Ordinal);
        File.WriteAllText(path, text.Replace(find, replacement, StringComparison.Ordinal));

        AresContentException error = Assert.Throws<AresContentException>(() => AresContent.Load(_directory));
        Assert.Contains(AresContent.MapConditionsFile, error.Message, StringComparison.Ordinal);
        Assert.Contains(message, error.Message, StringComparison.Ordinal);
    }
}
