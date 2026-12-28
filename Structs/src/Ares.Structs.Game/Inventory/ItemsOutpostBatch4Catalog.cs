namespace Ares.Structs.Game.Inventory;

/// <summary>
/// Extracted localization entry preserving empty source strings as <see langword="null"/>.
/// </summary>
public sealed record ItemsOutpostBatch4LocalizationEntry(
    string? History,
    string? Namespace,
    string? Key,
    string? Source);

/// <summary>
/// Extracted 3D vector value.
/// </summary>
public sealed record ItemsOutpostBatch4Vector3(double X, double Y, double Z);

/// <summary>
/// Extracted 3D rotator value.
/// </summary>
public sealed record ItemsOutpostBatch4Rotator(double Pitch, double Yaw, double Roll);

/// <summary>
/// Extracted quaternion rotation value.
/// </summary>
public sealed record ItemsOutpostBatch4Quat(double X, double Y, double Z, double W);

/// <summary>
/// Extracted rigid transform containing rotation quaternion and translation vector.
/// </summary>
public sealed record ItemsOutpostBatch4Transform(ItemsOutpostBatch4Quat Rotation, ItemsOutpostBatch4Vector3 Translation);

/// <summary>
/// Extracted furniture slot entry with unresolved <c>SlotDataAsset</c> import left <see langword="null"/>.
/// </summary>
public sealed record ItemsOutpostBatch4SlotEntry(
    ItemsOutpostBatch4Vector3 Location,
    ItemsOutpostBatch4Rotator Rotation,
    string? SlotDataAsset,
    int GridOrder);

/// <summary>
/// Extracted <c>DA_Outpost_Furniture_*_Persistence</c> export from <c>/Game/Pioneer/Items/Outpost/</c>.
/// </summary>
public sealed record ItemsOutpostBatch4PersistenceEntry(
    string AssetName,
    string PackagePath,
    string ExportName,
    string? IdentifierTagName,
    int AssetId);

/// <summary>
/// Extracted <c>DA_Outpost_Furniture_*</c> export from <c>/Game/Pioneer/Items/Outpost/</c>.
/// </summary>
public sealed record ItemsOutpostBatch4FurnitureEntry(
    string AssetName,
    string PackagePath,
    string ExportName,
    int? ItemType,
    string? MeshPath,
    string? ActorClassPath,
    bool? AutomaticallyCalculateSizeTags,
    IReadOnlyList<ItemsOutpostBatch4SlotEntry>? Slots,
    ItemsOutpostBatch4Transform? OffsetTransform,
    ItemsOutpostBatch4Transform? AnimationOffset,
    string? CharacterAnimationsPath,
    string? PersistenceDataAsset,
    IReadOnlyList<string> Tags,
    int DevelopmentAvailability);

/// <summary>
/// Extracted <c>UIOutpostItemMetaDataItem_0</c> export from <c>/Game/Pioneer/Items/Outpost/</c>.
/// </summary>
public sealed record ItemsOutpostBatch4UiMetadataEntry(
    string AssetName,
    string PackagePath,
    string ExportName,
    string? PersistenceDataAsset,
    string? IconPath,
    ItemsOutpostBatch4LocalizationEntry? DisplayName,
    IReadOnlyList<string> DisplayTags,
    int QualityLevel);

/// <summary>
/// Undecoded outer <c>UIMetaDataAsset</c> export preserved with <see langword="null"/> properties.
/// </summary>
public sealed record ItemsOutpostBatch4UndecodedExportEntry(
    string AssetName,
    string PackagePath,
    string ExportName,
    int SerialSize,
    string SchemaStatus,
    string? Properties);

/// <summary>
/// Verified catalog for extracted batch 4 from <c>/Game/Pioneer/Items/Outpost/</c> (25 packages / 37 exports).
/// </summary>
public static class ItemsOutpostBatch4Catalog
{
    public const int PackageCount = 25;
    public const int ExportCount = 37;
    public const int CompleteExportCount = 25;
    public const int UndecodedExportCount = 12;

