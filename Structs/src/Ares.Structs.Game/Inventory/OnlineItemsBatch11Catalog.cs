using System.Collections.Immutable;

namespace Ares.Structs.Game.Inventory;

/// <summary>Verified cooked properties for a <c>DA_Persistence_*</c> furniture unlock asset in online items batch 11.</summary>
public sealed record OnlineItemBatch11PersistenceDefinition(
    string Name,
    string DataAssetPackage,
    string IdentifierTag,
    int AssetId);

/// <summary>Verified cooked properties for a <c>DA_OI_*</c> furniture unlock asset in online items batch 11.</summary>
public sealed record OnlineItemBatch11ObjectDefinition(
    string Name,
    string DataAssetPackage,
    int DevelopmentAvailability,
    ImmutableArray<string> Tags,
    string? PersistenceDataAssetPath);

/// <summary>
/// Verified cooked properties for a nested <c>UIUnlockMetaDataItem_0</c> export inside a
/// <c>DA_UIMetaData_*</c> package in online items batch 11. Undecoded outer exports, unresolved
/// import references, and empty localized source strings remain explicitly <c>null</c>.
/// </summary>
public sealed record OnlineItemBatch11MetaDataDefinition(
    string Name,
    string DataAssetPackage,
    string UnlockDescriptionNamespace,
    string UnlockDescriptionKey,
    string? UnlockDescriptionSource,
    string? PersistenceDataAssetPath,
    string? OuterMetaDataProperties);

/// <summary>
/// Online item furniture recipe unlock definitions (batch 11, 25 packages / 34 exports) extracted
/// from cooked Arc Raiders 2.3.0 (UE 5.7.4, CL1438640) assets. Undecoded, absent, unresolved, or
/// empty fields remain explicitly <c>null</c>.
/// </summary>
public static class OnlineItemsBatch11Catalog
{
    /// <summary><c>DA_UIMetaData_OutpostFurnitureRecipeUnlock_Cmr_Table_02_A</c>.</summary>
    public static OnlineItemBatch11MetaDataDefinition UiCmrTable02A { get; } = new(
        Name: "DA_UIMetaData_OutpostFurnitureRecipeUnlock_Cmr_Table_02_A",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Outpost/Unlocks/Cmr_Table_02_A/DA_UIMetaData_OutpostFurnitureRecipeUnlock_Cmr_Table_02_A",
        UnlockDescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_Inventory.ST_Inventory",
        UnlockDescriptionKey: "ID_INVENTORY_MISSING_FURNITUREBLUEPRINT",
        UnlockDescriptionSource: null,
        PersistenceDataAssetPath: null,
        OuterMetaDataProperties: null);

    /// <summary><c>DA_OI_OutpostFurnitureRecipeUnlock_ConsoleChest_01_A</c>.</summary>
    public static OnlineItemBatch11ObjectDefinition OiConsoleChest01A { get; } = new(
        Name: "DA_OI_OutpostFurnitureRecipeUnlock_ConsoleChest_01_A",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Outpost/Unlocks/ConsoleChest_01_A/DA_OI_OutpostFurnitureRecipeUnlock_ConsoleChest_01_A",
        DevelopmentAvailability: 2,
        Tags: [
            "Item.Flag.Unlock",
            "Item.Flag.Persistent",
            "Outpost.ItemType.Unlock",
            "Online.Release.2.0",
        ],
        PersistenceDataAssetPath: null);

    /// <summary><c>DA_Persistence_OutpostFurnitureRecipeUnlock_ConsoleChest_01_A</c>.</summary>
    public static OnlineItemBatch11PersistenceDefinition PersistenceConsoleChest01A { get; } = new(
        Name: "DA_Persistence_OutpostFurnitureRecipeUnlock_ConsoleChest_01_A",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Outpost/Unlocks/ConsoleChest_01_A/DA_Persistence_OutpostFurnitureRecipeUnlock_ConsoleChest_01_A",
        IdentifierTag: "Online.Item.Unlock.OutpostFurniture.ConsoleChest_01_A",
        AssetId: -746684134);

