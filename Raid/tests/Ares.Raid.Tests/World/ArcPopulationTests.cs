using System.Globalization;
using Ares.Common.Game.Enemies;
using Ares.Raid.World.Actors;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Enemies;
using Ares.Structs.Game.World;
using static Ares.Raid.Tests.World.ArcPopulationRaid;

namespace Ares.Raid.Tests.World;

public sealed class ArcPopulationTests
{
    [Fact]
    public void A_player_coming_near_makes_the_whole_group_spawn_apart_on_one_route_with_one_spawner()
    {
        ArcPopulationRaid raid = new(Settings(Profile), [Spawner("a", route: true)], [Wasps(3)]);
        raid.Stand(-100000);
        raid.Run(2);
        Assert.Empty(raid.Arcs.All);
        Assert.Equal((1, 1, 0), (raid.Population.PickedSpawners, raid.Population.OpenSpawners, raid.Population.ActiveSpawners));

        raid.Stand(RouteLength / 2, 10000);
        raid.Run(1);
        Assert.Equal(3, raid.Arcs.All.Count);
        Assert.Equal((3, 3 * Cost, 1), (raid.Population.LivingArcs, raid.Population.BudgetUsed, raid.Population.ActiveSpawners));
        Assert.Single(raid.Arcs.All.Select(arc => arc.Spawner).Distinct(ReferenceEqualityComparer.Instance));
        Assert.All(raid.Arcs.All, arc => Assert.InRange(arc.Location.Y, -1, 1));
        Vector3D[] places = [.. raid.Arcs.All.Select(arc => raid.Arcs.Pose(arc).Location)];
        Assert.True(ArcMeetings.Closest(raid.Arcs) >= ArcMeetings.Reach);
        Assert.True(places.Max(place => place.X) - places.Min(place => place.X) < 5000);
    }

    [Theory]
    [InlineData(2500)]
    [InlineData(38000)]
    public void An_arc_started_along_a_loop_flies_the_loop_from_there(double along)
    {
        SplinePathPlacement loop = new("Loop", true)
        {
            Points = [new Vector3D(0, 0, 5000), new Vector3D(10000, 0, 5000), new Vector3D(10000, 10000, 5000), new Vector3D(0, 10000, 5000)],
        };
        WorldArcs arcs = ArcMeetings.NewRaid(null);
        ArcSpawner spawner = Spawner("a");
        ArcHomePoints line = ArcRoutes.HomePoints(spawner, loop, 1000);
        Vector3D start = line.PointAt(along);
        WorldArc arc = arcs.Spawn(Arcs.Wasp, spawner, loop, new ArcRouteStart(start, along), ArcMeetings.Wasp, null, 3)!;
        Assert.Equal((start, start), (arc.Location, arcs.Pose(arc).Location));
        double farthest = 0;
        for (double time = 0; time < 3; time += Step)
        {
            arcs.Advance(time);
            Vector3D at = arcs.Pose(arc).Location;
            farthest = Math.Max(farthest, line.Line.Min(point => ArcMeetings.Distance(point, at)));
        }

        Assert.True(ArcMeetings.Distance(arcs.Pose(arc).Location, start) > 300, "it moved");
        Assert.InRange(farthest, 0, 400);
    }

    [Fact]
    public void The_spawn_point_moves_along_the_route()
    {
        // Two raids alike but for how long the player stays away.
        double[] places = [.. new double[] { 0, 60 }.Select(wait =>
        {
            ArcPopulationRaid raid = new(Settings(Profile), [Spawner("a", route: true)], [Wasps(1)]);
            raid.Run(wait);
            raid.Stand(RouteLength / 2, 20000);
            raid.Run(1);
            return Assert.Single(raid.Arcs.All).Location.X;
        })];
        double moved = (places[1] - places[0] + RouteLength) % RouteLength;
        Assert.InRange(moved, (60 * 500) - 100, (60 * 500) + 100);
    }

    [Fact]
    public void A_spawner_with_a_player_too_near_waits_before_it_looks_again()
    {
        ArcPopulationRaid raid = new(Settings(Profile), [Spawner("a")], [Wasps(1)]);
        raid.Stand(3000);
        raid.Run(0.1);
        raid.Stand(20000);
        raid.Run(9);
        Assert.Empty(raid.Arcs.All);
        raid.Run(1.5);
        Assert.Single(raid.Arcs.All);
    }

