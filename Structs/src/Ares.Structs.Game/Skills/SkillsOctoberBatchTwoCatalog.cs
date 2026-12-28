using System.Collections.Immutable;

namespace Ares.Structs.Game.Skills;

/// <summary>
/// Verified cooked properties for an extracted October <c>CharacterSkill</c> data asset (<c>DA_CharacterSkill_*</c>) in batch 2.
/// Fields absent from an asset or referencing unresolved imports remain explicitly <c>null</c>.
/// </summary>
public sealed record SkillsOctoberBatchTwoDefinition(
    string Name,
    string DataAssetPackage,
    int? MaxLevel,
    int? SkillCategory,
    int BelongsToSkillTreeVersion,
    int DevelopmentAvailability,
    ImmutableArray<string> Tags,
    string? GameplayEffectPath,
    string? PersistenceDataAssetPath,
    string? TrailingUnverifiedPayload);

/// <summary>
/// Verified October character skill definitions (batch 2) extracted from cooked Arc Raiders 2.3.0
/// (UE 5.7.4, CL1438640) assets. Absent or unresolved fields remain explicitly <c>null</c>.
/// </summary>
public static class SkillsOctoberBatchTwoCatalog
{
    /// <summary><c>DA_CharacterSkill_FieldRepair</c>.</summary>
    public static SkillsOctoberBatchTwoDefinition FieldRepair { get; } = new(
        Name: "FieldRepair",
        DataAssetPackage: "/Game/Pioneer/CharacterSkills/October/DA_CharacterSkill_FieldRepair",
        MaxLevel: null,
        SkillCategory: 2,
        BelongsToSkillTreeVersion: 2,
        DevelopmentAvailability: 2,
        Tags: [
            "Online.Release.2.0",
        ],
        GameplayEffectPath: null,
        PersistenceDataAssetPath: null,
        TrailingUnverifiedPayload: null);

    /// <summary><c>DA_CharacterSkill_FirearmBash</c>.</summary>
    public static SkillsOctoberBatchTwoDefinition FirearmBash { get; } = new(
        Name: "FirearmBash",
        DataAssetPackage: "/Game/Pioneer/CharacterSkills/October/DA_CharacterSkill_FirearmBash",
        MaxLevel: null,
        SkillCategory: null,
        BelongsToSkillTreeVersion: 2,
        DevelopmentAvailability: 2,
        Tags: [
            "Online.Release.2.0",
        ],
        GameplayEffectPath: null,
        PersistenceDataAssetPath: null,
        TrailingUnverifiedPayload: null);

    /// <summary><c>DA_CharacterSkill_FlowState</c>.</summary>
    public static SkillsOctoberBatchTwoDefinition FlowState { get; } = new(
        Name: "FlowState",
        DataAssetPackage: "/Game/Pioneer/CharacterSkills/October/DA_CharacterSkill_FlowState",
        MaxLevel: null,
        SkillCategory: 1,
        BelongsToSkillTreeVersion: 2,
        DevelopmentAvailability: 2,
        Tags: [
            "Online.Release.2.0",
        ],
        GameplayEffectPath: null,
        PersistenceDataAssetPath: null,
        TrailingUnverifiedPayload: null);

    /// <summary><c>DA_CharacterSkill_HealingStaminaRegen_OctTree</c>.</summary>
    public static SkillsOctoberBatchTwoDefinition HealingStaminaRegenOctTree { get; } = new(
        Name: "HealingStaminaRegen_OctTree",
        DataAssetPackage: "/Game/Pioneer/CharacterSkills/October/DA_CharacterSkill_HealingStaminaRegen_OctTree",
        MaxLevel: null,
        SkillCategory: 2,
        BelongsToSkillTreeVersion: 2,
        DevelopmentAvailability: 2,
        Tags: [
            "Online.Release.Base",
        ],
        GameplayEffectPath: null,
        PersistenceDataAssetPath: null,
        TrailingUnverifiedPayload: null);

