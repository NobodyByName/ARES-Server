using System.Collections.Immutable;

namespace Ares.Structs.Game.Inventory;

/// <summary>
/// Extracted catalog entry for a recipe item (<c>DA_Item_Recipe_*</c>) in the final batch (11).
/// Absent or unresolved fields remain explicitly <see langword="null"/>.
/// </summary>
/// <param name="AssetKey">Folder/identifier key from the game archives.</param>
/// <param name="DataAssetPath">Package path of the item data asset.</param>
/// <param name="ItemClass">Full class path of <c>ItemClass</c>.</param>
/// <param name="DefaultPickupMesh">Full path of <c>DefaultPickupMesh</c>.</param>
/// <param name="DialogueObjectTag">Dialogue object tag (<c>DialogueObjectTag.TagName</c>).</param>
/// <param name="ItemCategory">Serialized <c>ItemCategory</c> enum value.</param>
/// <param name="Purpose">Serialized <c>Purpose</c> enum value, or <see langword="null"/> when omitted.</param>
/// <param name="DevelopmentAvailability">Serialized <c>DevelopmentAvailability</c> enum value.</param>
/// <param name="CanDrop">Whether the item can be dropped (<c>CanDrop</c>), or <see langword="null"/> when omitted.</param>
/// <param name="Weight">Item weight, or <see langword="null"/> when omitted.</param>
/// <param name="MaxStackCount">Maximum stack count, or <see langword="null"/> when omitted.</param>
/// <param name="Tags">Gameplay tags from <c>DA_Item_Recipe_*</c>.</param>
/// <param name="DropTags">Drop tags from <c>DA_Item_Recipe_*</c>, or <see langword="null"/> when omitted.</param>
/// <param name="StaticLootAvoidGroups">Static loot avoid groups, or <see langword="null"/> when omitted.</param>
/// <param name="InventoryItemTypeTags">Inventory item type tags.</param>
public sealed record ExtractedRecipesFinalBatchEntry(
    string AssetKey,
    string DataAssetPath,
    string ItemClass,
    string DefaultPickupMesh,
    string DialogueObjectTag,
    int ItemCategory,
    int? Purpose,
    int DevelopmentAvailability,
    bool? CanDrop,
    double? Weight,
    int? MaxStackCount,
    ImmutableArray<string> Tags,
    ImmutableArray<string>? DropTags,
    ImmutableArray<string>? StaticLootAvoidGroups,
    ImmutableArray<string> InventoryItemTypeTags);

/// <summary>
/// Verified catalog definitions for the final 15 extracted recipe items (batch 11, completing 115/115) from cooked
/// Arc Raiders 2.3.0 (UE 5.7.4, CL1438640) assets. Absent or unresolved fields remain explicitly <see langword="null"/>.
/// </summary>
public static class ExtractedRecipesFinalBatchCatalog
{
    private const string SharedRecipeMesh = "/Game/Pioneer/Items/Recipes/Shared/SM_Recipes_01_A.SM_Recipes_01_A";

    /// <summary>Wolfpack recipe (<c>DA_Item_Recipe_Recipe_Wolfpack</c>).</summary>
    public static ExtractedRecipesFinalBatchEntry RecipeWolfpack { get; } = new(
        AssetKey: "Recipe_Wolfpack",
        DataAssetPath: "/Game/Pioneer/Items/Recipes/Recipe_Wolfpack/DA_Item_Recipe_Recipe_Wolfpack",
        ItemClass: "/Game/Pioneer/Items/Recipes/Recipe_Wolfpack/BP_Item_Recipe_Recipe_Wolfpack.BP_Item_Recipe_Recipe_Wolfpack_C",
        DefaultPickupMesh: SharedRecipeMesh,
        DialogueObjectTag: "DialogueBucketParameter.Item.Recipe.WolfpackRecipe",
        ItemCategory: 18,
        Purpose: null,
        DevelopmentAvailability: 2,
        CanDrop: false,
        Weight: null,
        MaxStackCount: null,
        Tags: ["Online.Release.Base"],
        DropTags: null,
        StaticLootAvoidGroups: ["Item.Drop.Type.Recipe"],
        InventoryItemTypeTags: ["Inventory.ItemType.Recipe"]);

