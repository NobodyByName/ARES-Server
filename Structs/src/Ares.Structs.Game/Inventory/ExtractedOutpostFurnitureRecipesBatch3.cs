using System.Collections.Immutable;

namespace Ares.Structs.Game.Inventory;

/// <summary>
/// Verified cooked properties for an extracted <c>DA_Item_OutpostFurnitureRecipe_*</c> asset from
/// <c>next-batch-outpost-3.json</c>. Absent, null, and unresolved fields remain explicitly <c>null</c>.
/// </summary>
/// <param name="Name">Short technical recipe name (for example <c>ConsoleChest_01_A</c>).</param>
/// <param name="PackagePath">Unreal package path of the <c>DA_Item_*</c> asset.</param>
/// <param name="ItemClass">Soft class path of <c>ItemClass</c>.</param>
/// <param name="DefaultPickupMesh">Soft object path of <c>DefaultPickupMesh</c>.</param>
/// <param name="Weight">Serialized <c>Weight</c>, or <c>null</c> when absent.</param>
/// <param name="ItemCategory">Serialized <c>ItemCategory</c> enum value.</param>
/// <param name="Purpose">Serialized <c>Purpose</c> enum value.</param>
/// <param name="DevelopmentAvailability">Serialized <c>DevelopmentAvailability</c> enum value.</param>
/// <param name="CanDrop">Serialized <c>CanDrop</c>, or <c>null</c> when absent.</param>
/// <param name="DialogueObjectTag">Serialized <c>DialogueObjectTag.TagName</c>.</param>
/// <param name="DropTags">Serialized <c>DropTags</c> gameplay tags, or <c>null</c> when absent.</param>
/// <param name="InventoryItemTypeTags">Serialized <c>InventoryItemTypeTags</c> gameplay tags.</param>
/// <param name="Tags">Serialized <c>Tags</c> gameplay tags.</param>
/// <param name="PickupEffectsImport">Raw import index of <c>PickupEffects</c>.</param>
/// <param name="DropEffectsImport">Raw import index of <c>DropEffects</c>.</param>
/// <param name="PersistenceDataAssetImport">Raw import index of <c>PersistenceDataAsset</c>.</param>
/// <param name="DataAssetReadComplete">Whether the <c>ItemDataAsset</c> export decoded completely.</param>
/// <param name="TrailingUnverifiedPayload">Explicit placeholder for undecoded fields; always <c>null</c>.</param>
public sealed record ExtractedOutpostFurnitureRecipeBatch3Definition(
    string Name,
    string PackagePath,
    string ItemClass,
    string DefaultPickupMesh,
    double? Weight,
    int ItemCategory,
    int Purpose,
    int DevelopmentAvailability,
    bool? CanDrop,
    string DialogueObjectTag,
    ImmutableArray<string>? DropTags,
    ImmutableArray<string> InventoryItemTypeTags,
    ImmutableArray<string> Tags,
    int PickupEffectsImport,
    int DropEffectsImport,
    int PersistenceDataAssetImport,
    bool DataAssetReadComplete,
    string? TrailingUnverifiedPayload);

/// <summary>
/// Verified batch 3 outpost furniture recipe definitions extracted from cooked <c>next-batch-outpost-3.json</c>.
/// Absent, null, and unresolved fields remain explicitly <c>null</c>.
/// </summary>
public static class ExtractedOutpostFurnitureRecipesBatch3
{
    private const string SharedPickupMesh =
        "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Shared/SM_FurnitureRecipes_01_A.SM_FurnitureRecipes_01_A";

    private static readonly ImmutableArray<string> s_sharedInventoryItemTypeTags =
        ["Inventory.ItemType.Recipe.OutpostFurniture"];

    private static readonly ImmutableArray<string> s_sharedTags =
        ["Online.Release.2.0"];

    private static readonly ImmutableArray<string> s_commonDropTags =
        ["Item.Drop.Type.FurnitureDesigns", "Item.Drop.Rarity.01Common"];

