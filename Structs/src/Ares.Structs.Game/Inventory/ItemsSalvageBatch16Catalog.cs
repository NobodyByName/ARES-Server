namespace Ares.Structs.Game.Inventory;

/// <summary>
/// Extracted localization entry preserving empty source strings as <see langword="null"/>.
/// </summary>
public sealed record ItemsSalvageBatch16LocalizationEntry(
    string? History,
    string? Namespace,
    string? Key,
    string? Source);

/// <summary>
/// Extracted <c>DA_Persistence_Salvage_*</c> export from <c>/Game/Pioneer/Items/Salvage/</c>.
/// </summary>
public sealed record ItemsSalvageBatch16PersistenceEntry(
    string AssetName,
    string PackagePath,
    string ExportName,
    string? IdentifierTagName,
    int AssetId);

/// <summary>
/// Extracted <c>UIGameplayItemMetaDataItem_0</c> export from <c>/Game/Pioneer/Items/Salvage/</c>.
/// </summary>
public sealed record ItemsSalvageBatch16UiMetadataEntry(
    string AssetName,
    string PackagePath,
    string ExportName,
    string? PersistenceDataAsset,
    ItemsSalvageBatch16LocalizationEntry? ItemName,
    ItemsSalvageBatch16LocalizationEntry? Description,
    int? QualityLevel,
    IReadOnlyList<string> DisplayTags,
    string? IconPath,
    string? BigIconPath);

/// <summary>
/// Undecoded outer <c>UIMetaDataAsset</c> export preserved with <see langword="null"/> properties.
/// </summary>
public sealed record ItemsSalvageBatch16UndecodedExportEntry(
    string AssetName,
    string PackagePath,
    string ExportName,
    int SerialSize,
    string SchemaStatus,
    string? Properties);

/// <summary>
/// Verified catalog for extracted batch 16 from <c>/Game/Pioneer/Items/Salvage/</c> (25 packages / 28 exports).
/// </summary>
public static class ItemsSalvageBatch16Catalog
{
    public const int PackageCount = 25;
    public const int ExportCount = 28;
    public const int CompleteExportCount = 25;
    public const int UndecodedExportCount = 3;

