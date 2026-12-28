using System.Collections.Immutable;

namespace Ares.Structs.Game.Skills;

/// <summary>String-table reference extracted from a character skill UI metadata asset.</summary>
/// <param name="Namespace">String table namespace path.</param>
/// <param name="Key">String table entry key.</param>
public sealed record SkillOctoberBatch5StringTableEntry(
    string Namespace,
    string Key);

/// <summary>Verified cooked properties for a <c>DA_Persistence_CharacterSkill*</c> asset in batch 5.</summary>
public sealed record SkillOctoberBatch5PersistenceEntry(
    string AssetName,
    string DataAssetPackage,
    string ExportPath,
    int SerialSize,
    string IdentifierTag,
    int AssetId);

/// <summary>
/// Verified cooked properties for a <c>DA_UIMetaData_CharacterSkill*</c> asset in batch 5.
/// Absent fields, unresolved import paths, and undecoded <c>UIMetaDataAsset</c> wrapper payloads remain explicitly <see langword="null"/>.
/// </summary>
public sealed record SkillOctoberBatch5MetaDataEntry(
    string AssetName,
    string DataAssetPackage,
    string ExportPath,
    string WrapperExportPath,
    int SerialSize,
    int WrapperSerialSize,
    int PersistenceDataAssetImportIndex,
    string? PersistenceDataAssetPath,
    SkillOctoberBatch5StringTableEntry DisplayName,
    SkillOctoberBatch5StringTableEntry Description,
    string IconPath,
    string? ModifierIconPath,
    string WrapperSchemaStatus,
    string? WrapperProperties);

/// <summary>
/// Verified batch 5 catalog of 25 extracted <c>DA_*</c> assets under <c>/Game/Pioneer/CharacterSkills/October/</c>
/// from <c>next-batch-skills-october-5.json</c> (Arc Raiders 2.3.0, UE 5.7.4, CL1438640):
/// 7 <c>DA_Persistence_*</c> entries and 18 <c>DA_UIMetaData_*</c> entries.
/// </summary>
public static class SkillsOctoberBatch5Catalog
{
    private const string SkillTitleLocNs = "/Game/Pioneer/UI/Localization/ST_CharacterSkills.ST_CharacterSkills";
    private const string SkillDescLocNs = "/Game/Pioneer/UI/Localization/ST_CharacterAttributeDescriptions.ST_CharacterAttributeDescriptions";
    private const string WrapperError = "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset";
    private const string DecreaseIcon = "/Game/Pioneer/UI/Assets/CharacterProgression/T_UI_CharProg_Decrease.T_UI_CharProg_Decrease";
    private const string IncreaseIcon = "/Game/Pioneer/UI/Assets/CharacterProgression/T_UI_CharProg_Increase.T_UI_CharProg_Increase";
    private const string TimeRechargeIcon = "/Game/Pioneer/UI/Assets/CharacterProgression/T_UI_CharProg_TimeRecharge.T_UI_CharProg_TimeRecharge";

    /// <summary><c>DA_Persistence_CharacterSkillReducedLootingNoise_OctTree</c>.</summary>
    public static SkillOctoberBatch5PersistenceEntry ReducedLootingNoisePersistence { get; } = new(
        "DA_Persistence_CharacterSkillReducedLootingNoise_OctTree",
        "/Game/Pioneer/CharacterSkills/October/DA_Persistence_CharacterSkillReducedLootingNoise_OctTree",
        "/Game/Pioneer/CharacterSkills/October/DA_Persistence_CharacterSkillReducedLootingNoise_OctTree.DA_Persistence_CharacterSkillReducedLootingNoise_OctTree",
        24,
        "Online.Skills.OctTree.ReducedLootingNoise",
        737221938);

    /// <summary><c>DA_Persistence_CharacterSkillReducedWeaponEncumbrance_OctTree</c>.</summary>
    public static SkillOctoberBatch5PersistenceEntry ReducedWeaponEncumbrancePersistence { get; } = new(
        "DA_Persistence_CharacterSkillReducedWeaponEncumbrance_OctTree",
        "/Game/Pioneer/CharacterSkills/October/DA_Persistence_CharacterSkillReducedWeaponEncumbrance_OctTree",
        "/Game/Pioneer/CharacterSkills/October/DA_Persistence_CharacterSkillReducedWeaponEncumbrance_OctTree.DA_Persistence_CharacterSkillReducedWeaponEncumbrance_OctTree",
        24,
        "Online.Skills.OctTree.ReducedWeaponEncumbrance",
        -991373569);

