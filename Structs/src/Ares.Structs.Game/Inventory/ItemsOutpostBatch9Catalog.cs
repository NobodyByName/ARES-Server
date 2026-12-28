namespace Ares.Structs.Game.Inventory;

/// <summary>
/// Extracted 3D vector value.
/// </summary>
public sealed record ItemsOutpostBatch9Vector3(double X, double Y, double Z);

/// <summary>
/// Extracted quaternion rotation value.
/// </summary>
public sealed record ItemsOutpostBatch9Quaternion(double X, double Y, double Z, double W);

/// <summary>
/// Extracted Euler rotator value.
/// </summary>
public sealed record ItemsOutpostBatch9Rotator(double Pitch, double Yaw, double Roll);

/// <summary>
/// Extracted transform preserving absent components as <see langword="null"/>.
/// </summary>
public sealed record ItemsOutpostBatch9Transform(
    ItemsOutpostBatch9Quaternion? Rotation,
    ItemsOutpostBatch9Vector3? Translation,
    ItemsOutpostBatch9Vector3? Scale3D);

/// <summary>
/// Extracted furniture slot entry preserving unresolved slot data asset refs as <see langword="null"/>.
/// </summary>
public sealed record ItemsOutpostBatch9SlotEntry(
    ItemsOutpostBatch9Vector3 Location,
    ItemsOutpostBatch9Rotator Rotation,
    string? SlotDataAsset,
    int GridOrder);

/// <summary>
/// Extracted localization entry preserving empty source strings as <see langword="null"/>.
/// </summary>
public sealed record ItemsOutpostBatch9LocalizationEntry(
    string? History,
    string? Namespace,
    string? Key,
    string? Source);

/// <summary>
/// Extracted <c>DA_*Persistence*</c> export from <c>/Game/Pioneer/Items/Outpost/</c>.
/// </summary>
public sealed record ItemsOutpostBatch9PersistenceEntry(
    string AssetName,
    string PackagePath,
    string ExportName,
    string? IdentifierTagName,
    int AssetId);

/// <summary>
/// Extracted <c>DA_OutpostFurniture_*</c> export from <c>/Game/Pioneer/Items/Outpost/</c>.
/// </summary>
public sealed record ItemsOutpostBatch9FurnitureEntry(
    string AssetName,
    string PackagePath,
    string ExportName,
    int? ItemType,
    string? MeshPath,
    string? ActorClassPath,
    IReadOnlyList<string> MaterialOverrides,
    ItemsOutpostBatch9Transform? OffsetTransform,
    ItemsOutpostBatch9Vector3? SlotAlignment,
    double? RandomYawRange,
    IReadOnlyList<ItemsOutpostBatch9SlotEntry> Slots,
    ItemsOutpostBatch9Transform? AnimationOffset,
    string? CharacterAnimationsPath,
    string? PersistenceDataAsset,
    IReadOnlyList<string> Tags,
    int DevelopmentAvailability);

/// <summary>
/// Extracted <c>UIOutpostItemMetaDataItem_0</c> export from <c>/Game/Pioneer/Items/Outpost/</c>.
/// </summary>
public sealed record ItemsOutpostBatch9UiMetadataEntry(
    string AssetName,
    string PackagePath,
    string ExportName,
    string? PersistenceDataAsset,
    string? IconPath,
    ItemsOutpostBatch9LocalizationEntry? DisplayName,
    IReadOnlyList<string> DisplayTags,
    int? QualityLevel);

/// <summary>
/// Undecoded outer <c>UIMetaDataAsset</c> export preserved with <see langword="null"/> properties.
/// </summary>
public sealed record ItemsOutpostBatch9UndecodedExportEntry(
    string AssetName,
    string PackagePath,
    string ExportName,
    int SerialSize,
    string SchemaStatus,
    string? Properties);

/// <summary>
/// Verified catalog for extracted batch 9 from <c>/Game/Pioneer/Items/Outpost/</c> (25 packages / 36 exports).
/// </summary>
public static class ItemsOutpostBatch9Catalog
{
    public const int PackageCount = 25;
    public const int ExportCount = 36;
    public const int CompleteExportCount = 25;
    public const int UndecodedExportCount = 11;

