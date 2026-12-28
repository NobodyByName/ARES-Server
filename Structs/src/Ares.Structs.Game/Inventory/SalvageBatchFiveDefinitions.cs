namespace Ares.Structs.Game.Inventory;

/// <summary>
/// Extracted data-asset properties for a salvage item (<c>DA_Item_Salvage_*</c>).
/// Absent or undecoded properties remain <see langword="null"/>.
/// </summary>
public sealed record SalvageBatchFiveItemDefinition(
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
/// Catalog of the 10 extracted salvage item definitions sourced from
/// <c>next-batch-salvage-5.json</c>.
/// </summary>
public static class SalvageBatchFiveDefinitions
{
    public static IReadOnlyList<SalvageBatchFiveItemDefinition> Items { get; } =
    [
        new SalvageBatchFiveItemDefinition(
            TechnicalName: "Collector1",
            ItemClass: "/Game/Pioneer/Items/Salvage/Collector1/BP_Item_Salvage_Collector1.BP_Item_Salvage_Collector1_C",
            Weight: 0.5,
            MaxStackCount: null,
            ItemCategory: 14,
            Purpose: 12,
            CanDrop: null,
            DialogueObjectTag: "DialogueBucketParameter.Item.EmperorModulator",
            InventoryItemTypeTags: ["Inventory.ItemType.Misc"],
            Tags: ["Online.Release.2.0"],
            DropTags:
            [
                "Item.Drop.Category.Area.Collector",
                "Item.Drop.Type.Salvage.Material.Legendary",
            ],
            DevelopmentAvailability: 2),
        new SalvageBatchFiveItemDefinition(
            TechnicalName: "CollectorKeyComponent_01",
            ItemClass: "/Game/Pioneer/Items/Salvage/CollectorKeyComponent_01/BP_Item_Salvage_CollectorKeyComponent_01.BP_Item_Salvage_CollectorKeyComponent_01_C",
            Weight: null,
            MaxStackCount: null,
            ItemCategory: 14,
            Purpose: 12,
            CanDrop: null,
            DialogueObjectTag: "DialogueBucketParameter.Item.ARCPlatedCoupler",
            InventoryItemTypeTags: ["Inventory.ItemType.Misc"],
            Tags: ["Online.Release.2.0"],
            DropTags: ["Item.Drop.Type.Salvage.CollectorKeyPart"],
            DevelopmentAvailability: 2),
        new SalvageBatchFiveItemDefinition(
            TechnicalName: "CollectorKeyComponent_02",
            ItemClass: "/Game/Pioneer/Items/Salvage/CollectorKeyComponent_02/BP_Item_Salvage_CollectorKeyComponent_02.BP_Item_Salvage_CollectorKeyComponent_02_C",
            Weight: null,
            MaxStackCount: null,
            ItemCategory: 14,
            Purpose: 12,
            CanDrop: null,
            DialogueObjectTag: "DialogueBucketParameter.Item.ARCInsulatedCoupler",
            InventoryItemTypeTags: ["Inventory.ItemType.Misc"],
            Tags: ["Online.Release.2.0"],
            DropTags: ["Item.Drop.Type.Salvage.CollectorKeyPart"],
            DevelopmentAvailability: 2),
        new SalvageBatchFiveItemDefinition(
            TechnicalName: "CollectorKeyComponent_03",
            ItemClass: "/Game/Pioneer/Items/Salvage/CollectorKeyComponent_03/BP_Item_Salvage_CollectorKeyComponent_03.BP_Item_Salvage_CollectorKeyComponent_03_C",
            Weight: 0.5,
            MaxStackCount: null,
            ItemCategory: 14,
            Purpose: 12,
            CanDrop: null,
            DialogueObjectTag: "DialogueBucketParameter.Item.ARCConductiveCoupler",
            InventoryItemTypeTags: ["Inventory.ItemType.Misc"],
            Tags: ["Online.Release.2.0"],
            DropTags: ["Item.Drop.Type.Salvage.CollectorKeyPart"],
            DevelopmentAvailability: 2),
        new SalvageBatchFiveItemDefinition(
            TechnicalName: "CollectorKey_01",
            ItemClass: "/Game/Pioneer/Items/Salvage/CollectorKey_01/BP_Item_Salvage_CollectorKey_01.BP_Item_Salvage_CollectorKey_01_C",
            Weight: 0.5,
            MaxStackCount: null,
            ItemCategory: 14,
            Purpose: 12,
            CanDrop: false,
            DialogueObjectTag: "DialogueBucketParameter.Item.EmperorGatewayConduit",
            InventoryItemTypeTags: ["Inventory.ItemType.Misc"],
            Tags: ["Online.Release.2.0"],
            DropTags: null,
            DevelopmentAvailability: 2),
        new SalvageBatchFiveItemDefinition(
            TechnicalName: "ComfortablePillow_01",
            ItemClass: "/Game/Pioneer/Items/Salvage/ComfortablePillow_01/BP_Item_Salvage_ComfortablePillow_01.BP_Item_Salvage_ComfortablePillow_01_C",
            Weight: 0.3,
            MaxStackCount: 3,
            ItemCategory: 14,
            Purpose: 12,
            CanDrop: null,
            DialogueObjectTag: "DialogueBucketParameter.Item.VeryComfortablePillow",
            InventoryItemTypeTags: ["Inventory.ItemType.Misc.Trinket"],
            Tags: ["Online.Release.Base", "FE.Actors.RaiderDen.Item.Bed.Pillow"],
            DropTags:
            [
                "Item.Drop.Type.Salvage.Trinket",
                "Item.Drop.Category.Area.Residential",
                "Item.Drop.Tier.High",
                "Item.Drop.Type.Salvage.UpgradeItems",
            ],
            DevelopmentAvailability: 2),
        new SalvageBatchFiveItemDefinition(
            TechnicalName: "CommonAscensionModule",
            ItemClass: "/Game/Pioneer/Items/Salvage/CommonAscensionModule/BP_Item_Salvage_CommonAscensionModule.BP_Item_Salvage_CommonAscensionModule_C",
            Weight: 0.5,
            MaxStackCount: null,
            ItemCategory: 14,
            Purpose: 12,
            CanDrop: null,
            DialogueObjectTag: "DialogueBucketParameter.Item.AmplificationModuleMKI",
            InventoryItemTypeTags: ["Inventory.ItemType.Misc"],
            Tags: ["Online.Release.2.0"],
            DropTags:
            [
                "Item.Drop.Category.Area.Frigate",
                "Item.Drop.Category.Area.Collector",
                "Item.Drop.Type.Salvage.Ascension.Module",
                "Item.Drop.Rarity.01Common",
            ],
            DevelopmentAvailability: 2),
        new SalvageBatchFiveItemDefinition(
            TechnicalName: "Community_Event_TT1_Bunker_Key",
            ItemClass: "/Game/Pioneer/Items/Salvage/Community_Event_TT1_Bunker_Key/BP_Item_Salvage_Community_Event_TT1_Bunker_Key.BP_Item_Salvage_Community_Event_TT1_Bunker_Key_C",
            Weight: 0.01,
            MaxStackCount: null,
            ItemCategory: 14,
            Purpose: 12,
            CanDrop: false,
            DialogueObjectTag: "DialogueBucketParameter.Item.BunkerKey",
            InventoryItemTypeTags: ["Inventory.ItemType.Misc"],
            Tags: ["Online.Release.Base"],
            DropTags:
            [
                "Item.Drop.Type.Salvage.Material.UtilityKey",
                "Item.Drop.Type.Salvage.Key.Spaceport",
                "Item.Drop.Rarity.04Epic",
            ],
            DevelopmentAvailability: 2),
        new SalvageBatchFiveItemDefinition(
            TechnicalName: "ComplexGunParts",
            ItemClass: "/Game/Pioneer/Items/Salvage/ComplexGunParts/BP_Item_Salvage_ComplexGunParts.BP_Item_Salvage_ComplexGunParts_C",
            Weight: 1,
            MaxStackCount: 3,
            ItemCategory: 14,
            Purpose: 12,
            CanDrop: null,
            DialogueObjectTag: "DialogueBucketParameter.Item.ComplexGunParts",
            InventoryItemTypeTags: ["Inventory.ItemType.Misc"],
            Tags: ["Online.Release.Base"],
            DropTags:
            [
                "Item.Drop.Category.Area.Security",
                "Item.Drop.Type.Salvage.Material.Epic",
                "Item.Drop.Type.Salvage.GunParts",
            ],
            DevelopmentAvailability: 2),
        new SalvageBatchFiveItemDefinition(
            TechnicalName: "Coolant",
            ItemClass: "/Game/Pioneer/Items/Salvage/Coolant/BP_Item_Salvage_Coolant.BP_Item_Salvage_Coolant_C",
            Weight: 2,
            MaxStackCount: 3,
            ItemCategory: 14,
            Purpose: 12,
            CanDrop: null,
            DialogueObjectTag: "DialogueBucketParameter.Item.Coolant",
            InventoryItemTypeTags: ["Inventory.ItemType.Misc"],
            Tags: ["Online.Release.Base"],
            DropTags:
            [
                "Item.Drop.Category.Area.Mechanical",
                "Item.Drop.Type.Salvage.Recyclables",
                "Item.Drop.Tier.Mid",
            ],
            DevelopmentAvailability: 2),
    ];
}
