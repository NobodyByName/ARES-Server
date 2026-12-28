namespace Ares.Structs.Game.Inventory;

/// <summary>
/// Extracted localization entry preserving empty source strings as <see langword="null"/>.
/// </summary>
public sealed record ItemsOutpostBatch14LocalizationEntry(
    string? History,
    string? Namespace,
    string? Key,
    string? Source);

/// <summary>
/// Extracted <c>DA_Persistence_OutpostFurnitureRecipe_*</c> export from <c>/Game/Pioneer/Items/Outpost/</c>.
/// </summary>
public sealed record ItemsOutpostBatch14PersistenceEntry(
    string AssetName,
    string PackagePath,
    string ExportName,
    string? IdentifierTagName,
    int AssetId);

/// <summary>
/// Extracted <c>UIGameplayItemMetaDataItem_0</c> export from <c>/Game/Pioneer/Items/Outpost/</c>.
/// </summary>
public sealed record ItemsOutpostBatch14UiMetadataEntry(
    string AssetName,
    string PackagePath,
    string ExportName,
    string? PersistenceDataAsset,
    ItemsOutpostBatch14LocalizationEntry? ItemName,
    int? QualityLevel,
    IReadOnlyList<string> DisplayTags,
    string? IconPath,
    string? BigIconPath);

/// <summary>
/// Undecoded outer <c>UIMetaDataAsset</c> export preserved with <see langword="null"/> properties.
/// </summary>
public sealed record ItemsOutpostBatch14UndecodedExportEntry(
    string AssetName,
    string PackagePath,
    string ExportName,
    int SerialSize,
    string SchemaStatus,
    string? Properties);

/// <summary>
/// Verified catalog for extracted batch 14 from <c>/Game/Pioneer/Items/Outpost/</c> (25 packages / 37 exports).
/// </summary>
public static class ItemsOutpostBatch14Catalog
{
    public const int PackageCount = 25;
    public const int ExportCount = 37;
    public const int CompleteExportCount = 25;
    public const int UndecodedExportCount = 12;

