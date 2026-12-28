namespace Ares.Structs.Game.Inventory;

/// <summary>
/// Extracted 3D vector value.
/// </summary>
public sealed record ItemsOutpostBatch3Vector3(double X, double Y, double Z);

/// <summary>
/// Extracted 3D rotator value.
/// </summary>
public sealed record ItemsOutpostBatch3Rotator(double Pitch, double Yaw, double Roll);

/// <summary>
/// Extracted quaternion rotation value.
/// </summary>
public sealed record ItemsOutpostBatch3Quat(double X, double Y, double Z, double W);

/// <summary>
/// Extracted rigid transform containing rotation quaternion and translation vector.
/// </summary>
public sealed record ItemsOutpostBatch3Transform(ItemsOutpostBatch3Quat Rotation, ItemsOutpostBatch3Vector3 Translation);

/// <summary>
/// Extracted furniture slot entry with unresolved <c>SlotDataAsset</c> import left <see langword="null"/>.
/// </summary>
public sealed record ItemsOutpostBatch3SlotEntry(
    ItemsOutpostBatch3Vector3 Location,
    ItemsOutpostBatch3Rotator Rotation,
    string? SlotDataAsset,
    int GridOrder);

/// <summary>
/// Extracted <c>DA_Outpost_Furniture_*_Persistence</c> export from <c>/Game/Pioneer/Items/Outpost/</c>.
/// </summary>
public sealed record ItemsOutpostBatch3PersistenceEntry(
    string AssetName,
    string PackagePath,
    string ExportName,
    string? IdentifierTagName,
    int AssetId);

/// <summary>
/// Extracted <c>DA_Outpost_Furniture_*</c> export from <c>/Game/Pioneer/Items/Outpost/</c>.
/// </summary>
public sealed record ItemsOutpostBatch3FurnitureEntry(
    string AssetName,
    string PackagePath,
    string ExportName,
    int? ItemType,
    string? MeshPath,
    string? ActorClassPath,
    double? RandomYawRange,
    bool? AutomaticallyCalculateSizeTags,
    IReadOnlyList<ItemsOutpostBatch3SlotEntry>? Slots,
    ItemsOutpostBatch3Transform? OffsetTransform,
    ItemsOutpostBatch3Transform? AnimationOffset,
    string? CharacterAnimationsPath,
    string? PersistenceDataAsset,
    IReadOnlyList<string> Tags,
    int DevelopmentAvailability);

/// <summary>
/// Verified catalog for extracted batch 3 from <c>/Game/Pioneer/Items/Outpost/</c> (25 packages / 25 complete exports).
/// </summary>
public static class ItemsOutpostBatch3Catalog
{
    public const int PackageCount = 25;
    public const int ExportCount = 25;
    public const int CompleteExportCount = 25;
    public const int UndecodedExportCount = 0;

