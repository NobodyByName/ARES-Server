using System.Collections.Immutable;

namespace Ares.Structs.Game.Inventory;

/// <summary>
/// Verified cooked properties for a <c>DA_Persistence_Recipe_*</c> asset in items recipes batch 1.
/// </summary>
public sealed record ItemsRecipesBatch1PersistenceDefinition(
    string Name,
    string DataAssetPackage,
    string IdentifierTag,
    int AssetId);

/// <summary>
/// Verified cooked properties for a <c>DA_UIMetaData_Recipe_*</c> asset in items recipes batch 1.
/// Undecoded outer <c>UIMetaDataAsset</c> exports, unresolved <c>PersistenceDataAsset</c> imports,
/// and absent description/source fields remain explicitly <c>null</c>.
/// </summary>
public sealed record ItemsRecipesBatch1UiMetaDataDefinition(
    string Name,
    string DataAssetPackage,
    string? OuterMetaData,
    string? PersistenceDataAssetPath,
    string ItemNameNamespace,
    string ItemNameKey,
    string? DescriptionNamespace,
    string? DescriptionKey,
    ImmutableArray<string> DisplayTags,
    string IconPath,
    string BigIconPath);

/// <summary>
/// Items recipes definitions (batch 1, 25 packages / 37 exports: 25 <c>complete</c>, 12 undecoded
/// outer <c>/Script/EmbarkUI.UIMetaDataAsset</c> exports left <c>null</c>) extracted from cooked
/// Arc Raiders 2.3.0 (UE 5.7.4, CL1438640) assets under <c>/Game/Pioneer/Items/Recipes/</c>.
/// </summary>
public static class ItemsRecipesBatchOneCatalog
{
    /// <summary>All 13 <c>DA_Persistence_Recipe_*</c> definitions in items recipes batch 1.</summary>
    public static ImmutableArray<ItemsRecipesBatch1PersistenceDefinition> PersistenceEntries { get; } =
    [
        new(
            Name: "DA_Persistence_Recipe_AdvancedCameraRecipe",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/AdvancedCameraRecipe/DA_Persistence_Recipe_AdvancedCameraRecipe",
            IdentifierTag: "Online.Item.Recipe.AdvancedCameraRecipe",
            AssetId: -218898552),
        new(
            Name: "DA_Persistence_Recipe_AssaultRifleHeavyRecipe",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/AssaultRifleHeavyRecipe/DA_Persistence_Recipe_AssaultRifleHeavyRecipe",
            IdentifierTag: "Online.Item.Recipe.AssaultRifleHeavyRecipe",
            AssetId: 762060615),
        new(
            Name: "DA_Persistence_Recipe_Banjo",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/Banjo/DA_Persistence_Recipe_Banjo",
            IdentifierTag: "Online.Item.Recipe.Banjo",
            AssetId: -383338494),
        new(
            Name: "DA_Persistence_Recipe_BattlerifleLight01Recipe",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/BattlerifleLight01Recipe/DA_Persistence_Recipe_BattlerifleLight01Recipe",
            IdentifierTag: "Online.Item.Recipe.BattlerifleLight01Recipe",
            AssetId: -748938986),
        new(
            Name: "DA_Persistence_Recipe_BlueGlowstickRecipe",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/BlueGlowstickRecipe/DA_Persistence_Recipe_BlueGlowstickRecipe",
            IdentifierTag: "Online.Item.Recipe.BlueGlowstickRecipe",
            AssetId: 1449330526),
        new(
            Name: "DA_Persistence_Recipe_CantoRecipe",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/CantoRecipe/DA_Persistence_Recipe_CantoRecipe",
            IdentifierTag: "Online.Item.Recipe.CantoRecipe",
            AssetId: 744641056),
        new(
            Name: "DA_Persistence_Recipe_ChargeRifleRecipe",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/ChargeRifleRecipe/DA_Persistence_Recipe_ChargeRifleRecipe",
            IdentifierTag: "Online.Item.Recipe.ChargeRifleRecipe",
            AssetId: -692327830),
        new(
            Name: "DA_Persistence_Recipe_CollectorKey",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/CollectorKey/DA_Persistence_Recipe_CollectorKey",
            IdentifierTag: "Online.Item.Recipe.CollectorKey",
            AssetId: 784941499),
        new(
            Name: "DA_Persistence_Recipe_CombatAgumentIIIFlankingRecipe",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/CombatAgumentIIIFlankingRecipe/DA_Persistence_Recipe_CombatAgumentIIIFlankingRecipe",
            IdentifierTag: "Online.Item.Recipe.CombatAgumentIIIFlankingRecipe",
            AssetId: -553283088),
        new(
            Name: "DA_Persistence_Recipe_CombatAgumentT3AggressiveRecipe",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/CombatAgumentT3AggressiveRecipe/DA_Persistence_Recipe_CombatAgumentT3AggressiveRecipe",
            IdentifierTag: "Online.Item.Recipe.CombatAgumentT3AggressiveRecipe",
            AssetId: 278799395),
        new(
            Name: "DA_Persistence_Recipe_ComplexGunPartsRecipe",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/ComplexGunPartsRecipe/DA_Persistence_Recipe_ComplexGunPartsRecipe",
            IdentifierTag: "Online.Item.Recipe.ComplexGunPartsRecipe",
            AssetId: 1102110705),
        new(
            Name: "DA_Persistence_Recipe_CrashPadRecipe",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/CrashPadRecipe/DA_Persistence_Recipe_CrashPadRecipe",
            IdentifierTag: "Online.Item.Recipe.CrashPadRecipe",
            AssetId: -1396353093),
        new(
            Name: "DA_Persistence_Recipe_DolabraRecipe",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/DolabraRecipe/DA_Persistence_Recipe_DolabraRecipe",
            IdentifierTag: "Online.Item.Recipe.DolabraRecipe",
            AssetId: -979794626),
    ];

