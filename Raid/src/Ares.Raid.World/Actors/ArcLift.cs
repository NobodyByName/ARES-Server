using System.Globalization;
using Ares.Structs.Core.Geometry;

namespace Ares.Raid.World.Actors;

/// <summary>How far and how fast an operator has an ARC carried.</summary>
/// <param name="Up">How far up, in centimetres.</param>
/// <param name="Speed">How fast, in centimetres per second.</param>
/// <param name="Ahead">How far along the way it faces once it is up, in centimetres.</param>
public sealed record ArcLiftOrder(double Up, double Speed, double Ahead)
{
    /// <summary>Seconds before the ARC sets off, to get on.</summary>
    public const double WaitSeconds = 10;

    /// <summary>Seconds it stays at the far end.</summary>
    public const double StaySeconds = 10;

    // The limits, in metres and metres per second.
    private const double MostMetres = 200;
    private const double MostSpeed = 20;
    private const double UsualSpeed = 3;

    /// <summary>What an order may say, for an operator who asked for something else.</summary>
    public static string Limits { get; } = string.Create(CultureInfo.InvariantCulture,
        $"An ARC goes up by more than 0 and at most {MostMetres:0} metres, at more than 0 and at most {MostSpeed:0} m/s, and 0 to {MostMetres:0} metres ahead.");

    /// <summary>An order in metres and metres per second.</summary>
    /// <param name="up">How far up.</param>
    /// <param name="speed">How fast, or null for the usual speed.</param>
    /// <param name="ahead">How far ahead, or null for not at all.</param>
    /// <returns>The order, or null outside the <see cref="Limits"/>.</returns>
    public static ArcLiftOrder? Of(double up, double? speed, double? ahead) =>
        up is > 0 and <= MostMetres && (speed ?? UsualSpeed) is > 0 and <= MostSpeed and var fast && (ahead ?? 0) is >= 0 and <= MostMetres and var along
            ? new ArcLiftOrder(up * 100, fast * 100, along * 100)
            : null;
}

/// <summary>A lift that was ordered.</summary>
/// <param name="Seconds">How long it takes until the ARC is back.</param>
/// <param name="Above">A place above the middle of the ARC before it sets off, to drop onto it from.</param>
public readonly record struct ArcLiftFlight(double Seconds, Vector3D Above);

/// <summary>
/// Carries an ARC as it stands: it waits, goes up, then ahead, stays and comes back the same way. It speeds up and slows down
/// gently, so that nothing on it is thrown off. Only an operator starts one.
/// </summary>
internal sealed class ArcLift
{
    // How it speeds up and slows down, in centimetres per second squared: well below what a character falls with.
    private const double Acceleration = 300;

    private readonly double _startsAt;
    private readonly Stretch[] _stretches;

    /// <summary>A lift that starts now.</summary>
    /// <param name="order">How far and how fast.</param>
    /// <param name="yaw">The way the ARC faces, in radians.</param>
    /// <param name="now">Raid clock, in seconds.</param>
    public ArcLift(ArcLiftOrder order, double yaw, double now)
    {
        Vector3D up = new(0, 0, order.Up);
        Vector3D far = new(order.Ahead * Math.Cos(yaw), order.Ahead * Math.Sin(yaw), order.Up);
        _startsAt = now;
        _stretches =
        [
            new Stretch(default, default, order.Speed, ArcLiftOrder.WaitSeconds),
            new Stretch(default, up, order.Speed, 0),
            new Stretch(up, far, order.Speed, 0),
            new Stretch(far, far, order.Speed, ArcLiftOrder.StaySeconds),
            new Stretch(far, up, order.Speed, 0),
            new Stretch(up, default, order.Speed, 0),
        ];
    }

    /// <summary>How long it takes, in seconds.</summary>
    public double Seconds => _stretches.Sum(static stretch => stretch.Seconds);

    /// <summary>How far it carries the ARC from its place now, in centimetres.</summary>
    public Vector3D Offset { get; private set; }

    /// <summary>How fast, in centimetres per second.</summary>
    public Vector3D Velocity { get; private set; }

    /// <summary>Moves it on.</summary>
    /// <param name="now">Raid clock, in seconds.</param>
    /// <returns>False once the ARC is back.</returns>
    public bool Advance(double now)
    {
        double left = Math.Max(0, now - _startsAt);
        foreach (Stretch stretch in _stretches)
        {
            if (left < stretch.Seconds)
            {
                (Offset, Velocity) = stretch.At(left);
                return true;
            }

            left -= stretch.Seconds;
        }

        (Offset, Velocity) = (default, default);
        return false;
    }

    /// <summary>Where it carries something of the ARC.</summary>
    /// <param name="place">Its place without the lift.</param>
    /// <returns>Its place now.</returns>
    public Vector3D Carried(Vector3D place) => new(place.X + Offset.X, place.Y + Offset.Y, place.Z + Offset.Z);

    // A straight way from rest to rest, or a stay of some seconds.
    private readonly struct Stretch
    {
        private readonly Vector3D _from;
        private readonly Vector3D _way;
        private readonly double _length;
        private readonly double _fastest;
        private readonly double _speedUp;

        public Stretch(Vector3D from, Vector3D to, double speed, double stay)
        {
            (_from, _way) = (from, new Vector3D(to.X - from.X, to.Y - from.Y, to.Z - from.Z));
            _length = Math.Sqrt((_way.X * _way.X) + (_way.Y * _way.Y) + (_way.Z * _way.Z));
            _fastest = Math.Min(speed, Math.Sqrt(_length * Acceleration));
            _speedUp = _fastest / Acceleration;
            Seconds = _length > 0 ? (_length / _fastest) + _speedUp : stay;
        }

        public double Seconds { get; }

        public (Vector3D Offset, Vector3D Velocity) At(double seconds)
        {
            if (!(_length > 0))
            {
                return (_from, default);
            }

            double left = Seconds - seconds;
            double speed = Math.Min(_fastest, Acceleration * Math.Min(seconds, left));
            double gone = seconds < _speedUp ? speed * seconds / 2
                : left < _speedUp ? _length - (speed * left / 2)
                : _fastest * (seconds - (_speedUp / 2));
            return (Along(_from, gone / _length), Along(default, speed / _length));
        }

        private Vector3D Along(Vector3D from, double share) => new(from.X + (_way.X * share), from.Y + (_way.Y * share), from.Z + (_way.Z * share));
    }
}
