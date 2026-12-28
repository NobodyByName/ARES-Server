using System.Collections.Immutable;

namespace Ares.Structs.Game.Inventory;

/// <summary>Cooked <c>DA_Persistence_*</c> entry from <c>next-batch-online-items-16.json</c>.</summary>
public sealed record OnlineItemBatch16PersistenceDefinition(
    string Name,
    string DataAssetPath,
    string IdentifierTag,
    int AssetId);

/// <summary>Cooked <c>DA_OI_*</c> entry from <c>next-batch-online-items-16.json</c>.</summary>
public sealed record OnlineItemBatch16ItemDefinition(
    string Name,
    string DataAssetPath,
    int? RequiredLevel,
    int PersistenceDataAssetImport,
    string? PersistenceDataAssetPath,
    ImmutableArray<string> Tags,
    int DevelopmentAvailability);

/// <summary>Cooked <c>DA_UIMetaData_*</c> entry from <c>next-batch-online-items-16.json</c>. Undecoded primary <c>UIMetaDataAsset</c> export and unresolved persistence ref remain <see langword="null"/>.</summary>
public sealed record OnlineItemBatch16UiMetaDataDefinition(
    string Name,
    string DataAssetPath,
    string? UndecodedPrimaryMetaData,
    string SubExportName,
    int PersistenceDataAssetImport,
    string? PersistenceDataAssetPath,
    string UnlockDescriptionNamespace,
    string UnlockDescriptionKey);

/// <summary>
/// Verified catalog of all 25 cooked assets in <c>next-batch-online-items-16.json</c>
/// (9 <c>DA_Persistence_*</c>, 8 <c>DA_OI_*</c>, 8 <c>DA_UIMetaData_*</c>).
/// Undecoded primary <c>/Script/EmbarkUI.UIMetaDataAsset</c> exports and unresolved <c>PersistenceDataAsset</c> refs are explicitly <see langword="null"/>.
/// </summary>
public static class OnlineItemsBatch16Catalog
{
    /// <summary>All 9 persistence identifier definitions in batch 16.</summary>
    public static ImmutableArray<OnlineItemBatch16PersistenceDefinition> PersistenceEntries { get; } =
    [
        new("DA_Persistence_Unlock_Level12", "/Game/Pioneer/Online/Items/Unlocks/Level12/DA_Persistence_Unlock_Level12", "Online.Item.Unlock.Level12", -1032535842),
        new("DA_Persistence_Unlock_ItemSkin_Yeti", "/Game/Pioneer/Online/Items/Unlocks/ItemSkin_Yeti/DA_Persistence_Unlock_ItemSkin_Yeti", "Online.Item.Unlock.ItemSkin.Yeti", 1621351205),
        new("DA_Persistence_Unlock_ItemSkin_Tortoise01", "/Game/Pioneer/Online/Items/Unlocks/ItemSkin_Tortoise01/DA_Persistence_Unlock_ItemSkin_Tortoise01", "Online.Item.Unlock.ItemSkin_Tortoise01", 1561460193),
        new("DA_Persistence_Unlock_ItemSkin_Theraphosa", "/Game/Pioneer/Online/Items/Unlocks/ItemSkin_Theraphosa/DA_Persistence_Unlock_ItemSkin_Theraphosa", "Online.Item.Unlock.ItemSkin.Theraphosa", -1041192624),
        new("DA_Persistence_Unlock_ItemSkin_StationMaster", "/Game/Pioneer/Online/Items/Unlocks/ItemSkin_StationMaster/DA_Persistence_Unlock_ItemSkin_StationMaster", "Online.Item.Unlock.ItemSkin.StationMaster", -1082339827),
        new("DA_Persistence_Unlock_ItemSkin_ShrineViridian", "/Game/Pioneer/Online/Items/Unlocks/ItemSkin_ShrineViridian/DA_Persistence_Unlock_ItemSkin_ShrineViridian", "Online.Item.Unlock.ItemSkin.ShrineViridian", -1972576510),
        new("DA_Persistence_Unlock_ItemSkin_RustScrape", "/Game/Pioneer/Online/Items/Unlocks/ItemSkin_RustScrape/DA_Persistence_Unlock_ItemSkin_RustScrape", "Online.Item.Unlock.ItemSkin.RustScrape", 1860604212),
        new("DA_Persistence_Unlock_ItemSkin_Renzo", "/Game/Pioneer/Online/Items/Unlocks/ItemSkin_Renzo/DA_Persistence_Unlock_ItemSkin_Renzo", "Online.Item.Unlock.ItemSkin.Renzo", -947158957),
        new("DA_Persistence_Unlock_ItemSkin_RelicTerracotta", "/Game/Pioneer/Online/Items/Unlocks/ItemSkin_RelicTerracotta/DA_Persistence_Unlock_ItemSkin_RelicTerracotta", "Online.Item.Unlock.ItemSkin.RelicTerracotta", -340206720),
    ];

