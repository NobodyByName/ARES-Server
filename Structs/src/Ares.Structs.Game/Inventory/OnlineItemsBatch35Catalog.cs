using System.Collections.Immutable;

namespace Ares.Structs.Game.Inventory;

/// <summary>Verified cooked properties for a <c>DA_Persistence_Unlock_*</c> asset in online items batch 35.</summary>
public sealed record OnlineItemBatch35PersistenceDefinition(
    string Name,
    string DataAssetPackage,
    string IdentifierTag,
    int AssetId);

/// <summary>Verified cooked properties for a <c>DA_OI_Unlock_*</c> asset in online items batch 35.</summary>
public sealed record OnlineItemBatch35ObjectDefinition(
    string Name,
    string DataAssetPackage,
    int DevelopmentAvailability,
    ImmutableArray<string> Tags,
    string? PersistenceDataAssetPath);

/// <summary>
/// Verified cooked properties for a nested <c>UIUnlockMetaDataItem_0</c> export inside a
/// <c>DA_UIMetaData_Unlock_*</c> package in online items batch 35. Undecoded outer exports, unresolved
/// import references, and empty localized source strings remain explicitly <c>null</c>.
/// </summary>
public sealed record OnlineItemBatch35MetaDataDefinition(
    string Name,
    string DataAssetPackage,
    string UnlockDescriptionNamespace,
    string UnlockDescriptionKey,
    string? UnlockDescriptionSource,
    string? PersistenceDataAssetPath,
    string? OuterMetaDataProperties);

/// <summary>
/// Online item unlock definitions (batch 35, 25 packages / 33 exports) extracted
/// from cooked Arc Raiders 2.3.0 (UE 5.7.4, CL1438640) assets. Undecoded, absent, unresolved, or
/// empty fields remain explicitly <c>null</c>.
/// </summary>
public static class OnlineItemsBatch35Catalog
{
    /// <summary><c>DA_Persistence_Unlock_CraftHullcracker</c>.</summary>
    public static OnlineItemBatch35PersistenceDefinition PersistenceCraftHullcracker { get; } = new(
        Name: "DA_Persistence_Unlock_CraftHullcracker",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Unlocks/CraftHullcracker/DA_Persistence_Unlock_CraftHullcracker",
        IdentifierTag: "Online.Item.Unlock.CraftHullcracker",
        AssetId: 59893416);

    /// <summary><c>DA_UIMetaData_Unlock_CraftHullcracker</c>.</summary>
    public static OnlineItemBatch35MetaDataDefinition UiCraftHullcracker { get; } = new(
        Name: "DA_UIMetaData_Unlock_CraftHullcracker",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Unlocks/CraftHullcracker/DA_UIMetaData_Unlock_CraftHullcracker",
        UnlockDescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_Inventory.ST_Inventory",
        UnlockDescriptionKey: "ID_INVENTORY_MISSING_RECIPE",
        UnlockDescriptionSource: null,
        PersistenceDataAssetPath: null,
        OuterMetaDataProperties: null);

    /// <summary><c>DA_OI_Unlock_CraftIlToro</c>.</summary>
    public static OnlineItemBatch35ObjectDefinition OiCraftIlToro { get; } = new(
        Name: "DA_OI_Unlock_CraftIlToro",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Unlocks/CraftIlToro/DA_OI_Unlock_CraftIlToro",
        DevelopmentAvailability: 2,
        Tags: [
            "Item.Flag.Unlock",
            "Item.Flag.Persistent",
            "Online.Release.Base",
        ],
        PersistenceDataAssetPath: null);

    /// <summary><c>DA_Persistence_Unlock_CraftIlToro</c>.</summary>
    public static OnlineItemBatch35PersistenceDefinition PersistenceCraftIlToro { get; } = new(
        Name: "DA_Persistence_Unlock_CraftIlToro",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Unlocks/CraftIlToro/DA_Persistence_Unlock_CraftIlToro",
        IdentifierTag: "Online.Item.Unlock.CraftIlToro",
        AssetId: 1936847679);

    /// <summary><c>DA_UIMetaData_Unlock_CraftIlToro</c>.</summary>
    public static OnlineItemBatch35MetaDataDefinition UiCraftIlToro { get; } = new(
        Name: "DA_UIMetaData_Unlock_CraftIlToro",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Unlocks/CraftIlToro/DA_UIMetaData_Unlock_CraftIlToro",
        UnlockDescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_Inventory.ST_Inventory",
        UnlockDescriptionKey: "ID_INVENTORY_MISSING_RECIPE",
        UnlockDescriptionSource: null,
        PersistenceDataAssetPath: null,
        OuterMetaDataProperties: null);

