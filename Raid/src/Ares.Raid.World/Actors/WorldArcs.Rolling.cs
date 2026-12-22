using System.Globalization;
using Ares.Common.Game.Enemies;
using Ares.Common.GameData;
using Ares.Raid.World.Collision;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Enemies;
using Ares.Structs.Game.Pendulum;

namespace Ares.Raid.World.Actors;

/// <summary>An ARC's explosion that hits a player.</summary>
/// <param name="Arc">The ARC.</param>
/// <param name="Origin">Where it went off, in world centimetres.</param>
/// <param name="Player">The player, and what they take.</param>
public sealed record ArcBlastLanding(WorldArc Arc, Vector3D Origin, ArcBlastPlayerHit Player);

/// <summary>
/// The raid's rolling ARCs (<see cref="ArcRolling"/>). They roll instead of flying: no idle flight, hit reaction or engaged
/// flight. One leaps at its target before it blows itself up (<see cref="ArcLeap"/>), and one whose self-destruct runs out
/// explodes: players in reach are reported (<see cref="BlastLanded"/>), other ARCs in reach take its damage, and it breaks
/// itself. One destroyed any other way does not explode.
/// </summary>
public sealed partial class WorldArcs
{
    /// <summary>Name of the log line of each leap of an ARC, once it is over.</summary>
    public const string LeapEventName = "raid_arc_leap";

    private readonly List<WorldArc> _exploding = [];

    /// <summary>What the raid's rolling ARCs run on; without, none can spawn.</summary>
    public ArcRollingData? RollingData { get; init; }

    /// <summary>Works out whom an explosion reaches; without, explosions reach no one.</summary>
    public ArcBlast? Blast { get; init; }

    /// <summary>Called for each player an ARC's explosion hits.</summary>
    public Action<ArcBlastLanding>? BlastLanded { get; init; }

    // Adds a rolling ARC at its place.
    private WorldArc Roll(WorldArc arc, ArcRollingProfile profile, double yaw, CollisionWorld? collision, int seed)
    {
        ArcFireLog log = new();
        ArcSelfDestruct? selfDestruct = RollingData?.Explosions.GetValueOrDefault(arc.Class.Class.Class)?.Explosions is [{ } explosion, ..]
            && RollingData.SelfDestructs.TryGetValue(arc.Class, out ArcSelfDestructProfile? trigger) && arc.Class.TurretStates.Values.FirstOrDefault() is { } states
                ? new ArcSelfDestruct(explosion, states, trigger, log)
                : null;
        _arcs.Add(arc);
        _motions.Add(new ArcMotion(null, null, collision, seed, HealthOf(arc.Class), SensesOf(arc))
        {
            Movement = profile,
            Contact = new ArcContactBody(arc.Index, profile),
            FireLog = log,
            Rolling = new ArcRolling(profile, arc.Location, yaw, collision, RollingData?.Paths, selfDestruct, seed, _now),
        });
        return arc;
    }

    // Moves a rolling ARC on; a dead one's wreck piece follows it until it lies still.
    private void MoveRolling(WorldArc arc, ArcMotion motion, ArcRolling rolling, ArcPerception perception, double now)
    {
        rolling.Advance(now, perception);
        if (rolling.Body.Leaping && Players is not null && Blast?.Touched(rolling.Body.Location, rolling.Body.Radius, Players()) is { } touch)
        {
            rolling.Body.Strike(touch.Way, touch.Depth);
            rolling.Leap?.Bump();
        }

        if (rolling.Body.Lost)
        {
            // It fell out of the map.
            _arcs[arc.Index] = arc with { Destroyed = true };
            return;
        }

        if (motion.Health is not { Life: ArcLife.Dead } health || motion.WreckSettled)
        {
            return;
        }

        PlaceWreck(arc, health);
        motion.WreckSettled = rolling.Body.Asleep;
    }

    // Moves on the self-destruct of every rolling ARC, then sets off those that ran out.
    private void SelfDestruct(double now)
    {
        _exploding.Clear();
        foreach (WorldArc arc in _arcs)
        {
            ArcMotion motion = _motions[arc.Index];
            if (arc.Destroyed || motion.Rolling is not { SelfDestruct: { } selfDestruct } rolling || motion.Health is not { } health)
            {
                continue;
            }

            ArcPerception perception = Perception(arc);
            Vector3D at = Pose(arc).Location;
            Vector3D? target = perception.Alertness == ArcAiState.Combat ? perception.TargetLocation ?? perception.LastKnownLocation : null;
            ArcSelfDestructSituation situation = new(health.Life == ArcLife.Dead, ArcExplosionRules.Works(selfDestruct.Explosion, health.Health),
                target is null ? 0 : perception.Target, perception.LastKnownTime, target is { } place ? ArcRoutes.Distance(at, place) : double.PositiveInfinity, target ?? at);
            bool waited = selfDestruct.Phase == ArcSelfDestructPhase.Idle;
            if (selfDestruct.Update(now, situation))
            {
                _exploding.Add(arc);
            }

            bool leaping = selfDestruct.Phase == ArcSelfDestructPhase.Leaping;
            if (waited && leaping && selfDestruct.Profile.Leap is { } leap)
            {
                rolling.Leap = new ArcLeap(rolling.Body, leap);
            }

            if (rolling.Leap?.Update(now, situation.TargetLocation, leaping, situation.Dead) is not { } went)
            {
                continue;
            }

            rolling.Leap = null;
            _damageEvents.Add(new ArcDamageLogEntry(LeapEventName, string.Create(CultureInfo.InvariantCulture, $"{Describe(arc)} {went} (clock {now:0.00})")));
        }

        foreach (WorldArc arc in _exploding)
        {
            Explode(arc, _motions[arc.Index], now);
        }
    }