    /// <summary><c>DA_Persistence_CharacterSkillRunForrest</c>.</summary>
    public static SkillOctoberBatch5PersistenceEntry RunForrestPersistence { get; } = new(
        "DA_Persistence_CharacterSkillRunForrest",
        "/Game/Pioneer/CharacterSkills/October/DA_Persistence_CharacterSkillRunForrest",
        "/Game/Pioneer/CharacterSkills/October/DA_Persistence_CharacterSkillRunForrest.DA_Persistence_CharacterSkillRunForrest",
        24,
        "Online.Skills.OctTree.RunForrest",
        208146720);

    /// <summary><c>DA_Persistence_CharacterSkillScrambleStateDuration</c>.</summary>
    public static SkillOctoberBatch5PersistenceEntry ScrambleStateDurationPersistence { get; } = new(
        "DA_Persistence_CharacterSkillScrambleStateDuration",
        "/Game/Pioneer/CharacterSkills/October/DA_Persistence_CharacterSkillScrambleStateDuration",
        "/Game/Pioneer/CharacterSkills/October/DA_Persistence_CharacterSkillScrambleStateDuration.DA_Persistence_CharacterSkillScrambleStateDuration",
        24,
        "Online.Skills.ScrambleStateDuration",
        2071182494);

    /// <summary><c>DA_Persistence_CharacterSkillSlideFriction_OctTree</c>.</summary>
    public static SkillOctoberBatch5PersistenceEntry SlideFrictionPersistence { get; } = new(
        "DA_Persistence_CharacterSkillSlideFriction_OctTree",
        "/Game/Pioneer/CharacterSkills/October/DA_Persistence_CharacterSkillSlideFriction_OctTree",
        "/Game/Pioneer/CharacterSkills/October/DA_Persistence_CharacterSkillSlideFriction_OctTree.DA_Persistence_CharacterSkillSlideFriction_OctTree",
        24,
        "Online.Skills.OctTree.SlideFriction",
        -668164034);

    /// <summary><c>DA_Persistence_CharacterSkillSprintBoostDuration</c>.</summary>
    public static SkillOctoberBatch5PersistenceEntry SprintBoostDurationPersistence { get; } = new(
        "DA_Persistence_CharacterSkillSprintBoostDuration",
        "/Game/Pioneer/CharacterSkills/October/DA_Persistence_CharacterSkillSprintBoostDuration",
        "/Game/Pioneer/CharacterSkills/October/DA_Persistence_CharacterSkillSprintBoostDuration.DA_Persistence_CharacterSkillSprintBoostDuration",
        24,
        "Online.Skills.SprintBoostDuration",
        332526965);

    /// <summary><c>DA_Persistence_CharacterSkillStaminaFreeVault_OctTree</c>.</summary>
    public static SkillOctoberBatch5PersistenceEntry StaminaFreeVaultPersistence { get; } = new(
        "DA_Persistence_CharacterSkillStaminaFreeVault_OctTree",
        "/Game/Pioneer/CharacterSkills/October/DA_Persistence_CharacterSkillStaminaFreeVault_OctTree",
        "/Game/Pioneer/CharacterSkills/October/DA_Persistence_CharacterSkillStaminaFreeVault_OctTree.DA_Persistence_CharacterSkillStaminaFreeVault_OctTree",
        24,
        "Online.Skills.OctTree.StaminaFreeVault",
        469110400);

    /// <summary>All 7 <c>DA_Persistence_CharacterSkill*</c> assets in batch 5.</summary>
    public static ImmutableArray<SkillOctoberBatch5PersistenceEntry> AllPersistence { get; } =
    [
        ReducedLootingNoisePersistence,
        ReducedWeaponEncumbrancePersistence,
        RunForrestPersistence,
        ScrambleStateDurationPersistence,
        SlideFrictionPersistence,
        SprintBoostDurationPersistence,
        StaminaFreeVaultPersistence,
    ];