    /// <summary><c>DA_OI_Unlock_CraftImpulseMine</c>.</summary>
    public static OnlineItemBatch35ObjectDefinition OiCraftImpulseMine { get; } = new(
        Name: "DA_OI_Unlock_CraftImpulseMine",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Unlocks/CraftImpulseMine/DA_OI_Unlock_CraftImpulseMine",
        DevelopmentAvailability: 2,
        Tags: [
            "Item.Flag.Unlock",
            "Item.Flag.Persistent",
            "Online.Release.Base",
        ],
        PersistenceDataAssetPath: null);

    /// <summary><c>DA_Persistence_Unlock_CraftImpulseMine</c>.</summary>
    public static OnlineItemBatch35PersistenceDefinition PersistenceCraftImpulseMine { get; } = new(
        Name: "DA_Persistence_Unlock_CraftImpulseMine",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Unlocks/CraftImpulseMine/DA_Persistence_Unlock_CraftImpulseMine",
        IdentifierTag: "Online.Item.Unlock.CraftImpulseMine",
        AssetId: -937208525);

    /// <summary><c>DA_UIMetaData_Unlock_CraftImpulseMine</c>.</summary>
    public static OnlineItemBatch35MetaDataDefinition UiCraftImpulseMine { get; } = new(
        Name: "DA_UIMetaData_Unlock_CraftImpulseMine",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Unlocks/CraftImpulseMine/DA_UIMetaData_Unlock_CraftImpulseMine",
        UnlockDescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_Inventory.ST_Inventory",
        UnlockDescriptionKey: "ID_INVENTORY_MISSING_RECIPE",
        UnlockDescriptionSource: null,
        PersistenceDataAssetPath: null,
        OuterMetaDataProperties: null);

    /// <summary><c>DA_OI_Unlock_CraftJoltMine</c>.</summary>
    public static OnlineItemBatch35ObjectDefinition OiCraftJoltMine { get; } = new(
        Name: "DA_OI_Unlock_CraftJoltMine",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Unlocks/CraftJoltMine/DA_OI_Unlock_CraftJoltMine",
        DevelopmentAvailability: 2,
        Tags: [
            "Item.Flag.Unlock",
            "Item.Flag.Persistent",
            "Online.Release.Base",
        ],
        PersistenceDataAssetPath: null);

    /// <summary><c>DA_Persistence_Unlock_CraftJoltMine</c>.</summary>
    public static OnlineItemBatch35PersistenceDefinition PersistenceCraftJoltMine { get; } = new(
        Name: "DA_Persistence_Unlock_CraftJoltMine",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Unlocks/CraftJoltMine/DA_Persistence_Unlock_CraftJoltMine",
        IdentifierTag: "Online.Item.Unlock.CraftJoltMine",
        AssetId: 1736836885);

    /// <summary><c>DA_UIMetaData_Unlock_CraftJoltMine</c>.</summary>
    public static OnlineItemBatch35MetaDataDefinition UiCraftJoltMine { get; } = new(
        Name: "DA_UIMetaData_Unlock_CraftJoltMine",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Unlocks/CraftJoltMine/DA_UIMetaData_Unlock_CraftJoltMine",
        UnlockDescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_Inventory.ST_Inventory",
        UnlockDescriptionKey: "ID_INVENTORY_MISSING_RECIPE",
        UnlockDescriptionSource: null,
        PersistenceDataAssetPath: null,
        OuterMetaDataProperties: null);

    /// <summary><c>DA_OI_Unlock_CraftJumpMine</c>.</summary>
    public static OnlineItemBatch35ObjectDefinition OiCraftJumpMine { get; } = new(
        Name: "DA_OI_Unlock_CraftJumpMine",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Unlocks/CraftJumpMine/DA_OI_Unlock_CraftJumpMine",
        DevelopmentAvailability: 2,
        Tags: [
            "Item.Flag.Unlock",
            "Item.Flag.Persistent",
            "Online.Release.Base",
        ],
        PersistenceDataAssetPath: null);

    /// <summary><c>DA_Persistence_Unlock_CraftJumpMine</c>.</summary>
    public static OnlineItemBatch35PersistenceDefinition PersistenceCraftJumpMine { get; } = new(
        Name: "DA_Persistence_Unlock_CraftJumpMine",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Unlocks/CraftJumpMine/DA_Persistence_Unlock_CraftJumpMine",
        IdentifierTag: "Online.Item.Unlock.CraftJumpMine",
        AssetId: -1295524363);

