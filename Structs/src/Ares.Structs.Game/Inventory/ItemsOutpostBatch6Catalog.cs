namespace Ares.Structs.Game.Inventory;

/// <summary>
/// Extracted 3D vector value.
/// </summary>
public sealed record ItemsOutpostBatch6Vector3(double X, double Y, double Z);

/// <summary>
/// Extracted quaternion rotation value.
/// </summary>
public sealed record ItemsOutpostBatch6Quaternion(double X, double Y, double Z, double W);

/// <summary>
/// Extracted Euler rotator value.
/// </summary>
public sealed record ItemsOutpostBatch6Rotator(double Pitch, double Yaw, double Roll);

/// <summary>
/// Extracted transform preserving absent components as <see langword="null"/>.
/// </summary>
public sealed record ItemsOutpostBatch6Transform(
    ItemsOutpostBatch6Quaternion? Rotation,
    ItemsOutpostBatch6Vector3? Translation,
    ItemsOutpostBatch6Vector3? Scale3D);

/// <summary>
/// Extracted furniture slot entry preserving unresolved slot data asset refs as <see langword="null"/>.
/// </summary>
public sealed record ItemsOutpostBatch6SlotEntry(
    ItemsOutpostBatch6Vector3 Location,
    ItemsOutpostBatch6Rotator Rotation,
    string? SlotDataAsset,
    int GridOrder);

/// <summary>
/// Extracted localization entry preserving empty source strings as <see langword="null"/>.
/// </summary>
public sealed record ItemsOutpostBatch6LocalizationEntry(
    string? History,
    string? Namespace,
    string? Key,
    string? Source);

/// <summary>
/// Extracted <c>DA_Persistence_OutpostFurniture_*</c> export from <c>/Game/Pioneer/Items/Outpost/</c>.
/// </summary>
public sealed record ItemsOutpostBatch6PersistenceEntry(
    string AssetName,
    string PackagePath,
    string ExportName,
    string? IdentifierTagName,
    int AssetId);

/// <summary>
/// Extracted <c>DA_OutpostFurniture_*</c> export from <c>/Game/Pioneer/Items/Outpost/</c>.
/// </summary>
public sealed record ItemsOutpostBatch6FurnitureEntry(
    string AssetName,
    string PackagePath,
    string ExportName,
    int? ItemType,
    string? MeshPath,
    string? ActorClassPath,
    ItemsOutpostBatch6Transform? OffsetTransform,
    ItemsOutpostBatch6Vector3? SlotAlignment,
    double? RandomYawRange,
    IReadOnlyList<ItemsOutpostBatch6SlotEntry> Slots,
    ItemsOutpostBatch6Transform? AnimationOffset,
    string? CharacterAnimationsPath,
    bool? AutomaticallyCalculateSizeTags,
    string? PersistenceDataAsset,
    IReadOnlyList<string> Tags,
    int DevelopmentAvailability);

/// <summary>
/// Extracted <c>UIOutpostItemMetaDataItem_0</c> export from <c>/Game/Pioneer/Items/Outpost/</c>.
/// </summary>
public sealed record ItemsOutpostBatch6UiMetadataEntry(
    string AssetName,
    string PackagePath,
    string ExportName,
    string? PersistenceDataAsset,
    string? IconPath,
    ItemsOutpostBatch6LocalizationEntry? DisplayName,
    IReadOnlyList<string> DisplayTags,
    int? QualityLevel);

/// <summary>
/// Undecoded outer <c>UIMetaDataAsset</c> export preserved with <see langword="null"/> properties.
/// </summary>
public sealed record ItemsOutpostBatch6UndecodedExportEntry(
    string AssetName,
    string PackagePath,
    string ExportName,
    int SerialSize,
    string SchemaStatus,
    string? Properties);

/// <summary>
/// Verified catalog for extracted batch 6 from <c>/Game/Pioneer/Items/Outpost/</c> (25 packages / 33 exports).
/// </summary>
public static class ItemsOutpostBatch6Catalog
{
    public const int PackageCount = 25;
    public const int ExportCount = 33;
    public const int CompleteExportCount = 25;
    public const int UndecodedExportCount = 8;

