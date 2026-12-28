using System.Collections.Immutable;

namespace Ares.Structs.Game.Inventory;

/// <summary>Verified cooked properties for a <c>DA_Persistence_*</c> furniture unlock asset in online items batch 23.</summary>
public sealed record OnlineItemBatch23PersistenceDefinition(
    string Name,
    string DataAssetPackage,
    string IdentifierTag,
    int AssetId);

/// <summary>Verified cooked properties for a <c>DA_OI_*</c> furniture unlock asset in online items batch 23.</summary>
public sealed record OnlineItemBatch23ObjectDefinition(
    string Name,
    string DataAssetPackage,
    int DevelopmentAvailability,
    ImmutableArray<string> Tags,
    string? PersistenceDataAssetPath);

/// <summary>
/// Verified cooked properties for a nested <c>UIUnlockMetaDataItem_0</c> export inside a
/// <c>DA_UIMetaData_*</c> package in online items batch 23. Undecoded outer exports, unresolved
/// import references, and empty localized source strings remain explicitly <c>null</c>.
/// </summary>
public sealed record OnlineItemBatch23MetaDataDefinition(
    string Name,
    string DataAssetPackage,
    string UnlockDescriptionNamespace,
    string UnlockDescriptionKey,
    string? UnlockDescriptionSource,
    string? PersistenceDataAssetPath,
    string? OuterMetaDataProperties);

/// <summary>
/// Online item furniture recipe unlock definitions (batch 23, 25 packages / 34 exports) extracted
/// from cooked Arc Raiders 2.3.0 (UE 5.7.4, CL1438640) assets. Undecoded, absent, unresolved, or
/// empty fields remain explicitly <c>null</c>.
/// </summary>
public static class OnlineItemsBatch23Catalog
{
    /// <summary><c>DA_UIMetaData_OutpostFurnitureRecipeUnlock_Res_Table_03_A</c>.</summary>
    public static OnlineItemBatch23MetaDataDefinition UiResTable03A { get; } = new(
        Name: "DA_UIMetaData_OutpostFurnitureRecipeUnlock_Res_Table_03_A",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Outpost/Unlocks/Res_Table_03_A/DA_UIMetaData_OutpostFurnitureRecipeUnlock_Res_Table_03_A",
        UnlockDescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_Inventory.ST_Inventory",
        UnlockDescriptionKey: "ID_INVENTORY_MISSING_FURNITUREBLUEPRINT",
        UnlockDescriptionSource: null,
        PersistenceDataAssetPath: null,
        OuterMetaDataProperties: null);

    /// <summary><c>DA_OI_OutpostFurnitureRecipeUnlock_Rsr_Cabinet_M_02_X100cm_B</c>.</summary>
    public static OnlineItemBatch23ObjectDefinition OiRsrCabinetM02X100cmB { get; } = new(
        Name: "DA_OI_OutpostFurnitureRecipeUnlock_Rsr_Cabinet_M_02_X100cm_B",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Outpost/Unlocks/Rsr_Cabinet_M_02_X100cm_B/DA_OI_OutpostFurnitureRecipeUnlock_Rsr_Cabinet_M_02_X100cm_B",
        DevelopmentAvailability: 2,
        Tags: [
            "Item.Flag.Unlock",
            "Item.Flag.Persistent",
            "Outpost.ItemType.Unlock",
            "Online.Release.2.0",
        ],
        PersistenceDataAssetPath: null);

    /// <summary><c>DA_Persistence_OutpostFurnitureRecipeUnlock_Rsr_Cabinet_M_02_X100cm_B</c>.</summary>
    public static OnlineItemBatch23PersistenceDefinition PersistenceRsrCabinetM02X100cmB { get; } = new(
        Name: "DA_Persistence_OutpostFurnitureRecipeUnlock_Rsr_Cabinet_M_02_X100cm_B",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Outpost/Unlocks/Rsr_Cabinet_M_02_X100cm_B/DA_Persistence_OutpostFurnitureRecipeUnlock_Rsr_Cabinet_M_02_X100cm_B",
        IdentifierTag: "Online.Item.Unlock.OutpostFurniture.Rsr_Cabinet_M_02_X100cm_B",
        AssetId: 1303791869);

