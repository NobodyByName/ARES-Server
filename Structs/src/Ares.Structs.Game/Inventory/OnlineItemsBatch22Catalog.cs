using System.Collections.Immutable;

namespace Ares.Structs.Game.Inventory;

/// <summary>Verified cooked properties for a <c>DA_Persistence_Unlock_Craft*</c> asset in online items batch 22.</summary>
public sealed record OnlineItemBatch22PersistenceDefinition(
    string Name,
    string DataAssetPackage,
    string IdentifierTag,
    int AssetId);

/// <summary>Verified cooked properties for a <c>DA_OI_Unlock_Craft*</c> asset in online items batch 22.</summary>
public sealed record OnlineItemBatch22ObjectDefinition(
    string Name,
    string DataAssetPackage,
    int DevelopmentAvailability,
    ImmutableArray<string> Tags,
    string? PersistenceDataAssetPath);

/// <summary>
/// Verified cooked properties for a nested <c>UIUnlockMetaDataItem_0</c> export inside a
/// <c>DA_UIMetaData_Unlock_Craft*</c> package in online items batch 22. Undecoded outer
/// exports, unresolved import references, and empty localized source strings remain explicitly <c>null</c>.
/// </summary>
public sealed record OnlineItemBatch22MetaDataDefinition(
    string Name,
    string DataAssetPackage,
    string UnlockDescriptionNamespace,
    string UnlockDescriptionKey,
    string? UnlockDescriptionSource,
    string? PersistenceDataAssetPath,
    string? OuterMetaDataProperties);

/// <summary>
/// Online item craft recipe unlock definitions (batch 22, 25 packages / 33 exports) extracted from
/// cooked Arc Raiders 2.3.0 (UE 5.7.4, CL1438640) assets under <c>/Game/Pioneer/Online/Items/Unlocks/</c>.
/// Undecoded, absent, unresolved, or empty fields remain explicitly <c>null</c>.
/// </summary>
public static class OnlineItemsBatch22Catalog
{
    /// <summary><c>DA_Persistence_Unlock_CraftWolfPack</c>.</summary>
    public static OnlineItemBatch22PersistenceDefinition PersistenceCraftWolfPack { get; } = new(
        Name: "DA_Persistence_Unlock_CraftWolfPack",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Unlocks/CraftWolfPack/DA_Persistence_Unlock_CraftWolfPack",
        IdentifierTag: "Online.Item.Unlock.CraftWolfPack",
        AssetId: 1626855254);

    /// <summary><c>DA_OI_Unlock_CraftWolfPack</c>.</summary>
    public static OnlineItemBatch22ObjectDefinition OiCraftWolfPack { get; } = new(
        Name: "DA_OI_Unlock_CraftWolfPack",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Unlocks/CraftWolfPack/DA_OI_Unlock_CraftWolfPack",
        DevelopmentAvailability: 2,
        Tags: [
            "Item.Flag.Unlock",
            "Item.Flag.Persistent",
            "Online.Release.Base",
        ],
        PersistenceDataAssetPath: null);

    /// <summary><c>DA_UIMetaData_Unlock_CraftWhiteFlag</c>.</summary>
    public static OnlineItemBatch22MetaDataDefinition UiCraftWhiteFlag { get; } = new(
        Name: "DA_UIMetaData_Unlock_CraftWhiteFlag",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Unlocks/CraftWhiteFlag/DA_UIMetaData_Unlock_CraftWhiteFlag",
        UnlockDescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_Inventory.ST_Inventory",
        UnlockDescriptionKey: "ID_INVENTORY_MISSING_RECIPE",
        UnlockDescriptionSource: null,
        PersistenceDataAssetPath: null,
        OuterMetaDataProperties: null);

    /// <summary><c>DA_Persistence_Unlock_CraftWhiteFlag</c>.</summary>
    public static OnlineItemBatch22PersistenceDefinition PersistenceCraftWhiteFlag { get; } = new(
        Name: "DA_Persistence_Unlock_CraftWhiteFlag",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Unlocks/CraftWhiteFlag/DA_Persistence_Unlock_CraftWhiteFlag",
        IdentifierTag: "Online.Item.Unlock.CraftWhiteFlag",
        AssetId: -1409265407);

    /// <summary><c>DA_OI_Unlock_CraftWhiteFlag</c>.</summary>
    public static OnlineItemBatch22ObjectDefinition OiCraftWhiteFlag { get; } = new(
        Name: "DA_OI_Unlock_CraftWhiteFlag",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Unlocks/CraftWhiteFlag/DA_OI_Unlock_CraftWhiteFlag",
        DevelopmentAvailability: 2,
        Tags: [
            "Item.Flag.Unlock",
            "Item.Flag.Persistent",
            "Online.Release.1.26",
        ],
        PersistenceDataAssetPath: null);

