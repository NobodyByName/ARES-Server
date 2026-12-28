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
/// <param name="ItemCategory">Serialized <c>ItemCategory</c> enum value.</param>
/// <param name="Purpose">Serialized <c>Purpose</c> enum value.</param>
/// <param name="DevelopmentAvailability">Serialized <c>DevelopmentAvailability</c> enum value.</param>
/// <param name="CanDrop">Whether the item can be dropped (<c>CanDrop</c>), or <see langword="null"/> when omitted.</param>
/// <param name="Weight">Item weight, or <see langword="null"/> when omitted.</param>
/// <param name="MaxStackCount">Maximum stack count, or <see langword="null"/> when omitted.</param>
/// <param name="EquipTimeSeconds">Equip time in seconds, or <see langword="null"/> when omitted.</param>
/// <param name="UnequipTimeSeconds">Unequip time in seconds, or <see langword="null"/> when omitted.</param>
/// <param name="Tags">Gameplay tags from <c>DA_Item_OutpostFurnitureRecipe_*</c>.</param>
/// <param name="DropTags">Drop tags from <c>DA_Item_OutpostFurnitureRecipe_*</c>, or <see langword="null"/> when omitted.</param>
public sealed record OutpostFurnitureRecipeBatch4Entry(
    string AssetKey,
    string DataAssetPath,
    string ItemClass,
    string DefaultPickupMesh,
    int ItemCategory,
    int Purpose,
    int DevelopmentAvailability,
    bool? CanDrop,
    double? Weight,
    int? MaxStackCount,
    double? EquipTimeSeconds,
    double? UnequipTimeSeconds,
    ImmutableArray<string> Tags,
    ImmutableArray<string>? DropTags);

/// <summary>
/// Verified catalog definitions for extracted outpost furniture-design items (batch 4) from cooked
/// Arc Raiders 2.3.0 (UE 5.7.4, CL1438640) assets. Absent or unresolved fields remain explicitly <see langword="null"/>.
/// </summary>
public static class OutpostFurnitureRecipesBatch4Catalog
{
    private const string SharedRecipeMesh = "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Shared/SM_FurnitureRecipes_01_A.SM_FurnitureRecipes_01_A";

    /// <summary>Battered Bureau Chair (<c>DA_Item_OutpostFurnitureRecipe_Gvt_Chair_01</c>).</summary>
    public static OutpostFurnitureRecipeBatch4Entry GvtChair01 { get; } = new(
        AssetKey: "Gvt_Chair_01",
        DataAssetPath: "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Gvt_Chair_01/DA_Item_OutpostFurnitureRecipe_Gvt_Chair_01",
        ItemClass: "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Gvt_Chair_01/BP_Item_OutpostFurnitureRecipe_Gvt_Chair_01.BP_Item_OutpostFurnitureRecipe_Gvt_Chair_01_C",
        DefaultPickupMesh: SharedRecipeMesh,
        ItemCategory: 18,
        Purpose: 6,
        DevelopmentAvailability: 2,
        CanDrop: null,
        Weight: null,
        MaxStackCount: null,
        EquipTimeSeconds: null,
        UnequipTimeSeconds: null,
        Tags: ["Online.Release.2.0"],
        DropTags: ["Item.Drop.Type.FurnitureDesigns", "Item.Drop.Rarity.01Common"]);

    /// <summary>Sturdy Bureau Chair (<c>DA_Item_OutpostFurnitureRecipe_Gvt_Chair_02_A</c>).</summary>
    public static OutpostFurnitureRecipeBatch4Entry GvtChair02A { get; } = new(
        AssetKey: "Gvt_Chair_02_A",
        DataAssetPath: "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Gvt_Chair_02_A/DA_Item_OutpostFurnitureRecipe_Gvt_Chair_02_A",
        ItemClass: "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Gvt_Chair_02_A/BP_Item_OutpostFurnitureRecipe_Gvt_Chair_02_A.BP_Item_OutpostFurnitureRecipe_Gvt_Chair_02_A_C",
        DefaultPickupMesh: SharedRecipeMesh,
        ItemCategory: 18,
        Purpose: 6,
        DevelopmentAvailability: 2,
        CanDrop: null,
        Weight: null,
        MaxStackCount: null,
        EquipTimeSeconds: null,
        UnequipTimeSeconds: null,
        Tags: ["Online.Release.2.0"],
        DropTags: ["Item.Drop.Type.FurnitureDesigns", "Item.Drop.Rarity.01Common"]);

