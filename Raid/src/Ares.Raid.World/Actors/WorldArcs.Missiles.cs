using System.Globalization;
using System.Numerics;
using Ares.Common.GameData;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Enemies;

namespace Ares.Raid.World.Actors;

/// <summary>
/// A missile an ARC fired. It flies like a bullet (<see cref="ArcBulletFlight"/>) and explodes in the player it enters or
/// where it hits the world; one that hits nothing is gone at its range.
/// </summary>
/// <param name="number">Its number in the raid, from 0.</param>
/// <param name="arc">The ARC that fired it.</param>
/// <param name="weapon">The weapon that fired it.</param>
/// <param name="muzzle">Where it was fired from, in world centimetres.</param>
/// <param name="velocity">Its velocity when it was fired, in centimetres per second.</param>
/// <param name="firedAt">Raid clock when it was fired.</param>
/// <param name="flight">Its flight.</param>
public sealed class WorldMissile(int number, WorldArc arc, ArcWeapon weapon, Vector3D muzzle, Vector3 velocity, double firedAt, ArcBulletFlight flight)
{
    // Dynamic ids of the missiles: clear of the ARCs (from 0x10000000) and the flares (from 0x20000000). A missile takes two,
    // its own and its component's.
    private const ulong FirstGuid = 0x30000000;
    private const ulong GuidStride = 4;


    private Vector3D? _stoppedAt;

    /// <summary>Its number in the raid, from 0.</summary>
    public int Number { get; } = number;

    /// <summary>The ARC that fired it.</summary>
    public WorldArc Arc { get; } = arc;

    /// <summary>The weapon that fired it.</summary>
    public ArcWeapon Weapon { get; } = weapon;

    /// <summary>The actor.</summary>
    public ulong Guid => FirstGuid + (GuidStride * (ulong)Number);

    /// <summary>The actor's prediction component (<see cref="ArcMissiles.PredictionComponent"/>).</summary>
    public ulong Prediction => Guid + 2;

    /// <summary>Where it was fired from, in world centimetres.</summary>
    public Vector3D Muzzle { get; } = muzzle;

    /// <summary>Its velocity when it was fired, in centimetres per second.</summary>
    public Vector3 InitialVelocity { get; } = velocity;

    /// <summary>Raid clock when it was fired.</summary>
    public double FiredAt { get; } = firedAt;

    /// <summary>Raid clock when it hit something or was gone; null while it flies.</summary>
    public double? EndedAt { get; private set; }

    /// <summary>Whether it exploded.</summary>
    public bool Exploded { get; private set; }

    /// <summary>The normal of what it hit (unit), away from it; none before it exploded.</summary>
    public Vector3D HitNormal { get; private set; }

    /// <summary>Where it is, in world centimetres; once it ended, where it did.</summary>
    public Vector3D Location => _stoppedAt ?? flight.Location;

    /// <summary>Its velocity, in centimetres per second; none once it ended.</summary>
    public Vector3D Velocity => EndedAt is null ? flight.Velocity : default;

    /// <summary>The way it points, which is the way it was fired.</summary>
    public Rotator Rotation { get; } = new(
        Math.Atan2(velocity.Z, Math.Sqrt((velocity.X * velocity.X) + (velocity.Y * velocity.Y))) * 180 / Math.PI,
        Math.Atan2(velocity.Y, velocity.X) * 180 / Math.PI,
        0);

    /// <summary>Flies it on.</summary>
    /// <param name="now">Raid clock.</param>
    /// <param name="players">The players, where they stand now.</param>
    /// <returns>Where its explosion goes off when it hit something, else null.</returns>
    internal Vector3D? Advance(double now, IReadOnlyList<ArcSensedPlayer> players)
    {
        if (EndedAt is not null)
        {
            return null;
        }

        if (flight.Advance(now - FiredAt, players) is { } met)
        {
            return End(FiredAt + met.Seconds, met.Entry.Point, met.Entry.Normal);
        }

        if (!flight.Ended)
        {
            return null;
        }

        if (flight.Impact is { } impact && flight.Seconds >= impact.Seconds)
        {
            return End(FiredAt + impact.Seconds, impact.Point, new Vector3D(impact.Normal.X, impact.Normal.Y, impact.Normal.Z));
        }

        (EndedAt, _stoppedAt) = (FiredAt + flight.Seconds, flight.Location);
        return null;
    }

    // It stops where it hit; the explosion goes off a little off the surface, so that the surface does not shield from it.
    private Vector3D End(double at, Vector3D point, Vector3D normal)
    {
        const double Clearance = 5;
        (EndedAt, _stoppedAt, Exploded, HitNormal) = (at, point, true, normal);
        return new Vector3D(point.X + (normal.X * Clearance), point.Y + (normal.Y * Clearance), point.Z + (normal.Z * Clearance));
    }
}

