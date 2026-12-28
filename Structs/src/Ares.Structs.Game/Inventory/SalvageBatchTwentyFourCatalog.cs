using System.Collections.Immutable;

namespace Ares.Structs.Game.Inventory;

/// <summary>
/// Verified cooked properties for an extracted salvage <c>ItemDataAsset</c> from
/// <c>next-batch-salvage-24.json</c>. Absent, null, and unresolved fields remain explicitly <c>null</c>.
/// </summary>
/// <param name="Name">Short technical salvage item name (for example <c>RailwayLantern</c>).</param>
/// <param name="DataAssetPackage">Unreal package path of the <c>DA_Item_Salvage_*</c> asset.</param>
/// <param name="ItemClass">Soft class path of <c>ItemClass</c>.</param>
/// <param name="DefaultPickupMesh">Soft object path of <c>DefaultPickupMesh</c>.</param>
/// <param name="Weight">Serialized <c>Weight</c>, or <c>null</c> when absent.</param>
/// <param name="ItemCategory">Serialized <c>ItemCategory</c> enum value.</param>
/// <param name="Purpose">Serialized <c>Purpose</c> enum value.</param>
/// <param name="DevelopmentAvailability">Serialized <c>DevelopmentAvailability</c> enum value.</param>
/// <param name="MaxStackCount">Serialized <c>MaxStackCount</c>, or <c>null</c> when absent.</param>
/// <param name="CanDrop">Serialized <c>CanDrop</c>, or <c>null</c> when absent.</param>
/// <param name="DialogueObjectTag">Serialized <c>DialogueObjectTag.TagName</c>.</param>
/// <param name="InventoryItemTypeTags">Serialized <c>InventoryItemTypeTags</c> gameplay tags.</param>
/// <param name="DropTags">Serialized <c>DropTags</c> gameplay tags.</param>
/// <param name="StaticLootAvoidGroups">Serialized <c>StaticLootAvoidGroups</c> gameplay tags, or <c>null</c> when absent.</param>
/// <param name="StaticLootPlacementSocketTags">Serialized <c>StaticLootPlacement.SocketTag.TagName</c> values in cooked order, or <c>null</c> when absent.</param>
/// <param name="QuestTags">Serialized <c>QuestTags</c> gameplay tags, or <c>null</c> when absent.</param>
/// <param name="Tags">Serialized <c>Tags</c> gameplay tags.</param>
/// <param name="PickupEffectsImport">Raw import index of <c>PickupEffects</c>.</param>
/// <param name="DropEffectsImport">Raw import index of <c>DropEffects</c>.</param>
/// <param name="PersistenceDataAssetImport">Raw import index of <c>PersistenceDataAsset</c>.</param>
/// <param name="PickupEffectsPath">Asset path of <c>PickupEffects</c>, or <c>null</c> when unresolved.</param>
/// <param name="DropEffectsPath">Asset path of <c>DropEffects</c>, or <c>null</c> when unresolved.</param>
/// <param name="PersistenceDataAssetPath">Asset path of <c>PersistenceDataAsset</c>, or <c>null</c> when unresolved.</param>
/// <param name="DataAssetReadComplete">Whether the <c>ItemDataAsset</c> export decoded completely.</param>
/// <param name="TrailingUnverifiedPayload">Explicit placeholder for undecoded fields; always <c>null</c>.</param>
public sealed record SalvageBatchTwentyFourDefinition(
    string Name,
    string DataAssetPackage,
    string ItemClass,
    string DefaultPickupMesh,
    double? Weight,
    int ItemCategory,
    int Purpose,
    int DevelopmentAvailability,
    int? MaxStackCount,
    bool? CanDrop,
    string DialogueObjectTag,
    ImmutableArray<string> InventoryItemTypeTags,
    ImmutableArray<string> DropTags,
    ImmutableArray<string>? StaticLootAvoidGroups,
    ImmutableArray<string>? StaticLootPlacementSocketTags,
    ImmutableArray<string>? QuestTags,
    ImmutableArray<string> Tags,
    int PickupEffectsImport,
    int DropEffectsImport,
    int PersistenceDataAssetImport,
    string? PickupEffectsPath,
    string? DropEffectsPath,
    string? PersistenceDataAssetPath,
    bool DataAssetReadComplete,
    string? TrailingUnverifiedPayload);

