using System.Collections.Immutable;

namespace Ares.Structs.Game.Inventory;

/// <summary>
/// Serialized <c>StaticLootPlacement</c> socket entry for salvage batch 35 (final).
/// </summary>
/// <param name="SocketTag">Allowed container or world loot socket tag (<c>SocketTag.TagName</c>).</param>
/// <param name="ExcludeTags">Excluded sub-socket tags (<c>ExcludeTags</c>).</param>
public sealed record SalvageBatchThirtyFiveLootPlacement(
    string SocketTag,
    ImmutableArray<string> ExcludeTags);

/// <summary>
/// Verified cooked properties for an extracted salvage <c>ItemDataAsset</c> (<c>DA_Item_Salvage_Trinket_*</c>) in batch 35 (final).
/// Absent or unresolved fields remain explicitly <c>null</c>.
/// </summary>
public sealed record SalvageBatchThirtyFiveItemDefinition(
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
    ImmutableArray<SalvageBatchThirtyFiveLootPlacement>? StaticLootPlacement,
    ImmutableArray<string> Tags,
    ImmutableArray<string> InventoryItemTypeTags,
    int PickupEffectsImport,
    int DropEffectsImport,
    int PersistenceDataAssetImport,
    string? PickupEffectsPath,
    string? DropEffectsPath,
    string? PersistenceDataAssetPath,
    string? TrailingUnverifiedPayload);

/// <summary>
/// Final batch (batch 35) of 10 extracted salvage trinket definitions from <c>next-batch-salvage-35-final.json</c>.
/// Absent or unresolved fields remain explicitly <c>null</c>.
/// </summary>
public static class SalvageBatchThirtyFiveCatalog
{
    /// <summary><c>DA_Item_Salvage_Trinket_BoatModel_D_02</c>.</summary>
    public static SalvageBatchThirtyFiveItemDefinition TrinketBoatModelD02 { get; } = new(
        Name: "Trinket_BoatModel_D_02",
        DataAssetPackage: "/Game/Pioneer/Items/Salvage/Trinket_BoatModel_D_02/DA_Item_Salvage_Trinket_BoatModel_D_02",
        ItemClass: "/Game/Pioneer/Items/Salvage/Trinket_BoatModel_D_02/BP_Item_Salvage_Trinket_BoatModel_D_02.BP_Item_Salvage_Trinket_BoatModel_D_02_C",
        DefaultPickupMesh: "/Game/Pioneer/Items/Shared/BoatModels_01/SM_SailBoatModel_01_D.SM_SailBoatModel_01_D",
        CanDrop: null,
        Weight: 0.5,
        ItemCategory: 14,
        Purpose: 12,
        DevelopmentAvailability: 2,
        MaxStackCount: 3,
        DialogueObjectTag: "DialogueBucketParameter.Item.ShipModel.Velocity",
        DropTags: [
            "Item.Drop.Type.Salvage.Trinket",
            "Item.Drop.Tier.Mid",
        ],
        StaticLootAvoidGroups: [
            "Item.Drop.Type.Salvage.Trinket",
        ],
        StaticLootPlacement: [
            new SalvageBatchThirtyFiveLootPlacement(
                "Socket.LootContainer.Commercial",
                [
                    "Socket.LootContainer.Commercial.CashRegister",
                    "Socket.LootContainer.Commercial.Freezer",
                    "Socket.LootContainer.Commercial.Fridge",
                    "Socket.LootContainer.Commercial.InformationTerminal",
                    "Socket.LootContainer.Commercial.SosBooth01",
                ]),
            new SalvageBatchThirtyFiveLootPlacement(
                "Socket.LootContainer.Residential",
                [
                    "Socket.LootContainer.Residential.Refrigerator_01",
                ]),
            new SalvageBatchThirtyFiveLootPlacement("Socket.Loot", []),
            new SalvageBatchThirtyFiveLootPlacement("Socket.LootContainer.Generic", []),
            new SalvageBatchThirtyFiveLootPlacement(
                "Socket.LootContainer.Industrial",
                [
                    "Socket.LootContainer.Industrial.RsrMachineM01.Door",
                    "Socket.LootContainer.Industrial.Wrh.ToolTrolley.Tray",
                ]),
        ],
        Tags: [
            "Online.Release.1.26",
            "FE.Actors.RaiderDen.Item.Shelf.Overflow",
        ],
        InventoryItemTypeTags: [
            "Inventory.ItemType.Misc.Trinket",
        ],
        PickupEffectsImport: -5,
        DropEffectsImport: -4,
        PersistenceDataAssetImport: -13,
        PickupEffectsPath: null,
        DropEffectsPath: null,
        PersistenceDataAssetPath: null,
        TrailingUnverifiedPayload: null);

