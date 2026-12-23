using System.Diagnostics;
using System.Globalization;
using System.Numerics;
using Ares.Common.Game.Enemies;
using Ares.Common.GameData;
using Ares.Common.Testing;
using Ares.Raid.World;
using Ares.Raid.World.Actors;
using Ares.Raid.World.Collision;
using Ares.Raid.World.Navigation;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Collision;
using Ares.Structs.Game.Enemies;

namespace Ares.Raid.Tests.World;

/// <summary>Where an ARC that walks on its legs goes, on made-up ground and at the Leaper's spawners on the Dam.</summary>
public sealed class ArcWalkingTests
{
    private const double Step = 1.0 / 30;

    // Ways walked from each spawner, and how long they are at least and at most, in centimetres.
    private const int WaysPerSpawner = 5;
    private const double ShortestWay = 2000;
    private const double LongestWay = 20000;

    // How far a standing foot may be above or in the ground, in centimetres. On the edge of a rock or where its leg just
    // does not reach, one may be a little farther off for a moment, until it steps again.
    private const double FootRoom = 15;
    private const double MostFootRoom = 25;
    private const double MostOffShare = 0.001;

    private static readonly ArcPerception s_calm = new(ArcAiState.Idle, 0, null, false, null, double.NegativeInfinity, null, false);

    private static ArcWalkingProfile Profile => (ArcWalkingProfile)ShippedContent.Value.ArcGround[Arcs.Leaper];

    [Fact]
    public void Idle_it_walks_its_route_to_and_fro_without_stopping()
    {
        ArcHomePoints route = Line(new Vector3D(0, 0, 0), new Vector3D(6000, 0, 0));
        ArcWalking walker = new(Profile, WalkerShape.Walker, new Vector3D(3000, 0, 145), 0, null, null, route, 1);
        List<double> places = [];
        for (int step = 1; step < 30 * 90; step++)
        {
            walker.Advance(step * Step, s_calm, false);
            places.Add(walker.Pose.Location.X);
            Assert.InRange(walker.Pose.Location.Y, -400, 400);
        }

        // It may overshoot the end by less than the distance it looks ahead, before it turns back.
        Assert.InRange(places.Min(), -200, 400);
        Assert.InRange(places.Max(), 5600, 6200);
        Assert.False(walker.Settled);
    }

    [Fact]
    public void Round_a_closed_route_it_goes_on_and_on()
    {
        Vector3D[] round = [new(0, 0, 0), new(4000, 0, 0), new(4000, 4000, 0), new(0, 4000, 0)];
        ArcHomePoints route = ArcRoutes.HomePoints(Spawner(), new Structs.Game.World.SplinePathPlacement("Round", true) { Points = [.. round] }, 300);
        ArcWalking walker = new(Profile, WalkerShape.Walker, new Vector3D(0, 0, 145), 0, null, null, route, 1);
        double turned = 0;
        double before = 0;
        for (int step = 1; step < 30 * 120; step++)
        {
            walker.Advance(step * Step, s_calm, false);
            Vector3D at = walker.Pose.Location;
            double around = Math.Atan2(at.Y - 2000, at.X - 2000);
            turned += step == 1 ? 0 : Math.IEEERemainder(around - before, 2 * Math.PI);
            before = around;
        }

        Assert.InRange(Math.Abs(turned) / (2 * Math.PI), 1.7, 3);
    }

    [Fact]
    public void When_no_player_is_near_it_comes_to_rest_and_walks_on_later()
    {
        ArcWalking walker = new(Profile, WalkerShape.Walker, new Vector3D(3000, 0, 145), 0, null, null, Line(default, new Vector3D(20000, 0, 0)), 1);
        Advance(walker, 0, 10, s_calm);
        Assert.False(walker.Settled);

        walker.Settles = true;
        Advance(walker, 10, 16, s_calm);
        Assert.True(walker.Settled);
        double rested = walker.Pose.Location.X;

        walker.Settles = false;
        walker.Wake(500);
        Advance(walker, 500, 510, s_calm);
        Assert.InRange(Math.Abs(walker.Pose.Location.X - rested), 1500, 3100);
    }

