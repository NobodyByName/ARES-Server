using System.Collections.Immutable;

namespace Ares.Structs.Game.Inventory;

/// <summary>
/// Serialized <c>StaticLootPlacement</c> socket entry for salvage batch 25.
/// </summary>
public sealed record SalvageBatchTwentyFiveLootPlacement(
    string SocketTag,
    ImmutableArray<string> ExcludeTags);

/// <summary>
/// Verified cooked properties for an extracted salvage <c>ItemDataAsset</c> (<c>DA_Item_Salvage_*</c>) in batch 25.
/// Fields absent from an asset or referencing unresolved imports remain explicitly <c>null</c>.
/// </summary>
public sealed record SalvageBatchTwentyFiveItemDefinition(
    string Name,
    string DataAssetPackage,
    string ItemClass,
    string DefaultPickupMesh,
    bool? CanDrop,
    double Weight,
    int ItemCategory,
    int Purpose,
    int DevelopmentAvailability,
    int? MaxStackCount,
    string DialogueObjectTag,
    ImmutableArray<string>? DropTags,
    ImmutableArray<string>? StaticLootAvoidGroups,
    ImmutableArray<SalvageBatchTwentyFiveLootPlacement>? StaticLootPlacement,
    ImmutableArray<string> Tags,
    ImmutableArray<string> InventoryItemTypeTags,
    string? PickupEffectsPath,
    string? DropEffectsPath,
    string? PersistenceDataAssetPath,
    string? TrailingUnverifiedPayload);

/// <summary>
/// Verified salvage item definitions (batch 25) extracted from cooked Arc Raiders 2.3.0
/// (UE 5.7.4, CL1438640) assets. Absent or unresolved fields remain explicitly <c>null</c>.
/// </summary>
public static class SalvageBatchTwentyFiveCatalog
{
    /// <summary><c>DA_Item_Salvage_Rope</c>.</summary>
    public static SalvageBatchTwentyFiveItemDefinition Rope { get; } = new(
        Name: "Rope",
        DataAssetPackage: "/Game/Pioneer/Items/Salvage/Rope/DA_Item_Salvage_Rope",
        ItemClass: "/Game/Pioneer/Items/Salvage/Rope/BP_Item_Salvage_Rope.BP_Item_Salvage_Rope_C",
        DefaultPickupMesh: "/Game/Pioneer/Items/Salvage/Rope/SM_Rope_01_A.SM_Rope_01_A",
        CanDrop: null,
        Weight: 0.3,
        ItemCategory: 14,
        Purpose: 12,
        DevelopmentAvailability: 2,
        MaxStackCount: 5,
        DialogueObjectTag: "DialogueBucketParameter.Item.Rope",
        DropTags: [
            "Item.Drop.Category.Area.Residential",
            "Item.Drop.Type.Salvage.Material.Rare",
        ],
        StaticLootAvoidGroups: null,
        StaticLootPlacement: [
            new SalvageBatchTwentyFiveLootPlacement(
                "Socket.LootContainer.Residential",
                [
                    "Socket.LootContainer.Residential.Refrigerator_01",
                ]),
            new SalvageBatchTwentyFiveLootPlacement("Socket.LootCOntainer.Medical.RsrCartShelf", []),
            new SalvageBatchTwentyFiveLootPlacement(
                "Socket.LootContainer.Industrial",
                [
                    "Socket.LootContainer.Industrial.RsrMachineM01.Door",
                    "Socket.LootContainer.Industrial.Wrh.ToolTrolley",
                ]),
            new SalvageBatchTwentyFiveLootPlacement("Socket.LootContainer.Generic", []),
        ],
        Tags: [
            "Online.Release.Base",
        ],
        InventoryItemTypeTags: [
            "Inventory.ItemType.Misc",
        ],
        PickupEffectsPath: null,
        DropEffectsPath: null,
        PersistenceDataAssetPath: null,
        TrailingUnverifiedPayload: null);

