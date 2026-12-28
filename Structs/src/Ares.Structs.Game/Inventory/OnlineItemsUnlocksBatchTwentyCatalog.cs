namespace Ares.Structs.Game.Inventory;

/// <summary>
/// Extracted online item unlock definition combining paired <c>DA_OI_Unlock_*</c>,
/// <c>DA_Persistence_Unlock_*</c>, and <c>DA_UIMetaData_Unlock_*</c> assets.
/// Absent or undecoded fields and unresolved references remain <see langword="null"/>.
/// </summary>
public sealed record OnlineItemUnlockBatchTwentyDefinition(
    string TechnicalName,
    string? OnlineItemPackagePath,
    int? DevelopmentAvailability,
    IReadOnlyList<string>? Tags,
    string? PersistencePackagePath,
    string? Identifier,
    int? AssetId,
    string UiMetaDataPackagePath,
    string UnlockDescriptionKey,
    string? PersistenceDataAssetPath);

/// <summary>
/// Catalog of 9 unlock entries covering all 25 extracted packages (9 <c>DA_UIMetaData_Unlock_*</c>,
/// 8 <c>DA_Persistence_Unlock_*</c>, 8 <c>DA_OI_Unlock_*</c>) sourced from
/// <c>next-batch-online-items-20.json</c>.
/// </summary>
public static class OnlineItemsUnlocksBatchTwentyCatalog
{
    public static IReadOnlyList<OnlineItemUnlockBatchTwentyDefinition> Unlocks { get; } =
    [
        new(
            TechnicalName: "ItemSkin_CommonRed",
            OnlineItemPackagePath: "/Game/Pioneer/Online/Items/Unlocks/ItemSkin_CommonRed/DA_OI_Unlock_ItemSkin_CommonRed",
            DevelopmentAvailability: 2,
            Tags: ["Item.Flag.Unlock", "Item.Flag.Persistent", "ItemSkin.ItemType.Unlock", "ItemSkin.Identity.CommonRed", "Online.Release.2.0", "Item.Flag.Unique"],
            PersistencePackagePath: "/Game/Pioneer/Online/Items/Unlocks/ItemSkin_CommonRed/DA_Persistence_Unlock_ItemSkin_CommonRed",
            Identifier: "Online.Item.Unlock.ItemSkin.CommonRed",
            AssetId: -2087544574,
            UiMetaDataPackagePath: "/Game/Pioneer/Online/Items/Unlocks/ItemSkin_CommonRed/DA_UIMetaData_Unlock_ItemSkin_CommonRed",
            UnlockDescriptionKey: "ID_ITEMSKINS_COMMONRED_UNLOCK_REQUIREMENT",
            PersistenceDataAssetPath: null),
        new(
            TechnicalName: "ItemSkin_CommonGreen",
            OnlineItemPackagePath: "/Game/Pioneer/Online/Items/Unlocks/ItemSkin_CommonGreen/DA_OI_Unlock_ItemSkin_CommonGreen",
            DevelopmentAvailability: 2,
            Tags: ["Item.Flag.Unlock", "Item.Flag.Persistent", "ItemSkin.ItemType.Unlock", "ItemSkin.Identity.CommonGreen", "Item.Flag.Unique", "Online.Release.2.6"],
            PersistencePackagePath: "/Game/Pioneer/Online/Items/Unlocks/ItemSkin_CommonGreen/DA_Persistence_Unlock_ItemSkin_CommonGreen",
            Identifier: "Online.Item.Unlock.ItemSkin.CommonGreen",
            AssetId: -383334499,
            UiMetaDataPackagePath: "/Game/Pioneer/Online/Items/Unlocks/ItemSkin_CommonGreen/DA_UIMetaData_Unlock_ItemSkin_CommonGreen",
            UnlockDescriptionKey: "ID_ITEMSKINS_COMMON_GREEN_UNLOCK_REQUIREMENT",
            PersistenceDataAssetPath: null),
        new(
            TechnicalName: "ItemSkin_CommonBlue",
            OnlineItemPackagePath: "/Game/Pioneer/Online/Items/Unlocks/ItemSkin_CommonBlue/DA_OI_Unlock_ItemSkin_CommonBlue",
            DevelopmentAvailability: 2,
            Tags: ["Item.Flag.Unlock", "Item.Flag.Persistent", "Online.Release.2.0", "ItemSkin.ItemType.Unlock", "ItemSkin.Identity.CommonBlue", "Item.Flag.Unique"],
            PersistencePackagePath: "/Game/Pioneer/Online/Items/Unlocks/ItemSkin_CommonBlue/DA_Persistence_Unlock_ItemSkin_CommonBlue",
            Identifier: "Online.Item.Unlock.ItemSkin.CommonBlue",
            AssetId: -258744648,
            UiMetaDataPackagePath: "/Game/Pioneer/Online/Items/Unlocks/ItemSkin_CommonBlue/DA_UIMetaData_Unlock_ItemSkin_CommonBlue",
            UnlockDescriptionKey: "ID_ITEMSKINS_COMMON_BLUE_UNLOCK_REQUIREMENT",
            PersistenceDataAssetPath: null),
        new(
            TechnicalName: "ItemSkin_Bells",
            OnlineItemPackagePath: "/Game/Pioneer/Online/Items/Unlocks/ItemSkin_Bells/DA_OI_Unlock_ItemSkin_Bells",
            DevelopmentAvailability: 2,
            Tags: ["Item.Flag.Unlock", "Item.Flag.Persistent", "ItemSkin.ItemType.Unlock", "ItemSkin.Identity.Bells", "Online.Release.2.0", "Item.Flag.Unique"],
            PersistencePackagePath: "/Game/Pioneer/Online/Items/Unlocks/ItemSkin_Bells/DA_Persistence_Unlock_ItemSkin_Bells",
            Identifier: "Online.Item.Unlock.ItemSkin.Bells",
            AssetId: 955592159,
            UiMetaDataPackagePath: "/Game/Pioneer/Online/Items/Unlocks/ItemSkin_Bells/DA_UIMetaData_Unlock_ItemSkin_Bells",
            UnlockDescriptionKey: "ID_ITEMSKINS_BELLS_UNLOCK_REQUIREMENT",
            PersistenceDataAssetPath: null),
        new(
            TechnicalName: "ItemSkin_Banshee",
            OnlineItemPackagePath: "/Game/Pioneer/Online/Items/Unlocks/ItemSkin_Banshee/DA_OI_Unlock_ItemSkin_Banshee",
            DevelopmentAvailability: 2,
            Tags: ["Item.Flag.Unlock", "Item.Flag.Persistent", "Item.Flag.Unique", "ItemSkin.ItemType.Unlock", "ItemSkin.Identity.Banshee", "Online.Release.2.0"],
            PersistencePackagePath: "/Game/Pioneer/Online/Items/Unlocks/ItemSkin_Banshee/DA_Persistence_Unlock_ItemSkin_Banshee",
            Identifier: "Online.Item.Unlock.ItemSkin.Banshee",
            AssetId: 859800553,
            UiMetaDataPackagePath: "/Game/Pioneer/Online/Items/Unlocks/ItemSkin_Banshee/DA_UIMetaData_Unlock_ItemSkin_Banshee",
            UnlockDescriptionKey: "ID_ITEMSKINS_BANSHEE_UNLOCK_REQUIREMENT",
            PersistenceDataAssetPath: null),
        new(
            TechnicalName: "GrapplingHookCraft",
            OnlineItemPackagePath: "/Game/Pioneer/Online/Items/Unlocks/GrapplingHookCraft/DA_OI_Unlock_GrapplingHookCraft",
            DevelopmentAvailability: 2,
            Tags: ["Item.Flag.Unlock", "Item.Flag.Persistent", "Online.Release.2.0"],
            PersistencePackagePath: "/Game/Pioneer/Online/Items/Unlocks/GrapplingHookCraft/DA_Persistence_Unlock_GrapplingHookCraft",
            Identifier: "Online.Item.Unlock.GrapplingHookCraft",
            AssetId: 1993745530,
            UiMetaDataPackagePath: "/Game/Pioneer/Online/Items/Unlocks/GrapplingHookCraft/DA_UIMetaData_Unlock_GrapplingHookCraft",
            UnlockDescriptionKey: "ID_INVENTORY_MISSING_RECIPE",
            PersistenceDataAssetPath: null),
        new(
            TechnicalName: "CraftZipLine",
            OnlineItemPackagePath: "/Game/Pioneer/Online/Items/Unlocks/CraftZipLine/DA_OI_Unlock_CraftZipLine",
            DevelopmentAvailability: 2,
            Tags: ["Item.Flag.Unlock", "Item.Flag.Persistent", "Online.Release.Base"],
            PersistencePackagePath: "/Game/Pioneer/Online/Items/Unlocks/CraftZipLine/DA_Persistence_Unlock_CraftZipLine",
            Identifier: "Online.Item.Unlock.CraftZipLine",
            AssetId: 675411334,
            UiMetaDataPackagePath: "/Game/Pioneer/Online/Items/Unlocks/CraftZipLine/DA_UIMetaData_Unlock_CraftZipLine",
            UnlockDescriptionKey: "ID_INVENTORY_MISSING_RECIPE",
            PersistenceDataAssetPath: null),
        new(
            TechnicalName: "CraftYellowGlowstick",
            OnlineItemPackagePath: "/Game/Pioneer/Online/Items/Unlocks/CraftYellowGlowstick/DA_OI_Unlock_CraftYellowGlowstick",
            DevelopmentAvailability: 2,
            Tags: ["Item.Flag.Unlock", "Item.Flag.Persistent", "Online.Release.Base"],
            PersistencePackagePath: "/Game/Pioneer/Online/Items/Unlocks/CraftYellowGlowstick/DA_Persistence_Unlock_CraftYellowGlowstick",
            Identifier: "Online.Item.Unlock.CraftYellowGlowstick",
            AssetId: -384208594,
            UiMetaDataPackagePath: "/Game/Pioneer/Online/Items/Unlocks/CraftYellowGlowstick/DA_UIMetaData_Unlock_CraftYellowGlowstick",
            UnlockDescriptionKey: "ID_INVENTORY_MISSING_RECIPE",
            PersistenceDataAssetPath: null),
        new(
            TechnicalName: "CraftWolfPack",
            OnlineItemPackagePath: null,
            DevelopmentAvailability: null,
            Tags: null,
            PersistencePackagePath: null,
            Identifier: null,
            AssetId: null,
            UiMetaDataPackagePath: "/Game/Pioneer/Online/Items/Unlocks/CraftWolfPack/DA_UIMetaData_Unlock_CraftWolfPack",
            UnlockDescriptionKey: "ID_INVENTORY_MISSING_RECIPE",
            PersistenceDataAssetPath: null),
    ];

    public static IReadOnlyDictionary<string, OnlineItemUnlockBatchTwentyDefinition> ByTechnicalName { get; } =
        Unlocks.ToDictionary(unlock => unlock.TechnicalName, StringComparer.Ordinal);
}
