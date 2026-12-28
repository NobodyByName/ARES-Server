using System.Collections.Immutable;

namespace Ares.Structs.Game.Skills;

/// <summary>
/// Verified cooked properties for an extracted <c>DA_CharacterSkill_*</c> asset from
/// <c>next-batch-skills-tt2-2.json</c>. Absent, null, and unresolved fields remain explicitly <c>null</c>.
/// </summary>
public sealed record CharacterSkillTt2BatchTwoDefinition(
    string Name,
    string PackagePath,
    int? MaxLevel,
    int SkillCategory,
    int DevelopmentAvailability,
    ImmutableArray<string> Tags,
    int GameplayEffectImport,
    int PersistenceDataAssetImport,
    bool DataAssetReadComplete,
    string? TrailingUnverifiedPayload);

/// <summary>
/// Verified cooked properties for an extracted <c>DA_Persistence_CharacterSkill*</c> asset from
/// <c>next-batch-skills-tt2-2.json</c>.
/// </summary>
public sealed record CharacterSkillPersistenceTt2BatchTwoDefinition(
    string Name,
    string PackagePath,
    string Identifier,
    int AssetId,
    bool DataAssetReadComplete,
    string? TrailingUnverifiedPayload);

/// <summary>
/// Verified batch 2 TT2 character skill definitions extracted from cooked
/// <c>next-batch-skills-tt2-2.json</c> (7 skills and 18 persistence assets).
/// Absent, null, and unresolved fields remain explicitly <c>null</c>.
/// </summary>
public static class CharacterSkillsTt2BatchTwoCatalog
{
    private static readonly ImmutableArray<string> s_releaseBaseTags =
        ["Online.Release.Base"];

    /// <summary><c>DA_CharacterSkill_SlideFriction</c>.</summary>
    public static CharacterSkillTt2BatchTwoDefinition SlideFriction { get; } =
        new(
            Name: "CharacterSkill_SlideFriction",
            PackagePath: "/Game/Pioneer/CharacterSkills/TT2/DA_CharacterSkill_SlideFriction",
            MaxLevel: 5,
            SkillCategory: 1,
            DevelopmentAvailability: 2,
            Tags: s_releaseBaseTags,
            GameplayEffectImport: -3,
            PersistenceDataAssetImport: -10,
            DataAssetReadComplete: true,
            TrailingUnverifiedPayload: null);

    /// <summary><c>DA_CharacterSkill_SprintDodgeRollSprintStamina</c>.</summary>
    public static CharacterSkillTt2BatchTwoDefinition SprintDodgeRollSprintStamina { get; } =
        new(
            Name: "CharacterSkill_SprintDodgeRollSprintStamina",
            PackagePath: "/Game/Pioneer/CharacterSkills/TT2/DA_CharacterSkill_SprintDodgeRollSprintStamina",
            MaxLevel: null,
            SkillCategory: 1,
            DevelopmentAvailability: 2,
            Tags: s_releaseBaseTags,
            GameplayEffectImport: -4,
            PersistenceDataAssetImport: -11,
            DataAssetReadComplete: true,
            TrailingUnverifiedPayload: null);

    /// <summary><c>DA_CharacterSkill_StaminaFreeVault</c>.</summary>
    public static CharacterSkillTt2BatchTwoDefinition StaminaFreeVault { get; } =
        new(
            Name: "CharacterSkill_StaminaFreeVault",
            PackagePath: "/Game/Pioneer/CharacterSkills/TT2/DA_CharacterSkill_StaminaFreeVault",
            MaxLevel: null,
            SkillCategory: 1,
            DevelopmentAvailability: 2,
            Tags: s_releaseBaseTags,
            GameplayEffectImport: -4,
            PersistenceDataAssetImport: -11,
            DataAssetReadComplete: true,
            TrailingUnverifiedPayload: null);

