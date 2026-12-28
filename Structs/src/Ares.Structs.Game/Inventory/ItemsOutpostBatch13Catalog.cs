namespace Ares.Structs.Game.Inventory;

/// <summary>
/// Extracted 3D vector value.
/// </summary>
public sealed record ItemsOutpostBatch13Vector3(double X, double Y, double Z);

/// <summary>
/// Extracted quaternion rotation value.
/// </summary>
public sealed record ItemsOutpostBatch13Quaternion(double X, double Y, double Z, double W);

/// <summary>
/// Extracted Euler rotator value.
/// </summary>
public sealed record ItemsOutpostBatch13Rotator(double Pitch, double Yaw, double Roll);

/// <summary>
/// Extracted transform preserving absent components as <see langword="null"/>.
/// </summary>
public sealed record ItemsOutpostBatch13Transform(
    ItemsOutpostBatch13Quaternion? Rotation,
    ItemsOutpostBatch13Vector3? Translation,
    ItemsOutpostBatch13Vector3? Scale3D);

/// <summary>
/// Extracted furniture slot entry preserving unresolved slot data asset refs as <see langword="null"/>.
/// </summary>
public sealed record ItemsOutpostBatch13SlotEntry(
    ItemsOutpostBatch13Vector3 Location,
    ItemsOutpostBatch13Rotator Rotation,
    string? SlotDataAsset,
    int GridOrder);

/// <summary>
/// Extracted localization entry preserving empty source strings as <see langword="null"/>.
/// </summary>
public sealed record ItemsOutpostBatch13LocalizationEntry(
    string? History,
    string? Namespace,
    string? Key,
    string? Source);

/// <summary>
/// Extracted <c>DA_Persistence_OutpostFurniture*</c> export from <c>/Game/Pioneer/Items/Outpost/</c>.
/// </summary>
public sealed record ItemsOutpostBatch13PersistenceEntry(
    string AssetName,
    string PackagePath,
    string ExportName,
    string? IdentifierTagName,
    int AssetId);

/// <summary>
/// Extracted <c>DA_OutpostFurniture_*</c> export from <c>/Game/Pioneer/Items/Outpost/</c>.
/// </summary>
public sealed record ItemsOutpostBatch13FurnitureEntry(
    string AssetName,
    string PackagePath,
    string ExportName,
    string? MeshPath,
    ItemsOutpostBatch13Transform? OffsetTransform,
    ItemsOutpostBatch13Vector3? SlotAlignment,
    double? RandomYawRange,
    IReadOnlyList<ItemsOutpostBatch13SlotEntry> Slots,
    string? PersistenceDataAsset,
    IReadOnlyList<string> Tags,
    int DevelopmentAvailability);

/// <summary>
/// Extracted <c>UIOutpostItemMetaDataItem_0</c> and <c>UIGameplayItemMetaDataItem_0</c> exports from <c>/Game/Pioneer/Items/Outpost/</c>.
/// </summary>
public sealed record ItemsOutpostBatch13UiMetadataEntry(
    string AssetName,
    string PackagePath,
    string ExportName,
    string? PersistenceDataAsset,
    string? IconPath,
    string? BigIconPath,
    ItemsOutpostBatch13LocalizationEntry? DisplayName,
    ItemsOutpostBatch13LocalizationEntry? ItemName,
    IReadOnlyList<string> DisplayTags,
    int? QualityLevel);

/// <summary>
/// Undecoded outer <c>UIMetaDataAsset</c> export preserved with <see langword="null"/> properties.
/// </summary>
public sealed record ItemsOutpostBatch13UndecodedExportEntry(
    string AssetName,
    string PackagePath,
    string ExportName,
    int SerialSize,
    string SchemaStatus,
    string? Properties);

/// <summary>
/// Verified catalog for extracted batch 13 from <c>/Game/Pioneer/Items/Outpost/</c> (25 packages / 37 exports).
/// </summary>
public static class ItemsOutpostBatch13Catalog
{
    public const int PackageCount = 25;
    public const int ExportCount = 37;
    public const int CompleteExportCount = 25;
    public const int UndecodedExportCount = 12;

