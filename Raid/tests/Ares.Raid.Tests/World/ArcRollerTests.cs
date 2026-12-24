using System.Numerics;
using Ares.Common.Game.Enemies;
using Ares.Common.Maps;
using Ares.Raid.Tests.World.Collision;
using Ares.Raid.World.Collision;
using Ares.Raid.World.Enemies.Movement;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Collision;
using Ares.Structs.Game.Physics;
using static Ares.Raid.Tests.World.ArcMeetings;
using Quaternion = Ares.Structs.Core.Geometry.Quaternion;

namespace Ares.Raid.Tests.World;

/// <summary>The body of a rolling ARC on made-up ground: its limits, its rolling, and what slopes, steps, ledges, walls and hits do to it.</summary>
public sealed class ArcRollerTests
{
    private static readonly ArcRollingProfile s_pop = ArcRollingProfile.Default;
    private static readonly CollisionWorld s_floor = NewWorld();

    [Fact]
    public void It_speeds_up_and_brakes_within_its_limits_and_rolls_back_a_little_before_it_stops()
    {
        ArcRoller ball = Settled(s_floor, default);
        double time = 1;
        double last = 0;
        double fastest = 0;
        for (int step = 0; step < 90; step++)
        {
            ball.Advance(time += Step, _ => Go(0, s_pop.Chase));
            double speed = SpeedOf(ball);
            Assert.InRange(speed - last, -2, (s_pop.Chase.Acceleration * Step) + 1e-6);
            (last, fastest) = (speed, Math.Max(fastest, speed));
        }

        Assert.InRange(fastest, s_pop.Chase.Speed * 0.99, s_pop.Chase.Speed * 1.02);
        double from = ball.Location.X;
        double farthest = from;
        double back = 0;
        last = ball.Velocity.X;
        while (!ball.Stopped)
        {
            ball.Advance(time += Step, _ => ArcRollerDrive.Hold(s_pop.StopBraking));
            Assert.InRange(Math.Abs(last - ball.Velocity.X), 0, (s_pop.StopBraking * Step) + 3);
            (last, back) = (ball.Velocity.X, Math.Min(back, ball.Velocity.X));
            farthest = Math.Max(farthest, ball.Location.X);
            Assert.True(time < 8);
        }

        double needed = fastest * fastest / (2 * s_pop.StopBraking);
        Assert.InRange(ball.Location.X - from, needed * 0.92, needed * 1.05);
        Assert.InRange(back, -40, -15);
        Assert.InRange(farthest - ball.Location.X, 3, 15);
        Assert.InRange(ball.Location.Z, s_pop.BodyRadius, s_pop.BodyRadius + 0.2);
        ball.Advance(time + Step, _ => ArcRollerDrive.Hold(s_pop.StopBraking));
        Assert.Equal(0, SpeedOf(ball));
    }

    [Fact]
    public void It_turns_no_faster_than_its_turn_rate_and_its_grip_allow()
    {
        ArcRoller ball = Settled(s_floor, default);
        double time = Drive(ball, 1, 2, 0, s_pop.Chase);
        double facing = ball.Heading;
        for (int step = 0; step < 90; step++)
        {
            double speed = SpeedOf(ball);
            double before = Math.Atan2(ball.Velocity.Y, ball.Velocity.X);
            ball.Advance(time += Step, _ => Go(Math.PI / 2, s_pop.Chase));
            // Slowing down as it turns, it may turn faster by the end of the step.
            double most = Math.Min(s_pop.TurnRate, s_pop.Grip / Math.Min(speed, SpeedOf(ball))) * Step * 1.1;
            Assert.InRange(Math.Abs(Math.IEEERemainder(ball.Heading - facing, 2 * Math.PI)), 0, most);
            Assert.InRange(Math.Abs(Math.IEEERemainder(Math.Atan2(ball.Velocity.Y, ball.Velocity.X) - before, 2 * Math.PI)), 0, 2 * most);
            facing = ball.Heading;
        }

        Assert.Equal(Math.PI / 2, facing, 0.02);
        Assert.True(ball.Velocity.Y > s_pop.Chase.Speed / 2);
    }

