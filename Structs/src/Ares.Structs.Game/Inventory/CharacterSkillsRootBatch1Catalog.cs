using System.Collections.Immutable;

namespace Ares.Structs.Game.Inventory;

/// <summary>
/// Verified cooked properties for a <c>DA_CharacterSkill_*</c> asset at the root of
/// <c>/Game/Pioneer/CharacterSkills/</c> in batch 1.
/// Unresolved import references and absent fields remain explicitly <see langword="null"/>.
/// </summary>
public sealed record CharacterSkillRootBatch1Definition(
    string Name,
    string DataAssetPackage,
    int? MaxLevel,
    int? SkillCategory,
    int DevelopmentAvailability,
    ImmutableArray<string> Tags,
    string? GameplayEffectPath,
    string? PersistenceDataAssetPath);

/// <summary>
/// Verified cooked properties for a <c>DA_Persistence_CharacterSkill*</c> asset at the root of
/// <c>/Game/Pioneer/CharacterSkills/</c> in batch 1.
/// </summary>
public sealed record CharacterSkillRootBatch1PersistenceDefinition(
    string Name,
    string DataAssetPackage,
    string IdentifierTag,
    int AssetId);

/// <summary>
/// Character skills root batch 1 (25 packages / 25 <c>complete</c> exports: 16 <c>DA_CharacterSkill_*</c>
/// and 9 <c>DA_Persistence_CharacterSkill*</c>) extracted from cooked Arc Raiders 2.3.0 (UE 5.7.4, CL1438640) assets.
/// Unresolved <c>GameplayEffect</c> / <c>PersistenceDataAsset</c> import refs and absent <c>MaxLevel</c> /
/// <c>SkillCategory</c> values remain explicitly <see langword="null"/>.
/// </summary>
public static class CharacterSkillsRootBatch1Catalog
{
    private static readonly ImmutableArray<string> s_baseTags =
    [
        "Online.Release.Base",
    ];

    /// <summary><c>DA_CharacterSkill_ArmorSpeedCompensation</c>.</summary>
    public static CharacterSkillRootBatch1Definition SkillArmorSpeedCompensation { get; } = new(
        Name: "DA_CharacterSkill_ArmorSpeedCompensation",
        DataAssetPackage: "/Game/Pioneer/CharacterSkills/DA_CharacterSkill_ArmorSpeedCompensation",
        MaxLevel: null,
        SkillCategory: null,
        DevelopmentAvailability: 2,
        Tags: s_baseTags,
        GameplayEffectPath: null,
        PersistenceDataAssetPath: null);

    /// <summary><c>DA_CharacterSkill_BreachSpeed</c>.</summary>
    public static CharacterSkillRootBatch1Definition SkillBreachSpeed { get; } = new(
        Name: "DA_CharacterSkill_BreachSpeed",
        DataAssetPackage: "/Game/Pioneer/CharacterSkills/DA_CharacterSkill_BreachSpeed",
        MaxLevel: 5,
        SkillCategory: null,
        DevelopmentAvailability: 2,
        Tags: s_baseTags,
        GameplayEffectPath: null,
        PersistenceDataAssetPath: null);

    /// <summary><c>DA_CharacterSkill_ClimbSpeed</c>.</summary>
    public static CharacterSkillRootBatch1Definition SkillClimbSpeed { get; } = new(
        Name: "DA_CharacterSkill_ClimbSpeed",
        DataAssetPackage: "/Game/Pioneer/CharacterSkills/DA_CharacterSkill_ClimbSpeed",
        MaxLevel: 5,
        SkillCategory: 1,
        DevelopmentAvailability: 2,
        Tags: s_baseTags,
        GameplayEffectPath: null,
        PersistenceDataAssetPath: null);

    /// <summary><c>DA_CharacterSkill_CrouchSpeed</c>.</summary>
    public static CharacterSkillRootBatch1Definition SkillCrouchSpeed { get; } = new(
        Name: "DA_CharacterSkill_CrouchSpeed",
        DataAssetPackage: "/Game/Pioneer/CharacterSkills/DA_CharacterSkill_CrouchSpeed",
        MaxLevel: 5,
        SkillCategory: 2,
        DevelopmentAvailability: 2,
        Tags: s_baseTags,
        GameplayEffectPath: null,
        PersistenceDataAssetPath: null);

