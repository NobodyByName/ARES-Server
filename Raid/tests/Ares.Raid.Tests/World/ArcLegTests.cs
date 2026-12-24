using Ares.Common.GameData;
using Ares.Raid.World.Collision;
using Ares.Raid.World.Enemies.Movement;
using Ares.Structs.Core.Geometry;

namespace Ares.Raid.Tests.World;

/// <summary>How a leg of two parts is turned for a place of its foot.</summary>
public sealed class ArcLegTests
{
    [Fact]
    public void Its_foot_is_where_it_is_asked_for_and_its_parts_keep_their_lengths()
    {
        Random random = new(3);
        foreach (ArcLeg leg in Legs())
        {
            for (int run = 0; run < 200; run++)
            {
                Double3 body = new(1000, -2000, 300);
                Quaternion turn = ArcHoverMath.FromRotator(new Rotator((random.NextDouble() * 20) - 10, random.NextDouble() * 360, (random.NextDouble() * 20) - 10));
                Double3 off = new((random.NextDouble() * 160) - 80, (random.NextDouble() * 100) - 50, (random.NextDouble() * 80) - 40);
                Double3 foot = body + ArcHoverMath.Rotate(turn, leg.Rest + off);

                ArcLegPose pose = leg.Reach(body, turn, foot);

                Assert.InRange((pose.Foot - foot).Length(), 0, 0.1);
                Assert.Equal(WalkerShape.UpperLength, (pose.Knee - pose.Hip).Length(), 6);
                Assert.Equal(WalkerShape.LowerLength, (pose.Foot - pose.Knee).Length(), 6);
                Assert.InRange((pose.Knee + ArcHoverMath.Rotate(pose.Lower, new Double3(WalkerShape.LowerLength, 0, 0)) - pose.Foot).Length(), 0, 1e-6);
                Assert.True(pose.Knee.Z > Math.Min(pose.Hip.Z, pose.Foot.Z), "the knee points up");
            }
        }
    }

    [Fact]
    public void In_the_place_of_its_rest_it_is_turned_as_at_rest()
    {
        foreach ((ArcLeg leg, ArcWalkerBody upper) in Legs().Zip(WalkerShape.Walker.Bodies.Where(body => body.Joint?.ParentPartId == 0)))
        {
            ArcLegPose pose = leg.Reach(default, Quaternion.Identity, leg.Rest);

            Double3 knee = Double3.From(upper.Joint!.Parent.Location) + ArcHoverMath.Rotate(upper.Rotation, new Double3(WalkerShape.UpperLength, 0, 0));
            Assert.InRange((pose.Knee - knee).Length(), 0, 0.1);
        }
    }

    [Fact]
    public void An_upright_leg_keeps_its_knee_ahead_while_its_foot_passes_below_its_hip()
    {
        // At rest the foot is a little ahead of the hip, and the knee ahead of the line between them.
        Quaternion lean = new(0, Math.Sin(Math.PI / 6), 0, Math.Cos(Math.PI / 6));
        Quaternion bend = new(0, Math.Sin(Math.PI / 12), 0, Math.Cos(Math.PI / 12));
        Vector3D across = new(0, -1, 0);
        Vector3D ahead = new(1, 0, 0);
        ArcJointFrame hip = new(default, ahead, new Vector3D(0, 1, 0));
        ArcJointFrame knee = new(default, across, ArcHoverMath.RotateInverse(bend, Double3.From(ahead)).ToVector3D());
        ArcLeg leg = new(new ArcWalkerBody(1, "Upper", new ArcWalkerJoint(0, hip, hip, 45, 45, 45), lean, null),
            new ArcWalkerBody(2, "Lower", new ArcWalkerJoint(1, knee, new ArcJointFrame(new Vector3D(180, 0, 0), across, ahead), 0, 0, 45), bend, new Vector3D(200, 0, 0)));

        Double3 last = leg.Reach(default, Quaternion.Identity, leg.Rest).Knee;
        for (double back = 0; back <= 200; back += 10)
        {
            ArcLegPose pose = leg.Reach(default, Quaternion.Identity, leg.Rest + new Double3(-back, 0, 40));
            double along = Double3.Dot(pose.Knee, pose.Foot) / pose.Foot.LengthSquared();
            Assert.True(pose.Knee.X > pose.Foot.X * along, $"the knee is behind with the foot {back} cm back");
            Assert.True(back == 0 || (pose.Knee - last).Length() < 30, $"the knee jumps with the foot {back} cm back");
            last = pose.Knee;
        }
    }

    [Fact]
    public void A_foot_out_of_reach_is_as_near_as_the_leg_can_put_it()
    {
        ArcLeg leg = Legs()[0];

        ArcLegPose pose = leg.Reach(default, Quaternion.Identity, leg.Rest * 5);

        Double3 way = (leg.Rest * 5) - pose.Hip;
        Double3 reached = pose.Foot - pose.Hip;
        Assert.InRange(Double3.Dot(way.Normalized(), reached.Normalized()), 0.9999, 1);
        Assert.InRange(reached.Length(), WalkerShape.LowerLength, WalkerShape.UpperLength + WalkerShape.LowerLength + 0.1);
        Assert.Equal(leg.MostReach, reached.Length(), 3);
        Assert.Equal(way.Length() - leg.MostReach, leg.Miss(default, Quaternion.Identity, leg.Rest * 5), 3);
        Assert.Equal(0, leg.Miss(default, Quaternion.Identity, leg.Rest));
    }

    [Fact]
    public void Parts_that_are_not_joined_as_a_leg_are_refused()
    {
        ArcWalkerBody[] bodies = [.. WalkerShape.Walker.Bodies];

        Assert.Throws<GameDataException>(() => new ArcLeg(bodies[0], bodies[2]));
        Assert.Throws<GameDataException>(() => new ArcLeg(bodies[1], bodies[4]));
        Assert.Throws<GameDataException>(() => new ArcLeg(bodies[1], bodies[2] with { Foot = null }));
    }

    private static ArcLeg[] Legs()
    {
        IReadOnlyList<ArcWalkerBody> bodies = WalkerShape.Walker.Bodies;
        return [.. Enumerable.Range(0, 4).Select(leg => new ArcLeg(bodies[1 + (2 * leg)], bodies[2 + (2 * leg)]))];
    }
}
