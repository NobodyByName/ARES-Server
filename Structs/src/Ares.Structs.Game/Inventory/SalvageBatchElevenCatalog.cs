using System.Collections.Immutable;

namespace Ares.Structs.Game.Inventory;

/// <summary>
/// Serialized <c>StaticLootPlacement</c> socket entry for salvage batch 11.
/// </summary>
/// <param name="SocketTag">Allowed container or world loot socket tag (<c>SocketTag.TagName</c>).</param>
/// <param name="ExcludeTags">Excluded sub-socket tags (<c>ExcludeTags</c>).</param>
public sealed record SalvageBatchElevenLootPlacement(
    string SocketTag,
    ImmutableArray<string> ExcludeTags);

/// <summary>
/// Verified cooked properties for an extracted salvage <c>ItemDataAsset</c> (<c>DA_Item_Salvage_*</c>) in batch 11.
/// Fields absent from an asset or referencing unresolved imports remain explicitly <c>null</c>.
/// </summary>
public sealed record SalvageBatchElevenItemDefinition(
    string Name,
    string DataAssetPackage,
    string ItemClass,
    string DefaultPickupMesh,
    ImmutableArray<string>? MaterialOverrides,
    bool? CanDrop,
    double? Weight,
    int ItemCategory,
    int Purpose,
    int DevelopmentAvailability,
    int? MaxStackCount,
    string DialogueObjectTag,
    ImmutableArray<string>? DropTags,
    ImmutableArray<string>? StaticLootAvoidGroups,
    ImmutableArray<SalvageBatchElevenLootPlacement>? StaticLootPlacement,
    ImmutableArray<string> Tags,
    ImmutableArray<string> InventoryItemTypeTags,
    string? PickupEffectsPath,
    string? DropEffectsPath,
    string? PersistenceDataAssetPath,
    string? TrailingUnverifiedPayload);

