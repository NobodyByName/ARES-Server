using System.Collections.Immutable;

namespace Ares.Structs.Game.Inventory;

/// <summary>
/// Serialized <c>StaticLootPlacement</c> socket entry for salvage batch 16.
/// </summary>
public sealed record SalvageBatchSixteenLootPlacement(
    string SocketTag,
    ImmutableArray<string> ExcludeTags);

/// <summary>
/// Verified cooked properties for an extracted salvage <c>ItemDataAsset</c> (<c>DA_Item_Salvage_*</c>) in batch 16.
/// Fields absent from an asset or referencing unresolved imports remain explicitly <c>null</c>.
/// </summary>
public sealed record SalvageBatchSixteenItemDefinition(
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
    string DialogueObjectTag,
    ImmutableArray<string>? DropTags,
    ImmutableArray<string>? StaticLootAvoidGroups,
    ImmutableArray<SalvageBatchSixteenLootPlacement>? StaticLootPlacement,
    ImmutableArray<string>? DisplayTags,
    ImmutableArray<string>? QuestTags,
    ImmutableArray<string> Tags,
    ImmutableArray<string> InventoryItemTypeTags,
    string? PickupEffectsPath,
    string? DropEffectsPath,
    string? ItemAnimationContainerPath,
    string? PersistenceDataAssetPath,
    string? TrailingUnverifiedPayload);

/// <summary>
/// Verified salvage item definitions (batch 16) extracted from cooked Arc Raiders 2.3.0
/// (UE 5.7.4, CL1438640) assets. Absent or unresolved fields remain explicitly <c>null</c>.
/// </summary>
public static class SalvageBatchSixteenCatalog
{
    /// <summary><c>DA_Item_Salvage_Mat_Snitch_Part</c>.</summary>
    public static SalvageBatchSixteenItemDefinition MatSnitchPart { get; } = new(
        Name: "Mat_Snitch_Part",
        DataAssetPackage: "/Game/Pioneer/Items/Salvage/Mat_Snitch_Part/DA_Item_Salvage_Mat_Snitch_Part",
        ItemClass: "/Game/Pioneer/Items/Salvage/Mat_Snitch_Part/BP_Item_Salvage_Mat_Snitch_Part.BP_Item_Salvage_Mat_Snitch_Part_C",
        ItemActorClass: "/Game/Pioneer/Items/Salvage/Mat_Snitch_Part/BP_ItemActor_Salvage_Mat_Snitch_Part.BP_ItemActor_Salvage_Mat_Snitch_Part_C",
        DefaultPickupMesh: "/Game/Pioneer/Items/Salvage/Mat_Snitch_Part/SM_EnemySalvagePart_03_A.SM_EnemySalvagePart_03_A",
        CanDrop: null,
        ConsumedOnUse: true,
        Weight: 0.75,
        ItemCategory: 6,
        Purpose: 12,
        DevelopmentAvailability: 2,
        MaxStackCount: 3,
        DialogueObjectTag: "DialogueBucketParameter.Item.SnitchScanner",
        DropTags: null,
        StaticLootAvoidGroups: null,
        StaticLootPlacement: null,
        DisplayTags: [
            "UI.HUD.Throwable",
        ],
        QuestTags: [
            "Quest.Groups.Items.DronePart",
        ],
        Tags: [
            "Online.Release.Base",
        ],
        InventoryItemTypeTags: [
            "Inventory.ItemType.Throwable",
            "Inventory.ItemType.Improvised",
        ],
        PickupEffectsPath: null,
        DropEffectsPath: null,
        ItemAnimationContainerPath: null,
        PersistenceDataAssetPath: null,
        TrailingUnverifiedPayload: null);