    /// <summary><c>DA_UIMetaData_Unlock_CraftVulcano</c>.</summary>
    public static OnlineItemBatch22MetaDataDefinition UiCraftVulcano { get; } = new(
        Name: "DA_UIMetaData_Unlock_CraftVulcano",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Unlocks/CraftVulcano/DA_UIMetaData_Unlock_CraftVulcano",
        UnlockDescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_Inventory.ST_Inventory",
        UnlockDescriptionKey: "ID_INVENTORY_MISSING_RECIPE",
        UnlockDescriptionSource: null,
        PersistenceDataAssetPath: null,
        OuterMetaDataProperties: null);

    /// <summary><c>DA_Persistence_Unlock_CraftVulcano</c>.</summary>
    public static OnlineItemBatch22PersistenceDefinition PersistenceCraftVulcano { get; } = new(
        Name: "DA_Persistence_Unlock_CraftVulcano",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Unlocks/CraftVulcano/DA_Persistence_Unlock_CraftVulcano",
        IdentifierTag: "Online.Item.Unlock.CraftVulcano",
        AssetId: 2120820417);

    /// <summary><c>DA_OI_Unlock_CraftVulcano</c>.</summary>
    public static OnlineItemBatch22ObjectDefinition OiCraftVulcano { get; } = new(
        Name: "DA_OI_Unlock_CraftVulcano",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Unlocks/CraftVulcano/DA_OI_Unlock_CraftVulcano",
        DevelopmentAvailability: 2,
        Tags: [
            "Item.Flag.Unlock",
            "Item.Flag.Persistent",
            "Online.Release.Base",
        ],
        PersistenceDataAssetPath: null);

    /// <summary><c>DA_UIMetaData_Unlock_CraftVitaSpray</c>.</summary>
    public static OnlineItemBatch22MetaDataDefinition UiCraftVitaSpray { get; } = new(
        Name: "DA_UIMetaData_Unlock_CraftVitaSpray",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Unlocks/CraftVitaSpray/DA_UIMetaData_Unlock_CraftVitaSpray",
        UnlockDescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_Inventory.ST_Inventory",
        UnlockDescriptionKey: "ID_INVENTORY_MISSING_RECIPE",
        UnlockDescriptionSource: null,
        PersistenceDataAssetPath: null,
        OuterMetaDataProperties: null);

    /// <summary><c>DA_Persistence_Unlock_CraftVitaSpray</c>.</summary>
    public static OnlineItemBatch22PersistenceDefinition PersistenceCraftVitaSpray { get; } = new(
        Name: "DA_Persistence_Unlock_CraftVitaSpray",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Unlocks/CraftVitaSpray/DA_Persistence_Unlock_CraftVitaSpray",
        IdentifierTag: "Online.Item.Unlock.CraftVitaSpray",
        AssetId: -2117381160);

    /// <summary><c>DA_OI_Unlock_CraftVitaSpray</c>.</summary>
    public static OnlineItemBatch22ObjectDefinition OiCraftVitaSpray { get; } = new(
        Name: "DA_OI_Unlock_CraftVitaSpray",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Unlocks/CraftVitaSpray/DA_OI_Unlock_CraftVitaSpray",
        DevelopmentAvailability: 2,
        Tags: [
            "Item.Flag.Unlock",
            "Item.Flag.Persistent",
            "Online.Release.Base",
        ],
        PersistenceDataAssetPath: null);

    /// <summary><c>DA_UIMetaData_Unlock_CraftVitaShot</c>.</summary>
    public static OnlineItemBatch22MetaDataDefinition UiCraftVitaShot { get; } = new(
        Name: "DA_UIMetaData_Unlock_CraftVitaShot",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Unlocks/CraftVitaShot/DA_UIMetaData_Unlock_CraftVitaShot",
        UnlockDescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_Inventory.ST_Inventory",
        UnlockDescriptionKey: "ID_INVENTORY_MISSING_RECIPE",
        UnlockDescriptionSource: null,
        PersistenceDataAssetPath: null,
        OuterMetaDataProperties: null);

