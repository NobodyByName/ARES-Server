using System.Collections.Immutable;

namespace Ares.Structs.Game.Inventory;

/// <summary>
/// Verified cooked properties for a <c>DA_Persistence_Recipe_*</c> asset in items recipes batch 8.
/// </summary>
public sealed record ItemsRecipesBatch8PersistenceDefinition(
    string Name,
    string DataAssetPackage,
    string IdentifierTag,
    int AssetId);

/// <summary>
/// Verified cooked properties for a <c>DA_UIMetaData_Recipe_*</c> asset in items recipes batch 8.
/// Undecoded outer <c>UIMetaDataAsset</c> exports, unresolved <c>PersistenceDataAsset</c> imports,
/// and absent description/source/quality/recipe reference fields remain explicitly <c>null</c>.
/// </summary>
public sealed record ItemsRecipesBatch8UiMetaDataDefinition(
    string Name,
    string DataAssetPackage,
    string? OuterMetaData,
    string? PersistenceDataAssetPath,
    string ItemNameNamespace,
    string ItemNameKey,
    string? DescriptionNamespace,
    string? DescriptionKey,
    int? QualityLevel,
    string? RecipeReference,
    ImmutableArray<string> DisplayTags,
    string IconPath,
    string BigIconPath);

/// <summary>
/// Items recipes definitions (batch 8, 25 packages / 35 exports: 25 <c>complete</c>, 10 undecoded
/// outer <c>/Script/EmbarkUI.UIMetaDataAsset</c> exports left <c>null</c>) extracted from cooked
/// Arc Raiders 2.3.0 (UE 5.7.4, CL1438640) assets under <c>/Game/Pioneer/Items/Recipes/</c>.
/// </summary>
public static class ItemsRecipesBatchEightCatalog
{
    /// <summary>All 15 <c>DA_Persistence_Recipe_*</c> definitions in items recipes batch 8.</summary>
    public static ImmutableArray<ItemsRecipesBatch8PersistenceDefinition> PersistenceEntries { get; } =
    [
        new(
            Name: "DA_Persistence_Recipe_Recipe_PaddedStock",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/Recipe_PaddedStock/DA_Persistence_Recipe_Recipe_PaddedStock",
            IdentifierTag: "Online.Item.Recipe.Recipe_PaddedStock",
            AssetId: 542524924),
        new(
            Name: "DA_Persistence_Recipe_Recipe_PhotoelectricCloak",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/Recipe_PhotoelectricCloak/DA_Persistence_Recipe_Recipe_PhotoelectricCloak",
            IdentifierTag: "Online.Item.Recipe.Recipe_PhotoelectricCloak",
            AssetId: -1834228835),
        new(
            Name: "DA_Persistence_Recipe_Recipe_PowerRod",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/Recipe_PowerRod/DA_Persistence_Recipe_Recipe_PowerRod",
            IdentifierTag: "Online.Item.Recipe.Recipe_PowerRod",
            AssetId: 1690638586),
        new(
            Name: "DA_Persistence_Recipe_Recipe_Renegade",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/Recipe_Renegade/DA_Persistence_Recipe_Recipe_Renegade",
            IdentifierTag: "Online.Item.Recipe.Recipe_Renegade",
            AssetId: 1341057162),
        new(
            Name: "DA_Persistence_Recipe_Recipe_ShotgunChoke_02",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/Recipe_ShotgunChoke_02/DA_Persistence_Recipe_Recipe_ShotgunChoke_02",
            IdentifierTag: "Online.Item.Recipe.Recipe_ShotgunChoke_02",
            AssetId: -365598365),
        new(
            Name: "DA_Persistence_Recipe_Recipe_ShotgunChoke_03",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/Recipe_ShotgunChoke_03/DA_Persistence_Recipe_Recipe_ShotgunChoke_03",
            IdentifierTag: "Online.Item.Recipe.Recipe_ShotgunChoke_03",
            AssetId: 1426983925),
        new(
            Name: "DA_Persistence_Recipe_Recipe_ShotgunParts",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/Recipe_ShotgunParts/DA_Persistence_Recipe_Recipe_ShotgunParts",
            IdentifierTag: "Online.Item.Recipe.Recipe_ShotgunParts",
            AssetId: 862832514),
        new(
            Name: "DA_Persistence_Recipe_Recipe_ShotgunSilencer",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/Recipe_ShotgunSilencer/DA_Persistence_Recipe_Recipe_ShotgunSilencer",
            IdentifierTag: "Online.Item.Recipe.Recipe_ShotgunSilencer",
            AssetId: -961903907),
        new(
            Name: "DA_Persistence_Recipe_Recipe_Showstopper",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/Recipe_Showstopper/DA_Persistence_Recipe_Recipe_Showstopper",
            IdentifierTag: "Online.Item.Recipe.Recipe_Showstopper",
            AssetId: -828855343),
        new(
            Name: "DA_Persistence_Recipe_Recipe_Silencer_01",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/Recipe_Silencer_01/DA_Persistence_Recipe_Recipe_Silencer_01",
            IdentifierTag: "Online.Item.Recipe.Recipe_Silencer_01",
            AssetId: 1402108763),
        new(
            Name: "DA_Persistence_Recipe_Recipe_Silencer_02",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/Recipe_Silencer_02/DA_Persistence_Recipe_Recipe_Silencer_02",
            IdentifierTag: "Online.Item.Recipe.Recipe_Silencer_02",
            AssetId: -2067768957),
        new(
            Name: "DA_Persistence_Recipe_Recipe_SnapBlast",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/Recipe_SnapBlast/DA_Persistence_Recipe_Recipe_SnapBlast",
            IdentifierTag: "Online.Item.Recipe.Recipe_SnapBlast",
            AssetId: -1012012790),
        new(
            Name: "DA_Persistence_Recipe_Recipe_SnapHook",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/Recipe_SnapHook/DA_Persistence_Recipe_Recipe_SnapHook",
            IdentifierTag: "Online.Item.Recipe.Recipe_SnapHook",
            AssetId: 2132104320),
        new(
            Name: "DA_Persistence_Recipe_Recipe_StableStock_02",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/Recipe_StableStock_02/DA_Persistence_Recipe_Recipe_StableStock_02",
            IdentifierTag: "Online.Item.Recipe.Recipe_StableStock_02",
            AssetId: 1288425767),
        new(
            Name: "DA_Persistence_Recipe_Recipe_StableStock_03",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/Recipe_StableStock_03/DA_Persistence_Recipe_Recipe_StableStock_03",
            IdentifierTag: "Online.Item.Recipe.Recipe_StableStock_03",
            AssetId: -692617228),
    ];