    public static IReadOnlyList<ItemsOutpostBatch9PersistenceEntry> PersistenceEntries { get; } =
    [
        new ItemsOutpostBatch9PersistenceEntry("DA_OutpostFurniture_Res_Sofa_01_Y300_A_Patterns_Geo_Persistence", "/Game/Pioneer/Items/Outpost/Furniture/Res_Sofa_01_Y300_A/DA_OutpostFurniture_Res_Sofa_01_Y300_A_Patterns_Geo_Persistence", "DA_OutpostFurniture_Res_Sofa_01_Y300_A_Patterns_Geo_Persistence", "Online.Outpost.Furniture.Res_Sofa_01_Y300_A_Patterns_Geo", 413701142),
        new ItemsOutpostBatch9PersistenceEntry("DA_OutpostFurniture_Res_Sofa_01_Y300_A_Patterns_Green_Grometry_Persistence", "/Game/Pioneer/Items/Outpost/Furniture/Res_Sofa_01_Y300_A/DA_OutpostFurniture_Res_Sofa_01_Y300_A_Patterns_Green_Grometry_Persistence", "DA_OutpostFurniture_Res_Sofa_01_Y300_A_Patterns_Green_Grometry_Persistence", "Online.Outpost.Furniture.Res_Sofa_01_Y300_A_Patterns_Green_Grometry", -434119966),
        new ItemsOutpostBatch9PersistenceEntry("DA_OutpostFurniture_Res_Sofa_01_Y300_A_Patterns_Persistence", "/Game/Pioneer/Items/Outpost/Furniture/Res_Sofa_01_Y300_A/DA_OutpostFurniture_Res_Sofa_01_Y300_A_Patterns_Persistence", "DA_OutpostFurniture_Res_Sofa_01_Y300_A_Patterns_Persistence", "Online.Outpost.Furniture.Res_Sofa_01_Y300_A_Patterns", -594367886),
        new ItemsOutpostBatch9PersistenceEntry("DA_OutpostFurniture_Res_Sofa_01_Y300_A_ResearchCompany_BC_Persistence", "/Game/Pioneer/Items/Outpost/Furniture/Res_Sofa_01_Y300_A/DA_OutpostFurniture_Res_Sofa_01_Y300_A_ResearchCompany_BC_Persistence", "DA_OutpostFurniture_Res_Sofa_01_Y300_A_ResearchCompany_BC_Persistence", "Online.Outpost.Furniture.Res_Sofa_01_Y300_A_ResearchCompany_BC", -370235435),
        new ItemsOutpostBatch9PersistenceEntry("DA_Persistence_OutpostFurniture_Res_Sofa_01_Y300_A", "/Game/Pioneer/Items/Outpost/Furniture/Res_Sofa_01_Y300_A/DA_Persistence_OutpostFurniture_Res_Sofa_01_Y300_A", "DA_Persistence_OutpostFurniture_Res_Sofa_01_Y300_A", "Online.Item.OutpostFurniture.Res_Sofa_01_Y300_A", 1924565068),
        new ItemsOutpostBatch9PersistenceEntry("DA_Persistence_OutpostFurniture_Res_Sofa_03_A", "/Game/Pioneer/Items/Outpost/Furniture/Res_Sofa_03_A/DA_Persistence_OutpostFurniture_Res_Sofa_03_A", "DA_Persistence_OutpostFurniture_Res_Sofa_03_A", "Online.Item.OutpostFurniture.Res_Sofa_03_A", 1457589142),
        new ItemsOutpostBatch9PersistenceEntry("DA_Persistence_OutpostFurniture_Res_TvUnit_01_A", "/Game/Pioneer/Items/Outpost/Furniture/Res_TvUnit_01_A/DA_Persistence_OutpostFurniture_Res_TvUnit_01_A", "DA_Persistence_OutpostFurniture_Res_TvUnit_01_A", "Online.Item.OutpostFurniture.SM_Res_TvUnit_01_A", 1635523061),
    ];

