using Ares.Common.Game.Inventory;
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
/// How a hit on a player lands. A capsule hit takes its zone from the height split of the <see cref="PlayerDamageRules"/>,
/// and the zone's damage multiplier from the character's bone damage modifiers: a zone takes the largest modifier of the
/// bones mapped to it (the head bone for the head, the thighs for the legs); the body, which no bone is mapped to, takes the
/// default modifier. A hit on a bone takes the zone and the modifier of the nearest of the bone and its ancestors that has
/// one, as the character's health settings map them.
/// </summary>
public sealed class PlayerHitZones
{
    private readonly double[] _multipliers;
    private readonly string[] _bones;
    private readonly Dictionary<string, string?> _parents;
    private readonly Dictionary<string, ArmorZone> _boneZones;
    private readonly Dictionary<string, (double Multiplier, bool Critical)> _boneModifiers;
    private readonly (double Multiplier, bool Critical) _defaultModifier;

    /// <summary>Builds the zones.</summary>
    /// <param name="rules">The player damage rules.</param>
    /// <param name="health">The character's health settings from the game data.</param>
    public PlayerHitZones(PlayerDamageRules rules, PlayerHealthDefinition health)
    {
        Rules = rules ?? throw new ArgumentNullException(nameof(rules));
        ArgumentNullException.ThrowIfNull(health);
        _multipliers = [.. Enum.GetValues<ArmorZone>().Select(zone => Multiplier(health, zone))];
        _bones = [.. health.Bones.Select(bone => bone.Name)];
        _parents = health.Bones.ToDictionary(bone => bone.Name, bone => bone.Parent, StringComparer.OrdinalIgnoreCase);
        _boneZones = health.BoneArmorZones.ToDictionary(bone => bone.Bone, bone => bone.Zone, StringComparer.OrdinalIgnoreCase);
        _boneModifiers = health.BoneModifiers.ToDictionary(bone => bone.Bone, bone => (bone.DamageMultiplier, bone.Critical), StringComparer.OrdinalIgnoreCase);
        _defaultModifier = (health.DefaultDamageMultiplier, health.DefaultCritical);
    }

    /// <summary>The player damage rules.</summary>
    public PlayerDamageRules Rules { get; }

    /// <summary>The damage multiplier of a capsule hit on <paramref name="zone"/>.</summary>
    /// <param name="zone">The zone.</param>
    /// <returns>The multiplier.</returns>
    public double ZoneMultiplier(ArmorZone zone) => _multipliers[(int)zone];

    /// <summary>The name of a bone of the character's skeleton.</summary>
    /// <param name="index">Its position in the skeleton.</param>
    /// <returns>The name; null when the skeleton has no such bone.</returns>
    public string? BoneName(int index) => _bones.ElementAtOrDefault(index);

    /// <summary>
    /// The zone of a hit on <paramref name="bone"/>: that of the nearest of the bone and its ancestors with a zone entry, else
    /// <see cref="PlayerHealthDefaults.UnmappedArmorZone"/>. A bone the skeleton does not have takes only its own entry.
    /// </summary>
    /// <param name="bone">The hit bone's name (any case).</param>
    /// <returns>The zone.</returns>
    public ArmorZone BoneZone(string bone) => Nearest(bone, _boneZones) ?? PlayerHealthDefaults.UnmappedArmorZone;

    /// <summary>
    /// The damage multiplier of a hit on <paramref name="bone"/>: that of the nearest of the bone and its ancestors with a
    /// damage modifier, else the default modifier. A bone the skeleton does not have takes only its own modifier.
    /// </summary>
    /// <param name="bone">The hit bone's name (any case).</param>
    /// <returns>The multiplier.</returns>
    public double BoneMultiplier(string bone) => BoneModifier(bone).Multiplier;

    /// <summary>
    /// A hit of one projectile of a gun on <paramref name="bone"/>: its damage with the bone's zone and multiplier, or with
    /// the gun's own critical multiplier on a bone whose hits are critical, and what a player's shield takes on top.
    /// </summary>
    /// <param name="shot">What the gun's projectiles do.</param>
    /// <param name="bone">The hit bone's name (any case).</param>
    /// <param name="falloff">The gun's distance falloff multiplier.</param>
    /// <returns>The hit.</returns>
    public PlayerHit ShotHit(ShotDamage shot, string bone, double falloff)
    {
        ArgumentNullException.ThrowIfNull(shot);
        ArgumentNullException.ThrowIfNull(bone);
        (double multiplier, bool critical) = BoneModifier(bone);
        PlayerDamagePart physical = new(ArcDamageType.Blunt, shot.Damage.Physical);
        return new PlayerHit(
            shot.PlayerShieldBonus > 0 ? [physical, new PlayerDamagePart(ArcDamageType.ArmorOnly, shot.Damage.Physical * shot.PlayerShieldBonus)] : [physical],
            BoneZone(bone),
            critical ? shot.Damage.CriticalMultiplier : multiplier,
            falloff,
            shot.Damage.SparesHealthWhileShielded);
    }

    /// <summary>A hit of <paramref name="damage"/> on <paramref name="bone"/>, with the bone's zone and multiplier.</summary>
    /// <param name="damageType">The kind of damage.</param>
    /// <param name="damage">The damage the source deals, before the player's shield and resistance.</param>
    /// <param name="bone">The hit bone's name (any case).</param>
    /// <param name="falloff">The source's distance falloff multiplier.</param>
    /// <returns>The hit.</returns>
    public PlayerHit BoneHit(ArcDamageType damageType, double damage, string bone, double falloff = 1)
    {
        ArgumentNullException.ThrowIfNull(bone);
        return new PlayerHit(damageType, damage, BoneZone(bone), BoneMultiplier(bone), falloff);
    }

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

    private (double Multiplier, bool Critical) BoneModifier(string bone) => Nearest(bone, _boneModifiers) ?? _defaultModifier;

    // The entry of the nearest of the bone and its ancestors that has one; the game data's bone tree has its parents first,
    // so the walk ends at the root.
    private T? Nearest<T>(string bone, Dictionary<string, T> entries)
        where T : struct
    {
        for (string? at = bone; at is not null; at = _parents.GetValueOrDefault(at))
        {
            if (entries.TryGetValue(at, out T value))
            {
                return value;
            }
        }

        return null;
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