    /// <summary><c>DA_UIMetaData_CharacterSkillArmorBreakFreeDodgeRoll_OctTree</c>.</summary>
    public static SkillOctoberBatch5MetaDataEntry ArmorBreakFreeDodgeRollMetaData { get; } = new(
        "DA_UIMetaData_CharacterSkillArmorBreakFreeDodgeRoll_OctTree",
        "/Game/Pioneer/CharacterSkills/October/DA_UIMetaData_CharacterSkillArmorBreakFreeDodgeRoll_OctTree",
        "/Game/Pioneer/CharacterSkills/October/DA_UIMetaData_CharacterSkillArmorBreakFreeDodgeRoll_OctTree.DA_UIMetaData_CharacterSkillArmorBreakFreeDodgeRoll_OctTree:UICharacterSkillMetaDataItem_0",
        "/Game/Pioneer/CharacterSkills/October/DA_UIMetaData_CharacterSkillArmorBreakFreeDodgeRoll_OctTree.DA_UIMetaData_CharacterSkillArmorBreakFreeDodgeRoll_OctTree",
        146,
        14,
        -9,
        null,
        new SkillOctoberBatch5StringTableEntry(SkillTitleLocNs, "ID_SKILL_TITLE_ARMORBREAKFREEDODGEROLL"),
        new SkillOctoberBatch5StringTableEntry(SkillDescLocNs, "ID_ATTRIBUTEDESC_ARMORBREAKFREEDODGEROLL"),
        "/Game/Pioneer/UI/Assets/Icons/Progression/T_UI_CharProg_UnburdenRoll.T_UI_CharProg_UnburdenRoll",
        null,
        WrapperError,
        null);

    /// <summary><c>DA_UIMetaData_CharacterSkillArmorSpeedCompensation_OctTree</c>.</summary>
    public static SkillOctoberBatch5MetaDataEntry ArmorSpeedCompensationMetaData { get; } = new(
        "DA_UIMetaData_CharacterSkillArmorSpeedCompensation_OctTree",
        "/Game/Pioneer/CharacterSkills/October/DA_UIMetaData_CharacterSkillArmorSpeedCompensation_OctTree",
        "/Game/Pioneer/CharacterSkills/October/DA_UIMetaData_CharacterSkillArmorSpeedCompensation_OctTree.DA_UIMetaData_CharacterSkillArmorSpeedCompensation_OctTree:UICharacterSkillMetaDataItem_0",
        "/Game/Pioneer/CharacterSkills/October/DA_UIMetaData_CharacterSkillArmorSpeedCompensation_OctTree.DA_UIMetaData_CharacterSkillArmorSpeedCompensation_OctTree",
        155,
        14,
        -9,
        null,
        new SkillOctoberBatch5StringTableEntry(SkillTitleLocNs, "ID_SKILL_TITLE_ARMORSPEEDPENALITY"),
        new SkillOctoberBatch5StringTableEntry(SkillDescLocNs, "ID_ATTRIBUTEDESC_ARMORSPEEDPENALTY"),
        "/Game/Pioneer/UI/Assets/Icons/Progression/T_UI_CharProg_UsedToTheWeight.T_UI_CharProg_UsedToTheWeight",
        DecreaseIcon,
        WrapperError,
        null);

    /// <summary><c>DA_UIMetaData_CharacterSkillBonusFieldCraftRecipes_OctTree</c>.</summary>
    public static SkillOctoberBatch5MetaDataEntry BonusFieldCraftRecipesMetaData { get; } = new(
        "DA_UIMetaData_CharacterSkillBonusFieldCraftRecipes_OctTree",
        "/Game/Pioneer/CharacterSkills/October/DA_UIMetaData_CharacterSkillBonusFieldCraftRecipes_OctTree",
        "/Game/Pioneer/CharacterSkills/October/DA_UIMetaData_CharacterSkillBonusFieldCraftRecipes_OctTree.DA_UIMetaData_CharacterSkillBonusFieldCraftRecipes_OctTree:UICharacterSkillMetaDataItem_0",
        "/Game/Pioneer/CharacterSkills/October/DA_UIMetaData_CharacterSkillBonusFieldCraftRecipes_OctTree.DA_UIMetaData_CharacterSkillBonusFieldCraftRecipes_OctTree",
        142,
        14,
        -9,
        null,
        new SkillOctoberBatch5StringTableEntry(SkillTitleLocNs, "ID_SKILL_TITLE_MOREFIELDCRAFTRECIPES"),
        new SkillOctoberBatch5StringTableEntry(SkillDescLocNs, "ID_ATTRIBUTEDESC_MOREFIELDCRAFTRECIPES"),
        "/Game/Pioneer/UI/Assets/Icons/Progression/T_UI_CharProg_InroundCraftMore.T_UI_CharProg_InroundCraftMore",
        null,
        WrapperError,
        null);

