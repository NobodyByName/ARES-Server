using System.Globalization;
using System.Numerics;
using System.Text.Json.Nodes;
using Ares.Common.Game.Enemies;
using Ares.Common.GameData;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Enemies;

namespace Ares.Raid.World.Actors;

/// <summary>A line of the raid log about one fire pattern of an ARC, written once its firing ends.</summary>
/// <param name="Arc">The ARC's index in <see cref="WorldArcs.All"/>.</param>
/// <param name="Class">The ARC.</param>
/// <param name="Pattern">How the pattern went.</param>
public readonly record struct ArcShotLogEntry(int Arc, ArcClass Class, ArcPatternSummary Pattern)
{
    /// <summary>
    /// The line's fields: the ARC, its target (hexadecimal <see cref="ArcAiState.TargetComponentName"/> component), the
    /// distance to it at the start (metres), whether the operator forced it, the shots planned and fired, the shots whose
    /// path passed through the target, what cut it short (null for a full pattern) and the raid clock at its start and end.
    /// </summary>
    /// <returns>The fields.</returns>
    public JsonObject ToJson() => new()
    {
        ["arc"] = Arc,
        ["class"] = Class.Name,
        ["target"] = string.Create(CultureInfo.InvariantCulture, $"0x{Pattern.Target:x}"),
        ["distance_m"] = Math.Round(Pattern.Distance / 100, 1),
        ["forced"] = Pattern.Forced,
        ["planned"] = Pattern.Planned,
        ["shots"] = Pattern.Shots,
        ["would_hit"] = Pattern.ReachedTarget,
        ["interrupted"] = Pattern.Interruption,
        ["started"] = Math.Round(Pattern.StartedAt, 2),
        ["clock"] = Math.Round(Pattern.EndedAt, 2),
    };
}

/// <summary>A bullet of an ARC that passed through the player it was fired at, landing when it arrives.</summary>
/// <param name="Arc">The ARC's index in <see cref="WorldArcs.All"/>.</param>
/// <param name="Class">The ARC.</param>
/// <param name="ArcGuid">The ARC's actor.</param>
/// <param name="Target">The player's <see cref="ArcAiState.TargetComponentName"/> component.</param>
/// <param name="Weapon">The weapon that fired it.</param>
/// <param name="Muzzle">Where it was fired from, in world centimetres.</param>
/// <param name="Impact">Where it entered the player's capsule, in world centimetres.</param>
/// <param name="Normal">The capsule's surface normal there (unit).</param>
/// <param name="HeightFraction">Height of the entry on the capsule, from 0 at its bottom to 1 at its top.</param>
/// <param name="ArrivesAt">Raid clock when it arrives: its flight from the muzzle at the weapon's muzzle speed.</param>
public sealed record ArcBulletHit(int Arc, ArcClass Class, ulong ArcGuid, ulong Target, ArcWeapon Weapon, Vector3D Muzzle, Vector3D Impact, Vector3D Normal,
    double HeightFraction, double ArrivesAt);

/// <summary>
/// ARC weapon fire (<see cref="ArcFireControl"/>): each ARC with a weapon (<see cref="ArcShootingData"/>) fires patterns at
/// its target while in combat, after its other passes each advance. Clients learn of it from its fire log
/// (<see cref="FireLog"/>) and its turret aim in its blackboard. Bullets hit the world (impacts traced on the collision)
/// or, when their path passes through the target's capsule before any world hit, the target: such a bullet lands
/// (<see cref="BulletLanded"/>) at the first advance once it arrives, judged by where the target stood when it was fired,
/// and has no world impact. Each pattern is logged (<see cref="ShotEvents"/>).
/// </summary>
public sealed partial class WorldArcs
{
    /// <summary>Name of the log line of each fire pattern of an ARC.</summary>
    public const string ShotEventName = "raid_arc_shot";

    // Most bullets in flight toward players; the oldest are dropped.
    private const int MaxFlyingBullets = 256;

    private readonly List<ArcShotLogEntry> _shotEvents = [];
    private readonly List<ArcBulletHit> _flying = [];

    /// <summary>Where the bullets that reach a player land, once they arrive; without, they land nowhere.</summary>
    public Action<ArcBulletHit>? BulletLanded { get; init; }

