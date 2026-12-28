namespace Ares.Structs.Game.Inventory;

public sealed record ItemsOutpostBatchTwentyOnePersistenceEntry(
    string AssetName,
    string PackagePath,
    string IdentifierTagName,
    int AssetId);

public sealed record ItemsOutpostBatchTwentyOneLocText(
    string? History,
    string? Namespace,
    string? Key,
    string? Source);

public sealed record ItemsOutpostBatchTwentyOneUiMetadataEntry(
    string AssetName,
    string PackagePath,
    int? OuterExportImportRef,
    string OuterExportStatus,
    int? PersistenceDataAssetImportIndex,
    string? PersistenceDataAssetTargetPath,
    ItemsOutpostBatchTwentyOneLocText ItemName,
    int QualityLevel,
    IReadOnlyList<string> DisplayTags,
    string? IconPath,
    string? BigIconPath);

public sealed record ItemsOutpostBatchTwentyOneTagQuery(
    IReadOnlyList<string> TagDictionary,
    IReadOnlyList<int> QueryTokenStream);

public sealed record ItemsOutpostBatchTwentyOneMannequinEntry(
    string AssetName,
    string PackagePath,
    string ExportClass,
    int? PersistenceDataAssetImportIndex,
    string? PersistenceDataAssetTargetPath,
    int DevelopmentAvailability,
    string? AttachToSocket,
    ItemsOutpostBatchTwentyOneTagQuery? ItemsQuery,
    ItemsOutpostBatchTwentyOneTagQuery? DefaultItemQuery,
    IReadOnlyList<string> Tags);

public static class ItemsOutpostBatchTwentyOneCatalog
{
    public static IReadOnlyList<ItemsOutpostBatchTwentyOnePersistenceEntry> PersistenceEntries { get; } = new ItemsOutpostBatchTwentyOnePersistenceEntry[]
    {
        new("DA_Persistence_OutpostFurnitureRecipe_WeaponDisplay_01_B", "/Game/Pioneer/Items/Outpost/FurnitureRecipes/WeaponDisplay_01_B/DA_Persistence_OutpostFurnitureRecipe_WeaponDisplay_01_B", "Online.Item.Recipes.OutpostFurniture.WeaponDisplay_01_B", -264043335),
        new("DA_Persistence_OutpostFurnitureRecipe_WeaponDisplay_01_C", "/Game/Pioneer/Items/Outpost/FurnitureRecipes/WeaponDisplay_01_C/DA_Persistence_OutpostFurnitureRecipe_WeaponDisplay_01_C", "Online.Item.Recipes.OutpostFurniture.WeaponDisplay_01_C", 1758552349),
        new("DA_Persistence_OutpostFurnitureRecipe_WeatherMonitor_01_Chair", "/Game/Pioneer/Items/Outpost/FurnitureRecipes/WeatherMonitor_01_Chair/DA_Persistence_OutpostFurnitureRecipe_WeatherMonitor_01_Chair", "Online.Item.Recipes.OutpostFurniture.WeatherMonitor_01_Chair", 60246639),
        new("DA_Persistence_OutpostFurnitureRecipe_WeatherMonitor_01_Table", "/Game/Pioneer/Items/Outpost/FurnitureRecipes/WeatherMonitor_01_Table/DA_Persistence_OutpostFurnitureRecipe_WeatherMonitor_01_Table", "Online.Item.Recipes.OutpostFurniture.WeatherMonitor_01_Table", 504267914),
        new("DA_Persistence_OutpostFurnitureRecipe_Wrh_Chair_01_A", "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Wrh_Chair_01_A/DA_Persistence_OutpostFurnitureRecipe_Wrh_Chair_01_A", "Online.Item.Recipes.OutpostFurniture.Wrh_Chair_01_A", 2014440646),
        new("DA_Persistence_OutpostFurnitureRecipe_Wrh_Drawers_01_A", "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Wrh_Drawers_01_A/DA_Persistence_OutpostFurnitureRecipe_Wrh_Drawers_01_A", "Online.Item.Recipes.OutpostFurniture.Wrh_Drawers_01_A", 759834985),
        new("DA_OI_Mannequin_BackpackAttachment_None_Persistence", "/Game/Pioneer/Items/Outpost/Mannequin/Skins/DA_OI_Mannequin_BackpackAttachment_None_Persistence", "Online.Item.OutpostMannequin.BackpackAttachment_None", 1979093470),
        new("DA_OI_Mannequin_BackpackCharm_None_Persistence", "/Game/Pioneer/Items/Outpost/Mannequin/Skins/DA_OI_Mannequin_BackpackCharm_None_Persistence", "Online.Item.OutpostMannequin.BackpackCharm_None", -1285979868),
        new("DA_OI_Mannequin_BackpackContainer_None_Persistence", "/Game/Pioneer/Items/Outpost/Mannequin/Skins/DA_OI_Mannequin_BackpackContainer_None_Persistence", "Online.Item.OutpostMannequin.BackpackContainer_None", 357183506),
        new("DA_OI_Mannequin_Outfit_None_Persistence", "/Game/Pioneer/Items/Outpost/Mannequin/Skins/DA_OI_Mannequin_Outfit_None_Persistence", "Online.Item.OutpostMannequin.Outfit_None", -104229755),
        new("DA_OI_Mannequin_BackpackAttachment_Persistence", "/Game/Pioneer/Items/Outpost/Mannequin/Slots/DA_OI_Mannequin_BackpackAttachment_Persistence", "Online.Item.OutpostMannequin.BackpackAttachment", 189341318),
        new("DA_OI_Mannequin_BackpackCharm_Persistence", "/Game/Pioneer/Items/Outpost/Mannequin/Slots/DA_OI_Mannequin_BackpackCharm_Persistence", "Online.Item.OutpostMannequin.BackpackCharm", 1548164039),
    };