    /// <summary>Red glowstick recipe (<c>DA_Item_Recipe_RedGlowstickRecipe</c>).</summary>
    public static ExtractedRecipesFinalBatchEntry RedGlowstickRecipe { get; } = new(
        AssetKey: "RedGlowstickRecipe",
        DataAssetPath: "/Game/Pioneer/Items/Recipes/RedGlowstickRecipe/DA_Item_Recipe_RedGlowstickRecipe",
        ItemClass: "/Game/Pioneer/Items/Recipes/RedGlowstickRecipe/BP_Item_Recipe_RedGlowstickRecipe.BP_Item_Recipe_RedGlowstickRecipe_C",
        DefaultPickupMesh: SharedRecipeMesh,
        DialogueObjectTag: "DialogueBucketParameter.Item.Recipe.RedLightStickBlueprint",
        ItemCategory: 18,
        Purpose: null,
        DevelopmentAvailability: 2,
        CanDrop: null,
        Weight: null,
        MaxStackCount: null,
        Tags: ["Online.Release.Base"],
        DropTags:
        [
            "Item.Drop.Type.Recipe",
            "Item.Drop.Category.Area.Electrical",
            "Item.Drop.Category.Area.Technological",
            "Item.Drop.Category.Area.Security",
            "Item.Drop.Tier.Low",
        ],
        StaticLootAvoidGroups: null,
        InventoryItemTypeTags: ["Inventory.ItemType.Recipe"]);

    /// <summary>Smoke grenade recipe (<c>DA_Item_Recipe_SmokeGrenadeRecipe</c>).</summary>
    public static ExtractedRecipesFinalBatchEntry SmokeGrenadeRecipe { get; } = new(
        AssetKey: "SmokeGrenadeRecipe",
        DataAssetPath: "/Game/Pioneer/Items/Recipes/SmokeGrenadeRecipe/DA_Item_Recipe_SmokeGrenadeRecipe",
        ItemClass: "/Game/Pioneer/Items/Recipes/SmokeGrenadeRecipe/BP_Item_Recipe_SmokeGrenadeRecipe.BP_Item_Recipe_SmokeGrenadeRecipe_C",
        DefaultPickupMesh: SharedRecipeMesh,
        DialogueObjectTag: "DialogueBucketParameter.Item.Recipe.SmokeGrenadeRecipe",
        ItemCategory: 18,
        Purpose: null,
        DevelopmentAvailability: 2,
        CanDrop: null,
        Weight: null,
        MaxStackCount: null,
        Tags: ["Online.Release.Base"],
        DropTags:
        [
            "Item.Drop.Type.Recipe",
            "Item.Drop.Category.Area.Residential",
            "Item.Drop.Category.Area.Commercial",
            "Item.Drop.Tier.Low",
        ],
        StaticLootAvoidGroups: null,
        InventoryItemTypeTags: ["Inventory.ItemType.Recipe"]);

    /// <summary>Snubnose 01 recipe (<c>DA_Item_Recipe_Snubnose01Recipe</c>).</summary>
    public static ExtractedRecipesFinalBatchEntry Snubnose01Recipe { get; } = new(
        AssetKey: "Snubnose01Recipe",
        DataAssetPath: "/Game/Pioneer/Items/Recipes/Snubnose01Recipe/DA_Item_Recipe_Snubnose01Recipe",
        ItemClass: "/Game/Pioneer/Items/Recipes/Snubnose01Recipe/BP_Item_Recipe_Snubnose01Recipe.BP_Item_Recipe_Snubnose01Recipe_C",
        DefaultPickupMesh: SharedRecipeMesh,
        DialogueObjectTag: "DialogueBucketParameter.Item.Recipe.Bantam",
        ItemCategory: 18,
        Purpose: null,
        DevelopmentAvailability: 2,
        CanDrop: null,
        Weight: null,
        MaxStackCount: null,
        Tags: ["Online.Release.2.0"],
        DropTags: ["Item.Drop.Type.Recipe"],
        StaticLootAvoidGroups: null,
        InventoryItemTypeTags: ["Inventory.ItemType.Recipe"]);

