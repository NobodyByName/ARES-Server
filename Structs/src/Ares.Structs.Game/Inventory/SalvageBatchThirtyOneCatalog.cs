namespace Ares.Structs.Game.Inventory;

/// <summary>
/// Extracted data-asset properties for a trinket salvage item (<c>DA_Item_Salvage_Trinket_*</c>).
/// Absent or undecoded properties remain <see langword="null"/>.
/// </summary>
public sealed record SalvageBatchThirtyOneItemDefinition(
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
/// Catalog of the 10 extracted trinket salvage item definitions sourced from
/// <c>next-batch-salvage-31.json</c>.
/// </summary>
public static class SalvageBatchThirtyOneCatalog
{
    public static IReadOnlyList<SalvageBatchThirtyOneItemDefinition> Items { get; } =
    [
        new(
            TechnicalName: "Trinket_AirFreshener",
            ItemClass: "/Game/Pioneer/Items/Salvage/Trinket_AirFreshener/BP_Item_Salvage_Trinket_AirFreshener.BP_Item_Salvage_Trinket_AirFreshener_C",
            Weight: 0.3,
            MaxStackCount: 5,
            ItemCategory: 14,
            Purpose: 12,
            CanDrop: null,
            DialogueObjectTag: "DialogueBucketParameter.Item.AirFreshener",
            InventoryItemTypeTags: ["Inventory.ItemType.Misc.Trinket"],
            Tags:
            [
                "FE.Actors.RaiderDen.Item.Shelf",
                "Online.Release.Base",
            ],
            DropTags:
            [
                "Item.Drop.Category.Area.Mechanical",
                "Item.Drop.Type.Salvage.Trinket",
                "Item.Drop.Tier.Mid",
            ],
            DevelopmentAvailability: 2),
        new(
            TechnicalName: "Trinket_BentClothesHanger",
            ItemClass: "/Game/Pioneer/Items/Salvage/Trinket_BentClothesHanger/BP_Item_Salvage_Trinket_BentClothesHanger.BP_Item_Salvage_Trinket_BentClothesHanger_C",
            Weight: 0.3,
            MaxStackCount: 15,
            ItemCategory: 14,
            Purpose: 12,
            CanDrop: false,
            DialogueObjectTag: "DialogueBucketParameter.Item.BentClothesHanger",
            InventoryItemTypeTags: ["Inventory.ItemType.Misc.Trinket"],
            Tags: ["Online.Release.Base"],
            DropTags: null,
            DevelopmentAvailability: 2),
        new(
            TechnicalName: "Trinket_BlownFuses",
            ItemClass: "/Game/Pioneer/Items/Salvage/Trinket_BlownFuses/BP_Item_Salvage_Trinket_BlownFuses.BP_Item_Salvage_Trinket_BlownFuses_C",
            Weight: 0.25,
            MaxStackCount: 10,
            ItemCategory: 14,
            Purpose: 12,
            CanDrop: false,
            DialogueObjectTag: "DialogueBucketParameter.Item.BlownFuses",
            InventoryItemTypeTags: ["Inventory.ItemType.Misc.Trinket"],
            Tags: ["Online.Release.Base"],
            DropTags: null,
            DevelopmentAvailability: 2),
        new(
            TechnicalName: "Trinket_BoatModel_A",
            ItemClass: "/Game/Pioneer/Items/Salvage/Trinket_BoatModel_A/BP_Item_Salvage_Trinket_BoatModel_A.BP_Item_Salvage_Trinket_BoatModel_A_C",
            Weight: 0.5,
            MaxStackCount: null,
            ItemCategory: 14,
            Purpose: 12,
            CanDrop: false,
            DialogueObjectTag: "DialogueBucketParameter.Item.ShipModel.WindSprite",
            InventoryItemTypeTags: ["Inventory.ItemType.Misc.Trinket"],
            Tags:
            [
                "Online.Release.1.26",
                "FE.Actors.RaiderDen.Item.Shelf.Overflow",
                "ItemSize.Small",
            ],
            DropTags: ["Item.Drop.Type.Salvage.Trinket"],
            DevelopmentAvailability: 2),
        new(
            TechnicalName: "Trinket_BoatModel_A_02",
            ItemClass: "/Game/Pioneer/Items/Salvage/Trinket_BoatModel_A_02/BP_Item_Salvage_Trinket_BoatModel_A_02.BP_Item_Salvage_Trinket_BoatModel_A_02_C",
            Weight: 0.5,
            MaxStackCount: 10,
            ItemCategory: 14,
            Purpose: 12,
            CanDrop: null,
            DialogueObjectTag: "DialogueBucketParameter.Item.ShipModel.WindSprite",
            InventoryItemTypeTags: ["Inventory.ItemType.Misc.Trinket"],
            Tags:
            [
                "Online.Release.1.26",
                "FE.Actors.RaiderDen.Item.Shelf.Overflow",
                "ItemSize.Small",
            ],
            DropTags:
            [
                "Item.Drop.Type.Salvage.Trinket",
                "Item.Drop.Tier.Low",
            ],
            DevelopmentAvailability: 2),
        new(
            TechnicalName: "Trinket_BoatModel_B",
            ItemClass: "/Game/Pioneer/Items/Salvage/Trinket_BoatModel_B/BP_Item_Salvage_Trinket_BoatModel_B.BP_Item_Salvage_Trinket_BoatModel_B_C",
            Weight: 0.5,
            MaxStackCount: null,
            ItemCategory: 14,
            Purpose: 12,
            CanDrop: false,
            DialogueObjectTag: "DialogueBucketParameter.Item.ShipModel.Twilight",
            InventoryItemTypeTags: ["Inventory.ItemType.Misc.Trinket"],
            Tags:
            [
                "Online.Release.1.26",
                "FE.Actors.RaiderDen.Item.Shelf.Overflow",
            ],
            DropTags: ["Item.Drop.Type.Salvage.Trinket"],
            DevelopmentAvailability: 2),
        new(
            TechnicalName: "Trinket_BoatModel_B_02",
            ItemClass: "/Game/Pioneer/Items/Salvage/Trinket_BoatModel_B_02/BP_Item_Salvage_Trinket_BoatModel_B_02.BP_Item_Salvage_Trinket_BoatModel_B_02_C",
            Weight: 0.5,
            MaxStackCount: 5,
            ItemCategory: 14,
            Purpose: 12,
            CanDrop: null,
            DialogueObjectTag: "DialogueBucketParameter.Item.ShipModel.Twilight",
            InventoryItemTypeTags: ["Inventory.ItemType.Misc.Trinket"],
            Tags:
            [
                "Online.Release.1.26",
                "FE.Actors.RaiderDen.Item.Shelf.Overflow",
            ],
            DropTags:
            [
                "Item.Drop.Type.Salvage.Trinket",
                "Item.Drop.Tier.Low",
            ],
            DevelopmentAvailability: 2),
        new(
            TechnicalName: "Trinket_BoatModel_C",
            ItemClass: "/Game/Pioneer/Items/Salvage/Trinket_BoatModel_C/BP_Item_Salvage_Trinket_BoatModel_C.BP_Item_Salvage_Trinket_BoatModel_C_C",
            Weight: 0.5,
            MaxStackCount: null,
            ItemCategory: 14,
            Purpose: 12,
            CanDrop: false,
            DialogueObjectTag: "DialogueBucketParameter.Item.ShipModel.Leviathan",
            InventoryItemTypeTags: ["Inventory.ItemType.Misc.Trinket"],
            Tags:
            [
                "Online.Release.1.26",
                "FE.Actors.RaiderDen.Item.Shelf.Overflow",
                "ItemSize.Large",
            ],
            DropTags: ["Item.Drop.Type.Salvage.Trinket"],
            DevelopmentAvailability: 2),
        new(
            TechnicalName: "Trinket_BoatModel_C_02",
            ItemClass: "/Game/Pioneer/Items/Salvage/Trinket_BoatModel_C_02/BP_Item_Salvage_Trinket_BoatModel_C_02.BP_Item_Salvage_Trinket_BoatModel_C_02_C",
            Weight: 0.5,
            MaxStackCount: null,
            ItemCategory: 14,
            Purpose: 12,
            CanDrop: null,
            DialogueObjectTag: "DialogueBucketParameter.Item.ShipModel.Leviathan",
            InventoryItemTypeTags: ["Inventory.ItemType.Misc.Trinket"],
            Tags:
            [
                "Online.Release.1.26",
                "FE.Actors.RaiderDen.Item.Shelf.Overflow",
                "ItemSize.Large",
            ],
            DropTags:
            [
                "Item.Drop.Type.Salvage.Trinket",
                "Item.Drop.Tier.High",
            ],
            DevelopmentAvailability: 2),
        new(
            TechnicalName: "Trinket_BoatModel_D",
            ItemClass: "/Game/Pioneer/Items/Salvage/Trinket_BoatModel_D/BP_Item_Salvage_Trinket_BoatModel_D.BP_Item_Salvage_Trinket_BoatModel_D_C",
            Weight: 0.5,
            MaxStackCount: null,
            ItemCategory: 14,
            Purpose: 12,
            CanDrop: false,
            DialogueObjectTag: "DialogueBucketParameter.Item.ShipModel.Velocity",
            InventoryItemTypeTags: ["Inventory.ItemType.Misc.Trinket"],
            Tags:
            [
                "Online.Release.1.26",
                "FE.Actors.RaiderDen.Item.Shelf.Overflow",
            ],
            DropTags: ["Item.Drop.Type.Salvage.Trinket"],
            DevelopmentAvailability: 2),
    ];

    public static IReadOnlyDictionary<string, SalvageBatchThirtyOneItemDefinition> ByTechnicalName { get; } =
        Items.ToDictionary(item => item.TechnicalName, StringComparer.Ordinal);
}
