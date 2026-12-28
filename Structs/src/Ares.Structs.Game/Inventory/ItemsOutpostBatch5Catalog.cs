namespace Ares.Structs.Game.Inventory;

/// <summary>
/// Extracted localization entry preserving empty source strings as <see langword="null"/>.
/// </summary>
public sealed record ItemsOutpostBatch5LocalizationEntry(
    string? History,
    string? Namespace,
    string? Key,
    string? Source);

/// <summary>
/// Extracted <c>DA_Persistence_OutpostFurniture_*</c> export from <c>/Game/Pioneer/Items/Outpost/</c>.
/// </summary>
public sealed record ItemsOutpostBatch5PersistenceEntry(
    string AssetName,
    string PackagePath,
    string ExportName,
    string? IdentifierTagName,
    int AssetId);

/// <summary>
/// Extracted <c>DA_OutpostFurniture_*</c> export from <c>/Game/Pioneer/Items/Outpost/</c>.
/// </summary>
public sealed record ItemsOutpostBatch5FurnitureEntry(
    string AssetName,
    string PackagePath,
    string ExportName,
    int ItemType,
    string? ActorClassPath,
    bool? AutomaticallyCalculateSizeTags,
    string? PersistenceDataAsset,
    IReadOnlyList<string> Tags,
    int DevelopmentAvailability);

/// <summary>
/// Extracted <c>UIOutpostItemMetaDataItem_0</c> export from <c>/Game/Pioneer/Items/Outpost/</c>.
/// </summary>
public sealed record ItemsOutpostBatch5UiMetadataEntry(
    string AssetName,
    string PackagePath,
    string ExportName,
    string? PersistenceDataAsset,
    string? IconPath,
    ItemsOutpostBatch5LocalizationEntry? DisplayName,
    IReadOnlyList<string> DisplayTags,
    int? QualityLevel);

/// <summary>
/// Undecoded outer <c>UIMetaDataAsset</c> export preserved with <see langword="null"/> properties.
/// </summary>
public sealed record ItemsOutpostBatch5UndecodedExportEntry(
    string AssetName,
    string PackagePath,
    string ExportName,
    int SerialSize,
    string SchemaStatus,
    string? Properties);

/// <summary>
/// Verified catalog for extracted batch 5 from <c>/Game/Pioneer/Items/Outpost/</c> (25 packages / 38 exports).
/// </summary>
public static class ItemsOutpostBatch5Catalog
{
    public const int PackageCount = 25;
    public const int ExportCount = 38;
    public const int CompleteExportCount = 25;
    public const int UndecodedExportCount = 13;

    public static IReadOnlyList<ItemsOutpostBatch5PersistenceEntry> PersistenceEntries { get; } =
    [
        new("DA_Persistence_OutpostFurniture_DebrisDraped_01", "/Game/Pioneer/Items/Outpost/Furniture/DebrisDraped_01/DA_Persistence_OutpostFurniture_DebrisDraped_01", "DA_Persistence_OutpostFurniture_DebrisDraped_01", "Online.Item.OutpostFurniture.DebrisDraped_01", -980443450),
        new("DA_Persistence_OutpostFurniture_DebrisDraped_02", "/Game/Pioneer/Items/Outpost/Furniture/DebrisDraped_02/DA_Persistence_OutpostFurniture_DebrisDraped_02", "DA_Persistence_OutpostFurniture_DebrisDraped_02", "Online.Item.OutpostFurniture.DebrisDraped_02", -85434166),
        new("DA_Persistence_OutpostFurniture_DebrisDraped_03", "/Game/Pioneer/Items/Outpost/Furniture/DebrisDraped_03/DA_Persistence_OutpostFurniture_DebrisDraped_03", "DA_Persistence_OutpostFurniture_DebrisDraped_03", "Online.Item.OutpostFurniture.DebrisDraped_03", -701560967),
        new("DA_Persistence_OutpostFurniture_DebrisDraped_04", "/Game/Pioneer/Items/Outpost/Furniture/DebrisDraped_04/DA_Persistence_OutpostFurniture_DebrisDraped_04", "DA_Persistence_OutpostFurniture_DebrisDraped_04", "Online.Item.OutpostFurniture.DebrisDraped_04", 2022667991),
        new("DA_Persistence_OutpostFurniture_DebrisDraped_05", "/Game/Pioneer/Items/Outpost/Furniture/DebrisDraped_05/DA_Persistence_OutpostFurniture_DebrisDraped_05", "DA_Persistence_OutpostFurniture_DebrisDraped_05", "Online.Item.OutpostFurniture.DebrisDraped_05", -1913549078),
        new("DA_Persistence_OutpostFurniture_DebrisDraped_06", "/Game/Pioneer/Items/Outpost/Furniture/DebrisDraped_06/DA_Persistence_OutpostFurniture_DebrisDraped_06", "DA_Persistence_OutpostFurniture_DebrisDraped_06", "Online.Item.OutpostFurniture.DebrisDraped_06", -1675953758),
    ];

