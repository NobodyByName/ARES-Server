using System.Collections.Immutable;

namespace Ares.Structs.Game.Inventory;

/// <summary>Static loot socket placement entry extracted from a salvage item's <c>StaticLootPlacement</c> array.</summary>
/// <param name="SocketTag">Primary socket tag (<c>SocketTag.TagName</c>).</param>
/// <param name="ExcludeTags">Excluded socket tags (<c>ExcludeTags</c>).</param>
public sealed record SalvageBatchTwentyLootPlacement(
    string SocketTag,
    ImmutableArray<string> ExcludeTags);

/// <summary>
/// Verified cooked properties for an extracted <c>DA_Item_Salvage_*</c> item data asset in batch 20.
/// Absent fields and unresolved import asset paths remain explicitly <see langword="null"/>.
/// </summary>
public sealed record SalvageBatchTwentyEntry(
    string AssetName,
    string DataAssetPackage,
    string ItemClass,
    string DefaultPickupMesh,
    string? DialogueObjectTag,
    double? Weight,
    int? Value,
    int ItemCategory,
    int Purpose,
    int DevelopmentAvailability,
    int? MaxStackCount,
    int? BaseQualityLevel,
    int SerialSize,
    ImmutableArray<string>? DropTags,
    ImmutableArray<string>? StaticLootAvoidGroups,
    ImmutableArray<SalvageBatchTwentyLootPlacement>? StaticLootPlacement,
    ImmutableArray<string> Tags,
    ImmutableArray<string> InventoryItemTypeTags,
    int PickupEffectsImportIndex,
    int DropEffectsImportIndex,
    int PersistenceDataAssetImportIndex,
    bool? CanDrop,
    string? PickupEffectsPath,
    string? DropEffectsPath,
    string? PersistenceDataAssetPath);

/// <summary>
/// Verified batch 20 catalog of 10 extracted <c>DA_Item_Salvage_*</c> assets from
/// <c>next-batch-salvage-20.json</c> (Arc Raiders 2.3.0, UE 5.7.4, CL1438640).
/// </summary>
public static class SalvageBatchTwentyCatalog
{
    private static readonly ImmutableArray<string> s_miscTypeTags = ["Inventory.ItemType.Misc"];
    private static readonly ImmutableArray<string> s_trinketTypeTags = ["Inventory.ItemType.Misc.Trinket"];
    private static readonly ImmutableArray<string> s_releaseBaseTags = ["Online.Release.Base"];
    private static readonly ImmutableArray<string> s_release20Tags = ["Online.Release.2.0"];
    private static readonly ImmutableArray<string> s_releaseBaseQuestTags = ["Online.Release.Base", "Item.Flag.QuestSpecific"];
    private static readonly ImmutableArray<string> s_release20QuestTags = ["Online.Release.2.0", "Item.Flag.QuestSpecific"];

    /// <summary><c>DA_Item_Salvage_PowerRod</c>.</summary>
    public static SalvageBatchTwentyEntry PowerRod { get; } = new(
        AssetName: "DA_Item_Salvage_PowerRod",
        DataAssetPackage: "/Game/Pioneer/Items/Salvage/PowerRod/DA_Item_Salvage_PowerRod",
        ItemClass: "/Game/Pioneer/Items/Salvage/PowerRod/BP_Item_Salvage_PowerRod.BP_Item_Salvage_PowerRod_C",
        DefaultPickupMesh: "/Game/Pioneer/Items/Salvage/PowerRod/SM_PowerRod_01_A.SM_PowerRod_01_A",
        DialogueObjectTag: "DialogueBucketParameter.Item.PowerRod",
        Weight: 2,
        Value: null,
        ItemCategory: 14,
        Purpose: 12,
        DevelopmentAvailability: 2,
        MaxStackCount: 3,
        BaseQualityLevel: null,
        SerialSize: 266,
        DropTags: ["Item.Drop.Category.Area.Exodus", "Item.Drop.Type.Salvage.Material.Epic"],
        StaticLootAvoidGroups: null,
        StaticLootPlacement:
        [
            new SalvageBatchTwentyLootPlacement(
                "Socket.LootContainer.Tech",
                [
                    "Socket.LootContainer.Tech.Computer01.Screen",
                    "Socket.LootContainer.Tech.Computer02.Screen",
                    "Socket.LootContainer.Tech.Computer03.Panel",
                    "Socket.LootContainer.Tech.InformationTerminal",
                    "Socket.LootContainer.Tech.TapeDrive01.Lid",
                    "Socket.LootContainer.Tech.TapeDrive02.PanelSmall",
                    "Socket.LootContainer.Tech.TapeDrive04.PanelSmall",
                ]),
            new SalvageBatchTwentyLootPlacement("Socket.Loot.Console", []),
            new SalvageBatchTwentyLootPlacement("Socket.LootContainer.Exodus", []),
            new SalvageBatchTwentyLootPlacement("Socket.LootContainer.Industrial.Wrh.ShippingCon.Drawer", []),
        ],
        Tags: s_releaseBaseTags,
        InventoryItemTypeTags: s_miscTypeTags,
        PickupEffectsImportIndex: -5,
        DropEffectsImportIndex: -4,
        PersistenceDataAssetImportIndex: -13,
        CanDrop: false,
        PickupEffectsPath: null,
        DropEffectsPath: null,
        PersistenceDataAssetPath: null);

