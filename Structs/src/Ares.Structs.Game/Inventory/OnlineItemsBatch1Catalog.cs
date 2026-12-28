namespace Ares.Structs.Game.Inventory;

public sealed record OnlineItemBatch1Entry(
    string PackageName,
    string AssetPath,
    string? PersistenceDataAsset,
    IReadOnlyList<string> Tags,
    int DevelopmentAvailability,
    int? MaxStackCount);

public sealed record OnlineItemPersistenceBatch1Entry(
    string PackageName,
    string AssetPath,
    string IdentifierTag,
    int AssetId);

public static class OnlineItemsBatch1Catalog
{
    public static OnlineItemBatch1Entry BattlePassBackAlleyMarket { get; } = new(
        PackageName: "DA_OI_BattlePass_BackAlleyMarket",
        AssetPath: "/Game/Pioneer/Online/Items/Battlepass/DA_OI_BattlePass_BackAlleyMarket",
        PersistenceDataAsset: null,
        Tags: ["Item.Flag.Unique", "Online.Item.Battlepass.BackAlleyMarket", "Online.Release.Base"],
        DevelopmentAvailability: 2,
        MaxStackCount: null);

    public static OnlineItemBatch1Entry BattlePassDefault { get; } = new(
        PackageName: "DA_OI_BattlePass_Default",
        AssetPath: "/Game/Pioneer/Online/Items/Battlepass/DA_OI_BattlePass_Default",
        PersistenceDataAsset: null,
        Tags: ["Item.Flag.Unique", "Online.Item.BattlePass", "Online.Release.Base"],
        DevelopmentAvailability: 2,
        MaxStackCount: null);

    public static OnlineItemBatch1Entry BattlePassGoalie { get; } = new(
        PackageName: "DA_OI_BattlePass_Goalie",
        AssetPath: "/Game/Pioneer/Online/Items/Battlepass/DA_OI_BattlePass_Goalie",
        PersistenceDataAsset: null,
        Tags: ["Item.Flag.Unique", "Online.Item.Battlepass.Goalie", "Online.Release.1.7"],
        DevelopmentAvailability: 2,
        MaxStackCount: null);

    public static OnlineItemBatch1Entry BattlePassHairstyles { get; } = new(
        PackageName: "DA_OI_BattlePass_Hairstyles",
        AssetPath: "/Game/Pioneer/Online/Items/Battlepass/DA_OI_BattlePass_Hairstyles",
        PersistenceDataAsset: null,
        Tags: ["Item.Flag.Unique", "Online.Release.Base", "Online.Item.Battlepass.Hairstyles"],
        DevelopmentAvailability: 2,
        MaxStackCount: null);

    public static OnlineItemBatch1Entry BattlePassLemans { get; } = new(
        PackageName: "DA_OI_BattlePass_Lemans",
        AssetPath: "/Game/Pioneer/Online/Items/Battlepass/DA_OI_BattlePass_Lemans",
        PersistenceDataAsset: null,
        Tags: ["Item.Flag.Unique", "Online.Item.Battlepass.Lemans", "Online.Release.Base"],
        DevelopmentAvailability: 2,
        MaxStackCount: null);

    public static OnlineItemBatch1Entry BattlePassSecludedCourtyard { get; } = new(
        PackageName: "DA_OI_BattlePass_SecludedCourtyard",
        AssetPath: "/Game/Pioneer/Online/Items/Battlepass/DA_OI_BattlePass_SecludedCourtyard",
        PersistenceDataAsset: null,
        Tags: ["Item.Flag.Unique", "Online.Item.Battlepass.SecludedCourtyard", "Online.Release.Base"],
        DevelopmentAvailability: 2,
        MaxStackCount: null);

    public static OnlineItemBatch1Entry BattlePassShutteredStorefront { get; } = new(
        PackageName: "DA_OI_BattlePass_ShutteredStorefront",
        AssetPath: "/Game/Pioneer/Online/Items/Battlepass/DA_OI_BattlePass_ShutteredStorefront",
        PersistenceDataAsset: null,
        Tags: ["Item.Flag.Unique", "Online.Item.Battlepass.ShutteredStorefront", "Online.Release.Base"],
        DevelopmentAvailability: 2,
        MaxStackCount: null);

    public static OnlineItemBatch1Entry BattlePassSurgeon { get; } = new(
        PackageName: "DA_OI_BattlePass_Surgeon",
        AssetPath: "/Game/Pioneer/Online/Items/Battlepass/DA_OI_BattlePass_Surgeon",
        PersistenceDataAsset: null,
        Tags: ["Item.Flag.Unique", "Online.Item.Battlepass.Surgeon", "Online.Release.1.17"],
        DevelopmentAvailability: 2,
        MaxStackCount: null);