    /// <summary><c>DA_Item_Salvage_Mat_Tick_Damaged_Part</c>.</summary>
    public static SalvageBatchSixteenItemDefinition MatTickDamagedPart { get; } = new(
        Name: "Mat_Tick_Damaged_Part",
        DataAssetPackage: "/Game/Pioneer/Items/Salvage/Mat_Tick_Damaged_Part/DA_Item_Salvage_Mat_Tick_Damaged_Part",
        ItemClass: "/Game/Pioneer/Items/Salvage/Mat_Tick_Damaged_Part/BP_Item_Salvage_Mat_Tick_Damaged_Part.BP_Item_Salvage_Mat_Tick_Damaged_Part_C",
        ItemActorClass: null,
        DefaultPickupMesh: "/Game/Pioneer/Items/Salvage/Mat_Tick_Damaged_Part/SM_TickPod_Damaged_01_A.SM_TickPod_Damaged_01_A",
        CanDrop: null,
        ConsumedOnUse: null,
        Weight: 0.25,
        ItemCategory: 14,
        Purpose: 12,
        DevelopmentAvailability: 2,
        MaxStackCount: 3,
        DialogueObjectTag: "DialogueBucketParameter.Item.DamagedTickPod",
        DropTags: [
            "Item.Drop.Enemy.Tick",
            "Item.Drop.Category.Area.ARC",
            "Item.Drop.Tier.Low",
        ],
        StaticLootAvoidGroups: null,
        StaticLootPlacement: null,
        DisplayTags: null,
        QuestTags: [
            "Quest.Groups.Items.DronePart",
        ],
        Tags: [
            "Online.Release.Base",
        ],
        InventoryItemTypeTags: [
            "Inventory.ItemType.Misc",
        ],
        PickupEffectsPath: null,
        DropEffectsPath: null,
        ItemAnimationContainerPath: null,
        PersistenceDataAssetPath: null,
        TrailingUnverifiedPayload: null);

    /// <summary><c>DA_Item_Salvage_Mat_Tick_Part</c>.</summary>
    public static SalvageBatchSixteenItemDefinition MatTickPart { get; } = new(
        Name: "Mat_Tick_Part",
        DataAssetPackage: "/Game/Pioneer/Items/Salvage/Mat_Tick_Part/DA_Item_Salvage_Mat_Tick_Part",
        ItemClass: "/Game/Pioneer/Items/Salvage/Mat_Tick_Part/BP_Item_Salvage_Mat_Tick_Part.BP_Item_Salvage_Mat_Tick_Part_C",
        ItemActorClass: null,
        DefaultPickupMesh: "/Game/Pioneer/Items/Salvage/Mat_Tick_Part/SM_TickPart_01_A.SM_TickPart_01_A",
        CanDrop: null,
        ConsumedOnUse: null,
        Weight: 0.5,
        ItemCategory: 14,
        Purpose: 12,
        DevelopmentAvailability: 2,
        MaxStackCount: 3,
        DialogueObjectTag: "DialogueBucketParameter.Item.TickPod",
        DropTags: [
            "Item.Drop.Enemy.Tick",
            "Item.Drop.Category.Area.ARC",
            "Item.Drop.Tier.High",
        ],
        StaticLootAvoidGroups: null,
        StaticLootPlacement: null,
        DisplayTags: null,
        QuestTags: [
            "Quest.Groups.Items.DronePart",
        ],
        Tags: [
            "Online.Release.Base",
        ],
        InventoryItemTypeTags: [
            "Inventory.ItemType.Misc",
        ],
        PickupEffectsPath: null,
        DropEffectsPath: null,
        ItemAnimationContainerPath: null,
        PersistenceDataAssetPath: null,
        TrailingUnverifiedPayload: null);