    public static IReadOnlyList<ItemsSalvageBatch16PersistenceEntry> PersistenceEntries { get; } =
    [
        new("DA_Persistence_Salvage_Meta_Item_Apollo01", "/Game/Pioneer/Items/Salvage/Meta_Item_Apollo01/DA_Persistence_Salvage_Meta_Item_Apollo01", "DA_Persistence_Salvage_Meta_Item_Apollo01", "Online.Item.Salvage.Meta_Item_Apollo01", 1364087612),
        new("DA_Persistence_Salvage_Meta_Item_Apollo02", "/Game/Pioneer/Items/Salvage/Meta_Item_Apollo02/DA_Persistence_Salvage_Meta_Item_Apollo02", "DA_Persistence_Salvage_Meta_Item_Apollo02", "Online.Item.Salvage.Meta_Item_Apollo02", 256442248),
        new("DA_Persistence_Salvage_Meta_Item_ChamberExpansion", "/Game/Pioneer/Items/Salvage/Meta_Item_ChamberExpansion/DA_Persistence_Salvage_Meta_Item_ChamberExpansion", "DA_Persistence_Salvage_Meta_Item_ChamberExpansion", "Online.Item.Salvage.Meta_Item_ChamberExpansion", 687730690),
        new("DA_Persistence_Salvage_Meta_Item_ChamberStation", "/Game/Pioneer/Items/Salvage/Meta_Item_ChamberStation/DA_Persistence_Salvage_Meta_Item_ChamberStation", "DA_Persistence_Salvage_Meta_Item_ChamberStation", "Online.Item.Salvage.Meta_Item_ChamberStation", -35100600),
        new("DA_Persistence_Salvage_Meta_Item_EnteringArcRaidMarker", "/Game/Pioneer/Items/Salvage/Meta_Item_EnteringArcRaidMarker/DA_Persistence_Salvage_Meta_Item_EnteringArcRaidMarker", "DA_Persistence_Salvage_Meta_Item_EnteringArcRaidMarker", "Online.Item.Salvage.Meta_Item_EnteringArcRaidMarker", 389111805),
        new("DA_Persistence_Salvage_Meta_Item_FirstQuest", "/Game/Pioneer/Items/Salvage/Meta_Item_FirstQuest/DA_Persistence_Salvage_Meta_Item_FirstQuest", "DA_Persistence_Salvage_Meta_Item_FirstQuest", "Online.Item.Salvage.Meta_Item_FirstQuest", -1230622859),
        new("DA_Persistence_Salvage_Meta_Item_InArcRaidMarker", "/Game/Pioneer/Items/Salvage/Meta_Item_InArcRaidMarker/DA_Persistence_Salvage_Meta_Item_InArcRaidMarker", "DA_Persistence_Salvage_Meta_Item_InArcRaidMarker", "Online.Item.Salvage.Meta_Item_InArcRaidMarker", -1266964925),
        new("DA_Persistence_Salvage_Meta_Item_InSessionMarker", "/Game/Pioneer/Items/Salvage/Meta_Item_InSessionMarker/DA_Persistence_Salvage_Meta_Item_InSessionMarker", "DA_Persistence_Salvage_Meta_Item_InSessionMarker", "Online.Item.Salvage.Meta_Item_InSessionMarker", 537475773),
        new("DA_Persistence_Salvage_Meta_Item_ItemBenchBuiltInChamber", "/Game/Pioneer/Items/Salvage/Meta_Item_ItemBenchBuiltInChamber/DA_Persistence_Salvage_Meta_Item_ItemBenchBuiltInChamber", "DA_Persistence_Salvage_Meta_Item_ItemBenchBuiltInChamber", "Online.Item.Salvage.Meta_Item_ItemBenchBuiltInChamber", 158114219),
        new("DA_Persistence_Salvage_Meta_Item_Lance01", "/Game/Pioneer/Items/Salvage/Meta_Item_Lance01/DA_Persistence_Salvage_Meta_Item_Lance01", "DA_Persistence_Salvage_Meta_Item_Lance01", "Online.Item.Salvage.Meta_Item_Lance01", 1102210077),
        new("DA_Persistence_Salvage_Meta_Item_Lance02", "/Game/Pioneer/Items/Salvage/Meta_Item_Lance02/DA_Persistence_Salvage_Meta_Item_Lance02", "DA_Persistence_Salvage_Meta_Item_Lance02", "Online.Item.Salvage.Meta_Item_Lance02", 369851387),
        new("DA_Persistence_Salvage_Meta_Item_QuestCompleted", "/Game/Pioneer/Items/Salvage/Meta_Item_QuestCompleted/DA_Persistence_Salvage_Meta_Item_QuestCompleted", "DA_Persistence_Salvage_Meta_Item_QuestCompleted", "Online.Item.Salvage.Meta_Item_QuestCompleted", 286181571),
        new("DA_Persistence_Salvage_Meta_Item_Shani01", "/Game/Pioneer/Items/Salvage/Meta_Item_Shani01/DA_Persistence_Salvage_Meta_Item_Shani01", "DA_Persistence_Salvage_Meta_Item_Shani01", "Online.Item.Salvage.Meta_Item_Shani01", 379792900),
        new("DA_Persistence_Salvage_Meta_Item_Shani02", "/Game/Pioneer/Items/Salvage/Meta_Item_Shani02/DA_Persistence_Salvage_Meta_Item_Shani02", "DA_Persistence_Salvage_Meta_Item_Shani02", "Online.Item.Salvage.Meta_Item_Shani02", -849393299),
        new("DA_Persistence_Salvage_Meta_Item_Shani03", "/Game/Pioneer/Items/Salvage/Meta_Item_Shani03/DA_Persistence_Salvage_Meta_Item_Shani03", "DA_Persistence_Salvage_Meta_Item_Shani03", "Online.Item.Salvage.Meta_Item_Shani03", -2127209349),
        new("DA_Persistence_Salvage_Meta_Item_SmelterBuiltInChamber", "/Game/Pioneer/Items/Salvage/Meta_Item_SmelterBuiltInChamber/DA_Persistence_Salvage_Meta_Item_SmelterBuiltInChamber", "DA_Persistence_Salvage_Meta_Item_SmelterBuiltInChamber", "Online.Item.Salvage.Meta_Item_SmelterBuiltInChamber", -1086994481),
        new("DA_Persistence_Salvage_Meta_Item_StationUpgrade", "/Game/Pioneer/Items/Salvage/Meta_Item_StationUpgrade/DA_Persistence_Salvage_Meta_Item_StationUpgrade", "DA_Persistence_Salvage_Meta_Item_StationUpgrade", "Online.Item.Salvage.Meta_Item_StationUpgrade", 346342039),
        new("DA_Persistence_Salvage_Meta_Item_TheDamUnlock", "/Game/Pioneer/Items/Salvage/Meta_Item_TheDamUnlock/DA_Persistence_Salvage_Meta_Item_TheDamUnlock", "DA_Persistence_Salvage_Meta_Item_TheDamUnlock", "Online.Item.Salvage.Meta_Item_TheDamUnlock", -1443640176),
        new("DA_Persistence_Salvage_MetalBrackets", "/Game/Pioneer/Items/Salvage/MetalBrackets/DA_Persistence_Salvage_MetalBrackets", "DA_Persistence_Salvage_MetalBrackets", "Online.Item.Salvage.MetalBrackets", -959674358),
        new("DA_Persistence_Salvage_Microscope", "/Game/Pioneer/Items/Salvage/Microscope/DA_Persistence_Salvage_Microscope", "DA_Persistence_Salvage_Microscope", "Online.Item.Salvage.Microscope", -157659864),
        new("DA_Persistence_Salvage_MiniCentrifuge", "/Game/Pioneer/Items/Salvage/MiniCentrifuge/DA_Persistence_Salvage_MiniCentrifuge", "DA_Persistence_Salvage_MiniCentrifuge", "Online.Item.Salvage.MiniCentrifuge", -1592298341),
        new("DA_Persistence_Salvage_ModComponents", "/Game/Pioneer/Items/Salvage/ModComponents/DA_Persistence_Salvage_ModComponents", "DA_Persistence_Salvage_ModComponents", "Online.Item.Salvage.ModComponents", 464233263),
    ];

