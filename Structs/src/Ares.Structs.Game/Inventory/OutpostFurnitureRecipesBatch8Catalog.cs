using System.Collections.Immutable;

namespace Ares.Structs.Game.Inventory;

/// <summary>
/// Verified cooked properties for an extracted outpost furniture design <c>ItemDataAsset</c>
/// (<c>DA_Item_OutpostFurnitureRecipe_*</c>) in batch 8. Absent or unresolved fields remain explicitly <c>null</c>.
/// </summary>
public sealed record OutpostFurnitureRecipeBatch8Definition(
    string Name,
    string DataAssetPackage,
    string ItemClass,
    string DefaultPickupMesh,
    ImmutableArray<string>? MaterialOverrides,
    bool? CanDrop,
    double? Weight,
    int ItemCategory,
    int Purpose,
    int DevelopmentAvailability,
    int? MaxStackCount,
    string DialogueObjectTag,
    ImmutableArray<string> DropTags,
    ImmutableArray<string>? StaticLootAvoidGroups,
    ImmutableArray<string>? StaticLootPlacement,
    ImmutableArray<string> Tags,
    ImmutableArray<string> InventoryItemTypeTags,
    string? PickupEffectsPath,
    string? DropEffectsPath,
    string? PersistenceDataAssetPath,
    string? TrailingUnverifiedPayload);

/// <summary>
/// Verified outpost furniture design definitions (batch 8) extracted from cooked Arc Raiders 2.3.0
/// (UE 5.7.4, CL1438640) assets. Absent or unresolved fields remain explicitly <c>null</c>.
/// </summary>
public static class OutpostFurnitureRecipesBatch8Catalog
{
    private const string SharedPickupMesh =
        "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Shared/SM_FurnitureRecipes_01_A.SM_FurnitureRecipes_01_A";

    private static readonly ImmutableArray<string> s_release20Tags = ["Online.Release.2.0"];
    private static readonly ImmutableArray<string> s_outpostFurnitureTypeTags = ["Inventory.ItemType.Recipe.OutpostFurniture"];
    private static readonly ImmutableArray<string> s_commonDropTags = ["Item.Drop.Type.FurnitureDesigns", "Item.Drop.Rarity.01Common"];
    private static readonly ImmutableArray<string> s_uncommonDropTags = ["Item.Drop.Type.FurnitureDesigns", "Item.Drop.Rarity.02Uncommon"];
    private static readonly ImmutableArray<string> s_rareDropTags = ["Item.Drop.Type.FurnitureDesigns", "Item.Drop.Rarity.03Rare"];

    /// <summary><c>DA_Item_OutpostFurnitureRecipe_Rsr_Cabinet_M_02_X100cm_B</c>.</summary>
    public static OutpostFurnitureRecipeBatch8Definition RsrCabinetM02X100cmB { get; } = new(
        Name: "Rsr_Cabinet_M_02_X100cm_B",
        DataAssetPackage: "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Rsr_Cabinet_M_02_X100cm_B/DA_Item_OutpostFurnitureRecipe_Rsr_Cabinet_M_02_X100cm_B",
        ItemClass: "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Rsr_Cabinet_M_02_X100cm_B/BP_Item_OutpostFurnitureRecipe_Rsr_Cabinet_M_02_X100cm_B.BP_Item_OutpostFurnitureRecipe_Rsr_Cabinet_M_02_X100cm_B_C",
        DefaultPickupMesh: SharedPickupMesh,
        MaterialOverrides: null,
        CanDrop: null,
        Weight: null,
        ItemCategory: 18,
        Purpose: 6,
        DevelopmentAvailability: 2,
        MaxStackCount: null,
        DialogueObjectTag: "DialogueBucketParameter.Item.Recipe.Furniture.SturdyLabCabinet",
        DropTags: s_commonDropTags,
        StaticLootAvoidGroups: null,
        StaticLootPlacement: null,
        Tags: s_release20Tags,
        InventoryItemTypeTags: s_outpostFurnitureTypeTags,
        PickupEffectsPath: null,
        DropEffectsPath: null,
        PersistenceDataAssetPath: null,
        TrailingUnverifiedPayload: null);