    public static IReadOnlyList<ItemsOutpostBatch4PersistenceEntry> PersistenceEntries { get; } =
    [
        new("DA_Outpost_Furniture_Res_Table_01_A_Persistence", "/Game/Pioneer/Items/Outpost/Furniture/DA_Outpost_Furniture_Res_Table_01_A_Persistence", "DA_Outpost_Furniture_Res_Table_01_A_Persistence", "Online.Outpost.Furniture.Res_Table_01_A", 1692859528),
        new("DA_Outpost_Furniture_Res_Table_02_A_Persistence", "/Game/Pioneer/Items/Outpost/Furniture/DA_Outpost_Furniture_Res_Table_02_A_Persistence", "DA_Outpost_Furniture_Res_Table_02_A_Persistence", "Online.Outpost.Furniture.Res_Table_02_A", -1356433806),
        new("DA_Outpost_Furniture_Res_Table_03_A_Persistence", "/Game/Pioneer/Items/Outpost/Furniture/DA_Outpost_Furniture_Res_Table_03_A_Persistence", "DA_Outpost_Furniture_Res_Table_03_A_Persistence", "Online.Outpost.Furniture.Res_Table_03_A", 1451196113),
        new("DA_Outpost_Furniture_Rsr_Chair_01_A_Persistence", "/Game/Pioneer/Items/Outpost/Furniture/DA_Outpost_Furniture_Rsr_Chair_01_A_Persistence", "DA_Outpost_Furniture_Rsr_Chair_01_A_Persistence", "Online.Outpost.Furniture.Rsr_Chair_01_A", 1378686431),
        new("DA_Outpost_Furniture_Rsr_Chair_02_A_Persistence", "/Game/Pioneer/Items/Outpost/Furniture/DA_Outpost_Furniture_Rsr_Chair_02_A_Persistence", "DA_Outpost_Furniture_Rsr_Chair_02_A_Persistence", "Online.Outpost.Furniture.Rsr_Chair_02_A", 1991556890),
        new("DA_Outpost_Furniture_Sct_Chair_01_A_Persistence", "/Game/Pioneer/Items/Outpost/Furniture/DA_Outpost_Furniture_Sct_Chair_01_A_Persistence", "DA_Outpost_Furniture_Sct_Chair_01_A_Persistence", "Online.Outpost.Furniture.Sct_Chair_01_A", 924213697),
        new("DA_Outpost_Furniture_Wrh_Chair_01_A_Persistence", "/Game/Pioneer/Items/Outpost/Furniture/DA_Outpost_Furniture_Wrh_Chair_01_A_Persistence", "DA_Outpost_Furniture_Wrh_Chair_01_A_Persistence", "Online.Outpost.Furniture.Wrh_Chair_01_A", -580815802),
    ];