    /// <summary><c>DA_Item_Salvage_Trinket_BoatModel_E</c>.</summary>
    public static SalvageBatchThirtyFiveItemDefinition TrinketBoatModelE { get; } = new(
        Name: "Trinket_BoatModel_E",
        DataAssetPackage: "/Game/Pioneer/Items/Salvage/Trinket_BoatModel_E/DA_Item_Salvage_Trinket_BoatModel_E",
        ItemClass: "/Game/Pioneer/Items/Salvage/Trinket_BoatModel_E/BP_Item_Salvage_Trinket_BoatModel_E.BP_Item_Salvage_Trinket_BoatModel_E_C",
        DefaultPickupMesh: "/Game/Pioneer/Items/Shared/BoatModels_01/SM_BoatModel_01_A.SM_BoatModel_01_A",
        CanDrop: false,
        Weight: 0.5,
        ItemCategory: 14,
        Purpose: 12,
        DevelopmentAvailability: 2,
        MaxStackCount: null,
        DialogueObjectTag: "DialogueBucketParameter.Item.ShipModel.Sirena",
        DropTags: null,
        StaticLootAvoidGroups: [
            "Item.Drop.Type.Salvage.Trinket",
        ],
        StaticLootPlacement: null,
        Tags: [
            "Online.Release.1.26",
            "FE.Actors.RaiderDen.Item.Shelf.Overflow",
        ],
        InventoryItemTypeTags: [
            "Inventory.ItemType.Misc.Trinket",
        ],
        PickupEffectsImport: -5,
        DropEffectsImport: -4,
        PersistenceDataAssetImport: -13,
        PickupEffectsPath: null,
        DropEffectsPath: null,
        PersistenceDataAssetPath: null,
        TrailingUnverifiedPayload: null);

    /// <summary><c>DA_Item_Salvage_Trinket_BoatModel_E_02</c>.</summary>
    public static SalvageBatchThirtyFiveItemDefinition TrinketBoatModelE02 { get; } = new(
        Name: "Trinket_BoatModel_E_02",
        DataAssetPackage: "/Game/Pioneer/Items/Salvage/Trinket_BoatModel_E_02/DA_Item_Salvage_Trinket_BoatModel_E_02",
        ItemClass: "/Game/Pioneer/Items/Salvage/Trinket_BoatModel_E_02/BP_Item_Salvage_Trinket_BoatModel_E_02.BP_Item_Salvage_Trinket_BoatModel_E_02_C",
        DefaultPickupMesh: "/Game/Pioneer/Items/Shared/BoatModels_01/SM_BoatModel_01_A.SM_BoatModel_01_A",
        CanDrop: null,
        Weight: 0.5,
        ItemCategory: 14,
        Purpose: 12,
        DevelopmentAvailability: 2,
        MaxStackCount: 3,
        DialogueObjectTag: "DialogueBucketParameter.Item.ShipModel.Sirena",
        DropTags: [
            "Item.Drop.Type.Salvage.Trinket",
            "Item.Drop.Tier.High",
        ],
        StaticLootAvoidGroups: [
            "Item.Drop.Type.Salvage.Trinket",
        ],
        StaticLootPlacement: [
            new SalvageBatchThirtyFiveLootPlacement(
                "Socket.LootContainer.Commercial",
                [
                    "Socket.LootContainer.Commercial.CashRegister",
                    "Socket.LootContainer.Commercial.Freezer",
                    "Socket.LootContainer.Commercial.Fridge",
                    "Socket.LootContainer.Commercial.InformationTerminal",
                    "Socket.LootContainer.Commercial.SosBooth01",
                ]),
            new SalvageBatchThirtyFiveLootPlacement(
                "Socket.LootContainer.Residential",
                [
                    "Socket.LootContainer.Residential.Refrigerator_01",
                ]),
            new SalvageBatchThirtyFiveLootPlacement("Socket.Loot", []),
            new SalvageBatchThirtyFiveLootPlacement("Socket.LootContainer.Generic", []),
            new SalvageBatchThirtyFiveLootPlacement(
                "Socket.LootContainer.Industrial",
                [
                    "Socket.LootContainer.Industrial.RsrMachineM01.Door",
                    "Socket.LootContainer.Industrial.Wrh.ToolTrolley.Tray",
                ]),
        ],
        Tags: [
            "Online.Release.1.26",
            "FE.Actors.RaiderDen.Item.Shelf.Overflow",
        ],
        InventoryItemTypeTags: [
            "Inventory.ItemType.Misc.Trinket",
        ],
        PickupEffectsImport: -5,
        DropEffectsImport: -4,
        PersistenceDataAssetImport: -13,
        PickupEffectsPath: null,
        DropEffectsPath: null,
        PersistenceDataAssetPath: null,
        TrailingUnverifiedPayload: null);