    /// <summary>How ARCs fire at players; without, none fires.</summary>
    public ArcShootingData? Shooting { get; init; }

    /// <summary>The raid's fire patterns, oldest first, each logged once its firing ended.</summary>
    public IReadOnlyList<ArcShotLogEntry> ShotEvents => _shotEvents;

    /// <summary>An ARC's fire messages, for the clients that have its channel open.</summary>
    /// <param name="arc">The ARC.</param>
    /// <returns>Its log.</returns>
    public ArcFireLog FireLog(WorldArc arc)
    {
        ArgumentNullException.ThrowIfNull(arc);
        return _motions[arc.Index].FireLog;
    }

    /// <summary>
    /// Makes an ARC run one full fire pattern at a player now (operator test), whatever its awareness: from its next advance
    /// it is held in combat on the player, which turns it toward them, and starts at once without its start delay or sight;
    /// only losing its weapon, the player or its life cuts the pattern short. Once the pattern stops, the hold it had
    /// before comes back, unless the operator changed it meanwhile.
    /// </summary>
    /// <param name="arc">The ARC.</param>
    /// <param name="target">The target player's AI target component NetGUID.</param>
    /// <returns>Whether it starts (false when it cannot fire: dead, wreck, no weapon, already firing).</returns>
    public bool ForceFire(WorldArc arc, ulong target)
    {
        ArgumentNullException.ThrowIfNull(arc);
        ArcMotion motion = _motions[arc.Index];
        if (target == 0 || _arcs[arc.Index].Destroyed || IsWreck(arc) || motion.Fire is not { Phase: ArcFirePhase.Idle, ForcePending: false } control
            || IntactPart(motion, control) is null)
        {
            return false;
        }

        ArcForcedAlertness hold = new(ArcAiState.Combat, target);
        ArcForcedAlertness? previous = motion.Forced;
        if (!ForceAlertness(arc, hold))
        {
            return false;
        }

        control.Hold = (hold, control.Hold?.Previous ?? previous);
        control.ForcePending = true;
        return true;
    }

    /// <summary>Which clients see an ARC's shots: bullet effects within the first range of the muzzle, impact effects within the second of the impact.</summary>
    /// <param name="arc">The ARC.</param>
    /// <returns>The ranges, in centimetres.</returns>
    public (double BulletEffectRange, double ImpactEffectRange) ShotAudience(WorldArc arc)
    {
        ArgumentNullException.ThrowIfNull(arc);
        return Shooting?.Profile(arc.Class) is { } profile ? (profile.BulletEffectRange, profile.ImpactEffectRange) : (0, 0);
    }

    /// <summary>
    /// An ARC's turret aim now: one entry per gun part of its weapon from the start of a pattern to its stop (tracking until
    /// ready, then holding the locked aim point), none otherwise. The entries name the pattern's target only while it is the
    /// target the ARC shows.
    /// </summary>
    /// <param name="arc">The ARC.</param>
    /// <returns>The turret aim.</returns>
    public ArcTurretAim TurretAim(WorldArc arc)
    {
        ArgumentNullException.ThrowIfNull(arc);
        if (_motions[arc.Index].Fire is not { Phase: not ArcFirePhase.Idle } control)
        {
            return ArcTurretAim.None;
        }

        ulong target = control.Target == AiState(arc).Target ? control.Target : 0;
        int mode = control.Locked ? ArcTurretAim.Locked : ArcTurretAim.Tracking;
        return new ArcTurretAim([.. control.Weapon.PartIds.Select(part => new ArcGunAim(part, mode, control.AimPoint,
            (ArcTurretAim.NeutralOffset, ArcTurretAim.NeutralOffset, ArcTurretAim.NeutralOffset), control.Stamp, target))]);
    }

    // The fire control of a new ARC: none without a weapon or a shooting profile.
    private ArcFireControl? FireControlOf(ArcClass arc, ArcFireLog log, ArcHealth? health, int seed) =>
        Shooting?.Weapon(arc) is { } weapon && Shooting.Profile(arc) is { } profile
            ? new ArcFireControl(weapon, arc.TurretStates[weapon.StateMachineClass], profile, log, health is null ? null : ArcDamageCalculator.FullHealth(health.Model), _worldStart, seed)
            : null;

