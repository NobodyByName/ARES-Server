using Ares.Common.Game.Enemies;
using Ares.Raid.World.Collision;
using Ares.Raid.World.Enemies;
using Ares.Raid.World.Enemies.Movement;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Enemies;
using static Ares.Raid.Tests.World.ArcMeetings;

namespace Ares.Raid.Tests.World;

/// <summary>ARCs that collide after all: they push each other apart by their masses and never fly through one another.</summary>
public sealed class ArcContactTests
{
    // An ARC's pose runs up to a step behind its body, so two poses can look this much closer than the bodies are (cm).
    private const double PoseLag = 15;

    private static readonly CollisionWorld s_floor = NewWorld();

    [Fact]
    public void Two_idle_arcs_that_do_not_give_way_bump_instead_of_passing_through_each_other_and_get_past()
    {
        for (int seed = 0; seed < 6; seed++)
        {
            WorldArcs arcs = NewRaid(null);
            WorldArc[] pair = [Fly(arcs, new Vector3D(0, 0, 5000), seed, Blind), Fly(arcs, new Vector3D(6000, 0, 5000), seed + 100, Blind)];
            double[] least = [double.MaxValue, double.MaxValue];
            double[] most = [0, 0];
            double closest = Run(arcs, 0, 400, _ =>
            {
                for (int i = 0; i < 2; i++)
                {
                    double x = arcs.Pose(pair[i]).Location.X;
                    (least[i], most[i]) = (Math.Min(least[i], x), Math.Max(most[i], x));
                }
            });
            Report($"seed {seed}: closest {closest:0}, from {least[0]:0} to {most[0]:0} and {least[1]:0} to {most[1]:0}");
            Assert.InRange(closest, Reach - PoseLag, Reach + 50);
            // Neither blocks the other's route for good, and idle ones take no damage.
            Assert.All(least, x => Assert.True(x < 700));
            Assert.All(most, x => Assert.True(x > 5300));
            Assert.Equal(0, arcs.DamageCounts.Collisions);
        }
    }

    [Fact]
    public void Arcs_placed_on_the_same_spot_stand_beside_each_other_clear_of_the_map()
    {
        WorldArcs arcs = NewRaid(NewWorld(wallX: 0));
        // 80 cm in front of the wall there is no room on the wall's side.
        Vector3D spot = new(-80, 0, 1000);
        WorldArc[] placed = [.. Enumerable.Range(0, 30).Select(_ => arcs.Spawn(Arcs.Wasp, spot, default)!)];
        Assert.Equal(spot, placed[0].Location);
        Assert.True(Closest(arcs) >= Reach);
        Assert.All(placed, arc => Assert.True(arc.Location.X <= -Wasp.BodyRadius));
        Run(arcs, 0, 2);
        // None had to be pushed.
        Assert.All(placed, arc => Assert.Null(arcs.HitFlight(arc)));

        // One 50 m away from the others keeps the place asked for.
        Vector3D away = new(-5000, 0, 1000);
        Assert.Equal(away, arcs.Spawn(Arcs.Wasp, away, default)!.Location);
    }

    [Fact]
    public void An_arc_thrown_into_a_hovering_one_pushes_it_on_and_is_stopped()
    {
        WorldArcs arcs = NewRaid(s_floor);
        WorldArc thrown = Place(arcs, 0);
        WorldArc hovering = Place(arcs, 500);
        arcs.Advance(0);
        Throw(arcs, thrown, new Vector3D(1, 0, 0));
        double speed = 0;
        double farthest = 0;
        double closest = Run(arcs, 0, 1.5, _ =>
        {
            speed = Math.Max(speed, arcs.Pose(hovering).Velocity.X);
            farthest = Math.Max(farthest, arcs.Pose(hovering).Location.X);
        });
        Report($"pushed at {speed:0} to {farthest:0}, closest {closest:0}, then at {arcs.Pose(thrown).Location.X:0} and {arcs.Pose(hovering).Location.X:0}");
        Assert.InRange(closest, Reach - PoseLag, Reach + 50);
        Assert.InRange(speed, 200, 5000);
        Assert.True(farthest > 550);
        // Later both hover apart and still.
        Run(arcs, 1.5, 15);
        Assert.All(arcs.All, arc => Assert.InRange(Speed(arcs.Pose(arc)), 0, 60));
        Assert.True(Closest(arcs) >= Reach - PoseLag);
    }

