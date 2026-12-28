using System.Collections.Immutable;

namespace Ares.Structs.Game.Inventory;

/// <summary>
/// Verified cooked properties for an extracted batch-6 recipe <c>ItemDataAsset</c>
/// (<c>DA_Item_Recipe_Recipe_*</c>). Fields absent from an asset or referencing unresolved imports remain
/// explicitly <c>null</c>.
/// </summary>
public sealed record ExtractedRecipeBatch6Definition(
    string Name,
    string DataAssetPackage,
    string ItemClass,
    string DefaultPickupMesh,
    int ItemCategory,
    int DevelopmentAvailability,
    string DialogueObjectTag,
    ImmutableArray<string>? DropTags,
    ImmutableArray<string>? StaticLootAvoidGroups,
    ImmutableArray<string> Tags,
    ImmutableArray<string> InventoryItemTypeTags,
    bool? CanDrop,
    double? Weight,
    int? Purpose,
    int? MaxStackCount,
    string? PickupEffectsPath,
    string? DropEffectsPath,
    string? PersistenceDataAssetPath,
    string? TrailingUnverifiedPayload);

/// <summary>
/// Verified recipe item definitions (batch 6) extracted from cooked Arc Raiders 2.3.0
/// (UE 5.7.4, CL1438640) assets. Absent or unresolved fields remain explicitly <c>null</c>.
/// </summary>
public static class ExtractedRecipesBatch6Catalog
{
    private const string SharedRecipeMesh = "/Game/Pioneer/Items/Recipes/Shared/SM_Recipes_01_A.SM_Recipes_01_A";

    private static readonly ImmutableArray<string> s_recipeOnlyAvoidGroups = ["Item.Drop.Type.Recipe"];
    private static readonly ImmutableArray<string> s_recipeAndEquipmentAvoidGroups = ["Item.Drop.Type.Recipe", "Item.Drop.Type.Equipment"];
    private static readonly ImmutableArray<string> s_releaseBaseTags = ["Online.Release.Base"];
    private static readonly ImmutableArray<string> s_recipeTypeTags = ["Inventory.ItemType.Recipe"];

    /// <summary>Barricade Kit Recipe — <c>DA_Item_Recipe_Recipe_BarricadeKit</c>.</summary>
    public static ExtractedRecipeBatch6Definition RecipeBarricadeKit { get; } = new(
        Name: "Recipe_BarricadeKit",
        DataAssetPackage: "/Game/Pioneer/Items/Recipes/Recipe_BarricadeKit/DA_Item_Recipe_Recipe_BarricadeKit",
        ItemClass: "/Game/Pioneer/Items/Recipes/Recipe_BarricadeKit/BP_Item_Recipe_Recipe_BarricadeKit.BP_Item_Recipe_Recipe_BarricadeKit_C",
        DefaultPickupMesh: SharedRecipeMesh,
        ItemCategory: 18,
        DevelopmentAvailability: 2,
        DialogueObjectTag: "DialogueBucketParameter.Item.Recipe.BarricadeKitRecipe",
        DropTags: ["Item.Drop.Category.Area.Electrical", "Item.Drop.Category.Area.Technological", "Item.Drop.Type.Recipe", "Item.Drop.Tier.Low"],
        StaticLootAvoidGroups: s_recipeAndEquipmentAvoidGroups,
        Tags: s_releaseBaseTags,
        InventoryItemTypeTags: s_recipeTypeTags,
        CanDrop: null,
        Weight: null,
        Purpose: null,
        MaxStackCount: null,
        PickupEffectsPath: null,
        DropEffectsPath: null,
        PersistenceDataAssetPath: null,
        TrailingUnverifiedPayload: null);

