using Ares.Common.Game.Enemies;
using Ares.Common.GameData;
using Ares.Raid.World.Enemies.Abilities;
using Ares.Raid.World.Enemies.Movement;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Characters;
using Ares.Structs.Game.Enemies;

namespace Ares.Raid.World.Enemies;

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
/// The flamethrowers of ARCs (<see cref="ArcFlamer"/>) as the raid and its clients see them: whom their fire touches is
/// reported (<see cref="FlameLanded"/>).
/// </summary>
public sealed partial class WorldArcs
{
    private readonly Dictionary<ArcClass, ulong> _flameAbilities = [];
    private readonly Dictionary<ArcClass, SourcedGameplayCue?> _flameCues = [];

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

        cue = _flameAbilities.TryGetValue(arc, out ulong ability) ? _builds[arc].FlameCue(ability) : null;
        _flameCues[arc] = cue;
        return cue;
    }

    // The flamethrower of a new ARC: none without one or without a flame profile.
    private ArcFlamer? FlamerOf(ArcClass arc, ArcGround? ground, ArcFireLog log, int seed)
    {
        if (_builds[arc] is not { Flame: { } flame, Profile.Flame: { } profile })
        {
            return null;
        }

        ArcFlameControl control = new(flame, arc.Flamethrower!, profile, log, _worldStart, seed);
        return new ArcFlamer(control, new ArcFlameJet(flame, profile, Collision, control.Random), ground);
    }

    // The operator's pattern (see ForceFire).
    private bool ForceFlame(WorldArc arc, ArcMotion motion, ArcFlamer flamer, ulong target)
    {
        ArcFlameControl control = flamer.Control;
        if (control is not { Phase: ArcFirePhase.Idle, ForcePending: false } || motion.Health is not { } health || !flamer.Works(health.Health))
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
}