    public static IReadOnlyList<ItemsOutpostBatch13PersistenceEntry> PersistenceEntries { get; } =
    [
        new("DA_Persistence_OutpostFurniture_Wrh_Desk_01_A", "/Game/Pioneer/Items/Outpost/Furniture/Wrh_Desk_01_A/DA_Persistence_OutpostFurniture_Wrh_Desk_01_A", "DA_Persistence_OutpostFurniture_Wrh_Desk_01_A", "Online.Item.OutpostFurniture.SM_Wrh_Desk_01_A", 1918606019),
        new("DA_Persistence_OutpostFurniture_Wrh_Drawers_01_A", "/Game/Pioneer/Items/Outpost/Furniture/Wrh_Drawers_01_A/DA_Persistence_OutpostFurniture_Wrh_Drawers_01_A", "DA_Persistence_OutpostFurniture_Wrh_Drawers_01_A", "Online.Item.OutpostFurniture.Wrh_Drawers_01_A", -1663649157),
        new("DA_Persistence_OutpostFurnitureRecipe_AlpineWardrobe_01", "/Game/Pioneer/Items/Outpost/FurnitureRecipes/AlpineWardrobe_01/DA_Persistence_OutpostFurnitureRecipe_AlpineWardrobe_01", "DA_Persistence_OutpostFurnitureRecipe_AlpineWardrobe_01", "Online.Item.Recipes.OutpostFurniture.AlpineWardrobe_01", -1644779904),
        new("DA_Persistence_OutpostFurnitureRecipe_AntiqueItalianSofa_01_A", "/Game/Pioneer/Items/Outpost/FurnitureRecipes/AntiqueItalianSofa_01_A/DA_Persistence_OutpostFurnitureRecipe_AntiqueItalianSofa_01_A", "DA_Persistence_OutpostFurnitureRecipe_AntiqueItalianSofa_01_A", "Online.Item.Recipes.OutpostFurniture.AntiqueItalianSofa_01_A", -159256070),
        new("DA_Persistence_OutpostFurnitureRecipe_BarStool_01_A", "/Game/Pioneer/Items/Outpost/FurnitureRecipes/BarStool_01_A/DA_Persistence_OutpostFurnitureRecipe_BarStool_01_A", "DA_Persistence_OutpostFurnitureRecipe_BarStool_01_A", "Online.Item.Recipes.OutpostFurniture.BarStool_01_A", 658979353),
        new("DA_Persistence_OutpostFurnitureRecipe_BarTable_01_A", "/Game/Pioneer/Items/Outpost/FurnitureRecipes/BarTable_01_A/DA_Persistence_OutpostFurnitureRecipe_BarTable_01_A", "DA_Persistence_OutpostFurnitureRecipe_BarTable_01_A", "Online.Item.Recipes.OutpostFurniture.BarTable_01_A", -457443735),
        new("DA_Persistence_OutpostFurnitureRecipe_BirdCageProject_Table_01_A", "/Game/Pioneer/Items/Outpost/FurnitureRecipes/BirdCageProject_Table_01_A/DA_Persistence_OutpostFurnitureRecipe_BirdCageProject_Table_01_A", "DA_Persistence_OutpostFurnitureRecipe_BirdCageProject_Table_01_A", "Online.Item.Recipes.OutpostFurniture.BirdCageProject_Table_01_A", 543011561),
        new("DA_Persistence_OutpostFurnitureRecipe_BirdCageProject_Table_02_A", "/Game/Pioneer/Items/Outpost/FurnitureRecipes/BirdCageProject_Table_02_A/DA_Persistence_OutpostFurnitureRecipe_BirdCageProject_Table_02_A", "DA_Persistence_OutpostFurnitureRecipe_BirdCageProject_Table_02_A", "Online.Item.Recipes.OutpostFurniture.BirdCageProject_Table_02_A", 1817122194),
        new("DA_Persistence_OutpostFurnitureRecipe_CafeteriaTable_01_A", "/Game/Pioneer/Items/Outpost/FurnitureRecipes/CafeteriaTable_01_A/DA_Persistence_OutpostFurnitureRecipe_CafeteriaTable_01_A", "DA_Persistence_OutpostFurnitureRecipe_CafeteriaTable_01_A", "Online.Item.Recipes.OutpostFurniture.CafeteriaTable_01_A", -97135557),
        new("DA_Persistence_OutpostFurnitureRecipe_CastIronStove", "/Game/Pioneer/Items/Outpost/FurnitureRecipes/CastIronStove/DA_Persistence_OutpostFurnitureRecipe_CastIronStove", "DA_Persistence_OutpostFurnitureRecipe_CastIronStove", "Online.Item.Recipes.OutpostFurniture.CastIronStove", 1827167600),
        new("DA_Persistence_OutpostFurnitureRecipe_CA_LampFloor_02_A", "/Game/Pioneer/Items/Outpost/FurnitureRecipes/CA_LampFloor_02_A/DA_Persistence_OutpostFurnitureRecipe_CA_LampFloor_02_A", "DA_Persistence_OutpostFurnitureRecipe_CA_LampFloor_02_A", "Online.Item.Recipes.OutpostFurniture.CA_LampFloor_02_A", 1741043838),
    ];

