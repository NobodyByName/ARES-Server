using Ares.Raid.World.Enemies.Movement;
using Ares.Structs.Core.Geometry;

namespace Ares.Raid.Tests.World;

public sealed class ArcHoverControllerTests
{
    private const int Rate = 30;

    private static readonly ArcHoverTuning s_tuning = new();
    private static readonly ArcHoverSpeed s_speed = s_tuning.Speeds[2];
    private static readonly Vector3D s_start = new(1000, 2000, 5000);

    [Fact]
    public void A_hovering_arc_holds_its_height_and_place_under_gravity()
    {
        ArcHoverController hover = new(s_tuning, s_start, 30, 7);
        ArcHoverInput hold = new(s_start, 30, s_speed, false);
        double highest = double.NegativeInfinity;
        double lowest = double.PositiveInfinity;
        double drift = 0;
        double tilt = 0;
        double yawError = 0;
        double spin = 0;
        for (int i = 0; i < Rate * 60; i++)
        {
            hover.Step(hold);
            if (i < Rate * 5)
            {
                continue;
            }

            double height = hover.Body.Position.Z - s_start.Z;
            (highest, lowest) = (Math.Max(highest, height), Math.Min(lowest, height));
            drift = Math.Max(drift, Horizontal(Subtract(hover.Body.Position, s_start)));
            tilt = Math.Max(tilt, Tilt(hover.Body));
            yawError = Math.Max(yawError, Math.Abs(hover.Body.Rotation.Yaw - 30));
            spin = Math.Max(spin, Length(hover.Body.AngularVelocity) * 180 / Math.PI);
        }

        Report($"hover 55 s: height {lowest:F1}..{highest:F1} cm, drift {drift:F1} cm, tilt {tilt:F1} deg, yaw error {yawError:F2} deg, spin {spin:F1} deg/s");
        Assert.InRange(lowest, -100, 100);
        Assert.InRange(highest, -100, 100);
        Assert.InRange(drift, 0, 25);
        Assert.InRange(tilt, 0, 5);
        Assert.InRange(yawError, 0, 2);
    }

    [Fact]
    public void A_step_in_wanted_velocity_is_tracked_and_settles()
    {
        ArcHoverController hover = new(s_tuning, s_start, 0, 11);
        Vector3D wanted = new(300, 0, 0);
        for (int i = 0; i < Rate * 3; i++)
        {
            hover.Step(new ArcHoverInput(s_start, 0, s_speed, false));
        }

        double? reached = null;
        double overshoot = 0;
        double lateError = 0;
        double lateVertical = 0;
        for (int i = 0; i < Rate * 15; i++)
        {
            hover.Step(new ArcHoverInput(hover.DestinationForVelocity(wanted), 0, s_speed, true));
            Vector3D velocity = hover.Body.Velocity;
            double seconds = (i + 1) / (double)Rate;
            if (reached is null && velocity.X >= 0.9 * wanted.X)
            {
                reached = seconds;
            }

            overshoot = Math.Max(overshoot, velocity.X - wanted.X);
            if (seconds <= 10)
            {
                continue;
            }

            lateError = Math.Max(lateError, Math.Max(Math.Abs(velocity.X - wanted.X), Math.Abs(velocity.Y)));
            lateVertical = Math.Max(lateVertical, Math.Abs(velocity.Z));
        }

        Report($"velocity step 0 -> 300 cm/s: 90 % after {reached:F2} s, overshoot {overshoot:F1} cm/s, last 5 s horizontal error {lateError:F1} cm/s, vertical {lateVertical:F1} cm/s");
        Assert.NotNull(reached);
        Assert.InRange(reached.Value, 0, 2);
        Assert.InRange(overshoot, 0, 60);
        Assert.InRange(lateError, 0, 15);
    }