    /// <summary><c>DA_UIMetaData_OutpostFurnitureRecipeUnlock_ConsoleChest_01_A</c>.</summary>
    public static OnlineItemBatch11MetaDataDefinition UiConsoleChest01A { get; } = new(
        Name: "DA_UIMetaData_OutpostFurnitureRecipeUnlock_ConsoleChest_01_A",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Outpost/Unlocks/ConsoleChest_01_A/DA_UIMetaData_OutpostFurnitureRecipeUnlock_ConsoleChest_01_A",
        UnlockDescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_Inventory.ST_Inventory",
        UnlockDescriptionKey: "ID_INVENTORY_MISSING_FURNITUREBLUEPRINT",
        UnlockDescriptionSource: null,
        PersistenceDataAssetPath: null,
        OuterMetaDataProperties: null);

    /// <summary><c>DA_OI_OutpostFurnitureRecipeUnlock_ConstructionLight_01_A</c>.</summary>
    public static OnlineItemBatch11ObjectDefinition OiConstructionLight01A { get; } = new(
        Name: "DA_OI_OutpostFurnitureRecipeUnlock_ConstructionLight_01_A",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Outpost/Unlocks/ConstructionLight_01_A/DA_OI_OutpostFurnitureRecipeUnlock_ConstructionLight_01_A",
        DevelopmentAvailability: 2,
        Tags: [
            "Item.Flag.Unlock",
            "Item.Flag.Persistent",
            "Outpost.ItemType.Unlock",
            "Online.Release.2.0",
        ],
        PersistenceDataAssetPath: null);

    /// <summary><c>DA_Persistence_OutpostFurnitureRecipeUnlock_ConstructionLight_01_A</c>.</summary>
    public static OnlineItemBatch11PersistenceDefinition PersistenceConstructionLight01A { get; } = new(
        Name: "DA_Persistence_OutpostFurnitureRecipeUnlock_ConstructionLight_01_A",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Outpost/Unlocks/ConstructionLight_01_A/DA_Persistence_OutpostFurnitureRecipeUnlock_ConstructionLight_01_A",
        IdentifierTag: "Online.Item.Unlock.OutpostFurniture.ConstructionLight_01_A",
        AssetId: -1120250667);

    /// <summary><c>DA_UIMetaData_OutpostFurnitureRecipeUnlock_ConstructionLight_01_A</c>.</summary>
    public static OnlineItemBatch11MetaDataDefinition UiConstructionLight01A { get; } = new(
        Name: "DA_UIMetaData_OutpostFurnitureRecipeUnlock_ConstructionLight_01_A",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Outpost/Unlocks/ConstructionLight_01_A/DA_UIMetaData_OutpostFurnitureRecipeUnlock_ConstructionLight_01_A",
        UnlockDescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_Inventory.ST_Inventory",
        UnlockDescriptionKey: "ID_INVENTORY_MISSING_FURNITUREBLUEPRINT",
        UnlockDescriptionSource: null,
        PersistenceDataAssetPath: null,
        OuterMetaDataProperties: null);

    /// <summary><c>DA_OI_OutpostFurnitureRecipeUnlock_DebrisDraped_01</c>.</summary>
    public static OnlineItemBatch11ObjectDefinition OiDebrisDraped01 { get; } = new(
        Name: "DA_OI_OutpostFurnitureRecipeUnlock_DebrisDraped_01",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Outpost/Unlocks/DebrisDraped_01/DA_OI_OutpostFurnitureRecipeUnlock_DebrisDraped_01",
        DevelopmentAvailability: 2,
        Tags: [
            "Item.Flag.Unlock",
            "Item.Flag.Persistent",
            "Outpost.ItemType.Unlock",
            "Online.Release.2.0",
        ],
        PersistenceDataAssetPath: null);

    /// <summary><c>DA_Persistence_OutpostFurnitureRecipeUnlock_DebrisDraped_01</c>.</summary>
    public static OnlineItemBatch11PersistenceDefinition PersistenceDebrisDraped01 { get; } = new(
        Name: "DA_Persistence_OutpostFurnitureRecipeUnlock_DebrisDraped_01",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Outpost/Unlocks/DebrisDraped_01/DA_Persistence_OutpostFurnitureRecipeUnlock_DebrisDraped_01",
        IdentifierTag: "Online.Item.Unlock.OutpostFurniture.DebrisDraped_01",
        AssetId: -1059685166);