    /// <summary>Bureau Ceiling Lamp (<c>DA_Item_OutpostFurnitureRecipe_Gvt_LampCeiling_01_A</c>).</summary>
    public static OutpostFurnitureRecipeBatch4Entry GvtLampCeiling01A { get; } = new(
        AssetKey: "Gvt_LampCeiling_01_A",
        DataAssetPath: "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Gvt_LampCeiling_01_A/DA_Item_OutpostFurnitureRecipe_Gvt_LampCeiling_01_A",
        ItemClass: "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Gvt_LampCeiling_01_A/BP_Item_OutpostFurnitureRecipe_Gvt_LampCeiling_01_A.BP_Item_OutpostFurnitureRecipe_Gvt_LampCeiling_01_A_C",
        DefaultPickupMesh: SharedRecipeMesh,
        ItemCategory: 18,
        Purpose: 6,
        DevelopmentAvailability: 2,
        CanDrop: null,
        Weight: null,
        MaxStackCount: null,
        EquipTimeSeconds: null,
        UnequipTimeSeconds: null,
        Tags: ["Online.Release.2.0"],
        DropTags: ["Item.Drop.Type.FurnitureDesigns", "Item.Drop.Rarity.02Uncommon"]);

    /// <summary>Battered Bureau Sofa (<c>DA_Item_OutpostFurnitureRecipe_Gvt_Sofa_01_A</c>).</summary>
    public static OutpostFurnitureRecipeBatch4Entry GvtSofa01A { get; } = new(
        AssetKey: "Gvt_Sofa_01_A",
        DataAssetPath: "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Gvt_Sofa_01_A/DA_Item_OutpostFurnitureRecipe_Gvt_Sofa_01_A",
        ItemClass: "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Gvt_Sofa_01_A/BP_Item_OutpostFurnitureRecipe_Gvt_Sofa_01_A.BP_Item_OutpostFurnitureRecipe_Gvt_Sofa_01_A_C",
        DefaultPickupMesh: SharedRecipeMesh,
        ItemCategory: 18,
        Purpose: 6,
        DevelopmentAvailability: 2,
        CanDrop: null,
        Weight: null,
        MaxStackCount: null,
        EquipTimeSeconds: null,
        UnequipTimeSeconds: null,
        Tags: ["Online.Release.2.0"],
        DropTags: ["Item.Drop.Type.FurnitureDesigns", "Item.Drop.Rarity.02Uncommon"]);

    /// <summary>Sturdy Bureau Sofa (<c>DA_Item_OutpostFurnitureRecipe_Gvt_Sofa_02_A</c>).</summary>
    public static OutpostFurnitureRecipeBatch4Entry GvtSofa02A { get; } = new(
        AssetKey: "Gvt_Sofa_02_A",
        DataAssetPath: "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Gvt_Sofa_02_A/DA_Item_OutpostFurnitureRecipe_Gvt_Sofa_02_A",
        ItemClass: "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Gvt_Sofa_02_A/BP_Item_OutpostFurnitureRecipe_Gvt_Sofa_02_A.BP_Item_OutpostFurnitureRecipe_Gvt_Sofa_02_A_C",
        DefaultPickupMesh: SharedRecipeMesh,
        ItemCategory: 18,
        Purpose: 6,
        DevelopmentAvailability: 2,
        CanDrop: null,
        Weight: null,
        MaxStackCount: null,
        EquipTimeSeconds: null,
        UnequipTimeSeconds: null,
        Tags: ["Online.Release.2.0"],
        DropTags: ["Item.Drop.Type.FurnitureDesigns", "Item.Drop.Rarity.01Common"]);

    /// <summary>Polished Round Sofa (<c>DA_Item_OutpostFurnitureRecipe_Gvt_Sofa_03_A</c>).</summary>
    public static OutpostFurnitureRecipeBatch4Entry GvtSofa03A { get; } = new(
        AssetKey: "Gvt_Sofa_03_A",
        DataAssetPath: "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Gvt_Sofa_03_A/DA_Item_OutpostFurnitureRecipe_Gvt_Sofa_03_A",
        ItemClass: "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Gvt_Sofa_03_A/BP_Item_OutpostFurnitureRecipe_Gvt_Sofa_03_A.BP_Item_OutpostFurnitureRecipe_Gvt_Sofa_03_A_C",
        DefaultPickupMesh: SharedRecipeMesh,
        ItemCategory: 18,
        Purpose: 6,
        DevelopmentAvailability: 2,
        CanDrop: null,
        Weight: null,
        MaxStackCount: null,
        EquipTimeSeconds: null,
        UnequipTimeSeconds: null,
        Tags: ["Online.Release.2.0"],
        DropTags: ["Item.Drop.Type.FurnitureDesigns", "Item.Drop.Rarity.03Rare"]);