    /// <summary><c>DA_UIMetaData_Unlock_CraftJumpMine</c>.</summary>
    public static OnlineItemBatch35MetaDataDefinition UiCraftJumpMine { get; } = new(
        Name: "DA_UIMetaData_Unlock_CraftJumpMine",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Unlocks/CraftJumpMine/DA_UIMetaData_Unlock_CraftJumpMine",
        UnlockDescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_Inventory.ST_Inventory",
        UnlockDescriptionKey: "ID_INVENTORY_MISSING_RECIPE",
        UnlockDescriptionSource: null,
        PersistenceDataAssetPath: null,
        OuterMetaDataProperties: null);

    /// <summary><c>DA_OI_Unlock_CraftJupiter</c>.</summary>
    public static OnlineItemBatch35ObjectDefinition OiCraftJupiter { get; } = new(
        Name: "DA_OI_Unlock_CraftJupiter",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Unlocks/CraftJupiter/DA_OI_Unlock_CraftJupiter",
        DevelopmentAvailability: 2,
        Tags: [
            "Item.Flag.Unlock",
            "Item.Flag.Persistent",
            "Online.Release.Base",
        ],
        PersistenceDataAssetPath: null);

    /// <summary><c>DA_Persistence_Unlock_CraftJupiter</c>.</summary>
    public static OnlineItemBatch35PersistenceDefinition PersistenceCraftJupiter { get; } = new(
        Name: "DA_Persistence_Unlock_CraftJupiter",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Unlocks/CraftJupiter/DA_Persistence_Unlock_CraftJupiter",
        IdentifierTag: "Online.Item.Unlock.CraftJupiter",
        AssetId: 1881542680);

    /// <summary><c>DA_UIMetaData_Unlock_CraftJupiter</c>.</summary>
    public static OnlineItemBatch35MetaDataDefinition UiCraftJupiter { get; } = new(
        Name: "DA_UIMetaData_Unlock_CraftJupiter",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Unlocks/CraftJupiter/DA_UIMetaData_Unlock_CraftJupiter",
        UnlockDescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_Inventory.ST_Inventory",
        UnlockDescriptionKey: "ID_INVENTORY_MISSING_RECIPE",
        UnlockDescriptionSource: null,
        PersistenceDataAssetPath: null,
        OuterMetaDataProperties: null);

    /// <summary><c>DA_OI_Unlock_CraftLauncherAntiARCSingleShot01</c>.</summary>
    public static OnlineItemBatch35ObjectDefinition OiCraftLauncherAntiArcSingleShot01 { get; } = new(
        Name: "DA_OI_Unlock_CraftLauncherAntiARCSingleShot01",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Unlocks/CraftLauncherAntiARCSingleShot01/DA_OI_Unlock_CraftLauncherAntiARCSingleShot01",
        DevelopmentAvailability: 2,
        Tags: [
            "Item.Flag.Unlock",
            "Item.Flag.Persistent",
            "Online.Release.1.29",
        ],
        PersistenceDataAssetPath: null);

    /// <summary><c>DA_Persistence_Unlock_CraftLauncherAntiARCSingleShot01</c>.</summary>
    public static OnlineItemBatch35PersistenceDefinition PersistenceCraftLauncherAntiArcSingleShot01 { get; } = new(
        Name: "DA_Persistence_Unlock_CraftLauncherAntiARCSingleShot01",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Unlocks/CraftLauncherAntiARCSingleShot01/DA_Persistence_Unlock_CraftLauncherAntiARCSingleShot01",
        IdentifierTag: "Online.Item.Unlock.CraftLauncherAntiARCSingleShot01",
        AssetId: -356971162);

    /// <summary><c>DA_UIMetaData_Unlock_CraftLauncherAntiARCSingleShot01</c>.</summary>
    public static OnlineItemBatch35MetaDataDefinition UiCraftLauncherAntiArcSingleShot01 { get; } = new(
        Name: "DA_UIMetaData_Unlock_CraftLauncherAntiARCSingleShot01",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Unlocks/CraftLauncherAntiARCSingleShot01/DA_UIMetaData_Unlock_CraftLauncherAntiARCSingleShot01",
        UnlockDescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_Inventory.ST_Inventory",
        UnlockDescriptionKey: "ID_INVENTORY_MISSING_RECIPE",
        UnlockDescriptionSource: null,
        PersistenceDataAssetPath: null,
        OuterMetaDataProperties: null);

