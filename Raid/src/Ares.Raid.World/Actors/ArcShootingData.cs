using Ares.Common.Game.Enemies;
using Ares.Common.GameData;
using Ares.Structs.Game.Enemies;

namespace Ares.Raid.World.Actors;

/// <summary>
/// How ARCs fire at players: each ARC's weapon from the game data (the first of its weapons with a procedural activation
/// pattern and a muzzle, the kind an ARC fires at its target) and its shooting profile from the content.
/// </summary>
public sealed class ArcShootingData
{
    private readonly IReadOnlyDictionary<ArcClass, ArcShootingProfile> _profiles;
    private readonly IReadOnlyDictionary<ArcClass, ArcWeapon> _weapons;

    /// <summary>Gathers the weapons and profiles.</summary>
    /// <param name="profiles">The shooting profile of each ARC.</param>
    /// <param name="weapons">The weapon each ARC fires at its target; an ARC without one does not fire.</param>
    private ArcShootingData(IReadOnlyDictionary<ArcClass, ArcShootingProfile> profiles, IReadOnlyDictionary<ArcClass, ArcWeapon> weapons)
    {
        _profiles = profiles ?? throw new ArgumentNullException(nameof(profiles));
        _weapons = weapons ?? throw new ArgumentNullException(nameof(weapons));
    }

    /// <summary>The weapons of the ARCs the servers spawn from the game data, with their shooting profiles.</summary>
    /// <param name="data">The game data.</param>
    /// <param name="profiles">The shooting profile of each ARC (content).</param>
    /// <returns>The shooting data.</returns>
    public static ArcShootingData From(GameDataSet data, IReadOnlyDictionary<ArcClass, ArcShootingProfile> profiles)
    {
        ArgumentNullException.ThrowIfNull(data);
        Dictionary<ArcClass, ArcWeapon> weapons = [];
        foreach (ArcClass arc in Arcs.All)
        {
            if (data.ArcWeapons.ByClass.GetValueOrDefault(arc.Class.Class)?.Weapons
                    .FirstOrDefault(candidate => candidate is { Pattern.Kind: ArcActivationPatternKind.Procedural, Muzzles.Count: > 0 }) is { } weapon)
            {
                weapons[arc] = weapon;
            }
        }

        return new ArcShootingData(profiles, weapons);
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