    /// <summary><c>DA_Item_Salvage_Rosary_01</c>.</summary>
    public static SalvageBatchTwentyFiveItemDefinition Rosary01 { get; } = new(
        Name: "Rosary_01",
        DataAssetPackage: "/Game/Pioneer/Items/Salvage/Rosary_01/DA_Item_Salvage_Rosary_01",
        ItemClass: "/Game/Pioneer/Items/Salvage/Rosary_01/BP_Item_Salvage_Rosary_01.BP_Item_Salvage_Rosary_01_C",
        DefaultPickupMesh: "/Game/Pioneer/Items/Salvage/Rosary_01/SM_Rosary_01.SM_Rosary_01",
        CanDrop: null,
        Weight: 0.3,
        ItemCategory: 14,
        Purpose: 12,
        DevelopmentAvailability: 2,
        MaxStackCount: 3,
        DialogueObjectTag: "DialogueBucketParameter.Item.Rosary",
        DropTags: [
            "Item.Drop.Category.Area.OldWorld",
            "Item.Drop.Category.Area.Residential",
            "Item.Drop.Tier.Mid",
            "Item.Drop.Type.Salvage.Trinket.Birdnest",
        ],
        StaticLootAvoidGroups: [
            "Item.Drop.Type.Salvage.Trinket",
        ],
        StaticLootPlacement: [
            new SalvageBatchTwentyFiveLootPlacement(
                "Socket.LootContainer.Residential",
                [
                    "Socket.LootContainer.Residential.CupboardKitchen",
                    "Socket.LootContainer.Residential.Refrigerator_01",
                    "Socket.LootContainer.Residential.Trashbin",
                ]),
            new SalvageBatchTwentyFiveLootPlacement(
                "Socket.Loot",
                [
                    "Socket.Loot.Bus",
                    "Socket.Loot.Cabinet",
                    "Socket.Loot.Car01",
                    "Socket.Loot.Car02",
                    "Socket.Loot.Car03",
                    "Socket.Loot.CartSupplies",
                    "Socket.Loot.Chair",
                    "Socket.Loot.CheckoutConveyor",
                    "Socket.Loot.Console",
                    "Socket.Loot.Counter",
                    "Socket.Loot.Medical",
                    "Socket.Loot.Nature",
                    "Socket.Loot.Sofa",
                    "Socket.Loot.StorageRack",
                    "Socket.Loot.TrolleyCargo",
                    "Socket.Loot.TrolleyTools",
                    "Socket.Loot.TruckUtility_02",
                    "Socket.Loot.Workstation",
                    "Socket.Loot.WrhShelf01",
                ]),
            new SalvageBatchTwentyFiveLootPlacement("Socket.LootContainer.OldWorld", []),
            new SalvageBatchTwentyFiveLootPlacement("Socket.LootContainer.Generic", []),
        ],
        Tags: [
            "FE.Actors.RaiderDen.Item.Shelf",
            "Online.Release.Base",
        ],
        InventoryItemTypeTags: [
            "Inventory.ItemType.Misc.Trinket",
        ],
        PickupEffectsPath: null,
        DropEffectsPath: null,
        PersistenceDataAssetPath: null,
        TrailingUnverifiedPayload: null);

    /// <summary><c>DA_Item_Salvage_RotaryEncoder</c>.</summary>
    public static SalvageBatchTwentyFiveItemDefinition RotaryEncoder { get; } = new(
        Name: "RotaryEncoder",
        DataAssetPackage: "/Game/Pioneer/Items/Salvage/RotaryEncoder/DA_Item_Salvage_RotaryEncoder",
        ItemClass: "/Game/Pioneer/Items/Salvage/RotaryEncoder/BP_Item_Salvage_RotaryEncoder.BP_Item_Salvage_RotaryEncoder_C",
        DefaultPickupMesh: "/Game/Pioneer/Items/Salvage/RotaryEncoder/SM_RotaryEncoder_01_A.SM_RotaryEncoder_01_A",
        CanDrop: null,
        Weight: 1.5,
        ItemCategory: 14,
        Purpose: 12,
        DevelopmentAvailability: 2,
        MaxStackCount: 3,
        DialogueObjectTag: "DialogueBucketParameter.Item.RotaryEncoder",
        DropTags: [
            "Item.Drop.Type.Salvage.Recyclables",
            "Item.Drop.Category.Area.Exodus",
            "Item.Drop.Tier.High",
        ],
        StaticLootAvoidGroups: [
            "Item.Drop.Type.Salvage.Recyclables",
            "Item.Drop.Category.Area.Exodus",
        ],
        StaticLootPlacement: [
            new SalvageBatchTwentyFiveLootPlacement("Socket.Loot", []),
            new SalvageBatchTwentyFiveLootPlacement("Socket.LootContainer.Industrial.Lockers.Door", []),
            new SalvageBatchTwentyFiveLootPlacement("Socket.LootContainer.Medical", []),
            new SalvageBatchTwentyFiveLootPlacement("Socket.LootContainer.Commercial.GvtDesk", []),
            new SalvageBatchTwentyFiveLootPlacement(
                "Socket.LootContainer.Security",
                [
                    "Socket.LootContainer.Security.LockerMedical01",
                    "Socket.LootContainer.Security.SecurityCamera01",
                    "Socket.LootContainer.Security.TruckScannerLeft01",
                    "Socket.LootContainer.Security.TruckScannerRight01",
                ]),
        ],
        Tags: [
            "Online.Release.1.2",
        ],
        InventoryItemTypeTags: [
            "Inventory.ItemType.Misc",
        ],
        PickupEffectsPath: null,
        DropEffectsPath: null,
        PersistenceDataAssetPath: null,
        TrailingUnverifiedPayload: null);

