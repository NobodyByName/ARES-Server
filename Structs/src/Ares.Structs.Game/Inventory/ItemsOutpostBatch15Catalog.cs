namespace Ares.Structs.Game.Inventory;

/// <summary>
/// Extracted localization entry preserving empty source strings as <see langword="null"/>.
/// </summary>
public sealed record ItemsOutpostBatch15LocalizationEntry(
    string? History,
    string? Namespace,
    string? Key,
    string? Source);

/// <summary>
/// Extracted <c>DA_Persistence_OutpostFurnitureRecipe_*</c> export from <c>/Game/Pioneer/Items/Outpost/</c>.
/// </summary>
public sealed record ItemsOutpostBatch15PersistenceEntry(
    string AssetName,
    string PackagePath,
    string ExportName,
    string? IdentifierTagName,
    int AssetId);

/// <summary>
/// Extracted <c>UIGameplayItemMetaDataItem_0</c> export from <c>/Game/Pioneer/Items/Outpost/</c>.
/// </summary>
public sealed record ItemsOutpostBatch15UiMetadataEntry(
    string AssetName,
    string PackagePath,
    string ExportName,
    string? PersistenceDataAsset,
    string? IconPath,
    string? BigIconPath,
    ItemsOutpostBatch15LocalizationEntry? ItemName,
    IReadOnlyList<string> DisplayTags,
    int? QualityLevel);

/// <summary>
/// Undecoded outer <c>UIMetaDataAsset</c> export preserved with <see langword="null"/> properties.
/// </summary>
public sealed record ItemsOutpostBatch15UndecodedExportEntry(
    string AssetName,
    string PackagePath,
    string ExportName,
    int SerialSize,
    string SchemaStatus,
    string? Properties);

/// <summary>
/// Verified catalog for extracted batch 15 from <c>/Game/Pioneer/Items/Outpost/</c> (25 packages / 38 exports).
/// </summary>
public static class ItemsOutpostBatch15Catalog
{
    public const int PackageCount = 25;
    public const int ExportCount = 38;
    public const int CompleteExportCount = 25;
    public const int UndecodedExportCount = 13;

