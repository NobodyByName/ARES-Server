using Ares.Common.Game.Enemies;
using Ares.Common.GameData;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Characters;
using Ares.Structs.Game.Enemies;

namespace Ares.Raid.World.Actors;

/// <summary>A player in the flame of an ARC.</summary>
/// <param name="Arc">The ARC.</param>
/// <param name="Target">The player's <see cref="ArcAiState.TargetComponentName"/> component.</param>
/// <param name="Flame">The flamethrower.</param>
/// <param name="Profile">The ARC's flame profile.</param>
/// <param name="Muzzle">Where the flame leaves the ARC, in world centimetres.</param>
/// <param name="Impact">Where it touched the player, in world centimetres.</param>
/// <param name="Normal">The way out of the player there (unit).</param>
public sealed record ArcFlameHit(WorldArc Arc, ulong Target, ArcFlame Flame, ArcFlameProfile Profile, Vector3D Muzzle, Vector3D Impact, Vector3D Normal);

/// <summary>
/// The flamethrowers of ARCs (<see cref="ArcFlameControl"/>): each fires patterns of flames at its target while its ARC is
/// in combat, right after the guns. Its fire flies on every advance (<see cref="ArcFlameJet"/>) and lands on whoever it
/// touches (<see cref="FlameLanded"/>), the target or not.
/// </summary>
public sealed partial class WorldArcs
{
    // Fastest an ARC on the ground still rolls when it starts its flamethrower, in cm/s.
    private const double RollingStartSpeed = 80;

    private readonly Dictionary<ArcClass, ulong> _flameAbilities = [];
    private readonly Dictionary<ArcClass, SourcedGameplayCue?> _flameCues = [];

    /// <summary>How ARCs use their flamethrowers; without, none does.</summary>
    public ArcFlameData? Flames { get; init; }

    /// <summary>Where players in a flame are reported, each at every advance they are in it; without, nowhere.</summary>
    public Action<ArcFlameHit>? FlameLanded { get; init; }

    /// <summary>The number of the flame an ARC burns now, counted from 1 over its life; 0 while it burns none.</summary>
    /// <param name="arc">The ARC.</param>
    /// <returns>The number.</returns>
    public int FlameOf(WorldArc arc)
    {
        ArgumentNullException.ThrowIfNull(arc);
        return _motions[arc.Index].Flame?.Control.FlameId ?? 0;
    }

    /// <summary>The gameplay cue clients play an ARC's flame with.</summary>
    /// <param name="arc">The ARC.</param>
    /// <returns>The cue, or null for an ARC without a flamethrower.</returns>
    public SourcedGameplayCue? FlameCue(ArcClass arc)
    {
        ArgumentNullException.ThrowIfNull(arc);
        if (_flameCues.TryGetValue(arc, out SourcedGameplayCue? cue))
        {
            return cue;
        }

        cue = _flameAbilities.TryGetValue(arc, out ulong ability) ? Flames?.Cue(arc, ability) : null;
        _flameCues[arc] = cue;
        return cue;
    }

    // The flamethrower of a new ARC: none without one or without a flame profile.
    private ArcFlamer? FlamerOf(ArcClass arc, ArcFireLog log, ArcHealth? health, int seed)
    {
        if (Flames?.Of(arc) is not var (flame, profile))
        {
            return null;
        }

        ArcFlameControl control = new(flame, arc.Flamethrower!, profile, log, health is null ? null : ArcDamageCalculator.FullHealth(health.Model), _worldStart, seed);
        return new ArcFlamer(control, new ArcFlameJet(flame, profile, _collision, control.Random));
    }

