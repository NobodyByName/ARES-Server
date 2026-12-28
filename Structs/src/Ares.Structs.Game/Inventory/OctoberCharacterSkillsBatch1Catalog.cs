namespace Ares.Structs.Game.Inventory;

public sealed record OctoberCharacterSkillBatch1Entry(
    string PackageName,
    string AssetPath,
    int? MaxLevel,
    int? SkillCategory,
    int BelongsToSkillTreeVersion,
    int DevelopmentAvailability,
    IReadOnlyList<string> Tags);

public static class OctoberCharacterSkillsBatch1Catalog
{
    public static OctoberCharacterSkillBatch1Entry ArmorBreakFreeDodgeRollOctTree { get; } = new(
        PackageName: "DA_CharacterSkill_ArmorBreakFreeDodgeRoll_OctTree",
        AssetPath: "/Game/Pioneer/CharacterSkills/October/DA_CharacterSkill_ArmorBreakFreeDodgeRoll_OctTree",
        MaxLevel: null,
        SkillCategory: null,
        BelongsToSkillTreeVersion: 2,
        DevelopmentAvailability: 2,
        Tags: ["Online.Release.Base"]);

    public static OctoberCharacterSkillBatch1Entry ArmorSpeedCompensationOctTree { get; } = new(
        PackageName: "DA_CharacterSkill_ArmorSpeedCompensation_OctTree",
        AssetPath: "/Game/Pioneer/CharacterSkills/October/DA_CharacterSkill_ArmorSpeedCompensation_OctTree",
        MaxLevel: null,
        SkillCategory: null,
        BelongsToSkillTreeVersion: 2,
        DevelopmentAvailability: 2,
        Tags: ["Online.Release.Base"]);

    public static OctoberCharacterSkillBatch1Entry BonusFieldCraftRecipesOctTree { get; } = new(
        PackageName: "DA_CharacterSkill_BonusFieldCraftRecipes_OctTree",
        AssetPath: "/Game/Pioneer/CharacterSkills/October/DA_CharacterSkill_BonusFieldCraftRecipes_OctTree",
        MaxLevel: null,
        SkillCategory: 2,
        BelongsToSkillTreeVersion: 2,
        DevelopmentAvailability: 2,
        Tags: ["Online.Release.Base"]);

    public static OctoberCharacterSkillBatch1Entry BreachGiftOctTree { get; } = new(
        PackageName: "DA_CharacterSkill_BreachGift_OctTree",
        AssetPath: "/Game/Pioneer/CharacterSkills/October/DA_CharacterSkill_BreachGift_OctTree",
        MaxLevel: null,
        SkillCategory: 2,
        BelongsToSkillTreeVersion: 2,
        DevelopmentAvailability: 2,
        Tags: ["Online.Release.Base"]);

    public static OctoberCharacterSkillBatch1Entry BreachSpeedOctTree { get; } = new(
        PackageName: "DA_CharacterSkill_BreachSpeed_OctTree",
        AssetPath: "/Game/Pioneer/CharacterSkills/October/DA_CharacterSkill_BreachSpeed_OctTree",
        MaxLevel: 5,
        SkillCategory: null,
        BelongsToSkillTreeVersion: 2,
        DevelopmentAvailability: 2,
        Tags: ["Online.Release.Base"]);

    public static OctoberCharacterSkillBatch1Entry BreachVolumeOctTree { get; } = new(
        PackageName: "DA_CharacterSkill_BreachVolume_OctTree",
        AssetPath: "/Game/Pioneer/CharacterSkills/October/DA_CharacterSkill_BreachVolume_OctTree",
        MaxLevel: 5,
        SkillCategory: 2,
        BelongsToSkillTreeVersion: 2,
        DevelopmentAvailability: 2,
        Tags: ["Online.Release.Base"]);

    public static OctoberCharacterSkillBatch1Entry CarryableVaulting { get; } = new(
        PackageName: "DA_CharacterSkill_CarryableVaulting",
        AssetPath: "/Game/Pioneer/CharacterSkills/October/DA_CharacterSkill_CarryableVaulting",
        MaxLevel: null,
        SkillCategory: null,
        BelongsToSkillTreeVersion: 2,
        DevelopmentAvailability: 2,
        Tags: ["Online.Release.2.0"]);

    public static OctoberCharacterSkillBatch1Entry CarryWeightIncreaseOctTree { get; } = new(
        PackageName: "DA_CharacterSkill_CarryWeightIncrease_OctTree",
        AssetPath: "/Game/Pioneer/CharacterSkills/October/DA_CharacterSkill_CarryWeightIncrease_OctTree",
        MaxLevel: 5,
        SkillCategory: null,
        BelongsToSkillTreeVersion: 2,
        DevelopmentAvailability: 2,
        Tags: ["Online.Release.Base"]);

