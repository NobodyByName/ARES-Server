using System.Collections.Immutable;

namespace Ares.Structs.Game.Skills;

/// <summary>
/// Verified cooked UI metadata properties for an extracted October <c>CharacterSkill</c> data asset
/// (<c>DA_UIMetaData_CharacterSkill*</c>) in batch 6.
/// Absent fields, unresolved import references, and the undecoded <c>UIMetaDataAsset</c> wrapper remain explicitly <c>null</c>.
/// </summary>
public sealed record SkillsOctoberBatchSixDefinition(
    string Name,
    string DataAssetPackage,
    string DisplayNameNamespace,
    string DisplayNameKey,
    string DescriptionNamespace,
    string DescriptionKey,
    string IconPath,
    string? ModifierIconPath,
    string? PersistenceDataAssetPath,
    string? MetaDataAssetPayload);

/// <summary>
/// Verified October character skill UI metadata definitions (batch 6) extracted from cooked Arc Raiders 2.3.0
/// (UE 5.7.4, CL1438640) assets. Absent or undecoded fields remain explicitly <c>null</c>.
/// </summary>
public static class SkillsOctoberBatchSixCatalog
{
    /// <summary><c>DA_UIMetaData_CharacterSkillWallLeapDistance_OctTree</c>.</summary>
    public static SkillsOctoberBatchSixDefinition WallLeapDistanceOctTree { get; } = new(
        Name: "DA_UIMetaData_CharacterSkillWallLeapDistance_OctTree",
        DataAssetPackage: "/Game/Pioneer/CharacterSkills/October/DA_UIMetaData_CharacterSkillWallLeapDistance_OctTree",
        DisplayNameNamespace: "/Game/Pioneer/UI/Localization/ST_CharacterSkills.ST_CharacterSkills",
        DisplayNameKey: "ID_SKILL_TITLE_WALLLEAPDISTANCE",
        DescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_CharacterAttributeDescriptions.ST_CharacterAttributeDescriptions",
        DescriptionKey: "ID_ATTRIBUTEDESC_WALLLEAPDISTANCE",
        IconPath: "/Game/Pioneer/UI/Assets/Icons/Progression/T_UI_CharProg_OffTheWall.T_UI_CharProg_OffTheWall",
        ModifierIconPath: null,
        PersistenceDataAssetPath: null,
        MetaDataAssetPayload: null);

    /// <summary><c>DA_UIMetaData_CharacterSkillWallClimb</c>.</summary>
    public static SkillsOctoberBatchSixDefinition WallClimb { get; } = new(
        Name: "DA_UIMetaData_CharacterSkillWallClimb",
        DataAssetPackage: "/Game/Pioneer/CharacterSkills/October/DA_UIMetaData_CharacterSkillWallClimb",
        DisplayNameNamespace: "/Game/Pioneer/UI/Localization/ST_CharacterSkills.ST_CharacterSkills",
        DisplayNameKey: "ID_SKILL_TITLE_WALLCLIMB",
        DescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_CharacterAttributeDescriptions.ST_CharacterAttributeDescriptions",
        DescriptionKey: "ID_ATTRIBUTEDESC_WALLCLIMB_ALT",
        IconPath: "/Game/Pioneer/UI/Assets/Icons/Progression/T_UI_CharProg_WallClimb.T_UI_CharProg_WallClimb",
        ModifierIconPath: null,
        PersistenceDataAssetPath: null,
        MetaDataAssetPayload: null);

    /// <summary><c>DA_UIMetaData_CharacterSkillWalkingStaminaRegen_OctTree</c>.</summary>
    public static SkillsOctoberBatchSixDefinition WalkingStaminaRegenOctTree { get; } = new(
        Name: "DA_UIMetaData_CharacterSkillWalkingStaminaRegen_OctTree",
        DataAssetPackage: "/Game/Pioneer/CharacterSkills/October/DA_UIMetaData_CharacterSkillWalkingStaminaRegen_OctTree",
        DisplayNameNamespace: "/Game/Pioneer/UI/Localization/ST_CharacterSkills.ST_CharacterSkills",
        DisplayNameKey: "ID_SKILL_TREE_WALKINGSTAMINAREGEN",
        DescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_CharacterAttributeDescriptions.ST_CharacterAttributeDescriptions",
        DescriptionKey: "ID_ATTRIBUTEDESC_WALKINGSTAMINAREGEN",
        IconPath: "/Game/Pioneer/UI/Assets/CharacterProgression/T_UI_CharProg_Stroll.T_UI_CharProg_Stroll",
        ModifierIconPath: null,
        PersistenceDataAssetPath: null,
        MetaDataAssetPayload: null);

