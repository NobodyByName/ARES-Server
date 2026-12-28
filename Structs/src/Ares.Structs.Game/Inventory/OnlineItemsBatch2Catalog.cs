using System.Collections.Immutable;

namespace Ares.Structs.Game.Inventory;

/// <summary>Verified cooked properties for a <c>DA_Persistence_*</c> unlock asset in online items batch 2.</summary>
public sealed record OnlineItemBatch2PersistenceDefinition(
    string Name,
    string DataAssetPackage,
    string IdentifierTag,
    int AssetId);

/// <summary>Verified cooked properties for a <c>DA_OI_*</c> unlock asset in online items batch 2.</summary>
public sealed record OnlineItemBatch2ObjectDefinition(
    string Name,
    string DataAssetPackage,
    int DevelopmentAvailability,
    ImmutableArray<string> Tags,
    string? PersistenceDataAssetPath);

/// <summary>
/// Verified cooked properties for a nested <c>UIUnlockMetaDataItem_0</c> export inside a
/// <c>DA_UIMetaData_*</c> package in online items batch 2. Absent or undecoded outer properties remain <c>null</c>.
/// </summary>
public sealed record OnlineItemBatch2MetaDataDefinition(
    string Name,
    string DataAssetPackage,
    string? UnlockTitleNamespace,
    string? UnlockTitleKey,
    string? UnlockDescriptionNamespace,
    string? UnlockDescriptionKey,
    bool? ShouldCelebrateUnlock,
    string? PersistenceDataAssetPath,
    string? OuterMetaDataProperties);

/// <summary>
/// Online item unlock definitions (batch 2, 25 packages) extracted from cooked
/// Arc Raiders 2.3.0 (UE 5.7.4, CL1438640) assets. Absent or unresolved fields remain explicitly <c>null</c>.
/// </summary>
public static class OnlineItemsBatch2Catalog
{
    /// <summary><c>DA_UIMetaData_Unlock_RaiderProject_TrophyDisplay_Rounds</c>.</summary>
    public static OnlineItemBatch2MetaDataDefinition UiUnlockRaiderProjectTrophyDisplayRounds { get; } = new(
        Name: "DA_UIMetaData_Unlock_RaiderProject_TrophyDisplay_Rounds",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Unlocks/UnlockRaiderProject_TrophyDisplay_Rounds/DA_UIMetaData_Unlock_RaiderProject_TrophyDisplay_Rounds",
        UnlockTitleNamespace: "/Game/Pioneer/UI/Localization/ST_RaiderProjects.ST_RaiderProjects",
        UnlockTitleKey: "ID_RAIDER_PROJECTS_TROPHYCASE_MODAL_TITLE",
        UnlockDescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_Frontend.ST_Frontend",
        UnlockDescriptionKey: "ID_FRONTEND_ROUNDS_PLAYED",
        ShouldCelebrateUnlock: true,
        PersistenceDataAssetPath: null,
        OuterMetaDataProperties: null);

    /// <summary><c>DA_Persistence_Unlock_RaiderProject_TrophyDisplay_Rounds</c>.</summary>
    public static OnlineItemBatch2PersistenceDefinition PersistenceUnlockRaiderProjectTrophyDisplayRounds { get; } = new(
        Name: "DA_Persistence_Unlock_RaiderProject_TrophyDisplay_Rounds",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Unlocks/UnlockRaiderProject_TrophyDisplay_Rounds/DA_Persistence_Unlock_RaiderProject_TrophyDisplay_Rounds",
        IdentifierTag: "Online.Item.Unlock.RaiderProjects.TrophyDisplay",
        AssetId: -1637494236);

    /// <summary><c>DA_OI_Unlock_RaiderProject_TrophyDisplay_Rounds</c>.</summary>
    public static OnlineItemBatch2ObjectDefinition OiUnlockRaiderProjectTrophyDisplayRounds { get; } = new(
        Name: "DA_OI_Unlock_RaiderProject_TrophyDisplay_Rounds",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Unlocks/UnlockRaiderProject_TrophyDisplay_Rounds/DA_OI_Unlock_RaiderProject_TrophyDisplay_Rounds",
        DevelopmentAvailability: 2,
        Tags: [
            "Item.Flag.Persistent",
            "Item.Flag.Unlock",
            "Online.Release.Base",
        ],
        PersistenceDataAssetPath: null);

