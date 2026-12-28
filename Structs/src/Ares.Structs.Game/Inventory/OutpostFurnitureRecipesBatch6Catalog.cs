using System.Collections.Immutable;

namespace Ares.Structs.Game.Inventory;

/// <summary>
/// Extracted catalog entry for an outpost furniture-design item (<c>DA_Item_OutpostFurnitureRecipe_*</c>).
/// Absent or unresolved fields remain explicitly <see langword="null"/>.
/// </summary>
/// <param name="AssetKey">Folder/identifier key from the game archives.</param>
/// <param name="DataAssetPath">Package path of the item data asset.</param>
/// <param name="ItemClass">Full class path of <c>ItemClass</c>.</param>
/// <param name="DefaultPickupMesh">Full path of <c>DefaultPickupMesh</c>.</param>
/// <param name="DialogueObjectTag">Serialized <c>DialogueObjectTag</c> tag name.</param>
/// <param name="ItemCategory">Serialized <c>ItemCategory</c> enum value.</param>
/// <param name="Purpose">Serialized <c>Purpose</c> enum value.</param>
/// <param name="DevelopmentAvailability">Serialized <c>DevelopmentAvailability</c> enum value.</param>
/// <param name="CanDrop">Whether the item can be dropped (<c>CanDrop</c>), or <see langword="null"/> when omitted.</param>
/// <param name="Weight">Item weight, or <see langword="null"/> when omitted.</param>
/// <param name="MaxStackCount">Maximum stack count, or <see langword="null"/> when omitted.</param>
/// <param name="InventoryItemTypeTags">Inventory item type tags from <c>DA_Item_OutpostFurnitureRecipe_*</c>.</param>
/// <param name="Tags">Gameplay tags from <c>DA_Item_OutpostFurnitureRecipe_*</c>.</param>
/// <param name="DropTags">Drop tags from <c>DA_Item_OutpostFurnitureRecipe_*</c>.</param>
public sealed record OutpostFurnitureRecipeBatch6Entry(
    string AssetKey,
    string DataAssetPath,
    string ItemClass,
    string DefaultPickupMesh,
    string DialogueObjectTag,
    int ItemCategory,
    int Purpose,
    int DevelopmentAvailability,
    bool? CanDrop,
    double? Weight,
    int? MaxStackCount,
    ImmutableArray<string> InventoryItemTypeTags,
    ImmutableArray<string> Tags,
    ImmutableArray<string> DropTags);

/// <summary>
/// Verified catalog definitions for extracted outpost furniture-design items (batch 6: items 51–60 of 103) from
/// <c>next-batch-outpost-6.json</c>. Absent or unresolved fields remain explicitly <see langword="null"/>.
/// </summary>
public static class OutpostFurnitureRecipesBatch6Catalog
{
    private const string SharedRecipeMesh = "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Shared/SM_FurnitureRecipes_01_A.SM_FurnitureRecipes_01_A";

    /// <summary>Study Ceiling Lamp (<c>DA_Item_OutpostFurnitureRecipe_Res_CeilingLamp_01_A</c>).</summary>
    public static OutpostFurnitureRecipeBatch6Entry ResCeilingLamp01A { get; } = new(
        AssetKey: "Res_CeilingLamp_01_A",
        DataAssetPath: "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Res_CeilingLamp_01_A/DA_Item_OutpostFurnitureRecipe_Res_CeilingLamp_01_A",
        ItemClass: "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Res_CeilingLamp_01_A/BP_Item_OutpostFurnitureRecipe_Res_CeilingLamp_01_A.BP_Item_OutpostFurnitureRecipe_Res_CeilingLamp_01_A_C",
        DefaultPickupMesh: SharedRecipeMesh,
        DialogueObjectTag: "DialogueBucketParameter.Item.Recipe.Furniture.StudyCeilingLamp",
        ItemCategory: 18,
        Purpose: 6,
        DevelopmentAvailability: 2,
        CanDrop: null,
        Weight: null,
        MaxStackCount: null,
        InventoryItemTypeTags: ["Inventory.ItemType.Recipe.OutpostFurniture"],
        Tags: ["Online.Release.2.0"],
        DropTags: ["Item.Drop.Type.FurnitureDesigns", "Item.Drop.Rarity.03Rare"]);