    public static IReadOnlyList<ItemsOutpostBatch13FurnitureEntry> FurnitureEntries { get; } =
    [
        new(
            "DA_OutpostFurniture_Wrh_Desk_01_A",
            "/Game/Pioneer/Items/Outpost/Furniture/Wrh_Desk_01_A/DA_OutpostFurniture_Wrh_Desk_01_A",
            "DA_OutpostFurniture_Wrh_Desk_01_A",
            "/Game/Pioneer/Environment/Props/Warehouse/Desk_01/SM_Wrh_Desk_01_A.SM_Wrh_Desk_01_A",
            new(null, new(0, -90, 0), null),
            new(-0.8, 0, 0),
            5,
            [
                new(new(92.13172712643798, 86.789991711667739, 100), new(0, -179.999999, 0), null, -1),
                new(new(38.612858214547792, 147.9565917905158, 87.5), new(0, 0, 0), null, 10),
                new(new(38.612858640147785, 89.895769737740508, 87.5), new(0, 0, 0), null, 20),
                new(new(38.612858699877371, 31.095734386539348, 87.5), new(0, 0, 0), null, 30),
            ],
            null,
            ["Outpost.ItemType.Furniture.Floor", "Outpost.Furniture.Table", "Outpost.ItemSize.X.100", "Outpost.ItemSize.Y.200", "Online.Release.2.0"],
            2),
        new(
            "DA_OutpostFurniture_Wrh_Drawers_01_A",
            "/Game/Pioneer/Items/Outpost/Furniture/Wrh_Drawers_01_A/DA_OutpostFurniture_Wrh_Drawers_01_A",
            "DA_OutpostFurniture_Wrh_Drawers_01_A",
            "/Game/Pioneer/Environment/Props/Warehouse/Drawers_01/SM_Wrh_Drawers_01_A.SM_Wrh_Drawers_01_A",
            new(null, new(0, -30, 0), null),
            new(-0.9, 0, 0),
            5,
            [
                new(new(25.273100844055385, 31.621024435851481, 174.55557335523829), new(0, 0, 0), null, 10),
                new(new(25.273100844055357, 31.621022654590689, 133.209873002374), new(0, 0, 0), null, 20),
                new(new(25.273100844055, 31.621021899658949, 94.018149392088276), new(0, 0, 0), null, 30),
                new(new(25.273100844055, 31.621022048481983, 53.666282991544), new(0, 0, 0), null, 40),
                new(new(25.273100844055, 31.621021643255212, 14.998185758131925), new(0, 0, 0), null, 50),
            ],
            null,
            ["Outpost.ItemType.Furniture.Floor", "Outpost.Furniture.Cabinet", "Outpost.ItemSize.Y.100", "Outpost.ItemSize.X.50", "Online.Release.2.0"],
            2),
    ];

