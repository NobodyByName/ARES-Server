using System.Collections.Immutable;

namespace Ares.Structs.Game.Inventory;

/// <summary>Verified cooked properties for a <c>DA_Persistence_Unlock_Craft*</c> asset in online items batch 27.</summary>
public sealed record OnlineItemBatch27PersistenceDefinition(
    string Name,
    string DataAssetPackage,
    string IdentifierTag,
    int AssetId);

/// <summary>Verified cooked properties for a <c>DA_OI_Unlock_Craft*</c> asset in online items batch 27.</summary>
public sealed record OnlineItemBatch27ObjectDefinition(
    string Name,
    string DataAssetPackage,
    int DevelopmentAvailability,
    ImmutableArray<string> Tags,
    string? PersistenceDataAssetPath);

/// <summary>
/// Verified cooked properties for a nested <c>UIUnlockMetaDataItem_0</c> export inside a
/// <c>DA_UIMetaData_Unlock_Craft*</c> package in online items batch 27. Undecoded outer
/// exports, unresolved import references, and empty localized source strings remain explicitly <c>null</c>.
/// </summary>
public sealed record OnlineItemBatch27MetaDataDefinition(
    string Name,
    string DataAssetPackage,
    string UnlockDescriptionNamespace,
    string UnlockDescriptionKey,
    string? UnlockDescriptionSource,
    string? PersistenceDataAssetPath,
    string? OuterMetaDataProperties);

/// <summary>
/// Online item craft recipe unlock definitions (batch 27, 25 packages / 34 exports) extracted from
/// cooked Arc Raiders 2.3.0 (UE 5.7.4, CL1438640) assets under <c>/Game/Pioneer/Online/Items/Unlocks/</c>.
/// Undecoded, absent, unresolved, or empty fields remain explicitly <c>null</c>.
/// </summary>
public static class OnlineItemsBatch27Catalog
{
    /// <summary><c>DA_UIMetaData_Unlock_CraftSurgeCoil</c>.</summary>
    public static OnlineItemBatch27MetaDataDefinition UiCraftSurgeCoil { get; } = new(
        Name: "DA_UIMetaData_Unlock_CraftSurgeCoil",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Unlocks/CraftSurgeCoil/DA_UIMetaData_Unlock_CraftSurgeCoil",
        UnlockDescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_Inventory.ST_Inventory",
        UnlockDescriptionKey: "ID_INVENTORY_MISSING_RECIPE",
        UnlockDescriptionSource: null,
        PersistenceDataAssetPath: null,
        OuterMetaDataProperties: null);

    /// <summary><c>DA_Persistence_Unlock_CraftSurgeCoil</c>.</summary>
    public static OnlineItemBatch27PersistenceDefinition PersistenceCraftSurgeCoil { get; } = new(
        Name: "DA_Persistence_Unlock_CraftSurgeCoil",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Unlocks/CraftSurgeCoil/DA_Persistence_Unlock_CraftSurgeCoil",
        IdentifierTag: "Online.Item.Unlock.CraftSurgeCoil",
        AssetId: 627013108);

    /// <summary><c>DA_OI_Unlock_CraftSurgeCoil</c>.</summary>
    public static OnlineItemBatch27ObjectDefinition OiCraftSurgeCoil { get; } = new(
        Name: "DA_OI_Unlock_CraftSurgeCoil",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Unlocks/CraftSurgeCoil/DA_OI_Unlock_CraftSurgeCoil",
        DevelopmentAvailability: 2,
        Tags: [
            "Item.Flag.Unlock",
            "Item.Flag.Persistent",
            "Online.Release.1.22",
        ],
        PersistenceDataAssetPath: null);

    /// <summary><c>DA_UIMetaData_Unlock_CraftSterilizedBandage</c>.</summary>
    public static OnlineItemBatch27MetaDataDefinition UiCraftSterilizedBandage { get; } = new(
        Name: "DA_UIMetaData_Unlock_CraftSterilizedBandage",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Unlocks/CraftSterilizedBandage/DA_UIMetaData_Unlock_CraftSterilizedBandage",
        UnlockDescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_Inventory.ST_Inventory",
        UnlockDescriptionKey: "ID_INVENTORY_MISSING_RECIPE",
        UnlockDescriptionSource: null,
        PersistenceDataAssetPath: null,
        OuterMetaDataProperties: null);