    public static IReadOnlyList<ItemsOutpostBatch9FurnitureEntry> FurnitureEntries { get; } =
    [
        new ItemsOutpostBatch9FurnitureEntry("DA_OutpostFurniture_Res_Sofa_01_Y300_A", "/Game/Pioneer/Items/Outpost/Furniture/Res_Sofa_01_Y300_A/DA_OutpostFurniture_Res_Sofa_01_Y300_A", "DA_OutpostFurniture_Res_Sofa_01_Y300_A", null, "/Game/Pioneer/Environment/Props/Residential/Sofa_01/SM_Res_Sofa_01_y300_A.SM_Res_Sofa_01_y300_A", null, ["/Game/Pioneer/Environment/Props/Residential/Sofa_01/MI_Res_Sofa_01_A_Red.MI_Res_Sofa_01_A_Red"], new ItemsOutpostBatch9Transform(null, new ItemsOutpostBatch9Vector3(85, 0, 0), new ItemsOutpostBatch9Vector3(0.8, 0.8, 0.8)), new ItemsOutpostBatch9Vector3(-0.8, 0, 0), 5, [new ItemsOutpostBatch9SlotEntry(new ItemsOutpostBatch9Vector3(-42.455709, -44.579728, 62.414649), new ItemsOutpostBatch9Rotator(-1E-06, -88.702832, 69.945298), null, 30), new ItemsOutpostBatch9SlotEntry(new ItemsOutpostBatch9Vector3(-44.977822, 37.374724983035868, 60.999852964220537), new ItemsOutpostBatch9Rotator(-1.7126649999999963, 85.99539696126817, -70.015561), null, 20), new ItemsOutpostBatch9SlotEntry(new ItemsOutpostBatch9Vector3(-42.455709, 88.900188434631488, 62.41464912929608), new ItemsOutpostBatch9Rotator(-1E-06, -88.702832, 69.945298), null, 10), new ItemsOutpostBatch9SlotEntry(new ItemsOutpostBatch9Vector3(-44.977822, -105.01610653700143, 60.999852957546494), new ItemsOutpostBatch9Rotator(-1.7126649999999963, 90.995396922536315, -70.015561), null, 40)], new ItemsOutpostBatch9Transform(new ItemsOutpostBatch9Quaternion(0, 0, -0.70710678118654757, 0.70710678118654746), new ItemsOutpostBatch9Vector3(60, -60, 0), null), "/Game/Pioneer/Characters/Avatar/Animations/DataAssets/Frontend/DA_FrontendAnimation_Outpost_Furniture_Sofa_00.DA_FrontendAnimation_Outpost_Furniture_Sofa_00", null, ["Outpost.ItemType.Furniture.Floor", "Outpost.Furniture.Sofa", "Outpost.ItemSize.X.200", "Outpost.ItemSize.Y.300", "Online.Release.2.0"], 2),
        new ItemsOutpostBatch9FurnitureEntry("DA_OutpostFurniture_Res_Sofa_01_Y300_A_Patterns", "/Game/Pioneer/Items/Outpost/Furniture/Res_Sofa_01_Y300_A/DA_OutpostFurniture_Res_Sofa_01_Y300_A_Patterns", "DA_OutpostFurniture_Res_Sofa_01_Y300_A_Patterns", null, "/Game/Pioneer/Environment/Props/Residential/Sofa_01/SM_Res_Sofa_01_y300_A.SM_Res_Sofa_01_y300_A", null, ["/Game/Pioneer/Environment/Props/Residential/Sofa_01/MI_Res_Sofa_01_A_Patterns.MI_Res_Sofa_01_A_Patterns"], new ItemsOutpostBatch9Transform(null, new ItemsOutpostBatch9Vector3(85, 0, 0), new ItemsOutpostBatch9Vector3(0.8, 0.8, 0.8)), new ItemsOutpostBatch9Vector3(-0.8, 0, 0), 5, [new ItemsOutpostBatch9SlotEntry(new ItemsOutpostBatch9Vector3(-42.455709, -44.579728, 62.414649), new ItemsOutpostBatch9Rotator(-1E-06, -88.702832, 69.945298), null, 30), new ItemsOutpostBatch9SlotEntry(new ItemsOutpostBatch9Vector3(-44.977822, 37.374724983035868, 60.999852964220537), new ItemsOutpostBatch9Rotator(-1.7126649999999963, 85.99539696126817, -70.015561), null, 20), new ItemsOutpostBatch9SlotEntry(new ItemsOutpostBatch9Vector3(-42.455709, 88.900188434631488, 62.41464912929608), new ItemsOutpostBatch9Rotator(-1E-06, -88.702832, 69.945298), null, 10), new ItemsOutpostBatch9SlotEntry(new ItemsOutpostBatch9Vector3(-44.977822, -105.01610653700143, 60.999852957546494), new ItemsOutpostBatch9Rotator(-1.7126649999999963, 90.995396922536315, -70.015561), null, 40)], new ItemsOutpostBatch9Transform(new ItemsOutpostBatch9Quaternion(0, 0, -0.70710678118654757, 0.70710678118654746), new ItemsOutpostBatch9Vector3(65, -60, 0), null), "/Game/Pioneer/Characters/Avatar/Animations/DataAssets/Frontend/DA_FrontendAnimation_Outpost_Furniture_Sofa_00.DA_FrontendAnimation_Outpost_Furniture_Sofa_00", null, ["Outpost.ItemType.Furniture.Floor", "Outpost.Furniture.Sofa", "Outpost.ItemSize.X.200", "Outpost.ItemSize.Y.300", "Online.Release.2.0"], 2),
        new ItemsOutpostBatch9FurnitureEntry("DA_OutpostFurniture_Res_Sofa_01_Y300_A_Patterns_Geo", "/Game/Pioneer/Items/Outpost/Furniture/Res_Sofa_01_Y300_A/DA_OutpostFurniture_Res_Sofa_01_Y300_A_Patterns_Geo", "DA_OutpostFurniture_Res_Sofa_01_Y300_A_Patterns_Geo", null, "/Game/Pioneer/Environment/Props/Residential/Sofa_01/SM_Res_Sofa_01_y300_A.SM_Res_Sofa_01_y300_A", null, ["/Game/Pioneer/Environment/Props/Residential/Sofa_01/MI_Res_Sofa_01_A_Patterns_Geo.MI_Res_Sofa_01_A_Patterns_Geo"], new ItemsOutpostBatch9Transform(null, new ItemsOutpostBatch9Vector3(85, 0, 0), new ItemsOutpostBatch9Vector3(0.8, 0.8, 0.8)), new ItemsOutpostBatch9Vector3(-0.8, 0, 0), 5, [new ItemsOutpostBatch9SlotEntry(new ItemsOutpostBatch9Vector3(-42.455709, -44.579728, 62.414649), new ItemsOutpostBatch9Rotator(-1E-06, -88.702832, 69.945298), null, 30), new ItemsOutpostBatch9SlotEntry(new ItemsOutpostBatch9Vector3(-44.977822, 37.374724983035868, 60.999852964220537), new ItemsOutpostBatch9Rotator(-1.7126649999999963, 85.99539696126817, -70.015561), null, 20), new ItemsOutpostBatch9SlotEntry(new ItemsOutpostBatch9Vector3(-42.455709, 88.900188434631488, 62.41464912929608), new ItemsOutpostBatch9Rotator(-1E-06, -88.702832, 69.945298), null, 10), new ItemsOutpostBatch9SlotEntry(new ItemsOutpostBatch9Vector3(-44.977822, -105.01610653700143, 60.999852957546494), new ItemsOutpostBatch9Rotator(-1.7126649999999963, 90.995396922536315, -70.015561), null, 40)], new ItemsOutpostBatch9Transform(new ItemsOutpostBatch9Quaternion(0, 0, -0.70710678118654757, 0.70710678118654746), new ItemsOutpostBatch9Vector3(60, -55, 0), null), "/Game/Pioneer/Characters/Avatar/Animations/DataAssets/Frontend/DA_FrontendAnimation_Outpost_Furniture_Sofa_00.DA_FrontendAnimation_Outpost_Furniture_Sofa_00", null, ["Outpost.ItemType.Furniture.Floor", "Outpost.Furniture.Sofa", "Outpost.ItemSize.X.200", "Outpost.ItemSize.Y.300", "Online.Release.2.0"], 2),
        new ItemsOutpostBatch9FurnitureEntry("DA_OutpostFurniture_Res_Sofa_01_Y300_A_Patterns_Green_Grometry", "/Game/Pioneer/Items/Outpost/Furniture/Res_Sofa_01_Y300_A/DA_OutpostFurniture_Res_Sofa_01_Y300_A_Patterns_Green_Grometry", "DA_OutpostFurniture_Res_Sofa_01_Y300_A_Patterns_Green_Grometry", null, "/Game/Pioneer/Environment/Props/Residential/Sofa_01/SM_Res_Sofa_01_y300_A.SM_Res_Sofa_01_y300_A", null, ["/Game/Pioneer/Environment/Props/Residential/Sofa_01/MI_Res_Sofa_01_A_Patterns_GreenGrometry.MI_Res_Sofa_01_A_Patterns_GreenGrometry"], new ItemsOutpostBatch9Transform(null, new ItemsOutpostBatch9Vector3(85, 0, 0), new ItemsOutpostBatch9Vector3(0.85, 0.85, 0.85)), new ItemsOutpostBatch9Vector3(-0.8, 0, 0), 5, [new ItemsOutpostBatch9SlotEntry(new ItemsOutpostBatch9Vector3(-42.455709, -44.579728, 62.414649), new ItemsOutpostBatch9Rotator(-1E-06, -88.702832, 69.945298), null, 30), new ItemsOutpostBatch9SlotEntry(new ItemsOutpostBatch9Vector3(-44.977822, 37.374724983035868, 60.999852964220537), new ItemsOutpostBatch9Rotator(-1.7126649999999963, 85.99539696126817, -70.015561), null, 20), new ItemsOutpostBatch9SlotEntry(new ItemsOutpostBatch9Vector3(-42.455709, 88.900188434631488, 62.41464912929608), new ItemsOutpostBatch9Rotator(-1E-06, -88.702832, 69.945298), null, 10), new ItemsOutpostBatch9SlotEntry(new ItemsOutpostBatch9Vector3(-44.977822, -105.01610653700143, 60.999852957546494), new ItemsOutpostBatch9Rotator(-1.7126649999999963, 90.995396922536315, -70.015561), null, 40)], new ItemsOutpostBatch9Transform(new ItemsOutpostBatch9Quaternion(0, 0, -0.70710678118654757, 0.70710678118654746), new ItemsOutpostBatch9Vector3(60, -65, 0), null), "/Game/Pioneer/Characters/Avatar/Animations/DataAssets/Frontend/DA_FrontendAnimation_Outpost_Furniture_Sofa_00.DA_FrontendAnimation_Outpost_Furniture_Sofa_00", null, ["Outpost.ItemType.Furniture.Floor", "Outpost.Furniture.Sofa", "Outpost.ItemSize.X.200", "Outpost.ItemSize.Y.300", "Online.Release.2.0"], 2),
        new ItemsOutpostBatch9FurnitureEntry("DA_OutpostFurniture_Res_Sofa_01_Y300_A_ResearchCompany_BC", "/Game/Pioneer/Items/Outpost/Furniture/Res_Sofa_01_Y300_A/DA_OutpostFurniture_Res_Sofa_01_Y300_A_ResearchCompany_BC", "DA_OutpostFurniture_Res_Sofa_01_Y300_A_ResearchCompany_BC", null, "/Game/Pioneer/Environment/Props/Residential/Sofa_01/SM_Res_Sofa_01_y300_A.SM_Res_Sofa_01_y300_A", null, ["/Game/Pioneer/Environment/Props/Residential/Sofa_01/MI_Res_Sofa_01_A_ResearchCompany_BC.MI_Res_Sofa_01_A_ResearchCompany_BC"], new ItemsOutpostBatch9Transform(null, new ItemsOutpostBatch9Vector3(85, 0, 0), new ItemsOutpostBatch9Vector3(0.85, 0.85, 0.85)), new ItemsOutpostBatch9Vector3(-0.8, 0, 0), 5, [new ItemsOutpostBatch9SlotEntry(new ItemsOutpostBatch9Vector3(-42.455709, -44.579728, 62.414649), new ItemsOutpostBatch9Rotator(-1E-06, -88.702832, 69.945298), null, 30), new ItemsOutpostBatch9SlotEntry(new ItemsOutpostBatch9Vector3(-44.977822, 37.374724983035868, 60.999852964220537), new ItemsOutpostBatch9Rotator(-1.7126649999999963, 85.99539696126817, -70.015561), null, 20), new ItemsOutpostBatch9SlotEntry(new ItemsOutpostBatch9Vector3(-42.455709, 88.900188434631488, 62.41464912929608), new ItemsOutpostBatch9Rotator(-1E-06, -88.702832, 69.945298), null, 10), new ItemsOutpostBatch9SlotEntry(new ItemsOutpostBatch9Vector3(-44.977822, -105.01610653700143, 60.999852957546494), new ItemsOutpostBatch9Rotator(-1.7126649999999963, 90.995396922536315, -70.015561), null, 40)], new ItemsOutpostBatch9Transform(new ItemsOutpostBatch9Quaternion(0, 0, -0.70710678118654757, 0.70710678118654746), new ItemsOutpostBatch9Vector3(60, -65, 0), null), "/Game/Pioneer/Characters/Avatar/Animations/DataAssets/Frontend/DA_FrontendAnimation_Outpost_Furniture_Sofa_00.DA_FrontendAnimation_Outpost_Furniture_Sofa_00", null, ["Outpost.ItemType.Furniture.Floor", "Outpost.Furniture.Sofa", "Outpost.ItemSize.X.200", "Outpost.ItemSize.Y.300", "Online.Release.2.0"], 2),
        new ItemsOutpostBatch9FurnitureEntry("DA_OutpostFurniture_Res_Sofa_03_A", "/Game/Pioneer/Items/Outpost/Furniture/Res_Sofa_03_A/DA_OutpostFurniture_Res_Sofa_03_A", "DA_OutpostFurniture_Res_Sofa_03_A", null, "/Game/Pioneer/Environment/Props/Residential/Sofa_03/SM_Res_Sofa_03_A.SM_Res_Sofa_03_A", null, [], new ItemsOutpostBatch9Transform(null, new ItemsOutpostBatch9Vector3(55, 0, 0), new ItemsOutpostBatch9Vector3(0.9, 0.9, 0.9)), new ItemsOutpostBatch9Vector3(-0.8, 0, 0), 5, [], new ItemsOutpostBatch9Transform(new ItemsOutpostBatch9Quaternion(0, 0, -0.70710678118654757, 0.70710678118654746), new ItemsOutpostBatch9Vector3(65, -10, 0), null), "/Game/Pioneer/Characters/Avatar/Animations/DataAssets/Frontend/DA_FrontendAnimation_Outpost_Furniture_SofaNoArmrests_00.DA_FrontendAnimation_Outpost_Furniture_SofaNoArmrests_00", null, ["Outpost.ItemType.Furniture.Floor", "Outpost.Furniture.Sofa", "Outpost.ItemSize.X.100", "Outpost.ItemSize.Y.300", "Online.Release.2.0"], 2),
        new ItemsOutpostBatch9FurnitureEntry("DA_OutpostFurniture_Res_TvUnit_01_A", "/Game/Pioneer/Items/Outpost/Furniture/Res_TvUnit_01_A/DA_OutpostFurniture_Res_TvUnit_01_A", "DA_OutpostFurniture_Res_TvUnit_01_A", 1, null, "/Game/Pioneer/Items/Outpost/Furniture/Res_TvUnit_01_A/BP_Outpost_Res_TvUnit_01_A.BP_Outpost_Res_TvUnit_01_A_C", [], new ItemsOutpostBatch9Transform(null, new ItemsOutpostBatch9Vector3(38, 0, 0), null), new ItemsOutpostBatch9Vector3(-0.8, 0, 0), 5, [new ItemsOutpostBatch9SlotEntry(new ItemsOutpostBatch9Vector3(3.908788, 30.452435, 100.03386), new ItemsOutpostBatch9Rotator(0, 0, 0), null, 10), new ItemsOutpostBatch9SlotEntry(new ItemsOutpostBatch9Vector3(12.970732, -19.693138, 147.813667), new ItemsOutpostBatch9Rotator(0, 5, 0), null, 20)], null, null, null, ["Outpost.ItemType.Furniture.Floor", "Outpost.Furniture.Cabinet", "Outpost.ItemSize.X.100", "Outpost.ItemSize.Y.100", "Online.Release.2.0"], 2),
    ];