    // Each ARC's fire control moves on; a despawned ARC's forgets its pattern, and a forced pattern that stopped gives the
    // ARC its earlier hold back.
    private void Fire(double now)
    {
        IReadOnlyList<ArcSensedPlayer>? players = null;
        for (int index = 0; index < _arcs.Count; index++)
        {
            ArcMotion motion = _motions[index];
            if (motion.Fire is not { } control)
            {
                continue;
            }

            WorldArc arc = _arcs[index];
            if (arc.Destroyed)
            {
                control.Abandon();
                continue;
            }

            Gunner gunner = new(this, arc, motion, control, () => players ??= Players?.Invoke() ?? []);
            if (control.Update(now, gunner.Situation(), gunner) is { } summary)
            {
                _shotEvents.Add(new ArcShotLogEntry(arc.Index, arc.Class, summary));
            }

            if (control is not { Phase: ArcFirePhase.Idle, ForcePending: false, Hold: { } hold })
            {
                continue;
            }

            control.Hold = null;
            if (motion.Forced == hold.Hold && !IsWreck(arc))
            {
                ForceAlertness(arc, hold.Previous);
            }
        }
    }

    // The bullets in flight toward players that have arrived land, in the order they were fired.
    private void Land(double now)
    {
        if (_flying.Count == 0)
        {
            return;
        }

        ArcBulletHit[] arrived = [.. _flying.Where(bullet => bullet.ArrivesAt <= now)];
        _flying.RemoveAll(bullet => bullet.ArrivesAt <= now);
        foreach (ArcBulletHit bullet in arrived)
        {
            BulletLanded?.Invoke(bullet);
        }
    }

    private void Launch(ArcBulletHit bullet)
    {
        if (_flying.Count >= MaxFlyingBullets)
        {
            _flying.RemoveAt(0);
        }

        _flying.Add(bullet);
    }

    // The first part of the weapon intact enough to fire (all are while the ARC takes no damage); null when none is.
    private static int? IntactPart(ArcMotion motion, ArcFireControl control)
    {
        foreach (int part in control.Weapon.PartIds)
        {
            if (motion.Health is not { } health || control.FullHealth is not { } full || !(full[part] > 0)
                || health.Health[part] / full[part] >= control.Weapon.RequiredIntactness)
            {
                return part;
            }
        }

        return null;
    }

    // Aims and fires for one ARC at one update: the muzzle of its first intact gun part, the target where the ARC knows it
    // to be (where the player really is for a forced pattern), lead on the target's movement while seen.
    // Nearest a blind shot is aimed ahead of the muzzle, in centimetres, so the guns never fold onto the muzzle.
    private const double MinBlindAimDistance = 1000;

    private sealed class Gunner(WorldArcs arcs, WorldArc arc, ArcMotion motion, ArcFireControl control, Func<IReadOnlyList<ArcSensedPlayer>> players) : IArcGunner
    {
        private ArcPerception _perception;

        public ArcFireSituation Situation()
        {
            bool dead = arcs.IsWreck(arc);
            _perception = motion.Forced is { Alertness: ArcAiState.Idle } ? ArcPerception.None : arcs.Perception(arc);
            Vector3D? feet = _perception.TargetVisible ? _perception.TargetLocation : _perception.LastKnownLocation;
            ulong target = _perception.Target;
            if ((control.Forced || control.ForcePending) && Listed(target) is { } player)
            {
                // Even a forced pattern loses a target that went down.
                (feet, target) = player.Perceivable ? (player.Location, target) : (feet, 0UL);
            }

            bool steady = motion.Hit is not { } hit || hit.Tilt <= control.Profile.MaxTiltDegrees;
            return new ArcFireSituation(!dead && IntactPart(motion, control) is not null, dead, _perception.Alertness, target, _perception.TargetVisible, feet, steady);
        }

