using System.Collections.Immutable;

namespace Ares.Structs.Game.Inventory;

/// <summary>
/// Verified cooked properties for an extracted <c>DA_Item_*</c> ChamberStation asset from
/// <c>next-batch-chamber-stations-1.json</c>. Absent, null, and unresolved fields remain explicitly <c>null</c>.
/// </summary>
/// <param name="Name">Short technical station name (for example <c>ArmorBench_01</c>).</param>
/// <param name="PackagePath">Unreal package path of the <c>DA_Item_*</c> asset.</param>
/// <param name="ItemClass">Soft class path of <c>ItemClass</c>.</param>
/// <param name="Weight">Serialized <c>Weight</c>, or <c>null</c> when absent.</param>
/// <param name="ItemCategory">Serialized <c>ItemCategory</c> enum value.</param>
/// <param name="Purpose">Serialized <c>Purpose</c> enum value, or <c>null</c> when absent.</param>
/// <param name="DevelopmentAvailability">Serialized <c>DevelopmentAvailability</c> enum value.</param>
/// <param name="CanDrop">Serialized <c>CanDrop</c>.</param>
/// <param name="DialogueObjectTag">Serialized <c>DialogueObjectTag.TagName</c>, or <c>null</c> when absent.</param>
/// <param name="InventoryItemTypeTags">Serialized <c>InventoryItemTypeTags</c> gameplay tags, or <c>null</c> when absent.</param>
/// <param name="Tags">Serialized <c>Tags</c> gameplay tags.</param>
/// <param name="QuestTags">Serialized <c>QuestTags</c> gameplay tags.</param>
/// <param name="PersistenceDataAssetImport">Raw import index of <c>PersistenceDataAsset</c>.</param>
/// <param name="DataAssetReadComplete">Whether the <c>ItemDataAsset</c> export decoded completely.</param>
/// <param name="TrailingUnverifiedPayload">Explicit placeholder for undecoded fields; always <c>null</c>.</param>
public sealed record ExtractedChamberStationDefinition(
    string Name,
    string PackagePath,
    string ItemClass,
    double? Weight,
    int ItemCategory,
    int? Purpose,
    int DevelopmentAvailability,
    bool CanDrop,
    string? DialogueObjectTag,
    ImmutableArray<string>? InventoryItemTypeTags,
    ImmutableArray<string> Tags,
    ImmutableArray<string> QuestTags,
    int PersistenceDataAssetImport,
    bool DataAssetReadComplete,
    string? TrailingUnverifiedPayload);

/// <summary>
/// Verified batch 1 ChamberStation item definitions extracted from cooked <c>next-batch-chamber-stations-1.json</c>.
/// Absent, null, and unresolved fields remain explicitly <c>null</c>.
/// </summary>
public static class ExtractedChamberStationsBatch1
{
    private static readonly ImmutableArray<string> s_sharedTags =
    [
        "Online.Item.ChamberStation",
        "Online.Release.Base",
        "Outpost.ItemType.Workbench",
    ];

    private static readonly ImmutableArray<string> s_armorBenchQuestTags =
        ["Quest.Groups.ChamberStations.ArmorBench"];

    private static readonly ImmutableArray<string> s_assemblyStationQuestTags =
        ["Quest.Groups.ChamberStations.AssemblyStation"];

    private static readonly ImmutableArray<string> s_explosiveBenchQuestTags =
        ["Quest.Groups.ChamberStations.ExplosiveBench"];

    /// <summary>Armor Bench tier 1 — <c>DA_Item_ArmorBench_01</c>.</summary>
    public static ExtractedChamberStationDefinition ArmorBench01 { get; } =
        new ExtractedChamberStationDefinition(
            Name: "ArmorBench_01",
            PackagePath: "/Game/Pioneer/Items/ChamberStations/ArmorBench_01/DA_Item_ArmorBench_01",
            ItemClass: "/Game/Pioneer/Items/ChamberStations/ArmorBench_01/BP_Item_ArmorBench_01.BP_Item_ArmorBench_01_C",
            Weight: null,
            ItemCategory: 16,
            Purpose: null,
            DevelopmentAvailability: 2,
            CanDrop: false,
            DialogueObjectTag: null,
            InventoryItemTypeTags: null,
            Tags: s_sharedTags,
            QuestTags: s_armorBenchQuestTags,
            PersistenceDataAssetImport: -7,
            DataAssetReadComplete: true,
            TrailingUnverifiedPayload: null);

