using Ares.Common.Game.Enemies;
using Ares.Common.GameData;
using Ares.Common.Testing;
using Ares.Raid.World.Enemies;
using Ares.Structs.Game.Enemies;

namespace Ares.Raid.Tests.World;

/// <summary>ARCs that spawn on their own in a raid a player is in, on the Dam's data.</summary>
public sealed class RaidPopulationTests
{
    private const double Start = 1;
    private const double Step = 0.05;

    [Fact]
    public void Ticks_of_a_raid_spawn_ARCs_around_its_player()
    {
        ScriptedPlayer session = new();
        session.Possess();
        session.Settle(30, Start);
        ArcPopulation population = session.Raid.Population;
        Assert.InRange(population.PickedSpawners, 1, TestGameData.Raid.ArcSpawners.Count);
        Assert.Empty(session.Raid.Arcs.All);

        double at = Start + 2;
        for (int tick = 0; tick < 600; tick++)
        {
            session.Raid.Tick(at += Step);
        }

        Assert.NotEmpty(session.Raid.Arcs.All);
        Assert.All(session.Raid.Arcs.All, arc => Assert.NotNull(arc.Spawner));
        Assert.True(population.LivingArcs > 0);
        Assert.InRange(population.BudgetUsed, 1, population.Budget);
    }

    [Fact]
    public void Every_map_fills_with_the_ARCs_the_server_has_and_does_without_the_others()
    {
        GameDataSet data = TestGameData.Data;
        IReadOnlyDictionary<string, IReadOnlyList<ArcSpawner>> content = ShippedContent.Value.ArcSpawners(data);
        Assert.All(data.Maps, map =>
        {
            IReadOnlyList<ArcSpawner> places = content[map.WorldName];
            ArcPopulationData filling = TestGameData.Raid.ArcPopulation with { Spawners = places, Nodes = map.ArcSpawnNodes, Paths = map.SplinePaths };
            WorldArcs arcs = ArcMeetings.NewRaid(null);
            ArcPopulation population = new(filling, map.Rounds[0].ContentQuery, 1, arcs, null, (_, _) => false);
            Assert.InRange(population.PickedSpawners, 10, places.Count);

            ArcSpawnObserver[] observers = [.. places.Select(place => new ArcSpawnObserver(place.Location with { X = place.Location.X + 9000 }, default))];
            for (double now = Start; now < Start + 30; now += Step)
            {
                population.Advance(now, null, null, observers);
            }

            Assert.NotEmpty(arcs.All);
            Assert.All(arcs.All, arc => Assert.Contains(arc.Class.EnemyType, arc.Spawner!.EnemyTypes));
        });
    }

    [Fact]
    public void Snitches_spawn_on_their_own_and_fly_their_spawner_s_route()
    {
        ArcSpawner[] places = [.. TestGameData.Raid.ArcSpawners.Where(spawner => spawner.EnemyTypes.Contains(Arcs.Snitch.EnemyType, StringComparer.Ordinal))];
        Assert.NotEmpty(places);
        WorldArcs arcs = ArcMeetings.NewRaid(null);
        ArcPopulation population = new(TestGameData.Raid.ArcPopulation, ArcPopulationRaid.Standard, 1, arcs, null, (_, _) => false);
        ArcSpawnObserver[] observers = [.. places.Select(place => new ArcSpawnObserver(place.Location with { X = place.Location.X + 10000 }, default))];
        for (double now = Start; now < Start + 30; now += Step)
        {
            population.Advance(now, null, null, observers);
        }

        WorldArc[] snitches = [.. arcs.All.Where(arc => arc.Class == Arcs.Snitch)];
        Assert.NotEmpty(snitches);
        Assert.All(snitches, snitch => Assert.Contains(snitch.Spawner, places));
    }
}
