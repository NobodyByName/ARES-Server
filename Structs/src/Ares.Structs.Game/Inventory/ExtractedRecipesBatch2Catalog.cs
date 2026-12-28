using System.Collections.Immutable;

namespace Ares.Structs.Game.Inventory;

/// <summary>
/// Verified cooked properties for an extracted batch-2 recipe <c>ItemDataAsset</c> (<c>DA_Item_Recipe_*</c>).
/// Fields absent from an asset or referencing unresolved imports remain explicitly <c>null</c>.
/// </summary>
public sealed record ExtractedRecipeBatch2Definition(
    string Name,
    string DataAssetPackage,
    string ItemClass,
    string DefaultPickupMesh,
    int ItemCategory,
    int DevelopmentAvailability,
    string DialogueObjectTag,
    ImmutableArray<string> DropTags,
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
/// Verified recipe item definitions (batch 2) extracted from cooked Arc Raiders 2.3.0
/// (UE 5.7.4, CL1438640) assets. Absent or unresolved fields remain explicitly <c>null</c>.
/// </summary>
public static class ExtractedRecipesBatch2Catalog
{
    private const string SharedRecipeMesh = "/Game/Pioneer/Items/Recipes/Shared/SM_Recipes_01_A.SM_Recipes_01_A";
    private const string SharedStencilMesh = "/Game/Pioneer/Items/Recipes/Shared/StencilParts_01/SM_StencilParts_01_A.SM_StencilParts_01_A";

    private static readonly ImmutableArray<string> s_recipeDropTags = ["Item.Drop.Type.Recipe"];
    private static readonly ImmutableArray<string> s_recipeTypeTags = ["Inventory.ItemType.Recipe"];
    private static readonly ImmutableArray<string> s_releaseBaseTags = ["Online.Release.Base"];

    /// <summary>Complex Gun Parts Blueprint — <c>DA_Item_Recipe_ComplexGunPartsRecipe</c>.</summary>
    public static ExtractedRecipeBatch2Definition ComplexGunPartsRecipe { get; } = new(
        Name: "ComplexGunPartsRecipe",
        DataAssetPackage: "/Game/Pioneer/Items/Recipes/ComplexGunPartsRecipe/DA_Item_Recipe_ComplexGunPartsRecipe",
        ItemClass: "/Game/Pioneer/Items/Recipes/ComplexGunPartsRecipe/BP_Item_Recipe_ComplexGunPartsRecipe.BP_Item_Recipe_ComplexGunPartsRecipe_C",
        DefaultPickupMesh: SharedRecipeMesh,
        ItemCategory: 18,
        DevelopmentAvailability: 2,
        DialogueObjectTag: "DialogueBucketParameter.Item.Recipe.ComplexGunPartsBlueprint",
        DropTags: ["Item.Drop.Type.Recipe", "Item.Drop.Category.Area.Security", "Item.Drop.Tier.High"],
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

    /// <summary>Crash Pad Recipe — <c>DA_Item_Recipe_CrashPadRecipe</c>.</summary>
    public static ExtractedRecipeBatch2Definition CrashPadRecipe { get; } = new(
        Name: "CrashPadRecipe",
        DataAssetPackage: "/Game/Pioneer/Items/Recipes/CrashPadRecipe/DA_Item_Recipe_CrashPadRecipe",
        ItemClass: "/Game/Pioneer/Items/Recipes/CrashPadRecipe/BP_Item_Recipe_CrashPadRecipe.BP_Item_Recipe_CrashPadRecipe_C",
        DefaultPickupMesh: SharedRecipeMesh,
        ItemCategory: 18,
        DevelopmentAvailability: 2,
        DialogueObjectTag: "DialogueBucketParameter.Item.Recipe.CrashMat",
        DropTags: s_recipeDropTags,
        Tags: ["Online.Release.1.26"],
        InventoryItemTypeTags: s_recipeTypeTags,
        CanDrop: false,
        Weight: null,
        Purpose: null,
        MaxStackCount: null,
        PickupEffectsPath: null,
        DropEffectsPath: null,
        PersistenceDataAssetPath: null,
        TrailingUnverifiedPayload: null);

    /// <summary>Dolabra Recipe — <c>DA_Item_Recipe_DolabraRecipe</c>.</summary>
    public static ExtractedRecipeBatch2Definition DolabraRecipe { get; } = new(
        Name: "DolabraRecipe",
        DataAssetPackage: "/Game/Pioneer/Items/Recipes/DolabraRecipe/DA_Item_Recipe_DolabraRecipe",
        ItemClass: "/Game/Pioneer/Items/Recipes/DolabraRecipe/BP_Item_Recipe_DolabraRecipe.BP_Item_Recipe_DolabraRecipe_C",
        DefaultPickupMesh: SharedRecipeMesh,
        ItemCategory: 18,
        DevelopmentAvailability: 2,
        DialogueObjectTag: "DialogueBucketParameter.Item.Recipe.Dolabra",
        DropTags: ["Item.Drop.Type.Recipe", "Item.Drop.Tier.High"],
        Tags: ["Online.Release.1.22"],
        InventoryItemTypeTags: s_recipeTypeTags,
        CanDrop: null,
        Weight: null,
        Purpose: null,
        MaxStackCount: null,
        PickupEffectsPath: null,
        DropEffectsPath: null,
        PersistenceDataAssetPath: null,
        TrailingUnverifiedPayload: null);

    /// <summary>Extended Barrel II Recipe — <c>DA_Item_Recipe_ExtendedBarrel02Recipe</c>.</summary>
    public static ExtractedRecipeBatch2Definition ExtendedBarrel02Recipe { get; } = new(
        Name: "ExtendedBarrel02Recipe",
        DataAssetPackage: "/Game/Pioneer/Items/Recipes/ExtendedBarrel02Recipe/DA_Item_Recipe_ExtendedBarrel02Recipe",
        ItemClass: "/Game/Pioneer/Items/Recipes/ExtendedBarrel02Recipe/BP_Item_Recipe_ExtendedBarrel02Recipe.BP_Item_Recipe_ExtendedBarrel02Recipe_C",
        DefaultPickupMesh: SharedRecipeMesh,
        ItemCategory: 18,
        DevelopmentAvailability: 2,
        DialogueObjectTag: "DialogueBucketParameter.Item.Recipe.ExtendedBarrelII",
        DropTags: ["Item.Drop.Type.Recipe", "Item.Drop.Category.Area.Residential", "Item.Drop.Category.Area.Commercial", "Item.Drop.Tier.Low"],
        Tags: ["Online.Release.1.29"],
        InventoryItemTypeTags: s_recipeTypeTags,
        CanDrop: null,
        Weight: null,
        Purpose: null,
        MaxStackCount: null,
        PickupEffectsPath: null,
        DropEffectsPath: null,
        PersistenceDataAssetPath: null,
        TrailingUnverifiedPayload: null);

    /// <summary>Fireworks Box Blueprint — <c>DA_Item_Recipe_FireworksBoxBlueprint</c>.</summary>
    public static ExtractedRecipeBatch2Definition FireworksBoxBlueprint { get; } = new(
        Name: "FireworksBoxBlueprint",
        DataAssetPackage: "/Game/Pioneer/Items/Recipes/FireworksBoxBlueprint/DA_Item_Recipe_FireworksBoxBlueprint",
        ItemClass: "/Game/Pioneer/Items/Recipes/FireworksBoxBlueprint/BP_Item_Recipe_FireworksBoxBlueprint.BP_Item_Recipe_FireworksBoxBlueprint_C",
        DefaultPickupMesh: SharedRecipeMesh,
        ItemCategory: 18,
        DevelopmentAvailability: 2,
        DialogueObjectTag: "DialogueBucketParameter.Item.Recipe.FireworksBox",
        DropTags: s_recipeDropTags,
        Tags: ["Online.Release.1.7"],
        InventoryItemTypeTags: s_recipeTypeTags,
        CanDrop: null,
        Weight: null,
        Purpose: null,
        MaxStackCount: null,
        PickupEffectsPath: null,
        DropEffectsPath: null,
        PersistenceDataAssetPath: null,
        TrailingUnverifiedPayload: null);

    /// <summary>Gas Mine Blueprint — <c>DA_Item_Recipe_GasMineRecipe</c>.</summary>
    public static ExtractedRecipeBatch2Definition GasMineRecipe { get; } = new(
        Name: "GasMineRecipe",
        DataAssetPackage: "/Game/Pioneer/Items/Recipes/GasMineRecipe/DA_Item_Recipe_GasMineRecipe",
        ItemClass: "/Game/Pioneer/Items/Recipes/GasMineRecipe/BP_Item_Recipe_GasMineRecipe.BP_Item_Recipe_GasMineRecipe_C",
        DefaultPickupMesh: SharedRecipeMesh,
        ItemCategory: 18,
        DevelopmentAvailability: 2,
        DialogueObjectTag: "DialogueBucketParameter.Item.Recipe.GasMineBlueprint",
        DropTags: s_recipeDropTags,
        Tags: ["Online.Release.1.2"],
        InventoryItemTypeTags: s_recipeTypeTags,
        CanDrop: false,
        Weight: null,
        Purpose: null,
        MaxStackCount: null,
        PickupEffectsPath: null,
        DropEffectsPath: null,
        PersistenceDataAssetPath: null,
        TrailingUnverifiedPayload: null);

    /// <summary>Grappling Hook Recipe — <c>DA_Item_Recipe_GrapplingHookRecipe</c>.</summary>
    public static ExtractedRecipeBatch2Definition GrapplingHookRecipe { get; } = new(
        Name: "GrapplingHookRecipe",
        DataAssetPackage: "/Game/Pioneer/Items/Recipes/GrapplingHookRecipe/DA_Item_Recipe_GrapplingHookRecipe",
        ItemClass: "/Game/Pioneer/Items/Recipes/GrapplingHookRecipe/BP_Item_Recipe_GrapplingHookRecipe.BP_Item_Recipe_GrapplingHookRecipe_C",
        DefaultPickupMesh: SharedRecipeMesh,
        ItemCategory: 18,
        DevelopmentAvailability: 2,
        DialogueObjectTag: "DialogueBucketParameter.Item.Recipe.GrapplingHook",
        DropTags: s_recipeDropTags,
        Tags: ["Online.Release.2.0"],
        InventoryItemTypeTags: s_recipeTypeTags,
        CanDrop: null,
        Weight: null,
        Purpose: null,
        MaxStackCount: null,
        PickupEffectsPath: null,
        DropEffectsPath: null,
        PersistenceDataAssetPath: null,
        TrailingUnverifiedPayload: null);

    /// <summary>Green Light Stick Blueprint — <c>DA_Item_Recipe_GreenGlowstickRecipe</c>.</summary>
    public static ExtractedRecipeBatch2Definition GreenGlowstickRecipe { get; } = new(
        Name: "GreenGlowstickRecipe",
        DataAssetPackage: "/Game/Pioneer/Items/Recipes/GreenGlowstickRecipe/DA_Item_Recipe_GreenGlowstickRecipe",
        ItemClass: "/Game/Pioneer/Items/Recipes/GreenGlowstickRecipe/BP_Item_Recipe_GreenGlowstickRecipe.BP_Item_Recipe_GreenGlowstickRecipe_C",
        DefaultPickupMesh: SharedRecipeMesh,
        ItemCategory: 18,
        DevelopmentAvailability: 2,
        DialogueObjectTag: "DialogueBucketParameter.Item.Recipe.GreenLightStickBlueprint",
        DropTags:
        [
            "Item.Drop.Type.Recipe",
            "Item.Drop.Category.Area.Electrical",
            "Item.Drop.Category.Area.Technological",
            "Item.Drop.Category.Area.Security",
            "Item.Drop.Tier.Low",
        ],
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

    /// <summary>Pulse Mine Blueprint — <c>DA_Item_Recipe_ImpulseMineRecipe</c>.</summary>
    public static ExtractedRecipeBatch2Definition ImpulseMineRecipe { get; } = new(
        Name: "ImpulseMineRecipe",
        DataAssetPackage: "/Game/Pioneer/Items/Recipes/ImpulseMineRecipe/DA_Item_Recipe_ImpulseMineRecipe",
        ItemClass: "/Game/Pioneer/Items/Recipes/ImpulseMineRecipe/BP_Item_Recipe_ImpulseMineRecipe.BP_Item_Recipe_ImpulseMineRecipe_C",
        DefaultPickupMesh: SharedRecipeMesh,
        ItemCategory: 18,
        DevelopmentAvailability: 2,
        DialogueObjectTag: "DialogueBucketParameter.Item.Recipe.PulseMineBlueprint",
        DropTags: s_recipeDropTags,
        Tags: ["Online.Release.1.2"],
        InventoryItemTypeTags: s_recipeTypeTags,
        CanDrop: false,
        Weight: null,
        Purpose: null,
        MaxStackCount: null,
        PickupEffectsPath: null,
        DropEffectsPath: null,
        PersistenceDataAssetPath: null,
        TrailingUnverifiedPayload: null);

    /// <summary>Banshee Item Skin Recipe — <c>DA_Item_Recipe_ItemSkin_Banshee</c>.</summary>
    public static ExtractedRecipeBatch2Definition ItemSkinBanshee { get; } = new(
        Name: "ItemSkin_Banshee",
        DataAssetPackage: "/Game/Pioneer/Items/Recipes/ItemSkin_Banshee/DA_Item_Recipe_ItemSkin_Banshee",
        ItemClass: "/Game/Pioneer/Items/Recipes/ItemSkin_Banshee/BP_Item_Recipe_ItemSkin_Banshee.BP_Item_Recipe_ItemSkin_Banshee_C",
        DefaultPickupMesh: SharedStencilMesh,
        ItemCategory: 18,
        DevelopmentAvailability: 2,
        DialogueObjectTag: "DialogueBucketParameter.Item.Recipe.ItemSkin",
        DropTags: ["Item.Drop.Type.Recipe.ItemSkin"],
        Tags: ["ItemSkin.ItemType.Recipe", "ItemSkin.Identity.Banshee", "Online.Release.2.0"],
        InventoryItemTypeTags: ["Inventory.ItemType.Recipe.ItemSkin"],
        CanDrop: false,
        Weight: null,
        Purpose: null,
        MaxStackCount: null,
        PickupEffectsPath: null,
        DropEffectsPath: null,
        PersistenceDataAssetPath: null,
        TrailingUnverifiedPayload: null);

    /// <summary>All 10 extracted batch-2 recipe item definitions.</summary>
    public static ImmutableArray<ExtractedRecipeBatch2Definition> All { get; } =
    [
        ComplexGunPartsRecipe,
        CrashPadRecipe,
        DolabraRecipe,
        ExtendedBarrel02Recipe,
        FireworksBoxBlueprint,
        GasMineRecipe,
        GrapplingHookRecipe,
        GreenGlowstickRecipe,
        ImpulseMineRecipe,
        ItemSkinBanshee,
    ];
}
