namespace Ares.Structs.Game.Inventory;

/// <summary>
/// Extracted data-asset properties for a salvage item (<c>DA_Item_Salvage_*</c>)
/// sourced from <c>next-batch-salvage-6.json</c>.
/// Absent or undecoded properties remain explicitly <see langword="null"/>.
/// </summary>
/// <param name="TechnicalName">Folder/item identifier key from the game archives.</param>
/// <param name="DataAssetPath">Package path of the item data asset.</param>
/// <param name="ItemClass">Full class path of the item blueprint.</param>
/// <param name="DefaultPickupMesh">Object path of <c>DefaultPickupMesh</c>.</param>
/// <param name="MaterialOverrides">Object paths from <c>MaterialOverrides</c>, or <see langword="null"/> when omitted.</param>
/// <param name="DialogueObjectTag">Dialogue object tag from <c>DialogueObjectTag.TagName</c>.</param>
/// <param name="Weight">Item weight, or <see langword="null"/> when omitted.</param>
/// <param name="MaxStackCount">Maximum stack count (<c>MaxStackCount</c>), or <see langword="null"/> when omitted.</param>
/// <param name="CanDrop">Whether the item can be dropped (<c>CanDrop</c>), or <see langword="null"/> when omitted.</param>
/// <param name="ItemCategory">Raw <c>ItemCategory</c> enum value.</param>
/// <param name="Purpose">Raw <c>Purpose</c> enum value.</param>
/// <param name="DevelopmentAvailability">Raw <c>DevelopmentAvailability</c> enum value.</param>
/// <param name="InventoryItemTypeTags">Inventory item type tags.</param>
/// <param name="Tags">Asset tags from <c>Tags</c>.</param>
/// <param name="DropTags">Drop tags from <c>DropTags</c>.</param>
/// <param name="StaticLootAvoidGroups">Static loot avoid group tags, or <see langword="null"/> when omitted.</param>
public sealed record SalvageBatchSixItemDefinition(
    string TechnicalName,
    string DataAssetPath,
    string ItemClass,
    string DefaultPickupMesh,
    IReadOnlyList<string>? MaterialOverrides,
    string DialogueObjectTag,
    double? Weight,
    int? MaxStackCount,
    bool? CanDrop,
    int ItemCategory,
    int Purpose,
    int DevelopmentAvailability,
    IReadOnlyList<string> InventoryItemTypeTags,
    IReadOnlyList<string> Tags,
    IReadOnlyList<string> DropTags,
    IReadOnlyList<string>? StaticLootAvoidGroups);