    /// <summary><c>DA_UIMetaData_CharacterSkillVaultSpring_OctTree</c>.</summary>
    public static SkillsOctoberBatchSixDefinition VaultSpringOctTree { get; } = new(
        Name: "DA_UIMetaData_CharacterSkillVaultSpring_OctTree",
        DataAssetPackage: "/Game/Pioneer/CharacterSkills/October/DA_UIMetaData_CharacterSkillVaultSpring_OctTree",
        DisplayNameNamespace: "/Game/Pioneer/UI/Localization/ST_CharacterSkills.ST_CharacterSkills",
        DisplayNameKey: "ID_SKILL_TITLE_VAULTSPRING",
        DescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_CharacterAttributeDescriptions.ST_CharacterAttributeDescriptions",
        DescriptionKey: "ID_ATTRIBUTEDESC_VAULTSPRING",
        IconPath: "/Game/Pioneer/UI/Assets/Icons/Progression/T_UI_CharProg_VaultSpring.T_UI_CharProg_VaultSpring",
        ModifierIconPath: null,
        PersistenceDataAssetPath: null,
        MetaDataAssetPayload: null);

    /// <summary><c>DA_UIMetaData_CharacterSkillUnlockFieldCraft_OctTree</c>.</summary>
    public static SkillsOctoberBatchSixDefinition UnlockFieldCraftOctTree { get; } = new(
        Name: "DA_UIMetaData_CharacterSkillUnlockFieldCraft_OctTree",
        DataAssetPackage: "/Game/Pioneer/CharacterSkills/October/DA_UIMetaData_CharacterSkillUnlockFieldCraft_OctTree",
        DisplayNameNamespace: "/Game/Pioneer/UI/Localization/ST_CharacterSkills.ST_CharacterSkills",
        DisplayNameKey: "ID_SKILL_TITLE_INROUNDCRAFTING",
        DescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_CharacterAttributeDescriptions.ST_CharacterAttributeDescriptions",
        DescriptionKey: "ID_ATTRIBUTEDESC_INROUNDCRAFTING",
        IconPath: "/Game/Pioneer/UI/Assets/Icons/Progression/T_UI_CharProg_InRoundCraft.T_UI_CharProg_InRoundCraft",
        ModifierIconPath: null,
        PersistenceDataAssetPath: null,
        MetaDataAssetPayload: null);

    /// <summary><c>DA_UIMetaData_CharacterSkillTraversalStaminaCost_OctTree</c>.</summary>
    public static SkillsOctoberBatchSixDefinition TraversalStaminaCostOctTree { get; } = new(
        Name: "DA_UIMetaData_CharacterSkillTraversalStaminaCost_OctTree",
        DataAssetPackage: "/Game/Pioneer/CharacterSkills/October/DA_UIMetaData_CharacterSkillTraversalStaminaCost_OctTree",
        DisplayNameNamespace: "/Game/Pioneer/UI/Localization/ST_CharacterSkills.ST_CharacterSkills",
        DisplayNameKey: "ID_SKILL_TITLE_TRAVERSALSTAMINACOST",
        DescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_CharacterAttributeDescriptions.ST_CharacterAttributeDescriptions",
        DescriptionKey: "ID_ATTRIBUTEDESC_TRAVERSALSTAMINACOST",
        IconPath: "/Game/Pioneer/UI/Assets/Icons/Progression/T_UI_CharProg_Marathon.T_UI_CharProg_Marathon",
        ModifierIconPath: "/Game/Pioneer/UI/Assets/CharacterProgression/T_UI_CharProg_Decrease.T_UI_CharProg_Decrease",
        PersistenceDataAssetPath: null,
        MetaDataAssetPayload: null);