    public static OnlineItemBatch1Entry BattlePassWelder { get; } = new(
        PackageName: "DA_OI_BattlePass_Welder",
        AssetPath: "/Game/Pioneer/Online/Items/Battlepass/DA_OI_BattlePass_Welder",
        PersistenceDataAsset: null,
        Tags: ["Item.Flag.Unique", "Online.Release.Base", "Online.Item.Battlepass.Welder"],
        DevelopmentAvailability: 2,
        MaxStackCount: null);

    public static OnlineItemBatch1Entry BattlePassFlickeringFlamesFree { get; } = new(
        PackageName: "DA_OI_BattlePass_FlickeringFlames_Free",
        AssetPath: "/Game/Pioneer/Online/Items/Battlepass/FlickeringFlamesBattlePass/DA_OI_BattlePass_FlickeringFlames_Free",
        PersistenceDataAsset: null,
        Tags: ["Item.Flag.Unique", "Online.Item.Battlepass", "Online.Release.2.9"],
        DevelopmentAvailability: 2,
        MaxStackCount: null);

    public static OnlineItemBatch1Entry BattlePassFlickeringFlamesPremium { get; } = new(
        PackageName: "DA_OI_BattlePass_FlickeringFlames_Premium",
        AssetPath: "/Game/Pioneer/Online/Items/Battlepass/FlickeringFlamesBattlePass/DA_OI_BattlePass_FlickeringFlames_Premium",
        PersistenceDataAsset: null,
        Tags: ["Item.Flag.Unique", "Online.Item.Battlepass", "Online.Release.2.9"],
        DevelopmentAvailability: 2,
        MaxStackCount: null);

    public static OnlineItemBatch1Entry BattlePassFrozenTrailFree { get; } = new(
        PackageName: "DA_OI_BattlePass_FrozenTrail_Free",
        AssetPath: "/Game/Pioneer/Online/Items/Battlepass/FrozenTrailBattlePass/DA_OI_BattlePass_FrozenTrail_Free",
        PersistenceDataAsset: null,
        Tags: ["Item.Flag.Unique", "Online.Item.BattlePass", "Online.Release.2.0"],
        DevelopmentAvailability: 2,
        MaxStackCount: null);

    public static OnlineItemBatch1Entry BattlePassFrozenTrailPremium { get; } = new(
        PackageName: "DA_OI_BattlePass_FrozenTrail_Premium",
        AssetPath: "/Game/Pioneer/Online/Items/Battlepass/FrozenTrailBattlePass/DA_OI_BattlePass_FrozenTrail_Premium",
        PersistenceDataAsset: null,
        Tags: ["Item.Flag.Unique", "Online.Item.BattlePass", "Online.Release.2.0"],
        DevelopmentAvailability: 2,
        MaxStackCount: 2);

    public static OnlineItemPersistenceBatch1Entry PersistenceBackAlleyMarket02 { get; } = new(
        PackageName: "DA_Persistence_BattlePass_BackAlleyMarket_02",
        AssetPath: "/Game/Pioneer/Online/Items/Battlepass/DA_Persistence_BattlePass_BackAlleyMarket_02",
        IdentifierTag: "Online.Item.Battlepass.BackAlleyMarket",
        AssetId: 1959680150);

    public static OnlineItemPersistenceBatch1Entry PersistenceDefault { get; } = new(
        PackageName: "DA_Persistence_BattlePass_Default",
        AssetPath: "/Game/Pioneer/Online/Items/Battlepass/DA_Persistence_BattlePass_Default",
        IdentifierTag: "Online.Item.BattlePass.Default",
        AssetId: -706981308);

    public static OnlineItemPersistenceBatch1Entry PersistenceGoalie { get; } = new(
        PackageName: "DA_Persistence_BattlePass_Goalie",
        AssetPath: "/Game/Pioneer/Online/Items/Battlepass/DA_Persistence_BattlePass_Goalie",
        IdentifierTag: "Online.Item.Battlepass.Goalie",
        AssetId: 303537034);

    public static OnlineItemPersistenceBatch1Entry PersistenceHairstyles { get; } = new(
        PackageName: "DA_Persistence_BattlePass_Hairstyles",
        AssetPath: "/Game/Pioneer/Online/Items/Battlepass/DA_Persistence_BattlePass_Hairstyles",
        IdentifierTag: "Online.Item.Battlepass.Hairstyles",
        AssetId: 473944134);