    /// <summary><c>DA_UIMetaData_OutpostFurnitureRecipeUnlock_DebrisDraped_01</c>.</summary>
    public static OnlineItemBatch11MetaDataDefinition UiDebrisDraped01 { get; } = new(
        Name: "DA_UIMetaData_OutpostFurnitureRecipeUnlock_DebrisDraped_01",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Outpost/Unlocks/DebrisDraped_01/DA_UIMetaData_OutpostFurnitureRecipeUnlock_DebrisDraped_01",
        UnlockDescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_Inventory.ST_Inventory",
        UnlockDescriptionKey: "ID_INVENTORY_MISSING_FURNITUREBLUEPRINT",
        UnlockDescriptionSource: null,
        PersistenceDataAssetPath: null,
        OuterMetaDataProperties: null);

    /// <summary><c>DA_OI_OutpostFurnitureRecipeUnlock_DebrisDraped_02</c>.</summary>
    public static OnlineItemBatch11ObjectDefinition OiDebrisDraped02 { get; } = new(
        Name: "DA_OI_OutpostFurnitureRecipeUnlock_DebrisDraped_02",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Outpost/Unlocks/DebrisDraped_02/DA_OI_OutpostFurnitureRecipeUnlock_DebrisDraped_02",
        DevelopmentAvailability: 2,
        Tags: [
            "Item.Flag.Unlock",
            "Item.Flag.Persistent",
            "Outpost.ItemType.Unlock",
            "Online.Release.2.0",
        ],
        PersistenceDataAssetPath: null);

    /// <summary><c>DA_Persistence_OutpostFurnitureRecipeUnlock_DebrisDraped_02</c>.</summary>
    public static OnlineItemBatch11PersistenceDefinition PersistenceDebrisDraped02 { get; } = new(
        Name: "DA_Persistence_OutpostFurnitureRecipeUnlock_DebrisDraped_02",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Outpost/Unlocks/DebrisDraped_02/DA_Persistence_OutpostFurnitureRecipeUnlock_DebrisDraped_02",
        IdentifierTag: "Online.Item.Unlock.OutpostFurniture.DebrisDraped_02",
        AssetId: 1240867003);

    /// <summary><c>DA_UIMetaData_OutpostFurnitureRecipeUnlock_DebrisDraped_02</c>.</summary>
    public static OnlineItemBatch11MetaDataDefinition UiDebrisDraped02 { get; } = new(
        Name: "DA_UIMetaData_OutpostFurnitureRecipeUnlock_DebrisDraped_02",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Outpost/Unlocks/DebrisDraped_02/DA_UIMetaData_OutpostFurnitureRecipeUnlock_DebrisDraped_02",
        UnlockDescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_Inventory.ST_Inventory",
        UnlockDescriptionKey: "ID_INVENTORY_MISSING_FURNITUREBLUEPRINT",
        UnlockDescriptionSource: null,
        PersistenceDataAssetPath: null,
        OuterMetaDataProperties: null);

    /// <summary><c>DA_OI_OutpostFurnitureRecipeUnlock_DebrisDraped_03</c>.</summary>
    public static OnlineItemBatch11ObjectDefinition OiDebrisDraped03 { get; } = new(
        Name: "DA_OI_OutpostFurnitureRecipeUnlock_DebrisDraped_03",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Outpost/Unlocks/DebrisDraped_03/DA_OI_OutpostFurnitureRecipeUnlock_DebrisDraped_03",
        DevelopmentAvailability: 2,
        Tags: [
            "Item.Flag.Unlock",
            "Item.Flag.Persistent",
            "Outpost.ItemType.Unlock",
            "Online.Release.2.0",
        ],
        PersistenceDataAssetPath: null);

    /// <summary><c>DA_Persistence_OutpostFurnitureRecipeUnlock_DebrisDraped_03</c>.</summary>
    public static OnlineItemBatch11PersistenceDefinition PersistenceDebrisDraped03 { get; } = new(
        Name: "DA_Persistence_OutpostFurnitureRecipeUnlock_DebrisDraped_03",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Outpost/Unlocks/DebrisDraped_03/DA_Persistence_OutpostFurnitureRecipeUnlock_DebrisDraped_03",
        IdentifierTag: "Online.Item.Unlock.OutpostFurniture.DebrisDraped_03",
        AssetId: 1239161550);

