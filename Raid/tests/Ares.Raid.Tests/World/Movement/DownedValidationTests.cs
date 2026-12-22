using System.Globalization;
using Ares.Raid.World.Movement;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Movement;
using Ares.Structs.Game.Pendulum;

namespace Ares.Raid.Tests.World.Movement;

/// <summary>
/// The crawl step against reference ticks of a downed character: each row gives the control yaw, the eight-way input
/// direction and whether it is held at full strength, the ground normal the node reads (the one found on the tick
/// before), the velocity before the tick and after it
/// (world units per second, quantized to about 2.9 per axis), and the slope input scalar the downed node stored. The
/// crawl keeps its whole speed along the slope, so its own (horizontal) speed is compared with the whole speed after the
/// tick, within <see cref="SpeedTolerance"/>; its direction with the horizontal direction after the tick, within
/// <see cref="HeadingTolerance"/> degrees above <see cref="HeadingSpeed"/>; its slope scalar, on ground steeper than the
/// slope start, within <see cref="ScalarTolerance"/>.
/// </summary>
public sealed class DownedValidationTests
{
    private const double Tick = 1.0 / 30;
    private const double SpeedTolerance = 6;
    private const double HeadingTolerance = 6;
    private const double HeadingSpeed = 30;
    private const double ScalarTolerance = 0.006;

    private static readonly Row[] s_rows =
    [
        new(-70.5, 1, 1, 0.1024, -0.0864, 0.991, 23.4, -61.5, -2.9, 35.2, -93.8, -5.9, 1.0),
        new(-91.9, 4, 1, -0.179, -0.3274, 0.9278, 55.7, -79.1, -17.6, 73.3, -64.5, -14.7, 0.9702),
        new(-83, 6, 1, -0.3374, -0.3643, 0.868, 76.2, -46.9, 2.9, 82.1, -55.7, 8.8, 0.9912),
        new(-67.8, 1, 1, -0.1046, -0.5159, 0.8502, 35.2, -82.1, -44, 35.2, -82.1, -44, 1.0),
        new(-60.1, 6, 1, 0.1828, -0.3253, 0.9278, 90.8, -32.2, -29.3, 90.8, -29.3, -29.3, 1.0),
        new(-162.7, 2, 1, 0.2567, -0.2047, 0.9446, 32.2, -44, -23.4, 64.5, -32.2, -23.4, 1.0),
        new(158.8, 0, 0, 0.2574, -0.2336, 0.9377, 0, 0, 0, 0, 0, 0, 1.0),
        new(158.8, 2, 1, 0.2574, -0.2336, 0.9377, 32.2, -8.8, -2.9, 61.5, -20.5, -11.7, 1.0),
        new(144.4, 0, 0, 0.2571, -0.2884, 0.9223, 32.2, -41, -29.3, 11.7, -14.7, -14.7, 1.0),
        new(-173, 2, 1, 0.2606, -0.2852, 0.9223, 0, 0, 0, 35.2, 5.9, -2.9, 1.0),
        new(-170.4, 8, 1, 0.2606, -0.2852, 0.9223, 64.5, 8.8, -8.8, 90.8, -11.7, -17.6, 1.0),
        new(-137.5, 0, 0, 0.1064, -0.3916, 0.914, 87.9, -44, -26.4, 49.8, -23.4, -23.4, 1.0),
        new(-137.5, 0, 0, 0.1064, -0.3916, 0.914, 20.5, -8.8, -11.7, 0, 0, 0, 1.0),
        new(-113.5, 4, 1, 0.1109, -0.3904, 0.914, 29.3, -14.7, -2.9, 58.6, -26.4, -11.7, 1.0),
        new(-83.8, 0, 0, 0.1064, -0.3916, 0.914, 99.6, -11.7, -20.5, 58.6, -5.9, -14.7, 1.0),
        new(-83.8, 0, 0, 0.1064, -0.3916, 0.914, 20.5, 0, -5.9, 0, 0, 0, 1.0),
        new(-79.9, 6, 1, 0.1109, -0.3904, 0.914, 26.4, -17.6, -2.9, 52.7, -35.2, -11.7, 1.0),
        new(-79.9, 0, 0, 0.0995, -0.3721, 0.9228, 64.5, -67.4, -32.2, 38.1, -38.1, -26.4, 1.0),
        new(-79.9, 0, 0, 0.0995, -0.3721, 0.9228, 14.7, -11.7, -14.7, 0, 0, 0, 1.0),
        new(-73.1, 6, 1, 0.1064, -0.3916, 0.914, 0, 0, 0, 29.3, -14.7, -5.9, 1.0),
        new(-71.4, 6, 1, 0.0995, -0.3721, 0.9228, 58.6, -29.3, -11.7, 87.9, -44, -20.5, 1.0),
        new(-82.8, 4, 1, -0.3053, -0.5175, 0.7994, 23.4, -108.4, -52.7, 41, -67.4, -29.3, 0.8545),
        new(-82.8, 4, 1, -0.2699, -0.4683, 0.8414, 41, -67.4, -29.3, 67.4, -55.7, -20.5, 0.8877),
        new(-86.1, 4, 1, -0.1368, -0.6266, 0.7673, 85, -14.7, 5.9, 93.8, -8.8, -5.9, 0.9331),
        new(-86.1, 4, 1, -0.0109, -0.6192, 0.7851, 93.8, -8.8, -5.9, 99.6, -5.9, -11.7, 0.9839),
        new(-170.4, 4, 1, -0.1701, -0.1857, 0.9678, 0, 0, 0, 5.9, -32.2, -2.9, 1.0),
        new(-170.4, 4, 1, -0.1723, -0.1836, 0.9678, 11.7, -64.5, -5.9, 17.6, -96.7, -11.7, 1.0),
        new(-117.4, 1, 1, 0.0, 0.0, 1, -44, -87.9, 0, -44, -87.9, 0, 1.0),
        new(161.5, 4, 1, -0.1295, -0.0641, 0.9895, -29.3, -93.8, -8.8, -29.3, -93.8, -8.8, 1.0),
        new(-35.6, 3, 1, -0.2954, 0.4809, 0.8256, -38.1, -76.2, 35.2, -41, -73.3, 32.2, 0.9194),
        new(-88.1, 1, 1, 0.0, 0.0, 1, 2.9, -99.6, 0, 2.9, -99.6, 0, 0.9946),
        new(-91.9, 1, 1, 0.0, 0.0, 1, 0, -99.6, 2.9, 0, -99.6, 2.9, 0.9946),
        new(-92, 1, 1, -0.0102, 0.1216, 0.9925, -2.9, -96.7, 11.7, -2.9, -96.7, 11.7, 0.9946),
        new(-140.4, 4, 1, -0.0128, 0.0991, 0.995, 49.8, -85, 8.8, 52.7, -82.1, 8.8, 0.9946),
        new(-107, 1, 1, -0.0088, 0.1217, 0.9925, 8.8, -96.7, 11.7, -2.9, -96.7, 11.7, 0.9946),
        new(-105.4, 1, 1, 0.0632, 0.1571, 0.9856, 0, -96.7, 17.6, -5.9, -96.7, 17.6, 0.9946),
        new(-169.1, 0, 0, 0.2699, 0.4683, 0.8414, 0, 0, 0, 0, 0, 0, 1.0),
    ];

