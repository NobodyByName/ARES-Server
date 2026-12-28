using System.Collections.Immutable;

namespace Ares.Structs.Game.Inventory;

/// <summary>
/// Verified cooked properties for a batch-26 extracted salvage item (<c>DA_Item_Salvage_*</c>).
/// Absent, null, and unresolved asset reference fields remain explicitly <see langword="null"/>.
/// </summary>
public sealed record SalvageBatchTwentySixEntry(
    string AssetKey,
    string DataAssetPath,
    string ItemClass,
    string? ItemActorClass,
    string DefaultPickupMesh,
    string? MaterialOverridePath,
    string DialogueObjectTag,
    double? Weight,
    int? MaxStackCount,
    bool? CanDrop,
    int ItemCategory,
    int Purpose,
    int DevelopmentAvailability,
    ImmutableArray<string> DropTags,
    ImmutableArray<string> Tags,
    ImmutableArray<string> InventoryItemTypeTags,
    ImmutableArray<string>? StaticLootAvoidGroups,
    int PickupEffectsImport,
    int DropEffectsImport,
    int PersistenceDataAssetImport,
    string? PickupEffectsPath,
    string? DropEffectsPath,
    string? PersistenceDataAssetPath,
    string? TrailingUnverifiedPayload);

/// <summary>
/// Batch 26 catalog of ten verified <c>DA_Item_Salvage_*</c> definitions extracted from cooked
/// <c>next-batch-salvage-26.json</c>. Absent or unresolved fields remain explicitly <see langword="null"/>.
/// </summary>
public static class SalvageBatchTwentySixCatalog
{
    private const string SharedHotelKeyMesh =
        "/Game/Pioneer/Items/Shared/RivenTideHotelKey_01/SM_KeyRivenTidesHotel_A.SM_KeyRivenTidesHotel_A";

    private const string SharedKeycardMesh =
        "/Game/Pioneer/Items/Shared/RivenTidesKeycard_01/SM_RivenTidesKeycard_01_A.SM_RivenTidesKeycard_01_A";

    private static readonly ImmutableArray<string> s_hotelKeyDropTags =
    [
        "Item.Drop.Type.Salvage.Material.UtilityKey",
        "Item.Drop.Type.Salvage.Key",
        "Item.Drop.Rarity.04Epic",
    ];

    private static readonly ImmutableArray<string> s_uncommonRivenTidesKeyDropTags =
    [
        "Item.Drop.Type.Salvage.Material.UtilityKey",
        "Item.Drop.Rarity.02Uncommon",
        "Item.Drop.Type.Salvage.Key.RivenTides",
    ];

    private static readonly ImmutableArray<string> s_epicRivenTidesKeyDropTags =
    [
        "Item.Drop.Type.Salvage.Material.UtilityKey",
        "Item.Drop.Rarity.04Epic",
        "Item.Drop.Type.Salvage.Key.RivenTides",
    ];

    private static readonly ImmutableArray<string> s_keyAvoidGroups =
    [
        "Item.Drop.Type.Salvage.Key",
        "Item.Drop.Type.Consumable",
        "Item.Drop.Type.Equipment",
    ];

    private static readonly ImmutableArray<string> s_release126Tags = ["Online.Release.1.26"];
    private static readonly ImmutableArray<string> s_releaseBaseTags = ["Online.Release.Base"];
    private static readonly ImmutableArray<string> s_miscTypeTags = ["Inventory.ItemType.Misc"];

