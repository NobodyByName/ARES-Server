using System.Collections.Immutable;

namespace Ares.Structs.Game.Inventory;

/// <summary>Verified cooked properties for a <c>DA_Persistence_Unlock_ItemSkin_*</c> asset in online items batch 18.</summary>
public sealed record OnlineItemBatch18PersistenceDefinition(
    string Name,
    string DataAssetPackage,
    string IdentifierTag,
    int AssetId);

/// <summary>Verified cooked properties for a <c>DA_OI_Unlock_ItemSkin_*</c> asset in online items batch 18.</summary>
public sealed record OnlineItemBatch18ObjectDefinition(
    string Name,
    string DataAssetPackage,
    int DevelopmentAvailability,
    ImmutableArray<string> Tags,
    string? PersistenceDataAssetPath);

/// <summary>
/// Verified cooked properties for a nested <c>UIUnlockMetaDataItem_0</c> export inside a
/// <c>DA_UIMetaData_Unlock_ItemSkin_*</c> package in online items batch 18. Undecoded outer
/// exports, unresolved import references, and empty localized source strings remain explicitly <c>null</c>.
/// </summary>
public sealed record OnlineItemBatch18MetaDataDefinition(
    string Name,
    string DataAssetPackage,
    string UnlockDescriptionNamespace,
    string UnlockDescriptionKey,
    string? UnlockDescriptionSource,
    string? PersistenceDataAssetPath,
    string? OuterMetaDataProperties);

/// <summary>
/// Online item skin unlock definitions (batch 18, 25 packages / 33 exports) extracted from cooked
/// Arc Raiders 2.3.0 (UE 5.7.4, CL1438640) assets under <c>/Game/Pioneer/Online/Items/Unlocks/</c>.
/// Undecoded, absent, unresolved, or empty fields remain explicitly <c>null</c>.
/// </summary>
public static class OnlineItemsBatch18Catalog
{
    /// <summary><c>DA_OI_Unlock_ItemSkin_RelicTerracotta</c>.</summary>
    public static OnlineItemBatch18ObjectDefinition OiRelicTerracotta { get; } = new(
        Name: "DA_OI_Unlock_ItemSkin_RelicTerracotta",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Unlocks/ItemSkin_RelicTerracotta/DA_OI_Unlock_ItemSkin_RelicTerracotta",
        DevelopmentAvailability: 2,
        Tags: [
            "Item.Flag.Unlock",
            "Item.Flag.Persistent",
            "Item.Flag.Unique",
            "ItemSkin.ItemType.Unlock",
            "ItemSkin.Identity.RelicTerracotta",
            "Online.Release.2.6",
        ],
        PersistenceDataAssetPath: null);

    /// <summary><c>DA_OI_Unlock_ItemSkin_Outlander</c>.</summary>
    public static OnlineItemBatch18ObjectDefinition OiOutlander { get; } = new(
        Name: "DA_OI_Unlock_ItemSkin_Outlander",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Unlocks/ItemSkin_Outlander/DA_OI_Unlock_ItemSkin_Outlander",
        DevelopmentAvailability: 2,
        Tags: [
            "Item.Flag.Unlock",
            "Item.Flag.Persistent",
            "ItemSkin.ItemType.Unlock",
            "ItemSkin.Identity.Outlander",
            "Online.Release.2.0",
            "Item.Flag.Unique",
        ],
        PersistenceDataAssetPath: null);

    /// <summary><c>DA_Persistence_Unlock_ItemSkin_Outlander</c>.</summary>
    public static OnlineItemBatch18PersistenceDefinition PersistenceOutlander { get; } = new(
        Name: "DA_Persistence_Unlock_ItemSkin_Outlander",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Unlocks/ItemSkin_Outlander/DA_Persistence_Unlock_ItemSkin_Outlander",
        IdentifierTag: "Online.Item.Unlock.ItemSkin.Outlander",
        AssetId: -29009750);

