namespace Ares.Structs.Game.Items;

public sealed record EmoteItemBatch6Entry(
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

public sealed record EmotePersistenceBatch6Entry(
    string PackageName,
    string AssetPath,
    string IdentifierTag,
    int AssetId);

public sealed record EmoteUiMetaDataBatch6Entry(
    string PackageName,
    string AssetPath,
    string ExportName,
    string? PersistenceDataAssetPath,
    string? TextNamespace,
    string? TextKey,
    string? IconPath,
    string OuterDecodeError);

public static class ItemsEmotesBatch6Catalog
{
    private const string UiMetaDataError = "No property chain is known for /Script/EmbarkUI.UIMetaDataAsset";

    public static EmoteUiMetaDataBatch6Entry UiMetaDataISeeYou { get; } = new(
        PackageName: "DA_UIMetaData_Emote_ISeeYou",
        AssetPath: "/Game/Pioneer/Items/Emotes/ISeeYou/DA_UIMetaData_Emote_ISeeYou",
        ExportName: "UIEmoteMetaDataItem_0",
        PersistenceDataAssetPath: null,
        TextNamespace: "/Game/Pioneer/UI/Localization/ST_Emotes.ST_Emotes",
        TextKey: "ID_EMOTES_ISEEYOU",
        IconPath: "/Game/Pioneer/Items/Emotes/ISeeYou/T_UI_Icon_Emote_ISeeYou.T_UI_Icon_Emote_ISeeYou",
        OuterDecodeError: UiMetaDataError);
    public static EmotePersistenceBatch6Entry PersistenceItWasntMe { get; } = new(
        PackageName: "DA_Persistence_Emote_ItWasntMe",
        AssetPath: "/Game/Pioneer/Items/Emotes/ItWasntMe/DA_Persistence_Emote_ItWasntMe",
        IdentifierTag: "Online.Item.Emote.ItWasntMe",
        AssetId: -228187984);
    public static EmoteItemBatch6Entry EmoteJustStop { get; } = new(
        PackageName: "DA_Emote_JustStop",
        AssetPath: "/Game/Pioneer/Items/Emotes/JustStop/DA_Emote_JustStop",
        EmoteTypeTag: null,
        HighestAllowedLocoMode: 3,
        AllowInCrouch: null,
        BlockShooting: false,
        AlwaysSubtle: true,
        AlwaysLoud: null,
        Duration: 5.5999999999999996d,
        DialogueTag: "DialogueBucket.Any.Emote.JustStop",
        DialogueDelay: 0.20000000000000001d,
        AnimTag: null,
        IsLooping: null,
        IsFullbody: null,
        AnimationDataPath: null,
        PersistenceDataAssetPath: null,
        Tags: ["CharacterExpression.ItemType.Action.Emote", "Online.Release.1.7"],
        DevelopmentAvailability: 2);
    public static EmotePersistenceBatch6Entry PersistenceJustStop { get; } = new(
        PackageName: "DA_Persistence_Emote_JustStop",
        AssetPath: "/Game/Pioneer/Items/Emotes/JustStop/DA_Persistence_Emote_JustStop",
        IdentifierTag: "Online.Item.Emote.JustStop",
        AssetId: 922282065);
    public static EmoteUiMetaDataBatch6Entry UiMetaDataJustStop { get; } = new(
        PackageName: "DA_UIMetaData_Emote_JustStop",
        AssetPath: "/Game/Pioneer/Items/Emotes/JustStop/DA_UIMetaData_Emote_JustStop",
        ExportName: "UIEmoteMetaDataItem_0",
        PersistenceDataAssetPath: null,
        TextNamespace: "/Game/Pioneer/UI/Localization/ST_Emotes.ST_Emotes",
        TextKey: "ID_EMOTES_JUSTSTOP",
        IconPath: "/Game/Pioneer/Items/Emotes/JustStop/T_UI_Icon_Emote_JustStop.T_UI_Icon_Emote_JustStop",
        OuterDecodeError: UiMetaDataError);
    public static EmotePersistenceBatch6Entry PersistenceKiss { get; } = new(
        PackageName: "DA_Persistence_Emote_Kiss",
        AssetPath: "/Game/Pioneer/Items/Emotes/Kiss/DA_Persistence_Emote_Kiss",
        IdentifierTag: "Online.Item.Emote.Kiss",
        AssetId: 2087101984);
    public static EmotePersistenceBatch6Entry PersistenceLaugh { get; } = new(
        PackageName: "DA_Persistence_Emote_Laugh",
        AssetPath: "/Game/Pioneer/Items/Emotes/Laugh/DA_Persistence_Emote_Laugh",
        IdentifierTag: "Online.Item.Emote.Laugh",
        AssetId: -1457991749);
    public static EmoteItemBatch6Entry EmoteLocomotive { get; } = new(
        PackageName: "DA_Emote_Locomotive",
        AssetPath: "/Game/Pioneer/Items/Emotes/Locomotive/DA_Emote_Locomotive",
        EmoteTypeTag: null,
        HighestAllowedLocoMode: 3,
        AllowInCrouch: null,
        BlockShooting: null,
        AlwaysSubtle: true,
        AlwaysLoud: null,
        Duration: 6.7000000000000002d,
        DialogueTag: "DialogueBucket.Any.Emote.Locomotive",
        DialogueDelay: 0.45000000000000001d,
        AnimTag: "Animation.Emote.Upperbody",
        IsLooping: null,
        IsFullbody: null,
        AnimationDataPath: null,
        PersistenceDataAssetPath: null,
        Tags: ["CharacterExpression.ItemType.Action.Emote", "Online.Release.2.0"],
        DevelopmentAvailability: 2);
    public static EmotePersistenceBatch6Entry PersistenceLocomotive { get; } = new(
        PackageName: "DA_Persistence_Emote_Locomotive",
        AssetPath: "/Game/Pioneer/Items/Emotes/Locomotive/DA_Persistence_Emote_Locomotive",
        IdentifierTag: "Online.Item.Emote.Locomotive",
        AssetId: 2117766621);
    public static EmoteUiMetaDataBatch6Entry UiMetaDataLocomotive { get; } = new(
        PackageName: "DA_UIMetaData_Emote_Locomotive",
        AssetPath: "/Game/Pioneer/Items/Emotes/Locomotive/DA_UIMetaData_Emote_Locomotive",
        ExportName: "UIEmoteMetaDataItem_0",
        PersistenceDataAssetPath: null,
        TextNamespace: "/Game/Pioneer/UI/Localization/ST_Emotes.ST_Emotes",
        TextKey: "ID_EMOTES_LOCOMOTIVE",
        IconPath: "/Game/Pioneer/Items/Emotes/Locomotive/T_UI_Icon_Emote_Locomotive_A.T_UI_Icon_Emote_Locomotive_A",
        OuterDecodeError: UiMetaDataError);
    public static EmoteItemBatch6Entry EmoteMetal { get; } = new(
        PackageName: "DA_Emote_Metal",
        AssetPath: "/Game/Pioneer/Items/Emotes/Metal/DA_Emote_Metal",
        EmoteTypeTag: null,
        HighestAllowedLocoMode: 3,
        AllowInCrouch: null,
        BlockShooting: false,
        AlwaysSubtle: null,
        AlwaysLoud: true,
        Duration: 2.6000000000000001d,
        DialogueTag: "DialogueBucket.Any.Emote.Metal",
        DialogueDelay: 0.40000000000000002d,
        AnimTag: "Animation.Emote.Upperbody.Greet",
        IsLooping: null,
        IsFullbody: null,
        AnimationDataPath: null,
        PersistenceDataAssetPath: null,
        Tags: ["CharacterExpression.ItemType.Action.Emote", "Online.Release.1.26"],
        DevelopmentAvailability: 2);
    public static EmotePersistenceBatch6Entry PersistenceMetal { get; } = new(
        PackageName: "DA_Persistence_Emote_Metal",
        AssetPath: "/Game/Pioneer/Items/Emotes/Metal/DA_Persistence_Emote_Metal",
        IdentifierTag: "Online.Item.Emote.Metal",
        AssetId: -1308477264);
    public static EmoteUiMetaDataBatch6Entry UiMetaDataMetal { get; } = new(
        PackageName: "DA_UIMetaData_Emote_Metal",
        AssetPath: "/Game/Pioneer/Items/Emotes/Metal/DA_UIMetaData_Emote_Metal",
        ExportName: "UIEmoteMetaDataItem_0",
        PersistenceDataAssetPath: null,
        TextNamespace: "/Game/Pioneer/UI/Localization/ST_Emotes.ST_Emotes",
        TextKey: "ID_EMOTES_METAL",
        IconPath: "/Game/Pioneer/Items/Emotes/Metal/T_UI_Icon_Emote_Metal.T_UI_Icon_Emote_Metal",
        OuterDecodeError: UiMetaDataError);
    public static EmoteItemBatch6Entry EmoteMockScared { get; } = new(
        PackageName: "DA_Emote_MockScared",
        AssetPath: "/Game/Pioneer/Items/Emotes/MockScared/DA_Emote_MockScared",
        EmoteTypeTag: null,
        HighestAllowedLocoMode: 3,
        AllowInCrouch: null,
        BlockShooting: false,
        AlwaysSubtle: true,
        AlwaysLoud: null,
        Duration: 3.7999999999999998d,
        DialogueTag: "DialogueBucket.Any.Emote.MockScared",
        DialogueDelay: null,
        AnimTag: null,
        IsLooping: null,
        IsFullbody: null,
        AnimationDataPath: null,
        PersistenceDataAssetPath: null,
        Tags: ["CharacterExpression.ItemType.Action.Emote", "Online.Release.2.0"],
        DevelopmentAvailability: 2);
    public static EmotePersistenceBatch6Entry PersistenceMockScared { get; } = new(
        PackageName: "DA_Persistence_Emote_MockScared",
        AssetPath: "/Game/Pioneer/Items/Emotes/MockScared/DA_Persistence_Emote_MockScared",
        IdentifierTag: "Online.Item.Emote.MockScared",
        AssetId: -1461144706);
    public static EmoteUiMetaDataBatch6Entry UiMetaDataMockScared { get; } = new(
        PackageName: "DA_UIMetaData_Emote_MockScared",
        AssetPath: "/Game/Pioneer/Items/Emotes/MockScared/DA_UIMetaData_Emote_MockScared",
        ExportName: "UIEmoteMetaDataItem_0",
        PersistenceDataAssetPath: null,
        TextNamespace: "/Game/Pioneer/UI/Localization/ST_Emotes.ST_Emotes",
        TextKey: "ID_EMOTES_MOCKSCARED",
        IconPath: "/Game/Pioneer/Items/Emotes/MockScared/T_UI_Icon_Emote_MockScared_A.T_UI_Icon_Emote_MockScared_A",
        OuterDecodeError: UiMetaDataError);
    public static EmoteItemBatch6Entry EmoteNo { get; } = new(
        PackageName: "DA_Emote_No",
        AssetPath: "/Game/Pioneer/Items/Emotes/No/DA_Emote_No",
        EmoteTypeTag: null,
        HighestAllowedLocoMode: 3,
        AllowInCrouch: null,
        BlockShooting: false,
        AlwaysSubtle: null,
        AlwaysLoud: null,
        Duration: 1.5666666030883789d,
        DialogueTag: "DialogueBucket.Any.EmoteNo",
        DialogueDelay: null,
        AnimTag: "Animation.Emote.Upperbody.Greet",
        IsLooping: null,
        IsFullbody: null,
        AnimationDataPath: null,
        PersistenceDataAssetPath: null,
        Tags: ["CharacterExpression.ItemType.Action.Emote", "CharacterExpression.SlotEarmark.Emote.Decline", "Online.Release.Base"],
        DevelopmentAvailability: 2);
    public static EmotePersistenceBatch6Entry PersistenceNo { get; } = new(
        PackageName: "DA_Persistence_Emote_No",
        AssetPath: "/Game/Pioneer/Items/Emotes/No/DA_Persistence_Emote_No",
        IdentifierTag: "Online.Item.Emote.No",
        AssetId: 1483730433);
    public static EmoteUiMetaDataBatch6Entry UiMetaDataNo { get; } = new(
        PackageName: "DA_UIMetaData_Emote_No",
        AssetPath: "/Game/Pioneer/Items/Emotes/No/DA_UIMetaData_Emote_No",
        ExportName: "UIEmoteMetaDataItem_0",
        PersistenceDataAssetPath: null,
        TextNamespace: "/Game/Pioneer/UI/Localization/ST_Common.ST_Common",
        TextKey: "ID_COMMON_NO",
        IconPath: "/Game/Pioneer/UI/Assets/Images/Emotes/T_UI_Icon_Emote_No.T_UI_Icon_Emote_No",
        OuterDecodeError: UiMetaDataError);
    public static EmoteItemBatch6Entry EmoteNonsensicalHandSignals { get; } = new(
        PackageName: "DA_Emote_NonsensicalHandSignals",
        AssetPath: "/Game/Pioneer/Items/Emotes/NonsensicalHandSignals/DA_Emote_NonsensicalHandSignals",
        EmoteTypeTag: null,
        HighestAllowedLocoMode: 3,
        AllowInCrouch: null,
        BlockShooting: null,
        AlwaysSubtle: null,
        AlwaysLoud: null,
        Duration: 6d,
        DialogueTag: null,
        DialogueDelay: null,
        AnimTag: "Animation.Emote.Upperbody",
        IsLooping: null,
        IsFullbody: null,
        AnimationDataPath: null,
        PersistenceDataAssetPath: null,
        Tags: ["CharacterExpression.ItemType.Action.Emote", "Online.Release.1.13"],
        DevelopmentAvailability: 2);
    public static EmotePersistenceBatch6Entry PersistenceNonsensicalHandSignals { get; } = new(
        PackageName: "DA_Persistence_Emote_NonsensicalHandSignals",
        AssetPath: "/Game/Pioneer/Items/Emotes/NonsensicalHandSignals/DA_Persistence_Emote_NonsensicalHandSignals",
        IdentifierTag: "Online.Item.Emote.NonsensicalHandSignals",
        AssetId: -1795091651);
    public static EmoteUiMetaDataBatch6Entry UiMetaDataNonsensicalHandSignals { get; } = new(
        PackageName: "DA_UIMetaData_Emote_NonsensicalHandSignals",
        AssetPath: "/Game/Pioneer/Items/Emotes/NonsensicalHandSignals/DA_UIMetaData_Emote_NonsensicalHandSignals",
        ExportName: "UIEmoteMetaDataItem_0",
        PersistenceDataAssetPath: null,
        TextNamespace: "/Game/Pioneer/UI/Localization/ST_Emotes.ST_Emotes",
        TextKey: "ID_EMOTES_NONSENSICALHANDSIGNALS",
        IconPath: "/Game/Pioneer/Items/Emotes/NonsensicalHandSignals/T_UI_Icon_Emote_NonsensicalHandSignals.T_UI_Icon_Emote_NonsensicalHandSignals",
        OuterDecodeError: UiMetaDataError);
    public static EmoteItemBatch6Entry EmotePantomime { get; } = new(
        PackageName: "DA_Emote_Pantomime",
        AssetPath: "/Game/Pioneer/Items/Emotes/Pantomime/DA_Emote_Pantomime",
        EmoteTypeTag: null,
        HighestAllowedLocoMode: 1,
        AllowInCrouch: false,
        BlockShooting: null,
        AlwaysSubtle: true,
        AlwaysLoud: null,
        Duration: 9.5d,
        DialogueTag: "DialogueBucket.Any.Emote.Pantomime",
        DialogueDelay: 3.5d,
        AnimTag: null,
        IsLooping: null,
        IsFullbody: null,
        AnimationDataPath: null,
        PersistenceDataAssetPath: null,
        Tags: ["CharacterExpression.ItemType.Action.Emote", "Online.Release.1.33"],
        DevelopmentAvailability: 2);
    public static EmotePersistenceBatch6Entry PersistencePantomime { get; } = new(
        PackageName: "DA_Persistence_Emote_Pantomime",
        AssetPath: "/Game/Pioneer/Items/Emotes/Pantomime/DA_Persistence_Emote_Pantomime",
        IdentifierTag: "Online.Item.Emote.Pantomime",
        AssetId: 162360068);
    public static EmoteUiMetaDataBatch6Entry UiMetaDataPantomime { get; } = new(
        PackageName: "DA_UIMetaData_Emote_Pantomime",
        AssetPath: "/Game/Pioneer/Items/Emotes/Pantomime/DA_UIMetaData_Emote_Pantomime",
        ExportName: "UIEmoteMetaDataItem_0",
        PersistenceDataAssetPath: null,
        TextNamespace: "/Game/Pioneer/UI/Localization/ST_Emotes.ST_Emotes",
        TextKey: "ID_EMOTES_SKULLPANTOMIME",
        IconPath: "/Game/Pioneer/Items/Emotes/Pantomime/T_UI_Icon_Emote_Pantomime.T_UI_Icon_Emote_Pantomime",
        OuterDecodeError: UiMetaDataError);
    public static IReadOnlyList<EmoteItemBatch6Entry> EmoteEntries { get; } =
    [
        EmoteJustStop,
        EmoteLocomotive,
        EmoteMetal,
        EmoteMockScared,
        EmoteNo,
        EmoteNonsensicalHandSignals,
        EmotePantomime,
    ];

    public static IReadOnlyList<EmotePersistenceBatch6Entry> PersistenceEntries { get; } =
    [
        PersistenceItWasntMe,
        PersistenceJustStop,
        PersistenceKiss,
        PersistenceLaugh,
        PersistenceLocomotive,
        PersistenceMetal,
        PersistenceMockScared,
        PersistenceNo,
        PersistenceNonsensicalHandSignals,
        PersistencePantomime,
    ];

    public static IReadOnlyList<EmoteUiMetaDataBatch6Entry> UiMetaDataEntries { get; } =
    [
        UiMetaDataISeeYou,
        UiMetaDataJustStop,
        UiMetaDataLocomotive,
        UiMetaDataMetal,
        UiMetaDataMockScared,
        UiMetaDataNo,
        UiMetaDataNonsensicalHandSignals,
        UiMetaDataPantomime,
    ];
}
