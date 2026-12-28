using System.Collections.Immutable;

namespace Ares.Structs.Game.Inventory;

/// <summary>Verified cooked properties for a <c>DA_OI_OutpostFurnitureRecipeUnlock_*</c> asset in online items batch 28.</summary>
public sealed record OnlineItemBatch28ObjectDefinition(
    string Name,
    string DataAssetPackage,
    int DevelopmentAvailability,
    ImmutableArray<string> Tags,
    string? PersistenceDataAssetPath);

/// <summary>Verified cooked properties for a <c>DA_Persistence_OutpostFurnitureRecipeUnlock_*</c> asset in online items batch 28.</summary>
public sealed record OnlineItemBatch28PersistenceDefinition(
    string Name,
    string DataAssetPackage,
    string IdentifierTag,
    int AssetId);

/// <summary>
/// Verified cooked properties for a nested <c>UIUnlockMetaDataItem_0</c> export inside a
/// <c>DA_UIMetaData_OutpostFurnitureRecipeUnlock_*</c> package in online items batch 28.
/// Undecoded outer exports, unresolved references, and empty <c>Source</c> strings remain <c>null</c>.
/// </summary>
public sealed record OnlineItemBatch28MetaDataDefinition(
    string Name,
    string DataAssetPackage,
    string? UnlockDescriptionNamespace,
    string? UnlockDescriptionKey,
    string? UnlockDescriptionSource,
    string? PersistenceDataAssetPath,
    string? OuterMetaDataProperties);

/// <summary>
/// Online item outpost furniture recipe unlock definitions (batch 28, 25 packages / 34 exports) extracted from cooked
/// Arc Raiders 2.3.0 (UE 5.7.4, CL1438640) assets. Absent (including <c>Wardrobe_01_C</c> OI/persistence),
/// empty, or unresolved fields remain explicitly <c>null</c>.
/// </summary>
public static class OnlineItemsBatch28Catalog
{
    private static readonly ImmutableArray<string> s_sharedTags =
    [
        "Item.Flag.Unlock",
        "Item.Flag.Persistent",
        "Outpost.ItemType.Unlock",
        "Online.Release.2.0",
    ];

    private const string SharedDescriptionNamespace = "/Game/Pioneer/UI/Localization/ST_Inventory.ST_Inventory";
    private const string SharedDescriptionKey = "ID_INVENTORY_MISSING_FURNITUREBLUEPRINT";

    /// <summary><c>DA_UIMetaData_OutpostFurnitureRecipeUnlock_Wardrobe_01_C</c> (no OI/persistence package in batch 28).</summary>
    public static OnlineItemBatch28MetaDataDefinition UiWardrobe01C { get; } = new(
        Name: "DA_UIMetaData_OutpostFurnitureRecipeUnlock_Wardrobe_01_C",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Outpost/Unlocks/Wardrobe_01_C/DA_UIMetaData_OutpostFurnitureRecipeUnlock_Wardrobe_01_C",
        UnlockDescriptionNamespace: SharedDescriptionNamespace,
        UnlockDescriptionKey: SharedDescriptionKey,
        UnlockDescriptionSource: null,
        PersistenceDataAssetPath: null,
        OuterMetaDataProperties: null);

    /// <summary><c>DA_OI_OutpostFurnitureRecipeUnlock_Wardrobe_01_D</c>.</summary>
    public static OnlineItemBatch28ObjectDefinition OiWardrobe01D { get; } = new(
        Name: "DA_OI_OutpostFurnitureRecipeUnlock_Wardrobe_01_D",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Outpost/Unlocks/Wardrobe_01_D/DA_OI_OutpostFurnitureRecipeUnlock_Wardrobe_01_D",
        DevelopmentAvailability: 2,
        Tags: s_sharedTags,
        PersistenceDataAssetPath: null);

    /// <summary><c>DA_Persistence_OutpostFurnitureRecipeUnlock_Wardrobe_01_D</c>.</summary>
    public static OnlineItemBatch28PersistenceDefinition PersistenceWardrobe01D { get; } = new(
        Name: "DA_Persistence_OutpostFurnitureRecipeUnlock_Wardrobe_01_D",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Outpost/Unlocks/Wardrobe_01_D/DA_Persistence_OutpostFurnitureRecipeUnlock_Wardrobe_01_D",
        IdentifierTag: "Online.Item.Unlock.OutpostFurniture.Wardrobe_01_D",
        AssetId: 1396883569);