    /// <summary><c>DA_UIMetaData_Unlock_ItemSkin_Outlander</c>.</summary>
    public static OnlineItemBatch18MetaDataDefinition UiOutlander { get; } = new(
        Name: "DA_UIMetaData_Unlock_ItemSkin_Outlander",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Unlocks/ItemSkin_Outlander/DA_UIMetaData_Unlock_ItemSkin_Outlander",
        UnlockDescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_ItemSkins.ST_ItemSkins",
        UnlockDescriptionKey: "ID_ITEMSKINS_OUTLANDER_UNLOCK_REQUIREMENT",
        UnlockDescriptionSource: null,
        PersistenceDataAssetPath: null,
        OuterMetaDataProperties: null);

    /// <summary><c>DA_OI_Unlock_ItemSkin_OrganicIsland</c>.</summary>
    public static OnlineItemBatch18ObjectDefinition OiOrganicIsland { get; } = new(
        Name: "DA_OI_Unlock_ItemSkin_OrganicIsland",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Unlocks/ItemSkin_OrganicIsland/DA_OI_Unlock_ItemSkin_OrganicIsland",
        DevelopmentAvailability: 2,
        Tags: [
            "Item.Flag.Unlock",
            "Item.Flag.Persistent",
            "ItemSkin.ItemType.Unlock",
            "ItemSkin.Identity.OrganicIsland",
            "Online.Release.2.0",
            "Item.Flag.Unique",
        ],
        PersistenceDataAssetPath: null);

    /// <summary><c>DA_Persistence_Unlock_ItemSkin_OrganicIsland</c>.</summary>
    public static OnlineItemBatch18PersistenceDefinition PersistenceOrganicIsland { get; } = new(
        Name: "DA_Persistence_Unlock_ItemSkin_OrganicIsland",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Unlocks/ItemSkin_OrganicIsland/DA_Persistence_Unlock_ItemSkin_OrganicIsland",
        IdentifierTag: "Online.Item.Unlock.ItemSkin.OrganicIsland",
        AssetId: -1188552717);

    /// <summary><c>DA_UIMetaData_Unlock_ItemSkin_OrganicIsland</c>.</summary>
    public static OnlineItemBatch18MetaDataDefinition UiOrganicIsland { get; } = new(
        Name: "DA_UIMetaData_Unlock_ItemSkin_OrganicIsland",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Unlocks/ItemSkin_OrganicIsland/DA_UIMetaData_Unlock_ItemSkin_OrganicIsland",
        UnlockDescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_ItemSkins.ST_ItemSkins",
        UnlockDescriptionKey: "ID_ITEMSKINS_ORGANICISLAND_UNLOCK_REQUIREMENT",
        UnlockDescriptionSource: null,
        PersistenceDataAssetPath: null,
        OuterMetaDataProperties: null);

    /// <summary><c>DA_OI_Unlock_ItemSkin_MuralTree</c>.</summary>
    public static OnlineItemBatch18ObjectDefinition OiMuralTree { get; } = new(
        Name: "DA_OI_Unlock_ItemSkin_MuralTree",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Unlocks/ItemSkin_MuralTree/DA_OI_Unlock_ItemSkin_MuralTree",
        DevelopmentAvailability: 2,
        Tags: [
            "Item.Flag.Unlock",
            "Item.Flag.Persistent",
            "ItemSkin.ItemType.Unlock",
            "ItemSkin.Identity.MuralTree",
            "Online.Release.2.0",
            "Item.Flag.Unique",
        ],
        PersistenceDataAssetPath: null);

    /// <summary><c>DA_Persistence_Unlock_ItemSkin_MuralTree</c>.</summary>
    public static OnlineItemBatch18PersistenceDefinition PersistenceMuralTree { get; } = new(
        Name: "DA_Persistence_Unlock_ItemSkin_MuralTree",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Unlocks/ItemSkin_MuralTree/DA_Persistence_Unlock_ItemSkin_MuralTree",
        IdentifierTag: "Online.Item.Unlock.ItemSkin.MuralTree",
        AssetId: -1570406439);