    /// <summary>Riven Tides Hotel Key 208 (<c>RivenTidesHotelKey5</c>).</summary>
    public static SalvageBatchTwentySixEntry RivenTidesHotelKey5 { get; } = new(
        AssetKey: "RivenTidesHotelKey5",
        DataAssetPath: "/Game/Pioneer/Items/Salvage/RivenTidesHotelKey5/DA_Item_Salvage_RivenTidesHotelKey5",
        ItemClass: "/Game/Pioneer/Items/Salvage/RivenTidesHotelKey5/BP_Item_Salvage_RivenTidesHotelKey5.BP_Item_Salvage_RivenTidesHotelKey5_C",
        ItemActorClass: null,
        DefaultPickupMesh: SharedHotelKeyMesh,
        MaterialOverridePath: null,
        DialogueObjectTag: "DialogueBucketParameter.Item.HotelKey.208",
        Weight: 0.5,
        MaxStackCount: null,
        CanDrop: false,
        ItemCategory: 14,
        Purpose: 12,
        DevelopmentAvailability: 2,
        DropTags: s_hotelKeyDropTags,
        Tags: s_release126Tags,
        InventoryItemTypeTags: s_miscTypeTags,
        StaticLootAvoidGroups: s_keyAvoidGroups,
        PickupEffectsImport: -5,
        DropEffectsImport: -4,
        PersistenceDataAssetImport: -13,
        PickupEffectsPath: null,
        DropEffectsPath: null,
        PersistenceDataAssetPath: null,
        TrailingUnverifiedPayload: null);

    /// <summary>Riven Tides Hotel Key 311 (<c>RivenTidesHotelKey6</c>).</summary>
    public static SalvageBatchTwentySixEntry RivenTidesHotelKey6 { get; } = new(
        AssetKey: "RivenTidesHotelKey6",
        DataAssetPath: "/Game/Pioneer/Items/Salvage/RivenTidesHotelKey6/DA_Item_Salvage_RivenTidesHotelKey6",
        ItemClass: "/Game/Pioneer/Items/Salvage/RivenTidesHotelKey6/BP_Item_Salvage_RivenTidesHotelKey6.BP_Item_Salvage_RivenTidesHotelKey6_C",
        ItemActorClass: null,
        DefaultPickupMesh: SharedHotelKeyMesh,
        MaterialOverridePath: null,
        DialogueObjectTag: "DialogueBucketParameter.Item.HotelKey.311",
        Weight: 0.5,
        MaxStackCount: null,
        CanDrop: false,
        ItemCategory: 14,
        Purpose: 12,
        DevelopmentAvailability: 2,
        DropTags: s_hotelKeyDropTags,
        Tags: s_release126Tags,
        InventoryItemTypeTags: s_miscTypeTags,
        StaticLootAvoidGroups: s_keyAvoidGroups,
        PickupEffectsImport: -5,
        DropEffectsImport: -4,
        PersistenceDataAssetImport: -13,
        PickupEffectsPath: null,
        DropEffectsPath: null,
        PersistenceDataAssetPath: null,
        TrailingUnverifiedPayload: null);

    /// <summary>Riven Tides Hotel Key 404 (<c>RivenTidesHotelKey7</c>).</summary>
    public static SalvageBatchTwentySixEntry RivenTidesHotelKey7 { get; } = new(
        AssetKey: "RivenTidesHotelKey7",
        DataAssetPath: "/Game/Pioneer/Items/Salvage/RivenTidesHotelKey7/DA_Item_Salvage_RivenTidesHotelKey7",
        ItemClass: "/Game/Pioneer/Items/Salvage/RivenTidesHotelKey7/BP_Item_Salvage_RivenTidesHotelKey7.BP_Item_Salvage_RivenTidesHotelKey7_C",
        ItemActorClass: null,
        DefaultPickupMesh: SharedHotelKeyMesh,
        MaterialOverridePath: null,
        DialogueObjectTag: "DialogueBucketParameter.Item.HotelKey.404",
        Weight: 0.5,
        MaxStackCount: null,
        CanDrop: false,
        ItemCategory: 14,
        Purpose: 12,
        DevelopmentAvailability: 2,
        DropTags: s_hotelKeyDropTags,
        Tags: s_release126Tags,
        InventoryItemTypeTags: s_miscTypeTags,
        StaticLootAvoidGroups: s_keyAvoidGroups,
        PickupEffectsImport: -5,
        DropEffectsImport: -4,
        PersistenceDataAssetImport: -13,
        PickupEffectsPath: null,
        DropEffectsPath: null,
        PersistenceDataAssetPath: null,
        TrailingUnverifiedPayload: null);

