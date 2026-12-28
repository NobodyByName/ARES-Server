using System.Collections.Immutable;

namespace Ares.Structs.Game.Inventory;

/// <summary>
/// Verified cooked properties for an extracted <c>DA_Item_OutpostFurnitureRecipe_*</c> data asset from
/// <c>next-batch-outpost-5.json</c>. Absent, null, and unresolved fields remain explicitly <c>null</c>.
/// </summary>
public sealed record OutpostFurnitureRecipeBatch5Definition(
    string Name,
    string DataAssetPackage,
    string ItemClass,
    string DefaultPickupMesh,
    string DialogueObjectTag,
    int ItemCategory,
    int Purpose,
    bool? CanDrop,
    double? Weight,
    int DevelopmentAvailability,
    ImmutableArray<string>? DropTags,
    ImmutableArray<string> Tags,
    ImmutableArray<string> InventoryItemTypeTags,
    int PickupEffectsImport,
    int DropEffectsImport,
    int PersistenceDataAssetImport,
    string? PersistenceDataAssetPath,
    int SerialSize,
    bool DataAssetReadComplete,
    string? TrailingUnverifiedPayload);

/// <summary>
/// Verified batch 5 of ten outpost furniture design item definitions extracted from cooked
/// <c>next-batch-outpost-5.json</c>. Absent, null, and unresolved fields remain explicitly <c>null</c>.
/// </summary>
public static class OutpostFurnitureRecipesBatch5Catalog
{
    private const string SharedPickupMesh =
        "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Shared/SM_FurnitureRecipes_01_A.SM_FurnitureRecipes_01_A";

    private static readonly ImmutableArray<string> s_sharedTags = ["Online.Release.2.0"];

    private static readonly ImmutableArray<string> s_sharedInventoryItemTypeTags =
        ["Inventory.ItemType.Recipe.OutpostFurniture"];

    private static readonly ImmutableArray<string> s_dropTagsRare =
        ["Item.Drop.Type.FurnitureDesigns", "Item.Drop.Rarity.03Rare"];

    private static readonly ImmutableArray<string> s_dropTagsLegendary =
        ["Item.Drop.Type.FurnitureDesigns", "Item.Drop.Rarity.05Legendary"];

    /// <summary>Restaurant table furniture design — <c>RST_Table_01_A</c>.</summary>
    public static OutpostFurnitureRecipeBatch5Definition RstTable01A { get; } =
        new(
            Name: "RST_Table_01_A",
            DataAssetPackage: "/Game/Pioneer/Items/Outpost/FurnitureRecipes/RST_Table_01_A/DA_Item_OutpostFurnitureRecipe_RST_Table_01_A",
            ItemClass: "/Game/Pioneer/Items/Outpost/FurnitureRecipes/RST_Table_01_A/BP_Item_OutpostFurnitureRecipe_RST_Table_01_A.BP_Item_OutpostFurnitureRecipe_RST_Table_01_A_C",
            DefaultPickupMesh: SharedPickupMesh,
            DialogueObjectTag: "DialogueBucketParameter.Item.Recipe.Furniture.RestaurantTable",
            ItemCategory: 18,
            Purpose: 6,
            CanDrop: null,
            Weight: null,
            DevelopmentAvailability: 2,
            DropTags: s_dropTagsRare,
            Tags: s_sharedTags,
            InventoryItemTypeTags: s_sharedInventoryItemTypeTags,
            PickupEffectsImport: -5,
            DropEffectsImport: -4,
            PersistenceDataAssetImport: -13,
            PersistenceDataAssetPath: null,
            SerialSize: 129,
            DataAssetReadComplete: true,
            TrailingUnverifiedPayload: null);