    public static IReadOnlyList<ItemsSalvageBatch16UiMetadataEntry> UiMetadataEntries { get; } =
    [
        new("DA_UIMetaData_Salvage_MetalBrackets", "/Game/Pioneer/Items/Salvage/MetalBrackets/DA_UIMetaData_Salvage_MetalBrackets", "UIGameplayItemMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemNames.ST_ItemNames", "ID_ITEMNAMES_METAL_BRACKETS", null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_UseIndicators.ST_ItemDescriptions_UseIndicators", "ID_ITEMDESC_RECYCLINGSCRAP", null), 2, ["UI.ItemClassification.Theme.Mechanical", "UI.ItemClassification.Theme.Electrical", "UI.ItemClassification.Category.CraftingMaterial.Recyclable"], "/Game/Pioneer/Items/Salvage/MetalBrackets/T_UI_Icon_Salvage_MetalBrackets.T_UI_Icon_Salvage_MetalBrackets", "/Game/Pioneer/Items/Salvage/MetalBrackets/T_UI_Icon_Salvage_MetalBrackets.T_UI_Icon_Salvage_MetalBrackets"),
        new("DA_UIMetaData_Salvage_Microscope", "/Game/Pioneer/Items/Salvage/Microscope/DA_UIMetaData_Salvage_Microscope", "UIGameplayItemMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemNames.ST_ItemNames", "ID_ITEMNAMES_MICROSCOPE", null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_UseIndicators.ST_ItemDescriptions_UseIndicators", "ID_ITEMDESC_RECYCLINGBROAD", null), 3, ["UI.ItemClassification.Theme.Exodus", "UI.ItemClassification.Category.CraftingMaterial.Recyclable"], "/Game/Pioneer/Items/Salvage/Microscope/T_UI_Icon_Salvage_Microscope.T_UI_Icon_Salvage_Microscope", "/Game/Pioneer/Items/Salvage/Microscope/T_UI_Icon_Salvage_Microscope.T_UI_Icon_Salvage_Microscope"),
        new("DA_UIMetaData_Salvage_MiniCentrifuge", "/Game/Pioneer/Items/Salvage/MiniCentrifuge/DA_UIMetaData_Salvage_MiniCentrifuge", "UIGameplayItemMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemNames.ST_ItemNames", "ID_ITEMNAMES_MINI_CENTRIFUGE", null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_UseIndicators.ST_ItemDescriptions_UseIndicators", "ID_ITEMDESC_RECYCLINGBROAD", null), 3, ["UI.ItemClassification.Theme.Exodus", "UI.ItemClassification.Category.CraftingMaterial.Recyclable"], "/Game/Pioneer/Items/Salvage/MiniCentrifuge/T_UI_Icon_Salvage_MiniCentrifuge.T_UI_Icon_Salvage_MiniCentrifuge", "/Game/Pioneer/Items/Salvage/MiniCentrifuge/T_UI_Icon_Salvage_MiniCentrifuge.T_UI_Icon_Salvage_MiniCentrifuge"),
    ];

    public static IReadOnlyList<ItemsSalvageBatch16UndecodedExportEntry> UndecodedExports { get; } =
    [
        new("DA_UIMetaData_Salvage_MetalBrackets", "/Game/Pioneer/Items/Salvage/MetalBrackets/DA_UIMetaData_Salvage_MetalBrackets", "DA_UIMetaData_Salvage_MetalBrackets", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetaData_Salvage_Microscope", "/Game/Pioneer/Items/Salvage/Microscope/DA_UIMetaData_Salvage_Microscope", "DA_UIMetaData_Salvage_Microscope", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetaData_Salvage_MiniCentrifuge", "/Game/Pioneer/Items/Salvage/MiniCentrifuge/DA_UIMetaData_Salvage_MiniCentrifuge", "DA_UIMetaData_Salvage_MiniCentrifuge", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
    ];
}