    public static IReadOnlyList<ItemsOutpostBatch6PersistenceEntry> PersistenceEntries { get; } =
    [
        new("DA_Persistence_OutpostFurniture_FloorLamp_02_A", "/Game/Pioneer/Items/Outpost/Furniture/FloorLamp_02_A/DA_Persistence_OutpostFurniture_FloorLamp_02_A", "DA_Persistence_OutpostFurniture_FloorLamp_02_A", "Online.Item.OutpostFurniture.FloorLamp_02_A", 1488541747),
        new("DA_Persistence_OutpostFurniture_GlassCeilingLamp_01_A", "/Game/Pioneer/Items/Outpost/Furniture/GlassCeilingLamp_01_A/DA_Persistence_OutpostFurniture_GlassCeilingLamp_01_A", "DA_Persistence_OutpostFurniture_GlassCeilingLamp_01_A", "Online.Item.OutpostFurniture.GlassCeilingLamp_01_A", 457875543),
        new("DA_Persistence_OutpostFurniture_Gvt_LampCeiling_01_A", "/Game/Pioneer/Items/Outpost/Furniture/Gvt_LampCeiling_01_A/DA_Persistence_OutpostFurniture_Gvt_LampCeiling_01_A", "DA_Persistence_OutpostFurniture_Gvt_LampCeiling_01_A", "Online.Item.OutpostFurniture.Gvt_LampCeiling_01_A", -1382689142),
        new("DA_Persistence_OutpostFurniture_Gvt_Sofa_01_A", "/Game/Pioneer/Items/Outpost/Furniture/Gvt_Sofa_01_A/DA_Persistence_OutpostFurniture_Gvt_Sofa_01_A", "DA_Persistence_OutpostFurniture_Gvt_Sofa_01_A", "Online.Item.OutpostFurniture.Gvt_Sofa_01_A", -1706988078),
        new("DA_Persistence_OutpostFurniture_Gvt_Sofa_02_A", "/Game/Pioneer/Items/Outpost/Furniture/Gvt_Sofa_02_A/DA_Persistence_OutpostFurniture_Gvt_Sofa_02_A", "DA_Persistence_OutpostFurniture_Gvt_Sofa_02_A", "Online.Item.OutpostFurniture.Gvt_Sofa_02_A", 1004484926),
        new("DA_Persistence_OutpostFurniture_Gvt_Sofa_03_A", "/Game/Pioneer/Items/Outpost/Furniture/Gvt_Sofa_03_A/DA_Persistence_OutpostFurniture_Gvt_Sofa_03_A", "DA_Persistence_OutpostFurniture_Gvt_Sofa_03_A", "Online.Item.OutpostFurniture.Gvt_Sofa_03_A", 1386009155),
        new("DA_Persistence_OutpostFurniture_Hme_Stool_01_A", "/Game/Pioneer/Items/Outpost/Furniture/Hme_Stool_01_A/DA_Persistence_OutpostFurniture_Hme_Stool_01_A", "DA_Persistence_OutpostFurniture_Hme_Stool_01_A", "Online.Item.OutpostFurniture.Hme_Stool_01_A", 1978622898),
        new("DA_Persistence_OutpostFurniture_OfferingsConsole", "/Game/Pioneer/Items/Outpost/Furniture/OfferingsConsole/DA_Persistence_OutpostFurniture_OfferingsConsole", "DA_Persistence_OutpostFurniture_OfferingsConsole", "Online.Item.OutpostFurniture.OfferingsConsole", 150493492),
        new("DA_Persistence_OutpostFurniture_ProjectWinter_Table_01_A", "/Game/Pioneer/Items/Outpost/Furniture/ProjectWinter_Table_01_A/DA_Persistence_OutpostFurniture_ProjectWinter_Table_01_A", "DA_Persistence_OutpostFurniture_ProjectWinter_Table_01_A", "Online.Item.OutpostFurniture.ProjectWinter_Table_01_A", 1775816331),
    ];

