using System.Collections.Immutable;

namespace Ares.Structs.Game.Inventory;

/// <summary>
/// Verified cooked properties for an extracted <c>DA_Item_Recipe_*</c> recipe item data asset in batch 10.
/// Absent fields and unresolved import asset paths remain explicitly <see langword="null"/>.
/// </summary>
public sealed record ExtractedRecipeBatch10Definition(
    string Name,
    string AssetName,
    string DataAssetPackage,
    string ItemClass,
    string DefaultPickupMesh,
    string DialogueObjectTag,
    int ItemCategory,
    int DevelopmentAvailability,
    int SerialSize,
    ImmutableArray<string> DropTags,
    ImmutableArray<string> StaticLootAvoidGroups,
    ImmutableArray<string> Tags,
    ImmutableArray<string> InventoryItemTypeTags,
    int PickupEffectsImportIndex,
    int DropEffectsImportIndex,
    int PersistenceDataAssetImportIndex,
    double? Weight,
    int? Purpose,
    int? MaxStackCount,
    bool? CanDrop,
    string? PickupEffectsPath,
    string? DropEffectsPath,
    string? PersistenceDataAssetPath);

/// <summary>
/// Verified batch 10 catalog of 10 extracted <c>DA_Item_Recipe_*</c> items from
/// <c>next-batch-recipes-10.json</c> (Arc Raiders 2.3.0, UE 5.7.4, CL1438640).
/// </summary>
public static class ExtractedRecipesBatch10Catalog
{
    private const string SharedPickupMesh = "/Game/Pioneer/Items/Recipes/Shared/SM_Recipes_01_A.SM_Recipes_01_A";
    private static readonly ImmutableArray<string> s_releaseBaseTags = ["Online.Release.Base"];
    private static readonly ImmutableArray<string> s_recipeTypeTags = ["Inventory.ItemType.Recipe"];
    private static readonly ImmutableArray<string> s_avoidRecipe = ["Item.Drop.Type.Recipe"];
    private static readonly ImmutableArray<string> s_avoidRecipeAndEquipment = ["Item.Drop.Type.Recipe", "Item.Drop.Type.Equipment"];

    /// <summary><c>DA_Item_Recipe_Recipe_StableStock_02</c>.</summary>
    public static ExtractedRecipeBatch10Definition RecipeStableStock02 { get; } = new(
        Name: "Recipe_StableStock_02",
        AssetName: "DA_Item_Recipe_Recipe_StableStock_02",
        DataAssetPackage: "/Game/Pioneer/Items/Recipes/Recipe_StableStock_02/DA_Item_Recipe_Recipe_StableStock_02",
        ItemClass: "/Game/Pioneer/Items/Recipes/Recipe_StableStock_02/BP_Item_Recipe_Recipe_StableStock_02.BP_Item_Recipe_Recipe_StableStock_02_C",
        DefaultPickupMesh: SharedPickupMesh,
        DialogueObjectTag: "DialogueBucketParameter.Item.Recipe.StableStockIIRecipe",
        ItemCategory: 18,
        DevelopmentAvailability: 2,
        SerialSize: 156,
        DropTags: ["Item.Drop.Type.Recipe", "Item.Drop.Category.Area.Residential", "Item.Drop.Category.Area.Commercial", "Item.Drop.Tier.Low"],
        StaticLootAvoidGroups: s_avoidRecipe,
        Tags: s_releaseBaseTags,
        InventoryItemTypeTags: s_recipeTypeTags,
        PickupEffectsImportIndex: -5,
        DropEffectsImportIndex: -4,
        PersistenceDataAssetImportIndex: -13,
        Weight: null,
        Purpose: null,
        MaxStackCount: null,
        CanDrop: null,
        PickupEffectsPath: null,
        DropEffectsPath: null,
        PersistenceDataAssetPath: null);

    /// <summary><c>DA_Item_Recipe_Recipe_StableStock_03</c>.</summary>
    public static ExtractedRecipeBatch10Definition RecipeStableStock03 { get; } = new(
        Name: "Recipe_StableStock_03",
        AssetName: "DA_Item_Recipe_Recipe_StableStock_03",
        DataAssetPackage: "/Game/Pioneer/Items/Recipes/Recipe_StableStock_03/DA_Item_Recipe_Recipe_StableStock_03",
        ItemClass: "/Game/Pioneer/Items/Recipes/Recipe_StableStock_03/BP_Item_Recipe_Recipe_StableStock_03.BP_Item_Recipe_Recipe_StableStock_03_C",
        DefaultPickupMesh: SharedPickupMesh,
        DialogueObjectTag: "DialogueBucketParameter.Item.Recipe.StableStockIIIRecipe",
        ItemCategory: 18,
        DevelopmentAvailability: 2,
        SerialSize: 148,
        DropTags: ["Item.Drop.Type.Recipe", "Item.Drop.Tier.High"],
        StaticLootAvoidGroups: s_avoidRecipeAndEquipment,
        Tags: s_releaseBaseTags,
        InventoryItemTypeTags: s_recipeTypeTags,
        PickupEffectsImportIndex: -5,
        DropEffectsImportIndex: -4,
        PersistenceDataAssetImportIndex: -13,
        Weight: null,
        Purpose: null,
        MaxStackCount: null,
        CanDrop: null,
        PickupEffectsPath: null,
        DropEffectsPath: null,
        PersistenceDataAssetPath: null);