        public Vector3D? AimAt(ulong target)
        {
            ArcProjectileAbility ability = control.Weapon.Ability;
            (Vector3D? feet, Vector3D? velocity) = control.Forced && Live(target) is { } player
                ? (player.Location, player.Velocity)
                : (_perception.TargetVisible ? _perception.TargetLocation : _perception.LastKnownLocation,
                    _perception.TargetVisible || !ability.OnlyPredictMovementWithSight ? _perception.LastSeenVelocity : null);
            if (feet is not { } at)
            {
                return null;
            }

            Vector3D centre = at with { Z = at.Z + control.Profile.AimHeight };
            return ability.PredictTargetMovement && velocity is { } moving
                ? ArcGunnery.Lead(Muzzle(), centre, moving, ability.MuzzleSpeed, ability.PredictionWeight, ability.MaxMuzzleDeviationDegrees)
                : centre;
        }

        public Vector3D AimAhead(ulong target)
        {
            if ((control.Forced && Live(target) is not null) || _perception.TargetVisible)
            {
                if (AimAt(target) is { } aim)
                {
                    return aim;
                }
            }

            // Out of sight: along its heading, as far off and as high as where it last knew the target to be.
            ArcPose pose = arcs.Pose(arc);
            Vector3D muzzle = Muzzle();
            Vector3D? known = _perception.LastKnownLocation is { } feet ? feet with { Z = feet.Z + control.Profile.AimHeight } : null;
            double ahead = Math.Max(known is { } k ? Math.Sqrt(((k.X - muzzle.X) * (k.X - muzzle.X)) + ((k.Y - muzzle.Y) * (k.Y - muzzle.Y))) : 0, MinBlindAimDistance);
            double height = known?.Z ?? muzzle.Z;
            return new Vector3D(muzzle.X + (Math.Cos(pose.Yaw) * ahead), muzzle.Y + (Math.Sin(pose.Yaw) * ahead), height);
        }

        public (ArcShotMessage Shot, bool ReachesTarget) Fire(double now, Vector3D aimPoint, ulong target)
        {
            ArcProjectileAbility ability = control.Weapon.Ability;
            Vector3D start = Muzzle();
            Vector3D direction = ArcGunnery.Spread(ArcGunnery.Direction(start, aimPoint, arcs.Pose(arc)), control.Profile.SpreadDegrees, control.Random);
            Vector3 velocity = new((float)(direction.X * ability.MuzzleSpeed), (float)(direction.Y * ability.MuzzleSpeed), (float)(direction.Z * ability.MuzzleSpeed));
            float range = (float)ability.Range;
            float gravity = (float)ability.GravityScale;
            ArcBulletImpact? impact = arcs._collision is { } collision ? ArcBulletTrace.Trace(collision, start, velocity, range, gravity) : null;
            Vector3D end = impact?.Point ?? new Vector3D(start.X + (direction.X * range), start.Y + (direction.Y * range), start.Z + (direction.Z * range));
            if (Live(target) is not { } player || ArcGunnery.CapsuleEntry(start, end, player.Location with { Z = player.Location.Z + control.Profile.AimHeight },
                    control.Profile.TargetRadius, control.Profile.TargetHalfHeight) is not { } entry)
            {
                return (new ArcShotMessage(now, start, velocity, range, gravity, impact), false);
            }

            double flight = ability.MuzzleSpeed > 0 ? ArcRoutes.Distance(start, entry.Point) / ability.MuzzleSpeed : 0;
            arcs.Launch(new ArcBulletHit(arc.Index, arc.Class, arc.Guid, target, control.Weapon, start, entry.Point, entry.Normal, entry.HeightFraction, now + flight));
            return (new ArcShotMessage(now, start, velocity, range, gravity, null), true);
        }

        public double DistanceTo(Vector3D location) => ArcRoutes.Distance(arcs.Pose(arc).Location, location);

        // The muzzle of the first intact gun part, by the ARC's pose.
        private Vector3D Muzzle()
        {
            int part = IntactPart(motion, control) ?? control.Weapon.PartIds[0];
            ArcMuzzle muzzle = control.Weapon.Muzzles.First(candidate => candidate.PartId == part);
            return ArcGunnery.Muzzle(arcs.Pose(arc), muzzle.Transform);
        }

        // The target while it is in the raid and up: a downed or dead player is out of the fight, and no bullet reaches it.
        private ArcSensedPlayer? Live(ulong target) => Listed(target) is { Perceivable: true } player ? player : null;

        private ArcSensedPlayer? Listed(ulong target) =>
            target == 0 ? null : players().FirstOrDefault(player => player.Target == target) is { Target: not 0 } found ? found : null;
    }
}