    private static readonly ImmutableArray<string> s_rareDropTags =
        ["Item.Drop.Type.FurnitureDesigns", "Item.Drop.Rarity.03Rare"];

    private static readonly ImmutableArray<string> s_epicDropTags =
        ["Item.Drop.Type.FurnitureDesigns", "Item.Drop.Rarity.04Epic"];

    /// <summary>Console Chest furniture recipe — <c>DA_Item_OutpostFurnitureRecipe_ConsoleChest_01_A</c>.</summary>
    public static ExtractedOutpostFurnitureRecipeBatch3Definition ConsoleChest01A { get; } =
        new(
            Name: "ConsoleChest_01_A",
            PackagePath: "/Game/Pioneer/Items/Outpost/FurnitureRecipes/ConsoleChest_01_A/DA_Item_OutpostFurnitureRecipe_ConsoleChest_01_A",
            ItemClass: "/Game/Pioneer/Items/Outpost/FurnitureRecipes/ConsoleChest_01_A/BP_Item_OutpostFurnitureRecipe_ConsoleChest_01_A.BP_Item_OutpostFurnitureRecipe_ConsoleChest_01_A_C",
            DefaultPickupMesh: SharedPickupMesh,
            Weight: null,
            ItemCategory: 18,
            Purpose: 6,
            DevelopmentAvailability: 2,
            CanDrop: null,
            DialogueObjectTag: "DialogueBucketParameter.Item.Recipe.Furniture.ConsoleChest",
            DropTags: s_rareDropTags,
            InventoryItemTypeTags: s_sharedInventoryItemTypeTags,
            Tags: s_sharedTags,
            PickupEffectsImport: -5,
            DropEffectsImport: -4,
            PersistenceDataAssetImport: -13,
            DataAssetReadComplete: true,
            TrailingUnverifiedPayload: null);

    /// <summary>Construction Light furniture recipe — <c>DA_Item_OutpostFurnitureRecipe_ConstructionLight_01_A</c>.</summary>
    public static ExtractedOutpostFurnitureRecipeBatch3Definition ConstructionLight01A { get; } =
        new(
            Name: "ConstructionLight_01_A",
            PackagePath: "/Game/Pioneer/Items/Outpost/FurnitureRecipes/ConstructionLight_01_A/DA_Item_OutpostFurnitureRecipe_ConstructionLight_01_A",
            ItemClass: "/Game/Pioneer/Items/Outpost/FurnitureRecipes/ConstructionLight_01_A/BP_Item_OutpostFurnitureRecipe_ConstructionLight_01_A.BP_Item_OutpostFurnitureRecipe_ConstructionLight_01_A_C",
            DefaultPickupMesh: SharedPickupMesh,
            Weight: null,
            ItemCategory: 18,
            Purpose: 6,
            DevelopmentAvailability: 2,
            CanDrop: null,
            DialogueObjectTag: "DialogueBucketParameter.Item.Recipe.Furniture.WorkLight",
            DropTags: s_commonDropTags,
            InventoryItemTypeTags: s_sharedInventoryItemTypeTags,
            Tags: s_sharedTags,
            PickupEffectsImport: -5,
            DropEffectsImport: -4,
            PersistenceDataAssetImport: -13,
            DataAssetReadComplete: true,
            TrailingUnverifiedPayload: null);