    /// <summary><c>DA_CharacterSkill_UnlockFieldCraft</c>.</summary>
    public static CharacterSkillTt2BatchTwoDefinition UnlockFieldCraft { get; } =
        new(
            Name: "CharacterSkill_UnlockFieldCraft",
            PackagePath: "/Game/Pioneer/CharacterSkills/TT2/DA_CharacterSkill_UnlockFieldCraft",
            MaxLevel: null,
            SkillCategory: 2,
            DevelopmentAvailability: 2,
            Tags: s_releaseBaseTags,
            GameplayEffectImport: -4,
            PersistenceDataAssetImport: -11,
            DataAssetReadComplete: true,
            TrailingUnverifiedPayload: null);

    /// <summary><c>DA_CharacterSkill_VaultSpring</c>.</summary>
    public static CharacterSkillTt2BatchTwoDefinition VaultSpring { get; } =
        new(
            Name: "CharacterSkill_VaultSpring",
            PackagePath: "/Game/Pioneer/CharacterSkills/TT2/DA_CharacterSkill_VaultSpring",
            MaxLevel: null,
            SkillCategory: 1,
            DevelopmentAvailability: 2,
            Tags: s_releaseBaseTags,
            GameplayEffectImport: -4,
            PersistenceDataAssetImport: -11,
            DataAssetReadComplete: true,
            TrailingUnverifiedPayload: null);

    /// <summary><c>DA_CharacterSkill_WalkingStaminaRegen</c>.</summary>
    public static CharacterSkillTt2BatchTwoDefinition WalkingStaminaRegen { get; } =
        new(
            Name: "CharacterSkill_WalkingStaminaRegen",
            PackagePath: "/Game/Pioneer/CharacterSkills/TT2/DA_CharacterSkill_WalkingStaminaRegen",
            MaxLevel: null,
            SkillCategory: 1,
            DevelopmentAvailability: 2,
            Tags: s_releaseBaseTags,
            GameplayEffectImport: -4,
            PersistenceDataAssetImport: -11,
            DataAssetReadComplete: true,
            TrailingUnverifiedPayload: null);

    /// <summary><c>DA_CharacterSkill_WallLeapDistance</c>.</summary>
    public static CharacterSkillTt2BatchTwoDefinition WallLeapDistance { get; } =
        new(
            Name: "CharacterSkill_WallLeapDistance",
            PackagePath: "/Game/Pioneer/CharacterSkills/TT2/DA_CharacterSkill_WallLeapDistance",
            MaxLevel: 5,
            SkillCategory: 1,
            DevelopmentAvailability: 2,
            Tags: s_releaseBaseTags,
            GameplayEffectImport: -3,
            PersistenceDataAssetImport: -10,
            DataAssetReadComplete: true,
            TrailingUnverifiedPayload: null);

    /// <summary>All seven verified <c>DA_CharacterSkill_*</c> definitions in TT2 batch 2.</summary>
    public static ImmutableArray<CharacterSkillTt2BatchTwoDefinition> Skills { get; } =
    [
        SlideFriction,
        SprintDodgeRollSprintStamina,
        StaminaFreeVault,
        UnlockFieldCraft,
        VaultSpring,
        WalkingStaminaRegen,
        WallLeapDistance,
    ];

    /// <summary><c>DA_Persistence_CharacterSkillArmorBreakFreeDodgeRoll</c>.</summary>
    public static CharacterSkillPersistenceTt2BatchTwoDefinition PersistenceArmorBreakFreeDodgeRoll { get; } =
        new(
            Name: "Persistence_CharacterSkillArmorBreakFreeDodgeRoll",
            PackagePath: "/Game/Pioneer/CharacterSkills/TT2/DA_Persistence_CharacterSkillArmorBreakFreeDodgeRoll",
            Identifier: "Online.Skills.ArmorBreakFreeDodgeRoll",
            AssetId: 365000158,
            DataAssetReadComplete: true,
            TrailingUnverifiedPayload: null);