    /// <summary><c>DA_UIMetaData_OutpostFurnitureRecipeUnlock_DebrisDraped_03</c>.</summary>
    public static OnlineItemBatch11MetaDataDefinition UiDebrisDraped03 { get; } = new(
        Name: "DA_UIMetaData_OutpostFurnitureRecipeUnlock_DebrisDraped_03",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Outpost/Unlocks/DebrisDraped_03/DA_UIMetaData_OutpostFurnitureRecipeUnlock_DebrisDraped_03",
        UnlockDescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_Inventory.ST_Inventory",
        UnlockDescriptionKey: "ID_INVENTORY_MISSING_FURNITUREBLUEPRINT",
        UnlockDescriptionSource: null,
        PersistenceDataAssetPath: null,
        OuterMetaDataProperties: null);

    /// <summary><c>DA_OI_OutpostFurnitureRecipeUnlock_DebrisDraped_04</c>.</summary>
    public static OnlineItemBatch11ObjectDefinition OiDebrisDraped04 { get; } = new(
        Name: "DA_OI_OutpostFurnitureRecipeUnlock_DebrisDraped_04",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Outpost/Unlocks/DebrisDraped_04/DA_OI_OutpostFurnitureRecipeUnlock_DebrisDraped_04",
        DevelopmentAvailability: 2,
        Tags: [
            "Item.Flag.Unlock",
            "Item.Flag.Persistent",
            "Outpost.ItemType.Unlock",
            "Online.Release.2.0",
        ],
        PersistenceDataAssetPath: null);

    /// <summary><c>DA_Persistence_OutpostFurnitureRecipeUnlock_DebrisDraped_04</c>.</summary>
    public static OnlineItemBatch11PersistenceDefinition PersistenceDebrisDraped04 { get; } = new(
        Name: "DA_Persistence_OutpostFurnitureRecipeUnlock_DebrisDraped_04",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Outpost/Unlocks/DebrisDraped_04/DA_Persistence_OutpostFurnitureRecipeUnlock_DebrisDraped_04",
        IdentifierTag: "Online.Item.Unlock.OutpostFurniture.DebrisDraped_04",
        AssetId: 2027520019);

    /// <summary><c>DA_UIMetaData_OutpostFurnitureRecipeUnlock_DebrisDraped_04</c>.</summary>
    public static OnlineItemBatch11MetaDataDefinition UiDebrisDraped04 { get; } = new(
        Name: "DA_UIMetaData_OutpostFurnitureRecipeUnlock_DebrisDraped_04",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Outpost/Unlocks/DebrisDraped_04/DA_UIMetaData_OutpostFurnitureRecipeUnlock_DebrisDraped_04",
        UnlockDescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_Inventory.ST_Inventory",
        UnlockDescriptionKey: "ID_INVENTORY_MISSING_FURNITUREBLUEPRINT",
        UnlockDescriptionSource: null,
        PersistenceDataAssetPath: null,
        OuterMetaDataProperties: null);

    /// <summary><c>DA_OI_OutpostFurnitureRecipeUnlock_DebrisDraped_05</c>.</summary>
    public static OnlineItemBatch11ObjectDefinition OiDebrisDraped05 { get; } = new(
        Name: "DA_OI_OutpostFurnitureRecipeUnlock_DebrisDraped_05",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Outpost/Unlocks/DebrisDraped_05/DA_OI_OutpostFurnitureRecipeUnlock_DebrisDraped_05",
        DevelopmentAvailability: 2,
        Tags: [
            "Item.Flag.Unlock",
            "Item.Flag.Persistent",
            "Outpost.ItemType.Unlock",
            "Online.Release.2.0",
        ],
        PersistenceDataAssetPath: null);

    /// <summary><c>DA_Persistence_OutpostFurnitureRecipeUnlock_DebrisDraped_05</c>.</summary>
    public static OnlineItemBatch11PersistenceDefinition PersistenceDebrisDraped05 { get; } = new(
        Name: "DA_Persistence_OutpostFurnitureRecipeUnlock_DebrisDraped_05",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Outpost/Unlocks/DebrisDraped_05/DA_Persistence_OutpostFurnitureRecipeUnlock_DebrisDraped_05",
        IdentifierTag: "Online.Item.Unlock.OutpostFurniture.DebrisDraped_05",
        AssetId: 1730171933);