    [Theory]
    [InlineData(1)]
    [InlineData(-1)]
    public void In_a_curve_it_goes_where_its_axle_points_it_and_leans_into_it_with_its_ring(int side)
    {
        ArcRoller ball = Settled(s_floor, default);
        double time = Drive(ball, 1, 3, 0, s_pop.Idle);
        Assert.Equal(0, ball.Lean, 0.01);
        double farthest = 0;
        for (int step = 0; step < 300; step++)
        {
            // Always a little to the side of its heading: a circle.
            double way = ball.Heading + (side * 0.6);
            ball.Advance(time += Step, _ => Go(way, s_pop.Idle));
            if (step < 30)
            {
                continue;
            }

            // The ball's own Y axis is its axle.
            Quaternion q = ball.Rotation;
            Vector3D axle = new(2 * ((q.X * q.Y) - (q.W * q.Z)), 1 - (2 * ((q.X * q.X) + (q.Z * q.Z))), 2 * ((q.Y * q.Z) + (q.W * q.X)));
            Vector3D velocity = ball.Pose.Velocity;
            Assert.InRange(Math.Abs((axle.X * velocity.X) + (axle.Y * velocity.Y) + (axle.Z * velocity.Z)) / Speed(ball.Pose), 0, 0.08);
            Assert.InRange(ball.Lean * side * 180 / Math.PI, -30, -3);
            Assert.InRange(Math.Abs(ball.Head.Roll), 3, 30);
            Assert.Equal(0, ball.Head.Pitch, 0.5);
            farthest = Math.Max(farthest, Math.Abs(ball.Lean));
        }

        Assert.InRange(farthest * 180 / Math.PI, 5, 25);
    }

    [Fact]
    public void Held_it_turns_only_a_little_on_the_spot()
    {
        ArcRoller ball = Settled(s_floor, default);
        ball.Advance(2, _ => ArcRollerDrive.Hold(s_pop.StopBraking, 0.7));
        Assert.Equal(0.7, ball.Heading, 1e-3);
        ball.Advance(3, _ => ArcRollerDrive.Hold(s_pop.StopBraking, 2));
        Assert.Equal(0.7, ball.Heading, 1e-3);
        Assert.Equal((0, 0), (Math.Round(ball.Location.X, 3), Math.Round(ball.Location.Y, 3)));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(400)]
    public void To_go_back_it_brakes_straight_ahead_and_its_head_turns_over_the_top(double speed)
    {
        ArcRoller ball = Settled(s_floor, default);
        double time = speed > 0 ? Drive(ball, 1, 4, 0, s_pop.Alert) : 1;
        Assert.Equal(speed, ball.Velocity.X, 3.0);
        double turned = 0;
        double level = 0;
        double lowest = 0;
        while (level == 0 && time < 8)
        {
            double before = ball.Velocity.X;
            Rotator head = ball.Head;
            ball.Advance(time += Step, _ => Go(Math.PI, s_pop.Alert));
            Assert.Equal(0, ball.Velocity.Y, 1e-6);
            lowest = Math.Min(lowest, ball.Head.Pitch);
            if (turned == 0 && ball.Heading != 0)
            {
                Assert.InRange(before, 0, s_pop.Head.FlipSpeed);
                turned = time;
            }

            if (turned == 0)
            {
                // Only as far as braking tips it.
                Assert.InRange(ball.Head.Pitch, -0.01, s_pop.Head.ForwardTip * s_pop.Alert.Braking / 1000 * 1.6);
                Assert.Equal(0, ball.Head.Roll, 0.01);
            }
            else if (Math.Abs(ball.Head.Pitch) < 2 && Math.Abs(head.Pitch) > 2 && time > turned + 0.3)
            {
                level = time;
            }
        }

        // Half a turn at its turn rate, face down first and slower toward the end; then it rides upside down, facing the way
        // it goes.
        Assert.InRange(level - turned, 0.6, 1.2);
        Assert.InRange(lowest, -90, -80);
        Assert.Equal(180, Math.Abs(ball.Head.Roll), 0.1);
        Assert.Equal(180, Math.Abs(ball.Head.Yaw), 0.1);
        Assert.True(ball.Velocity.X < -200);

        time = Drive(ball, time, 1, Math.PI, s_pop.Alert);
        _ = Drive(ball, time, 6, 0, s_pop.Alert);
        Assert.Equal((0, 0, 0), (Math.Round(ball.Head.Pitch, 1), Math.Round(ball.Head.Yaw, 1), Math.Round(ball.Head.Roll, 1)));
    }

