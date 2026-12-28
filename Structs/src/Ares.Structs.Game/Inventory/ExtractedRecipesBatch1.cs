using System.Collections.Immutable;

namespace Ares.Structs.Game.Inventory;

/// <summary>
/// Verified cooked properties for an extracted <c>DA_Item_Recipe_*</c> asset from <c>next-batch-recipes-1.json</c>.
/// Absent, null, and unresolved fields remain explicitly <c>null</c>.
/// </summary>
/// <param name="Name">Short technical recipe name (for example <c>AdvancedCameraRecipe</c>).</param>
/// <param name="PackagePath">Unreal package path of the <c>DA_Item_Recipe_*</c> asset.</param>
/// <param name="ItemClass">Soft class path of <c>ItemClass</c>.</param>
/// <param name="DefaultPickupMesh">Soft object path of <c>DefaultPickupMesh</c>.</param>
/// <param name="Weight">Serialized <c>Weight</c>, or <c>null</c> when absent.</param>
/// <param name="ItemCategory">Serialized <c>ItemCategory</c> enum value.</param>
/// <param name="Purpose">Serialized <c>Purpose</c> enum value, or <c>null</c> when absent.</param>
/// <param name="DevelopmentAvailability">Serialized <c>DevelopmentAvailability</c> enum value.</param>
/// <param name="CanDrop">Serialized <c>CanDrop</c>, or <c>null</c> when absent.</param>
/// <param name="MaxStackCount">Serialized <c>MaxStackCount</c>, or <c>null</c> when absent.</param>
/// <param name="DialogueObjectTag">Serialized <c>DialogueObjectTag.TagName</c>.</param>
/// <param name="DropTags">Serialized <c>DropTags</c> gameplay tags.</param>
/// <param name="Tags">Serialized <c>Tags</c> gameplay tags.</param>
/// <param name="InventoryItemTypeTags">Serialized <c>InventoryItemTypeTags</c> gameplay tags.</param>
/// <param name="PickupEffectsImport">Raw import index of <c>PickupEffects</c>.</param>
/// <param name="DropEffectsImport">Raw import index of <c>DropEffects</c>.</param>
/// <param name="PersistenceDataAssetImport">Raw import index of <c>PersistenceDataAsset</c>.</param>
/// <param name="DataAssetReadComplete">Whether the <c>ItemDataAsset</c> export decoded completely.</param>
/// <param name="TrailingUnverifiedPayload">Explicit placeholder for undecoded fields; always <c>null</c>.</param>
public sealed record ExtractedRecipeItemDefinition(
    string Name,
    string PackagePath,
    string ItemClass,
    string DefaultPickupMesh,
    double? Weight,
    int ItemCategory,
    int? Purpose,
    int DevelopmentAvailability,
    bool? CanDrop,
    int? MaxStackCount,
    string DialogueObjectTag,
    ImmutableArray<string> DropTags,
    ImmutableArray<string> Tags,
    ImmutableArray<string> InventoryItemTypeTags,
    int PickupEffectsImport,
    int DropEffectsImport,
    int PersistenceDataAssetImport,
    bool DataAssetReadComplete,
    string? TrailingUnverifiedPayload);

/// <summary>
/// Verified batch 1 recipe item definitions extracted from cooked <c>next-batch-recipes-1.json</c>.
/// Absent, null, and unresolved fields remain explicitly <c>null</c>.
/// </summary>
public static class ExtractedRecipesBatch1
{
    private const string SharedRecipeMesh = "/Game/Pioneer/Items/Recipes/Shared/SM_Recipes_01_A.SM_Recipes_01_A";
    private const string RecipeItemTypeTag = "Inventory.ItemType.Recipe";
    private const string RecipeDropTag = "Item.Drop.Type.Recipe";