/// <summary>
/// Catalog of the 10 extracted <c>DA_Item_Salvage_*</c> definitions sourced from
/// <c>next-batch-salvage-6.json</c>.
/// </summary>
public static class SalvageBatchSixCatalog
{
    public static IReadOnlyList<SalvageBatchSixItemDefinition> Items { get; } =
    [
        new SalvageBatchSixItemDefinition(
            TechnicalName: "CoolingCoil",
            DataAssetPath: "/Game/Pioneer/Items/Salvage/CoolingCoil/DA_Item_Salvage_CoolingCoil",
            ItemClass: "/Game/Pioneer/Items/Salvage/CoolingCoil/BP_Item_Salvage_CoolingCoil.BP_Item_Salvage_CoolingCoil_C",
            DefaultPickupMesh: "/Game/Pioneer/Items/Salvage/CoolingCoil/SM_CoolingCoil_01_A.SM_CoolingCoil_01_A",
            MaterialOverrides: null,
            DialogueObjectTag: "DialogueBucketParameter.Item.CoolingCoil",
            Weight: 2,
            MaxStackCount: 3,
            CanDrop: null,
            ItemCategory: 14,
            Purpose: 12,
            DevelopmentAvailability: 2,
            InventoryItemTypeTags: ["Inventory.ItemType.Misc"],
            Tags: ["Online.Release.Base"],
            DropTags:
            [
                "Item.Drop.Type.Salvage.Recyclables",
                "Item.Drop.Category.Area.Industrial",
                "Item.Drop.Tier.Mid",
            ],
            StaticLootAvoidGroups: ["Item.Drop.Type.Salvage.Recyclables"]),
        new SalvageBatchSixItemDefinition(
            TechnicalName: "CoolingFan",
            DataAssetPath: "/Game/Pioneer/Items/Salvage/CoolingFan/DA_Item_Salvage_CoolingFan",
            ItemClass: "/Game/Pioneer/Items/Salvage/CoolingFan/BP_Item_Salvage_CoolingFan.BP_Item_Salvage_CoolingFan_C",
            DefaultPickupMesh: "/Game/Pioneer/Items/Salvage/CoolingFan/SM_CoolingFan_01_A.SM_CoolingFan_01_A",
            MaterialOverrides: null,
            DialogueObjectTag: "DialogueBucketParameter.Item.CoolingFan",
            Weight: 3,
            MaxStackCount: 3,
            CanDrop: null,
            ItemCategory: 14,
            Purpose: 12,
            DevelopmentAvailability: 2,
            InventoryItemTypeTags: ["Inventory.ItemType.Misc"],
            Tags: ["Online.Release.Base"],
            DropTags:
            [
                "Item.Drop.Type.Salvage.Recyclables",
                "Item.Drop.Category.Area.Technological",
                "Item.Drop.Tier.High",
            ],
            StaticLootAvoidGroups: ["Item.Drop.Type.Salvage.Recyclables"]),
        new SalvageBatchSixItemDefinition(
            TechnicalName: "Corrupted_ARC_Part_01",
            DataAssetPath: "/Game/Pioneer/Items/Salvage/Corrupted_ARC_Part_01/DA_Item_Salvage_Corrupted_ARC_Part_01",
            ItemClass: "/Game/Pioneer/Items/Salvage/Corrupted_ARC_Part_01/BP_Item_Salvage_Corrupted_ARC_Part_01.BP_Item_Salvage_Corrupted_ARC_Part_01_C",
            DefaultPickupMesh: "/Game/Pioneer/Items/Shared/Corrupted_ARC_Part_01/SM_Corrupted_PowerConverter_A.SM_Corrupted_PowerConverter_A",
            MaterialOverrides: null,
            DialogueObjectTag: "DialogueBucketParameter.Item.GlitchedWaspPowerConverter",
            Weight: 0.5,
            MaxStackCount: null,
            CanDrop: null,
            ItemCategory: 14,
            Purpose: 12,
            DevelopmentAvailability: 2,
            InventoryItemTypeTags: ["Inventory.ItemType.Misc.Trinket"],
            Tags: ["Online.Release.1.42"],
            DropTags: ["Item.Drop.Type.Project.CorruptedARC"],
            StaticLootAvoidGroups: null),
        new SalvageBatchSixItemDefinition(
            TechnicalName: "Corrupted_ARC_Part_02",
            DataAssetPath: "/Game/Pioneer/Items/Salvage/Corrupted_ARC_Part_02/DA_Item_Salvage_Corrupted_ARC_Part_02",
            ItemClass: "/Game/Pioneer/Items/Salvage/Corrupted_ARC_Part_02/BP_Item_Salvage_Corrupted_ARC_Part_02.BP_Item_Salvage_Corrupted_ARC_Part_02_C",
            DefaultPickupMesh: "/Game/Pioneer/Items/Shared/Corrupted_ARC_Part_01/SM_Corrupted_InfraredTransmitter_A.SM_Corrupted_InfraredTransmitter_A",
            MaterialOverrides: null,
            DialogueObjectTag: "DialogueBucketParameter.Item.GlitchedWaspTransmitter",
            Weight: 0.5,
            MaxStackCount: null,
            CanDrop: null,
            ItemCategory: 14,
            Purpose: 12,
            DevelopmentAvailability: 2,
            InventoryItemTypeTags: ["Inventory.ItemType.Misc.Trinket"],
            Tags: ["Online.Release.1.42"],
            DropTags: ["Item.Drop.Type.Project.CorruptedARC"],
            StaticLootAvoidGroups: null),
        new SalvageBatchSixItemDefinition(
            TechnicalName: "Corrupted_ARC_Part_03",
            DataAssetPath: "/Game/Pioneer/Items/Salvage/Corrupted_ARC_Part_03/DA_Item_Salvage_Corrupted_ARC_Part_03",
            ItemClass: "/Game/Pioneer/Items/Salvage/Corrupted_ARC_Part_03/BP_Item_Salvage_Corrupted_ARC_Part_03.BP_Item_Salvage_Corrupted_ARC_Part_03_C",
            DefaultPickupMesh: "/Game/Pioneer/Items/Shared/Corrupted_ARC_Part_01/SM_Corrupted_PhasedArray_A.SM_Corrupted_PhasedArray_A",
            MaterialOverrides: null,
            DialogueObjectTag: "DialogueBucketParameter.Item.GlitchedWaspPhasedArray",
            Weight: 0.5,
            MaxStackCount: null,
            CanDrop: null,
            ItemCategory: 14,
            Purpose: 12,
            DevelopmentAvailability: 2,
            InventoryItemTypeTags: ["Inventory.ItemType.Misc.Trinket"],
            Tags: ["Online.Release.1.42"],
            DropTags: ["Item.Drop.Type.Project.CorruptedARC"],
            StaticLootAvoidGroups: null),
        new SalvageBatchSixItemDefinition(
            TechnicalName: "Corrupted_ARC_Part_04",
            DataAssetPath: "/Game/Pioneer/Items/Salvage/Corrupted_ARC_Part_04/DA_Item_Salvage_Corrupted_ARC_Part_04",
            ItemClass: "/Game/Pioneer/Items/Salvage/Corrupted_ARC_Part_04/BP_Item_Salvage_Corrupted_ARC_Part_04.BP_Item_Salvage_Corrupted_ARC_Part_04_C",
            DefaultPickupMesh: "/Game/Pioneer/Items/Shared/Corrupted_ARC_Part_01/SM_Corrupted_LightPad_A.SM_Corrupted_LightPad_A",
            MaterialOverrides: null,
            DialogueObjectTag: "DialogueBucketParameter.Item.GlitchedWaspLightRing",
            Weight: 0.5,
            MaxStackCount: null,
            CanDrop: null,
            ItemCategory: 14,
            Purpose: 12,
            DevelopmentAvailability: 2,
            InventoryItemTypeTags: ["Inventory.ItemType.Misc.Trinket"],
            Tags: ["Online.Release.1.42"],
            DropTags: ["Item.Drop.Type.Project.CorruptedARC"],
            StaticLootAvoidGroups: null),
        new SalvageBatchSixItemDefinition(
            TechnicalName: "Corrupted_ARC_Part_05",
            DataAssetPath: "/Game/Pioneer/Items/Salvage/Corrupted_ARC_Part_05/DA_Item_Salvage_Corrupted_ARC_Part_05",
            ItemClass: "/Game/Pioneer/Items/Salvage/Corrupted_ARC_Part_05/BP_Item_Salvage_Corrupted_ARC_Part_05.BP_Item_Salvage_Corrupted_ARC_Part_05_C",
            DefaultPickupMesh: "/Game/Pioneer/Items/Shared/Corrupted_ARC_Part_01/SM_Corrupted_ARC_CircuitBoard_A.SM_Corrupted_ARC_CircuitBoard_A",
            MaterialOverrides: null,
            DialogueObjectTag: "DialogueBucketParameter.Item.GlitchedWaspCircuits",
            Weight: 0.5,
            MaxStackCount: null,
            CanDrop: null,
            ItemCategory: 14,
            Purpose: 12,
            DevelopmentAvailability: 2,
            InventoryItemTypeTags: ["Inventory.ItemType.Misc.Trinket"],
            Tags: ["Online.Release.1.42"],
            DropTags: ["Item.Drop.Type.Project.CorruptedARC"],
            StaticLootAvoidGroups: null),
        new SalvageBatchSixItemDefinition(
            TechnicalName: "CrumpledPlasticBottle",
            DataAssetPath: "/Game/Pioneer/Items/Salvage/CrumpledPlasticBottle/DA_Item_Salvage_CrumpledPlasticBottle",
            ItemClass: "/Game/Pioneer/Items/Salvage/CrumpledPlasticBottle/BP_Item_Salvage_CrumpledPlasticBottle.BP_Item_Salvage_CrumpledPlasticBottle_C",
            DefaultPickupMesh: "/Game/Pioneer/Items/Salvage/CrumpledPlasticBottle/SM_CrumpledPlasticBottle_01_A.SM_CrumpledPlasticBottle_01_A",
            MaterialOverrides: null,
            DialogueObjectTag: "DialogueBucketParameter.Item.CrumpledPlasticBottle",
            Weight: 0.8,
            MaxStackCount: 3,
            CanDrop: null,
            ItemCategory: 14,
            Purpose: 12,
            DevelopmentAvailability: 2,
            InventoryItemTypeTags: ["Inventory.ItemType.Misc"],
            Tags: ["FE.Actors.RaiderDen.Item.Floor", "Online.Release.Base"],
            DropTags:
            [
                "Item.Drop.Category.Area.Residential",
                "Item.Drop.Type.Salvage.Recyclables",
                "Item.Drop.Category.Area.Commercial",
                "Item.Drop.Tier.Low",
            ],
            StaticLootAvoidGroups: ["Item.Drop.Type.Salvage.Recyclables"]),
        new SalvageBatchSixItemDefinition(
            TechnicalName: "DamControlledAccessZoneKey",
            DataAssetPath: "/Game/Pioneer/Items/Salvage/DamControlledAccessZoneKey/DA_Item_Salvage_DamControlledAccessZoneKey",
            ItemClass: "/Game/Pioneer/Items/Salvage/DamControlledAccessZoneKey/BP_Item_Salvage_DamControlledAccessZoneKey.BP_Item_Salvage_DamControlledAccessZoneKey_C",
            DefaultPickupMesh: "/Game/Pioneer/Items/Shared/RaiderKey_01/SM_RaiderKey_01_A.SM_RaiderKey_01_A",
            MaterialOverrides: ["/Game/Pioneer/Items/Shared/RaiderKey_01/MI_RaiderKey_01_D.MI_RaiderKey_01_D"],
            DialogueObjectTag: "DialogueBucketParameter.Item.DamControlledAccessZoneKey",
            Weight: null,
            MaxStackCount: null,
            CanDrop: null,
            ItemCategory: 14,
            Purpose: 12,
            DevelopmentAvailability: 2,
            InventoryItemTypeTags: ["Inventory.ItemType.Misc"],
            Tags: ["Online.Release.1.17"],
            DropTags:
            [
                "Item.Drop.Type.Salvage.Material.UtilityKey",
                "Item.Drop.Type.Salvage.Key.TheDam",
                "Item.Drop.Rarity.03Rare",
            ],
            StaticLootAvoidGroups:
            [
                "Item.Drop.Type.Salvage.Key",
                "Item.Drop.Type.Consumable",
                "Item.Drop.Type.Equipment",
            ]),
        new SalvageBatchSixItemDefinition(
            TechnicalName: "DamagedHeatSink",
            DataAssetPath: "/Game/Pioneer/Items/Salvage/DamagedHeatSink/DA_Item_Salvage_DamagedHeatSink",
            ItemClass: "/Game/Pioneer/Items/Salvage/DamagedHeatSink/BP_Item_Salvage_DamagedHeatSink.BP_Item_Salvage_DamagedHeatSink_C",
            DefaultPickupMesh: "/Game/Pioneer/Items/Salvage/DamagedHeatSink/SM_HeatSink_01_A.SM_HeatSink_01_A",
            MaterialOverrides: null,
            DialogueObjectTag: "DialogueBucketParameter.Item.DamagedHeatSink",
            Weight: 2,
            MaxStackCount: 3,
            CanDrop: null,
            ItemCategory: 14,
            Purpose: 12,
            DevelopmentAvailability: 2,
            InventoryItemTypeTags: ["Inventory.ItemType.Misc"],
            Tags: ["Online.Release.Base"],
            DropTags:
            [
                "Item.Drop.Type.Salvage.Recyclables",
                "Item.Drop.Category.Area.Technological",
                "Item.Drop.Tier.Mid",
            ],
            StaticLootAvoidGroups: ["Item.Drop.Type.Salvage.Recyclables"]),
    ];
}