/// <summary>
/// Batch 24 extracted salvage item definitions from cooked <c>next-batch-salvage-24.json</c>.
/// Absent, null, and unresolved asset reference paths remain explicitly <c>null</c>.
/// </summary>
public static class SalvageBatchTwentyFourCatalog
{
    private const string RivenTidesHotelKeyMesh =
        "/Game/Pioneer/Items/Shared/RivenTideHotelKey_01/SM_KeyRivenTidesHotel_A.SM_KeyRivenTidesHotel_A";

    private static readonly ImmutableArray<string> s_miscItemTypeTags = ["Inventory.ItemType.Misc"];
    private static readonly ImmutableArray<string> s_trinketItemTypeTags = ["Inventory.ItemType.Misc.Trinket"];
    private static readonly ImmutableArray<string> s_releaseBaseTags = ["Online.Release.Base"];
    private static readonly ImmutableArray<string> s_release126Tags = ["Online.Release.1.26"];

    private static readonly ImmutableArray<string> s_hotelKeyDropTagsRivenTides =
    [
        "Item.Drop.Type.Salvage.Material.UtilityKey",
        "Item.Drop.Rarity.04Epic",
        "Item.Drop.Type.Salvage.Key.RivenTides",
    ];

    private static readonly ImmutableArray<string> s_hotelKeyDropTagsGeneric =
    [
        "Item.Drop.Type.Salvage.Material.UtilityKey",
        "Item.Drop.Type.Salvage.Key",
        "Item.Drop.Rarity.04Epic",
    ];

    private static readonly ImmutableArray<string> s_hotelKeyAvoidGroups =
    [
        "Item.Drop.Type.Salvage.Key",
        "Item.Drop.Type.Consumable",
        "Item.Drop.Type.Equipment",
    ];

    private static readonly ImmutableArray<string> s_hotelKeySocketTags =
    [
        "Socket.LootContainer.Residential",
        "Socket.Loot",
        "Socket.LootContainer.Commercial",
        "Socket.LootContainer.Industrial.Lockers.Door",
        "Socket.LootContainer.Industrial.Crate.TopLid",
        "Socket.LootContainer.Mechanical.Car01.Trunk",
    ];

    private static readonly ImmutableArray<string> s_recyclablesAvoidGroups = ["Item.Drop.Type.Salvage.Recyclables"];

    /// <summary>RailwayLantern — <c>DialogueBucketParameter.Item.RailwayLantern</c>.</summary>
    public static SalvageBatchTwentyFourDefinition RailwayLantern { get; } = new(
        Name: "RailwayLantern",
        DataAssetPackage: "/Game/Pioneer/Items/Salvage/RailwayLantern_01/DA_Item_Salvage_RailwayLantern",
        ItemClass: "/Game/Pioneer/Items/Salvage/RailwayLantern_01/BP_Item_Salvage_RailwayLantern.BP_Item_Salvage_RailwayLantern_C",
        DefaultPickupMesh: "/Game/Pioneer/Items/Salvage/RailwayLantern_01/SM_RailwayLantern_01_A.SM_RailwayLantern_01_A",
        Weight: 0.5,
        ItemCategory: 14,
        Purpose: 12,
        DevelopmentAvailability: 2,
        MaxStackCount: 3,
        CanDrop: null,
        DialogueObjectTag: "DialogueBucketParameter.Item.RailwayLantern",
        InventoryItemTypeTags: s_trinketItemTypeTags,
        DropTags:
        [
            "Item.Drop.Category.Area.Security",
            "Item.Drop.Category.Area.Technological",
            "Item.Drop.Category.Area.Industrial",
            "Item.Drop.Category.Area.Mechanical",
            "Item.Drop.Type.Salvage.Trinket",
            "Item.Drop.Tier.Mid",
        ],
        StaticLootAvoidGroups: null,
        StaticLootPlacementSocketTags:
        [
            "Socket.LootContainer.Industrial",
            "Socket.LootContainer.Commercial",
            "Socket.LootContainer.Residential",
            "Socket.LootContainer.Generic",
            "Socket.Loot",
        ],
        QuestTags: null,
        Tags:
        [
            "Online.Release.2.3",
            "FE.Actors.RaiderDen.Item.Floor",
            "FE.Actors.RaiderDen",
        ],
        PickupEffectsImport: -5,
        DropEffectsImport: -4,
        PersistenceDataAssetImport: -13,
        PickupEffectsPath: null,
        DropEffectsPath: null,
        PersistenceDataAssetPath: null,
        DataAssetReadComplete: true,
        TrailingUnverifiedPayload: null);

