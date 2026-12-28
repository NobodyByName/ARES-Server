namespace Ares.Structs.Game.Inventory;

/// <summary>
/// Extracted 3D vector value.
/// </summary>
public sealed record ItemsOutpostBatch10Vector3(double X, double Y, double Z);

/// <summary>
/// Extracted quaternion rotation value.
/// </summary>
public sealed record ItemsOutpostBatch10Quaternion(double X, double Y, double Z, double W);

/// <summary>
/// Extracted Euler rotator value.
/// </summary>
public sealed record ItemsOutpostBatch10Rotator(double Pitch, double Yaw, double Roll);

/// <summary>
/// Extracted transform preserving absent components as <see langword="null"/>.
/// </summary>
public sealed record ItemsOutpostBatch10Transform(
    ItemsOutpostBatch10Quaternion? Rotation,
    ItemsOutpostBatch10Vector3? Translation,
    ItemsOutpostBatch10Vector3? Scale3D);

/// <summary>
/// Extracted furniture slot entry preserving unresolved slot data asset refs as <see langword="null"/>.
/// </summary>
public sealed record ItemsOutpostBatch10SlotEntry(
    ItemsOutpostBatch10Vector3 Location,
    ItemsOutpostBatch10Rotator Rotation,
    string? SlotDataAsset,
    int GridOrder);

/// <summary>
/// Extracted localization entry preserving empty source strings as <see langword="null"/>.
/// </summary>
public sealed record ItemsOutpostBatch10LocalizationEntry(
    string? History,
    string? Namespace,
    string? Key,
    string? Source);

/// <summary>
/// Extracted <c>DA_Persistence_OutpostFurniture_*</c> export from <c>/Game/Pioneer/Items/Outpost/</c>.
/// </summary>
public sealed record ItemsOutpostBatch10PersistenceEntry(
    string AssetName,
    string PackagePath,
    string ExportName,
    string? IdentifierTagName,
    int AssetId);

/// <summary>
/// Extracted <c>DA_OutpostFurniture_*</c> export from <c>/Game/Pioneer/Items/Outpost/</c>.
/// </summary>
public sealed record ItemsOutpostBatch10FurnitureEntry(
    string AssetName,
    string PackagePath,
    string ExportName,
    int? ItemType,
    string? MeshPath,
    string? ActorClassPath,
    bool? AutomaticallyCalculateSizeTags,
    ItemsOutpostBatch10Transform? OffsetTransform,
    ItemsOutpostBatch10Vector3? SlotAlignment,
    double? RandomYawRange,
    IReadOnlyList<ItemsOutpostBatch10SlotEntry> Slots,
    string? PersistenceDataAsset,
    IReadOnlyList<string> Tags,
    int DevelopmentAvailability);

/// <summary>
/// Extracted <c>UIOutpostItemMetaDataItem_0</c> export from <c>/Game/Pioneer/Items/Outpost/</c>.
/// </summary>
public sealed record ItemsOutpostBatch10UiMetadataEntry(
    string AssetName,
    string PackagePath,
    string ExportName,
    string? PersistenceDataAsset,
    string? IconPath,
    ItemsOutpostBatch10LocalizationEntry? DisplayName,
    IReadOnlyList<string> DisplayTags,
    int? QualityLevel);

/// <summary>
/// Undecoded outer <c>UIMetaDataAsset</c> export preserved with <see langword="null"/> properties.
/// </summary>
public sealed record ItemsOutpostBatch10UndecodedExportEntry(
    string AssetName,
    string PackagePath,
    string ExportName,
    int SerialSize,
    string SchemaStatus,
    string? Properties);

/// <summary>
/// Verified catalog for extracted batch 10 from <c>/Game/Pioneer/Items/Outpost/</c> (25 packages / 34 exports).
/// </summary>
public static class ItemsOutpostBatch10Catalog
{
    public const int PackageCount = 25;
    public const int ExportCount = 34;
    public const int CompleteExportCount = 25;
    public const int UndecodedExportCount = 9;

