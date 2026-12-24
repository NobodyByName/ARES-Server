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

/// <summary>A bullet of an ARC that flew into a player, whether it was fired at them or not.</summary>
/// <param name="Arc">The ARC's index in <see cref="WorldArcs.All"/>.</param>
/// <param name="Class">The ARC.</param>
/// <param name="ArcGuid">The ARC's actor.</param>
/// <param name="Target">The player's <see cref="ArcAiState.TargetComponentName"/> component.</param>
/// <param name="Weapon">The weapon that fired it.</param>
/// <param name="Muzzle">Where it was fired from, in world centimetres.</param>
/// <param name="Impact">Where it entered the player's capsule, in world centimetres.</param>
/// <param name="Normal">The capsule's surface normal there (unit).</param>
/// <param name="HeightFraction">Height of the entry on the capsule, from 0 at its bottom to 1 at its top.</param>
/// <param name="ArrivesAt">Raid clock when it entered it.</param>
public sealed record ArcBulletHit(int Arc, ArcClass Class, ulong ArcGuid, ulong Target, ArcWeapon Weapon, Vector3D Muzzle, Vector3D Impact, Vector3D Normal,
    double HeightFraction, double ArrivesAt);

/// <summary>
/// ARC weapon fire (<see cref="ArcFireControl"/>): each ARC with a weapon (<see cref="ArcBuild.Weapon"/>) fires patterns at
/// its target while in combat, after its other passes each advance. Clients learn of it from its fire log
/// (<see cref="FireLog"/>) and its turret aim in its blackboard. Each bullet flies on every advance
/// (<see cref="ArcBulletFlight"/>) until it enters a player, whoever stands in its way then (<see cref="BulletLanded"/>),
/// or arrives where it hits the world, traced on the collision (<see cref="ArcImpactMessage"/>). Each pattern is logged
/// (<see cref="ShotEvents"/>).
/// </summary>
public sealed partial class WorldArcs
{
    /// <summary>Name of the log line of each fire pattern of an ARC.</summary>
    public const string ShotEventName = "raid_arc_shot";

    // Most bullets in flight; the oldest are dropped.
    private const int MaxFlyingBullets = 1024;

    private readonly List<FlyingBullet> _flying = [];

    /// <summary>Where the bullets that fly into a player land; without, they land nowhere.</summary>
    public Action<ArcBulletHit>? BulletLanded { get; init; }

