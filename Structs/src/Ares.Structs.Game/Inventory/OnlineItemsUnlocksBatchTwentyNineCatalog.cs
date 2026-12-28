namespace Ares.Structs.Game.Inventory;

/// <summary>
/// Extracted online item unlock definition combining paired <c>DA_OI_Unlock_*</c>,
/// <c>DA_Persistence_Unlock_*</c>, and <c>DA_UIMetaData_Unlock_*</c> assets.
/// Absent or undecoded fields, unresolved references, and empty source strings remain <see langword="null"/>.
/// </summary>
public sealed record OnlineItemUnlockBatchTwentyNineDefinition(
    string TechnicalName,
    string? OnlineItemPackagePath,
    int? DevelopmentAvailability,
    IReadOnlyList<string>? Tags,
    string PersistencePackagePath,
    string Identifier,
    int AssetId,
    string? UiMetaDataPackagePath,
    string? UnlockDescriptionKey,
    string? UnlockDescriptionSource,
    string? PersistenceDataAssetPath);

/// <summary>
/// Catalog of 9 unlock entries covering all 25 extracted packages (9 <c>DA_Persistence_Unlock_*</c>,
/// 8 <c>DA_OI_Unlock_*</c>, 8 <c>DA_UIMetaData_Unlock_*</c>) sourced from
/// <c>next-batch-online-items-29.json</c>.
/// </summary>
public static class OnlineItemsUnlocksBatchTwentyNineCatalog
{
    public static IReadOnlyList<OnlineItemUnlockBatchTwentyNineDefinition> Unlocks { get; } =
    [
        new(
            TechnicalName: "CraftSilencerI",
            OnlineItemPackagePath: "/Game/Pioneer/Online/Items/Unlocks/CraftSilencerI/DA_OI_Unlock_CraftSilencerI",
            DevelopmentAvailability: 2,
            Tags: ["Item.Flag.Unlock", "Item.Flag.Persistent", "Online.Release.Base"],
            PersistencePackagePath: "/Game/Pioneer/Online/Items/Unlocks/CraftSilencerI/DA_Persistence_Unlock_CraftSilencerI",
            Identifier: "Online.Item.Unlock.CraftSilencerI",
            AssetId: -1010295066,
            UiMetaDataPackagePath: null,
            UnlockDescriptionKey: null,
            UnlockDescriptionSource: null,
            PersistenceDataAssetPath: null),
        new(
            TechnicalName: "CraftShowstopper",
            OnlineItemPackagePath: "/Game/Pioneer/Online/Items/Unlocks/CraftShowstopper/DA_OI_Unlock_CraftShowstopper",
            DevelopmentAvailability: 2,
            Tags: ["Item.Flag.Unlock", "Item.Flag.Persistent", "Online.Release.Base"],
            PersistencePackagePath: "/Game/Pioneer/Online/Items/Unlocks/CraftShowstopper/DA_Persistence_Unlock_CraftShowstopper",
            Identifier: "Online.Item.Unlock.CraftShowstopper",
            AssetId: 466149401,
            UiMetaDataPackagePath: "/Game/Pioneer/Online/Items/Unlocks/CraftShowstopper/DA_UIMetaData_Unlock_CraftShowstopper",
            UnlockDescriptionKey: "ID_INVENTORY_MISSING_RECIPE",
            UnlockDescriptionSource: null,
            PersistenceDataAssetPath: null),
        new(
            TechnicalName: "CraftShotgunSilencer",
            OnlineItemPackagePath: "/Game/Pioneer/Online/Items/Unlocks/CraftShotgunSilencer/DA_OI_Unlock_CraftShotgunSilencer",
            DevelopmentAvailability: 2,
            Tags: ["Item.Flag.Unlock", "Item.Flag.Persistent", "Online.Release.Base"],
            PersistencePackagePath: "/Game/Pioneer/Online/Items/Unlocks/CraftShotgunSilencer/DA_Persistence_Unlock_CraftShotgunSilencer",
            Identifier: "Online.Item.Unlock.CraftShotgunSilencer",
            AssetId: -1780991008,
            UiMetaDataPackagePath: "/Game/Pioneer/Online/Items/Unlocks/CraftShotgunSilencer/DA_UIMetaData_Unlock_CraftShotgunSilencer",
            UnlockDescriptionKey: "ID_INVENTORY_MISSING_RECIPE",
            UnlockDescriptionSource: null,
            PersistenceDataAssetPath: null),
        new(
            TechnicalName: "CraftShotgunParts",
            OnlineItemPackagePath: "/Game/Pioneer/Online/Items/Unlocks/CraftShotgunParts/DA_OI_Unlock_CraftShotgunParts",
            DevelopmentAvailability: 2,
            Tags: ["Item.Flag.Unlock", "Item.Flag.Persistent", "Online.Release.Base"],
            PersistencePackagePath: "/Game/Pioneer/Online/Items/Unlocks/CraftShotgunParts/DA_Persistence_Unlock_CraftShotgunParts",
            Identifier: "Online.Item.Unlock.CraftShotgunParts",
            AssetId: 1959902024,
            UiMetaDataPackagePath: "/Game/Pioneer/Online/Items/Unlocks/CraftShotgunParts/DA_UIMetaData_Unlock_CraftShotgunParts",
            UnlockDescriptionKey: "ID_INVENTORY_MISSING_RECIPE",
            UnlockDescriptionSource: null,
            PersistenceDataAssetPath: null),
        new(
            TechnicalName: "CraftShotgunChokeIII",
            OnlineItemPackagePath: "/Game/Pioneer/Online/Items/Unlocks/CraftShotgunChokeIII/DA_OI_Unlock_CraftShotgunChokeIII",
            DevelopmentAvailability: 2,
            Tags: ["Item.Flag.Unlock", "Item.Flag.Persistent", "Online.Release.Base"],
            PersistencePackagePath: "/Game/Pioneer/Online/Items/Unlocks/CraftShotgunChokeIII/DA_Persistence_Unlock_CraftShotgunChokeIII",
            Identifier: "Online.Item.Unlock.CraftShotgunChokeIII",
            AssetId: 1435428724,
            UiMetaDataPackagePath: "/Game/Pioneer/Online/Items/Unlocks/CraftShotgunChokeIII/DA_UIMetaData_Unlock_CraftShotgunChokeIII",
            UnlockDescriptionKey: "ID_INVENTORY_MISSING_RECIPE",
            UnlockDescriptionSource: null,
            PersistenceDataAssetPath: null),
        new(
            TechnicalName: "CraftShotgunChokeII",
            OnlineItemPackagePath: "/Game/Pioneer/Online/Items/Unlocks/CraftShotgunChokeII/DA_OI_Unlock_CraftShotgunChokeII",
            DevelopmentAvailability: 2,
            Tags: ["Item.Flag.Unlock", "Item.Flag.Persistent", "Online.Release.Base"],
            PersistencePackagePath: "/Game/Pioneer/Online/Items/Unlocks/CraftShotgunChokeII/DA_Persistence_Unlock_CraftShotgunChokeII",
            Identifier: "Online.Item.Unlock.CraftShotgunChokeII",
            AssetId: -1390739979,
            UiMetaDataPackagePath: "/Game/Pioneer/Online/Items/Unlocks/CraftShotgunChokeII/DA_UIMetaData_Unlock_CraftShotgunChokeII",
            UnlockDescriptionKey: "ID_INVENTORY_MISSING_RECIPE",
            UnlockDescriptionSource: null,
            PersistenceDataAssetPath: null),
        new(
            TechnicalName: "CraftShieldRecharger",
            OnlineItemPackagePath: "/Game/Pioneer/Online/Items/Unlocks/CraftShieldRecharger/DA_OI_Unlock_CraftShieldRecharger",
            DevelopmentAvailability: 2,
            Tags: ["Item.Flag.Unlock", "Item.Flag.Persistent", "Online.Release.Base"],
            PersistencePackagePath: "/Game/Pioneer/Online/Items/Unlocks/CraftShieldRecharger/DA_Persistence_Unlock_CraftShieldRecharger",
            Identifier: "Online.Item.Unlock.CraftShieldRecharger",
            AssetId: 1739027894,
            UiMetaDataPackagePath: "/Game/Pioneer/Online/Items/Unlocks/CraftShieldRecharger/DA_UIMetaData_Unlock_CraftShieldRecharger",
            UnlockDescriptionKey: "ID_INVENTORY_MISSING_RECIPE",
            UnlockDescriptionSource: null,
            PersistenceDataAssetPath: null),
        new(
            TechnicalName: "CraftRenegade",
            OnlineItemPackagePath: "/Game/Pioneer/Online/Items/Unlocks/CraftRenegade/DA_OI_Unlock_CraftRenegade",
            DevelopmentAvailability: 2,
            Tags: ["Item.Flag.Unlock", "Item.Flag.Persistent", "Online.Release.Base"],
            PersistencePackagePath: "/Game/Pioneer/Online/Items/Unlocks/CraftRenegade/DA_Persistence_Unlock_CraftRenegade",
            Identifier: "Online.Item.Unlock.CraftRenegade",
            AssetId: -716656556,
            UiMetaDataPackagePath: "/Game/Pioneer/Online/Items/Unlocks/CraftRenegade/DA_UIMetaData_Unlock_CraftRenegade",
            UnlockDescriptionKey: "ID_INVENTORY_MISSING_RECIPE",
            UnlockDescriptionSource: null,
            PersistenceDataAssetPath: null),
        new(
            TechnicalName: "CraftRemoteRaiderFlare",
            OnlineItemPackagePath: null,
            DevelopmentAvailability: null,
            Tags: null,
            PersistencePackagePath: "/Game/Pioneer/Online/Items/Unlocks/CraftRemoteRaiderFlare/DA_Persistence_Unlock_CraftRemoteRaiderFlare",
            Identifier: "Online.Item.Unlock.CraftRemoteRaiderFlare",
            AssetId: 123865075,
            UiMetaDataPackagePath: "/Game/Pioneer/Online/Items/Unlocks/CraftRemoteRaiderFlare/DA_UIMetaData_Unlock_CraftRemoteRaiderFlare",
            UnlockDescriptionKey: "ID_INVENTORY_MISSING_RECIPE",
            UnlockDescriptionSource: null,
            PersistenceDataAssetPath: null),
    ];

    public static IReadOnlyDictionary<string, OnlineItemUnlockBatchTwentyNineDefinition> ByTechnicalName { get; } =
        Unlocks.ToDictionary(unlock => unlock.TechnicalName, StringComparer.Ordinal);
}