    public static OctoberCharacterSkillBatch1Entry ClimbSpeedOctTree { get; } = new(
        PackageName: "DA_CharacterSkill_ClimbSpeed_OctTree",
        AssetPath: "/Game/Pioneer/CharacterSkills/October/DA_CharacterSkill_ClimbSpeed_OctTree",
        MaxLevel: 5,
        SkillCategory: 1,
        BelongsToSkillTreeVersion: 2,
        DevelopmentAvailability: 2,
        Tags: ["Online.Release.Base"]);

    public static OctoberCharacterSkillBatch1Entry CrouchedStaminaRegenOctTree { get; } = new(
        PackageName: "DA_CharacterSkill_CrouchedStaminaRegen_OctTree",
        AssetPath: "/Game/Pioneer/CharacterSkills/October/DA_CharacterSkill_CrouchedStaminaRegen_OctTree",
        MaxLevel: 5,
        SkillCategory: 1,
        BelongsToSkillTreeVersion: 2,
        DevelopmentAvailability: 2,
        Tags: ["Online.Release.Base"]);

    public static OctoberCharacterSkillBatch1Entry CrouchSpeedOctTree { get; } = new(
        PackageName: "DA_CharacterSkill_CrouchSpeed_OctTree",
        AssetPath: "/Game/Pioneer/CharacterSkills/October/DA_CharacterSkill_CrouchSpeed_OctTree",
        MaxLevel: 5,
        SkillCategory: 2,
        BelongsToSkillTreeVersion: 2,
        DevelopmentAvailability: 2,
        Tags: ["Online.Release.Base"]);

    public static OctoberCharacterSkillBatch1Entry DamageStaminaBoostOctTree { get; } = new(
        PackageName: "DA_CharacterSkill_DamageStaminaBoost_OctTree",
        AssetPath: "/Game/Pioneer/CharacterSkills/October/DA_CharacterSkill_DamageStaminaBoost_OctTree",
        MaxLevel: 5,
        SkillCategory: 1,
        BelongsToSkillTreeVersion: 2,
        DevelopmentAvailability: 2,
        Tags: ["Online.Release.Base"]);

    public static OctoberCharacterSkillBatch1Entry DbnoBleedRateOctTree { get; } = new(
        PackageName: "DA_CharacterSkill_DBNOBleedRate_OctTree",
        AssetPath: "/Game/Pioneer/CharacterSkills/October/DA_CharacterSkill_DBNOBleedRate_OctTree",
        MaxLevel: 5,
        SkillCategory: null,
        BelongsToSkillTreeVersion: 2,
        DevelopmentAvailability: 2,
        Tags: ["Online.Release.Base"]);

    public static OctoberCharacterSkillBatch1Entry DbnoMovementSpeedOctTree { get; } = new(
        PackageName: "DA_CharacterSkill_DBNOMovementSpeed_OctTree",
        AssetPath: "/Game/Pioneer/CharacterSkills/October/DA_CharacterSkill_DBNOMovementSpeed_OctTree",
        MaxLevel: 5,
        SkillCategory: null,
        BelongsToSkillTreeVersion: 2,
        DevelopmentAvailability: 2,
        Tags: ["Online.Release.Base"]);

    public static OctoberCharacterSkillBatch1Entry DisableExhaustedVaultOctTree { get; } = new(
        PackageName: "DA_CharacterSkill_DisableExhaustedVault_OctTree",
        AssetPath: "/Game/Pioneer/CharacterSkills/October/DA_CharacterSkill_DisableExhaustedVault_OctTree",
        MaxLevel: null,
        SkillCategory: null,
        BelongsToSkillTreeVersion: 2,
        DevelopmentAvailability: 2,
        Tags: ["Online.Release.Base"]);

    public static OctoberCharacterSkillBatch1Entry DodgeRollStaminaCostOctTree { get; } = new(
        PackageName: "DA_CharacterSkill_DodgeRollStaminaCost_OctTree",
        AssetPath: "/Game/Pioneer/CharacterSkills/October/DA_CharacterSkill_DodgeRollStaminaCost_OctTree",
        MaxLevel: 5,
        SkillCategory: 1,
        BelongsToSkillTreeVersion: 2,
        DevelopmentAvailability: 2,
        Tags: ["Online.Release.Base"]);

    public static OctoberCharacterSkillBatch1Entry DoubleLootRevealOctTree { get; } = new(
        PackageName: "DA_CharacterSkill_DoubleLootReveal_OctTree",
        AssetPath: "/Game/Pioneer/CharacterSkills/October/DA_CharacterSkill_DoubleLootReveal_OctTree",
        MaxLevel: 5,
        SkillCategory: 2,
        BelongsToSkillTreeVersion: 2,
        DevelopmentAvailability: 2,
        Tags: ["Online.Release.Base"]);

    public static OctoberCharacterSkillBatch1Entry EncumberedMoveSpeed { get; } = new(
        PackageName: "DA_CharacterSkill_EncumberedMoveSpeed",
        AssetPath: "/Game/Pioneer/CharacterSkills/October/DA_CharacterSkill_EncumberedMoveSpeed",
        MaxLevel: 5,
        SkillCategory: null,
        BelongsToSkillTreeVersion: 2,
        DevelopmentAvailability: 2,
        Tags: ["Online.Release.2.0"]);

