using System.Globalization;
using Ares.Common.Game.Enemies;
using Ares.Common.GameData;
using Ares.Raid.World.Enemies.Abilities;
using Ares.Raid.World.Enemies.Movement;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Enemies;

namespace Ares.Raid.World.Enemies;

/// <summary>
/// The raid's ARCs that blow themselves up (<see cref="ArcSelfDestruct"/>). A rolling one can leap at its target before it
/// does (<see cref="ArcLeap"/>). One whose self-destruct runs out explodes: players in reach are reported
/// (<see cref="BlastLanded"/>), other ARCs in reach take its damage, and it breaks itself. One destroyed any other way does
/// not explode.
/// </summary>
public sealed partial class WorldArcs
{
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
    private void Explode(WorldArc arc, ArcExplosion explosion, double now)
    {
        ArcMotion motion = _motions[arc.Index];
        if (motion is not { Health: { Life: not ArcLife.Dead } health })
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