    /// <summary><c>DA_UIMetaData_OutpostFurnitureRecipeUnlock_Wardrobe_01_D</c>.</summary>
    public static OnlineItemBatch28MetaDataDefinition UiWardrobe01D { get; } = new(
        Name: "DA_UIMetaData_OutpostFurnitureRecipeUnlock_Wardrobe_01_D",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Outpost/Unlocks/Wardrobe_01_D/DA_UIMetaData_OutpostFurnitureRecipeUnlock_Wardrobe_01_D",
        UnlockDescriptionNamespace: SharedDescriptionNamespace,
        UnlockDescriptionKey: SharedDescriptionKey,
        UnlockDescriptionSource: null,
        PersistenceDataAssetPath: null,
        OuterMetaDataProperties: null);

    /// <summary><c>DA_OI_OutpostFurnitureRecipeUnlock_WeaponDisplay_01_A</c>.</summary>
    public static OnlineItemBatch28ObjectDefinition OiWeaponDisplay01A { get; } = new(
        Name: "DA_OI_OutpostFurnitureRecipeUnlock_WeaponDisplay_01_A",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Outpost/Unlocks/WeaponDisplay_01_A/DA_OI_OutpostFurnitureRecipeUnlock_WeaponDisplay_01_A",
        DevelopmentAvailability: 2,
        Tags: s_sharedTags,
        PersistenceDataAssetPath: null);

    /// <summary><c>DA_Persistence_OutpostFurnitureRecipeUnlock_WeaponDisplay_01_A</c>.</summary>
    public static OnlineItemBatch28PersistenceDefinition PersistenceWeaponDisplay01A { get; } = new(
        Name: "DA_Persistence_OutpostFurnitureRecipeUnlock_WeaponDisplay_01_A",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Outpost/Unlocks/WeaponDisplay_01_A/DA_Persistence_OutpostFurnitureRecipeUnlock_WeaponDisplay_01_A",
        IdentifierTag: "Online.Item.Unlock.OutpostFurniture.WeaponDisplay_01_A",
        AssetId: -673273289);

    /// <summary><c>DA_UIMetaData_OutpostFurnitureRecipeUnlock_WeaponDisplay_01_A</c>.</summary>
    public static OnlineItemBatch28MetaDataDefinition UiWeaponDisplay01A { get; } = new(
        Name: "DA_UIMetaData_OutpostFurnitureRecipeUnlock_WeaponDisplay_01_A",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Outpost/Unlocks/WeaponDisplay_01_A/DA_UIMetaData_OutpostFurnitureRecipeUnlock_WeaponDisplay_01_A",
        UnlockDescriptionNamespace: SharedDescriptionNamespace,
        UnlockDescriptionKey: SharedDescriptionKey,
        UnlockDescriptionSource: null,
        PersistenceDataAssetPath: null,
        OuterMetaDataProperties: null);

    /// <summary><c>DA_OI_OutpostFurnitureRecipeUnlock_WeaponDisplay_01_B</c>.</summary>
    public static OnlineItemBatch28ObjectDefinition OiWeaponDisplay01B { get; } = new(
        Name: "DA_OI_OutpostFurnitureRecipeUnlock_WeaponDisplay_01_B",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Outpost/Unlocks/WeaponDisplay_01_B/DA_OI_OutpostFurnitureRecipeUnlock_WeaponDisplay_01_B",
        DevelopmentAvailability: 2,
        Tags: s_sharedTags,
        PersistenceDataAssetPath: null);

    /// <summary><c>DA_Persistence_OutpostFurnitureRecipeUnlock_WeaponDisplay_01_B</c>.</summary>
    public static OnlineItemBatch28PersistenceDefinition PersistenceWeaponDisplay01B { get; } = new(
        Name: "DA_Persistence_OutpostFurnitureRecipeUnlock_WeaponDisplay_01_B",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Outpost/Unlocks/WeaponDisplay_01_B/DA_Persistence_OutpostFurnitureRecipeUnlock_WeaponDisplay_01_B",
        IdentifierTag: "Online.Item.Unlock.OutpostFurniture.WeaponDisplay_01_B",
        AssetId: 2134591143);

