using System.Collections.Immutable;

namespace Ares.Structs.Game.Inventory;

/// <summary>
/// Verified cooked properties for a <c>DA_Persistence_Recipe_*</c> asset in items recipes batch 5.
/// </summary>
public sealed record ItemsRecipesBatch5PersistenceDefinition(
    string Name,
    string DataAssetPackage,
    string IdentifierTag,
    int AssetId);

/// <summary>
/// Verified cooked properties for a <c>DA_UIMetaData_Recipe_*</c> asset in items recipes batch 5.
/// Undecoded outer <c>UIMetaDataAsset</c> exports, unresolved <c>PersistenceDataAsset</c> imports,
/// and absent description/source/quality fields remain explicitly <c>null</c>.
/// </summary>
public sealed record ItemsRecipesBatch5UiMetaDataDefinition(
    string Name,
    string DataAssetPackage,
    string? OuterMetaData,
    string? PersistenceDataAssetPath,
    string ItemNameNamespace,
    string ItemNameKey,
    string? DescriptionNamespace,
    string? DescriptionKey,
    int? QualityLevel,
    ImmutableArray<string> DisplayTags,
    string IconPath,
    string BigIconPath);

/// <summary>
/// Items recipes definitions (batch 5, 25 packages / 36 exports: 25 <c>complete</c>, 11 undecoded
/// outer <c>/Script/EmbarkUI.UIMetaDataAsset</c> exports left <c>null</c>) extracted from cooked
/// Arc Raiders 2.3.0 (UE 5.7.4, CL1438640) assets under <c>/Game/Pioneer/Items/Recipes/</c>.
/// </summary>
public static class ItemsRecipesBatchFiveCatalog
{
    /// <summary>All 14 <c>DA_Persistence_Recipe_*</c> definitions in items recipes batch 5.</summary>
    public static ImmutableArray<ItemsRecipesBatch5PersistenceDefinition> PersistenceEntries { get; } =
    [
        new(
            Name: "DA_Persistence_Recipe_Recipe_ArmorPatcher",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/Recipe_ArmorPatcher/DA_Persistence_Recipe_Recipe_ArmorPatcher",
            IdentifierTag: "Online.Item.Recipe.Recipe_ArmorPatcher",
            AssetId: 2120959862),
        new(
            Name: "DA_Persistence_Recipe_Recipe_AssaultRifleBurst",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/Recipe_AssaultRifleBurst/DA_Persistence_Recipe_Recipe_AssaultRifleBurst",
            IdentifierTag: "Online.Item.Recipe.Recipe_AssaultRifleBurst",
            AssetId: 483899737),
        new(
            Name: "DA_Persistence_Recipe_Recipe_AssaultRifleLowTier",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/Recipe_AssaultRifleLowTier/DA_Persistence_Recipe_Recipe_AssaultRifleLowTier",
            IdentifierTag: "Online.Item.Recipe.Recipe_AssaultRifleLowTier",
            AssetId: -530397603),
        new(
            Name: "DA_Persistence_Recipe_Recipe_BarricadeKit",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/Recipe_BarricadeKit/DA_Persistence_Recipe_Recipe_BarricadeKit",
            IdentifierTag: "Online.Item.Recipe.Recipe_BarricadeKit",
            AssetId: -75288973),
        new(
            Name: "DA_Persistence_Recipe_Recipe_BlazeGrenade",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/Recipe_BlazeGrenade/DA_Persistence_Recipe_Recipe_BlazeGrenade",
            IdentifierTag: "Online.Item.Recipe.Recipe_BlazeGrenade",
            AssetId: 1299206296),
        new(
            Name: "DA_Persistence_Recipe_Recipe_Bobcat",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/Recipe_Bobcat/DA_Persistence_Recipe_Recipe_Bobcat",
            IdentifierTag: "Online.Item.Recipe.Recipe_Bobcat",
            AssetId: -1260920556),
        new(
            Name: "DA_Persistence_Recipe_Recipe_BoltActionMedium",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/Recipe_BoltActionMedium/DA_Persistence_Recipe_Recipe_BoltActionMedium",
            IdentifierTag: "Online.Item.Recipe.Recipe_BoltActionMedium",
            AssetId: -320739876),
        new(
            Name: "DA_Persistence_Recipe_Recipe_Burletta",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/Recipe_Burletta/DA_Persistence_Recipe_Recipe_Burletta",
            IdentifierTag: "Online.Item.Recipe.Recipe_Burletta",
            AssetId: 2023489275),
        new(
            Name: "DA_Persistence_Recipe_CombatAugmentT3ReloaderRecipe",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/Recipe_CombatAugmentT3ReloaderRecipe/DA_Persistence_Recipe_CombatAugmentT3ReloaderRecipe",
            IdentifierTag: "Online.Item.Recipe.CombatAugmentT3Reloader",
            AssetId: 275983354),
        new(
            Name: "DA_Persistence_Recipe_Recipe_Compensator_02",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/Recipe_Compensator_02/DA_Persistence_Recipe_Recipe_Compensator_02",
            IdentifierTag: "Online.Item.Recipe.Recipe_Compensator_02",
            AssetId: -1783980284),
        new(
            Name: "DA_Persistence_Recipe_Recipe_Compensator_03",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/Recipe_Compensator_03/DA_Persistence_Recipe_Recipe_Compensator_03",
            IdentifierTag: "Online.Item.Recipe.Recipe_Compensator_03",
            AssetId: -208510453),
        new(
            Name: "DA_Persistence_Recipe_Recipe_Defib",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/Recipe_Defib/DA_Persistence_Recipe_Recipe_Defib",
            IdentifierTag: "Online.Item.Recipe.Recipe_Defib",
            AssetId: -1234113868),
        new(
            Name: "DA_Persistence_Recipe_Recipe_DoorBlocker",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/Recipe_DoorBlocker/DA_Persistence_Recipe_Recipe_DoorBlocker",
            IdentifierTag: "Online.Item.Recipe.Recipe_DoorBlocker",
            AssetId: -1271743807),
        new(
            Name: "DA_Persistence_Recipe_Recipe_Equlizer",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/Recipe_Equlizer/DA_Persistence_Recipe_Recipe_Equlizer",
            IdentifierTag: "Online.Item.Recipe.Recipe_Equlizer",
            AssetId: 2060851155),
    ];

