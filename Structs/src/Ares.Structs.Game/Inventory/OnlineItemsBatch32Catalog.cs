using System.Collections.Immutable;

namespace Ares.Structs.Game.Inventory;

/// <summary>Verified cooked properties for a <c>DA_Persistence_Unlock_Craft*</c> asset in online items batch 32.</summary>
public sealed record OnlineItemBatch32PersistenceDefinition(
    string Name,
    string DataAssetPackage,
    string IdentifierTag,
    int AssetId);

/// <summary>Verified cooked properties for a <c>DA_OI_Unlock_Craft*</c> asset in online items batch 32.</summary>
public sealed record OnlineItemBatch32ObjectDefinition(
    string Name,
    string DataAssetPackage,
    int DevelopmentAvailability,
    ImmutableArray<string> Tags,
    string? PersistenceDataAssetPath);

/// <summary>
/// Verified cooked properties for a nested <c>UIUnlockMetaDataItem_0</c> export inside a
/// <c>DA_UIMetaData_Unlock_Craft*</c> package in online items batch 32. Undecoded outer
/// exports, unresolved import references, and empty localized source strings remain explicitly <c>null</c>.
/// </summary>
public sealed record OnlineItemBatch32MetaDataDefinition(
    string Name,
    string DataAssetPackage,
    string UnlockDescriptionNamespace,
    string UnlockDescriptionKey,
    string? UnlockDescriptionSource,
    string? PersistenceDataAssetPath,
    string? OuterMetaDataProperties);

/// <summary>
/// Online item craft recipe unlock definitions (batch 32, 25 packages / 33 exports) extracted from
/// cooked Arc Raiders 2.3.0 (UE 5.7.4, CL1438640) assets under <c>/Game/Pioneer/Online/Items/Unlocks/</c>.
/// Undecoded, absent, unresolved, or empty fields remain explicitly <c>null</c>.
/// </summary>
public static class OnlineItemsBatch32Catalog
{
    /// <summary><c>DA_Persistence_Unlock_CraftAdvancedTechnologyComponents</c>.</summary>
    public static OnlineItemBatch32PersistenceDefinition PersistenceCraftAdvancedTechnologyComponents { get; } = new(
        Name: "DA_Persistence_Unlock_CraftAdvancedTechnologyComponents",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Unlocks/CraftAdvancedTechnologyComponents/DA_Persistence_Unlock_CraftAdvancedTechnologyComponents",
        IdentifierTag: "Online.Item.Unlock.CraftAdvancedTechnologyComponents",
        AssetId: 1529762543);

    /// <summary><c>DA_UIMetaData_Unlock_CraftAdvancedTechnologyComponents</c>.</summary>
    public static OnlineItemBatch32MetaDataDefinition UiCraftAdvancedTechnologyComponents { get; } = new(
        Name: "DA_UIMetaData_Unlock_CraftAdvancedTechnologyComponents",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Unlocks/CraftAdvancedTechnologyComponents/DA_UIMetaData_Unlock_CraftAdvancedTechnologyComponents",
        UnlockDescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_Inventory.ST_Inventory",
        UnlockDescriptionKey: "ID_INVENTORY_MISSING_RECIPE",
        UnlockDescriptionSource: null,
        PersistenceDataAssetPath: null,
        OuterMetaDataProperties: null);

    /// <summary><c>DA_OI_Unlock_CraftAngledGripII</c>.</summary>
    public static OnlineItemBatch32ObjectDefinition OiCraftAngledGripII { get; } = new(
        Name: "DA_OI_Unlock_CraftAngledGripII",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Unlocks/CraftAngledGripII/DA_OI_Unlock_CraftAngledGripII",
        DevelopmentAvailability: 2,
        Tags: [
            "Item.Flag.Unlock",
            "Item.Flag.Persistent",
            "Online.Release.Base",
        ],
        PersistenceDataAssetPath: null);

    /// <summary><c>DA_Persistence_Unlock_CraftAngledGripII</c>.</summary>
    public static OnlineItemBatch32PersistenceDefinition PersistenceCraftAngledGripII { get; } = new(
        Name: "DA_Persistence_Unlock_CraftAngledGripII",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Unlocks/CraftAngledGripII/DA_Persistence_Unlock_CraftAngledGripII",
        IdentifierTag: "Online.Item.Unlock.CraftAngledGripII",
        AssetId: 1519179755);