    /// <summary><c>DA_Persistence_CharacterSkillBonusFieldCraftRecipes</c>.</summary>
    public static CharacterSkillPersistenceTt2BatchTwoDefinition PersistenceBonusFieldCraftRecipes { get; } =
        new(
            Name: "Persistence_CharacterSkillBonusFieldCraftRecipes",
            PackagePath: "/Game/Pioneer/CharacterSkills/TT2/DA_Persistence_CharacterSkillBonusFieldCraftRecipes",
            Identifier: "Online.Skills.BonusFieldCraftRecipes",
            AssetId: -1837396810,
            DataAssetReadComplete: true,
            TrailingUnverifiedPayload: null);

    /// <summary><c>DA_Persistence_CharacterSkillBreachGift</c>.</summary>
    public static CharacterSkillPersistenceTt2BatchTwoDefinition PersistenceBreachGift { get; } =
        new(
            Name: "Persistence_CharacterSkillBreachGift",
            PackagePath: "/Game/Pioneer/CharacterSkills/TT2/DA_Persistence_CharacterSkillBreachGift",
            Identifier: "Online.Skills.BreachGeneratesResources",
            AssetId: 338113108,
            DataAssetReadComplete: true,
            TrailingUnverifiedPayload: null);

    /// <summary><c>DA_Persistence_CharacterSkillBreachVolume</c>.</summary>
    public static CharacterSkillPersistenceTt2BatchTwoDefinition PersistenceBreachVolume { get; } =
        new(
            Name: "Persistence_CharacterSkillBreachVolume",
            PackagePath: "/Game/Pioneer/CharacterSkills/TT2/DA_Persistence_CharacterSkillBreachVolume",
            Identifier: "Online.Skills.BreachVolume",
            AssetId: 2057797492,
            DataAssetReadComplete: true,
            TrailingUnverifiedPayload: null);

    /// <summary><c>DA_Persistence_CharacterSkillCarryWeightIncrease</c>.</summary>
    public static CharacterSkillPersistenceTt2BatchTwoDefinition PersistenceCarryWeightIncrease { get; } =
        new(
            Name: "Persistence_CharacterSkillCarryWeightIncrease",
            PackagePath: "/Game/Pioneer/CharacterSkills/TT2/DA_Persistence_CharacterSkillCarryWeightIncrease",
            Identifier: "Online.Skills.CarryWeightIncrease",
            AssetId: -315200245,
            DataAssetReadComplete: true,
            TrailingUnverifiedPayload: null);

    /// <summary><c>DA_Persistence_CharacterSkillCriticalHealthMovementNoise</c>.</summary>
    public static CharacterSkillPersistenceTt2BatchTwoDefinition PersistenceCriticalHealthMovementNoise { get; } =
        new(
            Name: "Persistence_CharacterSkillCriticalHealthMovementNoise",
            PackagePath: "/Game/Pioneer/CharacterSkills/TT2/DA_Persistence_CharacterSkillCriticalHealthMovementNoise",
            Identifier: "Online.Skills.CriticalHealthMovementNoise",
            AssetId: -490615165,
            DataAssetReadComplete: true,
            TrailingUnverifiedPayload: null);

    /// <summary><c>DA_Persistence_CharacterSkillCriticalHealthStaminaRegen</c>.</summary>
    public static CharacterSkillPersistenceTt2BatchTwoDefinition PersistenceCriticalHealthStaminaRegen { get; } =
        new(
            Name: "Persistence_CharacterSkillCriticalHealthStaminaRegen",
            PackagePath: "/Game/Pioneer/CharacterSkills/TT2/DA_Persistence_CharacterSkillCriticalHealthStaminaRegen",
            Identifier: "Online.Skills.CriticalHealthStaminaRegen",
            AssetId: -1925074376,
            DataAssetReadComplete: true,
            TrailingUnverifiedPayload: null);