    /// <summary>Blaze Grenade Recipe — <c>DA_Item_Recipe_Recipe_BlazeGrenade</c>.</summary>
    public static ExtractedRecipeBatch6Definition RecipeBlazeGrenade { get; } = new(
        Name: "Recipe_BlazeGrenade",
        DataAssetPackage: "/Game/Pioneer/Items/Recipes/Recipe_BlazeGrenade/DA_Item_Recipe_Recipe_BlazeGrenade",
        ItemClass: "/Game/Pioneer/Items/Recipes/Recipe_BlazeGrenade/BP_Item_Recipe_Recipe_BlazeGrenade.BP_Item_Recipe_Recipe_BlazeGrenade_C",
        DefaultPickupMesh: SharedRecipeMesh,
        ItemCategory: 18,
        DevelopmentAvailability: 2,
        DialogueObjectTag: "DialogueBucketParameter.Item.Recipe.BlazeGrenadeRecipe",
        DropTags: ["Item.Drop.Type.Recipe", "Item.Drop.Category.Area.Mechanical", "Item.Drop.Category.Area.Industrial", "Item.Drop.Tier.Mid"],
        StaticLootAvoidGroups: null,
        Tags: s_releaseBaseTags,
        InventoryItemTypeTags: s_recipeTypeTags,
        CanDrop: null,
        Weight: null,
        Purpose: null,
        MaxStackCount: null,
        PickupEffectsPath: null,
        DropEffectsPath: null,
        PersistenceDataAssetPath: null,
        TrailingUnverifiedPayload: null);

    /// <summary>Bobcat Recipe — <c>DA_Item_Recipe_Recipe_Bobcat</c>.</summary>
    public static ExtractedRecipeBatch6Definition RecipeBobcat { get; } = new(
        Name: "Recipe_Bobcat",
        DataAssetPackage: "/Game/Pioneer/Items/Recipes/Recipe_Bobcat/DA_Item_Recipe_Recipe_Bobcat",
        ItemClass: "/Game/Pioneer/Items/Recipes/Recipe_Bobcat/BP_Item_Recipe_Recipe_Bobcat.BP_Item_Recipe_Recipe_Bobcat_C",
        DefaultPickupMesh: SharedRecipeMesh,
        ItemCategory: 18,
        DevelopmentAvailability: 2,
        DialogueObjectTag: "DialogueBucketParameter.Item.Recipe.BobcatRecipe",
        DropTags: ["Item.Drop.Type.Recipe", "Item.Drop.Tier.High"],
        StaticLootAvoidGroups: s_recipeOnlyAvoidGroups,
        Tags: s_releaseBaseTags,
        InventoryItemTypeTags: s_recipeTypeTags,
        CanDrop: null,
        Weight: null,
        Purpose: null,
        MaxStackCount: null,
        PickupEffectsPath: null,
        DropEffectsPath: null,
        PersistenceDataAssetPath: null,
        TrailingUnverifiedPayload: null);

    /// <summary>Osprey Recipe — <c>DA_Item_Recipe_Recipe_BoltActionMedium</c>.</summary>
    public static ExtractedRecipeBatch6Definition RecipeBoltActionMedium { get; } = new(
        Name: "Recipe_BoltActionMedium",
        DataAssetPackage: "/Game/Pioneer/Items/Recipes/Recipe_BoltActionMedium/DA_Item_Recipe_Recipe_BoltActionMedium",
        ItemClass: "/Game/Pioneer/Items/Recipes/Recipe_BoltActionMedium/BP_Item_Recipe_Recipe_BoltActionMedium.BP_Item_Recipe_Recipe_BoltActionMedium_C",
        DefaultPickupMesh: SharedRecipeMesh,
        ItemCategory: 18,
        DevelopmentAvailability: 2,
        DialogueObjectTag: "DialogueBucketParameter.Item.Recipe.OspreyRecipe",
        DropTags: ["Item.Drop.Type.Recipe", "Item.Drop.Category.Area.Raider", "Item.Drop.Tier.Mid"],
        StaticLootAvoidGroups: s_recipeAndEquipmentAvoidGroups,
        Tags: s_releaseBaseTags,
        InventoryItemTypeTags: s_recipeTypeTags,
        CanDrop: null,
        Weight: null,
        Purpose: null,
        MaxStackCount: null,
        PickupEffectsPath: null,
        DropEffectsPath: null,
        PersistenceDataAssetPath: null,
        TrailingUnverifiedPayload: null);