    /// <summary><c>DA_Item_Salvage_Trinket_BreathtakingSnowGlobe</c>.</summary>
    public static SalvageBatchThirtyFiveItemDefinition TrinketBreathtakingSnowGlobe { get; } = new(
        Name: "Trinket_BreathtakingSnowGlobe",
        DataAssetPackage: "/Game/Pioneer/Items/Salvage/Trinket_BreathtakingSnowGlobe/DA_Item_Salvage_Trinket_BreathtakingSnowGlobe",
        ItemClass: "/Game/Pioneer/Items/Salvage/Trinket_BreathtakingSnowGlobe/BP_Item_Salvage_Trinket_BreathtakingSnowGlobe.BP_Item_Salvage_Trinket_BreathtakingSnowGlobe_C",
        DefaultPickupMesh: "/Game/Pioneer/Items/Salvage/Trinket_BreathtakingSnowGlobe/SM_SnowGlobe_01_A.SM_SnowGlobe_01_A",
        CanDrop: null,
        Weight: 0.2,
        ItemCategory: 14,
        Purpose: 12,
        DevelopmentAvailability: 2,
        MaxStackCount: null,
        DialogueObjectTag: "DialogueBucketParameter.Item.BreathtakingSnowGlobe",
        DropTags: [
            "Item.Drop.Category.Area.Residential",
            "Item.Drop.Category.Area.OldWorld",
            "Item.Drop.Tier.High",
            "Item.Drop.Type.Salvage.Trinket.Birdnest",
        ],
        StaticLootAvoidGroups: [
            "Item.Drop.Type.Salvage.Trinket",
        ],
        StaticLootPlacement: [
            new SalvageBatchThirtyFiveLootPlacement(
                "Socket.Loot",
                [
                    "Socket.Loot.Car01",
                    "Socket.Loot.Car02",
                    "Socket.Loot.Car03",
                    "Socket.Loot.CartSupplies",
                    "Socket.Loot.Console",
                    "Socket.Loot.Medical",
                    "Socket.Loot.Nature",
                    "Socket.Loot.StorageRack",
                    "Socket.Loot.TrolleyCargo",
                    "Socket.Loot.TrolleyTools",
                    "Socket.Loot.TruckUtility_02",
                    "Socket.Loot.Workstation",
                    "Socket.Loot.WrhShelf01",
                ]),
            new SalvageBatchThirtyFiveLootPlacement(
                "Socket.LootContainer.Commercial",
                [
                    "Socket.LootContainer.Commercial.Freezer",
                    "Socket.LootContainer.Commercial.Fridge",
                    "Socket.LootContainer.Commercial.InformationTerminal",
                    "Socket.LootContainer.Commercial.SosBooth01",
                    "Socket.LootContainer.Electrical.CoffeeMachine01",
                ]),
            new SalvageBatchThirtyFiveLootPlacement("Socket.LootContainer.Medical", []),
            new SalvageBatchThirtyFiveLootPlacement("Socket.LootCOntainer.Medical.RsrCartShelf", []),
            new SalvageBatchThirtyFiveLootPlacement(
                "Socket.LootContainer.Industrial",
                [
                    "Socket.LootContainer.Industrial.RsrMachineM01.Door",
                    "Socket.LootContainer.Industrial.Wrh.ToolTrolley.Tray",
                ]),
            new SalvageBatchThirtyFiveLootPlacement(
                "Socket.LootContainer.Residential",
                [
                    "Socket.LootContainer.Residential.Refrigerator_01",
                    "Socket.LootContainer.Residential.Trashbin",
                ]),
            new SalvageBatchThirtyFiveLootPlacement("Socket.LootContainer.OldWorld", []),
        ],
        Tags: [
            "FE.Actors.RaiderDen.Item.Shelf",
            "Online.Release.Base",
        ],
        InventoryItemTypeTags: [
            "Inventory.ItemType.Misc.Trinket",
        ],
        PickupEffectsImport: -5,
        DropEffectsImport: -4,
        PersistenceDataAssetImport: -13,
        PickupEffectsPath: null,
        DropEffectsPath: null,
        PersistenceDataAssetPath: null,
        TrailingUnverifiedPayload: null);