    [Fact]
    public void It_leaps_once_and_lands_while_its_spin_dies()
    {
        ArcRoller ball = Settled(s_floor, default);
        double time = Drive(ball, 1, 1.5, 0, s_pop.Chase);
        Vector3D takeOff = ball.Location;
        Assert.True(ball.Leap(takeOff with { X = takeOff.X + 200 }, 460, 250));
        Assert.False(ball.Leap(takeOff, 460, 250));
        double highest = 0;
        double start = time;
        while (ball.Leaping)
        {
            ball.Advance(time += Step, _ => ArcRollerDrive.Hold(s_pop.StopBraking));
            highest = Math.Max(highest, ball.Location.Z - takeOff.Z);
            if (time - start is > 0.2 and < 0.4)
            {
                Assert.InRange(Distance(ball.AngularVelocity, default), 0, 5);
            }
        }

        // v^2 / 2g = 32 cm up, and 2 v / g = 0.51 s in the air, 235 cm along; then it bounces a little.
        Assert.InRange(highest, 26, 33);
        Assert.InRange(time - start, 0.5, 0.8);
        Assert.InRange(ball.Location.X - takeOff.X, 220, 330);
        ball.Advance(time + 2, null);
        Assert.True(ball.Asleep);
    }

    [Theory]
    [InlineData(20)]
    [InlineData(40)]
    public void Uphill_and_downhill_it_clears_the_slope_as_far_as_level_ground(double degrees)
    {
        CollisionWorld hill = NewGround(Ramp(0, 3000, degrees));
        (double sin, double cos) = Math.SinCos(degrees * Math.PI / 180);
        foreach (int way in new[] { 1, -1 })
        {
            ArcRoller ball = new(s_pop, new Vector3D(1000 * cos, 0, (1000 * sin) + (s_pop.BodyRadius / cos)), 0, hill, 0);
            ball.Advance(Step * 3, null);
            Assert.True(ball.OnGround);
            Vector3D takeOff = ball.Location;
            Assert.True(ball.Leap(takeOff with { X = takeOff.X + (way * 200) }, 460, 250));
            double highest = 0;
            for (double time = Step * 4; ball.Leaping && time < 3; time += Step)
            {
                ball.Advance(time, null);
                highest = Math.Max(highest, ((ball.Location.Z - takeOff.Z) * cos) - ((ball.Location.X - takeOff.X) * sin));
            }

            // Off the slope it goes at 250 cos up against g cos: 32 cos cm.
            Assert.InRange(highest, 26 * cos, 33 * cos);
        }
    }

    [Fact]
    public void Just_off_the_ground_it_leaps_as_high_as_from_it_and_higher_up_once_it_is_down()
    {
        ArcRoller ball = Settled(s_floor, default);
        Vector3D target = new(180, 0, 0);
        double ground = ball.Location.Z;
        double time = 1;
        ball.Push(new Vector3D(0, 0, 150), false);
        ball.Advance(time += 0.15, null);
        Assert.InRange(ball.Location.Z - ground, 8, 12);
        ArcLeap bumped = new(ball, new ArcLeapProfile(460, 250, 0.27));
        Assert.Null(bumped.Update(time, target, true, false));
        Assert.True(ball.Leaping);
        double highest = 0;
        string? went = null;
        while (went is null && time < 4)
        {
            ball.Advance(time += Step, null);
            highest = Math.Max(highest, ball.Location.Z - ground);
            went = bumped.Update(time, target, true, false);
        }

        Assert.InRange(highest, 28, 34);
        Assert.Contains("met no one", went, StringComparison.Ordinal);

        ball.Push(new Vector3D(0, 0, 400), false);
        ball.Advance(time += 0.2, null);
        ArcLeap leap = new(ball, new ArcLeapProfile(460, 250, 0.27));
        Assert.Null(leap.Update(time, target, true, false));
        Assert.False(ball.Leaping);
        double wanted = time;
        while (!ball.Leaping && time < 8)
        {
            ball.Advance(time += Step, null);
            Assert.Null(leap.Update(time, target, true, false));
        }

        Assert.InRange(time - wanted, 0.2, 0.6);
        ball.Advance(time += 3, null);

        ball.Push(new Vector3D(0, 0, 400), false);
        ball.Advance(time += 0.2, null);
        ArcLeap never = new(ball, new ArcLeapProfile(460, 250, 0.27));
        Assert.Null(never.Update(time, target, true, false));
        Assert.StartsWith("did not take off", never.Update(time + 0.27, target, false, false), StringComparison.Ordinal);
    }

    [Fact]
    public void Running_into_someone_stops_it()
    {
        ArcRoller ball = Settled(s_floor, default);
        ball.Leap(new Vector3D(200, 0, 0), 460, 250);
        double before = ball.Location.X;
        ball.Strike(new Vector3D(-1, 0, 0), 5);
        Assert.Equal(before - 5, ball.Location.X, 1e-6);
        Assert.Equal((0, 250), (ball.Velocity.X, ball.Velocity.Z));
    }

