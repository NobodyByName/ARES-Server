using System.Collections.Immutable;

namespace Ares.Structs.Game.Inventory;

/// <summary>Verified cooked properties for a <c>DA_OI_Unlock_*</c> asset in online items batch 24.</summary>
public sealed record OnlineItemBatch24ObjectDefinition(
    string Name,
    string DataAssetPackage,
    int DevelopmentAvailability,
    ImmutableArray<string> Tags,
    string? PersistenceDataAssetPath);

/// <summary>Verified cooked properties for a <c>DA_Persistence_Unlock_*</c> asset in online items batch 24.</summary>
public sealed record OnlineItemBatch24PersistenceDefinition(
    string Name,
    string DataAssetPackage,
    string IdentifierTag,
    int AssetId);

/// <summary>
/// Verified cooked properties for a nested <c>UIUnlockMetaDataItem_0</c> export inside a
/// <c>DA_UIMetaData_Unlock_*</c> package in online items batch 24.
/// Undecoded outer exports, unresolved references, and empty <c>Source</c> strings remain <c>null</c>.
/// </summary>
public sealed record OnlineItemBatch24MetaDataDefinition(
    string Name,
    string DataAssetPackage,
    string? UnlockDescriptionNamespace,
    string? UnlockDescriptionKey,
    string? UnlockDescriptionSource,
    string? PersistenceDataAssetPath,
    string? OuterMetaDataProperties);

/// <summary>
/// Online item crafting unlock definitions (batch 24, 25 packages / 33 exports) extracted from cooked
/// Arc Raiders 2.3.0 (UE 5.7.4, CL1438640) assets. Absent, empty, or unresolved fields remain explicitly <c>null</c>.
/// </summary>
public static class OnlineItemsBatch24Catalog
{
    private static readonly ImmutableArray<string> s_baseTags =
    [
        "Item.Flag.Unlock",
        "Item.Flag.Persistent",
        "Online.Release.Base",
    ];

    private const string SharedDescriptionNamespace = "/Game/Pioneer/UI/Localization/ST_Inventory.ST_Inventory";
    private const string SharedDescriptionKey = "ID_INVENTORY_MISSING_RECIPE";

    /// <summary><c>DA_OI_Unlock_CraftUtilityAugmentT3Smoke</c>.</summary>
    public static OnlineItemBatch24ObjectDefinition OiCraftUtilityAugmentT3Smoke { get; } = new(
        Name: "DA_OI_Unlock_CraftUtilityAugmentT3Smoke",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Unlocks/CraftUtilityAugmentT3Smoke/DA_OI_Unlock_CraftUtilityAugmentT3Smoke",
        DevelopmentAvailability: 2,
        Tags: [
            "Item.Flag.Unlock",
            "Item.Flag.Persistent",
            "Online.Release.1.26",
        ],
        PersistenceDataAssetPath: null);

    /// <summary><c>DA_UIMetaData_Unlock_CraftUtilityAgumentT3Healing</c> (verbatim asset spelling).</summary>
    public static OnlineItemBatch24MetaDataDefinition UiCraftUtilityAgumentT3Healing { get; } = new(
        Name: "DA_UIMetaData_Unlock_CraftUtilityAgumentT3Healing",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Unlocks/CraftUtilityAgumentT3Healing/DA_UIMetaData_Unlock_CraftUtilityAgumentT3Healing",
        UnlockDescriptionNamespace: SharedDescriptionNamespace,
        UnlockDescriptionKey: SharedDescriptionKey,
        UnlockDescriptionSource: null,
        PersistenceDataAssetPath: null,
        OuterMetaDataProperties: null);

    /// <summary><c>DA_Persistence_Unlock_CraftUtilityAgumentT3Healing</c> (verbatim asset spelling).</summary>
    public static OnlineItemBatch24PersistenceDefinition PersistenceCraftUtilityAgumentT3Healing { get; } = new(
        Name: "DA_Persistence_Unlock_CraftUtilityAgumentT3Healing",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Unlocks/CraftUtilityAgumentT3Healing/DA_Persistence_Unlock_CraftUtilityAgumentT3Healing",
        IdentifierTag: "Online.Item.Unlock.CraftUtilityAgumentT3Healing",
        AssetId: 1302277907);

    /// <summary><c>DA_OI_Unlock_CraftUtilityAgumentT3Healing</c> (verbatim asset spelling).</summary>
    public static OnlineItemBatch24ObjectDefinition OiCraftUtilityAgumentT3Healing { get; } = new(
        Name: "DA_OI_Unlock_CraftUtilityAgumentT3Healing",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Unlocks/CraftUtilityAgumentT3Healing/DA_OI_Unlock_CraftUtilityAgumentT3Healing",
        DevelopmentAvailability: 2,
        Tags: s_baseTags,
        PersistenceDataAssetPath: null);