    /// <summary><c>DA_Item_Recipe_Recipe_TaggingGrenade</c>.</summary>
    public static ExtractedRecipeBatch10Definition RecipeTaggingGrenade { get; } = new(
        Name: "Recipe_TaggingGrenade",
        AssetName: "DA_Item_Recipe_Recipe_TaggingGrenade",
        DataAssetPackage: "/Game/Pioneer/Items/Recipes/Recipe_TaggingGrenade/DA_Item_Recipe_Recipe_TaggingGrenade",
        ItemClass: "/Game/Pioneer/Items/Recipes/Recipe_TaggingGrenade/BP_Item_Recipe_Recipe_TaggingGrenade.BP_Item_Recipe_Recipe_TaggingGrenade_C",
        DefaultPickupMesh: SharedPickupMesh,
        DialogueObjectTag: "DialogueBucketParameter.Item.Recipe.TaggingGrenadeRecipe",
        ItemCategory: 18,
        DevelopmentAvailability: 2,
        SerialSize: 164,
        DropTags: ["Item.Drop.Category.Area.Electrical", "Item.Drop.Category.Area.Technological", "Item.Drop.Type.Recipe", "Item.Drop.Tier.Low"],
        StaticLootAvoidGroups: s_avoidRecipeAndEquipment,
        Tags: s_releaseBaseTags,
        InventoryItemTypeTags: s_recipeTypeTags,
        PickupEffectsImportIndex: -5,
        DropEffectsImportIndex: -4,
        PersistenceDataAssetImportIndex: -13,
        Weight: null,
        Purpose: null,
        MaxStackCount: null,
        CanDrop: null,
        PickupEffectsPath: null,
        DropEffectsPath: null,
        PersistenceDataAssetPath: null);

    /// <summary><c>DA_Item_Recipe_Recipe_Tempest</c>.</summary>
    public static ExtractedRecipeBatch10Definition RecipeTempest { get; } = new(
        Name: "Recipe_Tempest",
        AssetName: "DA_Item_Recipe_Recipe_Tempest",
        DataAssetPackage: "/Game/Pioneer/Items/Recipes/Recipe_Tempest/DA_Item_Recipe_Recipe_Tempest",
        ItemClass: "/Game/Pioneer/Items/Recipes/Recipe_Tempest/BP_Item_Recipe_Recipe_Tempest.BP_Item_Recipe_Recipe_Tempest_C",
        DefaultPickupMesh: SharedPickupMesh,
        DialogueObjectTag: "DialogueBucketParameter.Item.Recipe.TempestRecipe",
        ItemCategory: 18,
        DevelopmentAvailability: 2,
        SerialSize: 140,
        DropTags: ["Item.Drop.Type.Recipe", "Item.Drop.Tier.High"],
        StaticLootAvoidGroups: s_avoidRecipe,
        Tags: s_releaseBaseTags,
        InventoryItemTypeTags: s_recipeTypeTags,
        PickupEffectsImportIndex: -5,
        DropEffectsImportIndex: -4,
        PersistenceDataAssetImportIndex: -13,
        Weight: null,
        Purpose: null,
        MaxStackCount: null,
        CanDrop: null,
        PickupEffectsPath: null,
        DropEffectsPath: null,
        PersistenceDataAssetPath: null);

    /// <summary><c>DA_Item_Recipe_Recipe_TriggerNade</c>.</summary>
    public static ExtractedRecipeBatch10Definition RecipeTriggerNade { get; } = new(
        Name: "Recipe_TriggerNade",
        AssetName: "DA_Item_Recipe_Recipe_TriggerNade",
        DataAssetPackage: "/Game/Pioneer/Items/Recipes/Recipe_TriggerNade/DA_Item_Recipe_Recipe_TriggerNade",
        ItemClass: "/Game/Pioneer/Items/Recipes/Recipe_TriggerNade/BP_Item_Recipe_Recipe_TriggerNade.BP_Item_Recipe_Recipe_TriggerNade_C",
        DefaultPickupMesh: SharedPickupMesh,
        DialogueObjectTag: "DialogueBucketParameter.Item.Recipe.TriggerNadeRecipe",
        ItemCategory: 18,
        DevelopmentAvailability: 2,
        SerialSize: 164,
        DropTags: ["Item.Drop.Type.Recipe", "Item.Drop.Category.Area.Mechanical", "Item.Drop.Category.Area.Industrial", "Item.Drop.Tier.Mid"],
        StaticLootAvoidGroups: s_avoidRecipeAndEquipment,
        Tags: s_releaseBaseTags,
        InventoryItemTypeTags: s_recipeTypeTags,
        PickupEffectsImportIndex: -5,
        DropEffectsImportIndex: -4,
        PersistenceDataAssetImportIndex: -13,
        Weight: null,
        Purpose: null,
        MaxStackCount: null,
        CanDrop: null,
        PickupEffectsPath: null,
        DropEffectsPath: null,
        PersistenceDataAssetPath: null);