    /// <summary>Draped Debris 01 furniture recipe — <c>DA_Item_OutpostFurnitureRecipe_DebrisDraped_01</c>.</summary>
    public static ExtractedOutpostFurnitureRecipeBatch3Definition DebrisDraped01 { get; } =
        new(
            Name: "DebrisDraped_01",
            PackagePath: "/Game/Pioneer/Items/Outpost/FurnitureRecipes/DebrisDraped_01/DA_Item_OutpostFurnitureRecipe_DebrisDraped_01",
            ItemClass: "/Game/Pioneer/Items/Outpost/FurnitureRecipes/DebrisDraped_01/BP_Item_OutpostFurnitureRecipe_DebrisDraped_01.BP_Item_OutpostFurnitureRecipe_DebrisDraped_01_C",
            DefaultPickupMesh: SharedPickupMesh,
            Weight: null,
            ItemCategory: 18,
            Purpose: 6,
            DevelopmentAvailability: 2,
            CanDrop: false,
            DialogueObjectTag: "DialogueBucketParameter.Item.Recipe.Furniture.DrapedDebrisA",
            DropTags: null,
            InventoryItemTypeTags: s_sharedInventoryItemTypeTags,
            Tags: s_sharedTags,
            PickupEffectsImport: -5,
            DropEffectsImport: -4,
            PersistenceDataAssetImport: -13,
            DataAssetReadComplete: true,
            TrailingUnverifiedPayload: null);

    /// <summary>Draped Debris 02 furniture recipe — <c>DA_Item_OutpostFurnitureRecipe_DebrisDraped_02</c>.</summary>
    public static ExtractedOutpostFurnitureRecipeBatch3Definition DebrisDraped02 { get; } =
        new(
            Name: "DebrisDraped_02",
            PackagePath: "/Game/Pioneer/Items/Outpost/FurnitureRecipes/DebrisDraped_02/DA_Item_OutpostFurnitureRecipe_DebrisDraped_02",
            ItemClass: "/Game/Pioneer/Items/Outpost/FurnitureRecipes/DebrisDraped_02/BP_Item_OutpostFurnitureRecipe_DebrisDraped_02.BP_Item_OutpostFurnitureRecipe_DebrisDraped_02_C",
            DefaultPickupMesh: SharedPickupMesh,
            Weight: null,
            ItemCategory: 18,
            Purpose: 6,
            DevelopmentAvailability: 2,
            CanDrop: false,
            DialogueObjectTag: "DialogueBucketParameter.Item.Recipe.Furniture.DrapedDebrisB",
            DropTags: null,
            InventoryItemTypeTags: s_sharedInventoryItemTypeTags,
            Tags: s_sharedTags,
            PickupEffectsImport: -5,
            DropEffectsImport: -4,
            PersistenceDataAssetImport: -13,
            DataAssetReadComplete: true,
            TrailingUnverifiedPayload: null);

    /// <summary>Draped Debris 03 furniture recipe — <c>DA_Item_OutpostFurnitureRecipe_DebrisDraped_03</c>.</summary>
    public static ExtractedOutpostFurnitureRecipeBatch3Definition DebrisDraped03 { get; } =
        new(
            Name: "DebrisDraped_03",
            PackagePath: "/Game/Pioneer/Items/Outpost/FurnitureRecipes/DebrisDraped_03/DA_Item_OutpostFurnitureRecipe_DebrisDraped_03",
            ItemClass: "/Game/Pioneer/Items/Outpost/FurnitureRecipes/DebrisDraped_03/BP_Item_OutpostFurnitureRecipe_DebrisDraped_03.BP_Item_OutpostFurnitureRecipe_DebrisDraped_03_C",
            DefaultPickupMesh: SharedPickupMesh,
            Weight: null,
            ItemCategory: 18,
            Purpose: 6,
            DevelopmentAvailability: 2,
            CanDrop: false,
            DialogueObjectTag: "DialogueBucketParameter.Item.Recipe.Furniture.DrapedDebrisC",
            DropTags: null,
            InventoryItemTypeTags: s_sharedInventoryItemTypeTags,
            Tags: s_sharedTags,
            PickupEffectsImport: -5,
            DropEffectsImport: -4,
            PersistenceDataAssetImport: -13,
            DataAssetReadComplete: true,
            TrailingUnverifiedPayload: null);

