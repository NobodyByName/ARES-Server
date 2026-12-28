namespace Ares.Structs.Game.Inventory;

/// <summary>
/// Extracted data-asset properties for a salvage item (<c>DA_Item_Salvage_*</c>).
/// Absent or undecoded properties remain <see langword="null"/>.
/// </summary>
public sealed record SalvageBatchFifteenItemDefinition(
    string TechnicalName,
    string ItemClass,
    double Weight,
    int MaxStackCount,
    int ItemCategory,
    int Purpose,
    bool? CanDrop,
    string DialogueObjectTag,
    IReadOnlyList<string> InventoryItemTypeTags,
    IReadOnlyList<string> Tags,
    IReadOnlyList<string> DropTags,
    int DevelopmentAvailability);

/// <summary>
/// Catalog of the 10 extracted salvage item definitions sourced from
/// <c>next-batch-salvage-15.json</c>.
/// </summary>
public static class SalvageBatchFifteenCatalog
{
    public static IReadOnlyList<SalvageBatchFifteenItemDefinition> Items { get; } =
    [
        new(
            TechnicalName: "Mat_HeavyDronePart",
            ItemClass: "/Game/Pioneer/Items/Salvage/Mat_HeavyDronePart/BP_Item_Salvage_Mat_HeavyDronePart.BP_Item_Salvage_Mat_HeavyDronePart_C",
            Weight: 1,
            MaxStackCount: 3,
            ItemCategory: 14,
            Purpose: 12,
            CanDrop: null,
            DialogueObjectTag: "DialogueBucketParameter.Item.RocketeerPart",
            InventoryItemTypeTags: ["Inventory.ItemType.Misc"],
            Tags: ["Online.Release.Base"],
            DropTags:
            [
                "Item.Drop.Category.Area.ARC",
                "Item.Drop.Enemy.Rocketeer",
                "Item.Drop.Tier.High",
            ],
            DevelopmentAvailability: 2),
        new(
            TechnicalName: "Mat_HeavyGunParts",
            ItemClass: "/Game/Pioneer/Items/Salvage/Mat_HeavyGunParts/BP_Item_Salvage_Mat_HeavyGunParts.BP_Item_Salvage_Mat_HeavyGunParts_C",
            Weight: 0.5,
            MaxStackCount: 5,
            ItemCategory: 14,
            Purpose: 12,
            CanDrop: null,
            DialogueObjectTag: "DialogueBucketParameter.Item.HeavyGunParts",
            InventoryItemTypeTags: ["Inventory.ItemType.Misc"],
            Tags: ["Online.Release.Base"],
            DropTags:
            [
                "Item.Drop.Category.Area.Security",
                "Item.Drop.Type.Salvage.GunParts",
                "Item.Drop.Type.Salvage.Material.Rare",
            ],
            DevelopmentAvailability: 2),
        new(
            TechnicalName: "Mat_Hornet_Part",
            ItemClass: "/Game/Pioneer/Items/Salvage/Mat_Hornet_Part/BP_Item_Salvage_Mat_Hornet_Part.BP_Item_Salvage_Mat_Hornet_Part_C",
            Weight: 0.75,
            MaxStackCount: 3,
            ItemCategory: 6,
            Purpose: 12,
            CanDrop: null,
            DialogueObjectTag: "DialogueBucketParameter.Item.HornetDriver",
            InventoryItemTypeTags:
            [
                "Inventory.ItemType.Throwable",
                "Inventory.ItemType.Improvised",
            ],
            Tags: ["Online.Release.Base"],
            DropTags:
            [
                "Item.Drop.Category.Area.ARC",
                "Item.Drop.Enemy.Hornet",
                "Item.Drop.Tier.High",
            ],
            DevelopmentAvailability: 2),
        new(
            TechnicalName: "Mat_Intact_Baron_Cloth",
            ItemClass: "/Game/Pioneer/Items/Salvage/Mat_Intact_Baron_Cloth/BP_Item_Salvage_Mat_Intact_Baron_Cloth.BP_Item_Salvage_Mat_Intact_Baron_Cloth_C",
            Weight: 1,
            MaxStackCount: 3,
            ItemCategory: 14,
            Purpose: 12,
            CanDrop: null,
            DialogueObjectTag: "DialogueBucketParameter.Item.ARCThermoLining",
            InventoryItemTypeTags: ["Inventory.ItemType.Misc"],
            Tags: ["Online.Release.Base"],
            DropTags:
            [
                "Item.Drop.Category.Activity.Husk",
                "Item.Drop.Tier.High",
                "Item.Drop.Category.Area.ARC.ThermoLining",
            ],
            DevelopmentAvailability: 2),
        new(
            TechnicalName: "Mat_Intact_Baron_Ingot",
            ItemClass: "/Game/Pioneer/Items/Salvage/Mat_Intact_Baron_Ingot/BP_Item_Salvage_Mat_Intact_Baron_Ingot.BP_Item_Salvage_Mat_Intact_Baron_Ingot_C",
            Weight: 1,
            MaxStackCount: 3,
            ItemCategory: 14,
            Purpose: 12,
            CanDrop: null,
            DialogueObjectTag: "DialogueBucketParameter.Item.ARCPerformanceSteel",
            InventoryItemTypeTags: ["Inventory.ItemType.Misc"],
            Tags: ["Online.Release.Base"],
            DropTags:
            [
                "Item.Drop.Category.Activity.Husk",
                "Item.Drop.Tier.High",
                "Item.Drop.Category.Area.ARC.Steel",
            ],
            DevelopmentAvailability: 2),
        new(
            TechnicalName: "Mat_Intact_Baron_Oil",
            ItemClass: "/Game/Pioneer/Items/Salvage/Mat_Intact_Baron_Oil/BP_Item_Salvage_Mat_Intact_Baron_Oil.BP_Item_Salvage_Mat_Intact_Baron_Oil_C",
            Weight: 1,
            MaxStackCount: 3,
            ItemCategory: 14,
            Purpose: 12,
            CanDrop: null,
            DialogueObjectTag: "DialogueBucketParameter.Item.ARCSyntheticResin",
            InventoryItemTypeTags: ["Inventory.ItemType.Misc"],
            Tags: ["Online.Release.Base"],
            DropTags:
            [
                "Item.Drop.Category.Activity.Husk",
                "Item.Drop.Tier.High",
                "Item.Drop.Category.Area.ARC.Resin",
            ],
            DevelopmentAvailability: 2),
        new(
            TechnicalName: "Mat_Intact_Baron_Rubber",
            ItemClass: "/Game/Pioneer/Items/Salvage/Mat_Intact_Baron_Rubber/BP_Item_Salvage_Mat_Intact_Baron_Rubber.BP_Item_Salvage_Mat_Intact_Baron_Rubber_C",
            Weight: 1,
            MaxStackCount: 3,
            ItemCategory: 14,
            Purpose: 12,
            CanDrop: null,
            DialogueObjectTag: "DialogueBucketParameter.Item.ARCFlexRubber",
            InventoryItemTypeTags: ["Inventory.ItemType.Misc"],
            Tags: ["Online.Release.Base"],
            DropTags:
            [
                "Item.Drop.Category.Activity.Husk",
                "Item.Drop.Tier.High",
                "Item.Drop.Category.Area.ARC.FlexRubber",
            ],
            DevelopmentAvailability: 2),
        new(
            TechnicalName: "Mat_Junk_2",
            ItemClass: "/Game/Pioneer/Items/Salvage/Mat_Junk_2/BP_Item_Salvage_Mat_Junk_2.BP_Item_Salvage_Mat_Junk_2_C",
            Weight: 0.1,
            MaxStackCount: 15,
            ItemCategory: 2,
            Purpose: 12,
            CanDrop: null,
            DialogueObjectTag: "DialogueBucketParameter.Item.ExpiredPasta",
            InventoryItemTypeTags:
            [
                "Inventory.ItemType.Consumable",
                "Inventory.ItemType.Improvised",
                "Inventory.ItemType.Misc.Trinket",
            ],
            Tags:
            [
                "FE.Actors.RaiderDen.Item.Shelf",
                "Online.Release.Base",
            ],
            DropTags:
            [
                "Item.Drop.Type.Salvage.Trinket",
                "Item.Drop.Category.Area.Residential",
                "Item.Drop.Category.Area.Commercial",
                "Item.Drop.Tier.Mid",
            ],
            DevelopmentAvailability: 2),
        new(
            TechnicalName: "Mat_Junk_3",
            ItemClass: "/Game/Pioneer/Items/Salvage/Mat_Junk_3/BP_Item_Salvage_Mat_Junk_3.BP_Item_Salvage_Mat_Junk_3_C",
            Weight: 0.2,
            MaxStackCount: 15,
            ItemCategory: 2,
            Purpose: 12,
            CanDrop: null,
            DialogueObjectTag: "DialogueBucketParameter.Item.BloatedTunaCan",
            InventoryItemTypeTags:
            [
                "Inventory.ItemType.Consumable",
                "Inventory.ItemType.Improvised",
                "Inventory.ItemType.Misc.Trinket",
            ],
            Tags:
            [
                "FE.Actors.RaiderDen.Item.Shelf",
                "ItemSize.Small",
                "Online.Release.Base",
            ],
            DropTags:
            [
                "Item.Drop.Type.Salvage.Trinket",
                "Item.Drop.Category.Area.Residential",
                "Item.Drop.Category.Area.Commercial",
                "Item.Drop.Tier.Mid",
            ],
            DevelopmentAvailability: 2),
        new(
            TechnicalName: "Mat_RollBot_Damaged_Part",
            ItemClass: "/Game/Pioneer/Items/Salvage/Mat_RollBot_Damaged_Part/BP_Item_Salvage_Mat_RollBot_Damaged_Part.BP_Item_Salvage_Mat_RollBot_Damaged_Part_C",
            Weight: 1,
            MaxStackCount: 3,
            ItemCategory: 14,
            Purpose: 12,
            CanDrop: null,
            DialogueObjectTag: "DialogueBucketParameter.Item.DamagedFireballBurner",
            InventoryItemTypeTags: ["Inventory.ItemType.Misc"],
            Tags: ["Online.Release.Base"],
            DropTags:
            [
                "Item.Drop.Category.Area.ARC",
                "Item.Drop.Tier.Low",
                "Item.Drop.Enemy.Fireball",
            ],
            DevelopmentAvailability: 2),
    ];

    public static IReadOnlyDictionary<string, SalvageBatchFifteenItemDefinition> ByTechnicalName { get; } =
        Items.ToDictionary(item => item.TechnicalName, StringComparer.Ordinal);
}
