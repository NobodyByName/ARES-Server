namespace Ares.Structs.Game.Inventory;

/// <summary>
/// Extracted chamber station item definition from <c>DA_Item_*</c> in <c>next-batch-chamber-stations-3.json</c>.
/// Any property absent from the extracted data asset remains explicitly <see langword="null"/>.
/// </summary>
/// <param name="AssetKey">Station identifier key from the game archives.</param>
/// <param name="DataAssetPath">Package path of the item data asset.</param>
/// <param name="ItemClass">Full class path of the item blueprint.</param>
/// <param name="ItemActorClass">Full class path of the item actor blueprint, or <see langword="null"/> when absent.</param>
/// <param name="CanDrop">Whether the item can be dropped (<c>CanDrop</c>).</param>
/// <param name="ItemCategory">Raw <c>ItemCategory</c> enum value.</param>
/// <param name="Purpose">Raw <c>Purpose</c> enum value, or <see langword="null"/> when omitted.</param>
/// <param name="Weight">Item weight, or <see langword="null"/> when omitted.</param>
/// <param name="MaxStackCount">Maximum stack count, or <see langword="null"/> when omitted.</param>
/// <param name="DevelopmentAvailability">Raw <c>DevelopmentAvailability</c> enum value.</param>
/// <param name="Tags">Asset tags from <c>Tags</c>.</param>
/// <param name="InventoryItemTypeTags">Inventory item type tags, or <see langword="null"/> when omitted.</param>
public sealed record ChamberStationBatchThreeEntry(
    string AssetKey,
    string DataAssetPath,
    string ItemClass,
    string? ItemActorClass,
    bool CanDrop,
    int ItemCategory,
    int? Purpose,
    double? Weight,
    int? MaxStackCount,
    int DevelopmentAvailability,
    IReadOnlyList<string> Tags,
    IReadOnlyList<string>? InventoryItemTypeTags);

/// <summary>
/// Catalog of the final 12 extracted <c>DA_Item_*</c> chamber station definitions from
/// <c>next-batch-chamber-stations-3.json</c> (0 remaining in <c>/Game/Pioneer/Items/ChamberStations/</c>).
/// </summary>
public static class ChamberStationsBatchThreeCatalog
{
    /// <summary>Research Station 03 (<c>DA_Item_ChamberStation_ResearchStation_03</c>).</summary>
    public static ChamberStationBatchThreeEntry ResearchStation03 { get; } = new ChamberStationBatchThreeEntry(
        AssetKey: "ResearchStation_03",
        DataAssetPath: "/Game/Pioneer/Items/ChamberStations/ResearchStation_03/DA_Item_ChamberStation_ResearchStation_03",
        ItemClass: "/Game/Pioneer/Items/ChamberStations/ResearchStation_03/BP_Item_ChamberStation_ResearchStation_03.BP_Item_ChamberStation_ResearchStation_03_C",
        ItemActorClass: null,
        CanDrop: false,
        ItemCategory: 16,
        Purpose: null,
        Weight: null,
        MaxStackCount: null,
        DevelopmentAvailability: 2,
        Tags: ["Online.Item.ChamberStation", "Outpost.ItemType.Workbench", "Online.Release.2.0"],
        InventoryItemTypeTags: null);

    /// <summary>Research Station 04 (<c>DA_Item_ChamberStation_ResearchStation_04</c>).</summary>
    public static ChamberStationBatchThreeEntry ResearchStation04 { get; } = new ChamberStationBatchThreeEntry(
        AssetKey: "ResearchStation_04",
        DataAssetPath: "/Game/Pioneer/Items/ChamberStations/ResearchStation_04/DA_Item_ChamberStation_ResearchStation_04",
        ItemClass: "/Game/Pioneer/Items/ChamberStations/ResearchStation_04/BP_Item_ChamberStation_ResearchStation_04.BP_Item_ChamberStation_ResearchStation_04_C",
        ItemActorClass: null,
        CanDrop: false,
        ItemCategory: 16,
        Purpose: null,
        Weight: null,
        MaxStackCount: null,
        DevelopmentAvailability: 2,
        Tags: ["Online.Item.ChamberStation", "Outpost.ItemType.Workbench", "Online.Release.2.0"],
        InventoryItemTypeTags: null);

    /// <summary>Resource Generator 01 (<c>DA_Item_ResourceGenerator_01</c>).</summary>
    public static ChamberStationBatchThreeEntry ResourceGenerator01 { get; } = new ChamberStationBatchThreeEntry(
        AssetKey: "ResourceGenerator_01",
        DataAssetPath: "/Game/Pioneer/Items/ChamberStations/ResourceGenerator_01/DA_Item_ResourceGenerator_01",
        ItemClass: "/Game/Pioneer/Items/ChamberStations/ResourceGenerator_01/BP_Item_ResourceGenerator_01.BP_Item_ResourceGenerator_01_C",
        ItemActorClass: null,
        CanDrop: false,
        ItemCategory: 16,
        Purpose: null,
        Weight: null,
        MaxStackCount: null,
        DevelopmentAvailability: 2,
        Tags: ["Online.Release.Base", "Outpost.ItemType.Furniture.Floor", "Outpost.ItemSize.X.50", "Outpost.ItemSize.Y.50"],
        InventoryItemTypeTags: null);

