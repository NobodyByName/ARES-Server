namespace Ares.Structs.Game.Inventory;

/// <summary>
/// Extracted 3D vector value.
/// </summary>
public sealed record ItemsOutpostBatch11Vector3(double X, double Y, double Z);

/// <summary>
/// Extracted quaternion rotation value.
/// </summary>
public sealed record ItemsOutpostBatch11Quaternion(double X, double Y, double Z, double W);

/// <summary>
/// Extracted Euler rotator value.
/// </summary>
public sealed record ItemsOutpostBatch11Rotator(double Pitch, double Yaw, double Roll);

/// <summary>
/// Extracted transform preserving absent components as <see langword="null"/>.
/// </summary>
public sealed record ItemsOutpostBatch11Transform(
    ItemsOutpostBatch11Quaternion? Rotation,
    ItemsOutpostBatch11Vector3? Translation,
    ItemsOutpostBatch11Vector3? Scale3D);

/// <summary>
/// Extracted furniture slot entry preserving unresolved slot data asset refs as <see langword="null"/>.
/// </summary>
public sealed record ItemsOutpostBatch11SlotEntry(
    ItemsOutpostBatch11Vector3 Location,
    ItemsOutpostBatch11Rotator Rotation,
    string? SlotDataAsset,
    int GridOrder);

/// <summary>
/// Extracted localization entry preserving empty source strings as <see langword="null"/>.
/// </summary>
public sealed record ItemsOutpostBatch11LocalizationEntry(
    string? History,
    string? Namespace,
    string? Key,
    string? Source);

/// <summary>
/// Extracted <c>DA_Persistence_OutpostFurniture_*</c> export from <c>/Game/Pioneer/Items/Outpost/</c>.
/// </summary>
public sealed record ItemsOutpostBatch11PersistenceEntry(
    string AssetName,
    string PackagePath,
    string ExportName,
    string? IdentifierTagName,
    int AssetId);

/// <summary>
/// Extracted <c>DA_OutpostFurniture_*</c> export from <c>/Game/Pioneer/Items/Outpost/</c>.
/// </summary>
public sealed record ItemsOutpostBatch11FurnitureEntry(
    string AssetName,
    string PackagePath,
    string ExportName,
    int? ItemType,
    string? MeshPath,
    string? ActorClassPath,
    bool? AutomaticallyCalculateSizeTags,
    bool? OverrideSlotCameraTransformFlag,
    ItemsOutpostBatch11Transform? OverrideSlotCameraTransform,
    ItemsOutpostBatch11Transform? OffsetTransform,
    ItemsOutpostBatch11Vector3? SlotAlignment,
    double? RandomYawRange,
    IReadOnlyList<ItemsOutpostBatch11SlotEntry> Slots,
    ItemsOutpostBatch11Transform? AnimationOffset,
    string? CharacterAnimationsPath,
    string? PersistenceDataAsset,
    IReadOnlyList<string> Tags,
    int DevelopmentAvailability);

/// <summary>
/// Extracted <c>UIOutpostItemMetaDataItem_0</c> export from <c>/Game/Pioneer/Items/Outpost/</c>.
/// </summary>
public sealed record ItemsOutpostBatch11UiMetadataEntry(
    string AssetName,
    string PackagePath,
    string ExportName,
    string? PersistenceDataAsset,
    string? IconPath,
    ItemsOutpostBatch11LocalizationEntry? DisplayName,
    IReadOnlyList<string> DisplayTags,
    int? QualityLevel);

/// <summary>
/// Undecoded outer <c>UIMetaDataAsset</c> export preserved with <see langword="null"/> properties.
/// </summary>
public sealed record ItemsOutpostBatch11UndecodedExportEntry(
    string AssetName,
    string PackagePath,
    string ExportName,
    int SerialSize,
    string SchemaStatus,
    string? Properties);

/// <summary>
/// Verified catalog for extracted batch 11 from <c>/Game/Pioneer/Items/Outpost/</c> (25 packages / 33 exports).
/// </summary>
public static class ItemsOutpostBatch11Catalog
{
    public const int PackageCount = 25;
    public const int ExportCount = 33;
    public const int CompleteExportCount = 25;
    public const int UndecodedExportCount = 8;

