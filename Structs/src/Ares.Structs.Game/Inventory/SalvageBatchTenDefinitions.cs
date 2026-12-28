namespace Ares.Structs.Game.Inventory;

/// <summary>
/// Extracted data-asset properties for a salvage item (<c>DA_Item_Salvage_*</c>).
/// Absent or undecoded properties remain <see langword="null"/>.
/// </summary>
public sealed record SalvageBatchTenItemDefinition(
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
    IReadOnlyList<string> DropTags,
    int DevelopmentAvailability);

/// <summary>
/// Catalog of the 10 extracted salvage item definitions sourced from
/// <c>next-batch-salvage-10.json</c>.
/// </summary>
public static class SalvageBatchTenDefinitions
{
    public static IReadOnlyList<SalvageBatchTenItemDefinition> Items { get; } =
    [
        new(
            TechnicalName: "FrozenTrailMat1",
            ItemClass: "/Game/Pioneer/Items/Salvage/FrozenTrailMat1/BP_Item_Salvage_FrozenTrailMat1.BP_Item_Salvage_FrozenTrailMat1_C",
            Weight: 0.5,
            MaxStackCount: 5,
            ItemCategory: 14,
            Purpose: 12,
            CanDrop: null,
            DialogueObjectTag: "DialogueBucketParameter.Item.SteelCable",
            InventoryItemTypeTags: ["Inventory.ItemType.Misc"],
            Tags: ["Online.Release.2.0"],
            DropTags:
            [
                "Item.Drop.Type.Salvage.Recyclables",
                "Item.Drop.Category.Map.FrozenTrail",
                "Item.Drop.Tier.Low",
                "Item.Drop.Category.Area.Industrial",
                "Item.Drop.Category.Area.Mechanical",
                "Item.Drop.Category.Area.Exodus",
            ],
            DevelopmentAvailability: 2),
        new(
            TechnicalName: "FrozenTrailMat2",
            ItemClass: "/Game/Pioneer/Items/Salvage/FrozenTrailMat2/BP_Item_Salvage_FrozenTrailMat2.BP_Item_Salvage_FrozenTrailMat2_C",
            Weight: 0.5,
            MaxStackCount: 5,
            ItemCategory: 14,
            Purpose: 12,
            CanDrop: null,
            DialogueObjectTag: "DialogueBucketParameter.Item.EpoxyBucket",
            InventoryItemTypeTags: ["Inventory.ItemType.Misc"],
            Tags: ["Online.Release.2.0"],
            DropTags:
            [
                "Item.Drop.Type.Salvage.Recyclables",
                "Item.Drop.Category.Map.FrozenTrail",
                "Item.Drop.Tier.Mid",
                "Item.Drop.Category.Area.Industrial",
                "Item.Drop.Category.Area.Mechanical",
                "Item.Drop.Category.Area.Exodus",
            ],
            DevelopmentAvailability: 2),
        new(
            TechnicalName: "FrozenTrailMat3",
            ItemClass: "/Game/Pioneer/Items/Salvage/FrozenTrailMat3/BP_Item_Salvage_FrozenTrailMat3.BP_Item_Salvage_FrozenTrailMat3_C",
            Weight: 0.5,
            MaxStackCount: 3,
            ItemCategory: 14,
            Purpose: 12,
            CanDrop: null,
            DialogueObjectTag: "DialogueBucketParameter.Item.InsulationRoll",
            InventoryItemTypeTags: ["Inventory.ItemType.Misc"],
            Tags: ["Online.Release.2.0"],
            DropTags:
            [
                "Item.Drop.Type.Salvage.Recyclables",
                "Item.Drop.Category.Map.FrozenTrail",
                "Item.Drop.Tier.High",
                "Item.Drop.Category.Area.Industrial",
                "Item.Drop.Category.Area.Exodus",
            ],
            DevelopmentAvailability: 2),
        new(
            TechnicalName: "FrozenTrailMechanical1",
            ItemClass: "/Game/Pioneer/Items/Salvage/FrozenTrailMechanical1/BP_Item_Salvage_FrozenTrailMechanical1.BP_Item_Salvage_FrozenTrailMechanical1_C",
            Weight: 0.5,
            MaxStackCount: 15,
            ItemCategory: 14,
            Purpose: 12,
            CanDrop: null,
            DialogueObjectTag: "DialogueBucketParameter.Item.CableStripper",
            InventoryItemTypeTags: ["Inventory.ItemType.Misc"],
            Tags: ["Online.Release.2.0"],
            DropTags:
            [
                "Item.Drop.Category.Area.Mechanical",
                "Item.Drop.Category.Area.Industrial",
                "Item.Drop.Type.Salvage.Material.Uncommon",
            ],
            DevelopmentAvailability: 2),
        new(
            TechnicalName: "FrozenTrailMechanical2",
            ItemClass: "/Game/Pioneer/Items/Salvage/FrozenTrailMechanical2/BP_Item_Salvage_FrozenTrailMechanical2.BP_Item_Salvage_FrozenTrailMechanical2_C",
            Weight: 0.5,
            MaxStackCount: 3,
            ItemCategory: 14,
            Purpose: 12,
            CanDrop: null,
            DialogueObjectTag: "DialogueBucketParameter.Item.HandDrill",
            InventoryItemTypeTags: ["Inventory.ItemType.Misc"],
            Tags: ["Online.Release.2.0"],
            DropTags:
            [
                "Item.Drop.Category.Area.Mechanical",
                "Item.Drop.Category.Area.Industrial",
                "Item.Drop.Type.Salvage.Material.Rare",
                "Item.Drop.Category.Map.FrozenTrail",
            ],
            DevelopmentAvailability: 2),
        new(
            TechnicalName: "FrozenTrailMechanical3",
            ItemClass: "/Game/Pioneer/Items/Salvage/FrozenTrailMechanical3/BP_Item_Salvage_FrozenTrailMechanical3.BP_Item_Salvage_FrozenTrailMechanical3_C",
            Weight: 0.5,
            MaxStackCount: 3,
            ItemCategory: 14,
            Purpose: 12,
            CanDrop: null,
            DialogueObjectTag: "DialogueBucketParameter.Item.LaserLevel",
            InventoryItemTypeTags: ["Inventory.ItemType.Misc"],
            Tags: ["Online.Release.2.0"],
            DropTags:
            [
                "Item.Drop.Category.Area.Mechanical",
                "Item.Drop.Category.Area.Industrial",
                "Item.Drop.Category.Map.FrozenTrail",
                "Item.Drop.Type.Salvage.Recyclables",
                "Item.Drop.Tier.High",
            ],
            DevelopmentAvailability: 2),
        new(
            TechnicalName: "FrozenTrailMechanical4",
            ItemClass: "/Game/Pioneer/Items/Salvage/FrozenTrailMechanical4/BP_Item_Salvage_FrozenTrailMechanical4.BP_Item_Salvage_FrozenTrailMechanical4_C",
            Weight: 0.5,
            MaxStackCount: 3,
            ItemCategory: 14,
            Purpose: 12,
            CanDrop: null,
            DialogueObjectTag: "DialogueBucketParameter.Item.RadialPress",
            InventoryItemTypeTags: ["Inventory.ItemType.Misc"],
            Tags: ["Online.Release.2.0"],
            DropTags:
            [
                "Item.Drop.Category.Area.Mechanical",
                "Item.Drop.Category.Area.Industrial",
                "Item.Drop.Category.Map.FrozenTrail",
                "Item.Drop.Type.Salvage.Material.Epic",
            ],
            DevelopmentAvailability: 2),
        new(
            TechnicalName: "FrozenTrailObservatoryKey_01",
            ItemClass: "/Game/Pioneer/Items/Salvage/FrozenTrailObservatoryKey1/BP_Item_Salvage_FrozenTrailObservatoryKey_01.BP_Item_Salvage_FrozenTrailObservatoryKey_01_C",
            Weight: null,
            MaxStackCount: null,
            ItemCategory: 14,
            Purpose: 12,
            CanDrop: null,
            DialogueObjectTag: "DialogueBucketParameter.Item.PendolaPassObservatoryKey",
            InventoryItemTypeTags: ["Inventory.ItemType.Misc"],
            Tags: ["Online.Release.2.0"],
            DropTags:
            [
                "Item.Drop.Type.Salvage.Material.UtilityKey",
                "Item.Drop.Rarity.04Epic",
                "Item.Drop.Type.Salvage.Key.FrozenTrail",
            ],
            DevelopmentAvailability: 2),
        new(
            TechnicalName: "FrozenTrailRailYardKey_01",
            ItemClass: "/Game/Pioneer/Items/Salvage/FrozenTrailRailYardKey1/BP_Item_Salvage_FrozenTrailRailYardKey_01.BP_Item_Salvage_FrozenTrailRailYardKey_01_C",
            Weight: null,
            MaxStackCount: null,
            ItemCategory: 14,
            Purpose: 12,
            CanDrop: null,
            DialogueObjectTag: "DialogueBucketParameter.Item.PendolaPassRailyardKey",
            InventoryItemTypeTags: ["Inventory.ItemType.Misc"],
            Tags: ["Online.Release.2.0"],
            DropTags:
            [
                "Item.Drop.Type.Salvage.Material.UtilityKey",
                "Item.Drop.Rarity.03Rare",
                "Item.Drop.Type.Salvage.Key.FrozenTrail",
            ],
            DevelopmentAvailability: 2),
        new(
            TechnicalName: "FrozenTrailTech1",
            ItemClass: "/Game/Pioneer/Items/Salvage/FrozenTrailTech1/BP_Item_Salvage_FrozenTrailTech1.BP_Item_Salvage_FrozenTrailTech1_C",
            Weight: 0.5,
            MaxStackCount: 5,
            ItemCategory: 14,
            Purpose: 12,
            CanDrop: null,
            DialogueObjectTag: "DialogueBucketParameter.Item.MiniPump",
            InventoryItemTypeTags: ["Inventory.ItemType.Misc"],
            Tags: ["Online.Release.2.0"],
            DropTags:
            [
                "Item.Drop.Category.Area.Technological",
                "Item.Drop.Category.Area.Electrical",
                "Item.Drop.Type.Salvage.Recyclables",
            ],
            DevelopmentAvailability: 2),
    ];

    public static IReadOnlyDictionary<string, SalvageBatchTenItemDefinition> ByTechnicalName { get; } =
        Items.ToDictionary(item => item.TechnicalName, StringComparer.Ordinal);
}