    public static IReadOnlyList<ItemsOutpostBatch4FurnitureEntry> FurnitureEntries { get; } =
    [
        new(
            "DA_Outpost_Furniture_Res_Table_02_A",
            "/Game/Pioneer/Items/Outpost/Furniture/DA_Outpost_Furniture_Res_Table_02_A",
            "DA_Outpost_Furniture_Res_Table_02_A",
            null,
            "/Game/Pioneer/Environment/Props/Residential/Table_02/SM_Res_Table_02_A.SM_Res_Table_02_A",
            null,
            null,
            [
                new ItemsOutpostBatch4SlotEntry(new ItemsOutpostBatch4Vector3(32.000000391908472, -64, 79), new ItemsOutpostBatch4Rotator(0, 0, 0), null, 60),
                new ItemsOutpostBatch4SlotEntry(new ItemsOutpostBatch4Vector3(32.000000083555953, 64, 79.000000000000028), new ItemsOutpostBatch4Rotator(0, 0, 0), null, 40),
                new ItemsOutpostBatch4SlotEntry(new ItemsOutpostBatch4Vector3(-32.000000077364987, 64, 79.000000000000114), new ItemsOutpostBatch4Rotator(0, 0, 0), null, 10),
                new ItemsOutpostBatch4SlotEntry(new ItemsOutpostBatch4Vector3(-31.999999608091528, -64, 78.999999999999488), new ItemsOutpostBatch4Rotator(0, 0, 0), null, 30),
                new ItemsOutpostBatch4SlotEntry(new ItemsOutpostBatch4Vector3(32.000000339881751, 0, 79), new ItemsOutpostBatch4Rotator(0, 0, 0), null, 50),
                new ItemsOutpostBatch4SlotEntry(new ItemsOutpostBatch4Vector3(-31.999999660118249, 0, 78.999999999999488), new ItemsOutpostBatch4Rotator(0, 0, 0), null, 20),
            ],
            null,
            null,
            null,
            null,
            ["Outpost.ItemType.Furniture.Floor", "Outpost.Furniture.Table", "Outpost.ItemSize.Y.300", "Outpost.ItemSize.X.100", "Online.Release.2.0"],
            2),
        new(
            "DA_Outpost_Furniture_Res_Table_03_A",
            "/Game/Pioneer/Items/Outpost/Furniture/DA_Outpost_Furniture_Res_Table_03_A",
            "DA_Outpost_Furniture_Res_Table_03_A",
            null,
            "/Game/Pioneer/Environment/Props/Residential/Table_03/SM_Res_Table_03_A.SM_Res_Table_03_A",
            null,
            null,
            [
                new ItemsOutpostBatch4SlotEntry(new ItemsOutpostBatch4Vector3(-90, -50, 100), new ItemsOutpostBatch4Rotator(0, 0, 0), null, -1),
                new ItemsOutpostBatch4SlotEntry(new ItemsOutpostBatch4Vector3(-90, 50, 100), new ItemsOutpostBatch4Rotator(0, 0, 0), null, -1),
                new ItemsOutpostBatch4SlotEntry(new ItemsOutpostBatch4Vector3(90, 50, 100), new ItemsOutpostBatch4Rotator(0, 180, 0), null, -1),
                new ItemsOutpostBatch4SlotEntry(new ItemsOutpostBatch4Vector3(90, -50, 100), new ItemsOutpostBatch4Rotator(0, 180, 0), null, -1),
                new ItemsOutpostBatch4SlotEntry(new ItemsOutpostBatch4Vector3(32.00000012570964, 35.668848575301354, 87.8), new ItemsOutpostBatch4Rotator(0, 0, 0), null, 60),
                new ItemsOutpostBatch4SlotEntry(new ItemsOutpostBatch4Vector3(-31.99999987429036, 35.668848575301354, 87.8), new ItemsOutpostBatch4Rotator(0, 0, 0), null, 20),
                new ItemsOutpostBatch4SlotEntry(new ItemsOutpostBatch4Vector3(-31.99999987429036, -92.331151424698646, 87.8), new ItemsOutpostBatch4Rotator(0, 0, 0), null, 40),
                new ItemsOutpostBatch4SlotEntry(new ItemsOutpostBatch4Vector3(32.00000012570964, -28.331151424698646, 87.8), new ItemsOutpostBatch4Rotator(0, 0, 0), null, 70),
                new ItemsOutpostBatch4SlotEntry(new ItemsOutpostBatch4Vector3(-31.99999987429036, -28.331151424698646, 87.8), new ItemsOutpostBatch4Rotator(0, 0, 0), null, 30),
                new ItemsOutpostBatch4SlotEntry(new ItemsOutpostBatch4Vector3(32.00000012570964, -92.331151424698646, 87.8), new ItemsOutpostBatch4Rotator(0, 0, 0), null, 80),
                new ItemsOutpostBatch4SlotEntry(new ItemsOutpostBatch4Vector3(31.999998430395145, 99.668848575301354, 87.8), new ItemsOutpostBatch4Rotator(0, 0, 0), null, 50),
                new ItemsOutpostBatch4SlotEntry(new ItemsOutpostBatch4Vector3(-32.000001569604855, 99.668848575301354, 87.8), new ItemsOutpostBatch4Rotator(0, 0, 0), null, 10),
            ],
            null,
            null,
            null,
            null,
            ["Outpost.Furniture.Table", "Outpost.ItemType.Furniture.Floor", "Outpost.ItemSize.X.200", "Outpost.ItemSize.Y.400", "Online.Release.2.0"],
            2),
        new(
            "DA_Outpost_Furniture_Rsr_Chair_01_A",
            "/Game/Pioneer/Items/Outpost/Furniture/DA_Outpost_Furniture_Rsr_Chair_01_A",
            "DA_Outpost_Furniture_Rsr_Chair_01_A",
            null,
            "/Game/Pioneer/Environment/Props/Research/Chair_01/SM_Rsr_Chair_01_A.SM_Rsr_Chair_01_A",
            null,
            false,
            [
                new ItemsOutpostBatch4SlotEntry(new ItemsOutpostBatch4Vector3(-22.878617, 0.412072, 79.015115), new ItemsOutpostBatch4Rotator(0, 91.297168, -69.945298), null, 10),
            ],
            null,
            new ItemsOutpostBatch4Transform(new ItemsOutpostBatch4Quat(0, 0, -0.70710678118654757, 0.70710678118654746), new ItemsOutpostBatch4Vector3(0, 0, 0)),
            null,
            null,
            ["Outpost.Furniture.Chair", "Outpost.ItemType.Furniture.Floor", "Online.Release.2.0", "Outpost.ItemSize.X.50", "Outpost.ItemSize.Y.50"],
            2),
        new(
            "DA_Outpost_Furniture_Rsr_Chair_02_A",
            "/Game/Pioneer/Items/Outpost/Furniture/DA_Outpost_Furniture_Rsr_Chair_02_A",
            "DA_Outpost_Furniture_Rsr_Chair_02_A",
            null,
            "/Game/Pioneer/Environment/Props/Research/Chair_02/SM_Rsr_Chair_02_A.SM_Rsr_Chair_02_A",
            null,
            false,
            [
                new ItemsOutpostBatch4SlotEntry(new ItemsOutpostBatch4Vector3(-22.878617, 0.412072, 79.015115), new ItemsOutpostBatch4Rotator(0, 91.297168, -69.945298), null, 10),
            ],
            null,
            null,
            null,
            null,
            ["Outpost.Furniture.Chair", "Outpost.ItemType.Furniture.Floor", "Online.Release.2.0", "Outpost.ItemSize.X.50", "Outpost.ItemSize.Y.50"],
            2),
        new(
            "DA_Outpost_Furniture_Sct_Chair_01_A",
            "/Game/Pioneer/Items/Outpost/Furniture/DA_Outpost_Furniture_Sct_Chair_01_A",
            "DA_Outpost_Furniture_Sct_Chair_01_A",
            null,
            "/Game/Pioneer/Environment/Props/Security/Chair_01/SM_Sct_Chair_01_A.SM_Sct_Chair_01_A",
            null,
            false,
            [
                new ItemsOutpostBatch4SlotEntry(new ItemsOutpostBatch4Vector3(-24.426314234094221, 0.37702637492494118, 78.449980473545764), new ItemsOutpostBatch4Rotator(0, 91.297168, -69.945298), null, 10),
            ],
            null,
            new ItemsOutpostBatch4Transform(new ItemsOutpostBatch4Quat(0, 0, -0.70710678118654757, 0.70710678118654757), new ItemsOutpostBatch4Vector3(0, 0, 0)),
            null,
            null,
            ["Outpost.Furniture.Chair", "Outpost.ItemType.Furniture.Floor", "Online.Release.2.0", "Outpost.ItemSize.X.50", "Outpost.ItemSize.Y.50"],
            2),
        new(
            "DA_Outpost_Furniture_Wrh_Chair_01_A",
            "/Game/Pioneer/Items/Outpost/Furniture/DA_Outpost_Furniture_Wrh_Chair_01_A",
            "DA_Outpost_Furniture_Wrh_Chair_01_A",
            1,
            null,
            "/Game/Pioneer/Items/Outpost/Furniture/BP_Outpost_Wrh_Chair_01_A.BP_Outpost_Wrh_Chair_01_A_C",
            false,
            [
                new ItemsOutpostBatch4SlotEntry(new ItemsOutpostBatch4Vector3(-22.1868, 0.427737, 63.864007), new ItemsOutpostBatch4Rotator(0, 91.297168, -69.945298), null, 10),
            ],
            new ItemsOutpostBatch4Transform(new ItemsOutpostBatch4Quat(0, 0, 0, 0), new ItemsOutpostBatch4Vector3(10, 0, 0)),
            new ItemsOutpostBatch4Transform(new ItemsOutpostBatch4Quat(0, 0, -0.70710678118654757, 0.70710678118654746), new ItemsOutpostBatch4Vector3(85, 5, 0)),
            "/Game/Pioneer/Characters/Avatar/Animations/DataAssets/Frontend/DA_FrontendAnimation_Outpost_Furniture_Chair.DA_FrontendAnimation_Outpost_Furniture_Chair",
            null,
            ["Outpost.Furniture.Chair", "Outpost.ItemType.Furniture.Floor", "Online.Release.2.0", "Outpost.ItemSize.X.50", "Outpost.ItemSize.Y.50"],
            2),
    ];

