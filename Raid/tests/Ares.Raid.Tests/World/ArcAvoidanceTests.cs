using Ares.Raid.World.Collision;
using Ares.Raid.World.Enemies;
using Ares.Raid.World.Enemies.Movement;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Enemies;
using Ares.Structs.Game.Movement;
using Ares.Structs.Game.World;
using static Ares.Raid.Tests.World.ArcMeetings;

namespace Ares.Raid.Tests.World;

/// <summary>Flying ARCs that see each other in time steer around each other, smoothly, and keep their route or their fight.</summary>
public sealed class ArcAvoidanceTests
{
    private const ulong Player = 0x5151;

    // Largest change of velocity in one step of an idle ARC (cm/s): giving way takes no more than its own turns, which reach 44.
    private const double LargestChange = 45;

    [Fact]
    public void Two_that_meet_head_on_pass_each_other_smoothly_and_both_fly_on_along_their_route()
    {
        for (int seed = 0; seed < 8; seed++)
        {
            WorldArcs arcs = NewRaid(null);
            Watched left = new(Fly(arcs, new Vector3D(0, 0, 5000), seed));
            Watched right = new(Fly(arcs, new Vector3D(6000, 0, 5000), seed + 100));
            double closest = Run(arcs, 0, 240, _ =>
            {
                left.Look(arcs);
                right.Look(arcs);
            });
            Report($"seed {seed}: closest {closest:0}, change {left.Change:0} and {right.Change:0}, from {left.Least:0} to {left.Most:0} and {right.Least:0} to {right.Most:0}");
            AssertClear(arcs, closest);
            // Both flew the whole line, past each other.
            Watched[] both = [left, right];
            Assert.All(both, watched => Assert.True(watched is { Least: < 700, Most: > 5300, Change: < LargestChange }));
        }
    }

    [Fact]
    public void Two_whose_routes_cross_do_not_meet_at_the_crossing()
    {
        SplinePathPlacement across = new("Across", false) { Points = [new Vector3D(3000, -3000, 5000), new Vector3D(3000, 0, 5000), new Vector3D(3000, 3000, 5000)] };
        for (int seed = 0; seed < 8; seed++)
        {
            WorldArcs arcs = NewRaid(null);
            Watched along = new(Fly(arcs, new Vector3D(0, 0, 5000), seed));
            Watched crossing = new(Fly(arcs, new Vector3D(3000, -3000, 5000), seed + 100, route: across));
            double closest = Run(arcs, 0, 240, _ =>
            {
                along.Look(arcs);
                crossing.Look(arcs);
            });
            Report($"seed {seed}: closest {closest:0}, change {along.Change:0} and {crossing.Change:0}, from {along.Least:0} to {along.Most:0}");
            AssertClear(arcs, closest);
            Assert.True(along is { Least: < 700, Most: > 5300, Change: < LargestChange });
            Assert.True(crossing.Change < LargestChange);
        }
    }

    [Fact]
    public void An_idle_arc_flies_around_ones_that_hover_on_its_line()
    {
        for (int seed = 0; seed < 4; seed++)
        {
            WorldArcs arcs = NewRaid(null);
            Watched idle = new(Fly(arcs, new Vector3D(0, 0, 5000), seed));
            // One between home points and one on the middle one.
            foreach (double x in new[] { 1500, 3000 })
            {
                _ = arcs.Spawn(Arcs.Wasp, new Vector3D(x, 0, 5000), default);
            }

            double closest = Run(arcs, 0, 240, _ => idle.Look(arcs));
            Report($"seed {seed}: closest {closest:0}, change {idle.Change:0}, from {idle.Least:0} to {idle.Most:0}");
            AssertClear(arcs, closest);
            Assert.True(idle is { Least: < 700, Most: > 5300, Change: < LargestChange });
        }
    }

    [Fact]
    public void Six_from_one_spawner_share_their_route_without_touching_and_none_gets_stuck()
    {
        WorldArcs arcs = NewRaid(null);
        WorldArc[] group = [.. Enumerable.Range(0, 6).Select(seed => Fly(arcs, new Vector3D(3000, 0, 5000), seed))];
        Assert.True(Closest(arcs) >= Reach);
        // At first there is no room to give way, so they may brush against each other, but none is knocked off its route.
        double first = Run(arcs, 0, 120);
        Assert.All(group, arc => Assert.Null(arcs.HitFlight(arc)));
        // Each still wanders along the line in the next three minutes.
        Watched[] watched = [.. group.Select(arc => new Watched(arc))];
        double closest = Run(arcs, 120, 300, _ => Array.ForEach(watched, one => one.Look(arcs)));
        Report($"closest {first:0}, then {closest:0}, ranges {string.Join(", ", watched.Select(one => FormattableString.Invariant($"{one.Most - one.Least:0}")))}, change {watched.Max(one => one.Change):0}");
        AssertClear(arcs, closest);
        Assert.All(watched, one => Assert.True(one.Most - one.Least > 2000 && one.Change < LargestChange));
        Assert.All(group, arc => Assert.InRange(Math.Abs(arcs.Pose(arc).Location.Y), 0, 2500));
    }