    /// <summary><c>DA_UIMetaData_CharacterSkillBreachGift_OctTree</c>.</summary>
    public static SkillOctoberBatch5MetaDataEntry BreachGiftMetaData { get; } = new(
        "DA_UIMetaData_CharacterSkillBreachGift_OctTree",
        "/Game/Pioneer/CharacterSkills/October/DA_UIMetaData_CharacterSkillBreachGift_OctTree",
        "/Game/Pioneer/CharacterSkills/October/DA_UIMetaData_CharacterSkillBreachGift_OctTree.DA_UIMetaData_CharacterSkillBreachGift_OctTree:UICharacterSkillMetaDataItem_0",
        "/Game/Pioneer/CharacterSkills/October/DA_UIMetaData_CharacterSkillBreachGift_OctTree.DA_UIMetaData_CharacterSkillBreachGift_OctTree",
        120,
        14,
        -9,
        null,
        new SkillOctoberBatch5StringTableEntry(SkillTitleLocNs, "ID_SKILL_TITLE_BREACHGIFT"),
        new SkillOctoberBatch5StringTableEntry(SkillDescLocNs, "ID_ATTRIBUTEDESC_BREACHGIFT"),
        "/Game/Pioneer/UI/Assets/Icons/Progression/T_UI_CharProg_ALittleExtra.T_UI_CharProg_ALittleExtra",
        null,
        WrapperError,
        null);

    /// <summary><c>DA_UIMetaData_CharacterSkillBreachSpeed_OctTree</c>.</summary>
    public static SkillOctoberBatch5MetaDataEntry BreachSpeedMetaData { get; } = new(
        "DA_UIMetaData_CharacterSkillBreachSpeed_OctTree",
        "/Game/Pioneer/CharacterSkills/October/DA_UIMetaData_CharacterSkillBreachSpeed_OctTree",
        "/Game/Pioneer/CharacterSkills/October/DA_UIMetaData_CharacterSkillBreachSpeed_OctTree.DA_UIMetaData_CharacterSkillBreachSpeed_OctTree:UICharacterSkillMetaDataItem_0",
        "/Game/Pioneer/CharacterSkills/October/DA_UIMetaData_CharacterSkillBreachSpeed_OctTree.DA_UIMetaData_CharacterSkillBreachSpeed_OctTree",
        142,
        14,
        -9,
        null,
        new SkillOctoberBatch5StringTableEntry(SkillTitleLocNs, "ID_SKILL_TITLE_BREACHSPEED"),
        new SkillOctoberBatch5StringTableEntry(SkillDescLocNs, "ID_ATTRIBUTEDESC_BREACHSPEED"),
        "/Game/Pioneer/UI/Assets/Icons/Progression/T_UI_CharProg_ProficientPryer.T_UI_CharProg_ProficientPryer",
        TimeRechargeIcon,
        WrapperError,
        null);

    /// <summary><c>DA_UIMetaData_CharacterSkillBreachVolume_OctTree</c>.</summary>
    public static SkillOctoberBatch5MetaDataEntry BreachVolumeMetaData { get; } = new(
        "DA_UIMetaData_CharacterSkillBreachVolume_OctTree",
        "/Game/Pioneer/CharacterSkills/October/DA_UIMetaData_CharacterSkillBreachVolume_OctTree",
        "/Game/Pioneer/CharacterSkills/October/DA_UIMetaData_CharacterSkillBreachVolume_OctTree.DA_UIMetaData_CharacterSkillBreachVolume_OctTree:UICharacterSkillMetaDataItem_0",
        "/Game/Pioneer/CharacterSkills/October/DA_UIMetaData_CharacterSkillBreachVolume_OctTree.DA_UIMetaData_CharacterSkillBreachVolume_OctTree",
        144,
        14,
        -9,
        null,
        new SkillOctoberBatch5StringTableEntry(SkillTitleLocNs, "ID_SKILL_TITLE_BREACHVOLUME"),
        new SkillOctoberBatch5StringTableEntry(SkillDescLocNs, "ID_ATTRIBUTEDESC_BREACHVOLUME"),
        "/Game/Pioneer/UI/Assets/Icons/Progression/T_UI_CharProg_GentlePressure.T_UI_CharProg_GentlePressure",
        DecreaseIcon,
        WrapperError,
        null);

    /// <summary><c>DA_UIMetaData_CharacterSkillCarryWeightIncrease_OctTree</c>.</summary>
    public static SkillOctoberBatch5MetaDataEntry CarryWeightIncreaseMetaData { get; } = new(
        "DA_UIMetaData_CharacterSkillCarryWeightIncrease_OctTree",
        "/Game/Pioneer/CharacterSkills/October/DA_UIMetaData_CharacterSkillCarryWeightIncrease_OctTree",
        "/Game/Pioneer/CharacterSkills/October/DA_UIMetaData_CharacterSkillCarryWeightIncrease_OctTree.DA_UIMetaData_CharacterSkillCarryWeightIncrease_OctTree:UICharacterSkillMetaDataItem_0",
        "/Game/Pioneer/CharacterSkills/October/DA_UIMetaData_CharacterSkillCarryWeightIncrease_OctTree.DA_UIMetaData_CharacterSkillCarryWeightIncrease_OctTree",
        148,
        14,
        -9,
        null,
        new SkillOctoberBatch5StringTableEntry(SkillTitleLocNs, "ID_SKILL_TITLE_MAXCARRYWEIGHT"),
        new SkillOctoberBatch5StringTableEntry(SkillDescLocNs, "ID_ATTRIBUTEDESC_MAXCARRYWEIGHT"),
        "/Game/Pioneer/UI/Assets/Icons/Progression/T_UI_CharProg_BroadShoulders.T_UI_CharProg_BroadShoulders",
        DecreaseIcon,
        WrapperError,
        null);

