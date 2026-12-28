using System.Collections.Immutable;

namespace Ares.Structs.Game.Inventory;

/// <summary>
/// Verified cooked properties for a <c>DA_Persistence_Recipe_*</c> asset in items recipes batch 9.
/// </summary>
public sealed record ItemsRecipesBatch9PersistenceDefinition(
    string Name,
    string DataAssetPackage,
    string IdentifierTag,
    int AssetId);

/// <summary>
/// Verified cooked properties for a <c>DA_UIMetaData_Recipe_*</c> asset in items recipes batch 9.
/// Undecoded outer <c>UIMetaDataAsset</c> exports, unresolved <c>PersistenceDataAsset</c> imports,
/// and absent description/source/quality fields remain explicitly <c>null</c>.
/// </summary>
public sealed record ItemsRecipesBatch9UiMetaDataDefinition(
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
/// Items recipes definitions (batch 9, 25 packages / 36 exports: 25 <c>complete</c>, 11 undecoded
/// outer <c>/Script/EmbarkUI.UIMetaDataAsset</c> exports left <c>null</c>) extracted from cooked
/// Arc Raiders 2.3.0 (UE 5.7.4, CL1438640) assets under <c>/Game/Pioneer/Items/Recipes/</c>.
/// </summary>
public static class ItemsRecipesBatchNineCatalog
{
    /// <summary>All 14 <c>DA_Persistence_Recipe_*</c> definitions in items recipes batch 9.</summary>
    public static ImmutableArray<ItemsRecipesBatch9PersistenceDefinition> PersistenceEntries { get; } =
    [
        new(
            Name: "DA_Persistence_Recipe_Recipe_SterilizedBandage",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/Recipe_SterilizedBandage/DA_Persistence_Recipe_Recipe_SterilizedBandage",
            IdentifierTag: "Online.Item.Recipe.Recipe_SterilizedBandage",
            AssetId: 45428375),
        new(
            Name: "DA_Persistence_Recipe_Recipe_TaggingGrenade",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/Recipe_TaggingGrenade/DA_Persistence_Recipe_Recipe_TaggingGrenade",
            IdentifierTag: "Online.Item.Recipe.Recipe_TaggingGrenade",
            AssetId: -1418602101),
        new(
            Name: "DA_Persistence_Recipe_Recipe_Tempest",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/Recipe_Tempest/DA_Persistence_Recipe_Recipe_Tempest",
            IdentifierTag: "Online.Item.Recipe.Recipe_Tempest",
            AssetId: -673170998),
        new(
            Name: "DA_Persistence_Recipe_Recipe_TriggerNade",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/Recipe_TriggerNade/DA_Persistence_Recipe_Recipe_TriggerNade",
            IdentifierTag: "Online.Item.Recipe.Recipe_TriggerNade",
            AssetId: 1380531218),
        new(
            Name: "DA_Persistence_Recipe_Recipe_VerticalGrip_02",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/Recipe_VerticalGrip_02/DA_Persistence_Recipe_Recipe_VerticalGrip_02",
            IdentifierTag: "Online.Item.Recipe.Recipe_VerticalGrip_02",
            AssetId: 1558483939),
        new(
            Name: "DA_Persistence_Recipe_Recipe_VerticalGrip_03",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/Recipe_VerticalGrip_03/DA_Persistence_Recipe_Recipe_VerticalGrip_03",
            IdentifierTag: "Online.Item.Recipe.Recipe_VerticalGrip_03",
            AssetId: -656772288),
        new(
            Name: "DA_Persistence_Recipe_Recipe_VitaShot",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/Recipe_VitaShot/DA_Persistence_Recipe_Recipe_VitaShot",
            IdentifierTag: "Online.Item.Recipe.Recipe_VitaShot",
            AssetId: -423565474),
        new(
            Name: "DA_Persistence_Recipe_Recipe_VitaSpray",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/Recipe_VitaSpray/DA_Persistence_Recipe_Recipe_VitaSpray",
            IdentifierTag: "Online.Item.Recipe.Recipe_VitaSpray",
            AssetId: -1557112845),
        new(
            Name: "DA_Persistence_Recipe_Recipe_Vulcano",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/Recipe_Vulcano/DA_Persistence_Recipe_Recipe_Vulcano",
            IdentifierTag: "Online.Item.Recipe.Recipe_Vulcano",
            AssetId: -196900720),
        new(
            Name: "DA_Persistence_Recipe_Recipe_Wolfpack",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/Recipe_Wolfpack/DA_Persistence_Recipe_Recipe_Wolfpack",
            IdentifierTag: "Online.Item.Recipe.Recipe_Wolfpack",
            AssetId: -558241643),
        new(
            Name: "DA_Persistence_Recipe_Recipe_ZipLine",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/Recipe_ZipLine/DA_Persistence_Recipe_Recipe_ZipLine",
            IdentifierTag: "Online.Item.Recipe.Recipe_ZipLine",
            AssetId: 596991181),
        new(
            Name: "DA_Persistence_Recipe_RedGlowstickRecipe",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/RedGlowstickRecipe/DA_Persistence_Recipe_RedGlowstickRecipe",
            IdentifierTag: "Online.Item.Recipe.RedGlowstickRecipe",
            AssetId: -1934265965),
        new(
            Name: "DA_Persistence_Recipe_RemoteFlairRecipe",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/RemoteFlairRecipe/DA_Persistence_Recipe_RemoteFlairRecipe",
            IdentifierTag: "Online.Item.Recipe.RemoteFlairRecipe",
            AssetId: 1200718905),
        new(
            Name: "DA_Persistence_Recipe_SmokeGrenadeRecipe",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/SmokeGrenadeRecipe/DA_Persistence_Recipe_SmokeGrenadeRecipe",
            IdentifierTag: "Online.Item.Recipe.SmokeGrenadeRecipe",
            AssetId: -1061946916),
    ];

    /// <summary>All 11 <c>DA_UIMetaData_Recipe_*</c> definitions in items recipes batch 9.</summary>
    public static ImmutableArray<ItemsRecipesBatch9UiMetaDataDefinition> UiMetaDataEntries { get; } =
    [
        new(
            Name: "DA_UIMetaData_Recipe_Recipe_TaggingGrenade",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/Recipe_TaggingGrenade/DA_UIMetaData_Recipe_Recipe_TaggingGrenade",
            OuterMetaData: null,
            PersistenceDataAssetPath: null,
            ItemNameNamespace: "/Game/Pioneer/UI/Localization/ST_ItemNames_Recipes.ST_ItemNames_Recipes",
            ItemNameKey: "ID_ITEMNAMES_RECIPES_TAGGING_GRENADE_RECIPE",
            DescriptionNamespace: null,
            DescriptionKey: null,
            QualityLevel: null,
            DisplayTags: ["UI.ItemClassification.Category.Recipe"],
            IconPath: "/Game/Pioneer/Items/Shared/T_UI_Icon_Recipe.T_UI_Icon_Recipe",
            BigIconPath: "/Game/Pioneer/Items/Shared/T_UI_Icon_Recipe.T_UI_Icon_Recipe"),
        new(
            Name: "DA_UIMetaData_Recipe_Recipe_Tempest",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/Recipe_Tempest/DA_UIMetaData_Recipe_Recipe_Tempest",
            OuterMetaData: null,
            PersistenceDataAssetPath: null,
            ItemNameNamespace: "/Game/Pioneer/UI/Localization/ST_ItemNames_Recipes.ST_ItemNames_Recipes",
            ItemNameKey: "ID_ITEMNAMES_RECIPES_TEMPEST_RECIPE",
            DescriptionNamespace: null,
            DescriptionKey: null,
            QualityLevel: null,
            DisplayTags: ["UI.ItemClassification.Category.Recipe"],
            IconPath: "/Game/Pioneer/Items/Shared/T_UI_Icon_Recipe.T_UI_Icon_Recipe",
            BigIconPath: "/Game/Pioneer/Items/Shared/T_UI_Icon_Recipe.T_UI_Icon_Recipe"),
        new(
            Name: "DA_UIMetaData_Recipe_Recipe_TriggerNade",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/Recipe_TriggerNade/DA_UIMetaData_Recipe_Recipe_TriggerNade",
            OuterMetaData: null,
            PersistenceDataAssetPath: null,
            ItemNameNamespace: "/Game/Pioneer/UI/Localization/ST_ItemNames_Recipes.ST_ItemNames_Recipes",
            ItemNameKey: "ID_ITEMNAMES_RECIPES_TRIGGER_NADE_RECIPE",
            DescriptionNamespace: null,
            DescriptionKey: null,
            QualityLevel: null,
            DisplayTags: ["UI.ItemClassification.Category.Recipe"],
            IconPath: "/Game/Pioneer/Items/Shared/T_UI_Icon_Recipe.T_UI_Icon_Recipe",
            BigIconPath: "/Game/Pioneer/Items/Shared/T_UI_Icon_Recipe.T_UI_Icon_Recipe"),
        new(
            Name: "DA_UIMetaData_Recipe_Recipe_VerticalGrip_02",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/Recipe_VerticalGrip_02/DA_UIMetaData_Recipe_Recipe_VerticalGrip_02",
            OuterMetaData: null,
            PersistenceDataAssetPath: null,
            ItemNameNamespace: "/Game/Pioneer/UI/Localization/ST_ItemNames_Recipes.ST_ItemNames_Recipes",
            ItemNameKey: "ID_ITEMNAMES_RECIPES_VERTICAL_GRIP_II_RECIPE",
            DescriptionNamespace: null,
            DescriptionKey: null,
            QualityLevel: null,
            DisplayTags: ["UI.ItemClassification.Category.Recipe"],
            IconPath: "/Game/Pioneer/Items/Shared/T_UI_Icon_Recipe.T_UI_Icon_Recipe",
            BigIconPath: "/Game/Pioneer/Items/Shared/T_UI_Icon_Recipe.T_UI_Icon_Recipe"),
        new(
            Name: "DA_UIMetaData_Recipe_Recipe_VerticalGrip_03",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/Recipe_VerticalGrip_03/DA_UIMetaData_Recipe_Recipe_VerticalGrip_03",
            OuterMetaData: null,
            PersistenceDataAssetPath: null,
            ItemNameNamespace: "/Game/Pioneer/UI/Localization/ST_ItemNames_Recipes.ST_ItemNames_Recipes",
            ItemNameKey: "ID_ITEMNAMES_RECIPES_VERTICAL_GRIP_III_RECIPE",
            DescriptionNamespace: null,
            DescriptionKey: null,
            QualityLevel: null,
            DisplayTags: ["UI.ItemClassification.Category.Recipe"],
            IconPath: "/Game/Pioneer/Items/Shared/T_UI_Icon_Recipe.T_UI_Icon_Recipe",
            BigIconPath: "/Game/Pioneer/Items/Shared/T_UI_Icon_Recipe.T_UI_Icon_Recipe"),
        new(
            Name: "DA_UIMetaData_Recipe_Recipe_VitaShot",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/Recipe_VitaShot/DA_UIMetaData_Recipe_Recipe_VitaShot",
            OuterMetaData: null,
            PersistenceDataAssetPath: null,
            ItemNameNamespace: "/Game/Pioneer/UI/Localization/ST_ItemNames_Recipes.ST_ItemNames_Recipes",
            ItemNameKey: "ID_ITEMNAMES_RECIPES_VITA_SHOT_RECIPE",
            DescriptionNamespace: null,
            DescriptionKey: null,
            QualityLevel: null,
            DisplayTags: ["UI.ItemClassification.Category.Recipe"],
            IconPath: "/Game/Pioneer/Items/Shared/T_UI_Icon_Recipe.T_UI_Icon_Recipe",
            BigIconPath: "/Game/Pioneer/Items/Shared/T_UI_Icon_Recipe.T_UI_Icon_Recipe"),
        new(
            Name: "DA_UIMetaData_Recipe_Recipe_VitaSpray",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/Recipe_VitaSpray/DA_UIMetaData_Recipe_Recipe_VitaSpray",
            OuterMetaData: null,
            PersistenceDataAssetPath: null,
            ItemNameNamespace: "/Game/Pioneer/UI/Localization/ST_ItemNames_Recipes.ST_ItemNames_Recipes",
            ItemNameKey: "ID_ITEMNAMES_RECIPES_VITA_SPRAY_RECIPE",
            DescriptionNamespace: null,
            DescriptionKey: null,
            QualityLevel: null,
            DisplayTags: ["UI.ItemClassification.Category.Recipe"],
            IconPath: "/Game/Pioneer/Items/Shared/T_UI_Icon_Recipe.T_UI_Icon_Recipe",
            BigIconPath: "/Game/Pioneer/Items/Shared/T_UI_Icon_Recipe.T_UI_Icon_Recipe"),
        new(
            Name: "DA_UIMetaData_Recipe_Recipe_Vulcano",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/Recipe_Vulcano/DA_UIMetaData_Recipe_Recipe_Vulcano",
            OuterMetaData: null,
            PersistenceDataAssetPath: null,
            ItemNameNamespace: "/Game/Pioneer/UI/Localization/ST_ItemNames_Recipes.ST_ItemNames_Recipes",
            ItemNameKey: "ID_ITEMNAMES_RECIPES_VULCANO_RECIPE",
            DescriptionNamespace: null,
            DescriptionKey: null,
            QualityLevel: null,
            DisplayTags: ["UI.ItemClassification.Category.Recipe"],
            IconPath: "/Game/Pioneer/Items/Shared/T_UI_Icon_Recipe.T_UI_Icon_Recipe",
            BigIconPath: "/Game/Pioneer/Items/Shared/T_UI_Icon_Recipe.T_UI_Icon_Recipe"),
        new(
            Name: "DA_UIMetaData_Recipe_Recipe_Wolfpack",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/Recipe_Wolfpack/DA_UIMetaData_Recipe_Recipe_Wolfpack",
            OuterMetaData: null,
            PersistenceDataAssetPath: null,
            ItemNameNamespace: "/Game/Pioneer/UI/Localization/ST_ItemNames_Recipes.ST_ItemNames_Recipes",
            ItemNameKey: "ID_ITEMNAMES_RECIPES_WOLFPACK_RECIPE",
            DescriptionNamespace: null,
            DescriptionKey: null,
            QualityLevel: null,
            DisplayTags: ["UI.ItemClassification.Category.Recipe"],
            IconPath: "/Game/Pioneer/Items/Shared/T_UI_Icon_Recipe.T_UI_Icon_Recipe",
            BigIconPath: "/Game/Pioneer/Items/Shared/T_UI_Icon_Recipe.T_UI_Icon_Recipe"),
        new(
            Name: "DA_UIMetaData_Recipe_RedGlowstickRecipe",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/RedGlowstickRecipe/DA_UIMetaData_Recipe_RedGlowstickRecipe",
            OuterMetaData: null,
            PersistenceDataAssetPath: null,
            ItemNameNamespace: "/Game/Pioneer/UI/Localization/ST_ItemNames_Recipes.ST_ItemNames_Recipes",
            ItemNameKey: "ID_ITEMNAMES_RECIPES_RED_GLOWSTICK_RECIPE",
            DescriptionNamespace: null,
            DescriptionKey: null,
            QualityLevel: null,
            DisplayTags: ["UI.ItemClassification.Category.Recipe"],
            IconPath: "/Game/Pioneer/Items/Shared/T_UI_Icon_Recipe.T_UI_Icon_Recipe",
            BigIconPath: "/Game/Pioneer/Items/Shared/T_UI_Icon_Recipe.T_UI_Icon_Recipe"),
        new(
            Name: "DA_UIMetaData_Recipe_SmokeGrenadeRecipe",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/SmokeGrenadeRecipe/DA_UIMetaData_Recipe_SmokeGrenadeRecipe",
            OuterMetaData: null,
            PersistenceDataAssetPath: null,
            ItemNameNamespace: "/Game/Pioneer/UI/Localization/ST_ItemNames_Recipes.ST_ItemNames_Recipes",
            ItemNameKey: "ID_ITEMNAMES_RECIPES_SMOKE_GRENADE_RECIPE",
            DescriptionNamespace: null,
            DescriptionKey: null,
            QualityLevel: null,
            DisplayTags: ["UI.ItemClassification.Category.Recipe"],
            IconPath: "/Game/Pioneer/Items/Shared/T_UI_Icon_Recipe.T_UI_Icon_Recipe",
            BigIconPath: "/Game/Pioneer/Items/Shared/T_UI_Icon_Recipe.T_UI_Icon_Recipe"),
    ];
}
