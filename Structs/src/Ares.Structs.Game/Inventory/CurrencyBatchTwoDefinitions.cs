namespace Ares.Structs.Game.Inventory;

/// <summary>
/// Extracted data-asset properties for a currency item (<c>DA_Item_Currency_*</c>).
/// Absent or undecoded properties remain <see langword="null"/>.
/// </summary>
public sealed record CurrencyBatchTwoItemDefinition(
    string TechnicalName,
    string ItemClass,
    double? Weight,
    int MaxStackCount,
    int ItemCategory,
    int? Purpose,
    bool CanDrop,
    string? DialogueObjectTag,
    IReadOnlyList<string>? InventoryItemTypeTags,
    IReadOnlyList<string> Tags,
    int DevelopmentAvailability);

/// <summary>
/// Catalog of the final 9 extracted currency item definitions sourced from
/// <c>next-batch-currency-2.json</c>.
/// </summary>
public static class CurrencyBatchTwoDefinitions
{
    public static IReadOnlyList<CurrencyBatchTwoItemDefinition> Items { get; } =
    [
        new CurrencyBatchTwoItemDefinition(
            TechnicalName: "LiveEvent05",
            ItemClass: "/Game/Pioneer/Items/Currency/LiveEventCurrency/BP_Item_Currency_LiveEvent05.BP_Item_Currency_LiveEvent05_C",
            Weight: null,
            MaxStackCount: 2_000_000_000,
            ItemCategory: 17,
            Purpose: null,
            CanDrop: false,
            DialogueObjectTag: "DialogueBucketParameter.Item",
            InventoryItemTypeTags: null,
            Tags: ["Item.Flag.Persistent", "Item.Flag.Unique", "Online.Release.1.26"],
            DevelopmentAvailability: 2),
        new CurrencyBatchTwoItemDefinition(
            TechnicalName: "LiveEvent06",
            ItemClass: "/Game/Pioneer/Items/Currency/LiveEventCurrency/BP_Item_Currency_LiveEvent06.BP_Item_Currency_LiveEvent06_C",
            Weight: null,
            MaxStackCount: 2_000_000_000,
            ItemCategory: 17,
            Purpose: null,
            CanDrop: false,
            DialogueObjectTag: "DialogueBucketParameter.Item",
            InventoryItemTypeTags: null,
            Tags: ["Item.Flag.Persistent", "Item.Flag.Unique", "Online.Release.1.42"],
            DevelopmentAvailability: 2),
        new CurrencyBatchTwoItemDefinition(
            TechnicalName: "LiveEventCurrency",
            ItemClass: "/Game/Pioneer/Items/Currency/LiveEventCurrency/BP_Item_Currency_LiveEvent.BP_Item_Currency_LiveEvent_C",
            Weight: null,
            MaxStackCount: 3_600,
            ItemCategory: 17,
            Purpose: null,
            CanDrop: false,
            DialogueObjectTag: "DialogueBucketParameter.Item",
            InventoryItemTypeTags: null,
            Tags: ["Item.Flag.Persistent", "Item.Flag.Unique", "Online.Release.Base"],
            DevelopmentAvailability: 2),
        new CurrencyBatchTwoItemDefinition(
            TechnicalName: "WinterEvent",
            ItemClass: "/Game/Pioneer/Items/Currency/LiveEventCurrency/BP_Item_Currency_WinterEvent.BP_Item_Currency_WinterEvent_C",
            Weight: null,
            MaxStackCount: 2_000_000_000,
            ItemCategory: 17,
            Purpose: null,
            CanDrop: false,
            DialogueObjectTag: "DialogueBucketParameter.Item",
            InventoryItemTypeTags: null,
            Tags: ["Item.Flag.Persistent", "Item.Flag.Unique", "Online.Release.1.7"],
            DevelopmentAvailability: 2),
        new CurrencyBatchTwoItemDefinition(
            TechnicalName: "ResearchPoints",
            ItemClass: "/Game/Pioneer/Items/Currency/ResearchPoints/BP_Item_Currency_ResearchPoints.BP_Item_Currency_ResearchPoints_C",
            Weight: null,
            MaxStackCount: 2_000_000_000,
            ItemCategory: 17,
            Purpose: null,
            CanDrop: false,
            DialogueObjectTag: null,
            InventoryItemTypeTags: null,
            Tags: ["Item.Flag.Persistent", "Item.Flag.Unique", "Online.Release.2.0"],
            DevelopmentAvailability: 2),
        new CurrencyBatchTwoItemDefinition(
            TechnicalName: "SkillPoints",
            ItemClass: "/Game/Pioneer/Items/Currency/SkillPoints/BP_Item_Currency_SkillPoints.BP_Item_Currency_SkillPoints_C",
            Weight: null,
            MaxStackCount: 2_000_000_000,
            ItemCategory: 17,
            Purpose: null,
            CanDrop: false,
            DialogueObjectTag: "DialogueBucketParameter.Item",
            InventoryItemTypeTags: null,
            Tags: ["Item.Flag.Persistent", "Item.Flag.Unique", "Online.Release.Base"],
            DevelopmentAvailability: 2),
        new CurrencyBatchTwoItemDefinition(
            TechnicalName: "SubwayPromoA",
            ItemClass: "/Game/Pioneer/Items/Currency/SubwayPromotion/BP_Item_Currency_SubwayPromoA.BP_Item_Currency_SubwayPromoA_C",
            Weight: null,
            MaxStackCount: 200_000,
            ItemCategory: 17,
            Purpose: null,
            CanDrop: false,
            DialogueObjectTag: "DialogueBucketParameter.Item",
            InventoryItemTypeTags: null,
            Tags: ["Item.Flag.Persistent", "Item.Flag.Unique", "Online.Release.1.42"],
            DevelopmentAvailability: 2),
        new CurrencyBatchTwoItemDefinition(
            TechnicalName: "SubwayPromoB",
            ItemClass: "/Game/Pioneer/Items/Currency/SubwayPromotion/BP_Item_Currency_SubwayPromoB.BP_Item_Currency_SubwayPromoB_C",
            Weight: null,
            MaxStackCount: 200_000,
            ItemCategory: 17,
            Purpose: null,
            CanDrop: false,
            DialogueObjectTag: "DialogueBucketParameter.Item",
            InventoryItemTypeTags: null,
            Tags: ["Item.Flag.Persistent", "Item.Flag.Unique", "Online.Release.1.42"],
            DevelopmentAvailability: 2),
        new CurrencyBatchTwoItemDefinition(
            TechnicalName: "SubwayPromoC",
            ItemClass: "/Game/Pioneer/Items/Currency/SubwayPromotion/BP_Item_Currency_SubwayPromoC.BP_Item_Currency_SubwayPromoC_C",
            Weight: null,
            MaxStackCount: 200_000,
            ItemCategory: 17,
            Purpose: null,
            CanDrop: false,
            DialogueObjectTag: "DialogueBucketParameter.Item",
            InventoryItemTypeTags: null,
            Tags: ["Item.Flag.Persistent", "Item.Flag.Unique", "Online.Release.1.42"],
            DevelopmentAvailability: 2),
    ];
}