    public static IReadOnlyList<ItemsOutpostBatch11PersistenceEntry> PersistenceEntries { get; } =
    [
        new("DA_Persistence_OutpostFurniture_Shelves_02_A", "/Game/Pioneer/Items/Outpost/Furniture/Shelves_02_A/DA_Persistence_OutpostFurniture_Shelves_02_A", "DA_Persistence_OutpostFurniture_Shelves_02_A", "Online.Item.OutpostFurniture.Shelves_02_A", -137346285),
        new("DA_Persistence_OutpostFurniture_Shelves_02_B", "/Game/Pioneer/Items/Outpost/Furniture/Shelves_02_B/DA_Persistence_OutpostFurniture_Shelves_02_B", "DA_Persistence_OutpostFurniture_Shelves_02_B", "Online.Item.OutpostFurniture.Shelves_02_B", -163606457),
        new("DA_Persistence_OutpostFurniture_Sofa_01_A", "/Game/Pioneer/Items/Outpost/Furniture/Sofa_01_A/DA_Persistence_OutpostFurniture_Sofa_01_A", "DA_Persistence_OutpostFurniture_Sofa_01_A", "Online.Item.OutpostFurniture.Sofa_01_A", -1307194301),
        new("DA_Persistence_OutpostFurniture_South_Forest_Bush_Holly_01_C", "/Game/Pioneer/Items/Outpost/Furniture/South_Forest_Bush_Holly_01_C/DA_Persistence_OutpostFurniture_South_Forest_Bush_Holly_01_C", "DA_Persistence_OutpostFurniture_South_Forest_Bush_Holly_01_C", "Online.Item.OutpostFurniture.South_Forest_Bush_Holly_01_C", 441667500),
        new("DA_Persistence_OutpostFurniture_Stash_01_A", "/Game/Pioneer/Items/Outpost/Furniture/Stash_01_A/DA_Persistence_OutpostFurniture_Stash_01_A", "DA_Persistence_OutpostFurniture_Stash_01_A", "Online.Item.OutpostFurniture.Stash_01_A", -1657587966),
        new("DA_Persistence_OutpostFurniture_Stash_01_B", "/Game/Pioneer/Items/Outpost/Furniture/Stash_01_B/DA_Persistence_OutpostFurniture_Stash_01_B", "DA_Persistence_OutpostFurniture_Stash_01_B", "Online.Item.OutpostFurniture.Stash_01_B", -542705583),
        new("DA_Persistence_OutpostFurniture_Stash_01_C", "/Game/Pioneer/Items/Outpost/Furniture/Stash_01_C/DA_Persistence_OutpostFurniture_Stash_01_C", "DA_Persistence_OutpostFurniture_Stash_01_C", "Online.Item.OutpostFurniture.Stash_01_C", 1451324326),
        new("DA_Persistence_OutpostFurniture_Stash_01_D", "/Game/Pioneer/Items/Outpost/Furniture/Stash_01_D/DA_Persistence_OutpostFurniture_Stash_01_D", "DA_Persistence_OutpostFurniture_Stash_01_D", "Online.Item.OutpostFurniture.Stash_01_D", 498674386),
    ];

