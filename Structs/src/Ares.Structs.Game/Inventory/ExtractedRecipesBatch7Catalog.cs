using System.Collections.Immutable;

namespace Ares.Structs.Game.Inventory;

/// <summary>
/// Verified cooked properties for an extracted batch-7 recipe <c>ItemDataAsset</c>
/// (<c>DA_Item_Recipe_Recipe_*</c>). Fields absent from an asset or referencing unresolved imports remain
/// explicitly <c>null</c>.
/// </summary>
public sealed record ExtractedRecipeBatch7Definition(
    string Name,
    string DataAssetPackage,
    string ItemClass,
    string DefaultPickupMesh,
    int ItemCategory,
    int DevelopmentAvailability,
    string DialogueObjectTag,
    ImmutableArray<string> DropTags,
    ImmutableArray<string> StaticLootAvoidGroups,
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
/// Verified recipe item definitions (batch 7) extracted from cooked Arc Raiders 2.3.0
/// (UE 5.7.4, CL1438640) assets. Absent or unresolved fields remain explicitly <c>null</c>.
/// </summary>
public static class ExtractedRecipesBatch7Catalog
{
    private const string SharedRecipeMesh = "/Game/Pioneer/Items/Recipes/Shared/SM_Recipes_01_A.SM_Recipes_01_A";

    private static readonly ImmutableArray<string> s_recipeOnlyAvoidGroups = ["Item.Drop.Type.Recipe"];
    private static readonly ImmutableArray<string> s_recipeAndEquipmentAvoidGroups = ["Item.Drop.Type.Recipe", "Item.Drop.Type.Equipment"];
    private static readonly ImmutableArray<string> s_magTier2DropTags =
    [
        "Item.Drop.Type.Recipe",
        "Item.Drop.Category.Area.Residential",
        "Item.Drop.Category.Area.Commercial",
        "Item.Drop.Tier.Low",
    ];
    private static readonly ImmutableArray<string> s_recipeHighDropTags = ["Item.Drop.Type.Recipe", "Item.Drop.Tier.High"];
    private static readonly ImmutableArray<string> s_releaseBaseTags = ["Online.Release.Base"];
    private static readonly ImmutableArray<string> s_recipeTypeTags = ["Inventory.ItemType.Recipe"];

    /// <summary>Extended Barrel Recipe — <c>DA_Item_Recipe_Recipe_ExtendedBarrel</c>.</summary>
    public static ExtractedRecipeBatch7Definition RecipeExtendedBarrel { get; } = new(
        Name: "Recipe_ExtendedBarrel",
        DataAssetPackage: "/Game/Pioneer/Items/Recipes/Recipe_ExtendedBarrel/DA_Item_Recipe_Recipe_ExtendedBarrel",
        ItemClass: "/Game/Pioneer/Items/Recipes/Recipe_ExtendedBarrel/BP_Item_Recipe_Recipe_ExtendedBarrel.BP_Item_Recipe_Recipe_ExtendedBarrel_C",
        DefaultPickupMesh: SharedRecipeMesh,
        ItemCategory: 18,
        DevelopmentAvailability: 2,
        DialogueObjectTag: "DialogueBucketParameter.Item.Recipe.ExtendedBarrelRecipe",
        DropTags: s_recipeHighDropTags,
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

    /// <summary>Extended Light Mag II Recipe — <c>DA_Item_Recipe_Recipe_ExtendedLightMag_02</c>.</summary>
    public static ExtractedRecipeBatch7Definition RecipeExtendedLightMag02 { get; } = new(
        Name: "Recipe_ExtendedLightMag_02",
        DataAssetPackage: "/Game/Pioneer/Items/Recipes/Recipe_ExtendedLightMag_02/DA_Item_Recipe_Recipe_ExtendedLightMag_02",
        ItemClass: "/Game/Pioneer/Items/Recipes/Recipe_ExtendedLightMag_02/BP_Item_Recipe_Recipe_ExtendedLightMag_02.BP_Item_Recipe_Recipe_ExtendedLightMag_02_C",
        DefaultPickupMesh: SharedRecipeMesh,
        ItemCategory: 18,
        DevelopmentAvailability: 2,
        DialogueObjectTag: "DialogueBucketParameter.Item.Recipe.ExtendedLightMagIIRecipe",
        DropTags: s_magTier2DropTags,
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

    /// <summary>Extended Light Mag III Recipe — <c>DA_Item_Recipe_Recipe_ExtendedLightMag_03</c>.</summary>
    public static ExtractedRecipeBatch7Definition RecipeExtendedLightMag03 { get; } = new(
        Name: "Recipe_ExtendedLightMag_03",
        DataAssetPackage: "/Game/Pioneer/Items/Recipes/Recipe_ExtendedLightMag_03/DA_Item_Recipe_Recipe_ExtendedLightMag_03",
        ItemClass: "/Game/Pioneer/Items/Recipes/Recipe_ExtendedLightMag_03/BP_Item_Recipe_Recipe_ExtendedLightMag_03.BP_Item_Recipe_Recipe_ExtendedLightMag_03_C",
        DefaultPickupMesh: SharedRecipeMesh,
        ItemCategory: 18,
        DevelopmentAvailability: 2,
        DialogueObjectTag: "DialogueBucketParameter.Item.Recipe.ExtendedLightMagIIIRecipe",
        DropTags: s_recipeHighDropTags,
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

    /// <summary>Extended Medium Mag II Recipe — <c>DA_Item_Recipe_Recipe_ExtendedMediumMag_02</c>.</summary>
    public static ExtractedRecipeBatch7Definition RecipeExtendedMediumMag02 { get; } = new(
        Name: "Recipe_ExtendedMediumMag_02",
        DataAssetPackage: "/Game/Pioneer/Items/Recipes/Recipe_ExtendedMediumMag_02/DA_Item_Recipe_Recipe_ExtendedMediumMag_02",
        ItemClass: "/Game/Pioneer/Items/Recipes/Recipe_ExtendedMediumMag_02/BP_Item_Recipe_Recipe_ExtendedMediumMag_02.BP_Item_Recipe_Recipe_ExtendedMediumMag_02_C",
        DefaultPickupMesh: SharedRecipeMesh,
        ItemCategory: 18,
        DevelopmentAvailability: 2,
        DialogueObjectTag: "DialogueBucketParameter.Item.Recipe.ExtendedMediumMagIIRecipe",
        DropTags: s_magTier2DropTags,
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

    /// <summary>Extended Medium Mag III Recipe — <c>DA_Item_Recipe_Recipe_ExtendedMediumMag_03</c>.</summary>
    public static ExtractedRecipeBatch7Definition RecipeExtendedMediumMag03 { get; } = new(
        Name: "Recipe_ExtendedMediumMag_03",
        DataAssetPackage: "/Game/Pioneer/Items/Recipes/Recipe_ExtendedMediumMag_03/DA_Item_Recipe_Recipe_ExtendedMediumMag_03",
        ItemClass: "/Game/Pioneer/Items/Recipes/Recipe_ExtendedMediumMag_03/BP_Item_Recipe_Recipe_ExtendedMediumMag_03.BP_Item_Recipe_Recipe_ExtendedMediumMag_03_C",
        DefaultPickupMesh: SharedRecipeMesh,
        ItemCategory: 18,
        DevelopmentAvailability: 2,
        DialogueObjectTag: "DialogueBucketParameter.Item.Recipe.ExtendedMediumMagIIIRecipe",
        DropTags: s_recipeHighDropTags,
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

    /// <summary>Extended Shotgun Mag II Recipe — <c>DA_Item_Recipe_Recipe_ExtendedShotgunMag_02</c>.</summary>
    public static ExtractedRecipeBatch7Definition RecipeExtendedShotgunMag02 { get; } = new(
        Name: "Recipe_ExtendedShotgunMag_02",
        DataAssetPackage: "/Game/Pioneer/Items/Recipes/Recipe_ExtendedShotgunMag_02/DA_Item_Recipe_Recipe_ExtendedShotgunMag_02",
        ItemClass: "/Game/Pioneer/Items/Recipes/Recipe_ExtendedShotgunMag_02/BP_Item_Recipe_Recipe_ExtendedShotgunMag_02.BP_Item_Recipe_Recipe_ExtendedShotgunMag_02_C",
        DefaultPickupMesh: SharedRecipeMesh,
        ItemCategory: 18,
        DevelopmentAvailability: 2,
        DialogueObjectTag: "DialogueBucketParameter.Item.Recipe.ExtendedShotgunMagIIRecipe",
        DropTags: s_magTier2DropTags,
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

    /// <summary>Extended Shotgun Mag III Recipe — <c>DA_Item_Recipe_Recipe_ExtendedShotgunMag_03</c>.</summary>
    public static ExtractedRecipeBatch7Definition RecipeExtendedShotgunMag03 { get; } = new(
        Name: "Recipe_ExtendedShotgunMag_03",
        DataAssetPackage: "/Game/Pioneer/Items/Recipes/Recipe_ExtendedShotgunMag_03/DA_Item_Recipe_Recipe_ExtendedShotgunMag_03",
        ItemClass: "/Game/Pioneer/Items/Recipes/Recipe_ExtendedShotgunMag_03/BP_Item_Recipe_Recipe_ExtendedShotgunMag_03.BP_Item_Recipe_Recipe_ExtendedShotgunMag_03_C",
        DefaultPickupMesh: SharedRecipeMesh,
        ItemCategory: 18,
        DevelopmentAvailability: 2,
        DialogueObjectTag: "DialogueBucketParameter.Item.Recipe.ExtendedShotgunMagIIIRecipe",
        DropTags: s_recipeHighDropTags,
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

    /// <summary>Remote Raider Flare Recipe — <c>DA_Item_Recipe_Recipe_FlareTrap</c>.</summary>
    public static ExtractedRecipeBatch7Definition RecipeFlareTrap { get; } = new(
        Name: "Recipe_FlareTrap",
        DataAssetPackage: "/Game/Pioneer/Items/Recipes/Recipe_FlareTrap/DA_Item_Recipe_Recipe_FlareTrap",
        ItemClass: "/Game/Pioneer/Items/Recipes/Recipe_FlareTrap/BP_Item_Recipe_Recipe_FlareTrap.BP_Item_Recipe_Recipe_FlareTrap_C",
        DefaultPickupMesh: SharedRecipeMesh,
        ItemCategory: 18,
        DevelopmentAvailability: 2,
        DialogueObjectTag: "DialogueBucketParameter.Item.Recipe.RemoteRaiderFlareRecipe",
        DropTags: ["Item.Drop.Category.Area.Electrical", "Item.Drop.Category.Area.Technological", "Item.Drop.Type.Recipe", "Item.Drop.Tier.Low"],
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

    /// <summary>Heavy Gun Parts Recipe — <c>DA_Item_Recipe_Recipe_HeavyGunParts</c>.</summary>
    public static ExtractedRecipeBatch7Definition RecipeHeavyGunParts { get; } = new(
        Name: "Recipe_HeavyGunParts",
        DataAssetPackage: "/Game/Pioneer/Items/Recipes/Recipe_HeavyGunParts/DA_Item_Recipe_Recipe_HeavyGunParts",
        ItemClass: "/Game/Pioneer/Items/Recipes/Recipe_HeavyGunParts/BP_Item_Recipe_Recipe_HeavyGunParts.BP_Item_Recipe_Recipe_HeavyGunParts_C",
        DefaultPickupMesh: SharedRecipeMesh,
        ItemCategory: 18,
        DevelopmentAvailability: 2,
        DialogueObjectTag: "DialogueBucketParameter.Item.Recipe.HeavyGunPartsRecipe",
        DropTags: ["Item.Drop.Category.Area.Raider", "Item.Drop.Type.Recipe", "Item.Drop.Tier.Low"],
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

    /// <summary>Venator Recipe — <c>DA_Item_Recipe_Recipe_HiPowerPistol</c>.</summary>
    public static ExtractedRecipeBatch7Definition RecipeHiPowerPistol { get; } = new(
        Name: "Recipe_HiPowerPistol",
        DataAssetPackage: "/Game/Pioneer/Items/Recipes/Recipe_HiPowerPistol/DA_Item_Recipe_Recipe_HiPowerPistol",
        ItemClass: "/Game/Pioneer/Items/Recipes/Recipe_HiPowerPistol/BP_Item_Recipe_Recipe_HiPowerPistol.BP_Item_Recipe_Recipe_HiPowerPistol_C",
        DefaultPickupMesh: SharedRecipeMesh,
        ItemCategory: 18,
        DevelopmentAvailability: 2,
        DialogueObjectTag: "DialogueBucketParameter.Item.Recipe.VenatorRecipe",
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

    /// <summary>All 10 extracted batch-7 recipe item definitions.</summary>
    public static ImmutableArray<ExtractedRecipeBatch7Definition> All { get; } =
    [
        RecipeExtendedBarrel,
        RecipeExtendedLightMag02,
        RecipeExtendedLightMag03,
        RecipeExtendedMediumMag02,
        RecipeExtendedMediumMag03,
        RecipeExtendedShotgunMag02,
        RecipeExtendedShotgunMag03,
        RecipeFlareTrap,
        RecipeHeavyGunParts,
        RecipeHiPowerPistol,
    ];
}