    /// <summary>Riven Tides Crane House Keycard (<c>RivenTidesCraneHouseKey</c>).</summary>
    public static SalvageBatchTwentySixEntry RivenTidesCraneHouseKey { get; } = new(
        AssetKey: "RivenTidesCraneHouseKey",
        DataAssetPath: "/Game/Pioneer/Items/Salvage/RivenTides_CraneHouseKey/DA_Item_Salvage_RivenTidesCraneHouseKey",
        ItemClass: "/Game/Pioneer/Items/Salvage/RivenTides_CraneHouseKey/BP_Item_Salvage_RivenTidesCraneHouseKey.BP_Item_Salvage_RivenTidesCraneHouseKey_C",
        ItemActorClass: null,
        DefaultPickupMesh: SharedKeycardMesh,
        MaterialOverridePath: "/Game/Pioneer/Items/Shared/RivenTidesKeycard_01/MI_RivenTidesKeycard_01_A.MI_RivenTidesKeycard_01_A",
        DialogueObjectTag: "DialogueBucketParameter.Item.RivenTidesCraneHouseKeycard",
        Weight: null,
        MaxStackCount: null,
        CanDrop: null,
        ItemCategory: 14,
        Purpose: 12,
        DevelopmentAvailability: 2,
        DropTags: s_uncommonRivenTidesKeyDropTags,
        Tags: s_release126Tags,
        InventoryItemTypeTags: s_miscTypeTags,
        StaticLootAvoidGroups: s_keyAvoidGroups,
        PickupEffectsImport: -5,
        DropEffectsImport: -4,
        PersistenceDataAssetImport: -13,
        PickupEffectsPath: null,
        DropEffectsPath: null,
        PersistenceDataAssetPath: null,
        TrailingUnverifiedPayload: null);

    /// <summary>Riven Tides Classified Records Keycard (<c>RivenTidesWaveBreakerKey1</c>).</summary>
    public static SalvageBatchTwentySixEntry RivenTidesWaveBreakerKey1 { get; } = new(
        AssetKey: "RivenTidesWaveBreakerKey1",
        DataAssetPath: "/Game/Pioneer/Items/Salvage/RivenTides_WaveBreakerKey1/DA_Item_Salvage_RivenTidesWaveBreakerKey1",
        ItemClass: "/Game/Pioneer/Items/Salvage/RivenTides_WaveBreakerKey1/BP_Item_Salvage_RivenTidesWaveBreakerKey1.BP_Item_Salvage_RivenTidesWaveBreakerKey1_C",
        ItemActorClass: null,
        DefaultPickupMesh: SharedKeycardMesh,
        MaterialOverridePath: "/Game/Pioneer/Items/Shared/RivenTidesKeycard_01/MI_RivenTidesKeycard_01_B.MI_RivenTidesKeycard_01_B",
        DialogueObjectTag: "DialogueBucketParameter.Item.RivenTidesClassifiedRecordsKeycard",
        Weight: null,
        MaxStackCount: null,
        CanDrop: null,
        ItemCategory: 14,
        Purpose: 12,
        DevelopmentAvailability: 2,
        DropTags: s_uncommonRivenTidesKeyDropTags,
        Tags: s_release126Tags,
        InventoryItemTypeTags: s_miscTypeTags,
        StaticLootAvoidGroups: s_keyAvoidGroups,
        PickupEffectsImport: -5,
        DropEffectsImport: -4,
        PersistenceDataAssetImport: -13,
        PickupEffectsPath: null,
        DropEffectsPath: null,
        PersistenceDataAssetPath: null,
        TrailingUnverifiedPayload: null);