    [Theory]
    [InlineData(100000, 0, false)]
    [InlineData(100000, -700, true)]
    [InlineData(100000, 700, false)]
    [InlineData(100000, -300, false)]
    [InlineData(125000, -700, false)]
    public void A_fast_player_makes_spawners_ahead_active_from_farther_away(double distance, double speed, bool spawns)
    {
        ArcPopulationRaid raid = new(Settings(Profile), [Spawner("a")], [Wasps(1)]);
        raid.Stand(distance, velocity: new Vector3D(speed, 0, 0));
        raid.Run(1);
        Assert.Equal(spawns ? 1 : 0, raid.Arcs.All.Count);
    }

    [Fact]
    public void Players_leaving_stops_the_respawns_but_living_arcs_stay_and_count()
    {
        ArcPopulationRaid raid = new(Settings(Profile with { AirStrike = Strike, Sneak = Sneak }), [Spawner("a")], [Wasps(2)]);
        raid.Stand(20000);
        raid.Run(1);
        raid.Kill(raid.Arcs.All[0]);
        raid.Stand(200000);
        raid.Run(500);
        Assert.Equal((0, 1, Cost), (raid.Population.ActiveSpawners, raid.Population.LivingArcs, raid.Population.BudgetUsed));
        Assert.Equal(2, raid.Arcs.All.Count);
        Assert.False(raid.Arcs.All[1].Destroyed);

        // The one that lives still belongs to the group: only the dead one comes back with the player.
        raid.Stand(20000);
        raid.Run(30);
        Assert.Equal(3, raid.Arcs.All.Count);
        Assert.Equal(2, raid.Population.LivingArcs);
    }

    [Fact]
    public void Leaving_before_a_group_spawned_cancels_it_until_a_player_is_back()
    {
        ArcPopulationSettings settings = Settings(Profile);
        ArcPopulationRaid raid = new(settings with { Budget = settings.Budget with { SpawnsPerSecond = 1 } }, [Spawner("a")], [Wasps(3)]);
        raid.Stand(20000);
        raid.Run(0.1);
        Assert.Equal((1, 2, 3 * Cost), (raid.Population.LivingArcs, raid.Population.QueuedArcs, raid.Population.BudgetUsed));
        raid.Stand(200000);
        raid.Run(10);
        Assert.Equal((1, 0, Cost), (raid.Population.LivingArcs, raid.Population.QueuedArcs, raid.Population.BudgetUsed));
    }

    [Fact]
    public void Arcs_spawn_no_faster_than_the_settings_allow()
    {
        ArcPopulationRaid raid = new(Settings(Profile, 100000), [.. Enumerable.Range(0, 20).Select(index => Spawner(Name(index), index * 1000))], [Wasps(3)]);
        raid.Stand(0, 30000);
        for (int second = 1; second <= 4; second++)
        {
            raid.Run(1);
            Assert.InRange(raid.Arcs.All.Count, (10 * second) - 2, (10 * second) + 1);
        }

        raid.Run(4);
        Assert.Equal((60, 0), (raid.Population.LivingArcs, raid.Population.QueuedArcs));
    }

    [Fact]
    public void Arcs_the_server_does_not_have_are_skipped_never_replaced()
    {
        EnemyTable table = Table((Unsupported, 1, 1), (Arcs.Hornet.EnemyType, 1, 1));
        ArcPopulationSettings settings = Settings(Profile);
        ArcPopulationRaid kept = new(settings, [Spawner("a")], [table]);
        kept.Stand(20000);
        kept.Run(2);
        Assert.Same(Arcs.Hornet, Assert.Single(kept.Arcs.All).Class);

        ArcPopulationRaid whole = new(settings with { KeepEscorts = false }, [Spawner("a")], [table]);
        whole.Stand(20000);
        whole.Run(2);
        Assert.Empty(whole.Arcs.All);
        Assert.Equal(0, whole.Population.PickedSpawners);

        ArcPopulationRaid none = new(settings, [Spawner("a")], [Table((Unsupported, 2, 2))]);
        Assert.Equal(0, none.Population.PickedSpawners);
    }