    /// <summary>Hotel Chair (<c>DA_Item_OutpostFurnitureRecipe_HOR_Chair_01_A</c>).</summary>
    public static OutpostFurnitureRecipeBatch4Entry HorChair01A { get; } = new(
        AssetKey: "HOR_Chair_01_A",
        DataAssetPath: "/Game/Pioneer/Items/Outpost/FurnitureRecipes/HOR_Chair_01_A/DA_Item_OutpostFurnitureRecipe_HOR_Chair_01_A",
        ItemClass: "/Game/Pioneer/Items/Outpost/FurnitureRecipes/HOR_Chair_01_A/BP_Item_OutpostFurnitureRecipe_HOR_Chair_01_A.BP_Item_OutpostFurnitureRecipe_HOR_Chair_01_A_C",
        DefaultPickupMesh: SharedRecipeMesh,
        ItemCategory: 18,
        Purpose: 6,
        DevelopmentAvailability: 2,
        CanDrop: null,
        Weight: null,
        MaxStackCount: null,
        EquipTimeSeconds: null,
        UnequipTimeSeconds: null,
        Tags: ["Online.Release.2.0"],
        DropTags: ["Item.Drop.Type.FurnitureDesigns", "Item.Drop.Rarity.02Uncommon"]);

    /// <summary>Diner Stool (<c>DA_Item_OutpostFurnitureRecipe_Hme_Stool_01_A</c>).</summary>
    public static OutpostFurnitureRecipeBatch4Entry HmeStool01A { get; } = new(
        AssetKey: "Hme_Stool_01_A",
        DataAssetPath: "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Hme_Stool_01_A/DA_Item_OutpostFurnitureRecipe_Hme_Stool_01_A",
        ItemClass: "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Hme_Stool_01_A/BP_Item_OutpostFurnitureRecipe_Hme_Stool_01_A.BP_Item_OutpostFurnitureRecipe_Hme_Stool_01_A_C",
        DefaultPickupMesh: SharedRecipeMesh,
        ItemCategory: 18,
        Purpose: 6,
        DevelopmentAvailability: 2,
        CanDrop: null,
        Weight: null,
        MaxStackCount: null,
        EquipTimeSeconds: null,
        UnequipTimeSeconds: null,
        Tags: ["Online.Release.2.0"],
        DropTags: ["Item.Drop.Type.FurnitureDesigns", "Item.Drop.Rarity.01Common"]);

    /// <summary>Offering Display Table (<c>DA_Item_OutpostFurnitureRecipe_OfferingsConsole</c>).</summary>
    public static OutpostFurnitureRecipeBatch4Entry OfferingsConsole { get; } = new(
        AssetKey: "OfferingsConsole",
        DataAssetPath: "/Game/Pioneer/Items/Outpost/FurnitureRecipes/OfferingsConsole/DA_Item_OutpostFurnitureRecipe_OfferingsConsole",
        ItemClass: "/Game/Pioneer/Items/Outpost/FurnitureRecipes/OfferingsConsole/BP_Item_OutpostFurnitureRecipe_OfferingsConsole.BP_Item_OutpostFurnitureRecipe_OfferingsConsole_C",
        DefaultPickupMesh: SharedRecipeMesh,
        ItemCategory: 18,
        Purpose: 6,
        DevelopmentAvailability: 2,
        CanDrop: false,
        Weight: null,
        MaxStackCount: null,
        EquipTimeSeconds: null,
        UnequipTimeSeconds: null,
        Tags: ["Online.Release.2.3"],
        DropTags: null);

    /// <summary>Winter Table (<c>DA_Item_OutpostFurnitureRecipe_ProjectWinter_Table_01_A</c>).</summary>
    public static OutpostFurnitureRecipeBatch4Entry ProjectWinterTable01A { get; } = new(
        AssetKey: "ProjectWinter_Table_01_A",
        DataAssetPath: "/Game/Pioneer/Items/Outpost/FurnitureRecipes/ProjectWinter_Table_01_A/DA_Item_OutpostFurnitureRecipe_ProjectWinter_Table_01_A",
        ItemClass: "/Game/Pioneer/Items/Outpost/FurnitureRecipes/ProjectWinter_Table_01_A/BP_Item_OutpostFurnitureRecipe_ProjectWinter_Table_01_A.BP_Item_OutpostFurnitureRecipe_ProjectWinter_Table_01_A_C",
        DefaultPickupMesh: SharedRecipeMesh,
        ItemCategory: 18,
        Purpose: 6,
        DevelopmentAvailability: 2,
        CanDrop: null,
        Weight: null,
        MaxStackCount: null,
        EquipTimeSeconds: null,
        UnequipTimeSeconds: null,
        Tags: ["Online.Release.2.0"],
        DropTags: ["Item.Drop.Type.FurnitureDesigns", "Item.Drop.Rarity.02Uncommon"]);

    /// <summary>All ten extracted outpost furniture-design definitions in batch 4.</summary>
    public static ImmutableArray<OutpostFurnitureRecipeBatch4Entry> All { get; } =
    [
        GvtChair01,
        GvtChair02A,
        GvtLampCeiling01A,
        GvtSofa01A,
        GvtSofa02A,
        GvtSofa03A,
        HorChair01A,
        HmeStool01A,
        OfferingsConsole,
        ProjectWinterTable01A,
    ];
}
