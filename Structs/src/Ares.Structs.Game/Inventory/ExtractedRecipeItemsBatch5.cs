using System.Collections.Immutable;

namespace Ares.Structs.Game.Inventory;

/// <summary>
/// Verified cooked properties for an extracted recipe <c>ItemDataAsset</c> from
/// <c>next-batch-recipes-5.json</c>. Absent, null, and unresolved fields remain explicitly <c>null</c>.
/// </summary>
/// <param name="Name">Short technical recipe name (for example <c>LauncherAntiARCSingleShot01Recipe</c>).</param>
/// <param name="DataAssetPackage">Unreal package path of the <c>DA_Item_Recipe_*</c> asset.</param>
/// <param name="ItemClass">Soft class path of <c>ItemClass</c>.</param>
/// <param name="DefaultPickupMesh">Soft object path of <c>DefaultPickupMesh</c>.</param>
/// <param name="Weight">Serialized <c>Weight</c>, or <c>null</c> when absent.</param>
/// <param name="ItemCategory">Serialized <c>ItemCategory</c> enum value.</param>
/// <param name="Purpose">Serialized <c>Purpose</c> enum value, or <c>null</c> when absent.</param>
/// <param name="DevelopmentAvailability">Serialized <c>DevelopmentAvailability</c> enum value.</param>
/// <param name="MaxStackCount">Serialized <c>MaxStackCount</c>, or <c>null</c> when absent.</param>
/// <param name="CanDrop">Serialized <c>CanDrop</c>, or <c>null</c> when absent.</param>
/// <param name="DialogueObjectTag">Serialized <c>DialogueObjectTag.TagName</c>.</param>
/// <param name="InventoryItemTypeTags">Serialized <c>InventoryItemTypeTags</c> gameplay tags.</param>
/// <param name="DropTags">Serialized <c>DropTags</c> gameplay tags.</param>
/// <param name="StaticLootAvoidGroups">Serialized <c>StaticLootAvoidGroups</c> gameplay tags, or <c>null</c> when absent.</param>
/// <param name="Tags">Serialized <c>Tags</c> gameplay tags.</param>
/// <param name="PersistenceDataAssetImport">Raw import index of <c>PersistenceDataAsset</c>.</param>
/// <param name="PickupEffectsImport">Raw import index of <c>PickupEffects</c>, or <c>null</c> when absent.</param>
/// <param name="DropEffectsImport">Raw import index of <c>DropEffects</c>, or <c>null</c> when absent.</param>
/// <param name="RecipeDataAsset">Placeholder for absent <c>RecipeDataAsset</c>; always <c>null</c>.</param>
/// <param name="PersistenceDataAssetPath">Asset path of <c>PersistenceDataAsset</c>, or <c>null</c> when unresolved.</param>
/// <param name="PickupEffectsPath">Asset path of <c>PickupEffects</c>, or <c>null</c> when unresolved.</param>
/// <param name="DropEffectsPath">Asset path of <c>DropEffects</c>, or <c>null</c> when unresolved.</param>
/// <param name="DataAssetReadComplete">Whether the <c>ItemDataAsset</c> export decoded completely.</param>
/// <param name="TrailingUnverifiedPayload">Explicit placeholder for undecoded fields; always <c>null</c>.</param>
public sealed record RecipeItemBatch5Definition(
    string Name,
    string DataAssetPackage,
    string ItemClass,
    string DefaultPickupMesh,
    double? Weight,
    int ItemCategory,
    int? Purpose,
    int DevelopmentAvailability,
    int? MaxStackCount,
    bool? CanDrop,
    string DialogueObjectTag,
    ImmutableArray<string> InventoryItemTypeTags,
    ImmutableArray<string> DropTags,
    ImmutableArray<string>? StaticLootAvoidGroups,
    ImmutableArray<string> Tags,
    int PersistenceDataAssetImport,
    int? PickupEffectsImport,
    int? DropEffectsImport,
    string? RecipeDataAsset,
    string? PersistenceDataAssetPath,
    string? PickupEffectsPath,
    string? DropEffectsPath,
    bool DataAssetReadComplete,
    string? TrailingUnverifiedPayload);

