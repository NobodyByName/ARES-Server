namespace Ares.Structs.Game.Inventory;

/// <summary>
/// Extracted 3D vector value.
/// </summary>
public sealed record ItemsOutpostBatch7Vector3(double X, double Y, double Z);

/// <summary>
/// Extracted quaternion rotation value.
/// </summary>
public sealed record ItemsOutpostBatch7Quaternion(double X, double Y, double Z, double W);

/// <summary>
/// Extracted Euler rotator value.
/// </summary>
public sealed record ItemsOutpostBatch7Rotator(double Pitch, double Yaw, double Roll);

/// <summary>
/// Extracted transform preserving absent components as <see langword="null"/>.
/// </summary>
public sealed record ItemsOutpostBatch7Transform(
    ItemsOutpostBatch7Quaternion? Rotation,
    ItemsOutpostBatch7Vector3? Translation,
    ItemsOutpostBatch7Vector3? Scale3D);

/// <summary>
/// Extracted furniture slot entry preserving unresolved slot data asset refs as <see langword="null"/>.
/// </summary>
public sealed record ItemsOutpostBatch7SlotEntry(
    ItemsOutpostBatch7Vector3 Location,
    ItemsOutpostBatch7Rotator Rotation,
    string? SlotDataAsset,
    int GridOrder);

/// <summary>
/// Extracted localization entry preserving empty source strings as <see langword="null"/>.
/// </summary>
public sealed record ItemsOutpostBatch7LocalizationEntry(
    string? History,
    string? Namespace,
    string? Key,
    string? Source);

/// <summary>
/// Extracted <c>DA_*Persistence*</c> export from <c>/Game/Pioneer/Items/Outpost/</c>.
/// </summary>
public sealed record ItemsOutpostBatch7PersistenceEntry(
    string AssetName,
    string PackagePath,
    string ExportName,
    string? IdentifierTagName,
    int AssetId);

/// <summary>
/// Extracted <c>DA_Outpost*</c> export from <c>/Game/Pioneer/Items/Outpost/</c>.
/// </summary>
public sealed record ItemsOutpostBatch7FurnitureEntry(
    string AssetName,
    string PackagePath,
    string ExportName,
    int ItemType,
    string? ActorClassPath,
    ItemsOutpostBatch7Transform? OffsetTransform,
    ItemsOutpostBatch7Vector3? SlotAlignment,
    double? RandomYawRange,
    IReadOnlyList<ItemsOutpostBatch7SlotEntry> Slots,
    bool? AutomaticallyCalculateSizeTags,
    bool? OverrideSlotCameraTransformFlag,
    ItemsOutpostBatch7Transform? OverrideSlotCameraTransform,
    string? PersistenceDataAsset,
    IReadOnlyList<string> Tags,
    int DevelopmentAvailability);

/// <summary>
/// Extracted <c>UIOutpostItemMetaDataItem_0</c> export from <c>/Game/Pioneer/Items/Outpost/</c>.
/// </summary>
public sealed record ItemsOutpostBatch7UiMetadataEntry(
    string AssetName,
    string PackagePath,
    string ExportName,
    string? PersistenceDataAsset,
    string? IconPath,
    ItemsOutpostBatch7LocalizationEntry? DisplayName,
    IReadOnlyList<string> DisplayTags,
    int? QualityLevel);

/// <summary>
/// Undecoded outer <c>UIMetaDataAsset</c> export preserved with <see langword="null"/> properties.
/// </summary>
public sealed record ItemsOutpostBatch7UndecodedExportEntry(
    string AssetName,
    string PackagePath,
    string ExportName,
    int SerialSize,
    string SchemaStatus,
    string? Properties);

/// <summary>
/// Verified catalog for extracted batch 7 from <c>/Game/Pioneer/Items/Outpost/</c> (25 packages / 34 exports).
/// </summary>
public static class ItemsOutpostBatch7Catalog
{
    public const int PackageCount = 25;
    public const int ExportCount = 34;
    public const int CompleteExportCount = 25;
    public const int UndecodedExportCount = 9;

