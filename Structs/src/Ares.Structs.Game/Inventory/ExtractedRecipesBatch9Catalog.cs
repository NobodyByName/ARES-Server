using System.Collections.Immutable;

namespace Ares.Structs.Game.Inventory;

/// <summary>
/// Verified cooked properties for an extracted <c>DA_Item_Recipe_*</c> asset from
/// <c>next-batch-recipes-9.json</c>. Absent, null, and unresolved fields remain explicitly <c>null</c>.
/// </summary>
/// <param name="Name">Short technical recipe name (for example <c>Recipe_MuzzleBrake_02</c>).</param>
/// <param name="PackagePath">Unreal package path of the <c>DA_Item_*</c> asset.</param>
/// <param name="ItemClass">Soft class path of <c>ItemClass</c>.</param>
/// <param name="DefaultPickupMesh">Soft object path of <c>DefaultPickupMesh</c>.</param>
/// <param name="Weight">Serialized <c>Weight</c>, or <c>null</c> when absent.</param>
/// <param name="ItemCategory">Serialized <c>ItemCategory</c> enum value.</param>
/// <param name="Purpose">Serialized <c>Purpose</c> enum value, or <c>null</c> when absent.</param>
/// <param name="DevelopmentAvailability">Serialized <c>DevelopmentAvailability</c> enum value.</param>
/// <param name="CanDrop">Serialized <c>CanDrop</c>, or <c>null</c> when absent.</param>
/// <param name="DialogueObjectTag">Serialized <c>DialogueObjectTag.TagName</c>.</param>
/// <param name="DropTags">Serialized <c>DropTags</c> gameplay tags.</param>
/// <param name="StaticLootAvoidGroups">Serialized <c>StaticLootAvoidGroups</c> gameplay tags.</param>
/// <param name="InventoryItemTypeTags">Serialized <c>InventoryItemTypeTags</c> gameplay tags.</param>
/// <param name="Tags">Serialized <c>Tags</c> gameplay tags.</param>
/// <param name="PickupEffectsImport">Unresolved raw import index of <c>PickupEffects</c>.</param>
/// <param name="DropEffectsImport">Unresolved raw import index of <c>DropEffects</c>.</param>
/// <param name="PersistenceDataAssetImport">Unresolved raw import index of <c>PersistenceDataAsset</c>.</param>
/// <param name="DataAssetReadComplete">Whether the <c>ItemDataAsset</c> export decoded completely.</param>
/// <param name="TrailingUnverifiedPayload">Explicit placeholder for undecoded fields; always <c>null</c>.</param>
public sealed record ExtractedRecipeBatch9Definition(
    string Name,
    string PackagePath,
    string ItemClass,
    string DefaultPickupMesh,
    double? Weight,
    int ItemCategory,
    int? Purpose,
    int DevelopmentAvailability,
    bool? CanDrop,
    string DialogueObjectTag,
    ImmutableArray<string> DropTags,
    ImmutableArray<string> StaticLootAvoidGroups,
    ImmutableArray<string> InventoryItemTypeTags,
    ImmutableArray<string> Tags,
    int PickupEffectsImport,
    int DropEffectsImport,
    int PersistenceDataAssetImport,
    bool DataAssetReadComplete,
    string? TrailingUnverifiedPayload);

/// <summary>
/// Verified batch 9 recipe item definitions extracted from cooked <c>next-batch-recipes-9.json</c>.
/// Absent, null, and unresolved fields remain explicitly <c>null</c>.
/// </summary>
public static class ExtractedRecipesBatch9Catalog
{
    private const string SharedPickupMesh =
        "/Game/Pioneer/Items/Recipes/Shared/SM_Recipes_01_A.SM_Recipes_01_A";

    private static readonly ImmutableArray<string> s_sharedInventoryItemTypeTags =
        ["Inventory.ItemType.Recipe"];

    private static readonly ImmutableArray<string> s_sharedTags =
        ["Online.Release.Base"];

