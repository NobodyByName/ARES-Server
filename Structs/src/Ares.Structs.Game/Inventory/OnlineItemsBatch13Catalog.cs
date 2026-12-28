using System.Collections.Immutable;

namespace Ares.Structs.Game.Inventory;

/// <summary>Verified cooked properties for a <c>DA_Persistence_*</c> furniture unlock asset in online items batch 13.</summary>
public sealed record OnlineItemBatch13PersistenceDefinition(
    string Name,
    string DataAssetPackage,
    string IdentifierTag,
    int AssetId);

/// <summary>Verified cooked properties for a <c>DA_OI_*</c> furniture unlock asset in online items batch 13.</summary>
public sealed record OnlineItemBatch13ObjectDefinition(
    string Name,
    string DataAssetPackage,
    int DevelopmentAvailability,
    ImmutableArray<string> Tags,
    string? PersistenceDataAssetPath);

/// <summary>
/// Verified cooked properties for a nested <c>UIUnlockMetaDataItem_0</c> export inside a
/// <c>DA_UIMetaData_*</c> package in online items batch 13. Undecoded outer exports, unresolved
/// import references, and empty localized source strings remain explicitly <c>null</c>.
/// </summary>
public sealed record OnlineItemBatch13MetaDataDefinition(
    string Name,
    string DataAssetPackage,
    string UnlockDescriptionNamespace,
    string UnlockDescriptionKey,
    string? UnlockDescriptionSource,
    string? PersistenceDataAssetPath,
    string? OuterMetaDataProperties);

/// <summary>
/// Online item furniture recipe unlock definitions (batch 13, 25 packages / 33 exports) extracted
/// from cooked Arc Raiders 2.3.0 (UE 5.7.4, CL1438640) assets. Undecoded, absent, unresolved, or
/// empty fields remain explicitly <c>null</c>.
/// </summary>
public static class OnlineItemsBatch13Catalog
{
    /// <summary><c>DA_OI_OutpostFurnitureRecipeUnlock_FloorLamp_02_A</c>.</summary>
    public static OnlineItemBatch13ObjectDefinition OiFloorLamp02A { get; } = new(
        Name: "DA_OI_OutpostFurnitureRecipeUnlock_FloorLamp_02_A",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Outpost/Unlocks/FloorLamp_02_A/DA_OI_OutpostFurnitureRecipeUnlock_FloorLamp_02_A",
        DevelopmentAvailability: 2,
        Tags: [
            "Item.Flag.Unlock",
            "Item.Flag.Persistent",
            "Outpost.ItemType.Unlock",
            "Online.Release.2.0",
        ],
        PersistenceDataAssetPath: null);

    /// <summary><c>DA_Persistence_OutpostFurnitureRecipeUnlock_FloorLamp_02_A</c>.</summary>
    public static OnlineItemBatch13PersistenceDefinition PersistenceFloorLamp02A { get; } = new(
        Name: "DA_Persistence_OutpostFurnitureRecipeUnlock_FloorLamp_02_A",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Outpost/Unlocks/FloorLamp_02_A/DA_Persistence_OutpostFurnitureRecipeUnlock_FloorLamp_02_A",
        IdentifierTag: "Online.Item.Unlock.OutpostFurniture.FloorLamp_02_A",
        AssetId: 237359189);

    /// <summary><c>DA_UIMetaData_OutpostFurnitureRecipeUnlock_FloorLamp_02_A</c>.</summary>
    public static OnlineItemBatch13MetaDataDefinition UiFloorLamp02A { get; } = new(
        Name: "DA_UIMetaData_OutpostFurnitureRecipeUnlock_FloorLamp_02_A",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Outpost/Unlocks/FloorLamp_02_A/DA_UIMetaData_OutpostFurnitureRecipeUnlock_FloorLamp_02_A",
        UnlockDescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_Inventory.ST_Inventory",
        UnlockDescriptionKey: "ID_INVENTORY_MISSING_FURNITUREBLUEPRINT",
        UnlockDescriptionSource: null,
        PersistenceDataAssetPath: null,
        OuterMetaDataProperties: null);