    public static IReadOnlyList<ItemsOutpostBatch13UiMetadataEntry> UiMetadataEntries { get; } =
    [
        new("DA_UIMetaData_OutpostFurniture_WeatherMonitor_01_Table", "/Game/Pioneer/Items/Outpost/Furniture/WeatherMonitor_01_Table/DA_UIMetaData_OutpostFurniture_WeatherMonitor_01_Table", "UIOutpostItemMetaDataItem_0", null, "/Game/Pioneer/Items/Outpost/Furniture/WeatherMonitor_01_Table/T_UI_Icon_OutpostFurniture_WeatherMonitor_01_Table.T_UI_Icon_OutpostFurniture_WeatherMonitor_01_Table", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_Outpost_Furniture.ST_Outpost_Furniture", "ID_OUTPOST_FURNITURE_WEATHERMONITOR_01_TABLE", null), null, ["UI.ItemClassification.Category.Furniture.Tables"], 2),
        new("DA_UIMetaData_OutpostFurniture_Wrh_Desk_01_A", "/Game/Pioneer/Items/Outpost/Furniture/Wrh_Desk_01_A/DA_UIMetaData_OutpostFurniture_Wrh_Desk_01_A", "UIOutpostItemMetaDataItem_0", null, "/Game/Pioneer/Items/Outpost/Furniture/Wrh_Desk_01_A/T_UI_Icon_OutpostFurniture_Wrh_Desk_01_A.T_UI_Icon_OutpostFurniture_Wrh_Desk_01_A", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_Outpost_Furniture.ST_Outpost_Furniture", "ID_OUTPOST_FURNITURE_SM_WRH_DESK_01_A", null), null, ["UI.ItemClassification.Category.Furniture.Seating"], 2),
        new("DA_UIMetaData_OutpostFurniture_Wrh_Drawers_01_A", "/Game/Pioneer/Items/Outpost/Furniture/Wrh_Drawers_01_A/DA_UIMetaData_OutpostFurniture_Wrh_Drawers_01_A", "UIOutpostItemMetaDataItem_0", null, "/Game/Pioneer/Items/Outpost/Furniture/Wrh_Drawers_01_A/T_UI_Icon_OutpostFurniture_Wrh_Drawers_01_A.T_UI_Icon_OutpostFurniture_Wrh_Drawers_01_A", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_Outpost_Furniture.ST_Outpost_Furniture", "ID_OUTPOST_FURNITURE_WRH_DRAWERS_01_A", null), null, ["UI.ItemClassification.Category.Furniture.Storage"], 2),
        new("DA_UIMetaData_OutpostFurnitureRecipe_AlpineWardrobe_01", "/Game/Pioneer/Items/Outpost/FurnitureRecipes/AlpineWardrobe_01/DA_UIMetaData_OutpostFurnitureRecipe_AlpineWardrobe_01", "UIGameplayItemMetaDataItem_0", null, "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Shared/T_UI_Icon_FurnitureRecipes_01.T_UI_Icon_FurnitureRecipes_01", "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Shared/T_UI_Icon_FurnitureRecipes_01.T_UI_Icon_FurnitureRecipes_01", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_Outpost_Furniture_Recipes.ST_Outpost_Furniture_Recipes", "ID_OUTPOST_FURNITURE_RECIPE_ALPINEWARDROBE_01", null), ["UI.ItemClassification.Category.Recipe.OutpostFurniture"], 4),
        new("DA_UIMetaData_OutpostFurnitureRecipe_AntiqueItalianSofa_01_A", "/Game/Pioneer/Items/Outpost/FurnitureRecipes/AntiqueItalianSofa_01_A/DA_UIMetaData_OutpostFurnitureRecipe_AntiqueItalianSofa_01_A", "UIGameplayItemMetaDataItem_0", null, "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Shared/T_UI_Icon_FurnitureRecipes_01.T_UI_Icon_FurnitureRecipes_01", "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Shared/T_UI_Icon_FurnitureRecipes_01.T_UI_Icon_FurnitureRecipes_01", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_Outpost_Furniture_Recipes.ST_Outpost_Furniture_Recipes", "ID_OUTPOST_FURNITURE_RECIPE_ORNATECOTTAGESOFA", null), ["UI.ItemClassification.Category.Recipe.OutpostFurniture"], 4),
        new("DA_UIMetaData_OutpostFurnitureRecipe_BarStool_01_A", "/Game/Pioneer/Items/Outpost/FurnitureRecipes/BarStool_01_A/DA_UIMetaData_OutpostFurnitureRecipe_BarStool_01_A", "UIGameplayItemMetaDataItem_0", null, "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Shared/T_UI_Icon_FurnitureRecipes_01.T_UI_Icon_FurnitureRecipes_01", "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Shared/T_UI_Icon_FurnitureRecipes_01.T_UI_Icon_FurnitureRecipes_01", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_Outpost_Furniture_Recipes.ST_Outpost_Furniture_Recipes", "ID_OUTPOST_FURNITURE_RECIPE_BARSTOOL_01_A", null), ["UI.ItemClassification.Category.Recipe.OutpostFurniture"], 1),
        new("DA_UIMetaData_OutpostFurnitureRecipe_BarTable_01_A", "/Game/Pioneer/Items/Outpost/FurnitureRecipes/BarTable_01_A/DA_UIMetaData_OutpostFurnitureRecipe_BarTable_01_A", "UIGameplayItemMetaDataItem_0", null, "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Shared/T_UI_Icon_FurnitureRecipes_01.T_UI_Icon_FurnitureRecipes_01", "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Shared/T_UI_Icon_FurnitureRecipes_01.T_UI_Icon_FurnitureRecipes_01", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_Outpost_Furniture_Recipes.ST_Outpost_Furniture_Recipes", "ID_OUTPOST_FURNITURE_RECIPE_BARTABLE_01_A", null), ["UI.ItemClassification.Category.Recipe.OutpostFurniture"], 1),
        new("DA_UIMetaData_OutpostFurnitureRecipe_BirdCageProject_Table_01_A", "/Game/Pioneer/Items/Outpost/FurnitureRecipes/BirdCageProject_Table_01_A/DA_UIMetaData_OutpostFurnitureRecipe_BirdCageProject_Table_01_A", "UIGameplayItemMetaDataItem_0", null, "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Shared/T_UI_Icon_FurnitureRecipes_01.T_UI_Icon_FurnitureRecipes_01", "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Shared/T_UI_Icon_FurnitureRecipes_01.T_UI_Icon_FurnitureRecipes_01", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_Outpost_Furniture_Recipes.ST_Outpost_Furniture_Recipes", "ID_OUTPOST_FURNITURE_RECIPE_BIRDCAGEPROJECT_TABLE_01_A", null), ["UI.ItemClassification.Category.Recipe.OutpostFurniture"], 3),
        new("DA_UIMetaData_OutpostFurnitureRecipe_BirdCageProject_Table_02_A", "/Game/Pioneer/Items/Outpost/FurnitureRecipes/BirdCageProject_Table_02_A/DA_UIMetaData_OutpostFurnitureRecipe_BirdCageProject_Table_02_A", "UIGameplayItemMetaDataItem_0", null, "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Shared/T_UI_Icon_FurnitureRecipes_01.T_UI_Icon_FurnitureRecipes_01", "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Shared/T_UI_Icon_FurnitureRecipes_01.T_UI_Icon_FurnitureRecipes_01", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_Outpost_Furniture_Recipes.ST_Outpost_Furniture_Recipes", "ID_OUTPOST_FURNITURE_RECIPE_BIRDCAGEPROJECT_TABLE_02_A", null), ["UI.ItemClassification.Category.Recipe.OutpostFurniture"], 4),
        new("DA_UIMetaData_OutpostFurnitureRecipe_CafeteriaTable_01_A", "/Game/Pioneer/Items/Outpost/FurnitureRecipes/CafeteriaTable_01_A/DA_UIMetaData_OutpostFurnitureRecipe_CafeteriaTable_01_A", "UIGameplayItemMetaDataItem_0", null, "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Shared/T_UI_Icon_FurnitureRecipes_01.T_UI_Icon_FurnitureRecipes_01", "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Shared/T_UI_Icon_FurnitureRecipes_01.T_UI_Icon_FurnitureRecipes_01", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_Outpost_Furniture_Recipes.ST_Outpost_Furniture_Recipes", "ID_OUTPOST_FURNITURE_RECIPE_CAFETERIATABLE_01_A", null), ["UI.ItemClassification.Category.Recipe.OutpostFurniture"], 1),
        new("DA_UIMetaData_OutpostFurnitureRecipe_CastIronStove", "/Game/Pioneer/Items/Outpost/FurnitureRecipes/CastIronStove/DA_UIMetaData_OutpostFurnitureRecipe_CastIronStove", "UIGameplayItemMetaDataItem_0", null, "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Shared/T_UI_Icon_FurnitureRecipes_01.T_UI_Icon_FurnitureRecipes_01", "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Shared/T_UI_Icon_FurnitureRecipes_01.T_UI_Icon_FurnitureRecipes_01", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_Outpost_Furniture_Recipes.ST_Outpost_Furniture_Recipes", "ID_OUTPOST_FURNITURE_RECIPE_CASTIRONSTOVE_DESIGN", null), ["UI.ItemClassification.Category.Recipe.OutpostFurniture"], 5),
        new("DA_UIMetaData_OutpostFurnitureRecipe_CA_LampFloor_02_A", "/Game/Pioneer/Items/Outpost/FurnitureRecipes/CA_LampFloor_02_A/DA_UIMetaData_OutpostFurnitureRecipe_CA_LampFloor_02_A", "UIGameplayItemMetaDataItem_0", null, "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Shared/T_UI_Icon_FurnitureRecipes_01.T_UI_Icon_FurnitureRecipes_01", "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Shared/T_UI_Icon_FurnitureRecipes_01.T_UI_Icon_FurnitureRecipes_01", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_Outpost_Furniture_Recipes.ST_Outpost_Furniture_Recipes", "ID_OUTPOST_FURNITURE_RECIPE_CA_LAMPFLOOR_02_A", null), ["UI.ItemClassification.Category.Recipe.OutpostFurniture"], 4),
    ];

    public static IReadOnlyList<ItemsOutpostBatch13UndecodedExportEntry> UndecodedExports { get; } =
    [
        new("DA_UIMetaData_OutpostFurniture_WeatherMonitor_01_Table", "/Game/Pioneer/Items/Outpost/Furniture/WeatherMonitor_01_Table/DA_UIMetaData_OutpostFurniture_WeatherMonitor_01_Table", "DA_UIMetaData_OutpostFurniture_WeatherMonitor_01_Table", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetaData_OutpostFurniture_Wrh_Desk_01_A", "/Game/Pioneer/Items/Outpost/Furniture/Wrh_Desk_01_A/DA_UIMetaData_OutpostFurniture_Wrh_Desk_01_A", "DA_UIMetaData_OutpostFurniture_Wrh_Desk_01_A", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetaData_OutpostFurniture_Wrh_Drawers_01_A", "/Game/Pioneer/Items/Outpost/Furniture/Wrh_Drawers_01_A/DA_UIMetaData_OutpostFurniture_Wrh_Drawers_01_A", "DA_UIMetaData_OutpostFurniture_Wrh_Drawers_01_A", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetaData_OutpostFurnitureRecipe_AlpineWardrobe_01", "/Game/Pioneer/Items/Outpost/FurnitureRecipes/AlpineWardrobe_01/DA_UIMetaData_OutpostFurnitureRecipe_AlpineWardrobe_01", "DA_UIMetaData_OutpostFurnitureRecipe_AlpineWardrobe_01", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetaData_OutpostFurnitureRecipe_AntiqueItalianSofa_01_A", "/Game/Pioneer/Items/Outpost/FurnitureRecipes/AntiqueItalianSofa_01_A/DA_UIMetaData_OutpostFurnitureRecipe_AntiqueItalianSofa_01_A", "DA_UIMetaData_OutpostFurnitureRecipe_AntiqueItalianSofa_01_A", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetaData_OutpostFurnitureRecipe_BarStool_01_A", "/Game/Pioneer/Items/Outpost/FurnitureRecipes/BarStool_01_A/DA_UIMetaData_OutpostFurnitureRecipe_BarStool_01_A", "DA_UIMetaData_OutpostFurnitureRecipe_BarStool_01_A", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetaData_OutpostFurnitureRecipe_BarTable_01_A", "/Game/Pioneer/Items/Outpost/FurnitureRecipes/BarTable_01_A/DA_UIMetaData_OutpostFurnitureRecipe_BarTable_01_A", "DA_UIMetaData_OutpostFurnitureRecipe_BarTable_01_A", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetaData_OutpostFurnitureRecipe_BirdCageProject_Table_01_A", "/Game/Pioneer/Items/Outpost/FurnitureRecipes/BirdCageProject_Table_01_A/DA_UIMetaData_OutpostFurnitureRecipe_BirdCageProject_Table_01_A", "DA_UIMetaData_OutpostFurnitureRecipe_BirdCageProject_Table_01_A", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetaData_OutpostFurnitureRecipe_BirdCageProject_Table_02_A", "/Game/Pioneer/Items/Outpost/FurnitureRecipes/BirdCageProject_Table_02_A/DA_UIMetaData_OutpostFurnitureRecipe_BirdCageProject_Table_02_A", "DA_UIMetaData_OutpostFurnitureRecipe_BirdCageProject_Table_02_A", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetaData_OutpostFurnitureRecipe_CafeteriaTable_01_A", "/Game/Pioneer/Items/Outpost/FurnitureRecipes/CafeteriaTable_01_A/DA_UIMetaData_OutpostFurnitureRecipe_CafeteriaTable_01_A", "DA_UIMetaData_OutpostFurnitureRecipe_CafeteriaTable_01_A", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetaData_OutpostFurnitureRecipe_CastIronStove", "/Game/Pioneer/Items/Outpost/FurnitureRecipes/CastIronStove/DA_UIMetaData_OutpostFurnitureRecipe_CastIronStove", "DA_UIMetaData_OutpostFurnitureRecipe_CastIronStove", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetaData_OutpostFurnitureRecipe_CA_LampFloor_02_A", "/Game/Pioneer/Items/Outpost/FurnitureRecipes/CA_LampFloor_02_A/DA_UIMetaData_OutpostFurnitureRecipe_CA_LampFloor_02_A", "DA_UIMetaData_OutpostFurnitureRecipe_CA_LampFloor_02_A", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
    ];
}