    [Fact]
    public void In_combat_it_runs_to_its_target_and_faces_it_and_holds_still_when_told()
    {
        ArcWalking walker = new(Profile, WalkerShape.Walker, new Vector3D(0, 0, 145), 0, null, null, null, 1);
        Vector3D target = new(6000, 3000, 0);
        ArcPerception fight = new(ArcAiState.Combat, 7, target, true, target, 0, null, false);
        double fastest = 0;
        for (int step = 1; step < 30 * 15; step++)
        {
            walker.Advance(step * Step, fight, false);
            fastest = Math.Max(fastest, ArcRoutes.Distance(default, walker.Pose.Velocity));
        }

        Assert.InRange(fastest, 600, 830);
        Assert.InRange(ArcRoutes.Distance(walker.Pose.Location with { Z = 0 }, target), 150, 300);

        Vector3D moved = new(-6000, 0, 0);
        Vector3D held = walker.Pose.Location;
        for (int step = 30 * 15; step < 30 * 25; step++)
        {
            walker.Advance(step * Step, fight with { TargetLocation = moved, LastKnownLocation = moved }, true);
        }

        Assert.InRange(ArcRoutes.Distance(walker.Pose.Location, held), 0, 250);
        Double3 way = (Double3.From(moved) - Double3.From(walker.Pose.Location)) with { Z = 0 };
        Assert.InRange(Double3.Dot(walker.Stride.Ahead, way.Normalized()), 0.99, 1);
    }

    [Fact]
    public void It_shows_both_parts_of_each_leg_where_they_are()
    {
        ArcWalking walker = new(Profile, WalkerShape.Walker, new Vector3D(0, 0, 145), 0.5, null, null, null, 1);

        ArcPartPose[] shown = Shown(walker);

        Assert.Equal([20, 23, 31, 34, 42, 45, 53, 56], shown.Select(part => part.PartId));
        for (int leg = 0; leg < 4; leg++)
        {
            Assert.InRange(ArcRoutes.Distance(shown[2 * leg].Location, walker.Stride.Poses[leg].Hip.ToVector3D()), 0, 1);
            Assert.InRange(ArcRoutes.Distance(shown[(2 * leg) + 1].Location, walker.Stride.Poses[leg].Knee.ToVector3D()), 0, 1);
        }
    }

    [Fact]
    public void A_leg_that_breaks_falls_off_and_lies_on_the_ground_while_it_limps_on_until_it_dies()
    {
        ArcWalking walker = new(Profile, WalkerShape.Walker, new Vector3D(0, 0, 145), 0, null, null, Line(default, new Vector3D(20000, 0, 0)), 1);
        Advance(walker, 0, 5, s_calm);
        walker.Broke(part => part != 23);
        Assert.False(walker.Settled);
        Advance(walker, 5, 15, s_calm);

        ArcPartPose[] legs = Shown(walker);
        Assert.Equal([20, 23, 31, 34, 42, 45, 53, 56], legs.Select(part => part.PartId));
        Vector3D dropped = legs[1].Location;
        Assert.InRange(dropped.Z, 0, 40);
        Assert.InRange(ArcRoutes.Distance(walker.Pose.Location, dropped), 800, 3000);
        Assert.InRange(ArcRoutes.Distance(legs[0].Location, walker.Stride.Poses[0].Hip.ToVector3D()), 0, 1);

        walker.Broke(part => part is not (20 or 23));
        walker.Die(100);
        Assert.False(walker.AtRest);
        Advance(walker, 100, 110, s_calm);

        Assert.True(walker.AtRest);
        Assert.True(walker.Settled);
        legs = Shown(walker);
        Assert.Equal(dropped, legs[1].Location);
        Assert.InRange(legs[0].Location.Z, 0, 40);
        Assert.InRange(walker.Pose.Location.Z, 55, 65);
        Assert.Equal(default, walker.Pose.Velocity);
    }

