using System.Collections.Immutable;

namespace Ares.Structs.Game.Inventory;

/// <summary>
/// Verified cooked properties for an extracted <c>DA_Item_Salvage_Quest_*</c> asset from
/// <c>next-batch-salvage-21.json</c>. Absent, null, and unresolved fields remain explicitly <c>null</c>.
/// </summary>
public sealed record SalvageBatchTwentyOneDefinition(
    string Name,
    string PackagePath,
    string ItemClass,
    string DefaultPickupMesh,
    double? Weight,
    string DialogueObjectTag,
    int ItemCategory,
    int Purpose,
    bool? CanDrop,
    int DevelopmentAvailability,
    ImmutableArray<string> InventoryItemTypeTags,
    ImmutableArray<string> Tags,
    int PickupEffectsImport,
    int DropEffectsImport,
    int PersistenceDataAssetImport,
    bool DataAssetReadComplete,
    string? TrailingUnverifiedPayload);

/// <summary>
/// Verified batch 21 Salvage quest item definitions extracted from cooked <c>next-batch-salvage-21.json</c>.
/// Absent, null, and unresolved fields remain explicitly <c>null</c>.
/// </summary>
public static class SalvageBatchTwentyOneCatalog
{
    private static readonly ImmutableArray<string> s_trinketInventoryTags =
        ["Inventory.ItemType.Misc.Trinket"];

    private static readonly ImmutableArray<string> s_releaseBaseQuestTags =
        ["Online.Release.Base", "Item.Flag.QuestSpecific"];

    private static readonly ImmutableArray<string> s_mementosTags =
        ["Online.Release.Base", "Item.Drop.Type.QuestItem", "Item.Flag.QuestSpecific"];

    private static readonly ImmutableArray<string> s_release17QuestTags =
        ["Online.Release.1.7", "Item.Flag.QuestSpecific"];

    private static readonly ImmutableArray<string> s_release20QuestTags =
        ["Online.Release.2.0", "Item.Flag.QuestSpecific"];

    /// <summary><c>DA_Item_Salvage_Quest_ESRAnalyzer</c>.</summary>
    public static SalvageBatchTwentyOneDefinition QuestEsrAnalyzer { get; } =
        new(
            Name: "Salvage_Quest_ESRAnalyzer",
            PackagePath: "/Game/Pioneer/Items/Salvage/Quest_ESRAnalyzer/DA_Item_Salvage_Quest_ESRAnalyzer",
            ItemClass: "/Game/Pioneer/Items/Salvage/Quest_ESRAnalyzer/BP_Item_Salvage_Quest_ESRAnalyzer.BP_Item_Salvage_Quest_ESRAnalyzer_C",
            DefaultPickupMesh: "/Game/Pioneer/Items/Salvage/Quest_ESRAnalyzer/SM_Rsr_ESRAnalyzer_01_A.SM_Rsr_ESRAnalyzer_01_A",
            Weight: null,
            DialogueObjectTag: "DialogueBucketParameter.Item.ESRAnalyzer",
            ItemCategory: 14,
            Purpose: 12,
            CanDrop: null,
            DevelopmentAvailability: 2,
            InventoryItemTypeTags: s_trinketInventoryTags,
            Tags: s_releaseBaseQuestTags,
            PickupEffectsImport: -5,
            DropEffectsImport: -4,
            PersistenceDataAssetImport: -13,
            DataAssetReadComplete: true,
            TrailingUnverifiedPayload: null);