    [Theory]
    [InlineData(150)]
    [InlineData(-150)]
    public void Neither_dodges_into_a_wall_beside_its_route(double side)
    {
        // The wall runs along the line, on either hand of the two.
        CollisionWorld world = side > 0 ? NewWorld(wallY: side) : NewWorld(wallY: side - 1000);
        for (int seed = 0; seed < 4; seed++)
        {
            WorldArcs arcs = NewRaid(world);
            Watched left = new(Fly(arcs, new Vector3D(0, 0, 5000), seed, collision: world));
            Watched right = new(Fly(arcs, new Vector3D(6000, 0, 5000), seed + 100, collision: world));
            double nearest = double.MaxValue;
            double closest = Run(arcs, 0, 240, _ =>
            {
                left.Look(arcs);
                right.Look(arcs);
                nearest = Math.Min(nearest, Math.Min(Math.Abs(side - arcs.Pose(left.Arc).Location.Y), Math.Abs(side - arcs.Pose(right.Arc).Location.Y)));
            });
            Report($"wall at {side:0}, seed {seed}: closest {closest:0}, nearest the wall {nearest:0}, change {left.Change:0} and {right.Change:0}");
            AssertClear(arcs, closest);
            Assert.True(nearest > Wasp.BodyRadius + 1);
            Assert.True(left.Change < LargestChange && right.Change < LargestChange);
            Assert.True(left is { Least: < 700, Most: > 5300 } && right is { Least: < 700, Most: > 5300 });
        }
    }

    [Fact]
    public void Five_that_converge_on_one_player_fight_from_their_stand_off_without_touching()
    {
        for (int seed = 0; seed < 4; seed++)
        {
            Vector3D feet = new(3000, 0, 4400);
            WorldArcs arcs = NewRaid(null, new ArcSensedPlayer(Player, feet, default, CharacterStance.Stand, false, LocoMode.Still, null));
            // Half of the seeds start in one bunch, half from both ends of the line, so that they fly at each other.
            WorldArc[] group = new WorldArc[5];
            for (int index = 0; index < group.Length; index++)
            {
                group[index] = Fly(arcs, new Vector3D(seed % 2 == 0 ? 3000 : 6000 * (index % 2), 0, 5000), (seed * 10) + index);
            }

            int engaged = 0;
            arcs.Advance(0);
            double closest = Run(arcs, 0, 60, time =>
            {
                foreach (WorldArc arc in group)
                {
                    arcs.Provoke(arc, Player, feet, time);
                }

                engaged = Math.Max(engaged, group.Count(arc => arcs.EngagedFlight(arc) is { Mode: ArcEngagedMode.Combat }));
            });
            Report($"seed {seed}: closest {closest:0}, engaged {engaged}, collisions {arcs.DamageCounts.Collisions}");
            Assert.Equal(group.Length, engaged);
            Assert.True(closest >= Reach);
            Assert.Equal(0, arcs.DamageCounts.Collisions);
            Assert.All(group, arc => Assert.InRange(Distance(arcs.Pose(arc).Location, feet), 1000, 3000));
        }
    }

    [Fact]
    public void One_that_meets_no_other_flies_exactly_as_if_it_were_alone()
    {
        Assert.Equal(Track(false), Track(true));
        return;

        static List<ArcPose> Track(bool others)
        {
            WorldArcs arcs = NewRaid(null);
            WorldArc arc = Fly(arcs, new Vector3D(3000, 0, 5000), 5);
            if (others)
            {
                // 40 m from the line, and one far below it.
                arcs.Spawn(Arcs.Wasp, new Vector3D(3000, 8000, 5000), default);
                arcs.Spawn(Arcs.Wasp, new Vector3D(3000, 0, 1000), default);
            }

            List<ArcPose> track = [];
            Run(arcs, 0, 120, _ => track.Add(arcs.Pose(arc)));
            return track;
        }
    }

    // They never touched, so none was pushed off its route.
    private static void AssertClear(WorldArcs arcs, double closest)
    {
        bool clear = closest >= Reach && arcs.All.All(arc => arcs.HitFlight(arc) is null);
        Assert.True(clear);
    }

    // What an ARC did: how far along the line it came each way, and its largest change of velocity from one step to the next.
    private sealed class Watched(WorldArc arc)
    {
        private Vector3D? _velocity;

        public WorldArc Arc { get; } = arc;

        public double Least { get; private set; } = double.MaxValue;

        public double Most { get; private set; } = double.MinValue;

        public double Change { get; private set; }

        public void Look(WorldArcs arcs)
        {
            ArcPose pose = arcs.Pose(Arc);
            (Least, Most) = (Math.Min(Least, pose.Location.X), Math.Max(Most, pose.Location.X));
            Change = Math.Max(Change, _velocity is { } before ? Distance(pose.Velocity, before) : 0);
            _velocity = pose.Velocity;
        }
    }
}
