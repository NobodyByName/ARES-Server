using System.Collections.Immutable;

namespace Ares.Structs.Game.Inventory;

/// <summary>
/// Verified cooked properties for a <c>DA_Persistence_Recipe_*</c> asset in items recipes batch 7.
/// </summary>
public sealed record ItemsRecipesBatch7PersistenceDefinition(
    string Name,
    string DataAssetPackage,
    string IdentifierTag,
    int AssetId);

/// <summary>
/// Verified cooked properties for a <c>DA_UIMetaData_Recipe_*</c> asset in items recipes batch 7.
/// Undecoded outer <c>UIMetaDataAsset</c> exports, unresolved <c>PersistenceDataAsset</c> imports,
/// and absent description/source/quality fields remain explicitly <c>null</c>.
/// </summary>
public sealed record ItemsRecipesBatch7UiMetaDataDefinition(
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
/// Items recipes definitions (batch 7, 25 packages / 37 exports: 25 <c>complete</c>, 12 undecoded
/// outer <c>/Script/EmbarkUI.UIMetaDataAsset</c> exports left <c>null</c>) extracted from cooked
/// Arc Raiders 2.3.0 (UE 5.7.4, CL1438640) assets under <c>/Game/Pioneer/Items/Recipes/</c>.
/// </summary>
public static class ItemsRecipesBatchSevenCatalog
{
    /// <summary>All 13 <c>DA_Persistence_Recipe_*</c> definitions in items recipes batch 7.</summary>
    public static ImmutableArray<ItemsRecipesBatch7PersistenceDefinition> PersistenceEntries { get; } =
    [
        new(
            Name: "DA_Persistence_Recipe_Recipe_IlToro",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/Recipe_IlToro/DA_Persistence_Recipe_Recipe_IlToro",
            IdentifierTag: "Online.Item.Recipe.Recipe_IlToro",
            AssetId: 464538122),
        new(
            Name: "DA_Persistence_Recipe_Recipe_JoltMine",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/Recipe_JoltMine/DA_Persistence_Recipe_Recipe_JoltMine",
            IdentifierTag: "Online.Item.Recipe.Recipe_JoltMine",
            AssetId: -462994574),
        new(
            Name: "DA_Persistence_Recipe_Recipe_JumpMine",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/Recipe_JumpMine/DA_Persistence_Recipe_Recipe_JumpMine",
            IdentifierTag: "Online.Item.Recipe.Recipe_JumpMine",
            AssetId: 1266735983),
        new(
            Name: "DA_Persistence_Recipe_Recipe_Jupiter",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/Recipe_Jupiter/DA_Persistence_Recipe_Recipe_Jupiter",
            IdentifierTag: "Online.Item.Recipe.Recipe_Jupiter",
            AssetId: -1233893659),
        new(
            Name: "DA_Persistence_Recipe_Recipe_LightGunParts",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/Recipe_LightGunParts/DA_Persistence_Recipe_Recipe_LightGunParts",
            IdentifierTag: "Online.Item.Recipe.Recipe_LightGunParts",
            AssetId: 412920729),
        new(
            Name: "DA_Persistence_Recipe_Recipe_LightweightStock",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/Recipe_LightweightStock/DA_Persistence_Recipe_Recipe_LightweightStock",
            IdentifierTag: "Online.Item.Recipe.Recipe_LightweightStock",
            AssetId: -182223087),
        new(
            Name: "DA_Persistence_Recipe_LootingAugmentT3CustodianRecipe",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/Recipe_LootingAugmentT3CustodianRecipe/DA_Persistence_Recipe_LootingAugmentT3CustodianRecipe",
            IdentifierTag: "Online.Item.Recipe.LootingT3CustodianRecipe",
            AssetId: 920673300),
        new(
            Name: "DA_Persistence_Recipe_Recipe_LureGrenade",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/Recipe_LureGrenade/DA_Persistence_Recipe_Recipe_LureGrenade",
            IdentifierTag: "Online.Item.Recipe.Recipe_LureGrenade",
            AssetId: 266335884),
        new(
            Name: "DA_Persistence_Recipe_Recipe_MediumGunParts",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/Recipe_MediumGunParts/DA_Persistence_Recipe_Recipe_MediumGunParts",
            IdentifierTag: "Online.Item.Recipe.Recipe_MediumGunParts",
            AssetId: -1511047275),
        new(
            Name: "DA_Persistence_Recipe_Recipe_MediumLMG",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/Recipe_MediumLMG/DA_Persistence_Recipe_Recipe_MediumLMG",
            IdentifierTag: "Online.Item.Recipe.Recipe_MediumLMG",
            AssetId: -543601975),
        new(
            Name: "DA_Persistence_Recipe_Recipe_ModComponents",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/Recipe_ModComponents/DA_Persistence_Recipe_Recipe_ModComponents",
            IdentifierTag: "Online.Item.Recipe.Recipe_ModComponents",
            AssetId: -676764366),
        new(
            Name: "DA_Persistence_Recipe_Recipe_MuzzleBrake_02",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/Recipe_MuzzleBrake_02/DA_Persistence_Recipe_Recipe_MuzzleBrake_02",
            IdentifierTag: "Online.Item.Recipe.Recipe_MuzzleBrake_02",
            AssetId: 1876196827),
        new(
            Name: "DA_Persistence_Recipe_Recipe_MuzzleBrake_03",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/Recipe_MuzzleBrake_03/DA_Persistence_Recipe_Recipe_MuzzleBrake_03",
            IdentifierTag: "Online.Item.Recipe.Recipe_MuzzleBrake_03",
            AssetId: -1697595116),
    ];

    /// <summary>All 12 <c>DA_UIMetaData_Recipe_*</c> definitions in items recipes batch 7.</summary>
    public static ImmutableArray<ItemsRecipesBatch7UiMetaDataDefinition> UiMetaDataEntries { get; } =
    [
        new(
            Name: "DA_UIMetaData_Recipe_Recipe_IlToro",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/Recipe_IlToro/DA_UIMetaData_Recipe_Recipe_IlToro",
            OuterMetaData: null,
            PersistenceDataAssetPath: null,
            ItemNameNamespace: "/Game/Pioneer/UI/Localization/ST_ItemNames_Recipes.ST_ItemNames_Recipes",
            ItemNameKey: "ID_ITEMNAMES_RECIPES_IL_TORO_RECIPE",
            DescriptionNamespace: null,
            DescriptionKey: null,
            QualityLevel: null,
            DisplayTags: ["UI.ItemClassification.Category.Recipe"],
            IconPath: "/Game/Pioneer/Items/Shared/T_UI_Icon_Recipe.T_UI_Icon_Recipe",
            BigIconPath: "/Game/Pioneer/Items/Shared/T_UI_Icon_Recipe.T_UI_Icon_Recipe"),
        new(
            Name: "DA_UIMetaData_Recipe_Recipe_JoltMine",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/Recipe_JoltMine/DA_UIMetaData_Recipe_Recipe_JoltMine",
            OuterMetaData: null,
            PersistenceDataAssetPath: null,
            ItemNameNamespace: "/Game/Pioneer/UI/Localization/ST_ItemNames_Recipes.ST_ItemNames_Recipes",
            ItemNameKey: "ID_ITEMNAMES_RECIPES_JOLT_MINE_RECIPE",
            DescriptionNamespace: null,
            DescriptionKey: null,
            QualityLevel: null,
            DisplayTags: ["UI.ItemClassification.Category.Recipe"],
            IconPath: "/Game/Pioneer/Items/Shared/T_UI_Icon_Recipe.T_UI_Icon_Recipe",
            BigIconPath: "/Game/Pioneer/Items/Shared/T_UI_Icon_Recipe.T_UI_Icon_Recipe"),
        new(
            Name: "DA_UIMetaData_Recipe_Recipe_JumpMine",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/Recipe_JumpMine/DA_UIMetaData_Recipe_Recipe_JumpMine",
            OuterMetaData: null,
            PersistenceDataAssetPath: null,
            ItemNameNamespace: "/Game/Pioneer/UI/Localization/ST_ItemNames_Recipes.ST_ItemNames_Recipes",
            ItemNameKey: "ID_ITEMNAMES_RECIPES_JUMP_MINE_RECIPE",
            DescriptionNamespace: null,
            DescriptionKey: null,
            QualityLevel: null,
            DisplayTags: ["UI.ItemClassification.Category.Recipe"],
            IconPath: "/Game/Pioneer/Items/Shared/T_UI_Icon_Recipe.T_UI_Icon_Recipe",
            BigIconPath: "/Game/Pioneer/Items/Shared/T_UI_Icon_Recipe.T_UI_Icon_Recipe"),
        new(
            Name: "DA_UIMetaData_Recipe_Recipe_Jupiter",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/Recipe_Jupiter/DA_UIMetaData_Recipe_Recipe_Jupiter",
            OuterMetaData: null,
            PersistenceDataAssetPath: null,
            ItemNameNamespace: "/Game/Pioneer/UI/Localization/ST_ItemNames_Recipes.ST_ItemNames_Recipes",
            ItemNameKey: "ID_ITEMNAMES_RECIPES_JUPITER_RECIPE",
            DescriptionNamespace: null,
            DescriptionKey: null,
            QualityLevel: null,
            DisplayTags: ["UI.ItemClassification.Category.Recipe"],
            IconPath: "/Game/Pioneer/Items/Shared/T_UI_Icon_Recipe.T_UI_Icon_Recipe",
            BigIconPath: "/Game/Pioneer/Items/Shared/T_UI_Icon_Recipe.T_UI_Icon_Recipe"),
        new(
            Name: "DA_UIMetaData_Recipe_Recipe_LightGunParts",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/Recipe_LightGunParts/DA_UIMetaData_Recipe_Recipe_LightGunParts",
            OuterMetaData: null,
            PersistenceDataAssetPath: null,
            ItemNameNamespace: "/Game/Pioneer/UI/Localization/ST_ItemNames_Recipes.ST_ItemNames_Recipes",
            ItemNameKey: "ID_ITEMNAMES_RECIPES_LIGHT_GUN_PARTS_RECIPE",
            DescriptionNamespace: null,
            DescriptionKey: null,
            QualityLevel: null,
            DisplayTags: ["UI.ItemClassification.Category.Recipe"],
            IconPath: "/Game/Pioneer/Items/Shared/T_UI_Icon_Recipe.T_UI_Icon_Recipe",
            BigIconPath: "/Game/Pioneer/Items/Shared/T_UI_Icon_Recipe.T_UI_Icon_Recipe"),
        new(
            Name: "DA_UIMetaData_Recipe_Recipe_LightweightStock",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/Recipe_LightweightStock/DA_UIMetaData_Recipe_Recipe_LightweightStock",
            OuterMetaData: null,
            PersistenceDataAssetPath: null,
            ItemNameNamespace: "/Game/Pioneer/UI/Localization/ST_ItemNames_Recipes.ST_ItemNames_Recipes",
            ItemNameKey: "ID_ITEMNAMES_RECIPES_LIGHTWEIGHT_STOCK_RECIPE",
            DescriptionNamespace: null,
            DescriptionKey: null,
            QualityLevel: null,
            DisplayTags: ["UI.ItemClassification.Category.Recipe"],
            IconPath: "/Game/Pioneer/Items/Shared/T_UI_Icon_Recipe.T_UI_Icon_Recipe",
            BigIconPath: "/Game/Pioneer/Items/Shared/T_UI_Icon_Recipe.T_UI_Icon_Recipe"),
        new(
            Name: "DA_UIMetaData_Recipe_LootingAugmentT3CustodianRecipe",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/Recipe_LootingAugmentT3CustodianRecipe/DA_UIMetaData_Recipe_LootingAugmentT3CustodianRecipe",
            OuterMetaData: null,
            PersistenceDataAssetPath: null,
            ItemNameNamespace: "/Game/Pioneer/UI/Localization/ST_ItemNames_Recipes.ST_ItemNames_Recipes",
            ItemNameKey: "ID_ITEMNAMES_RECIPES_AUGMENT_LOOTING_T3_CUSTODIAN",
            DescriptionNamespace: null,
            DescriptionKey: null,
            QualityLevel: null,
            DisplayTags: ["UI.ItemClassification.Category.Recipe"],
            IconPath: "/Game/Pioneer/Items/Shared/T_UI_Icon_Recipe.T_UI_Icon_Recipe",
            BigIconPath: "/Game/Pioneer/Items/Shared/T_UI_Icon_Recipe.T_UI_Icon_Recipe"),
        new(
            Name: "DA_UIMetaData_Recipe_Recipe_LureGrenade",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/Recipe_LureGrenade/DA_UIMetaData_Recipe_Recipe_LureGrenade",
            OuterMetaData: null,
            PersistenceDataAssetPath: null,
            ItemNameNamespace: "/Game/Pioneer/UI/Localization/ST_ItemNames_Recipes.ST_ItemNames_Recipes",
            ItemNameKey: "ID_ITEMNAMES_RECIPES_LURE_GRENADE_RECIPE",
            DescriptionNamespace: null,
            DescriptionKey: null,
            QualityLevel: null,
            DisplayTags: ["UI.ItemClassification.Category.Recipe"],
            IconPath: "/Game/Pioneer/Items/Shared/T_UI_Icon_Recipe.T_UI_Icon_Recipe",
            BigIconPath: "/Game/Pioneer/Items/Shared/T_UI_Icon_Recipe.T_UI_Icon_Recipe"),
        new(
            Name: "DA_UIMetaData_Recipe_Recipe_MediumGunParts",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/Recipe_MediumGunParts/DA_UIMetaData_Recipe_Recipe_MediumGunParts",
            OuterMetaData: null,
            PersistenceDataAssetPath: null,
            ItemNameNamespace: "/Game/Pioneer/UI/Localization/ST_ItemNames_Recipes.ST_ItemNames_Recipes",
            ItemNameKey: "ID_ITEMNAMES_RECIPES_MEDIUM_GUN_PARTS_RECIPE",
            DescriptionNamespace: null,
            DescriptionKey: null,
            QualityLevel: null,
            DisplayTags: ["UI.ItemClassification.Category.Recipe"],
            IconPath: "/Game/Pioneer/Items/Shared/T_UI_Icon_Recipe.T_UI_Icon_Recipe",
            BigIconPath: "/Game/Pioneer/Items/Shared/T_UI_Icon_Recipe.T_UI_Icon_Recipe"),
        new(
            Name: "DA_UIMetaData_Recipe_Recipe_MediumLMG",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/Recipe_MediumLMG/DA_UIMetaData_Recipe_Recipe_MediumLMG",
            OuterMetaData: null,
            PersistenceDataAssetPath: null,
            ItemNameNamespace: "/Game/Pioneer/UI/Localization/ST_ItemNames_Recipes.ST_ItemNames_Recipes",
            ItemNameKey: "ID_ITEMNAMES_RECIPES_RECIPE_MEDIUMLMG_01",
            DescriptionNamespace: null,
            DescriptionKey: null,
            QualityLevel: null,
            DisplayTags: ["UI.ItemClassification.Category.Recipe"],
            IconPath: "/Game/Pioneer/Items/Shared/T_UI_Icon_Recipe.T_UI_Icon_Recipe",
            BigIconPath: "/Game/Pioneer/Items/Shared/T_UI_Icon_Recipe.T_UI_Icon_Recipe"),
        new(
            Name: "DA_UIMetaData_Recipe_Recipe_MuzzleBrake_02",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/Recipe_MuzzleBrake_02/DA_UIMetaData_Recipe_Recipe_MuzzleBrake_02",
            OuterMetaData: null,
            PersistenceDataAssetPath: null,
            ItemNameNamespace: "/Game/Pioneer/UI/Localization/ST_ItemNames_Recipes.ST_ItemNames_Recipes",
            ItemNameKey: "ID_ITEMNAMES_RECIPES_MUZZLE_BRAKE_II_RECIPE",
            DescriptionNamespace: null,
            DescriptionKey: null,
            QualityLevel: null,
            DisplayTags: ["UI.ItemClassification.Category.Recipe"],
            IconPath: "/Game/Pioneer/Items/Shared/T_UI_Icon_Recipe.T_UI_Icon_Recipe",
            BigIconPath: "/Game/Pioneer/Items/Shared/T_UI_Icon_Recipe.T_UI_Icon_Recipe"),
        new(
            Name: "DA_UIMetaData_Recipe_Recipe_MuzzleBrake_03",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/Recipe_MuzzleBrake_03/DA_UIMetaData_Recipe_Recipe_MuzzleBrake_03",
            OuterMetaData: null,
            PersistenceDataAssetPath: null,
            ItemNameNamespace: "/Game/Pioneer/UI/Localization/ST_ItemNames_Recipes.ST_ItemNames_Recipes",
            ItemNameKey: "ID_ITEMNAMES_RECIPES_MUZZLE_BRAKE_III_RECIPE",
            DescriptionNamespace: null,
            DescriptionKey: null,
            QualityLevel: null,
            DisplayTags: ["UI.ItemClassification.Category.Recipe"],
            IconPath: "/Game/Pioneer/Items/Shared/T_UI_Icon_Recipe.T_UI_Icon_Recipe",
            BigIconPath: "/Game/Pioneer/Items/Shared/T_UI_Icon_Recipe.T_UI_Icon_Recipe"),
    ];
}