    /// <summary><c>DA_UIMetaData_Unlock_CraftAngledGripII</c>.</summary>
    public static OnlineItemBatch32MetaDataDefinition UiCraftAngledGripII { get; } = new(
        Name: "DA_UIMetaData_Unlock_CraftAngledGripII",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Unlocks/CraftAngledGripII/DA_UIMetaData_Unlock_CraftAngledGripII",
        UnlockDescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_Inventory.ST_Inventory",
        UnlockDescriptionKey: "ID_INVENTORY_MISSING_RECIPE",
        UnlockDescriptionSource: null,
        PersistenceDataAssetPath: null,
        OuterMetaDataProperties: null);

    /// <summary><c>DA_OI_Unlock_CraftAngledGripIII</c>.</summary>
    public static OnlineItemBatch32ObjectDefinition OiCraftAngledGripIII { get; } = new(
        Name: "DA_OI_Unlock_CraftAngledGripIII",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Unlocks/CraftAngledGripIII/DA_OI_Unlock_CraftAngledGripIII",
        DevelopmentAvailability: 2,
        Tags: [
            "Item.Flag.Unlock",
            "Item.Flag.Persistent",
            "Online.Release.Base",
        ],
        PersistenceDataAssetPath: null);

    /// <summary><c>DA_Persistence_Unlock_CraftAngledGripIII</c>.</summary>
    public static OnlineItemBatch32PersistenceDefinition PersistenceCraftAngledGripIII { get; } = new(
        Name: "DA_Persistence_Unlock_CraftAngledGripIII",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Unlocks/CraftAngledGripIII/DA_Persistence_Unlock_CraftAngledGripIII",
        IdentifierTag: "Online.Item.Unlock.CraftAngledGripIII",
        AssetId: -1952490497);

    /// <summary><c>DA_UIMetaData_Unlock_CraftAngledGripIII</c>.</summary>
    public static OnlineItemBatch32MetaDataDefinition UiCraftAngledGripIII { get; } = new(
        Name: "DA_UIMetaData_Unlock_CraftAngledGripIII",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Unlocks/CraftAngledGripIII/DA_UIMetaData_Unlock_CraftAngledGripIII",
        UnlockDescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_Inventory.ST_Inventory",
        UnlockDescriptionKey: "ID_INVENTORY_MISSING_RECIPE",
        UnlockDescriptionSource: null,
        PersistenceDataAssetPath: null,
        OuterMetaDataProperties: null);

    /// <summary><c>DA_OI_Unlock_CraftAnvil</c>.</summary>
    public static OnlineItemBatch32ObjectDefinition OiCraftAnvil { get; } = new(
        Name: "DA_OI_Unlock_CraftAnvil",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Unlocks/CraftAnvil/DA_OI_Unlock_CraftAnvil",
        DevelopmentAvailability: 2,
        Tags: [
            "Item.Flag.Unlock",
            "Item.Flag.Persistent",
            "Online.Release.Base",
        ],
        PersistenceDataAssetPath: null);

    /// <summary><c>DA_Persistence_Unlock_CraftAnvil</c>.</summary>
    public static OnlineItemBatch32PersistenceDefinition PersistenceCraftAnvil { get; } = new(
        Name: "DA_Persistence_Unlock_CraftAnvil",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Unlocks/CraftAnvil/DA_Persistence_Unlock_CraftAnvil",
        IdentifierTag: "Online.Item.Unlock.CraftAnvil",
        AssetId: 970997170);

    /// <summary><c>DA_UIMetaData_Unlock_CraftAnvil</c>.</summary>
    public static OnlineItemBatch32MetaDataDefinition UiCraftAnvil { get; } = new(
        Name: "DA_UIMetaData_Unlock_CraftAnvil",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Unlocks/CraftAnvil/DA_UIMetaData_Unlock_CraftAnvil",
        UnlockDescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_Inventory.ST_Inventory",
        UnlockDescriptionKey: "ID_INVENTORY_MISSING_RECIPE",
        UnlockDescriptionSource: null,
        PersistenceDataAssetPath: null,
        OuterMetaDataProperties: null);

    /// <summary><c>DA_OI_Unlock_CraftAphelion</c>.</summary>
    public static OnlineItemBatch32ObjectDefinition OiCraftAphelion { get; } = new(
        Name: "DA_OI_Unlock_CraftAphelion",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Unlocks/CraftAphelion/DA_OI_Unlock_CraftAphelion",
        DevelopmentAvailability: 2,
        Tags: [
            "Item.Flag.Unlock",
            "Item.Flag.Persistent",
            "Online.Release.Base",
        ],
        PersistenceDataAssetPath: null);