    /// <summary><c>DA_UIMetaData_Unlock_ItemSkin_MuralTree</c>.</summary>
    public static OnlineItemBatch18MetaDataDefinition UiMuralTree { get; } = new(
        Name: "DA_UIMetaData_Unlock_ItemSkin_MuralTree",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Unlocks/ItemSkin_MuralTree/DA_UIMetaData_Unlock_ItemSkin_MuralTree",
        UnlockDescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_ItemSkins.ST_ItemSkins",
        UnlockDescriptionKey: "ID_ITEMSKINS_MURALTREE_UNLOCK_REQUIREMENT",
        UnlockDescriptionSource: null,
        PersistenceDataAssetPath: null,
        OuterMetaDataProperties: null);

    /// <summary><c>DA_OI_Unlock_ItemSkin_GreasedIndex</c>.</summary>
    public static OnlineItemBatch18ObjectDefinition OiGreasedIndex { get; } = new(
        Name: "DA_OI_Unlock_ItemSkin_GreasedIndex",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Unlocks/ItemSkin_GreasedIndex/DA_OI_Unlock_ItemSkin_GreasedIndex",
        DevelopmentAvailability: 2,
        Tags: [
            "Item.Flag.Unlock",
            "Item.Flag.Persistent",
            "Item.Flag.Unique",
            "ItemSkin.ItemType.Unlock",
            "ItemSkin.Identity.GreasedIndex",
            "Online.Release.2.6",
        ],
        PersistenceDataAssetPath: null);

    /// <summary><c>DA_Persistence_Unlock_ItemSkin_GreasedIndex</c>.</summary>
    public static OnlineItemBatch18PersistenceDefinition PersistenceGreasedIndex { get; } = new(
        Name: "DA_Persistence_Unlock_ItemSkin_GreasedIndex",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Unlocks/ItemSkin_GreasedIndex/DA_Persistence_Unlock_ItemSkin_GreasedIndex",
        IdentifierTag: "Online.Item.Unlock.ItemSkin.GreasedIndex",
        AssetId: -2111859229);

    /// <summary><c>DA_UIMetaData_Unlock_ItemSkin_GreasedIndex</c>.</summary>
    public static OnlineItemBatch18MetaDataDefinition UiGreasedIndex { get; } = new(
        Name: "DA_UIMetaData_Unlock_ItemSkin_GreasedIndex",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Unlocks/ItemSkin_GreasedIndex/DA_UIMetaData_Unlock_ItemSkin_GreasedIndex",
        UnlockDescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_ItemSkins.ST_ItemSkins",
        UnlockDescriptionKey: "ID_ITEMSKINS_GREASEDINDEX_UNLOCK_REQUIREMENT",
        UnlockDescriptionSource: null,
        PersistenceDataAssetPath: null,
        OuterMetaDataProperties: null);

    /// <summary><c>DA_OI_Unlock_ItemSkin_Fulgurite</c>.</summary>
    public static OnlineItemBatch18ObjectDefinition OiFulgurite { get; } = new(
        Name: "DA_OI_Unlock_ItemSkin_Fulgurite",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Unlocks/ItemSkin_Fulgurite/DA_OI_Unlock_ItemSkin_Fulgurite",
        DevelopmentAvailability: 2,
        Tags: [
            "Item.Flag.Unlock",
            "Item.Flag.Persistent",
            "Item.Flag.Unique",
            "ItemSkin.ItemType.Unlock",
            "ItemSkin.Identity.Fulgurite",
            "Online.Release.2.9",
        ],
        PersistenceDataAssetPath: null);

    /// <summary><c>DA_Persistence_Unlock_ItemSkin_Fulgurite</c>.</summary>
    public static OnlineItemBatch18PersistenceDefinition PersistenceFulgurite { get; } = new(
        Name: "DA_Persistence_Unlock_ItemSkin_Fulgurite",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Unlocks/ItemSkin_Fulgurite/DA_Persistence_Unlock_ItemSkin_Fulgurite",
        IdentifierTag: "Online.Item.Unlock.ItemSkin.Fulgurite",
        AssetId: -154697233);