    /// <summary><c>DA_Item_Salvage_Mat_Wasp_Part</c>.</summary>
    public static SalvageBatchSixteenItemDefinition MatWaspPart { get; } = new(
        Name: "Mat_Wasp_Part",
        DataAssetPackage: "/Game/Pioneer/Items/Salvage/Mat_Wasp_Part/DA_Item_Salvage_Mat_Wasp_Part",
        ItemClass: "/Game/Pioneer/Items/Salvage/Mat_Wasp_Part/BP_Item_Salvage_Mat_Wasp_Part.BP_Item_Salvage_Mat_Wasp_Part_C",
        ItemActorClass: "/Game/Pioneer/Items/Salvage/Mat_Wasp_Part/BP_ItemActor_Salvage_Mat_Wasp_Part.BP_ItemActor_Salvage_Mat_Wasp_Part_C",
        DefaultPickupMesh: "/Game/Pioneer/Items/Salvage/Mat_Wasp_Part/SM_EnemySalvagePart_01_A.SM_EnemySalvagePart_01_A",
        CanDrop: null,
        ConsumedOnUse: true,
        Weight: 0.6,
        ItemCategory: 6,
        Purpose: 12,
        DevelopmentAvailability: 2,
        MaxStackCount: 3,
        DialogueObjectTag: "DialogueBucketParameter.Item.WaspDriver",
        DropTags: [
            "Item.Drop.Category.Area.ARC",
            "Item.Drop.Enemy.Wasp",
            "Item.Drop.Tier.High",
        ],
        StaticLootAvoidGroups: null,
        StaticLootPlacement: null,
        DisplayTags: [
            "UI.HUD.Throwable",
        ],
        QuestTags: [
            "Quest.Groups.Items.DronePart",
        ],
        Tags: [
            "Online.Release.Base",
        ],
        InventoryItemTypeTags: [
            "Inventory.ItemType.Throwable",
            "Inventory.ItemType.Improvised",
        ],
        PickupEffectsPath: null,
        DropEffectsPath: null,
        ItemAnimationContainerPath: null,
        PersistenceDataAssetPath: null,
        TrailingUnverifiedPayload: null);

    /// <summary><c>DA_Item_Salvage_MechanicalComponents</c>.</summary>
    public static SalvageBatchSixteenItemDefinition MechanicalComponents { get; } = new(
        Name: "MechanicalComponents",
        DataAssetPackage: "/Game/Pioneer/Items/Salvage/MechanicalComponents/DA_Item_Salvage_MechanicalComponents",
        ItemClass: "/Game/Pioneer/Items/Salvage/MechanicalComponents/BP_Item_Salvage_MechanicalComponents.BP_Item_Salvage_MechanicalComponents_C",
        ItemActorClass: null,
        DefaultPickupMesh: "/Game/Pioneer/Items/Salvage/MechanicalComponents/SM_MechanicalParts_01_A.SM_MechanicalParts_01_A",
        CanDrop: null,
        ConsumedOnUse: null,
        Weight: 0.5,
        ItemCategory: 14,
        Purpose: 12,
        DevelopmentAvailability: 2,
        MaxStackCount: 10,
        DialogueObjectTag: "DialogueBucketParameter.Item.MechanicalComponents",
        DropTags: [
            "Item.Drop.Category.Area.Mechanical",
            "Item.Drop.Type.Salvage.Material.Uncommon",
        ],
        StaticLootAvoidGroups: null,
        StaticLootPlacement:
        [
            new("Socket.LootContainer.Mechanical", []),
        ],
        DisplayTags: null,
        QuestTags: null,
        Tags: [
            "Online.Release.Base",
        ],
        InventoryItemTypeTags: [
            "Inventory.ItemType.Misc",
        ],
        PickupEffectsPath: null,
        DropEffectsPath: null,
        ItemAnimationContainerPath: null,
        PersistenceDataAssetPath: null,
        TrailingUnverifiedPayload: null);