    [Theory]
    [InlineData(30)]
    [InlineData(60)]
    public void An_off_centre_hit_knocks_and_spins_it_and_it_recovers_its_attitude_and_place(int rate)
    {
        ArcHoverController hover = new(s_tuning with { StepSeconds = 1.0 / rate }, s_start, 0, 3);
        ArcHoverInput hold = new(s_start, 0, s_speed, false);
        for (int i = 0; i < rate * 5; i++)
        {
            hover.Step(hold);
        }

        // The smallest of the game's force magnitudes, sideways at a point 30 cm out and 20 cm up.
        Vector3D centre = hover.Body.Position;
        hover.Body.AddImpulseAtLocation(new Vector3D(10000, 0, 0), centre with { Y = centre.Y + 30, Z = centre.Z + 20 });
        double knockSpeed = Length(hover.Body.Velocity);
        double knockSpin = Length(hover.Body.AngularVelocity) * 180 / Math.PI;
        double maxTilt = 0;
        double maxDisplacement = 0;
        double maxYaw = 0;
        double? spinCalm = null;
        double spinSettled = 0;
        double levelSettled = 0;
        double yawSettled = 0;
        double placeSettled = 0;
        for (int i = 0; i < rate * 15; i++)
        {
            hover.Step(hold);
            double seconds = (i + 1) / (double)rate;
            double tilt = Tilt(hover.Body);
            double yaw = Math.Abs(hover.Body.Rotation.Yaw);
            double displacement = Length(Subtract(hover.Body.Position, s_start));
            (maxTilt, maxDisplacement, maxYaw) = (Math.Max(maxTilt, tilt), Math.Max(maxDisplacement, displacement), Math.Max(maxYaw, yaw));
            Vector3D spin = hover.Body.AngularVelocity;
            if (Length(spin) * 180 / Math.PI > 45)
            {
                spinSettled = seconds;
            }
            else
            {
                spinCalm ??= seconds;
            }

            if (tilt > 5)
            {
                levelSettled = seconds;
            }

            if (yaw > 5)
            {
                yawSettled = seconds;
            }

            if (Horizontal(Subtract(hover.Body.Position, s_start)) > 25 || Horizontal(hover.Body.Velocity) > 20)
            {
                placeSettled = seconds;
            }
        }

        Report($"{rate} Hz hit: {knockSpeed:F0} cm/s, {knockSpin:F0} deg/s; tilt {maxTilt:F1} deg, yaw {maxYaw:F0} deg, knocked {maxDisplacement:F0} cm");
        Report($"spin first calm {spinCalm:F2} s; settled: spin {spinSettled:F2} s, level {levelSettled:F2} s, yaw {yawSettled:F2} s, place {placeSettled:F2} s");
        Assert.InRange(knockSpeed, 240, 260);
        Assert.InRange(knockSpin, 300, 720);
        Assert.InRange(maxTilt, 10, 90);
        Assert.InRange(spinCalm ?? double.PositiveInfinity, 0.1, 1.5);
        Assert.InRange(spinSettled, 0.1, 10);
        Assert.InRange(levelSettled, 0.1, 10);
        Assert.InRange(yawSettled, 0.1, 10);
        Assert.InRange(placeSettled, 1, 10);
    }

    [Fact]
    public void It_is_deterministic_for_its_seed()
    {
        Assert.Equal(Run(5), Run(5));
        Assert.NotEqual(Run(5), Run(6));
    }

    private static List<(Vector3D Position, Quaternion Orientation)> Run(int seed)
    {
        ArcHoverController hover = new(s_tuning, s_start, 0, seed);
        List<(Vector3D, Quaternion)> trace = [];
        for (int i = 0; i < Rate * 4; i++)
        {
            if (i == Rate)
            {
                hover.Body.AddImpulseAtLocation(new Vector3D(0, 5000, 0), hover.Body.Position with { X = hover.Body.Position.X + 25 });
            }

            hover.Step(new ArcHoverInput(hover.DestinationForVelocity(new Vector3D(200, 100, 0)), 45, s_speed, true));
            trace.Add((hover.Body.Position, hover.Body.Orientation));
        }

        return trace;
    }

    private static double Tilt(ArcRigidBody body) => Math.Acos(Math.Clamp(body.Up.Z, -1, 1)) * 180 / Math.PI;

    private static Vector3D Subtract(Vector3D left, Vector3D right) => new(left.X - right.X, left.Y - right.Y, left.Z - right.Z);

    private static double Length(Vector3D value) => Math.Sqrt((value.X * value.X) + (value.Y * value.Y) + (value.Z * value.Z));

    private static double Horizontal(Vector3D value) => Math.Sqrt((value.X * value.X) + (value.Y * value.Y));

    private static void Report(FormattableString text) => TestContext.Current.TestOutputHelper?.WriteLine(FormattableString.Invariant(text));
}
