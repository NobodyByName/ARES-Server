using System.Collections.Immutable;

namespace Ares.Structs.Game.Inventory;

/// <summary>Verified cooked properties for a <c>DA_Persistence_*</c> furniture unlock asset in online items batch 7.</summary>
public sealed record OnlineItemBatch7PersistenceDefinition(
    string Name,
    string DataAssetPackage,
    string IdentifierTag,
    int AssetId);

/// <summary>Verified cooked properties for a <c>DA_OI_*</c> furniture unlock asset in online items batch 7.</summary>
public sealed record OnlineItemBatch7ObjectDefinition(
    string Name,
    string DataAssetPackage,
    int DevelopmentAvailability,
    ImmutableArray<string> Tags,
    string? PersistenceDataAssetPath);

/// <summary>
/// Verified cooked properties for a nested <c>UIUnlockMetaDataItem_0</c> export inside a
/// <c>DA_UIMetaData_*</c> package in online items batch 7. Absent or undecoded outer properties remain explicitly <c>null</c>.
/// </summary>
public sealed record OnlineItemBatch7MetaDataDefinition(
    string Name,
    string DataAssetPackage,
    string UnlockDescriptionNamespace,
    string UnlockDescriptionKey,
    string? PersistenceDataAssetPath,
    string? OuterMetaDataProperties);

/// <summary>
/// Online item furniture recipe unlock definitions (batch 7, 25 packages) extracted from cooked
/// Arc Raiders 2.3.0 (UE 5.7.4, CL1438640) assets. Absent or unresolved fields remain explicitly <c>null</c>.
/// </summary>
public static class OnlineItemsBatch7Catalog
{
    /// <summary><c>DA_OI_OutpostFurnitureRecipeUnlock_BarTable_01_A</c>.</summary>
    public static OnlineItemBatch7ObjectDefinition OiBarTable01A { get; } = new(
        Name: "DA_OI_OutpostFurnitureRecipeUnlock_BarTable_01_A",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Outpost/Unlocks/BarTable_01_A/DA_OI_OutpostFurnitureRecipeUnlock_BarTable_01_A",
        DevelopmentAvailability: 2,
        Tags: [
            "Item.Flag.Unlock",
            "Item.Flag.Persistent",
            "Outpost.ItemType.Unlock",
            "Online.Release.2.0",
        ],
        PersistenceDataAssetPath: null);

    /// <summary><c>DA_Persistence_OutpostFurnitureRecipeUnlock_BarTable_01_A</c>.</summary>
    public static OnlineItemBatch7PersistenceDefinition PersistenceBarTable01A { get; } = new(
        Name: "DA_Persistence_OutpostFurnitureRecipeUnlock_BarTable_01_A",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Outpost/Unlocks/BarTable_01_A/DA_Persistence_OutpostFurnitureRecipeUnlock_BarTable_01_A",
        IdentifierTag: "Online.Item.Unlock.OutpostFurniture.BarTable_01_A",
        AssetId: -828630404);

    /// <summary><c>DA_UIMetaData_OutpostFurnitureRecipeUnlock_BarTable_01_A</c>.</summary>
    public static OnlineItemBatch7MetaDataDefinition UiBarTable01A { get; } = new(
        Name: "DA_UIMetaData_OutpostFurnitureRecipeUnlock_BarTable_01_A",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Outpost/Unlocks/BarTable_01_A/DA_UIMetaData_OutpostFurnitureRecipeUnlock_BarTable_01_A",
        UnlockDescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_Inventory.ST_Inventory",
        UnlockDescriptionKey: "ID_INVENTORY_MISSING_FURNITUREBLUEPRINT",
        PersistenceDataAssetPath: null,
        OuterMetaDataProperties: null);

    /// <summary><c>DA_OI_OutpostFurnitureRecipeUnlock_BirdCageProject_Table_01_A</c>.</summary>
    public static OnlineItemBatch7ObjectDefinition OiBirdCageProjectTable01A { get; } = new(
        Name: "DA_OI_OutpostFurnitureRecipeUnlock_BirdCageProject_Table_01_A",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Outpost/Unlocks/BirdCageProject_Table_01_A/DA_OI_OutpostFurnitureRecipeUnlock_BirdCageProject_Table_01_A",
        DevelopmentAvailability: 2,
        Tags: [
            "Item.Flag.Unlock",
            "Item.Flag.Persistent",
            "Outpost.ItemType.Unlock",
            "Online.Release.2.0",
        ],
        PersistenceDataAssetPath: null);

