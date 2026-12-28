namespace Ares.Structs.Game.Inventory;

/// <summary>
/// Extracted 3D vector value.
/// </summary>
public sealed record ItemsOutpostBatch8Vector3(double X, double Y, double Z);

/// <summary>
/// Extracted quaternion rotation value.
/// </summary>
public sealed record ItemsOutpostBatch8Quaternion(double X, double Y, double Z, double W);

/// <summary>
/// Extracted Euler rotator value.
/// </summary>
public sealed record ItemsOutpostBatch8Rotator(double Pitch, double Yaw, double Roll);

/// <summary>
/// Extracted transform preserving absent components as <see langword="null"/>.
/// </summary>
public sealed record ItemsOutpostBatch8Transform(
    ItemsOutpostBatch8Quaternion? Rotation,
    ItemsOutpostBatch8Vector3? Translation,
    ItemsOutpostBatch8Vector3? Scale3D);

/// <summary>
/// Extracted furniture slot entry preserving unresolved slot data asset refs as <see langword="null"/>.
/// </summary>
public sealed record ItemsOutpostBatch8SlotEntry(
    ItemsOutpostBatch8Vector3 Location,
    ItemsOutpostBatch8Rotator Rotation,
    string? SlotDataAsset,
    int GridOrder);

/// <summary>
/// Extracted localization entry preserving empty source strings as <see langword="null"/>.
/// </summary>
public sealed record ItemsOutpostBatch8LocalizationEntry(
    string? History,
    string? Namespace,
    string? Key,
    string? Source);

/// <summary>
/// Extracted <c>DA_*Persistence*</c> export from <c>/Game/Pioneer/Items/Outpost/</c>.
/// </summary>
public sealed record ItemsOutpostBatch8PersistenceEntry(
    string AssetName,
    string PackagePath,
    string ExportName,
    string? IdentifierTagName,
    int AssetId);

/// <summary>
/// Extracted <c>DA_OutpostFurniture_*</c> export from <c>/Game/Pioneer/Items/Outpost/</c>.
/// </summary>
public sealed record ItemsOutpostBatch8FurnitureEntry(
    string AssetName,
    string PackagePath,
    string ExportName,
    string? MeshPath,
    IReadOnlyList<string> MaterialOverrides,
    ItemsOutpostBatch8Transform? OffsetTransform,
    ItemsOutpostBatch8Vector3? SlotAlignment,
    double? RandomYawRange,
    IReadOnlyList<ItemsOutpostBatch8SlotEntry> Slots,
    ItemsOutpostBatch8Transform? AnimationOffset,
    string? CharacterAnimationsPath,
    bool? OverrideSlotCameraTransformFlag,
    ItemsOutpostBatch8Transform? OverrideSlotCameraTransform,
    string? PersistenceDataAsset,
    IReadOnlyList<string> Tags,
    int DevelopmentAvailability);

/// <summary>
/// Extracted <c>UIOutpostItemMetaDataItem_0</c> export from <c>/Game/Pioneer/Items/Outpost/</c>.
/// </summary>
public sealed record ItemsOutpostBatch8UiMetadataEntry(
    string AssetName,
    string PackagePath,
    string ExportName,
    string? PersistenceDataAsset,
    string? IconPath,
    ItemsOutpostBatch8LocalizationEntry? DisplayName,
    IReadOnlyList<string> DisplayTags,
    int? QualityLevel);

/// <summary>
/// Undecoded outer <c>UIMetaDataAsset</c> export preserved with <see langword="null"/> properties.
/// </summary>
public sealed record ItemsOutpostBatch8UndecodedExportEntry(
    string AssetName,
    string PackagePath,
    string ExportName,
    int SerialSize,
    string SchemaStatus,
    string? Properties);

/// <summary>
/// Verified catalog for extracted batch 8 from <c>/Game/Pioneer/Items/Outpost/</c> (25 packages / 30 exports).
/// </summary>
public static class ItemsOutpostBatch8Catalog
{
    public const int PackageCount = 25;
    public const int ExportCount = 30;
    public const int CompleteExportCount = 25;
    public const int UndecodedExportCount = 5;