    /// <summary><c>DA_UIMetaData_CharacterSkillSuperFieldCrafting</c>.</summary>
    public static SkillsOctoberBatchSixDefinition SuperFieldCrafting { get; } = new(
        Name: "DA_UIMetaData_CharacterSkillSuperFieldCrafting",
        DataAssetPackage: "/Game/Pioneer/CharacterSkills/October/DA_UIMetaData_CharacterSkillSuperFieldCrafting",
        DisplayNameNamespace: "/Game/Pioneer/UI/Localization/ST_CharacterSkills.ST_CharacterSkills",
        DisplayNameKey: "ID_SKILL_TITLE_SUPERFIELDCRAFTING",
        DescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_CharacterAttributeDescriptions.ST_CharacterAttributeDescriptions",
        DescriptionKey: "ID_ATTRIBUTEDESC_SUPERFIELDCRAFTING",
        IconPath: "/Game/Pioneer/UI/Assets/Icons/Progression/T_UI_CharProg_SuperFieldCrafting.T_UI_CharProg_SuperFieldCrafting",
        ModifierIconPath: null,
        PersistenceDataAssetPath: null,
        MetaDataAssetPayload: null);

    /// <summary><c>DA_UIMetaData_CharacterSkillStaminaFreeVault_OctTree</c>.</summary>
    public static SkillsOctoberBatchSixDefinition StaminaFreeVaultOctTree { get; } = new(
        Name: "DA_UIMetaData_CharacterSkillStaminaFreeVault_OctTree",
        DataAssetPackage: "/Game/Pioneer/CharacterSkills/October/DA_UIMetaData_CharacterSkillStaminaFreeVault_OctTree",
        DisplayNameNamespace: "/Game/Pioneer/UI/Localization/ST_CharacterSkills.ST_CharacterSkills",
        DisplayNameKey: "ID_SKILL_TITLE_STAMINAFREEVAULT",
        DescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_CharacterAttributeDescriptions.ST_CharacterAttributeDescriptions",
        DescriptionKey: "ID_ATTRIBUTEDESC_STAMINAFREEVAULT",
        IconPath: "/Game/Pioneer/UI/Assets/Icons/Progression/T_UI_CharProg_VaultOnVault.T_UI_CharProg_VaultOnVault",
        ModifierIconPath: null,
        PersistenceDataAssetPath: null,
        MetaDataAssetPayload: null);

    /// <summary><c>DA_UIMetaData_CharacterSkillSprintBoostDuration</c>.</summary>
    public static SkillsOctoberBatchSixDefinition SprintBoostDuration { get; } = new(
        Name: "DA_UIMetaData_CharacterSkillSprintBoostDuration",
        DataAssetPackage: "/Game/Pioneer/CharacterSkills/October/DA_UIMetaData_CharacterSkillSprintBoostDuration",
        DisplayNameNamespace: "/Game/Pioneer/UI/Localization/ST_CharacterSkills.ST_CharacterSkills",
        DisplayNameKey: "ID_SKILL_TITLE_INCREASEDSPRINTBOOST",
        DescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_CharacterAttributeDescriptions.ST_CharacterAttributeDescriptions",
        DescriptionKey: "ID_ATTRIBUTEDESC_INCREASEDSPRINTBOOST",
        IconPath: "/Game/Pioneer/UI/Assets/Icons/Progression/T_UI_CharProg_IncreaseSprintBoost.T_UI_CharProg_IncreaseSprintBoost",
        ModifierIconPath: "/Game/Pioneer/UI/Assets/CharacterProgression/T_UI_CharProg_Decrease.T_UI_CharProg_Decrease",
        PersistenceDataAssetPath: null,
        MetaDataAssetPayload: null);

