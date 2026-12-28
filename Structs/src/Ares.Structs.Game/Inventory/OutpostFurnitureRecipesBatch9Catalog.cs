using System.Collections.Immutable;

namespace Ares.Structs.Game.Inventory;

/// <summary>
/// Verified cooked properties for an extracted outpost furniture design <c>ItemDataAsset</c> from
/// <c>next-batch-outpost-9.json</c>. Absent, null, and unresolved fields remain explicitly <c>null</c>.
/// </summary>
/// <param name="Name">Short technical design name (for example <c>SM_Wrh_Desk_01_A</c>).</param>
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
/// <param name="DropTags">Serialized <c>DropTags</c> gameplay tags, or <c>null</c> when absent.</param>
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
public sealed record OutpostFurnitureRecipeBatch9Definition(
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
    ImmutableArray<string>? DropTags,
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
/// Batch 9 extracted outpost furniture design definitions from cooked <c>next-batch-outpost-9.json</c>.
/// Absent, null, and unresolved asset reference paths remain explicitly <c>null</c>.
/// </summary>
public static class OutpostFurnitureRecipesBatch9Catalog
{
    private const string SharedPickupMesh = "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Shared/SM_FurnitureRecipes_01_A.SM_FurnitureRecipes_01_A";
    private const string FurnitureDesignsDropTag = "Item.Drop.Type.FurnitureDesigns";

    private static readonly ImmutableArray<string> s_sharedItemTypeTags = ["Inventory.ItemType.Recipe.OutpostFurniture"];
    private static readonly ImmutableArray<string> s_sharedReleaseTags = ["Online.Release.2.0"];
    private static readonly ImmutableArray<string> s_uncommonDropTags = [FurnitureDesignsDropTag, "Item.Drop.Rarity.02Uncommon"];
    private static readonly ImmutableArray<string> s_epicDropTags = [FurnitureDesignsDropTag, "Item.Drop.Rarity.04Epic"];

    /// <summary>SM_Rsr_Cabinet_M_02_X100cm_A — <c>BatteredLabCabinet</c>.</summary>
    public static OutpostFurnitureRecipeBatch9Definition SM_Rsr_Cabinet_M_02_X100cm_A { get; } = new(
        Name: "SM_Rsr_Cabinet_M_02_X100cm_A",
        DataAssetPackage: "/Game/Pioneer/Items/Outpost/FurnitureRecipes/SM_Rsr_Cabinet_M_02_X100cm_A/DA_Item_OutpostFurnitureRecipe_SM_Rsr_Cabinet_M_02_X100cm_A",
        ItemClass: "/Game/Pioneer/Items/Outpost/FurnitureRecipes/SM_Rsr_Cabinet_M_02_X100cm_A/BP_Item_OutpostFurnitureRecipe_SM_Rsr_Cabinet_M_02_X100cm_A.BP_Item_OutpostFurnitureRecipe_SM_Rsr_Cabinet_M_02_X100cm_A_C",
        DefaultPickupMesh: SharedPickupMesh,
        Weight: null,
        ItemCategory: 18,
        Purpose: 6,
        DevelopmentAvailability: 2,
        MaxStackCount: null,
        CanDrop: null,
        DialogueObjectTag: "DialogueBucketParameter.Item.Recipe.Furniture.BatteredLabCabinet",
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

    /// <summary>SM_Rsr_Cabinet_M_02_X200cm_A — <c>BatteredLabCabinetWide</c>.</summary>
    public static OutpostFurnitureRecipeBatch9Definition SM_Rsr_Cabinet_M_02_X200cm_A { get; } = new(
        Name: "SM_Rsr_Cabinet_M_02_X200cm_A",
        DataAssetPackage: "/Game/Pioneer/Items/Outpost/FurnitureRecipes/SM_Rsr_Cabinet_M_02_X200cm_A/DA_Item_OutpostFurnitureRecipe_SM_Rsr_Cabinet_M_02_X200cm_A",
        ItemClass: "/Game/Pioneer/Items/Outpost/FurnitureRecipes/SM_Rsr_Cabinet_M_02_X200cm_A/BP_Item_OutpostFurnitureRecipe_SM_Rsr_Cabinet_M_02_X200cm_A.BP_Item_OutpostFurnitureRecipe_SM_Rsr_Cabinet_M_02_X200cm_A_C",
        DefaultPickupMesh: SharedPickupMesh,
        Weight: null,
        ItemCategory: 18,
        Purpose: 6,
        DevelopmentAvailability: 2,
        MaxStackCount: null,
        CanDrop: null,
        DialogueObjectTag: "DialogueBucketParameter.Item.Recipe.Furniture.BatteredLabCabinetWide",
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

    /// <summary>SM_Wrh_Desk_01_A — <c>WarehouseDesk</c> (<c>CanDrop = false</c>).</summary>
    public static OutpostFurnitureRecipeBatch9Definition SM_Wrh_Desk_01_A { get; } = new(
        Name: "SM_Wrh_Desk_01_A",
        DataAssetPackage: "/Game/Pioneer/Items/Outpost/FurnitureRecipes/SM_Wrh_Desk_01_A/DA_Item_OutpostFurnitureRecipe_SM_Wrh_Desk_01_A",
        ItemClass: "/Game/Pioneer/Items/Outpost/FurnitureRecipes/SM_Wrh_Desk_01_A/BP_Item_OutpostFurnitureRecipe_SM_Wrh_Desk_01_A.BP_Item_OutpostFurnitureRecipe_SM_Wrh_Desk_01_A_C",
        DefaultPickupMesh: SharedPickupMesh,
        Weight: null,
        ItemCategory: 18,
        Purpose: 6,
        DevelopmentAvailability: 2,
        MaxStackCount: null,
        CanDrop: false,
        DialogueObjectTag: "DialogueBucketParameter.Item.Recipe.Furniture.WarehouseDesk",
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

    /// <summary>Sct_Chair_01_A — <c>SecurityChair</c>.</summary>
    public static OutpostFurnitureRecipeBatch9Definition Sct_Chair_01_A { get; } = new(
        Name: "Sct_Chair_01_A",
        DataAssetPackage: "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Sct_Chair_01_A/DA_Item_OutpostFurnitureRecipe_Sct_Chair_01_A",
        ItemClass: "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Sct_Chair_01_A/BP_Item_OutpostFurnitureRecipe_Sct_Chair_01_A.BP_Item_OutpostFurnitureRecipe_Sct_Chair_01_A_C",
        DefaultPickupMesh: SharedPickupMesh,
        Weight: null,
        ItemCategory: 18,
        Purpose: 6,
        DevelopmentAvailability: 2,
        MaxStackCount: null,
        CanDrop: null,
        DialogueObjectTag: "DialogueBucketParameter.Item.Recipe.Furniture.SecurityChair",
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

    /// <summary>Shelves_02_A — <c>BatteredShelf</c>.</summary>
    public static OutpostFurnitureRecipeBatch9Definition Shelves_02_A { get; } = new(
        Name: "Shelves_02_A",
        DataAssetPackage: "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Shelves_02_A/DA_Item_OutpostFurnitureRecipe_Shelves_02_A",
        ItemClass: "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Shelves_02_A/BP_Item_OutpostFurnitureRecipe_Shelves_02_A.BP_Item_OutpostFurnitureRecipe_Shelves_02_A_C",
        DefaultPickupMesh: SharedPickupMesh,
        Weight: null,
        ItemCategory: 18,
        Purpose: 6,
        DevelopmentAvailability: 2,
        MaxStackCount: null,
        CanDrop: null,
        DialogueObjectTag: "DialogueBucketParameter.Item.Recipe.Furniture.BatteredShelf",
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

    /// <summary>Shelves_02_B — <c>SturdyShelf</c>.</summary>
    public static OutpostFurnitureRecipeBatch9Definition Shelves_02_B { get; } = new(
        Name: "Shelves_02_B",
        DataAssetPackage: "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Shelves_02_B/DA_Item_OutpostFurnitureRecipe_Shelves_02_B",
        ItemClass: "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Shelves_02_B/BP_Item_OutpostFurnitureRecipe_Shelves_02_B.BP_Item_OutpostFurnitureRecipe_Shelves_02_B_C",
        DefaultPickupMesh: SharedPickupMesh,
        Weight: null,
        ItemCategory: 18,
        Purpose: 6,
        DevelopmentAvailability: 2,
        MaxStackCount: null,
        CanDrop: null,
        DialogueObjectTag: "DialogueBucketParameter.Item.Recipe.Furniture.SturdyShelf",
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

    /// <summary>Sofa_01_A — <c>TuftedSofa</c>.</summary>
    public static OutpostFurnitureRecipeBatch9Definition Sofa_01_A { get; } = new(
        Name: "Sofa_01_A",
        DataAssetPackage: "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Sofa_01_A/DA_Item_OutpostFurnitureRecipe_Sofa_01_A",
        ItemClass: "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Sofa_01_A/BP_Item_OutpostFurnitureRecipe_Sofa_01_A.BP_Item_OutpostFurnitureRecipe_Sofa_01_A_C",
        DefaultPickupMesh: SharedPickupMesh,
        Weight: null,
        ItemCategory: 18,
        Purpose: 6,
        DevelopmentAvailability: 2,
        MaxStackCount: null,
        CanDrop: null,
        DialogueObjectTag: "DialogueBucketParameter.Item.Recipe.Furniture.TuftedSofa",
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

    /// <summary>South_Forest_Bush_Holly_01_C — <c>HollyBush</c>.</summary>
    public static OutpostFurnitureRecipeBatch9Definition South_Forest_Bush_Holly_01_C { get; } = new(
        Name: "South_Forest_Bush_Holly_01_C",
        DataAssetPackage: "/Game/Pioneer/Items/Outpost/FurnitureRecipes/South_Forest_Bush_Holly_01_C/DA_Item_OutpostFurnitureRecipe_South_Forest_Bush_Holly_01_C",
        ItemClass: "/Game/Pioneer/Items/Outpost/FurnitureRecipes/South_Forest_Bush_Holly_01_C/BP_Item_OutpostFurnitureRecipe_South_Forest_Bush_Holly_01_C.BP_Item_OutpostFurnitureRecipe_South_Forest_Bush_Holly_01_C_C",
        DefaultPickupMesh: SharedPickupMesh,
        Weight: null,
        ItemCategory: 18,
        Purpose: 6,
        DevelopmentAvailability: 2,
        MaxStackCount: null,
        CanDrop: null,
        DialogueObjectTag: "DialogueBucketParameter.Item.Recipe.Furniture.HollyBush",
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

    /// <summary>Stash_01_A — <c>BatteredStash</c> (<c>CanDrop = false</c>, <c>DropTags = null</c>).</summary>
    public static OutpostFurnitureRecipeBatch9Definition Stash_01_A { get; } = new(
        Name: "Stash_01_A",
        DataAssetPackage: "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Stash_01_A/DA_Item_OutpostFurnitureRecipe_Stash_01_A",
        ItemClass: "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Stash_01_A/BP_Item_OutpostFurnitureRecipe_Stash_01_A.BP_Item_OutpostFurnitureRecipe_Stash_01_A_C",
        DefaultPickupMesh: SharedPickupMesh,
        Weight: null,
        ItemCategory: 18,
        Purpose: 6,
        DevelopmentAvailability: 2,
        MaxStackCount: null,
        CanDrop: false,
        DialogueObjectTag: "DialogueBucketParameter.Item.Recipe.Furniture.BatteredStash",
        InventoryItemTypeTags: s_sharedItemTypeTags,
        DropTags: null,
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

    /// <summary>Stash_01_B — <c>SturdyStash</c> (<c>CanDrop = false</c>, <c>DropTags = null</c>).</summary>
    public static OutpostFurnitureRecipeBatch9Definition Stash_01_B { get; } = new(
        Name: "Stash_01_B",
        DataAssetPackage: "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Stash_01_B/DA_Item_OutpostFurnitureRecipe_Stash_01_B",
        ItemClass: "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Stash_01_B/BP_Item_OutpostFurnitureRecipe_Stash_01_B.BP_Item_OutpostFurnitureRecipe_Stash_01_B_C",
        DefaultPickupMesh: SharedPickupMesh,
        Weight: null,
        ItemCategory: 18,
        Purpose: 6,
        DevelopmentAvailability: 2,
        MaxStackCount: null,
        CanDrop: false,
        DialogueObjectTag: "DialogueBucketParameter.Item.Recipe.Furniture.SturdyStash",
        InventoryItemTypeTags: s_sharedItemTypeTags,
        DropTags: null,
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

    /// <summary>All ten extracted outpost furniture design definitions in batch 9.</summary>
    public static ImmutableArray<OutpostFurnitureRecipeBatch9Definition> All { get; } =
    [
        SM_Rsr_Cabinet_M_02_X100cm_A,
        SM_Rsr_Cabinet_M_02_X200cm_A,
        SM_Wrh_Desk_01_A,
        Sct_Chair_01_A,
        Shelves_02_A,
        Shelves_02_B,
        Sofa_01_A,
        South_Forest_Bush_Holly_01_C,
        Stash_01_A,
        Stash_01_B,
    ];
}
