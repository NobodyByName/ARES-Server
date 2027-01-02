using Ares.Common.Game.Enemies;
using Ares.Common.GameData;
using Ares.Raid.World.Collision;
using Ares.Raid.World.Enemies.Movement;
using Ares.Raid.World.Enemies.Movement.Trained;
using Ares.Structs.Core.Geometry;

namespace Ares.Raid.Tests.World;

/// <summary>The head of an ARC that physics moves, on a made-up one.</summary>
public sealed class ArcNeckTests
{
    private const int PivotPartId = 90;
    private const int HeadPartId = 91;
    private const double Tick = ArcWalking.StepSeconds;
    private const double HeadHeight = 60;

    private static readonly ArcJointSpring s_spring = new(500, 40, null);
    private static readonly Double3 s_pivot = new(20, 0, 30);

    [Fact]
    public void Its_head_is_no_leg_and_needs_what_holds_it()
    {
        ArcWalkerFrame frame = ArcWalkerFrame.Of(Headed(s_spring))!;
        Assert.Equal((4, 11, PivotPartId, HeadPartId), (frame.Limbs.Length, frame.Bodies, frame.Neck!.Upper, frame.Neck.Lower));
        Assert.Equal(PivotPartId, frame.Parts[ArcWalkerFrame.UpperOf(4)]);

        // Game data of before it held that.
        Assert.Null(ArcWalkerFrame.Of(Headed(null)));
    }

    [Fact]
    public void Its_springs_turn_its_head_and_keep_it_level_over_a_body_that_leans()
    {
        ArcJointedBody body = Leaning(12);
        ArcNeck neck = new(body, body.Neck!);
        for (int tick = 0; tick < 60; tick++)
        {
            Quaternion level = neck.Level(Quaternion.Identity);
            neck.Turn(level, ArcHoverMath.Multiply(ArcHoverMath.FromRotator(new Rotator(0, 90, 0)), level));
            body.Tick(Tick);
        }

        Double3 up = ArcHoverMath.Rotate(neck.Head.Turn, ArcHoverMath.Up);
        Double3 looks = ArcHoverMath.Rotate(neck.Head.Turn, new Double3(1, 0, 0));
        Assert.InRange(ArcHoverMath.Angle(up, ArcHoverMath.Up), 0, 4);
        Assert.InRange(ArcHoverMath.Angle(looks, ArcHoverMath.Rotate(neck.Pivot, new Double3(0, 1, 0))), 0, 4);
        Assert.True(ArcHoverMath.Angle(ArcHoverMath.Rotate(body.Turn, ArcHoverMath.Up), ArcHoverMath.Up) > 4);

        // It stays on its body, and held it turns with it.
        Assert.InRange((neck.OnBody.Place - new Double3(0, 0, HeadHeight)).Length(), 0, 25);
        neck.Hold();
        Quaternion before = neck.OnBody.Turn;
        for (int tick = 0; tick < 60; tick++)
        {
            body.Tick(Tick);
        }

        Quaternion moved = ArcHoverMath.Multiply(ArcHoverMath.Inverse(before), neck.OnBody.Turn);
        Assert.InRange(ArcHoverMath.Angle(ArcHoverMath.Rotate(moved, ArcHoverMath.Up), ArcHoverMath.Up), 0, 3);
        Assert.InRange(ArcHoverMath.Angle(ArcHoverMath.Rotate(moved, new Double3(1, 0, 0)), new Double3(1, 0, 0)), 0, 3);
    }

    [Fact]
    public void A_pivot_that_is_fixed_to_the_body_is_a_part_of_it()
    {
        ArcWalkerFrame plain = ArcWalkerFrame.Of(TrainedShape.Walker)!;
        ArcWalkerFrame frame = ArcWalkerFrame.Of(Fixed(s_spring))!;
        Assert.Equal((4, 10, HeadPartId, (int?)null), (frame.Limbs.Length, frame.Bodies, frame.Neck!.Upper, frame.Neck.Lower));
        Assert.DoesNotContain(PivotPartId, frame.Parts);
        Assert.Equal(HeadPartId, frame.Parts[ArcWalkerFrame.UpperOf(4)]);

        // Its ball weighs in the middle of the pivot, a quarter turn to the left, and the head hangs above that.
        Assert.Equal(plain.Masses[0].Mass + 50, frame.Masses[0].Mass);
        Double3 middle = ((plain.Masses[0].Middle * plain.Masses[0].Mass) + (s_pivot * 50)) * (1 / frame.Masses[0].Mass);
        Assert.InRange((frame.Masses[0].Middle - middle).Length(), 0, 1e-6);
        Assert.InRange((frame.Neck.Hip - s_pivot - new Double3(0, 10, HeadHeight)).Length(), 0, 1e-6);
        ArcJointedBody body = new(frame, new ArcSurroundings(null, -1e6));
        Assert.InRange(ArcHoverMath.Angle(ArcHoverMath.Rotate(new ArcNeck(body, body.Neck!).Head.Turn, new Double3(1, 0, 0)), new Double3(0, 1, 0)), 0, 1e-3);

        Assert.Null(ArcWalkerFrame.Of(Fixed(null)));
    }