    public static IReadOnlyList<ItemsOutpostBatch9UiMetadataEntry> UiMetadataEntries { get; } =
    [
        new ItemsOutpostBatch9UiMetadataEntry("DA_UIMetaData_OutpostFurniture_Res_Sofa_01_Y150_A", "/Game/Pioneer/Items/Outpost/Furniture/Res_Sofa_01_Y150_A/DA_UIMetaData_OutpostFurniture_Res_Sofa_01_Y150_A", "UIOutpostItemMetaDataItem_0", null, "/Game/Pioneer/Items/Outpost/Furniture/Res_Sofa_01_Y150_A/T_UI_Icon_OutpostFurniture_Res_Sofa_01_Y150_A.T_UI_Icon_OutpostFurniture_Res_Sofa_01_Y150_A", new ItemsOutpostBatch9LocalizationEntry("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_Outpost_Furniture.ST_Outpost_Furniture", "ID_OUTPOST_FURNITURE_RES_SOFA_01_Y150_A", null), ["UI.ItemClassification.Category.Furniture.Seating"], 2),
        new ItemsOutpostBatch9UiMetadataEntry("DA_UIMetaData_Outpost_Res_Sofa_01_Y150_A_Patterns", "/Game/Pioneer/Items/Outpost/Furniture/Res_Sofa_01_Y150_A/DA_UIMetaData_Outpost_Res_Sofa_01_Y150_A_Patterns", "UIOutpostItemMetaDataItem_0", null, "/Game/Pioneer/Items/Outpost/Furniture/Res_Sofa_01_Y150_A/T_UI_Icon_OutpostFurniture_Res_Sofa_01_Y150_A_Patterns.T_UI_Icon_OutpostFurniture_Res_Sofa_01_Y150_A_Patterns", new ItemsOutpostBatch9LocalizationEntry("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_Outpost_Furniture.ST_Outpost_Furniture", "ID_OUTPOST_FURNITURE_RES_SOFA_01_Y150_A_PATTERNS", null), ["UI.ItemClassification.Category.Furniture.Seating"], 3),
        new ItemsOutpostBatch9UiMetadataEntry("DA_UIMetaData_Outpost_Res_Sofa_01_Y150_A_Patterns_Geo", "/Game/Pioneer/Items/Outpost/Furniture/Res_Sofa_01_Y150_A/DA_UIMetaData_Outpost_Res_Sofa_01_Y150_A_Patterns_Geo", "UIOutpostItemMetaDataItem_0", null, "/Game/Pioneer/Items/Outpost/Furniture/Res_Sofa_01_Y150_A/T_UI_Icon_OutpostFurniture_Res_Sofa_01_Y150_A_Patterns_Geo.T_UI_Icon_OutpostFurniture_Res_Sofa_01_Y150_A_Patterns_Geo", new ItemsOutpostBatch9LocalizationEntry("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_Outpost_Furniture.ST_Outpost_Furniture", "ID_OUTPOST_FURNITURE_RES_SOFA_01_Y150_A_PATTERNS_GEO", null), ["UI.ItemClassification.Category.Furniture.Seating"], 3),
        new ItemsOutpostBatch9UiMetadataEntry("DA_UIMetaData_Outpost_Res_Sofa_01_Y150_A_Patterns_Green_Grometry", "/Game/Pioneer/Items/Outpost/Furniture/Res_Sofa_01_Y150_A/DA_UIMetaData_Outpost_Res_Sofa_01_Y150_A_Patterns_Green_Grometry", "UIOutpostItemMetaDataItem_0", null, "/Game/Pioneer/Items/Outpost/Furniture/Res_Sofa_01_Y150_A/T_UI_Icon_OutpostFurniture_Res_Sofa_01_Y150_A_Patterns_Green_Grometry.T_UI_Icon_OutpostFurniture_Res_Sofa_01_Y150_A_Patterns_Green_Grometry", new ItemsOutpostBatch9LocalizationEntry("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_Outpost_Furniture.ST_Outpost_Furniture", "ID_OUTPOST_FURNITURE_RES_SOFA_01_Y150_A_PATTERNS_GREEN_GROMETRY", null), ["UI.ItemClassification.Category.Furniture.Seating"], 3),
        new ItemsOutpostBatch9UiMetadataEntry("DA_UIMetaData_Outpost_Res_Sofa_01_Y150_A_ResearchCompany_BC", "/Game/Pioneer/Items/Outpost/Furniture/Res_Sofa_01_Y150_A/DA_UIMetaData_Outpost_Res_Sofa_01_Y150_A_ResearchCompany_BC", "UIOutpostItemMetaDataItem_0", null, "/Game/Pioneer/Items/Outpost/Furniture/Res_Sofa_01_Y150_A/T_UI_Icon_OutpostFurniture_Res_Sofa_01_Y150_A_ResearchCompany_BC.T_UI_Icon_OutpostFurniture_Res_Sofa_01_Y150_A_ResearchCompany_BC", new ItemsOutpostBatch9LocalizationEntry("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_Outpost_Furniture.ST_Outpost_Furniture", "ID_OUTPOST_FURNITURE_RES_SOFA_01_Y150_A_RESEARCHCOMPANY_BC", null), ["UI.ItemClassification.Category.Furniture.Seating"], 3),
        new ItemsOutpostBatch9UiMetadataEntry("DA_UIMetaData_OutpostFurniture_Res_Sofa_01_Y300_A", "/Game/Pioneer/Items/Outpost/Furniture/Res_Sofa_01_Y300_A/DA_UIMetaData_OutpostFurniture_Res_Sofa_01_Y300_A", "UIOutpostItemMetaDataItem_0", null, "/Game/Pioneer/Items/Outpost/Furniture/Res_Sofa_01_Y300_A/T_UI_Icon_OutpostFurniture_Res_Sofa_01_Y300_A.T_UI_Icon_OutpostFurniture_Res_Sofa_01_Y300_A", new ItemsOutpostBatch9LocalizationEntry("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_Outpost_Furniture.ST_Outpost_Furniture", "ID_OUTPOST_FURNITURE_RES_SOFA_01_Y300_A", null), ["UI.ItemClassification.Category.Furniture.Seating"], 3),
        new ItemsOutpostBatch9UiMetadataEntry("DA_UIMetaData_Outpost_Res_Sofa_01_Y300_A_Patterns", "/Game/Pioneer/Items/Outpost/Furniture/Res_Sofa_01_Y300_A/DA_UIMetaData_Outpost_Res_Sofa_01_Y300_A_Patterns", "UIOutpostItemMetaDataItem_0", null, "/Game/Pioneer/Items/Outpost/Furniture/Res_Sofa_01_Y300_A/T_UI_Icon_OutpostFurniture_Res_Sofa_01_Y300_A_Patterns.T_UI_Icon_OutpostFurniture_Res_Sofa_01_Y300_A_Patterns", new ItemsOutpostBatch9LocalizationEntry("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_Outpost_Furniture.ST_Outpost_Furniture", "ID_OUTPOST_FURNITURE_RES_SOFA_01_Y300_A_PATTERNS", null), ["UI.ItemClassification.Category.Furniture.Seating"], 3),
        new ItemsOutpostBatch9UiMetadataEntry("DA_UIMetaData_Outpost_Res_Sofa_01_Y300_A_Patterns_Geo", "/Game/Pioneer/Items/Outpost/Furniture/Res_Sofa_01_Y300_A/DA_UIMetaData_Outpost_Res_Sofa_01_Y300_A_Patterns_Geo", "UIOutpostItemMetaDataItem_0", null, "/Game/Pioneer/Items/Outpost/Furniture/Res_Sofa_01_Y300_A/T_UI_Icon_OutpostFurniture_Res_Sofa_01_Y300_A_Patterns_Geo.T_UI_Icon_OutpostFurniture_Res_Sofa_01_Y300_A_Patterns_Geo", new ItemsOutpostBatch9LocalizationEntry("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_Outpost_Furniture.ST_Outpost_Furniture", "ID_OUTPOST_FURNITURE_RES_SOFA_01_Y300_A_PATTERNS_GEO", null), ["UI.ItemClassification.Category.Furniture.Seating"], 3),
        new ItemsOutpostBatch9UiMetadataEntry("DA_UIMetaData_Outpost_Res_Sofa_01_Y300_A_Patterns_Green_Grometry", "/Game/Pioneer/Items/Outpost/Furniture/Res_Sofa_01_Y300_A/DA_UIMetaData_Outpost_Res_Sofa_01_Y300_A_Patterns_Green_Grometry", "UIOutpostItemMetaDataItem_0", null, "/Game/Pioneer/Items/Outpost/Furniture/Res_Sofa_01_Y300_A/T_UI_Icon_OutpostFurniture_Res_Sofa_01_Y300_A_Patterns_Green_Grometry.T_UI_Icon_OutpostFurniture_Res_Sofa_01_Y300_A_Patterns_Green_Grometry", new ItemsOutpostBatch9LocalizationEntry("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_Outpost_Furniture.ST_Outpost_Furniture", "ID_OUTPOST_FURNITURE_RES_SOFA_01_Y300_A_PATTERNS_GREEN_GROMETRY", null), ["UI.ItemClassification.Category.Furniture.Seating"], 3),
        new ItemsOutpostBatch9UiMetadataEntry("DA_UIMetaData_Outpost_Res_Sofa_01_Y300_A_ResearchCompany_BC", "/Game/Pioneer/Items/Outpost/Furniture/Res_Sofa_01_Y300_A/DA_UIMetaData_Outpost_Res_Sofa_01_Y300_A_ResearchCompany_BC", "UIOutpostItemMetaDataItem_0", null, "/Game/Pioneer/Items/Outpost/Furniture/Res_Sofa_01_Y300_A/T_UI_Icon_OutpostFurniture_Res_Sofa_01_Y300_A_ResearchCompany_BC.T_UI_Icon_OutpostFurniture_Res_Sofa_01_Y300_A_ResearchCompany_BC", new ItemsOutpostBatch9LocalizationEntry("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_Outpost_Furniture.ST_Outpost_Furniture", "ID_OUTPOST_FURNITURE_RES_SOFA_01_Y300_A_RESEARCHCOMPANY_BC", null), ["UI.ItemClassification.Category.Furniture.Seating"], 3),
        new ItemsOutpostBatch9UiMetadataEntry("DA_UIMetaData_OutpostFurniture_Res_Sofa_03_A", "/Game/Pioneer/Items/Outpost/Furniture/Res_Sofa_03_A/DA_UIMetaData_OutpostFurniture_Res_Sofa_03_A", "UIOutpostItemMetaDataItem_0", null, "/Game/Pioneer/Items/Outpost/Furniture/Res_Sofa_03_A/T_UI_Icon_OutpostFurniture_Res_Sofa_03_A.T_UI_Icon_OutpostFurniture_Res_Sofa_03_A", new ItemsOutpostBatch9LocalizationEntry("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_Outpost_Furniture.ST_Outpost_Furniture", "ID_OUTPOST_FURNITURE_RES_SOFA_03_A", null), ["UI.ItemClassification.Category.Furniture.Seating"], 4),
    ];