    public static IReadOnlyList<ItemsOutpostBatchTwentyOneUiMetadataEntry> UiMetadataEntries { get; } = new ItemsOutpostBatchTwentyOneUiMetadataEntry[]
    {
        new(
            "DA_UIMetaData_OutpostFurnitureRecipe_WeaponDisplay_01_A",
            "/Game/Pioneer/Items/Outpost/FurnitureRecipes/WeaponDisplay_01_A/DA_UIMetaData_OutpostFurnitureRecipe_WeaponDisplay_01_A",
            null,
            "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset",
            -9,
            null,
            new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_Outpost_Furniture_Recipes.ST_Outpost_Furniture_Recipes", "ID_OUTPOST_FURNITURE_RECIPE_WEAPONDISPLAY_01_A", null),
            0,
            new[] { "UI.ItemClassification.Category.Recipe.OutpostFurniture" },
            "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Shared/T_UI_Icon_FurnitureRecipes_01.T_UI_Icon_FurnitureRecipes_01",
            "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Shared/T_UI_Icon_FurnitureRecipes_01.T_UI_Icon_FurnitureRecipes_01"),
        new(
            "DA_UIMetaData_OutpostFurnitureRecipe_WeaponDisplay_01_B",
            "/Game/Pioneer/Items/Outpost/FurnitureRecipes/WeaponDisplay_01_B/DA_UIMetaData_OutpostFurnitureRecipe_WeaponDisplay_01_B",
            null,
            "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset",
            -9,
            null,
            new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_Outpost_Furniture_Recipes.ST_Outpost_Furniture_Recipes", "ID_OUTPOST_FURNITURE_RECIPE_WEAPONDISPLAY_01_B", null),
            0,
            new[] { "UI.ItemClassification.Category.Recipe.OutpostFurniture" },
            "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Shared/T_UI_Icon_FurnitureRecipes_01.T_UI_Icon_FurnitureRecipes_01",
            "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Shared/T_UI_Icon_FurnitureRecipes_01.T_UI_Icon_FurnitureRecipes_01"),
        new(
            "DA_UIMetaData_OutpostFurnitureRecipe_WeaponDisplay_01_C",
            "/Game/Pioneer/Items/Outpost/FurnitureRecipes/WeaponDisplay_01_C/DA_UIMetaData_OutpostFurnitureRecipe_WeaponDisplay_01_C",
            null,
            "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset",
            -9,
            null,
            new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_Outpost_Furniture_Recipes.ST_Outpost_Furniture_Recipes", "ID_OUTPOST_FURNITURE_RECIPE_WEAPONDISPLAY_01_C", null),
            4,
            new[] { "UI.ItemClassification.Category.Recipe.OutpostFurniture" },
            "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Shared/T_UI_Icon_FurnitureRecipes_01.T_UI_Icon_FurnitureRecipes_01",
            "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Shared/T_UI_Icon_FurnitureRecipes_01.T_UI_Icon_FurnitureRecipes_01"),
        new(
            "DA_UIMetaData_OutpostFurnitureRecipe_WeatherMonitor_01_Chair",
            "/Game/Pioneer/Items/Outpost/FurnitureRecipes/WeatherMonitor_01_Chair/DA_UIMetaData_OutpostFurnitureRecipe_WeatherMonitor_01_Chair",
            null,
            "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset",
            -9,
            null,
            new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_Outpost_Furniture_Recipes.ST_Outpost_Furniture_Recipes", "ID_OUTPOST_FURNITURE_RECIPE_WEATHERMONITOR_01_CHAIR", null),
            1,
            new[] { "UI.ItemClassification.Category.Recipe.OutpostFurniture" },
            "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Shared/T_UI_Icon_FurnitureRecipes_01.T_UI_Icon_FurnitureRecipes_01",
            "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Shared/T_UI_Icon_FurnitureRecipes_01.T_UI_Icon_FurnitureRecipes_01"),
        new(
            "DA_UIMetaData_OutpostFurnitureRecipe_WeatherMonitor_01_Table",
            "/Game/Pioneer/Items/Outpost/FurnitureRecipes/WeatherMonitor_01_Table/DA_UIMetaData_OutpostFurnitureRecipe_WeatherMonitor_01_Table",
            null,
            "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset",
            -9,
            null,
            new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_Outpost_Furniture_Recipes.ST_Outpost_Furniture_Recipes", "ID_OUTPOST_FURNITURE_RECIPE_WEATHERMONITOR_01_TABLE", null),
            2,
            new[] { "UI.ItemClassification.Category.Recipe.OutpostFurniture" },
            "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Shared/T_UI_Icon_FurnitureRecipes_01.T_UI_Icon_FurnitureRecipes_01",
            "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Shared/T_UI_Icon_FurnitureRecipes_01.T_UI_Icon_FurnitureRecipes_01"),
        new(
            "DA_UIMetaData_OutpostFurnitureRecipe_Wrh_Chair_01_A",
            "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Wrh_Chair_01_A/DA_UIMetaData_OutpostFurnitureRecipe_Wrh_Chair_01_A",
            null,
            "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset",
            -9,
            null,
            new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_Outpost_Furniture_Recipes.ST_Outpost_Furniture_Recipes", "ID_OUTPOST_FURNITURE_RECIPE_WRH_CHAIR_01_A", null),
            1,
            new[] { "UI.ItemClassification.Category.Recipe.OutpostFurniture" },
            "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Shared/T_UI_Icon_FurnitureRecipes_01.T_UI_Icon_FurnitureRecipes_01",
            "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Shared/T_UI_Icon_FurnitureRecipes_01.T_UI_Icon_FurnitureRecipes_01"),
        new(
            "DA_UIMetaData_OutpostFurnitureRecipe_Wrh_Drawers_01_A",
            "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Wrh_Drawers_01_A/DA_UIMetaData_OutpostFurnitureRecipe_Wrh_Drawers_01_A",
            null,
            "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset",
            -9,
            null,
            new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_Outpost_Furniture_Recipes.ST_Outpost_Furniture_Recipes", "ID_OUTPOST_FURNITURE_RECIPE_WRH_DRAWERS_01_A", null),
            2,
            new[] { "UI.ItemClassification.Category.Recipe.OutpostFurniture" },
            "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Shared/T_UI_Icon_FurnitureRecipes_01.T_UI_Icon_FurnitureRecipes_01",
            "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Shared/T_UI_Icon_FurnitureRecipes_01.T_UI_Icon_FurnitureRecipes_01"),
    };

