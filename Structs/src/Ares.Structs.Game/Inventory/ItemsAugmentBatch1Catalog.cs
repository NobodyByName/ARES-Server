using System.Collections.Immutable;

namespace Ares.Structs.Game.Inventory;

/// <summary>Cooked augment or character-skill <c>DA_Persistence_*</c> entry from <c>next-batch-items-augment-1.json</c>.</summary>
public sealed record ItemsAugmentBatch1PersistenceDefinition(
    string Name,
    string DataAssetPath,
    string IdentifierTag,
    int AssetId);

/// <summary>Cooked augment <c>DA_UIMetaData_*</c> entry from <c>next-batch-items-augment-1.json</c>. Undecoded primary export, unresolved ref, and empty <c>Source</c> strings remain <see langword="null"/>.</summary>
public sealed record ItemsAugmentBatch1ItemUiMetaDataDefinition(
    string Name,
    string DataAssetPath,
    string? UndecodedPrimaryMetaData,
    string SubExportName,
    int PersistenceDataAssetImport,
    string? PersistenceDataAssetPath,
    string ItemNameNamespace,
    string ItemNameKey,
    string? ItemNameSource,
    string DescriptionNamespace,
    string DescriptionKey,
    string? DescriptionSource,
    int QualityLevel,
    ImmutableArray<string> DisplayTags,
    string IconPath,
    string BigIconPath);

/// <summary>Cooked character-skill <c>DA_UIMetaData_*</c> entry from <c>next-batch-items-augment-1.json</c>. Undecoded primary export, unresolved ref, absent modifiers, and empty <c>Source</c> strings remain <see langword="null"/>.</summary>
public sealed record ItemsAugmentBatch1SkillUiMetaDataDefinition(
    string Name,
    string DataAssetPath,
    string? UndecodedPrimaryMetaData,
    string SubExportName,
    int PersistenceDataAssetImport,
    string? PersistenceDataAssetPath,
    string DisplayNameNamespace,
    string DisplayNameKey,
    string? DisplayNameSource,
    string DescriptionNamespace,
    string DescriptionKey,
    string? DescriptionSource,
    int? FirstModifierValue,
    int? SecondModifierValue,
    int? ThirdModifierValue,
    string IconPath);

/// <summary>
/// Verified catalog of all 25 cooked assets (37 exports) in <c>next-batch-items-augment-1.json</c>
/// (9 augment <c>DA_Persistence_*</c>, 4 skill <c>DA_Persistence_*</c>, 8 augment <c>DA_UIMetaData_*</c>, 4 skill <c>DA_UIMetaData_*</c>).
/// Undecoded primary <c>/Script/EmbarkUI.UIMetaDataAsset</c> exports, unresolved <c>PersistenceDataAsset</c> refs, absent modifiers, and empty <c>Source</c> strings are explicitly <see langword="null"/>.
/// </summary>
public static class ItemsAugmentBatch1Catalog
{
    private const string ItemNamesNs = "/Game/Pioneer/UI/Localization/ST_ItemNames_Augments.ST_ItemNames_Augments";
    private const string ItemDescNs = "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_Augments.ST_ItemDescriptions_Augments";
    private const string SkillNamesNs = "/Game/Pioneer/UI/Localization/ST_ItemNames_Augments_Effects.ST_ItemNames_Augments_Effects";
    private const string SkillDescNs = "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_Augments_Effects.ST_ItemDescriptions_Augments_Effects";