    /// <summary><c>DA_Item_Salvage_Processor</c>.</summary>
    public static SalvageBatchTwentyEntry Processor { get; } = new(
        AssetName: "DA_Item_Salvage_Processor",
        DataAssetPackage: "/Game/Pioneer/Items/Salvage/Processor/DA_Item_Salvage_Processor",
        ItemClass: "/Game/Pioneer/Items/Salvage/Processor/BP_Item_Salvage_Processor.BP_Item_Salvage_Processor_C",
        DefaultPickupMesh: "/Game/Pioneer/Items/Salvage/Processor/SM_Processor_01_A.SM_Processor_01_A",
        DialogueObjectTag: "DialogueBucketParameter.Item.Processor",
        Weight: 0.2,
        Value: null,
        ItemCategory: 14,
        Purpose: 12,
        DevelopmentAvailability: 2,
        MaxStackCount: 5,
        BaseQualityLevel: null,
        SerialSize: 183,
        DropTags: ["Item.Drop.Category.Area.Technological", "Item.Drop.Type.Salvage.Material.Rare"],
        StaticLootAvoidGroups: null,
        StaticLootPlacement:
        [
            new SalvageBatchTwentyLootPlacement(
                "Socket.LootContainer.Tech",
                [
                    "Socket.LootContainer.Tech.TapeDrive02.PanelSmall",
                    "Socket.LootContainer.Tech.TapeDrive04.PanelSmall",
                    "Socket.LootContainer.Tech.TapeDrive01.Lid",
                ]),
        ],
        Tags: s_releaseBaseTags,
        InventoryItemTypeTags: s_miscTypeTags,
        PickupEffectsImportIndex: -5,
        DropEffectsImportIndex: -4,
        PersistenceDataAssetImportIndex: -13,
        CanDrop: null,
        PickupEffectsPath: null,
        DropEffectsPath: null,
        PersistenceDataAssetPath: null);

    /// <summary><c>DA_Item_Salvage_Projector_01</c>.</summary>
    public static SalvageBatchTwentyEntry Projector01 { get; } = new(
        AssetName: "DA_Item_Salvage_Projector_01",
        DataAssetPackage: "/Game/Pioneer/Items/Salvage/Projector_01/DA_Item_Salvage_Projector_01",
        ItemClass: "/Game/Pioneer/Items/Salvage/Projector_01/BP_Item_Salvage_Projector_01.BP_Item_Salvage_Projector_01_C",
        DefaultPickupMesh: "/Game/Pioneer/Items/Salvage/Projector_01/SM_Projector_01_A.SM_Projector_01_A",
        DialogueObjectTag: "DialogueBucketParameter.Item.Projector",
        Weight: 2,
        Value: null,
        ItemCategory: 14,
        Purpose: 12,
        DevelopmentAvailability: 2,
        MaxStackCount: 3,
        BaseQualityLevel: null,
        SerialSize: 491,
        DropTags:
        [
            "Item.Drop.Category.Area.Residential",
            "Item.Drop.Type.Salvage.Recyclables",
            "Item.Drop.Tier.Mid",
        ],
        StaticLootAvoidGroups: ["Item.Drop.Type.Salvage.Recyclables"],
        StaticLootPlacement:
        [
            new SalvageBatchTwentyLootPlacement(
                "Socket.LootContainer.Residential",
                [
                    "Socket.LootContainer.Residential.CupboardKitchen",
                    "Socket.LootContainer.Residential.KitchenBench",
                    "Socket.LootContainer.Residential.Refrigerator_01",
                    "Socket.LootContainer.Residential.Suitcase",
                    "Socket.LootContainer.Residential.Wrh.Desk.DrawerSmall",
                ]),
            new SalvageBatchTwentyLootPlacement(
                "Socket.LootContainer.Commercial",
                [
                    "Socket.LootContainer.Commercial.CashRegister",
                    "Socket.LootContainer.Commercial.CupboardCafe",
                    "Socket.LootContainer.Commercial.Freezer",
                    "Socket.LootContainer.Commercial.Fridge",
                    "Socket.LootContainer.Commercial.Gvt.Trashbin",
                    "Socket.LootContainer.Commercial.InformationTerminal",
                    "Socket.LootContainer.Commercial.Shelf03",
                    "Socket.LootContainer.Commercial.StackingBox",
                ]),
            new SalvageBatchTwentyLootPlacement(
                "Socket.Loot",
                [
                    "Socket.Loot.Bus",
                    "Socket.Loot.Car01",
                    "Socket.Loot.Car02",
                    "Socket.Loot.Car03",
                    "Socket.Loot.CartSupplies",
                    "Socket.Loot.Chair",
                    "Socket.Loot.Armchair",
                    "Socket.Loot.CheckoutConveyor",
                    "Socket.Loot.Console",
                    "Socket.Loot.Counter",
                    "Socket.Loot.DeskDisplay",
                    "Socket.Loot.KitchenModules",
                    "Socket.Loot.Medical",
                    "Socket.Loot.Nature",
                    "Socket.Loot.Sofa",
                    "Socket.Loot.StorageRack",
                    "Socket.Loot.TrolleyCargo",
                    "Socket.Loot.TrolleyTools",
                    "Socket.Loot.TruckUtility_02",
                    "Socket.Loot.Workstation",
                    "Socket.Loot.WrhShelf01",
                ]),
        ],
        Tags: ["FE.Actors.RaiderDen.Item.Shelf", "Online.Release.Base"],
        InventoryItemTypeTags: s_miscTypeTags,
        PickupEffectsImportIndex: -5,
        DropEffectsImportIndex: -4,
        PersistenceDataAssetImportIndex: -13,
        CanDrop: null,
        PickupEffectsPath: null,
        DropEffectsPath: null,
        PersistenceDataAssetPath: null);