    /// <summary>Battered den bed furniture design — <c>RaiderDen_Bed_01</c>.</summary>
    public static OutpostFurnitureRecipeBatch5Definition RaiderDenBed01 { get; } =
        new(
            Name: "RaiderDen_Bed_01",
            DataAssetPackage: "/Game/Pioneer/Items/Outpost/FurnitureRecipes/RaiderDen_Bed_01/DA_Item_OutpostFurnitureRecipe_RaiderDen_Bed_01",
            ItemClass: "/Game/Pioneer/Items/Outpost/FurnitureRecipes/RaiderDen_Bed_01/BP_Item_OutpostFurnitureRecipe_RaiderDen_Bed_01.BP_Item_OutpostFurnitureRecipe_RaiderDen_Bed_01_C",
            DefaultPickupMesh: SharedPickupMesh,
            DialogueObjectTag: "DialogueBucketParameter.Item.Recipe.Furniture.BatteredDenBed",
            ItemCategory: 18,
            Purpose: 6,
            CanDrop: false,
            Weight: null,
            DevelopmentAvailability: 2,
            DropTags: null,
            Tags: s_sharedTags,
            InventoryItemTypeTags: s_sharedInventoryItemTypeTags,
            PickupEffectsImport: -5,
            DropEffectsImport: -4,
            PersistenceDataAssetImport: -13,
            PersistenceDataAssetPath: null,
            SerialSize: 112,
            DataAssetReadComplete: true,
            TrailingUnverifiedPayload: null);

    /// <summary>Sturdy den bed furniture design — <c>RaiderDen_Bed_02</c>.</summary>
    public static OutpostFurnitureRecipeBatch5Definition RaiderDenBed02 { get; } =
        new(
            Name: "RaiderDen_Bed_02",
            DataAssetPackage: "/Game/Pioneer/Items/Outpost/FurnitureRecipes/RaiderDen_Bed_02/DA_Item_OutpostFurnitureRecipe_RaiderDen_Bed_02",
            ItemClass: "/Game/Pioneer/Items/Outpost/FurnitureRecipes/RaiderDen_Bed_02/BP_Item_OutpostFurnitureRecipe_RaiderDen_Bed_02.BP_Item_OutpostFurnitureRecipe_RaiderDen_Bed_02_C",
            DefaultPickupMesh: SharedPickupMesh,
            DialogueObjectTag: "DialogueBucketParameter.Item.Recipe.Furniture.SturdyDenBed",
            ItemCategory: 18,
            Purpose: 6,
            CanDrop: false,
            Weight: null,
            DevelopmentAvailability: 2,
            DropTags: null,
            Tags: s_sharedTags,
            InventoryItemTypeTags: s_sharedInventoryItemTypeTags,
            PickupEffectsImport: -5,
            DropEffectsImport: -4,
            PersistenceDataAssetImport: -13,
            PersistenceDataAssetPath: null,
            SerialSize: 112,
            DataAssetReadComplete: true,
            TrailingUnverifiedPayload: null);

    /// <summary>Polished den bed furniture design — <c>RaiderDen_Bed_03</c>.</summary>
    public static OutpostFurnitureRecipeBatch5Definition RaiderDenBed03 { get; } =
        new(
            Name: "RaiderDen_Bed_03",
            DataAssetPackage: "/Game/Pioneer/Items/Outpost/FurnitureRecipes/RaiderDen_Bed_03/DA_Item_OutpostFurnitureRecipe_RaiderDen_Bed_03",
            ItemClass: "/Game/Pioneer/Items/Outpost/FurnitureRecipes/RaiderDen_Bed_03/BP_Item_OutpostFurnitureRecipe_RaiderDen_Bed_03.BP_Item_OutpostFurnitureRecipe_RaiderDen_Bed_03_C",
            DefaultPickupMesh: SharedPickupMesh,
            DialogueObjectTag: "DialogueBucketParameter.Item.Recipe.Furniture.PolishedDenBed",
            ItemCategory: 18,
            Purpose: 6,
            CanDrop: false,
            Weight: null,
            DevelopmentAvailability: 2,
            DropTags: null,
            Tags: s_sharedTags,
            InventoryItemTypeTags: s_sharedInventoryItemTypeTags,
            PickupEffectsImport: -5,
            DropEffectsImport: -4,
            PersistenceDataAssetImport: -13,
            PersistenceDataAssetPath: null,
            SerialSize: 112,
            DataAssetReadComplete: true,
            TrailingUnverifiedPayload: null);