    /// <summary>Draped Debris 04 furniture recipe — <c>DA_Item_OutpostFurnitureRecipe_DebrisDraped_04</c>.</summary>
    public static ExtractedOutpostFurnitureRecipeBatch3Definition DebrisDraped04 { get; } =
        new(
            Name: "DebrisDraped_04",
            PackagePath: "/Game/Pioneer/Items/Outpost/FurnitureRecipes/DebrisDraped_04/DA_Item_OutpostFurnitureRecipe_DebrisDraped_04",
            ItemClass: "/Game/Pioneer/Items/Outpost/FurnitureRecipes/DebrisDraped_04/BP_Item_OutpostFurnitureRecipe_DebrisDraped_04.BP_Item_OutpostFurnitureRecipe_DebrisDraped_04_C",
            DefaultPickupMesh: SharedPickupMesh,
            Weight: null,
            ItemCategory: 18,
            Purpose: 6,
            DevelopmentAvailability: 2,
            CanDrop: false,
            DialogueObjectTag: "DialogueBucketParameter.Item.Recipe.Furniture.DrapedDebrisE",
            DropTags: null,
            InventoryItemTypeTags: s_sharedInventoryItemTypeTags,
            Tags: s_sharedTags,
            PickupEffectsImport: -5,
            DropEffectsImport: -4,
            PersistenceDataAssetImport: -13,
            DataAssetReadComplete: true,
            TrailingUnverifiedPayload: null);

    /// <summary>Draped Debris 05 furniture recipe — <c>DA_Item_OutpostFurnitureRecipe_DebrisDraped_05</c>.</summary>
    public static ExtractedOutpostFurnitureRecipeBatch3Definition DebrisDraped05 { get; } =
        new(
            Name: "DebrisDraped_05",
            PackagePath: "/Game/Pioneer/Items/Outpost/FurnitureRecipes/DebrisDraped_05/DA_Item_OutpostFurnitureRecipe_DebrisDraped_05",
            ItemClass: "/Game/Pioneer/Items/Outpost/FurnitureRecipes/DebrisDraped_05/BP_Item_OutpostFurnitureRecipe_DebrisDraped_05.BP_Item_OutpostFurnitureRecipe_DebrisDraped_05_C",
            DefaultPickupMesh: SharedPickupMesh,
            Weight: null,
            ItemCategory: 18,
            Purpose: 6,
            DevelopmentAvailability: 2,
            CanDrop: false,
            DialogueObjectTag: "DialogueBucketParameter.Item.Recipe.Furniture.DrapedDebrisF",
            DropTags: null,
            InventoryItemTypeTags: s_sharedInventoryItemTypeTags,
            Tags: s_sharedTags,
            PickupEffectsImport: -5,
            DropEffectsImport: -4,
            PersistenceDataAssetImport: -13,
            DataAssetReadComplete: true,
            TrailingUnverifiedPayload: null);

    /// <summary>Draped Debris 06 furniture recipe — <c>DA_Item_OutpostFurnitureRecipe_DebrisDraped_06</c>.</summary>
    public static ExtractedOutpostFurnitureRecipeBatch3Definition DebrisDraped06 { get; } =
        new(
            Name: "DebrisDraped_06",
            PackagePath: "/Game/Pioneer/Items/Outpost/FurnitureRecipes/DebrisDraped_06/DA_Item_OutpostFurnitureRecipe_DebrisDraped_06",
            ItemClass: "/Game/Pioneer/Items/Outpost/FurnitureRecipes/DebrisDraped_06/BP_Item_OutpostFurnitureRecipe_DebrisDraped_06.BP_Item_OutpostFurnitureRecipe_DebrisDraped_06_C",
            DefaultPickupMesh: SharedPickupMesh,
            Weight: null,
            ItemCategory: 18,
            Purpose: 6,
            DevelopmentAvailability: 2,
            CanDrop: false,
            DialogueObjectTag: "DialogueBucketParameter.Item.Recipe.Furniture.DrapedDebrisG",
            DropTags: null,
            InventoryItemTypeTags: s_sharedInventoryItemTypeTags,
            Tags: s_sharedTags,
            PickupEffectsImport: -5,
            DropEffectsImport: -4,
            PersistenceDataAssetImport: -13,
            DataAssetReadComplete: true,
            TrailingUnverifiedPayload: null);

