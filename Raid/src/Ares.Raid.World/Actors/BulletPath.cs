using System.Numerics;
using Ares.Raid.World.Collision;
using Ares.Raid.World.Enemies.Abilities;
using Ares.Raid.World.Enemies.Movement;
using Ares.Structs.Core.Geometry;

namespace Ares.Raid.World.Actors;

/// <summary>
/// The gravity-curved path of a projectile, flown one straight stretch at a time, so that whoever flies it can look on each
/// stretch for what stands there at that moment. It ends at its world impact, at its range, or where it is stopped.
/// </summary>
public sealed class BulletPath
{
    // Distance left (cm) at which it counts as at its range.
    private const double RangeEnd = 0.01;

    private readonly double _gravityZ;
    private readonly double _step;
    private Double3 _from;
    private Double3 _position;
    private Double3 _velocity;
    private double _left;
    private double _stretch;

    /// <summary>A projectile leaving its muzzle.</summary>
    /// <param name="start">Muzzle position, in world centimetres.</param>
    /// <param name="velocity">Initial velocity, in centimetres per second.</param>
    /// <param name="range">Range, in centimetres travelled.</param>
    /// <param name="gravityScale">Gravity scale (1 = world gravity).</param>
    /// <param name="impact">Where it hits the world if nothing stops it before (<see cref="ArcBulletTrace"/>).</param>
    public BulletPath(Vector3D start, Vector3 velocity, double range, double gravityScale, ArcBulletImpact? impact)
    {
        _from = _position = Double3.From(start);
        _velocity = Double3.From(velocity);
        _left = range;
        _gravityZ = ArcHoverTuning.GravityZ * gravityScale;
        _step = ArcBulletTrace.StepSeconds(_gravityZ);
        Impact = impact;
    }

    /// <summary>Where it hits the world if nothing stops it before.</summary>
    public ArcBulletImpact? Impact { get; }

    /// <summary>Where it is, in world centimetres.</summary>
    public Vector3D Location => _position.ToVector3D();

    /// <summary>Its velocity, in centimetres per second.</summary>
    public Vector3D Velocity => _velocity.ToVector3D();

    /// <summary>How long it has flown, in seconds.</summary>
    public double Seconds { get; private set; }

    /// <summary>Whether it has ended: stopped, at its world impact or at its range.</summary>
    public bool Ended { get; private set; }

    /// <summary>Whether it ended where it hits the world.</summary>
    public bool HitWorld => Ended && Impact is { } impact && Seconds >= impact.Seconds;

    /// <summary>Flies the next straight stretch, no further than a time after the shot.</summary>
    /// <param name="until">Seconds since the shot; infinite to fly it to its end.</param>
    /// <param name="stretch">Where the stretch starts and ends, in world centimetres.</param>
    /// <returns>Whether it flew one; false once it is at that time or has ended.</returns>
    public bool Fly(double until, out (Vector3D From, Vector3D To) stretch)
    {
        stretch = default;
        double end = Math.Min(until, Impact?.Seconds ?? double.PositiveInfinity);
        if (Ended || Seconds >= end)
        {
            Ended |= Impact is { } impact && Seconds >= impact.Seconds;
            return false;
        }

        double step = Math.Min(Math.Min(_step, end - Seconds), _left / _velocity.Length());
        if (!double.IsFinite(step))
        {
            Ended = true;
            return false;
        }

        Double3 chord = (_velocity * step) + new Double3(0, 0, _gravityZ * step * step / 2);
        _from = _position;
        _position += chord;
        _velocity += new Double3(0, 0, _gravityZ * step);
        _left -= chord.Length();
        _stretch = step;
        Seconds = step < end - Seconds ? Seconds + step : end;
        Ended = _left <= RangeEnd || (Impact is { } hit && Seconds >= hit.Seconds);
        stretch = (_from.ToVector3D(), _position.ToVector3D());
        return true;
    }

    /// <summary>Stops it at a point of the stretch it flew last.</summary>
    /// <param name="point">The point, in world centimetres.</param>
    /// <returns>How long it had flown there, in seconds.</returns>
    public double Stop(Vector3D point)
    {
        double length = (_position - _from).Length();
        double left = length > 0 ? (_position - Double3.From(point)).Length() / length : 0;
        Seconds = Math.Max(Seconds - (_stretch * left), 0);
        _position = Double3.From(point);
        Ended = true;
        return Seconds;
    }
}
