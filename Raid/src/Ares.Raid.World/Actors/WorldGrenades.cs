using Ares.Raid.World.Collision;
using Ares.Raid.World.Enemies.Movement;
using Ares.Structs.Core.Geometry;
using Ares.Common.GameData;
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
}

/// <summary>
/// Server-side simulation of standard timed grenades thrown by raiders: ballistic flight under world gravity,
/// optional collision bounce when a <see cref="CollisionWorld"/> is available, fuse expiration, and detonation callback.
/// </summary>
/// <param name="collision">The raid's collision world; null in collision-free synthetic tests.</param>
/// <param name="onDetonate">Invoked once when a grenade's fuse expires.</param>
public sealed class WorldGrenades(CollisionWorld? collision, Action<RaidGrenade> onDetonate)
{
    private const double BounceRestitution = 0.35;
    private const double SurfaceFriction = 0.65;
    private const double StepSeconds = 1.0 / 60.0;

    private readonly List<RaidGrenade> _all = [];
    private double _lastTime;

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

    /// <summary>Throws a standard timed grenade from <paramref name="origin"/> along <paramref name="direction"/>.</summary>
    /// <param name="owner">Who threw it.</param>
    /// <param name="definition">Extracted grenade definition (must satisfy <see cref="IsStandardTimed"/>).</param>
    /// <param name="origin">World start location in centimetres.</param>
    /// <param name="direction">Aim direction (normalized internally).</param>
    /// <param name="now">Current raid world time in seconds.</param>
    /// <returns>The spawned grenade.</returns>
    public RaidGrenade Throw(RoundShooter owner, ThrowableDefinition definition, Vector3D origin, Vector3D direction, double now)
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
        double speed = definition.MaxLaunchVelocity;
        Vector3D velocity = new(unit.X * speed, unit.Y * speed, unit.Z * speed);
        Rotator rotation = new(0, Math.Atan2(unit.Y, unit.X) * (180.0 / Math.PI), 0);

        if (_all.Count == 0)
        {
            _lastTime = now;
        }

        RaidGrenade grenade = new(_all.Count, owner, definition, now, definition.FuseSeconds!.Value, origin, rotation, velocity);
        _all.Add(grenade);
        return grenade;
    }

    /// <summary>Advances live grenades to <paramref name="now"/> and detonates any whose fuse has expired.</summary>
    /// <param name="now">Current raid world time in seconds.</param>
    public void Tick(double now)
    {
        if (_all.Count == 0)
        {
            _lastTime = now;
            return;
        }

        double dt = Math.Max(0, now - _lastTime);
        _lastTime = now;

        foreach (RaidGrenade grenade in _all)
        {
            if (grenade.Detonated)
            {
                continue;
            }

            double remaining = dt;
            while (remaining > 1e-9)
            {
                double step = Math.Min(remaining, StepSeconds);
                Advance(grenade, step);
                remaining -= step;
            }

            if (now - grenade.ThrownAt >= grenade.FuseSeconds)
            {
                grenade.Detonated = true;
                grenade.DetonatedAt = now;
                grenade.Velocity = default;
                onDetonate(grenade);
            }
        }
    }

    private void Advance(RaidGrenade grenade, double step)
    {
        Double3 velocity = Double3.From(grenade.Velocity) + new Double3(0, 0, ArcHoverTuning.GravityZ * step);
        Double3 start = Double3.From(grenade.Location);
        Double3 path = velocity * step;
        Double3 end = start + path;

        if (path.LengthSquared() > 0 && collision?.Raycast(start.ToVector3D(), path.ToVector3(), path.Length(), ArcWeaponDefaults.BulletTraceChannel, CollisionComplexity.Complex) is { } hit)
        {
            Double3 normal = Double3.From(hit.Normal);
            double vn = Double3.Dot(velocity, normal);
            Double3 tangent = velocity - (normal * vn);
            Double3 reflected = (tangent * SurfaceFriction) - (normal * (vn * BounceRestitution));
            grenade.Location = (Double3.From(hit.Point) + (normal * 2.0)).ToVector3D();
            grenade.Velocity = reflected.ToVector3D();
            return;
        }

        grenade.Location = end.ToVector3D();
        grenade.Velocity = velocity.ToVector3D();
    }
}
