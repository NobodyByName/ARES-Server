using System.Numerics;
using Ares.Common.Game.Enemies;
using Ares.Raid.World.Actors;
using Ares.Raid.World.Enemies.Movement;
using Ares.Structs.Core.Geometry;

namespace Ares.Raid.World.Enemies.Abilities;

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
    private readonly ArcTargetBody _body;
    private readonly BulletPath _path;

    /// <summary>A bullet leaving its muzzle.</summary>
    /// <param name="start">Muzzle position, in world centimetres.</param>
    /// <param name="velocity">Initial velocity, in centimetres per second.</param>
    /// <param name="range">Range, in centimetres travelled.</param>
    /// <param name="gravityScale">Gravity scale (1 = world gravity).</param>
    /// <param name="impact">Where it hits the world if it meets no player before (<see cref="ArcBulletTrace"/>).</param>
    /// <param name="profile">The ARC's shooting profile: the size of a player's capsule.</param>
    public ArcBulletFlight(Vector3D start, Vector3 velocity, double range, double gravityScale, ArcBulletImpact? impact, ArcShootingProfile profile)
        : this(start, velocity, range, gravityScale, impact, BodyOf(profile))
    {
    }

    /// <summary>A bullet leaving its muzzle.</summary>
    /// <param name="start">Muzzle position, in world centimetres.</param>
    /// <param name="velocity">Initial velocity, in centimetres per second.</param>
    /// <param name="range">Range, in centimetres travelled.</param>
    /// <param name="gravityScale">Gravity scale (1 = world gravity).</param>
    /// <param name="impact">Where it hits the world if it meets no player before (<see cref="ArcBulletTrace"/>).</param>
    /// <param name="body">The size of a player's capsule.</param>
    public ArcBulletFlight(Vector3D start, Vector3 velocity, double range, double gravityScale, ArcBulletImpact? impact, ArcTargetBody body)
    {
        _body = body;
        _path = new BulletPath(start, velocity, range, gravityScale, impact);
    }

    /// <summary>Where it hits the world if it meets no player before.</summary>
    public ArcBulletImpact? Impact => _path.Impact;

    /// <summary>Where it is, in world centimetres.</summary>
    public Vector3D Location => _path.Location;

    /// <summary>Its velocity, in centimetres per second.</summary>
    public Vector3D Velocity => _path.Velocity;

    /// <summary>How long it has flown, in seconds.</summary>
    public double Seconds => _path.Seconds;

    /// <summary>Whether it has ended: in a player, at its world impact or at its range.</summary>
    public bool Ended => _path.Ended;

    /// <summary>Flies it on to a time after its shot; an ended bullet stays where it is.</summary>
    /// <param name="until">Seconds since its shot; infinite to fly it to its end.</param>
    /// <param name="players">The players, where they stand now; those down or dead are passed through.</param>
    /// <returns>The player it flew into, or null.</returns>
    public ArcBulletContact? Advance(double until, IReadOnlyList<ArcSensedPlayer> players)
    {
        ArgumentNullException.ThrowIfNull(players);
        while (_path.Fly(until, out (Vector3D From, Vector3D To) stretch))
        {
            if (Nearest(stretch.From, stretch.To, players) is { } met)
            {
                return new ArcBulletContact(met.Target, met.Entry, _path.Stop(met.Entry.Point));
            }
        }

        return null;
    }

    private static ArcTargetBody BodyOf(ArcShootingProfile profile)
    {
        ArgumentNullException.ThrowIfNull(profile);
        return new ArcTargetBody(profile.AimHeight, profile.TargetRadius, profile.TargetHalfHeight);
    }

    // The first player on a straight stretch of the path.
    private (ulong Target, ArcCapsuleEntry Entry)? Nearest(Vector3D from, Vector3D to, IReadOnlyList<ArcSensedPlayer> players)
    {
        (ulong Target, ArcCapsuleEntry Entry)? nearest = null;
        double distance = double.PositiveInfinity;
        foreach (ArcSensedPlayer player in players)
        {
            if (!player.Perceivable || ArcGunnery.CapsuleEntry(from, to, player.Location with { Z = player.Location.Z + _body.MiddleHeight }, _body.Radius,
                    _body.HalfHeight) is not { } entry || !(ArcRoutes.Distance(from, entry.Point) < distance))
            {
                continue;
            }

            distance = ArcRoutes.Distance(from, entry.Point);
            nearest = (player.Target, entry);
        }

        return nearest;
    }
}