    /// <summary><c>DA_Persistence_Unlock_CraftSterilizedBandage</c>.</summary>
    public static OnlineItemBatch27PersistenceDefinition PersistenceCraftSterilizedBandage { get; } = new(
        Name: "DA_Persistence_Unlock_CraftSterilizedBandage",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Unlocks/CraftSterilizedBandage/DA_Persistence_Unlock_CraftSterilizedBandage",
        IdentifierTag: "Online.Item.Unlock.CraftSterilizedBandage",
        AssetId: 645449183);

    /// <summary><c>DA_OI_Unlock_CraftSterilizedBandage</c>.</summary>
    public static OnlineItemBatch27ObjectDefinition OiCraftSterilizedBandage { get; } = new(
        Name: "DA_OI_Unlock_CraftSterilizedBandage",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Unlocks/CraftSterilizedBandage/DA_OI_Unlock_CraftSterilizedBandage",
        DevelopmentAvailability: 2,
        Tags: [
            "Item.Flag.Unlock",
            "Item.Flag.Persistent",
            "Online.Release.Base",
        ],
        PersistenceDataAssetPath: null);

    /// <summary><c>DA_UIMetaData_Unlock_CraftStableStockIII</c>.</summary>
    public static OnlineItemBatch27MetaDataDefinition UiCraftStableStockIII { get; } = new(
        Name: "DA_UIMetaData_Unlock_CraftStableStockIII",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Unlocks/CraftStableStockIII/DA_UIMetaData_Unlock_CraftStableStockIII",
        UnlockDescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_Inventory.ST_Inventory",
        UnlockDescriptionKey: "ID_INVENTORY_MISSING_RECIPE",
        UnlockDescriptionSource: null,
        PersistenceDataAssetPath: null,
        OuterMetaDataProperties: null);

    /// <summary><c>DA_Persistence_Unlock_CraftStableStockIII</c>.</summary>
    public static OnlineItemBatch27PersistenceDefinition PersistenceCraftStableStockIII { get; } = new(
        Name: "DA_Persistence_Unlock_CraftStableStockIII",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Unlocks/CraftStableStockIII/DA_Persistence_Unlock_CraftStableStockIII",
        IdentifierTag: "Online.Item.Unlock.CraftStableStockIII",
        AssetId: -306697197);

    /// <summary><c>DA_OI_Unlock_CraftStableStockIII</c>.</summary>
    public static OnlineItemBatch27ObjectDefinition OiCraftStableStockIII { get; } = new(
        Name: "DA_OI_Unlock_CraftStableStockIII",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Unlocks/CraftStableStockIII/DA_OI_Unlock_CraftStableStockIII",
        DevelopmentAvailability: 2,
        Tags: [
            "Item.Flag.Unlock",
            "Item.Flag.Persistent",
            "Online.Release.Base",
        ],
        PersistenceDataAssetPath: null);

    /// <summary><c>DA_UIMetaData_Unlock_CraftStableStockII</c>.</summary>
    public static OnlineItemBatch27MetaDataDefinition UiCraftStableStockII { get; } = new(
        Name: "DA_UIMetaData_Unlock_CraftStableStockII",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Unlocks/CraftStableStockII/DA_UIMetaData_Unlock_CraftStableStockII",
        UnlockDescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_Inventory.ST_Inventory",
        UnlockDescriptionKey: "ID_INVENTORY_MISSING_RECIPE",
        UnlockDescriptionSource: null,
        PersistenceDataAssetPath: null,
        OuterMetaDataProperties: null);

    /// <summary><c>DA_Persistence_Unlock_CraftStableStockII</c>.</summary>
    public static OnlineItemBatch27PersistenceDefinition PersistenceCraftStableStockII { get; } = new(
        Name: "DA_Persistence_Unlock_CraftStableStockII",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Unlocks/CraftStableStockII/DA_Persistence_Unlock_CraftStableStockII",
        IdentifierTag: "Online.Item.Unlock.CraftStableStockII",
        AssetId: -870082893);

    /// <summary><c>DA_OI_Unlock_CraftStableStockII</c>.</summary>
    public static OnlineItemBatch27ObjectDefinition OiCraftStableStockII { get; } = new(
        Name: "DA_OI_Unlock_CraftStableStockII",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Unlocks/CraftStableStockII/DA_OI_Unlock_CraftStableStockII",
        DevelopmentAvailability: 2,
        Tags: [
            "Item.Flag.Unlock",
            "Item.Flag.Persistent",
            "Online.Release.Base",
        ],
        PersistenceDataAssetPath: null);