    public static IReadOnlyList<ItemsOutpostBatch15PersistenceEntry> PersistenceEntries { get; } =
    [
        new("DA_Persistence_OutpostFurnitureRecipe_DebrisDraped_01", "/Game/Pioneer/Items/Outpost/FurnitureRecipes/DebrisDraped_01/DA_Persistence_OutpostFurnitureRecipe_DebrisDraped_01", "DA_Persistence_OutpostFurnitureRecipe_DebrisDraped_01", "Online.Item.Recipes.OutpostFurniture.DebrisDraped_01", -342323638),
        new("DA_Persistence_OutpostFurnitureRecipe_DebrisDraped_02", "/Game/Pioneer/Items/Outpost/FurnitureRecipes/DebrisDraped_02/DA_Persistence_OutpostFurnitureRecipe_DebrisDraped_02", "DA_Persistence_OutpostFurnitureRecipe_DebrisDraped_02", "Online.Item.Recipes.OutpostFurniture.DebrisDraped_02", -486869295),
        new("DA_Persistence_OutpostFurnitureRecipe_DebrisDraped_03", "/Game/Pioneer/Items/Outpost/FurnitureRecipes/DebrisDraped_03/DA_Persistence_OutpostFurnitureRecipe_DebrisDraped_03", "DA_Persistence_OutpostFurnitureRecipe_DebrisDraped_03", "Online.Item.Recipes.OutpostFurniture.DebrisDraped_03", 1430881421),
        new("DA_Persistence_OutpostFurnitureRecipe_DebrisDraped_04", "/Game/Pioneer/Items/Outpost/FurnitureRecipes/DebrisDraped_04/DA_Persistence_OutpostFurnitureRecipe_DebrisDraped_04", "DA_Persistence_OutpostFurnitureRecipe_DebrisDraped_04", "Online.Item.Recipes.OutpostFurniture.DebrisDraped_04", -1390698012),
        new("DA_Persistence_OutpostFurnitureRecipe_DebrisDraped_05", "/Game/Pioneer/Items/Outpost/FurnitureRecipes/DebrisDraped_05/DA_Persistence_OutpostFurnitureRecipe_DebrisDraped_05", "DA_Persistence_OutpostFurnitureRecipe_DebrisDraped_05", "Online.Item.Recipes.OutpostFurniture.DebrisDraped_05", -1714941150),
        new("DA_Persistence_OutpostFurnitureRecipe_DebrisDraped_06", "/Game/Pioneer/Items/Outpost/FurnitureRecipes/DebrisDraped_06/DA_Persistence_OutpostFurnitureRecipe_DebrisDraped_06", "DA_Persistence_OutpostFurnitureRecipe_DebrisDraped_06", "Online.Item.Recipes.OutpostFurniture.DebrisDraped_06", 1268725318),
        new("DA_Persistence_OutpostFurnitureRecipe_FloorLamp_02_A", "/Game/Pioneer/Items/Outpost/FurnitureRecipes/FloorLamp_02_A/DA_Persistence_OutpostFurnitureRecipe_FloorLamp_02_A", "DA_Persistence_OutpostFurnitureRecipe_FloorLamp_02_A", "Online.Item.Recipes.OutpostFurniture.FloorLamp_02_A", 1591496508),
        new("DA_Persistence_OutpostFurnitureRecipe_GlassCeilingLamp_01_A", "/Game/Pioneer/Items/Outpost/FurnitureRecipes/GlassCeilingLamp_01_A/DA_Persistence_OutpostFurnitureRecipe_GlassCeilingLamp_01_A", "DA_Persistence_OutpostFurnitureRecipe_GlassCeilingLamp_01_A", "Online.Item.Recipes.OutpostFurniture.GlassCeilingLamp_01_A", -185822933),
        new("DA_Persistence_OutpostFurnitureRecipe_Gvt_Chair_01", "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Gvt_Chair_01/DA_Persistence_OutpostFurnitureRecipe_Gvt_Chair_01", "DA_Persistence_OutpostFurnitureRecipe_Gvt_Chair_01", "Online.Item.Recipes.OutpostFurniture.Gvt_Chair_01", 540945881),
        new("DA_Persistence_OutpostFurnitureRecipe_Gvt_Chair_02_A", "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Gvt_Chair_02_A/DA_Persistence_OutpostFurnitureRecipe_Gvt_Chair_02_A", "DA_Persistence_OutpostFurnitureRecipe_Gvt_Chair_02_A", "Online.Item.Recipes.OutpostFurniture.Gvt_Chair_02_A", -380904160),
        new("DA_Persistence_OutpostFurnitureRecipe_Gvt_LampCeiling_01_A", "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Gvt_LampCeiling_01_A/DA_Persistence_OutpostFurnitureRecipe_Gvt_LampCeiling_01_A", "DA_Persistence_OutpostFurnitureRecipe_Gvt_LampCeiling_01_A", "Online.Item.Recipes.OutpostFurniture.Gvt_LampCeiling_01_A", 1573490930),
        new("DA_Persistence_OutpostFurnitureRecipe_Gvt_Sofa_01_A", "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Gvt_Sofa_01_A/DA_Persistence_OutpostFurnitureRecipe_Gvt_Sofa_01_A", "DA_Persistence_OutpostFurnitureRecipe_Gvt_Sofa_01_A", "Online.Item.Recipes.OutpostFurniture.Gvt_Sofa_01_A", -455105948),
    ];