    /// <summary>Armor Bench tier 2 — <c>DA_Item_ChamberStation_ArmorBench_02</c>.</summary>
    public static ExtractedChamberStationDefinition ArmorBench02 { get; } =
        new ExtractedChamberStationDefinition(
            Name: "ArmorBench_02",
            PackagePath: "/Game/Pioneer/Items/ChamberStations/ArmorBench_02/DA_Item_ChamberStation_ArmorBench_02",
            ItemClass: "/Game/Pioneer/Items/ChamberStations/ArmorBench_02/BP_Item_ChamberStation_ArmorBench_02.BP_Item_ChamberStation_ArmorBench_02_C",
            Weight: null,
            ItemCategory: 16,
            Purpose: null,
            DevelopmentAvailability: 2,
            CanDrop: false,
            DialogueObjectTag: null,
            InventoryItemTypeTags: null,
            Tags: s_sharedTags,
            QuestTags: s_armorBenchQuestTags,
            PersistenceDataAssetImport: -7,
            DataAssetReadComplete: true,
            TrailingUnverifiedPayload: null);

    /// <summary>Armor Bench tier 3 — <c>DA_Item_ChamberStation_ArmorBench_03</c>.</summary>
    public static ExtractedChamberStationDefinition ArmorBench03 { get; } =
        new ExtractedChamberStationDefinition(
            Name: "ArmorBench_03",
            PackagePath: "/Game/Pioneer/Items/ChamberStations/ArmorBench_03/DA_Item_ChamberStation_ArmorBench_03",
            ItemClass: "/Game/Pioneer/Items/ChamberStations/ArmorBench_03/BP_Item_ChamberStation_ArmorBench_03.BP_Item_ChamberStation_ArmorBench_03_C",
            Weight: null,
            ItemCategory: 16,
            Purpose: null,
            DevelopmentAvailability: 2,
            CanDrop: false,
            DialogueObjectTag: null,
            InventoryItemTypeTags: null,
            Tags: s_sharedTags,
            QuestTags: s_armorBenchQuestTags,
            PersistenceDataAssetImport: -7,
            DataAssetReadComplete: true,
            TrailingUnverifiedPayload: null);

    /// <summary>Assembly Station tier 1 — <c>DA_Item_AssemblyStation_01</c>.</summary>
    public static ExtractedChamberStationDefinition AssemblyStation01 { get; } =
        new ExtractedChamberStationDefinition(
            Name: "AssemblyStation_01",
            PackagePath: "/Game/Pioneer/Items/ChamberStations/AssemblyStation_01/DA_Item_AssemblyStation_01",
            ItemClass: "/Game/Pioneer/Items/ChamberStations/AssemblyStation_01/BP_Item_AssemblyStation_01.BP_Item_AssemblyStation_01_C",
            Weight: null,
            ItemCategory: 16,
            Purpose: null,
            DevelopmentAvailability: 2,
            CanDrop: false,
            DialogueObjectTag: null,
            InventoryItemTypeTags: null,
            Tags: s_sharedTags,
            QuestTags: s_assemblyStationQuestTags,
            PersistenceDataAssetImport: -7,
            DataAssetReadComplete: true,
            TrailingUnverifiedPayload: null);

    /// <summary>Assembly Station tier 2 — <c>DA_Item_ChamberStation_AssemblyStation_02</c>.</summary>
    public static ExtractedChamberStationDefinition AssemblyStation02 { get; } =
        new ExtractedChamberStationDefinition(
            Name: "AssemblyStation_02",
            PackagePath: "/Game/Pioneer/Items/ChamberStations/AssemblyStation_02/DA_Item_ChamberStation_AssemblyStation_02",
            ItemClass: "/Game/Pioneer/Items/ChamberStations/AssemblyStation_02/BP_Item_ChamberStation_AssemblyStation_02.BP_Item_ChamberStation_AssemblyStation_02_C",
            Weight: null,
            ItemCategory: 16,
            Purpose: null,
            DevelopmentAvailability: 2,
            CanDrop: false,
            DialogueObjectTag: null,
            InventoryItemTypeTags: null,
            Tags: s_sharedTags,
            QuestTags: s_assemblyStationQuestTags,
            PersistenceDataAssetImport: -7,
            DataAssetReadComplete: true,
            TrailingUnverifiedPayload: null);

    /// <summary>Assembly Station tier 3 — <c>DA_Item_ChamberStation_AssemblyStation_03</c>.</summary>
    public static ExtractedChamberStationDefinition AssemblyStation03 { get; } =
        new ExtractedChamberStationDefinition(
            Name: "AssemblyStation_03",
            PackagePath: "/Game/Pioneer/Items/ChamberStations/AssemblyStation_03/DA_Item_ChamberStation_AssemblyStation_03",
            ItemClass: "/Game/Pioneer/Items/ChamberStations/AssemblyStation_03/BP_Item_ChamberStation_AssemblyStation_03.BP_Item_ChamberStation_AssemblyStation_03_C",
            Weight: null,
            ItemCategory: 16,
            Purpose: null,
            DevelopmentAvailability: 2,
            CanDrop: false,
            DialogueObjectTag: null,
            InventoryItemTypeTags: null,
            Tags: s_sharedTags,
            QuestTags: s_assemblyStationQuestTags,
            PersistenceDataAssetImport: -7,
            DataAssetReadComplete: true,
            TrailingUnverifiedPayload: null);