    /// <summary>Sturdy Faculty Chair (<c>DA_Item_OutpostFurnitureRecipe_Res_Chair_02_A</c>).</summary>
    public static OutpostFurnitureRecipeBatch6Entry ResChair02A { get; } = new(
        AssetKey: "Res_Chair_02_A",
        DataAssetPath: "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Res_Chair_02_A/DA_Item_OutpostFurnitureRecipe_Res_Chair_02_A",
        ItemClass: "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Res_Chair_02_A/BP_Item_OutpostFurnitureRecipe_Res_Chair_02_A.BP_Item_OutpostFurnitureRecipe_Res_Chair_02_A_C",
        DefaultPickupMesh: SharedRecipeMesh,
        DialogueObjectTag: "DialogueBucketParameter.Item.Recipe.Furniture.SturdyFacultyChair",
        ItemCategory: 18,
        Purpose: 6,
        DevelopmentAvailability: 2,
        CanDrop: null,
        Weight: null,
        MaxStackCount: null,
        InventoryItemTypeTags: ["Inventory.ItemType.Recipe.OutpostFurniture"],
        Tags: ["Online.Release.2.0"],
        DropTags: ["Item.Drop.Type.FurnitureDesigns", "Item.Drop.Rarity.03Rare"]);

    /// <summary>Polished Faculty Chair (<c>DA_Item_OutpostFurnitureRecipe_Res_Chair_03_A</c>).</summary>
    public static OutpostFurnitureRecipeBatch6Entry ResChair03A { get; } = new(
        AssetKey: "Res_Chair_03_A",
        DataAssetPath: "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Res_Chair_03_A/DA_Item_OutpostFurnitureRecipe_Res_Chair_03_A",
        ItemClass: "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Res_Chair_03_A/BP_Item_OutpostFurnitureRecipe_Res_Chair_03_A.BP_Item_OutpostFurnitureRecipe_Res_Chair_03_A_C",
        DefaultPickupMesh: SharedRecipeMesh,
        DialogueObjectTag: "DialogueBucketParameter.Item.Recipe.Furniture.PolishedFacultyChair",
        ItemCategory: 18,
        Purpose: 6,
        DevelopmentAvailability: 2,
        CanDrop: null,
        Weight: null,
        MaxStackCount: null,
        InventoryItemTypeTags: ["Inventory.ItemType.Recipe.OutpostFurniture"],
        Tags: ["Online.Release.2.0"],
        DropTags: ["Item.Drop.Type.FurnitureDesigns", "Item.Drop.Rarity.01Common"]);

    /// <summary>Clinic Medical Cabinet (<c>DA_Item_OutpostFurnitureRecipe_Res_DrawerMedical_01_A</c>).</summary>
    public static OutpostFurnitureRecipeBatch6Entry ResDrawerMedical01A { get; } = new(
        AssetKey: "Res_DrawerMedical_01_A",
        DataAssetPath: "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Res_DrawerMedical_01_A/DA_Item_OutpostFurnitureRecipe_Res_DrawerMedical_01_A",
        ItemClass: "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Res_DrawerMedical_01_A/BP_Item_OutpostFurnitureRecipe_Res_DrawerMedical_01_A.BP_Item_OutpostFurnitureRecipe_Res_DrawerMedical_01_A_C",
        DefaultPickupMesh: SharedRecipeMesh,
        DialogueObjectTag: "DialogueBucketParameter.Item.Recipe.Furniture.ClinicMedicalCabinet",
        ItemCategory: 18,
        Purpose: 6,
        DevelopmentAvailability: 2,
        CanDrop: null,
        Weight: null,
        MaxStackCount: null,
        InventoryItemTypeTags: ["Inventory.ItemType.Recipe.OutpostFurniture"],
        Tags: ["Online.Release.2.0"],
        DropTags: ["Item.Drop.Type.FurnitureDesigns", "Item.Drop.Rarity.02Uncommon"]);