    /// <summary><c>DA_Item_Salvage_MedicalKitBroken_01</c>.</summary>
    public static SalvageBatchSixteenItemDefinition MedicalKitBroken01 { get; } = new(
        Name: "MedicalKitBroken_01",
        DataAssetPackage: "/Game/Pioneer/Items/Salvage/MedicalKitBroken/DA_Item_Salvage_MedicalKitBroken_01",
        ItemClass: "/Game/Pioneer/Items/Salvage/MedicalKitBroken/BP_Item_Salvage_MedicalKitBroken_01.BP_Item_Salvage_MedicalKitBroken_01_C",
        ItemActorClass: null,
        DefaultPickupMesh: "/Game/Pioneer/Items/Salvage/MedicalKitBroken/SM_MedicalKitBroken_01_A.SM_MedicalKitBroken_01_A",
        CanDrop: null,
        ConsumedOnUse: null,
        Weight: 3.0,
        ItemCategory: 14,
        Purpose: 12,
        DevelopmentAvailability: 2,
        MaxStackCount: 3,
        DialogueObjectTag: "DialogueBucketParameter.Item.RustedShutMedicalKit",
        DropTags: [
            "Item.Drop.Type.Salvage.Recyclables",
            "Item.Drop.Category.Area.Medical",
            "Item.Drop.Tier.High",
            "Item.Drop.Type.Salvage.UpgradeItems",
        ],
        StaticLootAvoidGroups: [
            "Item.Drop.Type.Salvage.Recyclables",
        ],
        StaticLootPlacement:
        [
            new(
                "Socket.Loot.Medical",
                [
                    "Socket.Loot.Medical.LabSet",
                ]),
            new("Socket.LootContainer.Medical", []),
            new("Socket.LootContainer.Generic", []),
        ],
        DisplayTags: null,
        QuestTags: null,
        Tags: [
            "Online.Release.Base",
        ],
        InventoryItemTypeTags: [
            "Inventory.ItemType.Misc",
        ],
        PickupEffectsPath: null,
        DropEffectsPath: null,
        ItemAnimationContainerPath: null,
        PersistenceDataAssetPath: null,
        TrailingUnverifiedPayload: null);

    /// <summary><c>DA_Item_Salvage_MediumGunParts</c>.</summary>
    public static SalvageBatchSixteenItemDefinition MediumGunParts { get; } = new(
        Name: "MediumGunParts",
        DataAssetPackage: "/Game/Pioneer/Items/Salvage/MediumGunParts/DA_Item_Salvage_MediumGunParts",
        ItemClass: "/Game/Pioneer/Items/Salvage/MediumGunParts/BP_Item_Salvage_MediumGunParts.BP_Item_Salvage_MediumGunParts_C",
        ItemActorClass: null,
        DefaultPickupMesh: "/Game/Pioneer/Items/Salvage/MediumGunParts_01/SM_MediumGunParts_01_A.SM_MediumGunParts_01_A",
        CanDrop: null,
        ConsumedOnUse: null,
        Weight: 0.4,
        ItemCategory: 14,
        Purpose: 12,
        DevelopmentAvailability: 2,
        MaxStackCount: 5,
        DialogueObjectTag: "DialogueBucketParameter.Item.MediumGunParts",
        DropTags: [
            "Item.Drop.Category.Area.Security",
            "Item.Drop.Type.Salvage.GunParts",
            "Item.Drop.Type.Salvage.Material.Rare",
        ],
        StaticLootAvoidGroups: [
            "Item.Drop.Type.Salvage.GunParts",
        ],
        StaticLootPlacement:
        [
            new("Socket.LootContainer.Mechanical.PatrolCar.BackDoor", []),
            new(
                "Socket.LootContainer.Commercial",
                [
                    "Socket.LootContainer.Commercial.CashRegister",
                    "Socket.LootContainer.Commercial.Freezer",
                    "Socket.LootContainer.Commercial.Fridge",
                    "Socket.LootContainer.Commercial.InformationTerminal",
                ]),
            new(
                "Socket.LootContainer.Residential",
                [
                    "Socket.LootContainer.Residential.Refrigerator_01",
                ]),
            new(
                "Socket.LootContainer.Medical",
                [
                    "Socket.LootCOntainer.Medical.RsrCartShelf",
                ]),
            new(
                "Socket.LootContainer.Security",
                [
                    "Socket.LootContainer.Security.SecurityCamera01",
                    "Socket.LootContainer.Security.TruckScannerLeft01",
                    "Socket.LootContainer.Security.TruckScannerRight01",
                ]),
            new(
                "Socket.LootContainer.Industrial",
                [
                    "Socket.LootContainer.Industrial.RsrMachineM01.Door",
                    "Socket.LootContainer.Industrial.Wrh.ToolTrolley.Tray",
                ]),
            new("Socket.LootContainer.Generic", []),
        ],
        DisplayTags: null,
        QuestTags: null,
        Tags: [
            "Online.Release.Base",
        ],
        InventoryItemTypeTags: [
            "Inventory.ItemType.Misc",
        ],
        PickupEffectsPath: null,
        DropEffectsPath: null,
        ItemAnimationContainerPath: null,
        PersistenceDataAssetPath: null,
        TrailingUnverifiedPayload: null);