    [RealDataTheory]
    [InlineData(ArcAiState.Alert)]
    [InlineData(ArcAiState.Combat)]
    public void On_the_dam_it_arrives_wherever_it_goes_with_its_feet_on_the_ground(int alertness)
    {
        (ArcWalker leaper, CollisionWorld world, GroundNavigation paths, RaidGameData game) = Dam();
        List<string> report = [];
        List<string> wrong = [];
        Random random = new(1);
        foreach (ArcSpawner spawner in Spawners(game))
        {
            Structs.Game.World.SplinePathPlacement route = game.Map.SplinePaths.First(path => path.Name == spawner.Routes[0]);
            Vector3D[] stops = [.. route.Points.Select(point => paths.Nearest(point, 2500)).OfType<Vector3D>()];
            Vector3D from = paths.Nearest(spawner.Location, 2500) ?? stops[0];
            for (int way = 0, tries = 0; way < WaysPerSpawner && tries < 60; tries++)
            {
                Vector3D to = stops[random.Next(stops.Length)];
                double length = Length(from, paths.Find(from, to));
                if (length is < ShortestWay or > LongestWay)
                {
                    from = stops[random.Next(stops.Length)];
                    continue;
                }

                way++;
                Walk walk = Go(leaper, world, paths, from, to, alertness, 20 + (length / 60));
                Walk again = Go(leaper, world, paths, from, to, alertness, 20 + (length / 60));
                string line = string.Create(CultureInfo.InvariantCulture, $"{spawner.Label} {way}: {length / 100:f0} m, {(walk.Arrived ? "arrived" : "NOT arrived")} in {walk.Seconds:f0} s at {length / walk.Seconds:f0} cm/s, ")
                    + string.Create(CultureInfo.InvariantCulture, $"feet {walk.Lowest:f0} to {walk.Highest:f0} cm off the ground ({walk.OffShare:p2} of them beyond {FootRoom}), out of reach {walk.OutOfReach:p2}, tilt {walk.Tilt:f0}, trunk {walk.Trunk:f0} cm, {walk.Microseconds:f0} us a step");
                report.Add(line);
                if (!walk.Arrived || walk.OffShare > MostOffShare || walk.Lowest < -MostFootRoom || walk.Highest > MostFootRoom || walk.At != again.At)
                {
                    wrong.Add(line);
                }

                from = to;
            }
        }

        Report(alertness.ToString(CultureInfo.InvariantCulture), report);

        Assert.Equal(4 * WaysPerSpawner, report.Count);
        Assert.True(wrong.Count == 0, string.Join('\n', wrong));
    }

    [RealDataFact]
    public void Idle_on_the_dam_it_walks_the_routes_of_its_spawners()
    {
        (ArcWalker leaper, CollisionWorld world, GroundNavigation paths, RaidGameData game) = Dam();
        List<string> wrong = [];
        List<string> lines = [];
        foreach (ArcSpawner spawner in Spawners(game))
        {
            Structs.Game.World.SplinePathPlacement placement = game.Map.SplinePaths.First(path => path.Name == spawner.Routes[0]);
            ArcHomePoints route = ArcRoutes.HomePoints(spawner, placement, 300);
            ArcWalking walker = new(Profile, leaper, spawner.Location with { Z = spawner.Location.Z + Profile.Height }, 0, world, paths, route, 1);
            HashSet<int> visited = [];
            double walked = 0;
            Vector3D before = walker.Pose.Location;
            double moved = ArcRoutes.Distance(before with { Z = spawner.Location.Z }, spawner.Location);
            const int Minutes = 5;
            for (int step = 1; step < 30 * 60 * Minutes; step++)
            {
                walker.Advance(step * Step, s_calm, false);
                Vector3D at = walker.Pose.Location;
                walked += ArcRoutes.Distance(at, before);
                before = at;
                int nearest = route.Nearest(at);
                if (ArcRoutes.Distance(route.Points[nearest] with { Z = at.Z }, at) < 1500)
                {
                    visited.Add(nearest);
                }
            }

            double most = Math.Min(route.Length, 60 * Minutes * Profile.IdleSpeed);
            string line = string.Create(CultureInfo.InvariantCulture, $"{spawner.Label}: started {moved / 100:f0} m from its spawner, walked {walked / 100:f0} m and saw {visited.Count * 3} m of its route's {route.Length / 100:f0}");
            lines.Add(line);
            if (walked < 60 * Minutes * 150 || visited.Count * 300 < most * 0.5)
            {
                wrong.Add(line);
            }
        }

        Report("routes", lines);
        Assert.True(wrong.Count == 0, string.Join('\n', wrong));
    }

    // What the walks were like, for who asks for it.
    private static void Report(string name, IReadOnlyList<string> lines)
    {
        if (Environment.GetEnvironmentVariable("ARES_WALK_REPORT") is { Length: > 0 } file)
        {
            File.WriteAllLines(file + name, lines);
        }
    }

    private static (ArcWalker Leaper, CollisionWorld World, GroundNavigation Paths, RaidGameData Game) Dam()
    {
        RaidGameData game = TestGameData.Raid;
        if (!game.ArcGround.ContainsKey(Arcs.Leaper))
        {
            Assert.Skip("The game data was extracted before it had walkers");
        }

        CollisionWorld world = new ScriptedPlayer(gameData: game, collision: MapCollisionLoader.Load(RealGameData.Directory, game.Map.WorldName, out string? problem)
            ?? throw new InvalidOperationException(problem)).Raid.Collision!;
        return (game.Data.ArcWalkers.ByClass[Arcs.Leaper.Class.Class], world, new GroundNavigation(game.GroundMeshes[GroundAgents.Medium]), game);
    }