    [Fact]
    public void The_heavier_of_two_arcs_is_pushed_less()
    {
        double light = Push(Blind);
        double heavy = Push(Blind with { Physics = Wasp.Physics with { Mass = 3 * Wasp.Physics.Mass } });
        Report($"a light one is pushed at {light:0}, one three times as heavy at {heavy:0}");
        // By momentum, 1/(1 + 3) of the speed against 1/(1 + 1).
        Assert.InRange(heavy / light, 0.45, 0.55);
        return;

        static double Push(ArcMovementProfile struck)
        {
            WorldArcs arcs = NewRaid(null);
            WorldArc target = Fly(arcs, new Vector3D(0, 0, 5000), 1, struck);
            arcs.Advance(0);
            Vector3D at = arcs.Pose(target).Location;
            WorldArc thrown = arcs.Spawn(Arcs.Wasp, at with { Y = at.Y - 300 }, default)!;
            Throw(arcs, thrown, new Vector3D(0, 1, 0));
            // The push is the one jump of its speed.
            double push = 0;
            double before = arcs.Pose(target).Velocity.Y;
            Run(arcs, 0, 0.5, _ =>
            {
                double speed = arcs.Pose(target).Velocity.Y;
                push = Math.Max(push, speed - before);
                before = speed;
            });
            return push;
        }
    }

    [Fact]
    public void An_idle_arc_knocked_off_its_route_takes_no_damage_and_flies_its_route_again()
    {
        WorldArcs arcs = NewRaid(null);
        WorldArc idle = Fly(arcs, new Vector3D(3000, 0, 5000), 3);
        arcs.Advance(0);
        Vector3D at = arcs.Pose(idle).Location;
        // Thrown at it from too close and too fast to give way to.
        WorldArc thrown = arcs.Spawn(Arcs.Wasp, at with { Y = at.Y - 300 }, default)!;
        Throw(arcs, thrown, new Vector3D(0, 1, 0));
        bool knocked = false;
        Run(arcs, 0, 3, _ => knocked |= arcs.HitFlight(idle) is not null);
        Assert.True(knocked);
        ArcHealth health = arcs.Health(idle)!;
        Assert.Equal(health.Model.Parts[health.Model.FramePartId].MaxHealth, health.FrameHealth);
        // The one that was shot into it was not idle: it takes the collision's damage, once.
        Assert.True(arcs.Health(thrown)!.FrameHealth < health.FrameHealth);
        Assert.Equal(1, arcs.DamageCounts.Collisions);
        Assert.Contains(arcs.DamageEvents, entry => entry.Entry.Contains($"collision with arc #{idle.Index} wasp", StringComparison.Ordinal));

        Run(arcs, 3, 60);
        Assert.Null(arcs.HitFlight(idle));
        Assert.InRange(Math.Abs(arcs.Pose(idle).Location.Y), 0, 2500);
        double from = arcs.Pose(idle).Location.X;
        double farthest = 0;
        Run(arcs, 60, 120, _ => farthest = Math.Max(farthest, Math.Abs(arcs.Pose(idle).Location.X - from)));
        Assert.True(farthest > 1000);
    }

    [Fact]
    public void A_wreck_that_falls_on_a_hovering_arc_knocks_it_down_and_slides_off_to_rest_on_the_ground()
    {
        WorldArcs arcs = NewRaid(s_floor);
        WorldArc below = arcs.Spawn(Arcs.Wasp, new Vector3D(0, 0, 600), default)!;
        WorldArc wreck = arcs.Spawn(Arcs.Wasp, new Vector3D(0, 0, 1400), default)!;
        arcs.Advance(0);
        Kill(arcs, wreck);
        double lowest = double.MaxValue;
        double closest = Run(arcs, 0, 20, _ => lowest = Math.Min(lowest, arcs.Pose(below).Location.Z));
        Report($"closest {closest:0}, pushed down to {lowest:0}, wreck at {arcs.Pose(wreck).Location}");
        Assert.InRange(closest, Reach - (2 * PoseLag), Reach + 50);
        Assert.True(lowest < 550);
        Assert.True(arcs.HitFlight(wreck)!.Asleep);
        Assert.InRange(arcs.Pose(wreck).Location.Z, 0, 100);
        Assert.False(arcs.IsWreck(below));
        Assert.True(Closest(arcs) >= Reach - PoseLag);
    }