    /// <summary>All 11 <c>DA_UIMetaData_Recipe_*</c> definitions in items recipes batch 5.</summary>
    public static ImmutableArray<ItemsRecipesBatch5UiMetaDataDefinition> UiMetaDataEntries { get; } =
    [
        new(
            Name: "DA_UIMetaData_Recipe_Recipe_AssaultRifleBurst",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/Recipe_AssaultRifleBurst/DA_UIMetaData_Recipe_Recipe_AssaultRifleBurst",
            OuterMetaData: null,
            PersistenceDataAssetPath: null,
            ItemNameNamespace: "/Game/Pioneer/UI/Localization/ST_ItemNames_Recipes.ST_ItemNames_Recipes",
            ItemNameKey: "ID_ITEMNAMES_RECIPES_RECIPE_ASSAULTRIFLEBURST_01",
            DescriptionNamespace: null,
            DescriptionKey: null,
            QualityLevel: null,
            DisplayTags: ["UI.ItemClassification.Category.Recipe"],
            IconPath: "/Game/Pioneer/Items/Shared/T_UI_Icon_Recipe.T_UI_Icon_Recipe",
            BigIconPath: "/Game/Pioneer/Items/Shared/T_UI_Icon_Recipe.T_UI_Icon_Recipe"),
        new(
            Name: "DA_UIMetaData_Recipe_Recipe_AssaultRifleLowTier",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/Recipe_AssaultRifleLowTier/DA_UIMetaData_Recipe_Recipe_AssaultRifleLowTier",
            OuterMetaData: null,
            PersistenceDataAssetPath: null,
            ItemNameNamespace: "/Game/Pioneer/UI/Localization/ST_ItemNames_Recipes.ST_ItemNames_Recipes",
            ItemNameKey: "ID_ITEMNAMES_RECIPES_RECIPE_ASSAULTRIFLELOWTIER_01",
            DescriptionNamespace: null,
            DescriptionKey: null,
            QualityLevel: null,
            DisplayTags: ["UI.ItemClassification.Category.Recipe"],
            IconPath: "/Game/Pioneer/Items/Shared/T_UI_Icon_Recipe.T_UI_Icon_Recipe",
            BigIconPath: "/Game/Pioneer/Items/Shared/T_UI_Icon_Recipe.T_UI_Icon_Recipe"),
        new(
            Name: "DA_UIMetaData_Recipe_Recipe_BarricadeKit",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/Recipe_BarricadeKit/DA_UIMetaData_Recipe_Recipe_BarricadeKit",
            OuterMetaData: null,
            PersistenceDataAssetPath: null,
            ItemNameNamespace: "/Game/Pioneer/UI/Localization/ST_ItemNames_Recipes.ST_ItemNames_Recipes",
            ItemNameKey: "ID_ITEMNAMES_RECIPES_BARRICADE_KIT_RECIPE",
            DescriptionNamespace: null,
            DescriptionKey: null,
            QualityLevel: null,
            DisplayTags: ["UI.ItemClassification.Category.Recipe"],
            IconPath: "/Game/Pioneer/Items/Shared/T_UI_Icon_Recipe.T_UI_Icon_Recipe",
            BigIconPath: "/Game/Pioneer/Items/Shared/T_UI_Icon_Recipe.T_UI_Icon_Recipe"),
        new(
            Name: "DA_UIMetaData_Recipe_Recipe_BlazeGrenade",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/Recipe_BlazeGrenade/DA_UIMetaData_Recipe_Recipe_BlazeGrenade",
            OuterMetaData: null,
            PersistenceDataAssetPath: null,
            ItemNameNamespace: "/Game/Pioneer/UI/Localization/ST_ItemNames_Recipes.ST_ItemNames_Recipes",
            ItemNameKey: "ID_ITEMNAMES_RECIPES_BLAZE_GRENADE_RECIPE",
            DescriptionNamespace: null,
            DescriptionKey: null,
            QualityLevel: null,
            DisplayTags: ["UI.ItemClassification.Category.Recipe"],
            IconPath: "/Game/Pioneer/Items/Shared/T_UI_Icon_Recipe.T_UI_Icon_Recipe",
            BigIconPath: "/Game/Pioneer/Items/Shared/T_UI_Icon_Recipe.T_UI_Icon_Recipe"),
        new(
            Name: "DA_UIMetaData_Recipe_Recipe_Bobcat",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/Recipe_Bobcat/DA_UIMetaData_Recipe_Recipe_Bobcat",
            OuterMetaData: null,
            PersistenceDataAssetPath: null,
            ItemNameNamespace: "/Game/Pioneer/UI/Localization/ST_ItemNames_Recipes.ST_ItemNames_Recipes",
            ItemNameKey: "ID_ITEMNAMES_RECIPES_BOBCAT_RECIPE",
            DescriptionNamespace: null,
            DescriptionKey: null,
            QualityLevel: null,
            DisplayTags: ["UI.ItemClassification.Category.Recipe"],
            IconPath: "/Game/Pioneer/Items/Shared/T_UI_Icon_Recipe.T_UI_Icon_Recipe",
            BigIconPath: "/Game/Pioneer/Items/Shared/T_UI_Icon_Recipe.T_UI_Icon_Recipe"),
        new(
            Name: "DA_UIMetaData_Recipe_Recipe_BoltActionMedium",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/Recipe_BoltActionMedium/DA_UIMetaData_Recipe_Recipe_BoltActionMedium",
            OuterMetaData: null,
            PersistenceDataAssetPath: null,
            ItemNameNamespace: "/Game/Pioneer/UI/Localization/ST_ItemNames_Recipes.ST_ItemNames_Recipes",
            ItemNameKey: "ID_ITEMNAMES_RECIPES_RECIPE_BOLTACTIONMEDIUM_01",
            DescriptionNamespace: null,
            DescriptionKey: null,
            QualityLevel: null,
            DisplayTags: ["UI.ItemClassification.Category.Recipe"],
            IconPath: "/Game/Pioneer/Items/Shared/T_UI_Icon_Recipe.T_UI_Icon_Recipe",
            BigIconPath: "/Game/Pioneer/Items/Shared/T_UI_Icon_Recipe.T_UI_Icon_Recipe"),
        new(
            Name: "DA_UIMetaData_Recipe_Recipe_Burletta",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/Recipe_Burletta/DA_UIMetaData_Recipe_Recipe_Burletta",
            OuterMetaData: null,
            PersistenceDataAssetPath: null,
            ItemNameNamespace: "/Game/Pioneer/UI/Localization/ST_ItemNames_Recipes.ST_ItemNames_Recipes",
            ItemNameKey: "ID_ITEMNAMES_RECIPES_BURLETTA_RECIPE",
            DescriptionNamespace: null,
            DescriptionKey: null,
            QualityLevel: null,
            DisplayTags: ["UI.ItemClassification.Category.Recipe"],
            IconPath: "/Game/Pioneer/Items/Shared/T_UI_Icon_Recipe.T_UI_Icon_Recipe",
            BigIconPath: "/Game/Pioneer/Items/Shared/T_UI_Icon_Recipe.T_UI_Icon_Recipe"),
        new(
            Name: "DA_UIMetaData_Recipe_Recipe_Compensator_02",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/Recipe_Compensator_02/DA_UIMetaData_Recipe_Recipe_Compensator_02",
            OuterMetaData: null,
            PersistenceDataAssetPath: null,
            ItemNameNamespace: "/Game/Pioneer/UI/Localization/ST_ItemNames_Recipes.ST_ItemNames_Recipes",
            ItemNameKey: "ID_ITEMNAMES_RECIPES_COMPENSATOR_II_RECIPE",
            DescriptionNamespace: null,
            DescriptionKey: null,
            QualityLevel: null,
            DisplayTags: ["UI.ItemClassification.Category.Recipe"],
            IconPath: "/Game/Pioneer/Items/Shared/T_UI_Icon_Recipe.T_UI_Icon_Recipe",
            BigIconPath: "/Game/Pioneer/Items/Shared/T_UI_Icon_Recipe.T_UI_Icon_Recipe"),
        new(
            Name: "DA_UIMetaData_Recipe_Recipe_Compensator_03",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/Recipe_Compensator_03/DA_UIMetaData_Recipe_Recipe_Compensator_03",
            OuterMetaData: null,
            PersistenceDataAssetPath: null,
            ItemNameNamespace: "/Game/Pioneer/UI/Localization/ST_ItemNames_Recipes.ST_ItemNames_Recipes",
            ItemNameKey: "ID_ITEMNAMES_RECIPES_COMPENSATOR_III_RECIPE",
            DescriptionNamespace: null,
            DescriptionKey: null,
            QualityLevel: null,
            DisplayTags: ["UI.ItemClassification.Category.Recipe"],
            IconPath: "/Game/Pioneer/Items/Shared/T_UI_Icon_Recipe.T_UI_Icon_Recipe",
            BigIconPath: "/Game/Pioneer/Items/Shared/T_UI_Icon_Recipe.T_UI_Icon_Recipe"),
        new(
            Name: "DA_UIMetaData_Recipe_Recipe_Defib",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/Recipe_Defib/DA_UIMetaData_Recipe_Recipe_Defib",
            OuterMetaData: null,
            PersistenceDataAssetPath: null,
            ItemNameNamespace: "/Game/Pioneer/UI/Localization/ST_ItemNames_Recipes.ST_ItemNames_Recipes",
            ItemNameKey: "ID_ITEMNAMES_RECIPES_DEFIBRILLATOR_RECIPE",
            DescriptionNamespace: null,
            DescriptionKey: null,
            QualityLevel: null,
            DisplayTags: ["UI.ItemClassification.Category.Recipe"],
            IconPath: "/Game/Pioneer/Items/Shared/T_UI_Icon_Recipe.T_UI_Icon_Recipe",
            BigIconPath: "/Game/Pioneer/Items/Shared/T_UI_Icon_Recipe.T_UI_Icon_Recipe"),
        new(
            Name: "DA_UIMetaData_Recipe_Recipe_DoorBlocker",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/Recipe_DoorBlocker/DA_UIMetaData_Recipe_Recipe_DoorBlocker",
            OuterMetaData: null,
            PersistenceDataAssetPath: null,
            ItemNameNamespace: "/Game/Pioneer/UI/Localization/ST_ItemNames_Recipes.ST_ItemNames_Recipes",
            ItemNameKey: "ID_ITEMNAMES_RECIPES_DOOR_BLOCKER_RECIPE",
            DescriptionNamespace: null,
            DescriptionKey: null,
            QualityLevel: null,
            DisplayTags: ["UI.ItemClassification.Category.Recipe"],
            IconPath: "/Game/Pioneer/Items/Shared/T_UI_Icon_Recipe.T_UI_Icon_Recipe",
            BigIconPath: "/Game/Pioneer/Items/Shared/T_UI_Icon_Recipe.T_UI_Icon_Recipe"),
    ];
}