    /// <summary>The raid's fire patterns to log, each once its firing ended.</summary>
    public EventLog<ArcShotLogEntry> ShotEvents { get; } = [];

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
        if (target != 0 && !_arcs[arc.Index].Destroyed && !IsWreck(arc) && motion.Flame is { } flamer)
        {
            return ForceFlame(arc, motion, flamer.Control, target);
        }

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
        ArcBuild build = _builds[arc.Class];
        return build.Profile.Shooting is { } profile ? (profile.BulletEffectRange, profile.ImpactEffectRange)
            : build is { Shrapnel: not null, Profile.Shrapnel: { } thrown } && arc.Class.Shrapnel is not null ? (thrown.BulletEffectRange, thrown.ImpactEffectRange)
            : (0, 0);
    }

    /// <summary>
    /// An ARC's turret aim now: one entry per gun part of its weapon from the start of a pattern to its stop (tracking until
    /// ready, then holding the locked aim point), none otherwise. The entries name the pattern's target only while it is the
    /// target the ARC shows. An ARC with a scanner always has one entry, for the scanner, and one whose head turns on its body
    /// has one for its head before all others.
    /// </summary>
    /// <param name="arc">The ARC.</param>
    /// <returns>The turret aim.</returns>
    public ArcTurretAim TurretAim(WorldArc arc)
    {
        ArgumentNullException.ThrowIfNull(arc);
        ArcTurretAim guns = GunAim(arc);
        if (arc.Class.HeadPartId is not { } head || _motions[arc.Index].Ground?.LooksAt is not { } place)
        {
            return guns;
        }

        int stamp = AimStamp(ArcPartFacing.StampsPerSecond, _motions[arc.Index].Ground is { Settled: true } && Perception(arc).Alertness == ArcAiState.Idle);
        return new ArcTurretAim([new ArcGunAim(head, ArcTurretAim.Locked, place, (ArcTurretAim.NeutralOffset, ArcTurretAim.NeutralOffset, ArcTurretAim.NeutralOffset), stamp,
            AiState(arc).Target, 0), .. guns.Guns]);
    }

    // The stamp of an aim now. That of an aim at rest rises once a second, so that clients get no frames for nothing in between.
    private int AimStamp(double perSecond, bool rests)
    {
        double seconds = Math.Max(0, (_now ?? _worldStart) - _worldStart);
        return (int)((rests ? Math.Floor(seconds) : seconds) * perSecond);
    }

    private ArcTurretAim GunAim(WorldArc arc)
    {
        if (_motions[arc.Index].Flame is { } flamer)
        {
            return FlameAim(arc, flamer.Control);
        }

        if (_motions[arc.Index].Scanner is { } scanner)
        {
            return ScannerAim(arc, scanner);
        }

        if (_motions[arc.Index].SelfDestruct is { Started: true } selfDestruct)
        {
            return SelfDestructAim(arc, selfDestruct);
        }

        if (_motions[arc.Index].Fire is not { Phase: not ArcFirePhase.Idle } control)
        {
            return _motions[arc.Index] is { Ground: ArcStanding standing, Fire: { } resting } && !IsWreck(arc) ? RestingAim(arc, standing, resting) : ArcTurretAim.None;
        }

        ulong target = control.Target == AiState(arc).Target ? control.Target : 0;
        int mode = control.Locked ? ArcTurretAim.Locked : ArcTurretAim.Tracking;
        return new ArcTurretAim([.. control.Weapon.PartIds.Select(part => new ArcGunAim(part, mode, control.AimPoint,
            (ArcTurretAim.NeutralOffset, ArcTurretAim.NeutralOffset, ArcTurretAim.NeutralOffset), control.Stamp, target, arc.Class.TurretAimKind))]);
    }

    // Where a standing ARC's gun points while it does not fire: at its guard point or where it noticed something, or after
    // the target clients turn it to themselves. The stamp rises once a second.
    private ArcTurretAim RestingAim(WorldArc arc, ArcStanding standing, ArcFireControl control)
    {
        ArcPerception perception = Perception(arc);
        ulong target = perception.Alertness == ArcAiState.Idle || !perception.TargetVisible ? 0 : AiState(arc).Target;
        Vector3D aim = perception.Alertness == ArcAiState.Idle ? standing.GuardPoint : standing.AimPoint(standing.Eye, perception.LastKnownLocation ?? standing.GuardPoint, 0);
        int stamp = AimStamp(control.Profile.AimStampPerSecond, rests: true);
        return new ArcTurretAim([.. control.Weapon.PartIds.Select(part => new ArcGunAim(part, target == 0 ? ArcTurretAim.Locked : ArcTurretAim.Tracking, aim,
            (ArcTurretAim.NeutralOffset, ArcTurretAim.NeutralOffset, ArcTurretAim.NeutralOffset), stamp, target, 0))]);
    }

    // The fire control of a new ARC: none without a weapon or a shooting profile.
    private ArcFireControl? FireControlOf(ArcClass arc, ArcCapabilitySequence sequence, ArcFireLog log, int seed) =>
        _builds[arc] is { Weapon: { } weapon, Profile.Shooting: { } profile }
            ? new ArcFireControl(weapon, arc.TurretStates[weapon.StateMachineClass], profile, sequence, log, _worldStart, seed)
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

            if (motion.Dormant && control is { Phase: ArcFirePhase.Idle, ForcePending: false, Hold: null })
            {
                continue;
            }

            Gunner gunner = new(this, arc, motion, control, () => players ??= Players?.Invoke() ?? []);
            if (control.Update(now, gunner.Situation(), gunner) is { } summary)
            {
                ShotEvents.Add(new ArcShotLogEntry(arc.Index, arc.Class, summary));
            }

            if (motion.Ground is { } ground && control.Weapon.Mortar is not null)
            {
                // Its shell leaves ahead of a target that moves, not toward it.
                ground.Aim = control.Aims ? gunner.Wanted(control.Target) : null;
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

    // The bullets in flight fly on, in the order they were fired; those that flew into a player land, and those that reached
    // their world impact tell clients.
    private void Land(double now)
    {
        if (_flying.Count == 0)
        {
            return;
        }

        IReadOnlyList<ArcSensedPlayer> players = Players?.Invoke() ?? [];
        List<ArcBulletHit> landed = [];
        foreach ((WorldArc arc, ArcWeapon weapon, Vector3D muzzle, double firedAt, ArcBulletFlight flight) in _flying)
        {
            if (flight.Advance(now - firedAt, players) is { } met)
            {
                landed.Add(new ArcBulletHit(arc.Index, arc.Class, arc.Guid, met.Target, weapon, muzzle, met.Entry.Point, met.Entry.Normal,
                    met.Entry.HeightFraction, firedAt + met.Seconds));
            }
            else if (flight is { Ended: true, Impact: { } impact })
            {
                _motions[arc.Index].FireLog.Add(new ArcImpactMessage(firedAt + impact.Seconds, impact, weapon.Ability.ProjectileClass));
            }
        }

        _flying.RemoveAll(bullet => bullet.Flight.Ended);
        foreach (ArcBulletHit hit in landed)
        {
            BulletLanded?.Invoke(hit);
        }
    }

    private void Launch(FlyingBullet bullet)
    {
        if (_flying.Count >= MaxFlyingBullets)
        {
            _flying.RemoveAt(0);
        }

        _flying.Add(bullet);
    }

    // The first unbroken part of the weapon (all are while the ARC takes no damage); null when too few are left for it to fire.
    private static int? IntactPart(ArcMotion motion, ArcFireControl control)
    {
        IReadOnlyList<int> parts = control.Weapon.PartIds;
        if (motion.Health is not { } health)
        {
            return parts[0];
        }

        return ArcCapabilityRules.Works(parts, control.Weapon.RequiredIntactness, health.Health) ? parts.First(part => !health.IsBroken(part)) : null;
    }

    // A bullet in flight: the ARC and weapon that fired it, from where and when.
    private readonly record struct FlyingBullet(WorldArc Arc, ArcWeapon Weapon, Vector3D Muzzle, double FiredAt, ArcBulletFlight Flight);

    // Nearest a blind shot is aimed ahead of the muzzle, in centimetres, so the guns never fold onto the muzzle.
    private const double MinBlindAimDistance = 1000;

    // Aims and fires for one ARC at one update: the muzzle of its first intact gun part, the target where the ARC knows it
    // to be (where the player really is for a forced pattern), lead on the target's movement while seen.
    // It always aims at the target itself; the shot is raised for the bullet's drop.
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

            bool steady = (motion.Hit is not { } hit || hit.Tilt <= control.Profile.MaxTiltDegrees)
                && (feet is not { } at || motion.Ground?.PointsAt(at with { Z = at.Z + control.Profile.AimHeight }, control.Weapon.Ability.MaxMuzzleDeviationDegrees) != false);
            bool points = dead || target == 0 || _perception.Alertness != ArcAiState.Combat || feet is not { } aimed
                || motion.Ground?.HoldsFire(Muzzle(), motion.Ground.Aim ?? aimed with { Z = aimed.Z + control.Profile.AimHeight }, control.Weapon.Ability.MaxMuzzleDeviationDegrees) != true;
            return new ArcFireSituation(!dead && IntactPart(motion, control) is not null, dead, _perception.Alertness, target, _perception.TargetVisible, feet, steady) { Points = points };
        }

        public Vector3D? AimAt(ulong target) =>
            Wanted(target) is not { } aim ? null : motion.Ground?.AimPoint(Muzzle(), aim, control.Weapon.Ability.MaxMuzzleDeviationDegrees) ?? aim;

        public bool Reaches(ulong target) => control.Weapon.Mortar is null || Shot(control.Weapon.Mortar, target) is not null;

        // The target with lead, as far as the ARC knows; for a mortar, along the way its shell leaves.
        public Vector3D? Wanted(ulong target)
        {
            ArcProjectileAbility ability = control.Weapon.Ability;
            if (control.Weapon.Mortar is { } mortar)
            {
                if (Shot(mortar, target) is not { } shot)
                {
                    return null;
                }

                double ahead = MinBlindAimDistance / ArcRoutes.Distance(default, shot.Velocity);
                return new Vector3D(shot.Muzzle.X + (shot.Velocity.X * ahead), shot.Muzzle.Y + (shot.Velocity.Y * ahead), shot.Muzzle.Z + (shot.Velocity.Z * ahead));
            }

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
                ? ArcGunnery.Lead(Muzzle(), centre, moving, ability.MuzzleSpeed, ability.PredictionWeight)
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
            Vector3D blind = new(muzzle.X + (Math.Cos(pose.Yaw) * ahead), muzzle.Y + (Math.Sin(pose.Yaw) * ahead), height);
            return motion.Ground?.AimPoint(muzzle, known ?? blind, 0) ?? blind;
        }

        // The way of a mortar's shell to its target's feet: where the ARC knows them to be, or where they are when its mortar
        // knows without seeing them.
        private ArcMortarShot? Shot(ArcMortar mortar, ulong target)
        {
            ArcProjectileAbility ability = control.Weapon.Ability;
            ArcSensedPlayer? player = control.Forced || control.ForcePending || !mortar.UsesLastKnown ? Live(target) : null;
            if ((player?.Location ?? (_perception.TargetVisible ? _perception.TargetLocation : _perception.LastKnownLocation)) is not { } feet)
            {
                return null;
            }

            Vector3D? velocity = control.Forced && player is { } forced ? forced.Velocity
                : _perception.TargetVisible || !ability.OnlyPredictMovementWithSight ? _perception.LastSeenVelocity
                : null;
            return ArcMortarAim.Lead(mortar, ability, Muzzle(), feet, velocity, arcs._collision);
        }

        // Fires a shell the way there is now; none leaves when there is none.
        private bool FireShell(ArcMortar mortar, double now, ulong target)
        {
            if (Shot(mortar, target) is not { } shot)
            {
                return false;
            }

            ArcProjectileAbility ability = control.Weapon.Ability;
            Vector3D leaving = mortar.AimsGun ? shot.Velocity
                : ArcMortarAim.Within(shot.Velocity, ArcGunnery.MuzzleDirection(GunPose, GunMuzzle().Transform), ability.MaxMuzzleDeviationDegrees);
            Vector3 velocity = new((float)leaving.X, (float)leaving.Y, (float)leaving.Z);
            float range = (float)ability.Range;
            float gravity = (float)ability.GravityScale;
            ArcBulletImpact? impact = arcs._collision is { } collision ? ArcBulletTrace.Trace(collision, shot.Muzzle, velocity, range, gravity) : null;
            arcs.LaunchMissile(arc, control.Weapon, shot.Muzzle, velocity, now, new ArcBulletFlight(shot.Muzzle, velocity, range, gravity, impact, control.Profile), shot.Target);
            return true;
        }

        public (ArcShotMessage? Shot, bool ReachesTarget) Fire(double now, Vector3D aimPoint, ulong target)
        {
            if (control.Weapon.Mortar is { } mortar)
            {
                return (null, FireShell(mortar, now, target));
            }

            ArcProjectileAbility ability = control.Weapon.Ability;
            Vector3D start = Muzzle();
            Vector3D direction = ArcGunnery.Spread(ArcGunnery.Direction(start, aimPoint, arcs.Pose(arc), ability.MuzzleSpeed, ability.GravityScale),
                control.Profile.SpreadDegrees, control.Random);
            Vector3 velocity = new((float)(direction.X * ability.MuzzleSpeed), (float)(direction.Y * ability.MuzzleSpeed), (float)(direction.Z * ability.MuzzleSpeed));
            float range = (float)ability.Range;
            float gravity = (float)ability.GravityScale;
            ArcBulletImpact? impact = arcs._collision is { } collision ? ArcBulletTrace.Trace(collision, start, velocity, range, gravity) : null;
            bool reaches = Live(target) is { } player && Flight().Advance(double.PositiveInfinity, [player]) is not null;
            if (control.Weapon.Missile is not null)
            {
                arcs.LaunchMissile(arc, control.Weapon, start, velocity, now, Flight());
                return (null, reaches);
            }

            arcs.Launch(new FlyingBullet(arc, control.Weapon, start, now, Flight()));
            return (new ArcShotMessage(now, start, velocity, range, gravity, ability.ProjectileClass), reaches);

            ArcBulletFlight Flight() => new(start, velocity, range, gravity, impact, control.Profile);
        }

        public double DistanceTo(Vector3D location) => ArcRoutes.Distance(arcs.Pose(arc).Location, location);

        private ArcPose GunPose => motion.Ground?.GunPose ?? arcs.Pose(arc);

        // Where the muzzle of the first intact gun part is, by the ARC's pose.
        private Vector3D Muzzle() => ArcGunnery.Muzzle(GunPose, GunMuzzle().Transform);

        private ArcMuzzle GunMuzzle()
        {
            int part = IntactPart(motion, control) ?? control.Weapon.PartIds[0];
            return control.Weapon.Muzzles.First(candidate => candidate.PartId == part);
        }

        // The target while it is in the raid and up: a downed or dead player is out of the fight, and no bullet reaches it.
        private ArcSensedPlayer? Live(ulong target) => Listed(target) is { Perceivable: true } player ? player : null;

        private ArcSensedPlayer? Listed(ulong target) =>
            target == 0 ? null : players().FirstOrDefault(player => player.Target == target) is { Target: not 0 } found ? found : null;
    }
}