    /// <summary><c>DA_OI_OutpostFurnitureRecipeUnlock_GlassCeilingLamp_01_A</c>.</summary>
    public static OnlineItemBatch13ObjectDefinition OiGlassCeilingLamp01A { get; } = new(
        Name: "DA_OI_OutpostFurnitureRecipeUnlock_GlassCeilingLamp_01_A",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Outpost/Unlocks/GlassCeilingLamp_01_A/DA_OI_OutpostFurnitureRecipeUnlock_GlassCeilingLamp_01_A",
        DevelopmentAvailability: 2,
        Tags: [
            "Item.Flag.Unlock",
            "Item.Flag.Persistent",
            "Outpost.ItemType.Unlock",
            "Online.Release.2.0",
        ],
        PersistenceDataAssetPath: null);

    /// <summary><c>DA_Persistence_OutpostFurnitureRecipeUnlock_GlassCeilingLamp_01_A</c>.</summary>
    public static OnlineItemBatch13PersistenceDefinition PersistenceGlassCeilingLamp01A { get; } = new(
        Name: "DA_Persistence_OutpostFurnitureRecipeUnlock_GlassCeilingLamp_01_A",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Outpost/Unlocks/GlassCeilingLamp_01_A/DA_Persistence_OutpostFurnitureRecipeUnlock_GlassCeilingLamp_01_A",
        IdentifierTag: "Online.Item.Unlock.OutpostFurniture.GlassCeilingLamp_01_A",
        AssetId: -2063212404);

    /// <summary><c>DA_UIMetaData_OutpostFurnitureRecipeUnlock_GlassCeilingLamp_01_A</c>.</summary>
    public static OnlineItemBatch13MetaDataDefinition UiGlassCeilingLamp01A { get; } = new(
        Name: "DA_UIMetaData_OutpostFurnitureRecipeUnlock_GlassCeilingLamp_01_A",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Outpost/Unlocks/GlassCeilingLamp_01_A/DA_UIMetaData_OutpostFurnitureRecipeUnlock_GlassCeilingLamp_01_A",
        UnlockDescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_Inventory.ST_Inventory",
        UnlockDescriptionKey: "ID_INVENTORY_MISSING_FURNITUREBLUEPRINT",
        UnlockDescriptionSource: null,
        PersistenceDataAssetPath: null,
        OuterMetaDataProperties: null);

    /// <summary><c>DA_OI_OutpostFurnitureRecipeUnlock_Gvt_Chair_01</c>.</summary>
    public static OnlineItemBatch13ObjectDefinition OiGvtChair01 { get; } = new(
        Name: "DA_OI_OutpostFurnitureRecipeUnlock_Gvt_Chair_01",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Outpost/Unlocks/Gvt_Chair_01/DA_OI_OutpostFurnitureRecipeUnlock_Gvt_Chair_01",
        DevelopmentAvailability: 2,
        Tags: [
            "Item.Flag.Unlock",
            "Item.Flag.Persistent",
            "Outpost.ItemType.Unlock",
            "Online.Release.2.0",
        ],
        PersistenceDataAssetPath: null);

    /// <summary><c>DA_Persistence_OutpostFurnitureRecipeUnlock_Gvt_Chair_01</c>.</summary>
    public static OnlineItemBatch13PersistenceDefinition PersistenceGvtChair01 { get; } = new(
        Name: "DA_Persistence_OutpostFurnitureRecipeUnlock_Gvt_Chair_01",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Outpost/Unlocks/Gvt_Chair_01/DA_Persistence_OutpostFurnitureRecipeUnlock_Gvt_Chair_01",
        IdentifierTag: "Online.Item.Unlock.OutpostFurniture.Gvt_Chair_01",
        AssetId: -1176643890);

    /// <summary><c>DA_UIMetaData_OutpostFurnitureRecipeUnlock_Gvt_Chair_01</c>.</summary>
    public static OnlineItemBatch13MetaDataDefinition UiGvtChair01 { get; } = new(
        Name: "DA_UIMetaData_OutpostFurnitureRecipeUnlock_Gvt_Chair_01",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Outpost/Unlocks/Gvt_Chair_01/DA_UIMetaData_OutpostFurnitureRecipeUnlock_Gvt_Chair_01",
        UnlockDescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_Inventory.ST_Inventory",
        UnlockDescriptionKey: "ID_INVENTORY_MISSING_FURNITUREBLUEPRINT",
        UnlockDescriptionSource: null,
        PersistenceDataAssetPath: null,
        OuterMetaDataProperties: null);

