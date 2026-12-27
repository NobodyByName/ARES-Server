using Ares.Common.Game.Players;
using Ares.Raid.World.Collision;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Inventory;

namespace Ares.Raid.World.Actors;

/// <summary>A live standard timed grenade thrown by a raider.</summary>
/// <param name="index">Index in <see cref="WorldGrenades.All"/>.</param>
/// <param name="owner">Who threw it.</param>
/// <param name="definition">Extracted game data for the grenade.</param>
/// <param name="thrownAt">Raid world time (seconds) when it left the hand.</param>
/// <param name="fuseSeconds">Seconds from throw until detonation (from <see cref="ThrowableDefinition.FuseSeconds"/>).</param>
/// <param name="location">Current world location, in centimetres.</param>
/// <param name="rotation">Current orientation.</param>
/// <param name="velocity">Current velocity, in centimetres per second.</param>
public sealed class RaidGrenade(
    int index,
    RoundShooter owner,
    ThrowableDefinition definition,
    double thrownAt,
    double fuseSeconds,
    Vector3D location,
    Rotator rotation,
    Vector3D velocity)
{
    /// <summary>Index in <see cref="WorldGrenades.All"/>.</summary>
    public int Index { get; } = index;

    /// <summary>Who threw it.</summary>
    public RoundShooter Owner { get; } = owner;

    /// <summary>Extracted game data for the grenade.</summary>
    public ThrowableDefinition Definition { get; } = definition;

    /// <summary>Raid world time (seconds) when it left the hand.</summary>
    public double ThrownAt { get; } = thrownAt;

    /// <summary>Seconds from throw until detonation.</summary>
    public double FuseSeconds { get; } = fuseSeconds;

    /// <summary>Current world location, in centimetres.</summary>
    public Vector3D Location { get; internal set; } = location;

    /// <summary>Current orientation.</summary>
    public Rotator Rotation { get; internal set; } = rotation;

    /// <summary>Current velocity, in centimetres per second.</summary>
    public Vector3D Velocity { get; internal set; } = velocity;

    /// <summary>Whether the grenade has detonated.</summary>
    public bool Detonated { get; internal set; }

    /// <summary>Raid world time (seconds) when it detonated, or null while live.</summary>
    public double? DetonatedAt { get; internal set; }

    internal BouncingBall? Ball { get; set; }

    internal int Stepped { get; set; }
}

/// <summary>
/// Server-side simulation of standard timed grenades thrown by raiders: reuses <see cref="BouncingBall"/> for
/// fixed-step ballistic flight and bounces, fuse expiration, and detonation callback.
/// </summary>
/// <param name="collision">The raid's collision world; null in collision-free synthetic tests.</param>
/// <param name="rules">Grenade tuning values from <c>content/grenades.json</c>.</param>
/// <param name="onDetonate">Invoked once when a grenade's fuse expires.</param>
public sealed class WorldGrenades(CollisionWorld? collision, GrenadeRules rules, Action<RaidGrenade> onDetonate)
{
    private readonly GrenadeRules _rules = rules ?? throw new ArgumentNullException(nameof(rules));
    private readonly Action<RaidGrenade> _onDetonate = onDetonate ?? throw new ArgumentNullException(nameof(onDetonate));
    private readonly List<RaidGrenade> _all = [];

    /// <summary>Every grenade thrown in this raid (live and detonated).</summary>
    public IReadOnlyList<RaidGrenade> All => _all;

    /// <summary>Whether a throwable definition is a supported standard timed blast grenade.</summary>
    /// <param name="definition">Extracted definition.</param>
    /// <returns>True when it has a timed <c>Start</c> trigger, positive fuse, positive launch speed, and blast damage.</returns>
    public static bool IsStandardTimed(ThrowableDefinition definition)
    {
        ArgumentNullException.ThrowIfNull(definition);
        return string.Equals(definition.TriggerType, "Start", StringComparison.Ordinal)
            && definition.FuseSeconds is > 0
            && definition.MaxLaunchVelocity > 0
            && definition.Blast is { Damage: not null };
    }

