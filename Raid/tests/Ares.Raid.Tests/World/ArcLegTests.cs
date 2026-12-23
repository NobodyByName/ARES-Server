using Ares.Common.GameData;
using Ares.Raid.World.Actors;
using Ares.Raid.World.Collision;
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
    public void A_foot_out_of_reach_is_as_near_as_the_leg_can_put_it()
    {
        ArcLeg leg = Legs()[0];

        ArcLegPose pose = leg.Reach(default, Quaternion.Identity, leg.Rest * 5);

        Double3 way = (leg.Rest * 5) - pose.Hip;
        Double3 reached = pose.Foot - pose.Hip;
        Assert.InRange(Double3.Dot(way.Normalized(), reached.Normalized()), 0.9999, 1);
        Assert.InRange(reached.Length(), WalkerShape.LowerLength, WalkerShape.UpperLength + WalkerShape.LowerLength + 0.1);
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