    private static readonly ImmutableArray<string> s_recipeInventoryTypeTags = [RecipeItemTypeTag];
    private static readonly ImmutableArray<string> s_recipeOnlyDropTags = [RecipeDropTag];
    private static readonly ImmutableArray<string> s_releaseBaseTags = ["Online.Release.Base"];
    private static readonly ImmutableArray<string> s_release20Tags = ["Online.Release.2.0"];

    private static readonly ImmutableArray<string> s_augmentDropTags =
    [
        RecipeDropTag,
        "Item.Drop.Category.Area.Medical",
        "Item.Drop.Category.Area.Security",
        "Item.Drop.Tier.Mid",
    ];

    /// <summary>Advanced Camera recipe — <c>DA_Item_Recipe_AdvancedCameraRecipe</c>.</summary>
    public static ExtractedRecipeItemDefinition AdvancedCameraRecipe { get; } =
        new ExtractedRecipeItemDefinition(
            Name: "AdvancedCameraRecipe",
            PackagePath: "/Game/Pioneer/Items/Recipes/AdvancedCameraRecipe/DA_Item_Recipe_AdvancedCameraRecipe",
            ItemClass: "/Game/Pioneer/Items/Recipes/AdvancedCameraRecipe/BP_Item_Recipe_AdvancedCameraRecipe.BP_Item_Recipe_AdvancedCameraRecipe_C",
            DefaultPickupMesh: SharedRecipeMesh,
            Weight: null,
            ItemCategory: 18,
            Purpose: null,
            DevelopmentAvailability: 2,
            CanDrop: false,
            MaxStackCount: null,
            DialogueObjectTag: "DialogueBucketParameter.Item.Recipe.AdvancedCamera",
            DropTags: s_recipeOnlyDropTags,
            Tags: s_release20Tags,
            InventoryItemTypeTags: s_recipeInventoryTypeTags,
            PickupEffectsImport: -5,
            DropEffectsImport: -4,
            PersistenceDataAssetImport: -13,
            DataAssetReadComplete: true,
            TrailingUnverifiedPayload: null);

    /// <summary>Bettina heavy assault rifle recipe — <c>DA_Item_Recipe_AssaultRifleHeavyRecipe</c>.</summary>
    public static ExtractedRecipeItemDefinition AssaultRifleHeavyRecipe { get; } =
        new ExtractedRecipeItemDefinition(
            Name: "AssaultRifleHeavyRecipe",
            PackagePath: "/Game/Pioneer/Items/Recipes/AssaultRifleHeavyRecipe/DA_Item_Recipe_AssaultRifleHeavyRecipe",
            ItemClass: "/Game/Pioneer/Items/Recipes/AssaultRifleHeavyRecipe/BP_Item_Recipe_AssaultRifleHeavyRecipe.BP_Item_Recipe_AssaultRifleHeavyRecipe_C",
            DefaultPickupMesh: SharedRecipeMesh,
            Weight: null,
            ItemCategory: 18,
            Purpose: null,
            DevelopmentAvailability: 2,
            CanDrop: null,
            MaxStackCount: null,
            DialogueObjectTag: "DialogueBucketParameter.Item.Recipe.BettinaBlueprint",
            DropTags: [RecipeDropTag, "Item.Drop.Category.Area.Raider", "Item.Drop.Tier.High"],
            Tags: s_releaseBaseTags,
            InventoryItemTypeTags: s_recipeInventoryTypeTags,
            PickupEffectsImport: -5,
            DropEffectsImport: -4,
            PersistenceDataAssetImport: -13,
            DataAssetReadComplete: true,
            TrailingUnverifiedPayload: null);

