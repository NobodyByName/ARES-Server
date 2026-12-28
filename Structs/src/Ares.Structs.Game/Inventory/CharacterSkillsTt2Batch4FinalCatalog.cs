using System.Collections.Immutable;

namespace Ares.Structs.Game.Inventory;

/// <summary>
/// Verified cooked UI metadata properties for a nested <c>UICharacterSkillMetaDataItem_0</c> or
/// <c>UIUnlockMetaDataItem_0</c> export inside a <c>/Game/Pioneer/CharacterSkills/TT2/DA_UIMetaData_*</c> package.
/// Fields absent, empty, or belonging to the undecoded outer <c>UIMetaDataAsset</c> remain explicitly <c>null</c>.
/// </summary>
public sealed record CharacterSkillTt2Batch4Entry(
    string Name,
    string DataAssetPackage,
    string MetaDataExportName,
    string? TitleNamespace,
    string? TitleKey,
    string? DescriptionNamespace,
    string? DescriptionKey,
    string? IconPath,
    string? ModifierIconPath,
    string? PersistenceDataAssetPath,
    string? OuterMetaDataProperties);

/// <summary>
/// Final batch (batch 4, 22 packages) of <c>CharacterSkills/TT2</c> <c>DA_UIMetaData_*</c> definitions
/// extracted from cooked Arc Raiders 2.3.0 (UE 5.7.4, CL1438640) assets.
/// </summary>
public static class CharacterSkillsTt2Batch4FinalCatalog
{
    /// <summary><c>DA_UIMetaData_Unlock_CharacterSkillUnlockFieldCrafting</c>.</summary>
    public static CharacterSkillTt2Batch4Entry UnlockCharacterSkillUnlockFieldCrafting { get; } = new(
        Name: "DA_UIMetaData_Unlock_CharacterSkillUnlockFieldCrafting",
        DataAssetPackage: "/Game/Pioneer/CharacterSkills/TT2/DA_UIMetaData_Unlock_CharacterSkillUnlockFieldCrafting",
        MetaDataExportName: "UIUnlockMetaDataItem_0",
        TitleNamespace: "/Game/Pioneer/UI/Localization/ST_CharacterSkills.ST_CharacterSkills",
        TitleKey: "ID_SKILL_TITLE_INROUNDCRAFTING",
        DescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_CharacterAttributeDescriptions.ST_CharacterAttributeDescriptions",
        DescriptionKey: "ID_ATTRIBUTEDESC_INROUNDCRAFTING",
        IconPath: null,
        ModifierIconPath: null,
        PersistenceDataAssetPath: null,
        OuterMetaDataProperties: null);

    /// <summary><c>DA_UIMetaData_DisableExhaustedVault</c>.</summary>
    public static CharacterSkillTt2Batch4Entry DisableExhaustedVault { get; } = new(
        Name: "DA_UIMetaData_DisableExhaustedVault",
        DataAssetPackage: "/Game/Pioneer/CharacterSkills/TT2/DA_UIMetaData_DisableExhaustedVault",
        MetaDataExportName: "UICharacterSkillMetaDataItem_0",
        TitleNamespace: "/Game/Pioneer/UI/Localization/ST_CharacterSkills.ST_CharacterSkills",
        TitleKey: "ID_SKILL_TITLE_DISABLEEXHAUSTEDVAULTS",
        DescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_CharacterAttributeDescriptions.ST_CharacterAttributeDescriptions",
        DescriptionKey: "ID_ATTRIBUTEDESC_DISABLEEXHAUSTEDVAULTS",
        IconPath: "/Game/Pioneer/UI/Assets/Icons/Progression/T_UI_CharProg_VigorousVaulter.T_UI_CharProg_VigorousVaulter",
        ModifierIconPath: null,
        PersistenceDataAssetPath: null,
        OuterMetaDataProperties: null);

