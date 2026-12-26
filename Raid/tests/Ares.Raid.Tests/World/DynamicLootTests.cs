using Ares.Raid.World.Loot;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.World;
using Ares.Structs.Net.GameplayTags;

namespace Ares.Raid.Tests.World;

/// <summary>What rounds, round options and loot value groups do to dynamic loot, on made-up spawners.</summary>
public sealed class DynamicLootTests
{
    private const int Seeds = 200;

    private const string Usual = "Usual_C";
    private const string Rare = "Rare_C";

    private static readonly GameplayTagQuery s_standard = RoundOf("Standard");

    /// <summary>The content query of a round that takes the content of any of some rounds, by their tags below the family.</summary>
    /// <param name="names">The rounds.</param>
    /// <returns>The query.</returns>
    public static GameplayTagQuery RoundOf(params string[] names) =>
        new([.. names.Select(name => RoundConfigurationAssets.ContentTagFamily + name)], [0, 1, 1, (byte)names.Length, .. Enumerable.Range(0, names.Length).Select(index => (byte)index)]);

    [Fact]
    public void A_round_takes_the_content_its_query_matches_whatever_the_round_is_called()
    {
        GameplayTagQuery birds = RoundOf("BirdCity", "Standard");
        Assert.True(DynamicLootRuns.InRound(["Standard"], birds));
        Assert.True(DynamicLootRuns.InRound(["NightRaid", "BirdCity"], birds));
        Assert.False(DynamicLootRuns.InRound(["NightRaid"], birds));
        Assert.True(DynamicLootRuns.InRound(["NightRaid"], new GameplayTagQuery([], [])));
    }

    [Fact]
    public void A_round_option_replaces_the_classes_and_the_count_in_its_rounds_only()
    {
        DynamicLootSpawner spawner = Spawner("Cases", points: 6) with
        {
            Count = 1,
            RoundOptions = [new DynamicLootRoundOption(["NightRaid", "Queens"], [new DynamicLootClass(Rare, 1)], 4), new DynamicLootRoundOption(["Harvester"], [new DynamicLootClass(Rare, 1)], null)],
        };

        Assert.Equal([Usual], Classes(spawner, "Standard"));
        Assert.Equal([Rare, Rare, Rare, Rare], Classes(spawner, "Queens"));

        // An option without a count of its own takes the settings' count, not the spawner's.
        Assert.Equal([Rare, Rare], Classes(spawner with { Count = 5 }, "Harvester"));
    }

    [Fact]
    public void A_class_or_point_without_weight_is_drawn_only_when_none_has_any_and_then_the_first_is()
    {
        DynamicLootSpawner weighted = Spawner("Weighted") with { Classes = [new DynamicLootClass(Rare, 0), new DynamicLootClass(Usual, 1)] };
        DynamicLootSpawner weightless = Spawner("Weightless") with { Classes = [new DynamicLootClass(Rare, 0), new DynamicLootClass(Usual, 0)] };
        for (int seed = 1; seed <= Seeds; seed++)
        {
            Assert.Equal([Usual], Classes(weighted, "Standard", seed));
            Assert.Equal([Rare], Classes(weightless, "Standard", seed));
        }
    }

    [Fact]
    public void A_spawner_in_volumes_places_nothing_without_collision()
    {
        DynamicLootVolume volume = new(DynamicLootVolumeShape.Cylinder, new Vector3D(0, 0, 0), 0, new Vector3D(100, 100, 100));
        DynamicLootSpawner spawner = Spawner("Volume") with { Points = [], Count = 3, VolumePlacement = new DynamicLootVolumePlacement([volume], false, 40, 50, true, false) };

        Assert.Empty(DynamicLootRuns.Run(spawner, s_standard, 1, null, new Random(1), out int withoutPlace));
        Assert.Equal(3, withoutPlace);
    }

    [Fact]
    public void Spawners_that_run_at_the_start_come_first_and_only_once()
    {
        DynamicLootSpawner start = Spawner("Start") with { RunsAtStart = true };
        DynamicLootSpawner picked = Spawner("Picked");
        FreeStandingLoot free = new([new DynamicLootGroup("Group/0", ["Root"], ["Standard"], 1, 2, [picked, start], [])], [], _ => true, 1, [start]);

        Assert.Equal([start, picked], free.Spawners);
    }

    [Fact]
    public void A_loot_value_group_gives_some_of_its_areas_their_value_for_the_raid()
    {
        PointOfInterest[] areas = [.. Enumerable.Range(0, 5).Select(index => Area($"Area{index}"))];
        DynamicLootValueGroup group = new("Group/0", ["Root"], ["Standard"], 1, 3, [.. areas.Take(4).Select(area => new DynamicLootValueArea(area.Actor, PointOfInterestLootValue.High))], []);
        HashSet<int> counts = [];
        for (int seed = 1; seed <= Seeds; seed++)
        {
            IReadOnlyList<PointOfInterest> raid = DynamicLootRuns.WithLootValues(areas, [group], s_standard, new Random(seed));
            Assert.Equal(areas.Select(area => area.Actor), raid.Select(area => area.Actor));
            Assert.Equal(PointOfInterestLootValue.Low, raid[^1].LootValue);
            counts.Add(raid.Count(area => area.LootValue == PointOfInterestLootValue.High));
        }

        Assert.Equal([1, 2, 3], counts.Order());
        Assert.Same(areas, DynamicLootRuns.WithLootValues(areas, [group], RoundOf("NightRaid"), new Random(1)));
    }

    [Fact]
    public void The_areas_of_a_raid_stay_the_same_for_a_seed()
    {
        PointOfInterest[] areas = [.. Enumerable.Range(0, 8).Select(index => Area($"Area{index}"))];
        DynamicLootValueGroup group = new("Group/0", ["Root"], ["Standard"], 2, 2, [.. areas.Select(area => new DynamicLootValueArea(area.Actor, PointOfInterestLootValue.High))], []);
        LootSpawnRules rules = new([], areas, (_, _) => 1, true, LootValueGroups: [group]);

        Assert.Equal(High(rules.ForRaid(s_standard, 7)), High(rules.ForRaid(s_standard, 7)));
        Assert.True(Enumerable.Range(1, Seeds).Select(seed => High(rules.ForRaid(s_standard, seed))).Distinct().Count() > 1);
        Assert.Same(LootSpawnRules.EverySocket, LootSpawnRules.EverySocket.ForRaid(s_standard, 7));
        return;

        static string High(LootSpawnRules raid) => string.Join(' ', raid.Areas.Where(area => area.LootValue == PointOfInterestLootValue.High).Select(area => area.Actor));
    }

    private static string[] Classes(DynamicLootSpawner spawner, string round, int seed = 1) =>
        [.. DynamicLootRuns.Run(spawner, RoundOf(round), 2, null, new Random(seed), out _).Select(placement => placement.Class)];

    private static PointOfInterest Area(string actor) => new("/Game/Cell", actor, null, null, PointOfInterestLootValue.Low, [], [], true);

    private static DynamicLootSpawner Spawner(string actor, int points = 1) =>
        new("", actor, null, [new DynamicLootClass(Usual, 1)], [.. Enumerable.Range(0, points).Select(index => new DynamicLootPoint(new Vector3D(1000 * index, 0, 0), default, 1))], 1, false);
}