    /// <summary><c>DA_Item_Salvage_Rubber</c>.</summary>
    public static SalvageBatchTwentyFiveItemDefinition Rubber { get; } = new(
        Name: "Rubber",
        DataAssetPackage: "/Game/Pioneer/Items/Salvage/Rubber/DA_Item_Salvage_Rubber",
        ItemClass: "/Game/Pioneer/Items/Salvage/Rubber/BP_Item_Salvage_Rubber.BP_Item_Salvage_Rubber_C",
        DefaultPickupMesh: "/Game/Pioneer/Items/Salvage/Rubber/SM_RubberParts_01_A.SM_RubberParts_01_A",
        CanDrop: null,
        Weight: 0.1,
        ItemCategory: 14,
        Purpose: 12,
        DevelopmentAvailability: 2,
        MaxStackCount: 50,
        DialogueObjectTag: "DialogueBucketParameter.Item.Rubber",
        DropTags: [
            "Item.Drop.Category.Area.Mechanical",
            "Item.Drop.Category.Area.Industrial",
            "Item.Drop.Category.Area.Electrical",
            "Item.Drop.Type.Salvage.Material.Common",
        ],
        StaticLootAvoidGroups: [
            "Item.Drop.Type.Salvage.BasicMaterial",
        ],
        StaticLootPlacement: [
            new SalvageBatchTwentyFiveLootPlacement(
                "Socket.Loot",
                [
                    "Socket.Loot.Nature",
                    "Socket.Loot.Armchair",
                    "Socket.Loot.Medical",
                    "Socket.Loot.Sofa",
                    "Socket.Loot.Chair",
                ]),
            new SalvageBatchTwentyFiveLootPlacement("Socket.LootContainer.Industrial", []),
            new SalvageBatchTwentyFiveLootPlacement("Socket.LootContainer.Electrical", []),
            new SalvageBatchTwentyFiveLootPlacement("Socket.LootContainer.Mechanical", []),
            new SalvageBatchTwentyFiveLootPlacement("Socket.LootContainer.Security", []),
            new SalvageBatchTwentyFiveLootPlacement("Socket.LootContainer.OldWorld", []),
            new SalvageBatchTwentyFiveLootPlacement("Socket.LootContainer.Nature.Seedbox_01.Drawer_01", []),
            new SalvageBatchTwentyFiveLootPlacement("Socket.LootContainer.Nature.Seedvault.Console_01.Lid_01", []),
            new SalvageBatchTwentyFiveLootPlacement("Socket.LootContainer.Generic", []),
        ],
        Tags: [
            "Online.Release.Base",
        ],
        InventoryItemTypeTags: [
            "Inventory.ItemType.Misc",
        ],
        PickupEffectsPath: null,
        DropEffectsPath: null,
        PersistenceDataAssetPath: null,
        TrailingUnverifiedPayload: null);