    /// <summary><c>DA_CharacterSkill_HealthRegen_OctTree</c>.</summary>
    public static SkillsOctoberBatchTwoDefinition HealthRegenOctTree { get; } = new(
        Name: "HealthRegen_OctTree",
        DataAssetPackage: "/Game/Pioneer/CharacterSkills/October/DA_CharacterSkill_HealthRegen_OctTree",
        MaxLevel: null,
        SkillCategory: null,
        BelongsToSkillTreeVersion: 2,
        DevelopmentAvailability: 2,
        Tags: [
            "Online.Release.Base",
        ],
        GameplayEffectPath: null,
        PersistenceDataAssetPath: null,
        TrailingUnverifiedPayload: null);

    /// <summary><c>DA_CharacterSkill_Juggernaut</c>.</summary>
    public static SkillsOctoberBatchTwoDefinition Juggernaut { get; } = new(
        Name: "Juggernaut",
        DataAssetPackage: "/Game/Pioneer/CharacterSkills/October/DA_CharacterSkill_Juggernaut",
        MaxLevel: null,
        SkillCategory: null,
        BelongsToSkillTreeVersion: 2,
        DevelopmentAvailability: 2,
        Tags: [
            "Online.Release.2.0",
        ],
        GameplayEffectPath: null,
        PersistenceDataAssetPath: null,
        TrailingUnverifiedPayload: null);

    /// <summary><c>DA_CharacterSkill_LevelTwoBreach_OctTree</c>.</summary>
    public static SkillsOctoberBatchTwoDefinition LevelTwoBreachOctTree { get; } = new(
        Name: "LevelTwoBreach_OctTree",
        DataAssetPackage: "/Game/Pioneer/CharacterSkills/October/DA_CharacterSkill_LevelTwoBreach_OctTree",
        MaxLevel: null,
        SkillCategory: null,
        BelongsToSkillTreeVersion: 2,
        DevelopmentAvailability: 2,
        Tags: [
            "Online.Release.Base",
        ],
        GameplayEffectPath: null,
        PersistenceDataAssetPath: null,
        TrailingUnverifiedPayload: null);

    /// <summary><c>DA_CharacterSkill_LootRevealSpeed_OctTree</c>.</summary>
    public static SkillsOctoberBatchTwoDefinition LootRevealSpeedOctTree { get; } = new(
        Name: "LootRevealSpeed_OctTree",
        DataAssetPackage: "/Game/Pioneer/CharacterSkills/October/DA_CharacterSkill_LootRevealSpeed_OctTree",
        MaxLevel: 5,
        SkillCategory: 2,
        BelongsToSkillTreeVersion: 2,
        DevelopmentAvailability: 2,
        Tags: [
            "Online.Release.Base",
        ],
        GameplayEffectPath: null,
        PersistenceDataAssetPath: null,
        TrailingUnverifiedPayload: null);

    /// <summary><c>DA_CharacterSkill_MaxStamina_OctTree</c>.</summary>
    public static SkillsOctoberBatchTwoDefinition MaxStaminaOctTree { get; } = new(
        Name: "MaxStamina_OctTree",
        DataAssetPackage: "/Game/Pioneer/CharacterSkills/October/DA_CharacterSkill_MaxStamina_OctTree",
        MaxLevel: null,
        SkillCategory: 1,
        BelongsToSkillTreeVersion: 2,
        DevelopmentAvailability: 2,
        Tags: [
            "Online.Release.Base",
        ],
        GameplayEffectPath: null,
        PersistenceDataAssetPath: null,
        TrailingUnverifiedPayload: null);

    /// <summary><c>DA_CharacterSkill_MeleeDamageToDrones_OctTree</c>.</summary>
    public static SkillsOctoberBatchTwoDefinition MeleeDamageToDronesOctTree { get; } = new(
        Name: "MeleeDamageToDrones_OctTree",
        DataAssetPackage: "/Game/Pioneer/CharacterSkills/October/DA_CharacterSkill_MeleeDamageToDrones_OctTree",
        MaxLevel: 5,
        SkillCategory: null,
        BelongsToSkillTreeVersion: 2,
        DevelopmentAvailability: 2,
        Tags: [
            "Online.Release.Base",
        ],
        GameplayEffectPath: null,
        PersistenceDataAssetPath: null,
        TrailingUnverifiedPayload: null);

