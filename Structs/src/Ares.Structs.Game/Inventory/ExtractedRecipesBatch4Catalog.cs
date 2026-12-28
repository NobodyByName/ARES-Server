using System.Collections.Immutable;

namespace Ares.Structs.Game.Inventory;

/// <summary>
/// Verified cooked properties for an extracted batch-4 item-skin recipe <c>ItemDataAsset</c>
/// (<c>DA_Item_Recipe_ItemSkin_*</c>). Fields absent from an asset or referencing unresolved imports remain
/// explicitly <c>null</c>.
/// </summary>
public sealed record ExtractedRecipeBatch4Definition(
    string Name,
    string DataAssetPackage,
    string ItemClass,
    string DefaultPickupMesh,
    int ItemCategory,
    int DevelopmentAvailability,
    string DialogueObjectTag,
    ImmutableArray<string>? MaterialOverrides,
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
/// Verified item-skin recipe definitions (batch 4) extracted from cooked Arc Raiders 2.3.0
/// (UE 5.7.4, CL1438640) assets. Absent or unresolved fields remain explicitly <c>null</c>.
/// </summary>
public static class ExtractedRecipesBatch4Catalog
{
    private const string SharedStencilMesh = "/Game/Pioneer/Items/Recipes/Shared/StencilParts_01/SM_StencilParts_01_A.SM_StencilParts_01_A";
    private const string SharedDialogueTag = "DialogueBucketParameter.Item.Recipe.ItemSkin";

    private static readonly ImmutableArray<string> s_itemSkinDropTags = ["Item.Drop.Type.Recipe.ItemSkin"];
    private static readonly ImmutableArray<string> s_itemSkinTypeTags = ["Inventory.ItemType.Recipe.ItemSkin"];

    /// <summary>Organic Island Item Skin Recipe — <c>DA_Item_Recipe_ItemSkin_OrganicIsland</c>.</summary>
    public static ExtractedRecipeBatch4Definition OrganicIsland { get; } = new(
        Name: "OrganicIsland",
        DataAssetPackage: "/Game/Pioneer/Items/Recipes/ItemSkin_OrganicIsland/DA_Item_Recipe_ItemSkin_OrganicIsland",
        ItemClass: "/Game/Pioneer/Items/Recipes/ItemSkin_OrganicIsland/BP_Item_Recipe_ItemSkin_OrganicIsland.BP_Item_Recipe_ItemSkin_OrganicIsland_C",
        DefaultPickupMesh: SharedStencilMesh,
        ItemCategory: 18,
        DevelopmentAvailability: 2,
        DialogueObjectTag: SharedDialogueTag,
        MaterialOverrides: ["/Game/Pioneer/Items/Recipes/ItemSkin_OrganicIsland/MI_OrganicIslandStencil.MI_OrganicIslandStencil"],
        DropTags: ["Item.Drop.Type.Stencil", "Item.Drop.Rarity.03Rare"],
        Tags: ["ItemSkin.ItemType.Recipe", "ItemSkin.Identity.OrganicIsland", "Online.Release.2.0"],
        InventoryItemTypeTags: s_itemSkinTypeTags,
        CanDrop: null,
        Weight: null,
        Purpose: null,
        MaxStackCount: null,
        PickupEffectsPath: null,
        DropEffectsPath: null,
        PersistenceDataAssetPath: null,
        TrailingUnverifiedPayload: null);

    /// <summary>Outlander Item Skin Recipe — <c>DA_Item_Recipe_ItemSkin_Outlander</c>.</summary>
    public static ExtractedRecipeBatch4Definition Outlander { get; } = new(
        Name: "Outlander",
        DataAssetPackage: "/Game/Pioneer/Items/Recipes/ItemSkin_Outlander/DA_Item_Recipe_ItemSkin_Outlander",
        ItemClass: "/Game/Pioneer/Items/Recipes/ItemSkin_Outlander/BP_Item_Recipe_ItemSkin_Outlander.BP_Item_Recipe_ItemSkin_Outlander_C",
        DefaultPickupMesh: SharedStencilMesh,
        ItemCategory: 18,
        DevelopmentAvailability: 2,
        DialogueObjectTag: SharedDialogueTag,
        MaterialOverrides: ["/Game/Pioneer/Items/Recipes/ItemSkin_Outlander/MI_OutlanderStencil.MI_OutlanderStencil"],
        DropTags: s_itemSkinDropTags,
        Tags: ["ItemSkin.ItemType.Recipe", "ItemSkin.Identity.Outlander", "Online.Release.2.0"],
        InventoryItemTypeTags: s_itemSkinTypeTags,
        CanDrop: false,
        Weight: null,
        Purpose: null,
        MaxStackCount: null,
        PickupEffectsPath: null,
        DropEffectsPath: null,
        PersistenceDataAssetPath: null,
        TrailingUnverifiedPayload: null);

    /// <summary>Relic Terracotta Item Skin Recipe — <c>DA_Item_Recipe_ItemSkin_RelicTerracotta</c>.</summary>
    public static ExtractedRecipeBatch4Definition RelicTerracotta { get; } = new(
        Name: "RelicTerracotta",
        DataAssetPackage: "/Game/Pioneer/Items/Recipes/ItemSkin_RelicTerracotta/DA_Item_Recipe_ItemSkin_RelicTerracotta",
        ItemClass: "/Game/Pioneer/Items/Recipes/ItemSkin_RelicTerracotta/BP_Item_Recipe_ItemSkin_RelicTerracotta.BP_Item_Recipe_ItemSkin_RelicTerracotta_C",
        DefaultPickupMesh: SharedStencilMesh,
        ItemCategory: 18,
        DevelopmentAvailability: 2,
        DialogueObjectTag: SharedDialogueTag,
        MaterialOverrides: null,
        DropTags: s_itemSkinDropTags,
        Tags: ["ItemSkin.ItemType.Recipe", "ItemSkin.Identity.RelicTerracotta", "Online.Release.2.6"],
        InventoryItemTypeTags: s_itemSkinTypeTags,
        CanDrop: false,
        Weight: null,
        Purpose: null,
        MaxStackCount: null,
        PickupEffectsPath: null,
        DropEffectsPath: null,
        PersistenceDataAssetPath: null,
        TrailingUnverifiedPayload: null);

    /// <summary>Renzo Item Skin Recipe — <c>DA_Item_Recipe_ItemSkin_Renzo</c>.</summary>
    public static ExtractedRecipeBatch4Definition Renzo { get; } = new(
        Name: "Renzo",
        DataAssetPackage: "/Game/Pioneer/Items/Recipes/ItemSkin_Renzo/DA_Item_Recipe_ItemSkin_Renzo",
        ItemClass: "/Game/Pioneer/Items/Recipes/ItemSkin_Renzo/BP_Item_Recipe_ItemSkin_Renzo.BP_Item_Recipe_ItemSkin_Renzo_C",
        DefaultPickupMesh: SharedStencilMesh,
        ItemCategory: 18,
        DevelopmentAvailability: 2,
        DialogueObjectTag: SharedDialogueTag,
        MaterialOverrides: ["/Game/Pioneer/Items/Recipes/ItemSkin_Renzo/MI_RenzoStencil.MI_RenzoStencil"],
        DropTags: s_itemSkinDropTags,
        Tags: ["ItemSkin.ItemType.Recipe", "ItemSkin.Identity.Renzo", "Online.Release.2.0"],
        InventoryItemTypeTags: s_itemSkinTypeTags,
        CanDrop: false,
        Weight: null,
        Purpose: null,
        MaxStackCount: null,
        PickupEffectsPath: null,
        DropEffectsPath: null,
        PersistenceDataAssetPath: null,
        TrailingUnverifiedPayload: null);

    /// <summary>Rust Scrape Item Skin Recipe — <c>DA_Item_Recipe_ItemSkin_RustScrape</c>.</summary>
    public static ExtractedRecipeBatch4Definition RustScrape { get; } = new(
        Name: "RustScrape",
        DataAssetPackage: "/Game/Pioneer/Items/Recipes/ItemSkin_RustScrape/DA_Item_Recipe_ItemSkin_RustScrape",
        ItemClass: "/Game/Pioneer/Items/Recipes/ItemSkin_RustScrape/BP_Item_Recipe_ItemSkin_RustScrape.BP_Item_Recipe_ItemSkin_RustScrape_C",
        DefaultPickupMesh: SharedStencilMesh,
        ItemCategory: 18,
        DevelopmentAvailability: 2,
        DialogueObjectTag: SharedDialogueTag,
        MaterialOverrides: null,
        DropTags: s_itemSkinDropTags,
        Tags: ["ItemSkin.ItemType.Recipe", "ItemSkin.Identity.RustScrape", "Online.Release.2.9"],
        InventoryItemTypeTags: s_itemSkinTypeTags,
        CanDrop: false,
        Weight: null,
        Purpose: null,
        MaxStackCount: null,
        PickupEffectsPath: null,
        DropEffectsPath: null,
        PersistenceDataAssetPath: null,
        TrailingUnverifiedPayload: null);

    /// <summary>Shrine Viridian Item Skin Recipe — <c>DA_Item_Recipe_ItemSkin_ShrineViridian</c>.</summary>
    public static ExtractedRecipeBatch4Definition ShrineViridian { get; } = new(
        Name: "ShrineViridian",
        DataAssetPackage: "/Game/Pioneer/Items/Recipes/ItemSkin_ShrineViridian/DA_Item_Recipe_ItemSkin_ShrineViridian",
        ItemClass: "/Game/Pioneer/Items/Recipes/ItemSkin_ShrineViridian/BP_Item_Recipe_ItemSkin_ShrineViridian.BP_Item_Recipe_ItemSkin_ShrineViridian_C",
        DefaultPickupMesh: SharedStencilMesh,
        ItemCategory: 18,
        DevelopmentAvailability: 2,
        DialogueObjectTag: SharedDialogueTag,
        MaterialOverrides: null,
        DropTags: s_itemSkinDropTags,
        Tags: ["ItemSkin.ItemType.Recipe", "ItemSkin.Identity.ShrineViridian", "Online.Release.2.6"],
        InventoryItemTypeTags: s_itemSkinTypeTags,
        CanDrop: false,
        Weight: null,
        Purpose: null,
        MaxStackCount: null,
        PickupEffectsPath: null,
        DropEffectsPath: null,
        PersistenceDataAssetPath: null,
        TrailingUnverifiedPayload: null);

    /// <summary>Station Master Item Skin Recipe — <c>DA_Item_Recipe_ItemSkin_StationMaster</c>.</summary>
    public static ExtractedRecipeBatch4Definition StationMaster { get; } = new(
        Name: "StationMaster",
        DataAssetPackage: "/Game/Pioneer/Items/Recipes/ItemSkin_StationMaster/DA_Item_Recipe_ItemSkin_StationMaster",
        ItemClass: "/Game/Pioneer/Items/Recipes/ItemSkin_StationMaster/BP_Item_Recipe_ItemSkin_StationMaster.BP_Item_Recipe_ItemSkin_StationMaster_C",
        DefaultPickupMesh: SharedStencilMesh,
        ItemCategory: 18,
        DevelopmentAvailability: 2,
        DialogueObjectTag: SharedDialogueTag,
        MaterialOverrides: null,
        DropTags: s_itemSkinDropTags,
        Tags: ["ItemSkin.ItemType.Recipe", "ItemSkin.Identity.StationMaster", "Online.Release.2.0"],
        InventoryItemTypeTags: s_itemSkinTypeTags,
        CanDrop: false,
        Weight: null,
        Purpose: null,
        MaxStackCount: null,
        PickupEffectsPath: null,
        DropEffectsPath: null,
        PersistenceDataAssetPath: null,
        TrailingUnverifiedPayload: null);

    /// <summary>Theraphosa Item Skin Recipe — <c>DA_Item_Recipe_ItemSkin_Theraphosa</c>.</summary>
    public static ExtractedRecipeBatch4Definition Theraphosa { get; } = new(
        Name: "Theraphosa",
        DataAssetPackage: "/Game/Pioneer/Items/Recipes/ItemSkin_Theraphosa/DA_Item_Recipe_ItemSkin_Theraphosa",
        ItemClass: "/Game/Pioneer/Items/Recipes/ItemSkin_Theraphosa/BP_Item_Recipe_ItemSkin_Theraphosa.BP_Item_Recipe_ItemSkin_Theraphosa_C",
        DefaultPickupMesh: SharedStencilMesh,
        ItemCategory: 18,
        DevelopmentAvailability: 2,
        DialogueObjectTag: SharedDialogueTag,
        MaterialOverrides: null,
        DropTags: s_itemSkinDropTags,
        Tags: ["ItemSkin.ItemType.Recipe", "ItemSkin.Identity.Theraphosa", "Online.Release.2.9"],
        InventoryItemTypeTags: s_itemSkinTypeTags,
        CanDrop: false,
        Weight: null,
        Purpose: null,
        MaxStackCount: null,
        PickupEffectsPath: null,
        DropEffectsPath: null,
        PersistenceDataAssetPath: null,
        TrailingUnverifiedPayload: null);

    /// <summary>Tortoiseshell Item Skin Recipe — <c>DA_Item_Recipe_ItemSkin_Tortoise01</c>.</summary>
    public static ExtractedRecipeBatch4Definition Tortoise01 { get; } = new(
        Name: "Tortoise01",
        DataAssetPackage: "/Game/Pioneer/Items/Recipes/ItemSkin_Tortoise01/DA_Item_Recipe_ItemSkin_Tortoise01",
        ItemClass: "/Game/Pioneer/Items/Recipes/ItemSkin_Tortoise01/BP_Item_Recipe_ItemSkin_Tortoise01.BP_Item_Recipe_ItemSkin_Tortoise01_C",
        DefaultPickupMesh: SharedStencilMesh,
        ItemCategory: 18,
        DevelopmentAvailability: 2,
        DialogueObjectTag: SharedDialogueTag,
        MaterialOverrides: ["/Game/Pioneer/Items/Recipes/Shared/StencilParts_01/MI_TortoiseStencil_01_A.MI_TortoiseStencil_01_A"],
        DropTags: ["Item.Drop.Rarity.04Epic", "Item.Drop.Type.Stencil"],
        Tags: ["Online.Release.2.0", "ItemSkin.ItemType.Recipe", "ItemSkin.Identity.Tortoiseshell"],
        InventoryItemTypeTags: s_itemSkinTypeTags,
        CanDrop: null,
        Weight: null,
        Purpose: null,
        MaxStackCount: null,
        PickupEffectsPath: null,
        DropEffectsPath: null,
        PersistenceDataAssetPath: null,
        TrailingUnverifiedPayload: null);

    /// <summary>Yeti Item Skin Recipe — <c>DA_Item_Recipe_ItemSkin_Yeti</c>.</summary>
    public static ExtractedRecipeBatch4Definition Yeti { get; } = new(
        Name: "Yeti",
        DataAssetPackage: "/Game/Pioneer/Items/Recipes/ItemSkin_Yeti/DA_Item_Recipe_ItemSkin_Yeti",
        ItemClass: "/Game/Pioneer/Items/Recipes/ItemSkin_Yeti/BP_Item_Recipe_ItemSkin_Yeti.BP_Item_Recipe_ItemSkin_Yeti_C",
        DefaultPickupMesh: SharedStencilMesh,
        ItemCategory: 18,
        DevelopmentAvailability: 2,
        DialogueObjectTag: SharedDialogueTag,
        MaterialOverrides: null,
        DropTags: s_itemSkinDropTags,
        Tags: ["ItemSkin.ItemType.Recipe", "ItemSkin.Identity.Yeti", "Online.Release.2.0"],
        InventoryItemTypeTags: s_itemSkinTypeTags,
        CanDrop: false,
        Weight: null,
        Purpose: null,
        MaxStackCount: null,
        PickupEffectsPath: null,
        DropEffectsPath: null,
        PersistenceDataAssetPath: null,
        TrailingUnverifiedPayload: null);

    /// <summary>All 10 extracted batch-4 item-skin recipe definitions.</summary>
    public static ImmutableArray<ExtractedRecipeBatch4Definition> All { get; } =
    [
        OrganicIsland,
        Outlander,
        RelicTerracotta,
        Renzo,
        RustScrape,
        ShrineViridian,
        StationMaster,
        Theraphosa,
        Tortoise01,
        Yeti,
    ];
}