/// <summary>
/// The missiles of ARCs whose weapon fires them (<see cref="ArcWeapon.Missile"/>), and the shells of those with a mortar
/// (<see cref="ArcWeapon.Mortar"/>). A missile outlives the ARC that fired it.
/// Its explosion reaches players and ARCs like that of an ARC that blows itself up, but the ARC that fired it only when it is
/// a shell whose mortar hurts its owner. Clients
/// get each missile as an actor of its own (<see cref="Missiles"/>), not as a bullet of the ARC's fire log.
/// </summary>
public sealed partial class WorldArcs
{
    /// <summary>Name of the log line of each missile that explodes.</summary>
    public const string MissileEventName = "raid_arc_missile";

    // How long clients can still be told of a missile that ended, in seconds.
    private const double EndedMissileSeconds = 5;

    private readonly List<WorldMissile> _missiles = [];
    private int _missilesFired;

    // The kinds of ARC that fire missiles among the first so many ARCs of the raid.
    private readonly List<(ArcClass Class, ArcWeapon Weapon)> _launchers = [];
    private int _launchersLookedAt;

    /// <summary>
    /// The kinds of ARC that fire missiles and were in the raid so far, each with its weapon, in the order they first came.
    /// Each ARC is looked at once, however often this is asked.
    /// </summary>
    public IReadOnlyList<(ArcClass Class, ArcWeapon Weapon)> Launchers
    {
        get
        {
            for (; _launchersLookedAt < _arcs.Count; _launchersLookedAt++)
            {
                ArcClass arc = _arcs[_launchersLookedAt].Class;
                if (_builds[arc].Weapon is { FiresMissiles: true } weapon && _launchers.TrueForAll(launcher => launcher.Class != arc))
                {
                    _launchers.Add((arc, weapon));
                }
            }

            return _launchers;
        }
    }

    /// <summary>The missiles in flight and those that ended a moment ago, in the order they were fired.</summary>
    public IReadOnlyList<WorldMissile> Missiles => _missiles;

    /// <summary>Fires a missile.</summary>
    /// <param name="arc">The ARC that fires it.</param>
    /// <param name="weapon">Its weapon, which fires missiles (<see cref="ArcWeapon.FiresMissiles"/>).</param>
    /// <param name="muzzle">Where from, in world centimetres.</param>
    /// <param name="velocity">Its velocity, in centimetres per second.</param>
    /// <param name="now">Raid clock.</param>
    /// <param name="flight">Its flight, not begun yet.</param>
    /// <returns>The missile.</returns>
    /// <exception cref="ArgumentException">The weapon fires no missiles.</exception>
    public WorldMissile LaunchMissile(WorldArc arc, ArcWeapon weapon, Vector3D muzzle, Vector3 velocity, double now, ArcBulletFlight flight)
    {
        ArgumentNullException.ThrowIfNull(arc);
        ArgumentNullException.ThrowIfNull(weapon);
        ArgumentNullException.ThrowIfNull(flight);
        if (!weapon.FiresMissiles)
        {
            throw new ArgumentException($"{weapon.Name} fires no missiles.", nameof(weapon));
        }

        WorldMissile missile = new(_missilesFired++, arc, weapon, muzzle, velocity, now, flight);
        _missiles.Add(missile);
        return missile;
    }

    // The missiles fly on, in the order they were fired; those that hit something explode there.
    private void FlyMissiles(double now)
    {
        if (_missiles.Count == 0)
        {
            return;
        }

        _missiles.RemoveAll(missile => missile.EndedAt is { } ended && now - ended > EndedMissileSeconds);
        IReadOnlyList<ArcSensedPlayer> players = Players?.Invoke() ?? [];
        List<(WorldMissile Missile, Vector3D Origin)> exploding = [];
        foreach (WorldMissile missile in _missiles)
        {
            if (missile.Advance(now, players) is { } origin)
            {
                exploding.Add((missile, origin));
            }
        }

        foreach ((WorldMissile missile, Vector3D origin) in exploding)
        {
            ArcExplosion explosion = Explosion(missile.Weapon);
            ArcBlastHits? hits = Reach(missile.Arc, explosion, origin, missile.Weapon.Mortar?.HurtsOwner ?? false);
            DamageEvents.Add(new ArcDamageLogEntry(MissileEventName, string.Create(CultureInfo.InvariantCulture,
                $"{Describe(missile.Arc)} missile {missile.Number} exploded at ({origin.X:0}, {origin.Y:0}, {origin.Z:0}) after {missile.EndedAt - missile.FiredAt:0.00} s, reaching {hits?.Players.Count ?? 0} players and {hits?.Arcs.Count ?? 0} ARCs")));
            Hurt(missile.Arc, explosion, origin, hits, now);
        }
    }

    // The explosion of a weapon's missile: the weapon's damage in the missile's sphere, at once and breaking no part outright.
    private static ArcExplosion Explosion(ArcWeapon weapon) =>
        new(weapon.CapabilityId, weapon.Name, weapon.PartIds, weapon.RequiredIntactness, weapon.RequireTargetToStart, weapon.StateMachineClass, 0, 0,
            weapon.Ability.AbilityClass, 0, weapon.Ability.DamageEffects is [var effect, ..] ? effect : "", [weapon.Damage], weapon.Mortar?.Area ?? weapon.Missile!.Area, []);
}