    /// <summary><c>DA_CharacterSkill_MeleeStaminaCost_OctTree</c>.</summary>
    public static SkillsOctoberBatchTwoDefinition MeleeStaminaCostOctTree { get; } = new(
        Name: "MeleeStaminaCost_OctTree",
        DataAssetPackage: "/Game/Pioneer/CharacterSkills/October/DA_CharacterSkill_MeleeStaminaCost_OctTree",
        MaxLevel: 5,
        SkillCategory: null,
        BelongsToSkillTreeVersion: 2,
        DevelopmentAvailability: 2,
        Tags: [
            "Online.Release.Base",
        ],
        GameplayEffectPath: null,
        PersistenceDataAssetPath: null,
        TrailingUnverifiedPayload: null);

    /// <summary><c>DA_CharacterSkill_MineDisarm_OctTree</c>.</summary>
    public static SkillsOctoberBatchTwoDefinition MineDisarmOctTree { get; } = new(
        Name: "MineDisarm_OctTree",
        DataAssetPackage: "/Game/Pioneer/CharacterSkills/October/DA_CharacterSkill_MineDisarm_OctTree",
        MaxLevel: null,
        SkillCategory: 2,
        BelongsToSkillTreeVersion: 2,
        DevelopmentAvailability: 2,
        Tags: [
            "Online.Release.Base",
        ],
        GameplayEffectPath: null,
        PersistenceDataAssetPath: null,
        TrailingUnverifiedPayload: null);

    /// <summary><c>DA_CharacterSkill_NaturalAdrenalineShot</c>.</summary>
    public static SkillsOctoberBatchTwoDefinition NaturalAdrenalineShot { get; } = new(
        Name: "NaturalAdrenalineShot",
        DataAssetPackage: "/Game/Pioneer/CharacterSkills/October/DA_CharacterSkill_NaturalAdrenalineShot",
        MaxLevel: null,
        SkillCategory: 1,
        BelongsToSkillTreeVersion: 2,
        DevelopmentAvailability: 2,
        Tags: [
            "Online.Release.2.0",
        ],
        GameplayEffectPath: null,
        PersistenceDataAssetPath: null,
        TrailingUnverifiedPayload: null);

    /// <summary><c>DA_CharacterSkill_NinjaRoll</c>.</summary>
    public static SkillsOctoberBatchTwoDefinition NinjaRoll { get; } = new(
        Name: "NinjaRoll",
        DataAssetPackage: "/Game/Pioneer/CharacterSkills/October/DA_CharacterSkill_NinjaRoll",
        MaxLevel: null,
        SkillCategory: 2,
        BelongsToSkillTreeVersion: 2,
        DevelopmentAvailability: 2,
        Tags: [
            "Online.Release.2.0",
        ],
        GameplayEffectPath: null,
        PersistenceDataAssetPath: null,
        TrailingUnverifiedPayload: null);

    /// <summary><c>DA_CharacterSkill_OverencumberedStaminaRegen_OctTree</c>.</summary>
    public static SkillsOctoberBatchTwoDefinition OverencumberedStaminaRegenOctTree { get; } = new(
        Name: "OverencumberedStaminaRegen_OctTree",
        DataAssetPackage: "/Game/Pioneer/CharacterSkills/October/DA_CharacterSkill_OverencumberedStaminaRegen_OctTree",
        MaxLevel: 5,
        SkillCategory: null,
        BelongsToSkillTreeVersion: 2,
        DevelopmentAvailability: 2,
        Tags: [
            "Online.Release.Base",
        ],
        GameplayEffectPath: null,
        PersistenceDataAssetPath: null,
        TrailingUnverifiedPayload: null);

