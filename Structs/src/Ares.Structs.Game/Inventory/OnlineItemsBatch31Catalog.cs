using System.Collections.Immutable;

namespace Ares.Structs.Game.Inventory;

/// <summary>Cooked <c>DA_Persistence_*</c> entry from <c>next-batch-online-items-31.json</c>.</summary>
public sealed record OnlineItemBatch31PersistenceDefinition(
    string Name,
    string DataAssetPath,
    string IdentifierTag,
    int AssetId);

/// <summary>Cooked <c>DA_OI_*</c> entry from <c>next-batch-online-items-31.json</c>.</summary>
public sealed record OnlineItemBatch31ItemDefinition(
    string Name,
    string DataAssetPath,
    int PersistenceDataAssetImport,
    string? PersistenceDataAssetPath,
    ImmutableArray<string> Tags,
    int DevelopmentAvailability);

/// <summary>Cooked <c>DA_UIMetaData_*</c> entry from <c>next-batch-online-items-31.json</c>. Undecoded primary <c>UIMetaDataAsset</c> export, unresolved persistence ref, and empty <c>Source</c> string remain <see langword="null"/>.</summary>
public sealed record OnlineItemBatch31UiMetaDataDefinition(
    string Name,
    string DataAssetPath,
    string? UndecodedPrimaryMetaData,
    string SubExportName,
    int PersistenceDataAssetImport,
    string? PersistenceDataAssetPath,
    string UnlockDescriptionNamespace,
    string UnlockDescriptionKey,
    string? UnlockDescriptionSource);

/// <summary>
/// Verified catalog of all 25 cooked assets (33 exports) in <c>next-batch-online-items-31.json</c>
/// (8 <c>DA_Persistence_*</c>, 9 <c>DA_OI_*</c>, 8 <c>DA_UIMetaData_*</c>).
/// Preserves distinct <c>CraftRemoteRaiderFlare</c> vs <c>CraftRemoteRaiderFlair</c> spellings.
/// Undecoded primary <c>/Script/EmbarkUI.UIMetaDataAsset</c> exports, unresolved <c>PersistenceDataAsset</c> refs, and empty <c>Source</c> strings are explicitly <see langword="null"/>.
/// </summary>
public static class OnlineItemsBatch31Catalog
{
    /// <summary>All 8 persistence identifier definitions in batch 31.</summary>
    public static ImmutableArray<OnlineItemBatch31PersistenceDefinition> PersistenceEntries { get; } =
    [
        new("DA_Persistence_Unlock_CraftRemoteRaiderFlair", "/Game/Pioneer/Online/Items/Unlocks/CraftRemoteRaiderFlair/DA_Persistence_Unlock_CraftRemoteRaiderFlair", "Online.Item.Unlock.CraftRemoteRaiderFlair", -1902161080),
        new("DA_Persistence_Unlock_CraftRedGlowstick", "/Game/Pioneer/Online/Items/Unlocks/CraftRedGlowstick/DA_Persistence_Unlock_CraftRedGlowstick", "Online.Item.Unlock.CraftRedGlowstick", 1992886157),
        new("DA_Persistence_Unlock_CraftRattler", "/Game/Pioneer/Online/Items/Unlocks/CraftRattler/DA_Persistence_Unlock_CraftRattler", "Online.Item.Unlock.CraftRattler", 1468203051),
        new("DA_Persistence_Unlock_CraftRaiderAugmentT4Safekeeper", "/Game/Pioneer/Online/Items/Unlocks/CraftRaiderAugmentT4Safekeeper/DA_Persistence_Unlock_CraftRaiderAugmentT4Safekeeper", "Online.Item.Unlock.CraftRaiderAugmentT4Safekeeper", 367109846),
        new("DA_Persistence_Unlock_CraftRaiderAugmentT4Revival", "/Game/Pioneer/Online/Items/Unlocks/CraftRaiderAugmentT4Revival/DA_Persistence_Unlock_CraftRaiderAugmentT4Revival", "Online.Item.Unlock.CraftRaiderAugmentT4Revival", 751299797),
        new("DA_Persistence_Unlock_CraftPoweredDescender", "/Game/Pioneer/Online/Items/Unlocks/CraftPoweredDescender/DA_Persistence_Unlock_CraftPoweredDescender", "Online.Item.Unlock.CraftPoweredDescender", -894917334),
        new("DA_Persistence_Unlock_CraftPowerRod", "/Game/Pioneer/Online/Items/Unlocks/CraftPowerRod/DA_Persistence_Unlock_CraftPowerRod", "Online.Item.Unlock.CraftPowerRod", -623438508),
        new("DA_Persistence_Unlock_CraftPhotoelectricCloak", "/Game/Pioneer/Online/Items/Unlocks/CraftPhotoelectricCloak/DA_Persistence_Unlock_CraftPhotoelectricCloak", "Online.Item.Unlock.CraftPhotoelectricCloak", -1641712795),
    ];