    public static IReadOnlyList<ItemsOutpostBatch10PersistenceEntry> PersistenceEntries { get; } =
    [
        new("DA_Persistence_OutpostFurniture_Rsr_Cabinet_M_02_X100cm_A", "/Game/Pioneer/Items/Outpost/Furniture/Rsr_Cabinet_M_02_X100cm_A/DA_Persistence_OutpostFurniture_Rsr_Cabinet_M_02_X100cm_A", "DA_Persistence_OutpostFurniture_Rsr_Cabinet_M_02_X100cm_A", "Online.Item.OutpostFurniture.SM_Rsr_Cabinet_M_02_X100cm_A", -373735433),
        new("DA_Persistence_OutpostFurniture_Rsr_Cabinet_M_02_X100cm_B", "/Game/Pioneer/Items/Outpost/Furniture/Rsr_Cabinet_M_02_X100cm_B/DA_Persistence_OutpostFurniture_Rsr_Cabinet_M_02_X100cm_B", "DA_Persistence_OutpostFurniture_Rsr_Cabinet_M_02_X100cm_B", "Online.Item.OutpostFurniture.Rsr_Cabinet_M_02_X100cm_B", -1015722571),
        new("DA_Persistence_OutpostFurniture_Rsr_Cabinet_M_02_X200cm_A", "/Game/Pioneer/Items/Outpost/Furniture/Rsr_Cabinet_M_02_X200cm_A/DA_Persistence_OutpostFurniture_Rsr_Cabinet_M_02_X200cm_A", "DA_Persistence_OutpostFurniture_Rsr_Cabinet_M_02_X200cm_A", "Online.Item.OutpostFurniture.SM_Rsr_Cabinet_M_02_X200cm_A", 41179326),
        new("DA_Persistence_OutpostFurniture_Rsr_Cabinet_M_02_X200cm_B", "/Game/Pioneer/Items/Outpost/Furniture/Rsr_Cabinet_M_02_X200cm_B/DA_Persistence_OutpostFurniture_Rsr_Cabinet_M_02_X200cm_B", "DA_Persistence_OutpostFurniture_Rsr_Cabinet_M_02_X200cm_B", "Online.Item.OutpostFurniture.Rsr_Cabinet_M_02_X200cm_B", -1936762493),
        new("DA_Persistence_OutpostFurniture_Rsr_Cabinet_S_01_B", "/Game/Pioneer/Items/Outpost/Furniture/Rsr_Cabinet_S_01_B/DA_Persistence_OutpostFurniture_Rsr_Cabinet_S_01_B", "DA_Persistence_OutpostFurniture_Rsr_Cabinet_S_01_B", "Online.Item.OutpostFurniture.Rsr_Cabinet_S_01_B", -682293968),
        new("DA_Persistence_OutpostFurniture_Rsr_Cabinet_S_02_A_Blue", "/Game/Pioneer/Items/Outpost/Furniture/Rsr_Cabinet_S_02_A_Blue/DA_Persistence_OutpostFurniture_Rsr_Cabinet_S_02_A_Blue", "DA_Persistence_OutpostFurniture_Rsr_Cabinet_S_02_A_Blue", "Online.Item.OutpostFurniture.Rsr_Cabinet_S_02_A_Blue", -1849975777),
        new("DA_Persistence_OutpostFurniture_Rsr_CeilingLight_01_A", "/Game/Pioneer/Items/Outpost/Furniture/Rsr_CeilingLight_01_A/DA_Persistence_OutpostFurniture_Rsr_CeilingLight_01_A", "DA_Persistence_OutpostFurniture_Rsr_CeilingLight_01_A", "Online.Item.OutpostFurniture.Rsr_CeilingLight_01_A", 61134851),
        new("DA_Persistence_OutpostFurniture_Rsr_Stool_01_A", "/Game/Pioneer/Items/Outpost/Furniture/Rsr_Stool_01_A/DA_Persistence_OutpostFurniture_Rsr_Stool_01_A", "DA_Persistence_OutpostFurniture_Rsr_Stool_01_A", "Online.Item.OutpostFurniture.Rsr_Stool_01_A", -2121770441),
    ];