    public static IReadOnlyList<ItemsOutpostBatch8PersistenceEntry> PersistenceEntries { get; } =
    [
        new("DA_Persistence_OutpostFurniture_Res_CeilingLamp_01_A", "/Game/Pioneer/Items/Outpost/Furniture/Res_CeilingLamp_01_A/DA_Persistence_OutpostFurniture_Res_CeilingLamp_01_A", "DA_Persistence_OutpostFurniture_Res_CeilingLamp_01_A", "Online.Item.OutpostFurniture.Res_CeilingLamp_01_A", -537864771),
        new("DA_Persistence_OutpostFurniture_Res_Closet_01_A", "/Game/Pioneer/Items/Outpost/Furniture/Res_Closet_01_A/DA_Persistence_OutpostFurniture_Res_Closet_01_A", "DA_Persistence_OutpostFurniture_Res_Closet_01_A", "Online.Item.OutpostFurniture.SM_Res_Closet_01_A", -1997972866),
        new("DA_Persistence_OutpostFurniture_Res_DrawerMedical_01_A", "/Game/Pioneer/Items/Outpost/Furniture/Res_DrawerMedical_01_A/DA_Persistence_OutpostFurniture_Res_DrawerMedical_01_A", "DA_Persistence_OutpostFurniture_Res_DrawerMedical_01_A", "Online.Item.OutpostFurniture.Res_DrawerMedical_01_A", 805925311),
        new("DA_Persistence_OutpostFurniture_Res_Drawer_01_A", "/Game/Pioneer/Items/Outpost/Furniture/Res_Drawer_01_A/DA_Persistence_OutpostFurniture_Res_Drawer_01_A", "DA_Persistence_OutpostFurniture_Res_Drawer_01_A", "Online.Item.OutpostFurniture.Res_Drawer_01_A", 216155276),
        new("DA_Persistence_OutpostFurniture_Res_Piano_01_A", "/Game/Pioneer/Items/Outpost/Furniture/Res_Piano_01_A/DA_Persistence_OutpostFurniture_Res_Piano_01_A", "DA_Persistence_OutpostFurniture_Res_Piano_01_A", "Online.Item.OutpostFurniture.Res_Piano_01_A", 868114690),
        new("DA_OutpostFurniture_Res_Sofa_01_Y150_A_Patterns_Geo_Persistence", "/Game/Pioneer/Items/Outpost/Furniture/Res_Sofa_01_Y150_A/DA_OutpostFurniture_Res_Sofa_01_Y150_A_Patterns_Geo_Persistence", "DA_OutpostFurniture_Res_Sofa_01_Y150_A_Patterns_Geo_Persistence", "Online.Outpost.Furniture.Res_Sofa_01_Y150_A_Patterns_Geo", -1889342238),
        new("DA_OutpostFurniture_Res_Sofa_01_Y150_A_Patterns_Green_Grometry_Persistence", "/Game/Pioneer/Items/Outpost/Furniture/Res_Sofa_01_Y150_A/DA_OutpostFurniture_Res_Sofa_01_Y150_A_Patterns_Green_Grometry_Persistence", "DA_OutpostFurniture_Res_Sofa_01_Y150_A_Patterns_Green_Grometry_Persistence", "Online.Outpost.Furniture.Res_Sofa_01_Y150_A_Patterns_Green_Grometry", 2043518144),
        new("DA_OutpostFurniture_Res_Sofa_01_Y150_A_Patterns_Persistence", "/Game/Pioneer/Items/Outpost/Furniture/Res_Sofa_01_Y150_A/DA_OutpostFurniture_Res_Sofa_01_Y150_A_Patterns_Persistence", "DA_OutpostFurniture_Res_Sofa_01_Y150_A_Patterns_Persistence", "Online.Outpost.Furniture.Res_Sofa_01_Y150_A_Patterns", 467622101),
        new("DA_OutpostFurniture_Res_Sofa_01_Y150_A_ResearchCompany_BC_Persistence", "/Game/Pioneer/Items/Outpost/Furniture/Res_Sofa_01_Y150_A/DA_OutpostFurniture_Res_Sofa_01_Y150_A_ResearchCompany_BC_Persistence", "DA_OutpostFurniture_Res_Sofa_01_Y150_A_ResearchCompany_BC_Persistence", "Online.Outpost.Furniture.Res_Sofa_01_Y150_A_ResearchCompany_BC", 1329608921),
        new("DA_Persistence_OutpostFurniture_Res_Sofa_01_Y150_A", "/Game/Pioneer/Items/Outpost/Furniture/Res_Sofa_01_Y150_A/DA_Persistence_OutpostFurniture_Res_Sofa_01_Y150_A", "DA_Persistence_OutpostFurniture_Res_Sofa_01_Y150_A", "Online.Item.OutpostFurniture.Res_Sofa_01_Y150_A", 1822998958),
    ];

