using System.Collections.Immutable;

namespace Ares.Structs.Game.Inventory;

/// <summary>Verified cooked properties for a <c>DA_Persistence_Unlock_*</c> asset in online items batch 14.</summary>
public sealed record OnlineItemBatch14PersistenceDefinition(
    string Name,
    string DataAssetPackage,
    string IdentifierTag,
    int AssetId);

/// <summary>Verified cooked properties for a <c>DA_OI_Unlock_*</c> asset in online items batch 14.</summary>
public sealed record OnlineItemBatch14ObjectDefinition(
    string Name,
    string DataAssetPackage,
    int DevelopmentAvailability,
    int? RequiredLevel,
    ImmutableArray<string> Tags,
    string? PersistenceDataAssetPath);

/// <summary>
/// Verified cooked properties for a nested <c>UIUnlockMetaDataItem_0</c> export inside a
/// <c>DA_UIMetaData_Unlock_*</c> package in online items batch 14. Absent or undecoded outer properties remain <c>null</c>.
/// </summary>
public sealed record OnlineItemBatch14MetaDataDefinition(
    string Name,
    string DataAssetPackage,
    string? UnlockDescriptionNamespace,
    string? UnlockDescriptionKey,
    bool? ShouldCelebrateUnlock,
    string? PersistenceDataAssetPath,
    string? OuterMetaDataProperties);

/// <summary>
/// Online item unlock definitions (batch 14, 25 packages) extracted from cooked
/// Arc Raiders 2.3.0 (UE 5.7.4, CL1438640) assets. Absent or unresolved fields remain explicitly <c>null</c>.
/// </summary>
public static class OnlineItemsBatch14Catalog
{
    /// <summary><c>DA_UIMetaData_Unlock_PracticeRange_Rounds</c>.</summary>
    public static OnlineItemBatch14MetaDataDefinition UiUnlockPracticeRangeRounds { get; } = new(
        Name: "DA_UIMetaData_Unlock_PracticeRange_Rounds",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Unlocks/PracticeRange_Rounds/DA_UIMetaData_Unlock_PracticeRange_Rounds",
        UnlockDescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_Frontend.ST_Frontend",
        UnlockDescriptionKey: "ID_FRONTEND_ROUNDS_PLAYED",
        ShouldCelebrateUnlock: null,
        PersistenceDataAssetPath: null,
        OuterMetaDataProperties: null);

    /// <summary><c>DA_Persistence_Unlock_PracticeRange_Rounds</c>.</summary>
    public static OnlineItemBatch14PersistenceDefinition PersistenceUnlockPracticeRangeRounds { get; } = new(
        Name: "DA_Persistence_Unlock_PracticeRange_Rounds",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Unlocks/PracticeRange_Rounds/DA_Persistence_Unlock_PracticeRange_Rounds",
        IdentifierTag: "Online.Item.Unlock.PracticeRange_Rounds",
        AssetId: -904901659);

    /// <summary><c>DA_OI_Unlock_PracticeRange_Rounds</c>.</summary>
    public static OnlineItemBatch14ObjectDefinition OiUnlockPracticeRangeRounds { get; } = new(
        Name: "DA_OI_Unlock_PracticeRange_Rounds",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Unlocks/PracticeRange_Rounds/DA_OI_Unlock_PracticeRange_Rounds",
        DevelopmentAvailability: 2,
        RequiredLevel: null,
        Tags: [
            "Item.Flag.Unlock",
            "Item.Flag.Persistent",
            "Online.Release.Base",
        ],
        PersistenceDataAssetPath: null);

    /// <summary><c>DA_UIMetaData_Unlock_PendolaPass_Rounds</c>.</summary>
    public static OnlineItemBatch14MetaDataDefinition UiUnlockPendolaPassRounds { get; } = new(
        Name: "DA_UIMetaData_Unlock_PendolaPass_Rounds",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Unlocks/PendolaPass_Rounds/DA_UIMetaData_Unlock_PendolaPass_Rounds",
        UnlockDescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_Frontend.ST_Frontend",
        UnlockDescriptionKey: "ID_FRONTEND_ROUNDS_PLAYED",
        ShouldCelebrateUnlock: true,
        PersistenceDataAssetPath: null,
        OuterMetaDataProperties: null);

    /// <summary><c>DA_Persistence_Unlock_PendolaPass_Rounds</c>.</summary>
    public static OnlineItemBatch14PersistenceDefinition PersistenceUnlockPendolaPassRounds { get; } = new(
        Name: "DA_Persistence_Unlock_PendolaPass_Rounds",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Unlocks/PendolaPass_Rounds/DA_Persistence_Unlock_PendolaPass_Rounds",
        IdentifierTag: "Online.Item.Unlock.PendolaPass_Rounds",
        AssetId: -821544679);