    /// <summary><c>DA_UIMetaData_CharacterSkillCarryableVaulting</c>.</summary>
    public static SkillOctoberBatch5MetaDataEntry CarryableVaultingMetaData { get; } = new(
        "DA_UIMetaData_CharacterSkillCarryableVaulting",
        "/Game/Pioneer/CharacterSkills/October/DA_UIMetaData_CharacterSkillCarryableVaulting",
        "/Game/Pioneer/CharacterSkills/October/DA_UIMetaData_CharacterSkillCarryableVaulting.DA_UIMetaData_CharacterSkillCarryableVaulting:UICharacterSkillMetaDataItem_0",
        "/Game/Pioneer/CharacterSkills/October/DA_UIMetaData_CharacterSkillCarryableVaulting.DA_UIMetaData_CharacterSkillCarryableVaulting",
        134,
        14,
        -9,
        null,
        new SkillOctoberBatch5StringTableEntry(SkillTitleLocNs, "ID_SKILL_TITLE_CARRYABLEVAULTING"),
        new SkillOctoberBatch5StringTableEntry(SkillDescLocNs, "ID_ATTRIBUTEDESC_CARRYABLEVAULTING"),
        "/Game/Pioneer/UI/Assets/Icons/Progression/T_UI_CharProg_CarryableVaulting.T_UI_CharProg_CarryableVaulting",
        null,
        WrapperError,
        null);

    /// <summary><c>DA_UIMetaData_CharacterSkillClimbSpeed_OctTree</c>.</summary>
    public static SkillOctoberBatch5MetaDataEntry ClimbSpeedMetaData { get; } = new(
        "DA_UIMetaData_CharacterSkillClimbSpeed_OctTree",
        "/Game/Pioneer/CharacterSkills/October/DA_UIMetaData_CharacterSkillClimbSpeed_OctTree",
        "/Game/Pioneer/CharacterSkills/October/DA_UIMetaData_CharacterSkillClimbSpeed_OctTree.DA_UIMetaData_CharacterSkillClimbSpeed_OctTree:UICharacterSkillMetaDataItem_0",
        "/Game/Pioneer/CharacterSkills/October/DA_UIMetaData_CharacterSkillClimbSpeed_OctTree.DA_UIMetaData_CharacterSkillClimbSpeed_OctTree",
        140,
        14,
        -9,
        null,
        new SkillOctoberBatch5StringTableEntry(SkillTitleLocNs, "ID_SKILL_TITLE_CLIMBSPEED"),
        new SkillOctoberBatch5StringTableEntry(SkillDescLocNs, "ID_ATTRIBUTEDESC_CLIMBSPEED"),
        "/Game/Pioneer/UI/Assets/CharacterProgression/T_UI_CharProg_Climb.T_UI_CharProg_Climb",
        IncreaseIcon,
        WrapperError,
        null);

    /// <summary><c>DA_UIMetaData_CharacterSkillCrouchSpeed_OctTree</c>.</summary>
    public static SkillOctoberBatch5MetaDataEntry CrouchSpeedMetaData { get; } = new(
        "DA_UIMetaData_CharacterSkillCrouchSpeed_OctTree",
        "/Game/Pioneer/CharacterSkills/October/DA_UIMetaData_CharacterSkillCrouchSpeed_OctTree",
        "/Game/Pioneer/CharacterSkills/October/DA_UIMetaData_CharacterSkillCrouchSpeed_OctTree.DA_UIMetaData_CharacterSkillCrouchSpeed_OctTree:UICharacterSkillMetaDataItem_0",
        "/Game/Pioneer/CharacterSkills/October/DA_UIMetaData_CharacterSkillCrouchSpeed_OctTree.DA_UIMetaData_CharacterSkillCrouchSpeed_OctTree",
        142,
        14,
        -9,
        null,
        new SkillOctoberBatch5StringTableEntry(SkillTitleLocNs, "ID_SKILL_TITLE_CROUCHSPEED"),
        new SkillOctoberBatch5StringTableEntry(SkillDescLocNs, "ID_ATTRIBUTEDESC_CROUCHSPEED"),
        "/Game/Pioneer/UI/Assets/CharacterProgression/T_UI_CharProg_Crouch.T_UI_CharProg_Crouch",
        IncreaseIcon,
        WrapperError,
        null);