    public static OnlineItemPersistenceBatch1Entry PersistenceLemans { get; } = new(
        PackageName: "DA_Persistence_BattlePass_Lemans",
        AssetPath: "/Game/Pioneer/Online/Items/Battlepass/DA_Persistence_BattlePass_Lemans",
        IdentifierTag: "Online.Item.Battlepass.Lemans",
        AssetId: -1239233428);

    public static OnlineItemPersistenceBatch1Entry PersistenceSecludedCourtyard03 { get; } = new(
        PackageName: "DA_Persistence_BattlePass_SecludedCourtyard_03",
        AssetPath: "/Game/Pioneer/Online/Items/Battlepass/DA_Persistence_BattlePass_SecludedCourtyard_03",
        IdentifierTag: "Online.Item.Battlepass.SecludedCourtyard",
        AssetId: 1038513741);

    public static OnlineItemPersistenceBatch1Entry PersistenceShutteredStorefront01 { get; } = new(
        PackageName: "DA_Persistence_BattlePass_ShutteredStorefront_01",
        AssetPath: "/Game/Pioneer/Online/Items/Battlepass/DA_Persistence_BattlePass_ShutteredStorefront_01",
        IdentifierTag: "Online.Item.Battlepass.ShutteredStorefront",
        AssetId: -2063286985);

    public static OnlineItemPersistenceBatch1Entry PersistenceSurgeon { get; } = new(
        PackageName: "DA_Persistence_BattlePass_Surgeon",
        AssetPath: "/Game/Pioneer/Online/Items/Battlepass/DA_Persistence_BattlePass_Surgeon",
        IdentifierTag: "Online.Item.Battlepass.Surgeon",
        AssetId: -1757354355);

    public static OnlineItemPersistenceBatch1Entry PersistenceWelder { get; } = new(
        PackageName: "DA_Persistence_BattlePass_Welder",
        AssetPath: "/Game/Pioneer/Online/Items/Battlepass/DA_Persistence_BattlePass_Welder",
        IdentifierTag: "Online.Item.Battlepass.Welder",
        AssetId: -1732392412);

    public static OnlineItemPersistenceBatch1Entry PersistenceFlickeringFlamesFree { get; } = new(
        PackageName: "DA_Persistence_BattlePass_FlickeringFlames_Free",
        AssetPath: "/Game/Pioneer/Online/Items/Battlepass/FlickeringFlamesBattlePass/DA_Persistence_BattlePass_FlickeringFlames_Free",
        IdentifierTag: "Online.Item.Battlepass.FlickeringFlames.Free",
        AssetId: -1695587970);

    public static OnlineItemPersistenceBatch1Entry PersistenceFlickeringFlamesPremium { get; } = new(
        PackageName: "DA_Persistence_BattlePass_FlickeringFlames_Premium",
        AssetPath: "/Game/Pioneer/Online/Items/Battlepass/FlickeringFlamesBattlePass/DA_Persistence_BattlePass_FlickeringFlames_Premium",
        IdentifierTag: "Online.Item.Battlepass.FlickeringFlames.Premium",
        AssetId: 1861480903);

    public static OnlineItemPersistenceBatch1Entry PersistenceFrozenTrailFree1 { get; } = new(
        PackageName: "DA_Persistence_BattlePass_FrozenTrail_Free1",
        AssetPath: "/Game/Pioneer/Online/Items/Battlepass/FrozenTrailBattlePass/DA_Persistence_BattlePass_FrozenTrail_Free1",
        IdentifierTag: "Online.Item.Battlepass.FrozenTrail.Free",
        AssetId: 369131630);

    public static IReadOnlyList<OnlineItemBatch1Entry> Items { get; } =
    [
        BattlePassBackAlleyMarket,
        BattlePassDefault,
        BattlePassGoalie,
        BattlePassHairstyles,
        BattlePassLemans,
        BattlePassSecludedCourtyard,
        BattlePassShutteredStorefront,
        BattlePassSurgeon,
        BattlePassWelder,
        BattlePassFlickeringFlamesFree,
        BattlePassFlickeringFlamesPremium,
        BattlePassFrozenTrailFree,
        BattlePassFrozenTrailPremium,
    ];

    public static IReadOnlyList<OnlineItemPersistenceBatch1Entry> PersistenceEntries { get; } =
    [
        PersistenceBackAlleyMarket02,
        PersistenceDefault,
        PersistenceGoalie,
        PersistenceHairstyles,
        PersistenceLemans,
        PersistenceSecludedCourtyard03,
        PersistenceShutteredStorefront01,
        PersistenceSurgeon,
        PersistenceWelder,
        PersistenceFlickeringFlamesFree,
        PersistenceFlickeringFlamesPremium,
        PersistenceFrozenTrailFree1,
    ];
}