    public static IReadOnlyList<ItemsOutpostBatch14PersistenceEntry> PersistenceEntries { get; } =
    [
        new("DA_Persistence_OutpostFurnitureRecipe_Chambers_BedTable_01_A", "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Chambers_BedTable_01_A/DA_Persistence_OutpostFurnitureRecipe_Chambers_BedTable_01_A", "DA_Persistence_OutpostFurnitureRecipe_Chambers_BedTable_01_A", "Online.Item.Recipes.OutpostFurniture.Chambers_BedTable_01_A", -1248799183),
        new("DA_Persistence_OutpostFurnitureRecipe_Chambers_Lamp_01_A", "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Chambers_Lamp_01_A/DA_Persistence_OutpostFurnitureRecipe_Chambers_Lamp_01_A", "DA_Persistence_OutpostFurnitureRecipe_Chambers_Lamp_01_A", "Online.Item.Recipes.OutpostFurniture.Chambers_Lamp_01_A", -331809182),
        new("DA_Persistence_OutpostFurnitureRecipe_Chambers_Shelf_01_A", "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Chambers_Shelf_01_A/DA_Persistence_OutpostFurnitureRecipe_Chambers_Shelf_01_A", "DA_Persistence_OutpostFurnitureRecipe_Chambers_Shelf_01_A", "Online.Item.Recipes.OutpostFurniture.Chambers_Shelf_01_A", -1194664805),
        new("DA_Persistence_OutpostFurnitureRecipe_Chandelier_01_A", "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Chandelier_01_A/DA_Persistence_OutpostFurnitureRecipe_Chandelier_01_A", "DA_Persistence_OutpostFurnitureRecipe_Chandelier_01_A", "Online.Item.Recipes.OutpostFurniture.Chandelier_01_A", 1400014392),
        new("DA_Persistence_OutpostFurnitureRecipe_Cmr_Chair_01_A", "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Cmr_Chair_01_A/DA_Persistence_OutpostFurnitureRecipe_Cmr_Chair_01_A", "DA_Persistence_OutpostFurnitureRecipe_Cmr_Chair_01_A", "Online.Item.Recipes.OutpostFurniture.Cmr_Chair_01_A", 1594809987),
        new("DA_Persistence_OutpostFurnitureRecipe_Cmr_Chair_03_A", "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Cmr_Chair_03_A/DA_Persistence_OutpostFurnitureRecipe_Cmr_Chair_03_A", "DA_Persistence_OutpostFurnitureRecipe_Cmr_Chair_03_A", "Online.Item.Recipes.OutpostFurniture.Cmr_Chair_03_A", -166771228),
        new("DA_Persistence_OutpostFurnitureRecipe_Cmr_CupboardCafe_01_A", "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Cmr_CupboardCafe_01_A/DA_Persistence_OutpostFurnitureRecipe_Cmr_CupboardCafe_01_A", "DA_Persistence_OutpostFurnitureRecipe_Cmr_CupboardCafe_01_A", "Online.Item.Recipes.OutpostFurniture.Cmr_CupboardCafe_01_A", 1383707321),
        new("DA_Persistence_OutpostFurnitureRecipe_Cmr_LampCeiling_01_A", "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Cmr_LampCeiling_01_A/DA_Persistence_OutpostFurnitureRecipe_Cmr_LampCeiling_01_A", "DA_Persistence_OutpostFurnitureRecipe_Cmr_LampCeiling_01_A", "Online.Item.Recipes.OutpostFurniture.Cmr_LampCeiling_01_A", -2032729793),
        new("DA_Persistence_OutpostFurnitureRecipe_Cmr_Shelf_03_A", "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Cmr_Shelf_03_A/DA_Persistence_OutpostFurnitureRecipe_Cmr_Shelf_03_A", "DA_Persistence_OutpostFurnitureRecipe_Cmr_Shelf_03_A", "Online.Item.Recipes.OutpostFurniture.Cmr_Shelf_03_A", -4062788),
        new("DA_Persistence_OutpostFurnitureRecipe_Cmr_Sofa_03_A", "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Cmr_Sofa_03_A/DA_Persistence_OutpostFurnitureRecipe_Cmr_Sofa_03_A", "DA_Persistence_OutpostFurnitureRecipe_Cmr_Sofa_03_A", "Online.Item.Recipes.OutpostFurniture.Cmr_Sofa_03_A", -1870158637),
        new("DA_Persistence_OutpostFurnitureRecipe_Cmr_Table_02_A", "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Cmr_Table_02_A/DA_Persistence_OutpostFurnitureRecipe_Cmr_Table_02_A", "DA_Persistence_OutpostFurnitureRecipe_Cmr_Table_02_A", "Online.Item.Recipes.OutpostFurniture.Cmr_Table_02_A", -35372151),
        new("DA_Persistence_OutpostFurnitureRecipe_ConsoleChest_01_A", "/Game/Pioneer/Items/Outpost/FurnitureRecipes/ConsoleChest_01_A/DA_Persistence_OutpostFurnitureRecipe_ConsoleChest_01_A", "DA_Persistence_OutpostFurnitureRecipe_ConsoleChest_01_A", "Online.Item.Recipes.OutpostFurniture.ConsoleChest_01_A", 332223513),
        new("DA_Persistence_OutpostFurnitureRecipe_ConstructionLight_01_A", "/Game/Pioneer/Items/Outpost/FurnitureRecipes/ConstructionLight_01_A/DA_Persistence_OutpostFurnitureRecipe_ConstructionLight_01_A", "DA_Persistence_OutpostFurnitureRecipe_ConstructionLight_01_A", "Online.Item.Recipes.OutpostFurniture.ConstructionLight_01_A", -644916964),
    ];