    /// <summary>Ornate den bed furniture design — <c>RaiderDen_Bed_04</c>.</summary>
    public static OutpostFurnitureRecipeBatch5Definition RaiderDenBed04 { get; } =
        new(
            Name: "RaiderDen_Bed_04",
            DataAssetPackage: "/Game/Pioneer/Items/Outpost/FurnitureRecipes/RaiderDen_Bed_04/DA_Item_OutpostFurnitureRecipe_RaiderDen_Bed_04",
            ItemClass: "/Game/Pioneer/Items/Outpost/FurnitureRecipes/RaiderDen_Bed_04/BP_Item_OutpostFurnitureRecipe_RaiderDen_Bed_04.BP_Item_OutpostFurnitureRecipe_RaiderDen_Bed_04_C",
            DefaultPickupMesh: SharedPickupMesh,
            DialogueObjectTag: "DialogueBucketParameter.Item.Recipe.Furniture.OrnateDenBed",
            ItemCategory: 18,
            Purpose: 6,
            CanDrop: false,
            Weight: null,
            DevelopmentAvailability: 2,
            DropTags: null,
            Tags: s_sharedTags,
            InventoryItemTypeTags: s_sharedInventoryItemTypeTags,
            PickupEffectsImport: -5,
            DropEffectsImport: -4,
            PersistenceDataAssetImport: -13,
            PersistenceDataAssetPath: null,
            SerialSize: 112,
            DataAssetReadComplete: true,
            TrailingUnverifiedPayload: null);

    /// <summary>Battered den shelf furniture design — <c>RaiderDen_Shelves_01</c>.</summary>
    public static OutpostFurnitureRecipeBatch5Definition RaiderDenShelves01 { get; } =
        new(
            Name: "RaiderDen_Shelves_01",
            DataAssetPackage: "/Game/Pioneer/Items/Outpost/FurnitureRecipes/RaiderDen_Shelves_01/DA_Item_OutpostFurnitureRecipe_RaiderDen_Shelves_01",
            ItemClass: "/Game/Pioneer/Items/Outpost/FurnitureRecipes/RaiderDen_Shelves_01/BP_Item_OutpostFurnitureRecipe_RaiderDen_Shelves_01.BP_Item_OutpostFurnitureRecipe_RaiderDen_Shelves_01_C",
            DefaultPickupMesh: SharedPickupMesh,
            DialogueObjectTag: "DialogueBucketParameter.Item.Recipe.Furniture.BatteredDenShelf",
            ItemCategory: 18,
            Purpose: 6,
            CanDrop: false,
            Weight: null,
            DevelopmentAvailability: 2,
            DropTags: null,
            Tags: s_sharedTags,
            InventoryItemTypeTags: s_sharedInventoryItemTypeTags,
            PickupEffectsImport: -5,
            DropEffectsImport: -4,
            PersistenceDataAssetImport: -13,
            PersistenceDataAssetPath: null,
            SerialSize: 112,
            DataAssetReadComplete: true,
            TrailingUnverifiedPayload: null);

    /// <summary>Sturdy den shelf furniture design — <c>RaiderDen_Shelves_02</c>.</summary>
    public static OutpostFurnitureRecipeBatch5Definition RaiderDenShelves02 { get; } =
        new(
            Name: "RaiderDen_Shelves_02",
            DataAssetPackage: "/Game/Pioneer/Items/Outpost/FurnitureRecipes/RaiderDen_Shelves_02/DA_Item_OutpostFurnitureRecipe_RaiderDen_Shelves_02",
            ItemClass: "/Game/Pioneer/Items/Outpost/FurnitureRecipes/RaiderDen_Shelves_02/BP_Item_OutpostFurnitureRecipe_RaiderDen_Shelves_02.BP_Item_OutpostFurnitureRecipe_RaiderDen_Shelves_02_C",
            DefaultPickupMesh: SharedPickupMesh,
            DialogueObjectTag: "DialogueBucketParameter.Item.Recipe.Furniture.SturdyDenShelf",
            ItemCategory: 18,
            Purpose: 6,
            CanDrop: false,
            Weight: null,
            DevelopmentAvailability: 2,
            DropTags: null,
            Tags: s_sharedTags,
            InventoryItemTypeTags: s_sharedInventoryItemTypeTags,
            PickupEffectsImport: -5,
            DropEffectsImport: -4,
            PersistenceDataAssetImport: -13,
            PersistenceDataAssetPath: null,
            SerialSize: 112,
            DataAssetReadComplete: true,
            TrailingUnverifiedPayload: null);