    /// <summary><c>DA_UIMetaData_CharacterSkillWallLeapDistance</c>.</summary>
    public static CharacterSkillTt2Batch4Entry CharacterSkillWallLeapDistance { get; } = new(
        Name: "DA_UIMetaData_CharacterSkillWallLeapDistance",
        DataAssetPackage: "/Game/Pioneer/CharacterSkills/TT2/DA_UIMetaData_CharacterSkillWallLeapDistance",
        MetaDataExportName: "UICharacterSkillMetaDataItem_0",
        TitleNamespace: "/Game/Pioneer/UI/Localization/ST_CharacterSkills.ST_CharacterSkills",
        TitleKey: "ID_SKILL_TITLE_WALLLEAPDISTANCE",
        DescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_CharacterAttributeDescriptions.ST_CharacterAttributeDescriptions",
        DescriptionKey: "ID_ATTRIBUTEDESC_WALLLEAPDISTANCE",
        IconPath: "/Game/Pioneer/UI/Assets/Icons/Progression/T_UI_CharProg_OffTheWall.T_UI_CharProg_OffTheWall",
        ModifierIconPath: null,
        PersistenceDataAssetPath: null,
        OuterMetaDataProperties: null);

    /// <summary><c>DA_UIMetaData_CharacterSkillWalkingStaminaRegen</c>.</summary>
    public static CharacterSkillTt2Batch4Entry CharacterSkillWalkingStaminaRegen { get; } = new(
        Name: "DA_UIMetaData_CharacterSkillWalkingStaminaRegen",
        DataAssetPackage: "/Game/Pioneer/CharacterSkills/TT2/DA_UIMetaData_CharacterSkillWalkingStaminaRegen",
        MetaDataExportName: "UICharacterSkillMetaDataItem_0",
        TitleNamespace: "/Game/Pioneer/UI/Localization/ST_CharacterSkills.ST_CharacterSkills",
        TitleKey: "ID_SKILL_TREE_WALKINGSTAMINAREGEN",
        DescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_CharacterAttributeDescriptions.ST_CharacterAttributeDescriptions",
        DescriptionKey: "ID_ATTRIBUTEDESC_WALKINGSTAMINAREGEN",
        IconPath: "/Game/Pioneer/UI/Assets/CharacterProgression/T_UI_CharProg_Stroll.T_UI_CharProg_Stroll",
        ModifierIconPath: null,
        PersistenceDataAssetPath: null,
        OuterMetaDataProperties: null);

    /// <summary><c>DA_UIMetaData_CharacterSkillVaultSpring</c>.</summary>
    public static CharacterSkillTt2Batch4Entry CharacterSkillVaultSpring { get; } = new(
        Name: "DA_UIMetaData_CharacterSkillVaultSpring",
        DataAssetPackage: "/Game/Pioneer/CharacterSkills/TT2/DA_UIMetaData_CharacterSkillVaultSpring",
        MetaDataExportName: "UICharacterSkillMetaDataItem_0",
        TitleNamespace: "/Game/Pioneer/UI/Localization/ST_CharacterSkills.ST_CharacterSkills",
        TitleKey: "ID_SKILL_TITLE_VAULTSPRING",
        DescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_CharacterAttributeDescriptions.ST_CharacterAttributeDescriptions",
        DescriptionKey: "ID_ATTRIBUTEDESC_VAULTSPRING",
        IconPath: "/Game/Pioneer/UI/Assets/Icons/Progression/T_UI_CharProg_VaultSpring.T_UI_CharProg_VaultSpring",
        ModifierIconPath: null,
        PersistenceDataAssetPath: null,
        OuterMetaDataProperties: null);

    /// <summary><c>DA_UIMetaData_CharacterSkillUnlockFieldCraft</c>.</summary>
    public static CharacterSkillTt2Batch4Entry CharacterSkillUnlockFieldCraft { get; } = new(
        Name: "DA_UIMetaData_CharacterSkillUnlockFieldCraft",
        DataAssetPackage: "/Game/Pioneer/CharacterSkills/TT2/DA_UIMetaData_CharacterSkillUnlockFieldCraft",
        MetaDataExportName: "UICharacterSkillMetaDataItem_0",
        TitleNamespace: "/Game/Pioneer/UI/Localization/ST_CharacterSkills.ST_CharacterSkills",
        TitleKey: "ID_SKILL_TITLE_INROUNDCRAFTING",
        DescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_CharacterAttributeDescriptions.ST_CharacterAttributeDescriptions",
        DescriptionKey: "ID_ATTRIBUTEDESC_INROUNDCRAFTING",
        IconPath: "/Game/Pioneer/UI/Assets/Icons/Progression/T_UI_CharProg_InRoundCraft.T_UI_CharProg_InRoundCraft",
        ModifierIconPath: null,
        PersistenceDataAssetPath: null,
        OuterMetaDataProperties: null);