    /// <summary><c>DA_Persistence_Unlock_CraftAphelion</c>.</summary>
    public static OnlineItemBatch32PersistenceDefinition PersistenceCraftAphelion { get; } = new(
        Name: "DA_Persistence_Unlock_CraftAphelion",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Unlocks/CraftAphelion/DA_Persistence_Unlock_CraftAphelion",
        IdentifierTag: "Online.Item.Unlock.CraftAphelion",
        AssetId: -909352526);

    /// <summary><c>DA_UIMetaData_Unlock_CraftAphelion</c>.</summary>
    public static OnlineItemBatch32MetaDataDefinition UiCraftAphelion { get; } = new(
        Name: "DA_UIMetaData_Unlock_CraftAphelion",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Unlocks/CraftAphelion/DA_UIMetaData_Unlock_CraftAphelion",
        UnlockDescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_Inventory.ST_Inventory",
        UnlockDescriptionKey: "ID_INVENTORY_MISSING_RECIPE",
        UnlockDescriptionSource: null,
        PersistenceDataAssetPath: null,
        OuterMetaDataProperties: null);

    /// <summary><c>DA_OI_Unlock_CraftArpeggio</c>.</summary>
    public static OnlineItemBatch32ObjectDefinition OiCraftArpeggio { get; } = new(
        Name: "DA_OI_Unlock_CraftArpeggio",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Unlocks/CraftArpeggio/DA_OI_Unlock_CraftArpeggio",
        DevelopmentAvailability: 2,
        Tags: [
            "Item.Flag.Unlock",
            "Item.Flag.Persistent",
            "Online.Release.Base",
        ],
        PersistenceDataAssetPath: null);

    /// <summary><c>DA_Persistence_Unlock_CraftArpeggio</c>.</summary>
    public static OnlineItemBatch32PersistenceDefinition PersistenceCraftArpeggio { get; } = new(
        Name: "DA_Persistence_Unlock_CraftArpeggio",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Unlocks/CraftArpeggio/DA_Persistence_Unlock_CraftArpeggio",
        IdentifierTag: "Online.Item.Unlock.CraftArpeggio",
        AssetId: 1514359409);

    /// <summary><c>DA_UIMetaData_Unlock_CraftArpeggio</c>.</summary>
    public static OnlineItemBatch32MetaDataDefinition UiCraftArpeggio { get; } = new(
        Name: "DA_UIMetaData_Unlock_CraftArpeggio",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Unlocks/CraftArpeggio/DA_UIMetaData_Unlock_CraftArpeggio",
        UnlockDescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_Inventory.ST_Inventory",
        UnlockDescriptionKey: "ID_INVENTORY_MISSING_RECIPE",
        UnlockDescriptionSource: null,
        PersistenceDataAssetPath: null,
        OuterMetaDataProperties: null);

    /// <summary><c>DA_OI_Unlock_CraftAssaultrifleHeavy</c>.</summary>
    public static OnlineItemBatch32ObjectDefinition OiCraftAssaultrifleHeavy { get; } = new(
        Name: "DA_OI_Unlock_CraftAssaultrifleHeavy",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Unlocks/CraftAssaultrifleHeavy/DA_OI_Unlock_CraftAssaultrifleHeavy",
        DevelopmentAvailability: 2,
        Tags: [
            "Item.Flag.Unlock",
            "Item.Flag.Persistent",
            "Online.Release.Base",
        ],
        PersistenceDataAssetPath: null);

    /// <summary><c>DA_Persistence_Unlock_CraftAssaultrifleHeavy</c>.</summary>
    public static OnlineItemBatch32PersistenceDefinition PersistenceCraftAssaultrifleHeavy { get; } = new(
        Name: "DA_Persistence_Unlock_CraftAssaultrifleHeavy",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Unlocks/CraftAssaultrifleHeavy/DA_Persistence_Unlock_CraftAssaultrifleHeavy",
        IdentifierTag: "Online.Item.Unlock.CraftAssaultrifleHeavy",
        AssetId: 218815019);

    /// <summary><c>DA_UIMetaData_Unlock_CraftAssaultrifleHeavy</c>.</summary>
    public static OnlineItemBatch32MetaDataDefinition UiCraftAssaultrifleHeavy { get; } = new(
        Name: "DA_UIMetaData_Unlock_CraftAssaultrifleHeavy",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Unlocks/CraftAssaultrifleHeavy/DA_UIMetaData_Unlock_CraftAssaultrifleHeavy",
        UnlockDescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_Inventory.ST_Inventory",
        UnlockDescriptionKey: "ID_INVENTORY_MISSING_RECIPE",
        UnlockDescriptionSource: null,
        PersistenceDataAssetPath: null,
        OuterMetaDataProperties: null);

