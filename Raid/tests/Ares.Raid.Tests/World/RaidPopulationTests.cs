using Ares.Raid.World.Actors;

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
}
