namespace Ares.Structs.Game.Inventory;

/// <summary>
/// Extracted data-asset properties for a recipe item (<c>DA_Item_Recipe_*</c>)
/// sourced from <c>next-batch-recipes-8.json</c>.
/// Absent or undecoded properties remain explicitly <see langword="null"/>.
/// </summary>
/// <param name="AssetName">Export asset name (<c>DA_Item_Recipe_*</c>).</param>
/// <param name="DataAssetPath">Package path of the item data asset.</param>
/// <param name="ItemClass">Full class path of the item blueprint.</param>
/// <param name="DefaultPickupMesh">Object path of <c>DefaultPickupMesh</c>.</param>
/// <param name="DialogueObjectTag">Dialogue object tag from <c>DialogueObjectTag.TagName</c>.</param>
/// <param name="Weight">Item weight, or <see langword="null"/> when omitted.</param>
/// <param name="MaxStackCount">Maximum stack count (<c>MaxStackCount</c>), or <see langword="null"/> when omitted.</param>
/// <param name="ItemCategory">Raw <c>ItemCategory</c> enum value.</param>
/// <param name="Purpose">Raw <c>Purpose</c> enum value, or <see langword="null"/> when omitted.</param>
/// <param name="CanDrop">Whether the item can be dropped (<c>CanDrop</c>), or <see langword="null"/> when omitted.</param>
/// <param name="DevelopmentAvailability">Raw <c>DevelopmentAvailability</c> enum value.</param>
/// <param name="InventoryItemTypeTags">Inventory item type tags.</param>
/// <param name="Tags">Asset tags from <c>Tags</c>.</param>
/// <param name="DropTags">Drop tags from <c>DropTags</c>.</param>
/// <param name="StaticLootAvoidGroups">Static loot avoid group tags, or <see langword="null"/> when omitted.</param>
public sealed record RecipesBatch8ItemDefinition(
    string AssetName,
    string DataAssetPath,
    string ItemClass,
    string DefaultPickupMesh,
    string DialogueObjectTag,
    double? Weight,
    int? MaxStackCount,
    int ItemCategory,
    int? Purpose,
    bool? CanDrop,
    int DevelopmentAvailability,
    IReadOnlyList<string> InventoryItemTypeTags,
    IReadOnlyList<string> Tags,
    IReadOnlyList<string> DropTags,
    IReadOnlyList<string>? StaticLootAvoidGroups);

/// <summary>
/// Catalog of the 10 extracted <c>DA_Item_Recipe_*</c> definitions sourced from
/// <c>next-batch-recipes-8.json</c>.
/// </summary>
public static class RecipesBatch8Catalog
{
    private const string SharedRecipeMesh = "/Game/Pioneer/Items/Recipes/Shared/SM_Recipes_01_A.SM_Recipes_01_A";

    /// <summary><c>DA_Item_Recipe_Recipe_IlToro</c>.</summary>
    public static RecipesBatch8ItemDefinition RecipeIlToro { get; } = new(
        AssetName: "DA_Item_Recipe_Recipe_IlToro",
        DataAssetPath: "/Game/Pioneer/Items/Recipes/Recipe_IlToro/DA_Item_Recipe_Recipe_IlToro",
        ItemClass: "/Game/Pioneer/Items/Recipes/Recipe_IlToro/BP_Item_Recipe_Recipe_IlToro.BP_Item_Recipe_Recipe_IlToro_C",
        DefaultPickupMesh: SharedRecipeMesh,
        DialogueObjectTag: "DialogueBucketParameter.Item.Recipe.IlToroRecipe",
        Weight: null,
        MaxStackCount: null,
        ItemCategory: 18,
        Purpose: null,
        CanDrop: null,
        DevelopmentAvailability: 2,
        InventoryItemTypeTags: ["Inventory.ItemType.Recipe"],
        Tags: ["Online.Release.Base"],
        DropTags:
        [
            "Item.Drop.Category.Area.Raider",
            "Item.Drop.Type.Recipe",
            "Item.Drop.Tier.Low",
        ],
        StaticLootAvoidGroups:
        [
            "Item.Drop.Type.Recipe",
            "Item.Drop.Type.Equipment",
        ]);