    /// <summary><c>DA_OI_Unlock_CraftBanjo</c>.</summary>
    public static OnlineItemBatch32ObjectDefinition OiCraftBanjo { get; } = new(
        Name: "DA_OI_Unlock_CraftBanjo",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Unlocks/CraftBanjo/DA_OI_Unlock_CraftBanjo",
        DevelopmentAvailability: 2,
        Tags: [
            "Item.Flag.Unlock",
            "Item.Flag.Persistent",
            "Item.Flag.Unique",
            "Online.Release.2.0",
        ],
        PersistenceDataAssetPath: null);

    /// <summary><c>DA_Persistence_Unlock_CraftBanjo</c>.</summary>
    public static OnlineItemBatch32PersistenceDefinition PersistenceCraftBanjo { get; } = new(
        Name: "DA_Persistence_Unlock_CraftBanjo",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Unlocks/CraftBanjo/DA_Persistence_Unlock_CraftBanjo",
        IdentifierTag: "Online.Item.Unlock.CraftBanjo",
        AssetId: 579100210);

    /// <summary><c>DA_UIMetaData_Unlock_CraftBanjo</c>.</summary>
    public static OnlineItemBatch32MetaDataDefinition UiCraftBanjo { get; } = new(
        Name: "DA_UIMetaData_Unlock_CraftBanjo",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Unlocks/CraftBanjo/DA_UIMetaData_Unlock_CraftBanjo",
        UnlockDescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_Inventory.ST_Inventory",
        UnlockDescriptionKey: "ID_INVENTORY_MISSING_RECIPE",
        UnlockDescriptionSource: null,
        PersistenceDataAssetPath: null,
        OuterMetaDataProperties: null);

    /// <summary><c>DA_OI_Unlock_CraftBarricadeKit</c>.</summary>
    public static OnlineItemBatch32ObjectDefinition OiCraftBarricadeKit { get; } = new(
        Name: "DA_OI_Unlock_CraftBarricadeKit",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Unlocks/CraftBarricadeKit/DA_OI_Unlock_CraftBarricadeKit",
        DevelopmentAvailability: 2,
        Tags: [
            "Item.Flag.Unlock",
            "Item.Flag.Persistent",
            "Online.Release.Base",
        ],
        PersistenceDataAssetPath: null);

    /// <summary><c>DA_Persistence_Unlock_CraftBarricadeKit</c>.</summary>
    public static OnlineItemBatch32PersistenceDefinition PersistenceCraftBarricadeKit { get; } = new(
        Name: "DA_Persistence_Unlock_CraftBarricadeKit",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Unlocks/CraftBarricadeKit/DA_Persistence_Unlock_CraftBarricadeKit",
        IdentifierTag: "Online.Item.Unlock.CraftBarricadeKit",
        AssetId: 1012255499);

    /// <summary>All eight extracted <c>DA_OI_Unlock_Craft*</c> definitions in batch 32.</summary>
    public static ImmutableArray<OnlineItemBatch32ObjectDefinition> Objects { get; } = [
        OiCraftAngledGripII,
        OiCraftAngledGripIII,
        OiCraftAnvil,
        OiCraftAphelion,
        OiCraftArpeggio,
        OiCraftAssaultrifleHeavy,
        OiCraftBanjo,
        OiCraftBarricadeKit,
    ];

    /// <summary>All nine extracted <c>DA_Persistence_Unlock_Craft*</c> definitions in batch 32.</summary>
    public static ImmutableArray<OnlineItemBatch32PersistenceDefinition> Persistence { get; } = [
        PersistenceCraftAdvancedTechnologyComponents,
        PersistenceCraftAngledGripII,
        PersistenceCraftAngledGripIII,
        PersistenceCraftAnvil,
        PersistenceCraftAphelion,
        PersistenceCraftArpeggio,
        PersistenceCraftAssaultrifleHeavy,
        PersistenceCraftBanjo,
        PersistenceCraftBarricadeKit,
    ];

    /// <summary>All eight extracted <c>DA_UIMetaData_Unlock_Craft*</c> definitions in batch 32.</summary>
    public static ImmutableArray<OnlineItemBatch32MetaDataDefinition> MetaData { get; } = [
        UiCraftAdvancedTechnologyComponents,
        UiCraftAngledGripII,
        UiCraftAngledGripIII,
        UiCraftAnvil,
        UiCraftAphelion,
        UiCraftArpeggio,
        UiCraftAssaultrifleHeavy,
        UiCraftBanjo,
    ];
}
