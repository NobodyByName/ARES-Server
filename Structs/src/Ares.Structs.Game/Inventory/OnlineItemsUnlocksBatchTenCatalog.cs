namespace Ares.Structs.Game.Inventory;

/// <summary>
/// Extracted online item unlock definition combining paired <c>DA_OI_Unlock_*</c>,
/// <c>DA_Persistence_Unlock_*</c>, and <c>DA_UIMetaData_Unlock_*</c> assets.
/// Absent or undecoded fields and unresolved references remain <see langword="null"/>.
/// </summary>
public sealed record OnlineItemUnlockBatchTenDefinition(
    string TechnicalName,
    string? OnlineItemPackagePath,
    int? DevelopmentAvailability,
    IReadOnlyList<string>? Tags,
    string PersistencePackagePath,
    string Identifier,
    int AssetId,
    string? UiMetaDataPackagePath,
    bool? ShouldCelebrateUnlock,
    string? UnlockDescriptionKey,
    string? PersistenceDataAssetPath);

/// <summary>
/// Catalog of 9 unlock entries covering all 25 extracted packages (9 <c>DA_Persistence_Unlock_*</c>,
/// 8 <c>DA_OI_Unlock_*</c>, 8 <c>DA_UIMetaData_Unlock_*</c>) sourced from
/// <c>next-batch-online-items-10.json</c>.
/// </summary>
public static class OnlineItemsUnlocksBatchTenCatalog
{
    public static IReadOnlyList<OnlineItemUnlockBatchTenDefinition> Unlocks { get; } =
    [
        new(
            TechnicalName: "Snubnose01Craft",
            OnlineItemPackagePath: "/Game/Pioneer/Online/Items/Unlock/DA_OI_Unlock_Snubnose01Craft",
            DevelopmentAvailability: 2,
            Tags: ["Item.Flag.Unlock", "Item.Flag.Persistent", "Online.Release.2.0"],
            PersistencePackagePath: "/Game/Pioneer/Online/Items/Unlock/DA_Persistence_Unlock_Snubnose01Craft",
            Identifier: "Online.Item.Unlock.Snubnose01Craft",
            AssetId: -487031458,
            UiMetaDataPackagePath: null,
            ShouldCelebrateUnlock: null,
            UnlockDescriptionKey: null,
            PersistenceDataAssetPath: null),
        new(
            TechnicalName: "RivenTidesRounds",
            OnlineItemPackagePath: "/Game/Pioneer/Online/Items/Unlock/DA_OI_Unlock_RivenTidesRounds",
            DevelopmentAvailability: 2,
            Tags: ["Item.Flag.Unlock", "Item.Flag.Persistent", "Online.Release.1.26"],
            PersistencePackagePath: "/Game/Pioneer/Online/Items/Unlock/DA_Persistence_Unlock_RivenTidesRounds",
            Identifier: "Online.Item.Unlock.RivenTidesRounds",
            AssetId: -990509864,
            UiMetaDataPackagePath: "/Game/Pioneer/Online/Items/Unlock/DA_UIMetaData_Unlock_RivenTidesRounds",
            ShouldCelebrateUnlock: true,
            UnlockDescriptionKey: "ID_FRONTEND_ROUNDS_PLAYED",
            PersistenceDataAssetPath: null),
        new(
            TechnicalName: "Research_Ascended_XRounds",
            OnlineItemPackagePath: "/Game/Pioneer/Online/Items/Unlock/DA_OI_Unlock_Research_Ascended_XRounds",
            DevelopmentAvailability: 2,
            Tags: ["Item.Flag.Unlock", "Item.Flag.Persistent", "Online.Release.2.0"],
            PersistencePackagePath: "/Game/Pioneer/Online/Items/Unlock/DA_Persistence_Unlock_Research_Ascended_XRounds",
            Identifier: "Online.Item.Unlock.Research_Ascended_XRounds",
            AssetId: 408400163,
            UiMetaDataPackagePath: "/Game/Pioneer/Online/Items/Unlock/DA_UIMetaData_Unlock_Research_Ascended_XRounds",
            ShouldCelebrateUnlock: null,
            UnlockDescriptionKey: "ID_CHAMBERSTATIONS_RESEARCH_STATION_STEP_REQUIREMENT",
            PersistenceDataAssetPath: null),
        new(
            TechnicalName: "Research_Ascended_StraightBolt",
            OnlineItemPackagePath: "/Game/Pioneer/Online/Items/Unlock/DA_OI_Unlock_Research_Ascended_StraightBolt",
            DevelopmentAvailability: 2,
            Tags: ["Item.Flag.Unlock", "Item.Flag.Persistent", "Online.Release.2.0"],
            PersistencePackagePath: "/Game/Pioneer/Online/Items/Unlock/DA_Persistence_Unlock_Research_Ascended_StraightBolt",
            Identifier: "Online.Item.Unlock.Research_Ascended_StraightBolt",
            AssetId: 868232803,
            UiMetaDataPackagePath: "/Game/Pioneer/Online/Items/Unlock/DA_UIMetaData_Unlock_Research_Ascended_StraightBolt",
            ShouldCelebrateUnlock: null,
            UnlockDescriptionKey: "ID_CHAMBERSTATIONS_RESEARCH_STATION_STEP_REQUIREMENT",
            PersistenceDataAssetPath: null),
        new(
            TechnicalName: "Research_Ascended_SprintShooting",
            OnlineItemPackagePath: "/Game/Pioneer/Online/Items/Unlock/DA_OI_Unlock_Research_Ascended_SprintShooting",
            DevelopmentAvailability: 2,
            Tags: ["Item.Flag.Unlock", "Item.Flag.Persistent", "Online.Release.2.0"],
            PersistencePackagePath: "/Game/Pioneer/Online/Items/Unlock/DA_Persistence_Unlock_Research_Ascended_SprintShooting",
            Identifier: "Online.Item.Unlock.Research_Ascended_SprintShooting",
            AssetId: 1110153038,
            UiMetaDataPackagePath: "/Game/Pioneer/Online/Items/Unlock/DA_UIMetaData_Unlock_Research_Ascended_SprintShooting",
            ShouldCelebrateUnlock: null,
            UnlockDescriptionKey: "ID_CHAMBERSTATIONS_RESEARCH_STATION_STEP_REQUIREMENT",
            PersistenceDataAssetPath: null),
        new(
            TechnicalName: "Research_Ascended_SlugRounds",
            OnlineItemPackagePath: "/Game/Pioneer/Online/Items/Unlock/DA_OI_Unlock_Research_Ascended_SlugRounds",
            DevelopmentAvailability: 2,
            Tags: ["Item.Flag.Unlock", "Item.Flag.Persistent", "Online.Release.2.0"],
            PersistencePackagePath: "/Game/Pioneer/Online/Items/Unlock/DA_Persistence_Unlock_Research_Ascended_SlugRounds",
            Identifier: "Online.Item.Unlock.Research_Ascended_SlugRounds",
            AssetId: 407064314,
            UiMetaDataPackagePath: "/Game/Pioneer/Online/Items/Unlock/DA_UIMetaData_Unlock_Research_Ascended_SlugRounds",
            ShouldCelebrateUnlock: null,
            UnlockDescriptionKey: "ID_CHAMBERSTATIONS_RESEARCH_STATION_STEP_REQUIREMENT",
            PersistenceDataAssetPath: null),
        new(
            TechnicalName: "Research_Ascended_SemiAuto",
            OnlineItemPackagePath: "/Game/Pioneer/Online/Items/Unlock/DA_OI_Unlock_Research_Ascended_SemiAuto",
            DevelopmentAvailability: 2,
            Tags: ["Item.Flag.Unlock", "Item.Flag.Persistent", "Online.Release.2.0"],
            PersistencePackagePath: "/Game/Pioneer/Online/Items/Unlock/DA_Persistence_Unlock_Research_Ascended_SemiAuto",
            Identifier: "Online.Item.Unlock.Research_Ascended_SemiAuto",
            AssetId: 1574180875,
            UiMetaDataPackagePath: "/Game/Pioneer/Online/Items/Unlock/DA_UIMetaData_Unlock_Research_Ascended_SemiAuto",
            ShouldCelebrateUnlock: null,
            UnlockDescriptionKey: "ID_CHAMBERSTATIONS_RESEARCH_STATION_STEP_REQUIREMENT",
            PersistenceDataAssetPath: null),
        new(
            TechnicalName: "Research_Ascended_Scoped",
            OnlineItemPackagePath: "/Game/Pioneer/Online/Items/Unlock/DA_OI_Unlock_Research_Ascended_Scoped",
            DevelopmentAvailability: 2,
            Tags: ["Item.Flag.Unlock", "Item.Flag.Persistent", "Online.Release.2.0"],
            PersistencePackagePath: "/Game/Pioneer/Online/Items/Unlock/DA_Persistence_Unlock_Research_Ascended_Scoped",
            Identifier: "Online.Item.Unlock.Research_Ascended_Scoped",
            AssetId: 1775264346,
            UiMetaDataPackagePath: "/Game/Pioneer/Online/Items/Unlock/DA_UIMetaData_Unlock_Research_Ascended_Scoped",
            ShouldCelebrateUnlock: null,
            UnlockDescriptionKey: "ID_CHAMBERSTATIONS_RESEARCH_STATION_STEP_REQUIREMENT",
            PersistenceDataAssetPath: null),
        new(
            TechnicalName: "Research_Ascended_RampingDamage",
            OnlineItemPackagePath: null,
            DevelopmentAvailability: null,
            Tags: null,
            PersistencePackagePath: "/Game/Pioneer/Online/Items/Unlock/DA_Persistence_Unlock_Research_Ascended_RampingDamage",
            Identifier: "Online.Item.Unlock.Research_Ascended_RampingDamage",
            AssetId: 819811771,
            UiMetaDataPackagePath: "/Game/Pioneer/Online/Items/Unlock/DA_UIMetaData_Unlock_Research_Ascended_RampingDamage",
            ShouldCelebrateUnlock: null,
            UnlockDescriptionKey: "ID_CHAMBERSTATIONS_RESEARCH_STATION_STEP_REQUIREMENT",
            PersistenceDataAssetPath: null),
    ];

    public static IReadOnlyDictionary<string, OnlineItemUnlockBatchTenDefinition> ByTechnicalName { get; } =
        Unlocks.ToDictionary(unlock => unlock.TechnicalName, StringComparer.Ordinal);
}
