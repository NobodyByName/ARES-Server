using System.Collections.Immutable;

namespace Ares.Structs.Game.Inventory;

/// <summary>
/// Verified cooked properties for an extracted outpost furniture design <c>ItemDataAsset</c> from
/// <c>next-batch-outpost-7.json</c>. Absent, null, and unresolved fields remain explicitly <c>null</c>.
/// </summary>
/// <param name="Name">Short technical design name (for example <c>Res_Sofa_01_Y300_A</c>).</param>
/// <param name="DataAssetPackage">Unreal package path of the <c>DA_Item_OutpostFurnitureRecipe_*</c> asset.</param>
/// <param name="ItemClass">Soft class path of <c>ItemClass</c>.</param>
/// <param name="DefaultPickupMesh">Soft object path of <c>DefaultPickupMesh</c>.</param>
/// <param name="Weight">Serialized <c>Weight</c>, or <c>null</c> when absent.</param>
/// <param name="ItemCategory">Serialized <c>ItemCategory</c> enum value.</param>
/// <param name="Purpose">Serialized <c>Purpose</c> enum value.</param>
/// <param name="DevelopmentAvailability">Serialized <c>DevelopmentAvailability</c> enum value.</param>
/// <param name="MaxStackCount">Serialized <c>MaxStackCount</c>, or <c>null</c> when absent.</param>
/// <param name="CanDrop">Serialized <c>CanDrop</c>, or <c>null</c> when absent.</param>
/// <param name="DialogueObjectTag">Serialized <c>DialogueObjectTag.TagName</c>.</param>
/// <param name="InventoryItemTypeTags">Serialized <c>InventoryItemTypeTags</c> gameplay tags.</param>
/// <param name="DropTags">Serialized <c>DropTags</c> gameplay tags.</param>
/// <param name="Tags">Serialized <c>Tags</c> gameplay tags.</param>
/// <param name="PersistenceDataAssetImport">Raw import index of <c>PersistenceDataAsset</c>.</param>
/// <param name="PickupEffectsImport">Raw import index of <c>PickupEffects</c>.</param>
/// <param name="DropEffectsImport">Raw import index of <c>DropEffects</c>.</param>
/// <param name="RecipeDataAsset">Placeholder for absent <c>RecipeDataAsset</c>; always <c>null</c>.</param>
/// <param name="PersistenceDataAssetPath">Asset path of <c>PersistenceDataAsset</c>, or <c>null</c> when unresolved.</param>
/// <param name="PickupEffectsPath">Asset path of <c>PickupEffects</c>, or <c>null</c> when unresolved.</param>
/// <param name="DropEffectsPath">Asset path of <c>DropEffects</c>, or <c>null</c> when unresolved.</param>
/// <param name="DataAssetReadComplete">Whether the <c>ItemDataAsset</c> export decoded completely.</param>
/// <param name="TrailingUnverifiedPayload">Explicit placeholder for undecoded fields; always <c>null</c>.</param>
public sealed record OutpostFurnitureRecipeBatch7Definition(
    string Name,
    string DataAssetPackage,
    string ItemClass,
    string DefaultPickupMesh,
    double? Weight,
    int ItemCategory,
    int Purpose,
    int DevelopmentAvailability,
    int? MaxStackCount,
    bool? CanDrop,
    string DialogueObjectTag,
    ImmutableArray<string> InventoryItemTypeTags,
    ImmutableArray<string> DropTags,
    ImmutableArray<string> Tags,
    int PersistenceDataAssetImport,
    int PickupEffectsImport,
    int DropEffectsImport,
    string? RecipeDataAsset,
    string? PersistenceDataAssetPath,
    string? PickupEffectsPath,
    string? DropEffectsPath,
    bool DataAssetReadComplete,
    string? TrailingUnverifiedPayload);

/// <summary>
/// Batch 7 extracted outpost furniture design definitions from cooked <c>next-batch-outpost-7.json</c>.
/// Absent, null, and unresolved asset reference paths remain explicitly <c>null</c>.
/// </summary>
public static class OutpostFurnitureRecipesBatch7Catalog
{
    private const string SharedPickupMesh = "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Shared/SM_FurnitureRecipes_01_A.SM_FurnitureRecipes_01_A";
    private const string FurnitureDesignsDropTag = "Item.Drop.Type.FurnitureDesigns";

