using System.Globalization;
using Ares.Common.Game.Enemies;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Enemies;

namespace Ares.Raid.World.Actors;

/// <summary>The melee hits on the raid's ARCs.</summary>
public sealed partial class WorldArcs
{
    /// <summary>
    /// A player's melee attack hits an ARC: it takes the damage and goes into combat on them. Which part the weapon struck is
    /// not known, so the frame takes <see cref="ArcDamageRules.MeleeFrameShare"/> of the damage.
    /// </summary>
    /// <param name="index">The ARC's index.</param>
    /// <param name="damage">The attack's damage.</param>
    /// <param name="impact">Where it hit, in world centimetres.</param>
    /// <param name="attacker">The player.</param>
    /// <param name="now">Raid clock, in seconds.</param>
    public void Strike(int index, double damage, Vector3D impact, RoundShooter attacker, double now)
    {
        ArgumentNullException.ThrowIfNull(attacker);
        ArcMotion motion = _motions[index];
        if (motion.Health is not { Life: not ArcLife.Dead } health)
        {
            return;
        }

        WorldArc arc = _arcs[index];
        double[] shares = [.. health.Health.Select((_, part) => part == health.Model.FramePartId ? _damage.MeleeFrameShare : 0)];
        ArcDamageOutcome outcome = ArcExplosionRules.Damage(_damage, health.Model, health.Health, [new ArcAttackDamage(ArcDamageType.Melee, damage)], shares);
        Apply(arc, motion, health, outcome, impact, attacker.Pawn, now,
            string.Create(CultureInfo.InvariantCulture, $"struck by 0x{attacker.Pawn:x}: taken {outcome.TakenDamage:0.0}"), ArcDeathCause.Struck, ArcDamageType.Melee);
        if (!attacker.Vanished)
        {
            Provoke(arc, attacker.Target, attacker.Location, now);
        }
    }
}