    /// <summary><c>DA_CharacterSkill_RecoveryRollHeight_OctTree</c>.</summary>
    public static SkillsOctoberBatchTwoDefinition RecoveryRollHeightOctTree { get; } = new(
        Name: "RecoveryRollHeight_OctTree",
        DataAssetPackage: "/Game/Pioneer/CharacterSkills/October/DA_CharacterSkill_RecoveryRollHeight_OctTree",
        MaxLevel: 5,
        SkillCategory: 2,
        BelongsToSkillTreeVersion: 2,
        DevelopmentAvailability: 2,
        Tags: [
            "Online.Release.2.0",
        ],
        GameplayEffectPath: null,
        PersistenceDataAssetPath: null,
        TrailingUnverifiedPayload: null);

    /// <summary><c>DA_CharacterSkill_RecoveryRollWindow_OctTree</c>.</summary>
    public static SkillsOctoberBatchTwoDefinition RecoveryRollWindowOctTree { get; } = new(
        Name: "RecoveryRollWindow_OctTree",
        DataAssetPackage: "/Game/Pioneer/CharacterSkills/October/DA_CharacterSkill_RecoveryRollWindow_OctTree",
        MaxLevel: 5,
        SkillCategory: 1,
        BelongsToSkillTreeVersion: 2,
        DevelopmentAvailability: 2,
        Tags: [
            "Online.Release.Base",
        ],
        GameplayEffectPath: null,
        PersistenceDataAssetPath: null,
        TrailingUnverifiedPayload: null);

    /// <summary><c>DA_CharacterSkill_ReducedDBNODamage_OctTree</c>.</summary>
    public static SkillsOctoberBatchTwoDefinition ReducedDbnoDamageOctTree { get; } = new(
        Name: "ReducedDBNODamage_OctTree",
        DataAssetPackage: "/Game/Pioneer/CharacterSkills/October/DA_CharacterSkill_ReducedDBNODamage_OctTree",
        MaxLevel: 5,
        SkillCategory: 2,
        BelongsToSkillTreeVersion: 2,
        DevelopmentAvailability: 2,
        Tags: [
            "Online.Release.Base",
        ],
        GameplayEffectPath: null,
        PersistenceDataAssetPath: null,
        TrailingUnverifiedPayload: null);

    /// <summary><c>DA_CharacterSkill_ReducedLootingNoise_OctTree</c>.</summary>
    public static SkillsOctoberBatchTwoDefinition ReducedLootingNoiseOctTree { get; } = new(
        Name: "ReducedLootingNoise_OctTree",
        DataAssetPackage: "/Game/Pioneer/CharacterSkills/October/DA_CharacterSkill_ReducedLootingNoise_OctTree",
        MaxLevel: 5,
        SkillCategory: 2,
        BelongsToSkillTreeVersion: 2,
        DevelopmentAvailability: 2,
        Tags: [
            "Online.Release.Base",
        ],
        GameplayEffectPath: null,
        PersistenceDataAssetPath: null,
        TrailingUnverifiedPayload: null);

    /// <summary><c>DA_CharacterSkill_ReducedWeaponEncumbrance_OctTree</c>.</summary>
    public static SkillsOctoberBatchTwoDefinition ReducedWeaponEncumbranceOctTree { get; } = new(
        Name: "ReducedWeaponEncumbrance_OctTree",
        DataAssetPackage: "/Game/Pioneer/CharacterSkills/October/DA_CharacterSkill_ReducedWeaponEncumbrance_OctTree",
        MaxLevel: null,
        SkillCategory: null,
        BelongsToSkillTreeVersion: 2,
        DevelopmentAvailability: 2,
        Tags: [
            "Online.Release.Base",
        ],
        GameplayEffectPath: null,
        PersistenceDataAssetPath: null,
        TrailingUnverifiedPayload: null);

    /// <summary><c>DA_CharacterSkill_RunForrest</c>.</summary>
    public static SkillsOctoberBatchTwoDefinition RunForrest { get; } = new(
        Name: "RunForrest",
        DataAssetPackage: "/Game/Pioneer/CharacterSkills/October/DA_CharacterSkill_RunForrest",
        MaxLevel: null,
        SkillCategory: 1,
        BelongsToSkillTreeVersion: 2,
        DevelopmentAvailability: 2,
        Tags: [
            "Online.Release.2.0",
        ],
        GameplayEffectPath: null,
        PersistenceDataAssetPath: null,
        TrailingUnverifiedPayload: null);