    /// <summary><c>DA_UIMetaData_Unlock_RaiderProject_Skybucket_Rounds</c>.</summary>
    public static OnlineItemBatch2MetaDataDefinition UiUnlockRaiderProjectSkybucketRounds { get; } = new(
        Name: "DA_UIMetaData_Unlock_RaiderProject_Skybucket_Rounds",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Unlocks/UnlockRaiderProject_Skybucket_Rounds/DA_UIMetaData_Unlock_RaiderProject_Skybucket_Rounds",
        UnlockTitleNamespace: "/Game/Pioneer/UI/Localization/ST_RaiderProjects.ST_RaiderProjects",
        UnlockTitleKey: "ID_RAIDER_PROJECTS_WEATHERSTATION_MODAL_TITLE",
        UnlockDescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_Frontend.ST_Frontend",
        UnlockDescriptionKey: "ID_FRONTEND_ROUNDS_PLAYED",
        ShouldCelebrateUnlock: true,
        PersistenceDataAssetPath: null,
        OuterMetaDataProperties: null);

    /// <summary><c>DA_Persistence_Unlock_RaiderProject_Skybucket_Rounds</c>.</summary>
    public static OnlineItemBatch2PersistenceDefinition PersistenceUnlockRaiderProjectSkybucketRounds { get; } = new(
        Name: "DA_Persistence_Unlock_RaiderProject_Skybucket_Rounds",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Unlocks/UnlockRaiderProject_Skybucket_Rounds/DA_Persistence_Unlock_RaiderProject_Skybucket_Rounds",
        IdentifierTag: "Online.Item.Unlock.RaiderProjects.Skybucket",
        AssetId: -225531779);

    /// <summary><c>DA_OI_Unlock_RaiderProject_Skybucket_Rounds</c>.</summary>
    public static OnlineItemBatch2ObjectDefinition OiUnlockRaiderProjectSkybucketRounds { get; } = new(
        Name: "DA_OI_Unlock_RaiderProject_Skybucket_Rounds",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Unlocks/UnlockRaiderProject_Skybucket_Rounds/DA_OI_Unlock_RaiderProject_Skybucket_Rounds",
        DevelopmentAvailability: 2,
        Tags: [
            "Item.Flag.Persistent",
            "Item.Flag.Unlock",
            "Online.Release.Base",
        ],
        PersistenceDataAssetPath: null);

    /// <summary><c>DA_UIMetaData_Unlock_RaiderProject_Outpost_Level</c>.</summary>
    public static OnlineItemBatch2MetaDataDefinition UiUnlockRaiderProjectOutpostLevel { get; } = new(
        Name: "DA_UIMetaData_Unlock_RaiderProject_Outpost_Level",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Unlocks/UnlockRaiderProject_Outpost_Level/DA_UIMetaData_Unlock_RaiderProject_Outpost_Level",
        UnlockTitleNamespace: null,
        UnlockTitleKey: null,
        UnlockDescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_RaiderProjects.ST_RaiderProjects",
        UnlockDescriptionKey: "ID_RAIDER_PROJECTS_EXPEDITION_EXPEDITIONS_LOCKED_BUTTON",
        ShouldCelebrateUnlock: true,
        PersistenceDataAssetPath: null,
        OuterMetaDataProperties: null);

    /// <summary><c>DA_Persistence_Unlock_RaiderProject_Outpost_Level</c>.</summary>
    public static OnlineItemBatch2PersistenceDefinition PersistenceUnlockRaiderProjectOutpostLevel { get; } = new(
        Name: "DA_Persistence_Unlock_RaiderProject_Outpost_Level",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Unlocks/UnlockRaiderProject_Outpost_Level/DA_Persistence_Unlock_RaiderProject_Outpost_Level",
        IdentifierTag: "Online.Item.Unlock.RaiderProjects.Outpost_Level",
        AssetId: 1055676609);