    /// <summary><c>DA_UIMetaData_Unlock_ItemSkin_Fulgurite</c>.</summary>
    public static OnlineItemBatch18MetaDataDefinition UiFulgurite { get; } = new(
        Name: "DA_UIMetaData_Unlock_ItemSkin_Fulgurite",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Unlocks/ItemSkin_Fulgurite/DA_UIMetaData_Unlock_ItemSkin_Fulgurite",
        UnlockDescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_ItemSkins.ST_ItemSkins",
        UnlockDescriptionKey: "ID_ITEMSKINS_FULGURITE_UNLOCK_REQUIREMENT",
        UnlockDescriptionSource: null,
        PersistenceDataAssetPath: null,
        OuterMetaDataProperties: null);

    /// <summary><c>DA_OI_Unlock_ItemSkin_DustStrokeCamo</c>.</summary>
    public static OnlineItemBatch18ObjectDefinition OiDustStrokeCamo { get; } = new(
        Name: "DA_OI_Unlock_ItemSkin_DustStrokeCamo",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Unlocks/ItemSkin_DustStrokeCamo/DA_OI_Unlock_ItemSkin_DustStrokeCamo",
        DevelopmentAvailability: 2,
        Tags: [
            "Item.Flag.Unlock",
            "Item.Flag.Persistent",
            "ItemSkin.ItemType.Unlock",
            "ItemSkin.Identity.DustStrokeCamo",
            "Online.Release.2.0",
            "Item.Flag.Unique",
        ],
        PersistenceDataAssetPath: null);

    /// <summary><c>DA_Persistence_Unlock_ItemSkin_DustStrokeCamo</c>.</summary>
    public static OnlineItemBatch18PersistenceDefinition PersistenceDustStrokeCamo { get; } = new(
        Name: "DA_Persistence_Unlock_ItemSkin_DustStrokeCamo",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Unlocks/ItemSkin_DustStrokeCamo/DA_Persistence_Unlock_ItemSkin_DustStrokeCamo",
        IdentifierTag: "Online.Item.Unlock.ItemSkin.DustStrokeCamo",
        AssetId: 1503421721);

    /// <summary><c>DA_UIMetaData_Unlock_ItemSkin_DustStrokeCamo</c>.</summary>
    public static OnlineItemBatch18MetaDataDefinition UiDustStrokeCamo { get; } = new(
        Name: "DA_UIMetaData_Unlock_ItemSkin_DustStrokeCamo",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Unlocks/ItemSkin_DustStrokeCamo/DA_UIMetaData_Unlock_ItemSkin_DustStrokeCamo",
        UnlockDescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_ItemSkins.ST_ItemSkins",
        UnlockDescriptionKey: "ID_ITEMSKINS_DUSTSTROKECAMO_UNLOCK_REQUIREMENT",
        UnlockDescriptionSource: null,
        PersistenceDataAssetPath: null,
        OuterMetaDataProperties: null);

    /// <summary><c>DA_OI_Unlock_ItemSkin_Corto01</c>.</summary>
    public static OnlineItemBatch18ObjectDefinition OiCorto01 { get; } = new(
        Name: "DA_OI_Unlock_ItemSkin_Corto01",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Unlocks/ItemSkin_Corto01/DA_OI_Unlock_ItemSkin_Corto01",
        DevelopmentAvailability: 2,
        Tags: [
            "Item.Flag.Unlock",
            "Item.Flag.Persistent",
            "Online.Release.2.0",
            "ItemSkin.ItemType.Unlock",
            "ItemSkin.Identity.Corto",
            "Item.Flag.Unique",
        ],
        PersistenceDataAssetPath: null);

    /// <summary><c>DA_Persistence_Unlock_ItemSkin_Corto01</c>.</summary>
    public static OnlineItemBatch18PersistenceDefinition PersistenceCorto01 { get; } = new(
        Name: "DA_Persistence_Unlock_ItemSkin_Corto01",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Unlocks/ItemSkin_Corto01/DA_Persistence_Unlock_ItemSkin_Corto01",
        IdentifierTag: "Online.Item.Unlock.ItemSkin_Corto01",
        AssetId: -497538030);

