using System.Collections.Immutable;

namespace Ares.Structs.Game.Inventory;

/// <summary>
/// Serialized <c>StaticLootPlacement</c> socket entry for salvage batch 29.
/// </summary>
public sealed record SalvageBatchTwentyNineLootPlacement(
    string SocketTag,
    ImmutableArray<string> ExcludeTags);

/// <summary>
/// Serialized <c>ContextActions</c> entry for throwable salvage items in batch 29.
/// </summary>
public sealed record SalvageBatchTwentyNineContextAction(
    string ActionName,
    string? EnhancedInputActionPath,
    int Modifier,
    string ActionLiteral,
    bool Toggleable);

/// <summary>
/// Verified cooked properties for an extracted salvage <c>ItemDataAsset</c> (<c>DA_Item_Salvage_*</c>) in batch 29.
/// Fields absent from an asset remain explicitly <c>null</c>.
/// </summary>
public sealed record SalvageBatchTwentyNineItemDefinition(
    string Name,
    string DataAssetPackage,
    string ItemClass,
    string? ItemActorClass,
    string DefaultPickupMesh,
    bool? CanDrop,
    bool? ConsumedOnUse,
    double Weight,
    int ItemCategory,
    int Purpose,
    int DevelopmentAvailability,
    int MaxStackCount,
    double? EquipTime,
    double? UnequipTime,
    double? UnequipTimeToItems,
    string DialogueObjectTag,
    ImmutableArray<string> DropTags,
    ImmutableArray<string>? StaticLootAvoidGroups,
    ImmutableArray<SalvageBatchTwentyNineLootPlacement> StaticLootPlacement,
    ImmutableArray<string>? DisplayTags,
    ImmutableArray<SalvageBatchTwentyNineContextAction>? ContextActions,
    ImmutableArray<string> Tags,
    ImmutableArray<string> InventoryItemTypeTags,
    string PickupEffectsPath,
    string DropEffectsPath,
    string? ItemAnimationContainerPath,
    string PersistenceDataAssetPath);