    /// <summary><c>DA_OI_OutpostFurnitureRecipeUnlock_Gvt_Chair_02_A</c>.</summary>
    public static OnlineItemBatch13ObjectDefinition OiGvtChair02A { get; } = new(
        Name: "DA_OI_OutpostFurnitureRecipeUnlock_Gvt_Chair_02_A",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Outpost/Unlocks/Gvt_Chair_02_A/DA_OI_OutpostFurnitureRecipeUnlock_Gvt_Chair_02_A",
        DevelopmentAvailability: 2,
        Tags: [
            "Item.Flag.Unlock",
            "Item.Flag.Persistent",
            "Outpost.ItemType.Unlock",
            "Online.Release.2.0",
        ],
        PersistenceDataAssetPath: null);

    /// <summary><c>DA_Persistence_OutpostFurnitureRecipeUnlock_Gvt_Chair_02_A</c>.</summary>
    public static OnlineItemBatch13PersistenceDefinition PersistenceGvtChair02A { get; } = new(
        Name: "DA_Persistence_OutpostFurnitureRecipeUnlock_Gvt_Chair_02_A",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Outpost/Unlocks/Gvt_Chair_02_A/DA_Persistence_OutpostFurnitureRecipeUnlock_Gvt_Chair_02_A",
        IdentifierTag: "Online.Item.Unlock.OutpostFurniture.Gvt_Chair_02_A",
        AssetId: -83028095);

    /// <summary><c>DA_UIMetaData_OutpostFurnitureRecipeUnlock_Gvt_Chair_02_A</c>.</summary>
    public static OnlineItemBatch13MetaDataDefinition UiGvtChair02A { get; } = new(
        Name: "DA_UIMetaData_OutpostFurnitureRecipeUnlock_Gvt_Chair_02_A",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Outpost/Unlocks/Gvt_Chair_02_A/DA_UIMetaData_OutpostFurnitureRecipeUnlock_Gvt_Chair_02_A",
        UnlockDescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_Inventory.ST_Inventory",
        UnlockDescriptionKey: "ID_INVENTORY_MISSING_FURNITUREBLUEPRINT",
        UnlockDescriptionSource: null,
        PersistenceDataAssetPath: null,
        OuterMetaDataProperties: null);

    /// <summary><c>DA_OI_OutpostFurnitureRecipeUnlock_Gvt_LampCeiling_01_A</c>.</summary>
    public static OnlineItemBatch13ObjectDefinition OiGvtLampCeiling01A { get; } = new(
        Name: "DA_OI_OutpostFurnitureRecipeUnlock_Gvt_LampCeiling_01_A",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Outpost/Unlocks/Gvt_LampCeiling_01_A/DA_OI_OutpostFurnitureRecipeUnlock_Gvt_LampCeiling_01_A",
        DevelopmentAvailability: 2,
        Tags: [
            "Item.Flag.Unlock",
            "Item.Flag.Persistent",
            "Outpost.ItemType.Unlock",
            "Online.Release.2.0",
        ],
        PersistenceDataAssetPath: null);

    /// <summary><c>DA_Persistence_OutpostFurnitureRecipeUnlock_Gvt_LampCeiling_01_A</c>.</summary>
    public static OnlineItemBatch13PersistenceDefinition PersistenceGvtLampCeiling01A { get; } = new(
        Name: "DA_Persistence_OutpostFurnitureRecipeUnlock_Gvt_LampCeiling_01_A",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Outpost/Unlocks/Gvt_LampCeiling_01_A/DA_Persistence_OutpostFurnitureRecipeUnlock_Gvt_LampCeiling_01_A",
        IdentifierTag: "Online.Item.Unlock.OutpostFurniture.Gvt_LampCeiling_01_A",
        AssetId: 2017623542);

    /// <summary><c>DA_UIMetaData_OutpostFurnitureRecipeUnlock_Gvt_LampCeiling_01_A</c>.</summary>
    public static OnlineItemBatch13MetaDataDefinition UiGvtLampCeiling01A { get; } = new(
        Name: "DA_UIMetaData_OutpostFurnitureRecipeUnlock_Gvt_LampCeiling_01_A",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Outpost/Unlocks/Gvt_LampCeiling_01_A/DA_UIMetaData_OutpostFurnitureRecipeUnlock_Gvt_LampCeiling_01_A",
        UnlockDescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_Inventory.ST_Inventory",
        UnlockDescriptionKey: "ID_INVENTORY_MISSING_FURNITUREBLUEPRINT",
        UnlockDescriptionSource: null,
        PersistenceDataAssetPath: null,
        OuterMetaDataProperties: null);