    /// <summary>Resource Generator 02 (<c>DA_Item_ResourceGenerator_02</c>).</summary>
    public static ChamberStationBatchThreeEntry ResourceGenerator02 { get; } = new ChamberStationBatchThreeEntry(
        AssetKey: "ResourceGenerator_02",
        DataAssetPath: "/Game/Pioneer/Items/ChamberStations/ResourceGenerator_02/DA_Item_ResourceGenerator_02",
        ItemClass: "/Game/Pioneer/Items/ChamberStations/ResourceGenerator_02/BP_Item_ResourceGenerator_02.BP_Item_ResourceGenerator_02_C",
        ItemActorClass: null,
        CanDrop: false,
        ItemCategory: 16,
        Purpose: null,
        Weight: null,
        MaxStackCount: null,
        DevelopmentAvailability: 2,
        Tags: ["Online.Release.Base", "Outpost.ItemType.Furniture.Floor", "Outpost.ItemSize.X.50", "Outpost.ItemSize.Y.50"],
        InventoryItemTypeTags: null);

    /// <summary>Resource Generator 03 (<c>DA_Item_ResourceGenerator_03</c>).</summary>
    public static ChamberStationBatchThreeEntry ResourceGenerator03 { get; } = new ChamberStationBatchThreeEntry(
        AssetKey: "ResourceGenerator_03",
        DataAssetPath: "/Game/Pioneer/Items/ChamberStations/ResourceGenerator_03/DA_Item_ResourceGenerator_03",
        ItemClass: "/Game/Pioneer/Items/ChamberStations/ResourceGenerator_03/BP_Item_ResourceGenerator_03.BP_Item_ResourceGenerator_03_C",
        ItemActorClass: null,
        CanDrop: false,
        ItemCategory: 16,
        Purpose: null,
        Weight: null,
        MaxStackCount: null,
        DevelopmentAvailability: 2,
        Tags: ["Online.Release.Base", "Outpost.ItemType.Furniture.Floor", "Outpost.ItemSize.X.50", "Outpost.ItemSize.Y.50"],
        InventoryItemTypeTags: null);

    /// <summary>Resource Generator 04 (<c>DA_Item_ResourceGenerator_04</c>).</summary>
    public static ChamberStationBatchThreeEntry ResourceGenerator04 { get; } = new ChamberStationBatchThreeEntry(
        AssetKey: "ResourceGenerator_04",
        DataAssetPath: "/Game/Pioneer/Items/ChamberStations/ResourceGenerator_04/DA_Item_ResourceGenerator_04",
        ItemClass: "/Game/Pioneer/Items/ChamberStations/ResourceGenerator_04/BP_Item_ResourceGenerator_04.BP_Item_ResourceGenerator_04_C",
        ItemActorClass: null,
        CanDrop: false,
        ItemCategory: 16,
        Purpose: null,
        Weight: null,
        MaxStackCount: null,
        DevelopmentAvailability: 2,
        Tags: ["Online.Release.Base", "Outpost.ItemType.Furniture.Floor", "Outpost.ItemSize.X.50", "Outpost.ItemSize.Y.50"],
        InventoryItemTypeTags: null);

    /// <summary>Resource Generator 05 (<c>DA_Item_ResourceGenerator_05</c>).</summary>
    public static ChamberStationBatchThreeEntry ResourceGenerator05 { get; } = new ChamberStationBatchThreeEntry(
        AssetKey: "ResourceGenerator_05",
        DataAssetPath: "/Game/Pioneer/Items/ChamberStations/ResourceGenerator_05/DA_Item_ResourceGenerator_05",
        ItemClass: "/Game/Pioneer/Items/ChamberStations/ResourceGenerator_05/BP_Item_ResourceGenerator_05.BP_Item_ResourceGenerator_05_C",
        ItemActorClass: null,
        CanDrop: false,
        ItemCategory: 16,
        Purpose: null,
        Weight: null,
        MaxStackCount: null,
        DevelopmentAvailability: 2,
        Tags: ["Online.Release.Base", "Outpost.ItemType.Furniture.Floor", "Outpost.ItemSize.X.50", "Outpost.ItemSize.Y.50"],
        InventoryItemTypeTags: null);