    public static IReadOnlyList<ItemsOutpostBatch5FurnitureEntry> FurnitureEntries { get; } =
    [
        new("DA_OutpostFurniture_DebrisDraped_01", "/Game/Pioneer/Items/Outpost/Furniture/DebrisDraped_01/DA_OutpostFurniture_DebrisDraped_01", "DA_OutpostFurniture_DebrisDraped_01", 1, "/Game/Pioneer/Environment/Props/CulturalArchives/DebrisDraped_01/BP_SM_DebrisDraped_01.BP_SM_DebrisDraped_01_C", false, null, ["Outpost.ItemType.Furniture.Floor", "Outpost.Furniture.Junk", "Outpost.ItemSize.X.100", "Outpost.ItemSize.Y.100", "Online.Release.2.0"], 2),
        new("DA_OutpostFurniture_DebrisDraped_02", "/Game/Pioneer/Items/Outpost/Furniture/DebrisDraped_02/DA_OutpostFurniture_DebrisDraped_02", "DA_OutpostFurniture_DebrisDraped_02", 1, "/Game/Pioneer/Environment/Props/CulturalArchives/DebrisDraped_01/BP_SM_DebrisDraped_02.BP_SM_DebrisDraped_02_C", false, null, ["Outpost.ItemType.Furniture.Floor", "Outpost.Furniture.Junk", "Outpost.ItemSize.X.200", "Outpost.ItemSize.Y.200", "Online.Release.2.0"], 2),
        new("DA_OutpostFurniture_DebrisDraped_03", "/Game/Pioneer/Items/Outpost/Furniture/DebrisDraped_03/DA_OutpostFurniture_DebrisDraped_03", "DA_OutpostFurniture_DebrisDraped_03", 1, "/Game/Pioneer/Environment/Props/CulturalArchives/DebrisDraped_01/BP_SM_DebrisDraped_03.BP_SM_DebrisDraped_03_C", null, null, ["Outpost.ItemType.Furniture.Floor", "Outpost.Furniture.Junk", "Outpost.ItemSize.X.200", "Outpost.ItemSize.Y.300", "Online.Release.2.0"], 2),
        new("DA_OutpostFurniture_DebrisDraped_04", "/Game/Pioneer/Items/Outpost/Furniture/DebrisDraped_04/DA_OutpostFurniture_DebrisDraped_04", "DA_OutpostFurniture_DebrisDraped_04", 1, "/Game/Pioneer/Environment/Props/CulturalArchives/DebrisDraped_01/BP_SM_DebrisDraped_04.BP_SM_DebrisDraped_04_C", false, null, ["Outpost.ItemType.Furniture.Floor", "Outpost.Furniture.Junk", "Outpost.ItemSize.X.200", "Outpost.ItemSize.Y.300", "Online.Release.2.0"], 2),
        new("DA_OutpostFurniture_DebrisDraped_05", "/Game/Pioneer/Items/Outpost/Furniture/DebrisDraped_05/DA_OutpostFurniture_DebrisDraped_05", "DA_OutpostFurniture_DebrisDraped_05", 1, "/Game/Pioneer/Environment/Props/CulturalArchives/DebrisDraped_01/BP_SM_DebrisDraped_05.BP_SM_DebrisDraped_05_C", false, null, ["Outpost.ItemType.Furniture.Floor", "Outpost.Furniture.Junk", "Outpost.ItemSize.X.200", "Outpost.ItemSize.Y.200", "Online.Release.2.0"], 2),
        new("DA_OutpostFurniture_DebrisDraped_06", "/Game/Pioneer/Items/Outpost/Furniture/DebrisDraped_06/DA_OutpostFurniture_DebrisDraped_06", "DA_OutpostFurniture_DebrisDraped_06", 1, "/Game/Pioneer/Environment/Props/CulturalArchives/DebrisDraped_01/BP_SM_DebrisDraped_06.BP_SM_DebrisDraped_06_C", false, null, ["Outpost.ItemType.Furniture.Floor", "Outpost.Furniture.Junk", "Outpost.ItemSize.X.200", "Outpost.ItemSize.Y.200", "Online.Release.2.0"], 2),
    ];

