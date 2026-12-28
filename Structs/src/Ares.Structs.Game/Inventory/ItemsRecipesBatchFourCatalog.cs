using System.Collections.Immutable;

namespace Ares.Structs.Game.Inventory;

/// <summary>
/// Verified cooked properties for a <c>DA_Persistence_Recipe_*</c> asset in items recipes batch 4.
/// </summary>
public sealed record ItemsRecipesBatch4PersistenceDefinition(
    string Name,
    string DataAssetPackage,
    string IdentifierTag,
    int AssetId);

/// <summary>
/// Verified cooked properties for a <c>DA_UIMetaData_Recipe_*</c> asset in items recipes batch 4.
/// Undecoded outer <c>UIMetaDataAsset</c> exports, unresolved <c>PersistenceDataAsset</c> imports,
/// and absent description/source/quality fields remain explicitly <c>null</c>.
/// </summary>
public sealed record ItemsRecipesBatch4UiMetaDataDefinition(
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
/// Items recipes definitions (batch 4, 25 packages / 36 exports: 25 <c>complete</c>, 11 undecoded
/// outer <c>/Script/EmbarkUI.UIMetaDataAsset</c> exports left <c>null</c>) extracted from cooked
/// Arc Raiders 2.3.0 (UE 5.7.4, CL1438640) assets under <c>/Game/Pioneer/Items/Recipes/</c>.
/// </summary>
public static class ItemsRecipesBatchFourCatalog
{
    /// <summary>All 14 <c>DA_Persistence_Recipe_*</c> definitions in items recipes batch 4.</summary>
    public static ImmutableArray<ItemsRecipesBatch4PersistenceDefinition> PersistenceEntries { get; } =
    [
        new(
            Name: "DA_Persistence_Recipe_ItemSkin_Tortoise01",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/ItemSkin_Tortoise01/DA_Persistence_Recipe_ItemSkin_Tortoise01",
            IdentifierTag: "Online.Item.Recipe.ItemSkin_Tortoise01",
            AssetId: -1617680963),
        new(
            Name: "DA_Persistence_Recipe_ItemSkin_Yeti",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/ItemSkin_Yeti/DA_Persistence_Recipe_ItemSkin_Yeti",
            IdentifierTag: "Online.Item.Recipe.ItemSkin.Yeti",
            AssetId: 2023639655),
        new(
            Name: "DA_Persistence_Recipe_LauncherAntiARCSingleShot01Recipe",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/LauncherAntiARCSingleShot01Recipe/DA_Persistence_Recipe_LauncherAntiARCSingleShot01Recipe",
            IdentifierTag: "Online.Item.Recipe.LauncherAntiARCSingleShot01Recipe",
            AssetId: 723923889),
        new(
            Name: "DA_Persistence_Recipe_LoneWolfRecipe",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/LoneWolfRecipe/DA_Persistence_Recipe_LoneWolfRecipe",
            IdentifierTag: "Online.Item.Recipe.LoneWolfRecipe",
            AssetId: 1383004532),
        new(
            Name: "DA_Persistence_Recipe_LootingAgumentIIIDBNORecipe",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/LootingAgumentIIIDBNORecipe/DA_Persistence_Recipe_LootingAgumentIIIDBNORecipe",
            IdentifierTag: "Online.Item.Recipe.LootingAgumentIIIDBNORecipe",
            AssetId: -300660362),
        new(
            Name: "DA_Persistence_Recipe_PoweredDescenderRecipe",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/PoweredDescenderRecipe/DA_Persistence_Recipe_PoweredDescenderRecipe",
            IdentifierTag: "Online.Item.Recipe.PoweredDescenderRecipe",
            AssetId: -213988730),
        new(
            Name: "DA_Persistence_Recipe_Recipe_ARCCuircuitBoard",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/Recipe_ARCCuircuitBoard/DA_Persistence_Recipe_Recipe_ARCCuircuitBoard",
            IdentifierTag: "Online.Item.Recipe.Recipe_ARCCuircuitBoard",
            AssetId: 915460764),
        new(
            Name: "DA_Persistence_Recipe_Recipe_ARCMechanism",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/Recipe_ARCMechanism/DA_Persistence_Recipe_Recipe_ARCMechanism",
            IdentifierTag: "Online.Item.Recipe.Recipe_ARCMechanism",
            AssetId: 716709848),
        new(
            Name: "DA_Persistence_Recipe_Recipe_AdvancedMechanicalComponents",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/Recipe_AdvancedMechanicalComponents/DA_Persistence_Recipe_Recipe_AdvancedMechanicalComponents",
            IdentifierTag: "Online.Item.Recipe.Recipe_AdvancedMechanicalComponents",
            AssetId: 1180427714),
        new(
            Name: "DA_Persistence_Recipe_Recipe_AdvancedTechnologyComponents",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/Recipe_AdvancedTechnologyComponents/DA_Persistence_Recipe_Recipe_AdvancedTechnologyComponents",
            IdentifierTag: "Online.Item.Recipe.Recipe_AdvancedTechnologyComponents",
            AssetId: -1918549977),
        new(
            Name: "DA_Persistence_Recipe_Recipe_AngledGrip_02",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/Recipe_AngledGrip_02/DA_Persistence_Recipe_Recipe_AngledGrip_02",
            IdentifierTag: "Online.Item.Recipe.Recipe_AngledGrip_02",
            AssetId: -709850700),
        new(
            Name: "DA_Persistence_Recipe_Recipe_AngledGrip_03",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/Recipe_AngledGrip_03/DA_Persistence_Recipe_Recipe_AngledGrip_03",
            IdentifierTag: "Online.Item.Recipe.Recipe_AngledGrip_03",
            AssetId: -2113309921),
        new(
            Name: "DA_Persistence_Recipe_Recipe_AntiARCLauncher",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/Recipe_AntiARCLauncher/DA_Persistence_Recipe_Recipe_AntiARCLauncher",
            IdentifierTag: "Online.Item.Recipe.Recipe_AntiARCLauncher",
            AssetId: -459566791),
        new(
            Name: "DA_Persistence_Recipe_Recipe_Anvil",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/Recipe_Anvil/DA_Persistence_Recipe_Recipe_Anvil",
            IdentifierTag: "Online.Item.Recipe.Recipe_Anvil",
            AssetId: -348089449),
    ];

    /// <summary>All 11 <c>DA_UIMetaData_Recipe_*</c> definitions in items recipes batch 4.</summary>
    public static ImmutableArray<ItemsRecipesBatch4UiMetaDataDefinition> UiMetaDataEntries { get; } =
    [
        new(
            Name: "DA_UIMetaData_Recipe_ItemSkin_Theraphosa",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/ItemSkin_Theraphosa/DA_UIMetaData_Recipe_ItemSkin_Theraphosa",
            OuterMetaData: null,
            PersistenceDataAssetPath: null,
            ItemNameNamespace: "/Game/Pioneer/UI/Localization/ST_WeaponStencils.ST_WeaponStencils",
            ItemNameKey: "ID_CUSTOMIZATION_STENCIL_EXUVIA",
            DescriptionNamespace: null,
            DescriptionKey: null,
            QualityLevel: 5,
            DisplayTags: ["UI.ItemClassification.Category.Recipe.ItemSkin"],
            IconPath: "/Game/Pioneer/Items/Shared/T_UI_Icon_Recipe.T_UI_Icon_Recipe",
            BigIconPath: "/Game/Pioneer/Items/Shared/T_UI_Icon_Recipe.T_UI_Icon_Recipe"),
        new(
            Name: "DA_UIMetaData_Recipe_ItemSkin_Tortoise01",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/ItemSkin_Tortoise01/DA_UIMetaData_Recipe_ItemSkin_Tortoise01",
            OuterMetaData: null,
            PersistenceDataAssetPath: null,
            ItemNameNamespace: "/Game/Pioneer/UI/Localization/ST_WeaponStencils.ST_WeaponStencils",
            ItemNameKey: "ID_CUSTOMIZATION_STENCIL_TORTOISE",
            DescriptionNamespace: null,
            DescriptionKey: null,
            QualityLevel: 4,
            DisplayTags: ["UI.ItemClassification.Category.Recipe.ItemSkin"],
            IconPath: "/Game/Pioneer/Items/Recipes/ItemSkin_Tortoise01/T_UI_Icon_Recipe_ItemSkin_Tortoise01.T_UI_Icon_Recipe_ItemSkin_Tortoise01",
            BigIconPath: "/Game/Pioneer/Items/Recipes/ItemSkin_Tortoise01/T_UI_Icon_Recipe_ItemSkin_Tortoise01.T_UI_Icon_Recipe_ItemSkin_Tortoise01"),
        new(
            Name: "DA_UIMetaData_Recipe_ItemSkin_Yeti",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/ItemSkin_Yeti/DA_UIMetaData_Recipe_ItemSkin_Yeti",
            OuterMetaData: null,
            PersistenceDataAssetPath: null,
            ItemNameNamespace: "/Game/Pioneer/UI/Localization/ST_WeaponStencils.ST_WeaponStencils",
            ItemNameKey: "ID_CUSTOMIZATION_STENCIL_YETI",
            DescriptionNamespace: null,
            DescriptionKey: null,
            QualityLevel: 5,
            DisplayTags: ["UI.ItemClassification.Category.Recipe.ItemSkin"],
            IconPath: "/Game/Pioneer/Items/Shared/T_UI_Icon_Recipe.T_UI_Icon_Recipe",
            BigIconPath: "/Game/Pioneer/Items/Shared/T_UI_Icon_Recipe.T_UI_Icon_Recipe"),
        new(
            Name: "DA_UIMetaData_Recipe_LauncherAntiARCSingleShot01Recipe",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/LauncherAntiARCSingleShot01Recipe/DA_UIMetaData_Recipe_LauncherAntiARCSingleShot01Recipe",
            OuterMetaData: null,
            PersistenceDataAssetPath: null,
            ItemNameNamespace: "/Game/Pioneer/UI/Localization/ST_ItemNames_Recipes.ST_ItemNames_Recipes",
            ItemNameKey: "ID_ITEMNAMES_RECIPES_LAUNCHER_ANTIARC_SINGLESHOT_01_ALTERNATIVE2",
            DescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_Recipes.ST_ItemDescriptions_Recipes",
            DescriptionKey: "ID_ITEMDESCRIPTIONS_RECIPES_LAUNCHER_ANTIARC_SINGLESHOT_01_ALTERNATIVE2",
            QualityLevel: null,
            DisplayTags: ["UI.ItemClassification.Category.Recipe"],
            IconPath: "/Game/Pioneer/Items/Shared/T_UI_Icon_Recipe.T_UI_Icon_Recipe",
            BigIconPath: "/Game/Pioneer/Items/Shared/T_UI_Icon_Recipe.T_UI_Icon_Recipe"),
        new(
            Name: "DA_UIMetaData_Recipe_LoneWolfRecipe",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/LoneWolfRecipe/DA_UIMetaData_Recipe_LoneWolfRecipe",
            OuterMetaData: null,
            PersistenceDataAssetPath: null,
            ItemNameNamespace: "/Game/Pioneer/UI/Localization/ST_ItemNames_Recipes.ST_ItemNames_Recipes",
            ItemNameKey: "ID_ITEMNAMES_RECIPES_LONE_WOLF_RECIPE",
            DescriptionNamespace: null,
            DescriptionKey: null,
            QualityLevel: null,
            DisplayTags: ["UI.ItemClassification.Category.Recipe"],
            IconPath: "/Game/Pioneer/Items/Shared/T_UI_Icon_Recipe.T_UI_Icon_Recipe",
            BigIconPath: "/Game/Pioneer/Items/Shared/T_UI_Icon_Recipe.T_UI_Icon_Recipe"),
        new(
            Name: "DA_UIMetaData_Recipe_LootingAgumentIIIDBNORecipe",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/LootingAgumentIIIDBNORecipe/DA_UIMetaData_Recipe_LootingAgumentIIIDBNORecipe",
            OuterMetaData: null,
            PersistenceDataAssetPath: null,
            ItemNameNamespace: "/Game/Pioneer/UI/Localization/ST_ItemNames_Recipes.ST_ItemNames_Recipes",
            ItemNameKey: "ID_ITEMNAMES_RECIPES_LOOTING_AGUMENT_III_DBNO_RECIPE",
            DescriptionNamespace: null,
            DescriptionKey: null,
            QualityLevel: null,
            DisplayTags: ["UI.ItemClassification.Category.Recipe"],
            IconPath: "/Game/Pioneer/Items/Shared/T_UI_Icon_Recipe.T_UI_Icon_Recipe",
            BigIconPath: "/Game/Pioneer/Items/Shared/T_UI_Icon_Recipe.T_UI_Icon_Recipe"),
        new(
            Name: "DA_UIMetaData_Recipe_PoweredDescenderRecipe",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/PoweredDescenderRecipe/DA_UIMetaData_Recipe_PoweredDescenderRecipe",
            OuterMetaData: null,
            PersistenceDataAssetPath: null,
            ItemNameNamespace: "/Game/Pioneer/UI/Localization/ST_ItemNames_Recipes.ST_ItemNames_Recipes",
            ItemNameKey: "ID_ITEMNAMES_RECIPES_POWERED_DESCENDER_RECIPE",
            DescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_Recipes.ST_ItemDescriptions_Recipes",
            DescriptionKey: "ID_ITEMDESCRIPTIONS_RECIPES_POWERED_DESCENDER_RECIPE",
            QualityLevel: null,
            DisplayTags: ["UI.ItemClassification.Category.Recipe"],
            IconPath: "/Game/Pioneer/Items/Shared/T_UI_Icon_Recipe.T_UI_Icon_Recipe",
            BigIconPath: "/Game/Pioneer/Items/Shared/T_UI_Icon_Recipe.T_UI_Icon_Recipe"),
        new(
            Name: "DA_UIMetaData_Recipe_Recipe_AngledGrip_02",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/Recipe_AngledGrip_02/DA_UIMetaData_Recipe_Recipe_AngledGrip_02",
            OuterMetaData: null,
            PersistenceDataAssetPath: null,
            ItemNameNamespace: "/Game/Pioneer/UI/Localization/ST_ItemNames_Recipes.ST_ItemNames_Recipes",
            ItemNameKey: "ID_ITEMNAMES_RECIPES_ANGLEDGRIP_II_RECIPE",
            DescriptionNamespace: null,
            DescriptionKey: null,
            QualityLevel: null,
            DisplayTags: ["UI.ItemClassification.Category.Recipe"],
            IconPath: "/Game/Pioneer/Items/Shared/T_UI_Icon_Recipe.T_UI_Icon_Recipe",
            BigIconPath: "/Game/Pioneer/Items/Shared/T_UI_Icon_Recipe.T_UI_Icon_Recipe"),
        new(
            Name: "DA_UIMetaData_Recipe_Recipe_AngledGrip_03",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/Recipe_AngledGrip_03/DA_UIMetaData_Recipe_Recipe_AngledGrip_03",
            OuterMetaData: null,
            PersistenceDataAssetPath: null,
            ItemNameNamespace: "/Game/Pioneer/UI/Localization/ST_ItemNames_Recipes.ST_ItemNames_Recipes",
            ItemNameKey: "ID_ITEMNAMES_RECIPES_ANGLED_GRIP_III_RECIPE",
            DescriptionNamespace: null,
            DescriptionKey: null,
            QualityLevel: null,
            DisplayTags: ["UI.ItemClassification.Category.Recipe"],
            IconPath: "/Game/Pioneer/Items/Shared/T_UI_Icon_Recipe.T_UI_Icon_Recipe",
            BigIconPath: "/Game/Pioneer/Items/Shared/T_UI_Icon_Recipe.T_UI_Icon_Recipe"),
        new(
            Name: "DA_UIMetaData_Recipe_Recipe_AntiARCLauncher",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/Recipe_AntiARCLauncher/DA_UIMetaData_Recipe_Recipe_AntiARCLauncher",
            OuterMetaData: null,
            PersistenceDataAssetPath: null,
            ItemNameNamespace: "/Game/Pioneer/UI/Localization/ST_ItemNames_Recipes.ST_ItemNames_Recipes",
            ItemNameKey: "ID_ITEMNAMES_RECIPES_ANTI_ARC_LAUNCHER_RECIPE",
            DescriptionNamespace: null,
            DescriptionKey: null,
            QualityLevel: null,
            DisplayTags: ["UI.ItemClassification.Category.Recipe"],
            IconPath: "/Game/Pioneer/Items/Shared/T_UI_Icon_Recipe.T_UI_Icon_Recipe",
            BigIconPath: "/Game/Pioneer/Items/Shared/T_UI_Icon_Recipe.T_UI_Icon_Recipe"),
        new(
            Name: "DA_UIMetaData_Recipe_Recipe_Anvil",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/Recipe_Anvil/DA_UIMetaData_Recipe_Recipe_Anvil",
            OuterMetaData: null,
            PersistenceDataAssetPath: null,
            ItemNameNamespace: "/Game/Pioneer/UI/Localization/ST_ItemNames_Recipes.ST_ItemNames_Recipes",
            ItemNameKey: "ID_ITEMNAMES_RECIPES_ANVIL_RECIPE",
            DescriptionNamespace: null,
            DescriptionKey: null,
            QualityLevel: null,
            DisplayTags: ["UI.ItemClassification.Category.Recipe"],
            IconPath: "/Game/Pioneer/Items/Shared/T_UI_Icon_Recipe.T_UI_Icon_Recipe",
            BigIconPath: "/Game/Pioneer/Items/Shared/T_UI_Icon_Recipe.T_UI_Icon_Recipe"),
    ];
}
