namespace Ares.Structs.Game.Inventory;

/// <summary>
/// Extracted data-asset properties for a salvage item (<c>DA_Item_Salvage_*</c>).
/// Absent or undecoded properties remain <see langword="null"/>.
/// </summary>
public sealed record SalvageBatchSevenItemDefinition(
    string TechnicalName,
    string ItemClass,
    double? Weight,
    int? MaxStackCount,
    int ItemCategory,
    int? Purpose,
    bool? CanDrop,
    string DialogueObjectTag,
    IReadOnlyList<string> InventoryItemTypeTags,
    IReadOnlyList<string> Tags,
    IReadOnlyList<string> DropTags,
    int DevelopmentAvailability);

/// <summary>
/// Catalog of the 10 extracted salvage item definitions sourced from
/// <c>next-batch-salvage-7.json</c>.
/// </summary>
public static class SalvageBatchSevenDefinitions
{
    public static IReadOnlyList<SalvageBatchSevenItemDefinition> Items { get; } =
    [
        new SalvageBatchSevenItemDefinition(
            TechnicalName: "DartBoard_01",
            ItemClass: "/Game/Pioneer/Items/Salvage/DartBoard_01/BP_Item_Salvage_DartBoard_01.BP_Item_Salvage_DartBoard_01_C",
            Weight: 1,
            MaxStackCount: 3,
            ItemCategory: 14,
            Purpose: 12,
            CanDrop: null,
            DialogueObjectTag: "DialogueBucketParameter.Item.DartBoard",
            InventoryItemTypeTags: ["Inventory.ItemType.Misc.Trinket"],
            Tags: ["Online.Release.Base"],
            DropTags:
            [
                "Item.Drop.Type.Salvage.Trinket",
                "Item.Drop.Category.Area.Residential",
                "Item.Drop.Tier.High",
            ],
            DevelopmentAvailability: 2),
        new SalvageBatchSevenItemDefinition(
            TechnicalName: "DeadFlowerBouquet_01",
            ItemClass: "/Game/Pioneer/Items/Salvage/DeadFlowerBouquet_01/BP_Item_Salvage_DeadFlowerBouquet_01.BP_Item_Salvage_DeadFlowerBouquet_01_C",
            Weight: 0.5,
            MaxStackCount: 5,
            ItemCategory: 14,
            Purpose: 12,
            CanDrop: null,
            DialogueObjectTag: "DialogueBucketParameter.Item.DeadFlowers",
            InventoryItemTypeTags: ["Inventory.ItemType.Misc.Trinket"],
            Tags:
            [
                "FE.Actors.RaiderDen.Item.Shelf",
                "Online.Release.2.3",
            ],
            DropTags:
            [
                "Item.Drop.Category.Area.OldWorld",
                "Item.Drop.Category.Area.Residential",
                "Item.Drop.Type.Salvage.Trinket.Birdnest",
                "Item.Drop.Tier.Low",
            ],
            DevelopmentAvailability: 2),
        new SalvageBatchSevenItemDefinition(
            TechnicalName: "DeskLamp",
            ItemClass: "/Game/Pioneer/Items/Salvage/DeskLamp/BP_Item_Salvage_DeskLamp.BP_Item_Salvage_DeskLamp_C",
            Weight: null,
            MaxStackCount: null,
            ItemCategory: 14,
            Purpose: 12,
            CanDrop: null,
            DialogueObjectTag: "DialogueBucketParameter.Item.DeskLamp",
            InventoryItemTypeTags: ["Inventory.ItemType.Misc.Trinket"],
            Tags:
            [
                "Online.Release.2.0",
                "FE.Actors.RaiderDen.Item.Shelf",
            ],
            DropTags:
            [
                "Item.Drop.Category.Area.Commercial",
                "Item.Drop.Category.Area.Residential",
                "Item.Drop.Type.Salvage.Trinket",
                "Item.Drop.Tier.High",
            ],
            DevelopmentAvailability: 2),
        new SalvageBatchSevenItemDefinition(
            TechnicalName: "DivingGoggles_01",
            ItemClass: "/Game/Pioneer/Items/Salvage/DivingGoggles_01/BP_Item_Salvage_DivingGoggles_01.BP_Item_Salvage_DivingGoggles_01_C",
            Weight: 2,
            MaxStackCount: 3,
            ItemCategory: 14,
            Purpose: 12,
            CanDrop: null,
            DialogueObjectTag: "DialogueBucketParameter.Item.DivingGoggles",
            InventoryItemTypeTags: ["Inventory.ItemType.Misc"],
            Tags:
            [
                "FE.Actors.RaiderDen.Item.Shelf",
                "Online.Release.Base",
            ],
            DropTags:
            [
                "Item.Drop.Type.Salvage.Recyclables",
                "Item.Drop.Category.Area.Residential",
                "Item.Drop.Tier.Low",
            ],
            DevelopmentAvailability: 2),
        new SalvageBatchSevenItemDefinition(
            TechnicalName: "DuctTape",
            ItemClass: "/Game/Pioneer/Items/Salvage/DuctTape/BP_Item_Salvage_DuctTape.BP_Item_Salvage_DuctTape_C",
            Weight: 0.25,
            MaxStackCount: 15,
            ItemCategory: 14,
            Purpose: 12,
            CanDrop: null,
            DialogueObjectTag: "DialogueBucketParameter.Item.DuctTape",
            InventoryItemTypeTags: ["Inventory.ItemType.Misc"],
            Tags: ["Online.Release.Base"],
            DropTags:
            [
                "Item.Drop.Category.Area.Residential",
                "Item.Drop.Type.QuestItem",
                "Item.Drop.Type.Salvage.Material.Uncommon",
                "Item.Drop.Category.Area.Commercial",
            ],
            DevelopmentAvailability: 2),
        new SalvageBatchSevenItemDefinition(
            TechnicalName: "ElectricalComponents",
            ItemClass: "/Game/Pioneer/Items/Salvage/ElectricalComponents/BP_Item_Salvage_ElectricalComponents.BP_Item_Salvage_ElectricalComponents_C",
            Weight: 0.5,
            MaxStackCount: 10,
            ItemCategory: 14,
            Purpose: 12,
            CanDrop: null,
            DialogueObjectTag: "DialogueBucketParameter.Item.ElectricalComponents",
            InventoryItemTypeTags: ["Inventory.ItemType.Misc"],
            Tags: ["Online.Release.Base"],
            DropTags:
            [
                "Item.Drop.Category.Area.Electrical",
                "Item.Drop.Type.QuestItem",
                "Item.Drop.Type.Salvage.Material.Uncommon",
            ],
            DevelopmentAvailability: 2),
        new SalvageBatchSevenItemDefinition(
            TechnicalName: "ElephantObelisk",
            ItemClass: "/Game/Pioneer/Items/Salvage/ElephantObelisk_01/BP_Item_Salvage_ElephantObelisk.BP_Item_Salvage_ElephantObelisk_C",
            Weight: 0.5,
            MaxStackCount: null,
            ItemCategory: 14,
            Purpose: 12,
            CanDrop: null,
            DialogueObjectTag: "DialogueBucketParameter.Item.ElephantObelisk",
            InventoryItemTypeTags: ["Inventory.ItemType.Misc.Trinket"],
            Tags:
            [
                "Online.Release.1.33",
                "FE.Actors.RaiderDen.Item.Shelf.Overflow",
                "ItemSize.Medium",
            ],
            DropTags:
            [
                "Item.Drop.Type.Salvage.Trinket",
                "Item.Drop.Category.Area.OldWorld",
                "Item.Drop.Tier.High",
            ],
            DevelopmentAvailability: 2),
        new SalvageBatchSevenItemDefinition(
            TechnicalName: "EpicAscensionModule",
            ItemClass: "/Game/Pioneer/Items/Salvage/EpicAscensionModule/BP_Item_Salvage_EpicAscensionModule.BP_Item_Salvage_EpicAscensionModule_C",
            Weight: 0.5,
            MaxStackCount: null,
            ItemCategory: 14,
            Purpose: 12,
            CanDrop: null,
            DialogueObjectTag: "DialogueBucketParameter.Item.AmplificationModuleMKIV",
            InventoryItemTypeTags: ["Inventory.ItemType.Misc"],
            Tags: ["Online.Release.2.0"],
            DropTags:
            [
                "Item.Drop.Category.Area.Frigate",
                "Item.Drop.Category.Area.Collector",
                "Item.Drop.Type.Salvage.Ascension.Module",
                "Item.Drop.Rarity.04Epic",
            ],
            DevelopmentAvailability: 2),
        new SalvageBatchSevenItemDefinition(
            TechnicalName: "EquatorialSundial",
            ItemClass: "/Game/Pioneer/Items/Salvage/EquatorialSundial/BP_Item_Salvage_EquatorialSundial.BP_Item_Salvage_EquatorialSundial_C",
            Weight: 0.5,
            MaxStackCount: 3,
            ItemCategory: 14,
            Purpose: 12,
            CanDrop: null,
            DialogueObjectTag: "DialogueBucketParameter.Item.EquatorialSundial",
            InventoryItemTypeTags: ["Inventory.ItemType.Misc.Trinket"],
            Tags:
            [
                "Online.Release.1.33",
                "FE.Actors.RaiderDen.Item.Shelf",
                "ItemSize.Large",
            ],
            DropTags:
            [
                "Item.Drop.Type.Salvage.Trinket",
                "Item.Drop.Tier.Mid",
                "Item.Drop.Category.Area.OldWorld",
            ],
            DevelopmentAvailability: 2),
        new SalvageBatchSevenItemDefinition(
            TechnicalName: "Event_Item_Candleberries",
            ItemClass: "/Game/Pioneer/Items/Salvage/Event_Item_Candleberries/BP_Item_Salvage_Event_Item_Candleberries.BP_Item_Salvage_Event_Item_Candleberries_C",
            Weight: 0.5,
            MaxStackCount: 10,
            ItemCategory: 2,
            Purpose: null,
            CanDrop: null,
            DialogueObjectTag: "DialogueBucketParameter.Item.Candleberries",
            InventoryItemTypeTags:
            [
                "Inventory.ItemType.Consumable",
                "Inventory.ItemType.Improvised",
            ],
            Tags: ["Online.Release.1.7"],
            DropTags:
            [
                "Item.Drop.Category.Area.Nature",
                "Item.Drop.Type.Salvage.Trinket",
            ],
            DevelopmentAvailability: 2),
    ];

    public static IReadOnlyDictionary<string, SalvageBatchSevenItemDefinition> ByTechnicalName { get; } =
        Items.ToDictionary(item => item.TechnicalName, StringComparer.Ordinal);
}