    private static readonly ImmutableArray<string> s_avoidRecipeAndEquipment =
        ["Item.Drop.Type.Recipe", "Item.Drop.Type.Equipment"];

    private static readonly ImmutableArray<string> s_avoidRecipeOnly =
        ["Item.Drop.Type.Recipe"];

    private static readonly ImmutableArray<string> s_lowResidentialCommercialDropTags =
        ["Item.Drop.Type.Recipe", "Item.Drop.Category.Area.Residential", "Item.Drop.Category.Area.Commercial", "Item.Drop.Tier.Low"];

    private static readonly ImmutableArray<string> s_midResidentialCommercialDropTags =
        ["Item.Drop.Type.Recipe", "Item.Drop.Category.Area.Residential", "Item.Drop.Category.Area.Commercial", "Item.Drop.Tier.Mid"];

    private static readonly ImmutableArray<string> s_highTierDropTags =
        ["Item.Drop.Type.Recipe", "Item.Drop.Tier.High"];

    /// <summary>Muzzle Brake II recipe — <c>DA_Item_Recipe_Recipe_MuzzleBrake_02</c>.</summary>
    public static ExtractedRecipeBatch9Definition RecipeMuzzleBrake02 { get; } =
        new(
            Name: "Recipe_MuzzleBrake_02",
            PackagePath: "/Game/Pioneer/Items/Recipes/Recipe_MuzzleBrake_02/DA_Item_Recipe_Recipe_MuzzleBrake_02",
            ItemClass: "/Game/Pioneer/Items/Recipes/Recipe_MuzzleBrake_02/BP_Item_Recipe_Recipe_MuzzleBrake_02.BP_Item_Recipe_Recipe_MuzzleBrake_02_C",
            DefaultPickupMesh: SharedPickupMesh,
            Weight: null,
            ItemCategory: 18,
            Purpose: null,
            DevelopmentAvailability: 2,
            CanDrop: null,
            DialogueObjectTag: "DialogueBucketParameter.Item.Recipe.MuzzleBrakeIIRecipe",
            DropTags: s_lowResidentialCommercialDropTags,
            StaticLootAvoidGroups: s_avoidRecipeAndEquipment,
            InventoryItemTypeTags: s_sharedInventoryItemTypeTags,
            Tags: s_sharedTags,
            PickupEffectsImport: -5,
            DropEffectsImport: -4,
            PersistenceDataAssetImport: -13,
            DataAssetReadComplete: true,
            TrailingUnverifiedPayload: null);

    /// <summary>Muzzle Brake III recipe — <c>DA_Item_Recipe_Recipe_MuzzleBrake_03</c>.</summary>
    public static ExtractedRecipeBatch9Definition RecipeMuzzleBrake03 { get; } =
        new(
            Name: "Recipe_MuzzleBrake_03",
            PackagePath: "/Game/Pioneer/Items/Recipes/Recipe_MuzzleBrake_03/DA_Item_Recipe_Recipe_MuzzleBrake_03",
            ItemClass: "/Game/Pioneer/Items/Recipes/Recipe_MuzzleBrake_03/BP_Item_Recipe_Recipe_MuzzleBrake_03.BP_Item_Recipe_Recipe_MuzzleBrake_03_C",
            DefaultPickupMesh: SharedPickupMesh,
            Weight: null,
            ItemCategory: 18,
            Purpose: null,
            DevelopmentAvailability: 2,
            CanDrop: null,
            DialogueObjectTag: "DialogueBucketParameter.Item.Recipe.MuzzleBrakeIIIRecipe",
            DropTags: s_highTierDropTags,
            StaticLootAvoidGroups: s_avoidRecipeOnly,
            InventoryItemTypeTags: s_sharedInventoryItemTypeTags,
            Tags: s_sharedTags,
            PickupEffectsImport: -5,
            DropEffectsImport: -4,
            PersistenceDataAssetImport: -13,
            DataAssetReadComplete: true,
            TrailingUnverifiedPayload: null);

