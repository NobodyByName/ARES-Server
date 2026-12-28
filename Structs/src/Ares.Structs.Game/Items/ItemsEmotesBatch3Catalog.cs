namespace Ares.Structs.Game.Items;

public sealed record EmoteItemBatch3Entry(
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

public sealed record EmotePersistenceBatch3Entry(
    string PackageName,
    string AssetPath,
    string IdentifierTag,
    int AssetId);

public sealed record EmoteUiMetaDataBatch3Entry(
    string PackageName,
    string AssetPath,
    string ExportName,
    string? PersistenceDataAssetPath,
    string? TextNamespace,
    string? TextKey,
    string? IconPath,
    string OuterDecodeError);

public static class ItemsEmotesBatch3Catalog
{
    private const string UiMetaDataError = "No property chain is known for /Script/EmbarkUI.UIMetaDataAsset";

    public static EmoteUiMetaDataBatch3Entry UiMetaDataComeHereBoy00 { get; } = new(
        PackageName: "DA_UIMetaData_Emote_ComeHereBoy_00",
        AssetPath: "/Game/Pioneer/Items/Emotes/ComeHereBoy_00/DA_UIMetaData_Emote_ComeHereBoy_00",
        ExportName: "UIEmoteMetaDataItem_0",
        PersistenceDataAssetPath: null,
        TextNamespace: "/Game/Pioneer/UI/Localization/ST_Emotes.ST_Emotes",
        TextKey: "ID_EMOTES_COMEHEREBOY00",
        IconPath: "/Game/Pioneer/Items/Emotes/ComeHereBoy_00/T_UI_Icon_Emote_ComeHereBoy_00.T_UI_Icon_Emote_ComeHereBoy_00",
        OuterDecodeError: UiMetaDataError);
    public static EmoteItemBatch3Entry EmoteComeOn { get; } = new(
        PackageName: "DA_Emote_ComeOn",
        AssetPath: "/Game/Pioneer/Items/Emotes/ComeOn/DA_Emote_ComeOn",
        EmoteTypeTag: null,
        HighestAllowedLocoMode: null,
        AllowInCrouch: false,
        BlockShooting: null,
        AlwaysSubtle: null,
        AlwaysLoud: null,
        Duration: 5d,
        DialogueTag: null,
        DialogueDelay: null,
        AnimTag: "Animation.Emote.Fullbody",
        IsLooping: null,
        IsFullbody: true,
        AnimationDataPath: null,
        PersistenceDataAssetPath: null,
        Tags: ["CharacterExpression.ItemType.Action.Emote", "Online.Release.Base"],
        DevelopmentAvailability: 2);
    public static EmotePersistenceBatch3Entry PersistenceComeOn { get; } = new(
        PackageName: "DA_Persistence_Emote_ComeOn",
        AssetPath: "/Game/Pioneer/Items/Emotes/ComeOn/DA_Persistence_Emote_ComeOn",
        IdentifierTag: "Online.Item.Emote.ComeOn",
        AssetId: -2135940426);
    public static EmoteUiMetaDataBatch3Entry UiMetaDataComeOn { get; } = new(
        PackageName: "DA_UIMetaData_Emote_ComeOn",
        AssetPath: "/Game/Pioneer/Items/Emotes/ComeOn/DA_UIMetaData_Emote_ComeOn",
        ExportName: "UIEmoteMetaDataItem_0",
        PersistenceDataAssetPath: null,
        TextNamespace: "/Game/Pioneer/UI/Localization/ST_Emotes.ST_Emotes",
        TextKey: "ID_EMOTES_COMEON",
        IconPath: "/Game/Pioneer/Items/Emotes/ComeOn/T_UI_Icon_Emote_ComeOn.T_UI_Icon_Emote_ComeOn",
        OuterDecodeError: UiMetaDataError);
    public static EmoteItemBatch3Entry EmoteCompassCheck { get; } = new(
        PackageName: "DA_Emote_CompassCheck",
        AssetPath: "/Game/Pioneer/Items/Emotes/CompassCheck/DA_Emote_CompassCheck",
        EmoteTypeTag: null,
        HighestAllowedLocoMode: null,
        AllowInCrouch: false,
        BlockShooting: null,
        AlwaysSubtle: null,
        AlwaysLoud: null,
        Duration: 8.1d,
        DialogueTag: null,
        DialogueDelay: null,
        AnimTag: null,
        IsLooping: null,
        IsFullbody: true,
        AnimationDataPath: null,
        PersistenceDataAssetPath: null,
        Tags: ["CharacterExpression.ItemType.Action.Emote", "Online.Release.1.7"],
        DevelopmentAvailability: 2);
    public static EmotePersistenceBatch3Entry PersistenceCompassCheck { get; } = new(
        PackageName: "DA_Persistence_Emote_CompassCheck",
        AssetPath: "/Game/Pioneer/Items/Emotes/CompassCheck/DA_Persistence_Emote_CompassCheck",
        IdentifierTag: "Online.Item.Emote.CompassCheck",
        AssetId: 821218707);
    public static EmoteUiMetaDataBatch3Entry UiMetaDataCompassCheck { get; } = new(
        PackageName: "DA_UIMetaData_Emote_CompassCheck",
        AssetPath: "/Game/Pioneer/Items/Emotes/CompassCheck/DA_UIMetaData_Emote_CompassCheck",
        ExportName: "UIEmoteMetaDataItem_0",
        PersistenceDataAssetPath: null,
        TextNamespace: "/Game/Pioneer/UI/Localization/ST_Emotes.ST_Emotes",
        TextKey: "ID_EMOTES_CHECKCOMPASS",
        IconPath: "/Game/Pioneer/Items/Emotes/CompassCheck/T_UI_Icon_Emote_CompassCheck.T_UI_Icon_Emote_CompassCheck",
        OuterDecodeError: UiMetaDataError);
    public static EmoteItemBatch3Entry EmoteCowboy { get; } = new(
        PackageName: "DA_Emote_Cowboy",
        AssetPath: "/Game/Pioneer/Items/Emotes/Cowboy/DA_Emote_Cowboy",
        EmoteTypeTag: null,
        HighestAllowedLocoMode: null,
        AllowInCrouch: false,
        BlockShooting: null,
        AlwaysSubtle: true,
        AlwaysLoud: null,
        Duration: 5d,
        DialogueTag: "DialogueBucket.Any.Emote.Cowboy",
        DialogueDelay: 3.1d,
        AnimTag: "Animation.Emote.Fullbody",
        IsLooping: null,
        IsFullbody: true,
        AnimationDataPath: null,
        PersistenceDataAssetPath: null,
        Tags: ["CharacterExpression.ItemType.Action.Emote", "Online.Release.2.3"],
        DevelopmentAvailability: 2);
    public static EmotePersistenceBatch3Entry PersistenceCowboy { get; } = new(
        PackageName: "DA_Persistence_Emote_Cowboy",
        AssetPath: "/Game/Pioneer/Items/Emotes/Cowboy/DA_Persistence_Emote_Cowboy",
        IdentifierTag: "Online.Item.Emote.Cowboy",
        AssetId: 627116119);
    public static EmoteUiMetaDataBatch3Entry UiMetaDataCowboy { get; } = new(
        PackageName: "DA_UIMetaData_Emote_Cowboy",
        AssetPath: "/Game/Pioneer/Items/Emotes/Cowboy/DA_UIMetaData_Emote_Cowboy",
        ExportName: "UIEmoteMetaDataItem_0",
        PersistenceDataAssetPath: null,
        TextNamespace: "/Game/Pioneer/UI/Localization/ST_Emotes.ST_Emotes",
        TextKey: "ID_EMOTES_COWBOY",
        IconPath: "/Game/Pioneer/Items/Emotes/Cowboy/T_UI_Icon_Emote_Cowboy.T_UI_Icon_Emote_Cowboy",
        OuterDecodeError: UiMetaDataError);
    public static EmotePersistenceBatch3Entry PersistenceCrying00 { get; } = new(
        PackageName: "DA_Persistence_Emote_Crying_00",
        AssetPath: "/Game/Pioneer/Items/Emotes/Crying_00/DA_Persistence_Emote_Crying_00",
        IdentifierTag: "Online.Item.Emote.Crying_00",
        AssetId: 801580018);
    public static EmoteUiMetaDataBatch3Entry UiMetaDataEmoteCategory { get; } = new(
        PackageName: "DA_UIMetaData_EmoteCategory",
        AssetPath: "/Game/Pioneer/Items/Emotes/DA_UIMetaData_EmoteCategory",
        ExportName: "UIItemDisplayTagMetaDataItem_4",
        PersistenceDataAssetPath: null,
        TextNamespace: null,
        TextKey: null,
        IconPath: "/Game/Pioneer/UI/Assets/Icons/T_UI_Category_Emotes.T_UI_Category_Emotes",
        OuterDecodeError: UiMetaDataError);
    public static EmoteItemBatch3Entry EmoteDance { get; } = new(
        PackageName: "DA_Emote_Dance",
        AssetPath: "/Game/Pioneer/Items/Emotes/Dance/DA_Emote_Dance",
        EmoteTypeTag: "EmoteType.Celebrate",
        HighestAllowedLocoMode: null,
        AllowInCrouch: false,
        BlockShooting: null,
        AlwaysSubtle: null,
        AlwaysLoud: null,
        Duration: 0d,
        DialogueTag: "DialogueBucket.Any.EmoteDance",
        DialogueDelay: 0.3d,
        AnimTag: "Animation.Emote.Fullbody.Dance",
        IsLooping: true,
        IsFullbody: true,
        AnimationDataPath: null,
        PersistenceDataAssetPath: null,
        Tags: ["CharacterExpression.ItemType.Action.Emote", "Online.Release.Base"],
        DevelopmentAvailability: 2);
    public static EmotePersistenceBatch3Entry PersistenceDance { get; } = new(
        PackageName: "DA_Persistence_Emote_Dance",
        AssetPath: "/Game/Pioneer/Items/Emotes/Dance/DA_Persistence_Emote_Dance",
        IdentifierTag: "Online.Item.Emote.Dance.Dance_01",
        AssetId: 1364375749);
    public static EmoteUiMetaDataBatch3Entry UiMetaDataDance { get; } = new(
        PackageName: "DA_UIMetaData_Emote_Dance",
        AssetPath: "/Game/Pioneer/Items/Emotes/Dance/DA_UIMetaData_Emote_Dance",
        ExportName: "UIEmoteMetaDataItem_0",
        PersistenceDataAssetPath: null,
        TextNamespace: "/Game/Pioneer/UI/Localization/ST_Emotes.ST_Emotes",
        TextKey: "ID_EMOTES_DANCE",
        IconPath: "/Game/Pioneer/Items/Emotes/Dance/T_UI_Icon_Emote_Dance.T_UI_Icon_Emote_Dance",
        OuterDecodeError: UiMetaDataError);
    public static EmoteItemBatch3Entry EmoteDance01 { get; } = new(
        PackageName: "DA_Emote_Dance_01",
        AssetPath: "/Game/Pioneer/Items/Emotes/Dance_01/DA_Emote_Dance_01",
        EmoteTypeTag: "EmoteType.Celebrate",
        HighestAllowedLocoMode: null,
        AllowInCrouch: false,
        BlockShooting: null,
        AlwaysSubtle: null,
        AlwaysLoud: null,
        Duration: 0d,
        DialogueTag: "DialogueBucket.Any.EmoteDance",
        DialogueDelay: 0.3d,
        AnimTag: "Animation.Emote.Fullbody.Dance",
        IsLooping: true,
        IsFullbody: true,
        AnimationDataPath: null,
        PersistenceDataAssetPath: null,
        Tags: ["CharacterExpression.ItemType.Action.Emote", "Online.Release.Base"],
        DevelopmentAvailability: 2);
    public static EmotePersistenceBatch3Entry PersistenceDance01 { get; } = new(
        PackageName: "DA_Persistence_Emote_Dance_01",
        AssetPath: "/Game/Pioneer/Items/Emotes/Dance_01/DA_Persistence_Emote_Dance_01",
        IdentifierTag: "Online.Item.Emote.Dance_01",
        AssetId: -588820206);
    public static EmoteUiMetaDataBatch3Entry UiMetaDataDance01 { get; } = new(
        PackageName: "DA_UIMetaData_Emote_Dance_01",
        AssetPath: "/Game/Pioneer/Items/Emotes/Dance_01/DA_UIMetaData_Emote_Dance_01",
        ExportName: "UIEmoteMetaDataItem_0",
        PersistenceDataAssetPath: null,
        TextNamespace: "/Game/Pioneer/UI/Localization/ST_Emotes.ST_Emotes",
        TextKey: "ID_EMOTES_DANCE01",
        IconPath: "/Game/Pioneer/Items/Emotes/Dance_01/T_UI_Icon_Emote_Dance_01.T_UI_Icon_Emote_Dance_01",
        OuterDecodeError: UiMetaDataError);
    public static EmotePersistenceBatch3Entry PersistenceDanceSynced { get; } = new(
        PackageName: "DA_Persistence_Emote_Dance_Synced",
        AssetPath: "/Game/Pioneer/Items/Emotes/Dance_Synced/DA_Persistence_Emote_Dance_Synced",
        IdentifierTag: "Online.Item.Emote.Dance_Synced",
        AssetId: -1434216959);
    public static EmoteItemBatch3Entry EmoteDancePumped { get; } = new(
        PackageName: "DA_Emote_DancePumped",
        AssetPath: "/Game/Pioneer/Items/Emotes/DancePumped/DA_Emote_DancePumped",
        EmoteTypeTag: null,
        HighestAllowedLocoMode: null,
        AllowInCrouch: false,
        BlockShooting: null,
        AlwaysSubtle: true,
        AlwaysLoud: null,
        Duration: 10d,
        DialogueTag: "DialogueBucket.Any.Emote.DancePumped",
        DialogueDelay: 0.9d,
        AnimTag: "Animation.Emote.Fullbody.Dance",
        IsLooping: null,
        IsFullbody: true,
        AnimationDataPath: null,
        PersistenceDataAssetPath: null,
        Tags: ["CharacterExpression.ItemType.Action.Emote", "Online.Release.1.36"],
        DevelopmentAvailability: 2);
    public static EmotePersistenceBatch3Entry PersistenceDancePumped { get; } = new(
        PackageName: "DA_Persistence_Emote_DancePumped",
        AssetPath: "/Game/Pioneer/Items/Emotes/DancePumped/DA_Persistence_Emote_DancePumped",
        IdentifierTag: "Online.Item.Emote.DancePumped",
        AssetId: -1633960101);
    public static EmoteUiMetaDataBatch3Entry UiMetaDataDancePumped { get; } = new(
        PackageName: "DA_UIMetaData_Emote_DancePumped",
        AssetPath: "/Game/Pioneer/Items/Emotes/DancePumped/DA_UIMetaData_Emote_DancePumped",
        ExportName: "UIEmoteMetaDataItem_0",
        PersistenceDataAssetPath: null,
        TextNamespace: "/Game/Pioneer/UI/Localization/ST_Emotes.ST_Emotes",
        TextKey: "ID_EMOTES_DANCEPUMPED",
        IconPath: "/Game/Pioneer/Items/Emotes/DancePumped/T_UI_Icon_Emote_DancePumped.T_UI_Icon_Emote_DancePumped",
        OuterDecodeError: UiMetaDataError);
    public static EmoteItemBatch3Entry EmoteDeflated00 { get; } = new(
        PackageName: "DA_Emote_Deflated_00",
        AssetPath: "/Game/Pioneer/Items/Emotes/Deflated_00/DA_Emote_Deflated_00",
        EmoteTypeTag: null,
        HighestAllowedLocoMode: 2,
        AllowInCrouch: false,
        BlockShooting: false,
        AlwaysSubtle: null,
        AlwaysLoud: null,
        Duration: 5.1d,
        DialogueTag: "DialogueBucket.Any.Emote.Deflated",
        DialogueDelay: 0.6d,
        AnimTag: "Animation.Emote.Upperbody",
        IsLooping: null,
        IsFullbody: null,
        AnimationDataPath: null,
        PersistenceDataAssetPath: null,
        Tags: ["CharacterExpression.ItemType.Action.Emote", "Online.Release.Base"],
        DevelopmentAvailability: 2);
    public static EmotePersistenceBatch3Entry PersistenceDeflated00 { get; } = new(
        PackageName: "DA_Persistence_Emote_Deflated_00",
        AssetPath: "/Game/Pioneer/Items/Emotes/Deflated_00/DA_Persistence_Emote_Deflated_00",
        IdentifierTag: "Online.Item.Emote.Deflated_00",
        AssetId: 526307698);
    public static EmoteUiMetaDataBatch3Entry UiMetaDataDeflated00 { get; } = new(
        PackageName: "DA_UIMetaData_Emote_Deflated_00",
        AssetPath: "/Game/Pioneer/Items/Emotes/Deflated_00/DA_UIMetaData_Emote_Deflated_00",
        ExportName: "UIEmoteMetaDataItem_0",
        PersistenceDataAssetPath: null,
        TextNamespace: "/Game/Pioneer/UI/Localization/ST_Emotes.ST_Emotes",
        TextKey: "ID_EMOTES_DEFLATED_00",
        IconPath: "/Game/Pioneer/Items/Emotes/Deflated_00/T_UI_Icon_Emote_Deflated_00.T_UI_Icon_Emote_Deflated_00",
        OuterDecodeError: UiMetaDataError);
    public static IReadOnlyList<EmoteItemBatch3Entry> EmoteEntries { get; } =
    [
        EmoteComeOn,
        EmoteCompassCheck,
        EmoteCowboy,
        EmoteDance,
        EmoteDance01,
        EmoteDancePumped,
        EmoteDeflated00,
    ];

    public static IReadOnlyList<EmotePersistenceBatch3Entry> PersistenceEntries { get; } =
    [
        PersistenceComeOn,
        PersistenceCompassCheck,
        PersistenceCowboy,
        PersistenceCrying00,
        PersistenceDance,
        PersistenceDance01,
        PersistenceDanceSynced,
        PersistenceDancePumped,
        PersistenceDeflated00,
    ];

    public static IReadOnlyList<EmoteUiMetaDataBatch3Entry> UiMetaDataEntries { get; } =
    [
        UiMetaDataComeHereBoy00,
        UiMetaDataComeOn,
        UiMetaDataCompassCheck,
        UiMetaDataCowboy,
        UiMetaDataEmoteCategory,
        UiMetaDataDance,
        UiMetaDataDance01,
        UiMetaDataDancePumped,
        UiMetaDataDeflated00,
    ];
}
