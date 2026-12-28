using System.Collections.Immutable;

namespace Ares.Structs.Game.Inventory;

/// <summary>
/// Serialized <c>StaticLootPlacement</c> socket entry for salvage batch 18.
/// </summary>
public sealed record SalvageBatchEighteenLootPlacement(
    string SocketTag,
    ImmutableArray<string> ExcludeTags);

/// <summary>
/// Verified cooked properties for an extracted salvage <c>ItemDataAsset</c> (<c>DA_Item_Salvage_*</c>) in batch 18.
/// Fields absent from an asset or referencing unresolved imports remain explicitly <c>null</c>.
/// </summary>
public sealed record SalvageBatchEighteenItemDefinition(
    string Name,
    string DataAssetPackage,
    string ItemClass,
    string DefaultPickupMesh,
    bool? CanDrop,
    double? Weight,
    int ItemCategory,
    int Purpose,
    int DevelopmentAvailability,
    int? MaxStackCount,
    string DialogueObjectTag,
    ImmutableArray<string>? DropTags,
    ImmutableArray<string>? StaticLootAvoidGroups,
    ImmutableArray<SalvageBatchEighteenLootPlacement>? StaticLootPlacement,
    ImmutableArray<string> Tags,
    ImmutableArray<string> InventoryItemTypeTags,
    string? PickupEffectsPath,
    string? DropEffectsPath,
    string? PersistenceDataAssetPath);

/// <summary>
/// Verified salvage item definitions (batch 18) extracted from cooked Arc Raiders 2.3.0
/// (UE 5.7.4, CL1438640) assets. Absent or unresolved fields remain explicitly <c>null</c>.
/// </summary>
public static class SalvageBatchEighteenCatalog
{
    /// <summary><c>DA_Item_Salvage_NumberPlate</c>.</summary>
    public static SalvageBatchEighteenItemDefinition NumberPlate { get; } = new(
        Name: "NumberPlate",
        DataAssetPackage: "/Game/Pioneer/Items/Salvage/NumberPlate/DA_Item_Salvage_NumberPlate",
        ItemClass: "/Game/Pioneer/Items/Salvage/NumberPlate/BP_Item_Salvage_NumberPlate.BP_Item_Salvage_NumberPlate_C",
        DefaultPickupMesh: "/Game/Pioneer/Items/Salvage/NumberPlate/SM_NumberPlate_01_A.SM_NumberPlate_01_A",
        CanDrop: null,
        Weight: 0.8,
        ItemCategory: 14,
        Purpose: 12,
        DevelopmentAvailability: 2,
        MaxStackCount: 3,
        DialogueObjectTag: "DialogueBucketParameter.Item.NumberPlate",
        DropTags: [
            "Item.Drop.Category.Area.Mechanical",
            "Item.Drop.Type.Salvage.Recyclables",
            "Item.Drop.Tier.Low",
        ],
        StaticLootAvoidGroups: [
            "Item.Drop.Type.Salvage.Recyclables",
        ],
        StaticLootPlacement: [
            new SalvageBatchEighteenLootPlacement(
                SocketTag: "Socket.LootContainer.Mechanical",
                ExcludeTags: [
                    "Socket.LootContainer.Mechanical.CompressorTrailer",
                    "Socket.LootContainer.Mechanical.PressureMonitor",
                    "Socket.LootContainer.Mechanical.UtilityTruck",
                    "Socket.LootContainer.Mechanical.StreetSweeper",
                    "Socket.LootContainer.Mechanical.Rover",
                ]),
            new SalvageBatchEighteenLootPlacement(
                SocketTag: "Socket.Loot",
                ExcludeTags: [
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
                    "Socket.Loot.Table",
                ]),
        ],
        Tags: [
            "FE.Actors.RaiderDen.Item.Shelf",
            "Online.Release.Base",
        ],
        InventoryItemTypeTags: [
            "Inventory.ItemType.Misc",
        ],
        PickupEffectsPath: null,
        DropEffectsPath: null,
        PersistenceDataAssetPath: null);