    /// <summary>Padded Stock recipe — <c>DA_Item_Recipe_Recipe_PaddedStock</c>.</summary>
    public static ExtractedRecipeBatch9Definition RecipePaddedStock { get; } =
        new(
            Name: "Recipe_PaddedStock",
            PackagePath: "/Game/Pioneer/Items/Recipes/Recipe_PaddedStock/DA_Item_Recipe_Recipe_PaddedStock",
            ItemClass: "/Game/Pioneer/Items/Recipes/Recipe_PaddedStock/BP_Item_Recipe_Recipe_PaddedStock.BP_Item_Recipe_Recipe_PaddedStock_C",
            DefaultPickupMesh: SharedPickupMesh,
            Weight: null,
            ItemCategory: 18,
            Purpose: null,
            DevelopmentAvailability: 2,
            CanDrop: null,
            DialogueObjectTag: "DialogueBucketParameter.Item.Recipe.PaddedStockRecipe",
            DropTags: s_highTierDropTags,
            StaticLootAvoidGroups: s_avoidRecipeOnly,
            InventoryItemTypeTags: s_sharedInventoryItemTypeTags,
            Tags: s_sharedTags,
            PickupEffectsImport: -5,
            DropEffectsImport: -4,
            PersistenceDataAssetImport: -13,
            DataAssetReadComplete: true,
            TrailingUnverifiedPayload: null);

    /// <summary>Shotgun Choke II recipe — <c>DA_Item_Recipe_Recipe_ShotgunChoke_02</c>.</summary>
    public static ExtractedRecipeBatch9Definition RecipeShotgunChoke02 { get; } =
        new(
            Name: "Recipe_ShotgunChoke_02",
            PackagePath: "/Game/Pioneer/Items/Recipes/Recipe_ShotgunChoke_02/DA_Item_Recipe_Recipe_ShotgunChoke_02",
            ItemClass: "/Game/Pioneer/Items/Recipes/Recipe_ShotgunChoke_02/BP_Item_Recipe_Recipe_ShotgunChoke_02.BP_Item_Recipe_Recipe_ShotgunChoke_02_C",
            DefaultPickupMesh: SharedPickupMesh,
            Weight: null,
            ItemCategory: 18,
            Purpose: null,
            DevelopmentAvailability: 2,
            CanDrop: null,
            DialogueObjectTag: "DialogueBucketParameter.Item.Recipe.ShotgunChokeIIRecipe",
            DropTags: s_lowResidentialCommercialDropTags,
            StaticLootAvoidGroups: s_avoidRecipeAndEquipment,
            InventoryItemTypeTags: s_sharedInventoryItemTypeTags,
            Tags: s_sharedTags,
            PickupEffectsImport: -5,
            DropEffectsImport: -4,
            PersistenceDataAssetImport: -13,
            DataAssetReadComplete: true,
            TrailingUnverifiedPayload: null);

    /// <summary>Shotgun Choke III recipe — <c>DA_Item_Recipe_Recipe_ShotgunChoke_03</c>.</summary>
    public static ExtractedRecipeBatch9Definition RecipeShotgunChoke03 { get; } =
        new(
            Name: "Recipe_ShotgunChoke_03",
            PackagePath: "/Game/Pioneer/Items/Recipes/Recipe_ShotgunChoke_03/DA_Item_Recipe_Recipe_ShotgunChoke_03",
            ItemClass: "/Game/Pioneer/Items/Recipes/Recipe_ShotgunChoke_03/BP_Item_Recipe_Recipe_ShotgunChoke_03.BP_Item_Recipe_Recipe_ShotgunChoke_03_C",
            DefaultPickupMesh: SharedPickupMesh,
            Weight: null,
            ItemCategory: 18,
            Purpose: null,
            DevelopmentAvailability: 2,
            CanDrop: null,
            DialogueObjectTag: "DialogueBucketParameter.Item.Recipe.ShotgunChokeIIIRecipe",
            DropTags: s_highTierDropTags,
            StaticLootAvoidGroups: s_avoidRecipeAndEquipment,
            InventoryItemTypeTags: s_sharedInventoryItemTypeTags,
            Tags: s_sharedTags,
            PickupEffectsImport: -5,
            DropEffectsImport: -4,
            PersistenceDataAssetImport: -13,
            DataAssetReadComplete: true,
            TrailingUnverifiedPayload: null);