    public static IReadOnlyList<ItemsOutpostBatch7PersistenceEntry> PersistenceEntries { get; } =
    [
        new("DA_Outpost_Furniture_RaiderDen_Bed_01_Persistence", "/Game/Pioneer/Items/Outpost/Furniture/RaiderDen_Bed_01/DA_Outpost_Furniture_RaiderDen_Bed_01_Persistence", "DA_Outpost_Furniture_RaiderDen_Bed_01_Persistence", "Online.Outpost.Furniture.RaiderDen_Bed_01", -1004600142),
        new("DA_Outpost_Furniture_RaiderDen_Bed_02_Persistence", "/Game/Pioneer/Items/Outpost/Furniture/RaiderDen_Bed_02/DA_Outpost_Furniture_RaiderDen_Bed_02_Persistence", "DA_Outpost_Furniture_RaiderDen_Bed_02_Persistence", "Online.Outpost.Furniture.RaiderDen_Bed_02", -1966576692),
        new("DA_Outpost_Furniture_RaiderDen_Bed_03_Persistence", "/Game/Pioneer/Items/Outpost/Furniture/RaiderDen_Bed_03/DA_Outpost_Furniture_RaiderDen_Bed_03_Persistence", "DA_Outpost_Furniture_RaiderDen_Bed_03_Persistence", "Online.Outpost.Furniture.RaiderDen_Bed_03", 1604440024),
        new("DA_Outpost_Furniture_RaiderDen_Bed_04_Persistence", "/Game/Pioneer/Items/Outpost/Furniture/RaiderDen_Bed_04/DA_Outpost_Furniture_RaiderDen_Bed_04_Persistence", "DA_Outpost_Furniture_RaiderDen_Bed_04_Persistence", "Online.Outpost.Furniture.RaiderDen_Bed_04", -1679535671),
        new("DA_Persistence_OutpostFurniture_RaiderDen_Shelves_01", "/Game/Pioneer/Items/Outpost/Furniture/RaiderDen_Shelves_01/DA_Persistence_OutpostFurniture_RaiderDen_Shelves_01", "DA_Persistence_OutpostFurniture_RaiderDen_Shelves_01", "Online.Item.OutpostFurniture.RaiderDen_Shelves_01", 1478008581),
        new("DA_Persistence_OutpostFurniture_RaiderDen_Shelves_02", "/Game/Pioneer/Items/Outpost/Furniture/RaiderDen_Shelves_02/DA_Persistence_OutpostFurniture_RaiderDen_Shelves_02", "DA_Persistence_OutpostFurniture_RaiderDen_Shelves_02", "Online.Item.OutpostFurniture.RaiderDen_Shelves_02", 534667454),
        new("DA_Persistence_OutpostFurniture_RaiderDen_Shelves_03", "/Game/Pioneer/Items/Outpost/Furniture/RaiderDen_Shelves_03/DA_Persistence_OutpostFurniture_RaiderDen_Shelves_03", "DA_Persistence_OutpostFurniture_RaiderDen_Shelves_03", "Online.Item.OutpostFurniture.RaiderDen_Shelves_03", 1841777015),
        new("DA_Persistence_OutpostFurniture_RaiderDen_Shelves_04", "/Game/Pioneer/Items/Outpost/Furniture/RaiderDen_Shelves_04/DA_Persistence_OutpostFurniture_RaiderDen_Shelves_04", "DA_Persistence_OutpostFurniture_RaiderDen_Shelves_04", "Online.Item.OutpostFurniture.RaiderDen_Shelves_04", -1399585910),
    ];