    /// <summary><c>DA_Persistence_Unlock_CraftVitaShot</c>.</summary>
    public static OnlineItemBatch22PersistenceDefinition PersistenceCraftVitaShot { get; } = new(
        Name: "DA_Persistence_Unlock_CraftVitaShot",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Unlocks/CraftVitaShot/DA_Persistence_Unlock_CraftVitaShot",
        IdentifierTag: "Online.Item.Unlock.CraftVitaShot",
        AssetId: -1954932051);

    /// <summary><c>DA_OI_Unlock_CraftVitaShot</c>.</summary>
    public static OnlineItemBatch22ObjectDefinition OiCraftVitaShot { get; } = new(
        Name: "DA_OI_Unlock_CraftVitaShot",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Unlocks/CraftVitaShot/DA_OI_Unlock_CraftVitaShot",
        DevelopmentAvailability: 2,
        Tags: [
            "Item.Flag.Unlock",
            "Item.Flag.Persistent",
            "Online.Release.Base",
        ],
        PersistenceDataAssetPath: null);

    /// <summary><c>DA_UIMetaData_Unlock_CraftVerticalGripIII</c>.</summary>
    public static OnlineItemBatch22MetaDataDefinition UiCraftVerticalGripIII { get; } = new(
        Name: "DA_UIMetaData_Unlock_CraftVerticalGripIII",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Unlocks/CraftVerticalGripIII/DA_UIMetaData_Unlock_CraftVerticalGripIII",
        UnlockDescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_Inventory.ST_Inventory",
        UnlockDescriptionKey: "ID_INVENTORY_MISSING_RECIPE",
        UnlockDescriptionSource: null,
        PersistenceDataAssetPath: null,
        OuterMetaDataProperties: null);

    /// <summary><c>DA_Persistence_Unlock_CraftVerticalGripIII</c>.</summary>
    public static OnlineItemBatch22PersistenceDefinition PersistenceCraftVerticalGripIII { get; } = new(
        Name: "DA_Persistence_Unlock_CraftVerticalGripIII",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Unlocks/CraftVerticalGripIII/DA_Persistence_Unlock_CraftVerticalGripIII",
        IdentifierTag: "Online.Item.Unlock.CraftVerticalGripIII",
        AssetId: -895252912);

    /// <summary><c>DA_OI_Unlock_CraftVerticalGripIII</c>.</summary>
    public static OnlineItemBatch22ObjectDefinition OiCraftVerticalGripIII { get; } = new(
        Name: "DA_OI_Unlock_CraftVerticalGripIII",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Unlocks/CraftVerticalGripIII/DA_OI_Unlock_CraftVerticalGripIII",
        DevelopmentAvailability: 2,
        Tags: [
            "Item.Flag.Unlock",
            "Item.Flag.Persistent",
            "Online.Release.Base",
        ],
        PersistenceDataAssetPath: null);

    /// <summary><c>DA_UIMetaData_Unlock_CraftVerticalGripII</c>.</summary>
    public static OnlineItemBatch22MetaDataDefinition UiCraftVerticalGripII { get; } = new(
        Name: "DA_UIMetaData_Unlock_CraftVerticalGripII",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Unlocks/CraftVerticalGripII/DA_UIMetaData_Unlock_CraftVerticalGripII",
        UnlockDescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_Inventory.ST_Inventory",
        UnlockDescriptionKey: "ID_INVENTORY_MISSING_RECIPE",
        UnlockDescriptionSource: null,
        PersistenceDataAssetPath: null,
        OuterMetaDataProperties: null);

    /// <summary><c>DA_Persistence_Unlock_CraftVerticalGripII</c>.</summary>
    public static OnlineItemBatch22PersistenceDefinition PersistenceCraftVerticalGripII { get; } = new(
        Name: "DA_Persistence_Unlock_CraftVerticalGripII",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Unlocks/CraftVerticalGripII/DA_Persistence_Unlock_CraftVerticalGripII",
        IdentifierTag: "Online.Item.Unlock.CraftVerticalGripII",
        AssetId: 1429254806);

    /// <summary><c>DA_OI_Unlock_CraftVerticalGripII</c>.</summary>
    public static OnlineItemBatch22ObjectDefinition OiCraftVerticalGripII { get; } = new(
        Name: "DA_OI_Unlock_CraftVerticalGripII",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Unlocks/CraftVerticalGripII/DA_OI_Unlock_CraftVerticalGripII",
        DevelopmentAvailability: 2,
        Tags: [
            "Item.Flag.Unlock",
            "Item.Flag.Persistent",
            "Online.Release.Base",
        ],
        PersistenceDataAssetPath: null);

