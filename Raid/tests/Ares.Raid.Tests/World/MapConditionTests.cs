using Ares.Common.GameData;
using Ares.Common.Testing;
using Ares.Raid.World;
using Ares.Structs.Game.Replication;
using Ares.Structs.Game.World;

namespace Ares.Raid.Tests.World;

/// <summary>Raids under a map condition, which run by its round configuration instead of the map's regular one.</summary>
public sealed class MapConditionTests
{
    private const string NightRaid = "NightRaid";

    /// <summary>The extracted maps; one empty name, which every test skips, without real game data.</summary>
    public static TheoryData<string> Maps => MapRaidTests.Maps;

    [Theory]
    [MemberData(nameof(Maps))]
    public void A_night_raid_is_dark_has_two_ways_out_and_no_hatch(string name)
    {
        RaidGameData data = Load(name);
        RoundConfiguration condition = data.Data.MapConditions[NightRaid];
        RaidWorld raid = new ScriptedPlayer(gameData: data, condition: condition).Raid;

        Assert.Contains(raid.Lighting, data.Map.RoundLightingGroups[condition.LightingGroup!].Select(choice => choice.Tag));
        Assert.Equal(2, WaysOut(raid));
        Assert.All(raid.Hatches.Hatches, hatch => Assert.Equal(ExtractionState.Disabled, raid.HatchStates.Get(hatch.Index).State));
        Assert.Equal(condition.AssetId, raid.State.GameState.Properties[PropertyNames.MapConditionId]);
    }

    [Theory]
    [MemberData(nameof(Maps))]
    public void A_regular_raid_announces_no_condition_and_has_every_way_out(string name)
    {
        RaidGameData data = Load(name);
        RaidWorld raid = new ScriptedPlayer(gameData: data).Raid;

        Assert.Equal(data.Map.ExtractionPoints.Length + data.Map.MultiProbes.Length, WaysOut(raid));
        Assert.All(raid.Hatches.Hatches, hatch => Assert.Equal(ExtractionState.Closed, raid.HatchStates.Get(hatch.Index).State));
        Assert.DoesNotContain(PropertyNames.MapConditionId, raid.State.GameState.Properties.Keys);
    }

    [RealDataFact]
    public void A_condition_adds_its_data_layers_and_keeps_out_those_it_excludes()
    {
        // The Locked Gate condition swaps the regular gate of Blue Gate for its own.
        RaidGameData data = Load(Structs.Game.GameNames.Maps.BlueGate);
        RoundConfiguration condition = data.Data.MapConditions["LockedGate"];
        string[] own = Layers(condition.DataLayers.Except(data.Map.Rounds[0].DataLayers));
        string[] excluded = Layers(condition.ExcludedDataLayers!);

        IReadOnlyList<string> regular = new ScriptedPlayer(gameData: data).Raid.ActiveDataLayers;
        IReadOnlyList<string> under = new ScriptedPlayer(gameData: data, condition: condition).Raid.ActiveDataLayers;

        Assert.NotEmpty(own);
        Assert.NotEmpty(excluded);
        Assert.Empty(regular.Intersect(own));
        Assert.Empty(excluded.Except(regular));
        Assert.Empty(own.Except(under));
        Assert.Empty(under.Intersect(excluded));
        return;

        string[] Layers(IEnumerable<RoundDataLayer> layers)
        {
            HashSet<string> packages = [.. layers.Select(layer => layer.Package)];
            return [.. data.Map.DataLayers.Where(layer => packages.Contains(layer.Asset[..layer.Asset.LastIndexOf('.')])).Select(layer => layer.Name)];
        }
    }

    [RealDataFact]
    public void A_forced_lighting_gives_way_to_a_condition_that_has_its_own()
    {
        RaidGameData data = Load(Structs.Game.GameNames.Maps.Dam);
        RoundConfiguration night = data.Data.MapConditions[NightRaid];
        RoundConfiguration husks = data.Data.MapConditions["HuskusPocus"];
        string[] dark = [.. data.Map.LightingsOf(night).Select(choice => choice.Tag)];
        string forced = data.Map.RaidLightings.First(row => !dark.Contains(row.Tag)).Tag;

        Assert.Contains(Lighting(night), dark);
        Assert.Equal(forced, Lighting(husks));
        Assert.Equal(forced, Lighting(null));
        return;

        string Lighting(RoundConfiguration? condition)
        {
            RaidWorlds worlds = new(data, () => 0, forced, () => 1, condition: condition);
            worlds.Prepare(Guid.NewGuid().ToString(), [1]);
            return worlds.Current!.Lighting;
        }
    }

    // The extraction points and MultiProbe points that are not shut down.
    private static int WaysOut(RaidWorld raid) =>
        raid.Extraction.Points.Count(point => raid.ExtractionStates.Get(point.Index).State != ExtractionState.Disabled)
        + Enumerable.Range(0, raid.MultiProbeStates.Count).Count(point => raid.MultiProbeStates.Get(point).State != ExtractionState.Disabled);

    private static RaidGameData Load(string name)
    {
        GameDataSet data = RealGameData.Require();
        return new RaidGameData(data, data.Map(name), ShippedContent.Value);
    }
}