    /// <summary><c>DA_UIMetaData_CharacterSkillStaminaFreeVault</c>.</summary>
    public static CharacterSkillTt2Batch4Entry CharacterSkillStaminaFreeVault { get; } = new(
        Name: "DA_UIMetaData_CharacterSkillStaminaFreeVault",
        DataAssetPackage: "/Game/Pioneer/CharacterSkills/TT2/DA_UIMetaData_CharacterSkillStaminaFreeVault",
        MetaDataExportName: "UICharacterSkillMetaDataItem_0",
        TitleNamespace: "/Game/Pioneer/UI/Localization/ST_CharacterSkills.ST_CharacterSkills",
        TitleKey: "ID_SKILL_TITLE_STAMINAFREEVAULT",
        DescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_CharacterAttributeDescriptions.ST_CharacterAttributeDescriptions",
        DescriptionKey: "ID_ATTRIBUTEDESC_STAMINAFREEVAULT",
        IconPath: "/Game/Pioneer/UI/Assets/Icons/Progression/T_UI_CharProg_VaultOnVault.T_UI_CharProg_VaultOnVault",
        ModifierIconPath: null,
        PersistenceDataAssetPath: null,
        OuterMetaDataProperties: null);

    /// <summary><c>DA_UIMetaData_CharacterSkillSprintDodgeRollSprintStamina</c>.</summary>
    public static CharacterSkillTt2Batch4Entry CharacterSkillSprintDodgeRollSprintStamina { get; } = new(
        Name: "DA_UIMetaData_CharacterSkillSprintDodgeRollSprintStamina",
        DataAssetPackage: "/Game/Pioneer/CharacterSkills/TT2/DA_UIMetaData_CharacterSkillSprintDodgeRollSprintStamina",
        MetaDataExportName: "UICharacterSkillMetaDataItem_0",
        TitleNamespace: "/Game/Pioneer/UI/Localization/ST_CharacterSkills.ST_CharacterSkills",
        TitleKey: "ID_SKILL_TITLE_DODGEROLLSPRINTBOOST",
        DescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_CharacterAttributeDescriptions.ST_CharacterAttributeDescriptions",
        DescriptionKey: "ID_ATTRIBUTEDESC_DODGEROLLSPRINTBOOST",
        IconPath: "/Game/Pioneer/UI/Assets/Icons/Progression/T_UI_CharProg_CarryMomentum.T_UI_CharProg_CarryMomentum",
        ModifierIconPath: null,
        PersistenceDataAssetPath: null,
        OuterMetaDataProperties: null);

    /// <summary><c>DA_UIMetaData_CharacterSkillSlideFriction</c>.</summary>
    public static CharacterSkillTt2Batch4Entry CharacterSkillSlideFriction { get; } = new(
        Name: "DA_UIMetaData_CharacterSkillSlideFriction",
        DataAssetPackage: "/Game/Pioneer/CharacterSkills/TT2/DA_UIMetaData_CharacterSkillSlideFriction",
        MetaDataExportName: "UICharacterSkillMetaDataItem_0",
        TitleNamespace: "/Game/Pioneer/UI/Localization/ST_CharacterSkills.ST_CharacterSkills",
        TitleKey: "ID_SKILL_TITLE_SLIDINGFRICTION",
        DescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_CharacterAttributeDescriptions.ST_CharacterAttributeDescriptions",
        DescriptionKey: "ID_ATTRIBUTEDESC_SLIDINGFRICTION",
        IconPath: "/Game/Pioneer/UI/Assets/Icons/Progression/T_UI_CharProg_Slide.T_UI_CharProg_Slide",
        ModifierIconPath: "/Game/Pioneer/UI/Assets/CharacterProgression/T_UI_CharProg_Increase.T_UI_CharProg_Increase",
        PersistenceDataAssetPath: null,
        OuterMetaDataProperties: null);