    /// <summary>Banjo recipe — <c>DA_Item_Recipe_Banjo</c>.</summary>
    public static ExtractedRecipeItemDefinition Banjo { get; } =
        new ExtractedRecipeItemDefinition(
            Name: "Banjo",
            PackagePath: "/Game/Pioneer/Items/Recipes/Banjo/DA_Item_Recipe_Banjo",
            ItemClass: "/Game/Pioneer/Items/Recipes/Banjo/BP_Item_Recipe_Banjo.BP_Item_Recipe_Banjo_C",
            DefaultPickupMesh: SharedRecipeMesh,
            Weight: null,
            ItemCategory: 18,
            Purpose: null,
            DevelopmentAvailability: 2,
            CanDrop: false,
            MaxStackCount: null,
            DialogueObjectTag: "DialogueBucketParameter.Item.Recipe.Banjo",
            DropTags: s_recipeOnlyDropTags,
            Tags: s_release20Tags,
            InventoryItemTypeTags: s_recipeInventoryTypeTags,
            PickupEffectsImport: -5,
            DropEffectsImport: -4,
            PersistenceDataAssetImport: -13,
            DataAssetReadComplete: true,
            TrailingUnverifiedPayload: null);

    /// <summary>Stiletto light battle rifle recipe — <c>DA_Item_Recipe_BattlerifleLight01Recipe</c>.</summary>
    public static ExtractedRecipeItemDefinition BattlerifleLight01Recipe { get; } =
        new ExtractedRecipeItemDefinition(
            Name: "BattlerifleLight01Recipe",
            PackagePath: "/Game/Pioneer/Items/Recipes/BattlerifleLight01Recipe/DA_Item_Recipe_BattlerifleLight01Recipe",
            ItemClass: "/Game/Pioneer/Items/Recipes/BattlerifleLight01Recipe/BP_Item_Recipe_BattlerifleLight01Recipe.BP_Item_Recipe_BattlerifleLight01Recipe_C",
            DefaultPickupMesh: SharedRecipeMesh,
            Weight: null,
            ItemCategory: 18,
            Purpose: null,
            DevelopmentAvailability: 2,
            CanDrop: null,
            MaxStackCount: null,
            DialogueObjectTag: "DialogueBucketParameter.Item.Recipe.Stiletto",
            DropTags: s_recipeOnlyDropTags,
            Tags: s_release20Tags,
            InventoryItemTypeTags: s_recipeInventoryTypeTags,
            PickupEffectsImport: -5,
            DropEffectsImport: -4,
            PersistenceDataAssetImport: -13,
            DataAssetReadComplete: true,
            TrailingUnverifiedPayload: null);

    /// <summary>Blue Light Stick recipe — <c>DA_Item_Recipe_BlueGlowstickRecipe</c>.</summary>
    public static ExtractedRecipeItemDefinition BlueGlowstickRecipe { get; } =
        new ExtractedRecipeItemDefinition(
            Name: "BlueGlowstickRecipe",
            PackagePath: "/Game/Pioneer/Items/Recipes/BlueGlowstickRecipe/DA_Item_Recipe_BlueGlowstickRecipe",
            ItemClass: "/Game/Pioneer/Items/Recipes/BlueGlowstickRecipe/BP_Item_Recipe_BlueGlowstickRecipe.BP_Item_Recipe_BlueGlowstickRecipe_C",
            DefaultPickupMesh: SharedRecipeMesh,
            Weight: null,
            ItemCategory: 18,
            Purpose: null,
            DevelopmentAvailability: 2,
            CanDrop: null,
            MaxStackCount: null,
            DialogueObjectTag: "DialogueBucketParameter.Item.Recipe.BlueLightStickBlueprint",
            DropTags:
            [
                RecipeDropTag,
                "Item.Drop.Category.Area.Electrical",
                "Item.Drop.Category.Area.Technological",
                "Item.Drop.Category.Area.Security",
                "Item.Drop.Tier.Low",
            ],
            Tags: s_releaseBaseTags,
            InventoryItemTypeTags: s_recipeInventoryTypeTags,
            PickupEffectsImport: -5,
            DropEffectsImport: -4,
            PersistenceDataAssetImport: -13,
            DataAssetReadComplete: true,
            TrailingUnverifiedPayload: null);