    /// <summary><c>DA_UIMetaData_CharacterSkillSlideFriction_OctTree</c>.</summary>
    public static SkillsOctoberBatchSixDefinition SlideFrictionOctTree { get; } = new(
        Name: "DA_UIMetaData_CharacterSkillSlideFriction_OctTree",
        DataAssetPackage: "/Game/Pioneer/CharacterSkills/October/DA_UIMetaData_CharacterSkillSlideFriction_OctTree",
        DisplayNameNamespace: "/Game/Pioneer/UI/Localization/ST_CharacterSkills.ST_CharacterSkills",
        DisplayNameKey: "ID_SKILL_TITLE_SLIDINGFRICTION",
        DescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_CharacterAttributeDescriptions.ST_CharacterAttributeDescriptions",
        DescriptionKey: "ID_ATTRIBUTEDESC_SLIDINGFRICTION",
        IconPath: "/Game/Pioneer/UI/Assets/Icons/Progression/T_UI_CharProg_Slide.T_UI_CharProg_Slide",
        ModifierIconPath: "/Game/Pioneer/UI/Assets/CharacterProgression/T_UI_CharProg_Increase.T_UI_CharProg_Increase",
        PersistenceDataAssetPath: null,
        MetaDataAssetPayload: null);

    /// <summary><c>DA_UIMetaData_CharacterSkillScrambleStateDuration</c>.</summary>
    public static SkillsOctoberBatchSixDefinition ScrambleStateDuration { get; } = new(
        Name: "DA_UIMetaData_CharacterSkillScrambleStateDuration",
        DataAssetPackage: "/Game/Pioneer/CharacterSkills/October/DA_UIMetaData_CharacterSkillScrambleStateDuration",
        DisplayNameNamespace: "/Game/Pioneer/UI/Localization/ST_CharacterSkills.ST_CharacterSkills",
        DisplayNameKey: "ID_SKILL_TITLE_SCRAMBLEDURATION",
        DescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_CharacterAttributeDescriptions.ST_CharacterAttributeDescriptions",
        DescriptionKey: "ID_ATTRIBUTEDESC_SCRAMBLEDURATION",
        IconPath: "/Game/Pioneer/UI/Assets/Icons/Progression/T_UI_CharProg_IncreaseScrambleDuration.T_UI_CharProg_IncreaseScrambleDuration",
        ModifierIconPath: "/Game/Pioneer/UI/Assets/CharacterProgression/T_UI_CharProg_Decrease.T_UI_CharProg_Decrease",
        PersistenceDataAssetPath: null,
        MetaDataAssetPayload: null);

    /// <summary><c>DA_UIMetaData_CharacterSkillRunForrest</c>.</summary>
    public static SkillsOctoberBatchSixDefinition RunForrest { get; } = new(
        Name: "DA_UIMetaData_CharacterSkillRunForrest",
        DataAssetPackage: "/Game/Pioneer/CharacterSkills/October/DA_UIMetaData_CharacterSkillRunForrest",
        DisplayNameNamespace: "/Game/Pioneer/UI/Localization/ST_CharacterSkills.ST_CharacterSkills",
        DisplayNameKey: "ID_SKILL_TITLE_SPRINTEXTENSION",
        DescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_CharacterAttributeDescriptions.ST_CharacterAttributeDescriptions",
        DescriptionKey: "ID_ATTRIBUTEDESC_SPRINTEXTENSION",
        IconPath: "/Game/Pioneer/UI/Assets/Icons/Progression/T_UI_CharProg_SprintingOnFumes.T_UI_CharProg_SprintingOnFumes",
        ModifierIconPath: null,
        PersistenceDataAssetPath: null,
        MetaDataAssetPayload: null);

    /// <summary><c>DA_UIMetaData_CharacterSkillReducedWeaponEncumbrance_OctTree</c>.</summary>
    public static SkillsOctoberBatchSixDefinition ReducedWeaponEncumbranceOctTree { get; } = new(
        Name: "DA_UIMetaData_CharacterSkillReducedWeaponEncumbrance_OctTree",
        DataAssetPackage: "/Game/Pioneer/CharacterSkills/October/DA_UIMetaData_CharacterSkillReducedWeaponEncumbrance_OctTree",
        DisplayNameNamespace: "/Game/Pioneer/UI/Localization/ST_CharacterSkills.ST_CharacterSkills",
        DisplayNameKey: "ID_SKILL_TITLE_REDUCEDWEAPONENCUMBRANCE",
        DescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_CharacterAttributeDescriptions.ST_CharacterAttributeDescriptions",
        DescriptionKey: "ID_ATTRIBUTEDESC_REDUCEDWEAPONENCUMBRANCE",
        IconPath: "/Game/Pioneer/UI/Assets/Icons/Progression/T_UI_CharProg_LoadedArms.T_UI_CharProg_LoadedArms",
        ModifierIconPath: null,
        PersistenceDataAssetPath: null,
        MetaDataAssetPayload: null);