    /// <summary>All 9 augment persistence identifier definitions in batch 1.</summary>
    public static ImmutableArray<ItemsAugmentBatch1PersistenceDefinition> AugmentPersistenceEntries { get; } =
    [
        new("DA_Persistence_Augment_Combat_FreeLoadout", "/Game/Pioneer/Items/Augment/Combat/Combat_FreeLoadout/DA_Persistence_Augment_Combat_FreeLoadout", "Online.Item.Augment.Combat_FreeLoadout", 30397062),
        new("DA_Persistence_Augment_Combat_T1", "/Game/Pioneer/Items/Augment/Combat/Combat_T1/DA_Persistence_Augment_Combat_T1", "Online.Item.Augment.Combat_T1", 50992628),
        new("DA_Persistence_Augment_Combat_T2", "/Game/Pioneer/Items/Augment/Combat/Combat_T2/DA_Persistence_Augment_Combat_T2", "Online.Item.Augment.Combat_T2", -1489261627),
        new("DA_Persistence_Augment_Combat_T3_Aggressive", "/Game/Pioneer/Items/Augment/Combat/Combat_T3_Aggressive/DA_Persistence_Augment_Combat_T3_Aggressive", "Online.Item.Augment.Combat_T3_Aggressive", -468025815),
        new("DA_Persistence_Augment_Combat_T3_Flanking", "/Game/Pioneer/Items/Augment/Combat/Combat_T3_Flanking/DA_Persistence_Augment_Combat_T3_Flanking", "Online.Item.Augment.Combat_T3_Flanking", -1068447725),
        new("DA_Persistence_Augment_Looting_FreeLoadout", "/Game/Pioneer/Items/Augment/Looting/Looting_FreeLoadout/DA_Persistence_Augment_Looting_FreeLoadout", "Online.Item.Augment.Looting_FreeLoadout", 1369416424),
        new("DA_Persistence_Augment_Looting_T1", "/Game/Pioneer/Items/Augment/Looting/Looting_T1/DA_Persistence_Augment_Looting_T1", "Online.Item.Augment.Looting_T1", 1680690244),
        new("DA_Persistence_Augment_Looting_T2", "/Game/Pioneer/Items/Augment/Looting/Looting_T2/DA_Persistence_Augment_Looting_T2", "Online.Item.Augment.Looting_T2", -1156830089),
        new("DA_Persistence_Augment_Looting_T3_Cautious", "/Game/Pioneer/Items/Augment/Looting/Looting_T3_Cautious/DA_Persistence_Augment_Looting_T3_Cautious", "Online.Item.Augment.Looting_T3_Cautious", 433079423),
    ];

    /// <summary>All 4 character-skill persistence identifier definitions in batch 1.</summary>
    public static ImmutableArray<ItemsAugmentBatch1PersistenceDefinition> SkillPersistenceEntries { get; } =
    [
        new("DA_Persistence_CharacterSkill_HealthRegen2", "/Game/Pioneer/Items/Augment/Combat/Combat_T3_Aggressive/DA_Persistence_CharacterSkill_HealthRegen2", "Online.Skills.HealthRegen.2", -468568924),
        new("DA_Persistence_CharacterSkill_Quickdraw", "/Game/Pioneer/Items/Augment/Combat/Combat_T3_Flanking/DA_Persistence_CharacterSkill_Quickdraw", "Online.Skills.Quickdraw", -1803869487),
        new("DA_Persistence_CharacterSkill_AntiTickField", "/Game/Pioneer/Items/Augment/Looting/Looting_T2/DA_Persistence_CharacterSkill_AntiTickField", "Online.Skills.AutomaticTickDetach", 888005088),
        new("DA_Persistence_CharacterSkill_EmergencyADDS", "/Game/Pioneer/Items/Augment/Looting/Looting_T3_Cautious/DA_Persistence_CharacterSkill_EmergencyADDS", "Online.Skills.EmergencyADDS", 1105715491),
    ];