    /// <summary><c>DA_CharacterSkill_DBNOBleedRate</c>.</summary>
    public static CharacterSkillRootBatch1Definition SkillDbnoBleedRate { get; } = new(
        Name: "DA_CharacterSkill_DBNOBleedRate",
        DataAssetPackage: "/Game/Pioneer/CharacterSkills/DA_CharacterSkill_DBNOBleedRate",
        MaxLevel: 5,
        SkillCategory: null,
        DevelopmentAvailability: 2,
        Tags: s_baseTags,
        GameplayEffectPath: null,
        PersistenceDataAssetPath: null);

    /// <summary><c>DA_CharacterSkill_DamageStaminaBoost</c>.</summary>
    public static CharacterSkillRootBatch1Definition SkillDamageStaminaBoost { get; } = new(
        Name: "DA_CharacterSkill_DamageStaminaBoost",
        DataAssetPackage: "/Game/Pioneer/CharacterSkills/DA_CharacterSkill_DamageStaminaBoost",
        MaxLevel: 5,
        SkillCategory: null,
        DevelopmentAvailability: 2,
        Tags: s_baseTags,
        GameplayEffectPath: null,
        PersistenceDataAssetPath: null);

    /// <summary><c>DA_CharacterSkill_DodgeRollStaminaCost</c>.</summary>
    public static CharacterSkillRootBatch1Definition SkillDodgeRollStaminaCost { get; } = new(
        Name: "DA_CharacterSkill_DodgeRollStaminaCost",
        DataAssetPackage: "/Game/Pioneer/CharacterSkills/DA_CharacterSkill_DodgeRollStaminaCost",
        MaxLevel: 5,
        SkillCategory: 1,
        DevelopmentAvailability: 2,
        Tags: s_baseTags,
        GameplayEffectPath: null,
        PersistenceDataAssetPath: null);

    /// <summary><c>DA_CharacterSkill_ExhaustedStateExitThreshold</c>.</summary>
    public static CharacterSkillRootBatch1Definition SkillExhaustedStateExitThreshold { get; } = new(
        Name: "DA_CharacterSkill_ExhaustedStateExitThreshold",
        DataAssetPackage: "/Game/Pioneer/CharacterSkills/DA_CharacterSkill_ExhaustedStateExitThreshold",
        MaxLevel: 5,
        SkillCategory: 2,
        DevelopmentAvailability: 2,
        Tags: s_baseTags,
        GameplayEffectPath: null,
        PersistenceDataAssetPath: null);

    /// <summary><c>DA_CharacterSkill_HealthRegen</c>.</summary>
    public static CharacterSkillRootBatch1Definition SkillHealthRegen { get; } = new(
        Name: "DA_CharacterSkill_HealthRegen",
        DataAssetPackage: "/Game/Pioneer/CharacterSkills/DA_CharacterSkill_HealthRegen",
        MaxLevel: null,
        SkillCategory: null,
        DevelopmentAvailability: 2,
        Tags: s_baseTags,
        GameplayEffectPath: null,
        PersistenceDataAssetPath: null);

    /// <summary><c>DA_CharacterSkill_LootRevealSpeed</c>.</summary>
    public static CharacterSkillRootBatch1Definition SkillLootRevealSpeed { get; } = new(
        Name: "DA_CharacterSkill_LootRevealSpeed",
        DataAssetPackage: "/Game/Pioneer/CharacterSkills/DA_CharacterSkill_LootRevealSpeed",
        MaxLevel: 5,
        SkillCategory: 2,
        DevelopmentAvailability: 2,
        Tags: s_baseTags,
        GameplayEffectPath: null,
        PersistenceDataAssetPath: null);

    /// <summary><c>DA_CharacterSkill_MaxStamina</c>.</summary>
    public static CharacterSkillRootBatch1Definition SkillMaxStamina { get; } = new(
        Name: "DA_CharacterSkill_MaxStamina",
        DataAssetPackage: "/Game/Pioneer/CharacterSkills/DA_CharacterSkill_MaxStamina",
        MaxLevel: null,
        SkillCategory: 1,
        DevelopmentAvailability: 2,
        Tags: s_baseTags,
        GameplayEffectPath: null,
        PersistenceDataAssetPath: null);

    /// <summary><c>DA_CharacterSkill_MeleeStaminaCost</c>.</summary>
    public static CharacterSkillRootBatch1Definition SkillMeleeStaminaCost { get; } = new(
        Name: "DA_CharacterSkill_MeleeStaminaCost",
        DataAssetPackage: "/Game/Pioneer/CharacterSkills/DA_CharacterSkill_MeleeStaminaCost",
        MaxLevel: 5,
        SkillCategory: null,
        DevelopmentAvailability: 2,
        Tags: s_baseTags,
        GameplayEffectPath: null,
        PersistenceDataAssetPath: null);