    /// <summary><c>DA_OI_Unlock_PendolaPass_Rounds</c>.</summary>
    public static OnlineItemBatch14ObjectDefinition OiUnlockPendolaPassRounds { get; } = new(
        Name: "DA_OI_Unlock_PendolaPass_Rounds",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Unlocks/PendolaPass_Rounds/DA_OI_Unlock_PendolaPass_Rounds",
        DevelopmentAvailability: 2,
        RequiredLevel: null,
        Tags: [
            "Item.Flag.Unlock",
            "Item.Flag.Persistent",
            "Online.Release.2.0",
        ],
        PersistenceDataAssetPath: null);

    /// <summary><c>DA_UIMetaData_Unlock_OutpostExpansionTier04</c>.</summary>
    public static OnlineItemBatch14MetaDataDefinition UiUnlockOutpostExpansionTier04 { get; } = new(
        Name: "DA_UIMetaData_Unlock_OutpostExpansionTier04",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Unlocks/OutpostExpansionTier04/DA_UIMetaData_Unlock_OutpostExpansionTier04",
        UnlockDescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_Outpost.ST_Outpost",
        UnlockDescriptionKey: "ID_OUTPOST_REQUIREMENT",
        ShouldCelebrateUnlock: null,
        PersistenceDataAssetPath: null,
        OuterMetaDataProperties: null);

    /// <summary><c>DA_Persistence_Unlock_OutpostExpansionTier04</c>.</summary>
    public static OnlineItemBatch14PersistenceDefinition PersistenceUnlockOutpostExpansionTier04 { get; } = new(
        Name: "DA_Persistence_Unlock_OutpostExpansionTier04",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Unlocks/OutpostExpansionTier04/DA_Persistence_Unlock_OutpostExpansionTier04",
        IdentifierTag: "Online.Item.Unlock.OutpostExpansionTier04",
        AssetId: 1497580838);

    /// <summary><c>DA_OI_Unlock_OutpostExpansionTier04</c>.</summary>
    public static OnlineItemBatch14ObjectDefinition OiUnlockOutpostExpansionTier04 { get; } = new(
        Name: "DA_OI_Unlock_OutpostExpansionTier04",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Unlocks/OutpostExpansionTier04/DA_OI_Unlock_OutpostExpansionTier04",
        DevelopmentAvailability: 2,
        RequiredLevel: null,
        Tags: [
            "Item.Flag.Unlock",
            "Item.Flag.Persistent",
            "Online.Release.2.0",
        ],
        PersistenceDataAssetPath: null);

    /// <summary><c>DA_UIMetaData_Unlock_OutpostExpansionTier03</c>.</summary>
    public static OnlineItemBatch14MetaDataDefinition UiUnlockOutpostExpansionTier03 { get; } = new(
        Name: "DA_UIMetaData_Unlock_OutpostExpansionTier03",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Unlocks/OutpostExpansionTier03/DA_UIMetaData_Unlock_OutpostExpansionTier03",
        UnlockDescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_Outpost.ST_Outpost",
        UnlockDescriptionKey: "ID_OUTPOST_REQUIREMENT",
        ShouldCelebrateUnlock: null,
        PersistenceDataAssetPath: null,
        OuterMetaDataProperties: null);

    /// <summary><c>DA_Persistence_Unlock_OutpostExpansionTier03</c>.</summary>
    public static OnlineItemBatch14PersistenceDefinition PersistenceUnlockOutpostExpansionTier03 { get; } = new(
        Name: "DA_Persistence_Unlock_OutpostExpansionTier03",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Unlocks/OutpostExpansionTier03/DA_Persistence_Unlock_OutpostExpansionTier03",
        IdentifierTag: "Online.Item.Unlock.OutpostExpansionTier03",
        AssetId: -550430026);

    /// <summary><c>DA_OI_Unlock_OutpostExpansionTier03</c>.</summary>
    public static OnlineItemBatch14ObjectDefinition OiUnlockOutpostExpansionTier03 { get; } = new(
        Name: "DA_OI_Unlock_OutpostExpansionTier03",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Unlocks/OutpostExpansionTier03/DA_OI_Unlock_OutpostExpansionTier03",
        DevelopmentAvailability: 2,
        RequiredLevel: null,
        Tags: [
            "Item.Flag.Unlock",
            "Item.Flag.Persistent",
            "Online.Release.2.0",
        ],
        PersistenceDataAssetPath: null);