    /// <summary><c>DA_Item_Salvage_Quest_EspressoMachineParts</c>.</summary>
    public static SalvageBatchTwentyOneDefinition QuestEspressoMachineParts { get; } =
        new(
            Name: "Salvage_Quest_EspressoMachineParts",
            PackagePath: "/Game/Pioneer/Items/Salvage/Quest_EspressoMachineParts/DA_Item_Salvage_Quest_EspressoMachineParts",
            ItemClass: "/Game/Pioneer/Items/Salvage/Quest_EspressoMachineParts/BP_Item_Salvage_Quest_EspressoMachineParts.BP_Item_Salvage_Quest_EspressoMachineParts_C",
            DefaultPickupMesh: "/Game/Pioneer/Items/Salvage/Quest_EspressoMachineParts/SM_CoffeeMachineParts_01_A.SM_CoffeeMachineParts_01_A",
            Weight: null,
            DialogueObjectTag: "DialogueBucketParameter.Item.EspressoMachineParts",
            ItemCategory: 14,
            Purpose: 12,
            CanDrop: null,
            DevelopmentAvailability: 2,
            InventoryItemTypeTags: s_trinketInventoryTags,
            Tags: s_releaseBaseQuestTags,
            PickupEffectsImport: -5,
            DropEffectsImport: -4,
            PersistenceDataAssetImport: -13,
            DataAssetReadComplete: true,
            TrailingUnverifiedPayload: null);

    /// <summary><c>DA_Item_Salvage_Quest_FirstWaveCamcorder</c>.</summary>
    public static SalvageBatchTwentyOneDefinition QuestFirstWaveCamcorder { get; } =
        new(
            Name: "Salvage_Quest_FirstWaveCamcorder",
            PackagePath: "/Game/Pioneer/Items/Salvage/Quest_FirstWaveCamcorder/DA_Item_Salvage_Quest_FirstWaveCamcorder",
            ItemClass: "/Game/Pioneer/Items/Salvage/Quest_FirstWaveCamcorder/BP_Item_Salvage_Quest_FirstWaveCamcorder.BP_Item_Salvage_Quest_FirstWaveCamcorder_C",
            DefaultPickupMesh: "/Game/Pioneer/Items/Salvage/Quest_FirstWaveCamcorder/SM_FirstWaveTape_01_A.SM_FirstWaveTape_01_A",
            Weight: null,
            DialogueObjectTag: "DialogueBucketParameter.Item.FirstWaveTape",
            ItemCategory: 14,
            Purpose: 12,
            CanDrop: null,
            DevelopmentAvailability: 2,
            InventoryItemTypeTags: s_trinketInventoryTags,
            Tags: s_releaseBaseQuestTags,
            PickupEffectsImport: -5,
            DropEffectsImport: -4,
            PersistenceDataAssetImport: -13,
            DataAssetReadComplete: true,
            TrailingUnverifiedPayload: null);

    /// <summary><c>DA_Item_Salvage_Quest_FirstWaveCompass</c>.</summary>
    public static SalvageBatchTwentyOneDefinition QuestFirstWaveCompass { get; } =
        new(
            Name: "Salvage_Quest_FirstWaveCompass",
            PackagePath: "/Game/Pioneer/Items/Salvage/Quest_FirstWaveCompass/DA_Item_Salvage_Quest_FirstWaveCompass",
            ItemClass: "/Game/Pioneer/Items/Salvage/Quest_FirstWaveCompass/BP_Item_Salvage_Quest_FirstWaveCompass.BP_Item_Salvage_Quest_FirstWaveCompass_C",
            DefaultPickupMesh: "/Game/Pioneer/Items/Salvage/Quest_FirstWaveCompass/SM_Compass_01_A.SM_Compass_01_A",
            Weight: null,
            DialogueObjectTag: "DialogueBucketParameter.Item.FirstWaveCompass",
            ItemCategory: 14,
            Purpose: 12,
            CanDrop: null,
            DevelopmentAvailability: 2,
            InventoryItemTypeTags: s_trinketInventoryTags,
            Tags: s_releaseBaseQuestTags,
            PickupEffectsImport: -5,
            DropEffectsImport: -4,
            PersistenceDataAssetImport: -13,
            DataAssetReadComplete: true,
            TrailingUnverifiedPayload: null);