    /// <summary>Explosive Bench tier 1 — <c>DA_Item_ExplosiveBench_01</c>.</summary>
    public static ExtractedChamberStationDefinition ExplosiveBench01 { get; } =
        new ExtractedChamberStationDefinition(
            Name: "ExplosiveBench_01",
            PackagePath: "/Game/Pioneer/Items/ChamberStations/ExplosiveBench_01/DA_Item_ExplosiveBench_01",
            ItemClass: "/Game/Pioneer/Items/ChamberStations/ExplosiveBench_01/BP_Item_ExplosiveBench_01.BP_Item_ExplosiveBench_01_C",
            Weight: null,
            ItemCategory: 16,
            Purpose: null,
            DevelopmentAvailability: 2,
            CanDrop: false,
            DialogueObjectTag: null,
            InventoryItemTypeTags: null,
            Tags: s_sharedTags,
            QuestTags: s_explosiveBenchQuestTags,
            PersistenceDataAssetImport: -7,
            DataAssetReadComplete: true,
            TrailingUnverifiedPayload: null);

    /// <summary>Explosive Bench tier 2 — <c>DA_Item_ChamberStation_ExplosiveBench_02</c>.</summary>
    public static ExtractedChamberStationDefinition ExplosiveBench02 { get; } =
        new ExtractedChamberStationDefinition(
            Name: "ExplosiveBench_02",
            PackagePath: "/Game/Pioneer/Items/ChamberStations/ExplosiveBench_02/DA_Item_ChamberStation_ExplosiveBench_02",
            ItemClass: "/Game/Pioneer/Items/ChamberStations/ExplosiveBench_02/BP_Item_ChamberStation_ExplosiveBench_02.BP_Item_ChamberStation_ExplosiveBench_02_C",
            Weight: null,
            ItemCategory: 16,
            Purpose: null,
            DevelopmentAvailability: 2,
            CanDrop: false,
            DialogueObjectTag: null,
            InventoryItemTypeTags: null,
            Tags: s_sharedTags,
            QuestTags: s_explosiveBenchQuestTags,
            PersistenceDataAssetImport: -7,
            DataAssetReadComplete: true,
            TrailingUnverifiedPayload: null);

    /// <summary>Explosive Bench tier 3 — <c>DA_Item_ChamberStation_ExplosiveBench_03</c>.</summary>
    public static ExtractedChamberStationDefinition ExplosiveBench03 { get; } =
        new ExtractedChamberStationDefinition(
            Name: "ExplosiveBench_03",
            PackagePath: "/Game/Pioneer/Items/ChamberStations/ExplosiveBench_03/DA_Item_ChamberStation_ExplosiveBench_03",
            ItemClass: "/Game/Pioneer/Items/ChamberStations/ExplosiveBench_03/BP_Item_ChamberStation_ExplosiveBench_03.BP_Item_ChamberStation_ExplosiveBench_03_C",
            Weight: null,
            ItemCategory: 16,
            Purpose: null,
            DevelopmentAvailability: 2,
            CanDrop: false,
            DialogueObjectTag: null,
            InventoryItemTypeTags: null,
            Tags: s_sharedTags,
            QuestTags: s_explosiveBenchQuestTags,
            PersistenceDataAssetImport: -7,
            DataAssetReadComplete: true,
            TrailingUnverifiedPayload: null);

    /// <summary>Utility Bench tier 1 — <c>DA_Item_ItemBench_01</c>.</summary>
    public static ExtractedChamberStationDefinition ItemBench01 { get; } =
        new ExtractedChamberStationDefinition(
            Name: "ItemBench_01",
            PackagePath: "/Game/Pioneer/Items/ChamberStations/ItemBench_01/DA_Item_ItemBench_01",
            ItemClass: "/Game/Pioneer/Items/ChamberStations/ItemBench_01/BP_Item_ItemBench_01.BP_Item_ItemBench_01_C",
            Weight: null,
            ItemCategory: 16,
            Purpose: null,
            DevelopmentAvailability: 2,
            CanDrop: false,
            DialogueObjectTag: null,
            InventoryItemTypeTags: null,
            Tags: s_sharedTags,
            QuestTags: ["Quest.Groups.ChamberStations.UtilityBench"],
            PersistenceDataAssetImport: -7,
            DataAssetReadComplete: true,
            TrailingUnverifiedPayload: null);

    /// <summary>All ten extracted ChamberStation definitions from <c>next-batch-chamber-stations-1.json</c>.</summary>
    public static ImmutableArray<ExtractedChamberStationDefinition> All { get; } =
    [
        ArmorBench01,
        ArmorBench02,
        ArmorBench03,
        AssemblyStation01,
        AssemblyStation02,
        AssemblyStation03,
        ExplosiveBench01,
        ExplosiveBench02,
        ExplosiveBench03,
        ItemBench01,
    ];
}
