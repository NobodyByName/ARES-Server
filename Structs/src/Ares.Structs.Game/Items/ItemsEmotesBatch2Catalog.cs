namespace Ares.Structs.Game.Items;

public sealed record EmoteItemBatch2Entry(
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

public sealed record EmotePersistenceBatch2Entry(
    string PackageName,
    string AssetPath,
    string IdentifierTag,
    int AssetId);

public sealed record EmoteUiMetaDataBatch2Entry(
    string PackageName,
    string AssetPath,
    string? PersistenceDataAssetPath,
    string? TextNamespace,
    string? TextKey,
    string? IconPath,
    string OuterDecodeError);

public static class ItemsEmotesBatch2Catalog
{
    private const string UiMetaDataError = "No property chain is known for /Script/EmbarkUI.UIMetaDataAsset";

    public static EmotePersistenceBatch2Entry PersistenceBow04 { get; } = new(
        PackageName: "DA_Persistence_Emote_Bow_04",
        AssetPath: "/Game/Pioneer/Items/Emotes/Bow_04/DA_Persistence_Emote_Bow_04",
        IdentifierTag: "Online.Item.Emote.Bow_04",
        AssetId: -529211046);
    public static EmoteUiMetaDataBatch2Entry UiMetaDataBow04 { get; } = new(
        PackageName: "DA_UIMetaData_Emote_Bow_04",
        AssetPath: "/Game/Pioneer/Items/Emotes/Bow_04/DA_UIMetaData_Emote_Bow_04",
        PersistenceDataAssetPath: null,
        TextNamespace: "/Game/Pioneer/UI/Localization/ST_Emotes.ST_Emotes",
        TextKey: "ID_EMOTES_BOW04",
        IconPath: "/Game/Pioneer/Items/Emotes/Bow_04/T_UI_Icon_Emote_Bow_04.T_UI_Icon_Emote_Bow_04",
        OuterDecodeError: UiMetaDataError);
    public static EmoteItemBatch2Entry EmoteCameraHeart { get; } = new(
        PackageName: "DA_Emote_Camera_Heart",
        AssetPath: "/Game/Pioneer/Items/Emotes/Camera_Heart/DA_Emote_Camera_Heart",
        EmoteTypeTag: "EmoteType.Selfie",
        HighestAllowedLocoMode: 3,
        AllowInCrouch: null,
        BlockShooting: null,
        AlwaysSubtle: null,
        AlwaysLoud: null,
        Duration: 30d,
        DialogueTag: null,
        DialogueDelay: null,
        AnimTag: "Animation.Emote.Fullbody",
        IsLooping: true,
        IsFullbody: null,
        AnimationDataPath: null,
        PersistenceDataAssetPath: null,
        Tags: ["CharacterExpression.ItemType.Action.Emote", "Online.Release.2.0"],
        DevelopmentAvailability: 2);
    public static EmotePersistenceBatch2Entry PersistenceCameraHeart { get; } = new(
        PackageName: "DA_Persistence_Emote_Camera_Heart",
        AssetPath: "/Game/Pioneer/Items/Emotes/Camera_Heart/DA_Persistence_Emote_Camera_Heart",
        IdentifierTag: "Online.Item.Emote.Camera_Heart",
        AssetId: -667372585);
    public static EmoteUiMetaDataBatch2Entry UiMetaDataCameraHeart { get; } = new(
        PackageName: "DA_UIMetaData_Emote_Camera_Heart",
        AssetPath: "/Game/Pioneer/Items/Emotes/Camera_Heart/DA_UIMetaData_Emote_Camera_Heart",
        PersistenceDataAssetPath: null,
        TextNamespace: "/Game/Pioneer/UI/Localization/ST_Emotes.ST_Emotes",
        TextKey: "ID_EMOTES_CAMERAHEART",
        IconPath: "/Game/Pioneer/Items/Emotes/Camera_Heart/T_UI_Icon_Emote_Camera_Heart.T_UI_Icon_Emote_Camera_Heart",
        OuterDecodeError: UiMetaDataError);
    public static EmoteItemBatch2Entry EmoteCameraPeace { get; } = new(
        PackageName: "DA_Emote_Camera_Peace",
        AssetPath: "/Game/Pioneer/Items/Emotes/Camera_Peace/DA_Emote_Camera_Peace",
        EmoteTypeTag: "EmoteType.Selfie",
        HighestAllowedLocoMode: 3,
        AllowInCrouch: null,
        BlockShooting: null,
        AlwaysSubtle: null,
        AlwaysLoud: null,
        Duration: 30d,
        DialogueTag: null,
        DialogueDelay: null,
        AnimTag: "Animation.Emote.Fullbody",
        IsLooping: true,
        IsFullbody: null,
        AnimationDataPath: null,
        PersistenceDataAssetPath: null,
        Tags: ["CharacterExpression.ItemType.Action.Emote", "Online.Release.2.0"],
        DevelopmentAvailability: 2);
    public static EmotePersistenceBatch2Entry PersistenceCameraPeace { get; } = new(
        PackageName: "DA_Persistence_Emote_Camera_Peace",
        AssetPath: "/Game/Pioneer/Items/Emotes/Camera_Peace/DA_Persistence_Emote_Camera_Peace",
        IdentifierTag: "Online.Item.Emote.Camera_Peace",
        AssetId: 462832797);
    public static EmoteUiMetaDataBatch2Entry UiMetaDataCameraPeace { get; } = new(
        PackageName: "DA_UIMetaData_Emote_Camera_Peace",
        AssetPath: "/Game/Pioneer/Items/Emotes/Camera_Peace/DA_UIMetaData_Emote_Camera_Peace",
        PersistenceDataAssetPath: null,
        TextNamespace: "/Game/Pioneer/UI/Localization/ST_Emotes.ST_Emotes",
        TextKey: "ID_EMOTES_CAMERAPEACE",
        IconPath: "/Game/Pioneer/Items/Emotes/Camera_Peace/T_UI_Icon_Emote_Camera_Peace.T_UI_Icon_Emote_Camera_Peace",
        OuterDecodeError: UiMetaDataError);
    public static EmoteItemBatch2Entry EmoteCameraWave { get; } = new(
        PackageName: "DA_Emote_Camera_Wave",
        AssetPath: "/Game/Pioneer/Items/Emotes/Camera_Wave/DA_Emote_Camera_Wave",
        EmoteTypeTag: "EmoteType.Selfie",
        HighestAllowedLocoMode: 3,
        AllowInCrouch: null,
        BlockShooting: null,
        AlwaysSubtle: null,
        AlwaysLoud: null,
        Duration: 30d,
        DialogueTag: null,
        DialogueDelay: null,
        AnimTag: "Animation.Emote.Fullbody",
        IsLooping: true,
        IsFullbody: null,
        AnimationDataPath: null,
        PersistenceDataAssetPath: null,
        Tags: ["CharacterExpression.ItemType.Action.Emote", "Online.Release.2.0"],
        DevelopmentAvailability: 2);
    public static EmotePersistenceBatch2Entry PersistenceCameraWave { get; } = new(
        PackageName: "DA_Persistence_Emote_Camera_Wave",
        AssetPath: "/Game/Pioneer/Items/Emotes/Camera_Wave/DA_Persistence_Emote_Camera_Wave",
        IdentifierTag: "Online.Item.Emote.Camera_Wave",
        AssetId: 14903744);
    public static EmoteUiMetaDataBatch2Entry UiMetaDataCameraWave { get; } = new(
        PackageName: "DA_UIMetaData_Emote_Camera_Wave",
        AssetPath: "/Game/Pioneer/Items/Emotes/Camera_Wave/DA_UIMetaData_Emote_Camera_Wave",
        PersistenceDataAssetPath: null,
        TextNamespace: "/Game/Pioneer/UI/Localization/ST_Emotes.ST_Emotes",
        TextKey: "ID_EMOTES_CAMERAWAVE",
        IconPath: "/Game/Pioneer/Items/Emotes/Camera_Wave/T_UI_Icon_Emote_Camera_Wave.T_UI_Icon_Emote_Camera_Wave",
        OuterDecodeError: UiMetaDataError);
    public static EmoteItemBatch2Entry EmoteCantHearYou00 { get; } = new(
        PackageName: "DA_Emote_CantHearYou_00",
        AssetPath: "/Game/Pioneer/Items/Emotes/CantHearYou_00/DA_Emote_CantHearYou_00",
        EmoteTypeTag: null,
        HighestAllowedLocoMode: 3,
        AllowInCrouch: null,
        BlockShooting: false,
        AlwaysSubtle: true,
        AlwaysLoud: null,
        Duration: 3.8d,
        DialogueTag: "DialogueBucket.Any.Emote.CantHearYou",
        DialogueDelay: 0.3d,
        AnimTag: "Animation.Emote.Upperbody",
        IsLooping: null,
        IsFullbody: null,
        AnimationDataPath: null,
        PersistenceDataAssetPath: null,
        Tags: ["CharacterExpression.ItemType.Action.Emote", "Online.Release.Base"],
        DevelopmentAvailability: 2);
    public static EmotePersistenceBatch2Entry PersistenceCantHearYou00 { get; } = new(
        PackageName: "DA_Persistence_Emote_CantHearYou_00",
        AssetPath: "/Game/Pioneer/Items/Emotes/CantHearYou_00/DA_Persistence_Emote_CantHearYou_00",
        IdentifierTag: "Online.Item.Emote.CantHearYou_00",
        AssetId: 2094385158);
    public static EmoteUiMetaDataBatch2Entry UiMetaDataCantHearYou00 { get; } = new(
        PackageName: "DA_UIMetaData_Emote_CantHearYou_00",
        AssetPath: "/Game/Pioneer/Items/Emotes/CantHearYou_00/DA_UIMetaData_Emote_CantHearYou_00",
        PersistenceDataAssetPath: null,
        TextNamespace: "/Game/Pioneer/UI/Localization/ST_Emotes.ST_Emotes",
        TextKey: "ID_EMOTES_CANTHEARYOU_00",
        IconPath: "/Game/Pioneer/Items/Emotes/CantHearYou_00/T_UI_Icon_Emote_CantHearYou_00.T_UI_Icon_Emote_CantHearYou_00",
        OuterDecodeError: UiMetaDataError);
    public static EmoteItemBatch2Entry EmoteCheer00 { get; } = new(
        PackageName: "DA_Emote_Cheer_00",
        AssetPath: "/Game/Pioneer/Items/Emotes/Cheer_00/DA_Emote_Cheer_00",
        EmoteTypeTag: null,
        HighestAllowedLocoMode: 3,
        AllowInCrouch: null,
        BlockShooting: false,
        AlwaysSubtle: null,
        AlwaysLoud: null,
        Duration: 1.8d,
        DialogueTag: "DialogueBucket.Any.Emote.Cheer",
        DialogueDelay: 0.6d,
        AnimTag: "Animation.Emote.Upperbody",
        IsLooping: null,
        IsFullbody: null,
        AnimationDataPath: null,
        PersistenceDataAssetPath: null,
        Tags: ["CharacterExpression.ItemType.Action.Emote", "Online.Release.Base"],
        DevelopmentAvailability: 2);
    public static EmotePersistenceBatch2Entry PersistenceCheer00 { get; } = new(
        PackageName: "DA_Persistence_Emote_Cheer_00",
        AssetPath: "/Game/Pioneer/Items/Emotes/Cheer_00/DA_Persistence_Emote_Cheer_00",
        IdentifierTag: "Online.Item.Emote.Cheer_00",
        AssetId: -1946944212);
    public static EmoteUiMetaDataBatch2Entry UiMetaDataCheer00 { get; } = new(
        PackageName: "DA_UIMetaData_Emote_Cheer_00",
        AssetPath: "/Game/Pioneer/Items/Emotes/Cheer_00/DA_UIMetaData_Emote_Cheer_00",
        PersistenceDataAssetPath: null,
        TextNamespace: "/Game/Pioneer/UI/Localization/ST_Emotes.ST_Emotes",
        TextKey: "ID_EMOTES_CHEER00",
        IconPath: "/Game/Pioneer/Items/Emotes/Cheer_00/T_UI_Icon_Emote_Cheer_00.T_UI_Icon_Emote_Cheer_00",
        OuterDecodeError: UiMetaDataError);
    public static EmoteItemBatch2Entry EmoteChickenTaunt { get; } = new(
        PackageName: "DA_Emote_ChickenTaunt",
        AssetPath: "/Game/Pioneer/Items/Emotes/ChickenTaunt/DA_Emote_ChickenTaunt",
        EmoteTypeTag: null,
        HighestAllowedLocoMode: null,
        AllowInCrouch: false,
        BlockShooting: null,
        AlwaysSubtle: null,
        AlwaysLoud: true,
        Duration: 6.55d,
        DialogueTag: "DialogueBucket.Any.Emote.ChickenTaunt",
        DialogueDelay: 1d,
        AnimTag: "Animation.Emote.Fullbody",
        IsLooping: null,
        IsFullbody: true,
        AnimationDataPath: null,
        PersistenceDataAssetPath: null,
        Tags: ["CharacterExpression.ItemType.Action.Emote", "Online.Release.2.9"],
        DevelopmentAvailability: 2);
    public static EmotePersistenceBatch2Entry PersistenceChickenTaunt { get; } = new(
        PackageName: "DA_Persistence_Emote_ChickenTaunt",
        AssetPath: "/Game/Pioneer/Items/Emotes/ChickenTaunt/DA_Persistence_Emote_ChickenTaunt",
        IdentifierTag: "Online.Item.Emote.ChickenTaunt",
        AssetId: -1452759219);
    public static EmoteUiMetaDataBatch2Entry UiMetaDataChickenTaunt { get; } = new(
        PackageName: "DA_UIMetaData_Emote_ChickenTaunt",
        AssetPath: "/Game/Pioneer/Items/Emotes/ChickenTaunt/DA_UIMetaData_Emote_ChickenTaunt",
        PersistenceDataAssetPath: null,
        TextNamespace: "/Game/Pioneer/UI/Localization/ST_Emotes.ST_Emotes",
        TextKey: "ID_EMOTES_CHICKENTAUNT",
        IconPath: "/Game/Pioneer/Items/Emotes/ChickenTaunt/T_UI_Icon_Emote_ChickenTaunt.T_UI_Icon_Emote_ChickenTaunt",
        OuterDecodeError: UiMetaDataError);
    public static EmoteItemBatch2Entry EmoteClapPrayer { get; } = new(
        PackageName: "DA_Emote_ClapPrayer",
        AssetPath: "/Game/Pioneer/Items/Emotes/ClapPrayer/DA_Emote_ClapPrayer",
        EmoteTypeTag: null,
        HighestAllowedLocoMode: null,
        AllowInCrouch: false,
        BlockShooting: null,
        AlwaysSubtle: null,
        AlwaysLoud: null,
        Duration: 8.8d,
        DialogueTag: null,
        DialogueDelay: null,
        AnimTag: "Animation.Emote.Fullbody",
        IsLooping: null,
        IsFullbody: true,
        AnimationDataPath: null,
        PersistenceDataAssetPath: null,
        Tags: ["CharacterExpression.ItemType.Action.Emote", "Online.Release.1.26"],
        DevelopmentAvailability: 2);
    public static EmotePersistenceBatch2Entry PersistenceClapPrayer { get; } = new(
        PackageName: "DA_Persistence_Emote_ClapPrayer",
        AssetPath: "/Game/Pioneer/Items/Emotes/ClapPrayer/DA_Persistence_Emote_ClapPrayer",
        IdentifierTag: "Online.Item.Emote.ClapPrayer",
        AssetId: -1896442731);
    public static EmoteUiMetaDataBatch2Entry UiMetaDataClapPrayer { get; } = new(
        PackageName: "DA_UIMetaData_Emote_ClapPrayer",
        AssetPath: "/Game/Pioneer/Items/Emotes/ClapPrayer/DA_UIMetaData_Emote_ClapPrayer",
        PersistenceDataAssetPath: null,
        TextNamespace: "/Game/Pioneer/UI/Localization/ST_Emotes.ST_Emotes",
        TextKey: "ID_EMOTES_CLAPPRAYER",
        IconPath: "/Game/Pioneer/Items/Emotes/ClapPrayer/T_UI_Icon_Emote_ClapPrayer.T_UI_Icon_Emote_ClapPrayer",
        OuterDecodeError: UiMetaDataError);
    public static EmoteItemBatch2Entry EmoteComeHereBoy00 { get; } = new(
        PackageName: "DA_Emote_ComeHereBoy_00",
        AssetPath: "/Game/Pioneer/Items/Emotes/ComeHereBoy_00/DA_Emote_ComeHereBoy_00",
        EmoteTypeTag: null,
        HighestAllowedLocoMode: null,
        AllowInCrouch: false,
        BlockShooting: null,
        AlwaysSubtle: null,
        AlwaysLoud: null,
        Duration: 4d,
        DialogueTag: "DialogueBucket.Any.Emote.ComeHereBoy",
        DialogueDelay: 0.6d,
        AnimTag: "Animation.Emote.Fullbody",
        IsLooping: null,
        IsFullbody: true,
        AnimationDataPath: null,
        PersistenceDataAssetPath: null,
        Tags: ["CharacterExpression.ItemType.Action.Emote", "Online.Release.1.2"],
        DevelopmentAvailability: 2);
    public static EmotePersistenceBatch2Entry PersistenceComeHereBoy00 { get; } = new(
        PackageName: "DA_Persistence_Emote_ComeHereBoy_00",
        AssetPath: "/Game/Pioneer/Items/Emotes/ComeHereBoy_00/DA_Persistence_Emote_ComeHereBoy_00",
        IdentifierTag: "Online.Item.Emote.ComeHereBoy_00",
        AssetId: -1440156128);
    public static IReadOnlyList<EmoteItemBatch2Entry> EmoteEntries { get; } =
    [
        EmoteCameraHeart,
        EmoteCameraPeace,
        EmoteCameraWave,
        EmoteCantHearYou00,
        EmoteCheer00,
        EmoteChickenTaunt,
        EmoteClapPrayer,
        EmoteComeHereBoy00,
    ];

    public static IReadOnlyList<EmotePersistenceBatch2Entry> PersistenceEntries { get; } =
    [
        PersistenceBow04,
        PersistenceCameraHeart,
        PersistenceCameraPeace,
        PersistenceCameraWave,
        PersistenceCantHearYou00,
        PersistenceCheer00,
        PersistenceChickenTaunt,
        PersistenceClapPrayer,
        PersistenceComeHereBoy00,
    ];

    public static IReadOnlyList<EmoteUiMetaDataBatch2Entry> UiMetaDataEntries { get; } =
    [
        UiMetaDataBow04,
        UiMetaDataCameraHeart,
        UiMetaDataCameraPeace,
        UiMetaDataCameraWave,
        UiMetaDataCantHearYou00,
        UiMetaDataCheer00,
        UiMetaDataChickenTaunt,
        UiMetaDataClapPrayer,
    ];
}