    /// <summary><c>DA_UIMetaData_Unlock_CraftUtilityAgumentT3Defensive</c> (verbatim asset spelling).</summary>
    public static OnlineItemBatch24MetaDataDefinition UiCraftUtilityAgumentT3Defensive { get; } = new(
        Name: "DA_UIMetaData_Unlock_CraftUtilityAgumentT3Defensive",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Unlocks/CraftUtilityAgumentT3Defensive/DA_UIMetaData_Unlock_CraftUtilityAgumentT3Defensive",
        UnlockDescriptionNamespace: SharedDescriptionNamespace,
        UnlockDescriptionKey: SharedDescriptionKey,
        UnlockDescriptionSource: null,
        PersistenceDataAssetPath: null,
        OuterMetaDataProperties: null);

    /// <summary><c>DA_Persistence_Unlock_CraftUtilityAgumentT3Defensive</c> (verbatim asset spelling).</summary>
    public static OnlineItemBatch24PersistenceDefinition PersistenceCraftUtilityAgumentT3Defensive { get; } = new(
        Name: "DA_Persistence_Unlock_CraftUtilityAgumentT3Defensive",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Unlocks/CraftUtilityAgumentT3Defensive/DA_Persistence_Unlock_CraftUtilityAgumentT3Defensive",
        IdentifierTag: "Online.Item.Unlock.CraftUtilityAgumentT3Defensive",
        AssetId: -1640506554);

    /// <summary><c>DA_OI_Unlock_CraftUtilityAgumentT3Defensive</c> (verbatim asset spelling).</summary>
    public static OnlineItemBatch24ObjectDefinition OiCraftUtilityAgumentT3Defensive { get; } = new(
        Name: "DA_OI_Unlock_CraftUtilityAgumentT3Defensive",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Unlocks/CraftUtilityAgumentT3Defensive/DA_OI_Unlock_CraftUtilityAgumentT3Defensive",
        DevelopmentAvailability: 2,
        Tags: s_baseTags,
        PersistenceDataAssetPath: null);

    /// <summary><c>DA_UIMetaData_Unlock_CraftTriggerNade</c>.</summary>
    public static OnlineItemBatch24MetaDataDefinition UiCraftTriggerNade { get; } = new(
        Name: "DA_UIMetaData_Unlock_CraftTriggerNade",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Unlocks/CraftTriggerNade/DA_UIMetaData_Unlock_CraftTriggerNade",
        UnlockDescriptionNamespace: SharedDescriptionNamespace,
        UnlockDescriptionKey: SharedDescriptionKey,
        UnlockDescriptionSource: null,
        PersistenceDataAssetPath: null,
        OuterMetaDataProperties: null);

    /// <summary><c>DA_Persistence_Unlock_CraftTriggerNade</c>.</summary>
    public static OnlineItemBatch24PersistenceDefinition PersistenceCraftTriggerNade { get; } = new(
        Name: "DA_Persistence_Unlock_CraftTriggerNade",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Unlocks/CraftTriggerNade/DA_Persistence_Unlock_CraftTriggerNade",
        IdentifierTag: "Online.Item.Unlock.CraftTriggerNade",
        AssetId: -915275875);

    /// <summary><c>DA_OI_Unlock_CraftTriggerNade</c>.</summary>
    public static OnlineItemBatch24ObjectDefinition OiCraftTriggerNade { get; } = new(
        Name: "DA_OI_Unlock_CraftTriggerNade",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Unlocks/CraftTriggerNade/DA_OI_Unlock_CraftTriggerNade",
        DevelopmentAvailability: 2,
        Tags: s_baseTags,
        PersistenceDataAssetPath: null);

    /// <summary><c>DA_UIMetaData_Unlock_CraftTrailBlazer</c>.</summary>
    public static OnlineItemBatch24MetaDataDefinition UiCraftTrailBlazer { get; } = new(
        Name: "DA_UIMetaData_Unlock_CraftTrailBlazer",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Unlocks/CraftTrailBlazer/DA_UIMetaData_Unlock_CraftTrailBlazer",
        UnlockDescriptionNamespace: SharedDescriptionNamespace,
        UnlockDescriptionKey: SharedDescriptionKey,
        UnlockDescriptionSource: null,
        PersistenceDataAssetPath: null,
        OuterMetaDataProperties: null);