    public static IReadOnlyList<ItemsOutpostBatch7FurnitureEntry> FurnitureEntries { get; } =
    [
        new("DA_Outpost_Furniture_RaiderDen_Bed_01", "/Game/Pioneer/Items/Outpost/Furniture/RaiderDen_Bed_01/DA_Outpost_Furniture_RaiderDen_Bed_01", "DA_Outpost_Furniture_RaiderDen_Bed_01", 1, "/Game/Pioneer/Items/Outpost/Furniture/RaiderDen_Bed_01/BP_RaiderDenItem_Bed_01_Outpost.BP_RaiderDenItem_Bed_01_Outpost_C", null, new ItemsOutpostBatch7Vector3(-1, 0, 0), 0, [], false, true, new ItemsOutpostBatch7Transform(new ItemsOutpostBatch7Quaternion(0.17628452544743048, 0.073019441276830729, -0.90690526334399879, 0.37565245986462775), new ItemsOutpostBatch7Vector3(356.56301390572253, 183.52293531818952, 172.74932288424856), null), null, ["Outpost.Furniture.Bed", "Outpost.ItemType.Furniture.Floor", "Outpost.ItemSize.X.300", "Outpost.ItemSize.Y.200", "Online.Release.2.0"], 2),
        new("DA_Outpost_Furniture_RaiderDen_Bed_02", "/Game/Pioneer/Items/Outpost/Furniture/RaiderDen_Bed_02/DA_Outpost_Furniture_RaiderDen_Bed_02", "DA_Outpost_Furniture_RaiderDen_Bed_02", 1, "/Game/Pioneer/Items/Outpost/Furniture/RaiderDen_Bed_02/BP_RaiderDenItem_Bed_02_Outpost.BP_RaiderDenItem_Bed_02_Outpost_C", null, new ItemsOutpostBatch7Vector3(-1, 0, 0), 0, [], false, null, null, null, ["Outpost.Furniture.Bed", "Outpost.ItemType.Furniture.Floor", "Outpost.ItemSize.X.300", "Outpost.ItemSize.Y.200", "Online.Release.2.0"], 2),
        new("DA_Outpost_Furniture_RaiderDen_Bed_03", "/Game/Pioneer/Items/Outpost/Furniture/RaiderDen_Bed_03/DA_Outpost_Furniture_RaiderDen_Bed_03", "DA_Outpost_Furniture_RaiderDen_Bed_03", 1, "/Game/Pioneer/Items/Outpost/Furniture/RaiderDen_Bed_03/BP_RaiderDenItem_Bed_03_Outpost.BP_RaiderDenItem_Bed_03_Outpost_C", null, new ItemsOutpostBatch7Vector3(-1, 0, 0), 0, [], false, null, null, null, ["Outpost.Furniture.Bed", "Outpost.ItemType.Furniture.Floor", "Outpost.ItemSize.X.300", "Outpost.ItemSize.Y.200", "Online.Release.2.0"], 2),
        new("DA_Outpost_Furniture_RaiderDen_Bed_04", "/Game/Pioneer/Items/Outpost/Furniture/RaiderDen_Bed_04/DA_Outpost_Furniture_RaiderDen_Bed_04", "DA_Outpost_Furniture_RaiderDen_Bed_04", 1, "/Game/Pioneer/Items/Outpost/Furniture/RaiderDen_Bed_04/BP_RaiderDenItem_Bed_04_Outpost.BP_RaiderDenItem_Bed_04_Outpost_C", null, new ItemsOutpostBatch7Vector3(-1, 0, 0), 0, [], false, null, null, null, ["Outpost.Furniture.Bed", "Outpost.ItemType.Furniture.Floor", "Outpost.ItemSize.X.300", "Outpost.ItemSize.Y.200", "Online.Release.2.0"], 2),
        new("DA_OutpostFurniture_RaiderDen_Shelves_01", "/Game/Pioneer/Items/Outpost/Furniture/RaiderDen_Shelves_01/DA_OutpostFurniture_RaiderDen_Shelves_01", "DA_OutpostFurniture_RaiderDen_Shelves_01", 1, "/Game/Pioneer/Items/Outpost/Furniture/RaiderDen_Shelves_01/BP_RaiderDenItem_Shelves_01_Outpost.BP_RaiderDenItem_Shelves_01_Outpost_C", new ItemsOutpostBatch7Transform(null, new ItemsOutpostBatch7Vector3(0, 0, -20), null), new ItemsOutpostBatch7Vector3(-1, 0, 0), 0, [new ItemsOutpostBatch7SlotEntry(new ItemsOutpostBatch7Vector3(22, -22, 0), new ItemsOutpostBatch7Rotator(0, 0, 0), null, 0), new ItemsOutpostBatch7SlotEntry(new ItemsOutpostBatch7Vector3(22, 22, 0), new ItemsOutpostBatch7Rotator(0, 0, 0), null, 1)], null, true, new ItemsOutpostBatch7Transform(new ItemsOutpostBatch7Quaternion(0.18917702676949696, 0.02490600352432424, -0.973229137716799, 0.12812801813075642), new ItemsOutpostBatch7Vector3(173.37169324531055, 39.296231726800457, 85.465620812205628), null), null, ["Outpost.ItemType.Furniture.Wall", "Outpost.Furniture.Shelves", "Outpost.ItemSize.X.50", "Outpost.ItemSize.Y.100", "Online.Release.2.0"], 2),
        new("DA_OutpostFurniture_RaiderDen_Shelves_02", "/Game/Pioneer/Items/Outpost/Furniture/RaiderDen_Shelves_02/DA_OutpostFurniture_RaiderDen_Shelves_02", "DA_OutpostFurniture_RaiderDen_Shelves_02", 1, "/Game/Pioneer/Items/Outpost/Furniture/RaiderDen_Shelves_02/BP_RaiderDenItem_Shelves_02_Outpost.BP_RaiderDenItem_Shelves_02_Outpost_C", new ItemsOutpostBatch7Transform(null, new ItemsOutpostBatch7Vector3(0, 0, -20), null), new ItemsOutpostBatch7Vector3(-1, 0, 0), 0, [new ItemsOutpostBatch7SlotEntry(new ItemsOutpostBatch7Vector3(22, 10, 2.5), new ItemsOutpostBatch7Rotator(0, 0, 0), null, -1), new ItemsOutpostBatch7SlotEntry(new ItemsOutpostBatch7Vector3(22, -30, 2.5), new ItemsOutpostBatch7Rotator(0, 0, 0), null, -1), new ItemsOutpostBatch7SlotEntry(new ItemsOutpostBatch7Vector3(22, -70, 2.5), new ItemsOutpostBatch7Rotator(0, 0, 0), null, -1)], null, true, new ItemsOutpostBatch7Transform(new ItemsOutpostBatch7Quaternion(0.18917659791946612, 0.02490557199148313, -0.97322922655419, 0.1281280604088221), new ItemsOutpostBatch7Vector3(189.78365201741781, 53.5348591182148, 91.415148985703041), null), null, ["Outpost.ItemType.Furniture.Wall", "Outpost.Furniture.Shelves", "Outpost.ItemSize.X.50", "Outpost.ItemSize.Y.200", "Online.Release.2.0"], 2),
        new("DA_OutpostFurniture_RaiderDen_Shelves_03", "/Game/Pioneer/Items/Outpost/Furniture/RaiderDen_Shelves_03/DA_OutpostFurniture_RaiderDen_Shelves_03", "DA_OutpostFurniture_RaiderDen_Shelves_03", 1, "/Game/Pioneer/Items/Outpost/Furniture/RaiderDen_Shelves_03/BP_RaiderDenItem_Shelves_03_Outpost.BP_RaiderDenItem_Shelves_03_Outpost_C", new ItemsOutpostBatch7Transform(null, new ItemsOutpostBatch7Vector3(0, 0, -60), null), new ItemsOutpostBatch7Vector3(-1, 0, 0), 0, [new ItemsOutpostBatch7SlotEntry(new ItemsOutpostBatch7Vector3(19.3, 71, 103.3), new ItemsOutpostBatch7Rotator(0, 0, 0), null, 10), new ItemsOutpostBatch7SlotEntry(new ItemsOutpostBatch7Vector3(18, -68, 97.5), new ItemsOutpostBatch7Rotator(0, 0, 0), null, 20), new ItemsOutpostBatch7SlotEntry(new ItemsOutpostBatch7Vector3(22, 68, 2.5), new ItemsOutpostBatch7Rotator(0, 0, 0), null, 30), new ItemsOutpostBatch7SlotEntry(new ItemsOutpostBatch7Vector3(22, 35, 2.5), new ItemsOutpostBatch7Rotator(0, 0, 0), null, 40), new ItemsOutpostBatch7SlotEntry(new ItemsOutpostBatch7Vector3(22, 2, 2.5), new ItemsOutpostBatch7Rotator(0, 0, 0), null, 50), new ItemsOutpostBatch7SlotEntry(new ItemsOutpostBatch7Vector3(22, -66, 2.5), new ItemsOutpostBatch7Rotator(0, 0, 0), null, 60)], null, true, new ItemsOutpostBatch7Transform(new ItemsOutpostBatch7Quaternion(0.18791017793529621, 0.033133634647162215, -0.96671406053872355, 0.17045777318775129), new ItemsOutpostBatch7Vector3(226.87305882918011, 74.318691777266281, 139.26803002863204), null), null, ["Outpost.ItemType.Furniture.Wall", "Outpost.Furniture.Shelves", "Outpost.ItemSize.X.100", "Outpost.ItemSize.Y.200", "Online.Release.2.0"], 2),
        new("DA_OutpostFurniture_RaiderDen_Shelves_04", "/Game/Pioneer/Items/Outpost/Furniture/RaiderDen_Shelves_04/DA_OutpostFurniture_RaiderDen_Shelves_04", "DA_OutpostFurniture_RaiderDen_Shelves_04", 1, "/Game/Pioneer/Items/Outpost/Furniture/RaiderDen_Shelves_04/BP_RaiderDenItem_Shelves_04_Outpost.BP_RaiderDenItem_Shelves_04_Outpost_C", new ItemsOutpostBatch7Transform(null, new ItemsOutpostBatch7Vector3(0, 0, -80), null), new ItemsOutpostBatch7Vector3(-1, 0, 0), 0, [new ItemsOutpostBatch7SlotEntry(new ItemsOutpostBatch7Vector3(22, 71.60071, 118.614707), new ItemsOutpostBatch7Rotator(0, 0, 0), null, 10), new ItemsOutpostBatch7SlotEntry(new ItemsOutpostBatch7Vector3(22, -59.906271, 100.695544), new ItemsOutpostBatch7Rotator(0, 0, 0), null, 20), new ItemsOutpostBatch7SlotEntry(new ItemsOutpostBatch7Vector3(22, 70, 53), new ItemsOutpostBatch7Rotator(0, 0, 0), null, 30), new ItemsOutpostBatch7SlotEntry(new ItemsOutpostBatch7Vector3(22, 27, 53), new ItemsOutpostBatch7Rotator(0, 0, 0), null, 40), new ItemsOutpostBatch7SlotEntry(new ItemsOutpostBatch7Vector3(22, -16, 53), new ItemsOutpostBatch7Rotator(0, 0, 0), null, 50), new ItemsOutpostBatch7SlotEntry(new ItemsOutpostBatch7Vector3(22, 73, 6), new ItemsOutpostBatch7Rotator(0, 0, 0), null, 60), new ItemsOutpostBatch7SlotEntry(new ItemsOutpostBatch7Vector3(22, -74, 6), new ItemsOutpostBatch7Rotator(0, 0, 0), null, 70)], null, true, new ItemsOutpostBatch7Transform(new ItemsOutpostBatch7Quaternion(0.18917659791946612, 0.02490557199148313, -0.97322922655419, 0.1281280604088221), new ItemsOutpostBatch7Vector3(254.30312492062561, 74.318692122364482, 168.40106996297584), null), null, ["Outpost.ItemType.Furniture.Wall", "Outpost.Furniture.Shelves", "Outpost.ItemSize.X.50", "Outpost.ItemSize.Y.200", "Online.Release.2.0"], 2),
    ];