    /// <summary><c>DA_Item_Salvage_Oil</c>.</summary>
    public static SalvageBatchEighteenItemDefinition Oil { get; } = new(
        Name: "Oil",
        DataAssetPackage: "/Game/Pioneer/Items/Salvage/Oil/DA_Item_Salvage_Oil",
        ItemClass: "/Game/Pioneer/Items/Salvage/Oil/BP_Item_Salvage_Oil.BP_Item_Salvage_Oil_C",
        DefaultPickupMesh: "/Game/Pioneer/Items/Salvage/Oil/SM_OilCan_01_A.SM_OilCan_01_A",
        CanDrop: null,
        Weight: 0.25,
        ItemCategory: 14,
        Purpose: 12,
        DevelopmentAvailability: 2,
        MaxStackCount: 15,
        DialogueObjectTag: "DialogueBucketParameter.Item.Oil",
        DropTags: [
            "Item.Drop.Category.Area.Mechanical",
            "Item.Drop.Type.QuestItem",
            "Item.Drop.Type.Salvage.Material.Uncommon",
        ],
        StaticLootAvoidGroups: null,
        StaticLootPlacement: [
            new SalvageBatchEighteenLootPlacement(
                SocketTag: "Socket.LootContainer.Mechanical",
                ExcludeTags: []),
            new SalvageBatchEighteenLootPlacement(
                SocketTag: "Socket.Loot",
                ExcludeTags: [
                    "Socket.Loot.Nature",
                    "Socket.Loot.Armchair",
                    "Socket.Loot.Cabinet",
                    "Socket.Loot.Chair",
                    "Socket.Loot.CheckoutConveyor",
                    "Socket.Loot.Closet",
                    "Socket.Loot.Counter",
                    "Socket.Loot.Desk",
                    "Socket.Loot.DeskDisplay",
                    "Socket.Loot.KitchenModules",
                    "Socket.Loot.Medical",
                    "Socket.Loot.Sofa",
                    "Socket.Loot.Table",
                    "Socket.Loot.Console",
                    "Socket.Loot.CartSupplies",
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
        PersistenceDataAssetPath: null);

    /// <summary><c>DA_Item_Salvage_OldBook</c>.</summary>
    public static SalvageBatchEighteenItemDefinition OldBook { get; } = new(
        Name: "OldBook",
        DataAssetPackage: "/Game/Pioneer/Items/Salvage/OldBook/DA_Item_Salvage_OldBook",
        ItemClass: "/Game/Pioneer/Items/Salvage/OldBook/BP_Item_Salvage_OldBook.BP_Item_Salvage_OldBook_C",
        DefaultPickupMesh: "/Game/Pioneer/Items/Salvage/OldBook/SM_ScienceMagazine_01_A.SM_ScienceMagazine_01_A",
        CanDrop: null,
        Weight: 0.5,
        ItemCategory: 14,
        Purpose: 12,
        DevelopmentAvailability: 2,
        MaxStackCount: 5,
        DialogueObjectTag: "DialogueBucketParameter.Item.BatteredPaperback",
        DropTags: [
            "Item.Drop.Category.Area.OldWorld",
            "Item.Drop.Category.Area.Residential",
            "Item.Drop.Type.Salvage.ResearchItems",
            "Item.Drop.Type.Salvage.Material.Uncommon",
        ],
        StaticLootAvoidGroups: null,
        StaticLootPlacement: [
            new SalvageBatchEighteenLootPlacement(
                SocketTag: "Socket.Loot",
                ExcludeTags: []),
            new SalvageBatchEighteenLootPlacement(
                SocketTag: "Socket.LootContainer.Residential",
                ExcludeTags: [
                    "Socket.LootContainer.Residential.Refrigerator_01",
                ]),
            new SalvageBatchEighteenLootPlacement(
                SocketTag: "Socket.LootContainer.Commercial",
                ExcludeTags: [
                    "Socket.LootContainer.Commercial.CashRegister",
                    "Socket.LootContainer.Commercial.Freezer",
                    "Socket.LootContainer.Commercial.Fridge",
                    "Socket.LootContainer.Commercial.InformationTerminal",
                    "Socket.LootContainer.Commercial.SosBooth01",
                    "Socket.LootContainer.Commercial.VendingMachine",
                    "Socket.LootContainer.Commercial.StackingBox",
                    "Socket.LootContainer.Electrical.LargeTicketBooth",
                    "Socket.LootContainer.Electrical.PhoneBooth",
                ]),
            new SalvageBatchEighteenLootPlacement(
                SocketTag: "Socket.LootContainer.Medical",
                ExcludeTags: []),
        ],
        Tags: [
            "Online.Release.2.0",
            "Research.ItemType.Study",
        ],
        InventoryItemTypeTags: [
            "Inventory.ItemType.Misc",
        ],
        PickupEffectsPath: null,
        DropEffectsPath: null,
        PersistenceDataAssetPath: null);

    /// <summary><c>DA_Item_Salvage_Paint</c>.</summary>
    public static SalvageBatchEighteenItemDefinition Paint { get; } = new(
        Name: "Paint",
        DataAssetPackage: "/Game/Pioneer/Items/Salvage/Paint/DA_Item_Salvage_Paint",
        ItemClass: "/Game/Pioneer/Items/Salvage/Paint/BP_Item_Salvage_Paint.BP_Item_Salvage_Paint_C",
        DefaultPickupMesh: "/Game/Pioneer/Items/Salvage/PaintParts_01/SM_PaintParts_01_A.SM_PaintParts_01_A",
        CanDrop: null,
        Weight: 0.1,
        ItemCategory: 14,
        Purpose: 12,
        DevelopmentAvailability: 2,
        MaxStackCount: 500,
        DialogueObjectTag: "DialogueBucketParameter.Item.StencilParts",
        DropTags: [
            "Item.Drop.Category.Area.Residential",
            "Item.Drop.Category.Area.Commercial",
            "Item.Drop.Category.Area.Industrial",
            "Item.Drop.Type.Salvage.Material.OutpostMaterial",
        ],
        StaticLootAvoidGroups: null,
        StaticLootPlacement: [
            new SalvageBatchEighteenLootPlacement(
                SocketTag: "Socket.LootContainer.Residential",
                ExcludeTags: [
                    "Socket.LootContainer.Residential.Refrigerator_01",
                    "Socket.LootContainer.Residential.Wrh.Desk.DrawerSmall",
                ]),
            new SalvageBatchEighteenLootPlacement(
                SocketTag: "Socket.LootContainer.Commercial",
                ExcludeTags: [
                    "Socket.LootContainer.Commercial.CashRegister",
                    "Socket.LootContainer.Commercial.Freezer",
                    "Socket.LootContainer.Commercial.Fridge",
                ]),
        ],
        Tags: [
            "Online.Release.2.0",
        ],
        InventoryItemTypeTags: [
            "Inventory.ItemType.Misc",
        ],
        PickupEffectsPath: null,
        DropEffectsPath: null,
        PersistenceDataAssetPath: null);

    /// <summary><c>DA_Item_Salvage_PaintedBox_01</c>.</summary>
    public static SalvageBatchEighteenItemDefinition PaintedBox01 { get; } = new(
        Name: "PaintedBox_01",
        DataAssetPackage: "/Game/Pioneer/Items/Salvage/PaintedBox_01/DA_Item_Salvage_PaintedBox_01",
        ItemClass: "/Game/Pioneer/Items/Salvage/PaintedBox_01/BP_Item_Salvage_PaintedBox_01.BP_Item_Salvage_PaintedBox_01_C",
        DefaultPickupMesh: "/Game/Pioneer/Items/Salvage/PaintedBox_01/SM_PaintedBox_01.SM_PaintedBox_01",
        CanDrop: null,
        Weight: 0.3,
        ItemCategory: 14,
        Purpose: 12,
        DevelopmentAvailability: 2,
        MaxStackCount: 3,
        DialogueObjectTag: "DialogueBucketParameter.Item.PaintedBox",
        DropTags: [
            "Item.Drop.Category.Area.OldWorld",
            "Item.Drop.Tier.Mid",
            "Item.Drop.Type.Salvage.Trinket.Birdnest",
        ],
        StaticLootAvoidGroups: [
            "Item.Drop.Type.Salvage.Trinket",
        ],
        StaticLootPlacement: [
            new SalvageBatchEighteenLootPlacement(
                SocketTag: "Socket.LootContainer.Residential",
                ExcludeTags: [
                    "Socket.LootContainer.Residential.CupboardKitchen",
                    "Socket.LootContainer.Residential.KitchenBench",
                    "Socket.LootContainer.Residential.Refrigerator_01",
                    "Socket.LootContainer.Residential.Wrh.Desk.DrawerSmall",
                ]),
            new SalvageBatchEighteenLootPlacement(
                SocketTag: "Socket.Loot",
                ExcludeTags: [
                    "Socket.Loot.Bus",
                    "Socket.Loot.Cabinet",
                    "Socket.Loot.CartSupplies",
                    "Socket.Loot.CheckoutConveyor",
                    "Socket.Loot.Console",
                    "Socket.Loot.Counter",
                    "Socket.Loot.Medical",
                    "Socket.Loot.Nature",
                    "Socket.Loot.StorageRack",
                    "Socket.Loot.TrolleyCargo",
                    "Socket.Loot.TrolleyTools",
                    "Socket.Loot.TruckUtility_02",
                    "Socket.Loot.Workstation",
                    "Socket.Loot.WrhShelf01",
                ]),
            new SalvageBatchEighteenLootPlacement(
                SocketTag: "Socket.LootContainer.OldWorld",
                ExcludeTags: []),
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
        PersistenceDataAssetPath: null);

    /// <summary><c>DA_Item_Salvage_Parachute_01</c>.</summary>
    public static SalvageBatchEighteenItemDefinition Parachute01 { get; } = new(
        Name: "Parachute_01",
        DataAssetPackage: "/Game/Pioneer/Items/Salvage/Parachute_01/DA_Item_Salvage_Parachute_01",
        ItemClass: "/Game/Pioneer/Items/Salvage/Parachute_01/BP_Item_Salvage_Parachute_01.BP_Item_Salvage_Parachute_01_C",
        DefaultPickupMesh: "/Game/Pioneer/Items/Salvage/Parachute_01/SM_Parachute_01_A.SM_Parachute_01_A",
        CanDrop: null,
        Weight: 0.8,
        ItemCategory: 14,
        Purpose: 12,
        DevelopmentAvailability: 2,
        MaxStackCount: 3,
        DialogueObjectTag: "DialogueBucketParameter.Item.BrokenParachute",
        DropTags: [
            "Item.Drop.Category.Area.Exodus",
            "Item.Drop.Type.Salvage.Recyclables",
            "Item.Drop.Tier.Low",
        ],
        StaticLootAvoidGroups: [
            "Item.Drop.Type.Salvage.Recyclables",
            "Item.Drop.Category.Area.Exodus",
        ],
        StaticLootPlacement: [
            new SalvageBatchEighteenLootPlacement(
                SocketTag: "Socket.Loot",
                ExcludeTags: [
                    "Socket.Loot.Armchair",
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
                    "Socket.Loot.Sofa",
                ]),
            new SalvageBatchEighteenLootPlacement(
                SocketTag: "Socket.LootContainer.Security",
                ExcludeTags: [
                    "Socket.LootContainer.Security.SecurityCamera01",
                    "Socket.LootContainer.Security.TruckScannerLeft01",
                    "Socket.LootContainer.Security.TruckScannerRight01",
                ]),
            new SalvageBatchEighteenLootPlacement(
                SocketTag: "Socket.LootContainer.Industrial.Wrh.ShippingCon.Drawer",
                ExcludeTags: []),
        ],
        Tags: [
            "FE.Actors.RaiderDen.Item.Floor",
            "Online.Release.Base",
        ],
        InventoryItemTypeTags: [
            "Inventory.ItemType.Misc",
        ],
        PickupEffectsPath: null,
        DropEffectsPath: null,
        PersistenceDataAssetPath: null);

    /// <summary><c>DA_Item_Salvage_PatrolCarKey</c>.</summary>
    public static SalvageBatchEighteenItemDefinition PatrolCarKey { get; } = new(
        Name: "PatrolCarKey",
        DataAssetPackage: "/Game/Pioneer/Items/Salvage/PatrolCarKey/DA_Item_Salvage_PatrolCarKey",
        ItemClass: "/Game/Pioneer/Items/Salvage/PatrolCarKey/BP_Item_Salvage_PatrolCarKey.BP_Item_Salvage_PatrolCarKey_C",
        DefaultPickupMesh: "/Game/Pioneer/Items/Salvage/PatrolCarKey/SM_PartrolCarKey_01_A.SM_PartrolCarKey_01_A",
        CanDrop: null,
        Weight: null,
        ItemCategory: 14,
        Purpose: 12,
        DevelopmentAvailability: 2,
        MaxStackCount: null,
        DialogueObjectTag: "DialogueBucketParameter.Item.PatrolCarKey",
        DropTags: [
            "Item.Drop.Type.Salvage.Material.UtilityKey",
            "Item.Drop.Rarity.02Uncommon",
            "Item.Drop.Type.Salvage.Key.PatrolCar",
        ],
        StaticLootAvoidGroups: [
            "Item.Drop.Type.Salvage.Key",
        ],
        StaticLootPlacement: null,
        Tags: [
            "Online.Release.Base",
        ],
        InventoryItemTypeTags: [
            "Inventory.ItemType.Misc",
        ],
        PickupEffectsPath: null,
        DropEffectsPath: null,
        PersistenceDataAssetPath: null);

    /// <summary><c>DA_Item_Salvage_Peppermint_Part</c>.</summary>
    public static SalvageBatchEighteenItemDefinition PeppermintPart { get; } = new(
        Name: "Peppermint_Part",
        DataAssetPackage: "/Game/Pioneer/Items/Salvage/Peppermint_Part/DA_Item_Salvage_Peppermint_Part",
        ItemClass: "/Game/Pioneer/Items/Salvage/Peppermint_Part/BP_Item_Salvage_Peppermint_Part.BP_Item_Salvage_Peppermint_Part_C",
        DefaultPickupMesh: "/Game/Pioneer/Items/Salvage/Peppermint_Part/SM_Peppermint_Part_01_A.SM_Peppermint_Part_01_A",
        CanDrop: null,
        Weight: 10.0,
        ItemCategory: 14,
        Purpose: 12,
        DevelopmentAvailability: 2,
        MaxStackCount: null,
        DialogueObjectTag: "DialogueBucketParameter.Item.QueenPart",
        DropTags: [
            "Item.Drop.Enemy.Peppermint",
            "Item.Drop.Tier.High",
            "Item.Drop.Category.Area.ARC",
        ],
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
        PersistenceDataAssetPath: null);

    /// <summary><c>DA_Item_Salvage_PilgrimsPeakSecurityCode</c>.</summary>
    public static SalvageBatchEighteenItemDefinition PilgrimsPeakSecurityCode { get; } = new(
        Name: "PilgrimsPeakSecurityCode",
        DataAssetPackage: "/Game/Pioneer/Items/Salvage/PilgrimsPeakSecurityCode/DA_Item_Salvage_PilgrimsPeakSecurityCode",
        ItemClass: "/Game/Pioneer/Items/Salvage/PilgrimsPeakSecurityCode/BP_Item_Salvage_PilgrimsPeakSecurityCode.BP_Item_Salvage_PilgrimsPeakSecurityCode_C",
        DefaultPickupMesh: "/Game/Pioneer/Items/Shared/SecurityCode_01/SM_SecurityCode_01_A.SM_SecurityCode_01_A",
        CanDrop: null,
        Weight: null,
        ItemCategory: 14,
        Purpose: 12,
        DevelopmentAvailability: 2,
        MaxStackCount: null,
        DialogueObjectTag: "DialogueBucketParameter.Item.PilgrimsPeakSecurityCode",
        DropTags: null,
        StaticLootAvoidGroups: null,
        StaticLootPlacement: null,
        Tags: [
            "Online.Release.Base",
        ],
        InventoryItemTypeTags: [
            "Inventory.ItemType.Misc.KeyCode",
        ],
        PickupEffectsPath: null,
        DropEffectsPath: null,
        PersistenceDataAssetPath: null);

    /// <summary><c>DA_Item_Salvage_Planks</c>.</summary>
    public static SalvageBatchEighteenItemDefinition Planks { get; } = new(
        Name: "Planks",
        DataAssetPackage: "/Game/Pioneer/Items/Salvage/Planks/DA_Item_Salvage_Planks",
        ItemClass: "/Game/Pioneer/Items/Salvage/Planks/BP_Item_Salvage_Planks.BP_Item_Salvage_Planks_C",
        DefaultPickupMesh: "/Game/Pioneer/Items/Salvage/Planks_01/SM_Planks_01_A.SM_Planks_01_A",
        CanDrop: null,
        Weight: 0.1,
        ItemCategory: 14,
        Purpose: 12,
        DevelopmentAvailability: 2,
        MaxStackCount: 50,
        DialogueObjectTag: "DialogueBucketParameter.Item.Planks",
        DropTags: [
            "Item.Drop.Category.Area.Residential",
            "Item.Drop.Category.Area.OldWorld",
            "Item.Drop.Type.Salvage.Material.OutpostMaterial",
        ],
        StaticLootAvoidGroups: null,
        StaticLootPlacement: [
            new SalvageBatchEighteenLootPlacement(
                SocketTag: "Socket.LootContainer.Residential",
                ExcludeTags: [
                    "Socket.LootContainer.Residential.Refrigerator_01",
                    "Socket.LootContainer.Residential.Wrh.Desk.DrawerSmall",
                    "Socket.LootContainer.Residential.Suitcase",
                    "Socket.LootContainer.Residential.VintageFridge",
                ]),
            new SalvageBatchEighteenLootPlacement(
                SocketTag: "Socket.LootContainer.Commercial",
                ExcludeTags: [
                    "Socket.LootContainer.Commercial.CashRegister",
                    "Socket.LootContainer.Commercial.Freezer",
                    "Socket.LootContainer.Commercial.Fridge",
                ]),
        ],
        Tags: [
            "Online.Release.2.0",
        ],
        InventoryItemTypeTags: [
            "Inventory.ItemType.Misc",
        ],
        PickupEffectsPath: null,
        DropEffectsPath: null,
        PersistenceDataAssetPath: null);

    /// <summary>All 10 extracted salvage item definitions in batch 18.</summary>
    public static ImmutableArray<SalvageBatchEighteenItemDefinition> All { get; } = [
        NumberPlate,
        Oil,
        OldBook,
        Paint,
        PaintedBox01,
        Parachute01,
        PatrolCarKey,
        PeppermintPart,
        PilgrimsPeakSecurityCode,
        Planks,
    ];
}