    /// <summary>Polished den shelf furniture design — <c>RaiderDen_Shelves_03</c>.</summary>
    public static OutpostFurnitureRecipeBatch5Definition RaiderDenShelves03 { get; } =
        new(
            Name: "RaiderDen_Shelves_03",
            DataAssetPackage: "/Game/Pioneer/Items/Outpost/FurnitureRecipes/RaiderDen_Shelves_03/DA_Item_OutpostFurnitureRecipe_RaiderDen_Shelves_03",
            ItemClass: "/Game/Pioneer/Items/Outpost/FurnitureRecipes/RaiderDen_Shelves_03/BP_Item_OutpostFurnitureRecipe_RaiderDen_Shelves_03.BP_Item_OutpostFurnitureRecipe_RaiderDen_Shelves_03_C",
            DefaultPickupMesh: SharedPickupMesh,
            DialogueObjectTag: "DialogueBucketParameter.Item.Recipe.Furniture.PolishedDenShelf",
            ItemCategory: 18,
            Purpose: 6,
            CanDrop: false,
            Weight: null,
            DevelopmentAvailability: 2,
            DropTags: null,
            Tags: s_sharedTags,
            InventoryItemTypeTags: s_sharedInventoryItemTypeTags,
            PickupEffectsImport: -5,
            DropEffectsImport: -4,
            PersistenceDataAssetImport: -13,
            PersistenceDataAssetPath: null,
            SerialSize: 112,
            DataAssetReadComplete: true,
            TrailingUnverifiedPayload: null);

    /// <summary>Ornate den shelf furniture design — <c>RaiderDen_Shelves_04</c>.</summary>
    public static OutpostFurnitureRecipeBatch5Definition RaiderDenShelves04 { get; } =
        new(
            Name: "RaiderDen_Shelves_04",
            DataAssetPackage: "/Game/Pioneer/Items/Outpost/FurnitureRecipes/RaiderDen_Shelves_04/DA_Item_OutpostFurnitureRecipe_RaiderDen_Shelves_04",
            ItemClass: "/Game/Pioneer/Items/Outpost/FurnitureRecipes/RaiderDen_Shelves_04/BP_Item_OutpostFurnitureRecipe_RaiderDen_Shelves_04.BP_Item_OutpostFurnitureRecipe_RaiderDen_Shelves_04_C",
            DefaultPickupMesh: SharedPickupMesh,
            DialogueObjectTag: "DialogueBucketParameter.Item.Recipe.Furniture.OrnateDenShelf",
            ItemCategory: 18,
            Purpose: 6,
            CanDrop: false,
            Weight: null,
            DevelopmentAvailability: 2,
            DropTags: null,
            Tags: s_sharedTags,
            InventoryItemTypeTags: s_sharedInventoryItemTypeTags,
            PickupEffectsImport: -5,
            DropEffectsImport: -4,
            PersistenceDataAssetImport: -13,
            PersistenceDataAssetPath: null,
            SerialSize: 112,
            DataAssetReadComplete: true,
            TrailingUnverifiedPayload: null);

    /// <summary>Study armchair furniture design — <c>Res_Armchair_01_A</c>.</summary>
    public static OutpostFurnitureRecipeBatch5Definition ResArmchair01A { get; } =
        new(
            Name: "Res_Armchair_01_A",
            DataAssetPackage: "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Res_Armchair_01_A/DA_Item_OutpostFurnitureRecipe_Res_Armchair_01_A",
            ItemClass: "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Res_Armchair_01_A/BP_Item_OutpostFurnitureRecipe_Res_Armchair_01_A.BP_Item_OutpostFurnitureRecipe_Res_Armchair_01_A_C",
            DefaultPickupMesh: SharedPickupMesh,
            DialogueObjectTag: "DialogueBucketParameter.Item.Recipe.Furniture.StudyArmchair",
            ItemCategory: 18,
            Purpose: 6,
            CanDrop: null,
            Weight: null,
            DevelopmentAvailability: 2,
            DropTags: s_dropTagsLegendary,
            Tags: s_sharedTags,
            InventoryItemTypeTags: s_sharedInventoryItemTypeTags,
            PickupEffectsImport: -5,
            DropEffectsImport: -4,
            PersistenceDataAssetImport: -13,
            PersistenceDataAssetPath: null,
            SerialSize: 129,
            DataAssetReadComplete: true,
            TrailingUnverifiedPayload: null);

    /// <summary>All ten verified outpost furniture design item definitions from <c>next-batch-outpost-5.json</c>.</summary>
    public static ImmutableArray<OutpostFurnitureRecipeBatch5Definition> All { get; } =
    [
        RstTable01A,
        RaiderDenBed01,
        RaiderDenBed02,
        RaiderDenBed03,
        RaiderDenBed04,
        RaiderDenShelves01,
        RaiderDenShelves02,
        RaiderDenShelves03,
        RaiderDenShelves04,
        ResArmchair01A,
    ];
}
