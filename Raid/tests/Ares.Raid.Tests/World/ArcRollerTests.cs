using System.Numerics;
using Ares.Common.Game.Enemies;
using Ares.Common.Maps;
using Ares.Raid.Tests.World.Collision;
using Ares.Raid.World.Actors;
using Ares.Raid.World.Collision;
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
    public void It_speeds_up_and_brakes_within_its_limits_and_stops_dead()
    {
        ArcRoller ball = Settled(s_floor, default);
        double time = 1;
        double last = 0;
        double fastest = 0;
        for (int step = 0; step < 90; step++)
        {
            ball.Advance(time += Step, _ => Go(0, s_pop.Chase));
            double speed = SpeedOf(ball);
            Assert.InRange(speed - last, -1e-6, (s_pop.Chase.Acceleration * Step) + 1e-6);
            (last, fastest) = (speed, Math.Max(fastest, speed));
        }

        Assert.Equal(s_pop.Chase.Speed, fastest, 1e-6);
        double from = ball.Location.X;
        while (!ball.Stopped)
        {
            ball.Advance(time += Step, _ => ArcRollerDrive.Hold(s_pop.StopBraking));
            Assert.InRange(last - SpeedOf(ball), 0, (s_pop.StopBraking * Step) + 1e-6);
            last = SpeedOf(ball);
        }

        Assert.InRange(ball.Location.X - from, 440, 500);
        Assert.InRange(ball.Location.Z, s_pop.BodyRadius, s_pop.BodyRadius + 0.2);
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
            ball.Advance(time += Step, _ => Go(Math.PI, s_pop.Chase));
            double most = Math.Min(s_pop.TurnRate, s_pop.Grip / speed) * Step;
            Assert.InRange(Math.Abs(Math.IEEERemainder(ball.Heading - facing, 2 * Math.PI)), 0, most + 1e-9);
            Assert.InRange(Math.Abs(Math.IEEERemainder(Math.Atan2(ball.Velocity.Y, ball.Velocity.X) - before, 2 * Math.PI)), 0, (2 * most) + 1e-9);
            facing = ball.Heading;
        }

        Assert.Equal(Math.PI, Math.Abs(facing), 1e-6);
        Assert.True(ball.Velocity.X < -s_pop.Chase.Speed / 2);
    }

    [Fact]
    public void It_rolls_without_slipping_while_its_heading_does_not_spin()
    {
        ArcRoller ball = Settled(s_floor, default);
        double time = Drive(ball, 1, 2, Math.PI / 6, s_pop.Idle);
        Vector3D velocity = ball.Pose.Velocity;
        Vector3D spin = ball.AngularVelocity;
        Assert.Equal(s_pop.Idle.Speed, Speed(ball.Pose), 1e-3);
        Assert.Equal(s_pop.BodyRadius, Speed(ball.Pose) / Distance(spin, default), 1e-3);
        // Square to its travel and level: up x velocity / radius.
        Assert.Equal(-velocity.Y / s_pop.BodyRadius, spin.X, 1e-6);
        Assert.Equal(velocity.X / s_pop.BodyRadius, spin.Y, 1e-6);
        Assert.Equal(0, spin.Z, 1e-6);
        Assert.Equal((Math.PI / 6, 0.0, 0.0), (ball.Pose.Yaw, ball.Pose.Pitch, ball.Pose.Roll));

        // One full turn takes one circumference, and brings it back to how it was turned.
        Quaternion turned = ball.Rotation;
        double half = Math.PI * s_pop.BodyRadius / s_pop.Idle.Speed;
        ball.Advance(time += half, _ => Go(Math.PI / 6, s_pop.Idle));
        Assert.InRange(Same(turned, ball.Rotation), 0, 0.02);
        ball.Advance(time + half, _ => Go(Math.PI / 6, s_pop.Idle));
        Assert.InRange(Same(turned, ball.Rotation), 0.999, 1.0001);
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

        Assert.Equal(s_pop.Idle.Speed * s_pop.SlopeFactor(20), climbing, 1);
        Assert.Equal(s_pop.Idle.Speed * s_pop.SlopeFactor(-20), sinking, 1);
        Assert.True(ball.Location.X > 3800);

        ArcRoller holding = Settled(hill, new Vector3D(900, 0, 400));
        Assert.True(holding.Asleep);
        // It bounced a little way down the slope as it dropped on it.
        Assert.InRange(holding.Location.X, 800, 950);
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
        Assert.InRange(Speed(ball.Pose), 0, 1);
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
            ball.Advance(time += Step, _ => Go(0, s_pop.Idle));
            left ??= ball.OnGround ? null : time;
            landed = left is not null && ball.Location.Z < s_pop.BodyRadius + 1 ? time : null;
        }

        // 300 cm take sqrt(2 h / g) = 0.78 s.
        Assert.NotNull(landed);
        Assert.InRange(landed.Value - left!.Value, 0.7, 0.85);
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
            ball.Advance(time += Step, _ => ArcRollerDrive.Hold(s_pop.StopBraking, 2));
        }

        Assert.Equal(queries, ball.MapQueries);
        Assert.Equal((rest.Location, default), (ball.Pose.Location, ball.Pose.Velocity));
        Assert.Equal(2, ball.Pose.Yaw, 1e-9);
        ball.Push(new Vector3D(100, 0, 0), false);
        Assert.False(ball.Asleep);
        ball.Advance(time + 1, null);
        Assert.True(ball.MapQueries > queries);
        Assert.True(ball.Location.X > 1);
        Assert.True(ball.Asleep);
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
        Assert.InRange(ball.Velocity.Y, knock * 0.9, knock);
        Assert.InRange(ball.Location.Y, 50, 150);
        Assert.Equal(s_pop.BodyRadius, Speed(ball.Pose) / Distance(ball.AngularVelocity, default), 0.1);
        ball.Advance(time + 1.5, _ => Go(0, s_pop.Idle));
        Assert.Equal(0, ball.Velocity.Y, 1e-6);
        Assert.Equal(s_pop.Idle.Speed, ball.Velocity.X, 1e-3);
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
