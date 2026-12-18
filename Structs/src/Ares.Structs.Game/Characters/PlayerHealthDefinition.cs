using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Game.Characters;

/// <summary>
/// The health settings of the raider character class: the values its health component (<c>UHealthComponent</c>) and its
/// per-bone damage modifier component (<c>UPerBoneModifierComponent</c>) resolve to, or <see cref="PlayerHealthDefaults"/>
/// where no cooked object sets them. Bone names compare ignoring case.
/// </summary>
/// <param name="CharacterClass">Class path of the raider character.</param>
/// <param name="MaxHealth">Health of a raider at full health (<c>MaxHealth</c>); a raider's health and max health start at it.</param>
/// <param name="MaxDbnoHealth">
/// Downed health of a full-health downed raider (<c>MaxDBNOHealth</c>); a raider's downed health and max downed health
/// start at it.
/// </param>
/// <param name="DefaultDamageMultiplier">
/// Damage multiplier of a hit on a bone that has no entry in <paramref name="BoneModifiers"/> and no ancestor with one
/// (<c>DefaultModifier.DamageMul</c>).
/// </param>
/// <param name="DefaultCritical">Whether such a hit is critical (<c>DefaultModifier.bIsCritical</c>).</param>
/// <param name="BoneModifiers">
/// Damage modifiers by bone (<c>Modifiers</c>), ordered by bone name (ordinal): a hit takes the entry of the nearest of its
/// bone and the bone's ancestors that has one.
/// </param>
/// <param name="BoneArmorZones">
/// Armor zones by bone (<c>BoneArmorMappingSetup</c>), ordered by bone name (ordinal): a bone is in the zone of the nearest
/// of itself and its ancestors that has one, else in <see cref="PlayerHealthDefaults.UnmappedArmorZone"/>.
/// </param>
/// <param name="Bones">
/// The character's bone tree, in which a hit bone's ancestors are found: each bone with its parent, the root first and every
/// other bone after its parent.
/// </param>
public sealed record PlayerHealthDefinition(
    string CharacterClass,
    double MaxHealth,
    double MaxDbnoHealth,
    double DefaultDamageMultiplier,
    bool DefaultCritical,
    IReadOnlyList<PlayerBoneModifier> BoneModifiers,
    IReadOnlyList<PlayerBoneArmorZone> BoneArmorZones,
    IReadOnlyList<PlayerBone> Bones);

/// <summary>A bone of the character's skeleton.</summary>
/// <param name="Name">The bone name.</param>
/// <param name="Parent">The parent bone's name; null for the root.</param>
public sealed record PlayerBone(string Name, string? Parent);

/// <summary>The damage modifier of hits on a bone and the bones under it (<c>FPerBoneModifier</c>).</summary>
/// <param name="Bone">The bone name.</param>
/// <param name="DamageMultiplier">Multiplier of the hit's damage (<c>DamageMul</c>).</param>
/// <param name="Critical">Whether the hit is critical (<c>bIsCritical</c>).</param>
public sealed record PlayerBoneModifier(string Bone, double DamageMultiplier, bool Critical);

/// <summary>The armor zone of a bone and the bones under it.</summary>
/// <param name="Bone">The bone name.</param>
/// <param name="Zone">The zone.</param>
public sealed record PlayerBoneArmorZone(string Bone, ArmorZone Zone);

/// <summary>
/// The class defaults of the health and per-bone damage modifier component scripts that the raider character takes where
/// its cooked components set none, and the zone of a bone no zone entry covers.
/// </summary>
public static class PlayerHealthDefaults
{
    /// <summary><c>MaxHealth</c> of a health component.</summary>
    public const double MaxHealth = 100;

    /// <summary><c>MaxDBNOHealth</c> of a health component.</summary>
    public const double MaxDbnoHealth = 200;

    /// <summary><c>DamageMul</c> of a per-bone modifier.</summary>
    public const double DamageMultiplier = 1;

    /// <summary><c>bIsCritical</c> of a per-bone modifier.</summary>
    public const bool Critical = false;

    /// <summary>The zone of a bone neither it nor an ancestor has a zone entry for.</summary>
    public const ArmorZone UnmappedArmorZone = ArmorZone.Body;

    /// <summary><c>BoneArmorMappingSetup</c> of a health component: the head, and the thighs as legs.</summary>
    public static IReadOnlyList<PlayerBoneArmorZone> BoneArmorZones { get; } =
    [
        new("Head", ArmorZone.Head),
        new("thigh_l", ArmorZone.Legs),
        new("thigh_r", ArmorZone.Legs),
    ];
}