    /// <summary><c>DA_UIMetaData_OutpostFurnitureRecipeUnlock_DebrisDraped_05</c>.</summary>
    public static OnlineItemBatch11MetaDataDefinition UiDebrisDraped05 { get; } = new(
        Name: "DA_UIMetaData_OutpostFurnitureRecipeUnlock_DebrisDraped_05",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Outpost/Unlocks/DebrisDraped_05/DA_UIMetaData_OutpostFurnitureRecipeUnlock_DebrisDraped_05",
        UnlockDescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_Inventory.ST_Inventory",
        UnlockDescriptionKey: "ID_INVENTORY_MISSING_FURNITUREBLUEPRINT",
        UnlockDescriptionSource: null,
        PersistenceDataAssetPath: null,
        OuterMetaDataProperties: null);

    /// <summary><c>DA_OI_OutpostFurnitureRecipeUnlock_DebrisDraped_06</c>.</summary>
    public static OnlineItemBatch11ObjectDefinition OiDebrisDraped06 { get; } = new(
        Name: "DA_OI_OutpostFurnitureRecipeUnlock_DebrisDraped_06",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Outpost/Unlocks/DebrisDraped_06/DA_OI_OutpostFurnitureRecipeUnlock_DebrisDraped_06",
        DevelopmentAvailability: 2,
        Tags: [
            "Item.Flag.Unlock",
            "Item.Flag.Persistent",
            "Outpost.ItemType.Unlock",
            "Online.Release.2.0",
        ],
        PersistenceDataAssetPath: null);

    /// <summary><c>DA_Persistence_OutpostFurnitureRecipeUnlock_DebrisDraped_06</c>.</summary>
    public static OnlineItemBatch11PersistenceDefinition PersistenceDebrisDraped06 { get; } = new(
        Name: "DA_Persistence_OutpostFurnitureRecipeUnlock_DebrisDraped_06",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Outpost/Unlocks/DebrisDraped_06/DA_Persistence_OutpostFurnitureRecipeUnlock_DebrisDraped_06",
        IdentifierTag: "Online.Item.Unlock.OutpostFurniture.DebrisDraped_06",
        AssetId: -1658527572);

    /// <summary><c>DA_UIMetaData_OutpostFurnitureRecipeUnlock_DebrisDraped_06</c>.</summary>
    public static OnlineItemBatch11MetaDataDefinition UiDebrisDraped06 { get; } = new(
        Name: "DA_UIMetaData_OutpostFurnitureRecipeUnlock_DebrisDraped_06",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Outpost/Unlocks/DebrisDraped_06/DA_UIMetaData_OutpostFurnitureRecipeUnlock_DebrisDraped_06",
        UnlockDescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_Inventory.ST_Inventory",
        UnlockDescriptionKey: "ID_INVENTORY_MISSING_FURNITUREBLUEPRINT",
        UnlockDescriptionSource: null,
        PersistenceDataAssetPath: null,
        OuterMetaDataProperties: null);

    /// <summary>All eight extracted <c>DA_OI_*</c> definitions in batch 11.</summary>
    public static ImmutableArray<OnlineItemBatch11ObjectDefinition> Objects { get; } = [
        OiConsoleChest01A,
        OiConstructionLight01A,
        OiDebrisDraped01,
        OiDebrisDraped02,
        OiDebrisDraped03,
        OiDebrisDraped04,
        OiDebrisDraped05,
        OiDebrisDraped06,
    ];

    /// <summary>All eight extracted <c>DA_Persistence_*</c> definitions in batch 11.</summary>
    public static ImmutableArray<OnlineItemBatch11PersistenceDefinition> Persistence { get; } = [
        PersistenceConsoleChest01A,
        PersistenceConstructionLight01A,
        PersistenceDebrisDraped01,
        PersistenceDebrisDraped02,
        PersistenceDebrisDraped03,
        PersistenceDebrisDraped04,
        PersistenceDebrisDraped05,
        PersistenceDebrisDraped06,
    ];

    /// <summary>All nine extracted <c>DA_UIMetaData_*</c> definitions in batch 11.</summary>
    public static ImmutableArray<OnlineItemBatch11MetaDataDefinition> MetaData { get; } = [
        UiCmrTable02A,
        UiConsoleChest01A,
        UiConstructionLight01A,
        UiDebrisDraped01,
        UiDebrisDraped02,
        UiDebrisDraped03,
        UiDebrisDraped04,
        UiDebrisDraped05,
        UiDebrisDraped06,
    ];
}