    /// <summary><c>DA_UIMetaData_Unlock_ItemSkin_Corto01</c>.</summary>
    public static OnlineItemBatch18MetaDataDefinition UiCorto01 { get; } = new(
        Name: "DA_UIMetaData_Unlock_ItemSkin_Corto01",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Unlocks/ItemSkin_Corto01/DA_UIMetaData_Unlock_ItemSkin_Corto01",
        UnlockDescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_ItemSkins.ST_ItemSkins",
        UnlockDescriptionKey: "ID_ITEMSKINS_CORTO_UNLOCK_REQUIREMENT",
        UnlockDescriptionSource: null,
        PersistenceDataAssetPath: null,
        OuterMetaDataProperties: null);

    /// <summary><c>DA_OI_Unlock_ItemSkin_CommonYellow</c>.</summary>
    public static OnlineItemBatch18ObjectDefinition OiCommonYellow { get; } = new(
        Name: "DA_OI_Unlock_ItemSkin_CommonYellow",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Unlocks/ItemSkin_CommonYellow/DA_OI_Unlock_ItemSkin_CommonYellow",
        DevelopmentAvailability: 2,
        Tags: [
            "Item.Flag.Unlock",
            "Item.Flag.Persistent",
            "ItemSkin.ItemType.Unlock",
            "ItemSkin.Identity.CommonYellow",
            "Online.Release.2.0",
            "Item.Flag.Unique",
        ],
        PersistenceDataAssetPath: null);

    /// <summary><c>DA_Persistence_Unlock_ItemSkin_CommonYellow</c>.</summary>
    public static OnlineItemBatch18PersistenceDefinition PersistenceCommonYellow { get; } = new(
        Name: "DA_Persistence_Unlock_ItemSkin_CommonYellow",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Unlocks/ItemSkin_CommonYellow/DA_Persistence_Unlock_ItemSkin_CommonYellow",
        IdentifierTag: "Online.Item.Unlock.ItemSkin.CommonYellow",
        AssetId: -65836248);

    /// <summary><c>DA_UIMetaData_Unlock_ItemSkin_CommonYellow</c>.</summary>
    public static OnlineItemBatch18MetaDataDefinition UiCommonYellow { get; } = new(
        Name: "DA_UIMetaData_Unlock_ItemSkin_CommonYellow",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Unlocks/ItemSkin_CommonYellow/DA_UIMetaData_Unlock_ItemSkin_CommonYellow",
        UnlockDescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_ItemSkins.ST_ItemSkins",
        UnlockDescriptionKey: "ID_ITEMSKINS_COMMONYELLOW_UNLOCK_REQUIREMENT",
        UnlockDescriptionSource: null,
        PersistenceDataAssetPath: null,
        OuterMetaDataProperties: null);

    /// <summary>All nine extracted <c>DA_OI_Unlock_ItemSkin_*</c> definitions in batch 18.</summary>
    public static ImmutableArray<OnlineItemBatch18ObjectDefinition> Objects { get; } = [
        OiRelicTerracotta,
        OiOutlander,
        OiOrganicIsland,
        OiMuralTree,
        OiGreasedIndex,
        OiFulgurite,
        OiDustStrokeCamo,
        OiCorto01,
        OiCommonYellow,
    ];

    /// <summary>All eight extracted <c>DA_Persistence_Unlock_ItemSkin_*</c> definitions in batch 18.</summary>
    public static ImmutableArray<OnlineItemBatch18PersistenceDefinition> Persistence { get; } = [
        PersistenceOutlander,
        PersistenceOrganicIsland,
        PersistenceMuralTree,
        PersistenceGreasedIndex,
        PersistenceFulgurite,
        PersistenceDustStrokeCamo,
        PersistenceCorto01,
        PersistenceCommonYellow,
    ];

    /// <summary>All eight extracted <c>DA_UIMetaData_Unlock_ItemSkin_*</c> definitions in batch 18.</summary>
    public static ImmutableArray<OnlineItemBatch18MetaDataDefinition> MetaData { get; } = [
        UiOutlander,
        UiOrganicIsland,
        UiMuralTree,
        UiGreasedIndex,
        UiFulgurite,
        UiDustStrokeCamo,
        UiCorto01,
        UiCommonYellow,
    ];
}