    /// <summary><c>DA_UIMetaData_Unlock_OutpostExpansionTier02</c>.</summary>
    public static OnlineItemBatch14MetaDataDefinition UiUnlockOutpostExpansionTier02 { get; } = new(
        Name: "DA_UIMetaData_Unlock_OutpostExpansionTier02",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Unlocks/OutpostExpansionTier02/DA_UIMetaData_Unlock_OutpostExpansionTier02",
        UnlockDescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_Outpost.ST_Outpost",
        UnlockDescriptionKey: "ID_OUTPOST_REQUIREMENT",
        ShouldCelebrateUnlock: null,
        PersistenceDataAssetPath: null,
        OuterMetaDataProperties: null);

    /// <summary><c>DA_Persistence_Unlock_OutpostExpansionTier02</c>.</summary>
    public static OnlineItemBatch14PersistenceDefinition PersistenceUnlockOutpostExpansionTier02 { get; } = new(
        Name: "DA_Persistence_Unlock_OutpostExpansionTier02",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Unlocks/OutpostExpansionTier02/DA_Persistence_Unlock_OutpostExpansionTier02",
        IdentifierTag: "Online.Item.Unlock.OutpostExpansionTier02",
        AssetId: -1326101029);

    /// <summary><c>DA_OI_Unlock_OutpostExpansionTier02</c>.</summary>
    public static OnlineItemBatch14ObjectDefinition OiUnlockOutpostExpansionTier02 { get; } = new(
        Name: "DA_OI_Unlock_OutpostExpansionTier02",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Unlocks/OutpostExpansionTier02/DA_OI_Unlock_OutpostExpansionTier02",
        DevelopmentAvailability: 2,
        RequiredLevel: null,
        Tags: [
            "Item.Flag.Unlock",
            "Item.Flag.Persistent",
            "Online.Release.2.0",
        ],
        PersistenceDataAssetPath: null);

    /// <summary><c>DA_UIMetaData_Unlock_OutpostExpansionTier01</c>.</summary>
    public static OnlineItemBatch14MetaDataDefinition UiUnlockOutpostExpansionTier01 { get; } = new(
        Name: "DA_UIMetaData_Unlock_OutpostExpansionTier01",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Unlocks/OutpostExpansionTier01/DA_UIMetaData_Unlock_OutpostExpansionTier01",
        UnlockDescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_Outpost.ST_Outpost",
        UnlockDescriptionKey: "ID_OUTPOST_REQUIREMENT",
        ShouldCelebrateUnlock: null,
        PersistenceDataAssetPath: null,
        OuterMetaDataProperties: null);

    /// <summary><c>DA_Persistence_Unlock_OutpostExpansionTier01</c>.</summary>
    public static OnlineItemBatch14PersistenceDefinition PersistenceUnlockOutpostExpansionTier01 { get; } = new(
        Name: "DA_Persistence_Unlock_OutpostExpansionTier01",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Unlocks/OutpostExpansionTier01/DA_Persistence_Unlock_OutpostExpansionTier01",
        IdentifierTag: "Online.Item.Unlock.OutpostExpansionTier01",
        AssetId: 1733057701);

    /// <summary><c>DA_OI_Unlock_OutpostExpansionTier01</c>.</summary>
    public static OnlineItemBatch14ObjectDefinition OiUnlockOutpostExpansionTier01 { get; } = new(
        Name: "DA_OI_Unlock_OutpostExpansionTier01",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Unlocks/OutpostExpansionTier01/DA_OI_Unlock_OutpostExpansionTier01",
        DevelopmentAvailability: 2,
        RequiredLevel: null,
        Tags: [
            "Item.Flag.Unlock",
            "Item.Flag.Persistent",
            "Online.Release.2.0",
        ],
        PersistenceDataAssetPath: null);

    /// <summary><c>DA_UIMetaData_Unlock_Level7</c>.</summary>
    public static OnlineItemBatch14MetaDataDefinition UiUnlockLevel7 { get; } = new(
        Name: "DA_UIMetaData_Unlock_Level7",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Unlocks/Level7/DA_UIMetaData_Unlock_Level7",
        UnlockDescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_Frontend.ST_Frontend",
        UnlockDescriptionKey: "ID_FRONTEND_LEVELS_UNLOCKED",
        ShouldCelebrateUnlock: null,
        PersistenceDataAssetPath: null,
        OuterMetaDataProperties: null);

    /// <summary><c>DA_Persistence_Unlock_Level7</c>.</summary>
    public static OnlineItemBatch14PersistenceDefinition PersistenceUnlockLevel7 { get; } = new(
        Name: "DA_Persistence_Unlock_Level7",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Unlocks/Level7/DA_Persistence_Unlock_Level7",
        IdentifierTag: "Online.Item.Unlock.Level7",
        AssetId: -1678592007);