    public static IReadOnlyList<ItemsOutpostBatch5UiMetadataEntry> UiMetadataEntries { get; } =
    [
        new("DA_UIMetaData_Outpost_Furniture_Res_Table_01_A", "/Game/Pioneer/Items/Outpost/Furniture/DA_UIMetaData_Outpost_Furniture_Res_Table_01_A", "UIOutpostItemMetaDataItem_0", null, "/Game/Pioneer/Items/Outpost/Furniture/T_UI_Icon_Outpost_Furniture_Res_Table_01_A.T_UI_Icon_Outpost_Furniture_Res_Table_01_A", new ItemsOutpostBatch5LocalizationEntry("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_Outpost_Furniture.ST_Outpost_Furniture", "ID_OUTPOST_FURNITURE_RES_TABLE_01_A", null), ["UI.ItemClassification.Category.Furniture.Tables"], 1),
        new("DA_UIMetaData_Outpost_Furniture_Res_Table_02_A", "/Game/Pioneer/Items/Outpost/Furniture/DA_UIMetaData_Outpost_Furniture_Res_Table_02_A", "UIOutpostItemMetaDataItem_0", null, "/Game/Pioneer/Items/Outpost/Furniture/T_UI_Icon_Outpost_Furniture_Res_Table_02_A.T_UI_Icon_Outpost_Furniture_Res_Table_02_A", new ItemsOutpostBatch5LocalizationEntry("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_Outpost_Furniture.ST_Outpost_Furniture", "ID_OUTPOST_FURNITURE_RES_TABLE_02_A", null), ["UI.ItemClassification.Category.Furniture.Tables"], 2),
        new("DA_UIMetaData_Outpost_Furniture_Res_Table_03_A", "/Game/Pioneer/Items/Outpost/Furniture/DA_UIMetaData_Outpost_Furniture_Res_Table_03_A", "UIOutpostItemMetaDataItem_0", null, "/Game/Pioneer/Items/Outpost/Furniture/T_UI_Icon_Outpost_Furniture_Res_Table_03_A.T_UI_Icon_Outpost_Furniture_Res_Table_03_A", new ItemsOutpostBatch5LocalizationEntry("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_Outpost_Furniture.ST_Outpost_Furniture", "ID_OUTPOST_FURNITURE_RES_TABLE_03_A", null), ["UI.ItemClassification.Category.Furniture.Tables"], 3),
        new("DA_UIMetaData_Outpost_Furniture_Rsr_Chair_01_A", "/Game/Pioneer/Items/Outpost/Furniture/DA_UIMetaData_Outpost_Furniture_Rsr_Chair_01_A", "UIOutpostItemMetaDataItem_0", null, "/Game/Pioneer/Items/Outpost/Furniture/T_UI_Icon_Outpost_Furniture_Rsr_Chair_01_A.T_UI_Icon_Outpost_Furniture_Rsr_Chair_01_A", new ItemsOutpostBatch5LocalizationEntry("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_Outpost_Furniture.ST_Outpost_Furniture", "ID_OUTPOST_FURNITURE_RSR_CHAIR_01_A", null), ["UI.ItemClassification.Category.Furniture.Seating"], 1),
        new("DA_UIMetaData_Outpost_Furniture_Rsr_Chair_02_A", "/Game/Pioneer/Items/Outpost/Furniture/DA_UIMetaData_Outpost_Furniture_Rsr_Chair_02_A", "UIOutpostItemMetaDataItem_0", null, "/Game/Pioneer/Items/Outpost/Furniture/T_UI_Icon_Outpost_Furniture_Rsr_Chair_02_A.T_UI_Icon_Outpost_Furniture_Rsr_Chair_02_A", new ItemsOutpostBatch5LocalizationEntry("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_Outpost_Furniture.ST_Outpost_Furniture", "ID_OUTPOST_FURNITURE_RSR_CHAIR_02_A", null), ["UI.ItemClassification.Category.Furniture.Seating"], 1),
        new("DA_UIMetaData_Outpost_Furniture_Sct_Chair_01_A", "/Game/Pioneer/Items/Outpost/Furniture/DA_UIMetaData_Outpost_Furniture_Sct_Chair_01_A", "UIOutpostItemMetaDataItem_0", null, "/Game/Pioneer/Items/Outpost/Furniture/T_UI_Icon_Outpost_Furniture_Sct_Chair_01_A.T_UI_Icon_Outpost_Furniture_Sct_Chair_01_A", new ItemsOutpostBatch5LocalizationEntry("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_Outpost_Furniture.ST_Outpost_Furniture", "ID_OUTPOST_FURNITURE_SCT_CHAIR_01_A", null), ["UI.ItemClassification.Category.Furniture.Seating"], 2),
        new("DA_UIMetaData_Outpost_Furniture_Wrh_Chair_01_A", "/Game/Pioneer/Items/Outpost/Furniture/DA_UIMetaData_Outpost_Furniture_Wrh_Chair_01_A", "UIOutpostItemMetaDataItem_0", null, "/Game/Pioneer/Items/Outpost/Furniture/T_UI_Icon_Outpost_Furniture_Wrh_Chair_01_A.T_UI_Icon_Outpost_Furniture_Wrh_Chair_01_A", new ItemsOutpostBatch5LocalizationEntry("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_Outpost_Furniture.ST_Outpost_Furniture", "ID_OUTPOST_FURNITURE_WRH_CHAIR_01_A", null), ["UI.ItemClassification.Category.Furniture.Seating"], 1),
        new("DA_UIMetaData_OutpostFurniture_DebrisDraped_01", "/Game/Pioneer/Items/Outpost/Furniture/DebrisDraped_01/DA_UIMetaData_OutpostFurniture_DebrisDraped_01", "UIOutpostItemMetaDataItem_0", null, "/Game/Pioneer/Items/Outpost/Furniture/DebrisDraped_01/T_UI_Icon_OutpostFurniture_DebrisDraped_01.T_UI_Icon_OutpostFurniture_DebrisDraped_01", new ItemsOutpostBatch5LocalizationEntry("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_Outpost_Furniture.ST_Outpost_Furniture", "ID_OUTPOST_FURNITURE_DEBRISDRAPED_01", null), ["UI.ItemClassification.Category.Furniture.Decoration"], null),
        new("DA_UIMetaData_OutpostFurniture_DebrisDraped_02", "/Game/Pioneer/Items/Outpost/Furniture/DebrisDraped_02/DA_UIMetaData_OutpostFurniture_DebrisDraped_02", "UIOutpostItemMetaDataItem_0", null, "/Game/Pioneer/Items/Outpost/Furniture/DebrisDraped_02/T_UI_Icon_OutpostFurniture_DebrisDraped_02.T_UI_Icon_OutpostFurniture_DebrisDraped_02", new ItemsOutpostBatch5LocalizationEntry("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_Outpost_Furniture.ST_Outpost_Furniture", "ID_OUTPOST_FURNITURE_DEBRISDRAPED_02", null), ["UI.ItemClassification.Category.Furniture.Decoration"], null),
        new("DA_UIMetaData_OutpostFurniture_DebrisDraped_03", "/Game/Pioneer/Items/Outpost/Furniture/DebrisDraped_03/DA_UIMetaData_OutpostFurniture_DebrisDraped_03", "UIOutpostItemMetaDataItem_0", null, "/Game/Pioneer/Items/Outpost/Furniture/DebrisDraped_03/T_UI_Icon_OutpostFurniture_DebrisDraped_03.T_UI_Icon_OutpostFurniture_DebrisDraped_03", new ItemsOutpostBatch5LocalizationEntry("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_Outpost_Furniture.ST_Outpost_Furniture", "ID_OUTPOST_FURNITURE_DEBRISDRAPED_03", null), ["UI.ItemClassification.Category.Furniture.Decoration"], null),
        new("DA_UIMetaData_OutpostFurniture_DebrisDraped_04", "/Game/Pioneer/Items/Outpost/Furniture/DebrisDraped_04/DA_UIMetaData_OutpostFurniture_DebrisDraped_04", "UIOutpostItemMetaDataItem_0", null, "/Game/Pioneer/Items/Outpost/Furniture/DebrisDraped_04/T_UI_Icon_OutpostFurniture_DebrisDraped_04.T_UI_Icon_OutpostFurniture_DebrisDraped_04", new ItemsOutpostBatch5LocalizationEntry("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_Outpost_Furniture.ST_Outpost_Furniture", "ID_OUTPOST_FURNITURE_DEBRISDRAPED_04", null), ["UI.ItemClassification.Category.Furniture.Decoration"], null),
        new("DA_UIMetaData_OutpostFurniture_DebrisDraped_05", "/Game/Pioneer/Items/Outpost/Furniture/DebrisDraped_05/DA_UIMetaData_OutpostFurniture_DebrisDraped_05", "UIOutpostItemMetaDataItem_0", null, "/Game/Pioneer/Items/Outpost/Furniture/DebrisDraped_05/T_UI_Icon_OutpostFurniture_DebrisDraped_05.T_UI_Icon_OutpostFurniture_DebrisDraped_05", new ItemsOutpostBatch5LocalizationEntry("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_Outpost_Furniture.ST_Outpost_Furniture", "ID_OUTPOST_FURNITURE_DEBRISDRAPED_05", null), ["UI.ItemClassification.Category.Furniture.Decoration"], null),
        new("DA_UIMetaData_OutpostFurniture_DebrisDraped_06", "/Game/Pioneer/Items/Outpost/Furniture/DebrisDraped_06/DA_UIMetaData_OutpostFurniture_DebrisDraped_06", "UIOutpostItemMetaDataItem_0", null, "/Game/Pioneer/Items/Outpost/Furniture/DebrisDraped_06/T_UI_Icon_OutpostFurniture_DebrisDraped_06.T_UI_Icon_OutpostFurniture_DebrisDraped_06", new ItemsOutpostBatch5LocalizationEntry("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_Outpost_Furniture.ST_Outpost_Furniture", "ID_OUTPOST_FURNITURE_DEBRISDRAPED_06", null), ["UI.ItemClassification.Category.Furniture.Decoration"], null),
    ];