    /// <summary><c>DA_UIMetaData_CharacterSkillReducedLootingNoise_OctTree</c>.</summary>
    public static SkillsOctoberBatchSixDefinition ReducedLootingNoiseOctTree { get; } = new(
        Name: "DA_UIMetaData_CharacterSkillReducedLootingNoise_OctTree",
        DataAssetPackage: "/Game/Pioneer/CharacterSkills/October/DA_UIMetaData_CharacterSkillReducedLootingNoise_OctTree",
        DisplayNameNamespace: "/Game/Pioneer/UI/Localization/ST_CharacterSkills.ST_CharacterSkills",
        DisplayNameKey: "ID_SKILL_TITLE_LOOTINGNOISE",
        DescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_CharacterAttributeDescriptions.ST_CharacterAttributeDescriptions",
        DescriptionKey: "ID_ATTRIBUTEDESC_LOOTINGNOISE",
        IconPath: "/Game/Pioneer/UI/Assets/Icons/Progression/T_UI_CharProg_SilentScavenger.T_UI_CharProg_SilentScavenger",
        ModifierIconPath: "/Game/Pioneer/UI/Assets/CharacterProgression/T_UI_CharProg_Decrease.T_UI_CharProg_Decrease",
        PersistenceDataAssetPath: null,
        MetaDataAssetPayload: null);

    /// <summary><c>DA_UIMetaData_CharacterSkillReducedDBNODamage_OctTree</c>.</summary>
    public static SkillsOctoberBatchSixDefinition ReducedDbnoDamageOctTree { get; } = new(
        Name: "DA_UIMetaData_CharacterSkillReducedDBNODamage_OctTree",
        DataAssetPackage: "/Game/Pioneer/CharacterSkills/October/DA_UIMetaData_CharacterSkillReducedDBNODamage_OctTree",
        DisplayNameNamespace: "/Game/Pioneer/UI/Localization/ST_CharacterSkills.ST_CharacterSkills",
        DisplayNameKey: "ID_SKILL_TITLE_DBNODAMAGEREDUCTION",
        DescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_CharacterAttributeDescriptions.ST_CharacterAttributeDescriptions",
        DescriptionKey: "ID_ATTRIBUTEDESC_DBNODAMAGEREDUCTION",
        IconPath: "/Game/Pioneer/UI/Assets/Icons/Progression/T_UI_CharProg_TurtleCrawl.T_UI_CharProg_TurtleCrawl",
        ModifierIconPath: null,
        PersistenceDataAssetPath: null,
        MetaDataAssetPayload: null);

    /// <summary><c>DA_UIMetaData_CharacterSkillRecoveryRollWindow_OctTree</c>.</summary>
    public static SkillsOctoberBatchSixDefinition RecoveryRollWindowOctTree { get; } = new(
        Name: "DA_UIMetaData_CharacterSkillRecoveryRollWindow_OctTree",
        DataAssetPackage: "/Game/Pioneer/CharacterSkills/October/DA_UIMetaData_CharacterSkillRecoveryRollWindow_OctTree",
        DisplayNameNamespace: "/Game/Pioneer/UI/Localization/ST_CharacterSkills.ST_CharacterSkills",
        DisplayNameKey: "ID_SKILL_TITLE_RECOVERYROLLWINDOW",
        DescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_CharacterAttributeDescriptions.ST_CharacterAttributeDescriptions",
        DescriptionKey: "ID_ATTRIBUTEDESC_RECOVERYROLLWINDOW",
        IconPath: "/Game/Pioneer/UI/Assets/Icons/Progression/T_UI_CharProg_ReadytoRoll.T_UI_CharProg_ReadytoRoll",
        ModifierIconPath: null,
        PersistenceDataAssetPath: null,
        MetaDataAssetPayload: null);

