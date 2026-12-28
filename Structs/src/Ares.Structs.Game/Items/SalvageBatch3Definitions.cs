using System.Collections.Frozen;

namespace Ares.Structs.Game.Items;

/// <summary>
/// Extracted salvage item metadata from Arc Raiders <c>DA_Item_Salvage_*</c> assets (batch 3).
/// Fields not present in the extracted package data are explicitly <see langword="null" />.
/// </summary>
public sealed record SalvageBatch3ItemDefinition(
    string AssetName,
    string PackagePath,
    double? Weight,
    int? MaxStackCount,
    int ItemCategory,
    int Purpose,
    bool? CanDrop,
    int DevelopmentAvailability,
    string DialogueObjectTag,
    IReadOnlyList<string>? DropTags,
    IReadOnlyList<string> Tags,
    IReadOnlyList<string> InventoryItemTypeTags,
    IReadOnlyList<string>? StaticLootAvoidGroups);

/// <summary>
/// Verified catalog of batch 3 extracted <c>DA_Item_Salvage_*</c> definitions.
/// </summary>
public static class SalvageBatch3Catalog
{
    private static readonly SalvageBatch3ItemDefinition[] s_items =
    [
        new SalvageBatch3ItemDefinition(
            AssetName: "DA_Item_Salvage_BlizzardKeyItem_Expired",
            PackagePath: "/Game/Pioneer/Items/Salvage/BlizzardKeyItem_Expired/DA_Item_Salvage_BlizzardKeyItem_Expired",
            Weight: 0.5,
            MaxStackCount: null,
            ItemCategory: 14,
            Purpose: 12,
            CanDrop: false,
            DevelopmentAvailability: 2,
            DialogueObjectTag: "DialogueBucketParameter.Item.ExpiredOverrideCode",
            DropTags: null,
            Tags: ["Online.Release.2.9"],
            InventoryItemTypeTags: ["Inventory.ItemType.Misc.BlizzardKey"],
            StaticLootAvoidGroups: null),
        new SalvageBatch3ItemDefinition(
            AssetName: "DA_Item_Salvage_BlueGateUtilityKey1",
            PackagePath: "/Game/Pioneer/Items/Salvage/BlueGateUtilityKey1/DA_Item_Salvage_BlueGateUtilityKey1",
            Weight: null,
            MaxStackCount: null,
            ItemCategory: 14,
            Purpose: 12,
            CanDrop: null,
            DevelopmentAvailability: 2,
            DialogueObjectTag: "DialogueBucketParameter.Item.BlueGateConfiscationRoomKey",
            DropTags:
            [
                "Item.Drop.Type.Salvage.Material.UtilityKey",
                "Item.Drop.Type.Salvage.Key.BlueGate",
                "Item.Drop.Rarity.04Epic",
            ],
            Tags: ["Online.Release.Base"],
            InventoryItemTypeTags: ["Inventory.ItemType.Misc"],
            StaticLootAvoidGroups:
            [
                "Item.Drop.Type.Salvage.Key",
                "Item.Drop.Type.Consumable",
                "Item.Drop.Type.Equipment",
            ]),
        new SalvageBatch3ItemDefinition(
            AssetName: "DA_Item_Salvage_BlueGateUtilityKey2",
            PackagePath: "/Game/Pioneer/Items/Salvage/BlueGateUtilityKey2/DA_Item_Salvage_BlueGateUtilityKey2",
            Weight: null,
            MaxStackCount: null,
            ItemCategory: 14,
            Purpose: 12,
            CanDrop: null,
            DevelopmentAvailability: 2,
            DialogueObjectTag: "DialogueBucketParameter.Item.BlueGateCommsTowerOfficeKey",
            DropTags:
            [
                "Item.Drop.Type.Salvage.Material.UtilityKey",
                "Item.Drop.Type.Salvage.Key.BlueGate",
                "Item.Drop.Rarity.03Rare",
            ],
            Tags: ["Online.Release.Base"],
            InventoryItemTypeTags: ["Inventory.ItemType.Misc"],
            StaticLootAvoidGroups:
            [
                "Item.Drop.Type.Salvage.Key",
                "Item.Drop.Type.Consumable",
                "Item.Drop.Type.Equipment",
            ]),
        new SalvageBatch3ItemDefinition(
            AssetName: "DA_Item_Salvage_BlueGateUtilityKey3",
            PackagePath: "/Game/Pioneer/Items/Salvage/BlueGateUtilityKey3/DA_Item_Salvage_BlueGateUtilityKey3",
            Weight: null,
            MaxStackCount: null,
            ItemCategory: 14,
            Purpose: 12,
            CanDrop: null,
            DevelopmentAvailability: 2,
            DialogueObjectTag: "DialogueBucketParameter.Item.BlueGateVillageKey",
            DropTags:
            [
                "Item.Drop.Type.Salvage.Material.UtilityKey",
                "Item.Drop.Type.Salvage.Key.BlueGate",
                "Item.Drop.Rarity.02Uncommon",
            ],
            Tags: ["Online.Release.Base"],
            InventoryItemTypeTags: ["Inventory.ItemType.Misc"],
            StaticLootAvoidGroups:
            [
                "Item.Drop.Type.Salvage.Key",
                "Item.Drop.Type.Consumable",
                "Item.Drop.Type.Equipment",
            ]),
        new SalvageBatch3ItemDefinition(
            AssetName: "DA_Item_Salvage_BlueGateUtilityKey4",
            PackagePath: "/Game/Pioneer/Items/Salvage/BlueGateUtilityKey4/DA_Item_Salvage_BlueGateUtilityKey4",
            Weight: null,
            MaxStackCount: null,
            ItemCategory: 14,
            Purpose: 12,
            CanDrop: null,
            DevelopmentAvailability: 2,
            DialogueObjectTag: "DialogueBucketParameter.Item.BlueGateCellarKey",
            DropTags:
            [
                "Item.Drop.Type.Salvage.Material.UtilityKey",
                "Item.Drop.Type.Salvage.Key.BlueGate",
                "Item.Drop.Rarity.03Rare",
            ],
            Tags: ["Online.Release.Base"],
            InventoryItemTypeTags: ["Inventory.ItemType.Misc"],
            StaticLootAvoidGroups:
            [
                "Item.Drop.Type.Salvage.Key",
                "Item.Drop.Type.Consumable",
                "Item.Drop.Type.Equipment",
            ]),
        new SalvageBatch3ItemDefinition(
            AssetName: "DA_Item_Salvage_BrokenARCMechanism",
            PackagePath: "/Game/Pioneer/Items/Salvage/BrokenARCMechanism/DA_Item_Salvage_BrokenARCMechanism",
            Weight: null,
            MaxStackCount: 5,
            ItemCategory: 14,
            Purpose: 12,
            CanDrop: null,
            DevelopmentAvailability: 2,
            DialogueObjectTag: "DialogueBucketParameter.Item.DamagedARCMotionCore",
            DropTags:
            [
                "Item.Drop.Category.Area.ARC",
                "Item.Drop.Tier.Low",
            ],
            Tags: ["Online.Release.Base"],
            InventoryItemTypeTags: ["Inventory.ItemType.Misc"],
            StaticLootAvoidGroups: null),
        new SalvageBatch3ItemDefinition(
            AssetName: "DA_Item_Salvage_Scanner_01",
            PackagePath: "/Game/Pioneer/Items/Salvage/BrokenScanner_01/DA_Item_Salvage_Scanner_01",
            Weight: 2,
            MaxStackCount: 3,
            ItemCategory: 14,
            Purpose: 12,
            CanDrop: null,
            DevelopmentAvailability: 2,
            DialogueObjectTag: "DialogueBucketParameter.Item.CrackedBioscanner",
            DropTags:
            [
                "Item.Drop.Type.Salvage.Recyclables",
                "Item.Drop.Category.Area.Medical",
                "Item.Drop.Tier.Mid",
            ],
            Tags: ["Online.Release.Base"],
            InventoryItemTypeTags: ["Inventory.ItemType.Misc"],
            StaticLootAvoidGroups: ["Item.Drop.Type.Salvage.Recyclables"]),
        new SalvageBatch3ItemDefinition(
            AssetName: "DA_Item_Salvage_BronzeMaskFragment_01",
            PackagePath: "/Game/Pioneer/Items/Salvage/BronzeMaskFragment_01/DA_Item_Salvage_BronzeMaskFragment_01",
            Weight: 0.5,
            MaxStackCount: 3,
            ItemCategory: 14,
            Purpose: 12,
            CanDrop: null,
            DevelopmentAvailability: 2,
            DialogueObjectTag: "DialogueBucketParameter.Item.MaskFragment",
            DropTags:
            [
                "Item.Drop.Tier.High",
                "Item.Drop.Category.Area.OldWorld",
                "Item.Drop.Type.Salvage.Trinket.Birdnest",
                "Item.Drop.Category.Area.Residential",
            ],
            Tags:
            [
                "FE.Actors.RaiderDen.Item.Shelf",
                "Online.Release.2.3",
            ],
            InventoryItemTypeTags: ["Inventory.ItemType.Misc.Trinket"],
            StaticLootAvoidGroups: ["Item.Drop.Type.Salvage.Trinket"]),
        new SalvageBatch3ItemDefinition(
            AssetName: "DA_Item_Salvage_BronzeStatuette_01",
            PackagePath: "/Game/Pioneer/Items/Salvage/BronzeStatuette_01/DA_Item_Salvage_BronzeStatuette_01",
            Weight: 6,
            MaxStackCount: 25,
            ItemCategory: 14,
            Purpose: 12,
            CanDrop: false,
            DevelopmentAvailability: 2,
            DialogueObjectTag: "DialogueBucketParameter.Item.BronzeStatuette",
            DropTags: null,
            Tags:
            [
                "FE.Actors.RaiderDen.Item.Shelf",
                "Online.Release.1.45",
            ],
            InventoryItemTypeTags: ["Inventory.ItemType.Misc.Trinket"],
            StaticLootAvoidGroups: null),
        new SalvageBatch3ItemDefinition(
            AssetName: "DA_Item_Salvage_BureauDeskLamp",
            PackagePath: "/Game/Pioneer/Items/Salvage/BureauDeskLamp/DA_Item_Salvage_BureauDeskLamp",
            Weight: 0.5,
            MaxStackCount: null,
            ItemCategory: 14,
            Purpose: 12,
            CanDrop: null,
            DevelopmentAvailability: 2,
            DialogueObjectTag: "DialogueBucketParameter.Item.BureauDeskLamp",
            DropTags:
            [
                "Item.Drop.Category.Area.Commercial",
                "Item.Drop.Category.Area.Residential",
                "Item.Drop.Tier.Mid",
                "Item.Drop.Type.Salvage.Trinket",
            ],
            Tags:
            [
                "Online.Release.2.0",
                "FE.Actors.RaiderDen.Item.Shelf",
            ],
            InventoryItemTypeTags: ["Inventory.ItemType.Misc.Trinket"],
            StaticLootAvoidGroups: null),
    ];

    private static readonly FrozenDictionary<string, SalvageBatch3ItemDefinition> s_byAssetName =
        s_items.ToFrozenDictionary(static item => item.AssetName, StringComparer.Ordinal);

    /// <summary>Gets all extracted salvage items in batch 3.</summary>
    public static IReadOnlyList<SalvageBatch3ItemDefinition> All => s_items;

    /// <summary>Looks up a batch 3 salvage item by its asset name.</summary>
    public static bool TryGet(string assetName, out SalvageBatch3ItemDefinition? definition) =>
        s_byAssetName.TryGetValue(assetName, out definition);
}