    public static IReadOnlyList<ItemsOutpostBatch6FurnitureEntry> FurnitureEntries { get; } =
    [
        new("DA_OutpostFurniture_FloorLamp_02_A", "/Game/Pioneer/Items/Outpost/Furniture/FloorLamp_02_A/DA_OutpostFurniture_FloorLamp_02_A", "DA_OutpostFurniture_FloorLamp_02_A", null, "/Game/Pioneer/Environment/Props/Residential/FloorLamp_02/SM_FloorLamp_02_A.SM_FloorLamp_02_A", null, null, null, null, [], null, null, null, null, ["Outpost.ItemType.Furniture.Floor", "Outpost.Furniture.Lamp", "Outpost.ItemSize.X.100", "Outpost.ItemSize.Y.100", "Online.Release.2.0"], 2),
        new("DA_OutpostFurniture_GlassCeilingLamp_01_A", "/Game/Pioneer/Items/Outpost/Furniture/GlassCeilingLamp_01_A/DA_OutpostFurniture_GlassCeilingLamp_01_A", "DA_OutpostFurniture_GlassCeilingLamp_01_A", 1, null, "/Game/Pioneer/Items/Outpost/Furniture/GlassCeilingLamp_01_A/BP_GlassCeilingLamp_01_A_Outpost.BP_GlassCeilingLamp_01_A_Outpost_C", null, null, null, [], null, null, false, null, ["Outpost.ItemType.Furniture.Ceiling", "Outpost.Furniture.Lamp", "Outpost.ItemSize.X.100", "Outpost.ItemSize.Y.100", "Online.Release.2.0"], 2),
        new("DA_OutpostFurniture_Gvt_LampCeiling_01_A", "/Game/Pioneer/Items/Outpost/Furniture/Gvt_LampCeiling_01_A/DA_OutpostFurniture_Gvt_LampCeiling_01_A", "DA_OutpostFurniture_Gvt_LampCeiling_01_A", 1, null, "/Game/Pioneer/Items/Outpost/Furniture/Gvt_LampCeiling_01_A/BP_Gvt_LampCeiling_01_A_Outpost.BP_Gvt_LampCeiling_01_A_Outpost_C", null, null, null, [], null, null, false, null, ["Outpost.ItemType.Furniture.Ceiling", "Outpost.Furniture.Lamp", "Outpost.ItemSize.Y.50", "Online.Release.2.0", "Outpost.ItemSize.X.300"], 2),
        new("DA_OutpostFurniture_Gvt_Sofa_01_A", "/Game/Pioneer/Items/Outpost/Furniture/Gvt_Sofa_01_A/DA_OutpostFurniture_Gvt_Sofa_01_A", "DA_OutpostFurniture_Gvt_Sofa_01_A", null, "/Game/Pioneer/Environment/Props/Government/Sofa_01/SM_Gvt_Sofa_01_A.SM_Gvt_Sofa_01_A", null, new ItemsOutpostBatch6Transform(new ItemsOutpostBatch6Quaternion(0, 0, -0.70710678118654757, 0.70710678118654757), new ItemsOutpostBatch6Vector3(0, -60, 0), new ItemsOutpostBatch6Vector3(0.8, 0.8, 0.8)), new ItemsOutpostBatch6Vector3(-0.8, 0, 0), 5, [new ItemsOutpostBatch6SlotEntry(new ItemsOutpostBatch6Vector3(0.89718252382942509, 21.376971046241906, 73.943904776066361), new ItemsOutpostBatch6Rotator(-9.9999998623924245E-07, 1.2971673028269768, 69.945298000000079), null, 20), new ItemsOutpostBatch6SlotEntry(new ItemsOutpostBatch6Vector3(53.538234434358841, 27.585824535523702, 75.758516685028141), new ItemsOutpostBatch6Rotator(-3.4138076144976464, 190.70199569147707, -70.226191432856865), null, 30), new ItemsOutpostBatch6SlotEntry(new ItemsOutpostBatch6Vector3(-51.179753813302874, 25.174663569025235, 75.028373679044748), new ItemsOutpostBatch6Rotator(3.4138076145960796, 171.89233891417669, -70.226191432861015), null, 10)], new ItemsOutpostBatch6Transform(null, new ItemsOutpostBatch6Vector3(35, 125, 0), null), "/Game/Pioneer/Characters/Avatar/Animations/DataAssets/Frontend/DA_FrontendAnimation_Outpost_Furniture_Sofa_00.DA_FrontendAnimation_Outpost_Furniture_Sofa_00", null, null, ["Outpost.ItemType.Furniture.Floor", "Outpost.Furniture.Sofa", "Outpost.ItemSize.X.300", "Outpost.ItemSize.Y.200", "Online.Release.2.0"], 2),
        new("DA_OutpostFurniture_Gvt_Sofa_02_A", "/Game/Pioneer/Items/Outpost/Furniture/Gvt_Sofa_02_A/DA_OutpostFurniture_Gvt_Sofa_02_A", "DA_OutpostFurniture_Gvt_Sofa_02_A", 1, null, "/Game/Pioneer/Items/Outpost/Furniture/Gvt_Sofa_02_A/BP_Outpost_Gvt_Sofa_02_A.BP_Outpost_Gvt_Sofa_02_A_C", new ItemsOutpostBatch6Transform(null, new ItemsOutpostBatch6Vector3(0, -40, 0), new ItemsOutpostBatch6Vector3(0.9, 0.9, 0.9)), new ItemsOutpostBatch6Vector3(-0.8, 0, 0), 5, [new ItemsOutpostBatch6SlotEntry(new ItemsOutpostBatch6Vector3(-55.799347, 19.779749, 61.86248), new ItemsOutpostBatch6Rotator(-2.992009, 180.787828, -69.888009), null, 10), new ItemsOutpostBatch6SlotEntry(new ItemsOutpostBatch6Vector3(-0.097609, 19.303571, 62.979126), new ItemsOutpostBatch6Rotator(-1E-06, -3.702833, 69.945298), null, 20), new ItemsOutpostBatch6SlotEntry(new ItemsOutpostBatch6Vector3(56.952241, 19.779749, 61.862479), new ItemsOutpostBatch6Rotator(-2.992009, 180.787828, -69.888009), null, 30)], new ItemsOutpostBatch6Transform(null, new ItemsOutpostBatch6Vector3(10, 110, 0), null), "/Game/Pioneer/Characters/Avatar/Animations/DataAssets/Frontend/DA_FrontendAnimation_Outpost_Furniture_SofaNoArmrests_00.DA_FrontendAnimation_Outpost_Furniture_SofaNoArmrests_00", false, null, ["Outpost.ItemType.Furniture.Floor", "Outpost.Furniture.Sofa", "Online.Release.2.0", "Outpost.ItemSize.X.300", "Outpost.ItemSize.Y.100"], 2),
        new("DA_OutpostFurniture_Gvt_Sofa_03_A", "/Game/Pioneer/Items/Outpost/Furniture/Gvt_Sofa_03_A/DA_OutpostFurniture_Gvt_Sofa_03_A", "DA_OutpostFurniture_Gvt_Sofa_03_A", null, "/Game/Pioneer/Environment/Props/Government/Sofa_03/SM_Gvt_Sofa_03_A.SM_Gvt_Sofa_03_A", null, new ItemsOutpostBatch6Transform(null, null, new ItemsOutpostBatch6Vector3(0.85, 0.85, 0.85)), null, 15, [new ItemsOutpostBatch6SlotEntry(new ItemsOutpostBatch6Vector3(46.680767, -45.317473, 73.280274), new ItemsOutpostBatch6Rotator(-1E-06, -138.702831, 69.945298), null, 20), new ItemsOutpostBatch6SlotEntry(new ItemsOutpostBatch6Vector3(40.282711, 50.43971, 69.71229), new ItemsOutpostBatch6Rotator(-1E-06, -53.702832, 69.945298), null, 40), new ItemsOutpostBatch6SlotEntry(new ItemsOutpostBatch6Vector3(-37.35273, 53.949086, 71.301414), new ItemsOutpostBatch6Rotator(-1.712665, 240.995396, -70.015561), null, 30), new ItemsOutpostBatch6SlotEntry(new ItemsOutpostBatch6Vector3(-43.493748, -48.791383, 67.616796), new ItemsOutpostBatch6Rotator(-2.613892, -49.456424, -64.896342), null, 10)], new ItemsOutpostBatch6Transform(new ItemsOutpostBatch6Quaternion(0, 0, -0.38268343236508984, 0.92387953251128685), new ItemsOutpostBatch6Vector3(105, 130, 0), null), "/Game/Pioneer/Characters/Avatar/Animations/DataAssets/Frontend/DA_FrontendAnimation_Outpost_Furniture_SofaNoArmrests_00.DA_FrontendAnimation_Outpost_Furniture_SofaNoArmrests_00", false, null, ["Outpost.ItemType.Furniture.Floor", "Outpost.Furniture.Sofa", "Online.Release.2.0", "Outpost.ItemSize.X.300", "Outpost.ItemSize.Y.300"], 2),
        new("DA_OutpostFurniture_Hme_Stool_01_A", "/Game/Pioneer/Items/Outpost/Furniture/Hme_Stool_01_A/DA_OutpostFurniture_Hme_Stool_01_A", "DA_OutpostFurniture_Hme_Stool_01_A", 1, null, "/Game/Pioneer/Items/Outpost/Furniture/Hme_Stool_01_A/BP_Outpost_Hme_Stool_01_A.BP_Outpost_Hme_Stool_01_A_C", null, null, null, [], null, null, false, null, ["Outpost.ItemType.Furniture.Floor", "Outpost.Furniture.Stool", "Online.Release.2.0", "Outpost.ItemSize.X.50", "Outpost.ItemSize.Y.50"], 2),
        new("DA_OutpostFurniture_ProjectWinter_Table_01_A", "/Game/Pioneer/Items/Outpost/Furniture/ProjectWinter_Table_01_A/DA_OutpostFurniture_ProjectWinter_Table_01_A", "DA_OutpostFurniture_ProjectWinter_Table_01_A", null, "/Game/Pioneer/Environment/Props/FrontEnd/Events/WinterEvent/ProjectWinter_01/SM_ProjectWinter_Table_01_A.SM_ProjectWinter_Table_01_A", null, null, null, null, [new ItemsOutpostBatch6SlotEntry(new ItemsOutpostBatch6Vector3(-74.498240970186146, -64.286375118744019, 100.00000000000053), new ItemsOutpostBatch6Rotator(0, 0, 0), null, -1), new ItemsOutpostBatch6SlotEntry(new ItemsOutpostBatch6Vector3(64.000005152828834, 0.63149519266628928, 100), new ItemsOutpostBatch6Rotator(0, -179.999999, 0), null, -1), new ItemsOutpostBatch6SlotEntry(new ItemsOutpostBatch6Vector3(64.000005152828834, -63.36850480733375, 100), new ItemsOutpostBatch6Rotator(0, -179.999999, 0), null, -1), new ItemsOutpostBatch6SlotEntry(new ItemsOutpostBatch6Vector3(-36.179005807495592, 29.764678445567316, 82), new ItemsOutpostBatch6Rotator(0, 0, 0), null, 20), new ItemsOutpostBatch6SlotEntry(new ItemsOutpostBatch6Vector3(-36.179005807495592, -42.235321554432687, 82), new ItemsOutpostBatch6Rotator(0, 0, 0), null, 30), new ItemsOutpostBatch6SlotEntry(new ItemsOutpostBatch6Vector3(-74.498240970186146, -0.28637511874402577, 100.00000000000053), new ItemsOutpostBatch6Rotator(0, 0, 0), null, -1), new ItemsOutpostBatch6SlotEntry(new ItemsOutpostBatch6Vector3(-74.4982409633451, 64.513233113827937, 100.00000000000055), new ItemsOutpostBatch6Rotator(0, 0, 0), null, -1), new ItemsOutpostBatch6SlotEntry(new ItemsOutpostBatch6Vector3(64.000004741466654, 63.866108414008252, 100.00000000000006), new ItemsOutpostBatch6Rotator(0, -179.999999, 0), null, -1), new ItemsOutpostBatch6SlotEntry(new ItemsOutpostBatch6Vector3(-36.179006357192883, 101.92962949836198, 82), new ItemsOutpostBatch6Rotator(0, 0, 0), null, 10), new ItemsOutpostBatch6SlotEntry(new ItemsOutpostBatch6Vector3(25.510418163868344, 101.9296292778741, 82), new ItemsOutpostBatch6Rotator(0, 0, 0), null, 50), new ItemsOutpostBatch6SlotEntry(new ItemsOutpostBatch6Vector3(25.510418713565635, -42.235321774920557, 82), new ItemsOutpostBatch6Rotator(0, 0, 0), null, 70), new ItemsOutpostBatch6SlotEntry(new ItemsOutpostBatch6Vector3(25.510418713565635, 29.764678225079464, 82), new ItemsOutpostBatch6Rotator(0, 0, 0), null, 60), new ItemsOutpostBatch6SlotEntry(new ItemsOutpostBatch6Vector3(-36.179006431604705, -111.200748660739, 82), new ItemsOutpostBatch6Rotator(0, 0, 0), null, 40), new ItemsOutpostBatch6SlotEntry(new ItemsOutpostBatch6Vector3(25.510418089456515, -111.20074888122689, 82), new ItemsOutpostBatch6Rotator(0, 0, 0), null, 80)], null, null, null, null, ["Outpost.ItemType.Furniture.Floor", "Outpost.Furniture.Table", "Outpost.ItemSize.X.200", "Outpost.ItemSize.Y.300", "Online.Release.2.0"], 2),
    ];