    /// <summary><c>DA_Item_OutpostFurnitureRecipe_Rsr_Cabinet_M_02_X200cm_B</c>.</summary>
    public static OutpostFurnitureRecipeBatch8Definition RsrCabinetM02X200cmB { get; } = new(
        Name: "Rsr_Cabinet_M_02_X200cm_B",
        DataAssetPackage: "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Rsr_Cabinet_M_02_X200cm_B/DA_Item_OutpostFurnitureRecipe_Rsr_Cabinet_M_02_X200cm_B",
        ItemClass: "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Rsr_Cabinet_M_02_X200cm_B/BP_Item_OutpostFurnitureRecipe_Rsr_Cabinet_M_02_X200cm_B.BP_Item_OutpostFurnitureRecipe_Rsr_Cabinet_M_02_X200cm_B_C",
        DefaultPickupMesh: SharedPickupMesh,
        MaterialOverrides: null,
        CanDrop: null,
        Weight: null,
        ItemCategory: 18,
        Purpose: 6,
        DevelopmentAvailability: 2,
        MaxStackCount: null,
        DialogueObjectTag: "DialogueBucketParameter.Item.Recipe.Furniture.SturdyLabCabinetWide",
        DropTags: s_commonDropTags,
        StaticLootAvoidGroups: null,
        StaticLootPlacement: null,
        Tags: s_release20Tags,
        InventoryItemTypeTags: s_outpostFurnitureTypeTags,
        PickupEffectsPath: null,
        DropEffectsPath: null,
        PersistenceDataAssetPath: null,
        TrailingUnverifiedPayload: null);

    /// <summary><c>DA_Item_OutpostFurnitureRecipe_Rsr_Cabinet_S_01_B</c>.</summary>
    public static OutpostFurnitureRecipeBatch8Definition RsrCabinetS01B { get; } = new(
        Name: "Rsr_Cabinet_S_01_B",
        DataAssetPackage: "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Rsr_Cabinet_S_01_B/DA_Item_OutpostFurnitureRecipe_Rsr_Cabinet_S_01_B",
        ItemClass: "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Rsr_Cabinet_S_01_B/BP_Item_OutpostFurnitureRecipe_Rsr_Cabinet_S_01_B.BP_Item_OutpostFurnitureRecipe_Rsr_Cabinet_S_01_B_C",
        DefaultPickupMesh: SharedPickupMesh,
        MaterialOverrides: null,
        CanDrop: null,
        Weight: null,
        ItemCategory: 18,
        Purpose: 6,
        DevelopmentAvailability: 2,
        MaxStackCount: null,
        DialogueObjectTag: "DialogueBucketParameter.Item.Recipe.Furniture.SmallLabCabinet",
        DropTags: s_commonDropTags,
        StaticLootAvoidGroups: null,
        StaticLootPlacement: null,
        Tags: s_release20Tags,
        InventoryItemTypeTags: s_outpostFurnitureTypeTags,
        PickupEffectsPath: null,
        DropEffectsPath: null,
        PersistenceDataAssetPath: null,
        TrailingUnverifiedPayload: null);

    /// <summary><c>DA_Item_OutpostFurnitureRecipe_Rsr_Cabinet_S_02_A_Blue</c>.</summary>
    public static OutpostFurnitureRecipeBatch8Definition RsrCabinetS02ABlue { get; } = new(
        Name: "Rsr_Cabinet_S_02_A_Blue",
        DataAssetPackage: "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Rsr_Cabinet_S_02_A_Blue/DA_Item_OutpostFurnitureRecipe_Rsr_Cabinet_S_02_A_Blue",
        ItemClass: "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Rsr_Cabinet_S_02_A_Blue/BP_Item_OutpostFurnitureRecipe_Rsr_Cabinet_S_02_A_Blue.BP_Item_OutpostFurnitureRecipe_Rsr_Cabinet_S_02_A_Blue_C",
        DefaultPickupMesh: SharedPickupMesh,
        MaterialOverrides: null,
        CanDrop: null,
        Weight: null,
        ItemCategory: 18,
        Purpose: 6,
        DevelopmentAvailability: 2,
        MaxStackCount: null,
        DialogueObjectTag: "DialogueBucketParameter.Item.Recipe.Furniture.BlueLabCabinet",
        DropTags: s_uncommonDropTags,
        StaticLootAvoidGroups: null,
        StaticLootPlacement: null,
        Tags: s_release20Tags,
        InventoryItemTypeTags: s_outpostFurnitureTypeTags,
        PickupEffectsPath: null,
        DropEffectsPath: null,
        PersistenceDataAssetPath: null,
        TrailingUnverifiedPayload: null);

