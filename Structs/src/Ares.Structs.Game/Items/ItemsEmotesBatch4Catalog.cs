namespace Ares.Structs.Game.Items;

public sealed record EmoteItemBatch4Entry(
    string PackageName,
    string AssetPath,
    string? EmoteTypeTag,
    int? HighestAllowedLocoMode,
    bool? AllowInCrouch,
    bool? BlockShooting,
    bool? AlwaysSubtle,
    bool? AlwaysLoud,
    double? Duration,
    string? DialogueTag,
    double? DialogueDelay,
    string? AnimTag,
    bool? IsLooping,
    bool? IsFullbody,
    string? AnimationDataPath,
    string? PersistenceDataAssetPath,
    IReadOnlyList<string> Tags,
    int DevelopmentAvailability);

public sealed record EmotePersistenceBatch4Entry(
    string PackageName,
    string AssetPath,
    string IdentifierTag,
    int AssetId);

public sealed record EmoteUiMetaDataBatch4Entry(
    string PackageName,
    string AssetPath,
    string ExportName,
    string? PersistenceDataAssetPath,
    string? TextNamespace,
    string? TextKey,
    string? IconPath,
    string OuterDecodeError);

public static class ItemsEmotesBatch4Catalog
{
    private const string UiMetaDataError = "No property chain is known for /Script/EmbarkUI.UIMetaDataAsset";