    /// <summary>RareAscensionModule — <c>DialogueBucketParameter.Item.AmplificationModuleMKIII</c>.</summary>
    public static SalvageBatchTwentyFourDefinition RareAscensionModule { get; } = new(
        Name: "RareAscensionModule",
        DataAssetPackage: "/Game/Pioneer/Items/Salvage/RareAscensionModule/DA_Item_Salvage_RareAscensionModule",
        ItemClass: "/Game/Pioneer/Items/Salvage/RareAscensionModule/BP_Item_Salvage_RareAscensionModule.BP_Item_Salvage_RareAscensionModule_C",
        DefaultPickupMesh: "/Game/Pioneer/Items/Shared/AscensionModule_01/SM_AscensionModule_03.SM_AscensionModule_03",
        Weight: 0.5,
        ItemCategory: 14,
        Purpose: 12,
        DevelopmentAvailability: 2,
        MaxStackCount: null,
        CanDrop: null,
        DialogueObjectTag: "DialogueBucketParameter.Item.AmplificationModuleMKIII",
        InventoryItemTypeTags: s_miscItemTypeTags,
        DropTags:
        [
            "Item.Drop.Category.Area.Frigate",
            "Item.Drop.Category.Area.Collector",
            "Item.Drop.Type.Salvage.Ascension.Module",
            "Item.Drop.Rarity.03Rare",
        ],
        StaticLootAvoidGroups: null,
        StaticLootPlacementSocketTags: null,
        QuestTags: ["Quest.Groups.Items.AscensionModules"],
        Tags: ["Online.Release.2.0"],
        PickupEffectsImport: -5,
        DropEffectsImport: -4,
        PersistenceDataAssetImport: -13,
        PickupEffectsPath: null,
        DropEffectsPath: null,
        PersistenceDataAssetPath: null,
        DataAssetReadComplete: true,
        TrailingUnverifiedPayload: null);

    /// <summary>RedCoralJewelry_01 — preserves cooked socket tag casing <c>Socket.LootCOntainer.Medical.RsrCartShelf</c>.</summary>
    public static SalvageBatchTwentyFourDefinition RedCoralJewelry01 { get; } = new(
        Name: "RedCoralJewelry_01",
        DataAssetPackage: "/Game/Pioneer/Items/Salvage/RedCoralJewelry_01/DA_Item_Salvage_RedCoralJewelry_01",
        ItemClass: "/Game/Pioneer/Items/Salvage/RedCoralJewelry_01/BP_Item_Salvage_RedCoralJewelry_01.BP_Item_Salvage_RedCoralJewelry_01_C",
        DefaultPickupMesh: "/Game/Pioneer/Items/Salvage/RedCoralJewelry_01/SM_RedCoralJewelry_01_A.SM_RedCoralJewelry_01_A",
        Weight: 0.3,
        ItemCategory: 14,
        Purpose: 12,
        DevelopmentAvailability: 2,
        MaxStackCount: 3,
        CanDrop: null,
        DialogueObjectTag: "DialogueBucketParameter.Item.RedCoralJewelry",
        InventoryItemTypeTags: s_trinketItemTypeTags,
        DropTags:
        [
            "Item.Drop.Tier.High",
            "Item.Drop.Category.Area.Residential",
            "Item.Drop.Category.Area.OldWorld",
            "Item.Drop.Type.Salvage.Trinket.Birdnest",
        ],
        StaticLootAvoidGroups: ["Item.Drop.Type.Salvage.Trinket"],
        StaticLootPlacementSocketTags:
        [
            "Socket.Loot",
            "Socket.LootContainer.Commercial",
            "Socket.LootContainer.Medical",
            "Socket.LootCOntainer.Medical.RsrCartShelf",
            "Socket.LootContainer.Industrial",
            "Socket.LootContainer.Residential",
            "Socket.LootContainer.OldWorld",
        ],
        QuestTags: null,
        Tags:
        [
            "FE.Actors.RaiderDen.Item.Shelf",
            "Online.Release.Base",
        ],
        PickupEffectsImport: -5,
        DropEffectsImport: -4,
        PersistenceDataAssetImport: -13,
        PickupEffectsPath: null,
        DropEffectsPath: null,
        PersistenceDataAssetPath: null,
        DataAssetReadComplete: true,
        TrailingUnverifiedPayload: null);