    /// <summary><c>DA_UIMetaData_OutpostFurnitureRecipeUnlock_Rsr_Cabinet_M_02_X100cm_B</c>.</summary>
    public static OnlineItemBatch23MetaDataDefinition UiRsrCabinetM02X100cmB { get; } = new(
        Name: "DA_UIMetaData_OutpostFurnitureRecipeUnlock_Rsr_Cabinet_M_02_X100cm_B",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Outpost/Unlocks/Rsr_Cabinet_M_02_X100cm_B/DA_UIMetaData_OutpostFurnitureRecipeUnlock_Rsr_Cabinet_M_02_X100cm_B",
        UnlockDescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_Inventory.ST_Inventory",
        UnlockDescriptionKey: "ID_INVENTORY_MISSING_FURNITUREBLUEPRINT",
        UnlockDescriptionSource: null,
        PersistenceDataAssetPath: null,
        OuterMetaDataProperties: null);

    /// <summary><c>DA_OI_OutpostFurnitureRecipeUnlock_Rsr_Cabinet_M_02_X200cm_B</c>.</summary>
    public static OnlineItemBatch23ObjectDefinition OiRsrCabinetM02X200cmB { get; } = new(
        Name: "DA_OI_OutpostFurnitureRecipeUnlock_Rsr_Cabinet_M_02_X200cm_B",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Outpost/Unlocks/Rsr_Cabinet_M_02_X200cm_B/DA_OI_OutpostFurnitureRecipeUnlock_Rsr_Cabinet_M_02_X200cm_B",
        DevelopmentAvailability: 2,
        Tags: [
            "Item.Flag.Unlock",
            "Item.Flag.Persistent",
            "Outpost.ItemType.Unlock",
            "Online.Release.2.0",
        ],
        PersistenceDataAssetPath: null);

    /// <summary><c>DA_Persistence_OutpostFurnitureRecipeUnlock_Rsr_Cabinet_M_02_X200cm_B</c>.</summary>
    public static OnlineItemBatch23PersistenceDefinition PersistenceRsrCabinetM02X200cmB { get; } = new(
        Name: "DA_Persistence_OutpostFurnitureRecipeUnlock_Rsr_Cabinet_M_02_X200cm_B",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Outpost/Unlocks/Rsr_Cabinet_M_02_X200cm_B/DA_Persistence_OutpostFurnitureRecipeUnlock_Rsr_Cabinet_M_02_X200cm_B",
        IdentifierTag: "Online.Item.Unlock.OutpostFurniture.Rsr_Cabinet_M_02_X200cm_B",
        AssetId: 513700364);

    /// <summary><c>DA_UIMetaData_OutpostFurnitureRecipeUnlock_Rsr_Cabinet_M_02_X200cm_B</c>.</summary>
    public static OnlineItemBatch23MetaDataDefinition UiRsrCabinetM02X200cmB { get; } = new(
        Name: "DA_UIMetaData_OutpostFurnitureRecipeUnlock_Rsr_Cabinet_M_02_X200cm_B",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Outpost/Unlocks/Rsr_Cabinet_M_02_X200cm_B/DA_UIMetaData_OutpostFurnitureRecipeUnlock_Rsr_Cabinet_M_02_X200cm_B",
        UnlockDescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_Inventory.ST_Inventory",
        UnlockDescriptionKey: "ID_INVENTORY_MISSING_FURNITUREBLUEPRINT",
        UnlockDescriptionSource: null,
        PersistenceDataAssetPath: null,
        OuterMetaDataProperties: null);