    /// <summary><c>DA_OI_Unlock_RaiderProject_Outpost_Level</c>.</summary>
    public static OnlineItemBatch2ObjectDefinition OiUnlockRaiderProjectOutpostLevel { get; } = new(
        Name: "DA_OI_Unlock_RaiderProject_Outpost_Level",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Unlocks/UnlockRaiderProject_Outpost_Level/DA_OI_Unlock_RaiderProject_Outpost_Level",
        DevelopmentAvailability: 2,
        Tags: [
            "Item.Flag.Persistent",
            "Item.Flag.Unique",
            "Item.Flag.Unlock",
            "Online.Release.2.0",
        ],
        PersistenceDataAssetPath: null);

    /// <summary><c>DA_UIMetaData_Unlock_RaiderProject_HalloweenProject_Rounds</c>.</summary>
    public static OnlineItemBatch2MetaDataDefinition UiUnlockRaiderProjectHalloweenProjectRounds { get; } = new(
        Name: "DA_UIMetaData_Unlock_RaiderProject_HalloweenProject_Rounds",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Unlocks/UnlockRaiderProject_HalloweenProject_Rounds/DA_UIMetaData_Unlock_RaiderProject_HalloweenProject_Rounds",
        UnlockTitleNamespace: "/Game/Pioneer/UI/Localization/ST_RaiderProjects.ST_RaiderProjects",
        UnlockTitleKey: "ID_RAIDER_PROJECT_HALLOWEEN_PROJECT_NAME",
        UnlockDescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_Frontend.ST_Frontend",
        UnlockDescriptionKey: "ID_FRONTEND_ROUNDS_PLAYED",
        ShouldCelebrateUnlock: true,
        PersistenceDataAssetPath: null,
        OuterMetaDataProperties: null);

    /// <summary><c>DA_Persistence_Unlock_RaiderProject_HalloweenProject_Rounds</c>.</summary>
    public static OnlineItemBatch2PersistenceDefinition PersistenceUnlockRaiderProjectHalloweenProjectRounds { get; } = new(
        Name: "DA_Persistence_Unlock_RaiderProject_HalloweenProject_Rounds",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Unlocks/UnlockRaiderProject_HalloweenProject_Rounds/DA_Persistence_Unlock_RaiderProject_HalloweenProject_Rounds",
        IdentifierTag: "Online.Item.Unlock.RaiderProjects.HalloweenProject",
        AssetId: -1614599377);

    /// <summary><c>DA_OI_Unlock_RaiderProject_HalloweenProject_Rounds</c>.</summary>
    public static OnlineItemBatch2ObjectDefinition OiUnlockRaiderProjectHalloweenProjectRounds { get; } = new(
        Name: "DA_OI_Unlock_RaiderProject_HalloweenProject_Rounds",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Unlocks/UnlockRaiderProject_HalloweenProject_Rounds/DA_OI_Unlock_RaiderProject_HalloweenProject_Rounds",
        DevelopmentAvailability: 2,
        Tags: [
            "Item.Flag.Persistent",
            "Item.Flag.Unlock",
            "Online.Release.Base",
            "Item.Flag.Unique",
        ],
        PersistenceDataAssetPath: null);

    /// <summary><c>DA_UIMetaData_Unlock_RaiderProject_FlickeringFlames_2_Part2_Rounds</c>.</summary>
    public static OnlineItemBatch2MetaDataDefinition UiUnlockRaiderProjectFlickeringFlames2Part2Rounds { get; } = new(
        Name: "DA_UIMetaData_Unlock_RaiderProject_FlickeringFlames_2_Part2_Rounds",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Unlocks/UnlockRaiderProject_FlickeringFlames_2_Rounds/Part2/DA_UIMetaData_Unlock_RaiderProject_FlickeringFlames_2_Part2_Rounds",
        UnlockTitleNamespace: "/Game/Pioneer/UI/Localization/ST_RaiderProjects.ST_RaiderProjects",
        UnlockTitleKey: "ID_RAIDER_PROJECT_FLICKERINGFLAMES",
        UnlockDescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_Frontend.ST_Frontend",
        UnlockDescriptionKey: "ID_FRONTEND_ROUNDS_PLAYED",
        ShouldCelebrateUnlock: true,
        PersistenceDataAssetPath: null,
        OuterMetaDataProperties: null);

