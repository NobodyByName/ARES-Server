namespace Ares.Structs.Game.Items;

public sealed record EmoteItemBatch5Entry(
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

public sealed record EmotePersistenceBatch5Entry(
    string PackageName,
    string AssetPath,
    string IdentifierTag,
    int AssetId);

public sealed record EmoteUiMetaDataBatch5Entry(
    string PackageName,
    string AssetPath,
    string ExportName,
    string? PersistenceDataAssetPath,
    string? TextNamespace,
    string? TextKey,
    string? IconPath,
    string OuterDecodeError);

public static class ItemsEmotesBatch5Catalog
{
    private const string UiMetaDataError = "No property chain is known for /Script/EmbarkUI.UIMetaDataAsset";

    public static EmotePersistenceBatch5Entry PersistenceFlingCoin00 { get; } = new(
        PackageName: "DA_Persistence_Emote_FlingCoin_00",
        AssetPath: "/Game/Pioneer/Items/Emotes/FlingCoin_00/DA_Persistence_Emote_FlingCoin_00",
        IdentifierTag: "Online.Item.Emote.FlingCoin_00",
        AssetId: -785704548);
    public static EmoteUiMetaDataBatch5Entry UiMetaDataFlingCoin00 { get; } = new(
        PackageName: "DA_UIMetaData_Emote_FlingCoin_00",
        AssetPath: "/Game/Pioneer/Items/Emotes/FlingCoin_00/DA_UIMetaData_Emote_FlingCoin_00",
        ExportName: "UIEmoteMetaDataItem_0",
        PersistenceDataAssetPath: null,
        TextNamespace: "/Game/Pioneer/UI/Localization/ST_Emotes.ST_Emotes",
        TextKey: "ID_EMOTES_FLINGCOIN_00",
        IconPath: "/Game/Pioneer/Items/Emotes/FlingCoin_00/T_UI_Icon_Emote_FlingCoin_00.T_UI_Icon_Emote_FlingCoin_00",
        OuterDecodeError: UiMetaDataError);
    public static EmoteItemBatch5Entry EmoteFlirtyGreeting { get; } = new(
        PackageName: "DA_Emote_FlirtyGreeting",
        AssetPath: "/Game/Pioneer/Items/Emotes/FlirtyGreeting/DA_Emote_FlirtyGreeting",
        EmoteTypeTag: "EmoteType.Greet",
        HighestAllowedLocoMode: 3,
        AllowInCrouch: null,
        BlockShooting: false,
        AlwaysSubtle: null,
        AlwaysLoud: true,
        Duration: 2.2999999999999998d,
        DialogueTag: "DialogueBucket.Any.Emote.FlirtyGreet",
        DialogueDelay: 0.69999999999999996d,
        AnimTag: "Animation.Emote.Upperbody.Greet",
        IsLooping: null,
        IsFullbody: null,
        AnimationDataPath: null,
        PersistenceDataAssetPath: null,
        Tags: ["CharacterExpression.ItemType.Action.Emote", "Online.Release.1.26"],
        DevelopmentAvailability: 2);
    public static EmotePersistenceBatch5Entry PersistenceFlirtyGreeting { get; } = new(
        PackageName: "DA_Persistence_Emote_FlirtyGreeting",
        AssetPath: "/Game/Pioneer/Items/Emotes/FlirtyGreeting/DA_Persistence_Emote_FlirtyGreeting",
        IdentifierTag: "Online.Item.Emote.FlirtyGreeting",
        AssetId: -1196575605);
    public static EmoteUiMetaDataBatch5Entry UiMetaDataFlirtyGreeting { get; } = new(
        PackageName: "DA_UIMetaData_Emote_FlirtyGreeting",
        AssetPath: "/Game/Pioneer/Items/Emotes/FlirtyGreeting/DA_UIMetaData_Emote_FlirtyGreeting",
        ExportName: "UIEmoteMetaDataItem_0",
        PersistenceDataAssetPath: null,
        TextNamespace: "/Game/Pioneer/UI/Localization/ST_Emotes.ST_Emotes",
        TextKey: "ID_EMOTES_FLIRTYGREETING",
        IconPath: "/Game/Pioneer/Items/Emotes/FlirtyGreeting/T_UI_Icon_Emote_FlirtyGreeting.T_UI_Icon_Emote_FlirtyGreeting",
        OuterDecodeError: UiMetaDataError);
    public static EmotePersistenceBatch5Entry PersistenceGoTeam { get; } = new(
        PackageName: "DA_Persistence_Emote_GoTeam",
        AssetPath: "/Game/Pioneer/Items/Emotes/GoTeam/DA_Persistence_Emote_GoTeam",
        IdentifierTag: "Online.Item.Emote.Various.GoTeam_01",
        AssetId: 349738394);
    public static EmoteItemBatch5Entry EmoteGreet { get; } = new(
        PackageName: "DA_Emote_Greet",
        AssetPath: "/Game/Pioneer/Items/Emotes/Greet/DA_Emote_Greet",
        EmoteTypeTag: "EmoteType.Greet",
        HighestAllowedLocoMode: 3,
        AllowInCrouch: null,
        BlockShooting: false,
        AlwaysSubtle: null,
        AlwaysLoud: null,
        Duration: 1.8999999999999999d,
        DialogueTag: "DialogueBucket.Any.EmoteGreet",
        DialogueDelay: null,
        AnimTag: "Animation.Emote.Upperbody.Greet",
        IsLooping: null,
        IsFullbody: null,
        AnimationDataPath: null,
        PersistenceDataAssetPath: null,
        Tags: ["CharacterExpression.ItemType.Action.Emote", "Online.Release.Base"],
        DevelopmentAvailability: 2);
    public static EmotePersistenceBatch5Entry PersistenceGreet { get; } = new(
        PackageName: "DA_Persistence_Emote_Greet",
        AssetPath: "/Game/Pioneer/Items/Emotes/Greet/DA_Persistence_Emote_Greet",
        IdentifierTag: "Online.Item.Emote.Greet.Greet_01",
        AssetId: 1961280641);
    public static EmoteUiMetaDataBatch5Entry UiMetaDataGreet { get; } = new(
        PackageName: "DA_UIMetaData_Emote_Greet",
        AssetPath: "/Game/Pioneer/Items/Emotes/Greet/DA_UIMetaData_Emote_Greet",
        ExportName: "UIEmoteMetaDataItem_0",
        PersistenceDataAssetPath: null,
        TextNamespace: "/Game/Pioneer/UI/Localization/ST_Emotes.ST_Emotes",
        TextKey: "ID_EMOTES_GREET",
        IconPath: "/Game/Pioneer/UI/Assets/Images/Emotes/T_UI_Icon_Emote_Greetings.T_UI_Icon_Emote_Greetings",
        OuterDecodeError: UiMetaDataError);
    public static EmotePersistenceBatch5Entry PersistenceHeart { get; } = new(
        PackageName: "DA_Persistence_Emote_Heart",
        AssetPath: "/Game/Pioneer/Items/Emotes/Heart/DA_Persistence_Emote_Heart",
        IdentifierTag: "Online.Item.Emote.Heart",
        AssetId: -265813208);
    public static EmotePersistenceBatch5Entry PersistenceHeelClick { get; } = new(
        PackageName: "DA_Persistence_Emote_HeelClick",
        AssetPath: "/Game/Pioneer/Items/Emotes/HeelClick/DA_Persistence_Emote_HeelClick",
        IdentifierTag: "Online.Item.Emote.Various.HeelClick",
        AssetId: -1759561250);
    public static EmoteItemBatch5Entry EmoteHitChest00 { get; } = new(
        PackageName: "DA_Emote_HitChest_00",
        AssetPath: "/Game/Pioneer/Items/Emotes/HitChest_00/DA_Emote_HitChest_00",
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
    public static EmotePersistenceBatch5Entry PersistenceHitChest00 { get; } = new(
        PackageName: "DA_Persistence_Emote_HitChest_00",
        AssetPath: "/Game/Pioneer/Items/Emotes/HitChest_00/DA_Persistence_Emote_HitChest_00",
        IdentifierTag: "Online.Item.Emote.HitChest_00",
        AssetId: 1177897024);
    public static EmoteUiMetaDataBatch5Entry UiMetaDataHitChest00 { get; } = new(
        PackageName: "DA_UIMetaData_Emote_HitChest_00",
        AssetPath: "/Game/Pioneer/Items/Emotes/HitChest_00/DA_UIMetaData_Emote_HitChest_00",
        ExportName: "UIEmoteMetaDataItem_0",
        PersistenceDataAssetPath: null,
        TextNamespace: "/Game/Pioneer/UI/Localization/ST_Emotes.ST_Emotes",
        TextKey: "ID_EMOTES_HITCHEST_00",
        IconPath: "/Game/Pioneer/Items/Emotes/HitChest_00/T_UI_Icon_Emote_HitChest_00.T_UI_Icon_Emote_HitChest_00",
        OuterDecodeError: UiMetaDataError);
    public static EmoteItemBatch5Entry EmoteHowdy { get; } = new(
        PackageName: "DA_Emote_Howdy",
        AssetPath: "/Game/Pioneer/Items/Emotes/Howdy/DA_Emote_Howdy",
        EmoteTypeTag: "EmoteType.Greet",
        HighestAllowedLocoMode: 3,
        AllowInCrouch: null,
        BlockShooting: false,
        AlwaysSubtle: null,
        AlwaysLoud: null,
        Duration: 1.8d,
        DialogueTag: "DialogueBucket.Any.Emote.Howdy",
        DialogueDelay: 0.20000000000000001d,
        AnimTag: "Animation.Emote.Upperbody.Greet",
        IsLooping: null,
        IsFullbody: null,
        AnimationDataPath: null,
        PersistenceDataAssetPath: null,
        Tags: ["CharacterExpression.ItemType.Action.Emote", "Online.Release.Base"],
        DevelopmentAvailability: 2);
    public static EmotePersistenceBatch5Entry PersistenceHowdy { get; } = new(
        PackageName: "DA_Persistence_Emote_Howdy",
        AssetPath: "/Game/Pioneer/Items/Emotes/Howdy/DA_Persistence_Emote_Howdy",
        IdentifierTag: "Online.Item.Emote.Howdy",
        AssetId: -341608431);
    public static EmoteUiMetaDataBatch5Entry UiMetaDataHowdy { get; } = new(
        PackageName: "DA_UIMetaData_Emote_Howdy",
        AssetPath: "/Game/Pioneer/Items/Emotes/Howdy/DA_UIMetaData_Emote_Howdy",
        ExportName: "UIEmoteMetaDataItem_0",
        PersistenceDataAssetPath: null,
        TextNamespace: "/Game/Pioneer/UI/Localization/ST_Emotes.ST_Emotes",
        TextKey: "ID_EMOTES_HOWDY",
        IconPath: "/Game/Pioneer/Items/Emotes/Howdy/T_UI_Icon_Emote_Howdy.T_UI_Icon_Emote_Howdy",
        OuterDecodeError: UiMetaDataError);
    public static EmoteItemBatch5Entry EmoteHowl00 { get; } = new(
        PackageName: "DA_Emote_Howl_00",
        AssetPath: "/Game/Pioneer/Items/Emotes/Howl_00/DA_Emote_Howl_00",
        EmoteTypeTag: null,
        HighestAllowedLocoMode: 2,
        AllowInCrouch: false,
        BlockShooting: null,
        AlwaysSubtle: null,
        AlwaysLoud: true,
        Duration: 3.5d,
        DialogueTag: "DialogueBucket.Any.Emote.Howl",
        DialogueDelay: 0.69999999999999996d,
        AnimTag: "Animation.Emote.Upperbody",
        IsLooping: null,
        IsFullbody: null,
        AnimationDataPath: null,
        PersistenceDataAssetPath: null,
        Tags: ["CharacterExpression.ItemType.Action.Emote", "Online.Release.1.13"],
        DevelopmentAvailability: 2);
    public static EmotePersistenceBatch5Entry PersistenceHowl00 { get; } = new(
        PackageName: "DA_Persistence_Emote_Howl_00",
        AssetPath: "/Game/Pioneer/Items/Emotes/Howl_00/DA_Persistence_Emote_Howl_00",
        IdentifierTag: "Online.Item.Emote.Howl_00",
        AssetId: 925016844);
    public static EmoteUiMetaDataBatch5Entry UiMetaDataHowl00 { get; } = new(
        PackageName: "DA_UIMetaData_Emote_Howl_00",
        AssetPath: "/Game/Pioneer/Items/Emotes/Howl_00/DA_UIMetaData_Emote_Howl_00",
        ExportName: "UIEmoteMetaDataItem_0",
        PersistenceDataAssetPath: null,
        TextNamespace: "/Game/Pioneer/UI/Localization/ST_Emotes.ST_Emotes",
        TextKey: "ID_EMOTES_HOWL_00",
        IconPath: "/Game/Pioneer/Items/Emotes/Howl_00/T_UI_Icon_Emote_Howl_00.T_UI_Icon_Emote_Howl_00",
        OuterDecodeError: UiMetaDataError);
    public static EmoteItemBatch5Entry EmoteHuntsman00 { get; } = new(
        PackageName: "DA_Emote_Huntsman_00",
        AssetPath: "/Game/Pioneer/Items/Emotes/Huntsman_00/DA_Emote_Huntsman_00",
        EmoteTypeTag: null,
        HighestAllowedLocoMode: null,
        AllowInCrouch: false,
        BlockShooting: null,
        AlwaysSubtle: null,
        AlwaysLoud: null,
        Duration: 7d,
        DialogueTag: null,
        DialogueDelay: null,
        AnimTag: "Animation.Emote.Fullbody",
        IsLooping: null,
        IsFullbody: true,
        AnimationDataPath: null,
        PersistenceDataAssetPath: null,
        Tags: ["CharacterExpression.ItemType.Action.Emote", "Online.Release.1.13"],
        DevelopmentAvailability: 2);
    public static EmotePersistenceBatch5Entry PersistenceHuntsman00 { get; } = new(
        PackageName: "DA_Persistence_Emote_Huntsman_00",
        AssetPath: "/Game/Pioneer/Items/Emotes/Huntsman_00/DA_Persistence_Emote_Huntsman_00",
        IdentifierTag: "Online.Item.Emote.Huntsman_00",
        AssetId: -300242042);
    public static EmoteUiMetaDataBatch5Entry UiMetaDataHuntsman00 { get; } = new(
        PackageName: "DA_UIMetaData_Emote_Huntsman_00",
        AssetPath: "/Game/Pioneer/Items/Emotes/Huntsman_00/DA_UIMetaData_Emote_Huntsman_00",
        ExportName: "UIEmoteMetaDataItem_0",
        PersistenceDataAssetPath: null,
        TextNamespace: "/Game/Pioneer/UI/Localization/ST_Emotes.ST_Emotes",
        TextKey: "ID_EMOTES_HUNTSMAN_00",
        IconPath: "/Game/Pioneer/Items/Emotes/Huntsman_00/T_UI_Icon_Emote_Huntsman_00.T_UI_Icon_Emote_Huntsman_00",
        OuterDecodeError: UiMetaDataError);
    public static EmoteItemBatch5Entry EmoteISeeYou { get; } = new(
        PackageName: "DA_Emote_ISeeYou",
        AssetPath: "/Game/Pioneer/Items/Emotes/ISeeYou/DA_Emote_ISeeYou",
        EmoteTypeTag: null,
        HighestAllowedLocoMode: 3,
        AllowInCrouch: null,
        BlockShooting: false,
        AlwaysSubtle: null,
        AlwaysLoud: null,
        Duration: 2.7000000000000002d,
        DialogueTag: null,
        DialogueDelay: null,
        AnimTag: "Animation.Emote.Upperbody",
        IsLooping: null,
        IsFullbody: null,
        AnimationDataPath: null,
        PersistenceDataAssetPath: null,
        Tags: ["CharacterExpression.ItemType.Action.Emote", "Online.Release.Base"],
        DevelopmentAvailability: 2);
    public static EmotePersistenceBatch5Entry PersistenceISeeYou { get; } = new(
        PackageName: "DA_Persistence_Emote_ISeeYou",
        AssetPath: "/Game/Pioneer/Items/Emotes/ISeeYou/DA_Persistence_Emote_ISeeYou",
        IdentifierTag: "Online.Item.Emote.ISeeYou",
        AssetId: 63564946);
    public static IReadOnlyList<EmoteItemBatch5Entry> EmoteEntries { get; } =
    [
        EmoteFlirtyGreeting,
        EmoteGreet,
        EmoteHitChest00,
        EmoteHowdy,
        EmoteHowl00,
        EmoteHuntsman00,
        EmoteISeeYou,
    ];

    public static IReadOnlyList<EmotePersistenceBatch5Entry> PersistenceEntries { get; } =
    [
        PersistenceFlingCoin00,
        PersistenceFlirtyGreeting,
        PersistenceGoTeam,
        PersistenceGreet,
        PersistenceHeart,
        PersistenceHeelClick,
        PersistenceHitChest00,
        PersistenceHowdy,
        PersistenceHowl00,
        PersistenceHuntsman00,
        PersistenceISeeYou,
    ];

    public static IReadOnlyList<EmoteUiMetaDataBatch5Entry> UiMetaDataEntries { get; } =
    [
        UiMetaDataFlingCoin00,
        UiMetaDataFlirtyGreeting,
        UiMetaDataGreet,
        UiMetaDataHitChest00,
        UiMetaDataHowdy,
        UiMetaDataHowl00,
        UiMetaDataHuntsman00,
    ];
}