    /// <summary><c>DA_Item_Recipe_Recipe_JoltMine</c>.</summary>
    public static RecipesBatch8ItemDefinition RecipeJoltMine { get; } = new(
        AssetName: "DA_Item_Recipe_Recipe_JoltMine",
        DataAssetPath: "/Game/Pioneer/Items/Recipes/Recipe_JoltMine/DA_Item_Recipe_Recipe_JoltMine",
        ItemClass: "/Game/Pioneer/Items/Recipes/Recipe_JoltMine/BP_Item_Recipe_Recipe_JoltMine.BP_Item_Recipe_Recipe_JoltMine_C",
        DefaultPickupMesh: SharedRecipeMesh,
        DialogueObjectTag: "DialogueBucketParameter.Item.Recipe.JoltMineRecipe",
        Weight: null,
        MaxStackCount: null,
        ItemCategory: 18,
        Purpose: null,
        CanDrop: null,
        DevelopmentAvailability: 2,
        InventoryItemTypeTags: ["Inventory.ItemType.Recipe"],
        Tags: ["Online.Release.Base"],
        DropTags:
        [
            "Item.Drop.Type.Recipe",
            "Item.Drop.Category.Area.Industrial",
            "Item.Drop.Category.Area.Mechanical",
            "Item.Drop.Tier.Low",
        ],
        StaticLootAvoidGroups:
        [
            "Item.Drop.Type.Recipe",
            "Item.Drop.Type.Equipment",
        ]);

    /// <summary><c>DA_Item_Recipe_Recipe_JumpMine</c>.</summary>
    public static RecipesBatch8ItemDefinition RecipeJumpMine { get; } = new(
        AssetName: "DA_Item_Recipe_Recipe_JumpMine",
        DataAssetPath: "/Game/Pioneer/Items/Recipes/Recipe_JumpMine/DA_Item_Recipe_Recipe_JumpMine",
        ItemClass: "/Game/Pioneer/Items/Recipes/Recipe_JumpMine/BP_Item_Recipe_Recipe_JumpMine.BP_Item_Recipe_Recipe_JumpMine_C",
        DefaultPickupMesh: SharedRecipeMesh,
        DialogueObjectTag: "DialogueBucketParameter.Item.Recipe.JumpMineRecipe",
        Weight: null,
        MaxStackCount: null,
        ItemCategory: 18,
        Purpose: null,
        CanDrop: null,
        DevelopmentAvailability: 2,
        InventoryItemTypeTags: ["Inventory.ItemType.Recipe"],
        Tags: ["Online.Release.Base"],
        DropTags:
        [
            "Item.Drop.Type.Recipe",
            "Item.Drop.Category.Area.Mechanical",
            "Item.Drop.Category.Area.Industrial",
            "Item.Drop.Tier.Mid",
        ],
        StaticLootAvoidGroups:
        [
            "Item.Drop.Type.Recipe",
            "Item.Drop.Type.Equipment",
        ]);

    /// <summary><c>DA_Item_Recipe_Recipe_Jupiter</c>.</summary>
    public static RecipesBatch8ItemDefinition RecipeJupiter { get; } = new(
        AssetName: "DA_Item_Recipe_Recipe_Jupiter",
        DataAssetPath: "/Game/Pioneer/Items/Recipes/Recipe_Jupiter/DA_Item_Recipe_Recipe_Jupiter",
        ItemClass: "/Game/Pioneer/Items/Recipes/Recipe_Jupiter/BP_Item_Recipe_Recipe_Jupiter.BP_Item_Recipe_Recipe_Jupiter_C",
        DefaultPickupMesh: SharedRecipeMesh,
        DialogueObjectTag: "DialogueBucketParameter.Item.Recipe.JupiterRecipe",
        Weight: null,
        MaxStackCount: null,
        ItemCategory: 18,
        Purpose: null,
        CanDrop: null,
        DevelopmentAvailability: 2,
        InventoryItemTypeTags: ["Inventory.ItemType.Recipe"],
        Tags: ["Online.Release.Base"],
        DropTags:
        [
            "Item.Drop.Type.Recipe",
            "Item.Drop.Tier.High",
        ],
        StaticLootAvoidGroups: ["Item.Drop.Type.Recipe"]);