    /// <summary><c>DA_Persistence_Unlock_RaiderProject_FlickeringFlames_2_Part2_Rounds</c>.</summary>
    public static OnlineItemBatch2PersistenceDefinition PersistenceUnlockRaiderProjectFlickeringFlames2Part2Rounds { get; } = new(
        Name: "DA_Persistence_Unlock_RaiderProject_FlickeringFlames_2_Part2_Rounds",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Unlocks/UnlockRaiderProject_FlickeringFlames_2_Rounds/Part2/DA_Persistence_Unlock_RaiderProject_FlickeringFlames_2_Part2_Rounds",
        IdentifierTag: "Online.Item.Unlock.RaiderProjects.FlickeringFlames.Part2",
        AssetId: 609811592);

    /// <summary><c>DA_OI_Unlock_RaiderProject_FlickeringFlames_2_Part2_Rounds</c>.</summary>
    public static OnlineItemBatch2ObjectDefinition OiUnlockRaiderProjectFlickeringFlames2Part2Rounds { get; } = new(
        Name: "DA_OI_Unlock_RaiderProject_FlickeringFlames_2_Part2_Rounds",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Unlocks/UnlockRaiderProject_FlickeringFlames_2_Rounds/Part2/DA_OI_Unlock_RaiderProject_FlickeringFlames_2_Part2_Rounds",
        DevelopmentAvailability: 2,
        Tags: [
            "Item.Flag.Persistent",
            "Item.Flag.Unlock",
            "Online.Release.Base",
        ],
        PersistenceDataAssetPath: null);

    /// <summary><c>DA_UIMetaData_Unlock_RaiderProject_FlickeringFlames_2_Part1_Rounds</c>.</summary>
    public static OnlineItemBatch2MetaDataDefinition UiUnlockRaiderProjectFlickeringFlames2Part1Rounds { get; } = new(
        Name: "DA_UIMetaData_Unlock_RaiderProject_FlickeringFlames_2_Part1_Rounds",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Unlocks/UnlockRaiderProject_FlickeringFlames_2_Rounds/Part1/DA_UIMetaData_Unlock_RaiderProject_FlickeringFlames_2_Part1_Rounds",
        UnlockTitleNamespace: "/Game/Pioneer/UI/Localization/ST_RaiderProjects.ST_RaiderProjects",
        UnlockTitleKey: "ID_RAIDER_PROJECT_FLICKERINGFLAMES",
        UnlockDescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_Frontend.ST_Frontend",
        UnlockDescriptionKey: "ID_FRONTEND_ROUNDS_PLAYED",
        ShouldCelebrateUnlock: true,
        PersistenceDataAssetPath: null,
        OuterMetaDataProperties: null);

    /// <summary><c>DA_Persistence_Unlock_RaiderProject_FlickeringFlames_2_Part1_Rounds</c>.</summary>
    public static OnlineItemBatch2PersistenceDefinition PersistenceUnlockRaiderProjectFlickeringFlames2Part1Rounds { get; } = new(
        Name: "DA_Persistence_Unlock_RaiderProject_FlickeringFlames_2_Part1_Rounds",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Unlocks/UnlockRaiderProject_FlickeringFlames_2_Rounds/Part1/DA_Persistence_Unlock_RaiderProject_FlickeringFlames_2_Part1_Rounds",
        IdentifierTag: "Online.Item.Unlock.RaiderProjects.FlickeringFlames.Part1",
        AssetId: 679539526);

