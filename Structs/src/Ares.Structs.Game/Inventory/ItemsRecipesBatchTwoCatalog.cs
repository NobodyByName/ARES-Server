using System.Collections.Immutable;

namespace Ares.Structs.Game.Inventory;

/// <summary>
/// Verified cooked properties for a <c>DA_Persistence_Recipe_*</c> asset in items recipes batch 2.
/// </summary>
public sealed record ItemsRecipesBatch2PersistenceDefinition(
    string Name,
    string DataAssetPackage,
    string IdentifierTag,
    int AssetId);

/// <summary>
/// Verified cooked properties for a <c>DA_UIMetaData_Recipe_*</c> asset in items recipes batch 2.
/// Undecoded outer <c>UIMetaDataAsset</c> exports, unresolved <c>PersistenceDataAsset</c> imports,
/// and absent quality/description/source fields remain explicitly <c>null</c>.
/// </summary>
public sealed record ItemsRecipesBatch2UiMetaDataDefinition(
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
/// Items recipes definitions (batch 2, 25 packages / 38 exports: 25 <c>complete</c>, 13 undecoded
/// outer <c>/Script/EmbarkUI.UIMetaDataAsset</c> exports left <c>null</c>) extracted from cooked
/// Arc Raiders 2.3.0 (UE 5.7.4, CL1438640) assets under <c>/Game/Pioneer/Items/Recipes/</c>.
/// </summary>
public static class ItemsRecipesBatchTwoCatalog
{
    /// <summary>All 12 <c>DA_Persistence_Recipe_*</c> definitions in items recipes batch 2.</summary>
    public static ImmutableArray<ItemsRecipesBatch2PersistenceDefinition> PersistenceEntries { get; } =
    [
        new(
            Name: "DA_Persistence_Recipe_ExtendedBarrel02Recipe",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/ExtendedBarrel02Recipe/DA_Persistence_Recipe_ExtendedBarrel02Recipe",
            IdentifierTag: "Online.Item.Recipe.ExtendedBarrel02Recipe",
            AssetId: 1721473694),
        new(
            Name: "DA_Persistence_Recipe_FireworksBoxBlueprint",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/FireworksBoxBlueprint/DA_Persistence_Recipe_FireworksBoxBlueprint",
            IdentifierTag: "Online.Item.Recipe.FireworksBoxBlueprint",
            AssetId: 878298795),
        new(
            Name: "DA_Persistence_Recipe_GasMineRecipe",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/GasMineRecipe/DA_Persistence_Recipe_GasMineRecipe",
            IdentifierTag: "Online.Item.Recipe.GasMineRecipe",
            AssetId: 886788187),
        new(
            Name: "DA_Persistence_Recipe_GrapplingHookRecipe",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/GrapplingHookRecipe/DA_Persistence_Recipe_GrapplingHookRecipe",
            IdentifierTag: "Online.Item.Recipe.GrapplingHookRecipe",
            AssetId: 380840341),
        new(
            Name: "DA_Persistence_Recipe_GreenGlowstickRecipe",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/GreenGlowstickRecipe/DA_Persistence_Recipe_GreenGlowstickRecipe",
            IdentifierTag: "Online.Item.Recipe.GreenGlowstickRecipe",
            AssetId: -45026278),
        new(
            Name: "DA_Persistence_Recipe_ImpulseMineRecipe",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/ImpulseMineRecipe/DA_Persistence_Recipe_ImpulseMineRecipe",
            IdentifierTag: "Online.Item.Recipe.ImpulseMineRecipe",
            AssetId: -2074531633),
        new(
            Name: "DA_Persistence_Recipe_ItemSkin_Banshee",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/ItemSkin_Banshee/DA_Persistence_Recipe_ItemSkin_Banshee",
            IdentifierTag: "Online.Item.Recipe.ItemSkin.Banshee",
            AssetId: 951222740),
        new(
            Name: "DA_Persistence_Recipe_ItemSkin_Bells",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/ItemSkin_Bells/DA_Persistence_Recipe_ItemSkin_Bells",
            IdentifierTag: "Online.Item.Recipe.ItemSkin.Bells",
            AssetId: 172268554),
        new(
            Name: "DA_Persistence_Recipe_ItemSkin_CommonBlue",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/ItemSkin_CommonBlue/DA_Persistence_Recipe_ItemSkin_CommonBlue",
            IdentifierTag: "Online.Item.Recipe.ItemSkin.CommonBlue",
            AssetId: -1181910131),
        new(
            Name: "DA_Persistence_Recipe_ItemSkin_CommonGreen",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/ItemSkin_CommonGreen/DA_Persistence_Recipe_ItemSkin_CommonGreen",
            IdentifierTag: "Online.Item.Recipe.ItemSkin.CommonGreen",
            AssetId: 237676669),
        new(
            Name: "DA_Persistence_Recipe_ItemSkin_CommonRed",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/ItemSkin_CommonRed/DA_Persistence_Recipe_ItemSkin_CommonRed",
            IdentifierTag: "Online.Item.Recipe.ItemSkin.CommonRed",
            AssetId: -1206702059),
        new(
            Name: "DA_Persistence_Recipe_ItemSkin_CommonYellow",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/ItemSkin_CommonYellow/DA_Persistence_Recipe_ItemSkin_CommonYellow",
            IdentifierTag: "Online.Item.Recipe.ItemSkin.CommonYellow",
            AssetId: 1910585576),
    ];

    /// <summary>All 13 <c>DA_UIMetaData_Recipe_*</c> definitions in items recipes batch 2.</summary>
    public static ImmutableArray<ItemsRecipesBatch2UiMetaDataDefinition> UiMetaDataEntries { get; } =
    [
        new(
            Name: "DA_UIMetaData_Recipe_DolabraRecipe",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/DolabraRecipe/DA_UIMetaData_Recipe_DolabraRecipe",
            OuterMetaData: null,
            PersistenceDataAssetPath: null,
            ItemNameNamespace: "/Game/Pioneer/UI/Localization/ST_ItemNames_Recipes.ST_ItemNames_Recipes",
            ItemNameKey: "ID_ITEMNAMES_RECIPES_SHOTGUN_ENERGY_ADJUSTABLE_01",
            DescriptionNamespace: null,
            DescriptionKey: null,
            QualityLevel: null,
            DisplayTags: ["UI.ItemClassification.Category.Recipe"],
            IconPath: "/Game/Pioneer/Items/Shared/T_UI_Icon_Recipe.T_UI_Icon_Recipe",
            BigIconPath: "/Game/Pioneer/Items/Shared/T_UI_Icon_Recipe.T_UI_Icon_Recipe"),
        new(
            Name: "DA_UIMetaData_Recipe_ExtendedBarrel02Recipe",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/ExtendedBarrel02Recipe/DA_UIMetaData_Recipe_ExtendedBarrel02Recipe",
            OuterMetaData: null,
            PersistenceDataAssetPath: null,
            ItemNameNamespace: "/Game/Pioneer/UI/Localization/ST_ItemNames_Recipes.ST_ItemNames_Recipes",
            ItemNameKey: "ID_ITEMNAMES_RECIPES_EXTENDEDBARREL_02",
            DescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_Recipes.ST_ItemDescriptions_Recipes",
            DescriptionKey: "ID_ITEMDESCRIPTIONS_RECIPES_EXTENDEDBARREL_02",
            QualityLevel: null,
            DisplayTags: ["UI.ItemClassification.Category.Recipe"],
            IconPath: "/Game/Pioneer/Items/Shared/T_UI_Icon_Recipe.T_UI_Icon_Recipe",
            BigIconPath: "/Game/Pioneer/Items/Shared/T_UI_Icon_Recipe.T_UI_Icon_Recipe"),
        new(
            Name: "DA_UIMetaData_Recipe_FireworksBoxBlueprint",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/FireworksBoxBlueprint/DA_UIMetaData_Recipe_FireworksBoxBlueprint",
            OuterMetaData: null,
            PersistenceDataAssetPath: null,
            ItemNameNamespace: "/Game/Pioneer/UI/Localization/ST_ItemNames_Recipes.ST_ItemNames_Recipes",
            ItemNameKey: "ID_ITEMNAMES_RECIPES_FIREWORKSBOX",
            DescriptionNamespace: null,
            DescriptionKey: null,
            QualityLevel: null,
            DisplayTags: ["UI.ItemClassification.Category.Recipe"],
            IconPath: "/Game/Pioneer/Items/Shared/T_UI_Icon_Recipe.T_UI_Icon_Recipe",
            BigIconPath: "/Game/Pioneer/Items/Shared/T_UI_Icon_Recipe.T_UI_Icon_Recipe"),
        new(
            Name: "DA_UIMetaData_Recipe_GasMineRecipe",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/GasMineRecipe/DA_UIMetaData_Recipe_GasMineRecipe",
            OuterMetaData: null,
            PersistenceDataAssetPath: null,
            ItemNameNamespace: "/Game/Pioneer/UI/Localization/ST_ItemNames_Recipes.ST_ItemNames_Recipes",
            ItemNameKey: "ID_ITEMNAMES_RECIPES_GAS_MINE_RECIPE",
            DescriptionNamespace: null,
            DescriptionKey: null,
            QualityLevel: null,
            DisplayTags: ["UI.ItemClassification.Category.Recipe"],
            IconPath: "/Game/Pioneer/Items/Shared/T_UI_Icon_Recipe.T_UI_Icon_Recipe",
            BigIconPath: "/Game/Pioneer/Items/Shared/T_UI_Icon_Recipe.T_UI_Icon_Recipe"),
        new(
            Name: "DA_UIMetaData_Recipe_GrapplingHookRecipe",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/GrapplingHookRecipe/DA_UIMetaData_Recipe_GrapplingHookRecipe",
            OuterMetaData: null,
            PersistenceDataAssetPath: null,
            ItemNameNamespace: "/Game/Pioneer/UI/Localization/ST_ItemNames_Recipes.ST_ItemNames_Recipes",
            ItemNameKey: "ID_ITEMNAMES_RECIPES_GRAPPLINGHOOKRECIPE",
            DescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_Recipes.ST_ItemDescriptions_Recipes",
            DescriptionKey: "ID_ITEMDESCRIPTIONS_RECIPES_GRAPPLINGHOOKRECIPE_DESCRIPTION",
            QualityLevel: null,
            DisplayTags: ["UI.ItemClassification.Category.Recipe"],
            IconPath: "/Game/Pioneer/Items/Shared/T_UI_Icon_Recipe.T_UI_Icon_Recipe",
            BigIconPath: "/Game/Pioneer/Items/Shared/T_UI_Icon_Recipe.T_UI_Icon_Recipe"),
        new(
            Name: "DA_UIMetaData_Recipe_GreenGlowstickRecipe",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/GreenGlowstickRecipe/DA_UIMetaData_Recipe_GreenGlowstickRecipe",
            OuterMetaData: null,
            PersistenceDataAssetPath: null,
            ItemNameNamespace: "/Game/Pioneer/UI/Localization/ST_ItemNames_Recipes.ST_ItemNames_Recipes",
            ItemNameKey: "ID_ITEMNAMES_RECIPES_GREEN_GLOWSTICK_RECIPE",
            DescriptionNamespace: null,
            DescriptionKey: null,
            QualityLevel: null,
            DisplayTags: ["UI.ItemClassification.Category.Recipe"],
            IconPath: "/Game/Pioneer/Items/Shared/T_UI_Icon_Recipe.T_UI_Icon_Recipe",
            BigIconPath: "/Game/Pioneer/Items/Shared/T_UI_Icon_Recipe.T_UI_Icon_Recipe"),
        new(
            Name: "DA_UIMetaData_Recipe_ImpulseMineRecipe",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/ImpulseMineRecipe/DA_UIMetaData_Recipe_ImpulseMineRecipe",
            OuterMetaData: null,
            PersistenceDataAssetPath: null,
            ItemNameNamespace: "/Game/Pioneer/UI/Localization/ST_ItemNames_Recipes.ST_ItemNames_Recipes",
            ItemNameKey: "ID_ITEMNAMES_RECIPES_IMPULSE_MINE_RECIPE",
            DescriptionNamespace: null,
            DescriptionKey: null,
            QualityLevel: null,
            DisplayTags: ["UI.ItemClassification.Category.Recipe"],
            IconPath: "/Game/Pioneer/Items/Shared/T_UI_Icon_Recipe.T_UI_Icon_Recipe",
            BigIconPath: "/Game/Pioneer/Items/Shared/T_UI_Icon_Recipe.T_UI_Icon_Recipe"),
        new(
            Name: "DA_UIMetaData_Recipe_ItemSkin_Banshee",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/ItemSkin_Banshee/DA_UIMetaData_Recipe_ItemSkin_Banshee",
            OuterMetaData: null,
            PersistenceDataAssetPath: null,
            ItemNameNamespace: "/Game/Pioneer/UI/Localization/ST_Customization_OutfitVariations.ST_Customization_OutfitVariations",
            ItemNameKey: "ID_OUTFITVARIATION_EMPYREAN",
            DescriptionNamespace: null,
            DescriptionKey: null,
            QualityLevel: 4,
            DisplayTags: ["UI.ItemClassification.Category.Recipe.ItemSkin"],
            IconPath: "/Game/Pioneer/Items/Shared/T_UI_Icon_Recipe.T_UI_Icon_Recipe",
            BigIconPath: "/Game/Pioneer/Items/Shared/T_UI_Icon_Recipe.T_UI_Icon_Recipe"),
        new(
            Name: "DA_UIMetaData_Recipe_ItemSkin_Bells",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/ItemSkin_Bells/DA_UIMetaData_Recipe_ItemSkin_Bells",
            OuterMetaData: null,
            PersistenceDataAssetPath: null,
            ItemNameNamespace: "/Game/Pioneer/UI/Localization/ST_WeaponStencils.ST_WeaponStencils",
            ItemNameKey: "ID_CUSTOMIZATION_STENCIL_FURCOVEREDSWIRL",
            DescriptionNamespace: null,
            DescriptionKey: null,
            QualityLevel: 4,
            DisplayTags: ["UI.ItemClassification.Category.Recipe.ItemSkin"],
            IconPath: "/Game/Pioneer/Items/Shared/T_UI_Icon_Recipe.T_UI_Icon_Recipe",
            BigIconPath: "/Game/Pioneer/Items/Shared/T_UI_Icon_Recipe.T_UI_Icon_Recipe"),
        new(
            Name: "DA_UIMetaData_Recipe_ItemSkin_CommonBlue",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/ItemSkin_CommonBlue/DA_UIMetaData_Recipe_ItemSkin_CommonBlue",
            OuterMetaData: null,
            PersistenceDataAssetPath: null,
            ItemNameNamespace: "/Game/Pioneer/UI/Localization/ST_WeaponStencils.ST_WeaponStencils",
            ItemNameKey: "ID_CUSTOMIZATION_STENCIL_COMMON_BLUE",
            DescriptionNamespace: null,
            DescriptionKey: null,
            QualityLevel: 2,
            DisplayTags: ["UI.ItemClassification.Category.Recipe.ItemSkin"],
            IconPath: "/Game/Pioneer/Items/Recipes/ItemSkin_CommonBlue/T_UI_Icon_Recipe_ItemSkin_CommonBlue.T_UI_Icon_Recipe_ItemSkin_CommonBlue",
            BigIconPath: "/Game/Pioneer/Items/Recipes/ItemSkin_CommonBlue/T_UI_Icon_Recipe_ItemSkin_CommonBlue.T_UI_Icon_Recipe_ItemSkin_CommonBlue"),
        new(
            Name: "DA_UIMetaData_Recipe_ItemSkin_CommonGreen",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/ItemSkin_CommonGreen/DA_UIMetaData_Recipe_ItemSkin_CommonGreen",
            OuterMetaData: null,
            PersistenceDataAssetPath: null,
            ItemNameNamespace: "/Game/Pioneer/UI/Localization/ST_Customization_OutfitVariations.ST_Customization_OutfitVariations",
            ItemNameKey: "ID_OUTFITVARIATION_GOLDENOLIVE",
            DescriptionNamespace: null,
            DescriptionKey: null,
            QualityLevel: 2,
            DisplayTags: ["UI.ItemClassification.Category.Recipe.ItemSkin"],
            IconPath: "/Game/Pioneer/Items/Recipes/ItemSkin_CommonGreen/T_UI_Icon_Recipe_ItemSkin_CommonGreen.T_UI_Icon_Recipe_ItemSkin_CommonGreen",
            BigIconPath: "/Game/Pioneer/Items/Recipes/ItemSkin_CommonGreen/T_UI_Icon_Recipe_ItemSkin_CommonGreen.T_UI_Icon_Recipe_ItemSkin_CommonGreen"),
        new(
            Name: "DA_UIMetaData_Recipe_ItemSkin_CommonRed",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/ItemSkin_CommonRed/DA_UIMetaData_Recipe_ItemSkin_CommonRed",
            OuterMetaData: null,
            PersistenceDataAssetPath: null,
            ItemNameNamespace: "/Game/Pioneer/UI/Localization/ST_WeaponStencils.ST_WeaponStencils",
            ItemNameKey: "ID_CUSTOMIZATION_STENCIL_COMMON_COMMON_RED",
            DescriptionNamespace: null,
            DescriptionKey: null,
            QualityLevel: 2,
            DisplayTags: ["UI.ItemClassification.Category.Recipe.ItemSkin"],
            IconPath: "/Game/Pioneer/Items/Recipes/ItemSkin_CommonRed/T_UI_Icon_Recipe_ItemSkin_CommonRed.T_UI_Icon_Recipe_ItemSkin_CommonRed",
            BigIconPath: "/Game/Pioneer/Items/Recipes/ItemSkin_CommonRed/T_UI_Icon_Recipe_ItemSkin_CommonRed.T_UI_Icon_Recipe_ItemSkin_CommonRed"),
        new(
            Name: "DA_UIMetaData_Recipe_ItemSkin_CommonYellow",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/ItemSkin_CommonYellow/DA_UIMetaData_Recipe_ItemSkin_CommonYellow",
            OuterMetaData: null,
            PersistenceDataAssetPath: null,
            ItemNameNamespace: "/Game/Pioneer/UI/Localization/ST_WeaponStencils.ST_WeaponStencils",
            ItemNameKey: "ID_CUSTOMIZATION_STENCIL_COMMON_COMMON_YELLOW",
            DescriptionNamespace: null,
            DescriptionKey: null,
            QualityLevel: 2,
            DisplayTags: ["UI.ItemClassification.Category.Recipe.ItemSkin"],
            IconPath: "/Game/Pioneer/Items/Recipes/ItemSkin_CommonYellow/T_UI_Icon_Recipe_ItemSkin_CommonYellow.T_UI_Icon_Recipe_ItemSkin_CommonYellow",
            BigIconPath: "/Game/Pioneer/Items/Recipes/ItemSkin_CommonYellow/T_UI_Icon_Recipe_ItemSkin_CommonYellow.T_UI_Icon_Recipe_ItemSkin_CommonYellow"),
    ];
}