    // An ARC's explosion: it reaches players and ARCs, then the ARC breaks. One that another's explosion broke a moment
    // before does not go off.
    private void Explode(WorldArc arc, ArcMotion motion, double now)
    {
        if (motion is not { Rolling: { SelfDestruct.Explosion: { } explosion } rolling, Health: { Life: not ArcLife.Dead } health })
        {
            return;
        }

        Vector3D origin = Pose(arc).Location;
        ArcBlastHits? hits = Reach(arc, explosion, origin);
        rolling.Die(exploded: true);
        ArcDamageOutcome own = ArcExplosionRules.SelfDestruct(explosion, health.Model, health.Health);
        Apply(arc, motion, health, own, origin, OwnInstigator(arc), now,
            string.Create(CultureInfo.InvariantCulture, $"exploded, reaching {hits?.Players.Count ?? 0} players and {hits?.Arcs.Count ?? 0} ARCs"), ArcDeathCause.Exploded);
        Hurt(arc, explosion, origin, hits, now);
    }

    // The players and the other ARCs an ARC's explosion reaches.
    private ArcBlastHits? Reach(WorldArc arc, ArcExplosion explosion, Vector3D origin) =>
        Blast?.Resolve(explosion, origin, Players?.Invoke() ?? [], _arcs
            .Where(other => other.Index != arc.Index && !other.Destroyed && !IsWreck(other) && _motions[other.Index] is { Health: not null, Movement: not null })
            .Select(other => new ArcBlastBody(other.Index, Pose(other).Location, _motions[other.Index].Movement!.BodyRadius)));

    // Reports the players an ARC's explosion hits and deals its damage to the ARCs it hits.
    private void Hurt(WorldArc arc, ArcExplosion explosion, Vector3D origin, ArcBlastHits? hits, double now)
    {
        foreach (ArcBlastPlayerHit player in hits?.Players ?? [])
        {
            BlastLanded?.Invoke(new ArcBlastLanding(arc, origin, player));
        }

        foreach (ArcBlastArcHit hit in hits?.Arcs ?? [])
        {
            ArcMotion other = _motions[hit.Index];
            if (other.Health is not { Life: not ArcLife.Dead } reached || _damage is null)
            {
                continue;
            }

            ArcDamageOutcome outcome = ArcExplosionRules.Damage(_damage.Rules, reached.Model, reached.Health, explosion.Damage, ArcExplosionRules.Spread(reached.Health, hit.Share));
            Apply(_arcs[hit.Index], other, reached, outcome, Pose(_arcs[hit.Index]).Location, OwnInstigator(arc), now,
                string.Create(CultureInfo.InvariantCulture, $"in the explosion of {Describe(arc)}: taken {outcome.TakenDamage:0.0}"), ArcDeathCause.Exploded, ArcDamageType.Explosive);
        }
    }

    // The variables only a rolling ARC has, or null for any other ARC.
    private IReadOnlyDictionary<int, IReadOnlyList<PendulumValue>>? Own(WorldArc arc)
    {
        if (_motions[arc.Index].Rolling is not { } rolling)
        {
            return null;
        }

        IReadOnlyList<ArcGunAim> aim = rolling.SelfDestruct is { Started: true } selfDestruct
            ? [.. selfDestruct.Explosion.PartIds.Select(part => new ArcGunAim(part, ArcTurretAim.Tracking, default,
                (ArcTurretAim.NeutralOffset, ArcTurretAim.NeutralOffset, ArcTurretAim.NeutralOffset), 0, selfDestruct.Target == Target(arc) ? selfDestruct.Target : 0,
                arc.Class.TurretAimKind))]
            : [];
        return rolling.Slots(arc.Class, arc.Index, aim, (_now ?? _worldStart) - _worldStart);
    }

    // Network id of the ARC as the instigator of its own explosion.
    private static uint OwnInstigator(WorldArc arc) => unchecked((uint)arc.Guid);
}
