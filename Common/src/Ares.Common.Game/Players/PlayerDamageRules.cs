using Ares.Common.GameData;
using Ares.Structs.Game.Characters;
using Ares.Structs.Game.Enemies;
using Ares.Structs.Game.Inventory;

namespace Ares.Common.Game.Players;

/// <summary>
/// The player damage rules the game data does not hold, loaded from <c>player-damage.json</c>: whether damage can take a
/// player's last health, the player damage multiplier, and how the height of a hit on a player's capsule picks its zone.
/// </summary>
/// <param name="Lethal">Whether damage can take a player's health to zero; otherwise health stops at <paramref name="HealthFloor"/>.</param>
/// <param name="HealthFloor">The health damage cannot take a player below while damage is not lethal.</param>
/// <param name="DamageMultiplier">Multiplier of all damage to players (the game's player damage multiplier).</param>
/// <param name="HeadTop">Share of the capsule's height, from its top, that counts as the head.</param>
/// <param name="LegsBottom">Share of the capsule's height, from its bottom, that counts as the legs.</param>
public sealed record PlayerDamageRules(bool Lethal, double HealthFloor, double DamageMultiplier, double HeadTop, double LegsBottom)
{
    /// <summary>The lowest health damage can leave a player with: 0 when damage is lethal, else <see cref="HealthFloor"/>.</summary>
    public double EffectiveHealthFloor => Lethal ? 0 : HealthFloor;

    /// <summary>
    /// The zone at <paramref name="heightFraction"/> of a player's capsule, from 0 at its bottom to 1 at its top (clamped):
    /// the head from <c>1 - HeadTop</c> up, the legs below <see cref="LegsBottom"/>, the body between.
    /// </summary>
    /// <param name="heightFraction">Height of the hit on the capsule; NaN counts as its middle.</param>
    /// <returns>The zone.</returns>
    public ArmorZone ZoneAt(double heightFraction)
    {
        double height = double.IsNaN(heightFraction) ? 0.5 : Math.Clamp(heightFraction, 0, 1);
        if (height >= 1 - HeadTop)
        {
            return ArmorZone.Head;
        }

        return height < LegsBottom ? ArmorZone.Legs : ArmorZone.Body;
    }
}

/// <summary>
/// How a hit on a player's capsule lands: its zone from the height split of the <see cref="PlayerDamageRules"/>, and the
/// zone's damage multiplier from the character's bone damage modifiers. A zone takes the largest modifier of the bones
/// mapped to it (the head bone for the head, the thighs for the legs); the body, which no bone is mapped to, takes the
/// default modifier.
/// </summary>
public sealed class PlayerHitZones
{
    private readonly double[] _multipliers;

    /// <summary>Builds the zones.</summary>
    /// <param name="rules">The player damage rules.</param>
    /// <param name="health">The character's health settings from the game data.</param>
    public PlayerHitZones(PlayerDamageRules rules, PlayerHealthDefinition health)
    {
        Rules = rules ?? throw new ArgumentNullException(nameof(rules));
        ArgumentNullException.ThrowIfNull(health);
        _multipliers = [.. Enum.GetValues<ArmorZone>().Select(zone => Multiplier(health, zone))];
    }

    /// <summary>The player damage rules.</summary>
    public PlayerDamageRules Rules { get; }

    /// <summary>The damage multiplier of a capsule hit on <paramref name="zone"/>.</summary>
    /// <param name="zone">The zone.</param>
    /// <returns>The multiplier.</returns>
    public double ZoneMultiplier(ArmorZone zone) => _multipliers[(int)zone];

    /// <summary>A hit of <paramref name="damage"/> at <paramref name="heightFraction"/> of a player's capsule, with its zone's multiplier.</summary>
    /// <param name="damageType">The kind of damage.</param>
    /// <param name="damage">The damage before the player's shield and resistance.</param>
    /// <param name="heightFraction">Height of the hit on the capsule (see <see cref="PlayerDamageRules.ZoneAt"/>).</param>
    /// <returns>The hit.</returns>
    public PlayerHit CapsuleHit(ArcDamageType damageType, double damage, double heightFraction)
    {
        ArmorZone zone = Rules.ZoneAt(heightFraction);
        return new PlayerHit(damageType, damage, zone, ZoneMultiplier(zone));
    }

    /// <summary>A hit of one bullet of an ARC weapon at <paramref name="heightFraction"/> of a player's capsule.</summary>
    /// <param name="weapon">The weapon.</param>
    /// <param name="heightFraction">Height of the hit on the capsule (see <see cref="PlayerDamageRules.ZoneAt"/>).</param>
    /// <returns>The hit, or null when the weapon deals no damage.</returns>
    public PlayerHit? ArcWeaponHit(ArcWeapon weapon, double heightFraction)
    {
        ArgumentNullException.ThrowIfNull(weapon);
        return weapon.Damage.Amount > 0 ? CapsuleHit(weapon.Damage.Type, weapon.Damage.Amount, heightFraction) : null;
    }

    private static double Multiplier(PlayerHealthDefinition health, ArmorZone zone)
    {
        double[] bones =
        [
            .. health.BoneArmorZones.Where(bone => bone.Zone == zone).Select(bone =>
                health.BoneModifiers.FirstOrDefault(modifier => string.Equals(modifier.Bone, bone.Bone, StringComparison.OrdinalIgnoreCase))?.DamageMultiplier
                ?? health.DefaultDamageMultiplier),
        ];
        return bones.Length == 0 ? health.DefaultDamageMultiplier : bones.Max();
    }
}