    /// <summary><c>DA_OI_OutpostFurnitureRecipeUnlock_Rsr_Cabinet_S_01_B</c>.</summary>
    public static OnlineItemBatch23ObjectDefinition OiRsrCabinetS01B { get; } = new(
        Name: "DA_OI_OutpostFurnitureRecipeUnlock_Rsr_Cabinet_S_01_B",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Outpost/Unlocks/Rsr_Cabinet_S_01_B/DA_OI_OutpostFurnitureRecipeUnlock_Rsr_Cabinet_S_01_B",
        DevelopmentAvailability: 2,
        Tags: [
            "Item.Flag.Unlock",
            "Item.Flag.Persistent",
            "Outpost.ItemType.Unlock",
            "Online.Release.2.0",
        ],
        PersistenceDataAssetPath: null);

    /// <summary><c>DA_Persistence_OutpostFurnitureRecipeUnlock_Rsr_Cabinet_S_01_B</c>.</summary>
    public static OnlineItemBatch23PersistenceDefinition PersistenceRsrCabinetS01B { get; } = new(
        Name: "DA_Persistence_OutpostFurnitureRecipeUnlock_Rsr_Cabinet_S_01_B",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Outpost/Unlocks/Rsr_Cabinet_S_01_B/DA_Persistence_OutpostFurnitureRecipeUnlock_Rsr_Cabinet_S_01_B",
        IdentifierTag: "Online.Item.Unlock.OutpostFurniture.Rsr_Cabinet_S_01_B",
        AssetId: 368336147);

    /// <summary><c>DA_UIMetaData_OutpostFurnitureRecipeUnlock_Rsr_Cabinet_S_01_B</c>.</summary>
    public static OnlineItemBatch23MetaDataDefinition UiRsrCabinetS01B { get; } = new(
        Name: "DA_UIMetaData_OutpostFurnitureRecipeUnlock_Rsr_Cabinet_S_01_B",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Outpost/Unlocks/Rsr_Cabinet_S_01_B/DA_UIMetaData_OutpostFurnitureRecipeUnlock_Rsr_Cabinet_S_01_B",
        UnlockDescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_Inventory.ST_Inventory",
        UnlockDescriptionKey: "ID_INVENTORY_MISSING_FURNITUREBLUEPRINT",
        UnlockDescriptionSource: null,
        PersistenceDataAssetPath: null,
        OuterMetaDataProperties: null);

    /// <summary><c>DA_OI_OutpostFurnitureRecipeUnlock_Rsr_Cabinet_S_02_A_Blue</c>.</summary>
    public static OnlineItemBatch23ObjectDefinition OiRsrCabinetS02ABlue { get; } = new(
        Name: "DA_OI_OutpostFurnitureRecipeUnlock_Rsr_Cabinet_S_02_A_Blue",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Outpost/Unlocks/Rsr_Cabinet_S_02_A_Blue/DA_OI_OutpostFurnitureRecipeUnlock_Rsr_Cabinet_S_02_A_Blue",
        DevelopmentAvailability: 2,
        Tags: [
            "Item.Flag.Unlock",
            "Item.Flag.Persistent",
            "Outpost.ItemType.Unlock",
            "Online.Release.2.0",
        ],
        PersistenceDataAssetPath: null);

    /// <summary><c>DA_Persistence_OutpostFurnitureRecipeUnlock_Rsr_Cabinet_S_02_A_Blue</c>.</summary>
    public static OnlineItemBatch23PersistenceDefinition PersistenceRsrCabinetS02ABlue { get; } = new(
        Name: "DA_Persistence_OutpostFurnitureRecipeUnlock_Rsr_Cabinet_S_02_A_Blue",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Outpost/Unlocks/Rsr_Cabinet_S_02_A_Blue/DA_Persistence_OutpostFurnitureRecipeUnlock_Rsr_Cabinet_S_02_A_Blue",
        IdentifierTag: "Online.Item.Unlock.OutpostFurniture.Rsr_Cabinet_S_02_A_Blue",
        AssetId: -940317268);