    public static OctoberCharacterSkillBatch1Entry EncumberedSprinting { get; } = new(
        PackageName: "DA_CharacterSkill_EncumberedSprinting",
        AssetPath: "/Game/Pioneer/CharacterSkills/October/DA_CharacterSkill_EncumberedSprinting",
        MaxLevel: null,
        SkillCategory: null,
        BelongsToSkillTreeVersion: 2,
        DevelopmentAvailability: 2,
        Tags: ["Online.Release.2.0"]);

    public static OctoberCharacterSkillBatch1Entry ExhaustedStateExitThresholdOctTree { get; } = new(
        PackageName: "DA_CharacterSkill_ExhaustedStateExitThreshold_OctTree",
        AssetPath: "/Game/Pioneer/CharacterSkills/October/DA_CharacterSkill_ExhaustedStateExitThreshold_OctTree",
        MaxLevel: 5,
        SkillCategory: null,
        BelongsToSkillTreeVersion: 2,
        DevelopmentAvailability: 2,
        Tags: ["Online.Release.Base"]);

    public static OctoberCharacterSkillBatch1Entry ExpertScavenging { get; } = new(
        PackageName: "DA_CharacterSkill_ExpertScavenging",
        AssetPath: "/Game/Pioneer/CharacterSkills/October/DA_CharacterSkill_ExpertScavenging",
        MaxLevel: null,
        SkillCategory: 2,
        BelongsToSkillTreeVersion: 2,
        DevelopmentAvailability: 2,
        Tags: ["Online.Release.2.0"]);

    public static OctoberCharacterSkillBatch1Entry FallDamageOctTree { get; } = new(
        PackageName: "DA_CharacterSkill_FallDamage_OctTree",
        AssetPath: "/Game/Pioneer/CharacterSkills/October/DA_CharacterSkill_FallDamage_OctTree",
        MaxLevel: 5,
        SkillCategory: 2,
        BelongsToSkillTreeVersion: 2,
        DevelopmentAvailability: 2,
        Tags: ["Online.Release.Base"]);

    public static OctoberCharacterSkillBatch1Entry FallHeightGrabIncrease { get; } = new(
        PackageName: "DA_CharacterSkill_FallHeightGrabIncrease",
        AssetPath: "/Game/Pioneer/CharacterSkills/October/DA_CharacterSkill_FallHeightGrabIncrease",
        MaxLevel: null,
        SkillCategory: 1,
        BelongsToSkillTreeVersion: 2,
        DevelopmentAvailability: 2,
        Tags: ["Online.Release.2.0"]);

    public static OctoberCharacterSkillBatch1Entry FallRecoveryDuration { get; } = new(
        PackageName: "DA_CharacterSkill_FallRecoveryDuration",
        AssetPath: "/Game/Pioneer/CharacterSkills/October/DA_CharacterSkill_FallRecoveryDuration",
        MaxLevel: null,
        SkillCategory: 1,
        BelongsToSkillTreeVersion: 2,
        DevelopmentAvailability: 2,
        Tags: ["Online.Release.2.0"]);

    public static OctoberCharacterSkillBatch1Entry FieldCraftFindOctTree { get; } = new(
        PackageName: "DA_CharacterSkill_FieldCraftFind_OctTree",
        AssetPath: "/Game/Pioneer/CharacterSkills/October/DA_CharacterSkill_FieldCraftFind_OctTree",
        MaxLevel: 5,
        SkillCategory: 2,
        BelongsToSkillTreeVersion: 2,
        DevelopmentAvailability: 2,
        Tags: ["Online.Release.Base"]);

    public static IReadOnlyList<OctoberCharacterSkillBatch1Entry> All { get; } =
    [
        ArmorBreakFreeDodgeRollOctTree,
        ArmorSpeedCompensationOctTree,
        BonusFieldCraftRecipesOctTree,
        BreachGiftOctTree,
        BreachSpeedOctTree,
        BreachVolumeOctTree,
        CarryableVaulting,
        CarryWeightIncreaseOctTree,
        ClimbSpeedOctTree,
        CrouchedStaminaRegenOctTree,
        CrouchSpeedOctTree,
        DamageStaminaBoostOctTree,
        DbnoBleedRateOctTree,
        DbnoMovementSpeedOctTree,
        DisableExhaustedVaultOctTree,
        DodgeRollStaminaCostOctTree,
        DoubleLootRevealOctTree,
        EncumberedMoveSpeed,
        EncumberedSprinting,
        ExhaustedStateExitThresholdOctTree,
        ExpertScavenging,
        FallDamageOctTree,
        FallHeightGrabIncrease,
        FallRecoveryDuration,
        FieldCraftFindOctTree,
    ];
}
