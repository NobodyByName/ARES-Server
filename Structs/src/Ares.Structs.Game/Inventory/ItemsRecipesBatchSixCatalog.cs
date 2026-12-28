using System.Collections.Immutable;

namespace Ares.Structs.Game.Inventory;

/// <summary>
/// Verified cooked properties for a <c>DA_Persistence_Recipe_*</c> asset in items recipes batch 6.
/// </summary>
public sealed record ItemsRecipesBatch6PersistenceDefinition(
    string Name,
    string DataAssetPackage,
    string IdentifierTag,
    int AssetId);

/// <summary>
/// Verified cooked properties for a <c>DA_UIMetaData_Recipe_*</c> asset in items recipes batch 6.
/// Undecoded outer <c>UIMetaDataAsset</c> exports, unresolved <c>PersistenceDataAsset</c> imports,
/// and absent description/source/quality fields remain explicitly <c>null</c>.
/// </summary>
public sealed record ItemsRecipesBatch6UiMetaDataDefinition(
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
/// Items recipes definitions (batch 6, 25 packages / 36 exports: 25 <c>complete</c>, 11 undecoded
/// outer <c>/Script/EmbarkUI.UIMetaDataAsset</c> exports left <c>null</c>) extracted from cooked
/// Arc Raiders 2.3.0 (UE 5.7.4, CL1438640) assets under <c>/Game/Pioneer/Items/Recipes/</c>.
/// </summary>
public static class ItemsRecipesBatchSixCatalog
{
    /// <summary>All 14 <c>DA_Persistence_Recipe_*</c> definitions in items recipes batch 6.</summary>
    public static ImmutableArray<ItemsRecipesBatch6PersistenceDefinition> PersistenceEntries { get; } =
    [
        new(
            Name: "DA_Persistence_Recipe_Recipe_ExtendedBarrel",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/Recipe_ExtendedBarrel/DA_Persistence_Recipe_Recipe_ExtendedBarrel",
            IdentifierTag: "Online.Item.Recipe.Recipe_ExtendedBarrel",
            AssetId: 1934437826),
        new(
            Name: "DA_Persistence_Recipe_Recipe_ExtendedHeavyMag_02",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/Recipe_ExtendedHeavyMag_02/DA_Persistence_Recipe_Recipe_ExtendedHeavyMag_02",
            IdentifierTag: "Online.Item.Recipe.Recipe_ExtendedHeavyMag_02",
            AssetId: -69006235),
        new(
            Name: "DA_Persistence_Recipe_Recipe_ExtendedHeavyMag_03",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/Recipe_ExtendedHeavyMag_03/DA_Persistence_Recipe_Recipe_ExtendedHeavyMag_03",
            IdentifierTag: "Online.Item.Recipe.Recipe_ExtendedHeavyMag_03",
            AssetId: 894299300),
        new(
            Name: "DA_Persistence_Recipe_Recipe_ExtendedLightMag_02",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/Recipe_ExtendedLightMag_02/DA_Persistence_Recipe_Recipe_ExtendedLightMag_02",
            IdentifierTag: "Online.Item.Recipe.Recipe_ExtendedLightMag_02",
            AssetId: -857337823),
        new(
            Name: "DA_Persistence_Recipe_Recipe_ExtendedLightMag_03",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/Recipe_ExtendedLightMag_03/DA_Persistence_Recipe_Recipe_ExtendedLightMag_03",
            IdentifierTag: "Online.Item.Recipe.Recipe_ExtendedLightMag_03",
            AssetId: 459407886),
        new(
            Name: "DA_Persistence_Recipe_Recipe_ExtendedMediumMag_02",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/Recipe_ExtendedMediumMag_02/DA_Persistence_Recipe_Recipe_ExtendedMediumMag_02",
            IdentifierTag: "Online.Item.Recipe.Recipe_ExtendedMediumMag_02",
            AssetId: -1202416011),
        new(
            Name: "DA_Persistence_Recipe_Recipe_ExtendedMediumMag_03",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/Recipe_ExtendedMediumMag_03/DA_Persistence_Recipe_Recipe_ExtendedMediumMag_03",
            IdentifierTag: "Online.Item.Recipe.Recipe_ExtendedMediumMag_03",
            AssetId: 75778531),
        new(
            Name: "DA_Persistence_Recipe_Recipe_ExtendedShotgunMag_02",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/Recipe_ExtendedShotgunMag_02/DA_Persistence_Recipe_Recipe_ExtendedShotgunMag_02",
            IdentifierTag: "Online.Item.Recipe.Recipe_ExtendedShotgunMag_02",
            AssetId: -255420364),
        new(
            Name: "DA_Persistence_Recipe_Recipe_ExtendedShotgunMag_03",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/Recipe_ExtendedShotgunMag_03/DA_Persistence_Recipe_Recipe_ExtendedShotgunMag_03",
            IdentifierTag: "Online.Item.Recipe.Recipe_ExtendedShotgunMag_03",
            AssetId: -2118305709),
        new(
            Name: "DA_Persistence_Recipe_Recipe_FlareTrap",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/Recipe_FlareTrap/DA_Persistence_Recipe_Recipe_FlareTrap",
            IdentifierTag: "Online.Item.Recipe.Recipe_FlareTrap",
            AssetId: -794870135),
        new(
            Name: "DA_Persistence_Recipe_Recipe_GasGrenade",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/Recipe_GasGrenade/DA_Persistence_Recipe_Recipe_GasGrenade",
            IdentifierTag: "Online.Item.Recipe.Recipe_GasGrenade",
            AssetId: 102416282),
        new(
            Name: "DA_Persistence_Recipe_Recipe_HeavyFuzeGrenade",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/Recipe_HeavyFuzeGrenade/DA_Persistence_Recipe_Recipe_HeavyFuzeGrenade",
            IdentifierTag: "Online.Item.Recipe.Recipe_HeavyFuzeGrenade",
            AssetId: 1529738804),
        new(
            Name: "DA_Persistence_Recipe_Recipe_HeavyGunParts",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/Recipe_HeavyGunParts/DA_Persistence_Recipe_Recipe_HeavyGunParts",
            IdentifierTag: "Online.Item.Recipe.Recipe_HeavyGunParts",
            AssetId: 646572303),
        new(
            Name: "DA_Persistence_Recipe_Recipe_HiPowerPistol",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/Recipe_HiPowerPistol/DA_Persistence_Recipe_Recipe_HiPowerPistol",
            IdentifierTag: "Online.Item.Recipe.Recipe_HiPowerPistol",
            AssetId: 1282834879),
    ];

    /// <summary>All 11 <c>DA_UIMetaData_Recipe_*</c> definitions in items recipes batch 6.</summary>
    public static ImmutableArray<ItemsRecipesBatch6UiMetaDataDefinition> UiMetaDataEntries { get; } =
    [
        new(
            Name: "DA_UIMetaData_Recipe_Recipe_Equlizer",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/Recipe_Equlizer/DA_UIMetaData_Recipe_Recipe_Equlizer",
            OuterMetaData: null,
            PersistenceDataAssetPath: null,
            ItemNameNamespace: "/Game/Pioneer/UI/Localization/ST_ItemNames_Recipes.ST_ItemNames_Recipes",
            ItemNameKey: "ID_ITEMNAMES_RECIPES_EQULIZER_RECIPE",
            DescriptionNamespace: null,
            DescriptionKey: null,
            QualityLevel: null,
            DisplayTags: ["UI.ItemClassification.Category.Recipe"],
            IconPath: "/Game/Pioneer/Items/Shared/T_UI_Icon_Recipe.T_UI_Icon_Recipe",
            BigIconPath: "/Game/Pioneer/Items/Shared/T_UI_Icon_Recipe.T_UI_Icon_Recipe"),
        new(
            Name: "DA_UIMetaData_Recipe_Recipe_ExtendedBarrel",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/Recipe_ExtendedBarrel/DA_UIMetaData_Recipe_Recipe_ExtendedBarrel",
            OuterMetaData: null,
            PersistenceDataAssetPath: null,
            ItemNameNamespace: "/Game/Pioneer/UI/Localization/ST_ItemNames_Recipes.ST_ItemNames_Recipes",
            ItemNameKey: "ID_ITEMNAMES_RECIPES_EXTENDEDBARREL_03",
            DescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_Recipes.ST_ItemDescriptions_Recipes",
            DescriptionKey: "ID_ITEMDESCRIPTIONS_RECIPES_EXTENDEDBARREL_03",
            QualityLevel: null,
            DisplayTags: ["UI.ItemClassification.Category.Recipe"],
            IconPath: "/Game/Pioneer/Items/Shared/T_UI_Icon_Recipe.T_UI_Icon_Recipe",
            BigIconPath: "/Game/Pioneer/Items/Shared/T_UI_Icon_Recipe.T_UI_Icon_Recipe"),
        new(
            Name: "DA_UIMetaData_Recipe_Recipe_ExtendedLightMag_02",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/Recipe_ExtendedLightMag_02/DA_UIMetaData_Recipe_Recipe_ExtendedLightMag_02",
            OuterMetaData: null,
            PersistenceDataAssetPath: null,
            ItemNameNamespace: "/Game/Pioneer/UI/Localization/ST_ItemNames_Recipes.ST_ItemNames_Recipes",
            ItemNameKey: "ID_ITEMNAMES_RECIPES_EXTENDED_LIGHT_MAG_II_RECIPE",
            DescriptionNamespace: null,
            DescriptionKey: null,
            QualityLevel: null,
            DisplayTags: ["UI.ItemClassification.Category.Recipe"],
            IconPath: "/Game/Pioneer/Items/Shared/T_UI_Icon_Recipe.T_UI_Icon_Recipe",
            BigIconPath: "/Game/Pioneer/Items/Shared/T_UI_Icon_Recipe.T_UI_Icon_Recipe"),
        new(
            Name: "DA_UIMetaData_Recipe_Recipe_ExtendedLightMag_03",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/Recipe_ExtendedLightMag_03/DA_UIMetaData_Recipe_Recipe_ExtendedLightMag_03",
            OuterMetaData: null,
            PersistenceDataAssetPath: null,
            ItemNameNamespace: "/Game/Pioneer/UI/Localization/ST_ItemNames_Recipes.ST_ItemNames_Recipes",
            ItemNameKey: "ID_ITEMNAMES_RECIPES_EXTENDED_LIGHT_MAG_III_RECIPE",
            DescriptionNamespace: null,
            DescriptionKey: null,
            QualityLevel: null,
            DisplayTags: ["UI.ItemClassification.Category.Recipe"],
            IconPath: "/Game/Pioneer/Items/Shared/T_UI_Icon_Recipe.T_UI_Icon_Recipe",
            BigIconPath: "/Game/Pioneer/Items/Shared/T_UI_Icon_Recipe.T_UI_Icon_Recipe"),
        new(
            Name: "DA_UIMetaData_Recipe_Recipe_ExtendedMediumMag_02",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/Recipe_ExtendedMediumMag_02/DA_UIMetaData_Recipe_Recipe_ExtendedMediumMag_02",
            OuterMetaData: null,
            PersistenceDataAssetPath: null,
            ItemNameNamespace: "/Game/Pioneer/UI/Localization/ST_ItemNames_Recipes.ST_ItemNames_Recipes",
            ItemNameKey: "ID_ITEMNAMES_RECIPES_EXTENDED_MEDIUM_MAG_II_RECIPE",
            DescriptionNamespace: null,
            DescriptionKey: null,
            QualityLevel: null,
            DisplayTags: ["UI.ItemClassification.Category.Recipe"],
            IconPath: "/Game/Pioneer/Items/Shared/T_UI_Icon_Recipe.T_UI_Icon_Recipe",
            BigIconPath: "/Game/Pioneer/Items/Shared/T_UI_Icon_Recipe.T_UI_Icon_Recipe"),
        new(
            Name: "DA_UIMetaData_Recipe_Recipe_ExtendedMediumMag_03",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/Recipe_ExtendedMediumMag_03/DA_UIMetaData_Recipe_Recipe_ExtendedMediumMag_03",
            OuterMetaData: null,
            PersistenceDataAssetPath: null,
            ItemNameNamespace: "/Game/Pioneer/UI/Localization/ST_ItemNames_Recipes.ST_ItemNames_Recipes",
            ItemNameKey: "ID_ITEMNAMES_RECIPES_EXTENDED_MEDIUM_MAG_III_RECIPE",
            DescriptionNamespace: null,
            DescriptionKey: null,
            QualityLevel: null,
            DisplayTags: ["UI.ItemClassification.Category.Recipe"],
            IconPath: "/Game/Pioneer/Items/Shared/T_UI_Icon_Recipe.T_UI_Icon_Recipe",
            BigIconPath: "/Game/Pioneer/Items/Shared/T_UI_Icon_Recipe.T_UI_Icon_Recipe"),
        new(
            Name: "DA_UIMetaData_Recipe_Recipe_ExtendedShotgunMag_02",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/Recipe_ExtendedShotgunMag_02/DA_UIMetaData_Recipe_Recipe_ExtendedShotgunMag_02",
            OuterMetaData: null,
            PersistenceDataAssetPath: null,
            ItemNameNamespace: "/Game/Pioneer/UI/Localization/ST_ItemNames_Recipes.ST_ItemNames_Recipes",
            ItemNameKey: "ID_ITEMNAMES_RECIPES_EXTENDED_SHOTGUN_MAG_II_RECIPE",
            DescriptionNamespace: null,
            DescriptionKey: null,
            QualityLevel: null,
            DisplayTags: ["UI.ItemClassification.Category.Recipe"],
            IconPath: "/Game/Pioneer/Items/Shared/T_UI_Icon_Recipe.T_UI_Icon_Recipe",
            BigIconPath: "/Game/Pioneer/Items/Shared/T_UI_Icon_Recipe.T_UI_Icon_Recipe"),
        new(
            Name: "DA_UIMetaData_Recipe_Recipe_ExtendedShotgunMag_03",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/Recipe_ExtendedShotgunMag_03/DA_UIMetaData_Recipe_Recipe_ExtendedShotgunMag_03",
            OuterMetaData: null,
            PersistenceDataAssetPath: null,
            ItemNameNamespace: "/Game/Pioneer/UI/Localization/ST_ItemNames_Recipes.ST_ItemNames_Recipes",
            ItemNameKey: "ID_ITEMNAME_RECIPE_EXTENDEDSHOTGUNMAG_03",
            DescriptionNamespace: null,
            DescriptionKey: null,
            QualityLevel: null,
            DisplayTags: ["UI.ItemClassification.Category.Recipe"],
            IconPath: "/Game/Pioneer/Items/Shared/T_UI_Icon_Recipe.T_UI_Icon_Recipe",
            BigIconPath: "/Game/Pioneer/Items/Shared/T_UI_Icon_Recipe.T_UI_Icon_Recipe"),
        new(
            Name: "DA_UIMetaData_Recipe_Recipe_FlareTrap",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/Recipe_FlareTrap/DA_UIMetaData_Recipe_Recipe_FlareTrap",
            OuterMetaData: null,
            PersistenceDataAssetPath: null,
            ItemNameNamespace: "/Game/Pioneer/UI/Localization/ST_ItemNames_Recipes.ST_ItemNames_Recipes",
            ItemNameKey: "ID_ITEMNAMES_RECIPES_FLARE_TRAP_RECIPE",
            DescriptionNamespace: null,
            DescriptionKey: null,
            QualityLevel: null,
            DisplayTags: ["UI.ItemClassification.Category.Recipe"],
            IconPath: "/Game/Pioneer/Items/Shared/T_UI_Icon_Recipe.T_UI_Icon_Recipe",
            BigIconPath: "/Game/Pioneer/Items/Shared/T_UI_Icon_Recipe.T_UI_Icon_Recipe"),
        new(
            Name: "DA_UIMetaData_Recipe_Recipe_HeavyGunParts",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/Recipe_HeavyGunParts/DA_UIMetaData_Recipe_Recipe_HeavyGunParts",
            OuterMetaData: null,
            PersistenceDataAssetPath: null,
            ItemNameNamespace: "/Game/Pioneer/UI/Localization/ST_ItemNames_Recipes.ST_ItemNames_Recipes",
            ItemNameKey: "ID_ITEMNAMES_RECIPES_HEAVY_GUN_PARTS_RECIPE",
            DescriptionNamespace: null,
            DescriptionKey: null,
            QualityLevel: null,
            DisplayTags: ["UI.ItemClassification.Category.Recipe"],
            IconPath: "/Game/Pioneer/Items/Shared/T_UI_Icon_Recipe.T_UI_Icon_Recipe",
            BigIconPath: "/Game/Pioneer/Items/Shared/T_UI_Icon_Recipe.T_UI_Icon_Recipe"),
        new(
            Name: "DA_UIMetaData_Recipe_Recipe_HiPowerPistol",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/Recipe_HiPowerPistol/DA_UIMetaData_Recipe_Recipe_HiPowerPistol",
            OuterMetaData: null,
            PersistenceDataAssetPath: null,
            ItemNameNamespace: "/Game/Pioneer/UI/Localization/ST_ItemNames_Recipes.ST_ItemNames_Recipes",
            ItemNameKey: "ID_ITEMNAMES_RECIPES_RECIPE_HIPOWERPISTOL_01",
            DescriptionNamespace: null,
            DescriptionKey: null,
            QualityLevel: null,
            DisplayTags: ["UI.ItemClassification.Category.Recipe"],
            IconPath: "/Game/Pioneer/Items/Shared/T_UI_Icon_Recipe.T_UI_Icon_Recipe",
            BigIconPath: "/Game/Pioneer/Items/Shared/T_UI_Icon_Recipe.T_UI_Icon_Recipe"),
    ];
}