    /// <summary><c>DA_Item_Salvage_RubberBand_01</c>.</summary>
    public static SalvageBatchTwentyFiveItemDefinition RubberBand01 { get; } = new(
        Name: "RubberBand_01",
        DataAssetPackage: "/Game/Pioneer/Items/Salvage/RubberBand_01/DA_Item_Salvage_RubberBand_01",
        ItemClass: "/Game/Pioneer/Items/Salvage/RubberBand_01/BP_Item_Salvage_RubberBand_01.BP_Item_Salvage_RubberBand_01_C",
        DefaultPickupMesh: "/Game/Pioneer/Items/Salvage/RubberBand_01/SM_RubberBand_01_A.SM_RubberBand_01_A",
        CanDrop: false,
        Weight: 2,
        ItemCategory: 14,
        Purpose: 12,
        DevelopmentAvailability: 2,
        MaxStackCount: 3,
        DialogueObjectTag: "DialogueBucketParameter.Item.RubberBands_01",
        DropTags: [
            "Item.Drop.Type.Salvage.Recyclables",
            "Item.Drop.Category.Area.Residential",
        ],
        StaticLootAvoidGroups: null,
        StaticLootPlacement: [
            new SalvageBatchTwentyFiveLootPlacement(
                "Socket.LootContainer.Residential",
                [
                    "Socket.LootContainer.Residential.Refrigerator_01",
                ]),
            new SalvageBatchTwentyFiveLootPlacement(
                "Socket.Loot",
                [
                    "Socket.Loot.Armchair",
                    "Socket.Loot.Bus",
                    "Socket.Loot.Car01",
                    "Socket.Loot.Car02",
                    "Socket.Loot.Car03",
                    "Socket.Loot.Chair",
                    "Socket.Loot.Console",
                    "Socket.Loot.DeskDisplay",
                    "Socket.Loot.Medical",
                    "Socket.Loot.Nature",
                    "Socket.Loot.Sofa",
                    "Socket.Loot.TrolleyCargo",
                    "Socket.Loot.TrolleyTools",
                    "Socket.Loot.TruckUtility_02",
                    "Socket.Loot.Workstation",
                    "Socket.Loot.WrhShelf01",
                ]),
        ],
        Tags: [
            "FE.Actors.RaiderDen.Item.Shelf",
            "ItemSize.Small",
            "Online.Release.Base",
        ],
        InventoryItemTypeTags: [
            "Inventory.ItemType.Misc",
        ],
        PickupEffectsPath: null,
        DropEffectsPath: null,
        PersistenceDataAssetPath: null,
        TrailingUnverifiedPayload: null);

    /// <summary><c>DA_Item_Salvage_RubberPad</c>.</summary>
    public static SalvageBatchTwentyFiveItemDefinition RubberPad { get; } = new(
        Name: "RubberPad",
        DataAssetPackage: "/Game/Pioneer/Items/Salvage/RubberPad/DA_Item_Salvage_RubberPad",
        ItemClass: "/Game/Pioneer/Items/Salvage/RubberPad/BP_Item_Salvage_RubberPad.BP_Item_Salvage_RubberPad_C",
        DefaultPickupMesh: "/Game/Pioneer/Items/Salvage/RubberPad/SM_Rubber_01_A.SM_Rubber_01_A",
        CanDrop: null,
        Weight: 2,
        ItemCategory: 14,
        Purpose: 12,
        DevelopmentAvailability: 2,
        MaxStackCount: 3,
        DialogueObjectTag: "DialogueBucketParameter.Item.RubberPad",
        DropTags: [
            "Item.Drop.Category.Area.Industrial",
            "Item.Drop.Type.Salvage.Recyclables",
            "Item.Drop.Category.Area.Electrical",
            "Item.Drop.Tier.Mid",
        ],
        StaticLootAvoidGroups: [
            "Item.Drop.Type.Salvage.Recyclables",
        ],
        StaticLootPlacement: [
            new SalvageBatchTwentyFiveLootPlacement(
                "Socket.LootContainer.Electrical",
                [
                    "Socket.LootContainer.Electrical.Fusebox.PanelSmall",
                    "Socket.LootContainer.Electrical.Android",
                    "Socket.LootContainer.Electrical.DroidTorso",
                ]),
            new SalvageBatchTwentyFiveLootPlacement("Socket.LootContainer.Industrial", []),
            new SalvageBatchTwentyFiveLootPlacement(
                "Socket.Loot",
                [
                    "Socket.Loot.Armchair",
                    "Socket.Loot.Cabinet",
                    "Socket.Loot.Bus",
                    "Socket.Loot.CartSupplies",
                    "Socket.Loot.Chair",
                    "Socket.Loot.CheckoutConveyor",
                    "Socket.Loot.Closet",
                    "Socket.Loot.Console",
                    "Socket.Loot.Counter",
                    "Socket.Loot.Desk",
                    "Socket.Loot.DeskDisplay",
                    "Socket.Loot.KitchenModules",
                    "Socket.Loot.Medical",
                    "Socket.Loot.Nature",
                    "Socket.Loot.Shelves",
                    "Socket.Loot.Sofa",
                ]),
        ],
        Tags: [
            "Online.Release.Base",
        ],
        InventoryItemTypeTags: [
            "Inventory.ItemType.Misc",
        ],
        PickupEffectsPath: null,
        DropEffectsPath: null,
        PersistenceDataAssetPath: null,
        TrailingUnverifiedPayload: null);