    /// <summary><c>DA_UIMetaData_OutpostFurnitureRecipeUnlock_Rsr_Cabinet_S_02_A_Blue</c>.</summary>
    public static OnlineItemBatch23MetaDataDefinition UiRsrCabinetS02ABlue { get; } = new(
        Name: "DA_UIMetaData_OutpostFurnitureRecipeUnlock_Rsr_Cabinet_S_02_A_Blue",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Outpost/Unlocks/Rsr_Cabinet_S_02_A_Blue/DA_UIMetaData_OutpostFurnitureRecipeUnlock_Rsr_Cabinet_S_02_A_Blue",
        UnlockDescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_Inventory.ST_Inventory",
        UnlockDescriptionKey: "ID_INVENTORY_MISSING_FURNITUREBLUEPRINT",
        UnlockDescriptionSource: null,
        PersistenceDataAssetPath: null,
        OuterMetaDataProperties: null);

    /// <summary><c>DA_OI_OutpostFurnitureRecipeUnlock_Rsr_CeilingLight_01_A</c>.</summary>
    public static OnlineItemBatch23ObjectDefinition OiRsrCeilingLight01A { get; } = new(
        Name: "DA_OI_OutpostFurnitureRecipeUnlock_Rsr_CeilingLight_01_A",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Outpost/Unlocks/Rsr_CeilingLight_01_A/DA_OI_OutpostFurnitureRecipeUnlock_Rsr_CeilingLight_01_A",
        DevelopmentAvailability: 2,
        Tags: [
            "Item.Flag.Unlock",
            "Item.Flag.Persistent",
            "Outpost.ItemType.Unlock",
            "Online.Release.2.0",
        ],
        PersistenceDataAssetPath: null);

    /// <summary><c>DA_Persistence_OutpostFurnitureRecipeUnlock_Rsr_CeilingLight_01_A</c>.</summary>
    public static OnlineItemBatch23PersistenceDefinition PersistenceRsrCeilingLight01A { get; } = new(
        Name: "DA_Persistence_OutpostFurnitureRecipeUnlock_Rsr_CeilingLight_01_A",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Outpost/Unlocks/Rsr_CeilingLight_01_A/DA_Persistence_OutpostFurnitureRecipeUnlock_Rsr_CeilingLight_01_A",
        IdentifierTag: "Online.Item.Unlock.OutpostFurniture.Rsr_CeilingLight_01_A",
        AssetId: -206625251);

    /// <summary><c>DA_UIMetaData_OutpostFurnitureRecipeUnlock_Rsr_CeilingLight_01_A</c>.</summary>
    public static OnlineItemBatch23MetaDataDefinition UiRsrCeilingLight01A { get; } = new(
        Name: "DA_UIMetaData_OutpostFurnitureRecipeUnlock_Rsr_CeilingLight_01_A",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Outpost/Unlocks/Rsr_CeilingLight_01_A/DA_UIMetaData_OutpostFurnitureRecipeUnlock_Rsr_CeilingLight_01_A",
        UnlockDescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_Inventory.ST_Inventory",
        UnlockDescriptionKey: "ID_INVENTORY_MISSING_FURNITUREBLUEPRINT",
        UnlockDescriptionSource: null,
        PersistenceDataAssetPath: null,
        OuterMetaDataProperties: null);

    /// <summary><c>DA_OI_OutpostFurnitureRecipeUnlock_Rsr_Chair_01_A</c>.</summary>
    public static OnlineItemBatch23ObjectDefinition OiRsrChair01A { get; } = new(
        Name: "DA_OI_OutpostFurnitureRecipeUnlock_Rsr_Chair_01_A",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Outpost/Unlocks/Rsr_Chair_01_A/DA_OI_OutpostFurnitureRecipeUnlock_Rsr_Chair_01_A",
        DevelopmentAvailability: 2,
        Tags: [
            "Item.Flag.Unlock",
            "Item.Flag.Persistent",
            "Outpost.ItemType.Unlock",
            "Online.Release.2.0",
        ],
        PersistenceDataAssetPath: null);

