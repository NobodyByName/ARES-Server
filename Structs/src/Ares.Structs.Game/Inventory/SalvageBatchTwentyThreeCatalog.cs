using System.Collections.Immutable;

namespace Ares.Structs.Game.Inventory;

/// <summary>
/// Serialized <c>StaticLootPlacement</c> socket entry for salvage batch 23.
/// </summary>
public sealed record SalvageBatchTwentyThreeLootPlacement(
    string SocketTag,
    ImmutableArray<string> ExcludeTags);

/// <summary>
/// Verified cooked properties for an extracted salvage <c>ItemDataAsset</c> (<c>DA_Item_Salvage_*</c>) in batch 23.
/// Fields absent from an asset remain explicitly <c>null</c>.
/// </summary>
public sealed record SalvageBatchTwentyThreeItemDefinition(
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
    ImmutableArray<SalvageBatchTwentyThreeLootPlacement>? StaticLootPlacement,
    ImmutableArray<string> Tags,
    ImmutableArray<string> InventoryItemTypeTags,
    string PickupEffectsPath,
    string DropEffectsPath,
    string PersistenceDataAssetPath);

/// <summary>
/// Verified salvage item definitions (batch 23) extracted from cooked Arc Raiders 2.3.0
/// (UE 5.7.4, CL1438640) assets. Absent fields remain explicitly <c>null</c>.
/// </summary>
public static class SalvageBatchTwentyThreeCatalog
{
    /// <summary><c>DA_Item_Salvage_Quest_Secret_Meeting_Info</c>.</summary>
    public static SalvageBatchTwentyThreeItemDefinition QuestSecretMeetingInfo { get; } = new(
        Name: "Quest_Secret_Meeting_Info",
        DataAssetPackage: "/Game/Pioneer/Items/Salvage/Quest_Secret_Meeting_Info/DA_Item_Salvage_Quest_Secret_Meeting_Info",
        ItemClass: "/Game/Pioneer/Items/Salvage/Quest_Secret_Meeting_Info/BP_Item_Salvage_Quest_Secret_Meeting_Info.BP_Item_Salvage_Quest_Secret_Meeting_Info_C",
        DefaultPickupMesh: "/Game/Pioneer/Items/Salvage/Quest_Secret_Meeting_Info/SM_MeetingNote_01_A.SM_MeetingNote_01_A",
        CanDrop: false,
        Weight: 0.5,
        ItemCategory: 14,
        Purpose: 12,
        DevelopmentAvailability: 2,
        MaxStackCount: null,
        DialogueObjectTag: "DialogueBucketParameter.Item.SecretMeetingInfo",
        DropTags: null,
        StaticLootAvoidGroups: null,
        StaticLootPlacement: null,
        Tags: [
            "Online.Release.1.22",
            "Item.Flag.QuestSpecific",
        ],
        InventoryItemTypeTags: [
            "Inventory.ItemType.Misc.Trinket",
        ],
        PickupEffectsPath: "/Game/Pioneer/Effects/DataAssets/Items/DA_Grab_CraftingRecipe.DA_Grab_CraftingRecipe",
        DropEffectsPath: "/Game/Pioneer/Effects/DataAssets/Items/DA_DropItem.DA_DropItem",
        PersistenceDataAssetPath: "/Game/Pioneer/Items/Salvage/Quest_Secret_Meeting_Info/DA_Persistence_Salvage_Quest_Secret_Meeting_Info.DA_Persistence_Salvage_Quest_Secret_Meeting_Info");