    /// <summary><c>DA_Item_Salvage_PurificationSystemBlueprint</c>.</summary>
    public static SalvageBatchTwentyEntry PurificationSystemBlueprint { get; } = new(
        AssetName: "DA_Item_Salvage_PurificationSystemBlueprint",
        DataAssetPackage: "/Game/Pioneer/Items/Salvage/PurificationSystemBlueprint/DA_Item_Salvage_PurificationSystemBlueprint",
        ItemClass: "/Game/Pioneer/Items/Salvage/PurificationSystemBlueprint/BP_Item_Salvage_PurificationSystemBlueprint.BP_Item_Salvage_PurificationSystemBlueprint_C",
        DefaultPickupMesh: "/Game/Pioneer/Items/Shared/QuestBlueprints/SM_Report_01_A.SM_Report_01_A",
        DialogueObjectTag: null,
        Weight: 0.5,
        Value: null,
        ItemCategory: 14,
        Purpose: 12,
        DevelopmentAvailability: 2,
        MaxStackCount: null,
        BaseQualityLevel: null,
        SerialSize: 112,
        DropTags: null,
        StaticLootAvoidGroups: null,
        StaticLootPlacement: null,
        Tags: s_release20Tags,
        InventoryItemTypeTags: s_trinketTypeTags,
        PickupEffectsImportIndex: -5,
        DropEffectsImportIndex: -4,
        PersistenceDataAssetImportIndex: -13,
        CanDrop: false,
        PickupEffectsPath: null,
        DropEffectsPath: null,
        PersistenceDataAssetPath: null);

    /// <summary><c>DA_Item_Salvage_Quest_AivasPatch</c>.</summary>
    public static SalvageBatchTwentyEntry QuestAivasPatch { get; } = new(
        AssetName: "DA_Item_Salvage_Quest_AivasPatch",
        DataAssetPackage: "/Game/Pioneer/Items/Salvage/Quest_AivasPatch/DA_Item_Salvage_Quest_AivasPatch",
        ItemClass: "/Game/Pioneer/Items/Salvage/Quest_AivasPatch/BP_Item_Salvage_Quest_AivasPatch.BP_Item_Salvage_Quest_AivasPatch_C",
        DefaultPickupMesh: "/Game/Pioneer/Items/Salvage/Quest_AivasPatch/SM_AivasPatch_01_A.SM_AivasPatch_01_A",
        DialogueObjectTag: "DialogueBucketParameter.Item.MajorAivasPatch",
        Weight: null,
        Value: null,
        ItemCategory: 14,
        Purpose: 12,
        DevelopmentAvailability: 2,
        MaxStackCount: null,
        BaseQualityLevel: null,
        SerialSize: 117,
        DropTags: null,
        StaticLootAvoidGroups: null,
        StaticLootPlacement: null,
        Tags: s_releaseBaseQuestTags,
        InventoryItemTypeTags: s_trinketTypeTags,
        PickupEffectsImportIndex: -5,
        DropEffectsImportIndex: -4,
        PersistenceDataAssetImportIndex: -13,
        CanDrop: null,
        PickupEffectsPath: null,
        DropEffectsPath: null,
        PersistenceDataAssetPath: null);

