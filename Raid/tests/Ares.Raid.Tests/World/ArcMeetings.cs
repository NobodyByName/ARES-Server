using System.Numerics;
using Ares.Common.Game.Enemies;
using Ares.Common.Maps;
using Ares.Common.Testing;
using Ares.Raid.Tests.World.Collision;
using Ares.Raid.World.Actors;
using Ares.Raid.World.Collision;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Collision;
using Ares.Structs.Game.Enemies;
using Ares.Structs.Game.Physics;
using Ares.Structs.Game.World;

namespace Ares.Raid.Tests.World;

/// <summary>Raids in which ARCs meet each other, for the tests of how they give way and collide.</summary>
internal static class ArcMeetings
{
    public const double Step = 1.0 / 30;

    // A 60 m line at 50 m height along the X axis.
    private static readonly SplinePathPlacement s_line = new("Line", false) { Points = [new Vector3D(0, 0, 5000), new Vector3D(3000, 0, 5000), new Vector3D(6000, 0, 5000)] };

    public static ArcMovementProfile Wasp => ShippedContent.Value.ArcMovement[Arcs.Wasp];

    /// <summary>A Wasp that never gives way, so that it only collides.</summary>
    public static ArcMovementProfile Blind => Wasp with { Contact = Wasp.Contact with { AvoidRadius = 0 } };

    /// <summary>How close two Wasps can come, in centimetres.</summary>
    public static double Reach => 2 * Wasp.Contact.Radius;

    public static WorldArcs NewRaid(CollisionWorld? collision, params ArcSensedPlayer[] players)
    {
        ScriptedPlayer session = new();
        return new WorldArcs(session.Raid.State.Replication, session.Raid.Imports, ShippedContent.Value.ArcMovement, collision, TestGameData.Raid.ArcDamage, 0, TestGameData.Raid.ArcAwareness)
        {
            Players = () => players,
            GroundData = new ArcGroundData(TestGameData.Raid.ArcGround, null) { Walkers = TestGameData.Data.ArcWalkers.ByClass },
        };
    }

    /// <summary>An ARC on its idle movement along a route, from the home point nearest a place; without one along a 60 m line on the X axis at 50 m height.</summary>
    public static WorldArc Fly(WorldArcs arcs, Vector3D near, int seed, ArcMovementProfile? profile = null, CollisionWorld? collision = null, SplinePathPlacement? route = null)
    {
        SplinePathPlacement path = route ?? s_line;
        ArcSpawner spawner = new("Spawner", "Spawner", "BP_SplineStaticSpawner_AirSmall", near, 0, "EGT_StaticWorld_WaspSingle", ["DA_EnemyType_LightDrone_02"], [path.Name], 1000, 2000);
        return arcs.Spawn(Arcs.Wasp, spawner, [path], profile ?? Wasp, collision, seed)!;
    }

    /// <summary>An ARC placed by hand 10 m up.</summary>
    public static WorldArc Place(WorldArcs arcs, double x) => arcs.Spawn(Arcs.Wasp, new Vector3D(x, 0, 1000), default)!;

    /// <summary>Shoots an ARC through its middle.</summary>
    public static void Throw(WorldArcs arcs, WorldArc arc, Vector3D direction) =>
        Assert.True(arcs.ApplyBulletHit(arc, arcs.HitFlight(arc)?.Body.Position ?? arcs.Pose(arc).Location, direction, ForceMagnitude.Small));

    public static void Kill(WorldArcs arcs, WorldArc arc)
    {
        ArcDamageModel model = arcs.Health(arc)!.Model;
        Assert.NotNull(arcs.Break(arc, model.Parts[model.FramePartId].Bone));
        Assert.True(arcs.IsWreck(arc));
    }

    /// <summary>Advances at the raid's rate and returns how close two ARCs came.</summary>
    public static double Run(WorldArcs arcs, double from, double to, Action<double>? each = null)
    {
        double closest = double.MaxValue;
        for (int tick = (int)Math.Round(from / Step) + 1; tick * Step <= to; tick++)
        {
            arcs.Advance(tick * Step);
            closest = Math.Min(closest, Closest(arcs));
            each?.Invoke(tick * Step);
        }

        return closest;
    }

    public static double Closest(WorldArcs arcs)
    {
        double closest = double.MaxValue;
        Vector3D[] at = [.. arcs.All.Select(arc => arcs.Pose(arc).Location)];
        for (int i = 0; i < at.Length; i++)
        {
            for (int j = i + 1; j < at.Length; j++)
            {
                closest = Math.Min(closest, Distance(at[i], at[j]));
            }
        }

        return closest;
    }

    /// <summary>A floor at height 0 and, with the wall, one from a place on along the X axis or the Y axis.</summary>
    public static CollisionWorld NewWorld(double? wallX = null, double? wallY = null)
    {
        MapCollisionBuilder builder = SyntheticMaps.Builder();
        int cell = builder.AddCell("/Game/Cell", []);
        PlacementFlags blocks = CollisionChannelMask.Of(GameCollisionChannels.Minion);
        builder.AddPlacement(builder.AddBody(SyntheticMaps.Body("floor", boxes: [SyntheticMaps.Box(new Vector3(100000, 100000, 10))])), cell, SyntheticMaps.At(0, 0, -10), blocks);
        if (wallX is { } x)
        {
            builder.AddPlacement(builder.AddBody(SyntheticMaps.Body("wall", boxes: [SyntheticMaps.Box(new Vector3(500, 20000, 10000))])), cell, SyntheticMaps.At(x + 500, 0, 10000), blocks);
        }

        if (wallY is { } y)
        {
            builder.AddPlacement(builder.AddBody(SyntheticMaps.Body("side", boxes: [SyntheticMaps.Box(new Vector3(20000, 500, 10000))])), cell, SyntheticMaps.At(0, y + 500, 10000), blocks);
        }

        return new CollisionWorld(builder.Build());
    }

    public static double Speed(ArcPose pose) => Distance(pose.Velocity, default);

    public static double Distance(Vector3D a, Vector3D b) => Math.Sqrt(Math.Pow(a.X - b.X, 2) + Math.Pow(a.Y - b.Y, 2) + Math.Pow(a.Z - b.Z, 2));

    public static void Report(FormattableString text) => TestContext.Current.TestOutputHelper?.WriteLine(FormattableString.Invariant(text));
}