    /// <summary>Burletta Recipe — <c>DA_Item_Recipe_Recipe_Burletta</c>.</summary>
    public static ExtractedRecipeBatch6Definition RecipeBurletta { get; } = new(
        Name: "Recipe_Burletta",
        DataAssetPackage: "/Game/Pioneer/Items/Recipes/Recipe_Burletta/DA_Item_Recipe_Recipe_Burletta",
        ItemClass: "/Game/Pioneer/Items/Recipes/Recipe_Burletta/BP_Item_Recipe_Recipe_Burletta.BP_Item_Recipe_Recipe_Burletta_C",
        DefaultPickupMesh: SharedRecipeMesh,
        ItemCategory: 18,
        DevelopmentAvailability: 2,
        DialogueObjectTag: "DialogueBucketParameter.Item.Recipe.BurlettaRecipe",
        DropTags: null,
        StaticLootAvoidGroups: s_recipeOnlyAvoidGroups,
        Tags: s_releaseBaseTags,
        InventoryItemTypeTags: s_recipeTypeTags,
        CanDrop: false,
        Weight: null,
        Purpose: null,
        MaxStackCount: null,
        PickupEffectsPath: null,
        DropEffectsPath: null,
        PersistenceDataAssetPath: null,
        TrailingUnverifiedPayload: null);

    /// <summary>Compensator II Recipe — <c>DA_Item_Recipe_Recipe_Compensator_02</c>.</summary>
    public static ExtractedRecipeBatch6Definition RecipeCompensator02 { get; } = new(
        Name: "Recipe_Compensator_02",
        DataAssetPackage: "/Game/Pioneer/Items/Recipes/Recipe_Compensator_02/DA_Item_Recipe_Recipe_Compensator_02",
        ItemClass: "/Game/Pioneer/Items/Recipes/Recipe_Compensator_02/BP_Item_Recipe_Recipe_Compensator_02.BP_Item_Recipe_Recipe_Compensator_02_C",
        DefaultPickupMesh: SharedRecipeMesh,
        ItemCategory: 18,
        DevelopmentAvailability: 2,
        DialogueObjectTag: "DialogueBucketParameter.Item.Recipe.CompensatorIIRecipe",
        DropTags: ["Item.Drop.Type.Recipe", "Item.Drop.Category.Area.Residential", "Item.Drop.Category.Area.Commercial", "Item.Drop.Tier.Low"],
        StaticLootAvoidGroups: s_recipeOnlyAvoidGroups,
        Tags: s_releaseBaseTags,
        InventoryItemTypeTags: s_recipeTypeTags,
        CanDrop: null,
        Weight: null,
        Purpose: null,
        MaxStackCount: null,
        PickupEffectsPath: null,
        DropEffectsPath: null,
        PersistenceDataAssetPath: null,
        TrailingUnverifiedPayload: null);

    /// <summary>Compensator III Recipe — <c>DA_Item_Recipe_Recipe_Compensator_03</c>.</summary>
    public static ExtractedRecipeBatch6Definition RecipeCompensator03 { get; } = new(
        Name: "Recipe_Compensator_03",
        DataAssetPackage: "/Game/Pioneer/Items/Recipes/Recipe_Compensator_03/DA_Item_Recipe_Recipe_Compensator_03",
        ItemClass: "/Game/Pioneer/Items/Recipes/Recipe_Compensator_03/BP_Item_Recipe_Recipe_Compensator_03.BP_Item_Recipe_Recipe_Compensator_03_C",
        DefaultPickupMesh: SharedRecipeMesh,
        ItemCategory: 18,
        DevelopmentAvailability: 2,
        DialogueObjectTag: "DialogueBucketParameter.Item.Recipe.CompensatorIIIRecipe",
        DropTags: ["Item.Drop.Type.Recipe", "Item.Drop.Tier.High"],
        StaticLootAvoidGroups: s_recipeOnlyAvoidGroups,
        Tags: s_releaseBaseTags,
        InventoryItemTypeTags: s_recipeTypeTags,
        CanDrop: null,
        Weight: null,
        Purpose: null,
        MaxStackCount: null,
        PickupEffectsPath: null,
        DropEffectsPath: null,
        PersistenceDataAssetPath: null,
        TrailingUnverifiedPayload: null);