/// <summary>
/// Verified salvage item definitions (batch 11) extracted from cooked Arc Raiders 2.3.0
/// (UE 5.7.4, CL1438640) assets. Absent or unresolved fields remain explicitly <c>null</c>.
/// </summary>
public static class SalvageBatchElevenCatalog
{
    /// <summary><c>DA_Item_Salvage_FrozenTrailTech2</c>.</summary>
    public static SalvageBatchElevenItemDefinition FrozenTrailTech2 { get; } = new(
        Name: "FrozenTrailTech2",
        DataAssetPackage: "/Game/Pioneer/Items/Salvage/FrozenTrailTech2/DA_Item_Salvage_FrozenTrailTech2",
        ItemClass: "/Game/Pioneer/Items/Salvage/FrozenTrailTech2/BP_Item_Salvage_FrozenTrailTech2.BP_Item_Salvage_FrozenTrailTech2_C",
        DefaultPickupMesh: "/Game/Pioneer/Items/Salvage/FrozenTrailTech2/SM_Calculator_01_A.SM_Calculator_01_A",
        MaterialOverrides: null,
        CanDrop: null,
        Weight: 0.5,
        ItemCategory: 14,
        Purpose: 12,
        DevelopmentAvailability: 2,
        MaxStackCount: 3,
        DialogueObjectTag: "DialogueBucketParameter.Item.Calculator",
        DropTags: [
            "Item.Drop.Category.Area.Technological",
            "Item.Drop.Category.Area.Electrical",
            "Item.Drop.Type.Salvage.Material.Rare",
            "Item.Drop.Category.Map.FrozenTrail",
        ],
        StaticLootAvoidGroups: null,
        StaticLootPlacement:
        [
            new SalvageBatchElevenLootPlacement("Socket.Loot", []),
            new SalvageBatchElevenLootPlacement(
                "Socket.LootContainer.Residential",
                [
                    "Socket.LootContainer.Residential.Refrigerator_01",
                ]),
            new SalvageBatchElevenLootPlacement(
                "Socket.LootContainer.Commercial",
                [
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
            new SalvageBatchElevenLootPlacement(
                "Socket.LootContainer.Industrial",
                [
                    "Socket.LootContainer.Industrial.RsrMachineM01.Door",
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
        PersistenceDataAssetPath: null,
        TrailingUnverifiedPayload: null);

    /// <summary><c>DA_Item_Salvage_FrozenTrailTech3</c>.</summary>
    public static SalvageBatchElevenItemDefinition FrozenTrailTech3 { get; } = new(
        Name: "FrozenTrailTech3",
        DataAssetPackage: "/Game/Pioneer/Items/Salvage/FrozenTrailTech3/DA_Item_Salvage_FrozenTrailTech3",
        ItemClass: "/Game/Pioneer/Items/Salvage/FrozenTrailTech3/BP_Item_Salvage_FrozenTrailTech3.BP_Item_Salvage_FrozenTrailTech3_C",
        DefaultPickupMesh: "/Game/Pioneer/Items/Salvage/FrozenTrailTech3/SM_DifferentialMicrophone_01_A.SM_DifferentialMicrophone_01_A",
        MaterialOverrides: null,
        CanDrop: null,
        Weight: 0.5,
        ItemCategory: 14,
        Purpose: 12,
        DevelopmentAvailability: 2,
        MaxStackCount: 3,
        DialogueObjectTag: "DialogueBucketParameter.Item.DifferentialMicrophone",
        DropTags: [
            "Item.Drop.Category.Area.Technological",
            "Item.Drop.Category.Area.Electrical",
            "Item.Drop.Category.Map.FrozenTrail",
            "Item.Drop.Type.Salvage.Recyclables",
            "Item.Drop.Tier.Mid",
        ],
        StaticLootAvoidGroups: null,
        StaticLootPlacement:
        [
            new SalvageBatchElevenLootPlacement("Socket.Loot", []),
            new SalvageBatchElevenLootPlacement(
                "Socket.LootContainer.Residential",
                [
                    "Socket.LootContainer.Residential.Refrigerator_01",
                ]),
            new SalvageBatchElevenLootPlacement(
                "Socket.LootContainer.Commercial",
                [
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
            new SalvageBatchElevenLootPlacement(
                "Socket.LootContainer.Industrial",
                [
                    "Socket.LootContainer.Industrial.RsrMachineM01.Door",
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
        PersistenceDataAssetPath: null,
        TrailingUnverifiedPayload: null);

    /// <summary><c>DA_Item_Salvage_FrozenTrailTech4</c>.</summary>
    public static SalvageBatchElevenItemDefinition FrozenTrailTech4 { get; } = new(
        Name: "FrozenTrailTech4",
        DataAssetPackage: "/Game/Pioneer/Items/Salvage/FrozenTrailTech4/DA_Item_Salvage_FrozenTrailTech4",
        ItemClass: "/Game/Pioneer/Items/Salvage/FrozenTrailTech4/BP_Item_Salvage_FrozenTrailTech4.BP_Item_Salvage_FrozenTrailTech4_C",
        DefaultPickupMesh: "/Game/Pioneer/Items/Salvage/FrozenTrailTech4/SM_ThermalShaker_01_A.SM_ThermalShaker_01_A",
        MaterialOverrides: null,
        CanDrop: null,
        Weight: 0.5,
        ItemCategory: 14,
        Purpose: 12,
        DevelopmentAvailability: 2,
        MaxStackCount: 3,
        DialogueObjectTag: "DialogueBucketParameter.Item.ThermalShaker",
        DropTags: [
            "Item.Drop.Category.Area.Technological",
            "Item.Drop.Category.Area.Electrical",
            "Item.Drop.Category.Map.FrozenTrail",
            "Item.Drop.Type.Salvage.Recyclables",
            "Item.Drop.Tier.High",
        ],
        StaticLootAvoidGroups: null,
        StaticLootPlacement:
        [
            new SalvageBatchElevenLootPlacement("Socket.Loot", []),
            new SalvageBatchElevenLootPlacement(
                "Socket.LootContainer.Residential",
                [
                    "Socket.LootContainer.Residential.Refrigerator_01",
                ]),
            new SalvageBatchElevenLootPlacement(
                "Socket.LootContainer.Commercial",
                [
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
            new SalvageBatchElevenLootPlacement(
                "Socket.LootContainer.Industrial",
                [
                    "Socket.LootContainer.Industrial.RsrMachineM01.Door",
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
        PersistenceDataAssetPath: null,
        TrailingUnverifiedPayload: null);

    /// <summary><c>DA_Item_Salvage_FrozenTrailVillageKey</c>.</summary>
    public static SalvageBatchElevenItemDefinition FrozenTrailVillageKey { get; } = new(
        Name: "FrozenTrailVillageKey",
        DataAssetPackage: "/Game/Pioneer/Items/Salvage/FrozenTrailVillageKey/DA_Item_Salvage_FrozenTrailVillageKey",
        ItemClass: "/Game/Pioneer/Items/Salvage/FrozenTrailVillageKey/BP_Item_Salvage_FrozenTrailVillageKey.BP_Item_Salvage_FrozenTrailVillageKey_C",
        DefaultPickupMesh: "/Game/Pioneer/Items/Shared/FrozenTrailKeyCard_01/SM_FrozenTrailKeyCard_01_A.SM_FrozenTrailKeyCard_01_A",
        MaterialOverrides: [
            "/Game/Pioneer/Items/Shared/FrozenTrailKeyCard_01/MI_FrozenTrailKeyCard_01_D.MI_FrozenTrailKeyCard_01_D",
        ],
        CanDrop: null,
        Weight: 0.5,
        ItemCategory: 14,
        Purpose: 12,
        DevelopmentAvailability: 2,
        MaxStackCount: null,
        DialogueObjectTag: "DialogueBucketParameter.Item.PendolaPassOldTownKey",
        DropTags: [
            "Item.Drop.Type.Salvage.Material.UtilityKey",
            "Item.Drop.Rarity.02Uncommon",
            "Item.Drop.Type.Salvage.Key.FrozenTrail",
        ],
        StaticLootAvoidGroups: [
            "Item.Drop.Type.Salvage.Key",
            "Item.Drop.Type.Consumable",
            "Item.Drop.Type.Equipment",
        ],
        StaticLootPlacement:
        [
            new SalvageBatchElevenLootPlacement(
                "Socket.LootContainer.Residential",
                [
                    "Socket.LootContainer.Residential.Refrigerator_01",
                ]),
            new SalvageBatchElevenLootPlacement(
                "Socket.Loot",
                [
                    "Socket.Loot.Nature",
                ]),
            new SalvageBatchElevenLootPlacement(
                "Socket.LootContainer.Commercial",
                [
                    "Socket.LootContainer.Commercial.Freezer",
                    "Socket.LootContainer.Commercial.Fridge",
                    "Socket.LootContainer.Commercial.InformationTerminal",
                ]),
            new SalvageBatchElevenLootPlacement("Socket.LootContainer.Industrial.Lockers.Door", []),
            new SalvageBatchElevenLootPlacement("Socket.LootContainer.Industrial.Crate.TopLid", []),
            new SalvageBatchElevenLootPlacement("Socket.LootContainer.Mechanical.Car01.Trunk", []),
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

    /// <summary><c>DA_Item_Salvage_FrozenTrailStationKey_01</c>.</summary>
    public static SalvageBatchElevenItemDefinition FrozenTrailStationKey01 { get; } = new(
        Name: "FrozenTrailStationKey_01",
        DataAssetPackage: "/Game/Pioneer/Items/Salvage/FrozenTrail_CentralStationKey1/DA_Item_Salvage_FrozenTrailStationKey_01",
        ItemClass: "/Game/Pioneer/Items/Salvage/FrozenTrail_CentralStationKey1/BP_Item_Salvage_FrozenTrailStationKey_01.BP_Item_Salvage_FrozenTrailStationKey_01_C",
        DefaultPickupMesh: "/Game/Pioneer/Items/Shared/FrozenTrailKeyCard_01/SM_FrozenTrailKeyCard_01_A.SM_FrozenTrailKeyCard_01_A",
        MaterialOverrides: [
            "/Game/Pioneer/Items/Shared/FrozenTrailKeyCard_01/MI_FrozenTrailKeyCard_01_A.MI_FrozenTrailKeyCard_01_A",
        ],
        CanDrop: null,
        Weight: null,
        ItemCategory: 14,
        Purpose: 12,
        DevelopmentAvailability: 2,
        MaxStackCount: null,
        DialogueObjectTag: "DialogueBucketParameter.Item.PendolaPassTrainStationKey",
        DropTags: [
            "Item.Drop.Type.Salvage.Material.UtilityKey",
            "Item.Drop.Rarity.03Rare",
            "Item.Drop.Type.Salvage.Key.FrozenTrail",
        ],
        StaticLootAvoidGroups: [
            "Item.Drop.Type.Salvage.Key",
            "Item.Drop.Type.Consumable",
            "Item.Drop.Type.Equipment",
        ],
        StaticLootPlacement:
        [
            new SalvageBatchElevenLootPlacement(
                "Socket.LootContainer.Residential",
                [
                    "Socket.LootContainer.Residential.Refrigerator_01",
                ]),
            new SalvageBatchElevenLootPlacement(
                "Socket.Loot",
                [
                    "Socket.Loot.Nature",
                ]),
            new SalvageBatchElevenLootPlacement(
                "Socket.LootContainer.Commercial",
                [
                    "Socket.LootContainer.Commercial.Freezer",
                    "Socket.LootContainer.Commercial.Fridge",
                    "Socket.LootContainer.Commercial.InformationTerminal",
                ]),
            new SalvageBatchElevenLootPlacement("Socket.LootContainer.Industrial.Lockers.Door", []),
            new SalvageBatchElevenLootPlacement("Socket.LootContainer.Industrial.Crate.TopLid", []),
            new SalvageBatchElevenLootPlacement("Socket.LootContainer.Mechanical.Car01.Trunk", []),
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

    /// <summary><c>DA_Item_Salvage_FryingPan</c>.</summary>
    public static SalvageBatchElevenItemDefinition FryingPan { get; } = new(
        Name: "FryingPan",
        DataAssetPackage: "/Game/Pioneer/Items/Salvage/FryingPan_01/DA_Item_Salvage_FryingPan",
        ItemClass: "/Game/Pioneer/Items/Salvage/FryingPan_01/BP_Item_Salvage_FryingPan.BP_Item_Salvage_FryingPan_C",
        DefaultPickupMesh: "/Game/Pioneer/Items/Salvage/FryingPan_01/SM_FryingPan_01_A.SM_FryingPan_01_A",
        MaterialOverrides: null,
        CanDrop: null,
        Weight: 2.0,
        ItemCategory: 14,
        Purpose: 12,
        DevelopmentAvailability: 2,
        MaxStackCount: 3,
        DialogueObjectTag: "DialogueBucketParameter.Item.FryingPan",
        DropTags: [
            "Item.Drop.Type.Salvage.Recyclables",
            "Item.Drop.Category.Area.Residential",
            "Item.Drop.Tier.Low",
        ],
        StaticLootAvoidGroups: [
            "Item.Drop.Type.Salvage.Recyclables",
        ],
        StaticLootPlacement:
        [
            new SalvageBatchElevenLootPlacement(
                "Socket.LootContainer.Residential",
                [
                    "Socket.LootContainer.Residential.Closet",
                    "Socket.LootContainer.Residential.Drawer",
                    "Socket.LootContainer.Residential.DrawerMedical",
                    "Socket.LootContainer.Residential.Refrigerator_01",
                    "Socket.LootContainer.Residential.Suitcase",
                    "Socket.LootContainer.Residential.TVUnit",
                    "Socket.LootContainer.Residential.Wrh",
                ]),
            new SalvageBatchElevenLootPlacement(
                "Socket.LootContainer.Commercial",
                [
                    "Socket.LootContainer.Commercial.CashRegister",
                    "Socket.LootContainer.Commercial.Centerbench",
                    "Socket.LootContainer.Commercial.Freezer",
                    "Socket.LootContainer.Commercial.Fridge",
                    "Socket.LootContainer.Commercial.Gvt",
                    "Socket.LootContainer.Commercial.GvtDesk",
                    "Socket.LootContainer.Commercial.InformationTerminal",
                    "Socket.LootContainer.Commercial.Shelf03",
                    "Socket.LootContainer.Commercial.Wrh",
                ]),
            new SalvageBatchElevenLootPlacement("Socket.Loot.Counter", []),
            new SalvageBatchElevenLootPlacement("Socket.Loot.KitchenModules", []),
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
        PersistenceDataAssetPath: null,
        TrailingUnverifiedPayload: null);

    /// <summary><c>DA_Item_Salvage_GeigerCounter</c>.</summary>
    public static SalvageBatchElevenItemDefinition GeigerCounter { get; } = new(
        Name: "GeigerCounter",
        DataAssetPackage: "/Game/Pioneer/Items/Salvage/GeigerCounter/DA_Item_Salvage_GeigerCounter",
        ItemClass: "/Game/Pioneer/Items/Salvage/GeigerCounter/BP_Item_Salvage_GeigerCounter.BP_Item_Salvage_GeigerCounter_C",
        DefaultPickupMesh: "/Game/Pioneer/Items/Salvage/GeigerCounter/SM_GeigerCounter_01_A.SM_GeigerCounter_01_A",
        MaterialOverrides: null,
        CanDrop: null,
        Weight: 1.5,
        ItemCategory: 14,
        Purpose: 12,
        DevelopmentAvailability: 2,
        MaxStackCount: 3,
        DialogueObjectTag: "DialogueBucketParameter.Item.GeigerCounter",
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
            new SalvageBatchElevenLootPlacement("Socket.Loot", []),
            new SalvageBatchElevenLootPlacement("Socket.LootContainer.Industrial.Lockers.Door", []),
            new SalvageBatchElevenLootPlacement("Socket.LootContainer.Medical", []),
            new SalvageBatchElevenLootPlacement("Socket.LootContainer.Commercial.GvtDesk", []),
            new SalvageBatchElevenLootPlacement(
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

    /// <summary><c>DA_Item_Salvage_GuidanceSystem_01</c>.</summary>
    public static SalvageBatchElevenItemDefinition GuidanceSystem01 { get; } = new(
        Name: "GuidanceSystem_01",
        DataAssetPackage: "/Game/Pioneer/Items/Salvage/GuidanceSystem_01/DA_Item_Salvage_GuidanceSystem_01",
        ItemClass: "/Game/Pioneer/Items/Salvage/GuidanceSystem_01/BP_Item_Salvage_GuidanceSystem_01.BP_Item_Salvage_GuidanceSystem_01_C",
        DefaultPickupMesh: "/Game/Pioneer/Items/Salvage/GuidanceSystem_01/SM_GuidanceSystem_01_A.SM_GuidanceSystem_01_A",
        MaterialOverrides: null,
        CanDrop: null,
        Weight: 3.0,
        ItemCategory: 14,
        Purpose: 12,
        DevelopmentAvailability: 2,
        MaxStackCount: 3,
        DialogueObjectTag: "DialogueBucketParameter.Item.BrokenGuidanceSystem",
        DropTags: [
            "Item.Drop.Category.Area.Exodus",
            "Item.Drop.Type.Salvage.Recyclables",
            "Item.Drop.Tier.Mid",
        ],
        StaticLootAvoidGroups: [
            "Item.Drop.Type.Salvage.Recyclables",
            "Item.Drop.Category.Area.Exodus",
        ],
        StaticLootPlacement:
        [
            new SalvageBatchElevenLootPlacement(
                "Socket.LootContainer.Industrial",
                [
                    "Socket.LootContainer.Industrial.RsrMachineM01.Door",
                ]),
            new SalvageBatchElevenLootPlacement(
                "Socket.Loot",
                [
                    "Socket.Loot.Nature",
                    "Socket.Loot.Armchair",
                    "Socket.Loot.Chair",
                    "Socket.Loot.Sofa",
                    "Socket.Loot.Medical",
                ]),
            new SalvageBatchElevenLootPlacement("Socket.LootContainer.Exodus", []),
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

    /// <summary><c>DA_Item_Salvage_GunParts</c>.</summary>
    public static SalvageBatchElevenItemDefinition GunParts { get; } = new(
        Name: "GunParts",
        DataAssetPackage: "/Game/Pioneer/Items/Salvage/GunParts/DA_Item_Salvage_GunParts",
        ItemClass: "/Game/Pioneer/Items/Salvage/GunParts/BP_Item_Salvage_GunParts.BP_Item_Salvage_GunParts_C",
        DefaultPickupMesh: "/Game/Pioneer/Items/Salvage/GunParts/SM_StockComponents_01_A.SM_StockComponents_01_A",
        MaterialOverrides: null,
        CanDrop: null,
        Weight: 0.3,
        ItemCategory: 14,
        Purpose: 12,
        DevelopmentAvailability: 2,
        MaxStackCount: 10,
        DialogueObjectTag: "DialogueBucketParameter.Item.GunParts",
        DropTags: [
            "Item.Drop.Category.Area.Security",
            "Item.Drop.Type.Salvage.GunParts",
            "Item.Drop.Type.Salvage.Material.Uncommon",
        ],
        StaticLootAvoidGroups: [
            "Item.Drop.Type.Salvage.GunParts",
        ],
        StaticLootPlacement:
        [
            new SalvageBatchElevenLootPlacement("Socket.LootContainer.Mechanical.PatrolCar.BackDoor", []),
            new SalvageBatchElevenLootPlacement(
                "Socket.LootContainer.Commercial",
                [
                    "Socket.LootContainer.Commercial.CashRegister",
                    "Socket.LootContainer.Commercial.Freezer",
                    "Socket.LootContainer.Commercial.Fridge",
                    "Socket.LootContainer.Commercial.InformationTerminal",
                ]),
            new SalvageBatchElevenLootPlacement(
                "Socket.LootContainer.Residential",
                [
                    "Socket.LootContainer.Residential.Refrigerator_01",
                ]),
            new SalvageBatchElevenLootPlacement(
                "Socket.LootContainer.Medical",
                [
                    "Socket.LootCOntainer.Medical.RsrCartShelf",
                ]),
            new SalvageBatchElevenLootPlacement(
                "Socket.LootContainer.Security",
                [
                    "Socket.LootContainer.Security.SecurityCamera01",
                    "Socket.LootContainer.Security.TruckScannerLeft01",
                    "Socket.LootContainer.Security.TruckScannerRight01",
                ]),
            new SalvageBatchElevenLootPlacement(
                "Socket.LootContainer.Industrial",
                [
                    "Socket.LootContainer.Industrial.RsrMachineM01.Door",
                    "Socket.LootContainer.Industrial.Wrh.ToolTrolley.Tray",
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

    /// <summary><c>DA_Item_Salvage_Handcuffs</c>.</summary>
    public static SalvageBatchElevenItemDefinition Handcuffs { get; } = new(
        Name: "Handcuffs",
        DataAssetPackage: "/Game/Pioneer/Items/Salvage/Handcuffs/DA_Item_Salvage_Handcuffs",
        ItemClass: "/Game/Pioneer/Items/Salvage/Handcuffs/BP_Item_Salvage_Handcuffs.BP_Item_Salvage_Handcuffs_C",
        DefaultPickupMesh: "/Game/Pioneer/Items/Salvage/Handcuffs/SM_Handcuffs_01_A.SM_Handcuffs_01_A",
        MaterialOverrides: null,
        CanDrop: null,
        Weight: 0.8,
        ItemCategory: 14,
        Purpose: 12,
        DevelopmentAvailability: 2,
        MaxStackCount: 3,
        DialogueObjectTag: "DialogueBucketParameter.Item.BrokenHandcuffs",
        DropTags: [
            "Item.Drop.Type.Salvage.Recyclables",
            "Item.Drop.Category.Area.Security",
            "Item.Drop.Tier.Low",
        ],
        StaticLootAvoidGroups: [
            "Item.Drop.Type.Salvage.Recyclables",
        ],
        StaticLootPlacement:
        [
            new SalvageBatchElevenLootPlacement("Socket.LootContainer.Industrial.Lockers.Door", []),
            new SalvageBatchElevenLootPlacement(
                "Socket.LootContainer.Security",
                [
                    "Socket.LootContainer.Security.TruckScannerLeft01",
                    "Socket.LootContainer.Security.TruckScannerRight01",
                ]),
            new SalvageBatchElevenLootPlacement("Socket.LootContainer.Industrial.Crate.TopLid", []),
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
        PersistenceDataAssetPath: null,
        TrailingUnverifiedPayload: null);

    /// <summary>All 10 extracted salvage item definitions in batch 11.</summary>
    public static ImmutableArray<SalvageBatchElevenItemDefinition> All { get; } =
    [
        FrozenTrailTech2,
        FrozenTrailTech3,
        FrozenTrailTech4,
        FrozenTrailVillageKey,
        FrozenTrailStationKey01,
        FryingPan,
        GeigerCounter,
        GuidanceSystem01,
        GunParts,
        Handcuffs,
    ];
}