    /// <summary>All 9 online item definitions (<c>DA_OI_*</c>) in batch 31.</summary>
    public static ImmutableArray<OnlineItemBatch31ItemDefinition> OnlineItems { get; } =
    [
        new("DA_OI_Unlock_CraftRemoteRaiderFlare", "/Game/Pioneer/Online/Items/Unlocks/CraftRemoteRaiderFlare/DA_OI_Unlock_CraftRemoteRaiderFlare", -7, null, ["Item.Flag.Unlock", "Item.Flag.Persistent", "Online.Release.Base"], 2),
        new("DA_OI_Unlock_CraftRemoteRaiderFlair", "/Game/Pioneer/Online/Items/Unlocks/CraftRemoteRaiderFlair/DA_OI_Unlock_CraftRemoteRaiderFlair", -7, null, ["Item.Flag.Unlock", "Item.Flag.Persistent", "Online.Release.Base"], 2),
        new("DA_OI_Unlock_CraftRedGlowstick", "/Game/Pioneer/Online/Items/Unlocks/CraftRedGlowstick/DA_OI_Unlock_CraftRedGlowstick", -7, null, ["Item.Flag.Unlock", "Item.Flag.Persistent", "Online.Release.Base"], 2),
        new("DA_OI_Unlock_CraftRattler", "/Game/Pioneer/Online/Items/Unlocks/CraftRattler/DA_OI_Unlock_CraftRattler", -7, null, ["Item.Flag.Unlock", "Item.Flag.Persistent", "Online.Release.Base"], 2),
        new("DA_OI_Unlock_CraftRaiderAugmentT4Safekeeper", "/Game/Pioneer/Online/Items/Unlocks/CraftRaiderAugmentT4Safekeeper/DA_OI_Unlock_CraftRaiderAugmentT4Safekeeper", -7, null, ["Item.Flag.Unlock", "Item.Flag.Persistent", "Online.Release.1.13"], 2),
        new("DA_OI_Unlock_CraftRaiderAugmentT4Revival", "/Game/Pioneer/Online/Items/Unlocks/CraftRaiderAugmentT4Revival/DA_OI_Unlock_CraftRaiderAugmentT4Revival", -7, null, ["Item.Flag.Unlock", "Item.Flag.Persistent", "Online.Release.1.13"], 2),
        new("DA_OI_Unlock_CraftPoweredDescender", "/Game/Pioneer/Online/Items/Unlocks/CraftPoweredDescender/DA_OI_Unlock_CraftPoweredDescender", -7, null, ["Item.Flag.Unlock", "Item.Flag.Persistent", "Online.Release.1.26"], 2),
        new("DA_OI_Unlock_CraftPowerRod", "/Game/Pioneer/Online/Items/Unlocks/CraftPowerRod/DA_OI_Unlock_CraftPowerRod", -7, null, ["Item.Flag.Unlock", "Item.Flag.Persistent", "Online.Release.Base"], 2),
        new("DA_OI_Unlock_CraftPhotoelectricCloak", "/Game/Pioneer/Online/Items/Unlocks/CraftPhotoelectricCloak/DA_OI_Unlock_CraftPhotoelectricCloak", -7, null, ["Item.Flag.Unlock", "Item.Flag.Persistent", "Online.Release.Base"], 2),
    ];