    [Theory]
    [InlineData(12, false)]
    [InlineData(60, false)]
    [InlineData(30, true)]
    public void A_head_on_such_a_pivot_is_held_by_its_own_spring_level_until_the_body_tips_over_and_to_the_side_while_it_hangs(double tilt, bool hangs)
    {
        ArcWalker walker = Fixed(new ArcJointSpring(22000, 5000, null));
        ArcJointedBody body = new(ArcWalkerFrame.Of(walker)!, new ArcSurroundings(null, -1e6)) { Pull = default, Drives = new ArcJointDrives(120000, 35000, 7e6) };
        body.Reset(default, ArcHoverMath.FromRotator(new Rotator(tilt, 0, 0)));
        ArcNeck neck = new(body, body.Neck!);
        ArcHead head = new(new ArcTurningHead("Head", 360, 45) { SlumpDegrees = -20 }, walker, 0, neck);
        head.Slump(hangs);
        for (int tick = 0; tick < 90; tick++)
        {
            head.Turn(-60, Tick);

            // The body hardly moves, as it stops again and again.
            body.Tick(Tick);
            body.Stop();
        }

        Assert.InRange(ArcHoverMath.Angle(ArcHoverMath.Rotate(body.Turn, ArcHoverMath.Up), ArcHoverMath.Up), tilt - 8, tilt + 1);
        double leans = ArcHoverMath.Angle(ArcHoverMath.Rotate(neck.Head.Turn, ArcHoverMath.Up), ArcHoverMath.Up);
        double onBody = ArcHoverMath.Angle(ArcHoverMath.Rotate(neck.OnBody.Turn, ArcHoverMath.Up), ArcHoverMath.Up);
        if (hangs)
        {
            Assert.InRange(onBody, 15, 26);
        }
        else
        {
            Assert.InRange(tilt > 45 ? onBody : leans, 0, 3);
        }

        Assert.InRange((neck.OnBody.Place - s_pivot - new Double3(0, 10, HeadHeight)).Length(), 0, 5);

        // Held, it stays as it is against the body, however that leans.
        neck.Hold();
        Quaternion before = neck.OnBody.Turn;
        for (int tick = 0; tick < 60; tick++)
        {
            body.Tick(Tick);
        }

        Quaternion moved = ArcHoverMath.Multiply(ArcHoverMath.Inverse(before), neck.OnBody.Turn);
        Assert.InRange(ArcHoverMath.Angle(ArcHoverMath.Rotate(moved, ArcHoverMath.Up), ArcHoverMath.Up), 0, 2);
        Assert.InRange(ArcHoverMath.Angle(ArcHoverMath.Rotate(moved, new Double3(1, 0, 0)), new Double3(1, 0, 0)), 0, 2);
    }

    [Fact]
    public void A_leg_is_mirrored_as_the_game_data_says_and_where_it_does_not_on_the_left()
    {
        Assert.Equal([true, true, false, false], ArcWalkerFrame.Of(TrainedShape.Walker)!.Limbs.Select(static limb => limb.Mirrored));
        ArcWalker told = TrainedShape.Walker with
        {
            Bodies = [.. TrainedShape.Walker.Bodies.Select(static body => body.Joint is { } joint ? body with { Joint = joint with { Mirrored = false } } : body)],
        };
        Assert.DoesNotContain(ArcWalkerFrame.Of(told)!.Limbs, static limb => limb.Mirrored);
    }

    // The made-up ARC floats, so that only its springs turn anything.
    private static ArcJointedBody Leaning(double degrees)
    {
        ArcJointedBody body = new(ArcWalkerFrame.Of(Headed(s_spring))!, new ArcSurroundings(null, -1e6)) { Pull = default, Drives = new ArcJointDrives(120000, 35000, 7e6) };
        body.Reset(default, ArcHoverMath.FromRotator(new Rotator(degrees, 0, 0)));
        return body;
    }

    // Its pivot can't turn on the body, where it sits turned to the left, and the head leans up to 30 degrees on it.
    private static ArcWalker Fixed(ArcJointSpring? spring)
    {
        ArcWalker walker = Headed(spring);
        ArcJointFrame upright = new(default, new Vector3D(0, 0, 1), new Vector3D(1, 0, 0));
        return walker with
        {
            Bodies =
            [
                .. walker.Bodies.SkipLast(2),
                walker.Bodies[^2] with
                {
                    Joint = new ArcWalkerJoint(walker.Bodies[0].PartId, upright, upright with { Location = s_pivot.ToVector3D() }, 0, 0, 0),
                    Rotation = ArcHoverMath.FromRotator(new Rotator(0, 90, 0)),
                },
                walker.Bodies[^1] with { Joint = new ArcWalkerJoint(PivotPartId, upright, upright with { Location = new Vector3D(10, 0, HeadHeight) }, 30, 30, 180) { Spring = spring } },
            ],
        };
    }

    private static ArcWalker Headed(ArcJointSpring? spring)
    {
        ArcWalker walker = TrainedShape.Walker;
        ArcJointFrame middle = new(default, new Vector3D(1, 0, 0), new Vector3D(0, 1, 0));

        // The head turns about what is up.
        ArcJointFrame upright = new(default, new Vector3D(0, 0, 1), new Vector3D(1, 0, 0));
        Vector3D[] corners = [.. from x in new[] { -60.0, 60 } from y in new[] { -40.0, 40 } from z in new[] { -30.0, 30 } select new Vector3D(x, y, z)];
        return walker with
        {
            Bodies =
            [
                .. walker.Bodies,
                new ArcWalkerBody(PivotPartId, "Pivot", new ArcWalkerJoint(walker.Bodies[0].PartId, middle, middle, 180, 180, 180) { Spring = spring }, Quaternion.Identity, null) { Mass = 50, BallRadius = 200 },
                new ArcWalkerBody(HeadPartId, "Head", new ArcWalkerJoint(PivotPartId, upright, upright with { Location = new Vector3D(0, 0, HeadHeight) }, 0, 0, 180) { Spring = spring }, Quaternion.Identity, null)
                {
                    Mass = 100,
                },
            ],
            Shapes = [.. walker.Shapes, new ArcBodyShape(HeadPartId, HeadPartId, corners)],
        };
    }
}