    [Fact]
    public void Groups_are_drawn_by_weight_with_a_count_of_each_kind()
    {
        EnemyTable table = new("Table", [new EnemyGroup(3, [new EnemyGroupKind(Arcs.Wasp.EnemyType, 1, 2)]), new EnemyGroup(1, [new EnemyGroupKind(Arcs.Hornet.EnemyType, 1, 1)])]);
        ArcPopulationSettings settings = Settings(Profile, 100000);
        ArcPopulationRaid raid = new(settings with { Budget = settings.Budget with { SpawnsPerSecond = 1000 } },
            [.. Enumerable.Range(0, 400).Select(index => Spawner(Name(index), index * 100))], [table]);
        raid.Stand(20000, 30000);
        raid.Run(8);
        int hornets = raid.Arcs.All.Count(arc => arc.Class == Arcs.Hornet);
        Assert.InRange(hornets, 70, 130);
        Assert.InRange((raid.Arcs.All.Count - hornets) / (400.0 - hornets), 1.4, 1.6);
    }

    [Fact]
    public void A_spawner_without_a_profile_for_its_class_never_spawns()
    {
        ArcPopulationRaid raid = new(Settings(Profile) with { Profiles = new Dictionary<string, ArcSpawnerProfile>() }, [Spawner("a")], [Wasps(1)]);
        raid.Stand(20000);
        raid.Run(2);
        Assert.Empty(raid.Arcs.All);
    }

    [Fact]
    public void A_raid_that_does_not_fill_its_map_does_nothing()
    {
        ArcPopulationRaid raid = new(Settings(Profile) with { Enabled = false }, [Spawner("a")], [Wasps(1)]) { Elapsed = 0, SecondsLeft = 10 };
        raid.Stand(20000);
        raid.Run(5);
        Assert.Empty(raid.Arcs.All);
        Assert.Equal((0, 0), (raid.Population.PickedSpawners, raid.Population.BudgetUsed));
    }

    [Fact]
    public void An_arc_that_does_not_fit_the_budget_waits_and_none_is_removed_for_it()
    {
        ArcPopulationRaid raid = new(Settings(Profile, 3 * Cost), [Spawner("a"), Spawner("b", 500)], [Wasps(2)]);
        raid.Stand(20000);
        raid.Run(30);
        Assert.Equal((2, 2 * Cost, 1), (raid.Population.LivingArcs, raid.Population.BudgetUsed, raid.Population.ActiveSpawners));
        raid.KillAll();
        raid.Run(21);
        Assert.Equal((4, 2, 2), (raid.Arcs.All.Count, raid.Population.LivingArcs, raid.Population.ActiveSpawners));
    }

    [Fact]
    public void Arcs_the_operator_placed_take_their_share_of_the_budget()
    {
        ArcPopulationRaid raid = new(Settings(Profile, 3 * Cost), [Spawner("a")], [Wasps(2)]);
        WorldArc placed = raid.Arcs.Spawn(Arcs.Hornet, new Vector3D(0, 50000, 5000), default)!;
        Assert.NotNull(raid.Arcs.Spawn(Arcs.Hornet, new Vector3D(0, 60000, 5000), default));
        raid.Stand(20000);
        raid.Run(1);
        Assert.Equal((2, 2 * Cost), (raid.Population.LivingArcs, raid.Population.BudgetUsed));
        raid.Kill(placed);
        raid.Run(21);
        Assert.Equal((3, 3 * Cost), (raid.Population.LivingArcs, raid.Population.BudgetUsed));
    }

    [Fact]
    public void With_little_budget_left_a_group_comes_at_half_its_size_without_the_kinds_there_are_most_of()
    {
        EnemyTable mixed = Table((Arcs.Wasp.EnemyType, 1, 1), (Arcs.Wasp.EnemyType, 1, 1), (Arcs.Hornet.EnemyType, 1, 1));
        ArcPopulationRaid raid = new(Settings(Profile, 100 * Cost), [Spawner("a")], [mixed]);
        for (int index = 0; index < 90; index++)
        {
            Assert.NotNull(raid.Arcs.Spawn(Arcs.Wasp, new Vector3D(index * 1000, 50000, 5000), default));
        }

        raid.Stand(20000);
        raid.Run(2);
        ArcClass[] came = [.. raid.Arcs.All.Skip(90).Select(arc => arc.Class)];
        Assert.Equal([Arcs.Hornet, Arcs.Wasp], came);
    }