    /// <summary><c>DA_OI_OutpostFurnitureRecipeUnlock_Gvt_Sofa_01_A</c>.</summary>
    public static OnlineItemBatch13ObjectDefinition OiGvtSofa01A { get; } = new(
        Name: "DA_OI_OutpostFurnitureRecipeUnlock_Gvt_Sofa_01_A",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Outpost/Unlocks/Gvt_Sofa_01_A/DA_OI_OutpostFurnitureRecipeUnlock_Gvt_Sofa_01_A",
        DevelopmentAvailability: 2,
        Tags: [
            "Item.Flag.Unlock",
            "Item.Flag.Persistent",
            "Outpost.ItemType.Unlock",
            "Online.Release.2.0",
        ],
        PersistenceDataAssetPath: null);

    /// <summary><c>DA_Persistence_OutpostFurnitureRecipeUnlock_Gvt_Sofa_01_A</c>.</summary>
    public static OnlineItemBatch13PersistenceDefinition PersistenceGvtSofa01A { get; } = new(
        Name: "DA_Persistence_OutpostFurnitureRecipeUnlock_Gvt_Sofa_01_A",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Outpost/Unlocks/Gvt_Sofa_01_A/DA_Persistence_OutpostFurnitureRecipeUnlock_Gvt_Sofa_01_A",
        IdentifierTag: "Online.Item.Unlock.OutpostFurniture.Gvt_Sofa_01_A",
        AssetId: 1620599393);

    /// <summary><c>DA_UIMetaData_OutpostFurnitureRecipeUnlock_Gvt_Sofa_01_A</c>.</summary>
    public static OnlineItemBatch13MetaDataDefinition UiGvtSofa01A { get; } = new(
        Name: "DA_UIMetaData_OutpostFurnitureRecipeUnlock_Gvt_Sofa_01_A",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Outpost/Unlocks/Gvt_Sofa_01_A/DA_UIMetaData_OutpostFurnitureRecipeUnlock_Gvt_Sofa_01_A",
        UnlockDescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_Inventory.ST_Inventory",
        UnlockDescriptionKey: "ID_INVENTORY_MISSING_FURNITUREBLUEPRINT",
        UnlockDescriptionSource: null,
        PersistenceDataAssetPath: null,
        OuterMetaDataProperties: null);

    /// <summary><c>DA_OI_OutpostFurnitureRecipeUnlock_Gvt_Sofa_02_A</c>.</summary>
    public static OnlineItemBatch13ObjectDefinition OiGvtSofa02A { get; } = new(
        Name: "DA_OI_OutpostFurnitureRecipeUnlock_Gvt_Sofa_02_A",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Outpost/Unlocks/Gvt_Sofa_02_A/DA_OI_OutpostFurnitureRecipeUnlock_Gvt_Sofa_02_A",
        DevelopmentAvailability: 2,
        Tags: [
            "Item.Flag.Unlock",
            "Item.Flag.Persistent",
            "Outpost.ItemType.Unlock",
            "Online.Release.2.0",
        ],
        PersistenceDataAssetPath: null);

    /// <summary><c>DA_Persistence_OutpostFurnitureRecipeUnlock_Gvt_Sofa_02_A</c>.</summary>
    public static OnlineItemBatch13PersistenceDefinition PersistenceGvtSofa02A { get; } = new(
        Name: "DA_Persistence_OutpostFurnitureRecipeUnlock_Gvt_Sofa_02_A",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Outpost/Unlocks/Gvt_Sofa_02_A/DA_Persistence_OutpostFurnitureRecipeUnlock_Gvt_Sofa_02_A",
        IdentifierTag: "Online.Item.Unlock.OutpostFurniture.Gvt_Sofa_02_A",
        AssetId: 49828509);

    /// <summary><c>DA_UIMetaData_OutpostFurnitureRecipeUnlock_Gvt_Sofa_02_A</c>.</summary>
    public static OnlineItemBatch13MetaDataDefinition UiGvtSofa02A { get; } = new(
        Name: "DA_UIMetaData_OutpostFurnitureRecipeUnlock_Gvt_Sofa_02_A",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Outpost/Unlocks/Gvt_Sofa_02_A/DA_UIMetaData_OutpostFurnitureRecipeUnlock_Gvt_Sofa_02_A",
        UnlockDescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_Inventory.ST_Inventory",
        UnlockDescriptionKey: "ID_INVENTORY_MISSING_FURNITUREBLUEPRINT",
        UnlockDescriptionSource: null,
        PersistenceDataAssetPath: null,
        OuterMetaDataProperties: null);