    private static readonly ImmutableArray<string> s_sharedItemTypeTags = ["Inventory.ItemType.Recipe.OutpostFurniture"];
    private static readonly ImmutableArray<string> s_sharedReleaseTags = ["Online.Release.2.0"];
    private static readonly ImmutableArray<string> s_commonDropTags = [FurnitureDesignsDropTag, "Item.Drop.Rarity.01Common"];
    private static readonly ImmutableArray<string> s_uncommonDropTags = [FurnitureDesignsDropTag, "Item.Drop.Rarity.02Uncommon"];
    private static readonly ImmutableArray<string> s_rareDropTags = [FurnitureDesignsDropTag, "Item.Drop.Rarity.03Rare"];
    private static readonly ImmutableArray<string> s_epicDropTags = [FurnitureDesignsDropTag, "Item.Drop.Rarity.04Epic"];

    /// <summary>Res_Sofa_01_Y150_A_ResearchCompany_BC — <c>SolidGreenChair</c>.</summary>
    public static OutpostFurnitureRecipeBatch7Definition Res_Sofa_01_Y150_A_ResearchCompany_BC { get; } = new(
        Name: "Res_Sofa_01_Y150_A_ResearchCompany_BC",
        DataAssetPackage: "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Res_Sofa_01_Y150_A_ResearchCompany_BC/DA_Item_OutpostFurnitureRecipe_Res_Sofa_01_Y150_A_ResearchCompany_BC",
        ItemClass: "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Res_Sofa_01_Y150_A_ResearchCompany_BC/BP_Item_OutpostFurnitureRecipe_Res_Sofa_01_Y150_A_ResearchCompany_BC.BP_Item_OutpostFurnitureRecipe_Res_Sofa_01_Y150_A_ResearchCompany_BC_C",
        DefaultPickupMesh: SharedPickupMesh,
        Weight: null,
        ItemCategory: 18,
        Purpose: 6,
        DevelopmentAvailability: 2,
        MaxStackCount: null,
        CanDrop: null,
        DialogueObjectTag: "DialogueBucketParameter.Item.Recipe.Furniture.SolidGreenChair",
        InventoryItemTypeTags: s_sharedItemTypeTags,
        DropTags: s_rareDropTags,
        Tags: s_sharedReleaseTags,
        PersistenceDataAssetImport: -13,
        PickupEffectsImport: -5,
        DropEffectsImport: -4,
        RecipeDataAsset: null,
        PersistenceDataAssetPath: null,
        PickupEffectsPath: null,
        DropEffectsPath: null,
        DataAssetReadComplete: true,
        TrailingUnverifiedPayload: null);

    /// <summary>Res_Sofa_01_Y300_A — <c>RedStudySofa</c>.</summary>
    public static OutpostFurnitureRecipeBatch7Definition Res_Sofa_01_Y300_A { get; } = new(
        Name: "Res_Sofa_01_Y300_A",
        DataAssetPackage: "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Res_Sofa_01_Y300_A/DA_Item_OutpostFurnitureRecipe_Res_Sofa_01_Y300_A",
        ItemClass: "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Res_Sofa_01_Y300_A/BP_Item_OutpostFurnitureRecipe_Res_Sofa_01_Y300_A.BP_Item_OutpostFurnitureRecipe_Res_Sofa_01_Y300_A_C",
        DefaultPickupMesh: SharedPickupMesh,
        Weight: null,
        ItemCategory: 18,
        Purpose: 6,
        DevelopmentAvailability: 2,
        MaxStackCount: null,
        CanDrop: null,
        DialogueObjectTag: "DialogueBucketParameter.Item.Recipe.Furniture.RedStudySofa",
        InventoryItemTypeTags: s_sharedItemTypeTags,
        DropTags: s_rareDropTags,
        Tags: s_sharedReleaseTags,
        PersistenceDataAssetImport: -13,
        PickupEffectsImport: -5,
        DropEffectsImport: -4,
        RecipeDataAsset: null,
        PersistenceDataAssetPath: null,
        PickupEffectsPath: null,
        DropEffectsPath: null,
        DataAssetReadComplete: true,
        TrailingUnverifiedPayload: null);