    /// <summary>Surge coil recipe (<c>DA_Item_Recipe_SurgeCoilRecipe</c>).</summary>
    public static ExtractedRecipesFinalBatchEntry SurgeCoilRecipe { get; } = new(
        AssetKey: "SurgeCoilRecipe",
        DataAssetPath: "/Game/Pioneer/Items/Recipes/SurgeCoilRecipe/DA_Item_Recipe_SurgeCoilRecipe",
        ItemClass: "/Game/Pioneer/Items/Recipes/SurgeCoilRecipe/BP_Item_Recipe_SurgeCoilRecipe.BP_Item_Recipe_SurgeCoilRecipe_C",
        DefaultPickupMesh: SharedRecipeMesh,
        DialogueObjectTag: "DialogueBucketParameter.Item.Recipe.SurgeCoil",
        ItemCategory: 18,
        Purpose: null,
        DevelopmentAvailability: 2,
        CanDrop: false,
        Weight: null,
        MaxStackCount: null,
        Tags: ["Online.Release.1.22"],
        DropTags:
        [
            "Item.Drop.Category.Area.Electrical",
            "Item.Drop.Type.Recipe",
            "Item.Drop.Category.Area.Technological",
        ],
        StaticLootAvoidGroups: null,
        InventoryItemTypeTags: ["Inventory.ItemType.Recipe"]);

    /// <summary>Tactical augment T3 revival recipe (<c>DA_Item_Recipe_TacticalAugmentT3RevivalRecipe</c>).</summary>
    public static ExtractedRecipesFinalBatchEntry TacticalAugmentT3RevivalRecipe { get; } = new(
        AssetKey: "TacticalAugmentT3RevivalRecipe",
        DataAssetPath: "/Game/Pioneer/Items/Recipes/TacticalAugmentT3RevivalRecipe/DA_Item_Recipe_TacticalAugmentT3RevivalRecipe",
        ItemClass: "/Game/Pioneer/Items/Recipes/TacticalAugmentT3RevivalRecipe/BP_Item_Recipe_TacticalAugmentT3RevivalRecipe.BP_Item_Recipe_TacticalAugmentT3RevivalRecipe_C",
        DefaultPickupMesh: SharedRecipeMesh,
        DialogueObjectTag: "DialogueBucketParameter.Item.Recipe.Augment",
        ItemCategory: 18,
        Purpose: null,
        DevelopmentAvailability: 2,
        CanDrop: null,
        Weight: null,
        MaxStackCount: null,
        Tags: ["Online.Release.1.13"],
        DropTags:
        [
            "Item.Drop.Type.Recipe",
            "Item.Drop.Category.Area.Medical",
            "Item.Drop.Category.Area.Security",
            "Item.Drop.Tier.Mid",
        ],
        StaticLootAvoidGroups: null,
        InventoryItemTypeTags: ["Inventory.ItemType.Recipe"]);

    /// <summary>Tether grenade recipe (<c>DA_Item_Recipe_TetherGrenadeRecipe</c>).</summary>
    public static ExtractedRecipesFinalBatchEntry TetherGrenadeRecipe { get; } = new(
        AssetKey: "TetherGrenadeRecipe",
        DataAssetPath: "/Game/Pioneer/Items/Recipes/TetherGrenadeRecipe/DA_Item_Recipe_TetherGrenadeRecipe",
        ItemClass: "/Game/Pioneer/Items/Recipes/TetherGrenadeRecipe/BP_Item_Recipe_TetherGrenadeRecipe.BP_Item_Recipe_TetherGrenadeRecipe_C",
        DefaultPickupMesh: SharedRecipeMesh,
        DialogueObjectTag: "DialogueBucketParameter.Item.Recipe.YankGrenade",
        ItemCategory: 18,
        Purpose: null,
        DevelopmentAvailability: 2,
        CanDrop: null,
        Weight: null,
        MaxStackCount: null,
        Tags: ["Online.Release.2.0"],
        DropTags: ["Item.Drop.Type.Recipe"],
        StaticLootAvoidGroups: null,
        InventoryItemTypeTags: ["Inventory.ItemType.Recipe"]);