    [Fact]
    public void The_crawl_matches_the_reference_ticks()
    {
        List<string> misses = [];
        foreach ((Row row, int index) in s_rows.Select((row, index) => (row, index)))
        {
            double yaw = row.YawDegrees * Math.PI / 180;
            Vector3D normal = new(row.NormalX, row.NormalY, row.NormalZ);
            DownedStep step = DownedMovement.Step(TestGameData.Data, new DownedState(Ticks: 60),
                new DownedInput(Input(row.Direction, row.Held), yaw, true, false, true, normal), Crawl(row.Before), Tick, steerAboveMaximum: true, fixBrakingOvershoot: true);
            double speed = Length(step.Velocity);
            double expected = Length(row.After);
            if (Math.Abs(speed - expected) > SpeedTolerance)
            {
                misses.Add(string.Create(CultureInfo.InvariantCulture, $"row {index}: speed {speed:F1}, expected {expected:F1}"));
            }

            if (expected > HeadingSpeed && Math.Abs(Degrees(Heading(step.Velocity) - Heading(row.After))) > HeadingTolerance)
            {
                misses.Add(string.Create(CultureInfo.InvariantCulture, $"row {index}: heading {Degrees(Heading(step.Velocity)):F1}, expected {Degrees(Heading(row.After)):F1}"));
            }

            if (DownedMovement.SlopeDegrees(normal) > DownedMovementParameters.SlopeStartDegrees && Math.Abs((step.SlopeInputScalar ?? 1) - row.Scalar) > ScalarTolerance)
            {
                misses.Add(string.Create(CultureInfo.InvariantCulture, $"row {index}: slope scalar {step.SlopeInputScalar:F4}, expected {row.Scalar:F4}"));
            }
        }

        Assert.Empty(misses);
    }

    // The crawl's own velocity before a tick: the reference velocity's horizontal direction at its whole speed.
    private static Vector3D Crawl(Vector3D velocity)
    {
        double horizontal = Math.Sqrt((velocity.X * velocity.X) + (velocity.Y * velocity.Y));
        if (horizontal <= 0)
        {
            return default;
        }

        double scale = Length(velocity) / horizontal;
        return new Vector3D(velocity.X * scale, velocity.Y * scale, 0);
    }

    private static MovementInput Input(int direction, bool held)
    {
        const sbyte Full = PendulumInput.MovementAxisMaximum;
        (sbyte forward, sbyte right) = held
            ? (InputDirection)direction switch
            {
                InputDirection.Forward => (Full, (sbyte)0),
                InputDirection.Backward => ((sbyte)-Full, (sbyte)0),
                InputDirection.Left => ((sbyte)0, (sbyte)-Full),
                InputDirection.Right => ((sbyte)0, Full),
                InputDirection.ForwardLeft => (Full, (sbyte)-Full),
                InputDirection.ForwardRight => (Full, Full),
                InputDirection.BackwardLeft => ((sbyte)-Full, (sbyte)-Full),
                InputDirection.BackwardRight => ((sbyte)-Full, Full),
                _ => ((sbyte)0, (sbyte)0),
            }
            : ((sbyte)0, (sbyte)0);
        return new MovementInput(0, forward, right, MovementButtons.None);
    }

    private static double Length(Vector3D vector) => Math.Sqrt((vector.X * vector.X) + (vector.Y * vector.Y) + (vector.Z * vector.Z));

    private static double Heading(Vector3D vector) => Math.Atan2(vector.Y, vector.X);

    private static double Degrees(double radians) => Math.IEEERemainder(radians, 2 * Math.PI) * 180 / Math.PI;

    private readonly record struct Row(
        double YawDegrees,
        int Direction,
        int Strength,
        double NormalX,
        double NormalY,
        double NormalZ,
        double BeforeX,
        double BeforeY,
        double BeforeZ,
        double AfterX,
        double AfterY,
        double AfterZ,
        double Scalar)
    {
        public bool Held => Strength != 0;

        public Vector3D Before => new(BeforeX, BeforeY, BeforeZ);

        public Vector3D After => new(AfterX, AfterY, AfterZ);
    }
}