    public static IReadOnlyList<ItemsOutpostBatch15UiMetadataEntry> UiMetadataEntries { get; } =
    [
        new("DA_UIMetaData_OutpostFurnitureRecipe_ConstructionLight_01_A", "/Game/Pioneer/Items/Outpost/FurnitureRecipes/ConstructionLight_01_A/DA_UIMetaData_OutpostFurnitureRecipe_ConstructionLight_01_A", "UIGameplayItemMetaDataItem_0", null, "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Shared/T_UI_Icon_FurnitureRecipes_01.T_UI_Icon_FurnitureRecipes_01", "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Shared/T_UI_Icon_FurnitureRecipes_01.T_UI_Icon_FurnitureRecipes_01", new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_Outpost_Furniture_Recipes.ST_Outpost_Furniture_Recipes", "ID_OUTPOST_FURNITURE_RECIPE_CONSTRUCTIONLIGHT_01_A", null), ["UI.ItemClassification.Category.Recipe.OutpostFurniture"], 1),
        new("DA_UIMetaData_OutpostFurnitureRecipe_DebrisDraped_01", "/Game/Pioneer/Items/Outpost/FurnitureRecipes/DebrisDraped_01/DA_UIMetaData_OutpostFurnitureRecipe_DebrisDraped_01", "UIGameplayItemMetaDataItem_0", null, "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Shared/T_UI_Icon_FurnitureRecipes_01.T_UI_Icon_FurnitureRecipes_01", "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Shared/T_UI_Icon_FurnitureRecipes_01.T_UI_Icon_FurnitureRecipes_01", new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_Outpost_Furniture_Recipes.ST_Outpost_Furniture_Recipes", "ID_OUTPOST_FURNITURE_RECIPE_DEBRISDRAPED_01", null), ["UI.ItemClassification.Category.Recipe.OutpostFurniture"], null),
        new("DA_UIMetaData_OutpostFurnitureRecipe_DebrisDraped_02", "/Game/Pioneer/Items/Outpost/FurnitureRecipes/DebrisDraped_02/DA_UIMetaData_OutpostFurnitureRecipe_DebrisDraped_02", "UIGameplayItemMetaDataItem_0", null, "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Shared/T_UI_Icon_FurnitureRecipes_01.T_UI_Icon_FurnitureRecipes_01", "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Shared/T_UI_Icon_FurnitureRecipes_01.T_UI_Icon_FurnitureRecipes_01", new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_Outpost_Furniture_Recipes.ST_Outpost_Furniture_Recipes", "ID_OUTPOST_FURNITURE_RECIPE_DEBRISDRAPED_02", null), ["UI.ItemClassification.Category.Recipe.OutpostFurniture"], null),
        new("DA_UIMetaData_OutpostFurnitureRecipe_DebrisDraped_03", "/Game/Pioneer/Items/Outpost/FurnitureRecipes/DebrisDraped_03/DA_UIMetaData_OutpostFurnitureRecipe_DebrisDraped_03", "UIGameplayItemMetaDataItem_0", null, "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Shared/T_UI_Icon_FurnitureRecipes_01.T_UI_Icon_FurnitureRecipes_01", "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Shared/T_UI_Icon_FurnitureRecipes_01.T_UI_Icon_FurnitureRecipes_01", new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_Outpost_Furniture_Recipes.ST_Outpost_Furniture_Recipes", "ID_OUTPOST_FURNITURE_RECIPE_DEBRISDRAPED_03", null), ["UI.ItemClassification.Category.Recipe.OutpostFurniture"], null),
        new("DA_UIMetaData_OutpostFurnitureRecipe_DebrisDraped_04", "/Game/Pioneer/Items/Outpost/FurnitureRecipes/DebrisDraped_04/DA_UIMetaData_OutpostFurnitureRecipe_DebrisDraped_04", "UIGameplayItemMetaDataItem_0", null, "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Shared/T_UI_Icon_FurnitureRecipes_01.T_UI_Icon_FurnitureRecipes_01", "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Shared/T_UI_Icon_FurnitureRecipes_01.T_UI_Icon_FurnitureRecipes_01", new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_Outpost_Furniture_Recipes.ST_Outpost_Furniture_Recipes", "ID_OUTPOST_FURNITURE_RECIPE_DEBRISDRAPED_04", null), ["UI.ItemClassification.Category.Recipe.OutpostFurniture"], null),
        new("DA_UIMetaData_OutpostFurnitureRecipe_DebrisDraped_05", "/Game/Pioneer/Items/Outpost/FurnitureRecipes/DebrisDraped_05/DA_UIMetaData_OutpostFurnitureRecipe_DebrisDraped_05", "UIGameplayItemMetaDataItem_0", null, "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Shared/T_UI_Icon_FurnitureRecipes_01.T_UI_Icon_FurnitureRecipes_01", "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Shared/T_UI_Icon_FurnitureRecipes_01.T_UI_Icon_FurnitureRecipes_01", new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_Outpost_Furniture_Recipes.ST_Outpost_Furniture_Recipes", "ID_OUTPOST_FURNITURE_RECIPE_DEBRISDRAPED_05", null), ["UI.ItemClassification.Category.Recipe.OutpostFurniture"], null),
        new("DA_UIMetaData_OutpostFurnitureRecipe_DebrisDraped_06", "/Game/Pioneer/Items/Outpost/FurnitureRecipes/DebrisDraped_06/DA_UIMetaData_OutpostFurnitureRecipe_DebrisDraped_06", "UIGameplayItemMetaDataItem_0", null, "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Shared/T_UI_Icon_FurnitureRecipes_01.T_UI_Icon_FurnitureRecipes_01", "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Shared/T_UI_Icon_FurnitureRecipes_01.T_UI_Icon_FurnitureRecipes_01", new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_Outpost_Furniture_Recipes.ST_Outpost_Furniture_Recipes", "ID_OUTPOST_FURNITURE_RECIPE_DEBRISDRAPED_06", null), ["UI.ItemClassification.Category.Recipe.OutpostFurniture"], null),
        new("DA_UIMetaData_OutpostFurnitureRecipe_FloorLamp_02_A", "/Game/Pioneer/Items/Outpost/FurnitureRecipes/FloorLamp_02_A/DA_UIMetaData_OutpostFurnitureRecipe_FloorLamp_02_A", "UIGameplayItemMetaDataItem_0", null, "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Shared/T_UI_Icon_FurnitureRecipes_01.T_UI_Icon_FurnitureRecipes_01", "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Shared/T_UI_Icon_FurnitureRecipes_01.T_UI_Icon_FurnitureRecipes_01", new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_Outpost_Furniture_Recipes.ST_Outpost_Furniture_Recipes", "ID_OUTPOST_FURNITURE_RECIPE_FLOORLAMP_02_A", null), ["UI.ItemClassification.Category.Recipe.OutpostFurniture"], 4),
        new("DA_UIMetaData_OutpostFurnitureRecipe_GlassCeilingLamp_01_A", "/Game/Pioneer/Items/Outpost/FurnitureRecipes/GlassCeilingLamp_01_A/DA_UIMetaData_OutpostFurnitureRecipe_GlassCeilingLamp_01_A", "UIGameplayItemMetaDataItem_0", null, "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Shared/T_UI_Icon_FurnitureRecipes_01.T_UI_Icon_FurnitureRecipes_01", "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Shared/T_UI_Icon_FurnitureRecipes_01.T_UI_Icon_FurnitureRecipes_01", new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_Outpost_Furniture_Recipes.ST_Outpost_Furniture_Recipes", "ID_OUTPOST_FURNITURE_RECIPE_GLASSCEILINGLAMP_01_A", null), ["UI.ItemClassification.Category.Recipe.OutpostFurniture"], 4),
        new("DA_UIMetaData_OutpostFurnitureRecipe_Gvt_Chair_01", "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Gvt_Chair_01/DA_UIMetaData_OutpostFurnitureRecipe_Gvt_Chair_01", "UIGameplayItemMetaDataItem_0", null, "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Shared/T_UI_Icon_FurnitureRecipes_01.T_UI_Icon_FurnitureRecipes_01", "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Shared/T_UI_Icon_FurnitureRecipes_01.T_UI_Icon_FurnitureRecipes_01", new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_Outpost_Furniture_Recipes.ST_Outpost_Furniture_Recipes", "ID_OUTPOST_FURNITURE_RECIPE_GVT_CHAIR_01", null), ["UI.ItemClassification.Category.Recipe.OutpostFurniture"], 1),
        new("DA_UIMetaData_OutpostFurnitureRecipe_Gvt_Chair_02_A", "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Gvt_Chair_02_A/DA_UIMetaData_OutpostFurnitureRecipe_Gvt_Chair_02_A", "UIGameplayItemMetaDataItem_0", null, "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Shared/T_UI_Icon_FurnitureRecipes_01.T_UI_Icon_FurnitureRecipes_01", "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Shared/T_UI_Icon_FurnitureRecipes_01.T_UI_Icon_FurnitureRecipes_01", new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_Outpost_Furniture_Recipes.ST_Outpost_Furniture_Recipes", "ID_OUTPOST_FURNITURE_RECIPE_GVT_CHAIR_02_A", null), ["UI.ItemClassification.Category.Recipe.OutpostFurniture"], 1),
        new("DA_UIMetaData_OutpostFurnitureRecipe_Gvt_LampCeiling_01_A", "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Gvt_LampCeiling_01_A/DA_UIMetaData_OutpostFurnitureRecipe_Gvt_LampCeiling_01_A", "UIGameplayItemMetaDataItem_0", null, "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Shared/T_UI_Icon_FurnitureRecipes_01.T_UI_Icon_FurnitureRecipes_01", "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Shared/T_UI_Icon_FurnitureRecipes_01.T_UI_Icon_FurnitureRecipes_01", new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_Outpost_Furniture_Recipes.ST_Outpost_Furniture_Recipes", "ID_OUTPOST_FURNITURE_RECIPE_GVT_LAMPCEILING_01_A", null), ["UI.ItemClassification.Category.Recipe.OutpostFurniture"], 2),
        new("DA_UIMetaData_OutpostFurnitureRecipe_Gvt_Sofa_01_A", "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Gvt_Sofa_01_A/DA_UIMetaData_OutpostFurnitureRecipe_Gvt_Sofa_01_A", "UIGameplayItemMetaDataItem_0", null, "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Shared/T_UI_Icon_FurnitureRecipes_01.T_UI_Icon_FurnitureRecipes_01", "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Shared/T_UI_Icon_FurnitureRecipes_01.T_UI_Icon_FurnitureRecipes_01", new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_Outpost_Furniture_Recipes.ST_Outpost_Furniture_Recipes", "ID_OUTPOST_FURNITURE_RECIPE_GVT_SOFA_01_A", null), ["UI.ItemClassification.Category.Recipe.OutpostFurniture"], 2),
    ];

    public static IReadOnlyList<ItemsOutpostBatch15UndecodedExportEntry> UndecodedExports { get; } =
    [
        new("DA_UIMetaData_OutpostFurnitureRecipe_ConstructionLight_01_A", "/Game/Pioneer/Items/Outpost/FurnitureRecipes/ConstructionLight_01_A/DA_UIMetaData_OutpostFurnitureRecipe_ConstructionLight_01_A", "DA_UIMetaData_OutpostFurnitureRecipe_ConstructionLight_01_A", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetaData_OutpostFurnitureRecipe_DebrisDraped_01", "/Game/Pioneer/Items/Outpost/FurnitureRecipes/DebrisDraped_01/DA_UIMetaData_OutpostFurnitureRecipe_DebrisDraped_01", "DA_UIMetaData_OutpostFurnitureRecipe_DebrisDraped_01", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetaData_OutpostFurnitureRecipe_DebrisDraped_02", "/Game/Pioneer/Items/Outpost/FurnitureRecipes/DebrisDraped_02/DA_UIMetaData_OutpostFurnitureRecipe_DebrisDraped_02", "DA_UIMetaData_OutpostFurnitureRecipe_DebrisDraped_02", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetaData_OutpostFurnitureRecipe_DebrisDraped_03", "/Game/Pioneer/Items/Outpost/FurnitureRecipes/DebrisDraped_03/DA_UIMetaData_OutpostFurnitureRecipe_DebrisDraped_03", "DA_UIMetaData_OutpostFurnitureRecipe_DebrisDraped_03", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetaData_OutpostFurnitureRecipe_DebrisDraped_04", "/Game/Pioneer/Items/Outpost/FurnitureRecipes/DebrisDraped_04/DA_UIMetaData_OutpostFurnitureRecipe_DebrisDraped_04", "DA_UIMetaData_OutpostFurnitureRecipe_DebrisDraped_04", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetaData_OutpostFurnitureRecipe_DebrisDraped_05", "/Game/Pioneer/Items/Outpost/FurnitureRecipes/DebrisDraped_05/DA_UIMetaData_OutpostFurnitureRecipe_DebrisDraped_05", "DA_UIMetaData_OutpostFurnitureRecipe_DebrisDraped_05", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetaData_OutpostFurnitureRecipe_DebrisDraped_06", "/Game/Pioneer/Items/Outpost/FurnitureRecipes/DebrisDraped_06/DA_UIMetaData_OutpostFurnitureRecipe_DebrisDraped_06", "DA_UIMetaData_OutpostFurnitureRecipe_DebrisDraped_06", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetaData_OutpostFurnitureRecipe_FloorLamp_02_A", "/Game/Pioneer/Items/Outpost/FurnitureRecipes/FloorLamp_02_A/DA_UIMetaData_OutpostFurnitureRecipe_FloorLamp_02_A", "DA_UIMetaData_OutpostFurnitureRecipe_FloorLamp_02_A", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetaData_OutpostFurnitureRecipe_GlassCeilingLamp_01_A", "/Game/Pioneer/Items/Outpost/FurnitureRecipes/GlassCeilingLamp_01_A/DA_UIMetaData_OutpostFurnitureRecipe_GlassCeilingLamp_01_A", "DA_UIMetaData_OutpostFurnitureRecipe_GlassCeilingLamp_01_A", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetaData_OutpostFurnitureRecipe_Gvt_Chair_01", "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Gvt_Chair_01/DA_UIMetaData_OutpostFurnitureRecipe_Gvt_Chair_01", "DA_UIMetaData_OutpostFurnitureRecipe_Gvt_Chair_01", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetaData_OutpostFurnitureRecipe_Gvt_Chair_02_A", "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Gvt_Chair_02_A/DA_UIMetaData_OutpostFurnitureRecipe_Gvt_Chair_02_A", "DA_UIMetaData_OutpostFurnitureRecipe_Gvt_Chair_02_A", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetaData_OutpostFurnitureRecipe_Gvt_LampCeiling_01_A", "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Gvt_LampCeiling_01_A/DA_UIMetaData_OutpostFurnitureRecipe_Gvt_LampCeiling_01_A", "DA_UIMetaData_OutpostFurnitureRecipe_Gvt_LampCeiling_01_A", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetaData_OutpostFurnitureRecipe_Gvt_Sofa_01_A", "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Gvt_Sofa_01_A/DA_UIMetaData_OutpostFurnitureRecipe_Gvt_Sofa_01_A", "DA_UIMetaData_OutpostFurnitureRecipe_Gvt_Sofa_01_A", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
    ];
}
