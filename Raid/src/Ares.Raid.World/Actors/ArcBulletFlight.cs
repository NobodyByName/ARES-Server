using System.Numerics;
using Ares.Common.Game.Enemies;
using Ares.Raid.World.Collision;
using Ares.Structs.Core.Geometry;

namespace Ares.Raid.World.Actors;

/// <summary>A player a bullet flew into.</summary>
/// <param name="Target">The player's target component (<see cref="ArcSensedPlayer.Target"/>).</param>
/// <param name="Entry">Where it entered their capsule.</param>
/// <param name="Seconds">How long it had flown.</param>
public readonly record struct ArcBulletContact(ulong Target, ArcCapsuleEntry Entry, double Seconds);

/// <summary>
/// An ARC's bullet on its way: its gravity-curved path, flown a stretch at a time against where the players stand during
/// that stretch, so a slow bullet can be dodged and one that misses its target can hit another player. It ends in the first
/// player it enters, at its world impact, or at its range.
/// </summary>
public sealed class ArcBulletFlight
{
    // Distance left (cm) at which it counts as at its range.
    private const double RangeEnd = 0.01;

    private readonly ArcShootingProfile _profile;
    private readonly double _gravityZ;
    private readonly double _step;
    private Double3 _position;
    private Double3 _velocity;
    private double _left;

    /// <summary>A bullet leaving its muzzle.</summary>
    /// <param name="start">Muzzle position, in world centimetres.</param>
    /// <param name="velocity">Initial velocity, in centimetres per second.</param>
    /// <param name="range">Range, in centimetres travelled.</param>
    /// <param name="gravityScale">Gravity scale (1 = world gravity).</param>
    /// <param name="impact">Where it hits the world if it meets no player before (<see cref="ArcBulletTrace"/>).</param>
    /// <param name="profile">The ARC's shooting profile: the size of a player's capsule.</param>
    public ArcBulletFlight(Vector3D start, Vector3 velocity, double range, double gravityScale, ArcBulletImpact? impact, ArcShootingProfile profile)
    {
        _profile = profile ?? throw new ArgumentNullException(nameof(profile));
        _position = Double3.From(start);
        _velocity = Double3.From(velocity);
        _left = range;
        _gravityZ = ArcHoverTuning.GravityZ * gravityScale;
        _step = ArcBulletTrace.StepSeconds(_gravityZ);
        Impact = impact;
    }

    /// <summary>Where it hits the world if it meets no player before.</summary>
    public ArcBulletImpact? Impact { get; }

    /// <summary>Where it is, in world centimetres.</summary>
    public Vector3D Location => _position.ToVector3D();

    /// <summary>Its velocity, in centimetres per second.</summary>
    public Vector3D Velocity => _velocity.ToVector3D();

    /// <summary>How long it has flown, in seconds.</summary>
    public double Seconds { get; private set; }

    /// <summary>Whether it has ended: in a player, at its world impact or at its range.</summary>
    public bool Ended { get; private set; }

    /// <summary>Flies it on to a time after its shot; an ended bullet stays where it is.</summary>
    /// <param name="until">Seconds since its shot; infinite to fly it to its end.</param>
    /// <param name="players">The players, where they stand now; those down or dead are passed through.</param>
    /// <returns>The player it flew into, or null.</returns>
    public ArcBulletContact? Advance(double until, IReadOnlyList<ArcSensedPlayer> players)
    {
        ArgumentNullException.ThrowIfNull(players);
        double end = Math.Min(until, Impact?.Seconds ?? double.PositiveInfinity);
        while (!Ended && Seconds < end)
        {
            double speed = _velocity.Length();
            double step = Math.Min(Math.Min(_step, end - Seconds), _left / speed);
            if (!double.IsFinite(step))
            {
                Ended = true;
                return null;
            }

            Double3 chord = (_velocity * step) + new Double3(0, 0, _gravityZ * step * step / 2);
            Vector3D from = _position.ToVector3D();
            _position += chord;
            if (Nearest(from, _position.ToVector3D(), players) is { } met)
            {
                Ended = true;
                double length = chord.Length();
                double share = length > 0 ? ArcRoutes.Distance(from, met.Entry.Point) / length : 0;
                return new ArcBulletContact(met.Target, met.Entry, Seconds + (step * share));
            }

            _velocity += new Double3(0, 0, _gravityZ * step);
            _left -= chord.Length();
            Seconds = step < end - Seconds ? Seconds + step : end;
            Ended = _left <= RangeEnd;
        }

        Ended |= Impact is { } impact && Seconds >= impact.Seconds;
        return null;
    }

    // The first player on a straight stretch of the path.
    private (ulong Target, ArcCapsuleEntry Entry)? Nearest(Vector3D from, Vector3D to, IReadOnlyList<ArcSensedPlayer> players)
    {
        (ulong Target, ArcCapsuleEntry Entry)? nearest = null;
        double distance = double.PositiveInfinity;
        foreach (ArcSensedPlayer player in players)
        {
            if (!player.Perceivable || ArcGunnery.CapsuleEntry(from, to, player.Location with { Z = player.Location.Z + _profile.AimHeight }, _profile.TargetRadius,
                    _profile.TargetHalfHeight) is not { } entry || !(ArcRoutes.Distance(from, entry.Point) < distance))
            {
                continue;
            }

            distance = ArcRoutes.Distance(from, entry.Point);
            nearest = (player.Target, entry);
        }

        return nearest;
    }
}
