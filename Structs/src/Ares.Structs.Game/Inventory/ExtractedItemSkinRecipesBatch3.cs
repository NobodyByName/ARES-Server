using System.Collections.Immutable;

namespace Ares.Structs.Game.Inventory;

/// <summary>
/// Verified cooked properties for an extracted item skin recipe <c>ItemDataAsset</c> from
/// <c>next-batch-recipes-3.json</c>. Absent, null, and unresolved fields remain explicitly <c>null</c>.
/// </summary>
/// <param name="Name">Short technical recipe name (for example <c>Bells</c>).</param>
/// <param name="DataAssetPackage">Unreal package path of the <c>DA_Item_Recipe_ItemSkin_*</c> asset.</param>
/// <param name="ItemClass">Soft class path of <c>ItemClass</c>.</param>
/// <param name="DefaultPickupMesh">Soft object path of <c>DefaultPickupMesh</c>.</param>
/// <param name="MaterialOverridePath">First <c>MaterialOverrides</c> asset path, or <c>null</c> when absent.</param>
/// <param name="Weight">Serialized <c>Weight</c>, or <c>null</c> when absent.</param>
/// <param name="ItemCategory">Serialized <c>ItemCategory</c> enum value.</param>
/// <param name="Purpose">Serialized <c>Purpose</c> enum value, or <c>null</c> when absent.</param>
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
public sealed record ItemSkinRecipeBatch3Definition(
    string Name,
    string DataAssetPackage,
    string ItemClass,
    string DefaultPickupMesh,
    string? MaterialOverridePath,
    double? Weight,
    int ItemCategory,
    int? Purpose,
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
/// Batch 3 extracted item skin recipe definitions from cooked <c>next-batch-recipes-3.json</c>.
/// Absent, null, and unresolved asset reference paths remain explicitly <c>null</c>.
/// </summary>
public static class ExtractedItemSkinRecipesBatch3
{
    private const string SharedPickupMesh = "/Game/Pioneer/Items/Recipes/Shared/StencilParts_01/SM_StencilParts_01_A.SM_StencilParts_01_A";
    private const string SharedDialogueTag = "DialogueBucketParameter.Item.Recipe.ItemSkin";
    private const string RecipeDropTag = "Item.Drop.Type.Recipe.ItemSkin";
    private const string StencilDropTag = "Item.Drop.Type.Stencil";
    private const string UncommonTag = "Item.Drop.Rarity.02Uncommon";
    private const string RareTag = "Item.Drop.Rarity.03Rare";
    private const string EpicTag = "Item.Drop.Rarity.04Epic";
    private const string RecipeFlagTag = "ItemSkin.ItemType.Recipe";

    private static readonly ImmutableArray<string> s_sharedItemTypeTags = ["Inventory.ItemType.Recipe.ItemSkin"];
    private static readonly ImmutableArray<string> s_recipeDropTags = [RecipeDropTag];
    private static readonly ImmutableArray<string> s_uncommonStencilDropTags = [StencilDropTag, UncommonTag];
    private static readonly ImmutableArray<string> s_rareStencilDropTags = [StencilDropTag, RareTag];

    /// <summary>Bells item skin recipe — <c>DA_Item_Recipe_ItemSkin_Bells</c>.</summary>
    public static ItemSkinRecipeBatch3Definition Bells { get; } =
        new ItemSkinRecipeBatch3Definition(
            Name: "Bells",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/ItemSkin_Bells/DA_Item_Recipe_ItemSkin_Bells",
            ItemClass: "/Game/Pioneer/Items/Recipes/ItemSkin_Bells/BP_Item_Recipe_ItemSkin_Bells.BP_Item_Recipe_ItemSkin_Bells_C",
            DefaultPickupMesh: SharedPickupMesh,
            MaterialOverridePath: "/Game/Pioneer/Items/Recipes/ItemSkin_Bells/MI_BellsStencil.MI_BellsStencil",
            Weight: null,
            ItemCategory: 18,
            Purpose: null,
            DevelopmentAvailability: 2,
            MaxStackCount: null,
            CanDrop: false,
            DialogueObjectTag: SharedDialogueTag,
            InventoryItemTypeTags: s_sharedItemTypeTags,
            DropTags: s_recipeDropTags,
            Tags: [RecipeFlagTag, "ItemSkin.Identity.Bells", "Online.Release.2.0"],
            PersistenceDataAssetImport: -13,
            PickupEffectsImport: -5,
            DropEffectsImport: -4,
            RecipeDataAsset: null,
            PersistenceDataAssetPath: null,
            PickupEffectsPath: null,
            DropEffectsPath: null,
            DataAssetReadComplete: true,
            TrailingUnverifiedPayload: null);

    /// <summary>CommonBlue item skin recipe — <c>DA_Item_Recipe_ItemSkin_CommonBlue</c>.</summary>
    public static ItemSkinRecipeBatch3Definition CommonBlue { get; } =
        new ItemSkinRecipeBatch3Definition(
            Name: "CommonBlue",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/ItemSkin_CommonBlue/DA_Item_Recipe_ItemSkin_CommonBlue",
            ItemClass: "/Game/Pioneer/Items/Recipes/ItemSkin_CommonBlue/BP_Item_Recipe_ItemSkin_CommonBlue.BP_Item_Recipe_ItemSkin_CommonBlue_C",
            DefaultPickupMesh: SharedPickupMesh,
            MaterialOverridePath: "/Game/Pioneer/Items/Recipes/ItemSkin_CommonBlue/MI_CommonBlueStencil.MI_CommonBlueStencil",
            Weight: null,
            ItemCategory: 18,
            Purpose: null,
            DevelopmentAvailability: 2,
            MaxStackCount: null,
            CanDrop: null,
            DialogueObjectTag: SharedDialogueTag,
            InventoryItemTypeTags: s_sharedItemTypeTags,
            DropTags: s_uncommonStencilDropTags,
            Tags: ["Online.Release.2.0", "ItemSkin.Identity.CommonBlue", RecipeFlagTag],
            PersistenceDataAssetImport: -13,
            PickupEffectsImport: -5,
            DropEffectsImport: -4,
            RecipeDataAsset: null,
            PersistenceDataAssetPath: null,
            PickupEffectsPath: null,
            DropEffectsPath: null,
            DataAssetReadComplete: true,
            TrailingUnverifiedPayload: null);

    /// <summary>CommonGreen item skin recipe — <c>DA_Item_Recipe_ItemSkin_CommonGreen</c>.</summary>
    public static ItemSkinRecipeBatch3Definition CommonGreen { get; } =
        new ItemSkinRecipeBatch3Definition(
            Name: "CommonGreen",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/ItemSkin_CommonGreen/DA_Item_Recipe_ItemSkin_CommonGreen",
            ItemClass: "/Game/Pioneer/Items/Recipes/ItemSkin_CommonGreen/BP_Item_Recipe_ItemSkin_CommonGreen.BP_Item_Recipe_ItemSkin_CommonGreen_C",
            DefaultPickupMesh: SharedPickupMesh,
            MaterialOverridePath: "/Game/Pioneer/Items/Recipes/Shared/StencilParts_01/MI_CommonGreenStencil_01_A.MI_CommonGreenStencil_01_A",
            Weight: null,
            ItemCategory: 18,
            Purpose: null,
            DevelopmentAvailability: 2,
            MaxStackCount: null,
            CanDrop: null,
            DialogueObjectTag: SharedDialogueTag,
            InventoryItemTypeTags: s_sharedItemTypeTags,
            DropTags: s_uncommonStencilDropTags,
            Tags: [RecipeFlagTag, "ItemSkin.Identity.CommonGreen", "Online.Release.2.6"],
            PersistenceDataAssetImport: -13,
            PickupEffectsImport: -5,
            DropEffectsImport: -4,
            RecipeDataAsset: null,
            PersistenceDataAssetPath: null,
            PickupEffectsPath: null,
            DropEffectsPath: null,
            DataAssetReadComplete: true,
            TrailingUnverifiedPayload: null);

    /// <summary>CommonRed item skin recipe — <c>DA_Item_Recipe_ItemSkin_CommonRed</c>.</summary>
    public static ItemSkinRecipeBatch3Definition CommonRed { get; } =
        new ItemSkinRecipeBatch3Definition(
            Name: "CommonRed",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/ItemSkin_CommonRed/DA_Item_Recipe_ItemSkin_CommonRed",
            ItemClass: "/Game/Pioneer/Items/Recipes/ItemSkin_CommonRed/BP_Item_Recipe_ItemSkin_CommonRed.BP_Item_Recipe_ItemSkin_CommonRed_C",
            DefaultPickupMesh: SharedPickupMesh,
            MaterialOverridePath: "/Game/Pioneer/Items/Recipes/ItemSkin_CommonRed/MI_CommonRedStencil.MI_CommonRedStencil",
            Weight: null,
            ItemCategory: 18,
            Purpose: null,
            DevelopmentAvailability: 2,
            MaxStackCount: null,
            CanDrop: null,
            DialogueObjectTag: SharedDialogueTag,
            InventoryItemTypeTags: s_sharedItemTypeTags,
            DropTags: s_uncommonStencilDropTags,
            Tags: [RecipeFlagTag, "ItemSkin.Identity.CommonRed", "Online.Release.2.0"],
            PersistenceDataAssetImport: -13,
            PickupEffectsImport: -5,
            DropEffectsImport: -4,
            RecipeDataAsset: null,
            PersistenceDataAssetPath: null,
            PickupEffectsPath: null,
            DropEffectsPath: null,
            DataAssetReadComplete: true,
            TrailingUnverifiedPayload: null);

    /// <summary>CommonYellow item skin recipe — <c>DA_Item_Recipe_ItemSkin_CommonYellow</c>.</summary>
    public static ItemSkinRecipeBatch3Definition CommonYellow { get; } =
        new ItemSkinRecipeBatch3Definition(
            Name: "CommonYellow",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/ItemSkin_CommonYellow/DA_Item_Recipe_ItemSkin_CommonYellow",
            ItemClass: "/Game/Pioneer/Items/Recipes/ItemSkin_CommonYellow/BP_Item_Recipe_ItemSkin_CommonYellow.BP_Item_Recipe_ItemSkin_CommonYellow_C",
            DefaultPickupMesh: SharedPickupMesh,
            MaterialOverridePath: "/Game/Pioneer/Items/Recipes/ItemSkin_CommonYellow/MI_CommonYellowStencil.MI_CommonYellowStencil",
            Weight: null,
            ItemCategory: 18,
            Purpose: null,
            DevelopmentAvailability: 2,
            MaxStackCount: null,
            CanDrop: null,
            DialogueObjectTag: SharedDialogueTag,
            InventoryItemTypeTags: s_sharedItemTypeTags,
            DropTags: s_uncommonStencilDropTags,
            Tags: [RecipeFlagTag, "ItemSkin.Identity.CommonYellow", "Online.Release.2.0"],
            PersistenceDataAssetImport: -13,
            PickupEffectsImport: -5,
            DropEffectsImport: -4,
            RecipeDataAsset: null,
            PersistenceDataAssetPath: null,
            PickupEffectsPath: null,
            DropEffectsPath: null,
            DataAssetReadComplete: true,
            TrailingUnverifiedPayload: null);

    /// <summary>Corto01 item skin recipe — <c>DA_Item_Recipe_ItemSkin_Corto01</c>.</summary>
    public static ItemSkinRecipeBatch3Definition Corto01 { get; } =
        new ItemSkinRecipeBatch3Definition(
            Name: "Corto01",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/ItemSkin_Corto01/DA_Item_Recipe_ItemSkin_Corto01",
            ItemClass: "/Game/Pioneer/Items/Recipes/ItemSkin_Corto01/BP_Item_Recipe_ItemSkin_Corto01.BP_Item_Recipe_ItemSkin_Corto01_C",
            DefaultPickupMesh: SharedPickupMesh,
            MaterialOverridePath: "/Game/Pioneer/Items/Recipes/Shared/StencilParts_01/MI_CortoStencil_01_A.MI_CortoStencil_01_A",
            Weight: null,
            ItemCategory: 18,
            Purpose: null,
            DevelopmentAvailability: 2,
            MaxStackCount: null,
            CanDrop: null,
            DialogueObjectTag: SharedDialogueTag,
            InventoryItemTypeTags: s_sharedItemTypeTags,
            DropTags: [EpicTag, StencilDropTag],
            Tags: ["Online.Release.2.0", RecipeFlagTag, "ItemSkin.Identity.Corto"],
            PersistenceDataAssetImport: -13,
            PickupEffectsImport: -5,
            DropEffectsImport: -4,
            RecipeDataAsset: null,
            PersistenceDataAssetPath: null,
            PickupEffectsPath: null,
            DropEffectsPath: null,
            DataAssetReadComplete: true,
            TrailingUnverifiedPayload: null);

    /// <summary>DustStrokeCamo item skin recipe — <c>DA_Item_Recipe_ItemSkin_DustStrokeCamo</c>.</summary>
    public static ItemSkinRecipeBatch3Definition DustStrokeCamo { get; } =
        new ItemSkinRecipeBatch3Definition(
            Name: "DustStrokeCamo",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/ItemSkin_DustStrokeCamo/DA_Item_Recipe_ItemSkin_DustStrokeCamo",
            ItemClass: "/Game/Pioneer/Items/Recipes/ItemSkin_DustStrokeCamo/BP_Item_Recipe_ItemSkin_DustStrokeCamo.BP_Item_Recipe_ItemSkin_DustStrokeCamo_C",
            DefaultPickupMesh: SharedPickupMesh,
            MaterialOverridePath: "/Game/Pioneer/Items/Recipes/ItemSkin_DustStrokeCamo/MI_DustStrokeCamoStencil.MI_DustStrokeCamoStencil",
            Weight: null,
            ItemCategory: 18,
            Purpose: null,
            DevelopmentAvailability: 2,
            MaxStackCount: null,
            CanDrop: null,
            DialogueObjectTag: SharedDialogueTag,
            InventoryItemTypeTags: s_sharedItemTypeTags,
            DropTags: s_rareStencilDropTags,
            Tags: [RecipeFlagTag, "ItemSkin.Identity.DustStrokeCamo", "Online.Release.2.0"],
            PersistenceDataAssetImport: -13,
            PickupEffectsImport: -5,
            DropEffectsImport: -4,
            RecipeDataAsset: null,
            PersistenceDataAssetPath: null,
            PickupEffectsPath: null,
            DropEffectsPath: null,
            DataAssetReadComplete: true,
            TrailingUnverifiedPayload: null);

    /// <summary>Fulgurite item skin recipe — <c>DA_Item_Recipe_ItemSkin_Fulgurite</c>.</summary>
    public static ItemSkinRecipeBatch3Definition Fulgurite { get; } =
        new ItemSkinRecipeBatch3Definition(
            Name: "Fulgurite",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/ItemSkin_Fulgurite/DA_Item_Recipe_ItemSkin_Fulgurite",
            ItemClass: "/Game/Pioneer/Items/Recipes/ItemSkin_Fulgurite/BP_Item_Recipe_ItemSkin_Fulgurite.BP_Item_Recipe_ItemSkin_Fulgurite_C",
            DefaultPickupMesh: SharedPickupMesh,
            MaterialOverridePath: null,
            Weight: null,
            ItemCategory: 18,
            Purpose: null,
            DevelopmentAvailability: 2,
            MaxStackCount: null,
            CanDrop: false,
            DialogueObjectTag: SharedDialogueTag,
            InventoryItemTypeTags: s_sharedItemTypeTags,
            DropTags: s_recipeDropTags,
            Tags: [RecipeFlagTag, "ItemSkin.Identity.Fulgurite", "Online.Release.2.9"],
            PersistenceDataAssetImport: -13,
            PickupEffectsImport: -5,
            DropEffectsImport: -4,
            RecipeDataAsset: null,
            PersistenceDataAssetPath: null,
            PickupEffectsPath: null,
            DropEffectsPath: null,
            DataAssetReadComplete: true,
            TrailingUnverifiedPayload: null);

    /// <summary>GreasedIndex item skin recipe — <c>DA_Item_Recipe_ItemSkin_GreasedIndex</c>.</summary>
    public static ItemSkinRecipeBatch3Definition GreasedIndex { get; } =
        new ItemSkinRecipeBatch3Definition(
            Name: "GreasedIndex",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/ItemSkin_GreasedIndex/DA_Item_Recipe_ItemSkin_GreasedIndex",
            ItemClass: "/Game/Pioneer/Items/Recipes/ItemSkin_GreasedIndex/BP_Item_Recipe_ItemSkin_GreasedIndex.BP_Item_Recipe_ItemSkin_GreasedIndex_C",
            DefaultPickupMesh: SharedPickupMesh,
            MaterialOverridePath: null,
            Weight: null,
            ItemCategory: 18,
            Purpose: null,
            DevelopmentAvailability: 2,
            MaxStackCount: null,
            CanDrop: false,
            DialogueObjectTag: SharedDialogueTag,
            InventoryItemTypeTags: s_sharedItemTypeTags,
            DropTags: s_recipeDropTags,
            Tags: [RecipeFlagTag, "ItemSkin.Identity.GreasedIndex", "Online.Release.2.6"],
            PersistenceDataAssetImport: -13,
            PickupEffectsImport: -5,
            DropEffectsImport: -4,
            RecipeDataAsset: null,
            PersistenceDataAssetPath: null,
            PickupEffectsPath: null,
            DropEffectsPath: null,
            DataAssetReadComplete: true,
            TrailingUnverifiedPayload: null);

    /// <summary>MuralTree item skin recipe — <c>DA_Item_Recipe_ItemSkin_MuralTree</c>.</summary>
    public static ItemSkinRecipeBatch3Definition MuralTree { get; } =
        new ItemSkinRecipeBatch3Definition(
            Name: "MuralTree",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/ItemSkin_MuralTree/DA_Item_Recipe_ItemSkin_MuralTree",
            ItemClass: "/Game/Pioneer/Items/Recipes/ItemSkin_MuralTree/BP_Item_Recipe_ItemSkin_MuralTree.BP_Item_Recipe_ItemSkin_MuralTree_C",
            DefaultPickupMesh: SharedPickupMesh,
            MaterialOverridePath: "/Game/Pioneer/Items/Recipes/ItemSkin_MuralTree/MI_MuralTreeStencil.MI_MuralTreeStencil",
            Weight: null,
            ItemCategory: 18,
            Purpose: null,
            DevelopmentAvailability: 2,
            MaxStackCount: null,
            CanDrop: null,
            DialogueObjectTag: SharedDialogueTag,
            InventoryItemTypeTags: s_sharedItemTypeTags,
            DropTags: s_rareStencilDropTags,
            Tags: [RecipeFlagTag, "ItemSkin.Identity.MuralTree", "Online.Release.2.0"],
            PersistenceDataAssetImport: -13,
            PickupEffectsImport: -5,
            DropEffectsImport: -4,
            RecipeDataAsset: null,
            PersistenceDataAssetPath: null,
            PickupEffectsPath: null,
            DropEffectsPath: null,
            DataAssetReadComplete: true,
            TrailingUnverifiedPayload: null);

    /// <summary>All ten extracted item skin recipe definitions in batch 3.</summary>
    public static ImmutableArray<ItemSkinRecipeBatch3Definition> All { get; } =
    [
        Bells,
        CommonBlue,
        CommonGreen,
        CommonRed,
        CommonYellow,
        Corto01,
        DustStrokeCamo,
        Fulgurite,
        GreasedIndex,
        MuralTree,
    ];
}