    /// <summary>All 8 online item definitions (<c>DA_OI_*</c>) in batch 16.</summary>
    public static ImmutableArray<OnlineItemBatch16ItemDefinition> OnlineItems { get; } =
    [
        new("DA_OI_Unlock_Level12", "/Game/Pioneer/Online/Items/Unlocks/Level12/DA_OI_Unlock_Level12", 12, -7, null, ["Item.Flag.Unlock", "Item.Flag.Persistent", "Online.Release.Base"], 2),
        new("DA_OI_Unlock_ItemSkin_Yeti", "/Game/Pioneer/Online/Items/Unlocks/ItemSkin_Yeti/DA_OI_Unlock_ItemSkin_Yeti", null, -7, null, ["Item.Flag.Unlock", "Item.Flag.Persistent", "Item.Flag.Unique", "ItemSkin.ItemType.Unlock", "ItemSkin.Identity.Yeti", "Online.Release.2.0"], 2),
        new("DA_OI_Unlock_ItemSkin_Tortoise01", "/Game/Pioneer/Online/Items/Unlocks/ItemSkin_Tortoise01/DA_OI_Unlock_ItemSkin_Tortoise01", null, -7, null, ["Item.Flag.Unlock", "Item.Flag.Persistent", "Online.Release.2.0", "ItemSkin.ItemType.Unlock", "ItemSkin.Identity.Tortoiseshell", "Item.Flag.Unique"], 2),
        new("DA_OI_Unlock_ItemSkin_Theraphosa", "/Game/Pioneer/Online/Items/Unlocks/ItemSkin_Theraphosa/DA_OI_Unlock_ItemSkin_Theraphosa", null, -7, null, ["Item.Flag.Unlock", "Item.Flag.Persistent", "Item.Flag.Unique", "ItemSkin.ItemType.Unlock", "ItemSkin.Identity.Theraphosa", "Online.Release.2.9"], 2),
        new("DA_OI_Unlock_ItemSkin_StationMaster", "/Game/Pioneer/Online/Items/Unlocks/ItemSkin_StationMaster/DA_OI_Unlock_ItemSkin_StationMaster", null, -7, null, ["Item.Flag.Unlock", "Item.Flag.Persistent", "Item.Flag.Unique", "ItemSkin.ItemType.Unlock", "ItemSkin.Identity.StationMaster", "Online.Release.2.0"], 2),
        new("DA_OI_Unlock_ItemSkin_ShrineViridian", "/Game/Pioneer/Online/Items/Unlocks/ItemSkin_ShrineViridian/DA_OI_Unlock_ItemSkin_ShrineViridian", null, -7, null, ["Item.Flag.Unlock", "Item.Flag.Persistent", "Item.Flag.Unique", "ItemSkin.ItemType.Unlock", "ItemSkin.Identity.ShrineViridian", "Online.Release.2.6"], 2),
        new("DA_OI_Unlock_ItemSkin_RustScrape", "/Game/Pioneer/Online/Items/Unlocks/ItemSkin_RustScrape/DA_OI_Unlock_ItemSkin_RustScrape", null, -7, null, ["Item.Flag.Unlock", "Item.Flag.Persistent", "Item.Flag.Unique", "ItemSkin.ItemType.Unlock", "ItemSkin.Identity.RustScrape", "Online.Release.2.9"], 2),
        new("DA_OI_Unlock_ItemSkin_Renzo", "/Game/Pioneer/Online/Items/Unlocks/ItemSkin_Renzo/DA_OI_Unlock_ItemSkin_Renzo", null, -7, null, ["Item.Flag.Unlock", "Item.Flag.Persistent", "ItemSkin.ItemType.Unlock", "ItemSkin.Identity.Renzo", "Online.Release.2.0", "Item.Flag.Unique"], 2),
    ];

