using System.Collections.Immutable;

namespace Ares.Structs.Game.Inventory;

/// <summary>
/// Verified cooked properties for an extracted <c>DA_Item_*</c> ChamberStation asset from
/// <c>next-batch-chamber-stations-2.json</c>. Absent, null, and unresolved fields remain explicitly <c>null</c>.
/// </summary>
/// <param name="Name">Short technical station name (for example <c>ItemBench_02</c>).</param>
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
/// <param name="QuestTags">Serialized <c>QuestTags</c> gameplay tags, or <c>null</c> when absent.</param>
/// <param name="PersistenceDataAssetImport">Raw import index of <c>PersistenceDataAsset</c>.</param>
/// <param name="DataAssetReadComplete">Whether the <c>ItemDataAsset</c> export decoded completely.</param>
/// <param name="TrailingUnverifiedPayload">Explicit placeholder for undecoded fields; always <c>null</c>.</param>
public sealed record ExtractedChamberStationBatch2Definition(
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
    ImmutableArray<string>? QuestTags,
    int PersistenceDataAssetImport,
    bool DataAssetReadComplete,
    string? TrailingUnverifiedPayload);

/// <summary>
/// Verified batch 2 ChamberStation item definitions extracted from cooked <c>next-batch-chamber-stations-2.json</c>.
/// Absent, null, and unresolved fields remain explicitly <c>null</c>.
/// </summary>
public static class ExtractedChamberStationsBatch2
{
    private static readonly ImmutableArray<string> s_baseReleaseTags =
    [
        "Online.Item.ChamberStation",
        "Online.Release.Base",
        "Outpost.ItemType.Workbench",
    ];

    private static readonly ImmutableArray<string> s_release20Tags =
    [
        "Online.Item.ChamberStation",
        "Outpost.ItemType.Workbench",
        "Online.Release.2.0",
    ];

    private static readonly ImmutableArray<string> s_utilityBenchQuestTags =
        ["Quest.Groups.ChamberStations.UtilityBench"];

    private static readonly ImmutableArray<string> s_medStationQuestTags =
        ["Quest.Groups.ChamberStations.MedStation"];

    private static readonly ImmutableArray<string> s_recycleStationQuestTags =
        ["Quest.Groups.ChamberStations.RecycleStation"];

    /// <summary>Utility Bench tier 2 — <c>DA_Item_ItemBench_02</c>.</summary>
    public static ExtractedChamberStationBatch2Definition ItemBench02 { get; } =
        new(
            Name: "ItemBench_02",
            PackagePath: "/Game/Pioneer/Items/ChamberStations/ItemBench_02/DA_Item_ItemBench_02",
            ItemClass: "/Game/Pioneer/Items/ChamberStations/ItemBench_02/BP_Item_ItemBench_02.BP_Item_ItemBench_02_C",
            Weight: null,
            ItemCategory: 16,
            Purpose: null,
            DevelopmentAvailability: 2,
            CanDrop: false,
            DialogueObjectTag: null,
            InventoryItemTypeTags: null,
            Tags: s_baseReleaseTags,
            QuestTags: s_utilityBenchQuestTags,
            PersistenceDataAssetImport: -7,
            DataAssetReadComplete: true,
            TrailingUnverifiedPayload: null);

    /// <summary>Utility Bench tier 3 — <c>DA_Item_ItemBench_03</c>.</summary>
    public static ExtractedChamberStationBatch2Definition ItemBench03 { get; } =
        new(
            Name: "ItemBench_03",
            PackagePath: "/Game/Pioneer/Items/ChamberStations/ItemBench_03/DA_Item_ItemBench_03",
            ItemClass: "/Game/Pioneer/Items/ChamberStations/ItemBench_03/BP_Item_ItemBench_03.BP_Item_ItemBench_03_C",
            Weight: null,
            ItemCategory: 16,
            Purpose: null,
            DevelopmentAvailability: 2,
            CanDrop: false,
            DialogueObjectTag: null,
            InventoryItemTypeTags: null,
            Tags: s_baseReleaseTags,
            QuestTags: s_utilityBenchQuestTags,
            PersistenceDataAssetImport: -7,
            DataAssetReadComplete: true,
            TrailingUnverifiedPayload: null);

