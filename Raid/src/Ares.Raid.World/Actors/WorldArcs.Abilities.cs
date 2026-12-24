using System.Globalization;
using Ares.Common.GameData;
using Ares.Raid.World.Collision;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Enemies;

namespace Ares.Raid.World.Actors;

/// <summary>The abilities of the raid's ARCs (<see cref="IArcAbility"/>), and what they reach of the raid.</summary>
public sealed partial class WorldArcs : IArcSurroundings
{
    private static readonly ArcAbilityKind[] s_abilityKinds = Enum.GetValues<ArcAbilityKind>();

    private readonly List<ArcSensedPlayer> _seen = [];

    // The ARCs that blow themselves up once the abilities of the kind that is moved on are through.
    private readonly List<(WorldArc Arc, ArcExplosion Explosion)> _exploding = [];

    // The players as the abilities of the kind that is moved on found them.
    private IReadOnlyList<ArcSensedPlayer>? _abilityPlayers;

    /// <summary>Called for each player an ARC's charge hits.</summary>
    public Action<ArcRamLanding>? RamLanded { get; init; }

    IReadOnlyList<ArcSensedPlayer> IArcSurroundings.Players => _abilityPlayers ??= Players?.Invoke() ?? [];

    CollisionWorld? IArcSurroundings.Collision => _collision;

    // The ram of a new ARC; none for one that does not charge.
    private ArcRamming? RammingOf(ArcClass arc, ArcGround? ground, ArcCapabilitySequence sequence, ArcFireLog log) =>
        ground is ArcRolling rolling && arc.Ram is { } ability && _builds[arc] is { Ram: { } ram, Profile.Ram: { } profile }
            ? new ArcRamming(ram, ability, profile, rolling, sequence, log)
            : null;

    // The shrapnel blast of a new ARC; none for one that throws none.
    private ArcShrapnelBlast? ShrapnelOf(ArcClass arc, ArcCapabilitySequence sequence, ArcFireLog log, int seed) =>
        arc.Shrapnel is { } ability && _builds[arc] is { Shrapnel: { } shrapnel, Profile.Shrapnel: { } profile }
            ? new ArcShrapnelBlast(shrapnel, ability, profile, sequence, log, seed)
            : null;

    // The self-destruct of a new ARC; none for one that does not blow itself up.
    private ArcSelfDestruct? SelfDestructOf(ArcClass arc, ArcGround? ground, ArcCapabilitySequence sequence, ArcFireLog log) =>
        _builds[arc] is { SelfDestruct: { } explosion, Profile.SelfDestruct: { } profile }
            ? new ArcSelfDestruct(explosion, arc.TurretStates[explosion.StateMachineClass], profile, log) { Sequence = sequence, Rolling = ground as ArcRolling }
            : null;

    // The shockwaves of a new ARC it has a capability and game data for, and its jumps if it walks; none for one with neither.
    private ArcShockwavesAndJumps? ShockwavesAndJumpsOf(ArcClass arc, ArcGround? ground, CollisionWorld? collision, ArcCapabilitySequence sequence, ArcFireLog log, int seed)
    {
        ArcShockwave[] waves =
        [
            .. from ability in arc.Shockwaves
               join wave in _builds[arc].Explosions on ability.CapabilityId equals wave.CapabilityId
               select new ArcShockwave(wave, ability, _builds[arc].Profile.Shockwaves.FirstOrDefault(profile => profile.CapabilityId == wave.CapabilityId), sequence, log),
        ];
        ArcJumping? jumping = ground is ArcWalking walking && arc.Jumps.Count > 0 && _builds[arc] is { Jumps: { Count: > 0 } jumps, Profile.Jump: { } profile }
            ? new ArcJumping(jumps, arc.Jumps, profile, walking, collision, sequence, log, seed)
            : null;
        return waves.Length == 0 && jumping is null ? null : new ArcShockwavesAndJumps(waves, jumping);
    }

    // Moves on the abilities of every ARC, one kind after the other. A sleeping ARC only finishes what runs.
    private void UpdateAbilities(double now)
    {
        foreach (ArcAbilityKind kind in s_abilityKinds)
        {
            _abilityPlayers = null;
            _exploding.Clear();
            for (int index = 0; index < _arcs.Count; index++)
            {
                ArcMotion motion = _motions[index];
                foreach (IArcAbility ability in motion.Abilities)
                {
                    WorldArc arc = _arcs[index];
                    if (ability.Kind == kind && !arc.Destroyed && !(motion.Dormant && ability.Idle))
                    {
                        ability.Update(now, arc, SituationOf(arc) with { Held = AnotherHolds(motion, ability) }, this);
                    }
                }
            }

            foreach ((WorldArc arc, ArcExplosion explosion) in _exploding)
            {
                Explode(arc, explosion, now);
            }
        }

        _abilityPlayers = null;
    }

    // Whether another ability of an ARC is in the way of one.
    private static bool AnotherHolds(ArcMotion motion, IArcAbility ability)
    {
        foreach (IArcAbility other in motion.Abilities)
        {
            if (other != ability && other.HoldsOthers)
            {
                return true;
            }
        }

        return false;
    }

    // Whether an ability keeps an ARC where it is.
    private static bool AbilityHoldsStill(ArcMotion motion)
    {
        foreach (IArcAbility ability in motion.Abilities)
        {
            if (ability.HoldsStill)
            {
                return true;
            }
        }

        return false;
    }

    IReadOnlyList<ArcSensedPlayer> IArcSurroundings.SeenBy(WorldArc arc)
    {
        ArcPerception perception = Perception(arc);
        _seen.Clear();
        foreach (ArcSensedPlayer player in Players?.Invoke() ?? [])
        {
            bool seen = player.Target == perception.Target ? perception.TargetVisible : _motions[arc.Index].Senses?.PerceptionOf(player.Target).TargetVisible == true;
            if (player.Perceivable && seen)
            {
                _seen.Add(player);
            }
        }

        return _seen;
    }

    void IArcSurroundings.Launch(WorldArc arc, ArcWeapon weapon, Vector3D muzzle, double now, ArcBulletFlight flight) =>
        Launch(new FlyingBullet(arc, weapon, muzzle, now, flight));

    ArcBlastHits? IArcSurroundings.Reach(WorldArc arc, ArcExplosion explosion, Vector3D origin) => Reach(arc, explosion, origin);

    void IArcSurroundings.Hurt(WorldArc arc, ArcExplosion explosion, Vector3D origin, ArcBlastHits? hits, double now, ArcDamageType type) =>
        Hurt(arc, explosion, origin, hits, now, type);

    void IArcSurroundings.Explode(WorldArc arc, ArcExplosion explosion, double now) => Explode(arc, explosion, now);

    void IArcSurroundings.ExplodeLast(WorldArc arc, ArcExplosion explosion) => _exploding.Add((arc, explosion));

    void IArcSurroundings.Land(ArcRamLanding landing) => RamLanded?.Invoke(landing);

    void IArcSurroundings.Log(string name, WorldArc arc, string what, double now) =>
        DamageEvents.Add(new ArcDamageLogEntry(name, string.Create(CultureInfo.InvariantCulture, $"{Describe(arc)} {what} (clock {now:0.00})")));
}