    /// <summary><c>DA_UIMetaData_CharacterSkillRecoveryRollHeight_OctTree</c>.</summary>
    public static SkillsOctoberBatchSixDefinition RecoveryRollHeightOctTree { get; } = new(
        Name: "DA_UIMetaData_CharacterSkillRecoveryRollHeight_OctTree",
        DataAssetPackage: "/Game/Pioneer/CharacterSkills/October/DA_UIMetaData_CharacterSkillRecoveryRollHeight_OctTree",
        DisplayNameNamespace: "/Game/Pioneer/UI/Localization/ST_CharacterSkills.ST_CharacterSkills",
        DisplayNameKey: "ID_SKILL_TITLE_RECOVERYROLL",
        DescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_CharacterAttributeDescriptions.ST_CharacterAttributeDescriptions",
        DescriptionKey: "ID_ATTRIBUTEDESC_RECOVERYROLL",
        IconPath: "/Game/Pioneer/UI/Assets/Icons/Progression/T_UI_CharProg_StylishLanding.T_UI_CharProg_StylishLanding",
        ModifierIconPath: null,
        PersistenceDataAssetPath: null,
        MetaDataAssetPayload: null);

    /// <summary><c>DA_UIMetaData_CharacterSkillOverencumberedStaminaRegen_OctTree</c>.</summary>
    public static SkillsOctoberBatchSixDefinition OverencumberedStaminaRegenOctTree { get; } = new(
        Name: "DA_UIMetaData_CharacterSkillOverencumberedStaminaRegen_OctTree",
        DataAssetPackage: "/Game/Pioneer/CharacterSkills/October/DA_UIMetaData_CharacterSkillOverencumberedStaminaRegen_OctTree",
        DisplayNameNamespace: "/Game/Pioneer/UI/Localization/ST_CharacterSkills.ST_CharacterSkills",
        DisplayNameKey: "ID_SKILL_TREE_ENCUMBEREDSTAMINAREGEN",
        DescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_CharacterAttributeDescriptions.ST_CharacterAttributeDescriptions",
        DescriptionKey: "ID_ATTRIBUTEDESC_ENCUMBEREDSTAMINAREGEN",
        IconPath: "/Game/Pioneer/UI/Assets/Icons/Progression/T_UI_CharProg_StubbornMule.T_UI_CharProg_StubbornMule",
        ModifierIconPath: null,
        PersistenceDataAssetPath: null,
        MetaDataAssetPayload: null);

    /// <summary><c>DA_UIMetaData_CharacterSkillNinjaRoll</c>.</summary>
    public static SkillsOctoberBatchSixDefinition NinjaRoll { get; } = new(
        Name: "DA_UIMetaData_CharacterSkillNinjaRoll",
        DataAssetPackage: "/Game/Pioneer/CharacterSkills/October/DA_UIMetaData_CharacterSkillNinjaRoll",
        DisplayNameNamespace: "/Game/Pioneer/UI/Localization/ST_CharacterSkills.ST_CharacterSkills",
        DisplayNameKey: "ID_SKILL_TITLE_NINJAROLL",
        DescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_CharacterAttributeDescriptions.ST_CharacterAttributeDescriptions",
        DescriptionKey: "ID_ATTRIBUTEDESC_NINJAROLL",
        IconPath: "/Game/Pioneer/UI/Assets/Icons/Progression/T_UI_CharProg_NinjaRoll.T_UI_CharProg_NinjaRoll",
        ModifierIconPath: null,
        PersistenceDataAssetPath: null,
        MetaDataAssetPayload: null);