    /// <summary><c>DA_Persistence_CharacterSkillCrouchedImpairedAIVisibility</c>.</summary>
    public static CharacterSkillPersistenceTt2BatchTwoDefinition PersistenceCrouchedImpairedAiVisibility { get; } =
        new(
            Name: "Persistence_CharacterSkillCrouchedImpairedAIVisibility",
            PackagePath: "/Game/Pioneer/CharacterSkills/TT2/DA_Persistence_CharacterSkillCrouchedImpairedAIVisibility",
            Identifier: "Online.Skills.CrouchedImpairedAIVisibility",
            AssetId: 293660876,
            DataAssetReadComplete: true,
            TrailingUnverifiedPayload: null);

    /// <summary><c>DA_Persistence_CharacterSkillCrouchedStaminaRegen</c>.</summary>
    public static CharacterSkillPersistenceTt2BatchTwoDefinition PersistenceCrouchedStaminaRegen { get; } =
        new(
            Name: "Persistence_CharacterSkillCrouchedStaminaRegen",
            PackagePath: "/Game/Pioneer/CharacterSkills/TT2/DA_Persistence_CharacterSkillCrouchedStaminaRegen",
            Identifier: "Online.Skills.CrouchedStaminaRegen",
            AssetId: 841973225,
            DataAssetReadComplete: true,
            TrailingUnverifiedPayload: null);

    /// <summary><c>DA_Persistence_CharacterSkillDBNOMovementSpeed</c>.</summary>
    public static CharacterSkillPersistenceTt2BatchTwoDefinition PersistenceDbnoMovementSpeed { get; } =
        new(
            Name: "Persistence_CharacterSkillDBNOMovementSpeed",
            PackagePath: "/Game/Pioneer/CharacterSkills/TT2/DA_Persistence_CharacterSkillDBNOMovementSpeed",
            Identifier: "Online.Skills.DBNOMovementSpeed",
            AssetId: -194067812,
            DataAssetReadComplete: true,
            TrailingUnverifiedPayload: null);

    /// <summary><c>DA_Persistence_CharacterSkillDoubleLootReveal</c>.</summary>
    public static CharacterSkillPersistenceTt2BatchTwoDefinition PersistenceDoubleLootReveal { get; } =
        new(
            Name: "Persistence_CharacterSkillDoubleLootReveal",
            PackagePath: "/Game/Pioneer/CharacterSkills/TT2/DA_Persistence_CharacterSkillDoubleLootReveal",
            Identifier: "Online.Skills.DoubleLootReveal",
            AssetId: -216088820,
            DataAssetReadComplete: true,
            TrailingUnverifiedPayload: null);

    /// <summary><c>DA_Persistence_CharacterSkillExplosionIntensity</c>.</summary>
    public static CharacterSkillPersistenceTt2BatchTwoDefinition PersistenceExplosionIntensity { get; } =
        new(
            Name: "Persistence_CharacterSkillExplosionIntensity",
            PackagePath: "/Game/Pioneer/CharacterSkills/TT2/DA_Persistence_CharacterSkillExplosionIntensity",
            Identifier: "Online.Skills.ExplosionIntensity",
            AssetId: 576151984,
            DataAssetReadComplete: true,
            TrailingUnverifiedPayload: null);

    /// <summary><c>DA_Persistence_CharacterSkillFallDamage</c>.</summary>
    public static CharacterSkillPersistenceTt2BatchTwoDefinition PersistenceFallDamage { get; } =
        new(
            Name: "Persistence_CharacterSkillFallDamage",
            PackagePath: "/Game/Pioneer/CharacterSkills/TT2/DA_Persistence_CharacterSkillFallDamage",
            Identifier: "Online.Skills.FallDamage",
            AssetId: -838278801,
            DataAssetReadComplete: true,
            TrailingUnverifiedPayload: null);

    /// <summary><c>DA_Persistence_CharacterSkillFieldCraftFind</c>.</summary>
    public static CharacterSkillPersistenceTt2BatchTwoDefinition PersistenceFieldCraftFind { get; } =
        new(
            Name: "Persistence_CharacterSkillFieldCraftFind",
            PackagePath: "/Game/Pioneer/CharacterSkills/TT2/DA_Persistence_CharacterSkillFieldCraftFind",
            Identifier: "Online.Skills.FieldCraftFind",
            AssetId: 990303217,
            DataAssetReadComplete: true,
            TrailingUnverifiedPayload: null);