    public static IReadOnlyList<ItemsOutpostBatch4UiMetadataEntry> UiMetadataEntries { get; } =
    [
        new("DA_UIMetaData_Outpost_Furniture_BarTable_01_A", "/Game/Pioneer/Items/Outpost/Furniture/DA_UIMetaData_Outpost_Furniture_BarTable_01_A", "UIOutpostItemMetaDataItem_0", null, "/Game/Pioneer/Items/Outpost/Furniture/T_UI_Icon_Outpost_Furniture_BarTable_01_A.T_UI_Icon_Outpost_Furniture_BarTable_01_A", new ItemsOutpostBatch4LocalizationEntry("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_Outpost_Furniture.ST_Outpost_Furniture", "ID_OUTPOST_FURNITURE_BARTABLE_01_A", null), ["UI.ItemClassification.Category.Furniture.Tables"], 1),
        new("DA_UIMetaData_Outpost_Furniture_CafeteriaTable_01_A", "/Game/Pioneer/Items/Outpost/Furniture/DA_UIMetaData_Outpost_Furniture_CafeteriaTable_01_A", "UIOutpostItemMetaDataItem_0", null, "/Game/Pioneer/Items/Outpost/Furniture/T_UI_Icon_Outpost_Furniture_CafeteriaTable_01_A.T_UI_Icon_Outpost_Furniture_CafeteriaTable_01_A", new ItemsOutpostBatch4LocalizationEntry("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_Outpost_Furniture.ST_Outpost_Furniture", "ID_OUTPOST_FURNITURE_CAFETERIATABLE_01_A", null), ["UI.ItemClassification.Category.Furniture.Tables"], 1),
        new("DA_UIMetaData_Outpost_Furniture_Cmr_Chair_01_A", "/Game/Pioneer/Items/Outpost/Furniture/DA_UIMetaData_Outpost_Furniture_Cmr_Chair_01_A", "UIOutpostItemMetaDataItem_0", null, "/Game/Pioneer/Items/Outpost/Furniture/T_UI_Icon_Outpost_Furniture_Cmr_Chair_01_A.T_UI_Icon_Outpost_Furniture_Cmr_Chair_01_A", new ItemsOutpostBatch4LocalizationEntry("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_Outpost_Furniture.ST_Outpost_Furniture", "ID_OUTPOST_FURNITURE_CMR_CHAIR_01_A", null), ["UI.ItemClassification.Category.Furniture.Seating"], 1),
        new("DA_UIMetaData_Outpost_Furniture_Cmr_Chair_03_A", "/Game/Pioneer/Items/Outpost/Furniture/DA_UIMetaData_Outpost_Furniture_Cmr_Chair_03_A", "UIOutpostItemMetaDataItem_0", null, "/Game/Pioneer/Items/Outpost/Furniture/T_UI_Icon_Outpost_Furniture_Cmr_Chair_03_A.T_UI_Icon_Outpost_Furniture_Cmr_Chair_03_A", new ItemsOutpostBatch4LocalizationEntry("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_Outpost_Furniture.ST_Outpost_Furniture", "ID_OUTPOST_FURNITURE_CMR_CHAIR_03_A", null), ["UI.ItemClassification.Category.Furniture.Seating"], 1),
        new("DA_UIMetaData_Outpost_Furniture_Cmr_Table_02_A", "/Game/Pioneer/Items/Outpost/Furniture/DA_UIMetaData_Outpost_Furniture_Cmr_Table_02_A", "UIOutpostItemMetaDataItem_0", null, "/Game/Pioneer/Items/Outpost/Furniture/T_UI_Icon_Outpost_Furniture_Cmr_Table_02_A.T_UI_Icon_Outpost_Furniture_Cmr_Table_02_A", new ItemsOutpostBatch4LocalizationEntry("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_Outpost_Furniture.ST_Outpost_Furniture", "ID_OUTPOST_FURNITURE_CMR_TABLE_02_A", null), ["UI.ItemClassification.Category.Furniture.Tables"], 4),
        new("DA_UIMetaData_Outpost_Furniture_Gvt_Chair_01", "/Game/Pioneer/Items/Outpost/Furniture/DA_UIMetaData_Outpost_Furniture_Gvt_Chair_01", "UIOutpostItemMetaDataItem_0", null, "/Game/Pioneer/Items/Outpost/Furniture/T_UI_Icon_Outpost_Furniture_Gvt_Chair_01.T_UI_Icon_Outpost_Furniture_Gvt_Chair_01", new ItemsOutpostBatch4LocalizationEntry("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_Outpost_Furniture.ST_Outpost_Furniture", "ID_OUTPOST_FURNITURE_GVT_CHAIR_01", null), ["UI.ItemClassification.Category.Furniture.Seating"], 1),
        new("DA_UIMetaData_Outpost_Furniture_Gvt_Chair_02_A", "/Game/Pioneer/Items/Outpost/Furniture/DA_UIMetaData_Outpost_Furniture_Gvt_Chair_02_A", "UIOutpostItemMetaDataItem_0", null, "/Game/Pioneer/Items/Outpost/Furniture/T_UI_Icon_Outpost_Furniture_Gvt_Chair_02_A.T_UI_Icon_Outpost_Furniture_Gvt_Chair_02_A", new ItemsOutpostBatch4LocalizationEntry("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_Outpost_Furniture.ST_Outpost_Furniture", "ID_OUTPOST_FURNITURE_GVT_CHAIR_02_A", null), ["UI.ItemClassification.Category.Furniture.Seating"], 1),
        new("DA_UIMetaData_Outpost_Furniture_HOR_Chair_01_A", "/Game/Pioneer/Items/Outpost/Furniture/DA_UIMetaData_Outpost_Furniture_HOR_Chair_01_A", "UIOutpostItemMetaDataItem_0", null, "/Game/Pioneer/Items/Outpost/Furniture/T_UI_Icon_Outpost_Furniture_HOR_Chair_01_A.T_UI_Icon_Outpost_Furniture_HOR_Chair_01_A", new ItemsOutpostBatch4LocalizationEntry("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_Outpost_Furniture.ST_Outpost_Furniture", "ID_OUTPOST_FURNITURE_HOR_CHAIR_01_A", null), ["UI.ItemClassification.Category.Furniture.Seating"], 2),
        new("DA_UIMetaData_Outpost_Furniture_RST_Table_01_A", "/Game/Pioneer/Items/Outpost/Furniture/DA_UIMetaData_Outpost_Furniture_RST_Table_01_A", "UIOutpostItemMetaDataItem_0", null, "/Game/Pioneer/Items/Outpost/Furniture/T_UI_Icon_Outpost_Furniture_RST_Table_01_A.T_UI_Icon_Outpost_Furniture_RST_Table_01_A", new ItemsOutpostBatch4LocalizationEntry("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_Outpost_Furniture.ST_Outpost_Furniture", "ID_OUTPOST_FURNITURE_RST_TABLE_01_A", null), ["UI.ItemClassification.Category.Furniture.Tables"], 3),
        new("DA_UIMetaData_Outpost_Furniture_Res_Armchair_01_A", "/Game/Pioneer/Items/Outpost/Furniture/DA_UIMetaData_Outpost_Furniture_Res_Armchair_01_A", "UIOutpostItemMetaDataItem_0", null, "/Game/Pioneer/Items/Outpost/Furniture/T_UI_Icon_Outpost_Furniture_Res_Armchair_01_A.T_UI_Icon_Outpost_Furniture_Res_Armchair_01_A", new ItemsOutpostBatch4LocalizationEntry("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_Outpost_Furniture.ST_Outpost_Furniture", "ID_OUTPOST_FURNITURE_RES_ARMCHAIR_01_A", null), ["UI.ItemClassification.Category.Furniture.Seating"], 5),
        new("DA_UIMetaData_Outpost_Furniture_Res_Chair_02_A", "/Game/Pioneer/Items/Outpost/Furniture/DA_UIMetaData_Outpost_Furniture_Res_Chair_02_A", "UIOutpostItemMetaDataItem_0", null, "/Game/Pioneer/Items/Outpost/Furniture/T_UI_Icon_Outpost_Furniture_Res_Chair_02_A.T_UI_Icon_Outpost_Furniture_Res_Chair_02_A", new ItemsOutpostBatch4LocalizationEntry("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_Outpost_Furniture.ST_Outpost_Furniture", "ID_OUTPOST_FURNITURE_RES_CHAIR_02_A", null), ["UI.ItemClassification.Category.Furniture.Seating"], 3),
        new("DA_UIMetaData_Outpost_Furniture_Res_Chair_03_A", "/Game/Pioneer/Items/Outpost/Furniture/DA_UIMetaData_Outpost_Furniture_Res_Chair_03_A", "UIOutpostItemMetaDataItem_0", null, "/Game/Pioneer/Items/Outpost/Furniture/T_UI_Icon_Outpost_Furniture_Res_Chair_03_A.T_UI_Icon_Outpost_Furniture_Res_Chair_03_A", new ItemsOutpostBatch4LocalizationEntry("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_Outpost_Furniture.ST_Outpost_Furniture", "ID_OUTPOST_FURNITURE_RES_CHAIR_03_A", null), ["UI.ItemClassification.Category.Furniture.Seating"], 1),
    ];