    /// <summary><c>DA_UIMetaData_OutpostFurnitureRecipeUnlock_WeaponDisplay_01_B</c>.</summary>
    public static OnlineItemBatch28MetaDataDefinition UiWeaponDisplay01B { get; } = new(
        Name: "DA_UIMetaData_OutpostFurnitureRecipeUnlock_WeaponDisplay_01_B",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Outpost/Unlocks/WeaponDisplay_01_B/DA_UIMetaData_OutpostFurnitureRecipeUnlock_WeaponDisplay_01_B",
        UnlockDescriptionNamespace: SharedDescriptionNamespace,
        UnlockDescriptionKey: SharedDescriptionKey,
        UnlockDescriptionSource: null,
        PersistenceDataAssetPath: null,
        OuterMetaDataProperties: null);

    /// <summary><c>DA_OI_OutpostFurnitureRecipeUnlock_WeaponDisplay_01_C</c>.</summary>
    public static OnlineItemBatch28ObjectDefinition OiWeaponDisplay01C { get; } = new(
        Name: "DA_OI_OutpostFurnitureRecipeUnlock_WeaponDisplay_01_C",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Outpost/Unlocks/WeaponDisplay_01_C/DA_OI_OutpostFurnitureRecipeUnlock_WeaponDisplay_01_C",
        DevelopmentAvailability: 2,
        Tags: s_sharedTags,
        PersistenceDataAssetPath: null);

    /// <summary><c>DA_Persistence_OutpostFurnitureRecipeUnlock_WeaponDisplay_01_C</c>.</summary>
    public static OnlineItemBatch28PersistenceDefinition PersistenceWeaponDisplay01C { get; } = new(
        Name: "DA_Persistence_OutpostFurnitureRecipeUnlock_WeaponDisplay_01_C",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Outpost/Unlocks/WeaponDisplay_01_C/DA_Persistence_OutpostFurnitureRecipeUnlock_WeaponDisplay_01_C",
        IdentifierTag: "Online.Item.Unlock.OutpostFurniture.WeaponDisplay_01_C",
        AssetId: 802445451);

    /// <summary><c>DA_UIMetaData_OutpostFurnitureRecipeUnlock_WeaponDisplay_01_C</c>.</summary>
    public static OnlineItemBatch28MetaDataDefinition UiWeaponDisplay01C { get; } = new(
        Name: "DA_UIMetaData_OutpostFurnitureRecipeUnlock_WeaponDisplay_01_C",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Outpost/Unlocks/WeaponDisplay_01_C/DA_UIMetaData_OutpostFurnitureRecipeUnlock_WeaponDisplay_01_C",
        UnlockDescriptionNamespace: SharedDescriptionNamespace,
        UnlockDescriptionKey: SharedDescriptionKey,
        UnlockDescriptionSource: null,
        PersistenceDataAssetPath: null,
        OuterMetaDataProperties: null);

    /// <summary><c>DA_OI_OutpostFurnitureRecipeUnlock_WeatherMonitor_01_Chair</c>.</summary>
    public static OnlineItemBatch28ObjectDefinition OiWeatherMonitor01Chair { get; } = new(
        Name: "DA_OI_OutpostFurnitureRecipeUnlock_WeatherMonitor_01_Chair",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Outpost/Unlocks/WeatherMonitor_01_Chair/DA_OI_OutpostFurnitureRecipeUnlock_WeatherMonitor_01_Chair",
        DevelopmentAvailability: 2,
        Tags: s_sharedTags,
        PersistenceDataAssetPath: null);

    /// <summary><c>DA_Persistence_OutpostFurnitureRecipeUnlock_WeatherMonitor_01_Chair</c>.</summary>
    public static OnlineItemBatch28PersistenceDefinition PersistenceWeatherMonitor01Chair { get; } = new(
        Name: "DA_Persistence_OutpostFurnitureRecipeUnlock_WeatherMonitor_01_Chair",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Outpost/Unlocks/WeatherMonitor_01_Chair/DA_Persistence_OutpostFurnitureRecipeUnlock_WeatherMonitor_01_Chair",
        IdentifierTag: "Online.Item.Unlock.OutpostFurniture.WeatherMonitor_01_Chair",
        AssetId: 1538576457);