    public static IReadOnlyList<ItemsOutpostBatch6UiMetadataEntry> UiMetadataEntries { get; } =
    [
        new("DA_UIMetaData_OutpostFurniture_FloorLamp_02_A", "/Game/Pioneer/Items/Outpost/Furniture/FloorLamp_02_A/DA_UIMetaData_OutpostFurniture_FloorLamp_02_A", "UIOutpostItemMetaDataItem_0", null, "/Game/Pioneer/Items/Outpost/Furniture/FloorLamp_02_A/T_UI_Icon_OutpostFurniture_FloorLamp_02_A.T_UI_Icon_OutpostFurniture_FloorLamp_02_A", new ItemsOutpostBatch6LocalizationEntry("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_Outpost_Furniture.ST_Outpost_Furniture", "ID_OUTPOST_FURNITURE_FLOORLAMP_02_A", null), ["UI.ItemClassification.Category.Furniture.Lighting"], 4),
        new("DA_UIMetaData_OutpostFurniture_GlassCeilingLamp_01_A", "/Game/Pioneer/Items/Outpost/Furniture/GlassCeilingLamp_01_A/DA_UIMetaData_OutpostFurniture_GlassCeilingLamp_01_A", "UIOutpostItemMetaDataItem_0", null, "/Game/Pioneer/Items/Outpost/Furniture/GlassCeilingLamp_01_A/T_UI_Icon_OutpostFurniture_GlassCeilingLamp_01_A.T_UI_Icon_OutpostFurniture_GlassCeilingLamp_01_A", new ItemsOutpostBatch6LocalizationEntry("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_Outpost_Furniture.ST_Outpost_Furniture", "ID_OUTPOST_FURNITURE_GLASSCEILINGLAMP_01_A", null), ["UI.ItemClassification.Category.Furniture.Lighting"], 4),
        new("DA_UIMetaData_OutpostFurniture_Gvt_LampCeiling_01_A", "/Game/Pioneer/Items/Outpost/Furniture/Gvt_LampCeiling_01_A/DA_UIMetaData_OutpostFurniture_Gvt_LampCeiling_01_A", "UIOutpostItemMetaDataItem_0", null, "/Game/Pioneer/Items/Outpost/Furniture/Gvt_LampCeiling_01_A/T_UI_Icon_OutpostFurniture_Gvt_LampCeiling_01_A.T_UI_Icon_OutpostFurniture_Gvt_LampCeiling_01_A", new ItemsOutpostBatch6LocalizationEntry("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_Outpost_Furniture.ST_Outpost_Furniture", "ID_OUTPOST_FURNITURE_GVT_LAMPCEILING_01_A", null), ["UI.ItemClassification.Category.Furniture.Lighting"], 2),
        new("DA_UIMetaData_OutpostFurniture_Gvt_Sofa_01_A", "/Game/Pioneer/Items/Outpost/Furniture/Gvt_Sofa_01_A/DA_UIMetaData_OutpostFurniture_Gvt_Sofa_01_A", "UIOutpostItemMetaDataItem_0", null, "/Game/Pioneer/Items/Outpost/Furniture/Gvt_Sofa_01_A/T_UI_Icon_OutpostFurniture_Gvt_Sofa_01_A.T_UI_Icon_OutpostFurniture_Gvt_Sofa_01_A", new ItemsOutpostBatch6LocalizationEntry("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_Outpost_Furniture.ST_Outpost_Furniture", "ID_OUTPOST_FURNITURE_GVT_SOFA_01_A", null), ["UI.ItemClassification.Category.Furniture.Seating"], 2),
        new("DA_UIMetaData_OutpostFurniture_Gvt_Sofa_02_A", "/Game/Pioneer/Items/Outpost/Furniture/Gvt_Sofa_02_A/DA_UIMetaData_OutpostFurniture_Gvt_Sofa_02_A", "UIOutpostItemMetaDataItem_0", null, "/Game/Pioneer/Items/Outpost/Furniture/Gvt_Sofa_02_A/T_UI_Icon_OutpostFurniture_Gvt_Sofa_02_A.T_UI_Icon_OutpostFurniture_Gvt_Sofa_02_A", new ItemsOutpostBatch6LocalizationEntry("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_Outpost_Furniture.ST_Outpost_Furniture", "ID_OUTPOST_FURNITURE_GVT_SOFA_02_A", null), ["UI.ItemClassification.Category.Furniture.Seating"], 1),
        new("DA_UIMetaData_OutpostFurniture_Gvt_Sofa_03_A", "/Game/Pioneer/Items/Outpost/Furniture/Gvt_Sofa_03_A/DA_UIMetaData_OutpostFurniture_Gvt_Sofa_03_A", "UIOutpostItemMetaDataItem_0", null, "/Game/Pioneer/Items/Outpost/Furniture/Gvt_Sofa_03_A/T_UI_Icon_OutpostFurniture_Gvt_Sofa_03_A.T_UI_Icon_OutpostFurniture_Gvt_Sofa_03_A", new ItemsOutpostBatch6LocalizationEntry("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_Outpost_Furniture.ST_Outpost_Furniture", "ID_OUTPOST_FURNITURE_GVT_SOFA_03_A", null), ["UI.ItemClassification.Category.Furniture.Seating"], 3),
        new("DA_UIMetaData_OutpostFurniture_Hme_Stool_01_A", "/Game/Pioneer/Items/Outpost/Furniture/Hme_Stool_01_A/DA_UIMetaData_OutpostFurniture_Hme_Stool_01_A", "UIOutpostItemMetaDataItem_0", null, "/Game/Pioneer/Items/Outpost/Furniture/Hme_Stool_01_A/T_UI_Icon_OutpostFurniture_Hme_Stool_01_A.T_UI_Icon_OutpostFurniture_Hme_Stool_01_A", new ItemsOutpostBatch6LocalizationEntry("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_Outpost_Furniture.ST_Outpost_Furniture", "ID_OUTPOST_FURNITURE_HME_STOOL_01_A", null), ["UI.ItemClassification.Category.Furniture.Seating"], 1),
        new("DA_UIMetaData_OutpostFurniture_OfferingsConsole", "/Game/Pioneer/Items/Outpost/Furniture/OfferingsConsole/DA_UIMetaData_OutpostFurniture_OfferingsConsole", "UIOutpostItemMetaDataItem_0", null, "/Game/Pioneer/Items/Outpost/Furniture/OfferingsConsole/T_UI_Icon_OutpostFurniture_OfferingsConsole.T_UI_Icon_OutpostFurniture_OfferingsConsole", new ItemsOutpostBatch6LocalizationEntry("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_Outpost_Furniture.ST_Outpost_Furniture", "ID_OUTPOST_FURNITURE_OFFERINGSCONSOLE", null), ["UI.ItemClassification.Category.Furniture.Tables"], 5),
    ];