    /// <summary>Medical Station tier 1 — <c>DA_Item_PotionStation_01</c>.</summary>
    public static ExtractedChamberStationBatch2Definition PotionStation01 { get; } =
        new(
            Name: "PotionStation_01",
            PackagePath: "/Game/Pioneer/Items/ChamberStations/PotionStation_01/DA_Item_PotionStation_01",
            ItemClass: "/Game/Pioneer/Items/ChamberStations/PotionStation_01/BP_Item_PotionStation_01.BP_Item_PotionStation_01_C",
            Weight: null,
            ItemCategory: 16,
            Purpose: null,
            DevelopmentAvailability: 2,
            CanDrop: false,
            DialogueObjectTag: null,
            InventoryItemTypeTags: null,
            Tags: s_baseReleaseTags,
            QuestTags: s_medStationQuestTags,
            PersistenceDataAssetImport: -7,
            DataAssetReadComplete: true,
            TrailingUnverifiedPayload: null);

    /// <summary>Medical Station tier 2 — <c>DA_Item_ChamberStation_PotionStation_02</c>.</summary>
    public static ExtractedChamberStationBatch2Definition PotionStation02 { get; } =
        new(
            Name: "PotionStation_02",
            PackagePath: "/Game/Pioneer/Items/ChamberStations/PotionStation_02/DA_Item_ChamberStation_PotionStation_02",
            ItemClass: "/Game/Pioneer/Items/ChamberStations/PotionStation_02/BP_Item_ChamberStation_PotionStation_02.BP_Item_ChamberStation_PotionStation_02_C",
            Weight: null,
            ItemCategory: 16,
            Purpose: null,
            DevelopmentAvailability: 2,
            CanDrop: false,
            DialogueObjectTag: null,
            InventoryItemTypeTags: null,
            Tags: s_baseReleaseTags,
            QuestTags: s_medStationQuestTags,
            PersistenceDataAssetImport: -7,
            DataAssetReadComplete: true,
            TrailingUnverifiedPayload: null);

    /// <summary>Medical Station tier 3 — <c>DA_Item_ChamberStation_PotionStation_03</c>.</summary>
    public static ExtractedChamberStationBatch2Definition PotionStation03 { get; } =
        new(
            Name: "PotionStation_03",
            PackagePath: "/Game/Pioneer/Items/ChamberStations/PotionStation_03/DA_Item_ChamberStation_PotionStation_03",
            ItemClass: "/Game/Pioneer/Items/ChamberStations/PotionStation_03/BP_Item_ChamberStation_PotionStation_03.BP_Item_ChamberStation_PotionStation_03_C",
            Weight: null,
            ItemCategory: 16,
            Purpose: null,
            DevelopmentAvailability: 2,
            CanDrop: false,
            DialogueObjectTag: null,
            InventoryItemTypeTags: null,
            Tags: s_baseReleaseTags,
            QuestTags: s_medStationQuestTags,
            PersistenceDataAssetImport: -7,
            DataAssetReadComplete: true,
            TrailingUnverifiedPayload: null);

    /// <summary>Recycle Station tier 1 — <c>DA_Item_RecycleStation_01</c>.</summary>
    public static ExtractedChamberStationBatch2Definition RecycleStation01 { get; } =
        new(
            Name: "RecycleStation_01",
            PackagePath: "/Game/Pioneer/Items/ChamberStations/RecycleStation_01/DA_Item_RecycleStation_01",
            ItemClass: "/Game/Pioneer/Items/ChamberStations/RecycleStation_01/BP_Item_RecycleStation_01.BP_Item_RecycleStation_01_C",
            Weight: null,
            ItemCategory: 16,
            Purpose: null,
            DevelopmentAvailability: 2,
            CanDrop: false,
            DialogueObjectTag: null,
            InventoryItemTypeTags: null,
            Tags: s_baseReleaseTags,
            QuestTags: s_recycleStationQuestTags,
            PersistenceDataAssetImport: -7,
            DataAssetReadComplete: true,
            TrailingUnverifiedPayload: null);