    public static IReadOnlyList<ItemsOutpostBatch3PersistenceEntry> PersistenceEntries { get; } =
    [
        new ItemsOutpostBatch3PersistenceEntry("DA_Outpost_Furniture_BarTable_01_A_Persistence", "/Game/Pioneer/Items/Outpost/Furniture/DA_Outpost_Furniture_BarTable_01_A_Persistence", "DA_Outpost_Furniture_BarTable_01_A_Persistence", "Online.Outpost.Furniture.BarTable_01_A", 2025599214),
        new ItemsOutpostBatch3PersistenceEntry("DA_Outpost_Furniture_CafeteriaTable_01_A_Persistence", "/Game/Pioneer/Items/Outpost/Furniture/DA_Outpost_Furniture_CafeteriaTable_01_A_Persistence", "DA_Outpost_Furniture_CafeteriaTable_01_A_Persistence", "Online.Outpost.Furniture.CafeteriaTable_01_A", -1642636068),
        new ItemsOutpostBatch3PersistenceEntry("DA_Outpost_Furniture_Cmr_Chair_01_A_Persistence", "/Game/Pioneer/Items/Outpost/Furniture/DA_Outpost_Furniture_Cmr_Chair_01_A_Persistence", "DA_Outpost_Furniture_Cmr_Chair_01_A_Persistence", "Online.Outpost.Furniture.Cmr_Chair_01_A", -828363534),
        new ItemsOutpostBatch3PersistenceEntry("DA_Outpost_Furniture_Cmr_Chair_03_A_Persistence", "/Game/Pioneer/Items/Outpost/Furniture/DA_Outpost_Furniture_Cmr_Chair_03_A_Persistence", "DA_Outpost_Furniture_Cmr_Chair_03_A_Persistence", "Online.Outpost.Furniture.Cmr_Chair_03_A", 19342400),
        new ItemsOutpostBatch3PersistenceEntry("DA_Outpost_Furniture_Cmr_Table_02_A_Persistence", "/Game/Pioneer/Items/Outpost/Furniture/DA_Outpost_Furniture_Cmr_Table_02_A_Persistence", "DA_Outpost_Furniture_Cmr_Table_02_A_Persistence", "Online.Outpost.Furniture.Cmr_Table_02_A", 849260833),
        new ItemsOutpostBatch3PersistenceEntry("DA_Outpost_Furniture_Gvt_Chair_01_Persistence", "/Game/Pioneer/Items/Outpost/Furniture/DA_Outpost_Furniture_Gvt_Chair_01_Persistence", "DA_Outpost_Furniture_Gvt_Chair_01_Persistence", "Online.Outpost.Furniture.Gvt_Chair_01", 1648661258),
        new ItemsOutpostBatch3PersistenceEntry("DA_Outpost_Furniture_Gvt_Chair_02_A_Persistence", "/Game/Pioneer/Items/Outpost/Furniture/DA_Outpost_Furniture_Gvt_Chair_02_A_Persistence", "DA_Outpost_Furniture_Gvt_Chair_02_A_Persistence", "Online.Outpost.Furniture.Gvt_Chair_02_A", 1694333592),
        new ItemsOutpostBatch3PersistenceEntry("DA_Outpost_Furniture_HOR_Chair_01_A_Persistence", "/Game/Pioneer/Items/Outpost/Furniture/DA_Outpost_Furniture_HOR_Chair_01_A_Persistence", "DA_Outpost_Furniture_HOR_Chair_01_A_Persistence", "Online.Outpost.Furniture.HOR_Chair_01_A", -1696771493),
        new ItemsOutpostBatch3PersistenceEntry("DA_Outpost_Furniture_RST_Table_01_A_Persistence", "/Game/Pioneer/Items/Outpost/Furniture/DA_Outpost_Furniture_RST_Table_01_A_Persistence", "DA_Outpost_Furniture_RST_Table_01_A_Persistence", "Online.Outpost.Furniture.RST_Table_01_A", -368335591),
        new ItemsOutpostBatch3PersistenceEntry("DA_Outpost_Furniture_Res_Armchair_01_A_Persistence", "/Game/Pioneer/Items/Outpost/Furniture/DA_Outpost_Furniture_Res_Armchair_01_A_Persistence", "DA_Outpost_Furniture_Res_Armchair_01_A_Persistence", "Online.Outpost.Furniture.Res_Armchair_01_A", -1296677344),
        new ItemsOutpostBatch3PersistenceEntry("DA_Outpost_Furniture_Res_Chair_02_A_Persistence", "/Game/Pioneer/Items/Outpost/Furniture/DA_Outpost_Furniture_Res_Chair_02_A_Persistence", "DA_Outpost_Furniture_Res_Chair_02_A_Persistence", "Online.Outpost.Furniture.Res_Chair_02_A", 1150155793),
        new ItemsOutpostBatch3PersistenceEntry("DA_Outpost_Furniture_Res_Chair_03_A_Persistence", "/Game/Pioneer/Items/Outpost/Furniture/DA_Outpost_Furniture_Res_Chair_03_A_Persistence", "DA_Outpost_Furniture_Res_Chair_03_A_Persistence", "Online.Outpost.Furniture.Res_Chair_03_A", -161813741),
    ];