    /// <summary><c>DA_Item_Salvage_MetalBrackets</c>.</summary>
    public static SalvageBatchSixteenItemDefinition MetalBrackets { get; } = new(
        Name: "MetalBrackets",
        DataAssetPackage: "/Game/Pioneer/Items/Salvage/MetalBrackets/DA_Item_Salvage_MetalBrackets",
        ItemClass: "/Game/Pioneer/Items/Salvage/MetalBrackets/BP_Item_Salvage_MetalBrackets.BP_Item_Salvage_MetalBrackets_C",
        ItemActorClass: null,
        DefaultPickupMesh: "/Game/Pioneer/Items/Salvage/MetalBrackets/SM_MetalBrackets_01_A.SM_MetalBrackets_01_A",
        CanDrop: null,
        ConsumedOnUse: null,
        Weight: 0.8,
        ItemCategory: 14,
        Purpose: 12,
        DevelopmentAvailability: 2,
        MaxStackCount: 3,
        DialogueObjectTag: "DialogueBucketParameter.Item.MetalBrackets",
        DropTags: [
            "Item.Drop.Category.Area.Electrical",
            "Item.Drop.Type.Salvage.Recyclables",
            "Item.Drop.Category.Area.Mechanical",
            "Item.Drop.Tier.Low",
        ],
        StaticLootAvoidGroups: [
            "Item.Drop.Type.Salvage.Recyclables",
        ],
        StaticLootPlacement:
        [
            new("Socket.LootContainer.Mechanical", []),
            new(
                "Socket.LootContainer.Electrical",
                [
                    "Socket.LootContainer.Electrical.Fusebox.PanelSmall",
                    "Socket.LootContainer.Electrical.DroidTorso",
                    "Socket.LootContainer.Electrical.CoffeeMachine01",
                    "Socket.LootContainer.Electrical.Android",
                ]),
        ],
        DisplayTags: null,
        QuestTags: null,
        Tags: [
            "Online.Release.Base",
        ],
        InventoryItemTypeTags: [
            "Inventory.ItemType.Misc",
        ],
        PickupEffectsPath: null,
        DropEffectsPath: null,
        ItemAnimationContainerPath: null,
        PersistenceDataAssetPath: null,
        TrailingUnverifiedPayload: null);

    /// <summary><c>DA_Item_Salvage_Microscope</c>.</summary>
    public static SalvageBatchSixteenItemDefinition Microscope { get; } = new(
        Name: "Microscope",
        DataAssetPackage: "/Game/Pioneer/Items/Salvage/Microscope/DA_Item_Salvage_Microscope",
        ItemClass: "/Game/Pioneer/Items/Salvage/Microscope/BP_Item_Salvage_Microscope.BP_Item_Salvage_Microscope_C",
        ItemActorClass: null,
        DefaultPickupMesh: "/Game/Pioneer/Items/Salvage/Microscope/SM_Microscope_01_A.SM_Microscope_01_A",
        CanDrop: null,
        ConsumedOnUse: null,
        Weight: 1.5,
        ItemCategory: 14,
        Purpose: 12,
        DevelopmentAvailability: 2,
        MaxStackCount: 3,
        DialogueObjectTag: "DialogueBucketParameter.Item.Microscope",
        DropTags: [
            "Item.Drop.Type.Salvage.Recyclables",
            "Item.Drop.Category.Area.Exodus",
            "Item.Drop.Tier.High",
        ],
        StaticLootAvoidGroups: [
            "Item.Drop.Type.Salvage.Recyclables",
            "Item.Drop.Category.Area.Exodus",
        ],
        StaticLootPlacement:
        [
            new(
                "Socket.Loot",
                [
                    "Socket.Loot.Bus",
                    "Socket.Loot.Car01",
                    "Socket.Loot.Car02",
                    "Socket.Loot.Car03",
                    "Socket.Loot.CheckoutConveyor",
                    "Socket.Loot.KitchenModules",
                    "Socket.Loot.Nature",
                    "Socket.Loot.Security",
                ]),
            new("Socket.LootContainer.Medical", []),
            new("Socket.LootContainer.Commercial.GvtDesk", []),
            new(
                "Socket.LootContainer.Security",
                [
                    "Socket.LootContainer.Security.LockerMedical01",
                    "Socket.LootContainer.Security.SecurityCamera01",
                    "Socket.LootContainer.Security.TruckScannerLeft01",
                    "Socket.LootContainer.Security.TruckScannerRight01",
                ]),
        ],
        DisplayTags: null,
        QuestTags: null,
        Tags: [
            "Online.Release.1.2",
        ],
        InventoryItemTypeTags: [
            "Inventory.ItemType.Misc",
        ],
        PickupEffectsPath: null,
        DropEffectsPath: null,
        ItemAnimationContainerPath: null,
        PersistenceDataAssetPath: null,
        TrailingUnverifiedPayload: null);

