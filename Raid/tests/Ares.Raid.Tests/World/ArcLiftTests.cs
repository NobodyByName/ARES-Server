using Ares.Raid.World.Enemies;
using Ares.Raid.World.Enemies.Movement;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Enemies;
using Ares.Structs.Game.Physics;

namespace Ares.Raid.Tests.World;

/// <summary>ARCs an operator has carried up and back.</summary>
public sealed class ArcLiftTests
{
    private const double Step = 1.0 / 30;

    [Fact]
    public void It_goes_up_and_ahead_no_faster_than_asked_and_comes_back_to_its_place()
    {
        WalkerYard yard = new(Arcs.Bastion, shutIn: false);
        yard.Run(3);
        Vector3D place = yard.Pose.Location;
        ArcPartPoses legs = Legs(yard);
        ArcLiftFlight flight = yard.Arcs.Lift(yard.Arc, new ArcLiftOrder(2000, 500, 1000), yard.Now)!.Value;
        Assert.Null(yard.Arcs.Lift(yard.Arc, new ArcLiftOrder(2000, 500, 1000), yard.Now));

        yard.Run(ArcLiftOrder.WaitSeconds - 0.1);
        Assert.Equal(place, yard.Pose.Location);

        (double highest, double farthest) = (0, 0);
        ArcPose before = yard.Pose;
        for (double left = flight.Seconds - ArcLiftOrder.WaitSeconds; left > 0; left -= Step)
        {
            yard.Run(Step);
            ArcPose pose = yard.Pose;
            (double x, double y, double z) = (pose.Location.X - before.Location.X, pose.Location.Y - before.Location.Y, pose.Location.Z - before.Location.Z);
            Assert.InRange(Math.Sqrt((x * x) + (y * y) + (z * z)), 0, (500 * Step) + 0.01);
            // It moves as fast as it says, give or take what it speeds up in a step.
            Assert.Equal(z / Step, (pose.Velocity.Z + before.Velocity.Z) / 2, 11.0);
            // Its legs go with it.
            Assert.Equal(pose.Location.Z - place.Z, Legs(yard).Parts[0].Location.Z - legs.Parts[0].Location.Z, 1.0);
            highest = Math.Max(highest, pose.Location.Z - place.Z);
            farthest = Math.Max(farthest, double.Hypot(pose.Location.X - place.X, pose.Location.Y - place.Y));
            before = pose;
        }

        Assert.Equal((2000, 1000), (highest, farthest));
        yard.Run(1);
        Assert.Equal(place.Z, yard.Pose.Location.Z, 5.0);
        Assert.NotNull(yard.Arcs.Lift(yard.Arc, new ArcLiftOrder(2000, 500, 0), yard.Now));
    }

    [Fact]
    public void One_that_dies_on_the_way_falls_where_it_stood()
    {
        WalkerYard yard = new(Arcs.Bastion, shutIn: false);
        yard.Run(3);
        Vector3D place = yard.Pose.Location;
        _ = yard.Arcs.Lift(yard.Arc, new ArcLiftOrder(5000, 500, 0), yard.Now);
        yard.Run(ArcLiftOrder.WaitSeconds + 5);
        Assert.InRange(yard.Pose.Location.Z - place.Z, 1500, 2500);

        Assert.True(yard.Arcs.Kill(yard.Arc));
        yard.Run(5);

        Assert.InRange(yard.Pose.Location.Z, WalkerYard.FloorHeight, place.Z + 1);
    }

    [Fact]
    public void One_that_flies_is_carried_as_well_and_no_hit_pushes_it()
    {
        ScriptedPlayer session = new();
        WorldArcs arcs = session.Raid.Arcs;
        Vector3D place = session.Member.Spawn.Location;
        WorldArc arc = arcs.Spawn(Arcs.Wasp, place, default)!;
        arcs.Advance(1000);
        ArcLiftFlight flight = arcs.Lift(arc, new ArcLiftOrder(1000, 300, 0), 1000)!.Value;

        arcs.Advance(1000 + (flight.Seconds / 2));
        Assert.Equal(place.Z + 1000, arcs.Pose(arc).Location.Z, 0.01);
        Assert.False(arcs.ApplyBulletHit(arc, place, new Vector3D(1, 0, 0), ForceMagnitude.Heavy));

        arcs.Advance(1000 + flight.Seconds);
        Assert.Equal(place, arcs.Pose(arc).Location);
    }

    private static ArcPartPoses Legs(WalkerYard yard) =>
        ArcPartPoses.FromValue(yard.Arcs.State(yard.Arc)[Arcs.Bastion.PartPosesSlot!.Value].Value);
}
