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
/// <param name="DropTags">Drop tags from <c>DA_Item_OutpostFurnitureRecipe_*</c>.</param>
public sealed record OutpostFurnitureRecipeBatch1Entry(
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
    ImmutableArray<string> DropTags);

/// <summary>
/// Verified catalog definitions for extracted outpost furniture-design items (batch 1: first 10 of 103) from cooked
/// Arc Raiders 2.3.0 (UE 5.7.4, CL1438640) assets. Absent or unresolved fields remain explicitly <see langword="null"/>.
/// </summary>
public static class OutpostFurnitureRecipesBatch1Catalog
{
    private const string SharedRecipeMesh = "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Shared/SM_FurnitureRecipes_01_A.SM_FurnitureRecipes_01_A";

    /// <summary>Alpine Wardrobe 01 (<c>DA_Item_OutpostFurnitureRecipe_AlpineWardrobe_01</c>).</summary>
    public static OutpostFurnitureRecipeBatch1Entry AlpineWardrobe01 { get; } = new OutpostFurnitureRecipeBatch1Entry(
        AssetKey: "AlpineWardrobe_01",
        DataAssetPath: "/Game/Pioneer/Items/Outpost/FurnitureRecipes/AlpineWardrobe_01/DA_Item_OutpostFurnitureRecipe_AlpineWardrobe_01",
        ItemClass: "/Game/Pioneer/Items/Outpost/FurnitureRecipes/AlpineWardrobe_01/BP_Item_OutpostFurnitureRecipe_AlpineWardrobe_01.BP_Item_OutpostFurnitureRecipe_AlpineWardrobe_01_C",
        DefaultPickupMesh: SharedRecipeMesh,
        ItemCategory: 18,
        Purpose: 6,
        DevelopmentAvailability: 2,
        CanDrop: false,
        Weight: null,
        MaxStackCount: null,
        EquipTimeSeconds: null,
        UnequipTimeSeconds: null,
        Tags: ["Online.Release.2.0"],
        DropTags: ["Item.Drop.Type.FurnitureDesigns", "Item.Drop.Rarity.04Epic"]);

    /// <summary>Antique Italian Sofa 01 A (<c>DA_Item_OutpostFurnitureRecipe_AntiqueItalianSofa_01_A</c>).</summary>
    public static OutpostFurnitureRecipeBatch1Entry AntiqueItalianSofa01A { get; } = new OutpostFurnitureRecipeBatch1Entry(
        AssetKey: "AntiqueItalianSofa_01_A",
        DataAssetPath: "/Game/Pioneer/Items/Outpost/FurnitureRecipes/AntiqueItalianSofa_01_A/DA_Item_OutpostFurnitureRecipe_AntiqueItalianSofa_01_A",
        ItemClass: "/Game/Pioneer/Items/Outpost/FurnitureRecipes/AntiqueItalianSofa_01_A/BP_Item_OutpostFurnitureRecipe_AntiqueItalianSofa_01_A.BP_Item_OutpostFurnitureRecipe_AntiqueItalianSofa_01_A_C",
        DefaultPickupMesh: SharedRecipeMesh,
        ItemCategory: 18,
        Purpose: 6,
        DevelopmentAvailability: 2,
        CanDrop: false,
        Weight: null,
        MaxStackCount: null,
        EquipTimeSeconds: null,
        UnequipTimeSeconds: null,
        Tags: ["Online.Release.2.9"],
        DropTags: ["Item.Drop.Type.FurnitureDesigns"]);