    /// <summary><c>DA_Persistence_OutpostFurnitureRecipeUnlock_BirdCageProject_Table_01_A</c>.</summary>
    public static OnlineItemBatch7PersistenceDefinition PersistenceBirdCageProjectTable01A { get; } = new(
        Name: "DA_Persistence_OutpostFurnitureRecipeUnlock_BirdCageProject_Table_01_A",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Outpost/Unlocks/BirdCageProject_Table_01_A/DA_Persistence_OutpostFurnitureRecipeUnlock_BirdCageProject_Table_01_A",
        IdentifierTag: "Online.Item.Unlock.OutpostFurniture.BirdCageProject_Table_01_A",
        AssetId: -832649450);

    /// <summary><c>DA_UIMetaData_OutpostFurnitureRecipeUnlock_BirdCageProject_Table_01_A</c>.</summary>
    public static OnlineItemBatch7MetaDataDefinition UiBirdCageProjectTable01A { get; } = new(
        Name: "DA_UIMetaData_OutpostFurnitureRecipeUnlock_BirdCageProject_Table_01_A",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Outpost/Unlocks/BirdCageProject_Table_01_A/DA_UIMetaData_OutpostFurnitureRecipeUnlock_BirdCageProject_Table_01_A",
        UnlockDescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_Inventory.ST_Inventory",
        UnlockDescriptionKey: "ID_INVENTORY_MISSING_FURNITUREBLUEPRINT",
        PersistenceDataAssetPath: null,
        OuterMetaDataProperties: null);

    /// <summary><c>DA_OI_OutpostFurnitureRecipeUnlock_BirdCageProject_Table_02_A</c>.</summary>
    public static OnlineItemBatch7ObjectDefinition OiBirdCageProjectTable02A { get; } = new(
        Name: "DA_OI_OutpostFurnitureRecipeUnlock_BirdCageProject_Table_02_A",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Outpost/Unlocks/BirdCageProject_Table_02_A/DA_OI_OutpostFurnitureRecipeUnlock_BirdCageProject_Table_02_A",
        DevelopmentAvailability: 2,
        Tags: [
            "Item.Flag.Unlock",
            "Item.Flag.Persistent",
            "Outpost.ItemType.Unlock",
            "Online.Release.2.0",
        ],
        PersistenceDataAssetPath: null);

    /// <summary><c>DA_Persistence_OutpostFurnitureRecipeUnlock_BirdCageProject_Table_02_A</c>.</summary>
    public static OnlineItemBatch7PersistenceDefinition PersistenceBirdCageProjectTable02A { get; } = new(
        Name: "DA_Persistence_OutpostFurnitureRecipeUnlock_BirdCageProject_Table_02_A",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Outpost/Unlocks/BirdCageProject_Table_02_A/DA_Persistence_OutpostFurnitureRecipeUnlock_BirdCageProject_Table_02_A",
        IdentifierTag: "Online.Item.Unlock.OutpostFurniture.BirdCageProject_Table_02_A",
        AssetId: -1572634491);

    /// <summary><c>DA_UIMetaData_OutpostFurnitureRecipeUnlock_BirdCageProject_Table_02_A</c>.</summary>
    public static OnlineItemBatch7MetaDataDefinition UiBirdCageProjectTable02A { get; } = new(
        Name: "DA_UIMetaData_OutpostFurnitureRecipeUnlock_BirdCageProject_Table_02_A",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Outpost/Unlocks/BirdCageProject_Table_02_A/DA_UIMetaData_OutpostFurnitureRecipeUnlock_BirdCageProject_Table_02_A",
        UnlockDescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_Inventory.ST_Inventory",
        UnlockDescriptionKey: "ID_INVENTORY_MISSING_FURNITUREBLUEPRINT",
        PersistenceDataAssetPath: null,
        OuterMetaDataProperties: null);