    /// <summary>Faculty Dresser (<c>DA_Item_OutpostFurnitureRecipe_Res_Drawer_01_A</c>).</summary>
    public static OutpostFurnitureRecipeBatch6Entry ResDrawer01A { get; } = new(
        AssetKey: "Res_Drawer_01_A",
        DataAssetPath: "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Res_Drawer_01_A/DA_Item_OutpostFurnitureRecipe_Res_Drawer_01_A",
        ItemClass: "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Res_Drawer_01_A/BP_Item_OutpostFurnitureRecipe_Res_Drawer_01_A.BP_Item_OutpostFurnitureRecipe_Res_Drawer_01_A_C",
        DefaultPickupMesh: SharedRecipeMesh,
        DialogueObjectTag: "DialogueBucketParameter.Item.Recipe.Furniture.FacultyDresser",
        ItemCategory: 18,
        Purpose: 6,
        DevelopmentAvailability: 2,
        CanDrop: null,
        Weight: null,
        MaxStackCount: null,
        InventoryItemTypeTags: ["Inventory.ItemType.Recipe.OutpostFurniture"],
        Tags: ["Online.Release.2.0"],
        DropTags: ["Item.Drop.Type.FurnitureDesigns", "Item.Drop.Rarity.03Rare"]);

    /// <summary>Study Piano (<c>DA_Item_OutpostFurnitureRecipe_Res_Piano_01_A</c>).</summary>
    public static OutpostFurnitureRecipeBatch6Entry ResPiano01A { get; } = new(
        AssetKey: "Res_Piano_01_A",
        DataAssetPath: "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Res_Piano_01_A/DA_Item_OutpostFurnitureRecipe_Res_Piano_01_A",
        ItemClass: "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Res_Piano_01_A/BP_Item_OutpostFurnitureRecipe_Res_Piano_01_A.BP_Item_OutpostFurnitureRecipe_Res_Piano_01_A_C",
        DefaultPickupMesh: SharedRecipeMesh,
        DialogueObjectTag: "DialogueBucketParameter.Item.Recipe.Furniture.StudyPiano",
        ItemCategory: 18,
        Purpose: 6,
        DevelopmentAvailability: 2,
        CanDrop: null,
        Weight: null,
        MaxStackCount: null,
        InventoryItemTypeTags: ["Inventory.ItemType.Recipe.OutpostFurniture"],
        Tags: ["Online.Release.2.0"],
        DropTags: ["Item.Drop.Type.FurnitureDesigns", "Item.Drop.Rarity.05Legendary"]);

    /// <summary>Study Armchair (<c>DA_Item_OutpostFurnitureRecipe_Res_Sofa_01_Y150_A</c>).</summary>
    public static OutpostFurnitureRecipeBatch6Entry ResSofa01Y150A { get; } = new(
        AssetKey: "Res_Sofa_01_Y150_A",
        DataAssetPath: "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Res_Sofa_01_Y150_A/DA_Item_OutpostFurnitureRecipe_Res_Sofa_01_Y150_A",
        ItemClass: "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Res_Sofa_01_Y150_A/BP_Item_OutpostFurnitureRecipe_Res_Sofa_01_Y150_A.BP_Item_OutpostFurnitureRecipe_Res_Sofa_01_Y150_A_C",
        DefaultPickupMesh: SharedRecipeMesh,
        DialogueObjectTag: "DialogueBucketParameter.Item.Recipe.Furniture.StudyArmchair",
        ItemCategory: 18,
        Purpose: 6,
        DevelopmentAvailability: 2,
        CanDrop: null,
        Weight: null,
        MaxStackCount: null,
        InventoryItemTypeTags: ["Inventory.ItemType.Recipe.OutpostFurniture"],
        Tags: ["Online.Release.2.0"],
        DropTags: ["Item.Drop.Type.FurnitureDesigns", "Item.Drop.Rarity.02Uncommon"]);

    /// <summary>Printed Fabric Chair (<c>DA_Item_OutpostFurnitureRecipe_Res_Sofa_01_Y150_A_Patterns</c>).</summary>
    public static OutpostFurnitureRecipeBatch6Entry ResSofa01Y150APatterns { get; } = new(
        AssetKey: "Res_Sofa_01_Y150_A_Patterns",
        DataAssetPath: "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Res_Sofa_01_Y150_A_Patterns/DA_Item_OutpostFurnitureRecipe_Res_Sofa_01_Y150_A_Patterns",
        ItemClass: "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Res_Sofa_01_Y150_A_Patterns/BP_Item_OutpostFurnitureRecipe_Res_Sofa_01_Y150_A_Patterns.BP_Item_OutpostFurnitureRecipe_Res_Sofa_01_Y150_A_Patterns_C",
        DefaultPickupMesh: SharedRecipeMesh,
        DialogueObjectTag: "DialogueBucketParameter.Item.Recipe.Furniture.PrintedFabricChair",
        ItemCategory: 18,
        Purpose: 6,
        DevelopmentAvailability: 2,
        CanDrop: false,
        Weight: null,
        MaxStackCount: null,
        InventoryItemTypeTags: ["Inventory.ItemType.Recipe.OutpostFurniture"],
        Tags: ["Online.Release.2.0"],
        DropTags: ["Item.Drop.Type.FurnitureDesigns", "Item.Drop.Rarity.03Rare"]);