    /// <summary>All 8 augment UI metadata definitions in batch 1.</summary>
    public static ImmutableArray<ItemsAugmentBatch1ItemUiMetaDataDefinition> AugmentUiMetaDataEntries { get; } =
    [
        new("DA_UIMetaData_Augment_Combat_T1", "/Game/Pioneer/Items/Augment/Combat/Combat_T1/DA_UIMetaData_Augment_Combat_T1", null, "UIGameplayItemMetaDataItem_0", -10, null, ItemNamesNs, "ID_ITEMNAMES_AUGMENT_COMBAT_T1", null, ItemDescNs, "ID_ITEMDESC_AUGMENT_COMBAT_T1", null, 2, ["UI.ItemClassification.Category.Augment"], "/Game/Pioneer/Items/Augment/Combat/Combat_T1/T_UI_Icon_Augment_Combat_T1.T_UI_Icon_Augment_Combat_T1", "/Game/Pioneer/Items/Augment/Combat/Combat_T1/T_UI_Icon_Augment_Combat_T1.T_UI_Icon_Augment_Combat_T1"),
        new("DA_UIMetaData_Augment_Combat_T2", "/Game/Pioneer/Items/Augment/Combat/Combat_T2/DA_UIMetaData_Augment_Combat_T2", null, "UIGameplayItemMetaDataItem_0", -10, null, ItemNamesNs, "ID_ITEMNAMES_AUGMENT_COMBAT_T2", null, ItemDescNs, "ID_ITEMDESC_AUGMENT_COMBAT_T2", null, 3, ["UI.ItemClassification.Category.Augment"], "/Game/Pioneer/Items/Augment/Combat/Combat_T2/T_UI_Icon_Augment_Combat_T2.T_UI_Icon_Augment_Combat_T2", "/Game/Pioneer/Items/Augment/Combat/Combat_T2/T_UI_Icon_Augment_Combat_T2.T_UI_Icon_Augment_Combat_T2"),
        new("DA_UIMetaData_Augment_Combat_T3_Aggressive", "/Game/Pioneer/Items/Augment/Combat/Combat_T3_Aggressive/DA_UIMetaData_Augment_Combat_T3_Aggressive", null, "UIGameplayItemMetaDataItem_0", -10, null, ItemNamesNs, "ID_ITEMNAMES_AUGMENT_COMBAT_T3_AGGRESSIVE", null, ItemDescNs, "ID_ITEMDESC_AUGMENT_COMBAT_T3_AGGRESSIVE", null, 4, ["UI.ItemClassification.Category.Augment"], "/Game/Pioneer/Items/Augment/Combat/Combat_T3_Aggressive/T_UI_Icon_Augment_Combat_T3_Aggressive.T_UI_Icon_Augment_Combat_T3_Aggressive", "/Game/Pioneer/Items/Augment/Combat/Combat_T3_Aggressive/T_UI_Icon_Augment_Combat_T3_Aggressive.T_UI_Icon_Augment_Combat_T3_Aggressive"),
        new("DA_UIMetaData_Augment_Combat_T3_Flanking", "/Game/Pioneer/Items/Augment/Combat/Combat_T3_Flanking/DA_UIMetaData_Augment_Combat_T3_Flanking", null, "UIGameplayItemMetaDataItem_0", -10, null, ItemNamesNs, "ID_ITEMNAMES_AUGMENT_COMBAT_T3_FLANKING", null, ItemDescNs, "ID_ITEMDESC_AUGMENT_COMBAT_T3_FLANKING", null, 4, ["UI.ItemClassification.Category.Augment"], "/Game/Pioneer/Items/Augment/Combat/Combat_T3_Flanking/T_UI_Icon_Augment_Combat_T3_Flanking.T_UI_Icon_Augment_Combat_T3_Flanking", "/Game/Pioneer/Items/Augment/Combat/Combat_T3_Flanking/T_UI_Icon_Augment_Combat_T3_Flanking.T_UI_Icon_Augment_Combat_T3_Flanking"),
        new("DA_UIMetaData_Augment_Looting_FreeLoadout", "/Game/Pioneer/Items/Augment/Looting/Looting_FreeLoadout/DA_UIMetaData_Augment_Looting_FreeLoadout", null, "UIGameplayItemMetaDataItem_0", -10, null, ItemNamesNs, "ID_ITEMNAMES_AUGMENT_FREELOADOUT", null, ItemDescNs, "ID_ITEMDESC_AUGMENT_FREELOADOUT", null, 1, ["UI.ItemClassification.Category.Augment"], "/Game/Pioneer/Items/Augment/Looting/Looting_FreeLoadout/T_UI_Icon_Augment_Looting_FreeLoadout.T_UI_Icon_Augment_Looting_FreeLoadout", "/Game/Pioneer/Items/Augment/Looting/Looting_FreeLoadout/T_UI_Icon_Augment_Looting_FreeLoadout.T_UI_Icon_Augment_Looting_FreeLoadout"),
        new("DA_UIMetaData_Augment_Looting_T1", "/Game/Pioneer/Items/Augment/Looting/Looting_T1/DA_UIMetaData_Augment_Looting_T1", null, "UIGameplayItemMetaDataItem_0", -10, null, ItemNamesNs, "ID_ITEMNAMES_AUGMENT_LOOTING_T1", null, ItemDescNs, "ID_ITEMDESC_AUGMENT_LOOTING_T1", null, 2, ["UI.ItemClassification.Category.Augment"], "/Game/Pioneer/Items/Augment/Looting/Looting_T1/T_UI_Icon_Augment_Looting_T1.T_UI_Icon_Augment_Looting_T1", "/Game/Pioneer/Items/Augment/Looting/Looting_T1/T_UI_Icon_Augment_Looting_T1.T_UI_Icon_Augment_Looting_T1"),
        new("DA_UIMetaData_Augment_Looting_T2", "/Game/Pioneer/Items/Augment/Looting/Looting_T2/DA_UIMetaData_Augment_Looting_T2", null, "UIGameplayItemMetaDataItem_0", -10, null, ItemNamesNs, "ID_ITEMNAMES_AUGMENT_LOOTING_T2", null, ItemDescNs, "ID_ITEMDESC_AUGMENT_LOOTING_T2", null, 3, ["UI.ItemClassification.Category.Augment"], "/Game/Pioneer/Items/Augment/Looting/Looting_T2/T_UI_Icon_Augment_Looting_T2.T_UI_Icon_Augment_Looting_T2", "/Game/Pioneer/Items/Augment/Looting/Looting_T2/T_UI_Icon_Augment_Looting_T2.T_UI_Icon_Augment_Looting_T2"),
        new("DA_UIMetaData_Augment_Looting_T3_Cautious", "/Game/Pioneer/Items/Augment/Looting/Looting_T3_Cautious/DA_UIMetaData_Augment_Looting_T3_Cautious", null, "UIGameplayItemMetaDataItem_0", -10, null, ItemNamesNs, "ID_ITEMNAMES_AUGMENT_LOOTING_T3_CAUTIOUS", null, ItemDescNs, "ID_ITEMDESC_AUGMENT_LOOTING_T3_CAUTIOUS", null, 4, ["UI.ItemClassification.Category.Augment"], "/Game/Pioneer/Items/Augment/Looting/Looting_T3_Cautious/T_UI_Icon_Augment_Looting_T3_Cautious.T_UI_Icon_Augment_Looting_T3_Cautious", "/Game/Pioneer/Items/Augment/Looting/Looting_T3_Cautious/T_UI_Icon_Augment_Looting_T3_Cautious.T_UI_Icon_Augment_Looting_T3_Cautious"),
    ];