    public static IReadOnlyList<ItemsOutpostBatch10FurnitureEntry> FurnitureEntries { get; } =
    [
        new(
            "DA_OutpostFurniture_Rsr_Cabinet_M_02_X100cm_A",
            "/Game/Pioneer/Items/Outpost/Furniture/Rsr_Cabinet_M_02_X100cm_A/DA_OutpostFurniture_Rsr_Cabinet_M_02_X100cm_A",
            "DA_OutpostFurniture_Rsr_Cabinet_M_02_X100cm_A",
            null,
            "/Game/Pioneer/Environment/Props/Research/Cabinet_M_02/SM_Rsr_Cabinet_M_02_x100cm_A.SM_Rsr_Cabinet_M_02_x100cm_A",
            null,
            null,
            null,
            new ItemsOutpostBatch10Vector3(-0.9, 0, 0),
            5,
            [
                new ItemsOutpostBatch10SlotEntry(new ItemsOutpostBatch10Vector3(37.395290723073344, 26.158757502545519, 200.23089566443153), new ItemsOutpostBatch10Rotator(0, 0, 0), null, 10),
                new ItemsOutpostBatch10SlotEntry(new ItemsOutpostBatch10Vector3(37.395290723073344, -15.856289247601538, 200.23089540783789), new ItemsOutpostBatch10Rotator(0, 0, 0), null, 20),
            ],
            null,
            ["Outpost.ItemType.Furniture.Floor", "Outpost.Furniture.Cabinet", "Outpost.ItemSize.X.100", "Outpost.ItemSize.Y.100", "Online.Release.2.0"],
            2),
        new(
            "DA_OutpostFurniture_Rsr_Cabinet_M_02_X100cm_B",
            "/Game/Pioneer/Items/Outpost/Furniture/Rsr_Cabinet_M_02_X100cm_B/DA_OutpostFurniture_Rsr_Cabinet_M_02_X100cm_B",
            "DA_OutpostFurniture_Rsr_Cabinet_M_02_X100cm_B",
            null,
            "/Game/Pioneer/Environment/Props/Research/Cabinet_M_02/SM_Rsr_Cabinet_M_02_x100cm_B.SM_Rsr_Cabinet_M_02_x100cm_B",
            null,
            null,
            null,
            new ItemsOutpostBatch10Vector3(-0.9, 0, 0),
            5,
            [
                new ItemsOutpostBatch10SlotEntry(new ItemsOutpostBatch10Vector3(37.395291, -15.856289, 200.230895), new ItemsOutpostBatch10Rotator(0, 0, 0), null, 20),
                new ItemsOutpostBatch10SlotEntry(new ItemsOutpostBatch10Vector3(37.395291, 26.158758, 200.230896), new ItemsOutpostBatch10Rotator(0, 0, 0), null, 10),
            ],
            null,
            ["Outpost.ItemType.Furniture.Floor", "Outpost.Furniture.Cabinet", "Outpost.ItemSize.X.100", "Outpost.ItemSize.Y.100", "Online.Release.2.0"],
            2),
        new(
            "DA_OutpostFurniture_Rsr_Cabinet_M_02_X200cm_A",
            "/Game/Pioneer/Items/Outpost/Furniture/Rsr_Cabinet_M_02_X200cm_A/DA_OutpostFurniture_Rsr_Cabinet_M_02_X200cm_A",
            "DA_OutpostFurniture_Rsr_Cabinet_M_02_X200cm_A",
            null,
            "/Game/Pioneer/Environment/Props/Research/Cabinet_M_02/SM_Rsr_Cabinet_M_02_x200cm_A.SM_Rsr_Cabinet_M_02_x200cm_A",
            null,
            null,
            null,
            new ItemsOutpostBatch10Vector3(-0.9, 0, 0),
            2,
            [
                new ItemsOutpostBatch10SlotEntry(new ItemsOutpostBatch10Vector3(33.955820238181225, 28.290798054289397, 200.23089504689219), new ItemsOutpostBatch10Rotator(0, 0, 0), null, 20),
                new ItemsOutpostBatch10SlotEntry(new ItemsOutpostBatch10Vector3(33.955820238181225, 73.301203812622447, 200.23089605250965), new ItemsOutpostBatch10Rotator(0, 0, 0), null, 10),
                new ItemsOutpostBatch10SlotEntry(new ItemsOutpostBatch10Vector3(34.546913917490642, -70.610438770364169, 200.23089575153935), new ItemsOutpostBatch10Rotator(0, 0, 0), null, 40),
                new ItemsOutpostBatch10SlotEntry(new ItemsOutpostBatch10Vector3(33.955820238181282, -26.307602235193414, 200.2308967479436), new ItemsOutpostBatch10Rotator(0, 0, 0), null, 30),
            ],
            null,
            ["Outpost.ItemType.Furniture.Floor", "Outpost.Furniture.Cabinet", "Outpost.ItemSize.X.100", "Outpost.ItemSize.Y.200", "Online.Release.2.0"],
            2),
        new(
            "DA_OutpostFurniture_Rsr_Cabinet_M_02_X200cm_B",
            "/Game/Pioneer/Items/Outpost/Furniture/Rsr_Cabinet_M_02_X200cm_B/DA_OutpostFurniture_Rsr_Cabinet_M_02_X200cm_B",
            "DA_OutpostFurniture_Rsr_Cabinet_M_02_X200cm_B",
            null,
            "/Game/Pioneer/Environment/Props/Research/Cabinet_M_02/SM_Rsr_Cabinet_M_02_x200cm_B.SM_Rsr_Cabinet_M_02_x200cm_B",
            null,
            null,
            null,
            new ItemsOutpostBatch10Vector3(-0.9, 0, 0),
            2,
            [
                new ItemsOutpostBatch10SlotEntry(new ItemsOutpostBatch10Vector3(33.95582, 28.290798, 200.230895), new ItemsOutpostBatch10Rotator(0, 0, 0), null, 20),
                new ItemsOutpostBatch10SlotEntry(new ItemsOutpostBatch10Vector3(33.95582, 73.301204, 200.230896), new ItemsOutpostBatch10Rotator(0, 0, 0), null, 10),
                new ItemsOutpostBatch10SlotEntry(new ItemsOutpostBatch10Vector3(34.546914, -70.610439, 200.230896), new ItemsOutpostBatch10Rotator(0, 0, 0), null, 40),
                new ItemsOutpostBatch10SlotEntry(new ItemsOutpostBatch10Vector3(33.95582, -26.307602, 200.230897), new ItemsOutpostBatch10Rotator(0, 0, 0), null, 30),
            ],
            null,
            ["Outpost.ItemType.Furniture.Floor", "Outpost.Furniture.Cabinet", "Outpost.ItemSize.X.100", "Outpost.ItemSize.Y.200", "Online.Release.2.0"],
            2),
        new(
            "DA_OutpostFurniture_Rsr_Cabinet_S_01_B",
            "/Game/Pioneer/Items/Outpost/Furniture/Rsr_Cabinet_S_01_B/DA_OutpostFurniture_Rsr_Cabinet_S_01_B",
            "DA_OutpostFurniture_Rsr_Cabinet_S_01_B",
            null,
            "/Game/Pioneer/Environment/Props/Research/Cabinet_S_01/SM_Rsr_Cabinet_S_01_B.SM_Rsr_Cabinet_S_01_B",
            null,
            null,
            null,
            new ItemsOutpostBatch10Vector3(-0.8, 0, 0),
            5,
            [
                new ItemsOutpostBatch10SlotEntry(new ItemsOutpostBatch10Vector3(25.026107556898172, 0.46225001968153734, 100.29164072954742), new ItemsOutpostBatch10Rotator(0, 0, 0), null, 10),
            ],
            null,
            ["Outpost.ItemType.Furniture.Floor", "Outpost.Furniture.Cabinet", "Outpost.ItemSize.Y.50", "Outpost.ItemSize.X.50", "Online.Release.2.0"],
            2),
        new(
            "DA_OutpostFurniture_Rsr_Cabinet_S_02_A_Blue",
            "/Game/Pioneer/Items/Outpost/Furniture/Rsr_Cabinet_S_02_A_Blue/DA_OutpostFurniture_Rsr_Cabinet_S_02_A_Blue",
            "DA_OutpostFurniture_Rsr_Cabinet_S_02_A_Blue",
            null,
            "/Game/Pioneer/Environment/Props/Research/Cabinet_S_02/SM_Rsr_Cabinet_S_02_A_Blue.SM_Rsr_Cabinet_S_02_A_Blue",
            null,
            null,
            new ItemsOutpostBatch10Transform(null, new ItemsOutpostBatch10Vector3(48, 0, 0), null),
            new ItemsOutpostBatch10Vector3(-0.8, 0, 0),
            5,
            [
                new ItemsOutpostBatch10SlotEntry(new ItemsOutpostBatch10Vector3(1.8225252454544216, 22.028612338673913, 98.6143352768758), new ItemsOutpostBatch10Rotator(0, 0, 0), null, 10),
                new ItemsOutpostBatch10SlotEntry(new ItemsOutpostBatch10Vector3(1.5623769472655091, -22.427976404001409, 98.614335307184263), new ItemsOutpostBatch10Rotator(0, 0, 0), null, 20),
            ],
            null,
            ["Outpost.ItemType.Furniture.Floor", "Outpost.Furniture.Cabinet", "Outpost.ItemSize.X.100", "Outpost.ItemSize.Y.100", "Online.Release.2.0"],
            2),
        new(
            "DA_OutpostFurniture_Rsr_CeilingLight_01_A",
            "/Game/Pioneer/Items/Outpost/Furniture/Rsr_CeilingLight_01_A/DA_OutpostFurniture_Rsr_CeilingLight_01_A",
            "DA_OutpostFurniture_Rsr_CeilingLight_01_A",
            1,
            null,
            "/Game/Pioneer/Items/Outpost/Furniture/Rsr_CeilingLight_01_A/BP_Rsr_CeilingLight_01_A_Outpost.BP_Rsr_CeilingLight_01_A_Outpost_C",
            null,
            null,
            null,
            null,
            [],
            null,
            ["Outpost.ItemType.Furniture.Ceiling", "Outpost.Furniture.Lamp", "Outpost.ItemSize.X.50", "Outpost.ItemSize.Y.50", "Online.Release.2.0"],
            2),
        new(
            "DA_OutpostFurniture_Rsr_Stool_01_A",
            "/Game/Pioneer/Items/Outpost/Furniture/Rsr_Stool_01_A/DA_OutpostFurniture_Rsr_Stool_01_A",
            "DA_OutpostFurniture_Rsr_Stool_01_A",
            null,
            "/Game/Pioneer/Environment/Props/Research/Stool_01/SM_Rsr_Stool_01_A.SM_Rsr_Stool_01_A",
            null,
            false,
            null,
            null,
            null,
            [],
            null,
            ["Outpost.ItemType.Furniture.Floor", "Outpost.Furniture.Stool", "Online.Release.2.0", "Outpost.Furniture.Chair", "Outpost.ItemSize.X.50", "Outpost.ItemSize.Y.50"],
            2),
    ];