    /// <summary><c>DA_Persistence_Unlock_CraftTrailBlazer</c>.</summary>
    public static OnlineItemBatch24PersistenceDefinition PersistenceCraftTrailBlazer { get; } = new(
        Name: "DA_Persistence_Unlock_CraftTrailBlazer",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Unlocks/CraftTrailBlazer/DA_Persistence_Unlock_CraftTrailBlazer",
        IdentifierTag: "Online.Item.Unlock.CraftTrailBlazer",
        AssetId: -1713082013);

    /// <summary><c>DA_OI_Unlock_CraftTrailBlazer</c>.</summary>
    public static OnlineItemBatch24ObjectDefinition OiCraftTrailBlazer { get; } = new(
        Name: "DA_OI_Unlock_CraftTrailBlazer",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Unlocks/CraftTrailBlazer/DA_OI_Unlock_CraftTrailBlazer",
        DevelopmentAvailability: 2,
        Tags: s_baseTags,
        PersistenceDataAssetPath: null);

    /// <summary><c>DA_UIMetaData_Unlock_CraftTorrente</c>.</summary>
    public static OnlineItemBatch24MetaDataDefinition UiCraftTorrente { get; } = new(
        Name: "DA_UIMetaData_Unlock_CraftTorrente",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Unlocks/CraftTorrente/DA_UIMetaData_Unlock_CraftTorrente",
        UnlockDescriptionNamespace: SharedDescriptionNamespace,
        UnlockDescriptionKey: SharedDescriptionKey,
        UnlockDescriptionSource: null,
        PersistenceDataAssetPath: null,
        OuterMetaDataProperties: null);

    /// <summary><c>DA_Persistence_Unlock_CraftTorrente</c>.</summary>
    public static OnlineItemBatch24PersistenceDefinition PersistenceCraftTorrente { get; } = new(
        Name: "DA_Persistence_Unlock_CraftTorrente",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Unlocks/CraftTorrente/DA_Persistence_Unlock_CraftTorrente",
        IdentifierTag: "Online.Item.Unlock.CraftTorrente",
        AssetId: -55292130);

    /// <summary><c>DA_OI_Unlock_CraftTorrente</c>.</summary>
    public static OnlineItemBatch24ObjectDefinition OiCraftTorrente { get; } = new(
        Name: "DA_OI_Unlock_CraftTorrente",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Unlocks/CraftTorrente/DA_OI_Unlock_CraftTorrente",
        DevelopmentAvailability: 2,
        Tags: s_baseTags,
        PersistenceDataAssetPath: null);

    /// <summary><c>DA_UIMetaData_Unlock_CraftTimedMine</c>.</summary>
    public static OnlineItemBatch24MetaDataDefinition UiCraftTimedMine { get; } = new(
        Name: "DA_UIMetaData_Unlock_CraftTimedMine",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Unlocks/CraftTimedMine/DA_UIMetaData_Unlock_CraftTimedMine",
        UnlockDescriptionNamespace: SharedDescriptionNamespace,
        UnlockDescriptionKey: SharedDescriptionKey,
        UnlockDescriptionSource: null,
        PersistenceDataAssetPath: null,
        OuterMetaDataProperties: null);

    /// <summary><c>DA_Persistence_Unlock_CraftTimedMine</c>.</summary>
    public static OnlineItemBatch24PersistenceDefinition PersistenceCraftTimedMine { get; } = new(
        Name: "DA_Persistence_Unlock_CraftTimedMine",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Unlocks/CraftTimedMine/DA_Persistence_Unlock_CraftTimedMine",
        IdentifierTag: "Online.Item.Unlock.CraftTimedMine",
        AssetId: 638715068);

    /// <summary><c>DA_OI_Unlock_CraftTimedMine</c>.</summary>
    public static OnlineItemBatch24ObjectDefinition OiCraftTimedMine { get; } = new(
        Name: "DA_OI_Unlock_CraftTimedMine",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Unlocks/CraftTimedMine/DA_OI_Unlock_CraftTimedMine",
        DevelopmentAvailability: 2,
        Tags: s_baseTags,
        PersistenceDataAssetPath: null);

    /// <summary><c>DA_UIMetaData_Unlock_CraftTempest</c>.</summary>
    public static OnlineItemBatch24MetaDataDefinition UiCraftTempest { get; } = new(
        Name: "DA_UIMetaData_Unlock_CraftTempest",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Unlocks/CraftTempest/DA_UIMetaData_Unlock_CraftTempest",
        UnlockDescriptionNamespace: SharedDescriptionNamespace,
        UnlockDescriptionKey: SharedDescriptionKey,
        UnlockDescriptionSource: null,
        PersistenceDataAssetPath: null,
        OuterMetaDataProperties: null);