/// <summary>
/// Batch 5 extracted recipe item definitions from cooked <c>next-batch-recipes-5.json</c>.
/// Absent, null, and unresolved asset reference paths remain explicitly <c>null</c>.
/// </summary>
public static class ExtractedRecipeItemsBatch5
{
    private const string SharedPickupMesh = "/Game/Pioneer/Items/Recipes/Shared/SM_Recipes_01_A.SM_Recipes_01_A";
    private const string RecipeDropTag = "Item.Drop.Type.Recipe";
    private const string EquipmentDropTag = "Item.Drop.Type.Equipment";
    private const string RaiderAreaTag = "Item.Drop.Category.Area.Raider";
    private const string LowTierTag = "Item.Drop.Tier.Low";
    private const string BaseReleaseTag = "Online.Release.Base";

    private static readonly ImmutableArray<string> s_sharedItemTypeTags = ["Inventory.ItemType.Recipe"];
    private static readonly ImmutableArray<string> s_recipeOnlyDropTags = [RecipeDropTag];
    private static readonly ImmutableArray<string> s_raiderLowRecipeDropTags = [RaiderAreaTag, RecipeDropTag, LowTierTag];
    private static readonly ImmutableArray<string> s_recipeAndEquipmentAvoidGroups = [RecipeDropTag, EquipmentDropTag];
    private static readonly ImmutableArray<string> s_baseReleaseTags = [BaseReleaseTag];

    /// <summary>LauncherAntiARCSingleShot01Recipe — <c>DA_Item_Recipe_LauncherAntiARCSingleShot01Recipe</c>.</summary>
    public static RecipeItemBatch5Definition LauncherAntiARCSingleShot01Recipe { get; } =
        new RecipeItemBatch5Definition(
            Name: "LauncherAntiARCSingleShot01Recipe",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/LauncherAntiARCSingleShot01Recipe/DA_Item_Recipe_LauncherAntiARCSingleShot01Recipe",
            ItemClass: "/Game/Pioneer/Items/Recipes/LauncherAntiARCSingleShot01Recipe/BP_Item_Recipe_LauncherAntiARCSingleShot01Recipe.BP_Item_Recipe_LauncherAntiARCSingleShot01Recipe_C",
            DefaultPickupMesh: SharedPickupMesh,
            Weight: null,
            ItemCategory: 18,
            Purpose: null,
            DevelopmentAvailability: 2,
            MaxStackCount: null,
            CanDrop: null,
            DialogueObjectTag: "DialogueBucketParameter.Item.Recipe.Rascal",
            InventoryItemTypeTags: s_sharedItemTypeTags,
            DropTags: s_raiderLowRecipeDropTags,
            StaticLootAvoidGroups: null,
            Tags: ["Online.Release.1.29"],
            PersistenceDataAssetImport: -13,
            PickupEffectsImport: -5,
            DropEffectsImport: -4,
            RecipeDataAsset: null,
            PersistenceDataAssetPath: null,
            PickupEffectsPath: null,
            DropEffectsPath: null,
            DataAssetReadComplete: true,
            TrailingUnverifiedPayload: null);

    /// <summary>LoneWolfRecipe — <c>DA_Item_Recipe_LoneWolfRecipe</c>.</summary>
    public static RecipeItemBatch5Definition LoneWolfRecipe { get; } =
        new RecipeItemBatch5Definition(
            Name: "LoneWolfRecipe",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/LoneWolfRecipe/DA_Item_Recipe_LoneWolfRecipe",
            ItemClass: "/Game/Pioneer/Items/Recipes/LoneWolfRecipe/BP_Item_Recipe_LoneWolfRecipe.BP_Item_Recipe_LoneWolfRecipe_C",
            DefaultPickupMesh: SharedPickupMesh,
            Weight: null,
            ItemCategory: 18,
            Purpose: null,
            DevelopmentAvailability: 2,
            MaxStackCount: null,
            CanDrop: false,
            DialogueObjectTag: "DialogueBucketParameter.Item.Recipe.SeekerGrenadeBlueprint",
            InventoryItemTypeTags: s_sharedItemTypeTags,
            DropTags: s_recipeOnlyDropTags,
            StaticLootAvoidGroups: null,
            Tags: ["Online.Release.1.2"],
            PersistenceDataAssetImport: -13,
            PickupEffectsImport: -5,
            DropEffectsImport: -4,
            RecipeDataAsset: null,
            PersistenceDataAssetPath: null,
            PickupEffectsPath: null,
            DropEffectsPath: null,
            DataAssetReadComplete: true,
            TrailingUnverifiedPayload: null);

