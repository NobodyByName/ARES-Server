using System.Collections.Immutable;

namespace Ares.Structs.Game.Skills;

/// <summary>
/// Verified cooked UI metadata properties for the final batch of extracted October <c>CharacterSkill</c> data assets
/// (<c>DA_UIMetaData_CharacterSkill*</c>) in batch 7.
/// Absent fields, unresolved import references, and the undecoded <c>UIMetaDataAsset</c> wrapper remain explicitly <c>null</c>.
/// </summary>
public sealed record SkillsOctoberBatchSevenFinalDefinition(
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
/// Verified final October character skill UI metadata definitions (batch 7) extracted from cooked Arc Raiders 2.3.0
/// (UE 5.7.4, CL1438640) assets. Absent or undecoded fields remain explicitly <c>null</c>.
/// </summary>
public static class SkillsOctoberBatchSevenFinalCatalog
{
    /// <summary><c>DA_UIMetaData_CharacterSkillEncumberedSprinting</c>.</summary>
    public static SkillsOctoberBatchSevenFinalDefinition EncumberedSprinting { get; } = new(
        Name: "DA_UIMetaData_CharacterSkillEncumberedSprinting",
        DataAssetPackage: "/Game/Pioneer/CharacterSkills/October/DA_UIMetaData_CharacterSkillEncumberedSprinting",
        DisplayNameNamespace: "/Game/Pioneer/UI/Localization/ST_CharacterSkills.ST_CharacterSkills",
        DisplayNameKey: "ID_SKILL_TITLE_ENCUMBEREDSPRINT",
        DescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_CharacterAttributeDescriptions.ST_CharacterAttributeDescriptions",
        DescriptionKey: "ID_ATTRIBUTEDESC_ENCUMBEREDSPRINT",
        IconPath: "/Game/Pioneer/UI/Assets/Icons/Progression/T_UI_CharProg_EncumberedSprint.T_UI_CharProg_EncumberedSprint",
        ModifierIconPath: null,
        PersistenceDataAssetPath: null,
        MetaDataAssetPayload: null);

    /// <summary><c>DA_UIMetaData_CharacterSkillExhaustedStateExitThreshold_OctTree</c>.</summary>
    public static SkillsOctoberBatchSevenFinalDefinition ExhaustedStateExitThresholdOctTree { get; } = new(
        Name: "DA_UIMetaData_CharacterSkillExhaustedStateExitThreshold_OctTree",
        DataAssetPackage: "/Game/Pioneer/CharacterSkills/October/DA_UIMetaData_CharacterSkillExhaustedStateExitThreshold_OctTree",
        DisplayNameNamespace: "/Game/Pioneer/UI/Localization/ST_CharacterSkills.ST_CharacterSkills",
        DisplayNameKey: "ID_SKILL_TITLE_EXHAUSTEDSTATE",
        DescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_CharacterAttributeDescriptions.ST_CharacterAttributeDescriptions",
        DescriptionKey: "ID_ATTRIBUTEDESC_EXHAUSTEDSTATE",
        IconPath: "/Game/Pioneer/UI/Assets/Icons/Progression/T_UI_CharProg_ThreeDeepBreath.T_UI_CharProg_ThreeDeepBreath",
        ModifierIconPath: "/Game/Pioneer/UI/Assets/CharacterProgression/T_UI_CharProg_TimeRecharge.T_UI_CharProg_TimeRecharge",
        PersistenceDataAssetPath: null,
        MetaDataAssetPayload: null);

    /// <summary><c>DA_UIMetaData_CharacterSkillExpertScavenging</c>.</summary>
    public static SkillsOctoberBatchSevenFinalDefinition ExpertScavenging { get; } = new(
        Name: "DA_UIMetaData_CharacterSkillExpertScavenging",
        DataAssetPackage: "/Game/Pioneer/CharacterSkills/October/DA_UIMetaData_CharacterSkillExpertScavenging",
        DisplayNameNamespace: "/Game/Pioneer/UI/Localization/ST_CharacterSkills.ST_CharacterSkills",
        DisplayNameKey: "ID_SKILL_TITLE_EXPERTSCAVENGING",
        DescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_CharacterAttributeDescriptions.ST_CharacterAttributeDescriptions",
        DescriptionKey: "ID_ATTRIBUTEDESC_EXPERTSCAVENGING",
        IconPath: "/Game/Pioneer/UI/Assets/Icons/Progression/T_UI_CharProg_ExpertScavenging.T_UI_CharProg_ExpertScavenging",
        ModifierIconPath: null,
        PersistenceDataAssetPath: null,
        MetaDataAssetPayload: null);

    /// <summary><c>DA_UIMetaData_CharacterSkillFallDamage_OctTree</c>.</summary>
    public static SkillsOctoberBatchSevenFinalDefinition FallDamageOctTree { get; } = new(
        Name: "DA_UIMetaData_CharacterSkillFallDamage_OctTree",
        DataAssetPackage: "/Game/Pioneer/CharacterSkills/October/DA_UIMetaData_CharacterSkillFallDamage_OctTree",
        DisplayNameNamespace: "/Game/Pioneer/UI/Localization/ST_CharacterSkills.ST_CharacterSkills",
        DisplayNameKey: "ID_SKILL_TREE_FALLDAMAGE",
        DescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_CharacterAttributeDescriptions.ST_CharacterAttributeDescriptions",
        DescriptionKey: "ID_ATTRIBUTEDESC_FALLDAMAGE",
        IconPath: "/Game/Pioneer/UI/Assets/Icons/Progression/T_UI_CharProg_FallDamage.T_UI_CharProg_FallDamage",
        ModifierIconPath: "/Game/Pioneer/UI/Assets/CharacterProgression/T_UI_CharProg_Decrease.T_UI_CharProg_Decrease",
        PersistenceDataAssetPath: null,
        MetaDataAssetPayload: null);

    /// <summary><c>DA_UIMetaData_CharacterSkillFallHeightGrabIncrease</c>.</summary>
    public static SkillsOctoberBatchSevenFinalDefinition FallHeightGrabIncrease { get; } = new(
        Name: "DA_UIMetaData_CharacterSkillFallHeightGrabIncrease",
        DataAssetPackage: "/Game/Pioneer/CharacterSkills/October/DA_UIMetaData_CharacterSkillFallHeightGrabIncrease",
        DisplayNameNamespace: "/Game/Pioneer/UI/Localization/ST_CharacterSkills.ST_CharacterSkills",
        DisplayNameKey: "ID_SKILL_TITLE_FALLGRABHEIGHT",
        DescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_CharacterAttributeDescriptions.ST_CharacterAttributeDescriptions",
        DescriptionKey: "ID_ATTRIBUTEDESC_FALLGRABHEIGHT",
        IconPath: "/Game/Pioneer/UI/Assets/Icons/Progression/T_UI_CharProg_BroadShoulders.T_UI_CharProg_BroadShoulders",
        ModifierIconPath: "/Game/Pioneer/UI/Assets/CharacterProgression/T_UI_CharProg_Decrease.T_UI_CharProg_Decrease",
        PersistenceDataAssetPath: null,
        MetaDataAssetPayload: null);

    /// <summary><c>DA_UIMetaData_CharacterSkillFallRecoveryDuration</c>.</summary>
    public static SkillsOctoberBatchSevenFinalDefinition FallRecoveryDuration { get; } = new(
        Name: "DA_UIMetaData_CharacterSkillFallRecoveryDuration",
        DataAssetPackage: "/Game/Pioneer/CharacterSkills/October/DA_UIMetaData_CharacterSkillFallRecoveryDuration",
        DisplayNameNamespace: "/Game/Pioneer/UI/Localization/ST_CharacterSkills.ST_CharacterSkills",
        DisplayNameKey: "ID_SKILL_TITLE_REDUCEDFALLRECOVERY",
        DescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_CharacterAttributeDescriptions.ST_CharacterAttributeDescriptions",
        DescriptionKey: "ID_ATTRIBUTEDESC_REDUCEDFALLRECOVERY",
        IconPath: "/Game/Pioneer/UI/Assets/Icons/Progression/T_UI_CharProg_ReduceRecoveryTimefromaFall.T_UI_CharProg_ReduceRecoveryTimefromaFall",
        ModifierIconPath: "/Game/Pioneer/UI/Assets/CharacterProgression/T_UI_CharProg_Decrease.T_UI_CharProg_Decrease",
        PersistenceDataAssetPath: null,
        MetaDataAssetPayload: null);

    /// <summary><c>DA_UIMetaData_CharacterSkillFieldCraftFind_OctTree</c>.</summary>
    public static SkillsOctoberBatchSevenFinalDefinition FieldCraftFindOctTree { get; } = new(
        Name: "DA_UIMetaData_CharacterSkillFieldCraftFind_OctTree",
        DataAssetPackage: "/Game/Pioneer/CharacterSkills/October/DA_UIMetaData_CharacterSkillFieldCraftFind_OctTree",
        DisplayNameNamespace: "/Game/Pioneer/UI/Localization/ST_CharacterSkills.ST_CharacterSkills",
        DisplayNameKey: "ID_SKILL_TITLE_BONUSFIELDCRAFTFIND",
        DescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_CharacterAttributeDescriptions.ST_CharacterAttributeDescriptions",
        DescriptionKey: "ID_ATTRIBUTEDESC_BONUSFIELDCRAFTFIND",
        IconPath: "/Game/Pioneer/Core/UI/UI_Elements/Icons/Map/T_UI_Icon_Map_Raider-Cache.T_UI_Icon_Map_Raider-Cache",
        ModifierIconPath: null,
        PersistenceDataAssetPath: null,
        MetaDataAssetPayload: null);

    /// <summary><c>DA_UIMetaData_CharacterSkillFieldRepair</c>.</summary>
    public static SkillsOctoberBatchSevenFinalDefinition FieldRepair { get; } = new(
        Name: "DA_UIMetaData_CharacterSkillFieldRepair",
        DataAssetPackage: "/Game/Pioneer/CharacterSkills/October/DA_UIMetaData_CharacterSkillFieldRepair",
        DisplayNameNamespace: "/Game/Pioneer/UI/Localization/ST_CharacterSkills.ST_CharacterSkills",
        DisplayNameKey: "ID_SKILL_TITLE_FIELDREPAIR",
        DescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_CharacterAttributeDescriptions.ST_CharacterAttributeDescriptions",
        DescriptionKey: "ID_ATTRIBUTEDESC_FIELDREPAIR",
        IconPath: "/Game/Pioneer/UI/Assets/Icons/Progression/T_UI_CharProg_EquipmentRepair.T_UI_CharProg_EquipmentRepair",
        ModifierIconPath: null,
        PersistenceDataAssetPath: null,
        MetaDataAssetPayload: null);

    /// <summary><c>DA_UIMetaData_CharacterSkillFirearmBash</c>.</summary>
    public static SkillsOctoberBatchSevenFinalDefinition FirearmBash { get; } = new(
        Name: "DA_UIMetaData_CharacterSkillFirearmBash",
        DataAssetPackage: "/Game/Pioneer/CharacterSkills/October/DA_UIMetaData_CharacterSkillFirearmBash",
        DisplayNameNamespace: "/Game/Pioneer/UI/Localization/ST_CharacterSkills.ST_CharacterSkills",
        DisplayNameKey: "ID_SKILL_TITLE_WEAPONBASH",
        DescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_CharacterAttributeDescriptions.ST_CharacterAttributeDescriptions",
        DescriptionKey: "ID_ATTRIBUTEDESC_WEAPONBASH",
        IconPath: "/Game/Pioneer/UI/Assets/Icons/Progression/T_UI_CharProg_WeaponBash.T_UI_CharProg_WeaponBash",
        ModifierIconPath: null,
        PersistenceDataAssetPath: null,
        MetaDataAssetPayload: null);

    /// <summary><c>DA_UIMetaData_CharacterSkillFlowState</c>.</summary>
    public static SkillsOctoberBatchSevenFinalDefinition FlowState { get; } = new(
        Name: "DA_UIMetaData_CharacterSkillFlowState",
        DataAssetPackage: "/Game/Pioneer/CharacterSkills/October/DA_UIMetaData_CharacterSkillFlowState",
        DisplayNameNamespace: "/Game/Pioneer/UI/Localization/ST_CharacterSkills.ST_CharacterSkills",
        DisplayNameKey: "ID_SKILL_TITLE_FLOWSTATE",
        DescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_CharacterAttributeDescriptions.ST_CharacterAttributeDescriptions",
        DescriptionKey: "ID_ATTRIBUTEDESC_FLOWSTATE",
        IconPath: "/Game/Pioneer/UI/Assets/Icons/Progression/T_UI_CharProg_FlowState.T_UI_CharProg_FlowState",
        ModifierIconPath: null,
        PersistenceDataAssetPath: null,
        MetaDataAssetPayload: null);

    /// <summary><c>DA_UIMetaData_CharacterSkillHealingStaminaRegen_OctTree</c>.</summary>
    public static SkillsOctoberBatchSevenFinalDefinition HealingStaminaRegenOctTree { get; } = new(
        Name: "DA_UIMetaData_CharacterSkillHealingStaminaRegen_OctTree",
        DataAssetPackage: "/Game/Pioneer/CharacterSkills/October/DA_UIMetaData_CharacterSkillHealingStaminaRegen_OctTree",
        DisplayNameNamespace: "/Game/Pioneer/UI/Localization/ST_CharacterSkills.ST_CharacterSkills",
        DisplayNameKey: "ID_SKILL_TREE_HEALINGSTAMINAREGEN",
        DescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_CharacterAttributeDescriptions.ST_CharacterAttributeDescriptions",
        DescriptionKey: "ID_ATTRIBUTEDESC_HEALINGSTAMINAREGEN",
        IconPath: "/Game/Pioneer/UI/Assets/Icons/Progression/T_UI_CharProg_GoodAsNew.T_UI_CharProg_GoodAsNew",
        ModifierIconPath: "/Game/Pioneer/UI/Assets/CharacterProgression/T_UI_CharProg_Increase.T_UI_CharProg_Increase",
        PersistenceDataAssetPath: null,
        MetaDataAssetPayload: null);

    /// <summary><c>DA_UIMetaData_CharacterSkillHealthRegen_OctTree</c>.</summary>
    public static SkillsOctoberBatchSevenFinalDefinition HealthRegenOctTree { get; } = new(
        Name: "DA_UIMetaData_CharacterSkillHealthRegen_OctTree",
        DataAssetPackage: "/Game/Pioneer/CharacterSkills/October/DA_UIMetaData_CharacterSkillHealthRegen_OctTree",
        DisplayNameNamespace: "/Game/Pioneer/UI/Localization/ST_CharacterSkills.ST_CharacterSkills",
        DisplayNameKey: "ID_SKILL_TITLE_CRITICALHEALTHREGEN",
        DescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_CharacterAttributeDescriptions.ST_CharacterAttributeDescriptions",
        DescriptionKey: "ID_ATTRIBUTEDESC_CRITICALHEALTHREGEN",
        IconPath: "/Game/Pioneer/UI/Assets/Icons/Progression/T_UI_CharProg_BackOnYourFeet.T_UI_CharProg_BackOnYourFeet",
        ModifierIconPath: "/Game/Pioneer/UI/Assets/CharacterProgression/T_UI_CharProg_TimeRecharge.T_UI_CharProg_TimeRecharge",
        PersistenceDataAssetPath: null,
        MetaDataAssetPayload: null);

    /// <summary><c>DA_UIMetaData_CharacterSkillJuggernaut</c>.</summary>
    public static SkillsOctoberBatchSevenFinalDefinition Juggernaut { get; } = new(
        Name: "DA_UIMetaData_CharacterSkillJuggernaut",
        DataAssetPackage: "/Game/Pioneer/CharacterSkills/October/DA_UIMetaData_CharacterSkillJuggernaut",
        DisplayNameNamespace: "/Game/Pioneer/UI/Localization/ST_CharacterSkills.ST_CharacterSkills",
        DisplayNameKey: "ID_SKILL_TITLE_JUGGERNAUT",
        DescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_CharacterAttributeDescriptions.ST_CharacterAttributeDescriptions",
        DescriptionKey: "ID_ATTRIBUTEDESC_JUGGERNAUT",
        IconPath: "/Game/Pioneer/UI/Assets/Icons/Progression/T_UI_CharProg_Juggernaut.T_UI_CharProg_Juggernaut",
        ModifierIconPath: null,
        PersistenceDataAssetPath: null,
        MetaDataAssetPayload: null);

    /// <summary><c>DA_UIMetaData_CharacterSkillLevelTwoBreach_OctTree</c>.</summary>
    public static SkillsOctoberBatchSevenFinalDefinition LevelTwoBreachOctTree { get; } = new(
        Name: "DA_UIMetaData_CharacterSkillLevelTwoBreach_OctTree",
        DataAssetPackage: "/Game/Pioneer/CharacterSkills/October/DA_UIMetaData_CharacterSkillLevelTwoBreach_OctTree",
        DisplayNameNamespace: "/Game/Pioneer/UI/Localization/ST_CharacterSkills.ST_CharacterSkills",
        DisplayNameKey: "ID_SKILL_TITLE_LEVELTWOBREACH",
        DescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_CharacterAttributeDescriptions.ST_CharacterAttributeDescriptions",
        DescriptionKey: "ID_ATTRIBUTEDESC_LEVELTWOBREACH",
        IconPath: "/Game/Pioneer/UI/Assets/Icons/Progression/T_UI_CharProg_SecurityBreach.T_UI_CharProg_SecurityBreach",
        ModifierIconPath: null,
        PersistenceDataAssetPath: null,
        MetaDataAssetPayload: null);

    /// <summary>All fourteen final extracted October character skill UI metadata definitions in batch 7.</summary>
    public static ImmutableArray<SkillsOctoberBatchSevenFinalDefinition> All { get; } = [
        EncumberedSprinting,
        ExhaustedStateExitThresholdOctTree,
        ExpertScavenging,
        FallDamageOctTree,
        FallHeightGrabIncrease,
        FallRecoveryDuration,
        FieldCraftFindOctTree,
        FieldRepair,
        FirearmBash,
        FlowState,
        HealingStaminaRegenOctTree,
        HealthRegenOctTree,
        Juggernaut,
        LevelTwoBreachOctTree,
    ];
}