    public static IReadOnlyList<ItemsOutpostBatch4UndecodedExportEntry> UndecodedExports { get; } =
    [
        new("DA_UIMetaData_Outpost_Furniture_BarTable_01_A", "/Game/Pioneer/Items/Outpost/Furniture/DA_UIMetaData_Outpost_Furniture_BarTable_01_A", "DA_UIMetaData_Outpost_Furniture_BarTable_01_A", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetaData_Outpost_Furniture_CafeteriaTable_01_A", "/Game/Pioneer/Items/Outpost/Furniture/DA_UIMetaData_Outpost_Furniture_CafeteriaTable_01_A", "DA_UIMetaData_Outpost_Furniture_CafeteriaTable_01_A", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetaData_Outpost_Furniture_Cmr_Chair_01_A", "/Game/Pioneer/Items/Outpost/Furniture/DA_UIMetaData_Outpost_Furniture_Cmr_Chair_01_A", "DA_UIMetaData_Outpost_Furniture_Cmr_Chair_01_A", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetaData_Outpost_Furniture_Cmr_Chair_03_A", "/Game/Pioneer/Items/Outpost/Furniture/DA_UIMetaData_Outpost_Furniture_Cmr_Chair_03_A", "DA_UIMetaData_Outpost_Furniture_Cmr_Chair_03_A", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetaData_Outpost_Furniture_Cmr_Table_02_A", "/Game/Pioneer/Items/Outpost/Furniture/DA_UIMetaData_Outpost_Furniture_Cmr_Table_02_A", "DA_UIMetaData_Outpost_Furniture_Cmr_Table_02_A", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetaData_Outpost_Furniture_Gvt_Chair_01", "/Game/Pioneer/Items/Outpost/Furniture/DA_UIMetaData_Outpost_Furniture_Gvt_Chair_01", "DA_UIMetaData_Outpost_Furniture_Gvt_Chair_01", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetaData_Outpost_Furniture_Gvt_Chair_02_A", "/Game/Pioneer/Items/Outpost/Furniture/DA_UIMetaData_Outpost_Furniture_Gvt_Chair_02_A", "DA_UIMetaData_Outpost_Furniture_Gvt_Chair_02_A", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetaData_Outpost_Furniture_HOR_Chair_01_A", "/Game/Pioneer/Items/Outpost/Furniture/DA_UIMetaData_Outpost_Furniture_HOR_Chair_01_A", "DA_UIMetaData_Outpost_Furniture_HOR_Chair_01_A", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetaData_Outpost_Furniture_RST_Table_01_A", "/Game/Pioneer/Items/Outpost/Furniture/DA_UIMetaData_Outpost_Furniture_RST_Table_01_A", "DA_UIMetaData_Outpost_Furniture_RST_Table_01_A", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetaData_Outpost_Furniture_Res_Armchair_01_A", "/Game/Pioneer/Items/Outpost/Furniture/DA_UIMetaData_Outpost_Furniture_Res_Armchair_01_A", "DA_UIMetaData_Outpost_Furniture_Res_Armchair_01_A", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetaData_Outpost_Furniture_Res_Chair_02_A", "/Game/Pioneer/Items/Outpost/Furniture/DA_UIMetaData_Outpost_Furniture_Res_Chair_02_A", "DA_UIMetaData_Outpost_Furniture_Res_Chair_02_A", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetaData_Outpost_Furniture_Res_Chair_03_A", "/Game/Pioneer/Items/Outpost/Furniture/DA_UIMetaData_Outpost_Furniture_Res_Chair_03_A", "DA_UIMetaData_Outpost_Furniture_Res_Chair_03_A", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
    ];
}
