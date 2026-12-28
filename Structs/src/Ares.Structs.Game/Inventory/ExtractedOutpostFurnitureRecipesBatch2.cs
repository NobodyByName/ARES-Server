using System.Collections.Immutable;

namespace Ares.Structs.Game.Inventory;

/// <summary>
/// Verified cooked properties for an extracted <c>DA_Item_OutpostFurnitureRecipe_*</c> data asset from
/// <c>next-batch-outpost-2.json</c>. Absent, null, and unresolved fields remain explicitly <c>null</c>.
/// </summary>
public sealed record ExtractedOutpostFurnitureRecipeBatch2Definition(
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
/// Verified batch 2 of ten outpost furniture design item definitions extracted from cooked
/// <c>next-batch-outpost-2.json</c>. Absent, null, and unresolved fields remain explicitly <c>null</c>.
/// </summary>
public static class ExtractedOutpostFurnitureRecipesBatch2
{
    private const string SharedPickupMesh =
        "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Shared/SM_FurnitureRecipes_01_A.SM_FurnitureRecipes_01_A";

    private static readonly ImmutableArray<string> s_sharedTags = ["Online.Release.2.0"];

    private static readonly ImmutableArray<string> s_sharedInventoryItemTypeTags =
        ["Inventory.ItemType.Recipe.OutpostFurniture"];

    private static readonly ImmutableArray<string> s_dropTagsCommon =
        ["Item.Drop.Type.FurnitureDesigns", "Item.Drop.Rarity.01Common"];

    private static readonly ImmutableArray<string> s_dropTagsUncommon =
        ["Item.Drop.Type.FurnitureDesigns", "Item.Drop.Rarity.02Uncommon"];

    private static readonly ImmutableArray<string> s_dropTagsRare =
        ["Item.Drop.Type.FurnitureDesigns", "Item.Drop.Rarity.03Rare"];

    private static readonly ImmutableArray<string> s_dropTagsEpic =
        ["Item.Drop.Type.FurnitureDesigns", "Item.Drop.Rarity.04Epic"];

    private static readonly ImmutableArray<string> s_dropTagsLegendary =
        ["Item.Drop.Type.FurnitureDesigns", "Item.Drop.Rarity.05Legendary"];

    /// <summary>Chambers lamp furniture design — <c>Chambers_Lamp_01_A</c>.</summary>
    public static ExtractedOutpostFurnitureRecipeBatch2Definition ChambersLamp01A { get; } =
        new(
            Name: "Chambers_Lamp_01_A",
            DataAssetPackage: "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Chambers_Lamp_01_A/DA_Item_OutpostFurnitureRecipe_Chambers_Lamp_01_A",
            ItemClass: "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Chambers_Lamp_01_A/BP_Item_OutpostFurnitureRecipe_Chambers_Lamp_01_A.BP_Item_OutpostFurnitureRecipe_Chambers_Lamp_01_A_C",
            DefaultPickupMesh: SharedPickupMesh,
            DialogueObjectTag: "DialogueBucketParameter.Item.Recipe.Furniture.ChambersLamp",
            ItemCategory: 18,
            Purpose: 6,
            CanDrop: null,
            Weight: null,
            DevelopmentAvailability: 2,
            DropTags: s_dropTagsUncommon,
            Tags: s_sharedTags,
            InventoryItemTypeTags: s_sharedInventoryItemTypeTags,
            PickupEffectsImport: -5,
            DropEffectsImport: -4,
            PersistenceDataAssetImport: -13,
            PersistenceDataAssetPath: null,
            SerialSize: 129,
            DataAssetReadComplete: true,
            TrailingUnverifiedPayload: null);

    /// <summary>Chambers shelf furniture design — <c>Chambers_Shelf_01_A</c>.</summary>
    public static ExtractedOutpostFurnitureRecipeBatch2Definition ChambersShelf01A { get; } =
        new(
            Name: "Chambers_Shelf_01_A",
            DataAssetPackage: "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Chambers_Shelf_01_A/DA_Item_OutpostFurnitureRecipe_Chambers_Shelf_01_A",
            ItemClass: "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Chambers_Shelf_01_A/BP_Item_OutpostFurnitureRecipe_Chambers_Shelf_01_A.BP_Item_OutpostFurnitureRecipe_Chambers_Shelf_01_A_C",
            DefaultPickupMesh: SharedPickupMesh,
            DialogueObjectTag: "DialogueBucketParameter.Item.Recipe.Furniture.ChambersShelf",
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

    /// <summary>Chandelier furniture design — <c>Chandelier_01_A</c>.</summary>
    public static ExtractedOutpostFurnitureRecipeBatch2Definition Chandelier01A { get; } =
        new(
            Name: "Chandelier_01_A",
            DataAssetPackage: "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Chandelier_01_A/DA_Item_OutpostFurnitureRecipe_Chandelier_01_A",
            ItemClass: "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Chandelier_01_A/BP_Item_OutpostFurnitureRecipe_Chandelier_01_A.BP_Item_OutpostFurnitureRecipe_Chandelier_01_A_C",
            DefaultPickupMesh: SharedPickupMesh,
            DialogueObjectTag: "DialogueBucketParameter.Item.Recipe.Furniture.Chandelier",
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

    /// <summary>Battered diner chair furniture design — <c>Cmr_Chair_01_A</c>.</summary>
    public static ExtractedOutpostFurnitureRecipeBatch2Definition CmrChair01A { get; } =
        new(
            Name: "Cmr_Chair_01_A",
            DataAssetPackage: "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Cmr_Chair_01_A/DA_Item_OutpostFurnitureRecipe_Cmr_Chair_01_A",
            ItemClass: "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Cmr_Chair_01_A/BP_Item_OutpostFurnitureRecipe_Cmr_Chair_01_A.BP_Item_OutpostFurnitureRecipe_Cmr_Chair_01_A_C",
            DefaultPickupMesh: SharedPickupMesh,
            DialogueObjectTag: "DialogueBucketParameter.Item.Recipe.Furniture.BatteredDinerChair",
            ItemCategory: 18,
            Purpose: 6,
            CanDrop: null,
            Weight: null,
            DevelopmentAvailability: 2,
            DropTags: s_dropTagsCommon,
            Tags: s_sharedTags,
            InventoryItemTypeTags: s_sharedInventoryItemTypeTags,
            PickupEffectsImport: -5,
            DropEffectsImport: -4,
            PersistenceDataAssetImport: -13,
            PersistenceDataAssetPath: null,
            SerialSize: 129,
            DataAssetReadComplete: true,
            TrailingUnverifiedPayload: null);

    /// <summary>Polished diner chair furniture design — <c>Cmr_Chair_03_A</c>.</summary>
    public static ExtractedOutpostFurnitureRecipeBatch2Definition CmrChair03A { get; } =
        new(
            Name: "Cmr_Chair_03_A",
            DataAssetPackage: "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Cmr_Chair_03_A/DA_Item_OutpostFurnitureRecipe_Cmr_Chair_03_A",
            ItemClass: "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Cmr_Chair_03_A/BP_Item_OutpostFurnitureRecipe_Cmr_Chair_03_A.BP_Item_OutpostFurnitureRecipe_Cmr_Chair_03_A_C",
            DefaultPickupMesh: SharedPickupMesh,
            DialogueObjectTag: "DialogueBucketParameter.Item.Recipe.Furniture.PolishedDinerChair",
            ItemCategory: 18,
            Purpose: 6,
            CanDrop: null,
            Weight: null,
            DevelopmentAvailability: 2,
            DropTags: s_dropTagsCommon,
            Tags: s_sharedTags,
            InventoryItemTypeTags: s_sharedInventoryItemTypeTags,
            PickupEffectsImport: -5,
            DropEffectsImport: -4,
            PersistenceDataAssetImport: -13,
            PersistenceDataAssetPath: null,
            SerialSize: 129,
            DataAssetReadComplete: true,
            TrailingUnverifiedPayload: null);

    /// <summary>Diner cupboard furniture design — <c>Cmr_CupboardCafe_01_A</c>.</summary>
    public static ExtractedOutpostFurnitureRecipeBatch2Definition CmrCupboardCafe01A { get; } =
        new(
            Name: "Cmr_CupboardCafe_01_A",
            DataAssetPackage: "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Cmr_CupboardCafe_01_A/DA_Item_OutpostFurnitureRecipe_Cmr_CupboardCafe_01_A",
            ItemClass: "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Cmr_CupboardCafe_01_A/BP_Item_OutpostFurnitureRecipe_Cmr_CupboardCafe_01_A.BP_Item_OutpostFurnitureRecipe_Cmr_CupboardCafe_01_A_C",
            DefaultPickupMesh: SharedPickupMesh,
            DialogueObjectTag: "DialogueBucketParameter.Item.Recipe.Furniture.DinerCupboard",
            ItemCategory: 18,
            Purpose: 6,
            CanDrop: null,
            Weight: null,
            DevelopmentAvailability: 2,
            DropTags: s_dropTagsUncommon,
            Tags: s_sharedTags,
            InventoryItemTypeTags: s_sharedInventoryItemTypeTags,
            PickupEffectsImport: -5,
            DropEffectsImport: -4,
            PersistenceDataAssetImport: -13,
            PersistenceDataAssetPath: null,
            SerialSize: 129,
            DataAssetReadComplete: true,
            TrailingUnverifiedPayload: null);

    /// <summary>Diner ceiling lamp furniture design — <c>Cmr_LampCeiling_01_A</c>.</summary>
    public static ExtractedOutpostFurnitureRecipeBatch2Definition CmrLampCeiling01A { get; } =
        new(
            Name: "Cmr_LampCeiling_01_A",
            DataAssetPackage: "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Cmr_LampCeiling_01_A/DA_Item_OutpostFurnitureRecipe_Cmr_LampCeiling_01_A",
            ItemClass: "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Cmr_LampCeiling_01_A/BP_Item_OutpostFurnitureRecipe_Cmr_LampCeiling_01_A.BP_Item_OutpostFurnitureRecipe_Cmr_LampCeiling_01_A_C",
            DefaultPickupMesh: SharedPickupMesh,
            DialogueObjectTag: "DialogueBucketParameter.Item.Recipe.Furniture.DinerCeilingLamp",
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

    /// <summary>Diner shelf furniture design — <c>Cmr_Shelf_03_A</c>.</summary>
    public static ExtractedOutpostFurnitureRecipeBatch2Definition CmrShelf03A { get; } =
        new(
            Name: "Cmr_Shelf_03_A",
            DataAssetPackage: "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Cmr_Shelf_03_A/DA_Item_OutpostFurnitureRecipe_Cmr_Shelf_03_A",
            ItemClass: "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Cmr_Shelf_03_A/BP_Item_OutpostFurnitureRecipe_Cmr_Shelf_03_A.BP_Item_OutpostFurnitureRecipe_Cmr_Shelf_03_A_C",
            DefaultPickupMesh: SharedPickupMesh,
            DialogueObjectTag: "DialogueBucketParameter.Item.Recipe.Furniture.DinerShelf",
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

    /// <summary>Diner sofa furniture design — <c>Cmr_Sofa_03_A</c>.</summary>
    public static ExtractedOutpostFurnitureRecipeBatch2Definition CmrSofa03A { get; } =
        new(
            Name: "Cmr_Sofa_03_A",
            DataAssetPackage: "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Cmr_Sofa_03_A/DA_Item_OutpostFurnitureRecipe_Cmr_Sofa_03_A",
            ItemClass: "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Cmr_Sofa_03_A/BP_Item_OutpostFurnitureRecipe_Cmr_Sofa_03_A.BP_Item_OutpostFurnitureRecipe_Cmr_Sofa_03_A_C",
            DefaultPickupMesh: SharedPickupMesh,
            DialogueObjectTag: "DialogueBucketParameter.Item.Recipe.Furniture.DinerSofa",
            ItemCategory: 18,
            Purpose: 6,
            CanDrop: null,
            Weight: null,
            DevelopmentAvailability: 2,
            DropTags: s_dropTagsEpic,
            Tags: s_sharedTags,
            InventoryItemTypeTags: s_sharedInventoryItemTypeTags,
            PickupEffectsImport: -5,
            DropEffectsImport: -4,
            PersistenceDataAssetImport: -13,
            PersistenceDataAssetPath: null,
            SerialSize: 129,
            DataAssetReadComplete: true,
            TrailingUnverifiedPayload: null);

    /// <summary>Diner table furniture design — <c>Cmr_Table_02_A</c>.</summary>
    public static ExtractedOutpostFurnitureRecipeBatch2Definition CmrTable02A { get; } =
        new(
            Name: "Cmr_Table_02_A",
            DataAssetPackage: "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Cmr_Table_02_A/DA_Item_OutpostFurnitureRecipe_Cmr_Table_02_A",
            ItemClass: "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Cmr_Table_02_A/BP_Item_OutpostFurnitureRecipe_Cmr_Table_02_A.BP_Item_OutpostFurnitureRecipe_Cmr_Table_02_A_C",
            DefaultPickupMesh: SharedPickupMesh,
            DialogueObjectTag: "DialogueBucketParameter.Item.Recipe.Furniture.DinerTable",
            ItemCategory: 18,
            Purpose: 6,
            CanDrop: null,
            Weight: null,
            DevelopmentAvailability: 2,
            DropTags: s_dropTagsEpic,
            Tags: s_sharedTags,
            InventoryItemTypeTags: s_sharedInventoryItemTypeTags,
            PickupEffectsImport: -5,
            DropEffectsImport: -4,
            PersistenceDataAssetImport: -13,
            PersistenceDataAssetPath: null,
            SerialSize: 129,
            DataAssetReadComplete: true,
            TrailingUnverifiedPayload: null);

    /// <summary>All ten verified outpost furniture design item definitions from <c>next-batch-outpost-2.json</c>.</summary>
    public static ImmutableArray<ExtractedOutpostFurnitureRecipeBatch2Definition> All { get; } =
    [
        ChambersLamp01A,
        ChambersShelf01A,
        Chandelier01A,
        CmrChair01A,
        CmrChair03A,
        CmrCupboardCafe01A,
        CmrLampCeiling01A,
        CmrShelf03A,
        CmrSofa03A,
        CmrTable02A,
    ];
}