    /// <summary>Tether gun recipe (<c>DA_Item_Recipe_TetherGunRecipe</c>).</summary>
    public static ExtractedRecipesFinalBatchEntry TetherGunRecipe { get; } = new(
        AssetKey: "TetherGunRecipe",
        DataAssetPath: "/Game/Pioneer/Items/Recipes/TetherGunRecipe/DA_Item_Recipe_TetherGunRecipe",
        ItemClass: "/Game/Pioneer/Items/Recipes/TetherGunRecipe/BP_Item_Recipe_TetherGunRecipe.BP_Item_Recipe_TetherGunRecipe_C",
        DefaultPickupMesh: SharedRecipeMesh,
        DialogueObjectTag: "DialogueBucketParameter.Item.Recipe.TetherLauncher",
        ItemCategory: 18,
        Purpose: null,
        DevelopmentAvailability: 2,
        CanDrop: null,
        Weight: null,
        MaxStackCount: null,
        Tags: ["Online.Release.2.0"],
        DropTags: ["Item.Drop.Type.Recipe"],
        StaticLootAvoidGroups: null,
        InventoryItemTypeTags: ["Inventory.ItemType.Recipe"]);

    /// <summary>Timed mine recipe (<c>DA_Item_Recipe_TimedMineRecipe</c>).</summary>
    public static ExtractedRecipesFinalBatchEntry TimedMineRecipe { get; } = new(
        AssetKey: "TimedMineRecipe",
        DataAssetPath: "/Game/Pioneer/Items/Recipes/TimedMineRecipe/DA_Item_Recipe_TimedMineRecipe",
        ItemClass: "/Game/Pioneer/Items/Recipes/TimedMineRecipe/BP_Item_Recipe_TimedMineRecipe.BP_Item_Recipe_TimedMineRecipe_C",
        DefaultPickupMesh: SharedRecipeMesh,
        DialogueObjectTag: "DialogueBucketParameter.Item.Recipe.DeadlineRecipe",
        ItemCategory: 18,
        Purpose: null,
        DevelopmentAvailability: 2,
        CanDrop: false,
        Weight: null,
        MaxStackCount: null,
        Tags: ["Online.Release.1.2"],
        DropTags: ["Item.Drop.Type.Recipe"],
        StaticLootAvoidGroups: null,
        InventoryItemTypeTags: ["Inventory.ItemType.Recipe"]);

    /// <summary>Trailblazer recipe (<c>DA_Item_Recipe_TrailBlazerRecipe</c>).</summary>
    public static ExtractedRecipesFinalBatchEntry TrailBlazerRecipe { get; } = new(
        AssetKey: "TrailBlazerRecipe",
        DataAssetPath: "/Game/Pioneer/Items/Recipes/TrailBlazerRecipe/DA_Item_Recipe_TrailBlazerRecipe",
        ItemClass: "/Game/Pioneer/Items/Recipes/TrailBlazerRecipe/BP_Item_Recipe_TrailBlazerRecipe.BP_Item_Recipe_TrailBlazerRecipe_C",
        DefaultPickupMesh: SharedRecipeMesh,
        DialogueObjectTag: "DialogueBucketParameter.Item.Recipe.TrailblazerBlueprint",
        ItemCategory: 18,
        Purpose: null,
        DevelopmentAvailability: 2,
        CanDrop: false,
        Weight: null,
        MaxStackCount: null,
        Tags: ["Online.Release.1.2"],
        DropTags: ["Item.Drop.Type.Recipe"],
        StaticLootAvoidGroups: null,
        InventoryItemTypeTags: ["Inventory.ItemType.Recipe"]);