    [Fact]
    public void It_rolls_without_slipping_while_its_heading_does_not_spin()
    {
        // Long enough that it no longer leans from setting off to the side.
        ArcRoller ball = Settled(s_floor, default);
        double time = Drive(ball, 1, 30, Math.PI / 6, s_pop.Idle);
        Vector3D velocity = ball.Pose.Velocity;
        Vector3D spin = ball.AngularVelocity;
        Assert.Equal(s_pop.Idle.Speed, Speed(ball.Pose), 2.0);
        Assert.Equal(s_pop.BodyRadius, Speed(ball.Pose) / Distance(spin, default), 0.1);
        // Square to its travel and level: up x velocity / radius.
        Assert.Equal(-velocity.Y / s_pop.BodyRadius, spin.X, 0.05);
        Assert.Equal(velocity.X / s_pop.BodyRadius, spin.Y, 0.05);
        Assert.Equal(0, spin.Z, 0.05);
        Assert.Equal(Math.PI / 6, ball.Pose.Yaw, 1e-3);
        Assert.Equal((0, 0), (ball.Pose.Pitch, ball.Pose.Roll));

        // One full turn takes one circumference, and brings it back to how it was turned.
        Quaternion turned = ball.Rotation;
        double half = Math.PI * s_pop.BodyRadius / s_pop.Idle.Speed;
        ball.Advance(time += half, _ => Go(Math.PI / 6, s_pop.Idle));
        Assert.InRange(Same(turned, ball.Rotation), 0, 0.05);
        ball.Advance(time + half, _ => Go(Math.PI / 6, s_pop.Idle));
        Assert.InRange(Same(turned, ball.Rotation), 0.995, 1.0001);
    }

    [Fact]
    public void It_keeps_to_a_slope_both_ways_slows_down_on_it_and_holds_there()
    {
        // 20 degrees up along X from the origin, then down again.
        CollisionWorld hill = NewGround(Ramp(0, 2000, 20), Ramp(2000 * Math.Cos(20 * Math.PI / 180) * 2, 2000, 160));
        ArcRoller ball = Settled(hill, new Vector3D(-300, 0, 0));
        double time = 1;
        double climbing = 0;
        double sinking = 0;
        for (int step = 0; step < 400; step++)
        {
            ball.Advance(time += Step, _ => Go(0, s_pop.Idle));
            climbing = ball.Location.X is > 800 and < 1500 ? Math.Max(climbing, SpeedOf(ball)) : climbing;
            if (ball.Location.X is not (> 2300 and < 3400))
            {
                continue;
            }

            Assert.True(ball.OnGround);
            sinking = Math.Max(sinking, SpeedOf(ball));
        }

        Assert.InRange(climbing, s_pop.Idle.Speed * s_pop.SlopeFactor(20) * 0.9, s_pop.Idle.Speed * s_pop.SlopeFactor(20) * 1.02);
        Assert.InRange(sinking, s_pop.Idle.Speed * s_pop.SlopeFactor(-20) * 0.98, s_pop.Idle.Speed * 1.05);
        Assert.True(ball.Location.X > 3500);

        // It holds facing up the slope, and side on.
        foreach (double yaw in new[] { 0, Math.PI / 2 })
        {
            ArcRoller holding = new(s_pop, new Vector3D(900, 0, 370), yaw, hill, 0);
            holding.Advance(3, null);
            Assert.True(holding.Asleep);
            // It bounced a little way down the slope as it dropped on it.
            Assert.InRange(holding.Location.X, 800, 950);
        }
    }

    [Theory]
    [InlineData(30)]
    [InlineData(40)]
    [InlineData(48)]
    public void It_climbs_steep_ground_it_can_roll_on(double degrees)
    {
        ArcRoller ball = Settled(NewGround(Ramp(0, 3000, degrees)), new Vector3D(-300, 0, 0));
        Drive(ball, 1, 6, 0, s_pop.Chase);
        Assert.True(ball.Location.X > 800);
    }

    [Fact]
    public void It_slides_down_ground_that_is_too_steep()
    {
        ArcRoller ball = new(s_pop, new Vector3D(500, 0, 1200), 0, NewGround(Ramp(0, 2000, 60)));
        ball.Advance(0, null);
        double time = Drive(ball, 0, 4, 0, s_pop.Chase);
        ball.Advance(time + 1, null);
        Assert.True(ball.Location.X < 0);
        Assert.InRange(ball.Location.Z, s_pop.BodyRadius, s_pop.BodyRadius + 1);
    }