    /// <summary>All 12 <c>DA_UIMetaData_Recipe_*</c> definitions in items recipes batch 1.</summary>
    public static ImmutableArray<ItemsRecipesBatch1UiMetaDataDefinition> UiMetaDataEntries { get; } =
    [
        new(
            Name: "DA_UIMetaData_Recipe_AdvancedCameraRecipe",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/AdvancedCameraRecipe/DA_UIMetaData_Recipe_AdvancedCameraRecipe",
            OuterMetaData: null,
            PersistenceDataAssetPath: null,
            ItemNameNamespace: "/Game/Pioneer/UI/Localization/ST_ItemNames_Recipes.ST_ItemNames_Recipes",
            ItemNameKey: "ID_ITEMNAMES_RECIPES_ADVANCEDCAMERARECIPE",
            DescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_Recipes.ST_ItemDescriptions_Recipes",
            DescriptionKey: "ID_ITEMDESCRIPTIONS_RECIPES_ADVANCEDCAMERARECIPE_DESCRIPTION",
            DisplayTags: ["UI.ItemClassification.Category.Recipe"],
            IconPath: "/Game/Pioneer/Items/Shared/T_UI_Icon_Recipe.T_UI_Icon_Recipe",
            BigIconPath: "/Game/Pioneer/Items/Shared/T_UI_Icon_Recipe.T_UI_Icon_Recipe"),
        new(
            Name: "DA_UIMetaData_Recipe_AssaultRifleHeavyRecipe",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/AssaultRifleHeavyRecipe/DA_UIMetaData_Recipe_AssaultRifleHeavyRecipe",
            OuterMetaData: null,
            PersistenceDataAssetPath: null,
            ItemNameNamespace: "/Game/Pioneer/UI/Localization/ST_ItemNames_Recipes.ST_ItemNames_Recipes",
            ItemNameKey: "ID_ITEMNAMES_RECIPES_BETTINA_BLUEPRINT",
            DescriptionNamespace: null,
            DescriptionKey: null,
            DisplayTags: ["UI.ItemClassification.Category.Recipe"],
            IconPath: "/Game/Pioneer/Items/Shared/T_UI_Icon_Recipe.T_UI_Icon_Recipe",
            BigIconPath: "/Game/Pioneer/Items/Shared/T_UI_Icon_Recipe.T_UI_Icon_Recipe"),
        new(
            Name: "DA_UIMetaData_Recipe_Banjo",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/Banjo/DA_UIMetaData_Recipe_Banjo",
            OuterMetaData: null,
            PersistenceDataAssetPath: null,
            ItemNameNamespace: "/Game/Pioneer/UI/Localization/ST_ItemNames_Recipes.ST_ItemNames_Recipes",
            ItemNameKey: "ID_ITEMNAMES_RECIPES_BANJO_BLUEPRINT",
            DescriptionNamespace: null,
            DescriptionKey: null,
            DisplayTags: ["UI.ItemClassification.Category.Recipe"],
            IconPath: "/Game/Pioneer/Items/Shared/T_UI_Icon_Recipe.T_UI_Icon_Recipe",
            BigIconPath: "/Game/Pioneer/Items/Shared/T_UI_Icon_Recipe.T_UI_Icon_Recipe"),
        new(
            Name: "DA_UIMetaData_Recipe_BattlerifleLight01Recipe",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/BattlerifleLight01Recipe/DA_UIMetaData_Recipe_BattlerifleLight01Recipe",
            OuterMetaData: null,
            PersistenceDataAssetPath: null,
            ItemNameNamespace: "/Game/Pioneer/UI/Localization/ST_ItemNames_Recipes.ST_ItemNames_Recipes",
            ItemNameKey: "ID_ITEMNAMES_RECIPES_STILETTO_RECIPE",
            DescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_Recipes.ST_ItemDescriptions_Recipes",
            DescriptionKey: "ID_ITEMDESCRIPTIONS_RECIPES_BATTLERIFLELIGHTRECIPE_DESCRIPTION",
            DisplayTags: ["UI.ItemClassification.Category.Recipe"],
            IconPath: "/Game/Pioneer/Items/Shared/T_UI_Icon_Recipe.T_UI_Icon_Recipe",
            BigIconPath: "/Game/Pioneer/Items/Shared/T_UI_Icon_Recipe.T_UI_Icon_Recipe"),
        new(
            Name: "DA_UIMetaData_Recipe_BlueGlowstickRecipe",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/BlueGlowstickRecipe/DA_UIMetaData_Recipe_BlueGlowstickRecipe",
            OuterMetaData: null,
            PersistenceDataAssetPath: null,
            ItemNameNamespace: "/Game/Pioneer/UI/Localization/ST_ItemNames_Recipes.ST_ItemNames_Recipes",
            ItemNameKey: "ID_ITEMNAMES_RECIPES_BLUE_GLOWSTICK_RECIPE",
            DescriptionNamespace: null,
            DescriptionKey: null,
            DisplayTags: ["UI.ItemClassification.Category.Recipe"],
            IconPath: "/Game/Pioneer/Items/Shared/T_UI_Icon_Recipe.T_UI_Icon_Recipe",
            BigIconPath: "/Game/Pioneer/Items/Shared/T_UI_Icon_Recipe.T_UI_Icon_Recipe"),
        new(
            Name: "DA_UIMetaData_Recipe_CantoRecipe",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/CantoRecipe/DA_UIMetaData_Recipe_CantoRecipe",
            OuterMetaData: null,
            PersistenceDataAssetPath: null,
            ItemNameNamespace: "/Game/Pioneer/UI/Localization/ST_ItemNames_Recipes.ST_ItemNames_Recipes",
            ItemNameKey: "ID_ITEMNAMES_RECIPES_SMG_MEDIUM_01",
            DescriptionNamespace: null,
            DescriptionKey: null,
            DisplayTags: ["UI.ItemClassification.Category.Recipe"],
            IconPath: "/Game/Pioneer/Items/Shared/T_UI_Icon_Recipe.T_UI_Icon_Recipe",
            BigIconPath: "/Game/Pioneer/Items/Shared/T_UI_Icon_Recipe.T_UI_Icon_Recipe"),
        new(
            Name: "DA_UIMetaData_Recipe_ChargeRifleRecipe",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/ChargeRifleRecipe/DA_UIMetaData_Recipe_ChargeRifleRecipe",
            OuterMetaData: null,
            PersistenceDataAssetPath: null,
            ItemNameNamespace: "/Game/Pioneer/UI/Localization/ST_ItemNames_Recipes.ST_ItemNames_Recipes",
            ItemNameKey: "ID_ITEMNAMES_RECIPES_CHARGE_RIFLE_RECIPE",
            DescriptionNamespace: null,
            DescriptionKey: null,
            DisplayTags: ["UI.ItemClassification.Category.Recipe"],
            IconPath: "/Game/Pioneer/Items/Shared/T_UI_Icon_Recipe.T_UI_Icon_Recipe",
            BigIconPath: "/Game/Pioneer/Items/Shared/T_UI_Icon_Recipe.T_UI_Icon_Recipe"),
        new(
            Name: "DA_UIMetaData_Recipe_CollectorKey",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/CollectorKey/DA_UIMetaData_Recipe_CollectorKey",
            OuterMetaData: null,
            PersistenceDataAssetPath: null,
            ItemNameNamespace: "/Game/Pioneer/UI/Localization/ST_ItemNames_Recipes.ST_ItemNames_Recipes",
            ItemNameKey: "ID_ITEMNAMES_RECIPES_COLLECTORKEY_BLUEPRINT",
            DescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_Recipes.ST_ItemDescriptions_Recipes",
            DescriptionKey: "ID_ITEMDESCRIPTIONS_RECIPES_COLLECTORKEY_BLUEPRINT_DESCRIPTION",
            DisplayTags: ["UI.ItemClassification.Category.Recipe"],
            IconPath: "/Game/Pioneer/Items/Shared/T_UI_Icon_Recipe.T_UI_Icon_Recipe",
            BigIconPath: "/Game/Pioneer/Items/Shared/T_UI_Icon_Recipe.T_UI_Icon_Recipe"),
        new(
            Name: "DA_UIMetaData_Recipe_CombatAgumentIIIFlankingRecipe",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/CombatAgumentIIIFlankingRecipe/DA_UIMetaData_Recipe_CombatAgumentIIIFlankingRecipe",
            OuterMetaData: null,
            PersistenceDataAssetPath: null,
            ItemNameNamespace: "/Game/Pioneer/UI/Localization/ST_ItemNames_Recipes.ST_ItemNames_Recipes",
            ItemNameKey: "ID_ITEMNAMES_RECIPES_COMBAT_MK_3_FLANKING_BLUEPRINT",
            DescriptionNamespace: null,
            DescriptionKey: null,
            DisplayTags: ["UI.ItemClassification.Category.Recipe"],
            IconPath: "/Game/Pioneer/Items/Shared/T_UI_Icon_Recipe.T_UI_Icon_Recipe",
            BigIconPath: "/Game/Pioneer/Items/Shared/T_UI_Icon_Recipe.T_UI_Icon_Recipe"),
        new(
            Name: "DA_UIMetaData_Recipe_CombatAgumentT3AggressiveRecipe",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/CombatAgumentT3AggressiveRecipe/DA_UIMetaData_Recipe_CombatAgumentT3AggressiveRecipe",
            OuterMetaData: null,
            PersistenceDataAssetPath: null,
            ItemNameNamespace: "/Game/Pioneer/UI/Localization/ST_ItemNames_Recipes.ST_ItemNames_Recipes",
            ItemNameKey: "ID_ITEMNAMES_RECIPES_COMBAT_MK_3_AGGRESSIVE_BLUEPRINT",
            DescriptionNamespace: null,
            DescriptionKey: null,
            DisplayTags: ["UI.ItemClassification.Category.Recipe"],
            IconPath: "/Game/Pioneer/Items/Shared/T_UI_Icon_Recipe.T_UI_Icon_Recipe",
            BigIconPath: "/Game/Pioneer/Items/Shared/T_UI_Icon_Recipe.T_UI_Icon_Recipe"),
        new(
            Name: "DA_UIMetaData_Recipe_ComplexGunPartsRecipe",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/ComplexGunPartsRecipe/DA_UIMetaData_Recipe_ComplexGunPartsRecipe",
            OuterMetaData: null,
            PersistenceDataAssetPath: null,
            ItemNameNamespace: "/Game/Pioneer/UI/Localization/ST_ItemNames_Recipes.ST_ItemNames_Recipes",
            ItemNameKey: "ID_ITEMNAMES_RECIPES_COMPLEX_GUN_PARTS_RECIPE",
            DescriptionNamespace: null,
            DescriptionKey: null,
            DisplayTags: ["UI.ItemClassification.Category.Recipe"],
            IconPath: "/Game/Pioneer/Items/Shared/T_UI_Icon_Recipe.T_UI_Icon_Recipe",
            BigIconPath: "/Game/Pioneer/Items/Shared/T_UI_Icon_Recipe.T_UI_Icon_Recipe"),
        new(
            Name: "DA_UIMetaData_Recipe_CrashPadRecipe",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/CrashPadRecipe/DA_UIMetaData_Recipe_CrashPadRecipe",
            OuterMetaData: null,
            PersistenceDataAssetPath: null,
            ItemNameNamespace: "/Game/Pioneer/UI/Localization/ST_ItemNames_Recipes.ST_ItemNames_Recipes",
            ItemNameKey: "ID_ITEMNAMES_RECIPES_CRASH_PAD_RECIPE",
            DescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_Recipes.ST_ItemDescriptions_Recipes",
            DescriptionKey: "ID_ITEMDESCRIPTIONS_RECIPES_CRASH_PAD_BLUEPRINT",
            DisplayTags: ["UI.ItemClassification.Category.Recipe"],
            IconPath: "/Game/Pioneer/Items/Shared/T_UI_Icon_Recipe.T_UI_Icon_Recipe",
            BigIconPath: "/Game/Pioneer/Items/Shared/T_UI_Icon_Recipe.T_UI_Icon_Recipe"),
    ];
}
