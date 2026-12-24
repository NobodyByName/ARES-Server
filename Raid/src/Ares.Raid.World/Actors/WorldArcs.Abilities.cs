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

    // Moves on the abilities of every ARC, one kind after the other. A sleeping ARC only finishes what runs.
    private void UpdateAbilities(double now)
    {
        foreach (ArcAbilityKind kind in s_abilityKinds)
        {
            _abilityPlayers = null;
            for (int index = 0; index < _arcs.Count; index++)
            {
                ArcMotion motion = _motions[index];
                foreach (IArcAbility ability in motion.Abilities)
                {
                    WorldArc arc = _arcs[index];
                    if (ability.Kind == kind && !arc.Destroyed && !(motion.Dormant && ability.Idle))
                    {
                        ability.Update(now, arc, SituationOf(arc) with { Held = motion.SelfDestruct is { HoldsStill: true } }, this);
                    }
                }
            }
        }

        _abilityPlayers = null;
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

    void IArcSurroundings.Land(ArcRamLanding landing) => RamLanded?.Invoke(landing);

    void IArcSurroundings.Log(string name, WorldArc arc, string what, double now) =>
        DamageEvents.Add(new ArcDamageLogEntry(name, string.Create(CultureInfo.InvariantCulture, $"{Describe(arc)} {what} (clock {now:0.00})")));
}