    /// <summary><c>DA_Item_Salvage_Quest_SeedPacket</c>.</summary>
    public static SalvageBatchTwentyThreeItemDefinition QuestSeedPacket { get; } = new(
        Name: "Quest_SeedPacket",
        DataAssetPackage: "/Game/Pioneer/Items/Salvage/Quest_SeedPacket/DA_Item_Salvage_Quest_SeedPacket",
        ItemClass: "/Game/Pioneer/Items/Salvage/Quest_SeedPacket/BP_Item_Salvage_Quest_SeedPacket.BP_Item_Salvage_Quest_SeedPacket_C",
        DefaultPickupMesh: "/Game/Pioneer/Items/Salvage/Quest_SeedPacket/SM_SeedSample_01_A.SM_SeedSample_01_A",
        CanDrop: null,
        Weight: null,
        ItemCategory: 14,
        Purpose: 12,
        DevelopmentAvailability: 2,
        MaxStackCount: null,
        DialogueObjectTag: "DialogueBucketParameter.Item.ExperimentalSeedSample",
        DropTags: null,
        StaticLootAvoidGroups: null,
        StaticLootPlacement: null,
        Tags: [
            "Online.Release.Base",
            "Item.Flag.QuestSpecific",
        ],
        InventoryItemTypeTags: [
            "Inventory.ItemType.Misc.Trinket",
        ],
        PickupEffectsPath: "/Game/Pioneer/Effects/DataAssets/Items/DA_Grab_PlasticCandyWrapping.DA_Grab_PlasticCandyWrapping",
        DropEffectsPath: "/Game/Pioneer/Effects/DataAssets/Items/DA_DropItem.DA_DropItem",
        PersistenceDataAssetPath: "/Game/Pioneer/Items/Salvage/Quest_SeedPacket/DA_Persistence_Salvage_Quest_SeedPacket.DA_Persistence_Salvage_Quest_SeedPacket");

    /// <summary><c>DA_Item_Salvage_Quest_SeedVault_Key</c>.</summary>
    public static SalvageBatchTwentyThreeItemDefinition QuestSeedVaultKey { get; } = new(
        Name: "Quest_SeedVault_Key",
        DataAssetPackage: "/Game/Pioneer/Items/Salvage/Quest_SeedVault_Key/DA_Item_Salvage_Quest_SeedVault_Key",
        ItemClass: "/Game/Pioneer/Items/Salvage/Quest_SeedVault_Key/BP_Item_Salvage_Quest_SeedVault_Key.BP_Item_Salvage_Quest_SeedVault_Key_C",
        DefaultPickupMesh: "/Game/Pioneer/Items/Salvage/Quest_SeedVault_Key/SM_SeedVaultKey_01_A.SM_SeedVaultKey_01_A",
        CanDrop: false,
        Weight: 0.5,
        ItemCategory: 14,
        Purpose: 12,
        DevelopmentAvailability: 2,
        MaxStackCount: null,
        DialogueObjectTag: "DialogueBucketParameter.Item.SeedVaultBoxKey",
        DropTags: null,
        StaticLootAvoidGroups: null,
        StaticLootPlacement: null,
        Tags: [
            "Online.Release.1.22",
            "Item.Flag.QuestSpecific",
        ],
        InventoryItemTypeTags: [
            "Inventory.ItemType.Misc.Trinket",
        ],
        PickupEffectsPath: "/Game/Pioneer/Effects/DataAssets/Items/DA_Grab_MetalBatterySmall.DA_Grab_MetalBatterySmall",
        DropEffectsPath: "/Game/Pioneer/Effects/DataAssets/Items/DA_DropItem.DA_DropItem",
        PersistenceDataAssetPath: "/Game/Pioneer/Items/Salvage/Quest_SeedVault_Key/DA_Persistence_Salvage_Quest_SeedVault_Key.DA_Persistence_Salvage_Quest_SeedVault_Key");

