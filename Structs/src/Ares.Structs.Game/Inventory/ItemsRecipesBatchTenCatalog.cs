using System.Collections.Immutable;

namespace Ares.Structs.Game.Inventory;

/// <summary>
/// Verified cooked properties for a <c>DA_Persistence_Recipe_*</c> asset in items recipes batch 10.
/// </summary>
public sealed record ItemsRecipesBatch10PersistenceDefinition(
    string Name,
    string DataAssetPackage,
    string IdentifierTag,
    int AssetId);

/// <summary>
/// Verified cooked properties for a <c>DA_UIMetaData_Recipe_*</c> asset in items recipes batch 10.
/// Undecoded outer <c>UIMetaDataAsset</c> exports, unresolved <c>PersistenceDataAsset</c> imports,
/// and absent description/source/quality fields remain explicitly <c>null</c>.
/// </summary>
public sealed record ItemsRecipesBatch10UiMetaDataDefinition(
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
/// Items recipes definitions (batch 10, final 24 packages / 36 exports: 24 <c>complete</c>, 12
/// undecoded outer <c>/Script/EmbarkUI.UIMetaDataAsset</c> exports left <c>null</c>; 0 remaining)
/// extracted from cooked Arc Raiders 2.3.0 (UE 5.7.4, CL1438640) assets under
/// <c>/Game/Pioneer/Items/Recipes/</c>.
/// </summary>
public static class ItemsRecipesBatchTenCatalog
{
    /// <summary>All 12 <c>DA_Persistence_Recipe_*</c> definitions in items recipes batch 10.</summary>
    public static ImmutableArray<ItemsRecipesBatch10PersistenceDefinition> PersistenceEntries { get; } =
    [
        new(
            Name: "DA_Persistence_Recipe_Snubnose01Recipe",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/Snubnose01Recipe/DA_Persistence_Recipe_Snubnose01Recipe",
            IdentifierTag: "Online.Item.Recipe.Snubnose01Recipe",
            AssetId: 503000984),
        new(
            Name: "DA_Persistence_Recipe_SurgeCoilRecipe",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/SurgeCoilRecipe/DA_Persistence_Recipe_SurgeCoilRecipe",
            IdentifierTag: "Online.Item.Recipe.SurgeCoilRecipe",
            AssetId: 1082962588),
        new(
            Name: "DA_Persistence_Recipe_TacticalAugmentT3RevivalRecipe",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/TacticalAugmentT3RevivalRecipe/DA_Persistence_Recipe_TacticalAugmentT3RevivalRecipe",
            IdentifierTag: "Online.Item.Recipe.TacticalAugmentT3RevivalRecipe",
            AssetId: -1804268766),
        new(
            Name: "DA_Persistence_Recipe_TetherGrenadeRecipe",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/TetherGrenadeRecipe/DA_Persistence_Recipe_TetherGrenadeRecipe",
            IdentifierTag: "Online.Item.Recipe.TetherGrenadeRecipe",
            AssetId: 1965364423),
        new(
            Name: "DA_Persistence_Recipe_TetherGunRecipe",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/TetherGunRecipe/DA_Persistence_Recipe_TetherGunRecipe",
            IdentifierTag: "Online.Item.Recipe.TetherGunRecipe",
            AssetId: 275205902),
        new(
            Name: "DA_Persistence_Recipe_TimedMineRecipe",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/TimedMineRecipe/DA_Persistence_Recipe_TimedMineRecipe",
            IdentifierTag: "Online.Item.Recipe.TimedMineRecipe",
            AssetId: -386705321),
        new(
            Name: "DA_Persistence_Recipe_TrailBlazerRecipe",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/TrailBlazerRecipe/DA_Persistence_Recipe_TrailBlazerRecipe",
            IdentifierTag: "Online.Item.Recipe.TrailBlazerRecipe",
            AssetId: -93272200),
        new(
            Name: "DA_Persistence_Recipe_UtilityAgumentT3DefensiveRecipe",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/UtilityAgumentT3DefensiveRecipe/DA_Persistence_Recipe_UtilityAgumentT3DefensiveRecipe",
            IdentifierTag: "Online.Item.Recipe.UtilityAgumentT3DefensiveRecipe",
            AssetId: -1605165530),
        new(
            Name: "DA_Persistence_Recipe_UtilityAgumentT3HealingRecipe",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/UtilityAgumentT3HealingRecipe/DA_Persistence_Recipe_UtilityAgumentT3HealingRecipe",
            IdentifierTag: "Online.Item.Recipe.UtilityAgumentT3HealingRecipe",
            AssetId: -658614890),
        new(
            Name: "DA_Persistence_Recipe_UtilityAugmentT3SmokeRecipe",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/UtilityAugmentT3SmokeRecipe/DA_Persistence_Recipe_UtilityAugmentT3SmokeRecipe",
            IdentifierTag: "Online.Item.Recipe.UtilityAugmentT3SmokeRecipe",
            AssetId: -1090682625),
        new(
            Name: "DA_Persistence_Recipe_WhiteFlagRecipe",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/WhiteFlagRecipe/DA_Persistence_Recipe_WhiteFlagRecipe",
            IdentifierTag: "Online.Item.Recipe.WhiteFlagRecipe",
            AssetId: -882500659),
        new(
            Name: "DA_Persistence_Recipe_YellowGlowStickRecipe",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/YellowGlowStickRecipe/DA_Persistence_Recipe_YellowGlowStickRecipe",
            IdentifierTag: "Online.Item.Recipe.YellowGlowStickRecipe",
            AssetId: 901535629),
    ];

    /// <summary>All 12 <c>DA_UIMetaData_Recipe_*</c> definitions in items recipes batch 10.</summary>
    public static ImmutableArray<ItemsRecipesBatch10UiMetaDataDefinition> UiMetaDataEntries { get; } =
    [
        new(
            Name: "DA_UIMetaData_Recipe_Snubnose01Recipe",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/Snubnose01Recipe/DA_UIMetaData_Recipe_Snubnose01Recipe",
            OuterMetaData: null,
            PersistenceDataAssetPath: null,
            ItemNameNamespace: "/Game/Pioneer/UI/Localization/ST_ItemNames_Recipes.ST_ItemNames_Recipes",
            ItemNameKey: "ID_ITEMNAMES_RECIPES_BANTAM_RECIPE",
            DescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_Recipes.ST_ItemDescriptions_Recipes",
            DescriptionKey: "ID_ITEMDESCRIPTIONS_RECIPES_SNUBNOSERECIPE_DESCRIPTION",
            QualityLevel: null,
            DisplayTags: ["UI.ItemClassification.Category.Recipe"],
            IconPath: "/Game/Pioneer/Items/Shared/T_UI_Icon_Recipe.T_UI_Icon_Recipe",
            BigIconPath: "/Game/Pioneer/Items/Shared/T_UI_Icon_Recipe.T_UI_Icon_Recipe"),
        new(
            Name: "DA_UIMetaData_Recipe_SurgeCoilRecipe",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/SurgeCoilRecipe/DA_UIMetaData_Recipe_SurgeCoilRecipe",
            OuterMetaData: null,
            PersistenceDataAssetPath: null,
            ItemNameNamespace: "/Game/Pioneer/UI/Localization/ST_ItemNames_Recipes.ST_ItemNames_Recipes",
            ItemNameKey: "ID_ITEMNAMES_RECIPES_EMITTERTRAP_TESLACOIL",
            DescriptionNamespace: null,
            DescriptionKey: null,
            QualityLevel: null,
            DisplayTags: ["UI.ItemClassification.Category.Recipe"],
            IconPath: "/Game/Pioneer/Items/Shared/T_UI_Icon_Recipe.T_UI_Icon_Recipe",
            BigIconPath: "/Game/Pioneer/Items/Shared/T_UI_Icon_Recipe.T_UI_Icon_Recipe"),
        new(
            Name: "DA_UIMetaData_Recipe_TacticalAugmentT3RevivalRecipe",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/TacticalAugmentT3RevivalRecipe/DA_UIMetaData_Recipe_TacticalAugmentT3RevivalRecipe",
            OuterMetaData: null,
            PersistenceDataAssetPath: null,
            ItemNameNamespace: "/Game/Pioneer/UI/Localization/ST_ItemNames_Recipes.ST_ItemNames_Recipes",
            ItemNameKey: "ID_ITEMNAMES_RECIPES_AUGMENT_UTILITY_T3_REVIVAL",
            DescriptionNamespace: null,
            DescriptionKey: null,
            QualityLevel: null,
            DisplayTags: ["UI.ItemClassification.Category.Recipe"],
            IconPath: "/Game/Pioneer/Items/Shared/T_UI_Icon_Recipe.T_UI_Icon_Recipe",
            BigIconPath: "/Game/Pioneer/Items/Shared/T_UI_Icon_Recipe.T_UI_Icon_Recipe"),
        new(
            Name: "DA_UIMetaData_Recipe_TetherGrenadeRecipe",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/TetherGrenadeRecipe/DA_UIMetaData_Recipe_TetherGrenadeRecipe",
            OuterMetaData: null,
            PersistenceDataAssetPath: null,
            ItemNameNamespace: "/Game/Pioneer/UI/Localization/ST_ItemNames_Recipes.ST_ItemNames_Recipes",
            ItemNameKey: "ID_ITEMNAMES_RECIPES_TETHERGRENADERECIPE",
            DescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_Recipes.ST_ItemDescriptions_Recipes",
            DescriptionKey: "ID_ITEMDESCRIPTIONS_RECIPES_TETHERGRENADERECIPE_DESCRIPTION",
            QualityLevel: null,
            DisplayTags: ["UI.ItemClassification.Category.Recipe"],
            IconPath: "/Game/Pioneer/Items/Shared/T_UI_Icon_Recipe.T_UI_Icon_Recipe",
            BigIconPath: "/Game/Pioneer/Items/Shared/T_UI_Icon_Recipe.T_UI_Icon_Recipe"),
        new(
            Name: "DA_UIMetaData_Recipe_TetherGunRecipe",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/TetherGunRecipe/DA_UIMetaData_Recipe_TetherGunRecipe",
            OuterMetaData: null,
            PersistenceDataAssetPath: null,
            ItemNameNamespace: "/Game/Pioneer/UI/Localization/ST_ItemNames_Recipes.ST_ItemNames_Recipes",
            ItemNameKey: "ID_ITEMNAMES_RECIPES_TETHERGUNRECIPE",
            DescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_Recipes.ST_ItemDescriptions_Recipes",
            DescriptionKey: "ID_ITEMDESCRIPTIONS_RECIPES_TETHERGUNRECIPE_DESCRIPTION",
            QualityLevel: null,
            DisplayTags: ["UI.ItemClassification.Category.Recipe"],
            IconPath: "/Game/Pioneer/Items/Shared/T_UI_Icon_Recipe.T_UI_Icon_Recipe",
            BigIconPath: "/Game/Pioneer/Items/Shared/T_UI_Icon_Recipe.T_UI_Icon_Recipe"),
        new(
            Name: "DA_UIMetaData_Recipe_TimedMineRecipe",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/TimedMineRecipe/DA_UIMetaData_Recipe_TimedMineRecipe",
            OuterMetaData: null,
            PersistenceDataAssetPath: null,
            ItemNameNamespace: "/Game/Pioneer/UI/Localization/ST_ItemNames_Recipes.ST_ItemNames_Recipes",
            ItemNameKey: "ID_ITEMNAMES_RECIPES_TIMED_MINE_RECIPE",
            DescriptionNamespace: null,
            DescriptionKey: null,
            QualityLevel: null,
            DisplayTags: ["UI.ItemClassification.Category.Recipe"],
            IconPath: "/Game/Pioneer/Items/Shared/T_UI_Icon_Recipe.T_UI_Icon_Recipe",
            BigIconPath: "/Game/Pioneer/Items/Shared/T_UI_Icon_Recipe.T_UI_Icon_Recipe"),
        new(
            Name: "DA_UIMetaData_Recipe_TrailBlazerRecipe",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/TrailBlazerRecipe/DA_UIMetaData_Recipe_TrailBlazerRecipe",
            OuterMetaData: null,
            PersistenceDataAssetPath: null,
            ItemNameNamespace: "/Game/Pioneer/UI/Localization/ST_ItemNames_Recipes.ST_ItemNames_Recipes",
            ItemNameKey: "ID_ITEMNAMES_RECIPES_TRAILBLAZER_RECIPE",
            DescriptionNamespace: null,
            DescriptionKey: null,
            QualityLevel: null,
            DisplayTags: ["UI.ItemClassification.Category.Recipe"],
            IconPath: "/Game/Pioneer/Items/Shared/T_UI_Icon_Recipe.T_UI_Icon_Recipe",
            BigIconPath: "/Game/Pioneer/Items/Shared/T_UI_Icon_Recipe.T_UI_Icon_Recipe"),
        new(
            Name: "DA_UIMetaData_Recipe_UtilityAgumentT3DefensiveRecipe",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/UtilityAgumentT3DefensiveRecipe/DA_UIMetaData_Recipe_UtilityAgumentT3DefensiveRecipe",
            OuterMetaData: null,
            PersistenceDataAssetPath: null,
            ItemNameNamespace: "/Game/Pioneer/UI/Localization/ST_ItemNames_Recipes.ST_ItemNames_Recipes",
            ItemNameKey: "ID_ITEMNAMES_RECIPES_TACTICAL_MK_3_DEFENSIVE",
            DescriptionNamespace: null,
            DescriptionKey: null,
            QualityLevel: null,
            DisplayTags: ["UI.ItemClassification.Category.Recipe"],
            IconPath: "/Game/Pioneer/Items/Shared/T_UI_Icon_Recipe.T_UI_Icon_Recipe",
            BigIconPath: "/Game/Pioneer/Items/Shared/T_UI_Icon_Recipe.T_UI_Icon_Recipe"),
        new(
            Name: "DA_UIMetaData_Recipe_UtilityAgumentT3HealingRecipe",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/UtilityAgumentT3HealingRecipe/DA_UIMetaData_Recipe_UtilityAgumentT3HealingRecipe",
            OuterMetaData: null,
            PersistenceDataAssetPath: null,
            ItemNameNamespace: "/Game/Pioneer/UI/Localization/ST_ItemNames_Recipes.ST_ItemNames_Recipes",
            ItemNameKey: "ID_ITEMNAMES_RECIPES_TACTICAL_MK_3_HEALING_BLUEPRINT",
            DescriptionNamespace: null,
            DescriptionKey: null,
            QualityLevel: null,
            DisplayTags: ["UI.ItemClassification.Category.Recipe"],
            IconPath: "/Game/Pioneer/Items/Shared/T_UI_Icon_Recipe.T_UI_Icon_Recipe",
            BigIconPath: "/Game/Pioneer/Items/Shared/T_UI_Icon_Recipe.T_UI_Icon_Recipe"),
        new(
            Name: "DA_UIMetaData_Recipe_UtilityAugmentT3SmokeRecipe",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/UtilityAugmentT3SmokeRecipe/DA_UIMetaData_Recipe_UtilityAugmentT3SmokeRecipe",
            OuterMetaData: null,
            PersistenceDataAssetPath: null,
            ItemNameNamespace: "/Game/Pioneer/UI/Localization/ST_ItemNames_Recipes.ST_ItemNames_Recipes",
            ItemNameKey: "ID_ITEMNAMES_RECIPES_T3_SMOKE_BLUEPRINT",
            DescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_Recipes.ST_ItemDescriptions_Recipes",
            DescriptionKey: "ID_ITEMDESCRIPTIONS_RECIPES_T3_SMOKE_AUGMENT_BLUEPRINT",
            QualityLevel: null,
            DisplayTags: ["UI.ItemClassification.Category.Recipe"],
            IconPath: "/Game/Pioneer/Items/Shared/T_UI_Icon_Recipe.T_UI_Icon_Recipe",
            BigIconPath: "/Game/Pioneer/Items/Shared/T_UI_Icon_Recipe.T_UI_Icon_Recipe"),
        new(
            Name: "DA_UIMetaData_Recipe_WhiteFlagRecipe",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/WhiteFlagRecipe/DA_UIMetaData_Recipe_WhiteFlagRecipe",
            OuterMetaData: null,
            PersistenceDataAssetPath: null,
            ItemNameNamespace: "/Game/Pioneer/UI/Localization/ST_ItemNames_Recipes.ST_ItemNames_Recipes",
            ItemNameKey: "ID_ITEMNAMES_RECIPES_WHITE_FLAG_RECIPE",
            DescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_Recipes.ST_ItemDescriptions_Recipes",
            DescriptionKey: "ID_ITEMDESCRIPTIONS_RECIPES_WHITE_FLAG_BLUEPRINT",
            QualityLevel: null,
            DisplayTags: ["UI.ItemClassification.Category.Recipe"],
            IconPath: "/Game/Pioneer/Items/Shared/T_UI_Icon_Recipe.T_UI_Icon_Recipe",
            BigIconPath: "/Game/Pioneer/Items/Shared/T_UI_Icon_Recipe.T_UI_Icon_Recipe"),
        new(
            Name: "DA_UIMetaData_Recipe_YellowGlowStickRecipe",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/YellowGlowStickRecipe/DA_UIMetaData_Recipe_YellowGlowStickRecipe",
            OuterMetaData: null,
            PersistenceDataAssetPath: null,
            ItemNameNamespace: "/Game/Pioneer/UI/Localization/ST_ItemNames_Recipes.ST_ItemNames_Recipes",
            ItemNameKey: "ID_ITEMNAMES_RECIPES_YELLOW_GLOW_STICK_RECIPE",
            DescriptionNamespace: null,
            DescriptionKey: null,
            QualityLevel: null,
            DisplayTags: ["UI.ItemClassification.Category.Recipe"],
            IconPath: "/Game/Pioneer/Items/Shared/T_UI_Icon_Recipe.T_UI_Icon_Recipe",
            BigIconPath: "/Game/Pioneer/Items/Shared/T_UI_Icon_Recipe.T_UI_Icon_Recipe"),
    ];
}