    /// <summary>Res_Sofa_01_Y300_A_Patterns — <c>PrintedLabSofa</c>.</summary>
    public static OutpostFurnitureRecipeBatch7Definition Res_Sofa_01_Y300_A_Patterns { get; } = new(
        Name: "Res_Sofa_01_Y300_A_Patterns",
        DataAssetPackage: "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Res_Sofa_01_Y300_A_Patterns/DA_Item_OutpostFurnitureRecipe_Res_Sofa_01_Y300_A_Patterns",
        ItemClass: "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Res_Sofa_01_Y300_A_Patterns/BP_Item_OutpostFurnitureRecipe_Res_Sofa_01_Y300_A_Patterns.BP_Item_OutpostFurnitureRecipe_Res_Sofa_01_Y300_A_Patterns_C",
        DefaultPickupMesh: SharedPickupMesh,
        Weight: null,
        ItemCategory: 18,
        Purpose: 6,
        DevelopmentAvailability: 2,
        MaxStackCount: null,
        CanDrop: null,
        DialogueObjectTag: "DialogueBucketParameter.Item.Recipe.Furniture.PrintedLabSofa",
        InventoryItemTypeTags: s_sharedItemTypeTags,
        DropTags: s_rareDropTags,
        Tags: s_sharedReleaseTags,
        PersistenceDataAssetImport: -13,
        PickupEffectsImport: -5,
        DropEffectsImport: -4,
        RecipeDataAsset: null,
        PersistenceDataAssetPath: null,
        PickupEffectsPath: null,
        DropEffectsPath: null,
        DataAssetReadComplete: true,
        TrailingUnverifiedPayload: null);

    /// <summary>Res_Sofa_01_Y300_A_Patterns_Geo — <c>MulticoloredGeometricSofa</c>.</summary>
    public static OutpostFurnitureRecipeBatch7Definition Res_Sofa_01_Y300_A_Patterns_Geo { get; } = new(
        Name: "Res_Sofa_01_Y300_A_Patterns_Geo",
        DataAssetPackage: "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Res_Sofa_01_Y300_A_Patterns_Geo/DA_Item_OutpostFurnitureRecipe_Res_Sofa_01_Y300_A_Patterns_Geo",
        ItemClass: "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Res_Sofa_01_Y300_A_Patterns_Geo/BP_Item_OutpostFurnitureRecipe_Res_Sofa_01_Y300_A_Patterns_Geo.BP_Item_OutpostFurnitureRecipe_Res_Sofa_01_Y300_A_Patterns_Geo_C",
        DefaultPickupMesh: SharedPickupMesh,
        Weight: null,
        ItemCategory: 18,
        Purpose: 6,
        DevelopmentAvailability: 2,
        MaxStackCount: null,
        CanDrop: null,
        DialogueObjectTag: "DialogueBucketParameter.Item.Recipe.Furniture.MulticoloredGeometricSofa",
        InventoryItemTypeTags: s_sharedItemTypeTags,
        DropTags: s_rareDropTags,
        Tags: s_sharedReleaseTags,
        PersistenceDataAssetImport: -13,
        PickupEffectsImport: -5,
        DropEffectsImport: -4,
        RecipeDataAsset: null,
        PersistenceDataAssetPath: null,
        PickupEffectsPath: null,
        DropEffectsPath: null,
        DataAssetReadComplete: true,
        TrailingUnverifiedPayload: null);

    /// <summary>Res_Sofa_01_Y300_A_Patterns_Green_Grometry — <c>GreenGeometricSofa</c> (verbatim asset spelling).</summary>
    public static OutpostFurnitureRecipeBatch7Definition Res_Sofa_01_Y300_A_Patterns_Green_Grometry { get; } = new(
        Name: "Res_Sofa_01_Y300_A_Patterns_Green_Grometry",
        DataAssetPackage: "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Res_Sofa_01_Y300_A_Patterns_Green_Grometry/DA_Item_OutpostFurnitureRecipe_Res_Sofa_01_Y300_A_Patterns_Green_Grometry",
        ItemClass: "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Res_Sofa_01_Y300_A_Patterns_Green_Grometry/BP_Item_OutpostFurnitureRecipe_Res_Sofa_01_Y300_A_Patterns_Green_Grometry.BP_Item_OutpostFurnitureRecipe_Res_Sofa_01_Y300_A_Patterns_Green_Grometry_C",
        DefaultPickupMesh: SharedPickupMesh,
        Weight: null,
        ItemCategory: 18,
        Purpose: 6,
        DevelopmentAvailability: 2,
        MaxStackCount: null,
        CanDrop: null,
        DialogueObjectTag: "DialogueBucketParameter.Item.Recipe.Furniture.GreenGeometricSofa",
        InventoryItemTypeTags: s_sharedItemTypeTags,
        DropTags: s_rareDropTags,
        Tags: s_sharedReleaseTags,
        PersistenceDataAssetImport: -13,
        PickupEffectsImport: -5,
        DropEffectsImport: -4,
        RecipeDataAsset: null,
        PersistenceDataAssetPath: null,
        PickupEffectsPath: null,
        DropEffectsPath: null,
        DataAssetReadComplete: true,
        TrailingUnverifiedPayload: null);