    /// <summary>Shotgun Silencer recipe — <c>DA_Item_Recipe_Recipe_ShotgunSilencer</c>.</summary>
    public static ExtractedRecipeBatch9Definition RecipeShotgunSilencer { get; } =
        new(
            Name: "Recipe_ShotgunSilencer",
            PackagePath: "/Game/Pioneer/Items/Recipes/Recipe_ShotgunSilencer/DA_Item_Recipe_Recipe_ShotgunSilencer",
            ItemClass: "/Game/Pioneer/Items/Recipes/Recipe_ShotgunSilencer/BP_Item_Recipe_Recipe_ShotgunSilencer.BP_Item_Recipe_Recipe_ShotgunSilencer_C",
            DefaultPickupMesh: SharedPickupMesh,
            Weight: null,
            ItemCategory: 18,
            Purpose: null,
            DevelopmentAvailability: 2,
            CanDrop: null,
            DialogueObjectTag: "DialogueBucketParameter.Item.Recipe.ShotgunSilencerRecipe",
            DropTags: s_highTierDropTags,
            StaticLootAvoidGroups: s_avoidRecipeOnly,
            InventoryItemTypeTags: s_sharedInventoryItemTypeTags,
            Tags: s_sharedTags,
            PickupEffectsImport: -5,
            DropEffectsImport: -4,
            PersistenceDataAssetImport: -13,
            DataAssetReadComplete: true,
            TrailingUnverifiedPayload: null);

    /// <summary>Showstopper recipe — <c>DA_Item_Recipe_Recipe_Showstopper</c>.</summary>
    public static ExtractedRecipeBatch9Definition RecipeShowstopper { get; } =
        new(
            Name: "Recipe_Showstopper",
            PackagePath: "/Game/Pioneer/Items/Recipes/Recipe_Showstopper/DA_Item_Recipe_Recipe_Showstopper",
            ItemClass: "/Game/Pioneer/Items/Recipes/Recipe_Showstopper/BP_Item_Recipe_Recipe_Showstopper.BP_Item_Recipe_Recipe_Showstopper_C",
            DefaultPickupMesh: SharedPickupMesh,
            Weight: null,
            ItemCategory: 18,
            Purpose: null,
            DevelopmentAvailability: 2,
            CanDrop: null,
            DialogueObjectTag: "DialogueBucketParameter.Item.Recipe.ShowstopperRecipe",
            DropTags: ["Item.Drop.Type.Recipe", "Item.Drop.Category.Area.Industrial", "Item.Drop.Category.Area.Mechanical", "Item.Drop.Tier.Mid"],
            StaticLootAvoidGroups: s_avoidRecipeOnly,
            InventoryItemTypeTags: s_sharedInventoryItemTypeTags,
            Tags: s_sharedTags,
            PickupEffectsImport: -5,
            DropEffectsImport: -4,
            PersistenceDataAssetImport: -13,
            DataAssetReadComplete: true,
            TrailingUnverifiedPayload: null);

    /// <summary>Silencer I recipe — <c>DA_Item_Recipe_Recipe_Silencer_01</c>.</summary>
    public static ExtractedRecipeBatch9Definition RecipeSilencer01 { get; } =
        new(
            Name: "Recipe_Silencer_01",
            PackagePath: "/Game/Pioneer/Items/Recipes/Recipe_Silencer_01/DA_Item_Recipe_Recipe_Silencer_01",
            ItemClass: "/Game/Pioneer/Items/Recipes/Recipe_Silencer_01/BP_Item_Recipe_Recipe_Silencer_01.BP_Item_Recipe_Recipe_Silencer_01_C",
            DefaultPickupMesh: SharedPickupMesh,
            Weight: null,
            ItemCategory: 18,
            Purpose: null,
            DevelopmentAvailability: 2,
            CanDrop: null,
            DialogueObjectTag: "DialogueBucketParameter.Item.Recipe.SilencerIRecipe",
            DropTags: s_lowResidentialCommercialDropTags,
            StaticLootAvoidGroups: s_avoidRecipeAndEquipment,
            InventoryItemTypeTags: s_sharedInventoryItemTypeTags,
            Tags: s_sharedTags,
            PickupEffectsImport: -5,
            DropEffectsImport: -4,
            PersistenceDataAssetImport: -13,
            DataAssetReadComplete: true,
            TrailingUnverifiedPayload: null);