    public static IReadOnlyList<ItemsOutpostBatch3FurnitureEntry> FurnitureEntries { get; } =
    [
        new ItemsOutpostBatch3FurnitureEntry(
            "DA_Outpost_Furniture_BarTable_01_A",
            "/Game/Pioneer/Items/Outpost/Furniture/DA_Outpost_Furniture_BarTable_01_A",
            "DA_Outpost_Furniture_BarTable_01_A",
            null,
            "/Game/Pioneer/Environment/Props/NightClub/BarTable_01/SM_BarTable_01_A.SM_BarTable_01_A",
            null,
            0,
            null,
            [
                new ItemsOutpostBatch3SlotEntry(new ItemsOutpostBatch3Vector3(20.789796571876963, 13.506891878996091, 110), new ItemsOutpostBatch3Rotator(0, 0, 0), null, 30),
                new ItemsOutpostBatch3SlotEntry(new ItemsOutpostBatch3Vector3(-19.43103176587838, 13.554292761030576, 110), new ItemsOutpostBatch3Rotator(0, 0, 0), null, 10),
                new ItemsOutpostBatch3SlotEntry(new ItemsOutpostBatch3Vector3(3.9614184717341487, -25.320608838609218, 110), new ItemsOutpostBatch3Rotator(0, 0, 0), null, 20),
                new ItemsOutpostBatch3SlotEntry(new ItemsOutpostBatch3Vector3(-60, 0, 100), new ItemsOutpostBatch3Rotator(0, 0, 0), null, -1),
                new ItemsOutpostBatch3SlotEntry(new ItemsOutpostBatch3Vector3(30, 50, 100.00000008162364), new ItemsOutpostBatch3Rotator(0, -120, 0), null, -1),
                new ItemsOutpostBatch3SlotEntry(new ItemsOutpostBatch3Vector3(30, -50, 100.00000008162364), new ItemsOutpostBatch3Rotator(0, 120, 0), null, -1),
            ],
            null,
            new ItemsOutpostBatch3Transform(new ItemsOutpostBatch3Quat(0, 0, -1, 6.123233995736766E-17), new ItemsOutpostBatch3Vector3(90, 0, 0)),
            "/Game/Pioneer/Characters/Avatar/Animations/DataAssets/Frontend/DA_FrontendAnimation_Outpost_Furniture_BarTable_01_A.DA_FrontendAnimation_Outpost_Furniture_BarTable_01_A",
            null,
            ["Outpost.ItemType.Furniture.Floor", "Outpost.Furniture.Table", "Outpost.ItemSize.X.100", "Outpost.ItemSize.Y.100", "Online.Release.2.0"],
            2),
        new ItemsOutpostBatch3FurnitureEntry(
            "DA_Outpost_Furniture_CafeteriaTable_01_A",
            "/Game/Pioneer/Items/Outpost/Furniture/DA_Outpost_Furniture_CafeteriaTable_01_A",
            "DA_Outpost_Furniture_CafeteriaTable_01_A",
            1,
            null,
            "/Game/Pioneer/Items/Outpost/Furniture/BP_Outpost_CafeteriaTable_01_A.BP_Outpost_CafeteriaTable_01_A_C",
            null,
            false,
            [
                new ItemsOutpostBatch3SlotEntry(new ItemsOutpostBatch3Vector3(-100, -56, 100), new ItemsOutpostBatch3Rotator(0, 0, 0), null, -1),
                new ItemsOutpostBatch3SlotEntry(new ItemsOutpostBatch3Vector3(-100, 56, 100), new ItemsOutpostBatch3Rotator(0, 0, 0), null, -1),
                new ItemsOutpostBatch3SlotEntry(new ItemsOutpostBatch3Vector3(100, 56, 100), new ItemsOutpostBatch3Rotator(0, 180, 0), null, -1),
                new ItemsOutpostBatch3SlotEntry(new ItemsOutpostBatch3Vector3(100, -56, 100), new ItemsOutpostBatch3Rotator(0, 180, 0), null, -1),
                new ItemsOutpostBatch3SlotEntry(new ItemsOutpostBatch3Vector3(-38.858687401283184, -127.7614970388335, 87.499999999999915), new ItemsOutpostBatch3Rotator(0, 0, 0), null, 50),
                new ItemsOutpostBatch3SlotEntry(new ItemsOutpostBatch3Vector3(27.571552393528613, -127.59364552843611, 87.500000000000028), new ItemsOutpostBatch3Rotator(0, 0, 0), null, 100),
                new ItemsOutpostBatch3SlotEntry(new ItemsOutpostBatch3Vector3(-36.766813320626206, -61.4585568773613, 87.499999999999716), new ItemsOutpostBatch3Rotator(0, 0, 0), null, 40),
                new ItemsOutpostBatch3SlotEntry(new ItemsOutpostBatch3Vector3(27.647792119335275, -61.458557101144692, 87.499999999999829), new ItemsOutpostBatch3Rotator(0, 0, 0), null, 90),
                new ItemsOutpostBatch3SlotEntry(new ItemsOutpostBatch3Vector3(-36.90097908603331, 67.04906639648938, 87.499999999999886), new ItemsOutpostBatch3Rotator(0, 0, 0), null, 20),
                new ItemsOutpostBatch3SlotEntry(new ItemsOutpostBatch3Vector3(27.196318566131112, 69.512620092249634, 87.5), new ItemsOutpostBatch3Rotator(0, 0, 0), null, 70),
                new ItemsOutpostBatch3SlotEntry(new ItemsOutpostBatch3Vector3(-36.766814361091257, 3.3837711620090616, 87.499999999998181), new ItemsOutpostBatch3Rotator(0, 0, 0), null, 30),
                new ItemsOutpostBatch3SlotEntry(new ItemsOutpostBatch3Vector3(27.647791078870224, 3.3837709382256733, 87.4999999999983), new ItemsOutpostBatch3Rotator(0, 0, 0), null, 80),
                new ItemsOutpostBatch3SlotEntry(new ItemsOutpostBatch3Vector3(27.196319048320291, 132.28449491849341, 87.5), new ItemsOutpostBatch3Rotator(0, 0, 0), null, 60),
                new ItemsOutpostBatch3SlotEntry(new ItemsOutpostBatch3Vector3(-36.900978603844131, 129.82094122273315, 87.499999999999886), new ItemsOutpostBatch3Rotator(0, 0, 0), null, 10),
            ],
            null,
            null,
            null,
            null,
            ["Outpost.Furniture.Table", "Outpost.ItemType.Furniture.Floor", "Online.Release.2.0", "Outpost.ItemSize.X.200", "Outpost.ItemSize.Y.300"],
            2),
        new ItemsOutpostBatch3FurnitureEntry(
            "DA_Outpost_Furniture_Cmr_Chair_01_A",
            "/Game/Pioneer/Items/Outpost/Furniture/DA_Outpost_Furniture_Cmr_Chair_01_A",
            "DA_Outpost_Furniture_Cmr_Chair_01_A",
            null,
            "/Game/Pioneer/Environment/Props/Commercial/Chair_01/SM_Cmr_Chair_01_A.SM_Cmr_Chair_01_A",
            null,
            null,
            false,
            [
                new ItemsOutpostBatch3SlotEntry(new ItemsOutpostBatch3Vector3(-11.776958104460244, 1.3787893602368466E-10, 68.492046548470228), new ItemsOutpostBatch3Rotator(-6.03006871102707E-07, 89.999999651416118, -59.999999535262219), null, 10),
            ],
            new ItemsOutpostBatch3Transform(new ItemsOutpostBatch3Quat(0, 0, 0, 0), new ItemsOutpostBatch3Vector3(-10, 0, 0)),
            new ItemsOutpostBatch3Transform(new ItemsOutpostBatch3Quat(0, 0, -0.70710678118654757, 0.70710678118654746), new ItemsOutpostBatch3Vector3(85, 5, 0)),
            "/Game/Pioneer/Characters/Avatar/Animations/DataAssets/Frontend/DA_FrontendAnimation_Outpost_Furniture_Chair.DA_FrontendAnimation_Outpost_Furniture_Chair",
            null,
            ["Outpost.Furniture.Chair", "Outpost.ItemType.Furniture.Floor", "Online.Release.2.0", "Outpost.ItemSize.X.50", "Outpost.ItemSize.Y.50"],
            2),
        new ItemsOutpostBatch3FurnitureEntry(
            "DA_Outpost_Furniture_Cmr_Chair_03_A",
            "/Game/Pioneer/Items/Outpost/Furniture/DA_Outpost_Furniture_Cmr_Chair_03_A",
            "DA_Outpost_Furniture_Cmr_Chair_03_A",
            null,
            "/Game/Pioneer/Environment/Props/Commercial/Chair_03/SM_Cmr_Chair_03_A.SM_Cmr_Chair_03_A",
            null,
            null,
            null,
            [
                new ItemsOutpostBatch3SlotEntry(new ItemsOutpostBatch3Vector3(-17.690415096684976, -5.1243341731977018E-08, 63.192226041163948), new ItemsOutpostBatch3Rotator(-6.732455742118727E-07, 89.999999819558667, -64.99999996127228), null, 10),
            ],
            null,
            new ItemsOutpostBatch3Transform(new ItemsOutpostBatch3Quat(0, 0, -0.70710678118654757, 0.70710678118654746), new ItemsOutpostBatch3Vector3(80, 5, 0)),
            "/Game/Pioneer/Characters/Avatar/Animations/DataAssets/Frontend/DA_FrontendAnimation_Outpost_Furniture_Chair.DA_FrontendAnimation_Outpost_Furniture_Chair",
            null,
            ["Outpost.Furniture.Chair", "Outpost.ItemType.Furniture.Floor", "Outpost.ItemSize.X.50", "Outpost.ItemSize.Y.50", "Online.Release.2.0"],
            2),
        new ItemsOutpostBatch3FurnitureEntry(
            "DA_Outpost_Furniture_Cmr_Table_02_A",
            "/Game/Pioneer/Items/Outpost/Furniture/DA_Outpost_Furniture_Cmr_Table_02_A",
            "DA_Outpost_Furniture_Cmr_Table_02_A",
            null,
            "/Game/Pioneer/Environment/Props/Commercial/Table_02/SM_Cmr_Table_02_A.SM_Cmr_Table_02_A",
            null,
            null,
            null,
            [
                new ItemsOutpostBatch3SlotEntry(new ItemsOutpostBatch3Vector3(16.471704204581247, -17.999999999331642, 73.300000414388677), new ItemsOutpostBatch3Rotator(0, -39.99999969014516, 0), null, 10),
                new ItemsOutpostBatch3SlotEntry(new ItemsOutpostBatch3Vector3(-20.449781761147843, 3.9135792562206007E-07, 73.300000659020384), new ItemsOutpostBatch3Rotator(0, -179.99999860565373, 0), null, 10),
                new ItemsOutpostBatch3SlotEntry(new ItemsOutpostBatch3Vector3(16.471704103173114, 18.000000000668358, 73.3000004143887), new ItemsOutpostBatch3Rotator(0, 49.999999612681648, 0), null, 10),
                new ItemsOutpostBatch3SlotEntry(new ItemsOutpostBatch3Vector3(-40.5022032605903, -1.470278511934465, 100.0000004939542), new ItemsOutpostBatch3Rotator(0, 0, 0), null, 10),
                new ItemsOutpostBatch3SlotEntry(new ItemsOutpostBatch3Vector3(18, 30, 99.999999960001958), new ItemsOutpostBatch3Rotator(0, -130, 0), null, 10),
                new ItemsOutpostBatch3SlotEntry(new ItemsOutpostBatch3Vector3(21.05238724222383, -27.105663783595993, 99.999999960002057), new ItemsOutpostBatch3Rotator(0, -220, 0), null, 10),
            ],
            null,
            null,
            null,
            null,
            ["Outpost.ItemType.Furniture.Floor", "Outpost.Furniture.Table", "Outpost.ItemSize.X.100", "Outpost.ItemSize.Y.100", "Online.Release.2.0"],
            2),
        new ItemsOutpostBatch3FurnitureEntry(
            "DA_Outpost_Furniture_Gvt_Chair_01",
            "/Game/Pioneer/Items/Outpost/Furniture/DA_Outpost_Furniture_Gvt_Chair_01",
            "DA_Outpost_Furniture_Gvt_Chair_01",
            null,
            "/Game/Pioneer/Environment/Props/Government/Chair_01/SM_Gvt_Chair_01.SM_Gvt_Chair_01",
            null,
            null,
            false,
            [
                new ItemsOutpostBatch3SlotEntry(new ItemsOutpostBatch3Vector3(-12.021723768253864, -2.4008917461668112E-08, 67.1164373400478), new ItemsOutpostBatch3Rotator(-1E-06, 90, -60), null, 10),
            ],
            null,
            new ItemsOutpostBatch3Transform(new ItemsOutpostBatch3Quat(0, 0, -0.70710678118654757, 0.70710678118654746), new ItemsOutpostBatch3Vector3(90, 5, 0)),
            "/Game/Pioneer/Characters/Avatar/Animations/DataAssets/Frontend/DA_FrontendAnimation_Outpost_Furniture_Chair.DA_FrontendAnimation_Outpost_Furniture_Chair",
            null,
            ["Outpost.Furniture.Chair", "Outpost.ItemType.Furniture.Floor", "Online.Release.2.0", "Outpost.ItemSize.X.50", "Outpost.ItemSize.Y.50"],
            2),
        new ItemsOutpostBatch3FurnitureEntry(
            "DA_Outpost_Furniture_Gvt_Chair_02_A",
            "/Game/Pioneer/Items/Outpost/Furniture/DA_Outpost_Furniture_Gvt_Chair_02_A",
            "DA_Outpost_Furniture_Gvt_Chair_02_A",
            null,
            "/Game/Pioneer/Environment/Props/Government/Chair_02/SM_Gvt_Chair_02_A.SM_Gvt_Chair_02_A",
            null,
            null,
            false,
            null,
            null,
            new ItemsOutpostBatch3Transform(new ItemsOutpostBatch3Quat(0, 0, -0.70710678118654757, 0.70710678118654746), new ItemsOutpostBatch3Vector3(95, 5, 0)),
            "/Game/Pioneer/Characters/Avatar/Animations/DataAssets/Frontend/DA_FrontendAnimation_Outpost_Furniture_Chair.DA_FrontendAnimation_Outpost_Furniture_Chair",
            null,
            ["Outpost.Style.Government", "Outpost.Furniture.Chair", "Outpost.ItemType.Furniture.Floor", "Online.Release.2.0", "Outpost.ItemSize.X.50", "Outpost.ItemSize.Y.50"],
            2),
        new ItemsOutpostBatch3FurnitureEntry(
            "DA_Outpost_Furniture_HOR_Chair_01_A",
            "/Game/Pioneer/Items/Outpost/Furniture/DA_Outpost_Furniture_HOR_Chair_01_A",
            "DA_Outpost_Furniture_HOR_Chair_01_A",
            null,
            "/Game/Pioneer/Environment/Props/HotelRoom/Chair_01/SM_HOR_Chair_01_A.SM_HOR_Chair_01_A",
            null,
            null,
            false,
            [
                new ItemsOutpostBatch3SlotEntry(new ItemsOutpostBatch3Vector3(8.0352037219055674, -1.2508754218900169E-07, 61.325059973414696), new ItemsOutpostBatch3Rotator(-9.9999989441525536E-07, 90.000000000000028, -69.999999922536233), null, 10),
            ],
            new ItemsOutpostBatch3Transform(new ItemsOutpostBatch3Quat(0, 0, 0, 0), new ItemsOutpostBatch3Vector3(-30, 0, 0)),
            new ItemsOutpostBatch3Transform(new ItemsOutpostBatch3Quat(0, 0, -0.70710678118654757, 0.70710678118654746), new ItemsOutpostBatch3Vector3(125, 5, 0)),
            "/Game/Pioneer/Characters/Avatar/Animations/DataAssets/Frontend/DA_FrontendAnimation_Outpost_Furniture_Chair.DA_FrontendAnimation_Outpost_Furniture_Chair",
            null,
            ["Outpost.Furniture.Chair", "Outpost.ItemType.Furniture.Floor", "Online.Release.2.0", "Outpost.ItemSize.X.50", "Outpost.ItemSize.Y.50"],
            2),
        new ItemsOutpostBatch3FurnitureEntry(
            "DA_Outpost_Furniture_RST_Table_01_A",
            "/Game/Pioneer/Items/Outpost/Furniture/DA_Outpost_Furniture_RST_Table_01_A",
            "DA_Outpost_Furniture_RST_Table_01_A",
            null,
            "/Game/Pioneer/Environment/Props/Restaurant/Table_01/SM_RST_Table_01_A.SM_RST_Table_01_A",
            null,
            null,
            null,
            [
                new ItemsOutpostBatch3SlotEntry(new ItemsOutpostBatch3Vector3(-128, -74, 100), new ItemsOutpostBatch3Rotator(0, 34.99999972887715, 0), null, -1),
                new ItemsOutpostBatch3SlotEntry(new ItemsOutpostBatch3Vector3(-128, 74, 100), new ItemsOutpostBatch3Rotator(0, -34.999999728877107, 0), null, -1),
                new ItemsOutpostBatch3SlotEntry(new ItemsOutpostBatch3Vector3(128, 74, 100), new ItemsOutpostBatch3Rotator(0, -145.0000002711229, 0), null, -1),
                new ItemsOutpostBatch3SlotEntry(new ItemsOutpostBatch3Vector3(128, -74, 100), new ItemsOutpostBatch3Rotator(0, 145.000000271123, 0), null, -1),
                new ItemsOutpostBatch3SlotEntry(new ItemsOutpostBatch3Vector3(0, 150, 100), new ItemsOutpostBatch3Rotator(0, -90.000000697173064, 0), null, -1),
                new ItemsOutpostBatch3SlotEntry(new ItemsOutpostBatch3Vector3(-6.519448561448371E-06, -150, 100), new ItemsOutpostBatch3Rotator(0, 90.000000000000014, 0), null, -1),
                new ItemsOutpostBatch3SlotEntry(new ItemsOutpostBatch3Vector3(24.68041085341077, -24.501874008870026, 85.88), new ItemsOutpostBatch3Rotator(0, 0, 0), null, 50),
                new ItemsOutpostBatch3SlotEntry(new ItemsOutpostBatch3Vector3(87.603530423490923, -55.713107581799257, 85.88), new ItemsOutpostBatch3Rotator(0, -24.999999806340725, 0), null, 80),
                new ItemsOutpostBatch3SlotEntry(new ItemsOutpostBatch3Vector3(87.501931353605428, 52.148713900772307, 85.88), new ItemsOutpostBatch3Rotator(0, 29.999999767609012, 0), null, 70),
                new ItemsOutpostBatch3SlotEntry(new ItemsOutpostBatch3Vector3(1.4700786324325072, 99.569043612979755, 85.88), new ItemsOutpostBatch3Rotator(0, 0, 0), null, 30),
                new ItemsOutpostBatch3SlotEntry(new ItemsOutpostBatch3Vector3(-15.862636919075683, 34.849005207309858, 85.88), new ItemsOutpostBatch3Rotator(0, 0, 0), null, 40),
                new ItemsOutpostBatch3SlotEntry(new ItemsOutpostBatch3Vector3(-89.151370462981248, 50.552217842480815, 85.88), new ItemsOutpostBatch3Rotator(0, -29.99999976760887, 0), null, 10),
                new ItemsOutpostBatch3SlotEntry(new ItemsOutpostBatch3Vector3(3.1460592361777735, -91.479217091710382, 85.88), new ItemsOutpostBatch3Rotator(0, 0, 0), null, 60),
                new ItemsOutpostBatch3SlotEntry(new ItemsOutpostBatch3Vector3(-78.9995687450281, -53.111621392825057, 85.88), new ItemsOutpostBatch3Rotator(0, 29.999999767609012, 0), null, 20),
            ],
            null,
            null,
            null,
            null,
            ["Outpost.Furniture.Table", "Outpost.ItemType.Furniture.Floor", "Outpost.ItemSize.X.300", "Outpost.ItemSize.Y.300", "Online.Release.2.0"],
            2),
        new ItemsOutpostBatch3FurnitureEntry(
            "DA_Outpost_Furniture_Res_Armchair_01_A",
            "/Game/Pioneer/Items/Outpost/Furniture/DA_Outpost_Furniture_Res_Armchair_01_A",
            "DA_Outpost_Furniture_Res_Armchair_01_A",
            null,
            "/Game/Pioneer/Environment/Props/Residential/Armchair_01/SM_Res_Armchair_01_A.SM_Res_Armchair_01_A",
            null,
            null,
            false,
            [
                new ItemsOutpostBatch3SlotEntry(new ItemsOutpostBatch3Vector3(-23.160051, -21.751985, 55.43595), new ItemsOutpostBatch3Rotator(5.946028, 118.338156, -61.84117), null, 20),
                new ItemsOutpostBatch3SlotEntry(new ItemsOutpostBatch3Vector3(-27.537755, 21.069763, 56.387815), new ItemsOutpostBatch3Rotator(3.670028, 244.266958, 69.335829), null, 10),
            ],
            null,
            new ItemsOutpostBatch3Transform(new ItemsOutpostBatch3Quat(0, 0, -0.70710678118654757, 0.70710678118654746), new ItemsOutpostBatch3Vector3(105, 5, 0)),
            "/Game/Pioneer/Characters/Avatar/Animations/DataAssets/Frontend/DA_FrontendAnimation_Outpost_Furniture_Chair.DA_FrontendAnimation_Outpost_Furniture_Chair",
            null,
            ["Outpost.Furniture.Chair", "Outpost.ItemType.Furniture.Floor", "Outpost.ItemSize.Y.100", "Online.Release.2.0", "Outpost.ItemSize.X.100"],
            2),
        new ItemsOutpostBatch3FurnitureEntry(
            "DA_Outpost_Furniture_Res_Chair_02_A",
            "/Game/Pioneer/Items/Outpost/Furniture/DA_Outpost_Furniture_Res_Chair_02_A",
            "DA_Outpost_Furniture_Res_Chair_02_A",
            null,
            "/Game/Pioneer/Environment/Props/Residential/Chair_02/SM_Res_Chair_02_A.SM_Res_Chair_02_A",
            null,
            null,
            false,
            [
                new ItemsOutpostBatch3SlotEntry(new ItemsOutpostBatch3Vector3(-22.619627, 0.417936, 60.792258), new ItemsOutpostBatch3Rotator(0, 91.297168, -69.945298), null, 10),
            ],
            new ItemsOutpostBatch3Transform(new ItemsOutpostBatch3Quat(0, 0, 0, 0), new ItemsOutpostBatch3Vector3(10, 0, 0)),
            new ItemsOutpostBatch3Transform(new ItemsOutpostBatch3Quat(0, 0, -0.70710678118654757, 0.70710678118654746), new ItemsOutpostBatch3Vector3(90, 5, 0)),
            "/Game/Pioneer/Characters/Avatar/Animations/DataAssets/Frontend/DA_FrontendAnimation_Outpost_Furniture_Chair.DA_FrontendAnimation_Outpost_Furniture_Chair",
            null,
            ["Outpost.Furniture.Chair", "Outpost.ItemType.Furniture.Floor", "Online.Release.2.0", "Outpost.ItemSize.X.50", "Outpost.ItemSize.Y.50"],
            2),
        new ItemsOutpostBatch3FurnitureEntry(
            "DA_Outpost_Furniture_Res_Chair_03_A",
            "/Game/Pioneer/Items/Outpost/Furniture/DA_Outpost_Furniture_Res_Chair_03_A",
            "DA_Outpost_Furniture_Res_Chair_03_A",
            1,
            null,
            "/Game/Pioneer/Items/Outpost/Furniture/BP_Outpost_Res_Chair_03_A.BP_Outpost_Res_Chair_03_A_C",
            null,
            false,
            null,
            null,
            new ItemsOutpostBatch3Transform(new ItemsOutpostBatch3Quat(0, 0, -0.70710678118654757, 0.70710678118654746), new ItemsOutpostBatch3Vector3(80, 5, 0)),
            "/Game/Pioneer/Characters/Avatar/Animations/DataAssets/Frontend/DA_FrontendAnimation_Outpost_Furniture_Chair.DA_FrontendAnimation_Outpost_Furniture_Chair",
            null,
            ["Outpost.Furniture.Chair", "Outpost.ItemType.Furniture.Floor", "Online.Release.2.0", "Outpost.ItemSize.X.50", "Outpost.ItemSize.Y.50"],
            2),
        new ItemsOutpostBatch3FurnitureEntry(
            "DA_Outpost_Furniture_Res_Table_01_A",
            "/Game/Pioneer/Items/Outpost/Furniture/DA_Outpost_Furniture_Res_Table_01_A",
            "DA_Outpost_Furniture_Res_Table_01_A",
            null,
            "/Game/Pioneer/Environment/Props/Residential/Table_01/SM_Res_Table_01_A.SM_Res_Table_01_A",
            null,
            null,
            null,
            [
                new ItemsOutpostBatch3SlotEntry(new ItemsOutpostBatch3Vector3(-60, -60, 100), new ItemsOutpostBatch3Rotator(0, 44.999999651413553, 0), null, -1),
                new ItemsOutpostBatch3SlotEntry(new ItemsOutpostBatch3Vector3(-60, 60, 100), new ItemsOutpostBatch3Rotator(0, -44.9999996514134, 0), null, -1),
                new ItemsOutpostBatch3SlotEntry(new ItemsOutpostBatch3Vector3(60, 60, 100), new ItemsOutpostBatch3Rotator(0, -135, 0), null, -1),
                new ItemsOutpostBatch3SlotEntry(new ItemsOutpostBatch3Vector3(60, -60, 100), new ItemsOutpostBatch3Rotator(0, 135.00000034858672, 0), null, -1),
                new ItemsOutpostBatch3SlotEntry(new ItemsOutpostBatch3Vector3(32, 32, 85.5), new ItemsOutpostBatch3Rotator(0, 0, 0), null, 30),
                new ItemsOutpostBatch3SlotEntry(new ItemsOutpostBatch3Vector3(32, -32, 85.5), new ItemsOutpostBatch3Rotator(0, 0, 0), null, 40),
                new ItemsOutpostBatch3SlotEntry(new ItemsOutpostBatch3Vector3(-32, 32, 85.5), new ItemsOutpostBatch3Rotator(0, 0, 0), null, 10),
                new ItemsOutpostBatch3SlotEntry(new ItemsOutpostBatch3Vector3(-32, -32, 85.5), new ItemsOutpostBatch3Rotator(0, 0, 0), null, 20),
            ],
            null,
            null,
            null,
            null,
            ["Outpost.Furniture.Table", "Outpost.ItemType.Furniture.Floor", "Outpost.ItemSize.X.200", "Outpost.ItemSize.Y.200", "Online.Release.2.0"],
            2),
    ];
}