    /// <summary><c>DA_UIMetaData_CharacterSkillNaturalAdrenalineShot</c>.</summary>
    public static SkillsOctoberBatchSixDefinition NaturalAdrenalineShot { get; } = new(
        Name: "DA_UIMetaData_CharacterSkillNaturalAdrenalineShot",
        DataAssetPackage: "/Game/Pioneer/CharacterSkills/October/DA_UIMetaData_CharacterSkillNaturalAdrenalineShot",
        DisplayNameNamespace: "/Game/Pioneer/UI/Localization/ST_CharacterSkills.ST_CharacterSkills",
        DisplayNameKey: "ID_SKILL_TITLE_NATURALADRENALINE",
        DescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_CharacterAttributeDescriptions.ST_CharacterAttributeDescriptions",
        DescriptionKey: "ID_ATTRIBUTEDESC_NATURALADRENALINE",
        IconPath: "/Game/Pioneer/UI/Assets/Icons/Progression/T_UI_CharProg_ExpertScavenging.T_UI_CharProg_ExpertScavenging",
        ModifierIconPath: null,
        PersistenceDataAssetPath: null,
        MetaDataAssetPayload: null);

    /// <summary><c>DA_UIMetaData_CharacterSkillMineDisarm_OctTree</c>.</summary>
    public static SkillsOctoberBatchSixDefinition MineDisarmOctTree { get; } = new(
        Name: "DA_UIMetaData_CharacterSkillMineDisarm_OctTree",
        DataAssetPackage: "/Game/Pioneer/CharacterSkills/October/DA_UIMetaData_CharacterSkillMineDisarm_OctTree",
        DisplayNameNamespace: "/Game/Pioneer/UI/Localization/ST_CharacterSkills.ST_CharacterSkills",
        DisplayNameKey: "ID_SKILL_TITLE_MINEDISARM",
        DescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_CharacterAttributeDescriptions.ST_CharacterAttributeDescriptions",
        DescriptionKey: "ID_ATTRIBUTEDESC_MINEDISARM",
        IconPath: "/Game/Pioneer/UI/Assets/ItemCategories/T_UI_Utility_Mine.T_UI_Utility_Mine",
        ModifierIconPath: null,
        PersistenceDataAssetPath: null,
        MetaDataAssetPayload: null);

    /// <summary><c>DA_UIMetaData_CharacterSkillMeleeStaminaCost_OctTree</c>.</summary>
    public static SkillsOctoberBatchSixDefinition MeleeStaminaCostOctTree { get; } = new(
        Name: "DA_UIMetaData_CharacterSkillMeleeStaminaCost_OctTree",
        DataAssetPackage: "/Game/Pioneer/CharacterSkills/October/DA_UIMetaData_CharacterSkillMeleeStaminaCost_OctTree",
        DisplayNameNamespace: "/Game/Pioneer/UI/Localization/ST_CharacterSkills.ST_CharacterSkills",
        DisplayNameKey: "ID_SKILL_TITLE_MELEESTAMINACOST",
        DescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_CharacterAttributeDescriptions.ST_CharacterAttributeDescriptions",
        DescriptionKey: "ID_ATTRIBUTEDESC_MELEESTAMINACOST",
        IconPath: "/Game/Pioneer/UI/Assets/Icons/Progression/T_UI_CharProg_EffortlessSwing.T_UI_CharProg_EffortlessSwing",
        ModifierIconPath: "/Game/Pioneer/UI/Assets/CharacterProgression/T_UI_CharProg_Decrease.T_UI_CharProg_Decrease",
        PersistenceDataAssetPath: null,
        MetaDataAssetPayload: null);

    /// <summary><c>DA_UIMetaData_CharacterSkillMeleeDamageToDrones_OctTree</c>.</summary>
    public static SkillsOctoberBatchSixDefinition MeleeDamageToDronesOctTree { get; } = new(
        Name: "DA_UIMetaData_CharacterSkillMeleeDamageToDrones_OctTree",
        DataAssetPackage: "/Game/Pioneer/CharacterSkills/October/DA_UIMetaData_CharacterSkillMeleeDamageToDrones_OctTree",
        DisplayNameNamespace: "/Game/Pioneer/UI/Localization/ST_CharacterSkills.ST_CharacterSkills",
        DisplayNameKey: "ID_SKILL_TREE_DRONEMELEEDAMAGE",
        DescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_CharacterAttributeDescriptions.ST_CharacterAttributeDescriptions",
        DescriptionKey: "ID_ATTRIBUTEDESC_DRONEMELEEDAMAGE",
        IconPath: "/Game/Pioneer/UI/Assets/Icons/Progression/T_UI_CharProg_SkyClearingSwing.T_UI_CharProg_SkyClearingSwing",
        ModifierIconPath: "/Game/Pioneer/UI/Assets/CharacterProgression/T_UI_CharProg_Increase.T_UI_CharProg_Increase",
        PersistenceDataAssetPath: null,
        MetaDataAssetPayload: null);