    /// <summary>Defibrillator Recipe — <c>DA_Item_Recipe_Recipe_Defib</c>.</summary>
    public static ExtractedRecipeBatch6Definition RecipeDefib { get; } = new(
        Name: "Recipe_Defib",
        DataAssetPackage: "/Game/Pioneer/Items/Recipes/Recipe_Defib/DA_Item_Recipe_Recipe_Defib",
        ItemClass: "/Game/Pioneer/Items/Recipes/Recipe_Defib/BP_Item_Recipe_Recipe_Defib.BP_Item_Recipe_Recipe_Defib_C",
        DefaultPickupMesh: SharedRecipeMesh,
        ItemCategory: 18,
        DevelopmentAvailability: 2,
        DialogueObjectTag: "DialogueBucketParameter.Item.Recipe.DefibrillatorRecipe",
        DropTags: ["Item.Drop.Category.Area.Medical", "Item.Drop.Type.Recipe", "Item.Drop.Tier.Low"],
        StaticLootAvoidGroups: s_recipeAndEquipmentAvoidGroups,
        Tags: s_releaseBaseTags,
        InventoryItemTypeTags: s_recipeTypeTags,
        CanDrop: null,
        Weight: null,
        Purpose: null,
        MaxStackCount: null,
        PickupEffectsPath: null,
        DropEffectsPath: null,
        PersistenceDataAssetPath: null,
        TrailingUnverifiedPayload: null);

    /// <summary>Door Blocker Recipe — <c>DA_Item_Recipe_Recipe_DoorBlocker</c>.</summary>
    public static ExtractedRecipeBatch6Definition RecipeDoorBlocker { get; } = new(
        Name: "Recipe_DoorBlocker",
        DataAssetPackage: "/Game/Pioneer/Items/Recipes/Recipe_DoorBlocker/DA_Item_Recipe_Recipe_DoorBlocker",
        ItemClass: "/Game/Pioneer/Items/Recipes/Recipe_DoorBlocker/BP_Item_Recipe_Recipe_DoorBlocker.BP_Item_Recipe_Recipe_DoorBlocker_C",
        DefaultPickupMesh: SharedRecipeMesh,
        ItemCategory: 18,
        DevelopmentAvailability: 2,
        DialogueObjectTag: "DialogueBucketParameter.Item.Recipe.DoorBlockerRecipe",
        DropTags: ["Item.Drop.Category.Area.Electrical", "Item.Drop.Category.Area.Technological", "Item.Drop.Type.Recipe"],
        StaticLootAvoidGroups: s_recipeAndEquipmentAvoidGroups,
        Tags: s_releaseBaseTags,
        InventoryItemTypeTags: s_recipeTypeTags,
        CanDrop: false,
        Weight: null,
        Purpose: null,
        MaxStackCount: null,
        PickupEffectsPath: null,
        DropEffectsPath: null,
        PersistenceDataAssetPath: null,
        TrailingUnverifiedPayload: null);

    /// <summary>Equalizer Recipe — <c>DA_Item_Recipe_Recipe_Equlizer</c>.</summary>
    public static ExtractedRecipeBatch6Definition RecipeEqulizer { get; } = new(
        Name: "Recipe_Equlizer",
        DataAssetPackage: "/Game/Pioneer/Items/Recipes/Recipe_Equlizer/DA_Item_Recipe_Recipe_Equlizer",
        ItemClass: "/Game/Pioneer/Items/Recipes/Recipe_Equlizer/BP_Item_Recipe_Recipe_Equlizer.BP_Item_Recipe_Recipe_Equlizer_C",
        DefaultPickupMesh: SharedRecipeMesh,
        ItemCategory: 18,
        DevelopmentAvailability: 2,
        DialogueObjectTag: "DialogueBucketParameter.Item.Recipe.EqualizerRecipe",
        DropTags: ["Item.Drop.Type.Recipe", "Item.Drop.Tier.High"],
        StaticLootAvoidGroups: s_recipeOnlyAvoidGroups,
        Tags: s_releaseBaseTags,
        InventoryItemTypeTags: s_recipeTypeTags,
        CanDrop: null,
        Weight: null,
        Purpose: null,
        MaxStackCount: null,
        PickupEffectsPath: null,
        DropEffectsPath: null,
        PersistenceDataAssetPath: null,
        TrailingUnverifiedPayload: null);

    /// <summary>All 10 extracted batch-6 recipe item definitions.</summary>
    public static ImmutableArray<ExtractedRecipeBatch6Definition> All { get; } =
    [
        RecipeBarricadeKit,
        RecipeBlazeGrenade,
        RecipeBobcat,
        RecipeBoltActionMedium,
        RecipeBurletta,
        RecipeCompensator02,
        RecipeCompensator03,
        RecipeDefib,
        RecipeDoorBlocker,
        RecipeEqulizer,
    ];
}