    /// <summary><c>DA_Persistence_Unlock_CraftTempest</c>.</summary>
    public static OnlineItemBatch24PersistenceDefinition PersistenceCraftTempest { get; } = new(
        Name: "DA_Persistence_Unlock_CraftTempest",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Unlocks/CraftTempest/DA_Persistence_Unlock_CraftTempest",
        IdentifierTag: "Online.Item.Unlock.CraftTempest",
        AssetId: -1981166839);

    /// <summary><c>DA_OI_Unlock_CraftTempest</c>.</summary>
    public static OnlineItemBatch24ObjectDefinition OiCraftTempest { get; } = new(
        Name: "DA_OI_Unlock_CraftTempest",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Unlocks/CraftTempest/DA_OI_Unlock_CraftTempest",
        DevelopmentAvailability: 2,
        Tags: s_baseTags,
        PersistenceDataAssetPath: null);

    /// <summary><c>DA_UIMetaData_Unlock_CraftTaggingGrenade</c>.</summary>
    public static OnlineItemBatch24MetaDataDefinition UiCraftTaggingGrenade { get; } = new(
        Name: "DA_UIMetaData_Unlock_CraftTaggingGrenade",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Unlocks/CraftTaggingGrenade/DA_UIMetaData_Unlock_CraftTaggingGrenade",
        UnlockDescriptionNamespace: SharedDescriptionNamespace,
        UnlockDescriptionKey: SharedDescriptionKey,
        UnlockDescriptionSource: null,
        PersistenceDataAssetPath: null,
        OuterMetaDataProperties: null);

    /// <summary><c>DA_Persistence_Unlock_CraftTaggingGrenade</c>.</summary>
    public static OnlineItemBatch24PersistenceDefinition PersistenceCraftTaggingGrenade { get; } = new(
        Name: "DA_Persistence_Unlock_CraftTaggingGrenade",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Unlocks/CraftTaggingGrenade/DA_Persistence_Unlock_CraftTaggingGrenade",
        IdentifierTag: "Online.Item.Unlock.CraftTaggingGrenade",
        AssetId: -1190614673);

    /// <summary><c>DA_OI_Unlock_CraftTaggingGrenade</c>.</summary>
    public static OnlineItemBatch24ObjectDefinition OiCraftTaggingGrenade { get; } = new(
        Name: "DA_OI_Unlock_CraftTaggingGrenade",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Unlocks/CraftTaggingGrenade/DA_OI_Unlock_CraftTaggingGrenade",
        DevelopmentAvailability: 2,
        Tags: s_baseTags,
        PersistenceDataAssetPath: null);

    /// <summary>All 9 extracted <c>DA_OI_Unlock_*</c> definitions in batch 24.</summary>
    public static ImmutableArray<OnlineItemBatch24ObjectDefinition> ObjectEntries { get; } =
    [
        OiCraftUtilityAugmentT3Smoke,
        OiCraftUtilityAgumentT3Healing,
        OiCraftUtilityAgumentT3Defensive,
        OiCraftTriggerNade,
        OiCraftTrailBlazer,
        OiCraftTorrente,
        OiCraftTimedMine,
        OiCraftTempest,
        OiCraftTaggingGrenade,
    ];

    /// <summary>All 8 extracted <c>DA_Persistence_Unlock_*</c> definitions in batch 24.</summary>
    public static ImmutableArray<OnlineItemBatch24PersistenceDefinition> PersistenceEntries { get; } =
    [
        PersistenceCraftUtilityAgumentT3Healing,
        PersistenceCraftUtilityAgumentT3Defensive,
        PersistenceCraftTriggerNade,
        PersistenceCraftTrailBlazer,
        PersistenceCraftTorrente,
        PersistenceCraftTimedMine,
        PersistenceCraftTempest,
        PersistenceCraftTaggingGrenade,
    ];

    /// <summary>All 8 extracted <c>DA_UIMetaData_Unlock_*</c> definitions in batch 24.</summary>
    public static ImmutableArray<OnlineItemBatch24MetaDataDefinition> MetaDataEntries { get; } =
    [
        UiCraftUtilityAgumentT3Healing,
        UiCraftUtilityAgumentT3Defensive,
        UiCraftTriggerNade,
        UiCraftTrailBlazer,
        UiCraftTorrente,
        UiCraftTimedMine,
        UiCraftTempest,
        UiCraftTaggingGrenade,
    ];
}