    /// <summary><c>DA_Item_Recipe_Recipe_LightGunParts</c>.</summary>
    public static RecipesBatch8ItemDefinition RecipeLightGunParts { get; } = new(
        AssetName: "DA_Item_Recipe_Recipe_LightGunParts",
        DataAssetPath: "/Game/Pioneer/Items/Recipes/Recipe_LightGunParts/DA_Item_Recipe_Recipe_LightGunParts",
        ItemClass: "/Game/Pioneer/Items/Recipes/Recipe_LightGunParts/BP_Item_Recipe_Recipe_LightGunParts.BP_Item_Recipe_Recipe_LightGunParts_C",
        DefaultPickupMesh: SharedRecipeMesh,
        DialogueObjectTag: "DialogueBucketParameter.Item.Recipe.LightGunPartsRecipe",
        Weight: null,
        MaxStackCount: null,
        ItemCategory: 18,
        Purpose: null,
        CanDrop: null,
        DevelopmentAvailability: 2,
        InventoryItemTypeTags: ["Inventory.ItemType.Recipe"],
        Tags: ["Online.Release.Base"],
        DropTags:
        [
            "Item.Drop.Category.Area.Raider",
            "Item.Drop.Type.Recipe",
            "Item.Drop.Tier.Low",
        ],
        StaticLootAvoidGroups:
        [
            "Item.Drop.Type.Recipe",
            "Item.Drop.Type.Equipment",
        ]);

    /// <summary><c>DA_Item_Recipe_Recipe_LightweightStock</c>.</summary>
    public static RecipesBatch8ItemDefinition RecipeLightweightStock { get; } = new(
        AssetName: "DA_Item_Recipe_Recipe_LightweightStock",
        DataAssetPath: "/Game/Pioneer/Items/Recipes/Recipe_LightweightStock/DA_Item_Recipe_Recipe_LightweightStock",
        ItemClass: "/Game/Pioneer/Items/Recipes/Recipe_LightweightStock/BP_Item_Recipe_Recipe_LightweightStock.BP_Item_Recipe_Recipe_LightweightStock_C",
        DefaultPickupMesh: SharedRecipeMesh,
        DialogueObjectTag: "DialogueBucketParameter.Item.Recipe.LightweightStockRecipe",
        Weight: null,
        MaxStackCount: null,
        ItemCategory: 18,
        Purpose: null,
        CanDrop: null,
        DevelopmentAvailability: 2,
        InventoryItemTypeTags: ["Inventory.ItemType.Recipe"],
        Tags: ["Online.Release.Base"],
        DropTags:
        [
            "Item.Drop.Type.Recipe",
            "Item.Drop.Tier.High",
        ],
        StaticLootAvoidGroups: ["Item.Drop.Type.Recipe"]);

    /// <summary><c>DA_Item_Recipe_LootingAugmentT3CustodianRecipe</c>.</summary>
    public static RecipesBatch8ItemDefinition LootingAugmentT3CustodianRecipe { get; } = new(
        AssetName: "DA_Item_Recipe_LootingAugmentT3CustodianRecipe",
        DataAssetPath: "/Game/Pioneer/Items/Recipes/Recipe_LootingAugmentT3CustodianRecipe/DA_Item_Recipe_LootingAugmentT3CustodianRecipe",
        ItemClass: "/Game/Pioneer/Items/Recipes/Recipe_LootingAugmentT3CustodianRecipe/BP_Item_Recipe_LootingAugmentT3CustodianRecipe.BP_Item_Recipe_LootingAugmentT3CustodianRecipe_C",
        DefaultPickupMesh: SharedRecipeMesh,
        DialogueObjectTag: "DialogueBucketParameter.Item.Recipe.Augment",
        Weight: null,
        MaxStackCount: null,
        ItemCategory: 18,
        Purpose: null,
        CanDrop: null,
        DevelopmentAvailability: 2,
        InventoryItemTypeTags: ["Inventory.ItemType.Recipe"],
        Tags: ["Online.Release.1.13"],
        DropTags:
        [
            "Item.Drop.Type.Recipe",
            "Item.Drop.Category.Area.Medical",
            "Item.Drop.Category.Area.Security",
            "Item.Drop.Tier.Mid",
        ],
        StaticLootAvoidGroups: null);