    /// <summary><c>DA_OI_Unlock_RaiderProject_FlickeringFlames_2_Part1_Rounds</c>.</summary>
    public static OnlineItemBatch2ObjectDefinition OiUnlockRaiderProjectFlickeringFlames2Part1Rounds { get; } = new(
        Name: "DA_OI_Unlock_RaiderProject_FlickeringFlames_2_Part1_Rounds",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Unlocks/UnlockRaiderProject_FlickeringFlames_2_Rounds/Part1/DA_OI_Unlock_RaiderProject_FlickeringFlames_2_Part1_Rounds",
        DevelopmentAvailability: 2,
        Tags: [
            "Item.Flag.Persistent",
            "Item.Flag.Unlock",
            "Online.Release.Base",
        ],
        PersistenceDataAssetPath: null);

    /// <summary><c>DA_UIMetaData_Unlock_RaiderProject_DeepBelow_Rounds</c>.</summary>
    public static OnlineItemBatch2MetaDataDefinition UiUnlockRaiderProjectDeepBelowRounds { get; } = new(
        Name: "DA_UIMetaData_Unlock_RaiderProject_DeepBelow_Rounds",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Unlocks/UnlockRaiderProject_DeepBelow_Rounds/DA_UIMetaData_Unlock_RaiderProject_DeepBelow_Rounds",
        UnlockTitleNamespace: "/Game/Pioneer/UI/Localization/ST_RaiderProjects.ST_RaiderProjects",
        UnlockTitleKey: "ID_RAIDER_PROJECT_JUNE_PROJECT_NAME",
        UnlockDescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_Frontend.ST_Frontend",
        UnlockDescriptionKey: "ID_FRONTEND_ROUNDS_PLAYED",
        ShouldCelebrateUnlock: true,
        PersistenceDataAssetPath: null,
        OuterMetaDataProperties: null);

    /// <summary><c>DA_Persistence_Unlock_RaiderProject_DeepBelow_Rounds</c>.</summary>
    public static OnlineItemBatch2PersistenceDefinition PersistenceUnlockRaiderProjectDeepBelowRounds { get; } = new(
        Name: "DA_Persistence_Unlock_RaiderProject_DeepBelow_Rounds",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Unlocks/UnlockRaiderProject_DeepBelow_Rounds/DA_Persistence_Unlock_RaiderProject_DeepBelow_Rounds",
        IdentifierTag: "Online.Item.Unlock.RaiderProjects.DeepBelow",
        AssetId: -1351028260);

    /// <summary><c>DA_OI_Unlock_RaiderProject_DeepBelow_Rounds</c>.</summary>
    public static OnlineItemBatch2ObjectDefinition OiUnlockRaiderProjectDeepBelowRounds { get; } = new(
        Name: "DA_OI_Unlock_RaiderProject_DeepBelow_Rounds",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Unlocks/UnlockRaiderProject_DeepBelow_Rounds/DA_OI_Unlock_RaiderProject_DeepBelow_Rounds",
        DevelopmentAvailability: 2,
        Tags: [
            "Item.Flag.Persistent",
            "Item.Flag.Unlock",
            "Online.Release.Base",
            "Item.Flag.Unique",
        ],
        PersistenceDataAssetPath: null);

    /// <summary><c>DA_UIMetaData_UnlockOffersTier3_Level</c>.</summary>
    public static OnlineItemBatch2MetaDataDefinition UiUnlockOffersTier3Level { get; } = new(
        Name: "DA_UIMetaData_UnlockOffersTier3_Level",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Unlocks/UnlockOffersTier3_Level/DA_UIMetaData_UnlockOffersTier3_Level",
        UnlockTitleNamespace: null,
        UnlockTitleKey: null,
        UnlockDescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_Frontend.ST_Frontend",
        UnlockDescriptionKey: "ID_FRONTEND_LEVELS_UNLOCKED",
        ShouldCelebrateUnlock: null,
        PersistenceDataAssetPath: null,
        OuterMetaDataProperties: null);

    /// <summary><c>DA_Persistence_Unlock_UnlockOffersTier3_Level</c>.</summary>
    public static OnlineItemBatch2PersistenceDefinition PersistenceUnlockUnlockOffersTier3Level { get; } = new(
        Name: "DA_Persistence_Unlock_UnlockOffersTier3_Level",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Unlocks/UnlockOffersTier3_Level/DA_Persistence_Unlock_UnlockOffersTier3_Level",
        IdentifierTag: "Online.Item.Unlock.UnlockOffersTier3_Level",
        AssetId: 492330381);