    /// <summary>All 4 character-skill UI metadata definitions in batch 1.</summary>
    public static ImmutableArray<ItemsAugmentBatch1SkillUiMetaDataDefinition> SkillUiMetaDataEntries { get; } =
    [
        new("DA_UIMetaData_CharacterSkill_HealthRegen2", "/Game/Pioneer/Items/Augment/Combat/Combat_T3_Aggressive/DA_UIMetaData_CharacterSkill_HealthRegen2", null, "UICharacterSkillMetaDataItem_0", -9, null, SkillNamesNs, "ID_ITEMNAMES_AUGMENTEFFECT_HEALTHREGEN2", null, SkillDescNs, "ID_ITEMDESC_AUGMENTEFFECTS_HEALTHREGEN2", null, 2, 5, 30, "/Game/Pioneer/Items/Augment/Combat/Combat_T3_Aggressive/T_UI_Icon_HealthPlus.T_UI_Icon_HealthPlus"),
        new("DA_UIMetaData_CharacterSkill_Quickdraw", "/Game/Pioneer/Items/Augment/Combat/Combat_T3_Flanking/DA_UIMetaData_CharacterSkill_Quickdraw", null, "UICharacterSkillMetaDataItem_0", -9, null, SkillNamesNs, "ID_ITEMNAMES_AUGMENTEFFECT_QUICKDRAW", null, SkillDescNs, "ID_ITEMDESC_AUGMENTEFFECTS_QUICKDRAW", null, 33, null, null, "/Game/Pioneer/Items/Augment/Combat/Combat_T3_Flanking/T_UI_Icon_Quickdraw.T_UI_Icon_Quickdraw"),
        new("DA_UIMetaData_CharacterSkill_AntiTickField", "/Game/Pioneer/Items/Augment/Looting/Looting_T2/DA_UIMetaData_CharacterSkill_AntiTickField", null, "UICharacterSkillMetaDataItem_0", -9, null, SkillNamesNs, "ID_ITEMNAMES_AUGMENTEFFECT_ANTITICKFIELD", null, SkillDescNs, "ID_ITEMDESC_AUGMENTEFFECTS_ANTITICKFIELD", null, 1, null, null, "/Game/Pioneer/Core/UI/UI_Elements/Icons/Enemies/T_UI_Ping_Enemy_Tick.T_UI_Ping_Enemy_Tick"),
        new("DA_UIMetaData_CharacterSkill_EmergencyADDS", "/Game/Pioneer/Items/Augment/Looting/Looting_T3_Cautious/DA_UIMetaData_CharacterSkill_EmergencyADDS", null, "UICharacterSkillMetaDataItem_0", -9, null, SkillNamesNs, "ID_ITEMNAMES_AUGMENTEFFECT_EMERGENCYADDS", null, SkillDescNs, "ID_ITEMDESC_AUGMENTEFFECTS_EMERGENCYADDS", null, null, null, null, "/Game/Pioneer/Items/Augment/Looting/Looting_T3_Cautious/T_UI_Icon_ADDS.T_UI_Icon_ADDS"),
    ];
}