    /// <summary>Utility augment T3 defensive recipe (<c>DA_Item_Recipe_UtilityAgumentT3DefensiveRecipe</c>, exact source spelling).</summary>
    public static ExtractedRecipesFinalBatchEntry UtilityAgumentT3DefensiveRecipe { get; } = new(
        AssetKey: "UtilityAgumentT3DefensiveRecipe",
        DataAssetPath: "/Game/Pioneer/Items/Recipes/UtilityAgumentT3DefensiveRecipe/DA_Item_Recipe_UtilityAgumentT3DefensiveRecipe",
        ItemClass: "/Game/Pioneer/Items/Recipes/UtilityAgumentT3DefensiveRecipe/BP_Item_Recipe_UtilityAgumentT3DefensiveRecipe.BP_Item_Recipe_UtilityAgumentT3DefensiveRecipe_C",
        DefaultPickupMesh: SharedRecipeMesh,
        DialogueObjectTag: "DialogueBucketParameter.Item.Recipe.Augment",
        ItemCategory: 18,
        Purpose: null,
        DevelopmentAvailability: 2,
        CanDrop: null,
        Weight: null,
        MaxStackCount: null,
        Tags: ["Online.Release.Base"],
        DropTags:
        [
            "Item.Drop.Type.Recipe",
            "Item.Drop.Category.Area.Medical",
            "Item.Drop.Category.Area.Security",
            "Item.Drop.Tier.Mid",
        ],
        StaticLootAvoidGroups: null,
        InventoryItemTypeTags: ["Inventory.ItemType.Recipe"]);

    /// <summary>Utility augment T3 healing recipe (<c>DA_Item_Recipe_UtilityAgumentT3HealingRecipe</c>, exact source spelling).</summary>
    public static ExtractedRecipesFinalBatchEntry UtilityAgumentT3HealingRecipe { get; } = new(
        AssetKey: "UtilityAgumentT3HealingRecipe",
        DataAssetPath: "/Game/Pioneer/Items/Recipes/UtilityAgumentT3HealingRecipe/DA_Item_Recipe_UtilityAgumentT3HealingRecipe",
        ItemClass: "/Game/Pioneer/Items/Recipes/UtilityAgumentT3HealingRecipe/BP_Item_Recipe_UtilityAgumentT3HealingRecipe.BP_Item_Recipe_UtilityAgumentT3HealingRecipe_C",
        DefaultPickupMesh: SharedRecipeMesh,
        DialogueObjectTag: "DialogueBucketParameter.Item.Recipe.Augment",
        ItemCategory: 18,
        Purpose: null,
        DevelopmentAvailability: 2,
        CanDrop: null,
        Weight: null,
        MaxStackCount: null,
        Tags: ["Online.Release.Base"],
        DropTags:
        [
            "Item.Drop.Type.Recipe",
            "Item.Drop.Category.Area.Medical",
            "Item.Drop.Category.Area.Security",
            "Item.Drop.Tier.Mid",
        ],
        StaticLootAvoidGroups: null,
        InventoryItemTypeTags: ["Inventory.ItemType.Recipe"]);

    /// <summary>Utility augment T3 smoke recipe (<c>DA_Item_Recipe_UtilityAugmentT3SmokeRecipe</c>).</summary>
    public static ExtractedRecipesFinalBatchEntry UtilityAugmentT3SmokeRecipe { get; } = new(
        AssetKey: "UtilityAugmentT3SmokeRecipe",
        DataAssetPath: "/Game/Pioneer/Items/Recipes/UtilityAugmentT3SmokeRecipe/DA_Item_Recipe_UtilityAugmentT3SmokeRecipe",
        ItemClass: "/Game/Pioneer/Items/Recipes/UtilityAugmentT3SmokeRecipe/BP_Item_Recipe_UtilityAugmentT3SmokeRecipe.BP_Item_Recipe_UtilityAugmentT3SmokeRecipe_C",
        DefaultPickupMesh: SharedRecipeMesh,
        DialogueObjectTag: "DialogueBucketParameter.Item.Recipe.Augment",
        ItemCategory: 18,
        Purpose: null,
        DevelopmentAvailability: 2,
        CanDrop: null,
        Weight: null,
        MaxStackCount: null,
        Tags: ["Online.Release.1.26"],
        DropTags:
        [
            "Item.Drop.Type.Recipe",
            "Item.Drop.Category.Area.Medical",
            "Item.Drop.Category.Area.Security",
            "Item.Drop.Tier.Mid",
        ],
        StaticLootAvoidGroups: null,
        InventoryItemTypeTags: ["Inventory.ItemType.Recipe"]);