    /// <summary>LootingAgumentIIIDBNORecipe — <c>DA_Item_Recipe_LootingAgumentIIIDBNORecipe</c>.</summary>
    public static RecipeItemBatch5Definition LootingAgumentIIIDBNORecipe { get; } =
        new RecipeItemBatch5Definition(
            Name: "LootingAgumentIIIDBNORecipe",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/LootingAgumentIIIDBNORecipe/DA_Item_Recipe_LootingAgumentIIIDBNORecipe",
            ItemClass: "/Game/Pioneer/Items/Recipes/LootingAgumentIIIDBNORecipe/BP_Item_Recipe_LootingAgumentIIIDBNORecipe.BP_Item_Recipe_LootingAgumentIIIDBNORecipe_C",
            DefaultPickupMesh: SharedPickupMesh,
            Weight: null,
            ItemCategory: 18,
            Purpose: null,
            DevelopmentAvailability: 2,
            MaxStackCount: null,
            CanDrop: null,
            DialogueObjectTag: "DialogueBucketParameter.Item.Recipe.Augment",
            InventoryItemTypeTags: s_sharedItemTypeTags,
            DropTags: [RecipeDropTag, "Item.Drop.Category.Area.Medical", "Item.Drop.Category.Area.Security", "Item.Drop.Tier.Mid"],
            StaticLootAvoidGroups: null,
            Tags: s_baseReleaseTags,
            PersistenceDataAssetImport: -13,
            PickupEffectsImport: -5,
            DropEffectsImport: -4,
            RecipeDataAsset: null,
            PersistenceDataAssetPath: null,
            PickupEffectsPath: null,
            DropEffectsPath: null,
            DataAssetReadComplete: true,
            TrailingUnverifiedPayload: null);

    /// <summary>PoweredDescenderRecipe — <c>DA_Item_Recipe_PoweredDescenderRecipe</c>.</summary>
    public static RecipeItemBatch5Definition PoweredDescenderRecipe { get; } =
        new RecipeItemBatch5Definition(
            Name: "PoweredDescenderRecipe",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/PoweredDescenderRecipe/DA_Item_Recipe_PoweredDescenderRecipe",
            ItemClass: "/Game/Pioneer/Items/Recipes/PoweredDescenderRecipe/BP_Item_Recipe_PoweredDescenderRecipe.BP_Item_Recipe_PoweredDescenderRecipe_C",
            DefaultPickupMesh: SharedPickupMesh,
            Weight: null,
            ItemCategory: 18,
            Purpose: null,
            DevelopmentAvailability: 2,
            MaxStackCount: null,
            CanDrop: false,
            DialogueObjectTag: "DialogueBucketParameter.Item.Recipe.PoweredDescender",
            InventoryItemTypeTags: s_sharedItemTypeTags,
            DropTags: s_recipeOnlyDropTags,
            StaticLootAvoidGroups: null,
            Tags: ["Online.Release.1.26"],
            PersistenceDataAssetImport: -13,
            PickupEffectsImport: -5,
            DropEffectsImport: -4,
            RecipeDataAsset: null,
            PersistenceDataAssetPath: null,
            PickupEffectsPath: null,
            DropEffectsPath: null,
            DataAssetReadComplete: true,
            TrailingUnverifiedPayload: null);

    /// <summary>Recipe_AngledGrip_02 — <c>DA_Item_Recipe_Recipe_AngledGrip_02</c>.</summary>
    public static RecipeItemBatch5Definition Recipe_AngledGrip_02 { get; } =
        new RecipeItemBatch5Definition(
            Name: "Recipe_AngledGrip_02",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/Recipe_AngledGrip_02/DA_Item_Recipe_Recipe_AngledGrip_02",
            ItemClass: "/Game/Pioneer/Items/Recipes/Recipe_AngledGrip_02/BP_Item_Recipe_Recipe_AngledGrip_02.BP_Item_Recipe_Recipe_AngledGrip_02_C",
            DefaultPickupMesh: SharedPickupMesh,
            Weight: null,
            ItemCategory: 18,
            Purpose: null,
            DevelopmentAvailability: 2,
            MaxStackCount: null,
            CanDrop: null,
            DialogueObjectTag: "DialogueBucketParameter.Item.Recipe.AngledGripIIRecipe",
            InventoryItemTypeTags: s_sharedItemTypeTags,
            DropTags: [RecipeDropTag, "Item.Drop.Category.Area.Residential", "Item.Drop.Category.Area.Commercial", LowTierTag],
            StaticLootAvoidGroups: s_recipeAndEquipmentAvoidGroups,
            Tags: s_baseReleaseTags,
            PersistenceDataAssetImport: -13,
            PickupEffectsImport: -5,
            DropEffectsImport: -4,
            RecipeDataAsset: null,
            PersistenceDataAssetPath: null,
            PickupEffectsPath: null,
            DropEffectsPath: null,
            DataAssetReadComplete: true,
            TrailingUnverifiedPayload: null);