    /// <summary>RefinedExplosives — <c>DialogueBucketParameter.Item.RefinedExplosives</c>.</summary>
    public static SalvageBatchTwentyFourDefinition RefinedExplosives { get; } = new(
        Name: "RefinedExplosives",
        DataAssetPackage: "/Game/Pioneer/Items/Salvage/RefinedExplosives/DA_Item_Salvage_RefinedExplosives",
        ItemClass: "/Game/Pioneer/Items/Salvage/RefinedExplosives/BP_Item_Salvage_RefinedExplosives.BP_Item_Salvage_RefinedExplosives_C",
        DefaultPickupMesh: "/Game/Pioneer/Items/Salvage/RefinedExplosives/SM_RefinedExplosives_01_A.SM_RefinedExplosives_01_A",
        Weight: 0.3,
        ItemCategory: 14,
        Purpose: 12,
        DevelopmentAvailability: 2,
        MaxStackCount: 5,
        CanDrop: null,
        DialogueObjectTag: "DialogueBucketParameter.Item.RefinedExplosives",
        InventoryItemTypeTags: s_miscItemTypeTags,
        DropTags:
        [
            "Item.Drop.Category.Area.Security",
            "Item.Drop.Type.Salvage.Material.Rare",
            "Item.Drop.Category.Area.Industrial",
        ],
        StaticLootAvoidGroups: null,
        StaticLootPlacementSocketTags:
        [
            "Socket.LootContainer.Security",
            "Socket.LootContainer.Industrial",
        ],
        QuestTags: null,
        Tags: s_releaseBaseTags,
        PickupEffectsImport: -5,
        DropEffectsImport: -4,
        PersistenceDataAssetImport: -13,
        PickupEffectsPath: null,
        DropEffectsPath: null,
        PersistenceDataAssetPath: null,
        DataAssetReadComplete: true,
        TrailingUnverifiedPayload: null);

    /// <summary>RemoteControl — <c>DialogueBucketParameter.Item.RemoteControl</c>.</summary>
    public static SalvageBatchTwentyFourDefinition RemoteControl { get; } = new(
        Name: "RemoteControl",
        DataAssetPackage: "/Game/Pioneer/Items/Salvage/RemoteControl/DA_Item_Salvage_RemoteControl",
        ItemClass: "/Game/Pioneer/Items/Salvage/RemoteControl/BP_Item_Salvage_RemoteControl.BP_Item_Salvage_RemoteControl_C",
        DefaultPickupMesh: "/Game/Pioneer/Items/Salvage/RemoteControl/SM_RemoteControl_01_A.SM_RemoteControl_01_A",
        Weight: 0.8,
        ItemCategory: 14,
        Purpose: 12,
        DevelopmentAvailability: 2,
        MaxStackCount: 3,
        CanDrop: null,
        DialogueObjectTag: "DialogueBucketParameter.Item.RemoteControl",
        InventoryItemTypeTags: s_miscItemTypeTags,
        DropTags:
        [
            "Item.Drop.Type.Salvage.Recyclables",
            "Item.Drop.Category.Area.Residential",
            "Item.Drop.Tier.Low",
        ],
        StaticLootAvoidGroups: s_recyclablesAvoidGroups,
        StaticLootPlacementSocketTags:
        [
            "Socket.LootContainer.Residential",
            "Socket.LootContainer.Commercial",
            "Socket.Loot",
        ],
        QuestTags: null,
        Tags:
        [
            "FE.Actors.RaiderDen.Item.Shelf",
            "ItemSize.Small",
            "Online.Release.Base",
        ],
        PickupEffectsImport: -5,
        DropEffectsImport: -4,
        PersistenceDataAssetImport: -13,
        PickupEffectsPath: null,
        DropEffectsPath: null,
        PersistenceDataAssetPath: null,
        DataAssetReadComplete: true,
        TrailingUnverifiedPayload: null);