    /// <summary><c>DA_OI_OutpostFurnitureRecipeUnlock_CA_LampFloor_02_A</c>.</summary>
    public static OnlineItemBatch7ObjectDefinition OiCALampFloor02A { get; } = new(
        Name: "DA_OI_OutpostFurnitureRecipeUnlock_CA_LampFloor_02_A",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Outpost/Unlocks/CA_LampFloor_02_A/DA_OI_OutpostFurnitureRecipeUnlock_CA_LampFloor_02_A",
        DevelopmentAvailability: 2,
        Tags: [
            "Item.Flag.Unlock",
            "Item.Flag.Persistent",
            "Outpost.ItemType.Unlock",
            "Online.Release.2.0",
        ],
        PersistenceDataAssetPath: null);

    /// <summary><c>DA_Persistence_OutpostFurnitureRecipeUnlock_CA_LampFloor_02_A</c>.</summary>
    public static OnlineItemBatch7PersistenceDefinition PersistenceCALampFloor02A { get; } = new(
        Name: "DA_Persistence_OutpostFurnitureRecipeUnlock_CA_LampFloor_02_A",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Outpost/Unlocks/CA_LampFloor_02_A/DA_Persistence_OutpostFurnitureRecipeUnlock_CA_LampFloor_02_A",
        IdentifierTag: "Online.Item.Unlock.OutpostFurniture.CA_LampFloor_02_A",
        AssetId: 237448514);

    /// <summary><c>DA_UIMetaData_OutpostFurnitureRecipeUnlock_CA_LampFloor_02_A</c>.</summary>
    public static OnlineItemBatch7MetaDataDefinition UiCALampFloor02A { get; } = new(
        Name: "DA_UIMetaData_OutpostFurnitureRecipeUnlock_CA_LampFloor_02_A",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Outpost/Unlocks/CA_LampFloor_02_A/DA_UIMetaData_OutpostFurnitureRecipeUnlock_CA_LampFloor_02_A",
        UnlockDescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_Inventory.ST_Inventory",
        UnlockDescriptionKey: "ID_INVENTORY_MISSING_FURNITUREBLUEPRINT",
        PersistenceDataAssetPath: null,
        OuterMetaDataProperties: null);

    /// <summary><c>DA_OI_OutpostFurnitureRecipeUnlock_CafeteriaTable_01_A</c>.</summary>
    public static OnlineItemBatch7ObjectDefinition OiCafeteriaTable01A { get; } = new(
        Name: "DA_OI_OutpostFurnitureRecipeUnlock_CafeteriaTable_01_A",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Outpost/Unlocks/CafeteriaTable_01_A/DA_OI_OutpostFurnitureRecipeUnlock_CafeteriaTable_01_A",
        DevelopmentAvailability: 2,
        Tags: [
            "Item.Flag.Unlock",
            "Item.Flag.Persistent",
            "Outpost.ItemType.Unlock",
            "Online.Release.2.0",
        ],
        PersistenceDataAssetPath: null);

    /// <summary><c>DA_Persistence_OutpostFurnitureRecipeUnlock_CafeteriaTable_01_A</c>.</summary>
    public static OnlineItemBatch7PersistenceDefinition PersistenceCafeteriaTable01A { get; } = new(
        Name: "DA_Persistence_OutpostFurnitureRecipeUnlock_CafeteriaTable_01_A",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Outpost/Unlocks/CafeteriaTable_01_A/DA_Persistence_OutpostFurnitureRecipeUnlock_CafeteriaTable_01_A",
        IdentifierTag: "Online.Item.Unlock.OutpostFurniture.CafeteriaTable_01_A",
        AssetId: -1400372472);

    /// <summary><c>DA_UIMetaData_OutpostFurnitureRecipeUnlock_CafeteriaTable_01_A</c>.</summary>
    public static OnlineItemBatch7MetaDataDefinition UiCafeteriaTable01A { get; } = new(
        Name: "DA_UIMetaData_OutpostFurnitureRecipeUnlock_CafeteriaTable_01_A",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Outpost/Unlocks/CafeteriaTable_01_A/DA_UIMetaData_OutpostFurnitureRecipeUnlock_CafeteriaTable_01_A",
        UnlockDescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_Inventory.ST_Inventory",
        UnlockDescriptionKey: "ID_INVENTORY_MISSING_FURNITUREBLUEPRINT",
        PersistenceDataAssetPath: null,
        OuterMetaDataProperties: null);