    /// <summary><c>DA_Item_Recipe_Recipe_VerticalGrip_02</c>.</summary>
    public static ExtractedRecipeBatch10Definition RecipeVerticalGrip02 { get; } = new(
        Name: "Recipe_VerticalGrip_02",
        AssetName: "DA_Item_Recipe_Recipe_VerticalGrip_02",
        DataAssetPackage: "/Game/Pioneer/Items/Recipes/Recipe_VerticalGrip_02/DA_Item_Recipe_Recipe_VerticalGrip_02",
        ItemClass: "/Game/Pioneer/Items/Recipes/Recipe_VerticalGrip_02/BP_Item_Recipe_Recipe_VerticalGrip_02.BP_Item_Recipe_Recipe_VerticalGrip_02_C",
        DefaultPickupMesh: SharedPickupMesh,
        DialogueObjectTag: "DialogueBucketParameter.Item.Recipe.VerticalGripIIRecipe",
        ItemCategory: 18,
        DevelopmentAvailability: 2,
        SerialSize: 156,
        DropTags: ["Item.Drop.Type.Recipe", "Item.Drop.Category.Area.Residential", "Item.Drop.Category.Area.Commercial", "Item.Drop.Tier.Low"],
        StaticLootAvoidGroups: s_avoidRecipe,
        Tags: s_releaseBaseTags,
        InventoryItemTypeTags: s_recipeTypeTags,
        PickupEffectsImportIndex: -5,
        DropEffectsImportIndex: -4,
        PersistenceDataAssetImportIndex: -13,
        Weight: null,
        Purpose: null,
        MaxStackCount: null,
        CanDrop: null,
        PickupEffectsPath: null,
        DropEffectsPath: null,
        PersistenceDataAssetPath: null);

    /// <summary><c>DA_Item_Recipe_Recipe_VerticalGrip_03</c>.</summary>
    public static ExtractedRecipeBatch10Definition RecipeVerticalGrip03 { get; } = new(
        Name: "Recipe_VerticalGrip_03",
        AssetName: "DA_Item_Recipe_Recipe_VerticalGrip_03",
        DataAssetPackage: "/Game/Pioneer/Items/Recipes/Recipe_VerticalGrip_03/DA_Item_Recipe_Recipe_VerticalGrip_03",
        ItemClass: "/Game/Pioneer/Items/Recipes/Recipe_VerticalGrip_03/BP_Item_Recipe_Recipe_VerticalGrip_03.BP_Item_Recipe_Recipe_VerticalGrip_03_C",
        DefaultPickupMesh: SharedPickupMesh,
        DialogueObjectTag: "DialogueBucketParameter.Item.Recipe.VerticalGripIIIRecipe",
        ItemCategory: 18,
        DevelopmentAvailability: 2,
        SerialSize: 164,
        DropTags: ["Item.Drop.Type.Recipe", "Item.Drop.Category.Area.Residential", "Item.Drop.Category.Area.Commercial", "Item.Drop.Tier.Mid"],
        StaticLootAvoidGroups: s_avoidRecipeAndEquipment,
        Tags: s_releaseBaseTags,
        InventoryItemTypeTags: s_recipeTypeTags,
        PickupEffectsImportIndex: -5,
        DropEffectsImportIndex: -4,
        PersistenceDataAssetImportIndex: -13,
        Weight: null,
        Purpose: null,
        MaxStackCount: null,
        CanDrop: null,
        PickupEffectsPath: null,
        DropEffectsPath: null,
        PersistenceDataAssetPath: null);