    public static IReadOnlyList<ItemsOutpostBatch11FurnitureEntry> FurnitureEntries { get; } =
    [
        new(
            "DA_OutpostFurniture_Shelves_02_A",
            "/Game/Pioneer/Items/Outpost/Furniture/Shelves_02_A/DA_OutpostFurniture_Shelves_02_A",
            "DA_OutpostFurniture_Shelves_02_A",
            null,
            "/Game/Pioneer/Environment/Props/Commercial/Shelves_02/SM_Shelves_02_A.SM_Shelves_02_A",
            null,
            null,
            true,
            new ItemsOutpostBatch11Transform(new ItemsOutpostBatch11Quaternion(0.17512330249215269, 0.036532988733411792, -0.96313416279733421, 0.20092225887423351), new ItemsOutpostBatch11Vector3(230.99943970245823, 55.072079281659938, 191.67529959419448), null),
            new ItemsOutpostBatch11Transform(null, new ItemsOutpostBatch11Vector3(0, 50, -110), null),
            new ItemsOutpostBatch11Vector3(-1, 0, 0),
            0,
            [
                new ItemsOutpostBatch11SlotEntry(new ItemsOutpostBatch11Vector3(24.502165450172647, -26.053555958554085, 189.27291330737185), new ItemsOutpostBatch11Rotator(0, 0, 0), null, 10),
                new ItemsOutpostBatch11SlotEntry(new ItemsOutpostBatch11Vector3(24.515506450172648, -76.058294958554114, 189.27291330737185), new ItemsOutpostBatch11Rotator(0, 0, 0), null, 20),
                new ItemsOutpostBatch11SlotEntry(new ItemsOutpostBatch11Vector3(24.502165450172662, -26.053555089751683, 155.31194871620687), new ItemsOutpostBatch11Rotator(0, 0, 0), null, 30),
                new ItemsOutpostBatch11SlotEntry(new ItemsOutpostBatch11Vector3(24.515506450172666, -76.058294089751712, 155.31194871620687), new ItemsOutpostBatch11Rotator(0, 0, 0), null, 40),
                new ItemsOutpostBatch11SlotEntry(new ItemsOutpostBatch11Vector3(24.502165450172647, -26.053555613356451, 121.30474500269592), new ItemsOutpostBatch11Rotator(0, 0, 0), null, 50),
                new ItemsOutpostBatch11SlotEntry(new ItemsOutpostBatch11Vector3(24.515506450172648, -76.05829461335648, 121.30474500269592), new ItemsOutpostBatch11Rotator(0, 0, 0), null, 60),
                new ItemsOutpostBatch11SlotEntry(new ItemsOutpostBatch11Vector3(24.502165450172605, -26.053551507421261, 87.4641578689463), new ItemsOutpostBatch11Rotator(0, 0, 0), null, 70),
                new ItemsOutpostBatch11SlotEntry(new ItemsOutpostBatch11Vector3(24.515506450172605, -76.058290507421276, 87.4641578689463), new ItemsOutpostBatch11Rotator(0, 0, 0), null, 80),
                new ItemsOutpostBatch11SlotEntry(new ItemsOutpostBatch11Vector3(24.502165450172591, -26.05355203102603, 53.456954155435277), new ItemsOutpostBatch11Rotator(0, 0, 0), null, 90),
                new ItemsOutpostBatch11SlotEntry(new ItemsOutpostBatch11Vector3(24.515506450172591, -76.058291031026044, 53.456954155435277), new ItemsOutpostBatch11Rotator(0, 0, 0), null, 100),
                new ItemsOutpostBatch11SlotEntry(new ItemsOutpostBatch11Vector3(24.515504523149342, -76.058291297167756, 19.214669214068358), new ItemsOutpostBatch11Rotator(0, 0, 0), null, 120),
                new ItemsOutpostBatch11SlotEntry(new ItemsOutpostBatch11Vector3(24.502163523149346, -26.053552297167727, 19.214669214068358), new ItemsOutpostBatch11Rotator(0, 0, 0), null, 110),
            ],
            null,
            null,
            null,
            ["Outpost.ItemType.Furniture.Wall", "Outpost.Furniture.Shelves", "Outpost.ItemSize.X.50", "Outpost.ItemSize.Y.100", "Online.Release.2.0"],
            2),
        new(
            "DA_OutpostFurniture_Shelves_02_B",
            "/Game/Pioneer/Items/Outpost/Furniture/Shelves_02_B/DA_OutpostFurniture_Shelves_02_B",
            "DA_OutpostFurniture_Shelves_02_B",
            null,
            "/Game/Pioneer/Environment/Props/Commercial/Shelves_02/SM_Shelves_02_B.SM_Shelves_02_B",
            null,
            null,
            true,
            new ItemsOutpostBatch11Transform(new ItemsOutpostBatch11Quaternion(0.17512330249215319, 0.036532988733411854, -0.963134162797334, 0.20092225887423329), new ItemsOutpostBatch11Vector3(335.04456017175903, 48.362731290288025, 236.7369909381888), null),
            new ItemsOutpostBatch11Transform(null, new ItemsOutpostBatch11Vector3(0, 100, -110), null),
            new ItemsOutpostBatch11Vector3(-1, 0, 0),
            0,
            [
                new ItemsOutpostBatch11SlotEntry(new ItemsOutpostBatch11Vector3(24.515506, -72.600634055355442, 19.122862853221008), new ItemsOutpostBatch11Rotator(0, 0, 0), null, 220),
                new ItemsOutpostBatch11SlotEntry(new ItemsOutpostBatch11Vector3(24.502165, -22.595895055355442, 19.122862853221008), new ItemsOutpostBatch11Rotator(0, 0, 0), null, 210),
                new ItemsOutpostBatch11SlotEntry(new ItemsOutpostBatch11Vector3(24.515505973406032, -179.41058848956811, 19.1228627686032), new ItemsOutpostBatch11Rotator(0, 0, 0), null, 240),
                new ItemsOutpostBatch11SlotEntry(new ItemsOutpostBatch11Vector3(24.502164973406035, -129.40584948956808, 19.1228627686032), new ItemsOutpostBatch11Rotator(0, 0, 0), null, 230),
                new ItemsOutpostBatch11SlotEntry(new ItemsOutpostBatch11Vector3(24.515506, -72.6006350040077, 53.483098790986944), new ItemsOutpostBatch11Rotator(0, 0, 0), null, 180),
                new ItemsOutpostBatch11SlotEntry(new ItemsOutpostBatch11Vector3(24.502165, -22.5958960040077, 53.483098790986944), new ItemsOutpostBatch11Rotator(0, 0, 0), null, 170),
                new ItemsOutpostBatch11SlotEntry(new ItemsOutpostBatch11Vector3(24.515505973406032, -179.41058943822037, 53.483098706369134), new ItemsOutpostBatch11Rotator(0, 0, 0), null, 200),
                new ItemsOutpostBatch11SlotEntry(new ItemsOutpostBatch11Vector3(24.502164973406035, -129.40585043822034, 53.483098706369134), new ItemsOutpostBatch11Rotator(0, 0, 0), null, 190),
                new ItemsOutpostBatch11SlotEntry(new ItemsOutpostBatch11Vector3(24.515506, -72.6006445638085, 86.922574195652984), new ItemsOutpostBatch11Rotator(0, 0, 0), null, 140),
                new ItemsOutpostBatch11SlotEntry(new ItemsOutpostBatch11Vector3(24.502165, -22.5959055638085, 86.922574195652984), new ItemsOutpostBatch11Rotator(0, 0, 0), null, 130),
                new ItemsOutpostBatch11SlotEntry(new ItemsOutpostBatch11Vector3(24.515505973406032, -179.41059899802116, 86.922574111035175), new ItemsOutpostBatch11Rotator(0, 0, 0), null, 160),
                new ItemsOutpostBatch11SlotEntry(new ItemsOutpostBatch11Vector3(24.502164973406035, -129.40585999802113, 86.922574111035175), new ItemsOutpostBatch11Rotator(0, 0, 0), null, 150),
                new ItemsOutpostBatch11SlotEntry(new ItemsOutpostBatch11Vector3(24.515505999999942, -72.600644291418874, 120.96218184394914), new ItemsOutpostBatch11Rotator(0, 0, 0), null, 100),
                new ItemsOutpostBatch11SlotEntry(new ItemsOutpostBatch11Vector3(24.502164999999945, -22.595905291418873, 120.96218184394914), new ItemsOutpostBatch11Rotator(0, 0, 0), null, 90),
                new ItemsOutpostBatch11SlotEntry(new ItemsOutpostBatch11Vector3(24.515505973405975, -179.41059872563153, 120.96218175933132), new ItemsOutpostBatch11Rotator(0, 0, 0), null, 120),
                new ItemsOutpostBatch11SlotEntry(new ItemsOutpostBatch11Vector3(24.502164973405979, -129.4058597256315, 120.96218175933132), new ItemsOutpostBatch11Rotator(0, 0, 0), null, 110),
                new ItemsOutpostBatch11SlotEntry(new ItemsOutpostBatch11Vector3(24.515505999999942, -72.600643278666738, 155.27029359224159), new ItemsOutpostBatch11Rotator(0, 0, 0), null, 60),
                new ItemsOutpostBatch11SlotEntry(new ItemsOutpostBatch11Vector3(24.502164999999945, -22.595904278666737, 155.27029359224159), new ItemsOutpostBatch11Rotator(0, 0, 0), null, 50),
                new ItemsOutpostBatch11SlotEntry(new ItemsOutpostBatch11Vector3(24.515505973405975, -179.41059771287939, 155.27029350762376), new ItemsOutpostBatch11Rotator(0, 0, 0), null, 80),
                new ItemsOutpostBatch11SlotEntry(new ItemsOutpostBatch11Vector3(24.502164973405979, -129.40585871287936, 155.27029350762376), new ItemsOutpostBatch11Rotator(0, 0, 0), null, 70),
                new ItemsOutpostBatch11SlotEntry(new ItemsOutpostBatch11Vector3(24.515506000000027, -72.6006436614707, 188.84306367841185), new ItemsOutpostBatch11Rotator(0, 0, 0), null, 20),
                new ItemsOutpostBatch11SlotEntry(new ItemsOutpostBatch11Vector3(24.50216500000003, -22.595904661470698, 188.84306367841185), new ItemsOutpostBatch11Rotator(0, 0, 0), null, 10),
                new ItemsOutpostBatch11SlotEntry(new ItemsOutpostBatch11Vector3(24.515505973406061, -179.41059809568335, 188.843063593794), new ItemsOutpostBatch11Rotator(0, 0, 0), null, 40),
                new ItemsOutpostBatch11SlotEntry(new ItemsOutpostBatch11Vector3(24.502164973406064, -129.40585909568333, 188.843063593794), new ItemsOutpostBatch11Rotator(0, 0, 0), null, 30),
            ],
            null,
            null,
            null,
            ["Outpost.ItemType.Furniture.Wall", "Outpost.Furniture.Shelves", "Outpost.ItemSize.X.50", "Outpost.ItemSize.Y.200", "Online.Release.2.0"],
            2),
        new(
            "DA_OutpostFurniture_Sofa_01_A",
            "/Game/Pioneer/Items/Outpost/Furniture/Sofa_01_A/DA_OutpostFurniture_Sofa_01_A",
            "DA_OutpostFurniture_Sofa_01_A",
            null,
            "/Game/Pioneer/Environment/Props/FrontEnd/RewardScreen_Props_01/SM_Sofa_01_A.SM_Sofa_01_A",
            null,
            null,
            null,
            null,
            new ItemsOutpostBatch11Transform(null, new ItemsOutpostBatch11Vector3(54, 0, 0), new ItemsOutpostBatch11Vector3(0.9, 0.9, 0.9)),
            new ItemsOutpostBatch11Vector3(-0.8, 0, 0),
            5,
            [
                new ItemsOutpostBatch11SlotEntry(new ItemsOutpostBatch11Vector3(-24.734579617649811, 44.825638163157571, 68.885437672703759), new ItemsOutpostBatch11Rotator(-1.0000000039540033E-06, -88.702832000000015, 69.945298000000008), null, 20),
                new ItemsOutpostBatch11SlotEntry(new ItemsOutpostBatch11Vector3(-23.918218, 94.344153, 69.560021), new ItemsOutpostBatch11Rotator(-1.7126650000000021, 85.995397000000011, -70.015561), null, 10),
                new ItemsOutpostBatch11SlotEntry(new ItemsOutpostBatch11Vector3(-22.48979, -0.36171699999999873, 69.962236), new ItemsOutpostBatch11Rotator(2.3858829999999971, 90.543481, -64.848926), null, 30),
                new ItemsOutpostBatch11SlotEntry(new ItemsOutpostBatch11Vector3(-22.48979, -44.927595, 66.193369), new ItemsOutpostBatch11Rotator(-2.6138919999999963, 90.543575000000047, -64.896342), null, 40),
                new ItemsOutpostBatch11SlotEntry(new ItemsOutpostBatch11Vector3(-22.489789, -91.238686, 68.400521), new ItemsOutpostBatch11Rotator(-1.0000000039540033E-06, -88.702832000000015, 69.945298000000008), null, 50),
            ],
            new ItemsOutpostBatch11Transform(new ItemsOutpostBatch11Quaternion(0, 0, -0.70710678118654757, 0.70710678118654746), new ItemsOutpostBatch11Vector3(65, -50, 0), null),
            "/Game/Pioneer/Characters/Avatar/Animations/DataAssets/Frontend/DA_FrontendAnimation_Outpost_Furniture_Sofa_00.DA_FrontendAnimation_Outpost_Furniture_Sofa_00",
            null,
            ["Outpost.ItemType.Furniture.Floor", "Outpost.Furniture.Sofa", "Outpost.ItemSize.Y.300", "Outpost.ItemSize.X.100", "Online.Release.2.0"],
            2),
        new(
            "DA_OutpostFurniture_South_Forest_Bush_Holly_01_C",
            "/Game/Pioneer/Items/Outpost/Furniture/South_Forest_Bush_Holly_01_C/DA_OutpostFurniture_South_Forest_Bush_Holly_01_C",
            "DA_OutpostFurniture_South_Forest_Bush_Holly_01_C",
            1,
            null,
            "/Game/Pioneer/Items/Outpost/Furniture/South_Forest_Bush_Holly_01_C/BP_South_Forest_Bush_Holly_01_C.BP_South_Forest_Bush_Holly_01_C_C",
            false,
            null,
            null,
            null,
            null,
            45,
            [],
            null,
            null,
            null,
            ["Outpost.ItemType.Furniture.Floor", "Outpost.Furniture.Vegetation", "Outpost.ItemSize.X.100", "Outpost.ItemSize.Y.100", "Online.Release.2.0"],
            2),
        new(
            "DA_OutpostFurniture_Stash_01_A",
            "/Game/Pioneer/Items/Outpost/Furniture/Stash_01_A/DA_OutpostFurniture_Stash_01_A",
            "DA_OutpostFurniture_Stash_01_A",
            null,
            "/Game/Pioneer/Environment/Props/FrontEnd/Chambers/Stash_01/SM_Stash_01_A.SM_Stash_01_A",
            null,
            null,
            true,
            new ItemsOutpostBatch11Transform(new ItemsOutpostBatch11Quaternion(0.17628452544743048, 0.073019441276830729, -0.90690526334399879, 0.37565245986462775), new ItemsOutpostBatch11Vector3(130.00000037748305, 130, 146.90848054854158), null),
            null,
            new ItemsOutpostBatch11Vector3(-0.8, 0, 0),
            5,
            [
                new ItemsOutpostBatch11SlotEntry(new ItemsOutpostBatch11Vector3(28, 0, 58.426052081489431), new ItemsOutpostBatch11Rotator(0, 0, 0), null, 10),
            ],
            null,
            null,
            null,
            ["Outpost.ItemType.Furniture.Floor", "Outpost.Furniture.Stash", "Outpost.ItemSize.Y.100", "Outpost.ItemSize.X.50", "Online.Release.2.0"],
            2),
        new(
            "DA_OutpostFurniture_Stash_01_B",
            "/Game/Pioneer/Items/Outpost/Furniture/Stash_01_B/DA_OutpostFurniture_Stash_01_B",
            "DA_OutpostFurniture_Stash_01_B",
            null,
            "/Game/Pioneer/Environment/Props/FrontEnd/Chambers/Stash_01/SM_Stash_01_B.SM_Stash_01_B",
            null,
            null,
            true,
            new ItemsOutpostBatch11Transform(new ItemsOutpostBatch11Quaternion(0.17628452544743048, 0.073019441276830729, -0.90690526334399879, 0.37565245986462775), new ItemsOutpostBatch11Vector3(134.59812940043071, 119.0380011713435, 176.74348084966906), null),
            null,
            new ItemsOutpostBatch11Vector3(-0.8, 0, 0),
            5,
            [
                new ItemsOutpostBatch11SlotEntry(new ItemsOutpostBatch11Vector3(26, -1.7301013102155594E-06, 118), new ItemsOutpostBatch11Rotator(0, 0, 0), null, 10),
            ],
            null,
            null,
            null,
            ["Outpost.ItemType.Furniture.Floor", "Outpost.Furniture.Stash", "Outpost.ItemSize.X.100", "Outpost.ItemSize.Y.100", "Online.Release.2.0"],
            2),
        new(
            "DA_OutpostFurniture_Stash_01_C",
            "/Game/Pioneer/Items/Outpost/Furniture/Stash_01_C/DA_OutpostFurniture_Stash_01_C",
            "DA_OutpostFurniture_Stash_01_C",
            null,
            "/Game/Pioneer/Environment/Props/FrontEnd/Chambers/Stash_01/SM_Stash_01_C.SM_Stash_01_C",
            null,
            null,
            null,
            null,
            null,
            new ItemsOutpostBatch11Vector3(-0.8, 0, 0),
            5,
            [
                new ItemsOutpostBatch11SlotEntry(new ItemsOutpostBatch11Vector3(46, 16, 127.57712960788244), new ItemsOutpostBatch11Rotator(0, 0, 0), null, 20),
                new ItemsOutpostBatch11SlotEntry(new ItemsOutpostBatch11Vector3(22, -16, 127.5771296131236), new ItemsOutpostBatch11Rotator(0, 0, 0), null, 10),
            ],
            null,
            null,
            null,
            ["Outpost.ItemType.Furniture.Floor", "Outpost.Furniture.Stash", "Outpost.ItemSize.X.100", "Outpost.ItemSize.Y.100", "Online.Release.2.0"],
            2),
        new(
            "DA_OutpostFurniture_Stash_01_D",
            "/Game/Pioneer/Items/Outpost/Furniture/Stash_01_D/DA_OutpostFurniture_Stash_01_D",
            "DA_OutpostFurniture_Stash_01_D",
            null,
            "/Game/Pioneer/Environment/Props/FrontEnd/Chambers/Stash_01/SM_Stash_01_D.SM_Stash_01_D",
            null,
            null,
            true,
            new ItemsOutpostBatch11Transform(new ItemsOutpostBatch11Quaternion(0.17930180491285364, 0.065260520007116588, -0.92242782053514638, 0.33573627028692249), new ItemsOutpostBatch11Vector3(148.21577164292935, 110.26808709075424, 230), null),
            new ItemsOutpostBatch11Transform(null, new ItemsOutpostBatch11Vector3(0, 10, 0), null),
            new ItemsOutpostBatch11Vector3(-0.8, 0, 0),
            5,
            [
                new ItemsOutpostBatch11SlotEntry(new ItemsOutpostBatch11Vector3(18, 18, 175), new ItemsOutpostBatch11Rotator(0, 0, 0), null, 10),
                new ItemsOutpostBatch11SlotEntry(new ItemsOutpostBatch11Vector3(18, -18, 174.99999995888146), new ItemsOutpostBatch11Rotator(0, 0, 0), null, 20),
            ],
            null,
            null,
            null,
            ["Outpost.ItemType.Furniture.Floor", "Outpost.Furniture.Stash", "Outpost.ItemSize.X.100", "Outpost.ItemSize.Y.100", "Online.Release.2.0"],
            2),
        new(
            "DA_OutpostFurniture_VenetianDresser_01_A",
            "/Game/Pioneer/Items/Outpost/Furniture/VenetianDresser_01_A/DA_OutpostFurniture_VenetianDresser_01_A",
            "DA_OutpostFurniture_VenetianDresser_01_A",
            1,
            null,
            "/Game/Pioneer/Items/Outpost/Furniture/VenetianDresser_01_A/BP_VenetianDresser_01_A_Outpost.BP_VenetianDresser_01_A_Outpost_C",
            null,
            null,
            null,
            new ItemsOutpostBatch11Transform(null, new ItemsOutpostBatch11Vector3(34, 0, 0), null),
            new ItemsOutpostBatch11Vector3(-0.9, 0, 0),
            5,
            [
                new ItemsOutpostBatch11SlotEntry(new ItemsOutpostBatch11Vector3(12, 0, 100), new ItemsOutpostBatch11Rotator(0, 0, 0), null, 30),
                new ItemsOutpostBatch11SlotEntry(new ItemsOutpostBatch11Vector3(-12, -32, 100), new ItemsOutpostBatch11Rotator(0, 0, 0), null, 20),
                new ItemsOutpostBatch11SlotEntry(new ItemsOutpostBatch11Vector3(-12, 32, 100), new ItemsOutpostBatch11Rotator(0, 0, 0), null, 10),
            ],
            null,
            null,
            null,
            ["Outpost.ItemType.Furniture.Floor", "Outpost.Furniture.Cabinet", "Outpost.ItemSize.X.100", "Outpost.ItemSize.Y.100", "Online.Release.2.0"],
            2),
    ];