    /// <summary><c>DA_Item_Salvage_Trinket_BurntoutCandles</c>.</summary>
    public static SalvageBatchThirtyFiveItemDefinition TrinketBurntoutCandles { get; } = new(
        Name: "Trinket_BurntoutCandles",
        DataAssetPackage: "/Game/Pioneer/Items/Salvage/Trinket_BurntoutCandles/DA_Item_Salvage_Trinket_BurntoutCandles",
        ItemClass: "/Game/Pioneer/Items/Salvage/Trinket_BurntoutCandles/BP_Item_Salvage_Trinket_BurntoutCandles.BP_Item_Salvage_Trinket_BurntoutCandles_C",
        DefaultPickupMesh: "/Game/Pioneer/Items/Salvage/Trinket_BurntoutCandles/SM_BurntOutCandles_01.SM_BurntOutCandles_01",
        CanDrop: false,
        Weight: 0.2,
        ItemCategory: 14,
        Purpose: 12,
        DevelopmentAvailability: 2,
        MaxStackCount: 15,
        DialogueObjectTag: "DialogueBucketParameter.Item.BurntOutCandles",
        DropTags: null,
        StaticLootAvoidGroups: null,
        StaticLootPlacement: [
            new SalvageBatchThirtyFiveLootPlacement(
                "Socket.Loot",
                [
                    "Socket.Loot.Armchair",
                    "Socket.Loot.Car01",
                    "Socket.Loot.Bus",
                    "Socket.Loot.Car02",
                    "Socket.Loot.Car03",
                    "Socket.Loot.Chair",
                    "Socket.Loot.CheckoutConveyor",
                    "Socket.Loot.Console",
                    "Socket.Loot.DeskDisplay",
                    "Socket.Loot.Medical",
                    "Socket.Loot.Nature",
                    "Socket.Loot.Sofa",
                    "Socket.Loot.StorageRack",
                    "Socket.Loot.TruckUtility_02",
                    "Socket.Loot.TrolleyCargo",
                    "Socket.Loot.TrolleyTools",
                    "Socket.Loot.Workstation",
                    "Socket.Loot.WrhShelf01",
                ]),
            new SalvageBatchThirtyFiveLootPlacement("Socket.LootContainer.Residential", []),
        ],
        Tags: [
            "FE.Actors.RaiderDen.Item.Shelf",
            "Online.Release.Base",
        ],
        InventoryItemTypeTags: [
            "Inventory.ItemType.Misc.Trinket",
        ],
        PickupEffectsImport: -5,
        DropEffectsImport: -4,
        PersistenceDataAssetImport: -13,
        PickupEffectsPath: null,
        DropEffectsPath: null,
        PersistenceDataAssetPath: null,
        TrailingUnverifiedPayload: null);

