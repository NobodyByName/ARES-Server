using System.Collections.Immutable;

namespace Ares.Structs.Game.Inventory;

/// <summary>
/// Serialized <c>StaticLootPlacement</c> socket entry for salvage batch 28.
/// </summary>
public sealed record SalvageBatchTwentyEightLootPlacement(
    string SocketTag,
    ImmutableArray<string> ExcludeTags);

/// <summary>
/// Verified cooked properties for an extracted salvage <c>ItemDataAsset</c> (<c>DA_Item_Salvage_*</c>) in batch 28.
/// Fields absent from an asset or referencing unresolved imports remain explicitly <c>null</c>.
/// </summary>
public sealed record SalvageBatchTwentyEightItemDefinition(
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
    ImmutableArray<SalvageBatchTwentyEightLootPlacement>? StaticLootPlacement,
    ImmutableArray<string> Tags,
    ImmutableArray<string> InventoryItemTypeTags,
    string? PickupEffectsPath,
    string? DropEffectsPath,
    string? PersistenceDataAssetPath,
    string? TrailingUnverifiedPayload);

/// <summary>
/// Verified salvage item definitions (batch 28) extracted from cooked Arc Raiders 2.3.0
/// (UE 5.7.4, CL1438640) assets. Absent or unresolved fields remain explicitly <c>null</c>.
/// </summary>
public static class SalvageBatchTwentyEightCatalog
{
    /// <summary><c>DA_Item_Salvage_SignalAmplifier</c>.</summary>
    public static SalvageBatchTwentyEightItemDefinition SignalAmplifier { get; } = new(
        Name: "SignalAmplifier",
        DataAssetPackage: "/Game/Pioneer/Items/Salvage/SignalAmplifier/DA_Item_Salvage_SignalAmplifier",
        ItemClass: "/Game/Pioneer/Items/Salvage/SignalAmplifier/BP_Item_Salvage_SignalAmplifier.BP_Item_Salvage_SignalAmplifier_C",
        DefaultPickupMesh: "/Game/Pioneer/Items/Salvage/SignalAmplifier/SM_SignalAmplifier_01_A.SM_SignalAmplifier_01_A",
        MaterialOverrides: null,
        CanDrop: null,
        Weight: 1.5,
        ItemCategory: 14,
        Purpose: 12,
        DevelopmentAvailability: 2,
        MaxStackCount: 3,
        DialogueObjectTag: "DialogueBucketParameter.Item.SignalAmplifier",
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
            new SalvageBatchTwentyEightLootPlacement("Socket.Loot", []),
            new SalvageBatchTwentyEightLootPlacement("Socket.LootContainer.Industrial.Lockers.Door", []),
            new SalvageBatchTwentyEightLootPlacement("Socket.LootContainer.Medical", []),
            new SalvageBatchTwentyEightLootPlacement("Socket.LootContainer.Commercial.GvtDesk", []),
            new SalvageBatchTwentyEightLootPlacement(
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

    /// <summary><c>DA_Item_Salvage_SilverTeaspoonSet_01</c>.</summary>
    public static SalvageBatchTwentyEightItemDefinition SilverTeaspoonSet01 { get; } = new(
        Name: "SilverTeaspoonSet_01",
        DataAssetPackage: "/Game/Pioneer/Items/Salvage/SilverTeaspoonSet_01/DA_Item_Salvage_SilverTeaspoonSet_01",
        ItemClass: "/Game/Pioneer/Items/Salvage/SilverTeaspoonSet_01/BP_Item_Salvage_SilverTeaspoonSet_01.BP_Item_Salvage_SilverTeaspoonSet_01_C",
        DefaultPickupMesh: "/Game/Pioneer/Items/Salvage/SilverTeaspoonSet_01/SM_SilverTeaspoonSet_01_A.SM_SilverTeaspoonSet_01_A",
        MaterialOverrides: null,
        CanDrop: null,
        Weight: 0.3,
        ItemCategory: 14,
        Purpose: 12,
        DevelopmentAvailability: 2,
        MaxStackCount: 3,
        DialogueObjectTag: "DialogueBucketParameter.Item.SilverTeaspoonSet",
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
            new SalvageBatchTwentyEightLootPlacement(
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
            new SalvageBatchTwentyEightLootPlacement(
                "Socket.LootContainer.Commercial",
                [
                    "Socket.LootContainer.Commercial.Freezer",
                    "Socket.LootContainer.Commercial.Fridge",
                    "Socket.LootContainer.Commercial.InformationTerminal",
                    "Socket.LootContainer.Commercial.SosBooth01",
                    "Socket.LootContainer.Electrical.CoffeeMachine01",
                ]),
            new SalvageBatchTwentyEightLootPlacement("Socket.LootContainer.Medical", []),
            new SalvageBatchTwentyEightLootPlacement("Socket.LootCOntainer.Medical.RsrCartShelf", []),
            new SalvageBatchTwentyEightLootPlacement(
                "Socket.LootContainer.Industrial",
                [
                    "Socket.LootContainer.Industrial.RsrMachineM01.Door",
                    "Socket.LootContainer.Industrial.Wrh.ToolTrolley.Tray",
                ]),
            new SalvageBatchTwentyEightLootPlacement(
                "Socket.LootContainer.Residential",
                [
                    "Socket.LootContainer.Residential.Refrigerator_01",
                    "Socket.LootContainer.Residential.Trashbin",
                ]),
            new SalvageBatchTwentyEightLootPlacement("Socket.LootContainer.OldWorld", []),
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

    /// <summary><c>DA_Item_Salvage_Sniper_Part</c>.</summary>
    public static SalvageBatchTwentyEightItemDefinition SniperPart { get; } = new(
        Name: "Sniper_Part",
        DataAssetPackage: "/Game/Pioneer/Items/Salvage/Sniper_Part/DA_Item_Salvage_Sniper_Part",
        ItemClass: "/Game/Pioneer/Items/Salvage/Sniper_Part/BP_Item_Salvage_Sniper_Part.BP_Item_Salvage_Sniper_Part_C",
        DefaultPickupMesh: "/Game/Pioneer/Items/Salvage/Sniper_Part/SM_SniperBotPart_01_A.SM_SniperBotPart_01_A",
        MaterialOverrides: null,
        CanDrop: null,
        Weight: 1.0,
        ItemCategory: 14,
        Purpose: 12,
        DevelopmentAvailability: 2,
        MaxStackCount: 3,
        DialogueObjectTag: "DialogueBucketParameter.Item.SentinelPart",
        DropTags: [
            "Item.Drop.Enemy.Sniper",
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
        PersistenceDataAssetPath: null,
        TrailingUnverifiedPayload: null);

    /// <summary><c>DA_Item_Salvage_SpaceportUtilityKey1</c>.</summary>
    public static SalvageBatchTwentyEightItemDefinition SpaceportUtilityKey1 { get; } = new(
        Name: "SpaceportUtilityKey1",
        DataAssetPackage: "/Game/Pioneer/Items/Salvage/SpaceportUtilityKey1/DA_Item_Salvage_SpaceportUtilityKey1",
        ItemClass: "/Game/Pioneer/Items/Salvage/SpaceportUtilityKey1/BP_Item_Salvage_SpaceportUtilityKey1.BP_Item_Salvage_SpaceportUtilityKey1_C",
        DefaultPickupMesh: "/Game/Pioneer/Items/Shared/RaiderKey_01/SM_RaiderKey_01_A.SM_RaiderKey_01_A",
        MaterialOverrides: [
            "/Game/Pioneer/Items/Shared/RaiderKey_01/MI_RaiderKey_01_A.MI_RaiderKey_01_A",
        ],
        CanDrop: null,
        Weight: null,
        ItemCategory: 14,
        Purpose: 12,
        DevelopmentAvailability: 2,
        MaxStackCount: null,
        DialogueObjectTag: "DialogueBucketParameter.Item.SpaceportGroundControlKey",
        DropTags: [
            "Item.Drop.Type.Salvage.Material.UtilityKey",
            "Item.Drop.Type.Salvage.Key.Spaceport",
            "Item.Drop.Rarity.03Rare",
        ],
        StaticLootAvoidGroups: [
            "Item.Drop.Type.Salvage.Key",
            "Item.Drop.Type.Consumable",
            "Item.Drop.Type.Equipment",
        ],
        StaticLootPlacement: [
            new SalvageBatchTwentyEightLootPlacement(
                "Socket.LootContainer.Residential",
                [
                    "Socket.LootContainer.Residential.Refrigerator_01",
                ]),
            new SalvageBatchTwentyEightLootPlacement(
                "Socket.Loot",
                [
                    "Socket.Loot.Nature",
                ]),
            new SalvageBatchTwentyEightLootPlacement(
                "Socket.LootContainer.Commercial",
                [
                    "Socket.LootContainer.Commercial.Freezer",
                    "Socket.LootContainer.Commercial.Fridge",
                    "Socket.LootContainer.Commercial.InformationTerminal",
                ]),
            new SalvageBatchTwentyEightLootPlacement("Socket.LootContainer.Industrial.Lockers.Door", []),
            new SalvageBatchTwentyEightLootPlacement("Socket.LootContainer.Industrial.Crate.TopLid", []),
            new SalvageBatchTwentyEightLootPlacement("Socket.LootContainer.Mechanical.Car01.Trunk", []),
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

    /// <summary><c>DA_Item_Salvage_SpaceportUtilityKey2</c>.</summary>
    public static SalvageBatchTwentyEightItemDefinition SpaceportUtilityKey2 { get; } = new(
        Name: "SpaceportUtilityKey2",
        DataAssetPackage: "/Game/Pioneer/Items/Salvage/SpaceportUtilityKey2/DA_Item_Salvage_SpaceportUtilityKey2",
        ItemClass: "/Game/Pioneer/Items/Salvage/SpaceportUtilityKey2/BP_Item_Salvage_SpaceportUtilityKey2.BP_Item_Salvage_SpaceportUtilityKey2_C",
        DefaultPickupMesh: "/Game/Pioneer/Items/Shared/RaiderKey_01/SM_RaiderKey_01_A.SM_RaiderKey_01_A",
        MaterialOverrides: [
            "/Game/Pioneer/Items/Shared/RaiderKey_01/MI_RaiderKey_01_A.MI_RaiderKey_01_A",
        ],
        CanDrop: null,
        Weight: null,
        ItemCategory: 14,
        Purpose: 12,
        DevelopmentAvailability: 2,
        MaxStackCount: null,
        DialogueObjectTag: "DialogueBucketParameter.Item.SpaceportTrenchTowerKey",
        DropTags: [
            "Item.Drop.Type.Salvage.Material.UtilityKey",
            "Item.Drop.Type.Salvage.Key.Spaceport",
            "Item.Drop.Rarity.02Uncommon",
        ],
        StaticLootAvoidGroups: [
            "Item.Drop.Type.Salvage.Key",
            "Item.Drop.Type.Consumable",
            "Item.Drop.Type.Equipment",
        ],
        StaticLootPlacement: [
            new SalvageBatchTwentyEightLootPlacement(
                "Socket.LootContainer.Residential",
                [
                    "Socket.LootContainer.Residential.Refrigerator_01",
                ]),
            new SalvageBatchTwentyEightLootPlacement(
                "Socket.Loot",
                [
                    "Socket.Loot.Nature",
                ]),
            new SalvageBatchTwentyEightLootPlacement(
                "Socket.LootContainer.Commercial",
                [
                    "Socket.LootContainer.Commercial.Freezer",
                    "Socket.LootContainer.Commercial.Fridge",
                    "Socket.LootContainer.Commercial.InformationTerminal",
                ]),
            new SalvageBatchTwentyEightLootPlacement("Socket.LootContainer.Industrial.Lockers.Door", []),
            new SalvageBatchTwentyEightLootPlacement("Socket.LootContainer.Industrial.Crate.TopLid", []),
            new SalvageBatchTwentyEightLootPlacement("Socket.LootContainer.Mechanical.Car01.Trunk", []),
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

    /// <summary><c>DA_Item_Salvage_SpaceportUtilityKey3</c>.</summary>
    public static SalvageBatchTwentyEightItemDefinition SpaceportUtilityKey3 { get; } = new(
        Name: "SpaceportUtilityKey3",
        DataAssetPackage: "/Game/Pioneer/Items/Salvage/SpaceportUtilityKey3/DA_Item_Salvage_SpaceportUtilityKey3",
        ItemClass: "/Game/Pioneer/Items/Salvage/SpaceportUtilityKey3/BP_Item_Salvage_SpaceportUtilityKey3.BP_Item_Salvage_SpaceportUtilityKey3_C",
        DefaultPickupMesh: "/Game/Pioneer/Items/Shared/RaiderKey_01/SM_RaiderKey_01_A.SM_RaiderKey_01_A",
        MaterialOverrides: [
            "/Game/Pioneer/Items/Shared/RaiderKey_01/MI_RaiderKey_01_A.MI_RaiderKey_01_A",
        ],
        CanDrop: null,
        Weight: null,
        ItemCategory: 14,
        Purpose: 12,
        DevelopmentAvailability: 2,
        MaxStackCount: null,
        DialogueObjectTag: "DialogueBucketParameter.Item.SpaceportContainerStorageKey",
        DropTags: [
            "Item.Drop.Type.Salvage.Material.UtilityKey",
            "Item.Drop.Type.Salvage.Key.Spaceport",
            "Item.Drop.Rarity.03Rare",
        ],
        StaticLootAvoidGroups: [
            "Item.Drop.Type.Salvage.Key",
            "Item.Drop.Type.Consumable",
            "Item.Drop.Type.Equipment",
        ],
        StaticLootPlacement: [
            new SalvageBatchTwentyEightLootPlacement(
                "Socket.LootContainer.Residential",
                [
                    "Socket.LootContainer.Residential.Refrigerator_01",
                ]),
            new SalvageBatchTwentyEightLootPlacement(
                "Socket.Loot",
                [
                    "Socket.Loot.Nature",
                ]),
            new SalvageBatchTwentyEightLootPlacement(
                "Socket.LootContainer.Commercial",
                [
                    "Socket.LootContainer.Commercial.Freezer",
                    "Socket.LootContainer.Commercial.Fridge",
                    "Socket.LootContainer.Commercial.InformationTerminal",
                ]),
            new SalvageBatchTwentyEightLootPlacement("Socket.LootContainer.Industrial.Lockers.Door", []),
            new SalvageBatchTwentyEightLootPlacement("Socket.LootContainer.Industrial.Crate.TopLid", []),
            new SalvageBatchTwentyEightLootPlacement("Socket.LootContainer.Mechanical.Car01.Trunk", []),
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

    /// <summary><c>DA_Item_Salvage_SpaceportUtilityKey4</c>.</summary>
    public static SalvageBatchTwentyEightItemDefinition SpaceportUtilityKey4 { get; } = new(
        Name: "SpaceportUtilityKey4",
        DataAssetPackage: "/Game/Pioneer/Items/Salvage/SpaceportUtilityKey4/DA_Item_Salvage_SpaceportUtilityKey4",
        ItemClass: "/Game/Pioneer/Items/Salvage/SpaceportUtilityKey4/BP_Item_Salvage_SpaceportUtilityKey4.BP_Item_Salvage_SpaceportUtilityKey4_C",
        DefaultPickupMesh: "/Game/Pioneer/Items/Shared/RaiderKey_01/SM_RaiderKey_01_A.SM_RaiderKey_01_A",
        MaterialOverrides: [
            "/Game/Pioneer/Items/Shared/RaiderKey_01/MI_RaiderKey_01_A.MI_RaiderKey_01_A",
        ],
        CanDrop: null,
        Weight: null,
        ItemCategory: 14,
        Purpose: 12,
        DevelopmentAvailability: 2,
        MaxStackCount: null,
        DialogueObjectTag: "DialogueBucketParameter.Item.SpaceportWarehouseKey",
        DropTags: [
            "Item.Drop.Type.Salvage.Material.UtilityKey",
            "Item.Drop.Type.Salvage.Key.Spaceport",
            "Item.Drop.Rarity.02Uncommon",
        ],
        StaticLootAvoidGroups: [
            "Item.Drop.Type.Salvage.Key",
            "Item.Drop.Type.Consumable",
            "Item.Drop.Type.Equipment",
        ],
        StaticLootPlacement: [
            new SalvageBatchTwentyEightLootPlacement(
                "Socket.LootContainer.Residential",
                [
                    "Socket.LootContainer.Residential.Refrigerator_01",
                ]),
            new SalvageBatchTwentyEightLootPlacement(
                "Socket.Loot",
                [
                    "Socket.Loot.Nature",
                ]),
            new SalvageBatchTwentyEightLootPlacement(
                "Socket.LootContainer.Commercial",
                [
                    "Socket.LootContainer.Commercial.Freezer",
                    "Socket.LootContainer.Commercial.Fridge",
                    "Socket.LootContainer.Commercial.InformationTerminal",
                ]),
            new SalvageBatchTwentyEightLootPlacement("Socket.LootContainer.Industrial.Lockers.Door", []),
            new SalvageBatchTwentyEightLootPlacement("Socket.LootContainer.Industrial.Crate.TopLid", []),
            new SalvageBatchTwentyEightLootPlacement("Socket.LootContainer.Mechanical.Car01.Trunk", []),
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

    /// <summary><c>DA_Item_Salvage_SpeakerComponent</c>.</summary>
    public static SalvageBatchTwentyEightItemDefinition SpeakerComponent { get; } = new(
        Name: "SpeakerComponent",
        DataAssetPackage: "/Game/Pioneer/Items/Salvage/SpeakerComponent/DA_Item_Salvage_SpeakerComponent",
        ItemClass: "/Game/Pioneer/Items/Salvage/SpeakerComponent/BP_Item_Salvage_SpeakerComponent.BP_Item_Salvage_SpeakerComponent_C",
        DefaultPickupMesh: "/Game/Pioneer/Items/Salvage/SpeakerComponent/SM_Speaker_01_A.SM_Speaker_01_A",
        MaterialOverrides: null,
        CanDrop: null,
        Weight: 0.3,
        ItemCategory: 14,
        Purpose: 12,
        DevelopmentAvailability: 2,
        MaxStackCount: 5,
        DialogueObjectTag: "DialogueBucketParameter.Item.SpeakerComponent",
        DropTags: [
            "Item.Drop.Category.Area.Commercial",
            "Item.Drop.Type.Salvage.Material.Rare",
        ],
        StaticLootAvoidGroups: null,
        StaticLootPlacement: [
            new SalvageBatchTwentyEightLootPlacement(
                "Socket.LootContainer.Tech",
                [
                    "Socket.LootContainer.Tech.Server.Door",
                    "Socket.LootContainer.Tech.TapeDrive01.Lid",
                    "Socket.LootContainer.Tech.TapeDrive02",
                    "Socket.LootContainer.Tech.TapeDrive04",
                    "Socket.LootContainer.Tech.Coms",
                ]),
            new SalvageBatchTwentyEightLootPlacement(
                "Socket.LootContainer.Commercial",
                [
                    "Socket.LootContainer.Commercial.CashRegister",
                    "Socket.LootContainer.Commercial.Freezer",
                    "Socket.LootContainer.Commercial.Fridge",
                    "Socket.LootContainer.Commercial.StackingBox",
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

    /// <summary><c>DA_Item_Salvage_SpearmintPart</c>.</summary>
    public static SalvageBatchTwentyEightItemDefinition SpearmintPart { get; } = new(
        Name: "SpearmintPart",
        DataAssetPackage: "/Game/Pioneer/Items/Salvage/SpearmintPart/DA_Item_Salvage_SpearmintPart",
        ItemClass: "/Game/Pioneer/Items/Salvage/SpearmintPart/BP_Item_Salvage_SpearmintPart.BP_Item_Salvage_SpearmintPart_C",
        DefaultPickupMesh: "/Game/Pioneer/Items/Salvage/SpearmintPart/SM_SpearmintPart_01_A.SM_SpearmintPart_01_A",
        MaterialOverrides: null,
        CanDrop: null,
        Weight: 10.0,
        ItemCategory: 14,
        Purpose: 12,
        DevelopmentAvailability: 2,
        MaxStackCount: null,
        DialogueObjectTag: "DialogueBucketParameter.Item.MatriarchReactor",
        DropTags: [
            "Item.Drop.Category.Area.ARC",
            "Item.Drop.Tier.High",
            "Item.Drop.Enemy.Spearmint",
        ],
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

    /// <summary><c>DA_Item_Salvage_Spectrometer</c>.</summary>
    public static SalvageBatchTwentyEightItemDefinition Spectrometer { get; } = new(
        Name: "Spectrometer",
        DataAssetPackage: "/Game/Pioneer/Items/Salvage/Spectrometer/DA_Item_Salvage_Spectrometer",
        ItemClass: "/Game/Pioneer/Items/Salvage/Spectrometer/BP_Item_Salvage_Spectrometer.BP_Item_Salvage_Spectrometer_C",
        DefaultPickupMesh: "/Game/Pioneer/Items/Salvage/Spectrometer/SM_Spectrometer_01_A.SM_Spectrometer_01_A",
        MaterialOverrides: null,
        CanDrop: null,
        Weight: 1.5,
        ItemCategory: 14,
        Purpose: 12,
        DevelopmentAvailability: 2,
        MaxStackCount: 3,
        DialogueObjectTag: "DialogueBucketParameter.Item.Spectrometer",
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
            new SalvageBatchTwentyEightLootPlacement("Socket.Loot", []),
            new SalvageBatchTwentyEightLootPlacement("Socket.LootContainer.Industrial.Lockers.Door", []),
            new SalvageBatchTwentyEightLootPlacement("Socket.LootContainer.Medical", []),
            new SalvageBatchTwentyEightLootPlacement("Socket.LootContainer.Commercial.GvtDesk", []),
            new SalvageBatchTwentyEightLootPlacement(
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

    /// <summary>All 10 extracted salvage item definitions in batch 28.</summary>
    public static ImmutableArray<SalvageBatchTwentyEightItemDefinition> All { get; } =
    [
        SignalAmplifier,
        SilverTeaspoonSet01,
        SniperPart,
        SpaceportUtilityKey1,
        SpaceportUtilityKey2,
        SpaceportUtilityKey3,
        SpaceportUtilityKey4,
        SpeakerComponent,
        SpearmintPart,
        Spectrometer,
    ];
}