    /// <summary><c>DA_Item_Salvage_Quest_FirstWaveRations</c>.</summary>
    public static SalvageBatchTwentyOneDefinition QuestFirstWaveRations { get; } =
        new(
            Name: "Salvage_Quest_FirstWaveRations",
            PackagePath: "/Game/Pioneer/Items/Salvage/Quest_FirstWaveRations/DA_Item_Salvage_Quest_FirstWaveRations",
            ItemClass: "/Game/Pioneer/Items/Salvage/Quest_FirstWaveRations/BP_Item_Salvage_Quest_FirstWaveRations.BP_Item_Salvage_Quest_FirstWaveRations_C",
            DefaultPickupMesh: "/Game/Pioneer/Items/Salvage/Quest_FirstWaveRations/SM_Fieldration_01_A.SM_Fieldration_01_A",
            Weight: null,
            DialogueObjectTag: "DialogueBucketParameter.Item.FirstWaveRations",
            ItemCategory: 14,
            Purpose: 12,
            CanDrop: null,
            DevelopmentAvailability: 2,
            InventoryItemTypeTags: s_trinketInventoryTags,
            Tags: s_releaseBaseQuestTags,
            PickupEffectsImport: -5,
            DropEffectsImport: -4,
            PersistenceDataAssetImport: -13,
            DataAssetReadComplete: true,
            TrailingUnverifiedPayload: null);

    /// <summary><c>DA_Item_Salvage_Quest_LiDARScanner</c>.</summary>
    public static SalvageBatchTwentyOneDefinition QuestLiDarScanner { get; } =
        new(
            Name: "Salvage_Quest_LiDARScanner",
            PackagePath: "/Game/Pioneer/Items/Salvage/Quest_LiDARScanner/DA_Item_Salvage_Quest_LiDARScanner",
            ItemClass: "/Game/Pioneer/Items/Salvage/Quest_LiDARScanner/BP_Item_Salvage_Quest_LiDARScanner.BP_Item_Salvage_Quest_LiDARScanner_C",
            DefaultPickupMesh: "/Game/Pioneer/Items/Salvage/Quest_LiDARScanner/SM_Lidarscanner_01_A.SM_Lidarscanner_01_A",
            Weight: null,
            DialogueObjectTag: "DialogueBucketParameter.Item.LiDARScanner",
            ItemCategory: 14,
            Purpose: 12,
            CanDrop: null,
            DevelopmentAvailability: 2,
            InventoryItemTypeTags: s_trinketInventoryTags,
            Tags: s_releaseBaseQuestTags,
            PickupEffectsImport: -5,
            DropEffectsImport: -4,
            PersistenceDataAssetImport: -13,
            DataAssetReadComplete: true,
            TrailingUnverifiedPayload: null);

    /// <summary><c>DA_Item_Salvage_Quest_LibraryBook</c>.</summary>
    public static SalvageBatchTwentyOneDefinition QuestLibraryBook { get; } =
        new(
            Name: "Salvage_Quest_LibraryBook",
            PackagePath: "/Game/Pioneer/Items/Salvage/Quest_LibraryBook/DA_Item_Salvage_Quest_LibraryBook",
            ItemClass: "/Game/Pioneer/Items/Salvage/Quest_LibraryBook/BP_Item_Salvage_Quest_LibraryBook.BP_Item_Salvage_Quest_LibraryBook_C",
            DefaultPickupMesh: "/Game/Pioneer/Items/Salvage/Quest_LibraryBook/SM_LibraryBook_01_A.SM_LibraryBook_01_A",
            Weight: null,
            DialogueObjectTag: "DialogueBucketParameter.Item.Book",
            ItemCategory: 14,
            Purpose: 12,
            CanDrop: null,
            DevelopmentAvailability: 2,
            InventoryItemTypeTags: s_trinketInventoryTags,
            Tags: s_releaseBaseQuestTags,
            PickupEffectsImport: -5,
            DropEffectsImport: -4,
            PersistenceDataAssetImport: -13,
            DataAssetReadComplete: true,
            TrailingUnverifiedPayload: null);