    /// <summary><c>DA_UIMetaData_CharacterSkillCrouchedStaminaRegen_OctTree</c>.</summary>
    public static SkillOctoberBatch5MetaDataEntry CrouchedStaminaRegenMetaData { get; } = new(
        "DA_UIMetaData_CharacterSkillCrouchedStaminaRegen_OctTree",
        "/Game/Pioneer/CharacterSkills/October/DA_UIMetaData_CharacterSkillCrouchedStaminaRegen_OctTree",
        "/Game/Pioneer/CharacterSkills/October/DA_UIMetaData_CharacterSkillCrouchedStaminaRegen_OctTree.DA_UIMetaData_CharacterSkillCrouchedStaminaRegen_OctTree:UICharacterSkillMetaDataItem_0",
        "/Game/Pioneer/CharacterSkills/October/DA_UIMetaData_CharacterSkillCrouchedStaminaRegen_OctTree.DA_UIMetaData_CharacterSkillCrouchedStaminaRegen_OctTree",
        160,
        14,
        -9,
        null,
        new SkillOctoberBatch5StringTableEntry(SkillTitleLocNs, "ID_SKILL_TITLE_CROUCHEDSTAMINAREGEN"),
        new SkillOctoberBatch5StringTableEntry(SkillDescLocNs, "ID_ATTRIBUTEDESC_CROUCHEDSTAMINAREGEN"),
        "/Game/Pioneer/UI/Assets/Icons/Progression/T_UI_CharProg_CrouchStamina.T_UI_CharProg_CrouchStamina",
        IncreaseIcon,
        WrapperError,
        null);

    /// <summary><c>DA_UIMetaData_CharacterSkillDBNOBleedRate_OctTree</c>.</summary>
    public static SkillOctoberBatch5MetaDataEntry DbnoBleedRateMetaData { get; } = new(
        "DA_UIMetaData_CharacterSkillDBNOBleedRate_OctTree",
        "/Game/Pioneer/CharacterSkills/October/DA_UIMetaData_CharacterSkillDBNOBleedRate_OctTree",
        "/Game/Pioneer/CharacterSkills/October/DA_UIMetaData_CharacterSkillDBNOBleedRate_OctTree.DA_UIMetaData_CharacterSkillDBNOBleedRate_OctTree:UICharacterSkillMetaDataItem_0",
        "/Game/Pioneer/CharacterSkills/October/DA_UIMetaData_CharacterSkillDBNOBleedRate_OctTree.DA_UIMetaData_CharacterSkillDBNOBleedRate_OctTree",
        146,
        14,
        -9,
        null,
        new SkillOctoberBatch5StringTableEntry(SkillTitleLocNs, "ID_SKILL_TITLE_DBNOBLEEDTIME"),
        new SkillOctoberBatch5StringTableEntry(SkillDescLocNs, "ID_ATTRIBUTEDESC_DBNOBLEEDTIME"),
        "/Game/Pioneer/UI/Assets/Icons/Progression/T_UI_CharProg_DownButDetermined.T_UI_CharProg_DownButDetermined",
        IncreaseIcon,
        WrapperError,
        null);

    /// <summary><c>DA_UIMetaData_CharacterSkillDBNOMovementSpeed_OctTree</c>.</summary>
    public static SkillOctoberBatch5MetaDataEntry DbnoMovementSpeedMetaData { get; } = new(
        "DA_UIMetaData_CharacterSkillDBNOMovementSpeed_OctTree",
        "/Game/Pioneer/CharacterSkills/October/DA_UIMetaData_CharacterSkillDBNOMovementSpeed_OctTree",
        "/Game/Pioneer/CharacterSkills/October/DA_UIMetaData_CharacterSkillDBNOMovementSpeed_OctTree.DA_UIMetaData_CharacterSkillDBNOMovementSpeed_OctTree:UICharacterSkillMetaDataItem_0",
        "/Game/Pioneer/CharacterSkills/October/DA_UIMetaData_CharacterSkillDBNOMovementSpeed_OctTree.DA_UIMetaData_CharacterSkillDBNOMovementSpeed_OctTree",
        126,
        14,
        -9,
        null,
        new SkillOctoberBatch5StringTableEntry(SkillTitleLocNs, "ID_SKILL_TITLE_DBNOMOVESPEED"),
        new SkillOctoberBatch5StringTableEntry(SkillDescLocNs, "ID_ATTRIBUTEDESC_DBNOMOVESPEED"),
        "/Game/Pioneer/UI/Assets/Icons/T_UI_EoR_DBNO.T_UI_EoR_DBNO",
        null,
        WrapperError,
        null);