    /// <summary>All 8 UI metadata definitions (<c>DA_UIMetaData_*</c>) in batch 16.</summary>
    public static ImmutableArray<OnlineItemBatch16UiMetaDataDefinition> UiMetaDataEntries { get; } =
    [
        new("DA_UIMetaData_Unlock_ItemSkin_Yeti", "/Game/Pioneer/Online/Items/Unlocks/ItemSkin_Yeti/DA_UIMetaData_Unlock_ItemSkin_Yeti", null, "UIUnlockMetaDataItem_0", -8, null, "/Game/Pioneer/UI/Localization/ST_ItemSkins.ST_ItemSkins", "ID_ITEMSKINS_YETI_UNLOCK_REQUIREMENT"),
        new("DA_UIMetaData_Unlock_ItemSkin_Tortoise01", "/Game/Pioneer/Online/Items/Unlocks/ItemSkin_Tortoise01/DA_UIMetaData_Unlock_ItemSkin_Tortoise01", null, "UIUnlockMetaDataItem_0", -8, null, "/Game/Pioneer/UI/Localization/ST_ItemSkins.ST_ItemSkins", "ID_ITEMSKINS_TORTOISE_UNLOCK_REQUIREMENT"),
        new("DA_UIMetaData_Unlock_ItemSkin_Theraphosa", "/Game/Pioneer/Online/Items/Unlocks/ItemSkin_Theraphosa/DA_UIMetaData_Unlock_ItemSkin_Theraphosa", null, "UIUnlockMetaDataItem_0", -8, null, "/Game/Pioneer/UI/Localization/ST_ItemSkins.ST_ItemSkins", "ID_ITEMSKINS_THERAPHOSA_UNLOCK_REQUIREMENT"),
        new("DA_UIMetaData_Unlock_ItemSkin_StationMaster", "/Game/Pioneer/Online/Items/Unlocks/ItemSkin_StationMaster/DA_UIMetaData_Unlock_ItemSkin_StationMaster", null, "UIUnlockMetaDataItem_0", -8, null, "/Game/Pioneer/UI/Localization/ST_ItemSkins.ST_ItemSkins", "ID_ITEMSKINS_STATIONMASTER_UNLOCK_REQUIREMENT"),
        new("DA_UIMetaData_Unlock_ItemSkin_ShrineViridian", "/Game/Pioneer/Online/Items/Unlocks/ItemSkin_ShrineViridian/DA_UIMetaData_Unlock_ItemSkin_ShrineViridian", null, "UIUnlockMetaDataItem_0", -8, null, "/Game/Pioneer/UI/Localization/ST_ItemSkins.ST_ItemSkins", "ID_ITEMSKINS_SHRINEVIRIDIAN_UNLOCK_REQUIREMENT"),
        new("DA_UIMetaData_Unlock_ItemSkin_RustScrape", "/Game/Pioneer/Online/Items/Unlocks/ItemSkin_RustScrape/DA_UIMetaData_Unlock_ItemSkin_RustScrape", null, "UIUnlockMetaDataItem_0", -8, null, "/Game/Pioneer/UI/Localization/ST_ItemSkins.ST_ItemSkins", "ID_ITEMSKINS_RUSTSCRAPE_UNLOCK_REQUIREMENT"),
        new("DA_UIMetaData_Unlock_ItemSkin_Renzo", "/Game/Pioneer/Online/Items/Unlocks/ItemSkin_Renzo/DA_UIMetaData_Unlock_ItemSkin_Renzo", null, "UIUnlockMetaDataItem_0", -8, null, "/Game/Pioneer/UI/Localization/ST_ItemSkins.ST_ItemSkins", "ID_ITEMSKINS_RENZO_UNLOCK_REQUIREMENT"),
        new("DA_UIMetaData_Unlock_ItemSkin_RelicTerracotta", "/Game/Pioneer/Online/Items/Unlocks/ItemSkin_RelicTerracotta/DA_UIMetaData_Unlock_ItemSkin_RelicTerracotta", null, "UIUnlockMetaDataItem_0", -8, null, "/Game/Pioneer/UI/Localization/ST_ItemSkins.ST_ItemSkins", "ID_ITEMSKINS_RELICTERRACOTTA_UNLOCK_REQUIREMENT"),
    ];
}
