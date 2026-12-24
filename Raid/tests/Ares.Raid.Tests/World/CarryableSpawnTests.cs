using Ares.Common.GameData;
using Ares.Raid.World.Actors;
using Ares.Raid.World.Loot;
using Ares.Structs.Game.World;
using Ares.Structs.Net.GameplayTags;

namespace Ares.Raid.Tests.World;

/// <summary>The objects raiders can carry that stand on the server's map when a raid starts.</summary>
public sealed class CarryableSpawnTests
{
    private const int Seeds = 20;

    private static MapData Map => TestGameData.Dam;

    private static GameplayTagQuery Round => Map.Rounds[0].ContentQuery;

    [Fact]
    public void The_groups_of_the_round_pick_the_same_objects_for_a_seed()
    {
        DynamicLootGroup[] groups = [.. Map.CarryableGroups.Where(group => DynamicLootRuns.InRound(group.Rounds, Round))];
        HashSet<string> places = [];
        for (int seed = 1; seed <= Seeds; seed++)
        {
            IReadOnlyList<DynamicLootPlacement> placed = CarryableSpawns.Pick(Map, Round, [], seed, null);
            Assert.Equal(placed, CarryableSpawns.Pick(Map, Round, [], seed, null));
            Assert.InRange(placed.Count, 1, groups.Sum(group => group.Max) + Map.CarryableSpawners.Count(spawner => spawner.RunsAtStart));
            places.Add(string.Join(';', placed.Select(placement => placement.Location)));
        }

        Assert.True(places.Count > 1);
    }

    [Fact]
    public void Objects_of_a_data_layer_are_there_only_when_it_is_active()
    {
        DynamicLootSpawner? layered = Map.CarryableSpawners.FirstOrDefault(spawner => spawner is { RunsAtStart: true, DataLayer: not null });
        Assert.SkipWhen(layered is null, "The map has no carried object of a data layer that is there from the start.");

        string[] classes = [.. layered.Classes.Select(entry => entry.Class)];
        Assert.DoesNotContain(CarryableSpawns.Pick(Map, Round, [], 1, null), placement => classes.Contains(placement.Class) && At(layered, placement));
        Assert.Contains(CarryableSpawns.Pick(Map, Round, [layered.DataLayer!], 1, null), placement => classes.Contains(placement.Class) && At(layered, placement));
    }

    [Fact]
    public void A_raid_starts_with_the_objects_of_its_seed_and_knows_their_classes()
    {
        ScriptedPlayer session = new();

        IReadOnlyList<WorldCarryable> all = session.Raid.Carryables.All;
        Assert.NotEmpty(all);
        Assert.All(all, carryable => Assert.Equal((null, false, 0), (carryable.Carrier, carryable.Falling, carryable.Revision)));
        Assert.All(Map.CarryableSpawners.SelectMany(spawner => spawner.Classes), entry => Assert.Contains(TestGameData.Data.Carryables, definition => definition.Class == entry.Class));
    }

    private static bool At(DynamicLootSpawner spawner, DynamicLootPlacement placement) => spawner.Points.Any(point => point.Location == placement.Location);
}