    /// <summary>RiotShieldBroken_01 — <c>DialogueBucketParameter.Item.BrokenRiotShield</c>.</summary>
    public static SalvageBatchTwentyFourDefinition RiotShieldBroken01 { get; } = new(
        Name: "RiotShieldBroken_01",
        DataAssetPackage: "/Game/Pioneer/Items/Salvage/RiotShieldBroken_01/DA_Item_Salvage_RiotShieldBroken_01",
        ItemClass: "/Game/Pioneer/Items/Salvage/RiotShieldBroken_01/BP_Item_Salvage_RiotShieldBroken_01.BP_Item_Salvage_RiotShieldBroken_01_C",
        DefaultPickupMesh: "/Game/Pioneer/Items/Salvage/RiotShieldBroken_01/SM_RiotShieldBroken_01.SM_RiotShieldBroken_01",
        Weight: 2.0,
        ItemCategory: 14,
        Purpose: 12,
        DevelopmentAvailability: 2,
        MaxStackCount: 3,
        CanDrop: null,
        DialogueObjectTag: "DialogueBucketParameter.Item.BrokenRiotShield",
        InventoryItemTypeTags: s_miscItemTypeTags,
        DropTags:
        [
            "Item.Drop.Type.Salvage.Recyclables",
            "Item.Drop.Category.Area.Security",
            "Item.Drop.Tier.Low",
        ],
        StaticLootAvoidGroups: s_recyclablesAvoidGroups,
        StaticLootPlacementSocketTags:
        [
            "Socket.LootContainer.Industrial.Lockers.Door",
            "Socket.LootContainer.Security",
        ],
        QuestTags: null,
        Tags:
        [
            "FE.Actors.RaiderDen.Item.Floor",
            "Online.Release.Base",
        ],
        PickupEffectsImport: -5,
        DropEffectsImport: -4,
        PersistenceDataAssetImport: -13,
        PickupEffectsPath: null,
        DropEffectsPath: null,
        PersistenceDataAssetPath: null,
        DataAssetReadComplete: true,
        TrailingUnverifiedPayload: null);

    /// <summary>RivenTidesHotelKey1 — <c>HotelKey.102</c> (<c>Weight</c> absent / <c>null</c>).</summary>
    public static SalvageBatchTwentyFourDefinition RivenTidesHotelKey1 { get; } = new(
        Name: "RivenTidesHotelKey1",
        DataAssetPackage: "/Game/Pioneer/Items/Salvage/RivenTidesHotelKey1/DA_Item_Salvage_RivenTidesHotelKey1",
        ItemClass: "/Game/Pioneer/Items/Salvage/RivenTidesHotelKey1/BP_Item_Salvage_RivenTidesHotelKey1.BP_Item_Salvage_RivenTidesHotelKey1_C",
        DefaultPickupMesh: RivenTidesHotelKeyMesh,
        Weight: null,
        ItemCategory: 14,
        Purpose: 12,
        DevelopmentAvailability: 2,
        MaxStackCount: null,
        CanDrop: null,
        DialogueObjectTag: "DialogueBucketParameter.Item.HotelKey.102",
        InventoryItemTypeTags: s_miscItemTypeTags,
        DropTags: s_hotelKeyDropTagsRivenTides,
        StaticLootAvoidGroups: s_hotelKeyAvoidGroups,
        StaticLootPlacementSocketTags: s_hotelKeySocketTags,
        QuestTags: null,
        Tags: s_release126Tags,
        PickupEffectsImport: -5,
        DropEffectsImport: -4,
        PersistenceDataAssetImport: -13,
        PickupEffectsPath: null,
        DropEffectsPath: null,
        PersistenceDataAssetPath: null,
        DataAssetReadComplete: true,
        TrailingUnverifiedPayload: null);

    /// <summary>RivenTidesHotelKey2 — <c>HotelKey.107</c> (<c>CanDrop=false</c>, generic <c>Salvage.Key</c> drop tag).</summary>
    public static SalvageBatchTwentyFourDefinition RivenTidesHotelKey2 { get; } = new(
        Name: "RivenTidesHotelKey2",
        DataAssetPackage: "/Game/Pioneer/Items/Salvage/RivenTidesHotelKey2/DA_Item_Salvage_RivenTidesHotelKey2",
        ItemClass: "/Game/Pioneer/Items/Salvage/RivenTidesHotelKey2/BP_Item_Salvage_RivenTidesHotelKey2.BP_Item_Salvage_RivenTidesHotelKey2_C",
        DefaultPickupMesh: RivenTidesHotelKeyMesh,
        Weight: 0.5,
        ItemCategory: 14,
        Purpose: 12,
        DevelopmentAvailability: 2,
        MaxStackCount: null,
        CanDrop: false,
        DialogueObjectTag: "DialogueBucketParameter.Item.HotelKey.107",
        InventoryItemTypeTags: s_miscItemTypeTags,
        DropTags: s_hotelKeyDropTagsGeneric,
        StaticLootAvoidGroups: s_hotelKeyAvoidGroups,
        StaticLootPlacementSocketTags: s_hotelKeySocketTags,
        QuestTags: null,
        Tags: s_release126Tags,
        PickupEffectsImport: -5,
        DropEffectsImport: -4,
        PersistenceDataAssetImport: -13,
        PickupEffectsPath: null,
        DropEffectsPath: null,
        PersistenceDataAssetPath: null,
        DataAssetReadComplete: true,
        TrailingUnverifiedPayload: null);

