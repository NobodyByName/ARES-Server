namespace Ares.Structs.Game.Inventory;

/// <summary>
/// Extracted data-asset properties for a quest salvage item (<c>DA_Item_Salvage_Quest_*</c>).
/// Absent or undecoded properties remain <see langword="null"/>.
/// </summary>
public sealed record SalvageBatchTwentyTwoItemDefinition(
    string TechnicalName,
    string ItemClass,
    double? Weight,
    int? MaxStackCount,
    int ItemCategory,
    int Purpose,
    bool? CanDrop,
    string DialogueObjectTag,
    IReadOnlyList<string> InventoryItemTypeTags,
    IReadOnlyList<string> Tags,
    IReadOnlyList<string>? DropTags,
    int DevelopmentAvailability);

/// <summary>
/// Catalog of the 10 extracted quest salvage item definitions sourced from
/// <c>next-batch-salvage-22.json</c>.
/// </summary>
public static class SalvageBatchTwentyTwoCatalog
{
    public static IReadOnlyList<SalvageBatchTwentyTwoItemDefinition> Items { get; } =
    [
        new(
            TechnicalName: "Quest_Official_Shutdown_Documentation",
            ItemClass: "/Game/Pioneer/Items/Salvage/Quest_Official_Shutdown_Documentation/BP_Item_Salvage_Quest_Official_Shutdown_Documentation.BP_Item_Salvage_Quest_Official_Shutdown_Documentation_C",
            Weight: 0.5,
            MaxStackCount: null,
            ItemCategory: 14,
            Purpose: 12,
            CanDrop: false,
            DialogueObjectTag: "DialogueBucketParameter.Item.OfficialShutdownDocumentation",
            InventoryItemTypeTags: ["Inventory.ItemType.Misc.Trinket"],
            Tags:
            [
                "Online.Release.1.22",
                "Item.Flag.QuestSpecific",
            ],
            DropTags: null,
            DevelopmentAvailability: 2),
        new(
            TechnicalName: "Quest_OldMarket_Card",
            ItemClass: "/Game/Pioneer/Items/Salvage/Quest_OldMarket_Card/BP_Item_Salvage_Quest_OldMarket_Card.BP_Item_Salvage_Quest_OldMarket_Card_C",
            Weight: 0.5,
            MaxStackCount: null,
            ItemCategory: 14,
            Purpose: 12,
            CanDrop: null,
            DialogueObjectTag: "DialogueBucketParameter.Item.MaranoMarketBusinessCard",
            InventoryItemTypeTags: ["Inventory.ItemType.Misc.Trinket"],
            Tags:
            [
                "Online.Release.1.26",
                "Item.Flag.QuestSpecific",
            ],
            DropTags: null,
            DevelopmentAvailability: 2),
        new(
            TechnicalName: "Quest_OldReport",
            ItemClass: "/Game/Pioneer/Items/Salvage/Quest_OldReport/BP_Item_Salvage_Quest_OldReport.BP_Item_Salvage_Quest_OldReport_C",
            Weight: 0.5,
            MaxStackCount: null,
            ItemCategory: 14,
            Purpose: 12,
            CanDrop: null,
            DialogueObjectTag: "DialogueBucketParameter.Item.ProjectEvergreenBlueprints",
            InventoryItemTypeTags: ["Inventory.ItemType.Misc.Trinket"],
            Tags:
            [
                "Online.Release.1.17",
                "Item.Flag.QuestSpecific",
            ],
            DropTags: null,
            DevelopmentAvailability: 2),
        new(
            TechnicalName: "Quest_Plant",
            ItemClass: "/Game/Pioneer/Items/Salvage/Quest_Plant/BP_Item_Salvage_Quest_Plant.BP_Item_Salvage_Quest_Plant_C",
            Weight: null,
            MaxStackCount: null,
            ItemCategory: 14,
            Purpose: 12,
            CanDrop: null,
            DialogueObjectTag: "DialogueBucketParameter.Item.PossiblyToxicPlant",
            InventoryItemTypeTags: ["Inventory.ItemType.Misc.Trinket"],
            Tags:
            [
                "Online.Release.Base",
                "Item.Flag.QuestSpecific",
            ],
            DropTags: null,
            DevelopmentAvailability: 2),
        new(
            TechnicalName: "Quest_PreciousCargo",
            ItemClass: "/Game/Pioneer/Items/Salvage/Quest_PreciousCargo/BP_Item_Salvage_Quest_PreciousCargo.BP_Item_Salvage_Quest_PreciousCargo_C",
            Weight: 0.5,
            MaxStackCount: null,
            ItemCategory: 14,
            Purpose: 12,
            CanDrop: false,
            DialogueObjectTag: "DialogueBucketParameter.Item.ProjectPathosEmpathyCore",
            InventoryItemTypeTags: ["Inventory.ItemType.Misc.Trinket"],
            Tags: ["Online.Release.2.0"],
            DropTags: null,
            DevelopmentAvailability: 2),
        new(
            TechnicalName: "Quest_PrecisionGimbal",
            ItemClass: "/Game/Pioneer/Items/Salvage/Quest_PrecisionGimbal/BP_Item_Salvage_Quest_PrecisionGimbal.BP_Item_Salvage_Quest_PrecisionGimbal_C",
            Weight: 0.5,
            MaxStackCount: null,
            ItemCategory: 14,
            Purpose: 12,
            CanDrop: null,
            DialogueObjectTag: "DialogueBucketParameter.Item.PrecisionGimbal",
            InventoryItemTypeTags: ["Inventory.ItemType.Misc.Trinket"],
            Tags:
            [
                "Online.Release.1.26",
                "Item.Flag.QuestSpecific",
            ],
            DropTags: null,
            DevelopmentAvailability: 2),
        new(
            TechnicalName: "Quest_RaiderFlag",
            ItemClass: "/Game/Pioneer/Items/Salvage/Quest_RaiderFlag/BP_Item_Salvage_Quest_RaiderFlag.BP_Item_Salvage_Quest_RaiderFlag_C",
            Weight: null,
            MaxStackCount: null,
            ItemCategory: 14,
            Purpose: 12,
            CanDrop: null,
            DialogueObjectTag: "DialogueBucketParameter.Item.RaiderFlag",
            InventoryItemTypeTags: ["Inventory.ItemType.Misc.Trinket"],
            Tags:
            [
                "Online.Release.Base",
                "Item.Flag.QuestSpecific",
            ],
            DropTags: null,
            DevelopmentAvailability: 2),
        new(
            TechnicalName: "Quest_RareBooks",
            ItemClass: "/Game/Pioneer/Items/Salvage/Quest_RareBooks/BP_Item_Salvage_Quest_RareBooks.BP_Item_Salvage_Quest_RareBooks_C",
            Weight: null,
            MaxStackCount: null,
            ItemCategory: 14,
            Purpose: 12,
            CanDrop: false,
            DialogueObjectTag: "DialogueBucketParameter.Item.OldWorldBooks",
            InventoryItemTypeTags: ["Inventory.ItemType.Misc.Trinket"],
            Tags:
            [
                "Online.Release.1.1",
                "Item.Flag.QuestSpecific",
            ],
            DropTags: null,
            DevelopmentAvailability: 2),
        new(
            TechnicalName: "Quest_RecordingTape",
            ItemClass: "/Game/Pioneer/Items/Salvage/Quest_RecordingTape/BP_Item_Salvage_Quest_RecordingTape.BP_Item_Salvage_Quest_RecordingTape_C",
            Weight: 0.5,
            MaxStackCount: null,
            ItemCategory: 14,
            Purpose: 12,
            CanDrop: null,
            DialogueObjectTag: "DialogueBucketParameter.Item.DustyFilmReel",
            InventoryItemTypeTags: ["Inventory.ItemType.Misc.Trinket"],
            Tags:
            [
                "Online.Release.1.17",
                "Item.Flag.QuestSpecific",
            ],
            DropTags: null,
            DevelopmentAvailability: 2),
        new(
            TechnicalName: "Quest_ScoutPatrol_Note",
            ItemClass: "/Game/Pioneer/Items/Salvage/Quest_ScoutPatrol_Note/BP_Item_Salvage_Quest_ScoutPatrol_Note.BP_Item_Salvage_Quest_ScoutPatrol_Note_C",
            Weight: 0.5,
            MaxStackCount: null,
            ItemCategory: 14,
            Purpose: 12,
            CanDrop: false,
            DialogueObjectTag: "DialogueBucketParameter.Item.ScoutPatrolNote",
            InventoryItemTypeTags: ["Inventory.ItemType.Misc.Trinket"],
            Tags:
            [
                "Online.Release.1.22",
                "Item.Flag.QuestSpecific",
            ],
            DropTags: null,
            DevelopmentAvailability: 2),
    ];

    public static IReadOnlyDictionary<string, SalvageBatchTwentyTwoItemDefinition> ByTechnicalName { get; } =
        Items.ToDictionary(item => item.TechnicalName, StringComparer.Ordinal);
}
