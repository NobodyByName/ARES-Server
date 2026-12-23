using System.Globalization;
using Ares.Common.Game.Enemies;
using Ares.Common.GameData;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Enemies;

namespace Ares.Raid.World.Actors;

/// <summary>
/// The raid's ARCs that blow themselves up (<see cref="ArcSelfDestruct"/>). A rolling one can leap at its target before it
/// does (<see cref="ArcLeap"/>). One whose self-destruct runs out explodes: players in reach are reported
/// (<see cref="BlastLanded"/>), other ARCs in reach take its damage, and it breaks itself. One destroyed any other way does
/// not explode.
/// </summary>
public sealed partial class WorldArcs
{
    /// <summary>Name of the log line of each leap of an ARC, once it is over.</summary>
    public const string LeapEventName = "raid_arc_leap";

    private readonly List<WorldArc> _exploding = [];

    /// <summary>How ARCs blow themselves up; without, none does.</summary>
    public ArcSelfDestructData? SelfDestructs { get; init; }

    // The self-destruct of a new ARC: none for one that does not blow itself up.
    private ArcSelfDestruct? SelfDestructOf(ArcClass arc, ArcCapabilitySequence sequence, ArcFireLog log) => SelfDestructs?.Of(arc) is var (explosion, profile)
        ? new ArcSelfDestruct(explosion, arc.TurretStates[explosion.StateMachineClass], profile, log) { Sequence = sequence }
        : null;

    // Moves on the self-destruct of every ARC that has one, then sets off those that ran out.
    private void SelfDestruct(double now)
    {
        _exploding.Clear();
        for (int index = 0; index < _arcs.Count; index++)
        {
            ArcMotion motion = _motions[index];
            WorldArc arc = _arcs[index];
            if (arc.Destroyed || motion is not { SelfDestruct: { } selfDestruct, Health: { } health } || (motion.Dormant && selfDestruct.Phase == ArcSelfDestructPhase.Idle))
            {
                continue;
            }

            ArcPerception perception = Perception(arc);
            Vector3D at = Pose(arc).Location;
            Vector3D? target = perception.Alertness == ArcAiState.Combat ? perception.TargetLocation ?? perception.LastKnownLocation : null;
            ArcSelfDestructSituation situation = new(health.Life == ArcLife.Dead, motion.Ram is not { PreparesOrRushes: true } && ArcExplosionRules.Works(selfDestruct.Explosion, health.Health),
                target is null ? 0 : perception.Target, perception.LastKnownTime, target is { } place ? ArcRoutes.Distance(at, place) : double.PositiveInfinity, target ?? at);
            bool waited = selfDestruct.Phase == ArcSelfDestructPhase.Idle;
            if (selfDestruct.Update(now, situation))
            {
                _exploding.Add(arc);
            }

            FollowLeap(arc, motion, selfDestruct, situation, waited, now);
        }

        foreach (WorldArc arc in _exploding)
        {
            Explode(arc, _motions[arc.Index], _motions[arc.Index].SelfDestruct?.Explosion, now);
        }
    }

    // The leap a self-destruct starts with: a ball takes off for it as soon as it can, and it is logged once it is over.
    private void FollowLeap(WorldArc arc, ArcMotion motion, ArcSelfDestruct selfDestruct, ArcSelfDestructSituation situation, bool waited, double now)
    {
        bool leaping = selfDestruct.Phase == ArcSelfDestructPhase.Leaping;
        if (waited && leaping && selfDestruct.Profile.Leap is { } leap && motion.Ground is ArcRolling rolling)
        {
            motion.Leap = new ArcLeap(rolling.Ball, leap);
        }

        if (motion.Leap?.Update(now, situation.TargetLocation, leaping, situation.Dead) is not { } went)
        {
            return;
        }

        motion.Leap = null;
        DamageEvents.Add(new ArcDamageLogEntry(LeapEventName, string.Create(CultureInfo.InvariantCulture, $"{Describe(arc)} {went} (clock {now:0.00})")));
    }

    // A ball in the air stops at whom it runs into.
    private void BumpInto(ArcLeap leap)
    {
        if (!leap.Ball.Leaping || Players is null || Blast?.Touched(leap.Ball.Location, leap.Ball.Radius, Players()) is not { } touch)
        {
            return;
        }

        leap.Ball.Strike(touch.Way, touch.Depth);
        leap.Bump();
    }

    // An ARC's explosion: it reaches players and ARCs, then the ARC breaks. One that another's explosion broke a moment
    // before does not go off.
    private void Explode(WorldArc arc, ArcMotion motion, ArcExplosion? explosion, double now)
    {
        if (explosion is null || motion is not { Health: { Life: not ArcLife.Dead } health })
        {
            return;
        }

        Vector3D origin = Pose(arc).Location;
        ArcBlastHits? hits = Reach(arc, explosion, origin);
        motion.Exploded = true;
        ArcDamageOutcome own = ArcExplosionRules.SelfDestruct(explosion, health.Model, health.Health);
        Apply(arc, motion, health, own, origin, OwnInstigator(arc), now,
            string.Create(CultureInfo.InvariantCulture, $"exploded, reaching {hits?.Players.Count ?? 0} players and {hits?.Arcs.Count ?? 0} ARCs"), ArcDeathCause.Exploded);
        Hurt(arc, explosion, origin, hits, now, explosion.Damage[0].Type);
    }

    // The parts a self-destruct shows its aim with while it runs, at the target the ARC shows.
    private ArcTurretAim SelfDestructAim(WorldArc arc, ArcSelfDestruct selfDestruct)
    {
        ulong target = selfDestruct.Target == Target(arc) ? selfDestruct.Target : 0;
        return new ArcTurretAim([.. selfDestruct.Explosion.PartIds.Select(part => new ArcGunAim(part, ArcTurretAim.Tracking, default,
            (ArcTurretAim.NeutralOffset, ArcTurretAim.NeutralOffset, ArcTurretAim.NeutralOffset), 0, target, arc.Class.TurretAimKind))]);
    }

    // Network id of the ARC as the instigator of its own explosion.
    private static uint OwnInstigator(WorldArc arc) => unchecked((uint)arc.Guid);
}