    /// <summary><c>DA_Item_Salvage_Trinket_CoffeePot</c>.</summary>
    public static SalvageBatchThirtyFiveItemDefinition TrinketCoffeePot { get; } = new(
        Name: "Trinket_CoffeePot",
        DataAssetPackage: "/Game/Pioneer/Items/Salvage/Trinket_CoffeePot/DA_Item_Salvage_Trinket_CoffeePot",
        ItemClass: "/Game/Pioneer/Items/Salvage/Trinket_CoffeePot/BP_Item_Salvage_Trinket_CoffeePot.BP_Item_Salvage_Trinket_CoffeePot_C",
        DefaultPickupMesh: "/Game/Pioneer/Items/Salvage/Trinket_CoffeePot/SM_CoffeePot_01_A.SM_CoffeePot_01_A",
        CanDrop: null,
        Weight: 0.3,
        ItemCategory: 14,
        Purpose: 12,
        DevelopmentAvailability: 2,
        MaxStackCount: 3,
        DialogueObjectTag: "DialogueBucketParameter.Item.CoffeePot",
        DropTags: [
            "Item.Drop.Type.Salvage.Trinket",
            "Item.Drop.Category.Area.Residential",
            "Item.Drop.Tier.Low",
        ],
        StaticLootAvoidGroups: [
            "Item.Drop.Type.Salvage.Trinket",
        ],
        StaticLootPlacement: [
            new SalvageBatchThirtyFiveLootPlacement(
                "Socket.LootContainer.Residential",
                [
                    "Socket.LootContainer.Residential.Closet",
                    "Socket.LootContainer.Residential.Drawer",
                    "Socket.LootContainer.Residential.DrawerMedical",
                    "Socket.LootContainer.Residential.Refrigerator_01",
                    "Socket.LootContainer.Residential.Suitcase",
                    "Socket.LootContainer.Residential.TVUnit",
                    "Socket.LootContainer.Residential.Wrh.Desk.DrawerSmall",
                ]),
            new SalvageBatchThirtyFiveLootPlacement(
                "Socket.Loot",
                [
                    "Socket.Loot.Armchair",
                    "Socket.Loot.Bus",
                    "Socket.Loot.Car01",
                    "Socket.Loot.Car02",
                    "Socket.Loot.Car03",
                    "Socket.Loot.CartSupplies",
                    "Socket.Loot.Chair",
                    "Socket.Loot.CheckoutConveyor",
                    "Socket.Loot.Closet",
                    "Socket.Loot.Console",
                    "Socket.Loot.DeskDisplay",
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
            new SalvageBatchThirtyFiveLootPlacement("Socket.LootContainer.Generic", []),
        ],
        Tags: [
            "FE.Actors.RaiderDen.Item.Shelf",
            "Online.Release.Base",
        ],
        InventoryItemTypeTags: [
            "Inventory.ItemType.Misc.Trinket",
        ],
        PickupEffectsImport: -5,
        DropEffectsImport: -4,
        PersistenceDataAssetImport: -13,
        PickupEffectsPath: null,
        DropEffectsPath: null,
        PersistenceDataAssetPath: null,
        TrailingUnverifiedPayload: null);

    /// <summary><c>DA_Item_Salvage_Trinket_DeflatedFootball</c>.</summary>
    public static SalvageBatchThirtyFiveItemDefinition TrinketDeflatedFootball { get; } = new(
        Name: "Trinket_DeflatedFootball",
        DataAssetPackage: "/Game/Pioneer/Items/Salvage/Trinket_DeflatedFootball/DA_Item_Salvage_Trinket_DeflatedFootball",
        ItemClass: "/Game/Pioneer/Items/Salvage/Trinket_DeflatedFootball/BP_Item_Salvage_Trinket_DeflatedFootball.BP_Item_Salvage_Trinket_DeflatedFootball_C",
        DefaultPickupMesh: "/Game/Pioneer/Items/Salvage/Trinket_DeflatedFootball/SM_DeflatedFootball_01_A.SM_DeflatedFootball_01_A",
        CanDrop: null,
        Weight: 0.8,
        ItemCategory: 14,
        Purpose: 12,
        DevelopmentAvailability: 2,
        MaxStackCount: 3,
        DialogueObjectTag: "DialogueBucketParameter.Item.DeflatedFootball",
        DropTags: [
            "Item.Drop.Category.Area.Residential",
            "Item.Drop.Tier.Mid",
            "Item.Drop.Type.QuestItem",
            "Item.Drop.Type.Salvage.Recyclables",
        ],
        StaticLootAvoidGroups: [
            "Item.Drop.Type.Salvage.Recyclables",
        ],
        StaticLootPlacement: [
            new SalvageBatchThirtyFiveLootPlacement(
                "Socket.LootContainer.Residential",
                [
                    "Socket.LootContainer.Residential.CupboardKitchen",
                    "Socket.LootContainer.Residential.DrawerMedical",
                    "Socket.LootContainer.Residential.KitchenBench",
                    "Socket.LootContainer.Residential.Refrigerator_01",
                    "Socket.LootContainer.Residential.Wrh.Desk.DrawerSmall",
                ]),
            new SalvageBatchThirtyFiveLootPlacement(
                "Socket.Loot",
                [
                    "Socket.Loot.Armchair",
                    "Socket.Loot.Cabinet",
                    "Socket.Loot.Chair",
                    "Socket.Loot.CheckoutConveyor",
                    "Socket.Loot.Console",
                    "Socket.Loot.Counter",
                    "Socket.Loot.DeskDisplay",
                    "Socket.Loot.KitchenModules",
                    "Socket.Loot.Medical",
                    "Socket.Loot.Nature",
                    "Socket.Loot.Sofa",
                    "Socket.Loot.TrolleyTools",
                    "Socket.Loot.TruckUtility_02",
                    "Socket.Loot.Workstation",
                    "Socket.Loot.WrhShelf01",
                ]),
            new SalvageBatchThirtyFiveLootPlacement(
                "Socket.LootContainer.Industrial",
                [
                    "Socket.LootContainer.Industrial.RsrMachineM01.Door",
                    "Socket.LootContainer.Industrial.Wrh.ToolTrolley",
                ]),
            new SalvageBatchThirtyFiveLootPlacement("Socket.LootContainer.Generic", []),
        ],
        Tags: [
            "FE.Actors.RaiderDen.Item.Floor",
            "Online.Release.Base",
        ],
        InventoryItemTypeTags: [
            "Inventory.ItemType.Misc",
        ],
        PickupEffectsImport: -5,
        DropEffectsImport: -4,
        PersistenceDataAssetImport: -13,
        PickupEffectsPath: null,
        DropEffectsPath: null,
        PersistenceDataAssetPath: null,
        TrailingUnverifiedPayload: null);

    /// <summary><c>DA_Item_Salvage_Trinket_DogCollar</c>.</summary>
    public static SalvageBatchThirtyFiveItemDefinition TrinketDogCollar { get; } = new(
        Name: "Trinket_DogCollar",
        DataAssetPackage: "/Game/Pioneer/Items/Salvage/Trinket_DogCollar/DA_Item_Salvage_Trinket_DogCollar",
        ItemClass: "/Game/Pioneer/Items/Salvage/Trinket_DogCollar/BP_Item_Salvage_Trinket_DogCollar.BP_Item_Salvage_Trinket_DogCollar_C",
        DefaultPickupMesh: "/Game/Pioneer/Items/Salvage/Trinket_DogCollar/SM_DogCollar_01_A.SM_DogCollar_01_A",
        CanDrop: null,
        Weight: 0.8,
        ItemCategory: 14,
        Purpose: 12,
        DevelopmentAvailability: 2,
        MaxStackCount: 3,
        DialogueObjectTag: "DialogueBucketParameter.Item.DogCollar",
        DropTags: [
            "Item.Drop.Category.Area.Residential",
            "Item.Drop.Tier.Low",
            "Item.Drop.Type.Salvage.Recyclables",
            "Item.Drop.Type.Salvage.UpgradeItems",
        ],
        StaticLootAvoidGroups: [
            "Item.Drop.Type.Salvage.Recyclables",
        ],
        StaticLootPlacement: [
            new SalvageBatchThirtyFiveLootPlacement(
                "Socket.LootContainer.Residential",
                [
                    "Socket.LootContainer.Residential.Refrigerator_01",
                    "Socket.LootContainer.Residential.CupboardKitchen",
                    "Socket.LootContainer.Residential.KitchenBench",
                ]),
            new SalvageBatchThirtyFiveLootPlacement(
                "Socket.Loot",
                [
                    "Socket.Loot.CartSupplies",
                    "Socket.Loot.CheckoutConveyor",
                    "Socket.Loot.Console",
                    "Socket.Loot.DeskDisplay",
                    "Socket.Loot.Medical",
                    "Socket.Loot.Nature",
                    "Socket.Loot.TrolleyCargo",
                    "Socket.Loot.TrolleyTools",
                    "Socket.Loot.TruckUtility_02",
                    "Socket.Loot.Workstation",
                    "Socket.Loot.WrhShelf01",
                    "Socket.Loot.KitchenModules",
                ]),
            new SalvageBatchThirtyFiveLootPlacement(
                "Socket.LootContainer.Industrial",
                [
                    "Socket.LootContainer.Industrial.RsrMachineM01.Door",
                    "Socket.LootContainer.Industrial.Wrh.ToolTrolley",
                ]),
            new SalvageBatchThirtyFiveLootPlacement(
                "Socket.LootContainer.Commercial",
                [
                    "Socket.LootContainer.Commercial.CashRegister",
                    "Socket.LootContainer.Commercial.Freezer",
                    "Socket.LootContainer.Commercial.Fridge",
                    "Socket.LootContainer.Commercial.InformationTerminal",
                    "Socket.LootContainer.Commercial.SosBooth01",
                    "Socket.LootContainer.Electrical.CoffeeMachine01",
                ]),
            new SalvageBatchThirtyFiveLootPlacement("Socket.LootContainer.Generic", []),
        ],
        Tags: [
            "FE.Actors.RaiderDen.Item.Shelf",
            "Online.Release.Base",
        ],
        InventoryItemTypeTags: [
            "Inventory.ItemType.Misc",
        ],
        PickupEffectsImport: -5,
        DropEffectsImport: -4,
        PersistenceDataAssetImport: -13,
        PickupEffectsPath: null,
        DropEffectsPath: null,
        PersistenceDataAssetPath: null,
        TrailingUnverifiedPayload: null);

    /// <summary><c>DA_Item_Salvage_Trinket_EmptyWineBottle</c>.</summary>
    public static SalvageBatchThirtyFiveItemDefinition TrinketEmptyWineBottle { get; } = new(
        Name: "Trinket_EmptyWineBottle",
        DataAssetPackage: "/Game/Pioneer/Items/Salvage/Trinket_EmptyWineBottle/DA_Item_Salvage_Trinket_EmptyWineBottle",
        ItemClass: "/Game/Pioneer/Items/Salvage/Trinket_EmptyWineBottle/BP_Item_Salvage_Trinket_EmptyWineBottle.BP_Item_Salvage_Trinket_EmptyWineBottle_C",
        DefaultPickupMesh: "/Game/Pioneer/Items/Salvage/Trinket_EmptyWineBottle/SM_EmptyWineBottle_01_A.SM_EmptyWineBottle_01_A",
        CanDrop: null,
        Weight: 0.2,
        ItemCategory: 14,
        Purpose: 12,
        DevelopmentAvailability: 2,
        MaxStackCount: 5,
        DialogueObjectTag: "DialogueBucketParameter.Item.EmptyWineBottle",
        DropTags: [
            "Item.Drop.Type.Salvage.Trinket",
            "Item.Drop.Category.Area.Residential",
            "Item.Drop.Tier.Mid",
            "Item.Drop.Type.QuestItem",
            "Item.Drop.Category.Area.Commercial",
        ],
        StaticLootAvoidGroups: [
            "Item.Drop.Type.Salvage.Trinket",
        ],
        StaticLootPlacement: [
            new SalvageBatchThirtyFiveLootPlacement(
                "Socket.LootContainer.Residential",
                [
                    "Socket.LootContainer.Residential.Wrh.Desk.DrawerSmall",
                ]),
            new SalvageBatchThirtyFiveLootPlacement(
                "Socket.Loot",
                [
                    "Socket.Loot.Armchair",
                    "Socket.Loot.Cabinet",
                    "Socket.Loot.CartSupplies",
                    "Socket.Loot.Chair",
                    "Socket.Loot.Closet",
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
            new SalvageBatchThirtyFiveLootPlacement(
                "Socket.LootContainer.Commercial",
                [
                    "Socket.LootContainer.Commercial.CashRegister",
                    "Socket.LootContainer.Commercial.Freezer",
                    "Socket.LootContainer.Commercial.Gvt.Trashbin",
                    "Socket.LootContainer.Commercial.InformationTerminal",
                    "Socket.LootContainer.Commercial.SosBooth01",
                    "Socket.LootContainer.Electrical.CoffeeMachine01",
                ]),
            new SalvageBatchThirtyFiveLootPlacement(
                "Socket.LootContainer.Industrial",
                [
                    "Socket.LootContainer.Industrial.RsrMachineM01.Door",
                    "Socket.LootContainer.Industrial.Wrh.ToolTrolley",
                ]),
            new SalvageBatchThirtyFiveLootPlacement("Socket.LootContainer.Generic", []),
        ],
        Tags: [
            "Online.Release.Base",
        ],
        InventoryItemTypeTags: [
            "Inventory.ItemType.Misc.Trinket",
        ],
        PickupEffectsImport: -5,
        DropEffectsImport: -4,
        PersistenceDataAssetImport: -13,
        PickupEffectsPath: null,
        DropEffectsPath: null,
        PersistenceDataAssetPath: null,
        TrailingUnverifiedPayload: null);

    /// <summary><c>DA_Item_Salvage_Trinket_ExpiredRespirator</c>.</summary>
    public static SalvageBatchThirtyFiveItemDefinition TrinketExpiredRespirator { get; } = new(
        Name: "Trinket_ExpiredRespirator",
        DataAssetPackage: "/Game/Pioneer/Items/Salvage/Trinket_ExpiredRespirator/DA_Item_Salvage_Trinket_ExpiredRespirator",
        ItemClass: "/Game/Pioneer/Items/Salvage/Trinket_ExpiredRespirator/BP_Item_Salvage_Trinket_ExpiredRespirator.BP_Item_Salvage_Trinket_ExpiredRespirator_C",
        DefaultPickupMesh: "/Game/Pioneer/Items/Salvage/Trinket_ExpiredRespirator/SM_ExpiredRespirator_01.SM_ExpiredRespirator_01",
        CanDrop: null,
        Weight: 2,
        ItemCategory: 14,
        Purpose: 12,
        DevelopmentAvailability: 2,
        MaxStackCount: 3,
        DialogueObjectTag: "DialogueBucketParameter.Item.ExpiredRespirator",
        DropTags: [
            "Item.Drop.Category.Area.Medical",
            "Item.Drop.Tier.Low",
            "Item.Drop.Type.Salvage.Recyclables",
        ],
        StaticLootAvoidGroups: [
            "Item.Drop.Type.Salvage.Recyclables",
        ],
        StaticLootPlacement: [
            new SalvageBatchThirtyFiveLootPlacement(
                "Socket.Loot.Medical",
                [
                    "Socket.Loot.Medical.LabSet",
                ]),
            new SalvageBatchThirtyFiveLootPlacement("Socket.LootContainer.Medical", []),
        ],
        Tags: [
            "FE.Actors.RaiderDen.Item.Shelf",
            "Online.Release.Base",
        ],
        InventoryItemTypeTags: [
            "Inventory.ItemType.Misc",
        ],
        PickupEffectsImport: -5,
        DropEffectsImport: -4,
        PersistenceDataAssetImport: -13,
        PickupEffectsPath: null,
        DropEffectsPath: null,
        PersistenceDataAssetPath: null,
        TrailingUnverifiedPayload: null);

    /// <summary>All 10 extracted salvage trinket definitions in batch 35 (final).</summary>
    public static ImmutableArray<SalvageBatchThirtyFiveItemDefinition> All { get; } =
    [
        TrinketBoatModelD02,
        TrinketBoatModelE,
        TrinketBoatModelE02,
        TrinketBreathtakingSnowGlobe,
        TrinketBurntoutCandles,
        TrinketCoffeePot,
        TrinketDeflatedFootball,
        TrinketDogCollar,
        TrinketEmptyWineBottle,
        TrinketExpiredRespirator,
    ];
}