    /// <summary>Geometric Fabric Chair (<c>DA_Item_OutpostFurnitureRecipe_Res_Sofa_01_Y150_A_Patterns_Geo</c>).</summary>
    public static OutpostFurnitureRecipeBatch6Entry ResSofa01Y150APatternsGeo { get; } = new(
        AssetKey: "Res_Sofa_01_Y150_A_Patterns_Geo",
        DataAssetPath: "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Res_Sofa_01_Y150_A_Patterns_Geo/DA_Item_OutpostFurnitureRecipe_Res_Sofa_01_Y150_A_Patterns_Geo",
        ItemClass: "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Res_Sofa_01_Y150_A_Patterns_Geo/BP_Item_OutpostFurnitureRecipe_Res_Sofa_01_Y150_A_Patterns_Geo.BP_Item_OutpostFurnitureRecipe_Res_Sofa_01_Y150_A_Patterns_Geo_C",
        DefaultPickupMesh: SharedRecipeMesh,
        DialogueObjectTag: "DialogueBucketParameter.Item.Recipe.Furniture.GeometricFabricChair",
        ItemCategory: 18,
        Purpose: 6,
        DevelopmentAvailability: 2,
        CanDrop: null,
        Weight: null,
        MaxStackCount: null,
        InventoryItemTypeTags: ["Inventory.ItemType.Recipe.OutpostFurniture"],
        Tags: ["Online.Release.2.0"],
        DropTags: ["Item.Drop.Type.FurnitureDesigns", "Item.Drop.Rarity.03Rare"]);

    /// <summary>Green Geometric Chair (<c>DA_Item_OutpostFurnitureRecipe_Res_Sofa_01_Y150_A_Patterns_Green_Grometry</c>).</summary>
    public static OutpostFurnitureRecipeBatch6Entry ResSofa01Y150APatternsGreenGrometry { get; } = new(
        AssetKey: "Res_Sofa_01_Y150_A_Patterns_Green_Grometry",
        DataAssetPath: "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Res_Sofa_01_Y150_A_Patterns_Green_Grometry/DA_Item_OutpostFurnitureRecipe_Res_Sofa_01_Y150_A_Patterns_Green_Grometry",
        ItemClass: "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Res_Sofa_01_Y150_A_Patterns_Green_Grometry/BP_Item_OutpostFurnitureRecipe_Res_Sofa_01_Y150_A_Patterns_Green_Grometry.BP_Item_OutpostFurnitureRecipe_Res_Sofa_01_Y150_A_Patterns_Green_Grometry_C",
        DefaultPickupMesh: SharedRecipeMesh,
        DialogueObjectTag: "DialogueBucketParameter.Item.Recipe.Furniture.GreenGeometricChair",
        ItemCategory: 18,
        Purpose: 6,
        DevelopmentAvailability: 2,
        CanDrop: null,
        Weight: null,
        MaxStackCount: null,
        InventoryItemTypeTags: ["Inventory.ItemType.Recipe.OutpostFurniture"],
        Tags: ["Online.Release.2.0"],
        DropTags: ["Item.Drop.Type.FurnitureDesigns", "Item.Drop.Rarity.03Rare"]);

    /// <summary>All 10 extracted furniture-design entries in batch 6.</summary>
    public static ImmutableArray<OutpostFurnitureRecipeBatch6Entry> All { get; } =
    [
        ResCeilingLamp01A,
        ResChair02A,
        ResChair03A,
        ResDrawerMedical01A,
        ResDrawer01A,
        ResPiano01A,
        ResSofa01Y150A,
        ResSofa01Y150APatterns,
        ResSofa01Y150APatternsGeo,
        ResSofa01Y150APatternsGreenGrometry,
    ];
}