    public static IReadOnlyList<ItemsOutpostBatchTwentyOneMannequinEntry> MannequinEntries { get; } = new ItemsOutpostBatchTwentyOneMannequinEntry[]
    {
        new(
            "DA_OI_Mannequin_BackpackAttachment_None",
            "/Game/Pioneer/Items/Outpost/Mannequin/Skins/DA_OI_Mannequin_BackpackAttachment_None",
            "ScriptImport:2c88cc9988f4c967",
            -7,
            null,
            2,
            null,
            null,
            null,
            new[] { "Character.ItemType.Skin", "Character.Archetype.Mannequin", "Character.Slot.BackpackAttachment", "Character.Skin.None", "Online.Release.Base" }),
        new(
            "DA_OI_Mannequin_BackpackCharm_None",
            "/Game/Pioneer/Items/Outpost/Mannequin/Skins/DA_OI_Mannequin_BackpackCharm_None",
            "ScriptImport:2c88cc9988f4c967",
            -7,
            null,
            2,
            null,
            null,
            null,
            new[] { "Character.ItemType.Skin", "Character.Archetype.Mannequin", "Character.Slot.BackpackCharm", "Character.Skin.None", "Online.Release.Base" }),
        new(
            "DA_OI_Mannequin_BackpackContainer_None",
            "/Game/Pioneer/Items/Outpost/Mannequin/Skins/DA_OI_Mannequin_BackpackContainer_None",
            "ScriptImport:2c88cc9988f4c967",
            -7,
            null,
            2,
            null,
            null,
            null,
            new[] { "Character.ItemType.Skin", "Character.Archetype.Mannequin", "Character.Slot.BackpackContainer", "Character.Skin.None", "Online.Release.Base" }),
        new(
            "DA_OI_Mannequin_Outfit_None",
            "/Game/Pioneer/Items/Outpost/Mannequin/Skins/DA_OI_Mannequin_Outfit_None",
            "ScriptImport:2c88cc9988f4c967",
            -7,
            null,
            2,
            null,
            null,
            null,
            new[] { "Character.ItemType.Skin", "Character.Archetype.Mannequin", "Character.Slot.Outfit", "Character.Skin.None", "Online.Release.Base" }),
        new(
            "DA_OI_Mannequin_BackpackAttachment",
            "/Game/Pioneer/Items/Outpost/Mannequin/Slots/DA_OI_Mannequin_BackpackAttachment",
            "ScriptImport:1fe682d017d7e269",
            -7,
            null,
            2,
            "slot_backpackattachment",
            new(new[] { "Character.ItemType.Skin", "Character.Slot.BackpackAttachment", "Character.Archetype.Character_01", "Character.Archetype.Mannequin" }, new[] { 0, 1, 5, 2, 2, 2, 0, 1, 1, 2, 2, 3 }),
            new(new[] { "Character.ItemType.Skin", "Character.Archetype.Mannequin", "Character.Slot.BackpackAttachment", "Character.Skin.None" }, new[] { 0, 1, 2, 4, 0, 1, 2, 3 }),
            new[] { "Character.Archetype.Mannequin", "Character.ItemType.Slot", "Character.Slot.BackpackAttachment", "Online.Release.Base" }),
        new(
            "DA_OI_Mannequin_BackpackCharm",
            "/Game/Pioneer/Items/Outpost/Mannequin/Slots/DA_OI_Mannequin_BackpackCharm",
            "ScriptImport:1fe682d017d7e269",
            -7,
            null,
            2,
            "slot_backpackcharm",
            new(new[] { "Character.ItemType.Skin", "Character.Slot.BackpackCharm", "Character.Archetype.Character_01", "Character.Archetype.Mannequin" }, new[] { 0, 1, 5, 2, 2, 2, 0, 1, 1, 2, 2, 3 }),
            new(new[] { "Character.ItemType.Skin", "Character.Archetype.Mannequin", "Character.Slot.BackpackCharm", "Character.Skin.None" }, new[] { 0, 1, 2, 4, 0, 1, 2, 3 }),
            new[] { "Character.Archetype.Mannequin", "Character.ItemType.Slot", "Character.Slot.BackpackCharm", "Online.Release.Base" }),
    };
}