    public static IReadOnlyList<ItemsOutpostBatch9UndecodedExportEntry> UndecodedExports { get; } =
    [
        new ItemsOutpostBatch9UndecodedExportEntry("DA_UIMetaData_OutpostFurniture_Res_Sofa_01_Y150_A", "/Game/Pioneer/Items/Outpost/Furniture/Res_Sofa_01_Y150_A/DA_UIMetaData_OutpostFurniture_Res_Sofa_01_Y150_A", "DA_UIMetaData_OutpostFurniture_Res_Sofa_01_Y150_A", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new ItemsOutpostBatch9UndecodedExportEntry("DA_UIMetaData_Outpost_Res_Sofa_01_Y150_A_Patterns", "/Game/Pioneer/Items/Outpost/Furniture/Res_Sofa_01_Y150_A/DA_UIMetaData_Outpost_Res_Sofa_01_Y150_A_Patterns", "DA_UIMetaData_Outpost_Res_Sofa_01_Y150_A_Patterns", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new ItemsOutpostBatch9UndecodedExportEntry("DA_UIMetaData_Outpost_Res_Sofa_01_Y150_A_Patterns_Geo", "/Game/Pioneer/Items/Outpost/Furniture/Res_Sofa_01_Y150_A/DA_UIMetaData_Outpost_Res_Sofa_01_Y150_A_Patterns_Geo", "DA_UIMetaData_Outpost_Res_Sofa_01_Y150_A_Patterns_Geo", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new ItemsOutpostBatch9UndecodedExportEntry("DA_UIMetaData_Outpost_Res_Sofa_01_Y150_A_Patterns_Green_Grometry", "/Game/Pioneer/Items/Outpost/Furniture/Res_Sofa_01_Y150_A/DA_UIMetaData_Outpost_Res_Sofa_01_Y150_A_Patterns_Green_Grometry", "DA_UIMetaData_Outpost_Res_Sofa_01_Y150_A_Patterns_Green_Grometry", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new ItemsOutpostBatch9UndecodedExportEntry("DA_UIMetaData_Outpost_Res_Sofa_01_Y150_A_ResearchCompany_BC", "/Game/Pioneer/Items/Outpost/Furniture/Res_Sofa_01_Y150_A/DA_UIMetaData_Outpost_Res_Sofa_01_Y150_A_ResearchCompany_BC", "DA_UIMetaData_Outpost_Res_Sofa_01_Y150_A_ResearchCompany_BC", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new ItemsOutpostBatch9UndecodedExportEntry("DA_UIMetaData_OutpostFurniture_Res_Sofa_01_Y300_A", "/Game/Pioneer/Items/Outpost/Furniture/Res_Sofa_01_Y300_A/DA_UIMetaData_OutpostFurniture_Res_Sofa_01_Y300_A", "DA_UIMetaData_OutpostFurniture_Res_Sofa_01_Y300_A", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new ItemsOutpostBatch9UndecodedExportEntry("DA_UIMetaData_Outpost_Res_Sofa_01_Y300_A_Patterns", "/Game/Pioneer/Items/Outpost/Furniture/Res_Sofa_01_Y300_A/DA_UIMetaData_Outpost_Res_Sofa_01_Y300_A_Patterns", "DA_UIMetaData_Outpost_Res_Sofa_01_Y300_A_Patterns", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new ItemsOutpostBatch9UndecodedExportEntry("DA_UIMetaData_Outpost_Res_Sofa_01_Y300_A_Patterns_Geo", "/Game/Pioneer/Items/Outpost/Furniture/Res_Sofa_01_Y300_A/DA_UIMetaData_Outpost_Res_Sofa_01_Y300_A_Patterns_Geo", "DA_UIMetaData_Outpost_Res_Sofa_01_Y300_A_Patterns_Geo", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new ItemsOutpostBatch9UndecodedExportEntry("DA_UIMetaData_Outpost_Res_Sofa_01_Y300_A_Patterns_Green_Grometry", "/Game/Pioneer/Items/Outpost/Furniture/Res_Sofa_01_Y300_A/DA_UIMetaData_Outpost_Res_Sofa_01_Y300_A_Patterns_Green_Grometry", "DA_UIMetaData_Outpost_Res_Sofa_01_Y300_A_Patterns_Green_Grometry", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new ItemsOutpostBatch9UndecodedExportEntry("DA_UIMetaData_Outpost_Res_Sofa_01_Y300_A_ResearchCompany_BC", "/Game/Pioneer/Items/Outpost/Furniture/Res_Sofa_01_Y300_A/DA_UIMetaData_Outpost_Res_Sofa_01_Y300_A_ResearchCompany_BC", "DA_UIMetaData_Outpost_Res_Sofa_01_Y300_A_ResearchCompany_BC", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new ItemsOutpostBatch9UndecodedExportEntry("DA_UIMetaData_OutpostFurniture_Res_Sofa_03_A", "/Game/Pioneer/Items/Outpost/Furniture/Res_Sofa_03_A/DA_UIMetaData_OutpostFurniture_Res_Sofa_03_A", "DA_UIMetaData_OutpostFurniture_Res_Sofa_03_A", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
    ];
}