    /// <summary><c>DA_UIMetaData_CharacterSkillMaxStamina_OctTree</c>.</summary>
    public static SkillsOctoberBatchSixDefinition MaxStaminaOctTree { get; } = new(
        Name: "DA_UIMetaData_CharacterSkillMaxStamina_OctTree",
        DataAssetPackage: "/Game/Pioneer/CharacterSkills/October/DA_UIMetaData_CharacterSkillMaxStamina_OctTree",
        DisplayNameNamespace: "/Game/Pioneer/UI/Localization/ST_CharacterSkills.ST_CharacterSkills",
        DisplayNameKey: "ID_SKILL_TITLE_MAXSTAMINA",
        DescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_CharacterAttributeDescriptions.ST_CharacterAttributeDescriptions",
        DescriptionKey: "ID_ATTRIBUTEDESC_MAXSTAMINA",
        IconPath: "/Game/Pioneer/UI/Assets/Icons/Progression/T_UI_CharProg_Lungs.T_UI_CharProg_Lungs",
        ModifierIconPath: "/Game/Pioneer/UI/Assets/CharacterProgression/T_UI_CharProg_Increase.T_UI_CharProg_Increase",
        PersistenceDataAssetPath: null,
        MetaDataAssetPayload: null);

    /// <summary><c>DA_UIMetaData_CharacterSkillLootRevealSpeed_OctTree</c>.</summary>
    public static SkillsOctoberBatchSixDefinition LootRevealSpeedOctTree { get; } = new(
        Name: "DA_UIMetaData_CharacterSkillLootRevealSpeed_OctTree",
        DataAssetPackage: "/Game/Pioneer/CharacterSkills/October/DA_UIMetaData_CharacterSkillLootRevealSpeed_OctTree",
        DisplayNameNamespace: "/Game/Pioneer/UI/Localization/ST_CharacterSkills.ST_CharacterSkills",
        DisplayNameKey: "ID_SKILL_TITLE_LOOTREVEALSPEED",
        DescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_CharacterAttributeDescriptions.ST_CharacterAttributeDescriptions",
        DescriptionKey: "ID_ATTRIBUTEDESC_LOOTREVEALSPEED",
        IconPath: "/Game/Pioneer/UI/Assets/Icons/Progression/T_UI_CharProg_LootersInstinct.T_UI_CharProg_LootersInstinct",
        ModifierIconPath: "/Game/Pioneer/UI/Assets/CharacterProgression/T_UI_CharProg_Increase.T_UI_CharProg_Increase",
        PersistenceDataAssetPath: null,
        MetaDataAssetPayload: null);

    /// <summary>All twenty-five extracted October character skill UI metadata definitions in batch 6.</summary>
    public static ImmutableArray<SkillsOctoberBatchSixDefinition> All { get; } = [
        WallLeapDistanceOctTree,
        WallClimb,
        WalkingStaminaRegenOctTree,
        VaultSpringOctTree,
        UnlockFieldCraftOctTree,
        TraversalStaminaCostOctTree,
        SuperFieldCrafting,
        StaminaFreeVaultOctTree,
        SprintBoostDuration,
        SlideFrictionOctTree,
        ScrambleStateDuration,
        RunForrest,
        ReducedWeaponEncumbranceOctTree,
        ReducedLootingNoiseOctTree,
        ReducedDbnoDamageOctTree,
        RecoveryRollWindowOctTree,
        RecoveryRollHeightOctTree,
        OverencumberedStaminaRegenOctTree,
        NinjaRoll,
        NaturalAdrenalineShot,
        MineDisarmOctTree,
        MeleeStaminaCostOctTree,
        MeleeDamageToDronesOctTree,
        MaxStaminaOctTree,
        LootRevealSpeedOctTree,
    ];
}