    public static IReadOnlyList<ItemsOutpostBatch7UiMetadataEntry> UiMetadataEntries { get; } =
    [
        new("DA_UIMetaData_OutpostFurniture_ProjectWinter_Table_01_A", "/Game/Pioneer/Items/Outpost/Furniture/ProjectWinter_Table_01_A/DA_UIMetaData_OutpostFurniture_ProjectWinter_Table_01_A", "UIOutpostItemMetaDataItem_0", null, "/Game/Pioneer/Items/Outpost/Furniture/ProjectWinter_Table_01_A/T_UI_Icon_OutpostFurniture_ProjectWinter_Table_01_A.T_UI_Icon_OutpostFurniture_ProjectWinter_Table_01_A", new ItemsOutpostBatch7LocalizationEntry("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_Outpost_Furniture.ST_Outpost_Furniture", "ID_OUTPOST_FURNITURE_PROJECTWINTER_TABLE_01_A", null), ["UI.ItemClassification.Category.Furniture.Tables"], 2),
        new("DA_UIMetaData_Outpost_Furniture_RaiderDen_Bed_01", "/Game/Pioneer/Items/Outpost/Furniture/RaiderDen_Bed_01/DA_UIMetaData_Outpost_Furniture_RaiderDen_Bed_01", "UIOutpostItemMetaDataItem_0", null, "/Game/Pioneer/Items/Outpost/Furniture/RaiderDen_Bed_01/T_UI_Icon_Outpost_Furniture_RaiderDen_Bed_01.T_UI_Icon_Outpost_Furniture_RaiderDen_Bed_01", new ItemsOutpostBatch7LocalizationEntry("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_Outpost_Furniture.ST_Outpost_Furniture", "ID_OUTPOST_FURNITURE_RAIDERDEN_BED_01", null), ["UI.ItemClassification.Category.Furniture.Beds"], 1),
        new("DA_UIMetaData_Outpost_Furniture_RaiderDen_Bed_02", "/Game/Pioneer/Items/Outpost/Furniture/RaiderDen_Bed_02/DA_UIMetaData_Outpost_Furniture_RaiderDen_Bed_02", "UIOutpostItemMetaDataItem_0", null, "/Game/Pioneer/Items/Outpost/Furniture/RaiderDen_Bed_02/T_UI_Icon_Outpost_Furniture_RaiderDen_Bed_02.T_UI_Icon_Outpost_Furniture_RaiderDen_Bed_02", new ItemsOutpostBatch7LocalizationEntry("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_Outpost_Furniture.ST_Outpost_Furniture", "ID_OUTPOST_FURNITURE_RAIDERDEN_BED_02", null), ["UI.ItemClassification.Category.Furniture.Beds"], 2),
        new("DA_UIMetaData_Outpost_Furniture_RaiderDen_Bed_03", "/Game/Pioneer/Items/Outpost/Furniture/RaiderDen_Bed_03/DA_UIMetaData_Outpost_Furniture_RaiderDen_Bed_03", "UIOutpostItemMetaDataItem_0", null, "/Game/Pioneer/Items/Outpost/Furniture/RaiderDen_Bed_03/T_UI_Icon_Outpost_Furniture_RaiderDen_Bed_03.T_UI_Icon_Outpost_Furniture_RaiderDen_Bed_03", new ItemsOutpostBatch7LocalizationEntry("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_Outpost_Furniture.ST_Outpost_Furniture", "ID_OUTPOST_FURNITURE_RAIDERDEN_BED_03", null), ["UI.ItemClassification.Category.Furniture.Beds"], 3),
        new("DA_UIMetaData_Outpost_Furniture_RaiderDen_Bed_04", "/Game/Pioneer/Items/Outpost/Furniture/RaiderDen_Bed_04/DA_UIMetaData_Outpost_Furniture_RaiderDen_Bed_04", "UIOutpostItemMetaDataItem_0", null, "/Game/Pioneer/Items/Outpost/Furniture/RaiderDen_Bed_04/T_UI_Icon_Outpost_Furniture_RaiderDen_Bed_04.T_UI_Icon_Outpost_Furniture_RaiderDen_Bed_04", new ItemsOutpostBatch7LocalizationEntry("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_Outpost_Furniture.ST_Outpost_Furniture", "ID_OUTPOST_FURNITURE_RAIDERDEN_BED_04", null), ["UI.ItemClassification.Category.Furniture.Beds"], 4),
        new("DA_UIMetaData_OutpostFurniture_RaiderDen_Shelves_01", "/Game/Pioneer/Items/Outpost/Furniture/RaiderDen_Shelves_01/DA_UIMetaData_OutpostFurniture_RaiderDen_Shelves_01", "UIOutpostItemMetaDataItem_0", null, "/Game/Pioneer/Items/Outpost/Furniture/RaiderDen_Shelves_01/T_UI_Icon_OutpostFurniture_RaiderDen_Shelves_01.T_UI_Icon_OutpostFurniture_RaiderDen_Shelves_01", new ItemsOutpostBatch7LocalizationEntry("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_Outpost_Furniture.ST_Outpost_Furniture", "ID_OUTPOST_FURNITURE_RAIDERDEN_SHELVES_01", null), ["UI.ItemClassification.Category.Furniture.Storage"], 1),
        new("DA_UIMetaData_OutpostFurniture_RaiderDen_Shelves_02", "/Game/Pioneer/Items/Outpost/Furniture/RaiderDen_Shelves_02/DA_UIMetaData_OutpostFurniture_RaiderDen_Shelves_02", "UIOutpostItemMetaDataItem_0", null, "/Game/Pioneer/Items/Outpost/Furniture/RaiderDen_Shelves_02/T_UI_Icon_OutpostFurniture_RaiderDen_Shelves_02.T_UI_Icon_OutpostFurniture_RaiderDen_Shelves_02", new ItemsOutpostBatch7LocalizationEntry("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_Outpost_Furniture.ST_Outpost_Furniture", "ID_OUTPOST_FURNITURE_RAIDERDEN_SHELVES_02", null), ["UI.ItemClassification.Category.Furniture.Storage"], 2),
        new("DA_UIMetaData_OutpostFurniture_RaiderDen_Shelves_03", "/Game/Pioneer/Items/Outpost/Furniture/RaiderDen_Shelves_03/DA_UIMetaData_OutpostFurniture_RaiderDen_Shelves_03", "UIOutpostItemMetaDataItem_0", null, "/Game/Pioneer/Items/Outpost/Furniture/RaiderDen_Shelves_03/T_UI_Icon_OutpostFurniture_RaiderDen_Shelves_03.T_UI_Icon_OutpostFurniture_RaiderDen_Shelves_03", new ItemsOutpostBatch7LocalizationEntry("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_Outpost_Furniture.ST_Outpost_Furniture", "ID_OUTPOST_FURNITURE_RAIDERDEN_SHELVES_03", null), ["UI.ItemClassification.Category.Furniture.Storage"], 3),
        new("DA_UIMetaData_OutpostFurniture_RaiderDen_Shelves_04", "/Game/Pioneer/Items/Outpost/Furniture/RaiderDen_Shelves_04/DA_UIMetaData_OutpostFurniture_RaiderDen_Shelves_04", "UIOutpostItemMetaDataItem_0", null, "/Game/Pioneer/Items/Outpost/Furniture/RaiderDen_Shelves_04/T_UI_Icon_OutpostFurniture_RaiderDen_Shelves_04.T_UI_Icon_OutpostFurniture_RaiderDen_Shelves_04", new ItemsOutpostBatch7LocalizationEntry("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_Outpost_Furniture.ST_Outpost_Furniture", "ID_OUTPOST_FURNITURE_RAIDERDEN_SHELVES_04", null), ["UI.ItemClassification.Category.Furniture.Storage"], 4),
    ];