    /// <summary>Res_Sofa_01_Y300_A_ResearchCompany_BC — <c>GreenLabSofa</c>.</summary>
    public static OutpostFurnitureRecipeBatch7Definition Res_Sofa_01_Y300_A_ResearchCompany_BC { get; } = new(
        Name: "Res_Sofa_01_Y300_A_ResearchCompany_BC",
        DataAssetPackage: "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Res_Sofa_01_Y300_A_ResearchCompany_BC/DA_Item_OutpostFurnitureRecipe_Res_Sofa_01_Y300_A_ResearchCompany_BC",
        ItemClass: "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Res_Sofa_01_Y300_A_ResearchCompany_BC/BP_Item_OutpostFurnitureRecipe_Res_Sofa_01_Y300_A_ResearchCompany_BC.BP_Item_OutpostFurnitureRecipe_Res_Sofa_01_Y300_A_ResearchCompany_BC_C",
        DefaultPickupMesh: SharedPickupMesh,
        Weight: null,
        ItemCategory: 18,
        Purpose: 6,
        DevelopmentAvailability: 2,
        MaxStackCount: null,
        CanDrop: null,
        DialogueObjectTag: "DialogueBucketParameter.Item.Recipe.Furniture.GreenLabSofa",
        InventoryItemTypeTags: s_sharedItemTypeTags,
        DropTags: s_rareDropTags,
        Tags: s_sharedReleaseTags,
        PersistenceDataAssetImport: -13,
        PickupEffectsImport: -5,
        DropEffectsImport: -4,
        RecipeDataAsset: null,
        PersistenceDataAssetPath: null,
        PickupEffectsPath: null,
        DropEffectsPath: null,
        DataAssetReadComplete: true,
        TrailingUnverifiedPayload: null);

    /// <summary>Res_Sofa_03_A — <c>PolishedStudySofa</c> (<c>CanDrop = false</c>).</summary>
    public static OutpostFurnitureRecipeBatch7Definition Res_Sofa_03_A { get; } = new(
        Name: "Res_Sofa_03_A",
        DataAssetPackage: "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Res_Sofa_03_A/DA_Item_OutpostFurnitureRecipe_Res_Sofa_03_A",
        ItemClass: "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Res_Sofa_03_A/BP_Item_OutpostFurnitureRecipe_Res_Sofa_03_A.BP_Item_OutpostFurnitureRecipe_Res_Sofa_03_A_C",
        DefaultPickupMesh: SharedPickupMesh,
        Weight: null,
        ItemCategory: 18,
        Purpose: 6,
        DevelopmentAvailability: 2,
        MaxStackCount: null,
        CanDrop: false,
        DialogueObjectTag: "DialogueBucketParameter.Item.Recipe.Furniture.PolishedStudySofa",
        InventoryItemTypeTags: s_sharedItemTypeTags,
        DropTags: s_epicDropTags,
        Tags: s_sharedReleaseTags,
        PersistenceDataAssetImport: -13,
        PickupEffectsImport: -5,
        DropEffectsImport: -4,
        RecipeDataAsset: null,
        PersistenceDataAssetPath: null,
        PickupEffectsPath: null,
        DropEffectsPath: null,
        DataAssetReadComplete: true,
        TrailingUnverifiedPayload: null);