    /// <summary>Canto recipe — <c>DA_Item_Recipe_CantoRecipe</c>.</summary>
    public static ExtractedRecipeItemDefinition CantoRecipe { get; } =
        new ExtractedRecipeItemDefinition(
            Name: "CantoRecipe",
            PackagePath: "/Game/Pioneer/Items/Recipes/CantoRecipe/DA_Item_Recipe_CantoRecipe",
            ItemClass: "/Game/Pioneer/Items/Recipes/CantoRecipe/BP_Item_Recipe_CantoRecipe.BP_Item_Recipe_CantoRecipe_C",
            DefaultPickupMesh: SharedRecipeMesh,
            Weight: null,
            ItemCategory: 18,
            Purpose: null,
            DevelopmentAvailability: 2,
            CanDrop: false,
            MaxStackCount: null,
            DialogueObjectTag: "DialogueBucketParameter.Item.Recipe.Canto",
            DropTags: ["Item.Drop.Category.Area.Raider", RecipeDropTag],
            Tags: ["Online.Release.1.22"],
            InventoryItemTypeTags: s_recipeInventoryTypeTags,
            PickupEffectsImport: -5,
            DropEffectsImport: -4,
            PersistenceDataAssetImport: -13,
            DataAssetReadComplete: true,
            TrailingUnverifiedPayload: null);

    /// <summary>Aphelion charge rifle recipe — <c>DA_Item_Recipe_ChargeRifleRecipe</c>.</summary>
    public static ExtractedRecipeItemDefinition ChargeRifleRecipe { get; } =
        new ExtractedRecipeItemDefinition(
            Name: "ChargeRifleRecipe",
            PackagePath: "/Game/Pioneer/Items/Recipes/ChargeRifleRecipe/DA_Item_Recipe_ChargeRifleRecipe",
            ItemClass: "/Game/Pioneer/Items/Recipes/ChargeRifleRecipe/BP_Item_Recipe_ChargeRifleRecipe.BP_Item_Recipe_ChargeRifleRecipe_C",
            DefaultPickupMesh: SharedRecipeMesh,
            Weight: null,
            ItemCategory: 18,
            Purpose: null,
            DevelopmentAvailability: 2,
            CanDrop: false,
            MaxStackCount: null,
            DialogueObjectTag: "DialogueBucketParameter.Item.Recipe.AphelionBlueprint",
            DropTags: s_recipeOnlyDropTags,
            Tags: ["Online.Release.1.2"],
            InventoryItemTypeTags: s_recipeInventoryTypeTags,
            PickupEffectsImport: -5,
            DropEffectsImport: -4,
            PersistenceDataAssetImport: -13,
            DataAssetReadComplete: true,
            TrailingUnverifiedPayload: null);

    /// <summary>Emperor Gateway Conduit recipe — <c>DA_Item_Recipe_CollectorKey</c>.</summary>
    public static ExtractedRecipeItemDefinition CollectorKey { get; } =
        new ExtractedRecipeItemDefinition(
            Name: "CollectorKey",
            PackagePath: "/Game/Pioneer/Items/Recipes/CollectorKey/DA_Item_Recipe_CollectorKey",
            ItemClass: "/Game/Pioneer/Items/Recipes/CollectorKey/BP_Item_Recipe_CollectorKey.BP_Item_Recipe_CollectorKey_C",
            DefaultPickupMesh: SharedRecipeMesh,
            Weight: null,
            ItemCategory: 18,
            Purpose: null,
            DevelopmentAvailability: 2,
            CanDrop: null,
            MaxStackCount: null,
            DialogueObjectTag: "DialogueBucketParameter.Item.Recipe.EmperorGatewayConduit",
            DropTags: [RecipeDropTag, "Item.Drop.Tier.High"],
            Tags: s_release20Tags,
            InventoryItemTypeTags: s_recipeInventoryTypeTags,
            PickupEffectsImport: -5,
            DropEffectsImport: -4,
            PersistenceDataAssetImport: -13,
            DataAssetReadComplete: true,
            TrailingUnverifiedPayload: null);