    public static IReadOnlyList<ItemsOutpostBatch14UiMetadataEntry> UiMetadataEntries { get; } =
    [
        new("DA_UIMetaData_OutpostFurnitureRecipe_Chambers_BedTable_01_A", "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Chambers_BedTable_01_A/DA_UIMetaData_OutpostFurnitureRecipe_Chambers_BedTable_01_A", "UIGameplayItemMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_Outpost_Furniture_Recipes.ST_Outpost_Furniture_Recipes", "ID_OUTPOST_FURNITURE_RECIPE_CHAMBERS_BEDTABLE_01_A", null), 3, ["UI.ItemClassification.Category.Recipe.OutpostFurniture"], "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Shared/T_UI_Icon_FurnitureRecipes_01.T_UI_Icon_FurnitureRecipes_01", "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Shared/T_UI_Icon_FurnitureRecipes_01.T_UI_Icon_FurnitureRecipes_01"),
        new("DA_UIMetaData_OutpostFurnitureRecipe_Chambers_Lamp_01_A", "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Chambers_Lamp_01_A/DA_UIMetaData_OutpostFurnitureRecipe_Chambers_Lamp_01_A", "UIGameplayItemMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_Outpost_Furniture_Recipes.ST_Outpost_Furniture_Recipes", "ID_OUTPOST_FURNITURE_RECIPE_CHAMBERS_LAMP_01_A", null), 2, ["UI.ItemClassification.Category.Recipe.OutpostFurniture"], "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Shared/T_UI_Icon_FurnitureRecipes_01.T_UI_Icon_FurnitureRecipes_01", "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Shared/T_UI_Icon_FurnitureRecipes_01.T_UI_Icon_FurnitureRecipes_01"),
        new("DA_UIMetaData_OutpostFurnitureRecipe_Chambers_Shelf_01_A", "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Chambers_Shelf_01_A/DA_UIMetaData_OutpostFurnitureRecipe_Chambers_Shelf_01_A", "UIGameplayItemMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_Outpost_Furniture_Recipes.ST_Outpost_Furniture_Recipes", "ID_OUTPOST_FURNITURE_RECIPE_CHAMBERS_SHELF_01_A", null), null, ["UI.ItemClassification.Category.Recipe.OutpostFurniture"], "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Shared/T_UI_Icon_FurnitureRecipes_01.T_UI_Icon_FurnitureRecipes_01", "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Shared/T_UI_Icon_FurnitureRecipes_01.T_UI_Icon_FurnitureRecipes_01"),
        new("DA_UIMetaData_OutpostFurnitureRecipe_Chandelier_01_A", "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Chandelier_01_A/DA_UIMetaData_OutpostFurnitureRecipe_Chandelier_01_A", "UIGameplayItemMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_Outpost_Furniture_Recipes.ST_Outpost_Furniture_Recipes", "ID_OUTPOST_FURNITURE_RECIPE_CHANDELIER_01_A", null), 5, ["UI.ItemClassification.Category.Recipe.OutpostFurniture"], "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Shared/T_UI_Icon_FurnitureRecipes_01.T_UI_Icon_FurnitureRecipes_01", "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Shared/T_UI_Icon_FurnitureRecipes_01.T_UI_Icon_FurnitureRecipes_01"),
        new("DA_UIMetaData_OutpostFurnitureRecipe_Cmr_Chair_01_A", "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Cmr_Chair_01_A/DA_UIMetaData_OutpostFurnitureRecipe_Cmr_Chair_01_A", "UIGameplayItemMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_Outpost_Furniture_Recipes.ST_Outpost_Furniture_Recipes", "ID_OUTPOST_FURNITURE_RECIPE_CMR_CHAIR_01_A", null), 1, ["UI.ItemClassification.Category.Recipe.OutpostFurniture"], "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Shared/T_UI_Icon_FurnitureRecipes_01.T_UI_Icon_FurnitureRecipes_01", "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Shared/T_UI_Icon_FurnitureRecipes_01.T_UI_Icon_FurnitureRecipes_01"),
        new("DA_UIMetaData_OutpostFurnitureRecipe_Cmr_Chair_03_A", "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Cmr_Chair_03_A/DA_UIMetaData_OutpostFurnitureRecipe_Cmr_Chair_03_A", "UIGameplayItemMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_Outpost_Furniture_Recipes.ST_Outpost_Furniture_Recipes", "ID_OUTPOST_FURNITURE_RECIPE_CMR_CHAIR_03_A", null), 1, ["UI.ItemClassification.Category.Recipe.OutpostFurniture"], "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Shared/T_UI_Icon_FurnitureRecipes_01.T_UI_Icon_FurnitureRecipes_01", "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Shared/T_UI_Icon_FurnitureRecipes_01.T_UI_Icon_FurnitureRecipes_01"),
        new("DA_UIMetaData_OutpostFurnitureRecipe_Cmr_CupboardCafe_01_A", "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Cmr_CupboardCafe_01_A/DA_UIMetaData_OutpostFurnitureRecipe_Cmr_CupboardCafe_01_A", "UIGameplayItemMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_Outpost_Furniture_Recipes.ST_Outpost_Furniture_Recipes", "ID_OUTPOST_FURNITURE_RECIPE_CMR_CUPBOARDCAFE_01_A", null), 2, ["UI.ItemClassification.Category.Recipe.OutpostFurniture"], "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Shared/T_UI_Icon_FurnitureRecipes_01.T_UI_Icon_FurnitureRecipes_01", "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Shared/T_UI_Icon_FurnitureRecipes_01.T_UI_Icon_FurnitureRecipes_01"),
        new("DA_UIMetaData_OutpostFurnitureRecipe_Cmr_LampCeiling_01_A", "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Cmr_LampCeiling_01_A/DA_UIMetaData_OutpostFurnitureRecipe_Cmr_LampCeiling_01_A", "UIGameplayItemMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_Outpost_Furniture_Recipes.ST_Outpost_Furniture_Recipes", "ID_OUTPOST_FURNITURE_RECIPE_CMR_LAMPCEILING_01_A", null), 3, ["UI.ItemClassification.Category.Recipe.OutpostFurniture"], "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Shared/T_UI_Icon_FurnitureRecipes_01.T_UI_Icon_FurnitureRecipes_01", "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Shared/T_UI_Icon_FurnitureRecipes_01.T_UI_Icon_FurnitureRecipes_01"),
        new("DA_UIMetaData_OutpostFurnitureRecipe_Cmr_Shelf_03_A", "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Cmr_Shelf_03_A/DA_UIMetaData_OutpostFurnitureRecipe_Cmr_Shelf_03_A", "UIGameplayItemMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_Outpost_Furniture_Recipes.ST_Outpost_Furniture_Recipes", "ID_OUTPOST_FURNITURE_RECIPE_CMR_SHELF_03_A", null), 3, ["UI.ItemClassification.Category.Recipe.OutpostFurniture"], "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Shared/T_UI_Icon_FurnitureRecipes_01.T_UI_Icon_FurnitureRecipes_01", "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Shared/T_UI_Icon_FurnitureRecipes_01.T_UI_Icon_FurnitureRecipes_01"),
        new("DA_UIMetaData_OutpostFurnitureRecipe_Cmr_Sofa_03_A", "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Cmr_Sofa_03_A/DA_UIMetaData_OutpostFurnitureRecipe_Cmr_Sofa_03_A", "UIGameplayItemMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_Outpost_Furniture_Recipes.ST_Outpost_Furniture_Recipes", "ID_OUTPOST_FURNITURE_RECIPE_CMR_SOFA_03_A", null), 4, ["UI.ItemClassification.Category.Recipe.OutpostFurniture"], "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Shared/T_UI_Icon_FurnitureRecipes_01.T_UI_Icon_FurnitureRecipes_01", "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Shared/T_UI_Icon_FurnitureRecipes_01.T_UI_Icon_FurnitureRecipes_01"),
        new("DA_UIMetaData_OutpostFurnitureRecipe_Cmr_Table_02_A", "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Cmr_Table_02_A/DA_UIMetaData_OutpostFurnitureRecipe_Cmr_Table_02_A", "UIGameplayItemMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_Outpost_Furniture_Recipes.ST_Outpost_Furniture_Recipes", "ID_OUTPOST_FURNITURE_RECIPE_CMR_TABLE_02_A", null), 4, ["UI.ItemClassification.Category.Recipe.OutpostFurniture"], "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Shared/T_UI_Icon_FurnitureRecipes_01.T_UI_Icon_FurnitureRecipes_01", "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Shared/T_UI_Icon_FurnitureRecipes_01.T_UI_Icon_FurnitureRecipes_01"),
        new("DA_UIMetaData_OutpostFurnitureRecipe_ConsoleChest_01_A", "/Game/Pioneer/Items/Outpost/FurnitureRecipes/ConsoleChest_01_A/DA_UIMetaData_OutpostFurnitureRecipe_ConsoleChest_01_A", "UIGameplayItemMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_Outpost_Furniture_Recipes.ST_Outpost_Furniture_Recipes", "ID_OUTPOST_FURNITURE_RECIPE_CONSOLECHEST_01_A", null), 3, ["UI.ItemClassification.Category.Recipe.OutpostFurniture"], "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Shared/T_UI_Icon_FurnitureRecipes_01.T_UI_Icon_FurnitureRecipes_01", "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Shared/T_UI_Icon_FurnitureRecipes_01.T_UI_Icon_FurnitureRecipes_01"),
    ];

    public static IReadOnlyList<ItemsOutpostBatch14UndecodedExportEntry> UndecodedExports { get; } =
    [
        new("DA_UIMetaData_OutpostFurnitureRecipe_Chambers_BedTable_01_A", "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Chambers_BedTable_01_A/DA_UIMetaData_OutpostFurnitureRecipe_Chambers_BedTable_01_A", "DA_UIMetaData_OutpostFurnitureRecipe_Chambers_BedTable_01_A", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetaData_OutpostFurnitureRecipe_Chambers_Lamp_01_A", "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Chambers_Lamp_01_A/DA_UIMetaData_OutpostFurnitureRecipe_Chambers_Lamp_01_A", "DA_UIMetaData_OutpostFurnitureRecipe_Chambers_Lamp_01_A", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetaData_OutpostFurnitureRecipe_Chambers_Shelf_01_A", "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Chambers_Shelf_01_A/DA_UIMetaData_OutpostFurnitureRecipe_Chambers_Shelf_01_A", "DA_UIMetaData_OutpostFurnitureRecipe_Chambers_Shelf_01_A", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetaData_OutpostFurnitureRecipe_Chandelier_01_A", "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Chandelier_01_A/DA_UIMetaData_OutpostFurnitureRecipe_Chandelier_01_A", "DA_UIMetaData_OutpostFurnitureRecipe_Chandelier_01_A", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetaData_OutpostFurnitureRecipe_Cmr_Chair_01_A", "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Cmr_Chair_01_A/DA_UIMetaData_OutpostFurnitureRecipe_Cmr_Chair_01_A", "DA_UIMetaData_OutpostFurnitureRecipe_Cmr_Chair_01_A", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetaData_OutpostFurnitureRecipe_Cmr_Chair_03_A", "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Cmr_Chair_03_A/DA_UIMetaData_OutpostFurnitureRecipe_Cmr_Chair_03_A", "DA_UIMetaData_OutpostFurnitureRecipe_Cmr_Chair_03_A", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetaData_OutpostFurnitureRecipe_Cmr_CupboardCafe_01_A", "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Cmr_CupboardCafe_01_A/DA_UIMetaData_OutpostFurnitureRecipe_Cmr_CupboardCafe_01_A", "DA_UIMetaData_OutpostFurnitureRecipe_Cmr_CupboardCafe_01_A", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetaData_OutpostFurnitureRecipe_Cmr_LampCeiling_01_A", "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Cmr_LampCeiling_01_A/DA_UIMetaData_OutpostFurnitureRecipe_Cmr_LampCeiling_01_A", "DA_UIMetaData_OutpostFurnitureRecipe_Cmr_LampCeiling_01_A", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetaData_OutpostFurnitureRecipe_Cmr_Shelf_03_A", "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Cmr_Shelf_03_A/DA_UIMetaData_OutpostFurnitureRecipe_Cmr_Shelf_03_A", "DA_UIMetaData_OutpostFurnitureRecipe_Cmr_Shelf_03_A", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetaData_OutpostFurnitureRecipe_Cmr_Sofa_03_A", "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Cmr_Sofa_03_A/DA_UIMetaData_OutpostFurnitureRecipe_Cmr_Sofa_03_A", "DA_UIMetaData_OutpostFurnitureRecipe_Cmr_Sofa_03_A", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetaData_OutpostFurnitureRecipe_Cmr_Table_02_A", "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Cmr_Table_02_A/DA_UIMetaData_OutpostFurnitureRecipe_Cmr_Table_02_A", "DA_UIMetaData_OutpostFurnitureRecipe_Cmr_Table_02_A", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetaData_OutpostFurnitureRecipe_ConsoleChest_01_A", "/Game/Pioneer/Items/Outpost/FurnitureRecipes/ConsoleChest_01_A/DA_UIMetaData_OutpostFurnitureRecipe_ConsoleChest_01_A", "DA_UIMetaData_OutpostFurnitureRecipe_ConsoleChest_01_A", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
    ];
}
