using Ares.Common.Game.Enemies;
using Ares.Raid.World.Enemies;
using Ares.Raid.World.Enemies.Movement;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Enemies;
using Ares.Structs.Game.Movement;
using Ares.Structs.Game.Physics;

namespace Ares.Raid.Tests.World;

/// <summary>A route wasp of the raid's ARCs perceiving a scripted player and flying its engaged flight.</summary>
public sealed class ArcEngagementTests
{
    private const double Step = 0.1;
    private const ulong Player = 0x5151;

    private static ArcEngagementProfile Settings => TestGameData.Arc(Arcs.Wasp).Profile.Flight!.Engagement;

    [Fact]
    public void A_route_wasp_engages_an_approaching_player_holds_its_stand_off_shrugs_off_a_hit_then_searches_returns_and_flies_its_route()
    {
        (WorldArcs arcs, WorldArc arc, List<ArcSensedPlayer> players) = Raid();
        double time = Run(arcs, 0, 10);
        Assert.Null(arcs.EngagedFlight(arc));

        // A player walks toward it from 20 m ahead and 6 m below, then stands.
        ArcPose start = arcs.Pose(arc);
        (double ahead, double side) = (Math.Cos(start.Yaw), Math.Sin(start.Yaw));
        Vector3D feet = new(start.Location.X + (2000 * ahead), start.Location.Y + (2000 * side), start.Location.Z - 600);
        double? engagedAt = null;
        for (double end = time + 6; time < end; time += Step)
        {
            feet = new Vector3D(feet.X - (150 * Step * ahead), feet.Y - (150 * Step * side), feet.Z);
            players.Clear();
            players.Add(new ArcSensedPlayer(Player, feet, new Vector3D(-150 * ahead, -150 * side, 0), CharacterStance.Stand, false, LocoMode.Walking, null));
            arcs.Advance(time);
            engagedAt ??= arcs.EngagedFlight(arc) is null ? null : time;
        }

        Assert.NotNull(engagedAt);
        Assert.InRange(engagedAt.Value - 10, 0, 3);
        players.Clear();
        players.Add(new ArcSensedPlayer(Player, feet, default, CharacterStance.Stand, false, LocoMode.Still, null));
        time = Run(arcs, time, 15);
        ArcEngagedFlight engaged = Assert.IsType<ArcEngagedFlight>(arcs.EngagedFlight(arc));
        Assert.Equal((ArcAiState.Combat, Player), (arcs.AiState(arc).Alertness, arcs.AiState(arc).Target));
        Assert.Equal(ArcEngagedMode.Combat, engaged.Mode);
        Assert.Same(engaged.Body, arcs.HitFlight(arc));
        time = ReachStandOff(arcs, arc, time, feet);

        // A hit pushes it on its engaged flight, which brings it back to its stand-off.
        Vector3D before = arcs.Pose(arc).Location;
        Assert.True(arcs.ApplyBulletHit(arc, engaged.Body.Body.Position, new Vector3D(0, 1, 0), ForceMagnitude.Small));
        arcs.Provoke(arc, Player, feet, time);
        double pushed = 0;
        for (double end = time + 8; time < end; time += Step)
        {
            arcs.Advance(time);
            pushed = Math.Max(pushed, Distance(arcs.Pose(arc).Location, before));
        }

        Assert.InRange(pushed, 150, 3000);
        Assert.Same(engaged, arcs.EngagedFlight(arc));
        time = ReachStandOff(arcs, arc, time, feet);

        // The player goes 150 m away and stands still, out of its sight and hearing: it searches where it last knew them to
        // be, then once idle flies back to where it left its route and flies its route again.
        Vector3D gone = feet with { X = feet.X - (15000 * ahead), Y = feet.Y - (15000 * side) };
        players.Clear();
        players.Add(new ArcSensedPlayer(Player, gone, default, CharacterStance.Stand, false, LocoMode.Still, null));
        bool searched = false;
        double? handedBack = null;
        for (double end = time + 120; time < end && handedBack is null; time += Step)
        {
            arcs.Advance(time);
            searched |= engaged.Mode == ArcEngagedMode.Search;
            handedBack = arcs.EngagedFlight(arc) is null ? time : null;
        }

        Assert.True(searched, "it searched");
        Assert.NotNull(handedBack);
        Assert.Null(arcs.HitFlight(arc));
        Assert.Equal(ArcAiState.Idle, arcs.AiState(arc).Alertness);
        Vector3D back = arcs.Pose(arc).Location;
        Assert.InRange(Distance(back, start.Location), 0, 2000);
        Run(arcs, time, 20);
        Assert.Null(arcs.EngagedFlight(arc));
        Assert.True(Distance(arcs.Pose(arc).Location, back) > 1000, "it flies its route again");
        Assert.Null(arcs.Pose(arc).ThrusterForces);
    }