    [Theory]
    [InlineData(5, 1200)]
    [InlineData(9, 400)]
    [InlineData(15, 200)]
    [InlineData(20, 400)]
    [InlineData(38, 400)]
    [InlineData(20, 1200)]
    [InlineData(38, 1200)]
    public void It_rolls_onto_a_low_step_without_a_leap(double height, double speed)
    {
        CollisionWorld world = NewGround(Block(300, 10000, height));
        ArcRoller ball = Settled(world, default);
        double time = 1;
        double highest = 0;
        for (int step = 0; step < 150; step++)
        {
            ball.Advance(time += Step, _ => Go(0, s_pop.Chase with { Speed = speed }));
            highest = Math.Max(highest, ball.Location.Z);
        }

        Assert.True(ball.Location.X > 600);
        Assert.InRange(ball.Location.Z, height + s_pop.BodyRadius, height + s_pop.BodyRadius + 0.5);
        Assert.InRange(highest, height + s_pop.BodyRadius, height + s_pop.BodyRadius + 3);
    }

    [Fact]
    public void It_rolls_up_and_down_stairs()
    {
        // Ten steps 18 cm high and 30 cm deep.
        CollisionWorld world = NewGround([.. Enumerable.Range(0, 10).Select(step => Block(300 + (step * 30), 2000, 18 * (step + 1)))]);
        ArcRoller ball = Settled(world, default);
        double time = Drive(ball, 1, 5, 0, s_pop.Idle);
        Assert.InRange(ball.Location.Z, 180 + s_pop.BodyRadius, 180 + s_pop.BodyRadius + 0.5);
        Drive(ball, time, 10, Math.PI, s_pop.Idle);
        Assert.InRange(ball.Location.Z, s_pop.BodyRadius, s_pop.BodyRadius + 0.5);
        Assert.True(ball.Location.X < 200);
    }

    [Fact]
    public void A_step_too_high_stops_it_like_a_wall()
    {
        ArcRoller ball = Settled(NewGround(Block(300, 5000, 45)), default);
        double time = Drive(ball, 1, 4, 0, s_pop.Chase);
        Assert.InRange(ball.Location.X, 300 - s_pop.BodyRadius - 1, 300 - s_pop.BodyRadius);
        Assert.InRange(ball.Location.Z, s_pop.BodyRadius, s_pop.BodyRadius + 0.5);
        Assert.InRange(Speed(ball.Pose), 0, 10);
        ball.Advance(time + 1, null);
        Assert.True(ball.Asleep);
    }

    [Fact]
    public void Off_a_ledge_it_falls_under_gravity_and_comes_to_rest()
    {
        // A platform 300 cm high that ends at the origin.
        CollisionWorld world = NewGround(Block(-2000, 2000, 300));
        ArcRoller ball = new(s_pop, new Vector3D(-300, 0, 340), 0, world);
        ball.Advance(0, null);
        ball.Advance(1, null);
        Assert.Equal(300 + s_pop.BodyRadius, ball.Location.Z, 0.5);
        double time = 1;
        double? left = null;
        double? landed = null;
        while (landed is null && time < 10)
        {
            double falling = ball.Velocity.Z;
            ball.Advance(time += Step, _ => Go(0, s_pop.Idle));
            left ??= ball.OnGround ? null : time;
            landed = left is not null && ball.Velocity.Z > falling ? time : null;
        }

        // 300 cm take sqrt(2 h / g) = 0.78 s, and it is called off the ground a moment after it left it.
        Assert.NotNull(landed);
        Assert.InRange(landed.Value - left!.Value, 0.65, 0.85);
        ball.Advance(time + 4, null);
        Assert.True(ball.Asleep);
        Assert.InRange(ball.Location.Z, s_pop.BodyRadius, s_pop.BodyRadius + 0.2);
    }

    [Theory]
    [InlineData(2)]
    [InlineData(10)]
    [InlineData(20)]
    public void It_does_not_hang_on_an_edge(double past)
    {
        ArcRoller ball = new(s_pop, new Vector3D(past, 0, 300 + s_pop.BodyRadius), 0, NewGround(Block(-2000, 2000, 300)));
        ball.Advance(0, null);
        ball.Advance(3, null);
        ball.Advance(8, null);
        Assert.InRange(ball.Location.Z, s_pop.BodyRadius, s_pop.BodyRadius + 0.2);
        Assert.True(ball.Asleep);
    }

    [Fact]
    public void It_slides_along_a_wall_it_meets_at_an_angle()
    {
        ArcRoller ball = Settled(NewWorld(wallX: 500), default);
        double time = Drive(ball, 1, 4, Math.PI / 4, s_pop.Idle);
        Assert.InRange(ball.Location.X, 500 - s_pop.BodyRadius - 1, 500 - s_pop.BodyRadius);
        double y = ball.Location.Y;
        Drive(ball, time, 1, Math.PI / 4, s_pop.Idle);
        Assert.InRange(ball.Location.Y - y, 200, 300);
        Assert.Equal(0, ball.Velocity.X, 1.0);
    }