    /// <summary><c>DA_Item_Salvage_Quest_Mementos</c>.</summary>
    public static SalvageBatchTwentyOneDefinition QuestMementos { get; } =
        new(
            Name: "Salvage_Quest_Mementos",
            PackagePath: "/Game/Pioneer/Items/Salvage/Quest_Mementos/DA_Item_Salvage_Quest_Mementos",
            ItemClass: "/Game/Pioneer/Items/Salvage/Quest_Mementos/BP_Item_Salvage_Quest_Mementos.BP_Item_Salvage_Quest_Mementos_C",
            DefaultPickupMesh: "/Game/Pioneer/Items/Salvage/Quest_Mementos/SM_Mementos_01_A.SM_Mementos_01_A",
            Weight: null,
            DialogueObjectTag: "DialogueBucketParameter.Item.MajorAivasMementos",
            ItemCategory: 14,
            Purpose: 12,
            CanDrop: null,
            DevelopmentAvailability: 2,
            InventoryItemTypeTags: s_trinketInventoryTags,
            Tags: s_mementosTags,
            PickupEffectsImport: -5,
            DropEffectsImport: -4,
            PersistenceDataAssetImport: -13,
            DataAssetReadComplete: true,
            TrailingUnverifiedPayload: null);

    /// <summary><c>DA_Item_Salvage_Quest_Moisture_Probe</c>.</summary>
    public static SalvageBatchTwentyOneDefinition QuestMoistureProbe { get; } =
        new(
            Name: "Salvage_Quest_Moisture_Probe",
            PackagePath: "/Game/Pioneer/Items/Salvage/Quest_Moisture_Probe/DA_Item_Salvage_Quest_Moisture_Probe",
            ItemClass: "/Game/Pioneer/Items/Salvage/Quest_Moisture_Probe/BP_Item_Salvage_Quest_Moisture_Probe.BP_Item_Salvage_Quest_Moisture_Probe_C",
            DefaultPickupMesh: "/Game/Pioneer/Items/Salvage/Quest_Moisture_Probe/SM_MoistureProbe_01_A.SM_MoistureProbe_01_A",
            Weight: 0.5,
            DialogueObjectTag: "DialogueBucketParameter.Item.MoistureMeter",
            ItemCategory: 14,
            Purpose: 12,
            CanDrop: null,
            DevelopmentAvailability: 2,
            InventoryItemTypeTags: s_trinketInventoryTags,
            Tags: s_release17QuestTags,
            PickupEffectsImport: -5,
            DropEffectsImport: -4,
            PersistenceDataAssetImport: -13,
            DataAssetReadComplete: true,
            TrailingUnverifiedPayload: null);

    /// <summary><c>DA_Item_Salvage_Quest_NomadTechItem</c>.</summary>
    public static SalvageBatchTwentyOneDefinition QuestNomadTechItem { get; } =
        new(
            Name: "Salvage_Quest_NomadTechItem",
            PackagePath: "/Game/Pioneer/Items/Salvage/Quest_NomadTechItem/DA_Item_Salvage_Quest_NomadTechItem",
            ItemClass: "/Game/Pioneer/Items/Salvage/Quest_NomadTechItem/BP_Item_Salvage_Quest_NomadTechItem.BP_Item_Salvage_Quest_NomadTechItem_C",
            DefaultPickupMesh: "/Game/Pioneer/Items/Shared/SM_DefaultItemMesh.SM_DefaultItemMesh",
            Weight: 0.5,
            DialogueObjectTag: "DialogueBucketParameter.Item.NomadTechItem",
            ItemCategory: 14,
            Purpose: 12,
            CanDrop: false,
            DevelopmentAvailability: 2,
            InventoryItemTypeTags: s_trinketInventoryTags,
            Tags: s_release20QuestTags,
            PickupEffectsImport: -5,
            DropEffectsImport: -4,
            PersistenceDataAssetImport: -13,
            DataAssetReadComplete: true,
            TrailingUnverifiedPayload: null);

    /// <summary>All ten verified Salvage quest item definitions in batch 21.</summary>
    public static ImmutableArray<SalvageBatchTwentyOneDefinition> All { get; } =
    [
        QuestEsrAnalyzer,
        QuestEspressoMachineParts,
        QuestFirstWaveCamcorder,
        QuestFirstWaveCompass,
        QuestFirstWaveRations,
        QuestLiDarScanner,
        QuestLibraryBook,
        QuestMementos,
        QuestMoistureProbe,
        QuestNomadTechItem,
    ];
}