    /// <summary><c>DA_Item_OutpostFurnitureRecipe_Rsr_CeilingLight_01_A</c>.</summary>
    public static OutpostFurnitureRecipeBatch8Definition RsrCeilingLight01A { get; } = new(
        Name: "Rsr_CeilingLight_01_A",
        DataAssetPackage: "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Rsr_CeilingLight_01_A/DA_Item_OutpostFurnitureRecipe_Rsr_CeilingLight_01_A",
        ItemClass: "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Rsr_CeilingLight_01_A/BP_Item_OutpostFurnitureRecipe_Rsr_CeilingLight_01_A.BP_Item_OutpostFurnitureRecipe_Rsr_CeilingLight_01_A_C",
        DefaultPickupMesh: SharedPickupMesh,
        MaterialOverrides: null,
        CanDrop: null,
        Weight: null,
        ItemCategory: 18,
        Purpose: 6,
        DevelopmentAvailability: 2,
        MaxStackCount: null,
        DialogueObjectTag: "DialogueBucketParameter.Item.Recipe.Furniture.LabCeilingLight",
        DropTags: s_uncommonDropTags,
        StaticLootAvoidGroups: null,
        StaticLootPlacement: null,
        Tags: s_release20Tags,
        InventoryItemTypeTags: s_outpostFurnitureTypeTags,
        PickupEffectsPath: null,
        DropEffectsPath: null,
        PersistenceDataAssetPath: null,
        TrailingUnverifiedPayload: null);

    /// <summary><c>DA_Item_OutpostFurnitureRecipe_Rsr_Chair_01_A</c>.</summary>
    public static OutpostFurnitureRecipeBatch8Definition RsrChair01A { get; } = new(
        Name: "Rsr_Chair_01_A",
        DataAssetPackage: "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Rsr_Chair_01_A/DA_Item_OutpostFurnitureRecipe_Rsr_Chair_01_A",
        ItemClass: "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Rsr_Chair_01_A/BP_Item_OutpostFurnitureRecipe_Rsr_Chair_01_A.BP_Item_OutpostFurnitureRecipe_Rsr_Chair_01_A_C",
        DefaultPickupMesh: SharedPickupMesh,
        MaterialOverrides: null,
        CanDrop: null,
        Weight: null,
        ItemCategory: 18,
        Purpose: 6,
        DevelopmentAvailability: 2,
        MaxStackCount: null,
        DialogueObjectTag: "DialogueBucketParameter.Item.Recipe.Furniture.BatteredLabChair",
        DropTags: s_commonDropTags,
        StaticLootAvoidGroups: null,
        StaticLootPlacement: null,
        Tags: s_release20Tags,
        InventoryItemTypeTags: s_outpostFurnitureTypeTags,
        PickupEffectsPath: null,
        DropEffectsPath: null,
        PersistenceDataAssetPath: null,
        TrailingUnverifiedPayload: null);

    /// <summary><c>DA_Item_OutpostFurnitureRecipe_Rsr_Chair_02_A</c>.</summary>
    public static OutpostFurnitureRecipeBatch8Definition RsrChair02A { get; } = new(
        Name: "Rsr_Chair_02_A",
        DataAssetPackage: "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Rsr_Chair_02_A/DA_Item_OutpostFurnitureRecipe_Rsr_Chair_02_A",
        ItemClass: "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Rsr_Chair_02_A/BP_Item_OutpostFurnitureRecipe_Rsr_Chair_02_A.BP_Item_OutpostFurnitureRecipe_Rsr_Chair_02_A_C",
        DefaultPickupMesh: SharedPickupMesh,
        MaterialOverrides: null,
        CanDrop: null,
        Weight: null,
        ItemCategory: 18,
        Purpose: 6,
        DevelopmentAvailability: 2,
        MaxStackCount: null,
        DialogueObjectTag: "DialogueBucketParameter.Item.Recipe.Furniture.SturdyLabChair",
        DropTags: s_commonDropTags,
        StaticLootAvoidGroups: null,
        StaticLootPlacement: null,
        Tags: s_release20Tags,
        InventoryItemTypeTags: s_outpostFurnitureTypeTags,
        PickupEffectsPath: null,
        DropEffectsPath: null,
        PersistenceDataAssetPath: null,
        TrailingUnverifiedPayload: null);