    public static IReadOnlyList<ItemsOutpostBatch10UiMetadataEntry> UiMetadataEntries { get; } =
    [
        new("DA_UIMetaData_OutpostFurniture_Res_TvUnit_01_A", "/Game/Pioneer/Items/Outpost/Furniture/Res_TvUnit_01_A/DA_UIMetaData_OutpostFurniture_Res_TvUnit_01_A", "UIOutpostItemMetaDataItem_0", null, "/Game/Pioneer/Items/Outpost/Furniture/Res_TvUnit_01_A/T_UI_Icon_OutpostFurniture_Res_TvUnit_01_A.T_UI_Icon_OutpostFurniture_Res_TvUnit_01_A", new ItemsOutpostBatch10LocalizationEntry("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_Outpost_Furniture.ST_Outpost_Furniture", "ID_OUTPOST_FURNITURE_SM_RES_TVUNIT_01_A", null), ["UI.ItemClassification.Category.Furniture.Storage"], 1),
        new("DA_UIMetaData_OutpostFurniture_Rsr_Cabinet_M_02_X100cm_A", "/Game/Pioneer/Items/Outpost/Furniture/Rsr_Cabinet_M_02_X100cm_A/DA_UIMetaData_OutpostFurniture_Rsr_Cabinet_M_02_X100cm_A", "UIOutpostItemMetaDataItem_0", null, "/Game/Pioneer/Items/Outpost/Furniture/Rsr_Cabinet_M_02_X100cm_A/T_UI_Icon_OutpostFurniture_Rsr_Cabinet_M_02_X100cm_A.T_UI_Icon_OutpostFurniture_Rsr_Cabinet_M_02_X100cm_A", new ItemsOutpostBatch10LocalizationEntry("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_Outpost_Furniture.ST_Outpost_Furniture", "ID_OUTPOST_FURNITURE_SM_RSR_CABINET_M_02_X100CM_A", null), ["UI.ItemClassification.Category.Furniture.Storage"], 2),
        new("DA_UIMetaData_OutpostFurniture_Rsr_Cabinet_M_02_X100cm_B", "/Game/Pioneer/Items/Outpost/Furniture/Rsr_Cabinet_M_02_X100cm_B/DA_UIMetaData_OutpostFurniture_Rsr_Cabinet_M_02_X100cm_B", "UIOutpostItemMetaDataItem_0", null, "/Game/Pioneer/Items/Outpost/Furniture/Rsr_Cabinet_M_02_X100cm_B/T_UI_Icon_OutpostFurniture_Rsr_Cabinet_M_02_X100cm_B.T_UI_Icon_OutpostFurniture_Rsr_Cabinet_M_02_X100cm_B", new ItemsOutpostBatch10LocalizationEntry("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_Outpost_Furniture.ST_Outpost_Furniture", "ID_OUTPOST_FURNITURE_RSR_CABINET_M_02_X100CM_B", null), ["UI.ItemClassification.Category.Furniture.Storage"], 1),
        new("DA_UIMetaData_OutpostFurniture_Rsr_Cabinet_M_02_X200cm_A", "/Game/Pioneer/Items/Outpost/Furniture/Rsr_Cabinet_M_02_X200cm_A/DA_UIMetaData_OutpostFurniture_Rsr_Cabinet_M_02_X200cm_A", "UIOutpostItemMetaDataItem_0", null, "/Game/Pioneer/Items/Outpost/Furniture/Rsr_Cabinet_M_02_X200cm_A/T_UI_Icon_OutpostFurniture_Rsr_Cabinet_M_02_X200cm_A.T_UI_Icon_OutpostFurniture_Rsr_Cabinet_M_02_X200cm_A", new ItemsOutpostBatch10LocalizationEntry("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_Outpost_Furniture.ST_Outpost_Furniture", "ID_OUTPOST_FURNITURE_SM_RSR_CABINET_M_02_X200CM_A", null), ["UI.ItemClassification.Category.Furniture.Storage"], 2),
        new("DA_UIMetaData_OutpostFurniture_Rsr_Cabinet_M_02_X200cm_B", "/Game/Pioneer/Items/Outpost/Furniture/Rsr_Cabinet_M_02_X200cm_B/DA_UIMetaData_OutpostFurniture_Rsr_Cabinet_M_02_X200cm_B", "UIOutpostItemMetaDataItem_0", null, "/Game/Pioneer/Items/Outpost/Furniture/Rsr_Cabinet_M_02_X200cm_B/T_UI_Icon_OutpostFurniture_Rsr_Cabinet_M_02_X200cm_B.T_UI_Icon_OutpostFurniture_Rsr_Cabinet_M_02_X200cm_B", new ItemsOutpostBatch10LocalizationEntry("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_Outpost_Furniture.ST_Outpost_Furniture", "ID_OUTPOST_FURNITURE_RSR_CABINET_M_02_X200CM_B", null), ["UI.ItemClassification.Category.Furniture.Storage"], 1),
        new("DA_UIMetaData_OutpostFurniture_Rsr_Cabinet_S_01_B", "/Game/Pioneer/Items/Outpost/Furniture/Rsr_Cabinet_S_01_B/DA_UIMetaData_OutpostFurniture_Rsr_Cabinet_S_01_B", "UIOutpostItemMetaDataItem_0", null, "/Game/Pioneer/Items/Outpost/Furniture/Rsr_Cabinet_S_01_B/T_UI_Icon_OutpostFurniture_Rsr_Cabinet_S_01_B.T_UI_Icon_OutpostFurniture_Rsr_Cabinet_S_01_B", new ItemsOutpostBatch10LocalizationEntry("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_Outpost_Furniture.ST_Outpost_Furniture", "ID_OUTPOST_FURNITURE_RSR_CABINET_S_01_B", null), ["UI.ItemClassification.Category.Furniture.Storage"], 1),
        new("DA_UIMetaData_OutpostFurniture_Rsr_Cabinet_S_02_A_Blue", "/Game/Pioneer/Items/Outpost/Furniture/Rsr_Cabinet_S_02_A_Blue/DA_UIMetaData_OutpostFurniture_Rsr_Cabinet_S_02_A_Blue", "UIOutpostItemMetaDataItem_0", null, "/Game/Pioneer/Items/Outpost/Furniture/Rsr_Cabinet_S_02_A_Blue/T_UI_Icon_OutpostFurniture_Rsr_Cabinet_S_02_A_Blue.T_UI_Icon_OutpostFurniture_Rsr_Cabinet_S_02_A_Blue", new ItemsOutpostBatch10LocalizationEntry("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_Outpost_Furniture.ST_Outpost_Furniture", "ID_OUTPOST_FURNITURE_RSR_CABINET_S_02_A_BLUE", null), ["UI.ItemClassification.Category.Furniture.Storage"], 2),
        new("DA_UIMetaData_OutpostFurniture_Rsr_CeilingLight_01_A", "/Game/Pioneer/Items/Outpost/Furniture/Rsr_CeilingLight_01_A/DA_UIMetaData_OutpostFurniture_Rsr_CeilingLight_01_A", "UIOutpostItemMetaDataItem_0", null, "/Game/Pioneer/Items/Outpost/Furniture/Rsr_CeilingLight_01_A/T_UI_Icon_OutpostFurniture_Rsr_CeilingLight_01_A.T_UI_Icon_OutpostFurniture_Rsr_CeilingLight_01_A", new ItemsOutpostBatch10LocalizationEntry("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_Outpost_Furniture.ST_Outpost_Furniture", "ID_OUTPOST_FURNITURE_RSR_CEILINGLIGHT_01_A", null), ["UI.ItemClassification.Category.Furniture.Lighting"], 2),
        new("DA_UIMetaData_OutpostFurniture_Rsr_Stool_01_A", "/Game/Pioneer/Items/Outpost/Furniture/Rsr_Stool_01_A/DA_UIMetaData_OutpostFurniture_Rsr_Stool_01_A", "UIOutpostItemMetaDataItem_0", null, "/Game/Pioneer/Items/Outpost/Furniture/Rsr_Stool_01_A/T_UI_Icon_OutpostFurniture_Rsr_Stool_01_A.T_UI_Icon_OutpostFurniture_Rsr_Stool_01_A", new ItemsOutpostBatch10LocalizationEntry("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_Outpost_Furniture.ST_Outpost_Furniture", "ID_OUTPOST_FURNITURE_RSR_STOOL_01_A", null), ["UI.ItemClassification.Category.Furniture.Seating"], 1),
    ];