    /// <summary><c>DA_OI_OutpostFurnitureRecipeUnlock_CastIronStove</c>.</summary>
    public static OnlineItemBatch7ObjectDefinition OiCastIronStove { get; } = new(
        Name: "DA_OI_OutpostFurnitureRecipeUnlock_CastIronStove",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Outpost/Unlocks/CastIronStove/DA_OI_OutpostFurnitureRecipeUnlock_CastIronStove",
        DevelopmentAvailability: 2,
        Tags: [
            "Item.Flag.Unlock",
            "Item.Flag.Persistent",
            "Item.Flag.Unique",
            "Outpost.ItemType.Unlock",
            "Online.Release.2.9",
        ],
        PersistenceDataAssetPath: null);

    /// <summary><c>DA_Persistence_OutpostFurnitureRecipeUnlock_CastIronStove</c>.</summary>
    public static OnlineItemBatch7PersistenceDefinition PersistenceCastIronStove { get; } = new(
        Name: "DA_Persistence_OutpostFurnitureRecipeUnlock_CastIronStove",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Outpost/Unlocks/CastIronStove/DA_Persistence_OutpostFurnitureRecipeUnlock_CastIronStove",
        IdentifierTag: "Online.Item.Unlock.OutpostFurniture.CastIronStove",
        AssetId: -136747816);

    /// <summary><c>DA_UIMetaData_OutpostFurnitureRecipeUnlock_CastIronStove</c>.</summary>
    public static OnlineItemBatch7MetaDataDefinition UiCastIronStove { get; } = new(
        Name: "DA_UIMetaData_OutpostFurnitureRecipeUnlock_CastIronStove",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Outpost/Unlocks/CastIronStove/DA_UIMetaData_OutpostFurnitureRecipeUnlock_CastIronStove",
        UnlockDescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_Inventory.ST_Inventory",
        UnlockDescriptionKey: "ID_INVENTORY_MISSING_FURNITUREBLUEPRINT",
        PersistenceDataAssetPath: null,
        OuterMetaDataProperties: null);

    /// <summary><c>DA_OI_OutpostFurnitureRecipeUnlock_Chambers_BedTable_01_A</c>.</summary>
    public static OnlineItemBatch7ObjectDefinition OiChambersBedTable01A { get; } = new(
        Name: "DA_OI_OutpostFurnitureRecipeUnlock_Chambers_BedTable_01_A",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Outpost/Unlocks/Chambers_BedTable_01_A/DA_OI_OutpostFurnitureRecipeUnlock_Chambers_BedTable_01_A",
        DevelopmentAvailability: 2,
        Tags: [
            "Item.Flag.Unlock",
            "Item.Flag.Persistent",
            "Outpost.ItemType.Unlock",
            "Online.Release.2.0",
        ],
        PersistenceDataAssetPath: null);

    /// <summary><c>DA_Persistence_OutpostFurnitureRecipeUnlock_Chambers_BedTable_01_A</c>.</summary>
    public static OnlineItemBatch7PersistenceDefinition PersistenceChambersBedTable01A { get; } = new(
        Name: "DA_Persistence_OutpostFurnitureRecipeUnlock_Chambers_BedTable_01_A",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Outpost/Unlocks/Chambers_BedTable_01_A/DA_Persistence_OutpostFurnitureRecipeUnlock_Chambers_BedTable_01_A",
        IdentifierTag: "Online.Item.Unlock.OutpostFurniture.Chambers_BedTable_01_A",
        AssetId: 985642683);

    /// <summary><c>DA_UIMetaData_OutpostFurnitureRecipeUnlock_Chambers_BedTable_01_A</c>.</summary>
    public static OnlineItemBatch7MetaDataDefinition UiChambersBedTable01A { get; } = new(
        Name: "DA_UIMetaData_OutpostFurnitureRecipeUnlock_Chambers_BedTable_01_A",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Outpost/Unlocks/Chambers_BedTable_01_A/DA_UIMetaData_OutpostFurnitureRecipeUnlock_Chambers_BedTable_01_A",
        UnlockDescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_Inventory.ST_Inventory",
        UnlockDescriptionKey: "ID_INVENTORY_MISSING_FURNITUREBLUEPRINT",
        PersistenceDataAssetPath: null,
        OuterMetaDataProperties: null);