    public static EmoteItemBatch4Entry EmoteDivingBell { get; } = new(
        PackageName: "DA_Emote_DivingBell",
        AssetPath: "/Game/Pioneer/Items/Emotes/DivingBell/DA_Emote_DivingBell",
        EmoteTypeTag: null,
        HighestAllowedLocoMode: null,
        AllowInCrouch: false,
        BlockShooting: null,
        AlwaysSubtle: null,
        AlwaysLoud: null,
        Duration: 9d,
        DialogueTag: null,
        DialogueDelay: null,
        AnimTag: "Animation.Emote.Fullbody",
        IsLooping: null,
        IsFullbody: true,
        AnimationDataPath: null,
        PersistenceDataAssetPath: null,
        Tags: ["CharacterExpression.ItemType.Action.Emote", "Online.Release.1.7"],
        DevelopmentAvailability: 2);
    public static EmotePersistenceBatch4Entry PersistenceDivingBell { get; } = new(
        PackageName: "DA_Persistence_Emote_DivingBell",
        AssetPath: "/Game/Pioneer/Items/Emotes/DivingBell/DA_Persistence_Emote_DivingBell",
        IdentifierTag: "Online.Item.Emote.DivingBell",
        AssetId: -1619694199);
    public static EmoteUiMetaDataBatch4Entry UiMetaDataDivingBell { get; } = new(
        PackageName: "DA_UIMetaData_Emote_DivingBell",
        AssetPath: "/Game/Pioneer/Items/Emotes/DivingBell/DA_UIMetaData_Emote_DivingBell",
        ExportName: "UIEmoteMetaDataItem_0",
        PersistenceDataAssetPath: null,
        TextNamespace: "/Game/Pioneer/UI/Localization/ST_Emotes.ST_Emotes",
        TextKey: "ID_EMOTES_DIVINGBELL",
        IconPath: "/Game/Pioneer/Items/Emotes/DivingBell/T_UI_Icon_Emote_DivingBell.T_UI_Icon_Emote_DivingBell",
        OuterDecodeError: UiMetaDataError);
    public static EmoteItemBatch4Entry EmoteDontShoot { get; } = new(
        PackageName: "DA_Emote_DontShoot",
        AssetPath: "/Game/Pioneer/Items/Emotes/DontShoot/DA_Emote_DontShoot",
        EmoteTypeTag: null,
        HighestAllowedLocoMode: 3,
        AllowInCrouch: null,
        BlockShooting: false,
        AlwaysSubtle: null,
        AlwaysLoud: true,
        Duration: 2.866666793823242d,
        DialogueTag: "DialogueBucket.Any.EmoteDontShoot",
        DialogueDelay: 0.3d,
        AnimTag: "Animation.Emote.Upperbody.Greet",
        IsLooping: null,
        IsFullbody: null,
        AnimationDataPath: null,
        PersistenceDataAssetPath: null,
        Tags: ["CharacterExpression.ItemType.Action.Emote", "CharacterExpression.SlotEarmark.Emote.DontShoot", "Online.Release.Base"],
        DevelopmentAvailability: 2);
    public static EmotePersistenceBatch4Entry PersistenceDontShoot { get; } = new(
        PackageName: "DA_Persistence_Emote_DontShoot",
        AssetPath: "/Game/Pioneer/Items/Emotes/DontShoot/DA_Persistence_Emote_DontShoot",
        IdentifierTag: "Online.Item.Emote.DontShoot",
        AssetId: 879219255);
    public static EmoteUiMetaDataBatch4Entry UiMetaDataDontShoot { get; } = new(
        PackageName: "DA_UIMetaData_Emote_DontShoot",
        AssetPath: "/Game/Pioneer/Items/Emotes/DontShoot/DA_UIMetaData_Emote_DontShoot",
        ExportName: "UIEmoteMetaDataItem_0",
        PersistenceDataAssetPath: null,
        TextNamespace: "/Game/Pioneer/UI/Localization/ST_Emotes.ST_Emotes",
        TextKey: "ID_EMOTES_DON_T_SHOOT",
        IconPath: "/Game/Pioneer/UI/Assets/Images/Emotes/T_UI_Icon_Emote_DontShoot.T_UI_Icon_Emote_DontShoot",
        OuterDecodeError: UiMetaDataError);
    public static EmotePersistenceBatch4Entry PersistenceFingerGun { get; } = new(
        PackageName: "DA_Persistence_Emote_FingerGun",
        AssetPath: "/Game/Pioneer/Items/Emotes/FingerGun/DA_Persistence_Emote_FingerGun",
        IdentifierTag: "Online.Item.Emote.FingerGun",
        AssetId: -1668477748);
    public static EmoteItemBatch4Entry EmoteFingerGunDuel00 { get; } = new(
        PackageName: "DA_Emote_FingerGunDuel_00",
        AssetPath: "/Game/Pioneer/Items/Emotes/FingerGunDuel_00/DA_Emote_FingerGunDuel_00",
        EmoteTypeTag: null,
        HighestAllowedLocoMode: 2,
        AllowInCrouch: false,
        BlockShooting: null,
        AlwaysSubtle: true,
        AlwaysLoud: null,
        Duration: 9.7d,
        DialogueTag: "DialogueBucket.Any.Emote.FingerGunDuel_00",
        DialogueDelay: 5.3d,
        AnimTag: "Animation.Emote.Upperbody",
        IsLooping: null,
        IsFullbody: null,
        AnimationDataPath: null,
        PersistenceDataAssetPath: null,
        Tags: ["CharacterExpression.ItemType.Action.Emote", "Online.Release.Base"],
        DevelopmentAvailability: 2);
    public static EmotePersistenceBatch4Entry PersistenceFingerGunDuel00 { get; } = new(
        PackageName: "DA_Persistence_Emote_FingerGunDuel_00",
        AssetPath: "/Game/Pioneer/Items/Emotes/FingerGunDuel_00/DA_Persistence_Emote_FingerGunDuel_00",
        IdentifierTag: "Online.Item.Emote.FingerGunDuel_00",
        AssetId: 265871845);
    public static EmoteUiMetaDataBatch4Entry UiMetaDataFingerGunDuel00 { get; } = new(
        PackageName: "DA_UIMetaData_Emote_FingerGunDuel_00",
        AssetPath: "/Game/Pioneer/Items/Emotes/FingerGunDuel_00/DA_UIMetaData_Emote_FingerGunDuel_00",
        ExportName: "UIEmoteMetaDataItem_0",
        PersistenceDataAssetPath: null,
        TextNamespace: "/Game/Pioneer/UI/Localization/ST_Emotes.ST_Emotes",
        TextKey: "ID_EMOTES_FINGERGUNDUEL_00",
        IconPath: "/Game/Pioneer/Items/Emotes/FingerGunDuel_00/T_UI_Icon_Emote_FingerGunDuel_00.T_UI_Icon_Emote_FingerGunDuel_00",
        OuterDecodeError: UiMetaDataError);
    public static EmoteItemBatch4Entry EmoteFingerGunDuel01 { get; } = new(
        PackageName: "DA_Emote_FingerGunDuel_01",
        AssetPath: "/Game/Pioneer/Items/Emotes/FingerGunDuel_01/DA_Emote_FingerGunDuel_01",
        EmoteTypeTag: null,
        HighestAllowedLocoMode: 2,
        AllowInCrouch: false,
        BlockShooting: null,
        AlwaysSubtle: true,
        AlwaysLoud: null,
        Duration: 4.9d,
        DialogueTag: "DialogueBucket.Any.Emote.FingerGunDuel_01",
        DialogueDelay: 0.9d,
        AnimTag: "Animation.Emote.Upperbody",
        IsLooping: null,
        IsFullbody: null,
        AnimationDataPath: null,
        PersistenceDataAssetPath: null,
        Tags: ["CharacterExpression.ItemType.Action.Emote", "Online.Release.Base"],
        DevelopmentAvailability: 2);
    public static EmotePersistenceBatch4Entry PersistenceFingerGunDuel01 { get; } = new(
        PackageName: "DA_Persistence_Emote_FingerGunDuel_01",
        AssetPath: "/Game/Pioneer/Items/Emotes/FingerGunDuel_01/DA_Persistence_Emote_FingerGunDuel_01",
        IdentifierTag: "Online.Item.Emote.FingerGunDuel_01",
        AssetId: -580824538);
    public static EmoteUiMetaDataBatch4Entry UiMetaDataFingerGunDuel01 { get; } = new(
        PackageName: "DA_UIMetaData_Emote_FingerGunDuel_01",
        AssetPath: "/Game/Pioneer/Items/Emotes/FingerGunDuel_01/DA_UIMetaData_Emote_FingerGunDuel_01",
        ExportName: "UIEmoteMetaDataItem_0",
        PersistenceDataAssetPath: null,
        TextNamespace: "/Game/Pioneer/UI/Localization/ST_Emotes.ST_Emotes",
        TextKey: "ID_EMOTES_FINGERGUNDUEL_01",
        IconPath: "/Game/Pioneer/Items/Emotes/FingerGunDuel_01/T_UI_Icon_Emote_FingerGunDuel_01.T_UI_Icon_Emote_FingerGunDuel_01",
        OuterDecodeError: UiMetaDataError);
    public static EmotePersistenceBatch4Entry PersistenceFingerGuns { get; } = new(
        PackageName: "DA_Persistence_Emote_FingerGuns",
        AssetPath: "/Game/Pioneer/Items/Emotes/FingerGuns/DA_Persistence_Emote_FingerGuns",
        IdentifierTag: "Online.Item.Emote.FingerGuns",
        AssetId: -1987255092);
    public static EmoteItemBatch4Entry EmoteFingerGunsWave { get; } = new(
        PackageName: "DA_Emote_FingerGunsWave",
        AssetPath: "/Game/Pioneer/Items/Emotes/FingerGunsWave/DA_Emote_FingerGunsWave",
        EmoteTypeTag: null,
        HighestAllowedLocoMode: 2,
        AllowInCrouch: null,
        BlockShooting: false,
        AlwaysSubtle: true,
        AlwaysLoud: null,
        Duration: 1.9d,
        DialogueTag: "DialogueBucket.Any.Emote.FingerGunsWave",
        DialogueDelay: 0.28d,
        AnimTag: null,
        IsLooping: null,
        IsFullbody: null,
        AnimationDataPath: null,
        PersistenceDataAssetPath: null,
        Tags: ["CharacterExpression.ItemType.Action.Emote", "Online.Release.1.42"],
        DevelopmentAvailability: 2);
    public static EmotePersistenceBatch4Entry PersistenceFingerGunsWave { get; } = new(
        PackageName: "DA_Persistence_Emote_FingerGunsWave",
        AssetPath: "/Game/Pioneer/Items/Emotes/FingerGunsWave/DA_Persistence_Emote_FingerGunsWave",
        IdentifierTag: "Online.Item.Emote.FingerGunsWave",
        AssetId: -1777211369);
    public static EmoteUiMetaDataBatch4Entry UiMetaDataFingerGunsWave { get; } = new(
        PackageName: "DA_UIMetaData_Emote_FingerGunsWave",
        AssetPath: "/Game/Pioneer/Items/Emotes/FingerGunsWave/DA_UIMetaData_Emote_FingerGunsWave",
        ExportName: "UIEmoteMetaDataItem_0",
        PersistenceDataAssetPath: null,
        TextNamespace: "/Game/Pioneer/UI/Localization/ST_Emotes.ST_Emotes",
        TextKey: "ID_EMOTES_FINGERGUNSWAVE",
        IconPath: "/Game/Pioneer/Items/Emotes/FingerGunsWave/T_UI_Icon_Emote_FingerGunsWave.T_UI_Icon_Emote_FingerGunsWave",
        OuterDecodeError: UiMetaDataError);
    public static EmotePersistenceBatch4Entry PersistenceFistbumpSynced { get; } = new(
        PackageName: "DA_Persistence_Emote_Fistbump_Synced",
        AssetPath: "/Game/Pioneer/Items/Emotes/Fistbump_Synced/DA_Persistence_Emote_Fistbump_Synced",
        IdentifierTag: "Online.Item.Emote.Fistbump_Synced",
        AssetId: 993379329);
    public static EmoteItemBatch4Entry EmoteFistInAir { get; } = new(
        PackageName: "DA_Emote_FistInAir",
        AssetPath: "/Game/Pioneer/Items/Emotes/FistInAir/DA_Emote_FistInAir",
        EmoteTypeTag: null,
        HighestAllowedLocoMode: 3,
        AllowInCrouch: null,
        BlockShooting: false,
        AlwaysSubtle: null,
        AlwaysLoud: null,
        Duration: 2.4d,
        DialogueTag: "DialogueBucket.Any.Emote.FistInAir",
        DialogueDelay: 0.3d,
        AnimTag: "Animation.Emote.Upperbody.Greet",
        IsLooping: null,
        IsFullbody: null,
        AnimationDataPath: null,
        PersistenceDataAssetPath: null,
        Tags: ["CharacterExpression.ItemType.Action.Emote", "Online.Release.1.26"],
        DevelopmentAvailability: 2);
    public static EmotePersistenceBatch4Entry PersistenceFistInAir { get; } = new(
        PackageName: "DA_Persistence_Emote_FistInAir",
        AssetPath: "/Game/Pioneer/Items/Emotes/FistInAir/DA_Persistence_Emote_FistInAir",
        IdentifierTag: "Online.Item.Emote.FistInAir",
        AssetId: 1165317823);
    public static EmoteUiMetaDataBatch4Entry UiMetaDataFistInAir { get; } = new(
        PackageName: "DA_UIMetaData_Emote_FistInAir",
        AssetPath: "/Game/Pioneer/Items/Emotes/FistInAir/DA_UIMetaData_Emote_FistInAir",
        ExportName: "UIEmoteMetaDataItem_0",
        PersistenceDataAssetPath: null,
        TextNamespace: "/Game/Pioneer/UI/Localization/ST_Emotes.ST_Emotes",
        TextKey: "ID_EMOTES_FISTINAIR",
        IconPath: "/Game/Pioneer/Items/Emotes/FistInAir/T_UI_Icon_Emote_FistInAir.T_UI_Icon_Emote_FistInAir",
        OuterDecodeError: UiMetaDataError);
    public static EmoteItemBatch4Entry EmoteFistShakes00 { get; } = new(
        PackageName: "DA_Emote_FistShakes_00",
        AssetPath: "/Game/Pioneer/Items/Emotes/FistShakes_00/DA_Emote_FistShakes_00",
        EmoteTypeTag: null,
        HighestAllowedLocoMode: 2,
        AllowInCrouch: null,
        BlockShooting: null,
        AlwaysSubtle: null,
        AlwaysLoud: null,
        Duration: 3.65d,
        DialogueTag: "DialogueBucket.Any.Emote.Angry",
        DialogueDelay: 1d,
        AnimTag: "Animation.Emote.Upperbody",
        IsLooping: null,
        IsFullbody: null,
        AnimationDataPath: null,
        PersistenceDataAssetPath: null,
        Tags: ["CharacterExpression.ItemType.Action.Emote", "Online.Release.1.7"],
        DevelopmentAvailability: 2);
    public static EmotePersistenceBatch4Entry PersistenceFistShakes00 { get; } = new(
        PackageName: "DA_Persistence_Emote_FistShakes_00",
        AssetPath: "/Game/Pioneer/Items/Emotes/FistShakes_00/DA_Persistence_Emote_FistShakes_00",
        IdentifierTag: "Online.Item.Emote.FistShakes_00",
        AssetId: 951322671);
    public static EmoteUiMetaDataBatch4Entry UiMetaDataFistShakes00 { get; } = new(
        PackageName: "DA_UIMetaData_Emote_FistShakes_00",
        AssetPath: "/Game/Pioneer/Items/Emotes/FistShakes_00/DA_UIMetaData_Emote_FistShakes_00",
        ExportName: "UIEmoteMetaDataItem_0",
        PersistenceDataAssetPath: null,
        TextNamespace: "/Game/Pioneer/UI/Localization/ST_Emotes.ST_Emotes",
        TextKey: "ID_EMOTES_FISTSHAKES_00",
        IconPath: "/Game/Pioneer/Items/Emotes/FistShakes_00/T_UI_Icon_Emote_FistShakes_00.T_UI_Icon_Emote_FistShakes_00",
        OuterDecodeError: UiMetaDataError);
    public static EmoteItemBatch4Entry EmoteFlingCoin00 { get; } = new(
        PackageName: "DA_Emote_FlingCoin_00",
        AssetPath: "/Game/Pioneer/Items/Emotes/FlingCoin_00/DA_Emote_FlingCoin_00",
        EmoteTypeTag: null,
        HighestAllowedLocoMode: null,
        AllowInCrouch: false,
        BlockShooting: false,
        AlwaysSubtle: null,
        AlwaysLoud: null,
        Duration: 4.2d,
        DialogueTag: null,
        DialogueDelay: null,
        AnimTag: "Animation.Emote.Fullbody",
        IsLooping: null,
        IsFullbody: true,
        AnimationDataPath: null,
        PersistenceDataAssetPath: null,
        Tags: ["CharacterExpression.ItemType.Action.Emote", "Online.Release.1.2"],
        DevelopmentAvailability: 2);
    public static IReadOnlyList<EmoteItemBatch4Entry> EmoteEntries { get; } =
    [
        EmoteDivingBell,
        EmoteDontShoot,
        EmoteFingerGunDuel00,
        EmoteFingerGunDuel01,
        EmoteFingerGunsWave,
        EmoteFistInAir,
        EmoteFistShakes00,
        EmoteFlingCoin00,
    ];

    public static IReadOnlyList<EmotePersistenceBatch4Entry> PersistenceEntries { get; } =
    [
        PersistenceDivingBell,
        PersistenceDontShoot,
        PersistenceFingerGun,
        PersistenceFingerGunDuel00,
        PersistenceFingerGunDuel01,
        PersistenceFingerGuns,
        PersistenceFingerGunsWave,
        PersistenceFistbumpSynced,
        PersistenceFistInAir,
        PersistenceFistShakes00,
    ];

    public static IReadOnlyList<EmoteUiMetaDataBatch4Entry> UiMetaDataEntries { get; } =
    [
        UiMetaDataDivingBell,
        UiMetaDataDontShoot,
        UiMetaDataFingerGunDuel00,
        UiMetaDataFingerGunDuel01,
        UiMetaDataFingerGunsWave,
        UiMetaDataFistInAir,
        UiMetaDataFistShakes00,
    ];
}