    /// <summary><c>DA_Item_Recipe_Recipe_LureGrenade</c>.</summary>
    public static RecipesBatch8ItemDefinition RecipeLureGrenade { get; } = new(
        AssetName: "DA_Item_Recipe_Recipe_LureGrenade",
        DataAssetPath: "/Game/Pioneer/Items/Recipes/Recipe_LureGrenade/DA_Item_Recipe_Recipe_LureGrenade",
        ItemClass: "/Game/Pioneer/Items/Recipes/Recipe_LureGrenade/BP_Item_Recipe_Recipe_LureGrenade.BP_Item_Recipe_Recipe_LureGrenade_C",
        DefaultPickupMesh: SharedRecipeMesh,
        DialogueObjectTag: "DialogueBucketParameter.Item.Recipe.LureGrenadeRecipe",
        Weight: null,
        MaxStackCount: null,
        ItemCategory: 18,
        Purpose: null,
        CanDrop: false,
        DevelopmentAvailability: 2,
        InventoryItemTypeTags: ["Inventory.ItemType.Recipe"],
        Tags: ["Online.Release.Base"],
        DropTags:
        [
            "Item.Drop.Category.Area.Electrical",
            "Item.Drop.Category.Area.Technological",
            "Item.Drop.Type.Recipe",
        ],
        StaticLootAvoidGroups:
        [
            "Item.Drop.Type.Recipe",
            "Item.Drop.Type.Equipment",
        ]);

    /// <summary><c>DA_Item_Recipe_Recipe_MediumGunParts</c>.</summary>
    public static RecipesBatch8ItemDefinition RecipeMediumGunParts { get; } = new(
        AssetName: "DA_Item_Recipe_Recipe_MediumGunParts",
        DataAssetPath: "/Game/Pioneer/Items/Recipes/Recipe_MediumGunParts/DA_Item_Recipe_Recipe_MediumGunParts",
        ItemClass: "/Game/Pioneer/Items/Recipes/Recipe_MediumGunParts/BP_Item_Recipe_Recipe_MediumGunParts.BP_Item_Recipe_Recipe_MediumGunParts_C",
        DefaultPickupMesh: SharedRecipeMesh,
        DialogueObjectTag: "DialogueBucketParameter.Item.Recipe.MediumGunPartsRecipe",
        Weight: null,
        MaxStackCount: null,
        ItemCategory: 18,
        Purpose: null,
        CanDrop: null,
        DevelopmentAvailability: 2,
        InventoryItemTypeTags: ["Inventory.ItemType.Recipe"],
        Tags: ["Online.Release.Base"],
        DropTags:
        [
            "Item.Drop.Category.Area.Raider",
            "Item.Drop.Type.Recipe",
            "Item.Drop.Tier.Low",
        ],
        StaticLootAvoidGroups:
        [
            "Item.Drop.Type.Recipe",
            "Item.Drop.Type.Equipment",
        ]);

    /// <summary><c>DA_Item_Recipe_Recipe_MediumLMG</c>.</summary>
    public static RecipesBatch8ItemDefinition RecipeMediumLmg { get; } = new(
        AssetName: "DA_Item_Recipe_Recipe_MediumLMG",
        DataAssetPath: "/Game/Pioneer/Items/Recipes/Recipe_MediumLMG/DA_Item_Recipe_Recipe_MediumLMG",
        ItemClass: "/Game/Pioneer/Items/Recipes/Recipe_MediumLMG/BP_Item_Recipe_Recipe_MediumLMG.BP_Item_Recipe_Recipe_MediumLMG_C",
        DefaultPickupMesh: SharedRecipeMesh,
        DialogueObjectTag: "DialogueBucketParameter.Item.Recipe.TorrenteRecipe",
        Weight: null,
        MaxStackCount: null,
        ItemCategory: 18,
        Purpose: null,
        CanDrop: null,
        DevelopmentAvailability: 2,
        InventoryItemTypeTags: ["Inventory.ItemType.Recipe"],
        Tags: ["Online.Release.Base"],
        DropTags:
        [
            "Item.Drop.Type.Recipe",
            "Item.Drop.Category.Area.Raider",
            "Item.Drop.Tier.Mid",
        ],
        StaticLootAvoidGroups:
        [
            "Item.Drop.Type.Recipe",
            "Item.Drop.Type.Equipment",
        ]);

    /// <summary>All 10 extracted recipe definitions in batch 8.</summary>
    public static IReadOnlyList<RecipesBatch8ItemDefinition> Items { get; } =
    [
        RecipeIlToro,
        RecipeJoltMine,
        RecipeJumpMine,
        RecipeJupiter,
        RecipeLightGunParts,
        RecipeLightweightStock,
        LootingAugmentT3CustodianRecipe,
        RecipeLureGrenade,
        RecipeMediumGunParts,
        RecipeMediumLmg,
    ];
}