    [Fact]
    public void A_wasp_wrecked_while_engaged_flies_no_more_and_falls()
    {
        (WorldArcs arcs, WorldArc arc, List<ArcSensedPlayer> players) = Raid();
        double time = Run(arcs, 0, 5);
        ArcPose pose = arcs.Pose(arc);
        players.Add(new ArcSensedPlayer(Player, new Vector3D(pose.Location.X + (400 * Math.Cos(pose.Yaw)), pose.Location.Y + (400 * Math.Sin(pose.Yaw)), pose.Location.Z - 300),
            default, CharacterStance.Stand, false, LocoMode.Still, null));
        time = Run(arcs, time, 3);
        Assert.NotNull(arcs.EngagedFlight(arc));

        Assert.True(arcs.Kill(arc));
        Assert.True(arcs.IsWreck(arc));
        Assert.Null(arcs.EngagedFlight(arc));
        ArcHitFlight wreck = Assert.IsType<ArcHitFlight>(arcs.HitFlight(arc));
        Assert.False(wreck.Powered);
        double height = arcs.Pose(arc).Location.Z;
        Run(arcs, time, 3);
        Assert.Null(arcs.EngagedFlight(arc));
        Assert.True(height - arcs.Pose(arc).Location.Z > 1000, "it falls");
    }

    // The raid's ARCs perceiving the listed players, with a wasp on its route.
    private static (WorldArcs Arcs, WorldArc Arc, List<ArcSensedPlayer> Players) Raid()
    {
        List<ArcSensedPlayer> players = [];
        WorldArcs arcs = new ArcYard { Players = () => players }.Build();
        ArcSpawner spawner = TestGameData.Raid.ArcSpawners.First(item => item is { EnemyTable: "EGT_StaticWorld_WaspSingle", Routes.Count: 1 });
        WorldArc arc = arcs.Spawn(Arcs.Wasp, spawner, TestGameData.Dam.SplinePaths, TestGameData.Arc(Arcs.Wasp).Profile.Flight!, null, 5)!;
        return (arcs, arc, players);
    }

    private static double Run(WorldArcs arcs, double time, double seconds)
    {
        for (double end = time + seconds; time < end; time += Step)
        {
            arcs.Advance(time);
        }

        return time;
    }

    // Within its stand-off distance and heights of the player's feet, facing them.
    // It takes up its stand-off within a firing cycle: it hovers where it is while its gun winds up and fires, and closes in after.
    private static double ReachStandOff(WorldArcs arcs, WorldArc arc, double time, Vector3D feet)
    {
        for (double end = time + 12; time < end && Math.Abs(Horizontal(arcs.Pose(arc).Location, feet) - Settings.StandOffDistance) > 200; time += Step)
        {
            arcs.Advance(time);
        }

        AssertStandOff(arcs.Pose(arc), feet);
        return time;
    }

    private static double Horizontal(Vector3D from, Vector3D to) => Math.Sqrt(Math.Pow(from.X - to.X, 2) + Math.Pow(from.Y - to.Y, 2));

    private static void AssertStandOff(ArcPose pose, Vector3D feet)
    {
        Assert.InRange(Horizontal(pose.Location, feet), Settings.StandOffDistance - 400, Settings.StandOffDistance + 400);
        Assert.InRange(pose.Location.Z - feet.Z, Settings.MinHeight - 150, Settings.MaxHeight + 150);
        double wanted = Math.Atan2(feet.Y - pose.Location.Y, feet.X - pose.Location.X);
        Assert.InRange(Math.Abs(Math.IEEERemainder(pose.Yaw - wanted, 2 * Math.PI)) * 180 / Math.PI, 0, 15);
    }

    private static double Distance(Vector3D a, Vector3D b) => Math.Sqrt(Math.Pow(a.X - b.X, 2) + Math.Pow(a.Y - b.Y, 2) + Math.Pow(a.Z - b.Z, 2));
}