    /// <summary>Recipe_AngledGrip_03 — <c>DA_Item_Recipe_Recipe_AngledGrip_03</c>.</summary>
    public static RecipeItemBatch5Definition Recipe_AngledGrip_03 { get; } =
        new RecipeItemBatch5Definition(
            Name: "Recipe_AngledGrip_03",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/Recipe_AngledGrip_03/DA_Item_Recipe_Recipe_AngledGrip_03",
            ItemClass: "/Game/Pioneer/Items/Recipes/Recipe_AngledGrip_03/BP_Item_Recipe_Recipe_AngledGrip_03.BP_Item_Recipe_Recipe_AngledGrip_03_C",
            DefaultPickupMesh: SharedPickupMesh,
            Weight: null,
            ItemCategory: 18,
            Purpose: null,
            DevelopmentAvailability: 2,
            MaxStackCount: null,
            CanDrop: null,
            DialogueObjectTag: "DialogueBucketParameter.Item.Recipe.AngledGripIIIRecipe",
            InventoryItemTypeTags: s_sharedItemTypeTags,
            DropTags: [RecipeDropTag, "Item.Drop.Tier.High"],
            StaticLootAvoidGroups: s_recipeOnlyDropTags,
            Tags: s_baseReleaseTags,
            PersistenceDataAssetImport: -7,
            PickupEffectsImport: null,
            DropEffectsImport: null,
            RecipeDataAsset: null,
            PersistenceDataAssetPath: null,
            PickupEffectsPath: null,
            DropEffectsPath: null,
            DataAssetReadComplete: true,
            TrailingUnverifiedPayload: null);

    /// <summary>Recipe_AntiARCLauncher — <c>DA_Item_Recipe_Recipe_AntiARCLauncher</c>.</summary>
    public static RecipeItemBatch5Definition Recipe_AntiARCLauncher { get; } =
        new RecipeItemBatch5Definition(
            Name: "Recipe_AntiARCLauncher",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/Recipe_AntiARCLauncher/DA_Item_Recipe_Recipe_AntiARCLauncher",
            ItemClass: "/Game/Pioneer/Items/Recipes/Recipe_AntiARCLauncher/BP_Item_Recipe_Recipe_AntiARCLauncher.BP_Item_Recipe_Recipe_AntiARCLauncher_C",
            DefaultPickupMesh: SharedPickupMesh,
            Weight: null,
            ItemCategory: 18,
            Purpose: null,
            DevelopmentAvailability: 2,
            MaxStackCount: null,
            CanDrop: false,
            DialogueObjectTag: "DialogueBucketParameter.Item.Recipe.HullcrackerRecipe",
            InventoryItemTypeTags: s_sharedItemTypeTags,
            DropTags: s_recipeOnlyDropTags,
            StaticLootAvoidGroups: null,
            Tags: s_baseReleaseTags,
            PersistenceDataAssetImport: -7,
            PickupEffectsImport: null,
            DropEffectsImport: null,
            RecipeDataAsset: null,
            PersistenceDataAssetPath: null,
            PickupEffectsPath: null,
            DropEffectsPath: null,
            DataAssetReadComplete: true,
            TrailingUnverifiedPayload: null);

    /// <summary>Recipe_Anvil — <c>DA_Item_Recipe_Recipe_Anvil</c>.</summary>
    public static RecipeItemBatch5Definition Recipe_Anvil { get; } =
        new RecipeItemBatch5Definition(
            Name: "Recipe_Anvil",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/Recipe_Anvil/DA_Item_Recipe_Recipe_Anvil",
            ItemClass: "/Game/Pioneer/Items/Recipes/Recipe_Anvil/BP_Item_Recipe_Recipe_Anvil.BP_Item_Recipe_Recipe_Anvil_C",
            DefaultPickupMesh: SharedPickupMesh,
            Weight: null,
            ItemCategory: 18,
            Purpose: null,
            DevelopmentAvailability: 2,
            MaxStackCount: null,
            CanDrop: null,
            DialogueObjectTag: "DialogueBucketParameter.Item.Recipe.AnvilRecipe",
            InventoryItemTypeTags: s_sharedItemTypeTags,
            DropTags: s_raiderLowRecipeDropTags,
            StaticLootAvoidGroups: s_recipeAndEquipmentAvoidGroups,
            Tags: s_baseReleaseTags,
            PersistenceDataAssetImport: -13,
            PickupEffectsImport: -5,
            DropEffectsImport: -4,
            RecipeDataAsset: null,
            PersistenceDataAssetPath: null,
            PickupEffectsPath: null,
            DropEffectsPath: null,
            DataAssetReadComplete: true,
            TrailingUnverifiedPayload: null);