    /// <summary>White flag recipe (<c>DA_Item_Recipe_WhiteFlagRecipe</c>).</summary>
    public static ExtractedRecipesFinalBatchEntry WhiteFlagRecipe { get; } = new(
        AssetKey: "WhiteFlagRecipe",
        DataAssetPath: "/Game/Pioneer/Items/Recipes/WhiteFlagRecipe/DA_Item_Recipe_WhiteFlagRecipe",
        ItemClass: "/Game/Pioneer/Items/Recipes/WhiteFlagRecipe/BP_Item_Recipe_WhiteFlagRecipe.BP_Item_Recipe_WhiteFlagRecipe_C",
        DefaultPickupMesh: SharedRecipeMesh,
        DialogueObjectTag: "DialogueBucketParameter.Item.Recipe.WhiteFlag",
        ItemCategory: 18,
        Purpose: null,
        DevelopmentAvailability: 2,
        CanDrop: false,
        Weight: null,
        MaxStackCount: null,
        Tags: ["Online.Release.1.26"],
        DropTags: ["Item.Drop.Type.Recipe"],
        StaticLootAvoidGroups: null,
        InventoryItemTypeTags: ["Inventory.ItemType.Recipe"]);

    /// <summary>Yellow glowstick recipe (<c>DA_Item_Recipe_YellowGlowStickRecipe</c>).</summary>
    public static ExtractedRecipesFinalBatchEntry YellowGlowStickRecipe { get; } = new(
        AssetKey: "YellowGlowStickRecipe",
        DataAssetPath: "/Game/Pioneer/Items/Recipes/YellowGlowStickRecipe/DA_Item_Recipe_YellowGlowStickRecipe",
        ItemClass: "/Game/Pioneer/Items/Recipes/YellowGlowStickRecipe/BP_Item_Recipe_YellowGlowStickRecipe.BP_Item_Recipe_YellowGlowStickRecipe_C",
        DefaultPickupMesh: SharedRecipeMesh,
        DialogueObjectTag: "DialogueBucketParameter.Item.Recipe.YellowGlowStickRecipe",
        ItemCategory: 18,
        Purpose: null,
        DevelopmentAvailability: 2,
        CanDrop: null,
        Weight: null,
        MaxStackCount: null,
        Tags: ["Online.Release.Base"],
        DropTags:
        [
            "Item.Drop.Type.Recipe",
            "Item.Drop.Category.Area.Electrical",
            "Item.Drop.Category.Area.Technological",
            "Item.Drop.Category.Area.Security",
            "Item.Drop.Tier.Low",
        ],
        StaticLootAvoidGroups: null,
        InventoryItemTypeTags: ["Inventory.ItemType.Recipe"]);

    /// <summary>All fifteen extracted recipe definitions in the final batch (11).</summary>
    public static ImmutableArray<ExtractedRecipesFinalBatchEntry> All { get; } =
    [
        RecipeWolfpack,
        RedGlowstickRecipe,
        SmokeGrenadeRecipe,
        Snubnose01Recipe,
        SurgeCoilRecipe,
        TacticalAugmentT3RevivalRecipe,
        TetherGrenadeRecipe,
        TetherGunRecipe,
        TimedMineRecipe,
        TrailBlazerRecipe,
        UtilityAgumentT3DefensiveRecipe,
        UtilityAgumentT3HealingRecipe,
        UtilityAugmentT3SmokeRecipe,
        WhiteFlagRecipe,
        YellowGlowStickRecipe,
    ];
}