    /// <summary><c>DA_Item_Salvage_MiniCentrifuge</c>.</summary>
    public static SalvageBatchSixteenItemDefinition MiniCentrifuge { get; } = new(
        Name: "MiniCentrifuge",
        DataAssetPackage: "/Game/Pioneer/Items/Salvage/MiniCentrifuge/DA_Item_Salvage_MiniCentrifuge",
        ItemClass: "/Game/Pioneer/Items/Salvage/MiniCentrifuge/BP_Item_Salvage_MiniCentrifuge.BP_Item_Salvage_MiniCentrifuge_C",
        ItemActorClass: null,
        DefaultPickupMesh: "/Game/Pioneer/Items/Salvage/MiniCentrifuge/SM_MiniCentrifuge_01_A.SM_MiniCentrifuge_01_A",
        CanDrop: null,
        ConsumedOnUse: null,
        Weight: 1.5,
        ItemCategory: 14,
        Purpose: 12,
        DevelopmentAvailability: 2,
        MaxStackCount: 3,
        DialogueObjectTag: "DialogueBucketParameter.Item.MiniCentrifuge",
        DropTags: [
            "Item.Drop.Type.Salvage.Recyclables",
            "Item.Drop.Category.Area.Exodus",
            "Item.Drop.Tier.High",
        ],
        StaticLootAvoidGroups: [
            "Item.Drop.Type.Salvage.Recyclables",
            "Item.Drop.Category.Area.Exodus",
        ],
        StaticLootPlacement:
        [
            new(
                "Socket.Loot",
                [
                    "Socket.Loot.Bus",
                    "Socket.Loot.Car01",
                    "Socket.Loot.Car02",
                    "Socket.Loot.Car03",
                    "Socket.Loot.CheckoutConveyor",
                    "Socket.Loot.KitchenModules",
                    "Socket.Loot.Nature",
                    "Socket.Loot.Security",
                ]),
            new("Socket.LootContainer.Medical", []),
            new("Socket.LootContainer.Commercial.GvtDesk", []),
            new(
                "Socket.LootContainer.Security",
                [
                    "Socket.LootContainer.Security.LockerMedical01",
                    "Socket.LootContainer.Security.SecurityCamera01",
                    "Socket.LootContainer.Security.TruckScannerLeft01",
                    "Socket.LootContainer.Security.TruckScannerRight01",
                ]),
        ],
        DisplayTags: null,
        QuestTags: null,
        Tags: [
            "Online.Release.1.2",
        ],
        InventoryItemTypeTags: [
            "Inventory.ItemType.Misc",
        ],
        PickupEffectsPath: null,
        DropEffectsPath: null,
        ItemAnimationContainerPath: null,
        PersistenceDataAssetPath: null,
        TrailingUnverifiedPayload: null);

    /// <summary>All 10 extracted salvage item definitions in batch 16.</summary>
    public static ImmutableArray<SalvageBatchSixteenItemDefinition> All { get; } =
    [
        MatSnitchPart,
        MatTickDamagedPart,
        MatTickPart,
        MatWaspPart,
        MechanicalComponents,
        MedicalKitBroken01,
        MediumGunParts,
        MetalBrackets,
        Microscope,
        MiniCentrifuge,
    ];
}
