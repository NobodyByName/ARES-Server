using Ares.GameDataExtract.World;
using Ares.Structs.Game;
using Ares.Structs.Game.World;

namespace Ares.GameDataExtract.Tests;

/// <summary>The raid maps matchmaking knows, joined from made-up level assets, locations and settings.</summary>
public sealed class RaidMapReaderTests
{
    [Fact]
    public void The_settings_name_the_scenario_of_each_location()
    {
        IReadOnlyDictionary<string, string> scenarios = RaidMapReader.Scenarios(
            """
            [/Script/Other.Settings]
            LocationTagToMatchmakingScenarioName=(((TagName="Location.Old"), "Old"))
            [/Script/Angelscript.PioneerMatchmakingSettings]
            LocationTagToMatchmakingScenarioName=(((TagName="Location.One"), "First"),((TagName="Location.Two"), "Second"))
            """);

        Assert.Equal([("Location.One", "First"), ("Location.Two", "Second")], scenarios.Select(pair => (pair.Key, pair.Value)));
    }

    [Theory]
    [InlineData("")]
    [InlineData("LocationTagToMatchmakingScenarioName=(((TagName=\"Location.One\")))")]
    [InlineData("LocationTagToMatchmakingScenarioName=((\"Location.One\", \"First\"))")]
    public void Settings_without_a_scenario_for_each_location_do_not_read(string line) =>
        Assert.Throws<InvalidDataException>(() => RaidMapReader.Scenarios($"[{RaidMapAssets.SettingsSection}]\n{line}\n"));

    [Fact]
    public void Each_raid_map_takes_the_location_with_its_asset_id_and_that_locations_scenario()
    {
        // The other level is no raid map, and the first location belongs to none of them.
        RaidMap[] maps = [.. RaidMapReader.Join(GameNames.Maps.All, [new MatchmakableLevel("/Game/Maps/Range", 5), .. Levels().Reverse()], [new MatchmakingLocation("Location.Unknown", 6), .. Locations()], Scenarios())];

        Assert.Equal(GameNames.Maps.All, maps.Select(map => map.World));
        Assert.Equal(new RaidMap(GameNames.Maps.Dam, $"/Game/Maps/{GameNames.Maps.Dam}", "Location.0", "Scenario 0", -100), maps[0]);
        Assert.Equal(new RaidMap(GameNames.Maps.BuriedCity, $"/Game/Maps/{GameNames.Maps.BuriedCity}", "Location.1", "Scenario 1", 101), maps[1]);

        // A map that is not extracted may lack its assets.
        Assert.Equal([maps[1]], RaidMapReader.Join([GameNames.Maps.BuriedCity], [.. Levels().Skip(1)], [.. Locations()], Scenarios()));
    }

    [Fact]
    public void A_raid_map_without_a_level_location_or_scenario_fails_by_name()
    {
        Assert.Contains($"level asset of {GameNames.Maps.Dam}, found none", Failure(Levels().Skip(1), Locations(), Scenarios()), StringComparison.Ordinal);
        Assert.Contains($"location of {GameNames.Maps.Dam}, found several", Failure(Levels(), [.. Locations(), new MatchmakingLocation("Location.Again", -100)], Scenarios()), StringComparison.Ordinal);
        Assert.Contains("no scenario for Location.0", Failure(Levels(), Locations(), Scenarios().Skip(1)), StringComparison.Ordinal);
        Assert.Contains("invalid location asset id", Failure([new MatchmakableLevel($"/Game/Maps/{GameNames.Maps.Dam}", 1L << 40), .. Levels().Skip(1)],
            [new MatchmakingLocation("Location.0", 1L << 40), .. Locations().Skip(1)], Scenarios()), StringComparison.Ordinal);
    }

    private static string Failure(IEnumerable<MatchmakableLevel> levels, IEnumerable<MatchmakingLocation> locations, IEnumerable<KeyValuePair<string, string>> scenarios) =>
        Assert.Throws<InvalidDataException>(() => RaidMapReader.Join(GameNames.Maps.All, [.. levels], [.. locations], new Dictionary<string, string>(scenarios))).Message;

    private static IEnumerable<MatchmakableLevel> Levels() => GameNames.Maps.All.Select((world, index) => new MatchmakableLevel($"/Game/Maps/{world}", Id(index)));

    private static IEnumerable<MatchmakingLocation> Locations() => GameNames.Maps.All.Select((_, index) => new MatchmakingLocation($"Location.{index}", Id(index)));

    private static Dictionary<string, string> Scenarios() => GameNames.Maps.All.Select((_, index) => index).ToDictionary(index => $"Location.{index}", index => $"Scenario {index}");

    /// <summary>Ids of both signs, as the game's are.</summary>
    private static long Id(int index) => index % 2 == 0 ? -100 - index : 100 + index;
}