    public static IReadOnlyList<ItemsOutpostBatch6UndecodedExportEntry> UndecodedExports { get; } =
    [
        new("DA_UIMetaData_OutpostFurniture_FloorLamp_02_A", "/Game/Pioneer/Items/Outpost/Furniture/FloorLamp_02_A/DA_UIMetaData_OutpostFurniture_FloorLamp_02_A", "DA_UIMetaData_OutpostFurniture_FloorLamp_02_A", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetaData_OutpostFurniture_GlassCeilingLamp_01_A", "/Game/Pioneer/Items/Outpost/Furniture/GlassCeilingLamp_01_A/DA_UIMetaData_OutpostFurniture_GlassCeilingLamp_01_A", "DA_UIMetaData_OutpostFurniture_GlassCeilingLamp_01_A", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetaData_OutpostFurniture_Gvt_LampCeiling_01_A", "/Game/Pioneer/Items/Outpost/Furniture/Gvt_LampCeiling_01_A/DA_UIMetaData_OutpostFurniture_Gvt_LampCeiling_01_A", "DA_UIMetaData_OutpostFurniture_Gvt_LampCeiling_01_A", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetaData_OutpostFurniture_Gvt_Sofa_01_A", "/Game/Pioneer/Items/Outpost/Furniture/Gvt_Sofa_01_A/DA_UIMetaData_OutpostFurniture_Gvt_Sofa_01_A", "DA_UIMetaData_OutpostFurniture_Gvt_Sofa_01_A", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetaData_OutpostFurniture_Gvt_Sofa_02_A", "/Game/Pioneer/Items/Outpost/Furniture/Gvt_Sofa_02_A/DA_UIMetaData_OutpostFurniture_Gvt_Sofa_02_A", "DA_UIMetaData_OutpostFurniture_Gvt_Sofa_02_A", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetaData_OutpostFurniture_Gvt_Sofa_03_A", "/Game/Pioneer/Items/Outpost/Furniture/Gvt_Sofa_03_A/DA_UIMetaData_OutpostFurniture_Gvt_Sofa_03_A", "DA_UIMetaData_OutpostFurniture_Gvt_Sofa_03_A", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetaData_OutpostFurniture_Hme_Stool_01_A", "/Game/Pioneer/Items/Outpost/Furniture/Hme_Stool_01_A/DA_UIMetaData_OutpostFurniture_Hme_Stool_01_A", "DA_UIMetaData_OutpostFurniture_Hme_Stool_01_A", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetaData_OutpostFurniture_OfferingsConsole", "/Game/Pioneer/Items/Outpost/Furniture/OfferingsConsole/DA_UIMetaData_OutpostFurniture_OfferingsConsole", "DA_UIMetaData_OutpostFurniture_OfferingsConsole", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
    ];
}