    /// <summary><c>DA_CharacterSkill_ReducedLootingNoise</c>.</summary>
    public static CharacterSkillRootBatch1Definition SkillReducedLootingNoise { get; } = new(
        Name: "DA_CharacterSkill_ReducedLootingNoise",
        DataAssetPackage: "/Game/Pioneer/CharacterSkills/DA_CharacterSkill_ReducedLootingNoise",
        MaxLevel: 5,
        SkillCategory: 2,
        DevelopmentAvailability: 2,
        Tags: s_baseTags,
        GameplayEffectPath: null,
        PersistenceDataAssetPath: null);

    /// <summary><c>DA_CharacterSkill_SprintDodgeRollDistance</c>.</summary>
    public static CharacterSkillRootBatch1Definition SkillSprintDodgeRollDistance { get; } = new(
        Name: "DA_CharacterSkill_SprintDodgeRollDistance",
        DataAssetPackage: "/Game/Pioneer/CharacterSkills/DA_CharacterSkill_SprintDodgeRollDistance",
        MaxLevel: 5,
        SkillCategory: 1,
        DevelopmentAvailability: 2,
        Tags: s_baseTags,
        GameplayEffectPath: null,
        PersistenceDataAssetPath: null);

    /// <summary><c>DA_CharacterSkill_StaminaRegen</c>.</summary>
    public static CharacterSkillRootBatch1Definition SkillStaminaRegen { get; } = new(
        Name: "DA_CharacterSkill_StaminaRegen",
        DataAssetPackage: "/Game/Pioneer/CharacterSkills/DA_CharacterSkill_StaminaRegen",
        MaxLevel: 5,
        SkillCategory: null,
        DevelopmentAvailability: 2,
        Tags: s_baseTags,
        GameplayEffectPath: null,
        PersistenceDataAssetPath: null);

    /// <summary><c>DA_CharacterSkill_TraversalStaminaCost</c>.</summary>
    public static CharacterSkillRootBatch1Definition SkillTraversalStaminaCost { get; } = new(
        Name: "DA_CharacterSkill_TraversalStaminaCost",
        DataAssetPackage: "/Game/Pioneer/CharacterSkills/DA_CharacterSkill_TraversalStaminaCost",
        MaxLevel: 5,
        SkillCategory: 1,
        DevelopmentAvailability: 2,
        Tags: s_baseTags,
        GameplayEffectPath: null,
        PersistenceDataAssetPath: null);

    /// <summary><c>DA_Persistence_CharacterSkillAITargetAcquisition</c>.</summary>
    public static CharacterSkillRootBatch1PersistenceDefinition PersistenceAiTargetAcquisition { get; } = new(
        Name: "DA_Persistence_CharacterSkillAITargetAcquisition",
        DataAssetPackage: "/Game/Pioneer/CharacterSkills/DA_Persistence_CharacterSkillAITargetAcquisition",
        IdentifierTag: "Online.Skills.AITargetAcquisition",
        AssetId: 500016598);

    /// <summary><c>DA_Persistence_CharacterSkillArmorSpeedCompensation</c> (verbatim tag <c>Online.Skills.ArmorSpeedReduction</c>).</summary>
    public static CharacterSkillRootBatch1PersistenceDefinition PersistenceArmorSpeedCompensation { get; } = new(
        Name: "DA_Persistence_CharacterSkillArmorSpeedCompensation",
        DataAssetPackage: "/Game/Pioneer/CharacterSkills/DA_Persistence_CharacterSkillArmorSpeedCompensation",
        IdentifierTag: "Online.Skills.ArmorSpeedReduction",
        AssetId: 1789653302);

    /// <summary><c>DA_Persistence_CharacterSkillBreachSpeed</c>.</summary>
    public static CharacterSkillRootBatch1PersistenceDefinition PersistenceBreachSpeed { get; } = new(
        Name: "DA_Persistence_CharacterSkillBreachSpeed",
        DataAssetPackage: "/Game/Pioneer/CharacterSkills/DA_Persistence_CharacterSkillBreachSpeed",
        IdentifierTag: "Online.Skills.BreachSpeed",
        AssetId: 1503534407);

    /// <summary><c>DA_Persistence_CharacterSkillClimbSpeed</c>.</summary>
    public static CharacterSkillRootBatch1PersistenceDefinition PersistenceClimbSpeed { get; } = new(
        Name: "DA_Persistence_CharacterSkillClimbSpeed",
        DataAssetPackage: "/Game/Pioneer/CharacterSkills/DA_Persistence_CharacterSkillClimbSpeed",
        IdentifierTag: "Online.Skills.ClimbSpeed",
        AssetId: -1964366385);