    /// <summary><c>DA_Item_Salvage_Quest_BrokenCompass</c>.</summary>
    public static SalvageBatchTwentyEntry QuestBrokenCompass { get; } = new(
        AssetName: "DA_Item_Salvage_Quest_BrokenCompass",
        DataAssetPackage: "/Game/Pioneer/Items/Salvage/Quest_BrokenCompass/DA_Item_Salvage_Quest_BrokenCompass",
        ItemClass: "/Game/Pioneer/Items/Salvage/Quest_BrokenCompass/BP_Item_Salvage_Quest_BrokenCompass.BP_Item_Salvage_Quest_BrokenCompass_C",
        DefaultPickupMesh: "/Game/Pioneer/Items/Salvage/Quest_BrokenCompass/SM_BrokenCompass_01_A.SM_BrokenCompass_01_A",
        DialogueObjectTag: "DialogueBucketParameter.Item.BrokenCompass",
        Weight: 0.5,
        Value: null,
        ItemCategory: 14,
        Purpose: 12,
        DevelopmentAvailability: 2,
        MaxStackCount: null,
        BaseQualityLevel: null,
        SerialSize: 128,
        DropTags: null,
        StaticLootAvoidGroups: null,
        StaticLootPlacement: null,
        Tags: ["Item.Flag.QuestSpecific", "Online.Release.2.0"],
        InventoryItemTypeTags: s_trinketTypeTags,
        PickupEffectsImportIndex: -5,
        DropEffectsImportIndex: -4,
        PersistenceDataAssetImportIndex: -13,
        CanDrop: false,
        PickupEffectsPath: null,
        DropEffectsPath: null,
        PersistenceDataAssetPath: null);

    /// <summary><c>DA_Item_Salvage_Quest_CelesteJournal</c>.</summary>
    public static SalvageBatchTwentyEntry QuestCelesteJournal { get; } = new(
        AssetName: "DA_Item_Salvage_Quest_CelesteJournal",
        DataAssetPackage: "/Game/Pioneer/Items/Salvage/Quest_CelesteJournal/DA_Item_Salvage_Quest_CelesteJournal",
        ItemClass: "/Game/Pioneer/Items/Salvage/Quest_CelesteJournal/BP_Item_Salvage_Quest_CelesteJournal.BP_Item_Salvage_Quest_CelesteJournal_C",
        DefaultPickupMesh: "/Game/Pioneer/Items/Salvage/Quest_CelesteJournal/SM_Journal_01_A.SM_Journal_01_A",
        DialogueObjectTag: "DialogueBucketParameter.Item.CelestesJournal",
        Weight: null,
        Value: null,
        ItemCategory: 14,
        Purpose: 12,
        DevelopmentAvailability: 2,
        MaxStackCount: null,
        BaseQualityLevel: null,
        SerialSize: 117,
        DropTags: null,
        StaticLootAvoidGroups: null,
        StaticLootPlacement: null,
        Tags: s_releaseBaseQuestTags,
        InventoryItemTypeTags: s_trinketTypeTags,
        PickupEffectsImportIndex: -5,
        DropEffectsImportIndex: -4,
        PersistenceDataAssetImportIndex: -13,
        CanDrop: null,
        PickupEffectsPath: null,
        DropEffectsPath: null,
        PersistenceDataAssetPath: null);