    /// <summary><c>DA_Item_Salvage_Quest_TerminalKey</c>.</summary>
    public static SalvageBatchTwentyThreeItemDefinition QuestTerminalKey { get; } = new(
        Name: "Quest_TerminalKey",
        DataAssetPackage: "/Game/Pioneer/Items/Salvage/Quest_TerminalKey/DA_Item_Salvage_Quest_TerminalKey",
        ItemClass: "/Game/Pioneer/Items/Salvage/Quest_TerminalKey/BP_Item_Salvage_Quest_TerminalKey.BP_Item_Salvage_Quest_TerminalKey_C",
        DefaultPickupMesh: "/Game/Pioneer/Items/Salvage/Quest_TerminalKey/SM_TerminalKey_01_A.SM_TerminalKey_01_A",
        CanDrop: false,
        Weight: null,
        ItemCategory: 14,
        Purpose: 12,
        DevelopmentAvailability: 2,
        MaxStackCount: null,
        DialogueObjectTag: "DialogueBucketParameter.Item.FlushingTerminalKey",
        DropTags: null,
        StaticLootAvoidGroups: null,
        StaticLootPlacement: null,
        Tags: [
            "Online.Release.1.1",
            "Item.Flag.QuestSpecific",
        ],
        InventoryItemTypeTags: [
            "Inventory.ItemType.Misc.Trinket",
        ],
        PickupEffectsPath: "/Game/Pioneer/Effects/DataAssets/Items/DA_Grab_PlasticKeyCardHolder.DA_Grab_PlasticKeyCardHolder",
        DropEffectsPath: "/Game/Pioneer/Effects/DataAssets/Items/DA_DropItem.DA_DropItem",
        PersistenceDataAssetPath: "/Game/Pioneer/Items/Salvage/Quest_TerminalKey/DA_Persistence_Salvage_Quest_TerminalKey.DA_Persistence_Salvage_Quest_TerminalKey");

    /// <summary><c>DA_Item_Salvage_Quest_VideoTape</c>.</summary>
    public static SalvageBatchTwentyThreeItemDefinition QuestVideoTape { get; } = new(
        Name: "Quest_VideoTape",
        DataAssetPackage: "/Game/Pioneer/Items/Salvage/Quest_VideoTape/DA_Item_Salvage_Quest_VideoTape",
        ItemClass: "/Game/Pioneer/Items/Salvage/Quest_VideoTape/BP_Item_Salvage_Quest_VideoTape.BP_Item_Salvage_Quest_VideoTape_C",
        DefaultPickupMesh: "/Game/Pioneer/Items/Salvage/Quest_VideoTape/SM_VideoTape_01_A.SM_VideoTape_01_A",
        CanDrop: false,
        Weight: 0.5,
        ItemCategory: 14,
        Purpose: 12,
        DevelopmentAvailability: 2,
        MaxStackCount: null,
        DialogueObjectTag: "DialogueBucketParameter.Item.StackofMovieTapes",
        DropTags: null,
        StaticLootAvoidGroups: null,
        StaticLootPlacement: null,
        Tags: [
            "Online.Release.1.13",
            "Item.Flag.QuestSpecific",
        ],
        InventoryItemTypeTags: [
            "Inventory.ItemType.Misc.Trinket",
        ],
        PickupEffectsPath: "/Game/Pioneer/Effects/DataAssets/Items/DA_Grab_MetalPlasicBox.DA_Grab_MetalPlasicBox",
        DropEffectsPath: "/Game/Pioneer/Effects/DataAssets/Items/DA_DropItem.DA_DropItem",
        PersistenceDataAssetPath: "/Game/Pioneer/Items/Salvage/Quest_VideoTape/DA_Persistence_Salvage_Quest_VideoTape.DA_Persistence_Salvage_Quest_VideoTape");