    /// <summary><c>DA_Persistence_CharacterSkillCriticalHealthStaminaRegenBoost</c>.</summary>
    public static CharacterSkillRootBatch1PersistenceDefinition PersistenceCriticalHealthStaminaRegenBoost { get; } = new(
        Name: "DA_Persistence_CharacterSkillCriticalHealthStaminaRegenBoost",
        DataAssetPackage: "/Game/Pioneer/CharacterSkills/DA_Persistence_CharacterSkillCriticalHealthStaminaRegenBoost",
        IdentifierTag: "Online.Skills.CriticalHealthStaminaRegenBoost",
        AssetId: 122396622);

    /// <summary><c>DA_Persistence_CharacterSkillCrouchSpeed</c>.</summary>
    public static CharacterSkillRootBatch1PersistenceDefinition PersistenceCrouchSpeed { get; } = new(
        Name: "DA_Persistence_CharacterSkillCrouchSpeed",
        DataAssetPackage: "/Game/Pioneer/CharacterSkills/DA_Persistence_CharacterSkillCrouchSpeed",
        IdentifierTag: "Online.Skills.CrouchSpeed",
        AssetId: 487458132);

    /// <summary><c>DA_Persistence_CharacterSkillDBNOBleedRate</c>.</summary>
    public static CharacterSkillRootBatch1PersistenceDefinition PersistenceDbnoBleedRate { get; } = new(
        Name: "DA_Persistence_CharacterSkillDBNOBleedRate",
        DataAssetPackage: "/Game/Pioneer/CharacterSkills/DA_Persistence_CharacterSkillDBNOBleedRate",
        IdentifierTag: "Online.Skills.DBNOBleedRate",
        AssetId: -1379424521);

    /// <summary><c>DA_Persistence_CharacterSkillDamageStaminaBoost</c>.</summary>
    public static CharacterSkillRootBatch1PersistenceDefinition PersistenceDamageStaminaBoost { get; } = new(
        Name: "DA_Persistence_CharacterSkillDamageStaminaBoost",
        DataAssetPackage: "/Game/Pioneer/CharacterSkills/DA_Persistence_CharacterSkillDamageStaminaBoost",
        IdentifierTag: "Online.Skills.DamageStaminaBoost",
        AssetId: 114107392);

    /// <summary><c>DA_Persistence_CharacterSkillDodgeRollStaminaCost</c>.</summary>
    public static CharacterSkillRootBatch1PersistenceDefinition PersistenceDodgeRollStaminaCost { get; } = new(
        Name: "DA_Persistence_CharacterSkillDodgeRollStaminaCost",
        DataAssetPackage: "/Game/Pioneer/CharacterSkills/DA_Persistence_CharacterSkillDodgeRollStaminaCost",
        IdentifierTag: "Online.Skills.DodgeRollStaminaCost",
        AssetId: 782183256);

    /// <summary>All 16 extracted <c>DA_CharacterSkill_*</c> definitions in root batch 1.</summary>
    public static ImmutableArray<CharacterSkillRootBatch1Definition> SkillEntries { get; } =
    [
        SkillArmorSpeedCompensation,
        SkillBreachSpeed,
        SkillClimbSpeed,
        SkillCrouchSpeed,
        SkillDbnoBleedRate,
        SkillDamageStaminaBoost,
        SkillDodgeRollStaminaCost,
        SkillExhaustedStateExitThreshold,
        SkillHealthRegen,
        SkillLootRevealSpeed,
        SkillMaxStamina,
        SkillMeleeStaminaCost,
        SkillReducedLootingNoise,
        SkillSprintDodgeRollDistance,
        SkillStaminaRegen,
        SkillTraversalStaminaCost,
    ];

    /// <summary>All 9 extracted <c>DA_Persistence_CharacterSkill*</c> definitions in root batch 1.</summary>
    public static ImmutableArray<CharacterSkillRootBatch1PersistenceDefinition> PersistenceEntries { get; } =
    [
        PersistenceAiTargetAcquisition,
        PersistenceArmorSpeedCompensation,
        PersistenceBreachSpeed,
        PersistenceClimbSpeed,
        PersistenceCriticalHealthStaminaRegenBoost,
        PersistenceCrouchSpeed,
        PersistenceDbnoBleedRate,
        PersistenceDamageStaminaBoost,
        PersistenceDodgeRollStaminaCost,
    ];
}