    /// <summary><c>DA_Item_Salvage_Quest_CollectorCircuitry</c>.</summary>
    public static SalvageBatchTwentyEntry QuestCollectorCircuitry { get; } = new(
        AssetName: "DA_Item_Salvage_Quest_CollectorCircuitry",
        DataAssetPackage: "/Game/Pioneer/Items/Salvage/Quest_CollectorCircuitry/DA_Item_Salvage_Quest_CollectorCircuitry",
        ItemClass: "/Game/Pioneer/Items/Salvage/Quest_CollectorCircuitry/BP_Item_Salvage_Quest_CollectorCircuitry.BP_Item_Salvage_Quest_CollectorCircuitry_C",
        DefaultPickupMesh: "/Game/Pioneer/Items/Shared/Corrupted_ARC_Part_01/SM_Corrupted_ARC_CircuitBoard_A.SM_Corrupted_ARC_CircuitBoard_A",
        DialogueObjectTag: "DialogueBucketParameter.Item.UnknownARCCircuitry",
        Weight: 0.5,
        Value: null,
        ItemCategory: 14,
        Purpose: 12,
        DevelopmentAvailability: 2,
        MaxStackCount: null,
        BaseQualityLevel: null,
        SerialSize: 128,
        DropTags: null,
        StaticLootAvoidGroups: null,
        StaticLootPlacement: null,
        Tags: s_release20QuestTags,
        InventoryItemTypeTags: s_trinketTypeTags,
        PickupEffectsImportIndex: -5,
        DropEffectsImportIndex: -4,
        PersistenceDataAssetImportIndex: -13,
        CanDrop: false,
        PickupEffectsPath: null,
        DropEffectsPath: null,
        PersistenceDataAssetPath: null);

    /// <summary><c>DA_Item_Salvage_Quest_DodgersNote</c>.</summary>
    public static SalvageBatchTwentyEntry QuestDodgersNote { get; } = new(
        AssetName: "DA_Item_Salvage_Quest_DodgersNote",
        DataAssetPackage: "/Game/Pioneer/Items/Salvage/Quest_DodgersNote/DA_Item_Salvage_Quest_DodgersNote",
        ItemClass: "/Game/Pioneer/Items/Salvage/Quest_DodgersNote/BP_Item_Salvage_Quest_DodgersNote.BP_Item_Salvage_Quest_DodgersNote_C",
        DefaultPickupMesh: "/Game/Pioneer/Items/Salvage/Quest_DodgersNote/SM_DodgersNote_01_A.SM_DodgersNote_01_A",
        DialogueObjectTag: "DialogueBucketParameter.Item.DodgersNote",
        Weight: 0.5,
        Value: null,
        ItemCategory: 14,
        Purpose: 12,
        DevelopmentAvailability: 2,
        MaxStackCount: null,
        BaseQualityLevel: null,
        SerialSize: 128,
        DropTags: null,
        StaticLootAvoidGroups: null,
        StaticLootPlacement: null,
        Tags: ["Online.Release.1.22", "Item.Flag.QuestSpecific"],
        InventoryItemTypeTags: s_trinketTypeTags,
        PickupEffectsImportIndex: -5,
        DropEffectsImportIndex: -4,
        PersistenceDataAssetImportIndex: -13,
        CanDrop: false,
        PickupEffectsPath: null,
        DropEffectsPath: null,
        PersistenceDataAssetPath: null);

    /// <summary><c>DA_Item_Salvage_Quest_ECMeter</c>.</summary>
    public static SalvageBatchTwentyEntry QuestEcMeter { get; } = new(
        AssetName: "DA_Item_Salvage_Quest_ECMeter",
        DataAssetPackage: "/Game/Pioneer/Items/Salvage/Quest_ECMeter/DA_Item_Salvage_Quest_ECMeter",
        ItemClass: "/Game/Pioneer/Items/Salvage/Quest_ECMeter/BP_Item_Salvage_Quest_ECMeter.BP_Item_Salvage_Quest_ECMeter_C",
        DefaultPickupMesh: "/Game/Pioneer/Items/Salvage/Quest_ECMeter/SM_ECMeter_01_A.SM_ECMeter_01_A",
        DialogueObjectTag: "DialogueBucketParameter.Item.NutrientMeter",
        Weight: 0.5,
        Value: null,
        ItemCategory: 14,
        Purpose: 12,
        DevelopmentAvailability: 2,
        MaxStackCount: null,
        BaseQualityLevel: null,
        SerialSize: 125,
        DropTags: null,
        StaticLootAvoidGroups: null,
        StaticLootPlacement: null,
        Tags: ["Online.Release.1.7", "Item.Flag.QuestSpecific"],
        InventoryItemTypeTags: s_trinketTypeTags,
        PickupEffectsImportIndex: -5,
        DropEffectsImportIndex: -4,
        PersistenceDataAssetImportIndex: -13,
        CanDrop: null,
        PickupEffectsPath: null,
        DropEffectsPath: null,
        PersistenceDataAssetPath: null);

    /// <summary>All 10 verified salvage definitions in batch 20.</summary>
    public static ImmutableArray<SalvageBatchTwentyEntry> All { get; } =
    [
        PowerRod,
        Processor,
        Projector01,
        PurificationSystemBlueprint,
        QuestAivasPatch,
        QuestBrokenCompass,
        QuestCelesteJournal,
        QuestCollectorCircuitry,
        QuestDodgersNote,
        QuestEcMeter,
    ];
}
