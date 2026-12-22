using Ares.Common.Game.Enemies;
using Ares.Common.GameData;
using Ares.Structs.Game.Enemies;

namespace Ares.Raid.World.Actors;

/// <summary>
/// How ARCs fire at players: each ARC's weapon from the game data (the first of its weapons with a muzzle that fires single
/// shots or a procedural activation pattern) and its shooting profile from the content. A weapon whose
/// state machine's states are not known (<see cref="ArcClass.TurretStates"/>) is not fired (<see cref="Unsupported"/>).
/// </summary>
public sealed class ArcShootingData
{
    private readonly IReadOnlyDictionary<ArcClass, ArcShootingProfile> _profiles;
    private readonly IReadOnlyDictionary<ArcClass, ArcWeapon> _weapons;

    /// <summary>Gathers the weapons and profiles.</summary>
    /// <param name="profiles">The shooting profile of each ARC.</param>
    /// <param name="weapons">The weapon each ARC fires at its target; an ARC without one does not fire.</param>
    /// <param name="unsupported">The weapons left out.</param>
    private ArcShootingData(IReadOnlyDictionary<ArcClass, ArcShootingProfile> profiles, IReadOnlyDictionary<ArcClass, ArcWeapon> weapons,
        IReadOnlyList<(ArcClass Arc, ArcWeapon Weapon)> unsupported)
    {
        _profiles = profiles ?? throw new ArgumentNullException(nameof(profiles));
        _weapons = weapons ?? throw new ArgumentNullException(nameof(weapons));
        Unsupported = unsupported ?? throw new ArgumentNullException(nameof(unsupported));
    }

    /// <summary>The weapons ARCs do not fire because the states of their state machine are not known.</summary>
    public IReadOnlyList<(ArcClass Arc, ArcWeapon Weapon)> Unsupported { get; }

    /// <summary>The weapons of the ARCs the servers spawn from the game data, with their shooting profiles.</summary>
    /// <param name="data">The game data.</param>
    /// <param name="profiles">The shooting profile of each ARC (content).</param>
    /// <returns>The shooting data.</returns>
    public static ArcShootingData From(GameDataSet data, IReadOnlyDictionary<ArcClass, ArcShootingProfile> profiles)
    {
        ArgumentNullException.ThrowIfNull(data);
        return From(data.ArcWeapons.ByClass, profiles);
    }

    /// <summary>The weapons of the ARCs the servers spawn, with their shooting profiles.</summary>
    /// <param name="sets">The weapon sets by ARC class path.</param>
    /// <param name="profiles">The shooting profile of each ARC (content).</param>
    /// <returns>The shooting data.</returns>
    public static ArcShootingData From(IReadOnlyDictionary<string, ArcWeaponSet> sets, IReadOnlyDictionary<ArcClass, ArcShootingProfile> profiles)
    {
        ArgumentNullException.ThrowIfNull(sets);
        Dictionary<ArcClass, ArcWeapon> weapons = [];
        List<(ArcClass Arc, ArcWeapon Weapon)> unsupported = [];
        foreach (ArcClass arc in Arcs.All)
        {
            if (sets.GetValueOrDefault(arc.Class.Class)?.Weapons
                    .FirstOrDefault(candidate => candidate is
                    {
                        Pattern.Kind: ArcActivationPatternKind.Single or ArcActivationPatternKind.Procedural,
                        Muzzles.Count: > 0,
                    }) is not { } weapon)
            {
                continue;
            }

            if (arc.TurretStates.ContainsKey(weapon.StateMachineClass))
            {
                weapons[arc] = weapon;
            }
            else
            {
                unsupported.Add((arc, weapon));
            }
        }

        return new ArcShootingData(profiles, weapons, unsupported);
    }

    /// <summary>An ARC's shooting profile.</summary>
    /// <param name="arc">The ARC.</param>
    /// <returns>The profile, or null when the content has none.</returns>
    public ArcShootingProfile? Profile(ArcClass arc) => _profiles.GetValueOrDefault(arc);

    /// <summary>The weapon an ARC fires at its target.</summary>
    /// <param name="arc">The ARC.</param>
    /// <returns>The weapon, or null for an ARC that has none.</returns>
    public ArcWeapon? Weapon(ArcClass arc) => _weapons.GetValueOrDefault(arc);
}