    /// <summary>Smelter 01 (<c>DA_Item_Smelter_01</c>).</summary>
    public static ChamberStationBatchThreeEntry Smelter01 { get; } = new ChamberStationBatchThreeEntry(
        AssetKey: "Smelter_01",
        DataAssetPath: "/Game/Pioneer/Items/ChamberStations/Smelter_01/DA_Item_Smelter_01",
        ItemClass: "/Game/Pioneer/Items/ChamberStations/Smelter_01/BP_Item_Smelter_01.BP_Item_Smelter_01_C",
        ItemActorClass: null,
        CanDrop: false,
        ItemCategory: 16,
        Purpose: null,
        Weight: null,
        MaxStackCount: null,
        DevelopmentAvailability: 2,
        Tags: ["Online.Item.ChamberStation", "Online.Release.Base", "Outpost.ItemType.Workbench"],
        InventoryItemTypeTags: null);

    /// <summary>Weapon Bench 01 (<c>DA_Item_WeaponBench_01</c>).</summary>
    public static ChamberStationBatchThreeEntry WeaponBench01 { get; } = new ChamberStationBatchThreeEntry(
        AssetKey: "WeaponBench_01",
        DataAssetPath: "/Game/Pioneer/Items/ChamberStations/WeaponBench_01/DA_Item_WeaponBench_01",
        ItemClass: "/Game/Pioneer/Items/ChamberStations/WeaponBench_01/BP_Item_WeaponBench_01.BP_Item_WeaponBench_01_C",
        ItemActorClass: null,
        CanDrop: false,
        ItemCategory: 16,
        Purpose: null,
        Weight: null,
        MaxStackCount: null,
        DevelopmentAvailability: 2,
        Tags: ["Online.Item.ChamberStation", "Online.Release.Base", "Outpost.ItemType.Workbench"],
        InventoryItemTypeTags: null);

    /// <summary>Weapon Bench 02 (<c>DA_Item_WeaponBench_02</c>).</summary>
    public static ChamberStationBatchThreeEntry WeaponBench02 { get; } = new ChamberStationBatchThreeEntry(
        AssetKey: "WeaponBench_02",
        DataAssetPath: "/Game/Pioneer/Items/ChamberStations/WeaponBench_02/DA_Item_WeaponBench_02",
        ItemClass: "/Game/Pioneer/Items/ChamberStations/WeaponBench_02/BP_Item_WeaponBench_02.BP_Item_WeaponBench_02_C",
        ItemActorClass: null,
        CanDrop: false,
        ItemCategory: 16,
        Purpose: null,
        Weight: null,
        MaxStackCount: null,
        DevelopmentAvailability: 2,
        Tags: ["Online.Item.ChamberStation", "Online.Release.Base", "Outpost.ItemType.Workbench"],
        InventoryItemTypeTags: null);

    /// <summary>Weapon Bench 03 (<c>DA_Item_WeaponBench_03</c>).</summary>
    public static ChamberStationBatchThreeEntry WeaponBench03 { get; } = new ChamberStationBatchThreeEntry(
        AssetKey: "WeaponBench_03",
        DataAssetPath: "/Game/Pioneer/Items/ChamberStations/WeaponBench_03/DA_Item_WeaponBench_03",
        ItemClass: "/Game/Pioneer/Items/ChamberStations/WeaponBench_03/BP_Item_WeaponBench_03.BP_Item_WeaponBench_03_C",
        ItemActorClass: null,
        CanDrop: false,
        ItemCategory: 16,
        Purpose: null,
        Weight: null,
        MaxStackCount: null,
        DevelopmentAvailability: 2,
        Tags: ["Online.Item.ChamberStation", "Online.Release.Base", "Outpost.ItemType.Workbench"],
        InventoryItemTypeTags: null);

    /// <summary>Weapon Bench 04 (<c>DA_Item_ChamberStation_WeaponBench_04</c>).</summary>
    public static ChamberStationBatchThreeEntry WeaponBench04 { get; } = new ChamberStationBatchThreeEntry(
        AssetKey: "WeaponBench_04",
        DataAssetPath: "/Game/Pioneer/Items/ChamberStations/WeaponBench_04/DA_Item_ChamberStation_WeaponBench_04",
        ItemClass: "/Game/Pioneer/Items/ChamberStations/WeaponBench_04/BP_Item_ChamberStation_WeaponBench_04.BP_Item_ChamberStation_WeaponBench_04_C",
        ItemActorClass: null,
        CanDrop: false,
        ItemCategory: 16,
        Purpose: null,
        Weight: null,
        MaxStackCount: null,
        DevelopmentAvailability: 2,
        Tags: ["Online.Item.ChamberStation", "Outpost.ItemType.Workbench", "Online.Release.2.0"],
        InventoryItemTypeTags: null);

    /// <summary>All 12 chamber station items in this final batch.</summary>
    public static IReadOnlyList<ChamberStationBatchThreeEntry> All { get; } =
    [
        ResearchStation03,
        ResearchStation04,
        ResourceGenerator01,
        ResourceGenerator02,
        ResourceGenerator03,
        ResourceGenerator04,
        ResourceGenerator05,
        Smelter01,
        WeaponBench01,
        WeaponBench02,
        WeaponBench03,
        WeaponBench04
    ];
}