    /// <summary><c>DA_Item_Recipe_Recipe_VitaShot</c>.</summary>
    public static ExtractedRecipeBatch10Definition RecipeVitaShot { get; } = new(
        Name: "Recipe_VitaShot",
        AssetName: "DA_Item_Recipe_Recipe_VitaShot",
        DataAssetPackage: "/Game/Pioneer/Items/Recipes/Recipe_VitaShot/DA_Item_Recipe_Recipe_VitaShot",
        ItemClass: "/Game/Pioneer/Items/Recipes/Recipe_VitaShot/BP_Item_Recipe_Recipe_VitaShot.BP_Item_Recipe_Recipe_VitaShot_C",
        DefaultPickupMesh: SharedPickupMesh,
        DialogueObjectTag: "DialogueBucketParameter.Item.Recipe.VitaShotRecipe",
        ItemCategory: 18,
        DevelopmentAvailability: 2,
        SerialSize: 148,
        DropTags: ["Item.Drop.Category.Area.Medical", "Item.Drop.Type.Recipe", "Item.Drop.Tier.Mid"],
        StaticLootAvoidGroups: s_avoidRecipe,
        Tags: s_releaseBaseTags,
        InventoryItemTypeTags: s_recipeTypeTags,
        PickupEffectsImportIndex: -5,
        DropEffectsImportIndex: -4,
        PersistenceDataAssetImportIndex: -13,
        Weight: null,
        Purpose: null,
        MaxStackCount: null,
        CanDrop: null,
        PickupEffectsPath: null,
        DropEffectsPath: null,
        PersistenceDataAssetPath: null);

    /// <summary><c>DA_Item_Recipe_Recipe_VitaSpray</c>.</summary>
    public static ExtractedRecipeBatch10Definition RecipeVitaSpray { get; } = new(
        Name: "Recipe_VitaSpray",
        AssetName: "DA_Item_Recipe_Recipe_VitaSpray",
        DataAssetPackage: "/Game/Pioneer/Items/Recipes/Recipe_VitaSpray/DA_Item_Recipe_Recipe_VitaSpray",
        ItemClass: "/Game/Pioneer/Items/Recipes/Recipe_VitaSpray/BP_Item_Recipe_Recipe_VitaSpray.BP_Item_Recipe_Recipe_VitaSpray_C",
        DefaultPickupMesh: SharedPickupMesh,
        DialogueObjectTag: "DialogueBucketParameter.Item.Recipe.VitaSprayRecipe",
        ItemCategory: 18,
        DevelopmentAvailability: 2,
        SerialSize: 156,
        DropTags: ["Item.Drop.Category.Area.Medical", "Item.Drop.Type.Recipe", "Item.Drop.Tier.Mid"],
        StaticLootAvoidGroups: s_avoidRecipeAndEquipment,
        Tags: s_releaseBaseTags,
        InventoryItemTypeTags: s_recipeTypeTags,
        PickupEffectsImportIndex: -5,
        DropEffectsImportIndex: -4,
        PersistenceDataAssetImportIndex: -13,
        Weight: null,
        Purpose: null,
        MaxStackCount: null,
        CanDrop: null,
        PickupEffectsPath: null,
        DropEffectsPath: null,
        PersistenceDataAssetPath: null);

    /// <summary><c>DA_Item_Recipe_Recipe_Vulcano</c>.</summary>
    public static ExtractedRecipeBatch10Definition RecipeVulcano { get; } = new(
        Name: "Recipe_Vulcano",
        AssetName: "DA_Item_Recipe_Recipe_Vulcano",
        DataAssetPackage: "/Game/Pioneer/Items/Recipes/Recipe_Vulcano/DA_Item_Recipe_Recipe_Vulcano",
        ItemClass: "/Game/Pioneer/Items/Recipes/Recipe_Vulcano/BP_Item_Recipe_Recipe_Vulcano.BP_Item_Recipe_Recipe_Vulcano_C",
        DefaultPickupMesh: SharedPickupMesh,
        DialogueObjectTag: "DialogueBucketParameter.Item.Recipe.VulcanoRecipe",
        ItemCategory: 18,
        DevelopmentAvailability: 2,
        SerialSize: 140,
        DropTags: ["Item.Drop.Type.Recipe", "Item.Drop.Tier.High"],
        StaticLootAvoidGroups: s_avoidRecipe,
        Tags: s_releaseBaseTags,
        InventoryItemTypeTags: s_recipeTypeTags,
        PickupEffectsImportIndex: -5,
        DropEffectsImportIndex: -4,
        PersistenceDataAssetImportIndex: -13,
        Weight: null,
        Purpose: null,
        MaxStackCount: null,
        CanDrop: null,
        PickupEffectsPath: null,
        DropEffectsPath: null,
        PersistenceDataAssetPath: null);

    /// <summary>All ten extracted recipe item definitions in batch 10.</summary>
    public static ImmutableArray<ExtractedRecipeBatch10Definition> All { get; } =
    [
        RecipeStableStock02,
        RecipeStableStock03,
        RecipeTaggingGrenade,
        RecipeTempest,
        RecipeTriggerNade,
        RecipeVerticalGrip02,
        RecipeVerticalGrip03,
        RecipeVitaShot,
        RecipeVitaSpray,
        RecipeVulcano,
    ];
}
