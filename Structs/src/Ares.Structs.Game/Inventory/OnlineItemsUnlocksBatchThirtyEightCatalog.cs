namespace Ares.Structs.Game.Inventory;

/// <summary>
/// Extracted online item unlock definition combining paired <c>DA_OI_Unlock_*</c>,
/// <c>DA_Persistence_Unlock_*</c>, and <c>DA_UIMetaData_Unlock_*</c> assets.
/// Absent or undecoded fields, unresolved references, and empty source strings remain <see langword="null"/>.
/// </summary>
public sealed record OnlineItemUnlockBatchThirtyEightDefinition(
    string TechnicalName,
    string? OnlineItemPackagePath,
    int? DevelopmentAvailability,
    IReadOnlyList<string>? Tags,
    string PersistencePackagePath,
    string Identifier,
    int AssetId,
    string UiMetaDataPackagePath,
    string UnlockDescriptionKey,
    string? UnlockDescriptionSource,
    string? PersistenceDataAssetPath);

/// <summary>
/// Catalog of 9 unlock entries covering all 26 extracted packages from the final
/// <c>/Game/Pioneer/Online/Items/</c> batch (9 <c>DA_Persistence_Unlock_*</c>,
/// 9 <c>DA_UIMetaData_Unlock_*</c>, 8 <c>DA_OI_Unlock_*</c>) sourced from
/// <c>next-batch-online-items-38.json</c>.
/// </summary>
public static class OnlineItemsUnlocksBatchThirtyEightCatalog
{
    public static IReadOnlyList<OnlineItemUnlockBatchThirtyEightDefinition> Unlocks { get; } =
    [
        new(
            TechnicalName: "CraftExtendedBarrel",
            OnlineItemPackagePath: null,
            DevelopmentAvailability: null,
            Tags: null,
            PersistencePackagePath: "/Game/Pioneer/Online/Items/Unlocks/CraftExtendedBarrel/DA_Persistence_Unlock_CraftExtendedBarrel",
            Identifier: "Online.Item.Unlock.CraftExtendedBarrel",
            AssetId: -12855733,
            UiMetaDataPackagePath: "/Game/Pioneer/Online/Items/Unlocks/CraftExtendedBarrel/DA_UIMetaData_Unlock_CraftExtendedBarrel",
            UnlockDescriptionKey: "ID_INVENTORY_MISSING_RECIPE",
            UnlockDescriptionSource: null,
            PersistenceDataAssetPath: null),
        new(
            TechnicalName: "CraftExtendedBarrel02",
            OnlineItemPackagePath: "/Game/Pioneer/Online/Items/Unlocks/CraftExtendedBarrel02/DA_OI_Unlock_CraftExtendedBarrel02",
            DevelopmentAvailability: 2,
            Tags: ["Item.Flag.Unlock", "Item.Flag.Persistent", "Online.Release.1.29"],
            PersistencePackagePath: "/Game/Pioneer/Online/Items/Unlocks/CraftExtendedBarrel02/DA_Persistence_Unlock_CraftExtendedBarrel02",
            Identifier: "Online.Item.Unlock.CraftExtendedBarrel02",
            AssetId: -151136134,
            UiMetaDataPackagePath: "/Game/Pioneer/Online/Items/Unlocks/CraftExtendedBarrel02/DA_UIMetaData_Unlock_CraftExtendedBarrel02",
            UnlockDescriptionKey: "ID_INVENTORY_MISSING_RECIPE",
            UnlockDescriptionSource: null,
            PersistenceDataAssetPath: null),
        new(
            TechnicalName: "CraftExtendedHeavyMagII",
            OnlineItemPackagePath: "/Game/Pioneer/Online/Items/Unlocks/CraftExtendedHeavyMagII/DA_OI_Unlock_CraftExtendedHeavyMagII",
            DevelopmentAvailability: 2,
            Tags: ["Item.Flag.Unlock", "Item.Flag.Persistent", "Online.Release.Base"],
            PersistencePackagePath: "/Game/Pioneer/Online/Items/Unlocks/CraftExtendedHeavyMagII/DA_Persistence_Unlock_CraftExtendedHeavyMagII",
            Identifier: "Online.Item.Unlock.CraftExtendedHeavyMagII",
            AssetId: 1361814509,
            UiMetaDataPackagePath: "/Game/Pioneer/Online/Items/Unlocks/CraftExtendedHeavyMagII/DA_UIMetaData_Unlock_CraftExtendedHeavyMagII",
            UnlockDescriptionKey: "ID_INVENTORY_MISSING_RECIPE",
            UnlockDescriptionSource: null,
            PersistenceDataAssetPath: null),
        new(
            TechnicalName: "CraftExtendedHeavyMagIII",
            OnlineItemPackagePath: "/Game/Pioneer/Online/Items/Unlocks/CraftExtendedHeavyMagIII/DA_OI_Unlock_CraftExtendedHeavyMagIII",
            DevelopmentAvailability: 2,
            Tags: ["Item.Flag.Unlock", "Item.Flag.Persistent", "Online.Release.Base"],
            PersistencePackagePath: "/Game/Pioneer/Online/Items/Unlocks/CraftExtendedHeavyMagIII/DA_Persistence_Unlock_CraftExtendedHeavyMagIII",
            Identifier: "Online.Item.Unlock.CraftExtendedHeavyMagIII",
            AssetId: -1657831623,
            UiMetaDataPackagePath: "/Game/Pioneer/Online/Items/Unlocks/CraftExtendedHeavyMagIII/DA_UIMetaData_Unlock_CraftExtendedHeavyMagIII",
            UnlockDescriptionKey: "ID_INVENTORY_MISSING_RECIPE",
            UnlockDescriptionSource: null,
            PersistenceDataAssetPath: null),
        new(
            TechnicalName: "CraftExtendedLightMagII",
            OnlineItemPackagePath: "/Game/Pioneer/Online/Items/Unlocks/CraftExtendedLightMagII/DA_OI_Unlock_CraftExtendedLightMagII",
            DevelopmentAvailability: 2,
            Tags: ["Item.Flag.Unlock", "Item.Flag.Persistent", "Online.Release.Base"],
            PersistencePackagePath: "/Game/Pioneer/Online/Items/Unlocks/CraftExtendedLightMagII/DA_Persistence_Unlock_CraftExtendedLightMagII",
            Identifier: "Online.Item.Unlock.CraftExtendedLightMagII",
            AssetId: 686731287,
            UiMetaDataPackagePath: "/Game/Pioneer/Online/Items/Unlocks/CraftExtendedLightMagII/DA_UIMetaData_Unlock_CraftExtendedLightMagII",
            UnlockDescriptionKey: "ID_INVENTORY_MISSING_RECIPE",
            UnlockDescriptionSource: null,
            PersistenceDataAssetPath: null),
        new(
            TechnicalName: "CraftExtendedLightMagIII",
            OnlineItemPackagePath: "/Game/Pioneer/Online/Items/Unlocks/CraftExtendedLightMagIII/DA_OI_Unlock_CraftExtendedLightMagIII",
            DevelopmentAvailability: 2,
            Tags: ["Item.Flag.Unlock", "Item.Flag.Persistent", "Online.Release.Base"],
            PersistencePackagePath: "/Game/Pioneer/Online/Items/Unlocks/CraftExtendedLightMagIII/DA_Persistence_Unlock_CraftExtendedLightMagIII",
            Identifier: "Online.Item.Unlock.CraftExtendedLightMagIII",
            AssetId: 1249311809,
            UiMetaDataPackagePath: "/Game/Pioneer/Online/Items/Unlocks/CraftExtendedLightMagIII/DA_UIMetaData_Unlock_CraftExtendedLightMagIII",
            UnlockDescriptionKey: "ID_INVENTORY_MISSING_RECIPE",
            UnlockDescriptionSource: null,
            PersistenceDataAssetPath: null),
        new(
            TechnicalName: "CraftExtendedMediumMagII",
            OnlineItemPackagePath: "/Game/Pioneer/Online/Items/Unlocks/CraftExtendedMediumMagII/DA_OI_Unlock_CraftExtendedMediumMagII",
            DevelopmentAvailability: 2,
            Tags: ["Item.Flag.Unlock", "Item.Flag.Persistent", "Online.Release.Base"],
            PersistencePackagePath: "/Game/Pioneer/Online/Items/Unlocks/CraftExtendedMediumMagII/DA_Persistence_Unlock_CraftExtendedMediumMagII",
            Identifier: "Online.Item.Unlock.CraftExtendedMediumMagII",
            AssetId: 1685354223,
            UiMetaDataPackagePath: "/Game/Pioneer/Online/Items/Unlocks/CraftExtendedMediumMagII/DA_UIMetaData_Unlock_CraftExtendedMediumMagII",
            UnlockDescriptionKey: "ID_INVENTORY_MISSING_RECIPE",
            UnlockDescriptionSource: null,
            PersistenceDataAssetPath: null),
        new(
            TechnicalName: "CraftExtendedMediumMagIII",
            OnlineItemPackagePath: "/Game/Pioneer/Online/Items/Unlocks/CraftExtendedMediumMagIII/DA_OI_Unlock_CraftExtendedMediumMagIII",
            DevelopmentAvailability: 2,
            Tags: ["Item.Flag.Unlock", "Item.Flag.Persistent", "Online.Release.Base"],
            PersistencePackagePath: "/Game/Pioneer/Online/Items/Unlocks/CraftExtendedMediumMagIII/DA_Persistence_Unlock_CraftExtendedMediumMagIII",
            Identifier: "Online.Item.Unlock.CraftExtendedMediumMagIII",
            AssetId: 1042923286,
            UiMetaDataPackagePath: "/Game/Pioneer/Online/Items/Unlocks/CraftExtendedMediumMagIII/DA_UIMetaData_Unlock_CraftExtendedMediumMagIII",
            UnlockDescriptionKey: "ID_INVENTORY_MISSING_RECIPE",
            UnlockDescriptionSource: null,
            PersistenceDataAssetPath: null),
        new(
            TechnicalName: "CraftExtendedShotgunMagII",
            OnlineItemPackagePath: "/Game/Pioneer/Online/Items/Unlocks/CraftExtendedShotgunMagII/DA_OI_Unlock_CraftExtendedShotgunMagII",
            DevelopmentAvailability: 2,
            Tags: ["Item.Flag.Unlock", "Item.Flag.Persistent", "Online.Release.Base"],
            PersistencePackagePath: "/Game/Pioneer/Online/Items/Unlocks/CraftExtendedShotgunMagII/DA_Persistence_Unlock_CraftExtendedShotgunMagII",
            Identifier: "Online.Item.Unlock.CraftExtendedShotgunMagII",
            AssetId: 1237171517,
            UiMetaDataPackagePath: "/Game/Pioneer/Online/Items/Unlocks/CraftExtendedShotgunMagII/DA_UIMetaData_Unlock_CraftExtendedShotgunMagII",
            UnlockDescriptionKey: "ID_INVENTORY_MISSING_RECIPE",
            UnlockDescriptionSource: null,
            PersistenceDataAssetPath: null),
    ];

    public static IReadOnlyDictionary<string, OnlineItemUnlockBatchThirtyEightDefinition> ByTechnicalName { get; } =
        Unlocks.ToDictionary(unlock => unlock.TechnicalName, StringComparer.Ordinal);
}