    [Fact]
    public void Nothing_lets_it_through_at_top_speed_even_in_one_long_advance()
    {
        // A thin wall ahead, a thin floor below.
        CollisionWorld world = NewBoxes(
            (new Vector3(20000, 20000, 1), new Vector3D(0, 0, -1), 0),
            (new Vector3(1, 20000, 500), new Vector3D(1500, 0, 500), 0));
        ArcRoller ball = Settled(world, default);
        ball.Push(new Vector3D(6000, 0, 0), true);
        ball.Advance(3.9, _ => Go(0, s_pop.Chase));
        Assert.InRange(ball.Location.X, 0, 1499 - s_pop.BodyRadius);
        Assert.InRange(ball.Location.Z, s_pop.BodyRadius, s_pop.BodyRadius + 200);

        ArcRoller falling = new(s_pop, new Vector3D(0, 0, 4000), 0, world);
        falling.Advance(0, null);
        falling.Push(new Vector3D(0, 0, -9000), true);
        falling.Advance(2.9, null);
        Assert.True(falling.Location.Z > s_pop.BodyRadius - 0.01);
    }

    [Fact]
    public void At_rest_it_asks_nothing_of_the_map_until_something_moves_it()
    {
        ArcRoller ball = Settled(s_floor, default);
        Assert.True(ball.Asleep);
        Assert.True(ball.Stopped);
        ArcPose rest = ball.Pose;
        long queries = ball.MapQueries;
        double time = 1;
        for (int step = 0; step < 300; step++)
        {
            // Turning on the spot costs nothing either.
            ball.Advance(time += Step, _ => ArcRollerDrive.Hold(s_pop.StopBraking, 0.5));
        }

        Assert.Equal(queries, ball.MapQueries);
        Assert.Equal((rest.Location, default), (ball.Pose.Location, ball.Pose.Velocity));
        Assert.Equal(0.5, ball.Pose.Yaw, 1e-9);
        ball.Push(new Vector3D(100, 0, 0), false);
        Assert.False(ball.Asleep);
        double until = time + 5;
        while (!ball.Asleep && time < until)
        {
            ball.Advance(time += Step, null);
        }

        Assert.InRange(until - time, 3, 5);
        Assert.True(ball.MapQueries > queries);
        Assert.True(ball.Location.X > 1);
        Assert.True(ball.Asleep);
    }

    [Fact]
    public void Its_ring_tips_forward_while_it_speeds_up_back_while_it_brakes_and_sways_until_it_hangs_level()
    {
        ArcRoller ball = Settled(s_floor, default);
        double time = 1;
        (double forward, _) = Swung(3, _ => Go(0, s_pop.Chase));
        Assert.InRange(forward, 10, 25);
        time = Drive(ball, time, 5, 0, s_pop.Chase);
        Assert.Equal(0, ball.Head.Pitch, 0.5);

        // Braking tips it back; once the ball has stopped it swings forward past level, and then hangs still.
        (forward, double back) = Swung(4, _ => ArcRollerDrive.Hold(s_pop.StopBraking));
        Assert.InRange(back, 7, 15);
        Assert.InRange(forward, 1.5, 10);
        Swung(5, _ => ArcRollerDrive.Hold(s_pop.StopBraking));
        Assert.True(ball.Stopped);
        Assert.Equal(0, ball.Head.Pitch, 0.2);
        return;

        // How far it swings either way, and never by a jerk.
        (double Forward, double Back) Swung(double seconds, Func<double, ArcRollerDrive> driver)
        {
            (double farthest, double least) = (0, 0);
            for (int step = 0; step < seconds / Step; step++)
            {
                double before = ball.Head.Pitch;
                ball.Advance(time += Step, driver);
                Assert.InRange(Math.Abs(ball.Head.Pitch - before), 0, 5);
                (farthest, least) = (Math.Max(farthest, -ball.Head.Pitch), Math.Max(least, ball.Head.Pitch));
            }

            return (farthest, least);
        }
    }