    /// <summary><c>DA_Item_Salvage_RuinedAugment</c>.</summary>
    public static SalvageBatchTwentyFiveItemDefinition RuinedAugment { get; } = new(
        Name: "RuinedAugment",
        DataAssetPackage: "/Game/Pioneer/Items/Salvage/RuinedAugment/DA_Item_Salvage_RuinedAugment",
        ItemClass: "/Game/Pioneer/Items/Salvage/RuinedAugment/BP_Item_Salvage_RuinedAugment.BP_Item_Salvage_RuinedAugment_C",
        DefaultPickupMesh: "/Game/Pioneer/Items/Salvage/RuinedAugment/SM_Augment_Pickup_Broken_01_A.SM_Augment_Pickup_Broken_01_A",
        CanDrop: false,
        Weight: 3,
        ItemCategory: 14,
        Purpose: 12,
        DevelopmentAvailability: 2,
        MaxStackCount: null,
        DialogueObjectTag: "DialogueBucketParameter.Item.RuinedAugment",
        DropTags: null,
        StaticLootAvoidGroups: null,
        StaticLootPlacement: null,
        Tags: [
            "Online.Release.Base",
        ],
        InventoryItemTypeTags: [
            "Inventory.ItemType.Misc",
        ],
        PickupEffectsPath: null,
        DropEffectsPath: null,
        PersistenceDataAssetPath: null,
        TrailingUnverifiedPayload: null);

    /// <summary><c>DA_Item_Salvage_RunnerPart</c>.</summary>
    public static SalvageBatchTwentyFiveItemDefinition RunnerPart { get; } = new(
        Name: "RunnerPart",
        DataAssetPackage: "/Game/Pioneer/Items/Salvage/RunnerPart/DA_Item_Salvage_RunnerPart",
        ItemClass: "/Game/Pioneer/Items/Salvage/RunnerPart/BP_Item_Salvage_RunnerPart.BP_Item_Salvage_RunnerPart_C",
        DefaultPickupMesh: "/Game/Pioneer/Items/Salvage/RunnerPart/SM_RunnerPart_01_A.SM_RunnerPart_01_A",
        CanDrop: null,
        Weight: 1,
        ItemCategory: 14,
        Purpose: 12,
        DevelopmentAvailability: 2,
        MaxStackCount: 3,
        DialogueObjectTag: "DialogueBucketParameter.Item.RunnerPart",
        DropTags: null,
        StaticLootAvoidGroups: null,
        StaticLootPlacement: null,
        Tags: [
            "Online.Release.1.2",
        ],
        InventoryItemTypeTags: [
            "Inventory.ItemType.Misc",
        ],
        PickupEffectsPath: null,
        DropEffectsPath: null,
        PersistenceDataAssetPath: null,
        TrailingUnverifiedPayload: null);

    /// <summary><c>DA_Item_Salvage_RustedBolts</c>.</summary>
    public static SalvageBatchTwentyFiveItemDefinition RustedBolts { get; } = new(
        Name: "RustedBolts",
        DataAssetPackage: "/Game/Pioneer/Items/Salvage/RustedBolts/DA_Item_Salvage_RustedBolts",
        ItemClass: "/Game/Pioneer/Items/Salvage/RustedBolts/BP_Item_Salvage_RustedBolts.BP_Item_Salvage_RustedBolts_C",
        DefaultPickupMesh: "/Game/Pioneer/Items/Salvage/RustedBolts/SM_BoltsRusted_01_A.SM_BoltsRusted_01_A",
        CanDrop: null,
        Weight: 0.8,
        ItemCategory: 14,
        Purpose: 12,
        DevelopmentAvailability: 2,
        MaxStackCount: 3,
        DialogueObjectTag: "DialogueBucketParameter.Item.RustedBolts",
        DropTags: [
            "Item.Drop.Type.Salvage.Recyclables",
            "Item.Drop.Category.Area.Mechanical",
            "Item.Drop.Category.Area.Industrial",
            "Item.Drop.Tier.Low",
        ],
        StaticLootAvoidGroups: [
            "Item.Drop.Type.Salvage.Recyclables",
        ],
        StaticLootPlacement: [
            new SalvageBatchTwentyFiveLootPlacement("Socket.LootContainer.Mechanical", []),
            new SalvageBatchTwentyFiveLootPlacement(
                "Socket.LootContainer.Industrial",
                [
                    "Socket.LootContainer.Industrial.RsrMachineM01.Door",
                ]),
            new SalvageBatchTwentyFiveLootPlacement(
                "Socket.Loot",
                [
                    "Socket.Loot.Armchair",
                    "Socket.Loot.Cabinet",
                    "Socket.Loot.CartSupplies",
                    "Socket.Loot.Chair",
                    "Socket.Loot.CheckoutConveyor",
                    "Socket.Loot.Closet",
                    "Socket.Loot.Console",
                    "Socket.Loot.Counter",
                    "Socket.Loot.Desk",
                    "Socket.Loot.DeskDisplay",
                    "Socket.Loot.KitchenModules",
                    "Socket.Loot.Medical",
                    "Socket.Loot.Nature",
                    "Socket.Loot.Shelves",
                    "Socket.Loot.Sofa",
                ]),
        ],
        Tags: [
            "Online.Release.Base",
        ],
        InventoryItemTypeTags: [
            "Inventory.ItemType.Misc",
        ],
        PickupEffectsPath: null,
        DropEffectsPath: null,
        PersistenceDataAssetPath: null,
        TrailingUnverifiedPayload: null);