    [Fact]
    public void Wrecks_that_fall_on_each_other_come_to_rest_side_by_side()
    {
        WorldArcs arcs = NewRaid(s_floor);
        WorldArc[] wrecks = [.. Enumerable.Range(0, 4).Select(index => arcs.Spawn(Arcs.Wasp, new Vector3D(0, 0, 500 + (400 * index)), default)!)];
        arcs.Advance(0);
        foreach (WorldArc wreck in wrecks)
        {
            Kill(arcs, wreck);
        }

        Run(arcs, 0, 40);
        Report($"wrecks at {string.Join(", ", wrecks.Select(wreck => arcs.Pose(wreck).Location))}");
        Assert.All(wrecks, wreck => Assert.True(arcs.HitFlight(wreck)!.Asleep));
        Assert.All(wrecks, wreck => Assert.InRange(arcs.Pose(wreck).Location.Z, 0, 250));
        Assert.True(Closest(arcs) >= Reach - PoseLag);
    }

    [Fact]
    public void An_arc_with_its_back_to_a_wall_is_not_pushed_into_it()
    {
        WorldArcs arcs = NewRaid(NewWorld(wallX: 0));
        WorldArc backed = Place(arcs, -65);
        WorldArc thrown = Place(arcs, -600);
        arcs.Advance(0);
        Throw(arcs, thrown, new Vector3D(1, 0, 0));
        double deepest = double.MinValue;
        double closest = Run(arcs, 0, 4, _ => deepest = Math.Max(deepest, Math.Max(arcs.HitFlight(backed)?.Body.Position.X ?? -65, arcs.HitFlight(thrown)!.Body.Position.X)));
        Report($"closest {closest:0}, deepest {deepest:0}");
        Assert.True(deepest <= -Wasp.BodyRadius + 0.5);
        Assert.InRange(closest, Reach - PoseLag, Reach + 50);
    }

    [Theory]
    [InlineData(0.1)]
    [InlineData(0.5)]
    [InlineData(1.0)]
    public void A_slow_tick_lets_no_arc_fly_through_another(double tick)
    {
        WorldArcs arcs = NewRaid(null);
        WorldArc thrown = Place(arcs, 0);
        WorldArc hovering = Place(arcs, 400);
        arcs.Advance(0);
        Throw(arcs, thrown, new Vector3D(1, 0, 0));
        for (double time = tick; time <= 3; time += tick)
        {
            arcs.Advance(time);
            Assert.True(arcs.Pose(thrown).Location.X < arcs.Pose(hovering).Location.X);
            Assert.True(Closest(arcs) >= Reach - PoseLag);
        }

        Assert.NotNull(arcs.HitFlight(hovering));
    }

    [Fact]
    public void The_same_raid_flies_the_same_way_again()
    {
        Assert.Equal(Fingerprint(), Fingerprint());
        return;

        static List<Vector3D> Fingerprint()
        {
            WorldArcs arcs = NewRaid(s_floor);
            WorldArc[] group = [.. Enumerable.Range(0, 6).Select(seed => Fly(arcs, new Vector3D(3000, 0, 5000), seed))];
            List<Vector3D> track = [];
            for (int tick = 0; tick < 1800; tick++)
            {
                arcs.Advance(tick * Step);
                if (tick == 600)
                {
                    Throw(arcs, group[0], new Vector3D(1, 0, 0));
                }

                track.AddRange(group.Select(arc => arcs.Pose(arc).Location));
            }

            return track;
        }
    }

    [Fact]
    public void Advancing_again_to_the_same_time_changes_nothing()
    {
        WorldArcs arcs = NewRaid(s_floor);
        WorldArc thrown = Place(arcs, 0);
        WorldArc hovering = Place(arcs, 300);
        arcs.Advance(0);
        Throw(arcs, thrown, new Vector3D(1, 0, 0));
        for (int tick = 1; tick < 60; tick++)
        {
            arcs.Advance(tick * Step);
            (ArcPose, ArcPose, int) before = (arcs.Pose(thrown), arcs.Pose(hovering), arcs.DamageCounts.Collisions);
            arcs.Advance(tick * Step);
            Assert.Equal(before, (arcs.Pose(thrown), arcs.Pose(hovering), arcs.DamageCounts.Collisions));
        }
    }
}