    /// <summary>Combat Augment III Flanking recipe — <c>DA_Item_Recipe_CombatAgumentIIIFlankingRecipe</c>.</summary>
    public static ExtractedRecipeItemDefinition CombatAgumentIIIFlankingRecipe { get; } =
        new ExtractedRecipeItemDefinition(
            Name: "CombatAgumentIIIFlankingRecipe",
            PackagePath: "/Game/Pioneer/Items/Recipes/CombatAgumentIIIFlankingRecipe/DA_Item_Recipe_CombatAgumentIIIFlankingRecipe",
            ItemClass: "/Game/Pioneer/Items/Recipes/CombatAgumentIIIFlankingRecipe/BP_Item_Recipe_CombatAgumentIIIFlankingRecipe.BP_Item_Recipe_CombatAgumentIIIFlankingRecipe_C",
            DefaultPickupMesh: SharedRecipeMesh,
            Weight: null,
            ItemCategory: 18,
            Purpose: null,
            DevelopmentAvailability: 2,
            CanDrop: null,
            MaxStackCount: null,
            DialogueObjectTag: "DialogueBucketParameter.Item.Recipe.Augment",
            DropTags: s_augmentDropTags,
            Tags: s_releaseBaseTags,
            InventoryItemTypeTags: s_recipeInventoryTypeTags,
            PickupEffectsImport: -5,
            DropEffectsImport: -4,
            PersistenceDataAssetImport: -13,
            DataAssetReadComplete: true,
            TrailingUnverifiedPayload: null);

    /// <summary>Combat Augment T3 Aggressive recipe — <c>DA_Item_Recipe_CombatAgumentT3AggressiveRecipe</c>.</summary>
    public static ExtractedRecipeItemDefinition CombatAgumentT3AggressiveRecipe { get; } =
        new ExtractedRecipeItemDefinition(
            Name: "CombatAgumentT3AggressiveRecipe",
            PackagePath: "/Game/Pioneer/Items/Recipes/CombatAgumentT3AggressiveRecipe/DA_Item_Recipe_CombatAgumentT3AggressiveRecipe",
            ItemClass: "/Game/Pioneer/Items/Recipes/CombatAgumentT3AggressiveRecipe/BP_Item_Recipe_CombatAgumentT3AggressiveRecipe.BP_Item_Recipe_CombatAgumentT3AggressiveRecipe_C",
            DefaultPickupMesh: SharedRecipeMesh,
            Weight: null,
            ItemCategory: 18,
            Purpose: null,
            DevelopmentAvailability: 2,
            CanDrop: null,
            MaxStackCount: null,
            DialogueObjectTag: "DialogueBucketParameter.Item.Recipe.Augment",
            DropTags: s_augmentDropTags,
            Tags: s_releaseBaseTags,
            InventoryItemTypeTags: s_recipeInventoryTypeTags,
            PickupEffectsImport: -5,
            DropEffectsImport: -4,
            PersistenceDataAssetImport: -13,
            DataAssetReadComplete: true,
            TrailingUnverifiedPayload: null);

    /// <summary>All ten extracted recipe item definitions from <c>next-batch-recipes-1.json</c>.</summary>
    public static ImmutableArray<ExtractedRecipeItemDefinition> All { get; } =
    [
        AdvancedCameraRecipe,
        AssaultRifleHeavyRecipe,
        Banjo,
        BattlerifleLight01Recipe,
        BlueGlowstickRecipe,
        CantoRecipe,
        ChargeRifleRecipe,
        CollectorKey,
        CombatAgumentIIIFlankingRecipe,
        CombatAgumentT3AggressiveRecipe,
    ];
}