    /// <summary><c>DA_OI_Unlock_CraftLightGunParts</c>.</summary>
    public static OnlineItemBatch35ObjectDefinition OiCraftLightGunParts { get; } = new(
        Name: "DA_OI_Unlock_CraftLightGunParts",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Unlocks/CraftLightGunParts/DA_OI_Unlock_CraftLightGunParts",
        DevelopmentAvailability: 2,
        Tags: [
            "Item.Flag.Unlock",
            "Item.Flag.Persistent",
            "Online.Release.Base",
        ],
        PersistenceDataAssetPath: null);

    /// <summary><c>DA_Persistence_Unlock_CraftLightGunParts</c>.</summary>
    public static OnlineItemBatch35PersistenceDefinition PersistenceCraftLightGunParts { get; } = new(
        Name: "DA_Persistence_Unlock_CraftLightGunParts",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Unlocks/CraftLightGunParts/DA_Persistence_Unlock_CraftLightGunParts",
        IdentifierTag: "Online.Item.Unlock.CraftLightGunParts",
        AssetId: 175876657);

    /// <summary><c>DA_UIMetaData_Unlock_CraftLightGunParts</c>.</summary>
    public static OnlineItemBatch35MetaDataDefinition UiCraftLightGunParts { get; } = new(
        Name: "DA_UIMetaData_Unlock_CraftLightGunParts",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Unlocks/CraftLightGunParts/DA_UIMetaData_Unlock_CraftLightGunParts",
        UnlockDescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_Inventory.ST_Inventory",
        UnlockDescriptionKey: "ID_INVENTORY_MISSING_RECIPE",
        UnlockDescriptionSource: null,
        PersistenceDataAssetPath: null,
        OuterMetaDataProperties: null);

    /// <summary><c>DA_OI_Unlock_CraftLightweightStock</c>.</summary>
    public static OnlineItemBatch35ObjectDefinition OiCraftLightweightStock { get; } = new(
        Name: "DA_OI_Unlock_CraftLightweightStock",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Unlocks/CraftLightweightStock/DA_OI_Unlock_CraftLightweightStock",
        DevelopmentAvailability: 2,
        Tags: [
            "Item.Flag.Unlock",
            "Item.Flag.Persistent",
            "Online.Release.Base",
        ],
        PersistenceDataAssetPath: null);

    /// <summary><c>DA_Persistence_Unlock_CraftLightweightStock</c>.</summary>
    public static OnlineItemBatch35PersistenceDefinition PersistenceCraftLightweightStock { get; } = new(
        Name: "DA_Persistence_Unlock_CraftLightweightStock",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Unlocks/CraftLightweightStock/DA_Persistence_Unlock_CraftLightweightStock",
        IdentifierTag: "Online.Item.Unlock.CraftLightweightStock",
        AssetId: 651368508);

    /// <summary>All eight extracted <c>DA_OI_Unlock_*</c> definitions in batch 35.</summary>
    public static ImmutableArray<OnlineItemBatch35ObjectDefinition> Objects { get; } = [
        OiCraftIlToro,
        OiCraftImpulseMine,
        OiCraftJoltMine,
        OiCraftJumpMine,
        OiCraftJupiter,
        OiCraftLauncherAntiArcSingleShot01,
        OiCraftLightGunParts,
        OiCraftLightweightStock,
    ];

    /// <summary>All nine extracted <c>DA_Persistence_Unlock_*</c> definitions in batch 35.</summary>
    public static ImmutableArray<OnlineItemBatch35PersistenceDefinition> Persistence { get; } = [
        PersistenceCraftHullcracker,
        PersistenceCraftIlToro,
        PersistenceCraftImpulseMine,
        PersistenceCraftJoltMine,
        PersistenceCraftJumpMine,
        PersistenceCraftJupiter,
        PersistenceCraftLauncherAntiArcSingleShot01,
        PersistenceCraftLightGunParts,
        PersistenceCraftLightweightStock,
    ];

    /// <summary>All eight extracted <c>DA_UIMetaData_Unlock_*</c> definitions in batch 35.</summary>
    public static ImmutableArray<OnlineItemBatch35MetaDataDefinition> MetaData { get; } = [
        UiCraftHullcracker,
        UiCraftIlToro,
        UiCraftImpulseMine,
        UiCraftJoltMine,
        UiCraftJumpMine,
        UiCraftJupiter,
        UiCraftLauncherAntiArcSingleShot01,
        UiCraftLightGunParts,
    ];
}