    public static IReadOnlyList<ItemsOutpostBatch11UiMetadataEntry> UiMetadataEntries { get; } =
    [
        new("DA_UIMetaData_OutpostFurniture_Shelves_02_A", "/Game/Pioneer/Items/Outpost/Furniture/Shelves_02_A/DA_UIMetaData_OutpostFurniture_Shelves_02_A", "UIOutpostItemMetaDataItem_0", null, "/Game/Pioneer/Items/Outpost/Furniture/Shelves_02_A/T_UI_Icon_OutpostFurniture_Shelves_02_A.T_UI_Icon_OutpostFurniture_Shelves_02_A", new ItemsOutpostBatch11LocalizationEntry("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_Outpost_Furniture.ST_Outpost_Furniture", "ID_OUTPOST_FURNITURE_SHELVES_02_A", null), ["UI.ItemClassification.Category.Furniture.Storage"], 2),
        new("DA_UIMetaData_OutpostFurniture_Shelves_02_B", "/Game/Pioneer/Items/Outpost/Furniture/Shelves_02_B/DA_UIMetaData_OutpostFurniture_Shelves_02_B", "UIOutpostItemMetaDataItem_0", null, "/Game/Pioneer/Items/Outpost/Furniture/Shelves_02_B/T_UI_Icon_OutpostFurniture_Shelves_02_B.T_UI_Icon_OutpostFurniture_Shelves_02_B", new ItemsOutpostBatch11LocalizationEntry("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_Outpost_Furniture.ST_Outpost_Furniture", "ID_OUTPOST_FURNITURE_SHELVES_02_B", null), ["UI.ItemClassification.Category.Furniture.Storage"], 2),
        new("DA_UIMetaData_OutpostFurniture_Sofa_01_A", "/Game/Pioneer/Items/Outpost/Furniture/Sofa_01_A/DA_UIMetaData_OutpostFurniture_Sofa_01_A", "UIOutpostItemMetaDataItem_0", null, "/Game/Pioneer/Items/Outpost/Furniture/Sofa_01_A/T_UI_Icon_OutpostFurniture_Sofa_01_A.T_UI_Icon_OutpostFurniture_Sofa_01_A", new ItemsOutpostBatch11LocalizationEntry("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_Outpost_Furniture.ST_Outpost_Furniture", "ID_OUTPOST_FURNITURE_SOFA_01_A", null), ["UI.ItemClassification.Category.Furniture.Seating"], 4),
        new("DA_UIMetaData_OutpostFurniture_South_Forest_Bush_Holly_01_C", "/Game/Pioneer/Items/Outpost/Furniture/South_Forest_Bush_Holly_01_C/DA_UIMetaData_OutpostFurniture_South_Forest_Bush_Holly_01_C", "UIOutpostItemMetaDataItem_0", null, "/Game/Pioneer/Items/Outpost/Furniture/South_Forest_Bush_Holly_01_C/T_UI_Icon_OutpostFurniture_South_Forest_Bush_Holly_01_C.T_UI_Icon_OutpostFurniture_South_Forest_Bush_Holly_01_C", new ItemsOutpostBatch11LocalizationEntry("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_Outpost_Furniture.ST_Outpost_Furniture", "ID_OUTPOST_FURNITURE_SOUTH_FOREST_BUSH_HOLLY_01_C", null), ["UI.ItemClassification.Category.Furniture.Decoration"], 4),
        new("DA_UIMetaData_OutpostFurniture_Stash_01_A", "/Game/Pioneer/Items/Outpost/Furniture/Stash_01_A/DA_UIMetaData_OutpostFurniture_Stash_01_A", "UIOutpostItemMetaDataItem_0", null, "/Game/Pioneer/Items/Outpost/Furniture/Stash_01_A/T_UI_Icon_OutpostFurniture_Stash_01_A.T_UI_Icon_OutpostFurniture_Stash_01_A", new ItemsOutpostBatch11LocalizationEntry("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_Outpost_Furniture.ST_Outpost_Furniture", "ID_OUTPOST_FURNITURE_STASH_01_A", null), ["UI.ItemClassification.Category.Furniture.Storage"], 1),
        new("DA_UIMetaData_OutpostFurniture_Stash_01_B", "/Game/Pioneer/Items/Outpost/Furniture/Stash_01_B/DA_UIMetaData_OutpostFurniture_Stash_01_B", "UIOutpostItemMetaDataItem_0", null, "/Game/Pioneer/Items/Outpost/Furniture/Stash_01_B/T_UI_Icon_OutpostFurniture_Stash_01_B.T_UI_Icon_OutpostFurniture_Stash_01_B", new ItemsOutpostBatch11LocalizationEntry("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_Outpost_Furniture.ST_Outpost_Furniture", "ID_OUTPOST_FURNITURE_STASH_01_B", null), ["UI.ItemClassification.Category.Furniture.Storage"], 2),
        new("DA_UIMetaData_OutpostFurniture_Stash_01_C", "/Game/Pioneer/Items/Outpost/Furniture/Stash_01_C/DA_UIMetaData_OutpostFurniture_Stash_01_C", "UIOutpostItemMetaDataItem_0", null, "/Game/Pioneer/Items/Outpost/Furniture/Stash_01_C/T_UI_Icon_OutpostFurniture_Stash_01_C.T_UI_Icon_OutpostFurniture_Stash_01_C", new ItemsOutpostBatch11LocalizationEntry("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_Outpost_Furniture.ST_Outpost_Furniture", "ID_OUTPOST_FURNITURE_STASH_01_C", null), ["UI.ItemClassification.Category.Furniture.Storage"], 3),
        new("DA_UIMetaData_OutpostFurniture_Stash_01_D", "/Game/Pioneer/Items/Outpost/Furniture/Stash_01_D/DA_UIMetaData_OutpostFurniture_Stash_01_D", "UIOutpostItemMetaDataItem_0", null, "/Game/Pioneer/Items/Outpost/Furniture/Stash_01_D/T_UI_Icon_OutpostFurniture_Stash_01_D.T_UI_Icon_OutpostFurniture_Stash_01_D", new ItemsOutpostBatch11LocalizationEntry("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_Outpost_Furniture.ST_Outpost_Furniture", "ID_OUTPOST_FURNITURE_STASH_01_D", null), ["UI.ItemClassification.Category.Furniture.Storage"], 4),
    ];

