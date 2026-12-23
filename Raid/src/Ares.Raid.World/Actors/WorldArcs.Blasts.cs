using System.Globalization;
using Ares.Common.Game.Enemies;
using Ares.Common.GameData;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Enemies;

namespace Ares.Raid.World.Actors;

/// <summary>An ARC's explosion that hits a player.</summary>
/// <param name="Arc">The ARC.</param>
/// <param name="Origin">Where it went off, in world centimetres.</param>
/// <param name="Player">The player, and what they take.</param>
public sealed record ArcBlastLanding(WorldArc Arc, Vector3D Origin, ArcBlastPlayerHit Player);

/// <summary>
/// The explosions that reach the raid's ARCs: those of an ARC that blows itself up, of an ARC's missile and of a player's
/// launcher.
/// </summary>
public sealed partial class WorldArcs
{
    /// <summary>Works out whom an explosion reaches; without, explosions reach no one.</summary>
    public ArcBlast? Blast { get; init; }

    /// <summary>Called for each player an ARC's explosion hits.</summary>
    public Action<ArcBlastLanding>? BlastLanded { get; init; }

    /// <summary>The balls the ARCs that can be hit take up, wrecks left out.</summary>
    public IEnumerable<ArcBlastBody> Bodies => _arcs
        .Where(arc => !arc.Destroyed && !IsWreck(arc) && _motions[arc.Index] is { Health: not null, Movement: not null })
        .Select(arc => new ArcBlastBody(arc.Index, Pose(arc).Location, _motions[arc.Index].Movement!.BodyRadius));

    /// <summary>The round of a player's launcher explodes: the ARCs it reaches take its damage and go into combat on the shooter.</summary>
    /// <param name="explosion">The explosion.</param>
    /// <param name="origin">Where it goes off, in world centimetres.</param>
    /// <param name="shooter">The player who fired it.</param>
    /// <param name="now">Raid clock, in seconds.</param>
    /// <returns>Whom it reaches; the players among them are the caller's to hurt. Null when explosions reach no one.</returns>
    public ArcBlastHits? Explode(ArcExplosion explosion, Vector3D origin, RoundShooter shooter, double now)
    {
        ArgumentNullException.ThrowIfNull(explosion);
        ArgumentNullException.ThrowIfNull(shooter);
        ArcBlastHits? hits = Blast?.Resolve(explosion, origin, Players?.Invoke() ?? [], Bodies);
        foreach (ArcBlastArcHit hit in hits?.Arcs ?? [])
        {
            WorldArc arc = _arcs[hit.Index];
            if (_damage is null || _motions[hit.Index].Health is not { Life: not ArcLife.Dead } health)
            {
                continue;
            }

            bool whole = _motions[hit.Index].Movement!.BodyRadius <= explosion.Area.Radius;
            Hurt(arc, explosion, ArcExplosionRules.Reached(_damage.Rules, health.Model, health.Health, hit.Share, whole), shooter.Pawn,
                string.Create(CultureInfo.InvariantCulture, $"blasted by 0x{shooter.Pawn:x} ({explosion.Name})"), ArcDeathCause.Blasted, now);
            if (!shooter.Vanished)
            {
                Provoke(arc, shooter.Target, shooter.Location, now);
            }
        }

        return hits;
    }

    // The players and the other ARCs an ARC's explosion reaches.
    private ArcBlastHits? Reach(WorldArc arc, ArcExplosion explosion, Vector3D origin) =>
        Blast?.Resolve(explosion, origin, Players?.Invoke() ?? [], Bodies.Where(other => other.Index != arc.Index));

    // Reports the players an ARC's explosion hits and deals its damage to the ARCs it hits.
    private void Hurt(WorldArc arc, ArcExplosion explosion, Vector3D origin, ArcBlastHits? hits, double now, ArcDamageType type = ArcDamageType.Explosive)
    {
        foreach (ArcBlastPlayerHit player in hits?.Players ?? [])
        {
            BlastLanded?.Invoke(new ArcBlastLanding(arc, origin, player));
        }

        foreach (ArcBlastArcHit hit in hits?.Arcs ?? [])
        {
            if (_motions[hit.Index].Health is { Life: not ArcLife.Dead } reached)
            {
                Hurt(_arcs[hit.Index], explosion, ArcExplosionRules.Spread(reached.Health, hit.Share), OwnInstigator(arc), $"in the explosion of {Describe(arc)}",
                    ArcDeathCause.Exploded, now, type);
            }
        }
    }

    // Deals an explosion's damage to one ARC, by the share each of its parts takes.
    private void Hurt(WorldArc arc, ArcExplosion explosion, IReadOnlyList<double> shares, uint instigator, string what, ArcDeathCause cause, double now,
        ArcDamageType type = ArcDamageType.Explosive)
    {
        ArcMotion motion = _motions[arc.Index];
        if (_damage is null || motion.Health is not { } health)
        {
            return;
        }

        ArcDamageOutcome outcome = ArcExplosionRules.Damage(_damage.Rules, health.Model, health.Health, explosion.Damage, shares);
        Apply(arc, motion, health, outcome, Pose(arc).Location, instigator, now, string.Create(CultureInfo.InvariantCulture, $"{what}: taken {outcome.TakenDamage:0.0}"),
            cause, type);
    }
}