    /// <summary><c>DA_CharacterSkill_ScrambleStateDuration</c>.</summary>
    public static SkillsOctoberBatchTwoDefinition ScrambleStateDuration { get; } = new(
        Name: "ScrambleStateDuration",
        DataAssetPackage: "/Game/Pioneer/CharacterSkills/October/DA_CharacterSkill_ScrambleStateDuration",
        MaxLevel: 5,
        SkillCategory: 1,
        BelongsToSkillTreeVersion: 2,
        DevelopmentAvailability: 2,
        Tags: [
            "Online.Release.2.0",
        ],
        GameplayEffectPath: null,
        PersistenceDataAssetPath: null,
        TrailingUnverifiedPayload: null);

    /// <summary><c>DA_CharacterSkill_SlideFriction_OctTree</c>.</summary>
    public static SkillsOctoberBatchTwoDefinition SlideFrictionOctTree { get; } = new(
        Name: "SlideFriction_OctTree",
        DataAssetPackage: "/Game/Pioneer/CharacterSkills/October/DA_CharacterSkill_SlideFriction_OctTree",
        MaxLevel: 5,
        SkillCategory: 1,
        BelongsToSkillTreeVersion: 2,
        DevelopmentAvailability: 2,
        Tags: [
            "Online.Release.Base",
        ],
        GameplayEffectPath: null,
        PersistenceDataAssetPath: null,
        TrailingUnverifiedPayload: null);

    /// <summary><c>DA_CharacterSkill_SprintBoostDuration</c>.</summary>
    public static SkillsOctoberBatchTwoDefinition SprintBoostDuration { get; } = new(
        Name: "SprintBoostDuration",
        DataAssetPackage: "/Game/Pioneer/CharacterSkills/October/DA_CharacterSkill_SprintBoostDuration",
        MaxLevel: 5,
        SkillCategory: 1,
        BelongsToSkillTreeVersion: 2,
        DevelopmentAvailability: 2,
        Tags: [
            "Online.Release.2.0",
        ],
        GameplayEffectPath: null,
        PersistenceDataAssetPath: null,
        TrailingUnverifiedPayload: null);

    /// <summary><c>DA_CharacterSkill_StaminaFreeVault_OctTree</c>.</summary>
    public static SkillsOctoberBatchTwoDefinition StaminaFreeVaultOctTree { get; } = new(
        Name: "StaminaFreeVault_OctTree",
        DataAssetPackage: "/Game/Pioneer/CharacterSkills/October/DA_CharacterSkill_StaminaFreeVault_OctTree",
        MaxLevel: null,
        SkillCategory: 1,
        BelongsToSkillTreeVersion: 2,
        DevelopmentAvailability: 2,
        Tags: [
            "Online.Release.Base",
        ],
        GameplayEffectPath: null,
        PersistenceDataAssetPath: null,
        TrailingUnverifiedPayload: null);

    /// <summary>All twenty-five extracted October character skill definitions in batch 2.</summary>
    public static ImmutableArray<SkillsOctoberBatchTwoDefinition> All { get; } = [
        FieldRepair,
        FirearmBash,
        FlowState,
        HealingStaminaRegenOctTree,
        HealthRegenOctTree,
        Juggernaut,
        LevelTwoBreachOctTree,
        LootRevealSpeedOctTree,
        MaxStaminaOctTree,
        MeleeDamageToDronesOctTree,
        MeleeStaminaCostOctTree,
        MineDisarmOctTree,
        NaturalAdrenalineShot,
        NinjaRoll,
        OverencumberedStaminaRegenOctTree,
        RecoveryRollHeightOctTree,
        RecoveryRollWindowOctTree,
        ReducedDbnoDamageOctTree,
        ReducedLootingNoiseOctTree,
        ReducedWeaponEncumbranceOctTree,
        RunForrest,
        ScrambleStateDuration,
        SlideFrictionOctTree,
        SprintBoostDuration,
        StaminaFreeVaultOctTree,
    ];
}