    public static IReadOnlyList<ItemsOutpostBatch11UndecodedExportEntry> UndecodedExports { get; } =
    [
        new("DA_UIMetaData_OutpostFurniture_Shelves_02_A", "/Game/Pioneer/Items/Outpost/Furniture/Shelves_02_A/DA_UIMetaData_OutpostFurniture_Shelves_02_A", "DA_UIMetaData_OutpostFurniture_Shelves_02_A", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetaData_OutpostFurniture_Shelves_02_B", "/Game/Pioneer/Items/Outpost/Furniture/Shelves_02_B/DA_UIMetaData_OutpostFurniture_Shelves_02_B", "DA_UIMetaData_OutpostFurniture_Shelves_02_B", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetaData_OutpostFurniture_Sofa_01_A", "/Game/Pioneer/Items/Outpost/Furniture/Sofa_01_A/DA_UIMetaData_OutpostFurniture_Sofa_01_A", "DA_UIMetaData_OutpostFurniture_Sofa_01_A", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetaData_OutpostFurniture_South_Forest_Bush_Holly_01_C", "/Game/Pioneer/Items/Outpost/Furniture/South_Forest_Bush_Holly_01_C/DA_UIMetaData_OutpostFurniture_South_Forest_Bush_Holly_01_C", "DA_UIMetaData_OutpostFurniture_South_Forest_Bush_Holly_01_C", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetaData_OutpostFurniture_Stash_01_A", "/Game/Pioneer/Items/Outpost/Furniture/Stash_01_A/DA_UIMetaData_OutpostFurniture_Stash_01_A", "DA_UIMetaData_OutpostFurniture_Stash_01_A", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetaData_OutpostFurniture_Stash_01_B", "/Game/Pioneer/Items/Outpost/Furniture/Stash_01_B/DA_UIMetaData_OutpostFurniture_Stash_01_B", "DA_UIMetaData_OutpostFurniture_Stash_01_B", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetaData_OutpostFurniture_Stash_01_C", "/Game/Pioneer/Items/Outpost/Furniture/Stash_01_C/DA_UIMetaData_OutpostFurniture_Stash_01_C", "DA_UIMetaData_OutpostFurniture_Stash_01_C", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetaData_OutpostFurniture_Stash_01_D", "/Game/Pioneer/Items/Outpost/Furniture/Stash_01_D/DA_UIMetaData_OutpostFurniture_Stash_01_D", "DA_UIMetaData_OutpostFurniture_Stash_01_D", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
    ];
}