    public static IReadOnlyList<ItemsOutpostBatch8FurnitureEntry> FurnitureEntries { get; } =
    [
        new("DA_OutpostFurniture_Res_CeilingLamp_01_A", "/Game/Pioneer/Items/Outpost/Furniture/Res_CeilingLamp_01_A/DA_OutpostFurniture_Res_CeilingLamp_01_A", "DA_OutpostFurniture_Res_CeilingLamp_01_A", "/Game/Pioneer/Environment/Props/Residential/CeilingLamp_01/SM_Res_CeilingLamp_01_A.SM_Res_CeilingLamp_01_A", [], null, null, null, [], null, null, null, null, null, ["Outpost.ItemType.Furniture.Ceiling", "Outpost.Furniture.Lamp", "Outpost.ItemSize.X.50", "Outpost.ItemSize.Y.50", "Online.Release.2.0"], 2),
        new("DA_OutpostFurniture_Res_Closet_01_A", "/Game/Pioneer/Items/Outpost/Furniture/Res_Closet_01_A/DA_OutpostFurniture_Res_Closet_01_A", "DA_OutpostFurniture_Res_Closet_01_A", "/Game/Pioneer/Environment/Props/Residential/Closet_01/SM_Res_Closet_01_A.SM_Res_Closet_01_A", [], new(null, new(35, 0, 0), null), new(-1, 0, 0), 1, [new(new(14.540563530925446, 79.544058926864466, 64.435450590574973), new(0, 0, 0), null, 40), new(new(14.540563530925446, 79.544058771809091, 118.14497482226588), new(0, 0, 0), null, 30), new(new(14.540563530925477, 79.5440574971708, 174.47973819002738), new(0, 0, 0), null, 20), new(new(14.540563530925446, 79.544057939980391, 228.17088331254135), new(0, 0, 0), null, 10), new(new(18.294560874993905, 10.355511188446515, 64.285148549090962), new(0, 0, 0), null, 50), new(new(18.294560874993927, -35.98545825280744, 64.285147866039722), new(0, 0, 0), null, 60), new(new(18.294560874993927, -82.646610314758348, 64.285147448954959), new(0, 0, 0), null, 70)], null, null, true, new(new(0.12477523052351788, 0.038317472558466431, -0.94776197041523957, 0.29105009977520452), new(268.39382228988313, 200.15529076488488, 250.47990792661849), null), null, ["Outpost.ItemType.Furniture.Floor", "Outpost.Furniture.Wardrobe", "Outpost.ItemSize.X.100", "Outpost.ItemSize.Y.300", "Online.Release.2.0"], 2),
        new("DA_OutpostFurniture_Res_DrawerMedical_01_A", "/Game/Pioneer/Items/Outpost/Furniture/Res_DrawerMedical_01_A/DA_OutpostFurniture_Res_DrawerMedical_01_A", "DA_OutpostFurniture_Res_DrawerMedical_01_A", "/Game/Pioneer/Environment/Props/Residential/DrawerMedical_01/SM_Res_DrawerMedical_01_A.SM_Res_DrawerMedical_01_A", [], new(null, new(70, 0, 0), null), new(-0.9, 0, 0), 5, [new(new(-30.392800829219645, -44.438038882081443, 139.5060920322754), new(0, 0, 0), null, 30), new(new(-30.311304423411279, 45.096586934227943, 139.50609128502177), new(0, 0, 0), null, 10), new(new(-28.691902003667693, 0.72014657972317409, 139.50609155632148), new(0, 0, 0), null, 20)], null, null, null, null, null, ["Outpost.ItemType.Furniture.Floor", "Outpost.Furniture.Cabinet", "Outpost.ItemSize.X.100", "Outpost.ItemSize.Y.200", "Online.Release.2.0"], 2),
        new("DA_OutpostFurniture_Res_Drawer_01_A", "/Game/Pioneer/Items/Outpost/Furniture/Res_Drawer_01_A/DA_OutpostFurniture_Res_Drawer_01_A", "DA_OutpostFurniture_Res_Drawer_01_A", "/Game/Pioneer/Environment/Props/Residential/Drawer_01/SM_Res_Drawer_01_A.SM_Res_Drawer_01_A", [], new(null, new(50, 0, 0), null), new(-0.9, 0, 0), 5, [new(new(10.636262548990436, 42.98152084071841, 102.12432938319692), new(0, 0, 0), null, 10), new(new(10.636262548990771, -40.081404142271857, 102.12432967590004), new(0, 0, 0), null, 30), new(new(10.636262548990452, 1.5955120687266344, 102.12432879622637), new(0, 0, 0), null, 20)], null, null, null, null, null, ["Outpost.ItemType.Furniture.Floor", "Outpost.Furniture.Cabinet", "Outpost.ItemSize.X.100", "Outpost.ItemSize.Y.200", "Online.Release.2.0"], 2),
        new("DA_OutpostFurniture_Res_Piano_01_A", "/Game/Pioneer/Items/Outpost/Furniture/Res_Piano_01_A/DA_OutpostFurniture_Res_Piano_01_A", "DA_OutpostFurniture_Res_Piano_01_A", "/Game/Pioneer/Interactables/Piano/SM_Res_Piano_01_A.SM_Res_Piano_01_A", [], new(null, new(8, 0, 0), null), new(-0.9, 0, 0), 5, [new(new(16, 64, 159.99999999211764), new(0, 0, 0), null, 10), new(new(16, 0, 159.99999997617832), new(0, 0, 0), null, 20), new(new(16, -64, 159.99999997418109), new(0, 0, 0), null, 30)], null, null, true, new(new(0.17948152491762209, 0.055271227386479729, -0.9387054028154056, 0.28907376283849068), new(177.89332287728453, 120.74739782693084, 217.58157018654688), null), null, ["Outpost.ItemType.Furniture.Floor", "Outpost.Furniture.MusicalInstrument", "Outpost.ItemSize.X.100", "Outpost.ItemSize.Y.200", "Online.Release.2.0"], 2),
        new("DA_OutpostFurniture_Res_Sofa_01_Y150_A", "/Game/Pioneer/Items/Outpost/Furniture/Res_Sofa_01_Y150_A/DA_OutpostFurniture_Res_Sofa_01_Y150_A", "DA_OutpostFurniture_Res_Sofa_01_Y150_A", "/Game/Pioneer/Environment/Props/Residential/Sofa_01/SM_Res_Sofa_01_y150_A.SM_Res_Sofa_01_y150_A", ["/Game/Pioneer/Environment/Props/Residential/Sofa_01/MI_Res_Sofa_01_A_Red.MI_Res_Sofa_01_A_Red"], new(null, new(20, 0, 0), null), null, null, [new(new(-44.977822, 46.2305, 60.999853), new(-1.712665, 80.995397, -70.015561), null, 10), new(new(-42.455709, -44.579728, 62.414649), new(-1E-06, -88.702832, 69.945298), null, 20)], new(new(0, 0, -0.70710678118654757, 0.70710678118654757), new(110, 5, 0), null), "/Game/Pioneer/Characters/Avatar/Animations/DataAssets/Frontend/DA_FrontendAnimation_Outpost_Furniture_Chair.DA_FrontendAnimation_Outpost_Furniture_Chair", null, null, null, ["Outpost.ItemType.Furniture.Floor", "Outpost.Furniture.Sofa", "Outpost.ItemSize.X.200", "Outpost.ItemSize.Y.200", "Online.Release.2.0"], 2),
        new("DA_OutpostFurniture_Res_Sofa_01_Y150_A_Patterns", "/Game/Pioneer/Items/Outpost/Furniture/Res_Sofa_01_Y150_A/DA_OutpostFurniture_Res_Sofa_01_Y150_A_Patterns", "DA_OutpostFurniture_Res_Sofa_01_Y150_A_Patterns", "/Game/Pioneer/Environment/Props/Residential/Sofa_01/SM_Res_Sofa_01_y150_A.SM_Res_Sofa_01_y150_A", ["/Game/Pioneer/Environment/Props/Residential/Sofa_01/MI_Res_Sofa_01_A_Patterns.MI_Res_Sofa_01_A_Patterns"], new(null, new(20, 0, 0), null), null, null, [new(new(-44.977822, 46.2305, 60.999853), new(-1.712665, 80.995397, -70.015561), null, 10), new(new(-42.455709, -44.579728, 62.414649), new(-1E-06, -88.702832, 69.945298), null, 20)], new(new(0, 0, -0.70710678118654757, 0.70710678118654757), new(110, 5, 0), null), "/Game/Pioneer/Characters/Avatar/Animations/DataAssets/Frontend/DA_FrontendAnimation_Outpost_Furniture_Chair.DA_FrontendAnimation_Outpost_Furniture_Chair", null, null, null, ["Outpost.ItemType.Furniture.Floor", "Outpost.Furniture.Sofa", "Outpost.ItemSize.X.200", "Outpost.ItemSize.Y.200", "Online.Release.2.0"], 2),
        new("DA_OutpostFurniture_Res_Sofa_01_Y150_A_Patterns_Geo", "/Game/Pioneer/Items/Outpost/Furniture/Res_Sofa_01_Y150_A/DA_OutpostFurniture_Res_Sofa_01_Y150_A_Patterns_Geo", "DA_OutpostFurniture_Res_Sofa_01_Y150_A_Patterns_Geo", "/Game/Pioneer/Environment/Props/Residential/Sofa_01/SM_Res_Sofa_01_y150_A.SM_Res_Sofa_01_y150_A", ["/Game/Pioneer/Environment/Props/Residential/Sofa_01/MI_Res_Sofa_01_A_Patterns_Geo.MI_Res_Sofa_01_A_Patterns_Geo"], new(null, new(20, 0, 0), null), null, null, [new(new(-44.977822, 46.2305, 60.999853), new(-1.712665, 80.995397, -70.015561), null, 10), new(new(-42.455709, -44.579728, 62.414649), new(-1E-06, -88.702832, 69.945298), null, 20)], new(new(0, 0, -0.70710678118654757, 0.70710678118654746), new(110, 5, 0), null), "/Game/Pioneer/Characters/Avatar/Animations/DataAssets/Frontend/DA_FrontendAnimation_Outpost_Furniture_Chair.DA_FrontendAnimation_Outpost_Furniture_Chair", null, null, null, ["Outpost.ItemType.Furniture.Floor", "Outpost.Furniture.Sofa", "Outpost.ItemSize.X.200", "Outpost.ItemSize.Y.200", "Online.Release.2.0"], 2),
        new("DA_OutpostFurniture_Res_Sofa_01_Y150_A_Patterns_Green_Grometry", "/Game/Pioneer/Items/Outpost/Furniture/Res_Sofa_01_Y150_A/DA_OutpostFurniture_Res_Sofa_01_Y150_A_Patterns_Green_Grometry", "DA_OutpostFurniture_Res_Sofa_01_Y150_A_Patterns_Green_Grometry", "/Game/Pioneer/Environment/Props/Residential/Sofa_01/SM_Res_Sofa_01_y150_A.SM_Res_Sofa_01_y150_A", ["/Game/Pioneer/Environment/Props/Residential/Sofa_01/MI_Res_Sofa_01_A_Patterns_GreenGrometry.MI_Res_Sofa_01_A_Patterns_GreenGrometry"], new(null, new(20, 0, 0), null), null, null, [new(new(-44.977822, 46.2305, 60.999853), new(-1.712665, 80.995397, -70.015561), null, 10), new(new(-42.455709, -44.579728, 62.414649), new(-1E-06, -88.702832, 69.945298), null, 20)], new(new(0, 0, -0.70710678118654757, 0.70710678118654746), new(110, 5, 0), null), "/Game/Pioneer/Characters/Avatar/Animations/DataAssets/Frontend/DA_FrontendAnimation_Outpost_Furniture_Chair.DA_FrontendAnimation_Outpost_Furniture_Chair", null, null, null, ["Outpost.ItemType.Furniture.Floor", "Outpost.Furniture.Sofa", "Outpost.ItemSize.X.200", "Outpost.ItemSize.Y.200", "Online.Release.2.0"], 2),
        new("DA_OutpostFurniture_Res_Sofa_01_Y150_A_ResearchCompany_BC", "/Game/Pioneer/Items/Outpost/Furniture/Res_Sofa_01_Y150_A/DA_OutpostFurniture_Res_Sofa_01_Y150_A_ResearchCompany_BC", "DA_OutpostFurniture_Res_Sofa_01_Y150_A_ResearchCompany_BC", "/Game/Pioneer/Environment/Props/Residential/Sofa_01/SM_Res_Sofa_01_y150_A.SM_Res_Sofa_01_y150_A", ["/Game/Pioneer/Environment/Props/Residential/Sofa_01/MI_Res_Sofa_01_A_ResearchCompany_BC.MI_Res_Sofa_01_A_ResearchCompany_BC"], new(null, new(20, 0, 0), null), null, null, [new(new(-44.977822, 46.2305, 60.999853), new(-1.712665, 80.995397, -70.015561), null, 10), new(new(-42.455709, -44.579728, 62.414649), new(-1E-06, -88.702832, 69.945298), null, 20)], new(new(0, 0, -0.70710678118654757, 0.70710678118654757), new(110, 5, 0), null), "/Game/Pioneer/Characters/Avatar/Animations/DataAssets/Frontend/DA_FrontendAnimation_Outpost_Furniture_Chair.DA_FrontendAnimation_Outpost_Furniture_Chair", null, null, null, ["Outpost.ItemType.Furniture.Floor", "Outpost.Furniture.Sofa", "Outpost.ItemSize.X.200", "Outpost.ItemSize.Y.200", "Online.Release.2.0"], 2),
    ];