    /// <summary><c>DA_Item_Salvage_Radio</c>.</summary>
    public static SalvageBatchTwentyThreeItemDefinition Radio { get; } = new(
        Name: "Radio",
        DataAssetPackage: "/Game/Pioneer/Items/Salvage/Radio/DA_Item_Salvage_Radio",
        ItemClass: "/Game/Pioneer/Items/Salvage/Radio/BP_Item_Salvage_Radio.BP_Item_Salvage_Radio_C",
        DefaultPickupMesh: "/Game/Pioneer/Items/Salvage/Radio/SM_Radio_01_A.SM_Radio_01_A",
        CanDrop: null,
        Weight: 2.0,
        ItemCategory: 14,
        Purpose: 12,
        DevelopmentAvailability: 2,
        MaxStackCount: 3,
        DialogueObjectTag: "DialogueBucketParameter.Item.Radio",
        DropTags: [
            "Item.Drop.Type.Salvage.Recyclables",
            "Item.Drop.Category.Area.Commercial",
            "Item.Drop.Category.Area.Residential",
            "Item.Drop.Tier.Mid",
        ],
        StaticLootAvoidGroups: [
            "Item.Drop.Type.Salvage.Recyclables",
        ],
        StaticLootPlacement: [
            new SalvageBatchTwentyThreeLootPlacement(
                SocketTag: "Socket.LootContainer.Residential",
                ExcludeTags: [
                    "Socket.LootContainer.Residential.CupboardKitchen",
                    "Socket.LootContainer.Residential.KitchenBench",
                    "Socket.LootContainer.Residential.Refrigerator_01",
                    "Socket.LootContainer.Residential.Suitcase",
                    "Socket.LootContainer.Residential.Wrh.Desk.DrawerSmall",
                ]),
            new SalvageBatchTwentyThreeLootPlacement(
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
            new SalvageBatchTwentyThreeLootPlacement(
                SocketTag: "Socket.Loot",
                ExcludeTags: [
                    "Socket.Loot.Bus",
                    "Socket.Loot.Car01",
                    "Socket.Loot.Car02",
                    "Socket.Loot.Car03",
                    "Socket.Loot.CartSupplies",
                    "Socket.Loot.Chair",
                    "Socket.Loot.Armchair",
                    "Socket.Loot.CheckoutConveyor",
                    "Socket.Loot.Counter",
                    "Socket.Loot.DeskDisplay",
                    "Socket.Loot.Medical",
                    "Socket.Loot.Nature",
                    "Socket.Loot.Sofa",
                    "Socket.Loot.StorageRack",
                    "Socket.Loot.TrolleyCargo",
                    "Socket.Loot.TrolleyTools",
                    "Socket.Loot.TruckUtility_02",
                    "Socket.Loot.Workstation",
                ]),
            new SalvageBatchTwentyThreeLootPlacement(
                SocketTag: "Socket.LootContainer.Industrial",
                ExcludeTags: [
                    "Socket.LootContainer.Industrial.RsrMachineM01.Door",
                    "Socket.LootContainer.Industrial.Wrh.ToolTrolley",
                ]),
        ],
        Tags: [
            "FE.Actors.RaiderDen.Item.Shelf",
            "Online.Release.Base",
        ],
        InventoryItemTypeTags: [
            "Inventory.ItemType.Misc",
        ],
        PickupEffectsPath: "/Game/Pioneer/Effects/DataAssets/Items/DA_Grab_TechDevice.DA_Grab_TechDevice",
        DropEffectsPath: "/Game/Pioneer/Effects/DataAssets/Items/DA_DropItem.DA_DropItem",
        PersistenceDataAssetPath: "/Game/Pioneer/Items/Salvage/Radio/DA_Persistence_Salvage_Radio.DA_Persistence_Salvage_Radio");

    /// <summary><c>DA_Item_Salvage_RadioBroken_01</c>.</summary>
    public static SalvageBatchTwentyThreeItemDefinition RadioBroken01 { get; } = new(
        Name: "RadioBroken_01",
        DataAssetPackage: "/Game/Pioneer/Items/Salvage/RadioBroken_01/DA_Item_Salvage_RadioBroken_01",
        ItemClass: "/Game/Pioneer/Items/Salvage/RadioBroken_01/BP_Item_Salvage_RadioBroken_01.BP_Item_Salvage_RadioBroken_01_C",
        DefaultPickupMesh: "/Game/Pioneer/Items/Salvage/RadioBroken_01/SM_RadioBroken_01_A.SM_RadioBroken_01_A",
        CanDrop: null,
        Weight: 3.0,
        ItemCategory: 14,
        Purpose: 12,
        DevelopmentAvailability: 2,
        MaxStackCount: 3,
        DialogueObjectTag: "DialogueBucketParameter.Item.BrokenHandheldRadio",
        DropTags: [
            "Item.Drop.Type.Salvage.Recyclables",
            "Item.Drop.Category.Area.Security",
            "Item.Drop.Tier.Mid",
        ],
        StaticLootAvoidGroups: [
            "Item.Drop.Type.Salvage.Recyclables",
        ],
        StaticLootPlacement: [
            new SalvageBatchTwentyThreeLootPlacement(
                SocketTag: "Socket.LootContainer.Industrial.Lockers.Door",
                ExcludeTags: []),
            new SalvageBatchTwentyThreeLootPlacement(
                SocketTag: "Socket.LootContainer.Security",
                ExcludeTags: [
                    "Socket.LootContainer.Security.TruckScannerLeft01",
                    "Socket.LootContainer.Security.TruckScannerRight01",
                ]),
            new SalvageBatchTwentyThreeLootPlacement(
                SocketTag: "Socket.LootContainer.Industrial.Crate",
                ExcludeTags: []),
            new SalvageBatchTwentyThreeLootPlacement(
                SocketTag: "Socket.LootContainer.Generic",
                ExcludeTags: []),
        ],
        Tags: [
            "FE.Actors.RaiderDen.Item.Shelf",
            "ItemSize.Small",
            "Online.Release.Base",
        ],
        InventoryItemTypeTags: [
            "Inventory.ItemType.Misc",
        ],
        PickupEffectsPath: "/Game/Pioneer/Effects/DataAssets/Items/DA_Grab_DronePart_Wasp.DA_Grab_DronePart_Wasp",
        DropEffectsPath: "/Game/Pioneer/Effects/DataAssets/Items/DA_DropItem.DA_DropItem",
        PersistenceDataAssetPath: "/Game/Pioneer/Items/Salvage/RadioBroken_01/DA_Persistence_Salvage_RadioBroken_01.DA_Persistence_Salvage_RadioBroken_01");

    /// <summary><c>DA_Item_Salvage_RadioRelay</c>.</summary>
    public static SalvageBatchTwentyThreeItemDefinition RadioRelay { get; } = new(
        Name: "RadioRelay",
        DataAssetPackage: "/Game/Pioneer/Items/Salvage/RadioRelay/DA_Item_Salvage_RadioRelay",
        ItemClass: "/Game/Pioneer/Items/Salvage/RadioRelay/BP_Item_Salvage_RadioRelay.BP_Item_Salvage_RadioRelay_C",
        DefaultPickupMesh: "/Game/Pioneer/Items/Salvage/RadioRelay/SM_RadioRelay_01_A.SM_RadioRelay_01_A",
        CanDrop: null,
        Weight: 1.5,
        ItemCategory: 14,
        Purpose: 12,
        DevelopmentAvailability: 2,
        MaxStackCount: 3,
        DialogueObjectTag: "DialogueBucketParameter.Item.RadioRelay",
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
            new SalvageBatchTwentyThreeLootPlacement(
                SocketTag: "Socket.Loot",
                ExcludeTags: [
                    "Socket.Loot.Bus",
                    "Socket.Loot.Car01",
                    "Socket.Loot.Car02",
                    "Socket.Loot.Car03",
                    "Socket.Loot.CheckoutConveyor",
                    "Socket.Loot.KitchenModules",
                    "Socket.Loot.Nature",
                    "Socket.Loot.Security",
                ]),
            new SalvageBatchTwentyThreeLootPlacement(
                SocketTag: "Socket.LootContainer.Medical",
                ExcludeTags: []),
            new SalvageBatchTwentyThreeLootPlacement(
                SocketTag: "Socket.LootContainer.Commercial.GvtDesk",
                ExcludeTags: []),
            new SalvageBatchTwentyThreeLootPlacement(
                SocketTag: "Socket.LootContainer.Security",
                ExcludeTags: [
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
        PickupEffectsPath: "/Game/Pioneer/Effects/DataAssets/Items/DA_Grab_TechDevice.DA_Grab_TechDevice",
        DropEffectsPath: "/Game/Pioneer/Effects/DataAssets/Items/DA_DropItem.DA_DropItem",
        PersistenceDataAssetPath: "/Game/Pioneer/Items/Salvage/RadioRelay/DA_Persistence_Salvage_RadioRelay.DA_Persistence_Salvage_RadioRelay");

    /// <summary><c>DA_Item_Salvage_RaiderJournal</c>.</summary>
    public static SalvageBatchTwentyThreeItemDefinition RaiderJournal { get; } = new(
        Name: "RaiderJournal",
        DataAssetPackage: "/Game/Pioneer/Items/Salvage/RaiderJournal/DA_Item_Salvage_RaiderJournal",
        ItemClass: "/Game/Pioneer/Items/Salvage/RaiderJournal/BP_Item_Salvage_RaiderJournal.BP_Item_Salvage_RaiderJournal_C",
        DefaultPickupMesh: "/Game/Pioneer/Items/Salvage/RaiderJournal/SM_RaiderJournal_01_A.SM_RaiderJournal_01_A",
        CanDrop: false,
        Weight: 0.5,
        ItemCategory: 14,
        Purpose: 12,
        DevelopmentAvailability: 2,
        MaxStackCount: 5,
        DialogueObjectTag: "DialogueBucketParameter.Item.RaiderLogbook",
        DropTags: [
            "Item.Drop.Category.Area.Raider",
            "Item.Drop.Type.Salvage.ResearchItems",
        ],
        StaticLootAvoidGroups: null,
        StaticLootPlacement: null,
        Tags: [
            "Online.Release.2.0",
            "Research.ItemType.Study",
        ],
        InventoryItemTypeTags: [
            "Inventory.ItemType.Misc",
        ],
        PickupEffectsPath: "/Game/Pioneer/Effects/DataAssets/Items/DA_Grab_CraftingRecipe.DA_Grab_CraftingRecipe",
        DropEffectsPath: "/Game/Pioneer/Effects/DataAssets/Items/DA_DropItem.DA_DropItem",
        PersistenceDataAssetPath: "/Game/Pioneer/Items/Salvage/RaiderJournal/DA_Persistence_Salvage_RaiderJournal.DA_Persistence_Salvage_RaiderJournal");

    /// <summary><c>DA_Item_Salvage_RaidersRefugeSecurityCode</c>.</summary>
    public static SalvageBatchTwentyThreeItemDefinition RaidersRefugeSecurityCode { get; } = new(
        Name: "RaidersRefugeSecurityCode",
        DataAssetPackage: "/Game/Pioneer/Items/Salvage/RaidersRefugeSecurityCode/DA_Item_Salvage_RaidersRefugeSecurityCode",
        ItemClass: "/Game/Pioneer/Items/Salvage/RaidersRefugeSecurityCode/BP_Item_Salvage_RaidersRefugeSecurityCode.BP_Item_Salvage_RaidersRefugeSecurityCode_C",
        DefaultPickupMesh: "/Game/Pioneer/Items/Shared/SecurityCode_01/SM_SecurityCode_01_A.SM_SecurityCode_01_A",
        CanDrop: null,
        Weight: null,
        ItemCategory: 14,
        Purpose: 12,
        DevelopmentAvailability: 2,
        MaxStackCount: null,
        DialogueObjectTag: "DialogueBucketParameter.Item.RaidersRefugeSecurityCode",
        DropTags: null,
        StaticLootAvoidGroups: null,
        StaticLootPlacement: null,
        Tags: [
            "Online.Release.Base",
        ],
        InventoryItemTypeTags: [
            "Inventory.ItemType.Misc.KeyCode",
        ],
        PickupEffectsPath: "/Game/Pioneer/Effects/DataAssets/Items/DA_Grab_CraftingRecipe.DA_Grab_CraftingRecipe",
        DropEffectsPath: "/Game/Pioneer/Effects/DataAssets/Items/DA_DropItem.DA_DropItem",
        PersistenceDataAssetPath: "/Game/Pioneer/Items/Salvage/RaidersRefugeSecurityCode/DA_Persistence_Salvage_RaidersRefugeSecurityCode.DA_Persistence_Salvage_RaidersRefugeSecurityCode");

    /// <summary>All 10 extracted salvage item definitions in batch 23.</summary>
    public static ImmutableArray<SalvageBatchTwentyThreeItemDefinition> All { get; } = [
        QuestSecretMeetingInfo,
        QuestSeedPacket,
        QuestSeedVaultKey,
        QuestTerminalKey,
        QuestVideoTape,
        Radio,
        RadioBroken01,
        RadioRelay,
        RaiderJournal,
        RaidersRefugeSecurityCode,
    ];
}