/// <summary>
/// Verified salvage item definitions (batch 29) extracted from cooked Arc Raiders 2.3.0
/// (UE 5.7.4, CL1438640) assets. Absent fields remain explicitly <c>null</c>.
/// </summary>
public static class SalvageBatchTwentyNineCatalog
{
    /// <summary><c>DA_Item_Salvage_SpectrumAnalyzer</c>.</summary>
    public static SalvageBatchTwentyNineItemDefinition SpectrumAnalyzer { get; } = new(
        Name: "SpectrumAnalyzer",
        DataAssetPackage: "/Game/Pioneer/Items/Salvage/SpectrumAnalyzer/DA_Item_Salvage_SpectrumAnalyzer",
        ItemClass: "/Game/Pioneer/Items/Salvage/SpectrumAnalyzer/BP_Item_Salvage_SpectrumAnalyzer.BP_Item_Salvage_SpectrumAnalyzer_C",
        ItemActorClass: null,
        DefaultPickupMesh: "/Game/Pioneer/Items/Salvage/SpectrumAnalyzer/SM_SpectrumAnalyzer_01_A.SM_SpectrumAnalyzer_01_A",
        CanDrop: null,
        ConsumedOnUse: null,
        Weight: 1.5,
        ItemCategory: 14,
        Purpose: 12,
        DevelopmentAvailability: 2,
        MaxStackCount: 3,
        EquipTime: null,
        UnequipTime: null,
        UnequipTimeToItems: null,
        DialogueObjectTag: "DialogueBucketParameter.Item.SpectrumAnalyzer",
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
            new SalvageBatchTwentyNineLootPlacement(SocketTag: "Socket.Loot", ExcludeTags: []),
            new SalvageBatchTwentyNineLootPlacement(SocketTag: "Socket.LootContainer.Industrial.Lockers.Door", ExcludeTags: []),
            new SalvageBatchTwentyNineLootPlacement(SocketTag: "Socket.LootContainer.Medical", ExcludeTags: []),
            new SalvageBatchTwentyNineLootPlacement(SocketTag: "Socket.LootContainer.Commercial.GvtDesk", ExcludeTags: []),
            new SalvageBatchTwentyNineLootPlacement(
                SocketTag: "Socket.LootContainer.Security",
                ExcludeTags: [
                    "Socket.LootContainer.Security.LockerMedical01",
                    "Socket.LootContainer.Security.SecurityCamera01",
                    "Socket.LootContainer.Security.TruckScannerLeft01",
                    "Socket.LootContainer.Security.TruckScannerRight01",
                ]),
        ],
        DisplayTags: null,
        ContextActions: null,
        Tags: [
            "Online.Release.1.2",
        ],
        InventoryItemTypeTags: [
            "Inventory.ItemType.Misc",
        ],
        PickupEffectsPath: "/Game/Pioneer/Effects/DataAssets/Items/DA_Grab_TechDevice.DA_Grab_TechDevice",
        DropEffectsPath: "/Game/Pioneer/Effects/DataAssets/Items/DA_DropItem.DA_DropItem",
        ItemAnimationContainerPath: null,
        PersistenceDataAssetPath: "/Game/Pioneer/Items/Salvage/SpectrumAnalyzer/DA_Persistence_Salvage_SpectrumAnalyzer.DA_Persistence_Salvage_SpectrumAnalyzer");

    /// <summary><c>DA_Item_Salvage_SpringCushion</c>.</summary>
    public static SalvageBatchTwentyNineItemDefinition SpringCushion { get; } = new(
        Name: "SpringCushion",
        DataAssetPackage: "/Game/Pioneer/Items/Salvage/SpringCushion/DA_Item_Salvage_SpringCushion",
        ItemClass: "/Game/Pioneer/Items/Salvage/SpringCushion/BP_Item_Salvage_SpringCushion.BP_Item_Salvage_SpringCushion_C",
        ItemActorClass: null,
        DefaultPickupMesh: "/Game/Pioneer/Items/Salvage/SpringCushion/SM_SpringCushion_01_A.SM_SpringCushion_01_A",
        CanDrop: null,
        ConsumedOnUse: null,
        Weight: 2.0,
        ItemCategory: 14,
        Purpose: 12,
        DevelopmentAvailability: 2,
        MaxStackCount: 3,
        EquipTime: null,
        UnequipTime: null,
        UnequipTimeToItems: null,
        DialogueObjectTag: "DialogueBucketParameter.Item.SpringCushion",
        DropTags: [
            "Item.Drop.Type.Salvage.Recyclables",
            "Item.Drop.Category.Area.Residential",
            "Item.Drop.Category.Area.Commercial",
            "Item.Drop.Tier.Mid",
        ],
        StaticLootAvoidGroups: [
            "Item.Drop.Type.Salvage.Recyclables",
        ],
        StaticLootPlacement: [
            new SalvageBatchTwentyNineLootPlacement(
                SocketTag: "Socket.LootContainer.Residential",
                ExcludeTags: [
                    "Socket.LootContainer.Residential.Closet",
                    "Socket.LootContainer.Residential.CupboardKitchen",
                    "Socket.LootContainer.Residential.KitchenBench",
                    "Socket.LootContainer.Residential.Refrigerator_01",
                    "Socket.LootContainer.Residential.Suitcase",
                    "Socket.LootContainer.Residential.TVUnit",
                    "Socket.LootContainer.Residential.Wrh",
                ]),
            new SalvageBatchTwentyNineLootPlacement(
                SocketTag: "Socket.LootContainer.Commercial",
                ExcludeTags: [
                    "Socket.LootContainer.Commercial.CashRegister",
                    "Socket.LootContainer.Commercial.CupboardCafe",
                    "Socket.LootContainer.Commercial.Freezer",
                    "Socket.LootContainer.Commercial.Fridge",
                    "Socket.LootContainer.Commercial.Gvt.Trashbin",
                    "Socket.LootContainer.Commercial.InformationTerminal",
                    "Socket.LootContainer.Commercial.Shelf03",
                    "Socket.LootContainer.Commercial.StackingBox.Lid3",
                    "Socket.LootContainer.Commercial.StackingBox.Lid2",
                    "Socket.LootContainer.Commercial.StackingBox.Lid",
                ]),
            new SalvageBatchTwentyNineLootPlacement(
                SocketTag: "Socket.LootContainer.Industrial",
                ExcludeTags: [
                    "Socket.LootContainer.Industrial.RsrMachineM01.Door",
                    "Socket.LootContainer.Industrial.Wrh.ToolTrolley.Tray",
                ]),
            new SalvageBatchTwentyNineLootPlacement(
                SocketTag: "Socket.Loot",
                ExcludeTags: [
                    "Socket.Loot.Bus.A",
                    "Socket.Loot.Bus.B",
                    "Socket.Loot.Bus.C",
                    "Socket.Loot.Cabinet",
                    "Socket.Loot.Car01",
                    "Socket.Loot.Car02",
                    "Socket.Loot.Car03",
                    "Socket.Loot.CartSupplies",
                    "Socket.Loot.CheckoutConveyor",
                    "Socket.Loot.Console",
                    "Socket.Loot.Counter",
                    "Socket.Loot.Desk",
                    "Socket.Loot.DeskDisplay",
                    "Socket.Loot.KitchenModules",
                    "Socket.Loot.Medical",
                    "Socket.Loot.Nature",
                    "Socket.Loot.Shelves",
                    "Socket.Loot.StorageRack",
                    "Socket.Loot.Table",
                    "Socket.Loot.TrolleyCargo",
                    "Socket.Loot.TrolleyTools",
                    "Socket.Loot.TruckUtility_02",
                    "Socket.Loot.Workstation",
                ]),
            new SalvageBatchTwentyNineLootPlacement(SocketTag: "Socket.LootContainer.OldWorld", ExcludeTags: []),
            new SalvageBatchTwentyNineLootPlacement(SocketTag: "Socket.LootContainer.Generic", ExcludeTags: []),
        ],
        DisplayTags: null,
        ContextActions: null,
        Tags: [
            "Online.Release.Base",
            "FE.Actors.RaiderDen.Item.Bed.Pillow",
        ],
        InventoryItemTypeTags: [
            "Inventory.ItemType.Misc",
        ],
        PickupEffectsPath: "/Game/Pioneer/Effects/DataAssets/Items/DA_Grab_Bandages.DA_Grab_Bandages",
        DropEffectsPath: "/Game/Pioneer/Effects/DataAssets/Items/DA_DropItem.DA_DropItem",
        ItemAnimationContainerPath: null,
        PersistenceDataAssetPath: "/Game/Pioneer/Items/Salvage/SpringCushion/DA_Persistence_Salvage_SpringCushion.DA_Persistence_Salvage_SpringCushion");

    /// <summary><c>DA_Item_Salvage_Statuette_01</c>.</summary>
    public static SalvageBatchTwentyNineItemDefinition Statuette01 { get; } = new(
        Name: "Statuette_01",
        DataAssetPackage: "/Game/Pioneer/Items/Salvage/Statuette_01/DA_Item_Salvage_Statuette_01",
        ItemClass: "/Game/Pioneer/Items/Salvage/Statuette_01/BP_Item_Salvage_Statuette_01.BP_Item_Salvage_Statuette_01_C",
        ItemActorClass: null,
        DefaultPickupMesh: "/Game/Pioneer/Items/Salvage/Statuette_01/SM_Statuette_01_A.SM_Statuette_01_A",
        CanDrop: null,
        ConsumedOnUse: null,
        Weight: 0.3,
        ItemCategory: 14,
        Purpose: 12,
        DevelopmentAvailability: 2,
        MaxStackCount: 3,
        EquipTime: null,
        UnequipTime: null,
        UnequipTimeToItems: null,
        DialogueObjectTag: "DialogueBucketParameter.Item.Statuette",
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
            new SalvageBatchTwentyNineLootPlacement(
                SocketTag: "Socket.Loot",
                ExcludeTags: [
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
            new SalvageBatchTwentyNineLootPlacement(
                SocketTag: "Socket.LootContainer.Commercial",
                ExcludeTags: [
                    "Socket.LootContainer.Commercial.Freezer",
                    "Socket.LootContainer.Commercial.Fridge",
                    "Socket.LootContainer.Commercial.InformationTerminal",
                    "Socket.LootContainer.Commercial.SosBooth01",
                    "Socket.LootContainer.Electrical.CoffeeMachine01",
                ]),
            new SalvageBatchTwentyNineLootPlacement(SocketTag: "Socket.LootContainer.Medical", ExcludeTags: []),
            new SalvageBatchTwentyNineLootPlacement(SocketTag: "Socket.LootCOntainer.Medical.RsrCartShelf", ExcludeTags: []),
            new SalvageBatchTwentyNineLootPlacement(
                SocketTag: "Socket.LootContainer.Industrial",
                ExcludeTags: [
                    "Socket.LootContainer.Industrial.RsrMachineM01.Door",
                    "Socket.LootContainer.Industrial.Wrh.ToolTrolley.Tray",
                ]),
            new SalvageBatchTwentyNineLootPlacement(
                SocketTag: "Socket.LootContainer.Residential",
                ExcludeTags: [
                    "Socket.LootContainer.Residential.Refrigerator_01",
                    "Socket.LootContainer.Residential.Trashbin",
                ]),
            new SalvageBatchTwentyNineLootPlacement(SocketTag: "Socket.LootContainer.OldWorld", ExcludeTags: []),
        ],
        DisplayTags: null,
        ContextActions: null,
        Tags: [
            "FE.Actors.RaiderDen.Item.Shelf",
            "Online.Release.Base",
        ],
        InventoryItemTypeTags: [
            "Inventory.ItemType.Misc.Trinket",
        ],
        PickupEffectsPath: "/Game/Pioneer/Effects/DataAssets/Items/DA_Grab_Rubber.DA_Grab_Rubber",
        DropEffectsPath: "/Game/Pioneer/Effects/DataAssets/Items/DA_DropItem.DA_DropItem",
        ItemAnimationContainerPath: null,
        PersistenceDataAssetPath: "/Game/Pioneer/Items/Salvage/Statuette_01/DA_Persistence_Salvage_Statuette_01.DA_Persistence_Salvage_Statuette_01");

    /// <summary><c>DA_Item_Salvage_SteelSpring</c>.</summary>
    public static SalvageBatchTwentyNineItemDefinition SteelSpring { get; } = new(
        Name: "SteelSpring",
        DataAssetPackage: "/Game/Pioneer/Items/Salvage/SteelSpring/DA_Item_Salvage_SteelSpring",
        ItemClass: "/Game/Pioneer/Items/Salvage/SteelSpring/BP_Item_Salvage_SteelSpring.BP_Item_Salvage_SteelSpring_C",
        ItemActorClass: null,
        DefaultPickupMesh: "/Game/Pioneer/Items/Salvage/SteelSpring/SM_Spring_01_A.SM_Spring_01_A",
        CanDrop: null,
        ConsumedOnUse: null,
        Weight: 0.25,
        ItemCategory: 14,
        Purpose: 12,
        DevelopmentAvailability: 2,
        MaxStackCount: 15,
        EquipTime: null,
        UnequipTime: null,
        UnequipTimeToItems: null,
        DialogueObjectTag: "DialogueBucketParameter.Item.SteelSpring",
        DropTags: [
            "Item.Drop.Category.Area.Industrial",
            "Item.Drop.Type.Salvage.Material.Uncommon",
        ],
        StaticLootAvoidGroups: null,
        StaticLootPlacement: [
            new SalvageBatchTwentyNineLootPlacement(
                SocketTag: "Socket.LootContainer.Industrial",
                ExcludeTags: [
                    "Socket.LootContainer.Industrial.Lockers.Door",
                ]),
            new SalvageBatchTwentyNineLootPlacement(
                SocketTag: "Socket.Loot",
                ExcludeTags: [
                    "Socket.Loot.Nature",
                    "Socket.Loot.Armchair",
                    "Socket.Loot.Cabinet",
                    "Socket.Loot.Chair",
                    "Socket.Loot.CheckoutConveyor",
                    "Socket.Loot.Closet",
                    "Socket.Loot.Console",
                    "Socket.Loot.Counter",
                    "Socket.Loot.Desk",
                    "Socket.Loot.DeskDisplay",
                    "Socket.Loot.KitchenModules",
                    "Socket.Loot.Medical",
                    "Socket.Loot.Shelves",
                    "Socket.Loot.Sofa",
                    "Socket.Loot.Table",
                    "Socket.Loot.TruckUtility_02",
                    "Socket.Loot.WrhShelf01",
                ]),
        ],
        DisplayTags: null,
        ContextActions: null,
        Tags: [
            "Online.Release.Base",
        ],
        InventoryItemTypeTags: [
            "Inventory.ItemType.Misc",
        ],
        PickupEffectsPath: "/Game/Pioneer/Effects/DataAssets/Items/DA_Grab_MetalThinParts.DA_Grab_MetalThinParts",
        DropEffectsPath: "/Game/Pioneer/Effects/DataAssets/Items/DA_DropItem.DA_DropItem",
        ItemAnimationContainerPath: null,
        PersistenceDataAssetPath: "/Game/Pioneer/Items/Salvage/SteelSpring/DA_Persistence_Salvage_SteelSpring.DA_Persistence_Salvage_SteelSpring");

    /// <summary><c>DA_Item_Salvage_SynthesizedFuel</c>.</summary>
    public static SalvageBatchTwentyNineItemDefinition SynthesizedFuel { get; } = new(
        Name: "SynthesizedFuel",
        DataAssetPackage: "/Game/Pioneer/Items/Salvage/SynthesizedFuel/DA_Item_Salvage_SynthesizedFuel",
        ItemClass: "/Game/Pioneer/Items/Salvage/SynthesizedFuel/BP_Item_Salvage_SynthesizedFuel.BP_Item_Salvage_SynthesizedFuel_C",
        ItemActorClass: "/Game/Pioneer/Items/Salvage/SynthesizedFuel/BP_ItemActor_Salvage_SynthesizedFuel.BP_ItemActor_Salvage_SynthesizedFuel_C",
        DefaultPickupMesh: "/Game/Pioneer/Items/Salvage/SynthesizedFuel/SM_GasCanister_01_A.SM_GasCanister_01_A",
        CanDrop: null,
        ConsumedOnUse: true,
        Weight: 0.5,
        ItemCategory: 6,
        Purpose: 12,
        DevelopmentAvailability: 2,
        MaxStackCount: 5,
        EquipTime: 0.2,
        UnequipTime: 0.2,
        UnequipTimeToItems: 0.2,
        DialogueObjectTag: "DialogueBucketParameter.Item.SynthesizedFuel",
        DropTags: [
            "Item.Drop.Category.Area.Exodus",
            "Item.Drop.Type.Salvage.Material.Rare",
        ],
        StaticLootAvoidGroups: null,
        StaticLootPlacement: [
            new SalvageBatchTwentyNineLootPlacement(SocketTag: "Socket.LootContainer.Mechanical.UtilityTruck.Hatch", ExcludeTags: []),
            new SalvageBatchTwentyNineLootPlacement(SocketTag: "Socket.LootContainer.Exodus", ExcludeTags: []),
            new SalvageBatchTwentyNineLootPlacement(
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
                    "Socket.Loot.DeskDisplay",
                    "Socket.Loot.KitchenModules",
                    "Socket.Loot.Medical",
                    "Socket.Loot.Nature",
                    "Socket.Loot.Security",
                    "Socket.Loot.Shelves",
                    "Socket.Loot.Sofa",
                    "Socket.Loot.StorageRack",
                    "Socket.Loot.TrolleyTools",
                ]),
            new SalvageBatchTwentyNineLootPlacement(SocketTag: "Socket.LootContainer.Industrial.Wrh.ShippingCon.Drawer", ExcludeTags: []),
        ],
        DisplayTags: [
            "UI.HUD.Throwable",
        ],
        ContextActions: [
            new SalvageBatchTwentyNineContextAction(ActionName: "Fire", EnhancedInputActionPath: null, Modifier: 1, ActionLiteral: "", Toggleable: false),
            new SalvageBatchTwentyNineContextAction(
                ActionName: "FireSecondary",
                EnhancedInputActionPath: "/Game/Pioneer/Core/Blueprints/Player/InputActions/IA_FireSecondaryHold.IA_FireSecondaryHold",
                Modifier: 0,
                ActionLiteral: "",
                Toggleable: false),
        ],
        Tags: [
            "Online.Release.Base",
        ],
        InventoryItemTypeTags: [
            "Inventory.ItemType.Throwable",
            "Inventory.ItemType.Improvised",
        ],
        PickupEffectsPath: "/Game/Pioneer/Effects/DataAssets/Items/DA_Grab_PlasticBottleWater_Big.DA_Grab_PlasticBottleWater_Big",
        DropEffectsPath: "/Game/Pioneer/Effects/DataAssets/Items/DA_DropItem.DA_DropItem",
        ItemAnimationContainerPath: "/Game/Pioneer/Items/Shared/Animation/DA_Animation_Container_LargeThrowable.DA_Animation_Container_LargeThrowable",
        PersistenceDataAssetPath: "/Game/Pioneer/Items/Salvage/SynthesizedFuel/DA_Persistence_Salvage_SynthesizedFuel.DA_Persistence_Salvage_SynthesizedFuel");

    /// <summary><c>DA_Item_Salvage_Syringe</c>.</summary>
    public static SalvageBatchTwentyNineItemDefinition Syringe { get; } = new(
        Name: "Syringe",
        DataAssetPackage: "/Game/Pioneer/Items/Salvage/Syringe/DA_Item_Salvage_Syringe",
        ItemClass: "/Game/Pioneer/Items/Salvage/Syringe/BP_Item_Salvage_Syringe.BP_Item_Salvage_Syringe_C",
        ItemActorClass: null,
        DefaultPickupMesh: "/Game/Pioneer/Items/Salvage/Syringe/SM_PackMedical_Syringe_01_A.SM_PackMedical_Syringe_01_A",
        CanDrop: null,
        ConsumedOnUse: null,
        Weight: 0.3,
        ItemCategory: 14,
        Purpose: 12,
        DevelopmentAvailability: 2,
        MaxStackCount: 5,
        EquipTime: null,
        UnequipTime: null,
        UnequipTimeToItems: null,
        DialogueObjectTag: "DialogueBucketParameter.Item.Syringe",
        DropTags: [
            "Item.Drop.Category.Area.Medical",
            "Item.Drop.Type.Salvage.Material.Rare",
        ],
        StaticLootAvoidGroups: null,
        StaticLootPlacement: [
            new SalvageBatchTwentyNineLootPlacement(SocketTag: "Socket.LootContainer.Medical", ExcludeTags: []),
            new SalvageBatchTwentyNineLootPlacement(SocketTag: "Socket.Loot.Medical", ExcludeTags: []),
            new SalvageBatchTwentyNineLootPlacement(SocketTag: "Socket.LootContainer.Generic", ExcludeTags: []),
        ],
        DisplayTags: null,
        ContextActions: null,
        Tags: [
            "Online.Release.Base",
        ],
        InventoryItemTypeTags: [
            "Inventory.ItemType.Misc",
        ],
        PickupEffectsPath: "/Game/Pioneer/Effects/DataAssets/Items/DA_Grab_AdrenalinShot.DA_Grab_AdrenalinShot",
        DropEffectsPath: "/Game/Pioneer/Effects/DataAssets/Items/DA_DropItem.DA_DropItem",
        ItemAnimationContainerPath: null,
        PersistenceDataAssetPath: "/Game/Pioneer/Items/Salvage/Syringe/DA_Persistence_Salvage_Syringe.DA_Persistence_Salvage_Syringe");

    /// <summary><c>DA_Item_Salvage_TacticalWest</c>.</summary>
    public static SalvageBatchTwentyNineItemDefinition TacticalWest { get; } = new(
        Name: "TacticalWest",
        DataAssetPackage: "/Game/Pioneer/Items/Salvage/TacticalWest/DA_Item_Salvage_TacticalWest",
        ItemClass: "/Game/Pioneer/Items/Salvage/TacticalWest/BP_Item_Salvage_TacticalWest.BP_Item_Salvage_TacticalWest_C",
        ItemActorClass: null,
        DefaultPickupMesh: "/Game/Pioneer/Items/Salvage/TacticalWest/SM_TacticalVest_01_A.SM_TacticalVest_01_A",
        CanDrop: null,
        ConsumedOnUse: null,
        Weight: 0.8,
        ItemCategory: 14,
        Purpose: 12,
        DevelopmentAvailability: 2,
        MaxStackCount: 3,
        EquipTime: null,
        UnequipTime: null,
        UnequipTimeToItems: null,
        DialogueObjectTag: "DialogueBucketParameter.Item.RuinedTacticalVest",
        DropTags: [
            "Item.Drop.Type.Salvage.Recyclables",
            "Item.Drop.Category.Area.Security",
            "Item.Drop.Tier.Low",
        ],
        StaticLootAvoidGroups: [
            "Item.Drop.Type.Salvage.Recyclables",
        ],
        StaticLootPlacement: [
            new SalvageBatchTwentyNineLootPlacement(SocketTag: "Socket.LootContainer.Industrial.Lockers.Door", ExcludeTags: []),
            new SalvageBatchTwentyNineLootPlacement(
                SocketTag: "Socket.LootContainer.Security",
                ExcludeTags: [
                    "Socket.LootContainer.Security.TruckScannerLeft01",
                    "Socket.LootContainer.Security.TruckScannerRight01",
                ]),
            new SalvageBatchTwentyNineLootPlacement(SocketTag: "Socket.LootContainer.Generic", ExcludeTags: []),
        ],
        DisplayTags: null,
        ContextActions: null,
        Tags: [
            "Online.Release.Base",
        ],
        InventoryItemTypeTags: [
            "Inventory.ItemType.Misc",
        ],
        PickupEffectsPath: "/Game/Pioneer/Effects/DataAssets/Items/DA_Grab_Clothes.DA_Grab_Clothes",
        DropEffectsPath: "/Game/Pioneer/Effects/DataAssets/Items/DA_DropItem.DA_DropItem",
        ItemAnimationContainerPath: null,
        PersistenceDataAssetPath: "/Game/Pioneer/Items/Salvage/TacticalWest/DA_Persistence_Salvage_TacticalWest.DA_Persistence_Salvage_TacticalWest");

    /// <summary><c>DA_Item_Salvage_TaserBroken_01</c>.</summary>
    public static SalvageBatchTwentyNineItemDefinition TaserBroken01 { get; } = new(
        Name: "TaserBroken_01",
        DataAssetPackage: "/Game/Pioneer/Items/Salvage/TaserBroken_01/DA_Item_Salvage_TaserBroken_01",
        ItemClass: "/Game/Pioneer/Items/Salvage/TaserBroken_01/BP_Item_Salvage_TaserBroken_01.BP_Item_Salvage_TaserBroken_01_C",
        ItemActorClass: null,
        DefaultPickupMesh: "/Game/Pioneer/Items/Salvage/TaserBroken_01/SM_TaserBroken_01_A.SM_TaserBroken_01_A",
        CanDrop: null,
        ConsumedOnUse: null,
        Weight: 2.0,
        ItemCategory: 14,
        Purpose: 12,
        DevelopmentAvailability: 2,
        MaxStackCount: 3,
        EquipTime: null,
        UnequipTime: null,
        UnequipTimeToItems: null,
        DialogueObjectTag: "DialogueBucketParameter.Item.BrokenTaser",
        DropTags: [
            "Item.Drop.Type.Salvage.Recyclables",
            "Item.Drop.Category.Area.Security",
            "Item.Drop.Tier.Mid",
        ],
        StaticLootAvoidGroups: [
            "Item.Drop.Type.Salvage.Recyclables",
        ],
        StaticLootPlacement: [
            new SalvageBatchTwentyNineLootPlacement(SocketTag: "Socket.LootContainer.Industrial.Lockers.Door", ExcludeTags: []),
            new SalvageBatchTwentyNineLootPlacement(
                SocketTag: "Socket.LootContainer.Security",
                ExcludeTags: [
                    "Socket.LootContainer.Security.TruckScannerLeft01",
                    "Socket.LootContainer.Security.TruckScannerRight01",
                ]),
            new SalvageBatchTwentyNineLootPlacement(SocketTag: "Socket.LootContainer.Industrial.Crate.TopLid", ExcludeTags: []),
        ],
        DisplayTags: null,
        ContextActions: null,
        Tags: [
            "FE.Actors.RaiderDen.Item.Shelf",
            "ItemSize.Small",
            "Online.Release.Base",
        ],
        InventoryItemTypeTags: [
            "Inventory.ItemType.Misc",
        ],
        PickupEffectsPath: "/Game/Pioneer/Effects/DataAssets/Items/DA_Grab_DronePart.DA_Grab_DronePart",
        DropEffectsPath: "/Game/Pioneer/Effects/DataAssets/Items/DA_DropItem.DA_DropItem",
        ItemAnimationContainerPath: null,
        PersistenceDataAssetPath: "/Game/Pioneer/Items/Salvage/TaserBroken_01/DA_Persistence_Salvage_TaserBroken_01.DA_Persistence_Salvage_TaserBroken_01");

    /// <summary><c>DA_Item_Salvage_TatteredClothes</c>.</summary>
    public static SalvageBatchTwentyNineItemDefinition TatteredClothes { get; } = new(
        Name: "TatteredClothes",
        DataAssetPackage: "/Game/Pioneer/Items/Salvage/TatteredClothes/DA_Item_Salvage_TatteredClothes",
        ItemClass: "/Game/Pioneer/Items/Salvage/TatteredClothes/BP_Item_Salvage_TatteredClothes.BP_Item_Salvage_TatteredClothes_C",
        ItemActorClass: null,
        DefaultPickupMesh: "/Game/Pioneer/Items/Salvage/TatteredClothes/SM_TatteredClothes_01.SM_TatteredClothes_01",
        CanDrop: null,
        ConsumedOnUse: null,
        Weight: 0.8,
        ItemCategory: 14,
        Purpose: 12,
        DevelopmentAvailability: 2,
        MaxStackCount: 3,
        EquipTime: null,
        UnequipTime: null,
        UnequipTimeToItems: null,
        DialogueObjectTag: "DialogueBucketParameter.Item.TatteredClothes",
        DropTags: [
            "Item.Drop.Category.Area.Residential",
            "Item.Drop.Type.Salvage.Recyclables",
            "Item.Drop.Category.Area.Commercial",
            "Item.Drop.Tier.Low",
        ],
        StaticLootAvoidGroups: [
            "Item.Drop.Type.Salvage.Recyclables",
        ],
        StaticLootPlacement: [
            new SalvageBatchTwentyNineLootPlacement(
                SocketTag: "Socket.LootContainer.Residential",
                ExcludeTags: [
                    "Socket.LootContainer.Residential.CupboardKitchen",
                    "Socket.LootContainer.Residential.KitchenBench",
                    "Socket.LootContainer.Residential.Refrigerator_01",
                    "Socket.LootContainer.Residential.TVUnit",
                    "Socket.LootContainer.Residential.Wrh",
                ]),
            new SalvageBatchTwentyNineLootPlacement(
                SocketTag: "Socket.LootContainer.Commercial",
                ExcludeTags: [
                    "Socket.LootContainer.Commercial.CashRegister",
                    "Socket.LootContainer.Commercial.Centerbench",
                    "Socket.LootContainer.Commercial.CupboardCafe",
                    "Socket.LootContainer.Commercial.Freezer",
                    "Socket.LootContainer.Commercial.Fridge",
                    "Socket.LootContainer.Commercial.InformationTerminal",
                ]),
            new SalvageBatchTwentyNineLootPlacement(SocketTag: "Socket.LootContainer.Industrial.Lockers.Door", ExcludeTags: []),
            new SalvageBatchTwentyNineLootPlacement(
                SocketTag: "Socket.Loot",
                ExcludeTags: [
                    "Socket.Loot.Bus",
                    "Socket.Loot.Cabinet",
                    "Socket.Loot.Car01",
                    "Socket.Loot.Car02",
                    "Socket.Loot.Car03",
                    "Socket.Loot.CartSupplies",
                ]),
            new SalvageBatchTwentyNineLootPlacement(SocketTag: "Socket.LootCOntainer.Medical.RsrCartShelf", ExcludeTags: []),
            new SalvageBatchTwentyNineLootPlacement(SocketTag: "Socket.LootContainer.OldWorld", ExcludeTags: []),
            new SalvageBatchTwentyNineLootPlacement(SocketTag: "Socket.LootContainer.Generic", ExcludeTags: []),
        ],
        DisplayTags: null,
        ContextActions: null,
        Tags: [
            "FE.Actors.RaiderDen.Item.Floor",
            "Online.Release.Base",
        ],
        InventoryItemTypeTags: [
            "Inventory.ItemType.Misc",
        ],
        PickupEffectsPath: "/Game/Pioneer/Effects/DataAssets/Items/DA_Grab_Clothes.DA_Grab_Clothes",
        DropEffectsPath: "/Game/Pioneer/Effects/DataAssets/Items/DA_DropItem.DA_DropItem",
        ItemAnimationContainerPath: null,
        PersistenceDataAssetPath: "/Game/Pioneer/Items/Salvage/TatteredClothes/DA_Persistence_Salvage_TatteredClothes.DA_Persistence_Salvage_TatteredClothes");

    /// <summary><c>DA_Item_Salvage_TelemetryTransceiver</c>.</summary>
    public static SalvageBatchTwentyNineItemDefinition TelemetryTransceiver { get; } = new(
        Name: "TelemetryTransceiver",
        DataAssetPackage: "/Game/Pioneer/Items/Salvage/TelemetryTransceiver/DA_Item_Salvage_TelemetryTransceiver",
        ItemClass: "/Game/Pioneer/Items/Salvage/TelemetryTransceiver/BP_Item_Salvage_TelemetryTransceiver.BP_Item_Salvage_TelemetryTransceiver_C",
        ItemActorClass: null,
        DefaultPickupMesh: "/Game/Pioneer/Items/Salvage/TelemetryTransceiver/SM_TelemetryTransceiver_01_A.SM_TelemetryTransceiver_01_A",
        CanDrop: null,
        ConsumedOnUse: null,
        Weight: 1.5,
        ItemCategory: 14,
        Purpose: 12,
        DevelopmentAvailability: 2,
        MaxStackCount: 3,
        EquipTime: null,
        UnequipTime: null,
        UnequipTimeToItems: null,
        DialogueObjectTag: "DialogueBucketParameter.Item.TelemetryTransceiver",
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
            new SalvageBatchTwentyNineLootPlacement(SocketTag: "Socket.Loot", ExcludeTags: []),
            new SalvageBatchTwentyNineLootPlacement(SocketTag: "Socket.LootContainer.Industrial.Lockers.Door", ExcludeTags: []),
            new SalvageBatchTwentyNineLootPlacement(SocketTag: "Socket.LootContainer.Medical", ExcludeTags: []),
            new SalvageBatchTwentyNineLootPlacement(SocketTag: "Socket.LootContainer.Commercial.GvtDesk", ExcludeTags: []),
            new SalvageBatchTwentyNineLootPlacement(
                SocketTag: "Socket.LootContainer.Security",
                ExcludeTags: [
                    "Socket.LootContainer.Security.LockerMedical01",
                    "Socket.LootContainer.Security.SecurityCamera01",
                    "Socket.LootContainer.Security.TruckScannerLeft01",
                    "Socket.LootContainer.Security.TruckScannerRight01",
                ]),
        ],
        DisplayTags: null,
        ContextActions: null,
        Tags: [
            "Online.Release.1.2",
        ],
        InventoryItemTypeTags: [
            "Inventory.ItemType.Misc",
        ],
        PickupEffectsPath: "/Game/Pioneer/Effects/DataAssets/Items/DA_Grab_TechDevice.DA_Grab_TechDevice",
        DropEffectsPath: "/Game/Pioneer/Effects/DataAssets/Items/DA_DropItem.DA_DropItem",
        ItemAnimationContainerPath: null,
        PersistenceDataAssetPath: "/Game/Pioneer/Items/Salvage/TelemetryTransceiver/DA_Persistence_Salvage_TelemetryTransceiver.DA_Persistence_Salvage_TelemetryTransceiver");

    /// <summary>All 10 extracted salvage item definitions in batch 29.</summary>
    public static ImmutableArray<SalvageBatchTwentyNineItemDefinition> All { get; } = [
        SpectrumAnalyzer,
        SpringCushion,
        Statuette01,
        SteelSpring,
        SynthesizedFuel,
        Syringe,
        TacticalWest,
        TaserBroken01,
        TatteredClothes,
        TelemetryTransceiver,
    ];
}
