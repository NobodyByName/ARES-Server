namespace Ares.Structs.Game.Inventory;

/// <summary>
/// Extracted data-asset properties for a salvage item (<c>DA_Item_Salvage_*</c>).
/// Absent or undecoded properties remain <see langword="null"/>.
/// </summary>
public sealed record SalvageItemDataDefinition(
    string TechnicalName,
    string ItemClass,
    double Weight,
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
/// Catalog of the 10 extracted salvage item definitions sourced from
/// <c>next-batch-salvage-2.json</c>.
/// </summary>
public static class SalvageBatchTwoDefinitions
{
    public static IReadOnlyList<SalvageItemDataDefinition> Items { get; } =
    [
        new SalvageItemDataDefinition(
            TechnicalName: "ArchiveDeskLamp",
            ItemClass: "/Game/Pioneer/Items/Salvage/ArchiveDeskLamp/BP_Item_Salvage_ArchiveDeskLamp.BP_Item_Salvage_ArchiveDeskLamp_C",
            Weight: 0.5,
            MaxStackCount: null,
            ItemCategory: 14,
            Purpose: 12,
            CanDrop: null,
            DialogueObjectTag: "DialogueBucketParameter.Item.ArchiveDeskLamp",
            InventoryItemTypeTags: ["Inventory.ItemType.Misc.Trinket"],
            Tags: ["Online.Release.2.0", "FE.Actors.RaiderDen.Item.Shelf"],
            DropTags:
            [
                "Item.Drop.Category.Area.Commercial",
                "Item.Drop.Category.Area.Residential",
                "Item.Drop.Type.Salvage.Trinket",
                "Item.Drop.Tier.High",
            ],
            DevelopmentAvailability: 2),
        new SalvageItemDataDefinition(
            TechnicalName: "AscensionFragments",
            ItemClass: "/Game/Pioneer/Items/Salvage/AscensionFragments/BP_Item_Salvage_AscensionFragments.BP_Item_Salvage_AscensionFragments_C",
            Weight: 0.5,
            MaxStackCount: 50,
            ItemCategory: 14,
            Purpose: 12,
            CanDrop: false,
            DialogueObjectTag: "DialogueBucketParameter.Item.AmplifiedFragments",
            InventoryItemTypeTags: ["Inventory.ItemType.Misc"],
            Tags: ["Online.Release.2.0"],
            DropTags: null,
            DevelopmentAvailability: 2),
        new SalvageItemDataDefinition(
            TechnicalName: "AscensionMaterial1",
            ItemClass: "/Game/Pioneer/Items/Salvage/AscensionMaterial1/BP_Item_Salvage_AscensionMaterial1.BP_Item_Salvage_AscensionMaterial1_C",
            Weight: 0.5,
            MaxStackCount: 3,
            ItemCategory: 14,
            Purpose: 12,
            CanDrop: null,
            DialogueObjectTag: "DialogueBucketParameter.Item.PropellantValveAssembly",
            InventoryItemTypeTags: ["Inventory.ItemType.Misc"],
            Tags: ["Online.Release.2.0"],
            DropTags:
            [
                "Item.Drop.Category.Area.Frigate",
                "Item.Drop.Category.Area.Collector",
                "Item.Drop.Tier.Low",
                "Item.Drop.Type.Salvage.Ascension.Upgrade",
            ],
            DevelopmentAvailability: 2),
        new SalvageItemDataDefinition(
            TechnicalName: "AscensionMaterial2",
            ItemClass: "/Game/Pioneer/Items/Salvage/AscensionMaterial2/BP_Item_Salvage_AscensionMaterial2.BP_Item_Salvage_AscensionMaterial2_C",
            Weight: 0.5,
            MaxStackCount: 3,
            ItemCategory: 14,
            Purpose: 12,
            CanDrop: null,
            DialogueObjectTag: "DialogueBucketParameter.Item.PressureRegulator",
            InventoryItemTypeTags: ["Inventory.ItemType.Misc"],
            Tags: ["Online.Release.2.0"],
            DropTags:
            [
                "Item.Drop.Category.Area.Frigate",
                "Item.Drop.Category.Area.Collector",
                "Item.Drop.Tier.Low",
                "Item.Drop.Type.Salvage.Ascension.Upgrade",
            ],
            DevelopmentAvailability: 2),
        new SalvageItemDataDefinition(
            TechnicalName: "AscensionMaterial3",
            ItemClass: "/Game/Pioneer/Items/Salvage/AscensionMaterial3/BP_Item_Salvage_AscensionMaterial3.BP_Item_Salvage_AscensionMaterial3_C",
            Weight: 0.5,
            MaxStackCount: 3,
            ItemCategory: 14,
            Purpose: 12,
            CanDrop: null,
            DialogueObjectTag: "DialogueBucketParameter.Item.FlutedRotorCore",
            InventoryItemTypeTags: ["Inventory.ItemType.Misc"],
            Tags: ["Online.Release.2.0"],
            DropTags:
            [
                "Item.Drop.Category.Area.Frigate",
                "Item.Drop.Category.Area.Collector",
                "Item.Drop.Tier.Low",
                "Item.Drop.Type.Salvage.Ascension.Upgrade",
            ],
            DevelopmentAvailability: 2),
        new SalvageItemDataDefinition(
            TechnicalName: "AscensionMaterial4",
            ItemClass: "/Game/Pioneer/Items/Salvage/AscensionMaterial4/BP_Item_Salvage_AscensionMaterial4.BP_Item_Salvage_AscensionMaterial4_C",
            Weight: 0.5,
            MaxStackCount: 3,
            ItemCategory: 14,
            Purpose: 12,
            CanDrop: null,
            DialogueObjectTag: "DialogueBucketParameter.Item.PneumaticActuator",
            InventoryItemTypeTags: ["Inventory.ItemType.Misc"],
            Tags: ["Online.Release.2.0"],
            DropTags:
            [
                "Item.Drop.Category.Area.Frigate",
                "Item.Drop.Category.Area.Collector",
                "Item.Drop.Tier.Low",
                "Item.Drop.Type.Salvage.Ascension.Upgrade",
            ],
            DevelopmentAvailability: 2),
        new SalvageItemDataDefinition(
            TechnicalName: "Baton_01",
            ItemClass: "/Game/Pioneer/Items/Salvage/Baton_01/BP_Item_Salvage_Baton_01.BP_Item_Salvage_Baton_01_C",
            Weight: 0.8,
            MaxStackCount: 3,
            ItemCategory: 14,
            Purpose: 12,
            CanDrop: null,
            DialogueObjectTag: "DialogueBucketParameter.Item.BrokenBaton",
            InventoryItemTypeTags: ["Inventory.ItemType.Misc"],
            Tags: ["Online.Release.Base"],
            DropTags:
            [
                "Item.Drop.Type.Salvage.Recyclables",
                "Item.Drop.Category.Area.Security",
                "Item.Drop.Tier.Low",
            ],
            DevelopmentAvailability: 2),
        new SalvageItemDataDefinition(
            TechnicalName: "Battery",
            ItemClass: "/Game/Pioneer/Items/Salvage/Battery/BP_Item_Salvage_Battery.BP_Item_Salvage_Battery_C",
            Weight: 0.25,
            MaxStackCount: 15,
            ItemCategory: 14,
            Purpose: 12,
            CanDrop: null,
            DialogueObjectTag: "DialogueBucketParameter.Item.Battery",
            InventoryItemTypeTags: ["Inventory.ItemType.Misc"],
            Tags: ["Online.Release.Base"],
            DropTags:
            [
                "Item.Drop.Category.Area.Electrical",
                "Item.Drop.Category.Area.Technological",
                "Item.Drop.Type.Salvage.Material.Uncommon",
            ],
            DevelopmentAvailability: 2),
        new SalvageItemDataDefinition(
            TechnicalName: "BicyclePump_01",
            ItemClass: "/Game/Pioneer/Items/Salvage/BicyclePump_01/BP_Item_Salvage_BicyclePump_01.BP_Item_Salvage_BicyclePump_01_C",
            Weight: 3,
            MaxStackCount: 3,
            ItemCategory: 14,
            Purpose: 12,
            CanDrop: null,
            DialogueObjectTag: "DialogueBucketParameter.Item.BicyclePump",
            InventoryItemTypeTags: ["Inventory.ItemType.Misc"],
            Tags: ["FE.Actors.RaiderDen.Item.Floor", "Online.Release.Base"],
            DropTags:
            [
                "Item.Drop.Type.QuestItem",
                "Item.Drop.Type.Salvage.Recyclables",
                "Item.Drop.Category.Area.Residential",
                "Item.Drop.Tier.Mid",
            ],
            DevelopmentAvailability: 2),
        new SalvageItemDataDefinition(
            TechnicalName: "BlizzardKeyItem",
            ItemClass: "/Game/Pioneer/Items/Salvage/BlizzardKeyItem/BP_Item_Salvage_BlizzardKeyItem.BP_Item_Salvage_BlizzardKeyItem_C",
            Weight: 0.5,
            MaxStackCount: null,
            ItemCategory: 14,
            Purpose: 12,
            CanDrop: null,
            DialogueObjectTag: "DialogueBucketParameter.Item.SnowHutOverrideCode",
            InventoryItemTypeTags: ["Inventory.ItemType.Misc.BlizzardKey"],
            Tags: ["Online.Release.2.9"],
            DropTags: null,
            DevelopmentAvailability: 2),
    ];
}