    /// <summary><c>DA_Persistence_OutpostFurnitureRecipeUnlock_Rsr_Chair_01_A</c>.</summary>
    public static OnlineItemBatch23PersistenceDefinition PersistenceRsrChair01A { get; } = new(
        Name: "DA_Persistence_OutpostFurnitureRecipeUnlock_Rsr_Chair_01_A",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Outpost/Unlocks/Rsr_Chair_01_A/DA_Persistence_OutpostFurnitureRecipeUnlock_Rsr_Chair_01_A",
        IdentifierTag: "Online.Item.Unlock.OutpostFurniture.Rsr_Chair_01_A",
        AssetId: 1593637807);

    /// <summary><c>DA_UIMetaData_OutpostFurnitureRecipeUnlock_Rsr_Chair_01_A</c>.</summary>
    public static OnlineItemBatch23MetaDataDefinition UiRsrChair01A { get; } = new(
        Name: "DA_UIMetaData_OutpostFurnitureRecipeUnlock_Rsr_Chair_01_A",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Outpost/Unlocks/Rsr_Chair_01_A/DA_UIMetaData_OutpostFurnitureRecipeUnlock_Rsr_Chair_01_A",
        UnlockDescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_Inventory.ST_Inventory",
        UnlockDescriptionKey: "ID_INVENTORY_MISSING_FURNITUREBLUEPRINT",
        UnlockDescriptionSource: null,
        PersistenceDataAssetPath: null,
        OuterMetaDataProperties: null);

    /// <summary><c>DA_OI_OutpostFurnitureRecipeUnlock_Rsr_Chair_02_A</c>.</summary>
    public static OnlineItemBatch23ObjectDefinition OiRsrChair02A { get; } = new(
        Name: "DA_OI_OutpostFurnitureRecipeUnlock_Rsr_Chair_02_A",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Outpost/Unlocks/Rsr_Chair_02_A/DA_OI_OutpostFurnitureRecipeUnlock_Rsr_Chair_02_A",
        DevelopmentAvailability: 2,
        Tags: [
            "Item.Flag.Unlock",
            "Item.Flag.Persistent",
            "Outpost.ItemType.Unlock",
            "Online.Release.2.0",
        ],
        PersistenceDataAssetPath: null);

    /// <summary><c>DA_Persistence_OutpostFurnitureRecipeUnlock_Rsr_Chair_02_A</c>.</summary>
    public static OnlineItemBatch23PersistenceDefinition PersistenceRsrChair02A { get; } = new(
        Name: "DA_Persistence_OutpostFurnitureRecipeUnlock_Rsr_Chair_02_A",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Outpost/Unlocks/Rsr_Chair_02_A/DA_Persistence_OutpostFurnitureRecipeUnlock_Rsr_Chair_02_A",
        IdentifierTag: "Online.Item.Unlock.OutpostFurniture.Rsr_Chair_02_A",
        AssetId: 1306325514);

    /// <summary><c>DA_UIMetaData_OutpostFurnitureRecipeUnlock_Rsr_Chair_02_A</c>.</summary>
    public static OnlineItemBatch23MetaDataDefinition UiRsrChair02A { get; } = new(
        Name: "DA_UIMetaData_OutpostFurnitureRecipeUnlock_Rsr_Chair_02_A",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Outpost/Unlocks/Rsr_Chair_02_A/DA_UIMetaData_OutpostFurnitureRecipeUnlock_Rsr_Chair_02_A",
        UnlockDescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_Inventory.ST_Inventory",
        UnlockDescriptionKey: "ID_INVENTORY_MISSING_FURNITUREBLUEPRINT",
        UnlockDescriptionSource: null,
        PersistenceDataAssetPath: null,
        OuterMetaDataProperties: null);