    /// <summary><c>DA_Item_OutpostFurnitureRecipe_Rsr_Stool_01_A</c>.</summary>
    public static OutpostFurnitureRecipeBatch8Definition RsrStool01A { get; } = new(
        Name: "Rsr_Stool_01_A",
        DataAssetPackage: "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Rsr_Stool_01_A/DA_Item_OutpostFurnitureRecipe_Rsr_Stool_01_A",
        ItemClass: "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Rsr_Stool_01_A/BP_Item_OutpostFurnitureRecipe_Rsr_Stool_01_A.BP_Item_OutpostFurnitureRecipe_Rsr_Stool_01_A_C",
        DefaultPickupMesh: SharedPickupMesh,
        MaterialOverrides: null,
        CanDrop: null,
        Weight: null,
        ItemCategory: 18,
        Purpose: 6,
        DevelopmentAvailability: 2,
        MaxStackCount: null,
        DialogueObjectTag: "DialogueBucketParameter.Item.Recipe.Furniture.LabStool",
        DropTags: s_commonDropTags,
        StaticLootAvoidGroups: null,
        StaticLootPlacement: null,
        Tags: s_release20Tags,
        InventoryItemTypeTags: s_outpostFurnitureTypeTags,
        PickupEffectsPath: null,
        DropEffectsPath: null,
        PersistenceDataAssetPath: null,
        TrailingUnverifiedPayload: null);

    /// <summary><c>DA_Item_OutpostFurnitureRecipe_SM_Res_Closet_01_A</c>.</summary>
    public static OutpostFurnitureRecipeBatch8Definition SmResCloset01A { get; } = new(
        Name: "SM_Res_Closet_01_A",
        DataAssetPackage: "/Game/Pioneer/Items/Outpost/FurnitureRecipes/SM_Res_Closet_01_A/DA_Item_OutpostFurnitureRecipe_SM_Res_Closet_01_A",
        ItemClass: "/Game/Pioneer/Items/Outpost/FurnitureRecipes/SM_Res_Closet_01_A/BP_Item_OutpostFurnitureRecipe_SM_Res_Closet_01_A.BP_Item_OutpostFurnitureRecipe_SM_Res_Closet_01_A_C",
        DefaultPickupMesh: SharedPickupMesh,
        MaterialOverrides: null,
        CanDrop: null,
        Weight: null,
        ItemCategory: 18,
        Purpose: 6,
        DevelopmentAvailability: 2,
        MaxStackCount: null,
        DialogueObjectTag: "DialogueBucketParameter.Item.Recipe.Furniture.FacultyCloset",
        DropTags: s_rareDropTags,
        StaticLootAvoidGroups: null,
        StaticLootPlacement: null,
        Tags: s_release20Tags,
        InventoryItemTypeTags: s_outpostFurnitureTypeTags,
        PickupEffectsPath: null,
        DropEffectsPath: null,
        PersistenceDataAssetPath: null,
        TrailingUnverifiedPayload: null);

    /// <summary><c>DA_Item_OutpostFurnitureRecipe_SM_Res_TvUnit_01_A</c>.</summary>
    public static OutpostFurnitureRecipeBatch8Definition SmResTvUnit01A { get; } = new(
        Name: "SM_Res_TvUnit_01_A",
        DataAssetPackage: "/Game/Pioneer/Items/Outpost/FurnitureRecipes/SM_Res_TvUnit_01_A/DA_Item_OutpostFurnitureRecipe_SM_Res_TvUnit_01_A",
        ItemClass: "/Game/Pioneer/Items/Outpost/FurnitureRecipes/SM_Res_TvUnit_01_A/BP_Item_OutpostFurnitureRecipe_SM_Res_TvUnit_01_A.BP_Item_OutpostFurnitureRecipe_SM_Res_TvUnit_01_A_C",
        DefaultPickupMesh: SharedPickupMesh,
        MaterialOverrides: null,
        CanDrop: null,
        Weight: null,
        ItemCategory: 18,
        Purpose: 6,
        DevelopmentAvailability: 2,
        MaxStackCount: null,
        DialogueObjectTag: "DialogueBucketParameter.Item.Recipe.Furniture.StudyTVStand",
        DropTags: s_commonDropTags,
        StaticLootAvoidGroups: null,
        StaticLootPlacement: null,
        Tags: s_release20Tags,
        InventoryItemTypeTags: s_outpostFurnitureTypeTags,
        PickupEffectsPath: null,
        DropEffectsPath: null,
        PersistenceDataAssetPath: null,
        TrailingUnverifiedPayload: null);

    /// <summary>All 10 extracted outpost furniture design definitions in batch 8.</summary>
    public static ImmutableArray<OutpostFurnitureRecipeBatch8Definition> All { get; } =
    [
        RsrCabinetM02X100cmB,
        RsrCabinetM02X200cmB,
        RsrCabinetS01B,
        RsrCabinetS02ABlue,
        RsrCeilingLight01A,
        RsrChair01A,
        RsrChair02A,
        RsrStool01A,
        SmResCloset01A,
        SmResTvUnit01A,
    ];
}