    /// <summary><c>DA_OI_Unlock_Level7</c>.</summary>
    public static OnlineItemBatch14ObjectDefinition OiUnlockLevel7 { get; } = new(
        Name: "DA_OI_Unlock_Level7",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Unlocks/Level7/DA_OI_Unlock_Level7",
        DevelopmentAvailability: 2,
        RequiredLevel: 7,
        Tags: [
            "Item.Flag.Unlock",
            "Item.Flag.Persistent",
            "Online.Release.Base",
        ],
        PersistenceDataAssetPath: null);

    /// <summary><c>DA_UIMetaData_Unlock_Level20</c>.</summary>
    public static OnlineItemBatch14MetaDataDefinition UiUnlockLevel20 { get; } = new(
        Name: "DA_UIMetaData_Unlock_Level20",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Unlocks/Level20/DA_UIMetaData_Unlock_Level20",
        UnlockDescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_Frontend.ST_Frontend",
        UnlockDescriptionKey: "ID_FRONTEND_LEVELS_UNLOCKED",
        ShouldCelebrateUnlock: null,
        PersistenceDataAssetPath: null,
        OuterMetaDataProperties: null);

    /// <summary><c>DA_Persistence_Unlock_Level20</c>.</summary>
    public static OnlineItemBatch14PersistenceDefinition PersistenceUnlockLevel20 { get; } = new(
        Name: "DA_Persistence_Unlock_Level20",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Unlocks/Level20/DA_Persistence_Unlock_Level20",
        IdentifierTag: "Online.Item.Unlock.Level20",
        AssetId: 1836847602);

    /// <summary><c>DA_OI_Unlock_Level20</c>.</summary>
    public static OnlineItemBatch14ObjectDefinition OiUnlockLevel20 { get; } = new(
        Name: "DA_OI_Unlock_Level20",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Unlocks/Level20/DA_OI_Unlock_Level20",
        DevelopmentAvailability: 2,
        RequiredLevel: 20,
        Tags: [
            "Item.Flag.Unlock",
            "Item.Flag.Persistent",
            "Online.Release.Base",
        ],
        PersistenceDataAssetPath: null);

    /// <summary><c>DA_UIMetaData_Unlock_Level12</c>.</summary>
    public static OnlineItemBatch14MetaDataDefinition UiUnlockLevel12 { get; } = new(
        Name: "DA_UIMetaData_Unlock_Level12",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Unlocks/Level12/DA_UIMetaData_Unlock_Level12",
        UnlockDescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_Frontend.ST_Frontend",
        UnlockDescriptionKey: "ID_FRONTEND_LEVELS_UNLOCKED",
        ShouldCelebrateUnlock: null,
        PersistenceDataAssetPath: null,
        OuterMetaDataProperties: null);

    /// <summary>All 8 extracted <c>DA_Persistence_Unlock_*</c> definitions in batch 14.</summary>
    public static ImmutableArray<OnlineItemBatch14PersistenceDefinition> PersistenceEntries { get; } =
    [
        PersistenceUnlockPracticeRangeRounds,
        PersistenceUnlockPendolaPassRounds,
        PersistenceUnlockOutpostExpansionTier04,
        PersistenceUnlockOutpostExpansionTier03,
        PersistenceUnlockOutpostExpansionTier02,
        PersistenceUnlockOutpostExpansionTier01,
        PersistenceUnlockLevel7,
        PersistenceUnlockLevel20,
    ];

    /// <summary>All 8 extracted <c>DA_OI_Unlock_*</c> definitions in batch 14.</summary>
    public static ImmutableArray<OnlineItemBatch14ObjectDefinition> ObjectEntries { get; } =
    [
        OiUnlockPracticeRangeRounds,
        OiUnlockPendolaPassRounds,
        OiUnlockOutpostExpansionTier04,
        OiUnlockOutpostExpansionTier03,
        OiUnlockOutpostExpansionTier02,
        OiUnlockOutpostExpansionTier01,
        OiUnlockLevel7,
        OiUnlockLevel20,
    ];

    /// <summary>All 9 extracted <c>DA_UIMetaData_Unlock_*</c> definitions in batch 14.</summary>
    public static ImmutableArray<OnlineItemBatch14MetaDataDefinition> MetaDataEntries { get; } =
    [
        UiUnlockPracticeRangeRounds,
        UiUnlockPendolaPassRounds,
        UiUnlockOutpostExpansionTier04,
        UiUnlockOutpostExpansionTier03,
        UiUnlockOutpostExpansionTier02,
        UiUnlockOutpostExpansionTier01,
        UiUnlockLevel7,
        UiUnlockLevel20,
        UiUnlockLevel12,
    ];
}