    /// <summary><c>DA_UIMetaData_CharacterSkillReducedWeaponEncumbrance</c>.</summary>
    public static CharacterSkillTt2Batch4Entry CharacterSkillReducedWeaponEncumbrance { get; } = new(
        Name: "DA_UIMetaData_CharacterSkillReducedWeaponEncumbrance",
        DataAssetPackage: "/Game/Pioneer/CharacterSkills/TT2/DA_UIMetaData_CharacterSkillReducedWeaponEncumbrance",
        MetaDataExportName: "UICharacterSkillMetaDataItem_0",
        TitleNamespace: "/Game/Pioneer/UI/Localization/ST_CharacterSkills.ST_CharacterSkills",
        TitleKey: "ID_SKILL_TITLE_REDUCEDWEAPONENCUMBRANCE",
        DescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_CharacterAttributeDescriptions.ST_CharacterAttributeDescriptions",
        DescriptionKey: "ID_ATTRIBUTEDESC_REDUCEDWEAPONENCUMBRANCE",
        IconPath: "/Game/Pioneer/UI/Assets/Icons/Progression/T_UI_CharProg_LoadedArms.T_UI_CharProg_LoadedArms",
        ModifierIconPath: null,
        PersistenceDataAssetPath: null,
        OuterMetaDataProperties: null);

    /// <summary><c>DA_UIMetaData_CharacterSkillReducedDBNODamage</c>.</summary>
    public static CharacterSkillTt2Batch4Entry CharacterSkillReducedDbnoDamage { get; } = new(
        Name: "DA_UIMetaData_CharacterSkillReducedDBNODamage",
        DataAssetPackage: "/Game/Pioneer/CharacterSkills/TT2/DA_UIMetaData_CharacterSkillReducedDBNODamage",
        MetaDataExportName: "UICharacterSkillMetaDataItem_0",
        TitleNamespace: "/Game/Pioneer/UI/Localization/ST_CharacterSkills.ST_CharacterSkills",
        TitleKey: "ID_SKILL_TITLE_DBNODAMAGEREDUCTION",
        DescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_CharacterAttributeDescriptions.ST_CharacterAttributeDescriptions",
        DescriptionKey: "ID_ATTRIBUTEDESC_DBNODAMAGEREDUCTION",
        IconPath: "/Game/Pioneer/UI/Assets/Icons/Progression/T_UI_CharProg_TurtleCrawl.T_UI_CharProg_TurtleCrawl",
        ModifierIconPath: null,
        PersistenceDataAssetPath: null,
        OuterMetaDataProperties: null);

    /// <summary><c>DA_UIMetaData_CharacterSkillReducedAIAccuracy</c>.</summary>
    public static CharacterSkillTt2Batch4Entry CharacterSkillReducedAiAccuracy { get; } = new(
        Name: "DA_UIMetaData_CharacterSkillReducedAIAccuracy",
        DataAssetPackage: "/Game/Pioneer/CharacterSkills/TT2/DA_UIMetaData_CharacterSkillReducedAIAccuracy",
        MetaDataExportName: "UICharacterSkillMetaDataItem_0",
        TitleNamespace: "/Game/Pioneer/UI/Localization/ST_CharacterSkills.ST_CharacterSkills",
        TitleKey: "ID_SKILL_TITLE_REDUCEDAIACCURACY",
        DescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_CharacterAttributeDescriptions.ST_CharacterAttributeDescriptions",
        DescriptionKey: "ID_ATTRIBUTEDESC_REDUCEDAIACCURACY",
        IconPath: "/Game/Pioneer/UI/Assets/CharacterProgression/T_UI_CharProg_AITarget.T_UI_CharProg_AITarget",
        ModifierIconPath: null,
        PersistenceDataAssetPath: null,
        OuterMetaDataProperties: null);

    /// <summary><c>DA_UIMetaData_CharacterSkillRecoveryRollWindow</c>.</summary>
    public static CharacterSkillTt2Batch4Entry CharacterSkillRecoveryRollWindow { get; } = new(
        Name: "DA_UIMetaData_CharacterSkillRecoveryRollWindow",
        DataAssetPackage: "/Game/Pioneer/CharacterSkills/TT2/DA_UIMetaData_CharacterSkillRecoveryRollWindow",
        MetaDataExportName: "UICharacterSkillMetaDataItem_0",
        TitleNamespace: "/Game/Pioneer/UI/Localization/ST_CharacterSkills.ST_CharacterSkills",
        TitleKey: "ID_SKILL_TITLE_RECOVERYROLLWINDOW",
        DescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_CharacterAttributeDescriptions.ST_CharacterAttributeDescriptions",
        DescriptionKey: "ID_ATTRIBUTEDESC_RECOVERYROLLWINDOW",
        IconPath: "/Game/Pioneer/UI/Assets/Icons/Progression/T_UI_CharProg_ReadytoRoll.T_UI_CharProg_ReadytoRoll",
        ModifierIconPath: null,
        PersistenceDataAssetPath: null,
        OuterMetaDataProperties: null);