    /// <summary><c>DA_UIMetaData_OutpostFurnitureRecipeUnlock_WeatherMonitor_01_Chair</c>.</summary>
    public static OnlineItemBatch28MetaDataDefinition UiWeatherMonitor01Chair { get; } = new(
        Name: "DA_UIMetaData_OutpostFurnitureRecipeUnlock_WeatherMonitor_01_Chair",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Outpost/Unlocks/WeatherMonitor_01_Chair/DA_UIMetaData_OutpostFurnitureRecipeUnlock_WeatherMonitor_01_Chair",
        UnlockDescriptionNamespace: SharedDescriptionNamespace,
        UnlockDescriptionKey: SharedDescriptionKey,
        UnlockDescriptionSource: null,
        PersistenceDataAssetPath: null,
        OuterMetaDataProperties: null);

    /// <summary><c>DA_OI_OutpostFurnitureRecipeUnlock_WeatherMonitor_01_Table</c>.</summary>
    public static OnlineItemBatch28ObjectDefinition OiWeatherMonitor01Table { get; } = new(
        Name: "DA_OI_OutpostFurnitureRecipeUnlock_WeatherMonitor_01_Table",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Outpost/Unlocks/WeatherMonitor_01_Table/DA_OI_OutpostFurnitureRecipeUnlock_WeatherMonitor_01_Table",
        DevelopmentAvailability: 2,
        Tags: s_sharedTags,
        PersistenceDataAssetPath: null);

    /// <summary><c>DA_Persistence_OutpostFurnitureRecipeUnlock_WeatherMonitor_01_Table</c>.</summary>
    public static OnlineItemBatch28PersistenceDefinition PersistenceWeatherMonitor01Table { get; } = new(
        Name: "DA_Persistence_OutpostFurnitureRecipeUnlock_WeatherMonitor_01_Table",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Outpost/Unlocks/WeatherMonitor_01_Table/DA_Persistence_OutpostFurnitureRecipeUnlock_WeatherMonitor_01_Table",
        IdentifierTag: "Online.Item.Unlock.OutpostFurniture.WeatherMonitor_01_Table",
        AssetId: 1542355723);

    /// <summary><c>DA_UIMetaData_OutpostFurnitureRecipeUnlock_WeatherMonitor_01_Table</c>.</summary>
    public static OnlineItemBatch28MetaDataDefinition UiWeatherMonitor01Table { get; } = new(
        Name: "DA_UIMetaData_OutpostFurnitureRecipeUnlock_WeatherMonitor_01_Table",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Outpost/Unlocks/WeatherMonitor_01_Table/DA_UIMetaData_OutpostFurnitureRecipeUnlock_WeatherMonitor_01_Table",
        UnlockDescriptionNamespace: SharedDescriptionNamespace,
        UnlockDescriptionKey: SharedDescriptionKey,
        UnlockDescriptionSource: null,
        PersistenceDataAssetPath: null,
        OuterMetaDataProperties: null);

    /// <summary><c>DA_OI_OutpostFurnitureRecipeUnlock_Wrh_Chair_01_A</c>.</summary>
    public static OnlineItemBatch28ObjectDefinition OiWrhChair01A { get; } = new(
        Name: "DA_OI_OutpostFurnitureRecipeUnlock_Wrh_Chair_01_A",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Outpost/Unlocks/Wrh_Chair_01_A/DA_OI_OutpostFurnitureRecipeUnlock_Wrh_Chair_01_A",
        DevelopmentAvailability: 2,
        Tags: s_sharedTags,
        PersistenceDataAssetPath: null);

    /// <summary><c>DA_Persistence_OutpostFurnitureRecipeUnlock_Wrh_Chair_01_A</c>.</summary>
    public static OnlineItemBatch28PersistenceDefinition PersistenceWrhChair01A { get; } = new(
        Name: "DA_Persistence_OutpostFurnitureRecipeUnlock_Wrh_Chair_01_A",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Outpost/Unlocks/Wrh_Chair_01_A/DA_Persistence_OutpostFurnitureRecipeUnlock_Wrh_Chair_01_A",
        IdentifierTag: "Online.Item.Unlock.OutpostFurniture.Wrh_Chair_01_A",
        AssetId: 1902134266);