    /// <summary><c>DA_UIMetaData_CharacterSkillDamageStaminaBoost_OctTree</c>.</summary>
    public static SkillOctoberBatch5MetaDataEntry DamageStaminaBoostMetaData { get; } = new(
        "DA_UIMetaData_CharacterSkillDamageStaminaBoost_OctTree",
        "/Game/Pioneer/CharacterSkills/October/DA_UIMetaData_CharacterSkillDamageStaminaBoost_OctTree",
        "/Game/Pioneer/CharacterSkills/October/DA_UIMetaData_CharacterSkillDamageStaminaBoost_OctTree.DA_UIMetaData_CharacterSkillDamageStaminaBoost_OctTree:UICharacterSkillMetaDataItem_0",
        "/Game/Pioneer/CharacterSkills/October/DA_UIMetaData_CharacterSkillDamageStaminaBoost_OctTree.DA_UIMetaData_CharacterSkillDamageStaminaBoost_OctTree",
        156,
        14,
        -9,
        null,
        new SkillOctoberBatch5StringTableEntry(SkillTitleLocNs, "ID_SKILL_TITLE_DAMAGESTAMINABOOST"),
        new SkillOctoberBatch5StringTableEntry(SkillDescLocNs, "ID_ATTRIBUTEDESC_DAMAGESTAMINABOOST"),
        "/Game/Pioneer/UI/Assets/Icons/Progression/T_UI_CharProg_FightOrFlight.T_UI_CharProg_FightOrFlight",
        IncreaseIcon,
        WrapperError,
        null);

    /// <summary><c>DA_UIMetaData_CharacterSkillDisableExhaustedVault_OctTree</c>.</summary>
    public static SkillOctoberBatch5MetaDataEntry DisableExhaustedVaultMetaData { get; } = new(
        "DA_UIMetaData_CharacterSkillDisableExhaustedVault_OctTree",
        "/Game/Pioneer/CharacterSkills/October/DA_UIMetaData_CharacterSkillDisableExhaustedVault_OctTree",
        "/Game/Pioneer/CharacterSkills/October/DA_UIMetaData_CharacterSkillDisableExhaustedVault_OctTree.DA_UIMetaData_CharacterSkillDisableExhaustedVault_OctTree:UICharacterSkillMetaDataItem_0",
        "/Game/Pioneer/CharacterSkills/October/DA_UIMetaData_CharacterSkillDisableExhaustedVault_OctTree.DA_UIMetaData_CharacterSkillDisableExhaustedVault_OctTree",
        144,
        14,
        -9,
        null,
        new SkillOctoberBatch5StringTableEntry(SkillTitleLocNs, "ID_SKILL_TITLE_DISABLEEXHAUSTEDVAULTS"),
        new SkillOctoberBatch5StringTableEntry(SkillDescLocNs, "ID_ATTRIBUTEDESC_DISABLEEXHAUSTEDVAULTS"),
        "/Game/Pioneer/UI/Assets/Icons/Progression/T_UI_CharProg_VigorousVaulter.T_UI_CharProg_VigorousVaulter",
        null,
        WrapperError,
        null);

    /// <summary><c>DA_UIMetaData_CharacterSkillDodgeRollStaminaCost_OctTree</c>.</summary>
    public static SkillOctoberBatch5MetaDataEntry DodgeRollStaminaCostMetaData { get; } = new(
        "DA_UIMetaData_CharacterSkillDodgeRollStaminaCost_OctTree",
        "/Game/Pioneer/CharacterSkills/October/DA_UIMetaData_CharacterSkillDodgeRollStaminaCost_OctTree",
        "/Game/Pioneer/CharacterSkills/October/DA_UIMetaData_CharacterSkillDodgeRollStaminaCost_OctTree.DA_UIMetaData_CharacterSkillDodgeRollStaminaCost_OctTree:UICharacterSkillMetaDataItem_0",
        "/Game/Pioneer/CharacterSkills/October/DA_UIMetaData_CharacterSkillDodgeRollStaminaCost_OctTree.DA_UIMetaData_CharacterSkillDodgeRollStaminaCost_OctTree",
        152,
        14,
        -9,
        null,
        new SkillOctoberBatch5StringTableEntry(SkillTitleLocNs, "ID_SKILL_TITLE_DODGEROLLSTAMINA"),
        new SkillOctoberBatch5StringTableEntry(SkillDescLocNs, "ID_ATTRIBUTEDESC_DODGEROLLSTAMINA"),
        "/Game/Pioneer/UI/Assets/Icons/Progression/T_UI_CharProg_EffortlessRoll.T_UI_CharProg_EffortlessRoll",
        DecreaseIcon,
        WrapperError,
        null);