    /// <summary><c>DA_UIMetaData_Unlock_CraftSnapHook</c>.</summary>
    public static OnlineItemBatch27MetaDataDefinition UiCraftSnapHook { get; } = new(
        Name: "DA_UIMetaData_Unlock_CraftSnapHook",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Unlocks/CraftSnapHook/DA_UIMetaData_Unlock_CraftSnapHook",
        UnlockDescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_Inventory.ST_Inventory",
        UnlockDescriptionKey: "ID_INVENTORY_MISSING_RECIPE",
        UnlockDescriptionSource: null,
        PersistenceDataAssetPath: null,
        OuterMetaDataProperties: null);

    /// <summary><c>DA_Persistence_Unlock_CraftSnapHook</c>.</summary>
    public static OnlineItemBatch27PersistenceDefinition PersistenceCraftSnapHook { get; } = new(
        Name: "DA_Persistence_Unlock_CraftSnapHook",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Unlocks/CraftSnapHook/DA_Persistence_Unlock_CraftSnapHook",
        IdentifierTag: "Online.Item.Unlock.CraftSnapHook",
        AssetId: -531703784);

    /// <summary><c>DA_OI_Unlock_CraftSnapHook</c>.</summary>
    public static OnlineItemBatch27ObjectDefinition OiCraftSnapHook { get; } = new(
        Name: "DA_OI_Unlock_CraftSnapHook",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Unlocks/CraftSnapHook/DA_OI_Unlock_CraftSnapHook",
        DevelopmentAvailability: 2,
        Tags: [
            "Item.Flag.Unlock",
            "Item.Flag.Persistent",
            "Online.Release.Base",
        ],
        PersistenceDataAssetPath: null);

    /// <summary><c>DA_UIMetaData_Unlock_CraftSnapBlast</c>.</summary>
    public static OnlineItemBatch27MetaDataDefinition UiCraftSnapBlast { get; } = new(
        Name: "DA_UIMetaData_Unlock_CraftSnapBlast",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Unlocks/CraftSnapBlast/DA_UIMetaData_Unlock_CraftSnapBlast",
        UnlockDescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_Inventory.ST_Inventory",
        UnlockDescriptionKey: "ID_INVENTORY_MISSING_RECIPE",
        UnlockDescriptionSource: null,
        PersistenceDataAssetPath: null,
        OuterMetaDataProperties: null);

    /// <summary><c>DA_Persistence_Unlock_CraftSnapBlast</c>.</summary>
    public static OnlineItemBatch27PersistenceDefinition PersistenceCraftSnapBlast { get; } = new(
        Name: "DA_Persistence_Unlock_CraftSnapBlast",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Unlocks/CraftSnapBlast/DA_Persistence_Unlock_CraftSnapBlast",
        IdentifierTag: "Online.Item.Unlock.CraftSnapBlast",
        AssetId: 2138756039);

    /// <summary><c>DA_OI_Unlock_CraftSnapBlast</c>.</summary>
    public static OnlineItemBatch27ObjectDefinition OiCraftSnapBlast { get; } = new(
        Name: "DA_OI_Unlock_CraftSnapBlast",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Unlocks/CraftSnapBlast/DA_OI_Unlock_CraftSnapBlast",
        DevelopmentAvailability: 2,
        Tags: [
            "Item.Flag.Unlock",
            "Item.Flag.Persistent",
            "Online.Release.Base",
        ],
        PersistenceDataAssetPath: null);

    /// <summary><c>DA_UIMetaData_Unlock_CraftSmokeGrenade</c>.</summary>
    public static OnlineItemBatch27MetaDataDefinition UiCraftSmokeGrenade { get; } = new(
        Name: "DA_UIMetaData_Unlock_CraftSmokeGrenade",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Unlocks/CraftSmokeGrenade/DA_UIMetaData_Unlock_CraftSmokeGrenade",
        UnlockDescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_Inventory.ST_Inventory",
        UnlockDescriptionKey: "ID_INVENTORY_MISSING_RECIPE",
        UnlockDescriptionSource: null,
        PersistenceDataAssetPath: null,
        OuterMetaDataProperties: null);

    /// <summary><c>DA_Persistence_Unlock_CraftSmokeGrenade</c>.</summary>
    public static OnlineItemBatch27PersistenceDefinition PersistenceCraftSmokeGrenade { get; } = new(
        Name: "DA_Persistence_Unlock_CraftSmokeGrenade",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Unlocks/CraftSmokeGrenade/DA_Persistence_Unlock_CraftSmokeGrenade",
        IdentifierTag: "Online.Item.Unlock.CraftSmokeGrenade",
        AssetId: -803736734);