    /// <summary>All 10 <c>DA_UIMetaData_Recipe_*</c> definitions in items recipes batch 8.</summary>
    public static ImmutableArray<ItemsRecipesBatch8UiMetaDataDefinition> UiMetaDataEntries { get; } =
    [
        new(
            Name: "DA_UIMetaData_Recipe_Recipe_PaddedStock",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/Recipe_PaddedStock/DA_UIMetaData_Recipe_Recipe_PaddedStock",
            OuterMetaData: null,
            PersistenceDataAssetPath: null,
            ItemNameNamespace: "/Game/Pioneer/UI/Localization/ST_ItemNames_Recipes.ST_ItemNames_Recipes",
            ItemNameKey: "ID_ITEMNAMES_RECIPES_PADDED_STOCK_RECIPE",
            DescriptionNamespace: null,
            DescriptionKey: null,
            QualityLevel: null,
            RecipeReference: null,
            DisplayTags: ["UI.ItemClassification.Category.Recipe"],
            IconPath: "/Game/Pioneer/Items/Shared/T_UI_Icon_Recipe.T_UI_Icon_Recipe",
            BigIconPath: "/Game/Pioneer/Items/Shared/T_UI_Icon_Recipe.T_UI_Icon_Recipe"),
        new(
            Name: "DA_UIMetaData_Recipe_Recipe_ShotgunChoke_02",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/Recipe_ShotgunChoke_02/DA_UIMetaData_Recipe_Recipe_ShotgunChoke_02",
            OuterMetaData: null,
            PersistenceDataAssetPath: null,
            ItemNameNamespace: "/Game/Pioneer/UI/Localization/ST_ItemNames_Recipes.ST_ItemNames_Recipes",
            ItemNameKey: "ID_ITEMNAMES_RECIPES_SHOTGUN_CHOKE_II_RECIPE",
            DescriptionNamespace: null,
            DescriptionKey: null,
            QualityLevel: null,
            RecipeReference: null,
            DisplayTags: ["UI.ItemClassification.Category.Recipe"],
            IconPath: "/Game/Pioneer/Items/Shared/T_UI_Icon_Recipe.T_UI_Icon_Recipe",
            BigIconPath: "/Game/Pioneer/Items/Shared/T_UI_Icon_Recipe.T_UI_Icon_Recipe"),
        new(
            Name: "DA_UIMetaData_Recipe_Recipe_ShotgunChoke_03",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/Recipe_ShotgunChoke_03/DA_UIMetaData_Recipe_Recipe_ShotgunChoke_03",
            OuterMetaData: null,
            PersistenceDataAssetPath: null,
            ItemNameNamespace: "/Game/Pioneer/UI/Localization/ST_ItemNames_Recipes.ST_ItemNames_Recipes",
            ItemNameKey: "ID_ITEMNAMES_RECIPES_SHOTGUN_CHOKE_III_RECIPE",
            DescriptionNamespace: null,
            DescriptionKey: null,
            QualityLevel: null,
            RecipeReference: null,
            DisplayTags: ["UI.ItemClassification.Category.Recipe"],
            IconPath: "/Game/Pioneer/Items/Shared/T_UI_Icon_Recipe.T_UI_Icon_Recipe",
            BigIconPath: "/Game/Pioneer/Items/Shared/T_UI_Icon_Recipe.T_UI_Icon_Recipe"),
        new(
            Name: "DA_UIMetaData_Recipe_Recipe_ShotgunSilencer",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/Recipe_ShotgunSilencer/DA_UIMetaData_Recipe_Recipe_ShotgunSilencer",
            OuterMetaData: null,
            PersistenceDataAssetPath: null,
            ItemNameNamespace: "/Game/Pioneer/UI/Localization/ST_ItemNames_Recipes.ST_ItemNames_Recipes",
            ItemNameKey: "ID_ITEMNAMES_RECIPES_SHOTGUN_SILENCER_RECIPE",
            DescriptionNamespace: null,
            DescriptionKey: null,
            QualityLevel: null,
            RecipeReference: null,
            DisplayTags: ["UI.ItemClassification.Category.Recipe"],
            IconPath: "/Game/Pioneer/Items/Shared/T_UI_Icon_Recipe.T_UI_Icon_Recipe",
            BigIconPath: "/Game/Pioneer/Items/Shared/T_UI_Icon_Recipe.T_UI_Icon_Recipe"),
        new(
            Name: "DA_UIMetaData_Recipe_Recipe_Showstopper",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/Recipe_Showstopper/DA_UIMetaData_Recipe_Recipe_Showstopper",
            OuterMetaData: null,
            PersistenceDataAssetPath: null,
            ItemNameNamespace: "/Game/Pioneer/UI/Localization/ST_ItemNames_Recipes.ST_ItemNames_Recipes",
            ItemNameKey: "ID_ITEMNAMES_RECIPES_SHOWSTOPPER_RECIPE",
            DescriptionNamespace: null,
            DescriptionKey: null,
            QualityLevel: null,
            RecipeReference: null,
            DisplayTags: ["UI.ItemClassification.Category.Recipe"],
            IconPath: "/Game/Pioneer/Items/Shared/T_UI_Icon_Recipe.T_UI_Icon_Recipe",
            BigIconPath: "/Game/Pioneer/Items/Shared/T_UI_Icon_Recipe.T_UI_Icon_Recipe"),
        new(
            Name: "DA_UIMetaData_Recipe_Recipe_Silencer_01",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/Recipe_Silencer_01/DA_UIMetaData_Recipe_Recipe_Silencer_01",
            OuterMetaData: null,
            PersistenceDataAssetPath: null,
            ItemNameNamespace: "/Game/Pioneer/UI/Localization/ST_ItemNames_Recipes.ST_ItemNames_Recipes",
            ItemNameKey: "ID_ITEMNAMES_RECIPES_SILENCER_I_RECIPE",
            DescriptionNamespace: null,
            DescriptionKey: null,
            QualityLevel: null,
            RecipeReference: null,
            DisplayTags: ["UI.ItemClassification.Category.Recipe"],
            IconPath: "/Game/Pioneer/Items/Shared/T_UI_Icon_Recipe.T_UI_Icon_Recipe",
            BigIconPath: "/Game/Pioneer/Items/Shared/T_UI_Icon_Recipe.T_UI_Icon_Recipe"),
        new(
            Name: "DA_UIMetaData_Recipe_Recipe_Silencer_02",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/Recipe_Silencer_02/DA_UIMetaData_Recipe_Recipe_Silencer_02",
            OuterMetaData: null,
            PersistenceDataAssetPath: null,
            ItemNameNamespace: "/Game/Pioneer/UI/Localization/ST_ItemNames_Recipes.ST_ItemNames_Recipes",
            ItemNameKey: "ID_ITEMNAMES_RECIPES_SILENCER_II_RECIPE",
            DescriptionNamespace: null,
            DescriptionKey: null,
            QualityLevel: null,
            RecipeReference: null,
            DisplayTags: ["UI.ItemClassification.Category.Recipe"],
            IconPath: "/Game/Pioneer/Items/Shared/T_UI_Icon_Recipe.T_UI_Icon_Recipe",
            BigIconPath: "/Game/Pioneer/Items/Shared/T_UI_Icon_Recipe.T_UI_Icon_Recipe"),
        new(
            Name: "DA_UIMetaData_Recipe_Recipe_SnapHook",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/Recipe_SnapHook/DA_UIMetaData_Recipe_Recipe_SnapHook",
            OuterMetaData: null,
            PersistenceDataAssetPath: null,
            ItemNameNamespace: "/Game/Pioneer/UI/Localization/ST_ItemNames_Recipes.ST_ItemNames_Recipes",
            ItemNameKey: "ID_ITEMNAMES_RECIPES_SNAP_HOOK_RECIPE",
            DescriptionNamespace: null,
            DescriptionKey: null,
            QualityLevel: null,
            RecipeReference: null,
            DisplayTags: ["UI.ItemClassification.Category.Recipe"],
            IconPath: "/Game/Pioneer/Items/Shared/T_UI_Icon_Recipe.T_UI_Icon_Recipe",
            BigIconPath: "/Game/Pioneer/Items/Shared/T_UI_Icon_Recipe.T_UI_Icon_Recipe"),
        new(
            Name: "DA_UIMetaData_Recipe_Recipe_StableStock_02",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/Recipe_StableStock_02/DA_UIMetaData_Recipe_Recipe_StableStock_02",
            OuterMetaData: null,
            PersistenceDataAssetPath: null,
            ItemNameNamespace: "/Game/Pioneer/UI/Localization/ST_ItemNames_Recipes.ST_ItemNames_Recipes",
            ItemNameKey: "ID_ITEMNAMES_RECIPES_STABLE_STOCK_II_RECIPE",
            DescriptionNamespace: null,
            DescriptionKey: null,
            QualityLevel: null,
            RecipeReference: null,
            DisplayTags: ["UI.ItemClassification.Category.Recipe"],
            IconPath: "/Game/Pioneer/Items/Shared/T_UI_Icon_Recipe.T_UI_Icon_Recipe",
            BigIconPath: "/Game/Pioneer/Items/Shared/T_UI_Icon_Recipe.T_UI_Icon_Recipe"),
        new(
            Name: "DA_UIMetaData_Recipe_Recipe_StableStock_03",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/Recipe_StableStock_03/DA_UIMetaData_Recipe_Recipe_StableStock_03",
            OuterMetaData: null,
            PersistenceDataAssetPath: null,
            ItemNameNamespace: "/Game/Pioneer/UI/Localization/ST_ItemNames_Recipes.ST_ItemNames_Recipes",
            ItemNameKey: "ID_ITEMNAMES_RECIPES_STABLE_STOCK_III_RECIPE",
            DescriptionNamespace: null,
            DescriptionKey: null,
            QualityLevel: null,
            RecipeReference: null,
            DisplayTags: ["UI.ItemClassification.Category.Recipe"],
            IconPath: "/Game/Pioneer/Items/Shared/T_UI_Icon_Recipe.T_UI_Icon_Recipe",
            BigIconPath: "/Game/Pioneer/Items/Shared/T_UI_Icon_Recipe.T_UI_Icon_Recipe"),
    ];
}
