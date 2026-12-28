namespace Ares.Structs.Game.Items;

public sealed record EmoteItemBatch10Entry(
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

public sealed record EmotePersistenceBatch10Entry(
    string PackageName,
    string AssetPath,
    string IdentifierTag,
    int AssetId);

public sealed record EmoteUiMetaDataBatch10Entry(
    string PackageName,
    string AssetPath,
    string ExportName,
    string? PersistenceDataAssetPath,
    string? TextNamespace,
    string? TextKey,
    string? IconPath,
    string OuterDecodeError);

public static class ItemsEmotesBatch10Catalog
{
    private const string UiMetaDataError = "No property chain is known for /Script/EmbarkUI.UIMetaDataAsset";

    public static EmoteItemBatch10Entry EmoteThinkAboutIt00 { get; } = new(
        PackageName: "DA_Emote_ThinkAboutIt_00",
        AssetPath: "/Game/Pioneer/Items/Emotes/ThinkAboutIt_00/DA_Emote_ThinkAboutIt_00",
        EmoteTypeTag: null,
        HighestAllowedLocoMode: 3,
        AllowInCrouch: null,
        BlockShooting: false,
        AlwaysSubtle: null,
        AlwaysLoud: null,
        Duration: 3.2999999999999998d,
        DialogueTag: null,
        DialogueDelay: null,
        AnimTag: "Animation.Emote.Upperbody",
        IsLooping: null,
        IsFullbody: null,
        AnimationDataPath: null,
        PersistenceDataAssetPath: null,
        Tags: ["CharacterExpression.ItemType.Action.Emote", "Online.Release.Base"],
        DevelopmentAvailability: 2);
    public static EmotePersistenceBatch10Entry PersistenceThinkAboutIt00 { get; } = new(
        PackageName: "DA_Persistence_Emote_ThinkAboutIt_00",
        AssetPath: "/Game/Pioneer/Items/Emotes/ThinkAboutIt_00/DA_Persistence_Emote_ThinkAboutIt_00",
        IdentifierTag: "Online.Item.Emote.ThinkAboutIt_00",
        AssetId: -2064468470);
    public static EmoteUiMetaDataBatch10Entry UiMetaDataThinkAboutIt00 { get; } = new(
        PackageName: "DA_UIMetaData_Emote_ThinkAboutIt_00",
        AssetPath: "/Game/Pioneer/Items/Emotes/ThinkAboutIt_00/DA_UIMetaData_Emote_ThinkAboutIt_00",
        ExportName: "UIEmoteMetaDataItem_0",
        PersistenceDataAssetPath: null,
        TextNamespace: "/Game/Pioneer/UI/Localization/ST_Emotes.ST_Emotes",
        TextKey: "ID_EMOTES_THINKABOUTIT00",
        IconPath: "/Game/Pioneer/Items/Emotes/ThinkAboutIt_00/T_UI_Icon_Emote_ThinkAboutIt_00.T_UI_Icon_Emote_ThinkAboutIt_00",
        OuterDecodeError: UiMetaDataError);
    public static EmoteItemBatch10Entry EmoteToodeloo { get; } = new(
        PackageName: "DA_Emote_Toodeloo",
        AssetPath: "/Game/Pioneer/Items/Emotes/Toodeloo/DA_Emote_Toodeloo",
        EmoteTypeTag: null,
        HighestAllowedLocoMode: 3,
        AllowInCrouch: null,
        BlockShooting: false,
        AlwaysSubtle: null,
        AlwaysLoud: null,
        Duration: null,
        DialogueTag: "DialogueBucket.Any.Emote.Toodeloo",
        DialogueDelay: 0.40000000000000002d,
        AnimTag: "Animation.Emote.Upperbody.Greet",
        IsLooping: null,
        IsFullbody: null,
        AnimationDataPath: null,
        PersistenceDataAssetPath: null,
        Tags: ["CharacterExpression.ItemType.Action.Emote", "Online.Release.1.26"],
        DevelopmentAvailability: 2);
    public static EmotePersistenceBatch10Entry PersistenceToodeloo { get; } = new(
        PackageName: "DA_Persistence_Emote_Toodeloo",
        AssetPath: "/Game/Pioneer/Items/Emotes/Toodeloo/DA_Persistence_Emote_Toodeloo",
        IdentifierTag: "Online.Item.Emote.Toodeloo",
        AssetId: -222608002);
    public static EmoteUiMetaDataBatch10Entry UiMetaDataToodeloo { get; } = new(
        PackageName: "DA_UIMetaData_Emote_Toodeloo",
        AssetPath: "/Game/Pioneer/Items/Emotes/Toodeloo/DA_UIMetaData_Emote_Toodeloo",
        ExportName: "UIEmoteMetaDataItem_0",
        PersistenceDataAssetPath: null,
        TextNamespace: "/Game/Pioneer/UI/Localization/ST_Emotes.ST_Emotes",
        TextKey: "ID_EMOTES_TOODELOO",
        IconPath: "/Game/Pioneer/Items/Emotes/Toodeloo/T_UI_Icon_Emote_Toodeloo.T_UI_Icon_Emote_Toodeloo",
        OuterDecodeError: UiMetaDataError);
    public static EmoteItemBatch10Entry EmoteTugGlove00 { get; } = new(
        PackageName: "DA_Emote_TugGlove_00",
        AssetPath: "/Game/Pioneer/Items/Emotes/TugGlove_00/DA_Emote_TugGlove_00",
        EmoteTypeTag: null,
        HighestAllowedLocoMode: 1,
        AllowInCrouch: false,
        BlockShooting: null,
        AlwaysSubtle: null,
        AlwaysLoud: null,
        Duration: 5d,
        DialogueTag: null,
        DialogueDelay: null,
        AnimTag: "Animation.Emote.Upperbody",
        IsLooping: null,
        IsFullbody: null,
        AnimationDataPath: null,
        PersistenceDataAssetPath: null,
        Tags: ["CharacterExpression.ItemType.Action.Emote", "Online.Release.Base"],
        DevelopmentAvailability: 2);
    public static EmotePersistenceBatch10Entry PersistenceTugGlove00 { get; } = new(
        PackageName: "DA_Persistence_Emote_TugGlove_00",
        AssetPath: "/Game/Pioneer/Items/Emotes/TugGlove_00/DA_Persistence_Emote_TugGlove_00",
        IdentifierTag: "Online.Item.Emote.TugGlove_00",
        AssetId: -1264756154);
    public static EmoteUiMetaDataBatch10Entry UiMetaDataTugGlove00 { get; } = new(
        PackageName: "DA_UIMetaData_Emote_TugGlove_00",
        AssetPath: "/Game/Pioneer/Items/Emotes/TugGlove_00/DA_UIMetaData_Emote_TugGlove_00",
        ExportName: "UIEmoteMetaDataItem_0",
        PersistenceDataAssetPath: null,
        TextNamespace: "/Game/Pioneer/UI/Localization/ST_Emotes.ST_Emotes",
        TextKey: "ID_EMOTES_TUGGLOVE00",
        IconPath: "/Game/Pioneer/Items/Emotes/TugGlove_00/T_UI_Icon_Emote_TugGlove_00.T_UI_Icon_Emote_TugGlove_00",
        OuterDecodeError: UiMetaDataError);
    public static EmoteItemBatch10Entry EmoteWarmUp00 { get; } = new(
        PackageName: "DA_Emote_WarmUp_00",
        AssetPath: "/Game/Pioneer/Items/Emotes/WarmUp_00/DA_Emote_WarmUp_00",
        EmoteTypeTag: null,
        HighestAllowedLocoMode: null,
        AllowInCrouch: false,
        BlockShooting: null,
        AlwaysSubtle: null,
        AlwaysLoud: null,
        Duration: 5.75d,
        DialogueTag: null,
        DialogueDelay: null,
        AnimTag: "Animation.Emote.Fullbody",
        IsLooping: null,
        IsFullbody: true,
        AnimationDataPath: null,
        PersistenceDataAssetPath: null,
        Tags: ["CharacterExpression.ItemType.Action.Emote", "Online.Release.Base"],
        DevelopmentAvailability: 2);
    public static EmotePersistenceBatch10Entry PersistenceWarmUp00 { get; } = new(
        PackageName: "DA_Persistence_Emote_WarmUp_00",
        AssetPath: "/Game/Pioneer/Items/Emotes/WarmUp_00/DA_Persistence_Emote_WarmUp_00",
        IdentifierTag: "Online.Item.Emote.WarmUp_00",
        AssetId: 394203845);
    public static EmoteUiMetaDataBatch10Entry UiMetaDataWarmUp00 { get; } = new(
        PackageName: "DA_UIMetaData_Emote_WarmUp_00",
        AssetPath: "/Game/Pioneer/Items/Emotes/WarmUp_00/DA_UIMetaData_Emote_WarmUp_00",
        ExportName: "UIEmoteMetaDataItem_0",
        PersistenceDataAssetPath: null,
        TextNamespace: "/Game/Pioneer/UI/Localization/ST_Emotes.ST_Emotes",
        TextKey: "ID_EMOTES_WARMUP00",
        IconPath: "/Game/Pioneer/Items/Emotes/WarmUp_00/T_UI_Icon_Emote_WarmUp_00.T_UI_Icon_Emote_WarmUp_00",
        OuterDecodeError: UiMetaDataError);
    public static EmoteItemBatch10Entry EmoteWaterBottleEmpty00 { get; } = new(
        PackageName: "DA_Emote_WaterBottleEmpty_00",
        AssetPath: "/Game/Pioneer/Items/Emotes/WaterBottleEmpty_00/DA_Emote_WaterBottleEmpty_00",
        EmoteTypeTag: null,
        HighestAllowedLocoMode: null,
        AllowInCrouch: false,
        BlockShooting: null,
        AlwaysSubtle: null,
        AlwaysLoud: null,
        Duration: 5.5999999999999996d,
        DialogueTag: null,
        DialogueDelay: null,
        AnimTag: "Animation.Emote.Fullbody",
        IsLooping: null,
        IsFullbody: true,
        AnimationDataPath: null,
        PersistenceDataAssetPath: null,
        Tags: ["CharacterExpression.ItemType.Action.Emote", "Online.Release.Base"],
        DevelopmentAvailability: 2);
    public static EmotePersistenceBatch10Entry PersistenceWaterBottleEmpty00 { get; } = new(
        PackageName: "DA_Persistence_Emote_WaterBottleEmpty_00",
        AssetPath: "/Game/Pioneer/Items/Emotes/WaterBottleEmpty_00/DA_Persistence_Emote_WaterBottleEmpty_00",
        IdentifierTag: "Online.Item.Emote.WaterBottleEmpty_00",
        AssetId: 1343271787);
    public static EmoteUiMetaDataBatch10Entry UiMetaDataWaterBottleEmpty00 { get; } = new(
        PackageName: "DA_UIMetaData_Emote_WaterBottleEmpty_00",
        AssetPath: "/Game/Pioneer/Items/Emotes/WaterBottleEmpty_00/DA_UIMetaData_Emote_WaterBottleEmpty_00",
        ExportName: "UIEmoteMetaDataItem_0",
        PersistenceDataAssetPath: null,
        TextNamespace: "/Game/Pioneer/UI/Localization/ST_Emotes.ST_Emotes",
        TextKey: "ID_EMOTES_WATERBOTTLEEMPTY_00",
        IconPath: "/Game/Pioneer/Items/Emotes/WaterBottleEmpty_00/T_UI_Icon_Emote_WaterBottleEmpty_00.T_UI_Icon_Emote_WaterBottleEmpty_00",
        OuterDecodeError: UiMetaDataError);
    public static EmoteItemBatch10Entry EmoteYes { get; } = new(
        PackageName: "DA_Emote_Yes",
        AssetPath: "/Game/Pioneer/Items/Emotes/Yes/DA_Emote_Yes",
        EmoteTypeTag: null,
        HighestAllowedLocoMode: 3,
        AllowInCrouch: null,
        BlockShooting: false,
        AlwaysSubtle: null,
        AlwaysLoud: null,
        Duration: 1.4000000953674316d,
        DialogueTag: "DialogueBucket.Any.EmoteYes",
        DialogueDelay: null,
        AnimTag: "Animation.Emote.Upperbody.Thank",
        IsLooping: null,
        IsFullbody: null,
        AnimationDataPath: null,
        PersistenceDataAssetPath: null,
        Tags: ["CharacterExpression.ItemType.Action.Emote", "CharacterExpression.SlotEarmark.Emote.Confirm", "Online.Release.Base"],
        DevelopmentAvailability: 2);
    public static EmotePersistenceBatch10Entry PersistenceYes { get; } = new(
        PackageName: "DA_Persistence_Emote_Yes",
        AssetPath: "/Game/Pioneer/Items/Emotes/Yes/DA_Persistence_Emote_Yes",
        IdentifierTag: "Online.Item.Emote.Yes",
        AssetId: 1054405158);
    public static EmoteUiMetaDataBatch10Entry UiMetaDataYes { get; } = new(
        PackageName: "DA_UIMetaData_Emote_Yes",
        AssetPath: "/Game/Pioneer/Items/Emotes/Yes/DA_UIMetaData_Emote_Yes",
        ExportName: "UIEmoteMetaDataItem_0",
        PersistenceDataAssetPath: null,
        TextNamespace: "/Game/Pioneer/UI/Localization/ST_Common.ST_Common",
        TextKey: "ID_COMMON_YES",
        IconPath: "/Game/Pioneer/UI/Assets/Images/Emotes/T_UI_Icon_Emote_Yes.T_UI_Icon_Emote_Yes",
        OuterDecodeError: UiMetaDataError);
    public static EmoteItemBatch10Entry EmoteYouComeAtMe00 { get; } = new(
        PackageName: "DA_Emote_YouComeAtMe_00",
        AssetPath: "/Game/Pioneer/Items/Emotes/YouComeAtMe_00/DA_Emote_YouComeAtMe_00",
        EmoteTypeTag: null,
        HighestAllowedLocoMode: 3,
        AllowInCrouch: null,
        BlockShooting: false,
        AlwaysSubtle: null,
        AlwaysLoud: null,
        Duration: 4.4000000000000004d,
        DialogueTag: null,
        DialogueDelay: null,
        AnimTag: "Animation.Emote.Upperbody",
        IsLooping: null,
        IsFullbody: null,
        AnimationDataPath: null,
        PersistenceDataAssetPath: null,
        Tags: ["CharacterExpression.ItemType.Action.Emote", "Online.Release.1.36"],
        DevelopmentAvailability: 2);
    public static EmotePersistenceBatch10Entry PersistenceYouComeAtMe00 { get; } = new(
        PackageName: "DA_Persistence_Emote_YouComeAtMe_00",
        AssetPath: "/Game/Pioneer/Items/Emotes/YouComeAtMe_00/DA_Persistence_Emote_YouComeAtMe_00",
        IdentifierTag: "Online.Item.Emote.YouComeAtMe_00",
        AssetId: -630317570);
    public static EmoteUiMetaDataBatch10Entry UiMetaDataYouComeAtMe00 { get; } = new(
        PackageName: "DA_UIMetaData_Emote_YouComeAtMe_00",
        AssetPath: "/Game/Pioneer/Items/Emotes/YouComeAtMe_00/DA_UIMetaData_Emote_YouComeAtMe_00",
        ExportName: "UIEmoteMetaDataItem_0",
        PersistenceDataAssetPath: null,
        TextNamespace: "/Game/Pioneer/UI/Localization/ST_Emotes.ST_Emotes",
        TextKey: "ID_EMOTES_YOUCOMEATME_00",
        IconPath: "/Game/Pioneer/Items/Emotes/YouComeAtMe_00/T_UI_Icon_Emote_YouComeAtMe_00.T_UI_Icon_Emote_YouComeAtMe_00",
        OuterDecodeError: UiMetaDataError);
    public static IReadOnlyList<EmoteItemBatch10Entry> EmoteEntries { get; } =
    [
        EmoteThinkAboutIt00,
        EmoteToodeloo,
        EmoteTugGlove00,
        EmoteWarmUp00,
        EmoteWaterBottleEmpty00,
        EmoteYes,
        EmoteYouComeAtMe00,
    ];

    public static IReadOnlyList<EmotePersistenceBatch10Entry> PersistenceEntries { get; } =
    [
        PersistenceThinkAboutIt00,
        PersistenceToodeloo,
        PersistenceTugGlove00,
        PersistenceWarmUp00,
        PersistenceWaterBottleEmpty00,
        PersistenceYes,
        PersistenceYouComeAtMe00,
    ];

    public static IReadOnlyList<EmoteUiMetaDataBatch10Entry> UiMetaDataEntries { get; } =
    [
        UiMetaDataThinkAboutIt00,
        UiMetaDataToodeloo,
        UiMetaDataTugGlove00,
        UiMetaDataWarmUp00,
        UiMetaDataWaterBottleEmpty00,
        UiMetaDataYes,
        UiMetaDataYouComeAtMe00,
    ];
}