    [Fact]
    public void In_a_leap_its_ring_tips_up_and_hitting_someone_throws_it_askew_until_it_sets_off_again()
    {
        ArcRoller ball = Settled(s_floor, default);
        double time = Drive(ball, 1, 3, 0, s_pop.Chase);
        Assert.True(ball.Leap(new Vector3D(ball.Location.X + 1000, 0, 0), 460, 250));
        ball.Advance(time += 0.2, _ => ArcRollerDrive.Hold(s_pop.StopBraking));
        Assert.InRange(ball.Head.Pitch, 5, 20);
        ball.Strike(new Vector3D(-1, 0, 0), 0);
        ball.Advance(time += 0.5, _ => ArcRollerDrive.Hold(s_pop.StopBraking));
        double askew = ball.Head.Pitch;
        Assert.InRange(askew, 35, 75);
        ball.Advance(time += 0.5, _ => ArcRollerDrive.Hold(s_pop.StopBraking));
        Assert.Equal(askew, ball.Head.Pitch, 5.0);
        _ = Drive(ball, time, 6, 0, s_pop.Idle);
        Assert.Equal(0, ball.Head.Pitch, 0.5);
    }

    [Fact]
    public void Straight_on_after_a_turn_it_keeps_leaning_and_only_slowly_comes_upright()
    {
        ArcRoller ball = Settled(s_floor, default);
        double time = Drive(ball, 1, 2, 1, s_pop.Idle);
        double soon = -ball.Lean * 180 / Math.PI;
        double drift = Math.Atan2(ball.Velocity.Y, ball.Velocity.X);
        time = Drive(ball, time, 3, 1, s_pop.Idle);
        double later = -ball.Lean * 180 / Math.PI;
        Assert.Equal(1, drift, 0.03);
        Assert.InRange(soon, 3, 15);
        Assert.InRange(later, soon * 0.3, soon * 0.8);
        Drive(ball, time, 30, 1, s_pop.Idle);
        Assert.Equal(0, ball.Lean, 0.01);
    }

    [Fact]
    public void A_hit_knocks_it_and_it_steers_on_after_a_moment()
    {
        ArcRoller ball = Settled(s_floor, default);
        double time = Drive(ball, 1, 2, 0, s_pop.Idle);
        double impulse = s_pop.HitImpulse(ForceMagnitude.Small);
        Assert.False(ball.Hit(default, impulse));
        Assert.True(ball.Hit(new Vector3D(0, 5, -1), impulse));
        double knock = impulse / s_pop.Mass;
        Assert.InRange(ball.Velocity.Y, knock * 0.9, knock);
        ball.Advance(time += s_pop.KnockSeconds * 0.8, _ => Go(0, s_pop.Idle));
        // The ground makes it roll that way, which takes two sevenths of the push.
        Assert.InRange(ball.Velocity.Y, knock * 0.65, knock * 0.75);
        Assert.InRange(ball.Location.Y, 50, 150);
        Assert.Equal(s_pop.BodyRadius, Speed(ball.Pose) / Distance(ball.AngularVelocity, default), 0.5);
        ball.Advance(time + 4, _ => Go(0, s_pop.Idle));
        Assert.Equal(0, ball.Velocity.Y, 1.0);
        Assert.Equal(s_pop.Idle.Speed, ball.Velocity.X, 5.0);
        Assert.Equal(0, ball.Lean, 0.1);
        Assert.Equal(1, ball.Hits);
    }

    [Fact]
    public void A_shove_upward_throws_it_and_it_bounces_to_rest()
    {
        ArcRoller ball = Settled(s_floor, default);
        ball.Push(new Vector3D(200, 0, 600), true);
        Assert.False(ball.OnGround);
        double highest = 0;
        double time = 1;
        for (int step = 0; step < 240; step++)
        {
            ball.Advance(time += Step, null);
            highest = Math.Max(highest, ball.Location.Z);
        }

        // v^2 / 2g = 184 cm.
        Assert.InRange(highest, 180, 225);
        Assert.True(ball.Asleep);
    }

    [Fact]
    public void Another_arc_can_push_it_aside_but_not_into_a_wall()
    {
        ArcRoller ball = Settled(NewWorld(wallX: 100), default);
        Vector3D moved = ball.Shift(new Vector3D(200, 50, 0));
        Assert.InRange(ball.Location.X, 60, 100 - s_pop.BodyRadius);
        Assert.InRange(moved.X, 60, 100 - s_pop.BodyRadius);
        Assert.False(ball.Asleep);
        ball.Push(new Vector3D(0, 300, 0), true);
        Assert.Equal(300, ball.Velocity.Y, 1e-6);
        ball.Advance(4, null);
        Assert.True(ball.Asleep);
    }