    /// <summary><c>DA_OI_Unlock_CraftSmokeGrenade</c>.</summary>
    public static OnlineItemBatch27ObjectDefinition OiCraftSmokeGrenade { get; } = new(
        Name: "DA_OI_Unlock_CraftSmokeGrenade",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Unlocks/CraftSmokeGrenade/DA_OI_Unlock_CraftSmokeGrenade",
        DevelopmentAvailability: 2,
        Tags: [
            "Item.Flag.Unlock",
            "Item.Flag.Persistent",
            "Online.Release.Base",
        ],
        PersistenceDataAssetPath: null);

    /// <summary><c>DA_UIMetaData_Unlock_CraftSilencerII</c>.</summary>
    public static OnlineItemBatch27MetaDataDefinition UiCraftSilencerII { get; } = new(
        Name: "DA_UIMetaData_Unlock_CraftSilencerII",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Unlocks/CraftSilencerII/DA_UIMetaData_Unlock_CraftSilencerII",
        UnlockDescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_Inventory.ST_Inventory",
        UnlockDescriptionKey: "ID_INVENTORY_MISSING_RECIPE",
        UnlockDescriptionSource: null,
        PersistenceDataAssetPath: null,
        OuterMetaDataProperties: null);

    /// <summary><c>DA_Persistence_Unlock_CraftSilencerII</c>.</summary>
    public static OnlineItemBatch27PersistenceDefinition PersistenceCraftSilencerII { get; } = new(
        Name: "DA_Persistence_Unlock_CraftSilencerII",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Unlocks/CraftSilencerII/DA_Persistence_Unlock_CraftSilencerII",
        IdentifierTag: "Online.Item.Unlock.CraftSilencerII",
        AssetId: -663779021);

    /// <summary><c>DA_OI_Unlock_CraftSilencerII</c>.</summary>
    public static OnlineItemBatch27ObjectDefinition OiCraftSilencerII { get; } = new(
        Name: "DA_OI_Unlock_CraftSilencerII",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Unlocks/CraftSilencerII/DA_OI_Unlock_CraftSilencerII",
        DevelopmentAvailability: 2,
        Tags: [
            "Item.Flag.Unlock",
            "Item.Flag.Persistent",
            "Online.Release.Base",
        ],
        PersistenceDataAssetPath: null);

    /// <summary><c>DA_UIMetaData_Unlock_CraftSilencerI</c>.</summary>
    public static OnlineItemBatch27MetaDataDefinition UiCraftSilencerI { get; } = new(
        Name: "DA_UIMetaData_Unlock_CraftSilencerI",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Unlocks/CraftSilencerI/DA_UIMetaData_Unlock_CraftSilencerI",
        UnlockDescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_Inventory.ST_Inventory",
        UnlockDescriptionKey: "ID_INVENTORY_MISSING_RECIPE",
        UnlockDescriptionSource: null,
        PersistenceDataAssetPath: null,
        OuterMetaDataProperties: null);

    /// <summary>All eight extracted <c>DA_OI_Unlock_Craft*</c> definitions in batch 27.</summary>
    public static ImmutableArray<OnlineItemBatch27ObjectDefinition> Objects { get; } = [
        OiCraftSurgeCoil,
        OiCraftSterilizedBandage,
        OiCraftStableStockIII,
        OiCraftStableStockII,
        OiCraftSnapHook,
        OiCraftSnapBlast,
        OiCraftSmokeGrenade,
        OiCraftSilencerII,
    ];

    /// <summary>All eight extracted <c>DA_Persistence_Unlock_Craft*</c> definitions in batch 27.</summary>
    public static ImmutableArray<OnlineItemBatch27PersistenceDefinition> Persistence { get; } = [
        PersistenceCraftSurgeCoil,
        PersistenceCraftSterilizedBandage,
        PersistenceCraftStableStockIII,
        PersistenceCraftStableStockII,
        PersistenceCraftSnapHook,
        PersistenceCraftSnapBlast,
        PersistenceCraftSmokeGrenade,
        PersistenceCraftSilencerII,
    ];

    /// <summary>All nine extracted <c>DA_UIMetaData_Unlock_Craft*</c> definitions in batch 27.</summary>
    public static ImmutableArray<OnlineItemBatch27MetaDataDefinition> MetaData { get; } = [
        UiCraftSurgeCoil,
        UiCraftSterilizedBandage,
        UiCraftStableStockIII,
        UiCraftStableStockII,
        UiCraftSnapHook,
        UiCraftSnapBlast,
        UiCraftSmokeGrenade,
        UiCraftSilencerII,
        UiCraftSilencerI,
    ];
}