    /// <summary>Recipe_AssaultRifleBurst — <c>DA_Item_Recipe_Recipe_AssaultRifleBurst</c>.</summary>
    public static RecipeItemBatch5Definition Recipe_AssaultRifleBurst { get; } =
        new RecipeItemBatch5Definition(
            Name: "Recipe_AssaultRifleBurst",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/Recipe_AssaultRifleBurst/DA_Item_Recipe_Recipe_AssaultRifleBurst",
            ItemClass: "/Game/Pioneer/Items/Recipes/Recipe_AssaultRifleBurst/BP_Item_Recipe_Recipe_AssaultRifleBurst.BP_Item_Recipe_Recipe_AssaultRifleBurst_C",
            DefaultPickupMesh: SharedPickupMesh,
            Weight: null,
            ItemCategory: 18,
            Purpose: null,
            DevelopmentAvailability: 2,
            MaxStackCount: null,
            CanDrop: false,
            DialogueObjectTag: "DialogueBucketParameter.Item.Recipe.ArpeggioRecipe",
            InventoryItemTypeTags: s_sharedItemTypeTags,
            DropTags: [RaiderAreaTag, RecipeDropTag],
            StaticLootAvoidGroups: null,
            Tags: s_baseReleaseTags,
            PersistenceDataAssetImport: -7,
            PickupEffectsImport: null,
            DropEffectsImport: null,
            RecipeDataAsset: null,
            PersistenceDataAssetPath: null,
            PickupEffectsPath: null,
            DropEffectsPath: null,
            DataAssetReadComplete: true,
            TrailingUnverifiedPayload: null);

    /// <summary>Recipe_AssaultRifleLowTier — <c>DA_Item_Recipe_Recipe_AssaultRifleLowTier</c>.</summary>
    public static RecipeItemBatch5Definition Recipe_AssaultRifleLowTier { get; } =
        new RecipeItemBatch5Definition(
            Name: "Recipe_AssaultRifleLowTier",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/Recipe_AssaultRifleLowTier/DA_Item_Recipe_Recipe_AssaultRifleLowTier",
            ItemClass: "/Game/Pioneer/Items/Recipes/Recipe_AssaultRifleLowTier/BP_Item_Recipe_Recipe_AssaultRifleLowTier.BP_Item_Recipe_Recipe_AssaultRifleLowTier_C",
            DefaultPickupMesh: SharedPickupMesh,
            Weight: null,
            ItemCategory: 18,
            Purpose: null,
            DevelopmentAvailability: 2,
            MaxStackCount: null,
            CanDrop: false,
            DialogueObjectTag: "DialogueBucketParameter.Item.Recipe.RattlerRecipe",
            InventoryItemTypeTags: s_sharedItemTypeTags,
            DropTags: s_recipeOnlyDropTags,
            StaticLootAvoidGroups: null,
            Tags: s_baseReleaseTags,
            PersistenceDataAssetImport: -11,
            PickupEffectsImport: -4,
            DropEffectsImport: null,
            RecipeDataAsset: null,
            PersistenceDataAssetPath: null,
            PickupEffectsPath: null,
            DropEffectsPath: null,
            DataAssetReadComplete: true,
            TrailingUnverifiedPayload: null);

    /// <summary>All ten extracted recipe item definitions in batch 5.</summary>
    public static ImmutableArray<RecipeItemBatch5Definition> All { get; } =
    [
        LauncherAntiARCSingleShot01Recipe,
        LoneWolfRecipe,
        LootingAgumentIIIDBNORecipe,
        PoweredDescenderRecipe,
        Recipe_AngledGrip_02,
        Recipe_AngledGrip_03,
        Recipe_AntiARCLauncher,
        Recipe_Anvil,
        Recipe_AssaultRifleBurst,
        Recipe_AssaultRifleLowTier,
    ];
}
