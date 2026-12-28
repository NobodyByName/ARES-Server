using System.Collections.Immutable;

namespace Ares.Structs.Game.Inventory;

/// <summary>
/// Serialized <c>StaticLootPlacement</c> socket entry for salvage batch 33.
/// </summary>
public sealed record SalvageBatchThirtyThreeLootPlacement(
    string SocketTag,
    ImmutableArray<string> ExcludeTags);

/// <summary>
/// Verified cooked properties for an extracted salvage <c>ItemDataAsset</c> (<c>DA_Item_Salvage_*</c>) in batch 33.
/// Fields absent from an asset or referencing unresolved imports remain explicitly <c>null</c>.
/// </summary>
public sealed record SalvageBatchThirtyThreeItemDefinition(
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
    ImmutableArray<string> DropTags,
    ImmutableArray<string>? StaticLootAvoidGroups,
    ImmutableArray<SalvageBatchThirtyThreeLootPlacement>? StaticLootPlacement,
    ImmutableArray<string>? QuestTags,
    ImmutableArray<string> Tags,
    ImmutableArray<string> InventoryItemTypeTags,
    string? PickupEffectsPath,
    string? DropEffectsPath,
    string? PersistenceDataAssetPath,
    string? TrailingUnverifiedPayload);

/// <summary>
/// Verified salvage item definitions (batch 33) extracted from cooked Arc Raiders 2.3.0
/// (UE 5.7.4, CL1438640) assets. Absent or unresolved fields remain explicitly <c>null</c>.
/// </summary>
public static class SalvageBatchThirtyThreeCatalog
{
    /// <summary><c>DA_Item_Salvage_TurboPump_01</c>.</summary>
    public static SalvageBatchThirtyThreeItemDefinition TurboPump01 { get; } = new(
        Name: "TurboPump_01",
        DataAssetPackage: "/Game/Pioneer/Items/Salvage/TurboPump_01/DA_Item_Salvage_TurboPump_01",
        ItemClass: "/Game/Pioneer/Items/Salvage/TurboPump_01/BP_Item_Salvage_TurboPump_01.BP_Item_Salvage_TurboPump_01_C",
        DefaultPickupMesh: "/Game/Pioneer/Items/Salvage/TurboPump_01/SM_TurboPump_01_A.SM_TurboPump_01_A",
        CanDrop: null,
        Weight: 3,
        ItemCategory: 14,
        Purpose: 12,
        DevelopmentAvailability: 2,
        MaxStackCount: 3,
        DialogueObjectTag: "DialogueBucketParameter.Item.TurboPump",
        DropTags: [
            "Item.Drop.Category.Area.Exodus",
            "Item.Drop.Type.Salvage.Recyclables",
            "Item.Drop.Tier.Mid",
        ],
        StaticLootAvoidGroups: [
            "Item.Drop.Type.Salvage.Recyclables",
            "Item.Drop.Category.Area.Exodus",
        ],
        StaticLootPlacement: [
            new SalvageBatchThirtyThreeLootPlacement("Socket.Loot.WrhShelf01", []),
            new SalvageBatchThirtyThreeLootPlacement("Socket.Loot.TrolleyCargo", []),
            new SalvageBatchThirtyThreeLootPlacement("Socket.LootContainer.Exodus", []),
            new SalvageBatchThirtyThreeLootPlacement("Socket.LootContainer.Industrial.Wrh.ShippingCon.Drawer", []),
            new SalvageBatchThirtyThreeLootPlacement(
                "Socket.Loot",
                [
                    "Socket.Loot.Armchair",
                    "Socket.Loot.Cabinet",
                    "Socket.Loot.Chair",
                    "Socket.Loot.CheckoutConveyor",
                    "Socket.Loot.Closet",
                    "Socket.Loot.Console",
                    "Socket.Loot.DeskDisplay",
                    "Socket.Loot.KitchenModules",
                    "Socket.Loot.Medical",
                    "Socket.Loot.Nature",
                    "Socket.Loot.Shelves",
                    "Socket.Loot.Sofa",
                ]),
        ],
        QuestTags: null,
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

    /// <summary><c>DA_Item_Salvage_UncommonAscensionModule</c>.</summary>
    public static SalvageBatchThirtyThreeItemDefinition UncommonAscensionModule { get; } = new(
        Name: "UncommonAscensionModule",
        DataAssetPackage: "/Game/Pioneer/Items/Salvage/UncommonAscensionModule/DA_Item_Salvage_UncommonAscensionModule",
        ItemClass: "/Game/Pioneer/Items/Salvage/UncommonAscensionModule/BP_Item_Salvage_UncommonAscensionModule.BP_Item_Salvage_UncommonAscensionModule_C",
        DefaultPickupMesh: "/Game/Pioneer/Items/Shared/AscensionModule_01/SM_AscensionModule_02.SM_AscensionModule_02",
        CanDrop: null,
        Weight: 0.5,
        ItemCategory: 14,
        Purpose: 12,
        DevelopmentAvailability: 2,
        MaxStackCount: null,
        DialogueObjectTag: "DialogueBucketParameter.Item.AmplificationModuleMKII",
        DropTags: [
            "Item.Drop.Category.Area.Frigate",
            "Item.Drop.Category.Area.Collector",
            "Item.Drop.Type.Salvage.Ascension.Module",
            "Item.Drop.Rarity.02Uncommon",
        ],
        StaticLootAvoidGroups: null,
        StaticLootPlacement: null,
        QuestTags: [
            "Quest.Groups.Items.AscensionModules",
        ],
        Tags: [
            "Online.Release.2.0",
        ],
        InventoryItemTypeTags: [
            "Inventory.ItemType.Misc",
        ],
        PickupEffectsPath: null,
        DropEffectsPath: null,
        PersistenceDataAssetPath: null,
        TrailingUnverifiedPayload: null);

    /// <summary><c>DA_Item_Salvage_Vase_01</c>.</summary>
    public static SalvageBatchThirtyThreeItemDefinition Vase01 { get; } = new(
        Name: "Vase_01",
        DataAssetPackage: "/Game/Pioneer/Items/Salvage/Vase_01/DA_Item_Salvage_Vase_01",
        ItemClass: "/Game/Pioneer/Items/Salvage/Vase_01/BP_Item_Salvage_Vase_01.BP_Item_Salvage_Vase_01_C",
        DefaultPickupMesh: "/Game/Pioneer/Items/Salvage/Vase_01/SM_Vase_01_A.SM_Vase_01_A",
        CanDrop: null,
        Weight: 0.3,
        ItemCategory: 14,
        Purpose: 12,
        DevelopmentAvailability: 2,
        MaxStackCount: 3,
        DialogueObjectTag: "DialogueBucketParameter.Item.Vase",
        DropTags: [
            "Item.Drop.Category.Area.OldWorld",
            "Item.Drop.Category.Area.Residential",
            "Item.Drop.Tier.High",
            "Item.Drop.Type.Salvage.Trinket.Birdnest",
        ],
        StaticLootAvoidGroups: [
            "Item.Drop.Type.Salvage.Trinket",
        ],
        StaticLootPlacement: [
            new SalvageBatchThirtyThreeLootPlacement(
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
            new SalvageBatchThirtyThreeLootPlacement(
                "Socket.LootContainer.Commercial",
                [
                    "Socket.LootContainer.Commercial.Freezer",
                    "Socket.LootContainer.Commercial.Fridge",
                    "Socket.LootContainer.Commercial.InformationTerminal",
                    "Socket.LootContainer.Commercial.SosBooth01",
                    "Socket.LootContainer.Electrical.CoffeeMachine01",
                ]),
            new SalvageBatchThirtyThreeLootPlacement("Socket.LootContainer.Medical", []),
            new SalvageBatchThirtyThreeLootPlacement("Socket.LootCOntainer.Medical.RsrCartShelf", []),
            new SalvageBatchThirtyThreeLootPlacement(
                "Socket.LootContainer.Industrial",
                [
                    "Socket.LootContainer.Industrial.RsrMachineM01.Door",
                    "Socket.LootContainer.Industrial.Wrh.ToolTrolley.Tray",
                ]),
            new SalvageBatchThirtyThreeLootPlacement(
                "Socket.LootContainer.Residential",
                [
                    "Socket.LootContainer.Residential.Refrigerator_01",
                    "Socket.LootContainer.Residential.Trashbin",
                ]),
            new SalvageBatchThirtyThreeLootPlacement("Socket.LootContainer.OldWorld", []),
        ],
        QuestTags: null,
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

    /// <summary><c>DA_Item_Salvage_VintageSteeringWheel_01</c>.</summary>
    public static SalvageBatchThirtyThreeItemDefinition VintageSteeringWheel01 { get; } = new(
        Name: "VintageSteeringWheel_01",
        DataAssetPackage: "/Game/Pioneer/Items/Salvage/VintageSteeringWheel_01/DA_Item_Salvage_VintageSteeringWheel_01",
        ItemClass: "/Game/Pioneer/Items/Salvage/VintageSteeringWheel_01/BP_Item_Salvage_VintageSteeringWheel_01.BP_Item_Salvage_VintageSteeringWheel_01_C",
        DefaultPickupMesh: "/Game/Pioneer/Items/Salvage/VintageSteeringWheel_01/SM_VintageSteeringWheel_01_A.SM_VintageSteeringWheel_01_A",
        CanDrop: null,
        Weight: 0.5,
        ItemCategory: 14,
        Purpose: 12,
        DevelopmentAvailability: 2,
        MaxStackCount: 5,
        DialogueObjectTag: "DialogueBucketParameter.Item.VintageSteeringWheel",
        DropTags: [
            "Item.Drop.Type.Salvage.Trinket",
            "Item.Drop.Tier.Mid",
            "Item.Drop.Category.Area.OldWorld",
            "Item.Drop.Category.Area.Mechanical",
        ],
        StaticLootAvoidGroups: [
            "Item.Drop.Type.Salvage.Trinket",
        ],
        StaticLootPlacement: [
            new SalvageBatchThirtyThreeLootPlacement(
                "Socket.Loot",
                [
                    "Socket.Loot.Nature",
                ]),
            new SalvageBatchThirtyThreeLootPlacement(
                "Socket.LootContainer.Industrial",
                [
                    "Socket.LootContainer.Industrial.RsrMachineM01.Door",
                ]),
            new SalvageBatchThirtyThreeLootPlacement("Socket.Loot.Car01", []),
            new SalvageBatchThirtyThreeLootPlacement("Socket.Loot.Car02", []),
            new SalvageBatchThirtyThreeLootPlacement("Socket.Loot.Car03", []),
        ],
        QuestTags: null,
        Tags: [
            "Online.Release.1.33",
            "FE.Actors.RaiderDen.Item.Floor",
            "ItemSize.Medium",
        ],
        InventoryItemTypeTags: [
            "Inventory.ItemType.Misc.Trinket",
        ],
        PickupEffectsPath: null,
        DropEffectsPath: null,
        PersistenceDataAssetPath: null,
        TrailingUnverifiedPayload: null);

    /// <summary><c>DA_Item_Salvage_VoltageConverter</c>.</summary>
    public static SalvageBatchThirtyThreeItemDefinition VoltageConverter { get; } = new(
        Name: "VoltageConverter",
        DataAssetPackage: "/Game/Pioneer/Items/Salvage/VoltageConverter/DA_Item_Salvage_VoltageConverter",
        ItemClass: "/Game/Pioneer/Items/Salvage/VoltageConverter/BP_Item_Salvage_VoltageConverter.BP_Item_Salvage_VoltageConverter_C",
        DefaultPickupMesh: "/Game/Pioneer/Items/Salvage/VoltageConverter/SM_VoltageConverter_01_A.SM_VoltageConverter_01_A",
        CanDrop: null,
        Weight: 0.3,
        ItemCategory: 14,
        Purpose: 12,
        DevelopmentAvailability: 2,
        MaxStackCount: 5,
        DialogueObjectTag: "DialogueBucketParameter.Item.VoltageConverter",
        DropTags: [
            "Item.Drop.Category.Area.Electrical",
            "Item.Drop.Type.Salvage.Material.Rare",
        ],
        StaticLootAvoidGroups: null,
        StaticLootPlacement: [
            new SalvageBatchThirtyThreeLootPlacement(
                "Socket.LootContainer.Electrical",
                [
                    "Socket.LootContainer.Electrical.Cmr.WallAdd_03.Lid_01",
                    "Socket.LootContainer.Electrical.GeneratorM02.Lid01",
                    "Socket.LootContainer.Electrical.Transformer.PanelSmall",
                    "Socket.LootContainer.Electrical.SolarPanel03.HatchA",
                ]),
        ],
        QuestTags: null,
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

    /// <summary><c>DA_Item_Salvage_WaterFilter</c>.</summary>
    public static SalvageBatchThirtyThreeItemDefinition WaterFilter { get; } = new(
        Name: "WaterFilter",
        DataAssetPackage: "/Game/Pioneer/Items/Salvage/WaterFilter/DA_Item_Salvage_WaterFilter",
        ItemClass: "/Game/Pioneer/Items/Salvage/WaterFilter/BP_Item_Salvage_WaterFilter.BP_Item_Salvage_WaterFilter_C",
        DefaultPickupMesh: "/Game/Pioneer/Items/Salvage/WaterFilter/SM_WaterFilter_01_A.SM_WaterFilter_01_A",
        CanDrop: null,
        Weight: 2,
        ItemCategory: 14,
        Purpose: 12,
        DevelopmentAvailability: 2,
        MaxStackCount: 3,
        DialogueObjectTag: "DialogueBucketParameter.Item.WaterFilter",
        DropTags: [
            "Item.Drop.Category.Area.Industrial",
            "Item.Drop.Type.Salvage.Recyclables",
            "Item.Drop.Tier.Mid",
            "Item.Drop.Type.QuestItem",
        ],
        StaticLootAvoidGroups: [
            "Item.Drop.Type.Salvage.Recyclables",
        ],
        StaticLootPlacement: [
            new SalvageBatchThirtyThreeLootPlacement(
                "Socket.LootContainer.Industrial",
                [
                    "Socket.LootContainer.Industrial.RsrMachineM01.Door",
                    "Socket.LootContainer.Industrial.Wrh.ToolTrolley.Tray",
                ]),
            new SalvageBatchThirtyThreeLootPlacement(
                "Socket.Loot",
                [
                    "Socket.Loot.Armchair",
                    "Socket.Loot.Bus",
                    "Socket.Loot.Cabinet",
                    "Socket.Loot.Car01",
                    "Socket.Loot.Car02",
                    "Socket.Loot.Car03",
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
                    "Socket.Loot.Security",
                    "Socket.Loot.Shelves",
                    "Socket.Loot.Sofa",
                    "Socket.Loot.Table",
                    "Socket.Loot.TruckUtility_02",
                ]),
        ],
        QuestTags: null,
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

    /// <summary><c>DA_Item_Salvage_WaterPump</c>.</summary>
    public static SalvageBatchThirtyThreeItemDefinition WaterPump { get; } = new(
        Name: "WaterPump",
        DataAssetPackage: "/Game/Pioneer/Items/Salvage/WaterPump/DA_Item_Salvage_WaterPump",
        ItemClass: "/Game/Pioneer/Items/Salvage/WaterPump/BP_Item_Salvage_WaterPump.BP_Item_Salvage_WaterPump_C",
        DefaultPickupMesh: "/Game/Pioneer/Items/Salvage/WaterPump/SM_WaterPump_01_A.SM_WaterPump_01_A",
        CanDrop: null,
        Weight: 2,
        ItemCategory: 14,
        Purpose: 12,
        DevelopmentAvailability: 2,
        MaxStackCount: 3,
        DialogueObjectTag: "DialogueBucketParameter.Item.WaterPump",
        DropTags: [
            "Item.Drop.Type.Salvage.Recyclables",
            "Item.Drop.Category.Area.Industrial",
            "Item.Drop.Category.Area.Mechanical",
            "Item.Drop.Tier.Mid",
            "Item.Drop.Type.QuestItem",
        ],
        StaticLootAvoidGroups: [
            "Item.Drop.Type.Salvage.Recyclables",
        ],
        StaticLootPlacement: [
            new SalvageBatchThirtyThreeLootPlacement(
                "Socket.LootContainer.Industrial",
                [
                    "Socket.LootContainer.Industrial.RsrMachineM01.Door",
                    "Socket.LootContainer.Industrial.Wrh.ToolTrolley.Tray",
                ]),
            new SalvageBatchThirtyThreeLootPlacement(
                "Socket.Loot",
                [
                    "Socket.Loot.Armchair",
                    "Socket.Loot.Bus",
                    "Socket.Loot.Cabinet",
                    "Socket.Loot.Car01",
                    "Socket.Loot.Car02",
                    "Socket.Loot.Car03",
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
                    "Socket.Loot.Security",
                    "Socket.Loot.Shelves",
                    "Socket.Loot.Sofa",
                    "Socket.Loot.Table",
                    "Socket.Loot.TruckUtility_02",
                ]),
        ],
        QuestTags: null,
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

    /// <summary><c>DA_Item_Salvage_Wires</c>.</summary>
    public static SalvageBatchThirtyThreeItemDefinition Wires { get; } = new(
        Name: "Wires",
        DataAssetPackage: "/Game/Pioneer/Items/Salvage/Wires/DA_Item_Salvage_Wires",
        ItemClass: "/Game/Pioneer/Items/Salvage/Wires/BP_Item_Salvage_Wires.BP_Item_Salvage_Wires_C",
        DefaultPickupMesh: "/Game/Pioneer/Items/Salvage/Wires/SM_Wires_01_A.SM_Wires_01_A",
        CanDrop: null,
        Weight: 0.25,
        ItemCategory: 14,
        Purpose: 12,
        DevelopmentAvailability: 2,
        MaxStackCount: 15,
        DialogueObjectTag: "DialogueBucketParameter.Item.Wires",
        DropTags: [
            "Item.Drop.Category.Area.Electrical",
            "Item.Drop.Category.Area.Technological",
            "Item.Drop.Type.Salvage.Material.Uncommon",
        ],
        StaticLootAvoidGroups: null,
        StaticLootPlacement: [
            new SalvageBatchThirtyThreeLootPlacement("Socket.LootContainer.Electrical", []),
            new SalvageBatchThirtyThreeLootPlacement("Socket.LootContainer.Tech", []),
            new SalvageBatchThirtyThreeLootPlacement(
                "Socket.LootContainer.Mechanical",
                [
                    "Socket.LootContainer.Mechanical.Bus.Lid2",
                    "Socket.LootContainer.Mechanical.Bus.Lid1",
                    "Socket.LootContainer.Mechanical.PressureMonitor",
                    "Socket.LootContainer.Mechanical.UtilityTruck",
                ]),
            new SalvageBatchThirtyThreeLootPlacement(
                "Socket.Loot",
                [
                    "Socket.Loot.Nature",
                ]),
            new SalvageBatchThirtyThreeLootPlacement("Socket.LootContainer.Generic", []),
        ],
        QuestTags: null,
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

    /// <summary><c>DA_Item_Salvage_WovenCloth</c>.</summary>
    public static SalvageBatchThirtyThreeItemDefinition WovenCloth { get; } = new(
        Name: "WovenCloth",
        DataAssetPackage: "/Game/Pioneer/Items/Salvage/WovenCloth/DA_Item_Salvage_WovenCloth",
        ItemClass: "/Game/Pioneer/Items/Salvage/WovenCloth/BP_Item_Salvage_WovenCloth.BP_Item_Salvage_WovenCloth_C",
        DefaultPickupMesh: "/Game/Pioneer/Items/Salvage/WovenCloth/SM_WovenCloth_01_A.SM_WovenCloth_01_A",
        CanDrop: null,
        Weight: 0.25,
        ItemCategory: 14,
        Purpose: 12,
        DevelopmentAvailability: 2,
        MaxStackCount: 10,
        DialogueObjectTag: "DialogueBucketParameter.Item.WovenCloth",
        DropTags: [
            "Item.Drop.Category.Area.Residential",
            "Item.Drop.Category.Area.Medical",
            "Item.Drop.Category.Area.Commercial",
            "Item.Drop.Type.Salvage.Material.Uncommon",
        ],
        StaticLootAvoidGroups: null,
        StaticLootPlacement: [
            new SalvageBatchThirtyThreeLootPlacement("Socket.LootContainer.Medical", []),
            new SalvageBatchThirtyThreeLootPlacement("Socket.Loot.Medical", []),
            new SalvageBatchThirtyThreeLootPlacement(
                "Socket.LootContainer.Residential",
                [
                    "Socket.LootContainer.Residential.CupboardKitchen",
                    "Socket.LootContainer.Residential.Refrigerator_01",
                    "Socket.LootContainer.Residential.TVUnit",
                    "Socket.LootContainer.Residential.Wrh",
                ]),
            new SalvageBatchThirtyThreeLootPlacement(
                "Socket.LootContainer.Commercial",
                [
                    "Socket.LootContainer.Commercial.CashRegister",
                    "Socket.LootContainer.Commercial.Freezer",
                    "Socket.LootContainer.Commercial.Fridge",
                    "Socket.LootContainer.Commercial.InformationTerminal",
                    "Socket.LootContainer.Commercial.SosBooth01",
                ]),
            new SalvageBatchThirtyThreeLootPlacement("Socket.LootContainer.OldWorld", []),
            new SalvageBatchThirtyThreeLootPlacement("Socket.LootContainer.Generic", []),
        ],
        QuestTags: null,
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

    /// <summary>All nine extracted salvage item definitions in batch 33.</summary>
    public static ImmutableArray<SalvageBatchThirtyThreeItemDefinition> All { get; } = [
        TurboPump01,
        UncommonAscensionModule,
        Vase01,
        VintageSteeringWheel01,
        VoltageConverter,
        WaterFilter,
        WaterPump,
        Wires,
        WovenCloth,
    ];
}