    /// <summary>Silencer II recipe — <c>DA_Item_Recipe_Recipe_Silencer_02</c>.</summary>
    public static ExtractedRecipeBatch9Definition RecipeSilencer02 { get; } =
        new(
            Name: "Recipe_Silencer_02",
            PackagePath: "/Game/Pioneer/Items/Recipes/Recipe_Silencer_02/DA_Item_Recipe_Recipe_Silencer_02",
            ItemClass: "/Game/Pioneer/Items/Recipes/Recipe_Silencer_02/BP_Item_Recipe_Recipe_Silencer_02.BP_Item_Recipe_Recipe_Silencer_02_C",
            DefaultPickupMesh: SharedPickupMesh,
            Weight: null,
            ItemCategory: 18,
            Purpose: null,
            DevelopmentAvailability: 2,
            CanDrop: null,
            DialogueObjectTag: "DialogueBucketParameter.Item.Recipe.SilencerIIRecipe",
            DropTags: s_midResidentialCommercialDropTags,
            StaticLootAvoidGroups: s_avoidRecipeAndEquipment,
            InventoryItemTypeTags: s_sharedInventoryItemTypeTags,
            Tags: s_sharedTags,
            PickupEffectsImport: -5,
            DropEffectsImport: -4,
            PersistenceDataAssetImport: -13,
            DataAssetReadComplete: true,
            TrailingUnverifiedPayload: null);

    /// <summary>Snap Hook recipe — <c>DA_Item_Recipe_Recipe_SnapHook</c>.</summary>
    public static ExtractedRecipeBatch9Definition RecipeSnapHook { get; } =
        new(
            Name: "Recipe_SnapHook",
            PackagePath: "/Game/Pioneer/Items/Recipes/Recipe_SnapHook/DA_Item_Recipe_Recipe_SnapHook",
            ItemClass: "/Game/Pioneer/Items/Recipes/Recipe_SnapHook/BP_Item_Recipe_Recipe_SnapHook.BP_Item_Recipe_Recipe_SnapHook_C",
            DefaultPickupMesh: SharedPickupMesh,
            Weight: null,
            ItemCategory: 18,
            Purpose: null,
            DevelopmentAvailability: 2,
            CanDrop: false,
            DialogueObjectTag: "DialogueBucketParameter.Item.Recipe.SnapHookRecipe",
            DropTags: ["Item.Drop.Category.Area.Raider", "Item.Drop.Type.Recipe", "Item.Drop.Tier.High"],
            StaticLootAvoidGroups: s_avoidRecipeOnly,
            InventoryItemTypeTags: s_sharedInventoryItemTypeTags,
            Tags: s_sharedTags,
            PickupEffectsImport: -5,
            DropEffectsImport: -4,
            PersistenceDataAssetImport: -13,
            DataAssetReadComplete: true,
            TrailingUnverifiedPayload: null);

    /// <summary>All ten extracted recipe item definitions from <c>next-batch-recipes-9.json</c>.</summary>
    public static ImmutableArray<ExtractedRecipeBatch9Definition> All { get; } =
    [
        RecipeMuzzleBrake02,
        RecipeMuzzleBrake03,
        RecipePaddedStock,
        RecipeShotgunChoke02,
        RecipeShotgunChoke03,
        RecipeShotgunSilencer,
        RecipeShowstopper,
        RecipeSilencer01,
        RecipeSilencer02,
        RecipeSnapHook,
    ];
}