    /// <summary><c>DA_UIMetaData_Unlock_CraftVenator</c>.</summary>
    public static OnlineItemBatch22MetaDataDefinition UiCraftVenator { get; } = new(
        Name: "DA_UIMetaData_Unlock_CraftVenator",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Unlocks/CraftVenator/DA_UIMetaData_Unlock_CraftVenator",
        UnlockDescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_Inventory.ST_Inventory",
        UnlockDescriptionKey: "ID_INVENTORY_MISSING_RECIPE",
        UnlockDescriptionSource: null,
        PersistenceDataAssetPath: null,
        OuterMetaDataProperties: null);

    /// <summary><c>DA_Persistence_Unlock_CraftVenator</c>.</summary>
    public static OnlineItemBatch22PersistenceDefinition PersistenceCraftVenator { get; } = new(
        Name: "DA_Persistence_Unlock_CraftVenator",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Unlocks/CraftVenator/DA_Persistence_Unlock_CraftVenator",
        IdentifierTag: "Online.Item.Unlock.CraftVenator",
        AssetId: 1923878358);

    /// <summary><c>DA_OI_Unlock_CraftVenator</c>.</summary>
    public static OnlineItemBatch22ObjectDefinition OiCraftVenator { get; } = new(
        Name: "DA_OI_Unlock_CraftVenator",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Unlocks/CraftVenator/DA_OI_Unlock_CraftVenator",
        DevelopmentAvailability: 2,
        Tags: [
            "Item.Flag.Unlock",
            "Item.Flag.Persistent",
            "Online.Release.Base",
        ],
        PersistenceDataAssetPath: null);

    /// <summary><c>DA_UIMetaData_Unlock_CraftUtilityAugmentT3Smoke</c>.</summary>
    public static OnlineItemBatch22MetaDataDefinition UiCraftUtilityAugmentT3Smoke { get; } = new(
        Name: "DA_UIMetaData_Unlock_CraftUtilityAugmentT3Smoke",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Unlocks/CraftUtilityAugmentT3Smoke/DA_UIMetaData_Unlock_CraftUtilityAugmentT3Smoke",
        UnlockDescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_Inventory.ST_Inventory",
        UnlockDescriptionKey: "ID_INVENTORY_MISSING_RECIPE",
        UnlockDescriptionSource: null,
        PersistenceDataAssetPath: null,
        OuterMetaDataProperties: null);

    /// <summary><c>DA_Persistence_Unlock_CraftUtilityAugmentT3Smoke</c>.</summary>
    public static OnlineItemBatch22PersistenceDefinition PersistenceCraftUtilityAugmentT3Smoke { get; } = new(
        Name: "DA_Persistence_Unlock_CraftUtilityAugmentT3Smoke",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Unlocks/CraftUtilityAugmentT3Smoke/DA_Persistence_Unlock_CraftUtilityAugmentT3Smoke",
        IdentifierTag: "Online.Item.Unlock.CraftUtilityAugmentT3Smoke",
        AssetId: 28032992);

    /// <summary>All eight extracted <c>DA_OI_Unlock_Craft*</c> definitions in batch 22.</summary>
    public static ImmutableArray<OnlineItemBatch22ObjectDefinition> Objects { get; } = [
        OiCraftWolfPack,
        OiCraftWhiteFlag,
        OiCraftVulcano,
        OiCraftVitaSpray,
        OiCraftVitaShot,
        OiCraftVerticalGripIII,
        OiCraftVerticalGripII,
        OiCraftVenator,
    ];

    /// <summary>All nine extracted <c>DA_Persistence_Unlock_Craft*</c> definitions in batch 22.</summary>
    public static ImmutableArray<OnlineItemBatch22PersistenceDefinition> Persistence { get; } = [
        PersistenceCraftWolfPack,
        PersistenceCraftWhiteFlag,
        PersistenceCraftVulcano,
        PersistenceCraftVitaSpray,
        PersistenceCraftVitaShot,
        PersistenceCraftVerticalGripIII,
        PersistenceCraftVerticalGripII,
        PersistenceCraftVenator,
        PersistenceCraftUtilityAugmentT3Smoke,
    ];

    /// <summary>All eight extracted <c>DA_UIMetaData_Unlock_Craft*</c> definitions in batch 22.</summary>
    public static ImmutableArray<OnlineItemBatch22MetaDataDefinition> MetaData { get; } = [
        UiCraftWhiteFlag,
        UiCraftVulcano,
        UiCraftVitaSpray,
        UiCraftVitaShot,
        UiCraftVerticalGripIII,
        UiCraftVerticalGripII,
        UiCraftVenator,
        UiCraftUtilityAugmentT3Smoke,
    ];
}