    /// <summary>Computes the throw spawn position next to the player's shoulder rather than behind the camera.</summary>
    /// <param name="bodyPosition">The player's world position in centimetres.</param>
    /// <param name="aimDirection">Forward aim direction vector.</param>
    /// <param name="rules">Shoulder offset tuning values.</param>
    /// <returns>The shoulder throw position in world centimetres.</returns>
    public static Vector3D ShoulderSpawn(Vector3D bodyPosition, Vector3D aimDirection, GrenadeRules rules)
    {
        ArgumentNullException.ThrowIfNull(rules);
        double horizontal = Math.Sqrt((aimDirection.X * aimDirection.X) + (aimDirection.Y * aimDirection.Y));
        double fx = horizontal > 1e-6 ? aimDirection.X / horizontal : 1;
        double fy = horizontal > 1e-6 ? aimDirection.Y / horizontal : 0;
        // Unreal Z-up right-handed basis: right is perpendicular to forward in XY (+90° yaw).
        double rx = -fy;
        double ry = fx;
        return new Vector3D(
            bodyPosition.X + (rx * rules.ShoulderRight) + (fx * rules.ShoulderForward),
            bodyPosition.Y + (ry * rules.ShoulderRight) + (fy * rules.ShoulderForward),
            bodyPosition.Z + rules.ShoulderUp);
    }

    /// <summary>Throws a standard timed grenade from <paramref name="origin"/> along <paramref name="direction"/>.</summary>
    /// <param name="owner">Who threw it.</param>
    /// <param name="definition">Extracted grenade definition (must satisfy <see cref="IsStandardTimed"/>).</param>
    /// <param name="origin">World start location in centimetres (shoulder throw position).</param>
    /// <param name="direction">Aim direction (normalized internally).</param>
    /// <param name="now">Current raid world time in seconds.</param>
    /// <param name="chargeFactor">Normalized throw charge in <c>[0, 1]</c>.</param>
    /// <param name="groundVelocity">Player's ground velocity (XY used; Z ignored).</param>
    /// <returns>The spawned grenade.</returns>
    public RaidGrenade Throw(
        RoundShooter owner,
        ThrowableDefinition definition,
        Vector3D origin,
        Vector3D direction,
        double now,
        double chargeFactor = 1,
        Vector3D groundVelocity = default)
    {
        ArgumentNullException.ThrowIfNull(definition);
        if (!IsStandardTimed(definition))
        {
            throw new ArgumentException($"{definition.TechnicalName} is not a standard timed blast grenade.", nameof(definition));
        }

        double length = Math.Sqrt((direction.X * direction.X) + (direction.Y * direction.Y) + (direction.Z * direction.Z));
        Vector3D unit = length > 1e-6
            ? new Vector3D(direction.X / length, direction.Y / length, direction.Z / length)
            : new Vector3D(1, 0, 0);
        double speed = definition.MaxLaunchVelocity * Math.Clamp(chargeFactor, 0, 1);
        Vector3D velocity = new(
            (unit.X * speed) + groundVelocity.X,
            (unit.Y * speed) + groundVelocity.Y,
            (unit.Z * speed) + _rules.UpwardBoost);
        Rotator rotation = new(0, Math.Atan2(unit.Y, unit.X) * (180.0 / Math.PI), 0);

        RaidGrenade grenade = new(_all.Count, owner, definition, now, definition.FuseSeconds!.Value, origin, rotation, velocity)
        {
            Ball = new BouncingBall(origin, velocity, _rules.Radius, collision),
        };
        _all.Add(grenade);
        return grenade;
    }

    /// <summary>Advances live grenades to <paramref name="now"/> using fixed-step <see cref="BouncingBall"/> motion and detonates expired fuses.</summary>
    /// <param name="now">Current raid world time in seconds.</param>
    public void Tick(double now)
    {
        foreach (RaidGrenade grenade in _all)
        {
            if (grenade.Detonated)
            {
                continue;
            }

            if (grenade.Ball is { } ball)
            {
                int target = BouncingBall.Steps(Math.Max(0, now - grenade.ThrownAt));
                while (grenade.Stepped < target)
                {
                    ball.Step(normal => BouncingBall.Bounced(ball.Velocity, normal, _rules.Bounciness, _rules.Friction));
                    grenade.Stepped++;
                }

                grenade.Location = ball.Location;
                grenade.Velocity = ball.Velocity;
            }

            if (now - grenade.ThrownAt >= grenade.FuseSeconds)
            {
                grenade.Detonated = true;
                grenade.DetonatedAt = now;
                grenade.Velocity = default;
                grenade.Ball = null;
                _onDetonate(grenade);
            }
        }
    }
}