    /// <summary><c>DA_OI_OutpostFurnitureRecipeUnlock_Gvt_Sofa_03_A</c>.</summary>
    public static OnlineItemBatch13ObjectDefinition OiGvtSofa03A { get; } = new(
        Name: "DA_OI_OutpostFurnitureRecipeUnlock_Gvt_Sofa_03_A",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Outpost/Unlocks/Gvt_Sofa_03_A/DA_OI_OutpostFurnitureRecipeUnlock_Gvt_Sofa_03_A",
        DevelopmentAvailability: 2,
        Tags: [
            "Item.Flag.Unlock",
            "Item.Flag.Persistent",
            "Outpost.ItemType.Unlock",
            "Online.Release.2.0",
        ],
        PersistenceDataAssetPath: null);

    /// <summary><c>DA_Persistence_OutpostFurnitureRecipeUnlock_Gvt_Sofa_03_A</c>.</summary>
    public static OnlineItemBatch13PersistenceDefinition PersistenceGvtSofa03A { get; } = new(
        Name: "DA_Persistence_OutpostFurnitureRecipeUnlock_Gvt_Sofa_03_A",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Outpost/Unlocks/Gvt_Sofa_03_A/DA_Persistence_OutpostFurnitureRecipeUnlock_Gvt_Sofa_03_A",
        IdentifierTag: "Online.Item.Unlock.OutpostFurniture.Gvt_Sofa_03_A",
        AssetId: -2061645142);

    /// <summary><c>DA_UIMetaData_OutpostFurnitureRecipeUnlock_Gvt_Sofa_03_A</c>.</summary>
    public static OnlineItemBatch13MetaDataDefinition UiGvtSofa03A { get; } = new(
        Name: "DA_UIMetaData_OutpostFurnitureRecipeUnlock_Gvt_Sofa_03_A",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Outpost/Unlocks/Gvt_Sofa_03_A/DA_UIMetaData_OutpostFurnitureRecipeUnlock_Gvt_Sofa_03_A",
        UnlockDescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_Inventory.ST_Inventory",
        UnlockDescriptionKey: "ID_INVENTORY_MISSING_FURNITUREBLUEPRINT",
        UnlockDescriptionSource: null,
        PersistenceDataAssetPath: null,
        OuterMetaDataProperties: null);

    /// <summary><c>DA_OI_OutpostFurnitureRecipeUnlock_HOR_Chair_01_A</c>.</summary>
    public static OnlineItemBatch13ObjectDefinition OiHorChair01A { get; } = new(
        Name: "DA_OI_OutpostFurnitureRecipeUnlock_HOR_Chair_01_A",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Outpost/Unlocks/HOR_Chair_01_A/DA_OI_OutpostFurnitureRecipeUnlock_HOR_Chair_01_A",
        DevelopmentAvailability: 2,
        Tags: [
            "Item.Flag.Unlock",
            "Item.Flag.Persistent",
            "Outpost.ItemType.Unlock",
            "Online.Release.2.0",
        ],
        PersistenceDataAssetPath: null);

    /// <summary>All nine extracted <c>DA_OI_*</c> definitions in batch 13.</summary>
    public static ImmutableArray<OnlineItemBatch13ObjectDefinition> Objects { get; } = [
        OiFloorLamp02A,
        OiGlassCeilingLamp01A,
        OiGvtChair01,
        OiGvtChair02A,
        OiGvtLampCeiling01A,
        OiGvtSofa01A,
        OiGvtSofa02A,
        OiGvtSofa03A,
        OiHorChair01A,
    ];

    /// <summary>All eight extracted <c>DA_Persistence_*</c> definitions in batch 13.</summary>
    public static ImmutableArray<OnlineItemBatch13PersistenceDefinition> Persistence { get; } = [
        PersistenceFloorLamp02A,
        PersistenceGlassCeilingLamp01A,
        PersistenceGvtChair01,
        PersistenceGvtChair02A,
        PersistenceGvtLampCeiling01A,
        PersistenceGvtSofa01A,
        PersistenceGvtSofa02A,
        PersistenceGvtSofa03A,
    ];

    /// <summary>All eight extracted <c>DA_UIMetaData_*</c> definitions in batch 13.</summary>
    public static ImmutableArray<OnlineItemBatch13MetaDataDefinition> MetaData { get; } = [
        UiFloorLamp02A,
        UiGlassCeilingLamp01A,
        UiGvtChair01,
        UiGvtChair02A,
        UiGvtLampCeiling01A,
        UiGvtSofa01A,
        UiGvtSofa02A,
        UiGvtSofa03A,
    ];
}