    /// <summary><c>DA_UIMetaData_CharacterSkillOverencumberedStaminaRegen</c>.</summary>
    public static CharacterSkillTt2Batch4Entry CharacterSkillOverencumberedStaminaRegen { get; } = new(
        Name: "DA_UIMetaData_CharacterSkillOverencumberedStaminaRegen",
        DataAssetPackage: "/Game/Pioneer/CharacterSkills/TT2/DA_UIMetaData_CharacterSkillOverencumberedStaminaRegen",
        MetaDataExportName: "UICharacterSkillMetaDataItem_0",
        TitleNamespace: "/Game/Pioneer/UI/Localization/ST_CharacterSkills.ST_CharacterSkills",
        TitleKey: "ID_SKILL_TREE_ENCUMBEREDSTAMINAREGEN",
        DescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_CharacterAttributeDescriptions.ST_CharacterAttributeDescriptions",
        DescriptionKey: "ID_ATTRIBUTEDESC_ENCUMBEREDSTAMINAREGEN",
        IconPath: "/Game/Pioneer/UI/Assets/Icons/Progression/T_UI_CharProg_StubbornMule.T_UI_CharProg_StubbornMule",
        ModifierIconPath: null,
        PersistenceDataAssetPath: null,
        OuterMetaDataProperties: null);

    /// <summary><c>DA_UIMetaData_CharacterSkillMineDisarm</c>.</summary>
    public static CharacterSkillTt2Batch4Entry CharacterSkillMineDisarm { get; } = new(
        Name: "DA_UIMetaData_CharacterSkillMineDisarm",
        DataAssetPackage: "/Game/Pioneer/CharacterSkills/TT2/DA_UIMetaData_CharacterSkillMineDisarm",
        MetaDataExportName: "UICharacterSkillMetaDataItem_0",
        TitleNamespace: "/Game/Pioneer/UI/Localization/ST_CharacterSkills.ST_CharacterSkills",
        TitleKey: "ID_SKILL_TITLE_MINEDISARM",
        DescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_CharacterAttributeDescriptions.ST_CharacterAttributeDescriptions",
        DescriptionKey: "ID_ATTRIBUTEDESC_MINEDISARM",
        IconPath: "/Game/Pioneer/UI/Assets/ItemCategories/T_UI_Utility_Mine.T_UI_Utility_Mine",
        ModifierIconPath: null,
        PersistenceDataAssetPath: null,
        OuterMetaDataProperties: null);

    /// <summary><c>DA_UIMetaData_CharacterSkillMeleeOneHitKill</c>.</summary>
    public static CharacterSkillTt2Batch4Entry CharacterSkillMeleeOneHitKill { get; } = new(
        Name: "DA_UIMetaData_CharacterSkillMeleeOneHitKill",
        DataAssetPackage: "/Game/Pioneer/CharacterSkills/TT2/DA_UIMetaData_CharacterSkillMeleeOneHitKill",
        MetaDataExportName: "UICharacterSkillMetaDataItem_0",
        TitleNamespace: "/Game/Pioneer/UI/Localization/ST_CharacterSkills.ST_CharacterSkills",
        TitleKey: "ID_SKILL_TREE_DRONEONEHITMELEEKILL",
        DescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_CharacterAttributeDescriptions.ST_CharacterAttributeDescriptions",
        DescriptionKey: "ID_ATTRIBUTEDESC_DRONEONEHITMELEEKILL",
        IconPath: "/Game/Pioneer/UI/Assets/Icons/Progression/T_UI_CharProg_FlySwatter.T_UI_CharProg_FlySwatter",
        ModifierIconPath: null,
        PersistenceDataAssetPath: null,
        OuterMetaDataProperties: null);