    /// <summary><c>DA_OI_OutpostFurnitureRecipeUnlock_Rsr_Stool_01_A</c>.</summary>
    public static OnlineItemBatch23ObjectDefinition OiRsrStool01A { get; } = new(
        Name: "DA_OI_OutpostFurnitureRecipeUnlock_Rsr_Stool_01_A",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Outpost/Unlocks/Rsr_Stool_01_A/DA_OI_OutpostFurnitureRecipeUnlock_Rsr_Stool_01_A",
        DevelopmentAvailability: 2,
        Tags: [
            "Item.Flag.Unlock",
            "Item.Flag.Persistent",
            "Outpost.ItemType.Unlock",
            "Online.Release.2.0",
        ],
        PersistenceDataAssetPath: null);

    /// <summary><c>DA_Persistence_OutpostFurnitureRecipeUnlock_Rsr_Stool_01_A</c>.</summary>
    public static OnlineItemBatch23PersistenceDefinition PersistenceRsrStool01A { get; } = new(
        Name: "DA_Persistence_OutpostFurnitureRecipeUnlock_Rsr_Stool_01_A",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Outpost/Unlocks/Rsr_Stool_01_A/DA_Persistence_OutpostFurnitureRecipeUnlock_Rsr_Stool_01_A",
        IdentifierTag: "Online.Item.Unlock.OutpostFurniture.Rsr_Stool_01_A",
        AssetId: 488118813);

    /// <summary><c>DA_UIMetaData_OutpostFurnitureRecipeUnlock_Rsr_Stool_01_A</c>.</summary>
    public static OnlineItemBatch23MetaDataDefinition UiRsrStool01A { get; } = new(
        Name: "DA_UIMetaData_OutpostFurnitureRecipeUnlock_Rsr_Stool_01_A",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Outpost/Unlocks/Rsr_Stool_01_A/DA_UIMetaData_OutpostFurnitureRecipeUnlock_Rsr_Stool_01_A",
        UnlockDescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_Inventory.ST_Inventory",
        UnlockDescriptionKey: "ID_INVENTORY_MISSING_FURNITUREBLUEPRINT",
        UnlockDescriptionSource: null,
        PersistenceDataAssetPath: null,
        OuterMetaDataProperties: null);

    /// <summary>All eight extracted <c>DA_OI_*</c> definitions in batch 23.</summary>
    public static ImmutableArray<OnlineItemBatch23ObjectDefinition> Objects { get; } = [
        OiRsrCabinetM02X100cmB,
        OiRsrCabinetM02X200cmB,
        OiRsrCabinetS01B,
        OiRsrCabinetS02ABlue,
        OiRsrCeilingLight01A,
        OiRsrChair01A,
        OiRsrChair02A,
        OiRsrStool01A,
    ];

    /// <summary>All eight extracted <c>DA_Persistence_*</c> definitions in batch 23.</summary>
    public static ImmutableArray<OnlineItemBatch23PersistenceDefinition> Persistence { get; } = [
        PersistenceRsrCabinetM02X100cmB,
        PersistenceRsrCabinetM02X200cmB,
        PersistenceRsrCabinetS01B,
        PersistenceRsrCabinetS02ABlue,
        PersistenceRsrCeilingLight01A,
        PersistenceRsrChair01A,
        PersistenceRsrChair02A,
        PersistenceRsrStool01A,
    ];

    /// <summary>All nine extracted <c>DA_UIMetaData_*</c> definitions in batch 23.</summary>
    public static ImmutableArray<OnlineItemBatch23MetaDataDefinition> MetaData { get; } = [
        UiResTable03A,
        UiRsrCabinetM02X100cmB,
        UiRsrCabinetM02X200cmB,
        UiRsrCabinetS01B,
        UiRsrCabinetS02ABlue,
        UiRsrCeilingLight01A,
        UiRsrChair01A,
        UiRsrChair02A,
        UiRsrStool01A,
    ];
}