    /// <summary><c>DA_OI_Unlock_UnlockOffersTier3_Level</c>.</summary>
    public static OnlineItemBatch2ObjectDefinition OiUnlockUnlockOffersTier3Level { get; } = new(
        Name: "DA_OI_Unlock_UnlockOffersTier3_Level",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Unlocks/UnlockOffersTier3_Level/DA_OI_Unlock_UnlockOffersTier3_Level",
        DevelopmentAvailability: 2,
        Tags: [
            "Item.Flag.Unique",
            "Item.Flag.Unlock",
            "Item.Flag.Persistent",
            "Online.Release.1.7",
        ],
        PersistenceDataAssetPath: null);

    /// <summary><c>DA_UIMetaData_UnlockOffersTier2_Level</c>.</summary>
    public static OnlineItemBatch2MetaDataDefinition UiUnlockOffersTier2Level { get; } = new(
        Name: "DA_UIMetaData_UnlockOffersTier2_Level",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Unlocks/UnlockOffersTier2_Level/DA_UIMetaData_UnlockOffersTier2_Level",
        UnlockTitleNamespace: null,
        UnlockTitleKey: null,
        UnlockDescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_Frontend.ST_Frontend",
        UnlockDescriptionKey: "ID_FRONTEND_LEVELS_UNLOCKED",
        ShouldCelebrateUnlock: null,
        PersistenceDataAssetPath: null,
        OuterMetaDataProperties: null);

    /// <summary>All 8 extracted <c>DA_Persistence_*</c> definitions in batch 2.</summary>
    public static ImmutableArray<OnlineItemBatch2PersistenceDefinition> PersistenceEntries { get; } =
    [
        PersistenceUnlockRaiderProjectTrophyDisplayRounds,
        PersistenceUnlockRaiderProjectSkybucketRounds,
        PersistenceUnlockRaiderProjectOutpostLevel,
        PersistenceUnlockRaiderProjectHalloweenProjectRounds,
        PersistenceUnlockRaiderProjectFlickeringFlames2Part2Rounds,
        PersistenceUnlockRaiderProjectFlickeringFlames2Part1Rounds,
        PersistenceUnlockRaiderProjectDeepBelowRounds,
        PersistenceUnlockUnlockOffersTier3Level,
    ];

    /// <summary>All 8 extracted <c>DA_OI_*</c> definitions in batch 2.</summary>
    public static ImmutableArray<OnlineItemBatch2ObjectDefinition> ObjectEntries { get; } =
    [
        OiUnlockRaiderProjectTrophyDisplayRounds,
        OiUnlockRaiderProjectSkybucketRounds,
        OiUnlockRaiderProjectOutpostLevel,
        OiUnlockRaiderProjectHalloweenProjectRounds,
        OiUnlockRaiderProjectFlickeringFlames2Part2Rounds,
        OiUnlockRaiderProjectFlickeringFlames2Part1Rounds,
        OiUnlockRaiderProjectDeepBelowRounds,
        OiUnlockUnlockOffersTier3Level,
    ];

    /// <summary>All 9 extracted <c>DA_UIMetaData_*</c> definitions in batch 2.</summary>
    public static ImmutableArray<OnlineItemBatch2MetaDataDefinition> MetaDataEntries { get; } =
    [
        UiUnlockRaiderProjectTrophyDisplayRounds,
        UiUnlockRaiderProjectSkybucketRounds,
        UiUnlockRaiderProjectOutpostLevel,
        UiUnlockRaiderProjectHalloweenProjectRounds,
        UiUnlockRaiderProjectFlickeringFlames2Part2Rounds,
        UiUnlockRaiderProjectFlickeringFlames2Part1Rounds,
        UiUnlockRaiderProjectDeepBelowRounds,
        UiUnlockOffersTier3Level,
        UiUnlockOffersTier2Level,
    ];
}