    /// <summary>All 8 UI metadata definitions (<c>DA_UIMetaData_*</c>) in batch 31.</summary>
    public static ImmutableArray<OnlineItemBatch31UiMetaDataDefinition> UiMetaDataEntries { get; } =
    [
        new("DA_UIMetaData_Unlock_CraftRemoteRaiderFlair", "/Game/Pioneer/Online/Items/Unlocks/CraftRemoteRaiderFlair/DA_UIMetaData_Unlock_CraftRemoteRaiderFlair", null, "UIUnlockMetaDataItem_0", -8, null, "/Game/Pioneer/UI/Localization/ST_Inventory.ST_Inventory", "ID_INVENTORY_MISSING_RECIPE", null),
        new("DA_UIMetaData_Unlock_CraftRedGlowstick", "/Game/Pioneer/Online/Items/Unlocks/CraftRedGlowstick/DA_UIMetaData_Unlock_CraftRedGlowstick", null, "UIUnlockMetaDataItem_0", -8, null, "/Game/Pioneer/UI/Localization/ST_Inventory.ST_Inventory", "ID_INVENTORY_MISSING_RECIPE", null),
        new("DA_UIMetaData_Unlock_CraftRattler", "/Game/Pioneer/Online/Items/Unlocks/CraftRattler/DA_UIMetaData_Unlock_CraftRattler", null, "UIUnlockMetaDataItem_0", -8, null, "/Game/Pioneer/UI/Localization/ST_Inventory.ST_Inventory", "ID_INVENTORY_MISSING_RECIPE", null),
        new("DA_UIMetaData_Unlock_CraftRaiderAugmentT4Safekeeper", "/Game/Pioneer/Online/Items/Unlocks/CraftRaiderAugmentT4Safekeeper/DA_UIMetaData_Unlock_CraftRaiderAugmentT4Safekeeper", null, "UIUnlockMetaDataItem_0", -8, null, "/Game/Pioneer/UI/Localization/ST_Inventory.ST_Inventory", "ID_INVENTORY_MISSING_RECIPE", null),
        new("DA_UIMetaData_Unlock_CraftRaiderAugmentT4Revival", "/Game/Pioneer/Online/Items/Unlocks/CraftRaiderAugmentT4Revival/DA_UIMetaData_Unlock_CraftRaiderAugmentT4Revival", null, "UIUnlockMetaDataItem_0", -8, null, "/Game/Pioneer/UI/Localization/ST_Inventory.ST_Inventory", "ID_INVENTORY_MISSING_RECIPE", null),
        new("DA_UIMetaData_Unlock_CraftPoweredDescender", "/Game/Pioneer/Online/Items/Unlocks/CraftPoweredDescender/DA_UIMetaData_Unlock_CraftPoweredDescender", null, "UIUnlockMetaDataItem_0", -8, null, "/Game/Pioneer/UI/Localization/ST_Inventory.ST_Inventory", "ID_INVENTORY_MISSING_RECIPE", null),
        new("DA_UIMetaData_Unlock_CraftPowerRod", "/Game/Pioneer/Online/Items/Unlocks/CraftPowerRod/DA_UIMetaData_Unlock_CraftPowerRod", null, "UIUnlockMetaDataItem_0", -8, null, "/Game/Pioneer/UI/Localization/ST_Inventory.ST_Inventory", "ID_INVENTORY_MISSING_RECIPE", null),
        new("DA_UIMetaData_Unlock_CraftPhotoelectricCloak", "/Game/Pioneer/Online/Items/Unlocks/CraftPhotoelectricCloak/DA_UIMetaData_Unlock_CraftPhotoelectricCloak", null, "UIUnlockMetaDataItem_0", -8, null, "/Game/Pioneer/UI/Localization/ST_Inventory.ST_Inventory", "ID_INVENTORY_MISSING_RECIPE", null),
    ];
}