    /// <summary>RivenTidesHotelKey3 — <c>HotelKey.113</c>.</summary>
    public static SalvageBatchTwentyFourDefinition RivenTidesHotelKey3 { get; } = new(
        Name: "RivenTidesHotelKey3",
        DataAssetPackage: "/Game/Pioneer/Items/Salvage/RivenTidesHotelKey3/DA_Item_Salvage_RivenTidesHotelKey3",
        ItemClass: "/Game/Pioneer/Items/Salvage/RivenTidesHotelKey3/BP_Item_Salvage_RivenTidesHotelKey3.BP_Item_Salvage_RivenTidesHotelKey3_C",
        DefaultPickupMesh: RivenTidesHotelKeyMesh,
        Weight: 0.5,
        ItemCategory: 14,
        Purpose: 12,
        DevelopmentAvailability: 2,
        MaxStackCount: null,
        CanDrop: null,
        DialogueObjectTag: "DialogueBucketParameter.Item.HotelKey.113",
        InventoryItemTypeTags: s_miscItemTypeTags,
        DropTags: s_hotelKeyDropTagsRivenTides,
        StaticLootAvoidGroups: s_hotelKeyAvoidGroups,
        StaticLootPlacementSocketTags: s_hotelKeySocketTags,
        QuestTags: null,
        Tags: s_release126Tags,
        PickupEffectsImport: -5,
        DropEffectsImport: -4,
        PersistenceDataAssetImport: -13,
        PickupEffectsPath: null,
        DropEffectsPath: null,
        PersistenceDataAssetPath: null,
        DataAssetReadComplete: true,
        TrailingUnverifiedPayload: null);

    /// <summary>RivenTidesHotelKey4 — <c>HotelKey.205</c>.</summary>
    public static SalvageBatchTwentyFourDefinition RivenTidesHotelKey4 { get; } = new(
        Name: "RivenTidesHotelKey4",
        DataAssetPackage: "/Game/Pioneer/Items/Salvage/RivenTidesHotelKey4/DA_Item_Salvage_RivenTidesHotelKey4",
        ItemClass: "/Game/Pioneer/Items/Salvage/RivenTidesHotelKey4/BP_Item_Salvage_RivenTidesHotelKey4.BP_Item_Salvage_RivenTidesHotelKey4_C",
        DefaultPickupMesh: RivenTidesHotelKeyMesh,
        Weight: 0.5,
        ItemCategory: 14,
        Purpose: 12,
        DevelopmentAvailability: 2,
        MaxStackCount: null,
        CanDrop: null,
        DialogueObjectTag: "DialogueBucketParameter.Item.HotelKey.205",
        InventoryItemTypeTags: s_miscItemTypeTags,
        DropTags: s_hotelKeyDropTagsRivenTides,
        StaticLootAvoidGroups: s_hotelKeyAvoidGroups,
        StaticLootPlacementSocketTags: s_hotelKeySocketTags,
        QuestTags: null,
        Tags: s_release126Tags,
        PickupEffectsImport: -5,
        DropEffectsImport: -4,
        PersistenceDataAssetImport: -13,
        PickupEffectsPath: null,
        DropEffectsPath: null,
        PersistenceDataAssetPath: null,
        DataAssetReadComplete: true,
        TrailingUnverifiedPayload: null);

    /// <summary>All ten verified salvage item definitions from batch 24.</summary>
    public static ImmutableArray<SalvageBatchTwentyFourDefinition> All { get; } =
    [
        RailwayLantern,
        RareAscensionModule,
        RedCoralJewelry01,
        RefinedExplosives,
        RemoteControl,
        RiotShieldBroken01,
        RivenTidesHotelKey1,
        RivenTidesHotelKey2,
        RivenTidesHotelKey3,
        RivenTidesHotelKey4,
    ];
}