    /// <summary><c>DA_OI_OutpostFurnitureRecipeUnlock_Chambers_Lamp_01_A</c>.</summary>
    public static OnlineItemBatch7ObjectDefinition OiChambersLamp01A { get; } = new(
        Name: "DA_OI_OutpostFurnitureRecipeUnlock_Chambers_Lamp_01_A",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Outpost/Unlocks/Chambers_Lamp_01_A/DA_OI_OutpostFurnitureRecipeUnlock_Chambers_Lamp_01_A",
        DevelopmentAvailability: 2,
        Tags: [
            "Item.Flag.Unlock",
            "Item.Flag.Persistent",
            "Outpost.ItemType.Unlock",
            "Online.Release.2.0",
        ],
        PersistenceDataAssetPath: null);

    /// <summary><c>DA_Persistence_OutpostFurnitureRecipeUnlock_Chambers_Lamp_01_A</c>.</summary>
    public static OnlineItemBatch7PersistenceDefinition PersistenceChambersLamp01A { get; } = new(
        Name: "DA_Persistence_OutpostFurnitureRecipeUnlock_Chambers_Lamp_01_A",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Outpost/Unlocks/Chambers_Lamp_01_A/DA_Persistence_OutpostFurnitureRecipeUnlock_Chambers_Lamp_01_A",
        IdentifierTag: "Online.Item.Unlock.OutpostFurniture.Chambers_Lamp_01_A",
        AssetId: -1084978324);

    /// <summary><c>DA_UIMetaData_OutpostFurnitureRecipeUnlock_Chambers_Lamp_01_A</c>.</summary>
    public static OnlineItemBatch7MetaDataDefinition UiChambersLamp01A { get; } = new(
        Name: "DA_UIMetaData_OutpostFurnitureRecipeUnlock_Chambers_Lamp_01_A",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Outpost/Unlocks/Chambers_Lamp_01_A/DA_UIMetaData_OutpostFurnitureRecipeUnlock_Chambers_Lamp_01_A",
        UnlockDescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_Inventory.ST_Inventory",
        UnlockDescriptionKey: "ID_INVENTORY_MISSING_FURNITUREBLUEPRINT",
        PersistenceDataAssetPath: null,
        OuterMetaDataProperties: null);

    /// <summary><c>DA_OI_OutpostFurnitureRecipeUnlock_Chambers_Shelf_01_A</c>.</summary>
    public static OnlineItemBatch7ObjectDefinition OiChambersShelf01A { get; } = new(
        Name: "DA_OI_OutpostFurnitureRecipeUnlock_Chambers_Shelf_01_A",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Outpost/Unlocks/Chambers_Shelf_01_A/DA_OI_OutpostFurnitureRecipeUnlock_Chambers_Shelf_01_A",
        DevelopmentAvailability: 2,
        Tags: [
            "Item.Flag.Unlock",
            "Item.Flag.Persistent",
            "Outpost.ItemType.Unlock",
            "Online.Release.2.0",
        ],
        PersistenceDataAssetPath: null);

    /// <summary>All nine extracted <c>DA_OI_*</c> definitions in batch 7.</summary>
    public static ImmutableArray<OnlineItemBatch7ObjectDefinition> Objects { get; } = [
        OiBarTable01A,
        OiBirdCageProjectTable01A,
        OiBirdCageProjectTable02A,
        OiCALampFloor02A,
        OiCafeteriaTable01A,
        OiCastIronStove,
        OiChambersBedTable01A,
        OiChambersLamp01A,
        OiChambersShelf01A,
    ];

    /// <summary>All eight extracted <c>DA_Persistence_*</c> definitions in batch 7.</summary>
    public static ImmutableArray<OnlineItemBatch7PersistenceDefinition> Persistence { get; } = [
        PersistenceBarTable01A,
        PersistenceBirdCageProjectTable01A,
        PersistenceBirdCageProjectTable02A,
        PersistenceCALampFloor02A,
        PersistenceCafeteriaTable01A,
        PersistenceCastIronStove,
        PersistenceChambersBedTable01A,
        PersistenceChambersLamp01A,
    ];

    /// <summary>All eight extracted <c>DA_UIMetaData_*</c> definitions in batch 7.</summary>
    public static ImmutableArray<OnlineItemBatch7MetaDataDefinition> MetaData { get; } = [
        UiBarTable01A,
        UiBirdCageProjectTable01A,
        UiBirdCageProjectTable02A,
        UiCALampFloor02A,
        UiCafeteriaTable01A,
        UiCastIronStove,
        UiChambersBedTable01A,
        UiChambersLamp01A,
    ];
}