    /// <summary><c>DA_UIMetaData_CharacterSkillMeleeDamageToDrones</c>.</summary>
    public static CharacterSkillTt2Batch4Entry CharacterSkillMeleeDamageToDrones { get; } = new(
        Name: "DA_UIMetaData_CharacterSkillMeleeDamageToDrones",
        DataAssetPackage: "/Game/Pioneer/CharacterSkills/TT2/DA_UIMetaData_CharacterSkillMeleeDamageToDrones",
        MetaDataExportName: "UICharacterSkillMetaDataItem_0",
        TitleNamespace: "/Game/Pioneer/UI/Localization/ST_CharacterSkills.ST_CharacterSkills",
        TitleKey: "ID_SKILL_TREE_DRONEMELEEDAMAGE",
        DescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_CharacterAttributeDescriptions.ST_CharacterAttributeDescriptions",
        DescriptionKey: "ID_ATTRIBUTEDESC_DRONEMELEEDAMAGE",
        IconPath: "/Game/Pioneer/UI/Assets/Icons/Progression/T_UI_CharProg_SkyClearingSwing.T_UI_CharProg_SkyClearingSwing",
        ModifierIconPath: "/Game/Pioneer/UI/Assets/CharacterProgression/T_UI_CharProg_Increase.T_UI_CharProg_Increase",
        PersistenceDataAssetPath: null,
        OuterMetaDataProperties: null);

    /// <summary><c>DA_UIMetaData_CharacterSkillLevelTwoBreach</c>.</summary>
    public static CharacterSkillTt2Batch4Entry CharacterSkillLevelTwoBreach { get; } = new(
        Name: "DA_UIMetaData_CharacterSkillLevelTwoBreach",
        DataAssetPackage: "/Game/Pioneer/CharacterSkills/TT2/DA_UIMetaData_CharacterSkillLevelTwoBreach",
        MetaDataExportName: "UICharacterSkillMetaDataItem_0",
        TitleNamespace: "/Game/Pioneer/UI/Localization/ST_CharacterSkills.ST_CharacterSkills",
        TitleKey: "ID_SKILL_TITLE_LEVELTWOBREACH",
        DescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_CharacterAttributeDescriptions.ST_CharacterAttributeDescriptions",
        DescriptionKey: "ID_ATTRIBUTEDESC_LEVELTWOBREACH",
        IconPath: "/Game/Pioneer/UI/Assets/Icons/Progression/T_UI_CharProg_SecurityBreach.T_UI_CharProg_SecurityBreach",
        ModifierIconPath: null,
        PersistenceDataAssetPath: null,
        OuterMetaDataProperties: null);

    /// <summary><c>DA_UIMetaData_CharacterSkillHealingStaminaRegen</c>.</summary>
    public static CharacterSkillTt2Batch4Entry CharacterSkillHealingStaminaRegen { get; } = new(
        Name: "DA_UIMetaData_CharacterSkillHealingStaminaRegen",
        DataAssetPackage: "/Game/Pioneer/CharacterSkills/TT2/DA_UIMetaData_CharacterSkillHealingStaminaRegen",
        MetaDataExportName: "UICharacterSkillMetaDataItem_0",
        TitleNamespace: "/Game/Pioneer/UI/Localization/ST_CharacterSkills.ST_CharacterSkills",
        TitleKey: "ID_SKILL_TREE_HEALINGSTAMINAREGEN",
        DescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_CharacterAttributeDescriptions.ST_CharacterAttributeDescriptions",
        DescriptionKey: "ID_ATTRIBUTEDESC_HEALINGSTAMINAREGEN",
        IconPath: "/Game/Pioneer/UI/Assets/Icons/Progression/T_UI_CharProg_GoodAsNew.T_UI_CharProg_GoodAsNew",
        ModifierIconPath: "/Game/Pioneer/UI/Assets/CharacterProgression/T_UI_CharProg_Increase.T_UI_CharProg_Increase",
        PersistenceDataAssetPath: null,
        OuterMetaDataProperties: null);

    /// <summary><c>DA_UIMetaData_CharacterSkillFieldCraftFind</c>.</summary>
    public static CharacterSkillTt2Batch4Entry CharacterSkillFieldCraftFind { get; } = new(
        Name: "DA_UIMetaData_CharacterSkillFieldCraftFind",
        DataAssetPackage: "/Game/Pioneer/CharacterSkills/TT2/DA_UIMetaData_CharacterSkillFieldCraftFind",
        MetaDataExportName: "UICharacterSkillMetaDataItem_0",
        TitleNamespace: "/Game/Pioneer/UI/Localization/ST_CharacterSkills.ST_CharacterSkills",
        TitleKey: "ID_SKILL_TITLE_BONUSFIELDCRAFTFIND",
        DescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_CharacterAttributeDescriptions.ST_CharacterAttributeDescriptions",
        DescriptionKey: "ID_ATTRIBUTEDESC_BONUSFIELDCRAFTFIND",
        IconPath: "/Game/Pioneer/Core/UI/UI_Elements/Icons/Map/T_UI_Icon_Map_Raider-Cache.T_UI_Icon_Map_Raider-Cache",
        ModifierIconPath: null,
        PersistenceDataAssetPath: null,
        OuterMetaDataProperties: null);

