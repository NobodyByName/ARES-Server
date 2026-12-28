namespace Ares.Structs.Game.Inventory;

/// <summary>
/// Extracted online item unlock definition (<c>DA_OI_Unlock_*</c>, with optional paired
/// <c>DA_Persistence_Unlock_*</c> and <c>DA_UIMetaData_Unlock_*</c> data).
/// Absent or undecoded fields and unresolved references remain <see langword="null"/>.
/// </summary>
public sealed record OnlineItemUnlockBatchSixDefinition(
    string TechnicalName,
    string OnlineItemPackagePath,
    int DevelopmentAvailability,
    IReadOnlyList<string> Tags,
    string? PersistencePackagePath,
    string? Identifier,
    int? AssetId,
    string? UiMetaDataPackagePath,
    string? UnlockDescriptionTable,
    string? UnlockDescriptionKey,
    string? PersistenceDataAssetPath);

/// <summary>
/// Catalog of the 25 extracted online unlock packages (covering <c>Unlock1Round</c>–<c>Unlock8Rounds</c>
/// triplets plus <c>DA_OI_Unlock_Unlock9Rounds</c>) sourced from <c>next-batch-online-items-6.json</c>.
/// </summary>
public static class OnlineItemsUnlocksBatchSixCatalog
{
    public static IReadOnlyList<OnlineItemUnlockBatchSixDefinition> Unlocks { get; } =
    [
        new(
            TechnicalName: "Unlock9Rounds",
            OnlineItemPackagePath: "/Game/Pioneer/Online/Items/Unlock/DA_OI_Unlock_Unlock9Rounds",
            DevelopmentAvailability: 2,
            Tags: ["Item.Flag.Unlock", "Item.Flag.Persistent", "Item.Flag.Unique", "Online.Release.Base"],
            PersistencePackagePath: null,
            Identifier: null,
            AssetId: null,
            UiMetaDataPackagePath: null,
            UnlockDescriptionTable: null,
            UnlockDescriptionKey: null,
            PersistenceDataAssetPath: null),
        new(
            TechnicalName: "Unlock8Rounds",
            OnlineItemPackagePath: "/Game/Pioneer/Online/Items/Unlock/DA_OI_Unlock_Unlock8Rounds",
            DevelopmentAvailability: 2,
            Tags: ["Item.Flag.Unlock", "Item.Flag.Persistent", "Item.Flag.Unique", "Online.Release.Base"],
            PersistencePackagePath: "/Game/Pioneer/Online/Items/Unlock/DA_Persistence_Unlock_Unlock8Rounds",
            Identifier: "Online.Item.Unlock.Unlock8Rounds",
            AssetId: -654814578,
            UiMetaDataPackagePath: "/Game/Pioneer/Online/Items/Unlock/DA_UIMetaData_Unlock_Unlock8Rounds",
            UnlockDescriptionTable: "/Game/Pioneer/UI/Localization/ST_Frontend.ST_Frontend",
            UnlockDescriptionKey: "ID_FRONTEND_ROUNDS_PLAYED",
            PersistenceDataAssetPath: null),
        new(
            TechnicalName: "Unlock7Rounds",
            OnlineItemPackagePath: "/Game/Pioneer/Online/Items/Unlock/DA_OI_Unlock_Unlock7Rounds",
            DevelopmentAvailability: 2,
            Tags: ["Item.Flag.Unlock", "Item.Flag.Persistent", "Item.Flag.Unique", "Online.Release.Base"],
            PersistencePackagePath: "/Game/Pioneer/Online/Items/Unlock/DA_Persistence_Unlock_Unlock7Rounds",
            Identifier: "Online.Item.Unlock.Unlock7Rounds",
            AssetId: 702257828,
            UiMetaDataPackagePath: "/Game/Pioneer/Online/Items/Unlock/DA_UIMetaData_Unlock_Unlock7Rounds",
            UnlockDescriptionTable: "/Game/Pioneer/UI/Localization/ST_Frontend.ST_Frontend",
            UnlockDescriptionKey: "ID_FRONTEND_ROUNDS_PLAYED",
            PersistenceDataAssetPath: null),
        new(
            TechnicalName: "Unlock6Rounds",
            OnlineItemPackagePath: "/Game/Pioneer/Online/Items/Unlock/DA_OI_Unlock_Unlock6Rounds",
            DevelopmentAvailability: 2,
            Tags: ["Item.Flag.Unlock", "Item.Flag.Persistent", "Item.Flag.Unique", "Online.Release.Base"],
            PersistencePackagePath: "/Game/Pioneer/Online/Items/Unlock/DA_Persistence_Unlock_Unlock6Rounds",
            Identifier: "Online.Item.Unlock.Unlock6Rounds",
            AssetId: -1663566435,
            UiMetaDataPackagePath: "/Game/Pioneer/Online/Items/Unlock/DA_UIMetaData_Unlock_Unlock6Rounds",
            UnlockDescriptionTable: "/Game/Pioneer/UI/Localization/ST_Frontend.ST_Frontend",
            UnlockDescriptionKey: "ID_FRONTEND_ROUNDS_PLAYED",
            PersistenceDataAssetPath: null),
        new(
            TechnicalName: "Unlock5Rounds",
            OnlineItemPackagePath: "/Game/Pioneer/Online/Items/Unlock/DA_OI_Unlock_Unlock5Rounds",
            DevelopmentAvailability: 2,
            Tags: ["Item.Flag.Unlock", "Item.Flag.Persistent", "Item.Flag.Unique", "Online.Release.Base"],
            PersistencePackagePath: "/Game/Pioneer/Online/Items/Unlock/DA_Persistence_Unlock_Unlock5Rounds",
            Identifier: "Online.Item.Unlock.Unlock5Rounds",
            AssetId: -1356312230,
            UiMetaDataPackagePath: "/Game/Pioneer/Online/Items/Unlock/DA_UIMetaData_Unlock_Unlock5Rounds",
            UnlockDescriptionTable: "/Game/Pioneer/UI/Localization/ST_Frontend.ST_Frontend",
            UnlockDescriptionKey: "ID_FRONTEND_ROUNDS_PLAYED",
            PersistenceDataAssetPath: null),
        new(
            TechnicalName: "Unlock4Rounds",
            OnlineItemPackagePath: "/Game/Pioneer/Online/Items/Unlock/DA_OI_Unlock_Unlock4Rounds",
            DevelopmentAvailability: 2,
            Tags: ["Item.Flag.Unlock", "Item.Flag.Persistent", "Item.Flag.Unique", "Online.Release.Base"],
            PersistencePackagePath: "/Game/Pioneer/Online/Items/Unlock/DA_Persistence_Unlock_Unlock4Rounds",
            Identifier: "Online.Item.Unlock.Unlock4Rounds",
            AssetId: 1632907849,
            UiMetaDataPackagePath: "/Game/Pioneer/Online/Items/Unlock/DA_UIMetaData_Unlock_Unlock4Rounds",
            UnlockDescriptionTable: "/Game/Pioneer/UI/Localization/ST_Frontend.ST_Frontend",
            UnlockDescriptionKey: "ID_FRONTEND_ROUNDS_PLAYED",
            PersistenceDataAssetPath: null),
        new(
            TechnicalName: "Unlock3Rounds",
            OnlineItemPackagePath: "/Game/Pioneer/Online/Items/Unlock/DA_OI_Unlock_Unlock3Rounds",
            DevelopmentAvailability: 2,
            Tags: ["Item.Flag.Unlock", "Item.Flag.Persistent", "Item.Flag.Unique", "Online.Release.Base"],
            PersistencePackagePath: "/Game/Pioneer/Online/Items/Unlock/DA_Persistence_Unlock_Unlock3Rounds",
            Identifier: "Online.Item.Unlock.Unlock3Rounds",
            AssetId: -294046270,
            UiMetaDataPackagePath: "/Game/Pioneer/Online/Items/Unlock/DA_UIMetaData_Unlock_Unlock3Rounds",
            UnlockDescriptionTable: "/Game/Pioneer/UI/Localization/ST_Frontend.ST_Frontend",
            UnlockDescriptionKey: "ID_FRONTEND_ROUNDS_PLAYED",
            PersistenceDataAssetPath: null),
        new(
            TechnicalName: "Unlock2Rounds",
            OnlineItemPackagePath: "/Game/Pioneer/Online/Items/Unlock/DA_OI_Unlock_Unlock2Rounds",
            DevelopmentAvailability: 2,
            Tags: ["Item.Flag.Unlock", "Item.Flag.Persistent", "Item.Flag.Unique", "Online.Release.Base"],
            PersistencePackagePath: "/Game/Pioneer/Online/Items/Unlock/DA_Persistence_Unlock_Unlock2Rounds",
            Identifier: "Online.Item.Unlock.Unlock2Rounds",
            AssetId: 838464867,
            UiMetaDataPackagePath: "/Game/Pioneer/Online/Items/Unlock/DA_UIMetaData_Unlock_Unlock2Rounds",
            UnlockDescriptionTable: "/Game/Pioneer/UI/Localization/ST_Frontend.ST_Frontend",
            UnlockDescriptionKey: "ID_FRONTEND_ROUNDS_PLAYED",
            PersistenceDataAssetPath: null),
        new(
            TechnicalName: "Unlock1Round",
            OnlineItemPackagePath: "/Game/Pioneer/Online/Items/Unlock/DA_OI_Unlock_Unlock1Round",
            DevelopmentAvailability: 2,
            Tags: ["Item.Flag.Unlock", "Item.Flag.Persistent", "Item.Flag.Unique", "Online.Release.Base"],
            PersistencePackagePath: "/Game/Pioneer/Online/Items/Unlock/DA_Persistence_Unlock_Unlock1Round",
            Identifier: "Online.Item.Unlock.Unlock1Round",
            AssetId: -725866263,
            UiMetaDataPackagePath: "/Game/Pioneer/Online/Items/Unlock/DA_UIMetaData_Unlock_Unlock1Round",
            UnlockDescriptionTable: "/Game/Pioneer/UI/Localization/ST_Frontend.ST_Frontend",
            UnlockDescriptionKey: "ID_FRONTEND_ROUNDS_PLAYED",
            PersistenceDataAssetPath: null),
    ];

    public static IReadOnlyDictionary<string, OnlineItemUnlockBatchSixDefinition> ByTechnicalName { get; } =
        Unlocks.ToDictionary(unlock => unlock.TechnicalName, StringComparer.Ordinal);
}