    public static IReadOnlyList<ItemsOutpostBatch5UndecodedExportEntry> UndecodedExports { get; } =
    [
        new("DA_UIMetaData_Outpost_Furniture_Res_Table_01_A", "/Game/Pioneer/Items/Outpost/Furniture/DA_UIMetaData_Outpost_Furniture_Res_Table_01_A", "DA_UIMetaData_Outpost_Furniture_Res_Table_01_A", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetaData_Outpost_Furniture_Res_Table_02_A", "/Game/Pioneer/Items/Outpost/Furniture/DA_UIMetaData_Outpost_Furniture_Res_Table_02_A", "DA_UIMetaData_Outpost_Furniture_Res_Table_02_A", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetaData_Outpost_Furniture_Res_Table_03_A", "/Game/Pioneer/Items/Outpost/Furniture/DA_UIMetaData_Outpost_Furniture_Res_Table_03_A", "DA_UIMetaData_Outpost_Furniture_Res_Table_03_A", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetaData_Outpost_Furniture_Rsr_Chair_01_A", "/Game/Pioneer/Items/Outpost/Furniture/DA_UIMetaData_Outpost_Furniture_Rsr_Chair_01_A", "DA_UIMetaData_Outpost_Furniture_Rsr_Chair_01_A", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetaData_Outpost_Furniture_Rsr_Chair_02_A", "/Game/Pioneer/Items/Outpost/Furniture/DA_UIMetaData_Outpost_Furniture_Rsr_Chair_02_A", "DA_UIMetaData_Outpost_Furniture_Rsr_Chair_02_A", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetaData_Outpost_Furniture_Sct_Chair_01_A", "/Game/Pioneer/Items/Outpost/Furniture/DA_UIMetaData_Outpost_Furniture_Sct_Chair_01_A", "DA_UIMetaData_Outpost_Furniture_Sct_Chair_01_A", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetaData_Outpost_Furniture_Wrh_Chair_01_A", "/Game/Pioneer/Items/Outpost/Furniture/DA_UIMetaData_Outpost_Furniture_Wrh_Chair_01_A", "DA_UIMetaData_Outpost_Furniture_Wrh_Chair_01_A", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetaData_OutpostFurniture_DebrisDraped_01", "/Game/Pioneer/Items/Outpost/Furniture/DebrisDraped_01/DA_UIMetaData_OutpostFurniture_DebrisDraped_01", "DA_UIMetaData_OutpostFurniture_DebrisDraped_01", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetaData_OutpostFurniture_DebrisDraped_02", "/Game/Pioneer/Items/Outpost/Furniture/DebrisDraped_02/DA_UIMetaData_OutpostFurniture_DebrisDraped_02", "DA_UIMetaData_OutpostFurniture_DebrisDraped_02", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetaData_OutpostFurniture_DebrisDraped_03", "/Game/Pioneer/Items/Outpost/Furniture/DebrisDraped_03/DA_UIMetaData_OutpostFurniture_DebrisDraped_03", "DA_UIMetaData_OutpostFurniture_DebrisDraped_03", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetaData_OutpostFurniture_DebrisDraped_04", "/Game/Pioneer/Items/Outpost/Furniture/DebrisDraped_04/DA_UIMetaData_OutpostFurniture_DebrisDraped_04", "DA_UIMetaData_OutpostFurniture_DebrisDraped_04", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetaData_OutpostFurniture_DebrisDraped_05", "/Game/Pioneer/Items/Outpost/Furniture/DebrisDraped_05/DA_UIMetaData_OutpostFurniture_DebrisDraped_05", "DA_UIMetaData_OutpostFurniture_DebrisDraped_05", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetaData_OutpostFurniture_DebrisDraped_06", "/Game/Pioneer/Items/Outpost/Furniture/DebrisDraped_06/DA_UIMetaData_OutpostFurniture_DebrisDraped_06", "DA_UIMetaData_OutpostFurniture_DebrisDraped_06", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
    ];
}