    public static IReadOnlyList<ItemsOutpostBatch7UndecodedExportEntry> UndecodedExports { get; } =
    [
        new("DA_UIMetaData_OutpostFurniture_ProjectWinter_Table_01_A", "/Game/Pioneer/Items/Outpost/Furniture/ProjectWinter_Table_01_A/DA_UIMetaData_OutpostFurniture_ProjectWinter_Table_01_A", "DA_UIMetaData_OutpostFurniture_ProjectWinter_Table_01_A", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetaData_Outpost_Furniture_RaiderDen_Bed_01", "/Game/Pioneer/Items/Outpost/Furniture/RaiderDen_Bed_01/DA_UIMetaData_Outpost_Furniture_RaiderDen_Bed_01", "DA_UIMetaData_Outpost_Furniture_RaiderDen_Bed_01", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetaData_Outpost_Furniture_RaiderDen_Bed_02", "/Game/Pioneer/Items/Outpost/Furniture/RaiderDen_Bed_02/DA_UIMetaData_Outpost_Furniture_RaiderDen_Bed_02", "DA_UIMetaData_Outpost_Furniture_RaiderDen_Bed_02", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetaData_Outpost_Furniture_RaiderDen_Bed_03", "/Game/Pioneer/Items/Outpost/Furniture/RaiderDen_Bed_03/DA_UIMetaData_Outpost_Furniture_RaiderDen_Bed_03", "DA_UIMetaData_Outpost_Furniture_RaiderDen_Bed_03", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetaData_Outpost_Furniture_RaiderDen_Bed_04", "/Game/Pioneer/Items/Outpost/Furniture/RaiderDen_Bed_04/DA_UIMetaData_Outpost_Furniture_RaiderDen_Bed_04", "DA_UIMetaData_Outpost_Furniture_RaiderDen_Bed_04", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetaData_OutpostFurniture_RaiderDen_Shelves_01", "/Game/Pioneer/Items/Outpost/Furniture/RaiderDen_Shelves_01/DA_UIMetaData_OutpostFurniture_RaiderDen_Shelves_01", "DA_UIMetaData_OutpostFurniture_RaiderDen_Shelves_01", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetaData_OutpostFurniture_RaiderDen_Shelves_02", "/Game/Pioneer/Items/Outpost/Furniture/RaiderDen_Shelves_02/DA_UIMetaData_OutpostFurniture_RaiderDen_Shelves_02", "DA_UIMetaData_OutpostFurniture_RaiderDen_Shelves_02", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetaData_OutpostFurniture_RaiderDen_Shelves_03", "/Game/Pioneer/Items/Outpost/Furniture/RaiderDen_Shelves_03/DA_UIMetaData_OutpostFurniture_RaiderDen_Shelves_03", "DA_UIMetaData_OutpostFurniture_RaiderDen_Shelves_03", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetaData_OutpostFurniture_RaiderDen_Shelves_04", "/Game/Pioneer/Items/Outpost/Furniture/RaiderDen_Shelves_04/DA_UIMetaData_OutpostFurniture_RaiderDen_Shelves_04", "DA_UIMetaData_OutpostFurniture_RaiderDen_Shelves_04", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
    ];
}