    /// <summary>Recycle Station tier 2 — <c>DA_Item_ChamberStation_RecycleStation_02</c>.</summary>
    public static ExtractedChamberStationBatch2Definition RecycleStation02 { get; } =
        new(
            Name: "RecycleStation_02",
            PackagePath: "/Game/Pioneer/Items/ChamberStations/RecycleStation_02/DA_Item_ChamberStation_RecycleStation_02",
            ItemClass: "/Game/Pioneer/Items/ChamberStations/RecycleStation_02/BP_Item_ChamberStation_RecycleStation_02.BP_Item_ChamberStation_RecycleStation_02_C",
            Weight: null,
            ItemCategory: 16,
            Purpose: null,
            DevelopmentAvailability: 2,
            CanDrop: false,
            DialogueObjectTag: null,
            InventoryItemTypeTags: null,
            Tags: s_baseReleaseTags,
            QuestTags: s_recycleStationQuestTags,
            PersistenceDataAssetImport: -7,
            DataAssetReadComplete: true,
            TrailingUnverifiedPayload: null);

    /// <summary>Recycle Station tier 3 — <c>DA_Item_ChamberStation_RecycleStation_03</c>.</summary>
    public static ExtractedChamberStationBatch2Definition RecycleStation03 { get; } =
        new(
            Name: "RecycleStation_03",
            PackagePath: "/Game/Pioneer/Items/ChamberStations/RecycleStation_03/DA_Item_ChamberStation_RecycleStation_03",
            ItemClass: "/Game/Pioneer/Items/ChamberStations/RecycleStation_03/BP_Item_ChamberStation_RecycleStation_03.BP_Item_ChamberStation_RecycleStation_03_C",
            Weight: null,
            ItemCategory: 16,
            Purpose: null,
            DevelopmentAvailability: 2,
            CanDrop: false,
            DialogueObjectTag: null,
            InventoryItemTypeTags: null,
            Tags: s_baseReleaseTags,
            QuestTags: s_recycleStationQuestTags,
            PersistenceDataAssetImport: -7,
            DataAssetReadComplete: true,
            TrailingUnverifiedPayload: null);

    /// <summary>Research Station tier 1 — <c>DA_Item_ChamberStation_ResearchStation_01</c>.</summary>
    public static ExtractedChamberStationBatch2Definition ResearchStation01 { get; } =
        new(
            Name: "ResearchStation_01",
            PackagePath: "/Game/Pioneer/Items/ChamberStations/ResearchStation_01/DA_Item_ChamberStation_ResearchStation_01",
            ItemClass: "/Game/Pioneer/Items/ChamberStations/ResearchStation_01/BP_Item_ChamberStation_ResearchStation_01.BP_Item_ChamberStation_ResearchStation_01_C",
            Weight: null,
            ItemCategory: 16,
            Purpose: null,
            DevelopmentAvailability: 2,
            CanDrop: false,
            DialogueObjectTag: null,
            InventoryItemTypeTags: null,
            Tags: s_release20Tags,
            QuestTags: null,
            PersistenceDataAssetImport: -7,
            DataAssetReadComplete: true,
            TrailingUnverifiedPayload: null);

    /// <summary>Research Station tier 2 — <c>DA_Item_ChamberStation_ResearchStation_02</c>.</summary>
    public static ExtractedChamberStationBatch2Definition ResearchStation02 { get; } =
        new(
            Name: "ResearchStation_02",
            PackagePath: "/Game/Pioneer/Items/ChamberStations/ResearchStation_02/DA_Item_ChamberStation_ResearchStation_02",
            ItemClass: "/Game/Pioneer/Items/ChamberStations/ResearchStation_02/BP_Item_ChamberStation_ResearchStation_02.BP_Item_ChamberStation_ResearchStation_02_C",
            Weight: null,
            ItemCategory: 16,
            Purpose: null,
            DevelopmentAvailability: 2,
            CanDrop: false,
            DialogueObjectTag: null,
            InventoryItemTypeTags: null,
            Tags: s_release20Tags,
            QuestTags: null,
            PersistenceDataAssetImport: -7,
            DataAssetReadComplete: true,
            TrailingUnverifiedPayload: null);

    /// <summary>All ten extracted ChamberStation definitions from <c>next-batch-chamber-stations-2.json</c>.</summary>
    public static ImmutableArray<ExtractedChamberStationBatch2Definition> All { get; } =
    [
        ItemBench02,
        ItemBench03,
        PotionStation01,
        PotionStation02,
        PotionStation03,
        RecycleStation01,
        RecycleStation02,
        RecycleStation03,
        ResearchStation01,
        ResearchStation02,
    ];
}