    public static IReadOnlyList<ItemsOutpostBatch10UndecodedExportEntry> UndecodedExports { get; } =
    [
        new("DA_UIMetaData_OutpostFurniture_Res_TvUnit_01_A", "/Game/Pioneer/Items/Outpost/Furniture/Res_TvUnit_01_A/DA_UIMetaData_OutpostFurniture_Res_TvUnit_01_A", "DA_UIMetaData_OutpostFurniture_Res_TvUnit_01_A", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetaData_OutpostFurniture_Rsr_Cabinet_M_02_X100cm_A", "/Game/Pioneer/Items/Outpost/Furniture/Rsr_Cabinet_M_02_X100cm_A/DA_UIMetaData_OutpostFurniture_Rsr_Cabinet_M_02_X100cm_A", "DA_UIMetaData_OutpostFurniture_Rsr_Cabinet_M_02_X100cm_A", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetaData_OutpostFurniture_Rsr_Cabinet_M_02_X100cm_B", "/Game/Pioneer/Items/Outpost/Furniture/Rsr_Cabinet_M_02_X100cm_B/DA_UIMetaData_OutpostFurniture_Rsr_Cabinet_M_02_X100cm_B", "DA_UIMetaData_OutpostFurniture_Rsr_Cabinet_M_02_X100cm_B", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetaData_OutpostFurniture_Rsr_Cabinet_M_02_X200cm_A", "/Game/Pioneer/Items/Outpost/Furniture/Rsr_Cabinet_M_02_X200cm_A/DA_UIMetaData_OutpostFurniture_Rsr_Cabinet_M_02_X200cm_A", "DA_UIMetaData_OutpostFurniture_Rsr_Cabinet_M_02_X200cm_A", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetaData_OutpostFurniture_Rsr_Cabinet_M_02_X200cm_B", "/Game/Pioneer/Items/Outpost/Furniture/Rsr_Cabinet_M_02_X200cm_B/DA_UIMetaData_OutpostFurniture_Rsr_Cabinet_M_02_X200cm_B", "DA_UIMetaData_OutpostFurniture_Rsr_Cabinet_M_02_X200cm_B", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetaData_OutpostFurniture_Rsr_Cabinet_S_01_B", "/Game/Pioneer/Items/Outpost/Furniture/Rsr_Cabinet_S_01_B/DA_UIMetaData_OutpostFurniture_Rsr_Cabinet_S_01_B", "DA_UIMetaData_OutpostFurniture_Rsr_Cabinet_S_01_B", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetaData_OutpostFurniture_Rsr_Cabinet_S_02_A_Blue", "/Game/Pioneer/Items/Outpost/Furniture/Rsr_Cabinet_S_02_A_Blue/DA_UIMetaData_OutpostFurniture_Rsr_Cabinet_S_02_A_Blue", "DA_UIMetaData_OutpostFurniture_Rsr_Cabinet_S_02_A_Blue", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetaData_OutpostFurniture_Rsr_CeilingLight_01_A", "/Game/Pioneer/Items/Outpost/Furniture/Rsr_CeilingLight_01_A/DA_UIMetaData_OutpostFurniture_Rsr_CeilingLight_01_A", "DA_UIMetaData_OutpostFurniture_Rsr_CeilingLight_01_A", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetaData_OutpostFurniture_Rsr_Stool_01_A", "/Game/Pioneer/Items/Outpost/Furniture/Rsr_Stool_01_A/DA_UIMetaData_OutpostFurniture_Rsr_Stool_01_A", "DA_UIMetaData_OutpostFurniture_Rsr_Stool_01_A", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
    ];
}