    /// <summary><c>DA_Persistence_CharacterSkillHealingStaminaRegen</c>.</summary>
    public static CharacterSkillPersistenceTt2BatchTwoDefinition PersistenceHealingStaminaRegen { get; } =
        new(
            Name: "Persistence_CharacterSkillHealingStaminaRegen",
            PackagePath: "/Game/Pioneer/CharacterSkills/TT2/DA_Persistence_CharacterSkillHealingStaminaRegen",
            Identifier: "Online.Skills.HealingStaminaRegen",
            AssetId: -1338374031,
            DataAssetReadComplete: true,
            TrailingUnverifiedPayload: null);

    /// <summary><c>DA_Persistence_CharacterSkillLevelTwoBreach</c>.</summary>
    public static CharacterSkillPersistenceTt2BatchTwoDefinition PersistenceLevelTwoBreach { get; } =
        new(
            Name: "Persistence_CharacterSkillLevelTwoBreach",
            PackagePath: "/Game/Pioneer/CharacterSkills/TT2/DA_Persistence_CharacterSkillLevelTwoBreach",
            Identifier: "Online.Skills.LevelTwoBreach",
            AssetId: 1673354467,
            DataAssetReadComplete: true,
            TrailingUnverifiedPayload: null);

    /// <summary><c>DA_Persistence_CharacterSkillMeleeDamageToDrones</c>.</summary>
    public static CharacterSkillPersistenceTt2BatchTwoDefinition PersistenceMeleeDamageToDrones { get; } =
        new(
            Name: "Persistence_CharacterSkillMeleeDamageToDrones",
            PackagePath: "/Game/Pioneer/CharacterSkills/TT2/DA_Persistence_CharacterSkillMeleeDamageToDrones",
            Identifier: "Online.Skills.MeleeDamageToDrones",
            AssetId: 451795054,
            DataAssetReadComplete: true,
            TrailingUnverifiedPayload: null);

    /// <summary><c>DA_Persistence_CharacterSkillMeleeOneHitKill</c>.</summary>
    public static CharacterSkillPersistenceTt2BatchTwoDefinition PersistenceMeleeOneHitKill { get; } =
        new(
            Name: "Persistence_CharacterSkillMeleeOneHitKill",
            PackagePath: "/Game/Pioneer/CharacterSkills/TT2/DA_Persistence_CharacterSkillMeleeOneHitKill",
            Identifier: "Online.Skills.MeleeOneHitKill",
            AssetId: 1223432054,
            DataAssetReadComplete: true,
            TrailingUnverifiedPayload: null);

    /// <summary>All eighteen verified <c>DA_Persistence_CharacterSkill*</c> definitions in TT2 batch 2.</summary>
    public static ImmutableArray<CharacterSkillPersistenceTt2BatchTwoDefinition> PersistenceAssets { get; } =
    [
        PersistenceArmorBreakFreeDodgeRoll,
        PersistenceBonusFieldCraftRecipes,
        PersistenceBreachGift,
        PersistenceBreachVolume,
        PersistenceCarryWeightIncrease,
        PersistenceCriticalHealthMovementNoise,
        PersistenceCriticalHealthStaminaRegen,
        PersistenceCrouchedImpairedAiVisibility,
        PersistenceCrouchedStaminaRegen,
        PersistenceDbnoMovementSpeed,
        PersistenceDoubleLootReveal,
        PersistenceExplosionIntensity,
        PersistenceFallDamage,
        PersistenceFieldCraftFind,
        PersistenceHealingStaminaRegen,
        PersistenceLevelTwoBreach,
        PersistenceMeleeDamageToDrones,
        PersistenceMeleeOneHitKill,
    ];
}