    /// <summary>Floor Lamp furniture recipe — <c>DA_Item_OutpostFurnitureRecipe_FloorLamp_02_A</c>.</summary>
    public static ExtractedOutpostFurnitureRecipeBatch3Definition FloorLamp02A { get; } =
        new(
            Name: "FloorLamp_02_A",
            PackagePath: "/Game/Pioneer/Items/Outpost/FurnitureRecipes/FloorLamp_02_A/DA_Item_OutpostFurnitureRecipe_FloorLamp_02_A",
            ItemClass: "/Game/Pioneer/Items/Outpost/FurnitureRecipes/FloorLamp_02_A/BP_Item_OutpostFurnitureRecipe_FloorLamp_02_A.BP_Item_OutpostFurnitureRecipe_FloorLamp_02_A_C",
            DefaultPickupMesh: SharedPickupMesh,
            Weight: null,
            ItemCategory: 18,
            Purpose: 6,
            DevelopmentAvailability: 2,
            CanDrop: null,
            DialogueObjectTag: "DialogueBucketParameter.Item.Recipe.Furniture.FloorLamp",
            DropTags: s_epicDropTags,
            InventoryItemTypeTags: s_sharedInventoryItemTypeTags,
            Tags: s_sharedTags,
            PickupEffectsImport: -5,
            DropEffectsImport: -4,
            PersistenceDataAssetImport: -13,
            DataAssetReadComplete: true,
            TrailingUnverifiedPayload: null);

    /// <summary>Glass Ceiling Lamp furniture recipe — <c>DA_Item_OutpostFurnitureRecipe_GlassCeilingLamp_01_A</c>.</summary>
    public static ExtractedOutpostFurnitureRecipeBatch3Definition GlassCeilingLamp01A { get; } =
        new(
            Name: "GlassCeilingLamp_01_A",
            PackagePath: "/Game/Pioneer/Items/Outpost/FurnitureRecipes/GlassCeilingLamp_01_A/DA_Item_OutpostFurnitureRecipe_GlassCeilingLamp_01_A",
            ItemClass: "/Game/Pioneer/Items/Outpost/FurnitureRecipes/GlassCeilingLamp_01_A/BP_Item_OutpostFurnitureRecipe_GlassCeilingLamp_01_A.BP_Item_OutpostFurnitureRecipe_GlassCeilingLamp_01_A_C",
            DefaultPickupMesh: SharedPickupMesh,
            Weight: null,
            ItemCategory: 18,
            Purpose: 6,
            DevelopmentAvailability: 2,
            CanDrop: null,
            DialogueObjectTag: "DialogueBucketParameter.Item.Recipe.Furniture.GlassCeilingLamp",
            DropTags: s_epicDropTags,
            InventoryItemTypeTags: s_sharedInventoryItemTypeTags,
            Tags: s_sharedTags,
            PickupEffectsImport: -5,
            DropEffectsImport: -4,
            PersistenceDataAssetImport: -13,
            DataAssetReadComplete: true,
            TrailingUnverifiedPayload: null);

    /// <summary>All ten extracted outpost furniture recipe definitions from <c>next-batch-outpost-3.json</c>.</summary>
    public static ImmutableArray<ExtractedOutpostFurnitureRecipeBatch3Definition> All { get; } =
    [
        ConsoleChest01A,
        ConstructionLight01A,
        DebrisDraped01,
        DebrisDraped02,
        DebrisDraped03,
        DebrisDraped04,
        DebrisDraped05,
        DebrisDraped06,
        FloorLamp02A,
        GlassCeilingLamp01A,
    ];
}