    // Each ARC's flamethrower moves on, then its fire flies and lands. A despawned ARC's forgets both, and a forced pattern
    // that stopped gives the ARC its earlier hold back.
    private void Burn(double now)
    {
        IReadOnlyList<ArcSensedPlayer>? players = null;
        List<ArcFlameHit> landed = [];
        for (int index = 0; index < _arcs.Count; index++)
        {
            ArcMotion motion = _motions[index];
            if (motion.Flame is not var (control, jet))
            {
                continue;
            }

            WorldArc arc = _arcs[index];
            if (arc.Destroyed)
            {
                control.Abandon();
                continue;
            }

            players ??= Players?.Invoke() ?? [];
            ArcFireSituation situation = FlameSituation(arc, motion, control, players);
            Vector3D muzzle = ArcGunnery.Muzzle(Pose(arc), control.Flame.Muzzles[0].Transform);
            double distance = situation.TargetFeet is { } feet ? ArcRoutes.Distance(Pose(arc).Location, feet) : double.PositiveInfinity;
            if (control.Update(now, situation, distance) is { } summary)
            {
                ShotEvents.Add(new ArcShotLogEntry(arc.Index, arc.Class, summary));
            }

            if (control.Phase == ArcFirePhase.Idle)
            {
                jet.Lower();
            }
            else if (situation.TargetFeet is { } target)
            {
                jet.Aim(muzzle, target with { Z = target.Z + control.Profile.AimHeight }, now);
            }

            foreach (ArcFlameTouch touch in jet.Advance(now, control.FlameId, control.FlameStartedAt, muzzle, players))
            {
                control.Reached();
                landed.Add(new ArcFlameHit(arc, touch.Target, control.Flame, control.Profile, muzzle, touch.Entry.Point, touch.Entry.Normal));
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

        foreach (ArcFlameHit hit in landed)
        {
            FlameLanded?.Invoke(hit);
        }
    }

    // As for a gun (see Gunner.Situation): a forced pattern knows where its target really is.
    private ArcFireSituation FlameSituation(WorldArc arc, ArcMotion motion, ArcFlameControl control, IReadOnlyList<ArcSensedPlayer> players)
    {
        bool dead = IsWreck(arc);
        ArcPerception perception = motion.Forced is { Alertness: ArcAiState.Idle } ? ArcPerception.None : Perception(arc);
        Vector3D? feet = perception.TargetVisible ? perception.TargetLocation : perception.LastKnownLocation;
        ulong target = perception.Target;
        if ((control.Forced || control.ForcePending) && target != 0 && players.FirstOrDefault(sensed => sensed.Target == target) is { Target: not 0 } player)
        {
            (feet, target) = player.Perceivable ? (player.Location, target) : (feet, 0UL);
        }

        bool steady = motion.Ground is { } ground
            ? ArcRoutes.Distance(ground.Pose.Velocity, default) <= RollingStartSpeed
            : motion.Hit is not { } hit || hit.Tilt <= control.Profile.MaxTiltDegrees;
        return new ArcFireSituation(!dead && FlamethrowerIntact(motion, control), dead, perception.Alertness, target, perception.TargetVisible, feet, steady);
    }

    // Whether enough of the flamethrower's parts are intact for it to work (all are while the ARC takes no damage).
    private static bool FlamethrowerIntact(ArcMotion motion, ArcFlameControl control)
    {
        if (motion.Health is not { } health || control.FullHealth is not { } full)
        {
            return true;
        }

        IReadOnlyList<int> parts = control.Flame.PartIds;
        int intact = parts.Count(part => !(full[part] > 0) || health.Health[part] > 0);
        return intact >= control.Flame.RequiredIntactness * parts.Count;
    }

    // The operator's pattern (see ForceFire).
    private bool ForceFlame(WorldArc arc, ArcMotion motion, ArcFlameControl control, ulong target)
    {
        if (control is not { Phase: ArcFirePhase.Idle, ForcePending: false } || !FlamethrowerIntact(motion, control))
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

    // The barrel follows the target for as long as the flamethrower runs.
    private ArcTurretAim FlameAim(WorldArc arc, ArcFlameControl control)
    {
        if (control.Phase == ArcFirePhase.Idle || arc.Class.Flamethrower is not { AimsItsParts: true })
        {
            return ArcTurretAim.None;
        }

        ulong target = control.Target == AiState(arc).Target ? control.Target : 0;
        return new ArcTurretAim([.. control.Flame.PartIds.Select(part => new ArcGunAim(part, ArcTurretAim.Tracking, default,
            (ArcTurretAim.NeutralOffset, ArcTurretAim.NeutralOffset, ArcTurretAim.NeutralOffset), control.Stamp, target, arc.Class.TurretAimKind))]);
    }

    // An ARC's flamethrower: what runs it and its fire in the air.
    private sealed record ArcFlamer(ArcFlameControl Control, ArcFlameJet Jet);
}