    /// <summary>Bar Stool 01 A (<c>DA_Item_OutpostFurnitureRecipe_BarStool_01_A</c>).</summary>
    public static OutpostFurnitureRecipeBatch1Entry BarStool01A { get; } = new OutpostFurnitureRecipeBatch1Entry(
        AssetKey: "BarStool_01_A",
        DataAssetPath: "/Game/Pioneer/Items/Outpost/FurnitureRecipes/BarStool_01_A/DA_Item_OutpostFurnitureRecipe_BarStool_01_A",
        ItemClass: "/Game/Pioneer/Items/Outpost/FurnitureRecipes/BarStool_01_A/BP_Item_OutpostFurnitureRecipe_BarStool_01_A.BP_Item_OutpostFurnitureRecipe_BarStool_01_A_C",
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

    /// <summary>Bar Table 01 A (<c>DA_Item_OutpostFurnitureRecipe_BarTable_01_A</c>).</summary>
    public static OutpostFurnitureRecipeBatch1Entry BarTable01A { get; } = new OutpostFurnitureRecipeBatch1Entry(
        AssetKey: "BarTable_01_A",
        DataAssetPath: "/Game/Pioneer/Items/Outpost/FurnitureRecipes/BarTable_01_A/DA_Item_OutpostFurnitureRecipe_BarTable_01_A",
        ItemClass: "/Game/Pioneer/Items/Outpost/FurnitureRecipes/BarTable_01_A/BP_Item_OutpostFurnitureRecipe_BarTable_01_A.BP_Item_OutpostFurnitureRecipe_BarTable_01_A_C",
        DefaultPickupMesh: SharedRecipeMesh,
        ItemCategory: 18,
        Purpose: 6,
        DevelopmentAvailability: 2,
        CanDrop: false,
        Weight: null,
        MaxStackCount: null,
        EquipTimeSeconds: null,
        UnequipTimeSeconds: null,
        Tags: ["Online.Release.2.0"],
        DropTags: ["Item.Drop.Type.FurnitureDesigns", "Item.Drop.Rarity.01Common"]);

    /// <summary>Bird Cage Project Table 01 A (<c>DA_Item_OutpostFurnitureRecipe_BirdCageProject_Table_01_A</c>).</summary>
    public static OutpostFurnitureRecipeBatch1Entry BirdCageProjectTable01A { get; } = new OutpostFurnitureRecipeBatch1Entry(
        AssetKey: "BirdCageProject_Table_01_A",
        DataAssetPath: "/Game/Pioneer/Items/Outpost/FurnitureRecipes/BirdCageProject_Table_01_A/DA_Item_OutpostFurnitureRecipe_BirdCageProject_Table_01_A",
        ItemClass: "/Game/Pioneer/Items/Outpost/FurnitureRecipes/BirdCageProject_Table_01_A/BP_Item_OutpostFurnitureRecipe_BirdCageProject_Table_01_A.BP_Item_OutpostFurnitureRecipe_BirdCageProject_Table_01_A_C",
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

    /// <summary>Bird Cage Project Table 02 A (<c>DA_Item_OutpostFurnitureRecipe_BirdCageProject_Table_02_A</c>).</summary>
    public static OutpostFurnitureRecipeBatch1Entry BirdCageProjectTable02A { get; } = new OutpostFurnitureRecipeBatch1Entry(
        AssetKey: "BirdCageProject_Table_02_A",
        DataAssetPath: "/Game/Pioneer/Items/Outpost/FurnitureRecipes/BirdCageProject_Table_02_A/DA_Item_OutpostFurnitureRecipe_BirdCageProject_Table_02_A",
        ItemClass: "/Game/Pioneer/Items/Outpost/FurnitureRecipes/BirdCageProject_Table_02_A/BP_Item_OutpostFurnitureRecipe_BirdCageProject_Table_02_A.BP_Item_OutpostFurnitureRecipe_BirdCageProject_Table_02_A_C",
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
        DropTags: ["Item.Drop.Type.FurnitureDesigns", "Item.Drop.Rarity.04Epic"]);

    /// <summary>CA Lamp Floor 02 A (<c>DA_Item_OutpostFurnitureRecipe_CA_LampFloor_02_A</c>).</summary>
    public static OutpostFurnitureRecipeBatch1Entry CaLampFloor02A { get; } = new OutpostFurnitureRecipeBatch1Entry(
        AssetKey: "CA_LampFloor_02_A",
        DataAssetPath: "/Game/Pioneer/Items/Outpost/FurnitureRecipes/CA_LampFloor_02_A/DA_Item_OutpostFurnitureRecipe_CA_LampFloor_02_A",
        ItemClass: "/Game/Pioneer/Items/Outpost/FurnitureRecipes/CA_LampFloor_02_A/BP_Item_OutpostFurnitureRecipe_CA_LampFloor_02_A.BP_Item_OutpostFurnitureRecipe_CA_LampFloor_02_A_C",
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
        DropTags: ["Item.Drop.Type.FurnitureDesigns", "Item.Drop.Rarity.04Epic"]);

    /// <summary>Cafeteria Table 01 A (<c>DA_Item_OutpostFurnitureRecipe_CafeteriaTable_01_A</c>).</summary>
    public static OutpostFurnitureRecipeBatch1Entry CafeteriaTable01A { get; } = new OutpostFurnitureRecipeBatch1Entry(
        AssetKey: "CafeteriaTable_01_A",
        DataAssetPath: "/Game/Pioneer/Items/Outpost/FurnitureRecipes/CafeteriaTable_01_A/DA_Item_OutpostFurnitureRecipe_CafeteriaTable_01_A",
        ItemClass: "/Game/Pioneer/Items/Outpost/FurnitureRecipes/CafeteriaTable_01_A/BP_Item_OutpostFurnitureRecipe_CafeteriaTable_01_A.BP_Item_OutpostFurnitureRecipe_CafeteriaTable_01_A_C",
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

    /// <summary>Cast Iron Stove (<c>DA_Item_OutpostFurnitureRecipe_CastIronStove</c>).</summary>
    public static OutpostFurnitureRecipeBatch1Entry CastIronStove { get; } = new OutpostFurnitureRecipeBatch1Entry(
        AssetKey: "CastIronStove",
        DataAssetPath: "/Game/Pioneer/Items/Outpost/FurnitureRecipes/CastIronStove/DA_Item_OutpostFurnitureRecipe_CastIronStove",
        ItemClass: "/Game/Pioneer/Items/Outpost/FurnitureRecipes/CastIronStove/BP_Item_OutpostFurnitureRecipe_CastIronStove.BP_Item_OutpostFurnitureRecipe_CastIronStove_C",
        DefaultPickupMesh: SharedRecipeMesh,
        ItemCategory: 18,
        Purpose: 6,
        DevelopmentAvailability: 2,
        CanDrop: null,
        Weight: null,
        MaxStackCount: null,
        EquipTimeSeconds: null,
        UnequipTimeSeconds: null,
        Tags: ["Online.Release.2.9"],
        DropTags: ["Item.Drop.Type.FurnitureDesigns"]);

    /// <summary>Chambers Bed Table 01 A (<c>DA_Item_OutpostFurnitureRecipe_Chambers_BedTable_01_A</c>).</summary>
    public static OutpostFurnitureRecipeBatch1Entry ChambersBedTable01A { get; } = new OutpostFurnitureRecipeBatch1Entry(
        AssetKey: "Chambers_BedTable_01_A",
        DataAssetPath: "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Chambers_BedTable_01_A/DA_Item_OutpostFurnitureRecipe_Chambers_BedTable_01_A",
        ItemClass: "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Chambers_BedTable_01_A/BP_Item_OutpostFurnitureRecipe_Chambers_BedTable_01_A.BP_Item_OutpostFurnitureRecipe_Chambers_BedTable_01_A_C",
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

    /// <summary>All ten extracted outpost furniture-design definitions in batch 1.</summary>
    public static ImmutableArray<OutpostFurnitureRecipeBatch1Entry> All { get; } =
    [
        AlpineWardrobe01,
        AntiqueItalianSofa01A,
        BarStool01A,
        BarTable01A,
        BirdCageProjectTable01A,
        BirdCageProjectTable02A,
        CaLampFloor02A,
        CafeteriaTable01A,
        CastIronStove,
        ChambersBedTable01A,
    ];
}