    /// <summary>Res_Table_01_A — <c>BatteredFacultyTable</c>.</summary>
    public static OutpostFurnitureRecipeBatch7Definition Res_Table_01_A { get; } = new(
        Name: "Res_Table_01_A",
        DataAssetPackage: "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Res_Table_01_A/DA_Item_OutpostFurnitureRecipe_Res_Table_01_A",
        ItemClass: "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Res_Table_01_A/BP_Item_OutpostFurnitureRecipe_Res_Table_01_A.BP_Item_OutpostFurnitureRecipe_Res_Table_01_A_C",
        DefaultPickupMesh: SharedPickupMesh,
        Weight: null,
        ItemCategory: 18,
        Purpose: 6,
        DevelopmentAvailability: 2,
        MaxStackCount: null,
        CanDrop: null,
        DialogueObjectTag: "DialogueBucketParameter.Item.Recipe.Furniture.BatteredFacultyTable",
        InventoryItemTypeTags: s_sharedItemTypeTags,
        DropTags: s_commonDropTags,
        Tags: s_sharedReleaseTags,
        PersistenceDataAssetImport: -13,
        PickupEffectsImport: -5,
        DropEffectsImport: -4,
        RecipeDataAsset: null,
        PersistenceDataAssetPath: null,
        PickupEffectsPath: null,
        DropEffectsPath: null,
        DataAssetReadComplete: true,
        TrailingUnverifiedPayload: null);

    /// <summary>Res_Table_02_A — <c>SturdyFacultyTable</c>.</summary>
    public static OutpostFurnitureRecipeBatch7Definition Res_Table_02_A { get; } = new(
        Name: "Res_Table_02_A",
        DataAssetPackage: "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Res_Table_02_A/DA_Item_OutpostFurnitureRecipe_Res_Table_02_A",
        ItemClass: "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Res_Table_02_A/BP_Item_OutpostFurnitureRecipe_Res_Table_02_A.BP_Item_OutpostFurnitureRecipe_Res_Table_02_A_C",
        DefaultPickupMesh: SharedPickupMesh,
        Weight: null,
        ItemCategory: 18,
        Purpose: 6,
        DevelopmentAvailability: 2,
        MaxStackCount: null,
        CanDrop: null,
        DialogueObjectTag: "DialogueBucketParameter.Item.Recipe.Furniture.SturdyFacultyTable",
        InventoryItemTypeTags: s_sharedItemTypeTags,
        DropTags: s_uncommonDropTags,
        Tags: s_sharedReleaseTags,
        PersistenceDataAssetImport: -13,
        PickupEffectsImport: -5,
        DropEffectsImport: -4,
        RecipeDataAsset: null,
        PersistenceDataAssetPath: null,
        PickupEffectsPath: null,
        DropEffectsPath: null,
        DataAssetReadComplete: true,
        TrailingUnverifiedPayload: null);

    /// <summary>Res_Table_03_A — <c>PolishedFacultyTable</c>.</summary>
    public static OutpostFurnitureRecipeBatch7Definition Res_Table_03_A { get; } = new(
        Name: "Res_Table_03_A",
        DataAssetPackage: "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Res_Table_03_A/DA_Item_OutpostFurnitureRecipe_Res_Table_03_A",
        ItemClass: "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Res_Table_03_A/BP_Item_OutpostFurnitureRecipe_Res_Table_03_A.BP_Item_OutpostFurnitureRecipe_Res_Table_03_A_C",
        DefaultPickupMesh: SharedPickupMesh,
        Weight: null,
        ItemCategory: 18,
        Purpose: 6,
        DevelopmentAvailability: 2,
        MaxStackCount: null,
        CanDrop: null,
        DialogueObjectTag: "DialogueBucketParameter.Item.Recipe.Furniture.PolishedFacultyTable",
        InventoryItemTypeTags: s_sharedItemTypeTags,
        DropTags: s_rareDropTags,
        Tags: s_sharedReleaseTags,
        PersistenceDataAssetImport: -13,
        PickupEffectsImport: -5,
        DropEffectsImport: -4,
        RecipeDataAsset: null,
        PersistenceDataAssetPath: null,
        PickupEffectsPath: null,
        DropEffectsPath: null,
        DataAssetReadComplete: true,
        TrailingUnverifiedPayload: null);

    /// <summary>All ten extracted outpost furniture design definitions in batch 7.</summary>
    public static ImmutableArray<OutpostFurnitureRecipeBatch7Definition> All { get; } =
    [
        Res_Sofa_01_Y150_A_ResearchCompany_BC,
        Res_Sofa_01_Y300_A,
        Res_Sofa_01_Y300_A_Patterns,
        Res_Sofa_01_Y300_A_Patterns_Geo,
        Res_Sofa_01_Y300_A_Patterns_Green_Grometry,
        Res_Sofa_01_Y300_A_ResearchCompany_BC,
        Res_Sofa_03_A,
        Res_Table_01_A,
        Res_Table_02_A,
        Res_Table_03_A,
    ];
}