    /// <summary><c>DA_UIMetaData_CharacterSkillDoubleLootReveal_OctTree</c>.</summary>
    public static SkillOctoberBatch5MetaDataEntry DoubleLootRevealMetaData { get; } = new(
        "DA_UIMetaData_CharacterSkillDoubleLootReveal_OctTree",
        "/Game/Pioneer/CharacterSkills/October/DA_UIMetaData_CharacterSkillDoubleLootReveal_OctTree",
        "/Game/Pioneer/CharacterSkills/October/DA_UIMetaData_CharacterSkillDoubleLootReveal_OctTree.DA_UIMetaData_CharacterSkillDoubleLootReveal_OctTree:UICharacterSkillMetaDataItem_0",
        "/Game/Pioneer/CharacterSkills/October/DA_UIMetaData_CharacterSkillDoubleLootReveal_OctTree.DA_UIMetaData_CharacterSkillDoubleLootReveal_OctTree",
        152,
        14,
        -9,
        null,
        new SkillOctoberBatch5StringTableEntry(SkillTitleLocNs, "ID_SKILL_TITLE_DOUBLELOOTREVEAL"),
        new SkillOctoberBatch5StringTableEntry(SkillDescLocNs, "ID_ATTRIBUTEDESC_DOUBLELOOTREVEAL"),
        "/Game/Pioneer/UI/Assets/Icons/Progression/T_UI_CharProg_LootersLuck.T_UI_CharProg_LootersLuck",
        IncreaseIcon,
        WrapperError,
        null);

    /// <summary><c>DA_UIMetaData_CharacterSkillEncumberedMoveSpeed</c>.</summary>
    public static SkillOctoberBatch5MetaDataEntry EncumberedMoveSpeedMetaData { get; } = new(
        "DA_UIMetaData_CharacterSkillEncumberedMoveSpeed",
        "/Game/Pioneer/CharacterSkills/October/DA_UIMetaData_CharacterSkillEncumberedMoveSpeed",
        "/Game/Pioneer/CharacterSkills/October/DA_UIMetaData_CharacterSkillEncumberedMoveSpeed.DA_UIMetaData_CharacterSkillEncumberedMoveSpeed:UICharacterSkillMetaDataItem_0",
        "/Game/Pioneer/CharacterSkills/October/DA_UIMetaData_CharacterSkillEncumberedMoveSpeed.DA_UIMetaData_CharacterSkillEncumberedMoveSpeed",
        166,
        14,
        -9,
        null,
        new SkillOctoberBatch5StringTableEntry(SkillTitleLocNs, "ID_SKILL_TITLE_OVERENCUMBEREDMOVESPEED"),
        new SkillOctoberBatch5StringTableEntry(SkillDescLocNs, "ID_ATTRIBUTEDESC_OVERENCUMBEREDMOVESPEED"),
        "/Game/Pioneer/UI/Assets/Icons/Progression/T_UI_CharProg_ReducedMovementSpeed.T_UI_CharProg_ReducedMovementSpeed",
        DecreaseIcon,
        WrapperError,
        null);

    /// <summary>All 18 <c>DA_UIMetaData_CharacterSkill*</c> assets in batch 5.</summary>
    public static ImmutableArray<SkillOctoberBatch5MetaDataEntry> AllMetaData { get; } =
    [
        ArmorBreakFreeDodgeRollMetaData,
        ArmorSpeedCompensationMetaData,
        BonusFieldCraftRecipesMetaData,
        BreachGiftMetaData,
        BreachSpeedMetaData,
        BreachVolumeMetaData,
        CarryWeightIncreaseMetaData,
        CarryableVaultingMetaData,
        ClimbSpeedMetaData,
        CrouchSpeedMetaData,
        CrouchedStaminaRegenMetaData,
        DbnoBleedRateMetaData,
        DbnoMovementSpeedMetaData,
        DamageStaminaBoostMetaData,
        DisableExhaustedVaultMetaData,
        DodgeRollStaminaCostMetaData,
        DoubleLootRevealMetaData,
        EncumberedMoveSpeedMetaData,
    ];
}