    /// <summary><c>DA_UIMetaData_OutpostFurnitureRecipeUnlock_Wrh_Chair_01_A</c>.</summary>
    public static OnlineItemBatch28MetaDataDefinition UiWrhChair01A { get; } = new(
        Name: "DA_UIMetaData_OutpostFurnitureRecipeUnlock_Wrh_Chair_01_A",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Outpost/Unlocks/Wrh_Chair_01_A/DA_UIMetaData_OutpostFurnitureRecipeUnlock_Wrh_Chair_01_A",
        UnlockDescriptionNamespace: SharedDescriptionNamespace,
        UnlockDescriptionKey: SharedDescriptionKey,
        UnlockDescriptionSource: null,
        PersistenceDataAssetPath: null,
        OuterMetaDataProperties: null);

    /// <summary><c>DA_OI_OutpostFurnitureRecipeUnlock_Wrh_Drawers_01_A</c>.</summary>
    public static OnlineItemBatch28ObjectDefinition OiWrhDrawers01A { get; } = new(
        Name: "DA_OI_OutpostFurnitureRecipeUnlock_Wrh_Drawers_01_A",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Outpost/Unlocks/Wrh_Drawers_01_A/DA_OI_OutpostFurnitureRecipeUnlock_Wrh_Drawers_01_A",
        DevelopmentAvailability: 2,
        Tags: s_sharedTags,
        PersistenceDataAssetPath: null);

    /// <summary><c>DA_Persistence_OutpostFurnitureRecipeUnlock_Wrh_Drawers_01_A</c>.</summary>
    public static OnlineItemBatch28PersistenceDefinition PersistenceWrhDrawers01A { get; } = new(
        Name: "DA_Persistence_OutpostFurnitureRecipeUnlock_Wrh_Drawers_01_A",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Outpost/Unlocks/Wrh_Drawers_01_A/DA_Persistence_OutpostFurnitureRecipeUnlock_Wrh_Drawers_01_A",
        IdentifierTag: "Online.Item.Unlock.OutpostFurniture.Wrh_Drawers_01_A",
        AssetId: -1179669386);

    /// <summary><c>DA_UIMetaData_OutpostFurnitureRecipeUnlock_Wrh_Drawers_01_A</c>.</summary>
    public static OnlineItemBatch28MetaDataDefinition UiWrhDrawers01A { get; } = new(
        Name: "DA_UIMetaData_OutpostFurnitureRecipeUnlock_Wrh_Drawers_01_A",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Outpost/Unlocks/Wrh_Drawers_01_A/DA_UIMetaData_OutpostFurnitureRecipeUnlock_Wrh_Drawers_01_A",
        UnlockDescriptionNamespace: SharedDescriptionNamespace,
        UnlockDescriptionKey: SharedDescriptionKey,
        UnlockDescriptionSource: null,
        PersistenceDataAssetPath: null,
        OuterMetaDataProperties: null);

    /// <summary>All 8 extracted <c>DA_OI_OutpostFurnitureRecipeUnlock_*</c> definitions in batch 28.</summary>
    public static ImmutableArray<OnlineItemBatch28ObjectDefinition> ObjectEntries { get; } =
    [
        OiWardrobe01D,
        OiWeaponDisplay01A,
        OiWeaponDisplay01B,
        OiWeaponDisplay01C,
        OiWeatherMonitor01Chair,
        OiWeatherMonitor01Table,
        OiWrhChair01A,
        OiWrhDrawers01A,
    ];

    /// <summary>All 8 extracted <c>DA_Persistence_OutpostFurnitureRecipeUnlock_*</c> definitions in batch 28.</summary>
    public static ImmutableArray<OnlineItemBatch28PersistenceDefinition> PersistenceEntries { get; } =
    [
        PersistenceWardrobe01D,
        PersistenceWeaponDisplay01A,
        PersistenceWeaponDisplay01B,
        PersistenceWeaponDisplay01C,
        PersistenceWeatherMonitor01Chair,
        PersistenceWeatherMonitor01Table,
        PersistenceWrhChair01A,
        PersistenceWrhDrawers01A,
    ];

    /// <summary>All 9 extracted <c>DA_UIMetaData_OutpostFurnitureRecipeUnlock_*</c> definitions in batch 28.</summary>
    public static ImmutableArray<OnlineItemBatch28MetaDataDefinition> MetaDataEntries { get; } =
    [
        UiWardrobe01C,
        UiWardrobe01D,
        UiWeaponDisplay01A,
        UiWeaponDisplay01B,
        UiWeaponDisplay01C,
        UiWeatherMonitor01Chair,
        UiWeatherMonitor01Table,
        UiWrhChair01A,
        UiWrhDrawers01A,
    ];
}