    public static IReadOnlyList<ItemsOutpostBatch8UiMetadataEntry> UiMetadataEntries { get; } =
    [
        new("DA_UIMetaData_OutpostFurniture_Res_CeilingLamp_01_A", "/Game/Pioneer/Items/Outpost/Furniture/Res_CeilingLamp_01_A/DA_UIMetaData_OutpostFurniture_Res_CeilingLamp_01_A", "UIOutpostItemMetaDataItem_0", null, "/Game/Pioneer/Items/Outpost/Furniture/Res_CeilingLamp_01_A/T_UI_Icon_OutpostFurniture_Res_CeilingLamp_01_A.T_UI_Icon_OutpostFurniture_Res_CeilingLamp_01_A", new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_Outpost_Furniture.ST_Outpost_Furniture", "ID_OUTPOST_FURNITURE_RES_CEILINGLAMP_01_A", null), ["UI.ItemClassification.Category.Furniture.Lighting"], 3),
        new("DA_UIMetaData_OutpostFurniture_Res_Closet_01_A", "/Game/Pioneer/Items/Outpost/Furniture/Res_Closet_01_A/DA_UIMetaData_OutpostFurniture_Res_Closet_01_A", "UIOutpostItemMetaDataItem_0", null, "/Game/Pioneer/Items/Outpost/Furniture/Res_Closet_01_A/T_UI_Icon_OutpostFurniture_Res_Closet_01_A.T_UI_Icon_OutpostFurniture_Res_Closet_01_A", new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_Outpost_Furniture.ST_Outpost_Furniture", "ID_OUTPOST_FURNITURE_SM_RES_CLOSET_01_A", null), ["UI.ItemClassification.Category.Furniture.Storage"], 3),
        new("DA_UIMetaData_OutpostFurniture_Res_DrawerMedical_01_A", "/Game/Pioneer/Items/Outpost/Furniture/Res_DrawerMedical_01_A/DA_UIMetaData_OutpostFurniture_Res_DrawerMedical_01_A", "UIOutpostItemMetaDataItem_0", null, "/Game/Pioneer/Items/Outpost/Furniture/Res_DrawerMedical_01_A/T_UI_Icon_OutpostFurniture_Res_DrawerMedical_01_A.T_UI_Icon_OutpostFurniture_Res_DrawerMedical_01_A", new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_Outpost_Furniture.ST_Outpost_Furniture", "ID_OUTPOST_FURNITURE_RES_DRAWERMEDICAL_01_A", null), ["UI.ItemClassification.Category.Furniture.Storage"], 2),
        new("DA_UIMetaData_OutpostFurniture_Res_Drawer_01_A", "/Game/Pioneer/Items/Outpost/Furniture/Res_Drawer_01_A/DA_UIMetaData_OutpostFurniture_Res_Drawer_01_A", "UIOutpostItemMetaDataItem_0", null, "/Game/Pioneer/Items/Outpost/Furniture/Res_Drawer_01_A/T_UI_Icon_OutpostFurniture_Res_Drawer_01_A.T_UI_Icon_OutpostFurniture_Res_Drawer_01_A", new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_Outpost_Furniture.ST_Outpost_Furniture", "ID_OUTPOST_FURNITURE_RES_DRAWER_01_A", null), ["UI.ItemClassification.Category.Furniture.Storage"], 3),
        new("DA_UIMetaData_OutpostFurniture_Res_Piano_01_A", "/Game/Pioneer/Items/Outpost/Furniture/Res_Piano_01_A/DA_UIMetaData_OutpostFurniture_Res_Piano_01_A", "UIOutpostItemMetaDataItem_0", null, "/Game/Pioneer/Items/Outpost/Furniture/Res_Piano_01_A/T_UI_Icon_OutpostFurniture_Res_Piano_01_A.T_UI_Icon_OutpostFurniture_Res_Piano_01_A", new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_Outpost_Furniture.ST_Outpost_Furniture", "ID_OUTPOST_FURNITURE_RES_PIANO_01_A", null), ["UI.ItemClassification.Category.Furniture.Decoration"], 5),
    ];

    public static IReadOnlyList<ItemsOutpostBatch8UndecodedExportEntry> UndecodedExports { get; } =
    [
        new("DA_UIMetaData_OutpostFurniture_Res_CeilingLamp_01_A", "/Game/Pioneer/Items/Outpost/Furniture/Res_CeilingLamp_01_A/DA_UIMetaData_OutpostFurniture_Res_CeilingLamp_01_A", "DA_UIMetaData_OutpostFurniture_Res_CeilingLamp_01_A", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetaData_OutpostFurniture_Res_Closet_01_A", "/Game/Pioneer/Items/Outpost/Furniture/Res_Closet_01_A/DA_UIMetaData_OutpostFurniture_Res_Closet_01_A", "DA_UIMetaData_OutpostFurniture_Res_Closet_01_A", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetaData_OutpostFurniture_Res_DrawerMedical_01_A", "/Game/Pioneer/Items/Outpost/Furniture/Res_DrawerMedical_01_A/DA_UIMetaData_OutpostFurniture_Res_DrawerMedical_01_A", "DA_UIMetaData_OutpostFurniture_Res_DrawerMedical_01_A", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetaData_OutpostFurniture_Res_Drawer_01_A", "/Game/Pioneer/Items/Outpost/Furniture/Res_Drawer_01_A/DA_UIMetaData_OutpostFurniture_Res_Drawer_01_A", "DA_UIMetaData_OutpostFurniture_Res_Drawer_01_A", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetaData_OutpostFurniture_Res_Piano_01_A", "/Game/Pioneer/Items/Outpost/Furniture/Res_Piano_01_A/DA_UIMetaData_OutpostFurniture_Res_Piano_01_A", "DA_UIMetaData_OutpostFurniture_Res_Piano_01_A", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
    ];
}