    /// <summary><c>DA_Item_Salvage_RustedGear</c>.</summary>
    public static SalvageBatchTwentyFiveItemDefinition RustedGear { get; } = new(
        Name: "RustedGear",
        DataAssetPackage: "/Game/Pioneer/Items/Salvage/RustedGear/DA_Item_Salvage_RustedGear",
        ItemClass: "/Game/Pioneer/Items/Salvage/RustedGear/BP_Item_Salvage_RustedGear.BP_Item_Salvage_RustedGear_C",
        DefaultPickupMesh: "/Game/Pioneer/Items/Salvage/RustedGear/SM_RustedGear_A.SM_RustedGear_A",
        CanDrop: null,
        Weight: 3,
        ItemCategory: 14,
        Purpose: 12,
        DevelopmentAvailability: 2,
        MaxStackCount: 3,
        DialogueObjectTag: "DialogueBucketParameter.Item.RustedGear",
        DropTags: [
            "Item.Drop.Category.Area.Industrial",
            "Item.Drop.Type.Salvage.Recyclables",
            "Item.Drop.Tier.High",
            "Item.Drop.Type.Salvage.UpgradeItems",
        ],
        StaticLootAvoidGroups: [
            "Item.Drop.Type.Salvage.Recyclables",
        ],
        StaticLootPlacement: [
            new SalvageBatchTwentyFiveLootPlacement("Socket.LootContainer.Mechanical", []),
            new SalvageBatchTwentyFiveLootPlacement(
                "Socket.LootContainer.Industrial",
                [
                    "Socket.LootContainer.Industrial.RsrMachineM01.Door",
                ]),
            new SalvageBatchTwentyFiveLootPlacement(
                "Socket.Loot",
                [
                    "Socket.Loot.Armchair",
                    "Socket.Loot.Cabinet",
                    "Socket.Loot.CartSupplies",
                    "Socket.Loot.Chair",
                    "Socket.Loot.CheckoutConveyor",
                    "Socket.Loot.Closet",
                    "Socket.Loot.Console",
                    "Socket.Loot.Counter",
                    "Socket.Loot.Desk",
                    "Socket.Loot.DeskDisplay",
                    "Socket.Loot.KitchenModules",
                    "Socket.Loot.Medical",
                    "Socket.Loot.Nature",
                    "Socket.Loot.Shelves",
                    "Socket.Loot.Sofa",
                ]),
            new SalvageBatchTwentyFiveLootPlacement("Socket.LootContainer.Generic", []),
        ],
        Tags: [
            "Online.Release.Base",
        ],
        InventoryItemTypeTags: [
            "Inventory.ItemType.Misc",
        ],
        PickupEffectsPath: null,
        DropEffectsPath: null,
        PersistenceDataAssetPath: null,
        TrailingUnverifiedPayload: null);

    /// <summary>All ten extracted salvage item definitions in batch 25.</summary>
    public static ImmutableArray<SalvageBatchTwentyFiveItemDefinition> All { get; } = [
        Rope,
        Rosary01,
        RotaryEncoder,
        Rubber,
        RubberBand01,
        RubberPad,
        RuinedAugment,
        RunnerPart,
        RustedBolts,
        RustedGear,
    ];
}