    // The Leaper's spawners in a regular raid.
    private static IEnumerable<ArcSpawner> Spawners(RaidGameData game) => game.ArcSpawners.Where(spawner =>
        spawner.Routes.Count > 0 && Array.Exists(["HydroDomes_Bullcrab", "RedLake_Bullcrab", "PrimaryFacility_Bullcrab", "Research_Bullcrab"], name => spawner.Label.EndsWith(name, StringComparison.Ordinal)));

    private static Walk Go(ArcWalker leaper, CollisionWorld world, GroundNavigation paths, Vector3D start, Vector3D to, int alertness, double seconds)
    {
        ArcWalking walker = new(Profile, leaper, start with { Z = start.Z + Profile.Height }, 0, world, paths, null, 1);
        ArcPerception heard = new(alertness, 7, null, false, to, 0, null, false);
        (double lowest, double highest, double tilt, double trunk, int stood, int off, int unreached, int feet) = (0, 0, 0, double.PositiveInfinity, 0, 0, 0, 0);
        Stopwatch watch = new();
        double now = 0;
        bool arrived = false;
        while (now < seconds && !arrived)
        {
            now += Step;
            watch.Start();
            walker.Advance(now, heard, false);
            watch.Stop();
            ArcStride body = walker.Stride;
            tilt = Math.Max(tilt, Math.Acos(Math.Clamp(ArcHoverMath.Rotate(body.Turn, ArcHoverMath.Up).Z, -1, 1)) * 180 / Math.PI);
            trunk = Math.Min(trunk, body.Location.Z - (Down(world, body.Location, 200) ?? double.NegativeInfinity));
            for (int leg = 0; leg < body.Poses.Count; leg++)
            {
                Double3 foot = body.Poses[leg].Foot;
                feet++;
                unreached += body.Misses(leg) > FootRoom ? 1 : 0;
                if (!body.Stands(leg))
                {
                    continue;
                }

                stood++;
                double above = foot.Z - (Down(world, foot, 60) ?? double.NegativeInfinity);
                (lowest, highest) = (Math.Min(lowest, above), Math.Max(highest, above));
                off += Math.Abs(above) > FootRoom ? 1 : 0;
            }

            arrived = Math.Sqrt(Math.Pow(body.Location.X - to.X, 2) + Math.Pow(body.Location.Y - to.Y, 2)) <= Profile.StopDistance + 50;
        }

        return new Walk(arrived, now, lowest, highest, (double)off / Math.Max(1, stood), (double)unreached / feet, tilt, trunk, watch.Elapsed.TotalMicroseconds / (now / Step), walker.Pose.Location);
    }

    private static double? Down(CollisionWorld world, Double3 place, double above) =>
        world.Raycast(new Vector3D(place.X, place.Y, place.Z + above), -Vector3.UnitZ, 1000, GameCollisionChannels.Minion, CollisionComplexity.Simple)?.Point.Z;

    private static double Length(Vector3D from, IReadOnlyList<Vector3D> corners)
    {
        double length = 0;
        foreach (Vector3D corner in corners)
        {
            (length, from) = (length + ArcRoutes.Distance(from, corner), corner);
        }

        return length;
    }

    // The parts of its legs as clients read them.
    private static ArcPartPose[] Shown(ArcWalking walker) =>
        [.. ArcPartPoses.FromValue(Ares.Structs.Game.Pendulum.PendulumCodec.Default.Value(ArcPartPoses.DescriptorId, walker.PartPoses()!)).Parts];

    private static void Advance(ArcWalking walker, double from, double to, ArcPerception perception)
    {
        for (int step = (int)(from / Step) + 1; step <= to / Step; step++)
        {
            walker.Advance(step * Step, perception, false);
        }
    }

    private static ArcSpawner Spawner() => new("1", "Spawner", "", default, 0, "", [], [], 0, 0);

    private static ArcHomePoints Line(Vector3D from, Vector3D to) =>
        ArcRoutes.HomePoints(Spawner(), new Structs.Game.World.SplinePathPlacement("Line", false) { Points = [from, to] }, 300);

    private readonly record struct Walk(bool Arrived, double Seconds, double Lowest, double Highest, double OffShare, double OutOfReach, double Tilt, double Trunk, double Microseconds, Vector3D At);
}