    /// <summary><c>DA_UIMetaData_CharacterSkillFallDamage</c>.</summary>
    public static CharacterSkillTt2Batch4Entry CharacterSkillFallDamage { get; } = new(
        Name: "DA_UIMetaData_CharacterSkillFallDamage",
        DataAssetPackage: "/Game/Pioneer/CharacterSkills/TT2/DA_UIMetaData_CharacterSkillFallDamage",
        MetaDataExportName: "UICharacterSkillMetaDataItem_0",
        TitleNamespace: "/Game/Pioneer/UI/Localization/ST_CharacterSkills.ST_CharacterSkills",
        TitleKey: "ID_SKILL_TREE_FALLDAMAGE",
        DescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_CharacterAttributeDescriptions.ST_CharacterAttributeDescriptions",
        DescriptionKey: "ID_ATTRIBUTEDESC_FALLDAMAGE",
        IconPath: "/Game/Pioneer/UI/Assets/Icons/Progression/T_UI_CharProg_FallDamage.T_UI_CharProg_FallDamage",
        ModifierIconPath: "/Game/Pioneer/UI/Assets/CharacterProgression/T_UI_CharProg_Decrease.T_UI_CharProg_Decrease",
        PersistenceDataAssetPath: null,
        OuterMetaDataProperties: null);

    /// <summary><c>DA_UIMetaData_CharacterSkillExplosionIntensity</c>.</summary>
    public static CharacterSkillTt2Batch4Entry CharacterSkillExplosionIntensity { get; } = new(
        Name: "DA_UIMetaData_CharacterSkillExplosionIntensity",
        DataAssetPackage: "/Game/Pioneer/CharacterSkills/TT2/DA_UIMetaData_CharacterSkillExplosionIntensity",
        MetaDataExportName: "UICharacterSkillMetaDataItem_0",
        TitleNamespace: "/Game/Pioneer/UI/Localization/ST_CharacterSkills.ST_CharacterSkills",
        TitleKey: "ID_SKILL_TREE_EXPLOSIONEFFECT",
        DescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_CharacterAttributeDescriptions.ST_CharacterAttributeDescriptions",
        DescriptionKey: "ID_ATTRIBUTEDESC_EXPLOSIONEFFECT",
        IconPath: "/Game/Pioneer/UI/Assets/CharacterProgression/T_UI_CharProg_Blast.T_UI_CharProg_Blast",
        ModifierIconPath: null,
        PersistenceDataAssetPath: null,
        OuterMetaDataProperties: null);

    /// <summary>All 22 extracted <c>CharacterSkills/TT2</c> UI metadata definitions in final batch 4.</summary>
    public static ImmutableArray<CharacterSkillTt2Batch4Entry> All { get; } =
    [
        UnlockCharacterSkillUnlockFieldCrafting,
        DisableExhaustedVault,
        CharacterSkillWallLeapDistance,
        CharacterSkillWalkingStaminaRegen,
        CharacterSkillVaultSpring,
        CharacterSkillUnlockFieldCraft,
        CharacterSkillStaminaFreeVault,
        CharacterSkillSprintDodgeRollSprintStamina,
        CharacterSkillSlideFriction,
        CharacterSkillReducedWeaponEncumbrance,
        CharacterSkillReducedDbnoDamage,
        CharacterSkillReducedAiAccuracy,
        CharacterSkillRecoveryRollWindow,
        CharacterSkillOverencumberedStaminaRegen,
        CharacterSkillMineDisarm,
        CharacterSkillMeleeOneHitKill,
        CharacterSkillMeleeDamageToDrones,
        CharacterSkillLevelTwoBreach,
        CharacterSkillHealingStaminaRegen,
        CharacterSkillFieldCraftFind,
        CharacterSkillFallDamage,
        CharacterSkillExplosionIntensity,
    ];
}