    [Fact]
    public void Spawners_that_wait_for_a_raid_event_open_when_the_raid_s_timer_passes_its_time()
    {
        ArcPopulationRaid raid = Phased();
        raid.Run(1);
        Assert.Equal((4, 1, 1000), (raid.Population.PickedSpawners, raid.Population.OpenSpawners, raid.Population.Budget));

        // The timer has not started: no time counts.
        raid.Run(900);
        Assert.Equal((1, 1), (raid.Population.OpenSpawners, raid.Arcs.All.Count));

        raid.Elapsed = 0;
        raid.Run(719);
        Assert.Equal((1, 1000), (raid.Population.OpenSpawners, raid.Population.Budget));
        raid.Run(2);
        Assert.Equal((2, 1060), (raid.Population.OpenSpawners, raid.Population.Budget));
        raid.Run(88);
        Assert.Equal(2, raid.Population.OpenSpawners);
        raid.Run(2);
        Assert.Equal((3, 3), (raid.Population.OpenSpawners, raid.Arcs.All.Count));

        // Without a known end the last wave never comes.
        raid.Run(1000);
        Assert.Equal(3, raid.Population.OpenSpawners);
        raid.SecondsLeft = 481;
        raid.Run(0.5);
        Assert.Equal(3, raid.Population.OpenSpawners);
        raid.Run(1.5);
        Assert.Equal((4, 4), (raid.Population.OpenSpawners, raid.Arcs.All.Count));
    }

    [Fact]
    public void Moving_the_timer_back_does_not_repeat_a_raid_event()
    {
        ArcPopulationRaid raid = Phased();
        (raid.Elapsed, raid.SecondsLeft) = (820, 400);
        raid.Run(3);
        Assert.Equal((4, 4, 1060), (raid.Population.OpenSpawners, raid.Arcs.All.Count, raid.Population.Budget));
        (raid.Elapsed, raid.SecondsLeft) = (0, 1800);
        raid.Run(3);
        Assert.Equal((4, 4, 1060), (raid.Population.OpenSpawners, raid.Arcs.All.Count, raid.Population.Budget));
        (raid.Elapsed, raid.SecondsLeft) = (820, 400);
        raid.Run(3);
        Assert.Equal((4, 4, 1060), (raid.Population.OpenSpawners, raid.Arcs.All.Count, raid.Population.Budget));
    }

    [Fact]
    public void Moving_the_timer_past_several_raid_events_makes_them_all_happen()
    {
        ArcPopulationRaid raid = Phased();
        (raid.Elapsed, raid.SecondsLeft) = (10, 1800);
        raid.Run(1);
        Assert.Equal(1, raid.Population.OpenSpawners);
        (raid.Elapsed, raid.SecondsLeft) = (1700, 100);
        raid.Run(Step);
        Assert.Equal((4, 1060), (raid.Population.OpenSpawners, raid.Population.Budget));
    }

    [Fact]
    public void Nothing_spawns_once_the_raid_is_over()
    {
        ArcPopulationRaid raid = new(Settings(Profile), [Spawner("a")], [Wasps(1)]) { SecondsLeft = 0 };
        raid.Stand(20000);
        raid.Run(2);
        Assert.Empty(raid.Arcs.All);
    }

    [Fact]
    public void The_same_seed_fills_the_map_the_same_way()
    {
        string first = Fill(5);
        Assert.Equal(first, Fill(5));
        Assert.NotEqual(first, Fill(6));
        return;

        static string Fill(int seed)
        {
            ArcPopulationRaid raid = new(Settings(Profile), [.. Enumerable.Range(0, 10).Select(index => Spawner(Name(index), route: true))],
                [Table((Arcs.Wasp.EnemyType, 1, 3), (Arcs.Hornet.EnemyType, 0, 1))], seed: seed);
            raid.Stand(RouteLength / 2, 10000);
            raid.Run(5);
            return string.Join(';', raid.Arcs.All.Select(arc => string.Create(CultureInfo.InvariantCulture, $"{arc.Class.Name} {arc.Spawner!.Id} {arc.Location.X:F3}")));
        }
    }

    // Spawners open from the start and after each raid event, and one that waits for an event with no known time.
    private static ArcPopulationRaid Phased()
    {
        ArcSpawnNode[] nodes =
        [
            Node("Start", spawners: ["start"]), Node("Closed", activation: "BackfillDisabled", spawners: ["closed"]),
            Node("Delayed", activation: "BackfillDisabledWithDelay", spawners: ["delayed"]), Node("Climax", activation: "SessionClimax", spawners: ["climax"]),
        ];
        ArcPopulationRaid raid = new(Settings(Profile), [Spawner("start"), Spawner("closed", 1000), Spawner("delayed", 2000), Spawner("climax", 3000)], [Wasps(1)], nodes);
        raid.Stand(20000);
        return raid;
    }

    private static string Name(int index) => index.ToString(CultureInfo.InvariantCulture);
}