    /// <summary>Riven Tides Secure Storage Keycard (<c>RivenTidesWaveBreakerKey2</c>).</summary>
    public static SalvageBatchTwentySixEntry RivenTidesWaveBreakerKey2 { get; } = new(
        AssetKey: "RivenTidesWaveBreakerKey2",
        DataAssetPath: "/Game/Pioneer/Items/Salvage/RivenTides_WaveBreakerKey2/DA_Item_Salvage_RivenTidesWaveBreakerKey2",
        ItemClass: "/Game/Pioneer/Items/Salvage/RivenTides_WaveBreakerKey2/BP_Item_Salvage_RivenTidesWaveBreakerKey2.BP_Item_Salvage_RivenTidesWaveBreakerKey2_C",
        ItemActorClass: null,
        DefaultPickupMesh: SharedKeycardMesh,
        MaterialOverridePath: "/Game/Pioneer/Items/Shared/RivenTidesKeycard_01/MI_RivenTidesKeycard_01_C.MI_RivenTidesKeycard_01_C",
        DialogueObjectTag: "DialogueBucketParameter.Item.RivenTidesSecureStorageKeycard",
        Weight: null,
        MaxStackCount: null,
        CanDrop: null,
        ItemCategory: 14,
        Purpose: 12,
        DevelopmentAvailability: 2,
        DropTags: s_epicRivenTidesKeyDropTags,
        Tags: s_release126Tags,
        InventoryItemTypeTags: s_miscTypeTags,
        StaticLootAvoidGroups: s_keyAvoidGroups,
        PickupEffectsImport: -5,
        DropEffectsImport: -4,
        PersistenceDataAssetImport: -13,
        PickupEffectsPath: null,
        DropEffectsPath: null,
        PersistenceDataAssetPath: null,
        TrailingUnverifiedPayload: null);

    /// <summary>Rock Salt (<c>RockSalt_01</c>).</summary>
    public static SalvageBatchTwentySixEntry RockSalt01 { get; } = new(
        AssetKey: "RockSalt_01",
        DataAssetPath: "/Game/Pioneer/Items/Salvage/RockSalt_01/DA_Item_Salvage_RockSalt_01",
        ItemClass: "/Game/Pioneer/Items/Salvage/RockSalt_01/BP_Item_Salvage_RockSalt_01.BP_Item_Salvage_RockSalt_01_C",
        ItemActorClass: null,
        DefaultPickupMesh: "/Game/Pioneer/Items/Salvage/RockSalt_01/SM_RockSalt_01_A.SM_RockSalt_01_A",
        MaterialOverridePath: null,
        DialogueObjectTag: "DialogueBucketParameter.Item.RockSalt",
        Weight: 0.3,
        MaxStackCount: 5,
        CanDrop: null,
        ItemCategory: 14,
        Purpose: 12,
        DevelopmentAvailability: 2,
        DropTags:
        [
            "Item.Drop.Type.Salvage.Trinket",
            "Item.Drop.Tier.Low",
            "Item.Drop.Category.Area.Residential",
        ],
        Tags:
        [
            "Online.Release.2.3",
            "FE.Actors.RaiderDen.Item.Floor",
            "FE.Actors.RaiderDen",
        ],
        InventoryItemTypeTags: ["Inventory.ItemType.Misc.Trinket"],
        StaticLootAvoidGroups: null,
        PickupEffectsImport: -5,
        DropEffectsImport: -4,
        PersistenceDataAssetImport: -13,
        PickupEffectsPath: null,
        DropEffectsPath: null,
        PersistenceDataAssetPath: null,
        TrailingUnverifiedPayload: null);

    /// <summary>Rocket Thruster (<c>RocketThruster</c>).</summary>
    public static SalvageBatchTwentySixEntry RocketThruster { get; } = new(
        AssetKey: "RocketThruster",
        DataAssetPath: "/Game/Pioneer/Items/Salvage/RocketThruster/DA_Item_Salvage_RocketThruster",
        ItemClass: "/Game/Pioneer/Items/Salvage/RocketThruster/BP_Item_Salvage_RocketThruster.BP_Item_Salvage_RocketThruster_C",
        ItemActorClass: null,
        DefaultPickupMesh: "/Game/Pioneer/Items/Salvage/RocketThruster/SM_RocketThruster_01_A.SM_RocketThruster_01_A",
        MaterialOverridePath: null,
        DialogueObjectTag: "DialogueBucketParameter.Item.RocketThruster",
        Weight: 3.0,
        MaxStackCount: 3,
        CanDrop: null,
        ItemCategory: 14,
        Purpose: 12,
        DevelopmentAvailability: 2,
        DropTags:
        [
            "Item.Drop.Type.Salvage.Recyclables",
            "Item.Drop.Category.Area.Exodus",
            "Item.Drop.Tier.Mid",
        ],
        Tags: s_releaseBaseTags,
        InventoryItemTypeTags: s_miscTypeTags,
        StaticLootAvoidGroups:
        [
            "Item.Drop.Type.Salvage.Recyclables",
            "Item.Drop.Category.Area.Exodus",
        ],
        PickupEffectsImport: -5,
        DropEffectsImport: -4,
        PersistenceDataAssetImport: -13,
        PickupEffectsPath: null,
        DropEffectsPath: null,
        PersistenceDataAssetPath: null,
        TrailingUnverifiedPayload: null);

