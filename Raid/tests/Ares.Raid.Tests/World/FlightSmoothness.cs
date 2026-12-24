using Ares.Raid.World.Enemies.Movement;
using Ares.Structs.Core.Geometry;

namespace Ares.Raid.Tests.World;

/// <summary>
/// Measures how steadily an ARC flies from its poses sampled at a fixed interval: how far it tilts, and how often its tilt,
/// heading, speed and direction of travel swing back and forth (a turn in one of them that undoes more than a small
/// threshold of the swing before it counts as a reversal, so slow steady changes and sensor-size noise do not count).
/// </summary>
internal sealed class FlightSmoothness
{
    // Swings smaller than these do not count as reversals: tilt and heading in degrees, speed in cm/s, direction of travel in degrees.
    private const double TiltSwing = 2;
    private const double YawSwing = 3;
    private const double SpeedSwing = 50;
    private const double CourseSwing = 10;

    // The direction of travel counts only above this horizontal speed (cm/s).
    private const double CourseSpeed = 150;

    private readonly List<double> _tilts = [];
    private readonly Reversals _tilt = new(TiltSwing);
    private readonly Reversals _yaw = new(YawSwing);
    private readonly Reversals _speed = new(SpeedSwing);
    private readonly Reversals _course = new(CourseSwing);
    private double? _lastYaw;
    private double _unwrappedYaw;
    private double? _lastCourse;
    private double _unwrappedCourse;

    // Seconds sampled.
    private double _seconds;

    /// <summary>Fastest horizontal speed sampled, in cm/s.</summary>
    public double FastestSpeed { get; private set; }

    // Greatest tilt sampled, in degrees.
    private double MaxTilt => _tilts.Count == 0 ? 0 : _tilts.Max();

    /// <summary>The 95th percentile tilt, in degrees.</summary>
    public double Tilt95 => Percentile(_tilts, 0.95);

    /// <summary>Tilt reversals per second.</summary>
    public double TiltReversals => Rate(_tilt.Count);

    /// <summary>Heading reversals per second.</summary>
    public double YawReversals => Rate(_yaw.Count);

    /// <summary>Speed reversals (surges) per second.</summary>
    public double SpeedReversals => Rate(_speed.Count);

    /// <summary>Reversals of the direction of travel (weaves) per second.</summary>
    public double CourseReversals => Rate(_course.Count);

    /// <summary>Takes one sample.</summary>
    /// <param name="pose">The pose.</param>
    /// <param name="interval">Seconds since the last sample.</param>
    public void Add(ArcPose pose, double interval)
    {
        _seconds += interval;
        double tilt = Math.Acos(Math.Clamp(Math.Cos(pose.Pitch) * Math.Cos(pose.Roll), -1, 1)) * 180 / Math.PI;
        _tilts.Add(tilt);
        _tilt.Add(tilt);
        double yaw = pose.Yaw * 180 / Math.PI;
        _unwrappedYaw += _lastYaw is { } last ? Math.IEEERemainder(yaw - last, 360) : yaw;
        _lastYaw = yaw;
        _yaw.Add(_unwrappedYaw);
        Vector3D velocity = pose.Velocity;
        double speed = Math.Sqrt((velocity.X * velocity.X) + (velocity.Y * velocity.Y));
        FastestSpeed = Math.Max(FastestSpeed, speed);
        _speed.Add(speed);
        if (speed < CourseSpeed)
        {
            (_lastCourse, _unwrappedCourse) = (null, 0);
            _course.Restart();
            return;
        }

        double course = Math.Atan2(velocity.Y, velocity.X) * 180 / Math.PI;
        _unwrappedCourse += _lastCourse is { } previous ? Math.IEEERemainder(course - previous, 360) : course;
        _lastCourse = course;
        _course.Add(_unwrappedCourse);
    }

    /// <summary>The measures on one line.</summary>
    public override string ToString() => FormattableString.Invariant(
        $"tilt p95 {Tilt95:0.0} max {MaxTilt:0.0} deg; reversals/s tilt {TiltReversals:0.00} yaw {YawReversals:0.00} speed {SpeedReversals:0.00} course {CourseReversals:0.00}; fastest {FastestSpeed:0} cm/s");

    private double Rate(int count) => _seconds > 0 ? count / _seconds : 0;

    private static double Percentile(List<double> values, double share)
    {
        if (values.Count == 0)
        {
            return 0;
        }

        double[] sorted = [.. values.Order()];
        return sorted[Math.Min(sorted.Length - 1, (int)(share * sorted.Length))];
    }

    // Counts the turns of a value that undo more than a swing of its run since the last turn.
    private sealed class Reversals(double swing)
    {
        private double? _extreme;
        private int _direction;

        public int Count { get; private set; }

        public void Restart() => (_extreme, _direction) = (null, 0);

        public void Add(double value)
        {
            if (_extreme is not { } extreme)
            {
                _extreme = value;
                return;
            }

            int way = Math.Sign(value - extreme);
            if (_direction == 0)
            {
                if (Math.Abs(value - extreme) >= swing)
                {
                    (_direction, _extreme) = (way, value);
                }

                return;
            }

            if (way == _direction)
            {
                _extreme = value;
            }
            else if (Math.Abs(value - extreme) >= swing)
            {
                Count++;
                (_direction, _extreme) = (way, value);
            }
        }
    }
}