    [Fact]
    public void Out_of_the_map_it_stops_falling_and_without_collision_it_rolls_on_a_plane()
    {
        ArcRoller ball = new(s_pop, new Vector3D(0, 0, -5000), 0, s_floor, 0);
        for (double time = Step; time < 15; time += Step)
        {
            ball.Advance(time, null);
        }

        Assert.True(ball.Lost);
        double z = ball.Location.Z;
        ball.Advance(20, _ => Go(0, s_pop.Chase));
        Assert.Equal(z, ball.Location.Z);

        ArcRoller plane = new(s_pop, new Vector3D(0, 0, 700), 0, null, 0);
        plane.Advance(2.5, _ => Go(0, s_pop.Idle));
        Assert.Equal(700, plane.Pose.Location.Z, 1e-9);
        Assert.True(plane.Pose.Location.X > 500);
    }

    [Fact]
    public void Its_speed_on_a_slope_blends_between_the_given_ones()
    {
        Assert.Equal(1, s_pop.SlopeFactor(0));
        Assert.Equal(0.8, s_pop.SlopeFactor(60));
        Assert.Equal(0.897, s_pop.SlopeFactor(-90));
        Assert.Equal(0.95, s_pop.SlopeFactor(10));
        Assert.Equal(0.975, s_pop.SlopeFactor(7.5), 1e-9);
        Assert.Equal(1, (s_pop with { SlopeFactors = [] }).SlopeFactor(30));
    }

    /// <summary>Boxes by their half extents, their centre and their pitch in degrees (positive raises the side toward +X).</summary>
    private static CollisionWorld NewBoxes(params (Vector3 Half, Vector3D Center, double Pitch)[] boxes)
    {
        MapCollisionBuilder builder = SyntheticMaps.Builder();
        int cell = builder.AddCell("/Game/Cell", []);
        for (int i = 0; i < boxes.Length; i++)
        {
            (Vector3 half, Vector3D center, double pitch) = boxes[i];
            builder.AddPlacement(builder.AddBody(SyntheticMaps.Body($"box{i}", boxes: [SyntheticMaps.Box(half)])), cell,
                SyntheticMaps.At(center.X, center.Y, center.Z, SyntheticMaps.Rotation(-pitch, 0, 1, 0)), CollisionChannelMask.Of(GameCollisionChannels.Minion));
        }

        return new CollisionWorld(builder.Build());
    }

    /// <summary>A block on the ground from a place along the X axis on.</summary>
    internal static (Vector3 Half, Vector3D Center, double Pitch) Block(double x, double length, double height, double y = 0, double width = 20000) =>
        (new Vector3((float)(length / 2), (float)(width / 2), (float)(height / 2)), new Vector3D(x + (length / 2), y, height / 2), 0);

    /// <summary>Boxes on a floor at height 0.</summary>
    internal static CollisionWorld NewGround(params (Vector3 Half, Vector3D Center, double Pitch)[] boxes) =>
        NewBoxes([(new Vector3(100000, 100000, 10), new Vector3D(0, 0, -10), 0), .. boxes]);

    /// <summary>A ball that dropped to the ground and came to rest, at one second.</summary>
    private static ArcRoller Settled(CollisionWorld world, Vector3D at)
    {
        ArcRoller ball = new(s_pop, at with { Z = at.Z + s_pop.BodyRadius + 5 }, 0, world, 0);
        ball.Advance(1, null);
        Assert.True(ball.OnGround);
        return ball;
    }

    private static ArcRollerDrive Go(double yaw, ArcRollingGait gait) => new(new Vector3D(Math.Cos(yaw), Math.Sin(yaw), 0), gait.Speed, gait.Acceleration, gait.Braking);

    private static double SpeedOf(ArcRoller ball) => Distance(ball.Velocity, default);

    private static double Drive(ArcRoller ball, double from, double seconds, double yaw, ArcRollingGait gait)
    {
        int steps = (int)Math.Round(seconds / Step);
        for (int step = 1; step <= steps; step++)
        {
            ball.Advance(from + (step * Step), _ => Go(yaw, gait));
        }

        return from + (steps * Step);
    }

    // A ramp whose surface starts at the ground at a place along the X axis and rises at an angle, or past 90 degrees falls toward it.
    private static (Vector3 Half, Vector3D Center, double Pitch) Ramp(double x, double length, double degrees)
    {
        (double sin, double cos) = Math.SinCos(degrees * Math.PI / 180);
        double side = degrees > 90 ? -1 : 1;
        return (new Vector3((float)(length / 2), 5000, 50), new Vector3D(x + (cos * length / 2) + (sin * 50 * side), 0, (sin * length / 2) - (Math.Abs(cos) * 50)),
            degrees > 90 ? degrees - 180 : degrees);
    }

    // How alike two rotations are: 1 when they are the same.
    private static double Same(Quaternion a, Quaternion b) => Math.Abs((a.X * b.X) + (a.Y * b.Y) + (a.Z * b.Z) + (a.W * b.W));
}