    /// <summary>Rollbot Part (<c>Rollbot_Part</c>).</summary>
    public static SalvageBatchTwentySixEntry RollbotPart { get; } = new(
        AssetKey: "Rollbot_Part",
        DataAssetPath: "/Game/Pioneer/Items/Salvage/Rollbot_Part/DA_Item_Salvage_Rollbot_Part",
        ItemClass: "/Game/Pioneer/Items/Salvage/Rollbot_Part/BP_Item_Salvage_Rollbot_Part.BP_Item_Salvage_Rollbot_Part_C",
        ItemActorClass: null,
        DefaultPickupMesh: "/Game/Pioneer/Items/Salvage/Rollbot_Part/SM_RollBotPart_01_A.SM_RollBotPart_01_A",
        MaterialOverridePath: null,
        DialogueObjectTag: "DialogueBucketParameter.Item.RollbotPart",
        Weight: 1.0,
        MaxStackCount: 3,
        CanDrop: null,
        ItemCategory: 14,
        Purpose: 12,
        DevelopmentAvailability: 2,
        DropTags:
        [
            "Item.Drop.Enemy.Rollbot",
            "Item.Drop.Category.Area.ARC",
            "Item.Drop.Tier.High",
        ],
        Tags: s_releaseBaseTags,
        InventoryItemTypeTags: s_miscTypeTags,
        StaticLootAvoidGroups: null,
        PickupEffectsImport: -5,
        DropEffectsImport: -4,
        PersistenceDataAssetImport: -13,
        PickupEffectsPath: null,
        DropEffectsPath: null,
        PersistenceDataAssetPath: null,
        TrailingUnverifiedPayload: null);

    /// <summary>Roots (<c>Roots</c>).</summary>
    public static SalvageBatchTwentySixEntry Roots { get; } = new(
        AssetKey: "Roots",
        DataAssetPath: "/Game/Pioneer/Items/Salvage/Roots/DA_Item_Salvage_Roots",
        ItemClass: "/Game/Pioneer/Items/Salvage/Roots/BP_Item_Salvage_Roots.BP_Item_Salvage_Roots_C",
        ItemActorClass: null,
        DefaultPickupMesh: "/Game/Pioneer/Items/Salvage/Roots/SM_Roots_01_A.SM_Roots_01_A",
        MaterialOverridePath: null,
        DialogueObjectTag: "DialogueBucketParameter.Item.Roots",
        Weight: 0.2,
        MaxStackCount: 10,
        CanDrop: null,
        ItemCategory: 14,
        Purpose: 12,
        DevelopmentAvailability: 2,
        DropTags:
        [
            "Item.Drop.Category.Area.Nature",
            "Item.Drop.Type.Salvage.Trinket",
            "Item.Drop.Tier.Low",
        ],
        Tags:
        [
            "FE.Actors.RaiderDen.Item.Shelf",
            "Online.Release.Base",
        ],
        InventoryItemTypeTags: s_miscTypeTags,
        StaticLootAvoidGroups: null,
        PickupEffectsImport: -5,
        DropEffectsImport: -4,
        PersistenceDataAssetImport: -13,
        PickupEffectsPath: null,
        DropEffectsPath: null,
        PersistenceDataAssetPath: null,
        TrailingUnverifiedPayload: null);

    /// <summary>All ten extracted salvage items in batch 26.</summary>
    public static ImmutableArray<SalvageBatchTwentySixEntry> All { get; } =
    [
        RivenTidesHotelKey5,
        RivenTidesHotelKey6,
        RivenTidesHotelKey7,
        RivenTidesCraneHouseKey,
        RivenTidesWaveBreakerKey1,
        RivenTidesWaveBreakerKey2,
        RockSalt01,
        RocketThruster,
        RollbotPart,
        Roots,
    ];
}
