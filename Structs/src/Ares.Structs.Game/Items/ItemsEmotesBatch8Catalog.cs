namespace Ares.Structs.Game.Items;

public sealed record EmoteItemBatch8Entry(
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

public sealed record EmotePersistenceBatch8Entry(
    string PackageName,
    string AssetPath,
    string IdentifierTag,
    int AssetId);

public sealed record EmoteUiMetaDataBatch8Entry(
    string PackageName,
    string AssetPath,
    string ExportName,
    string? PersistenceDataAssetPath,
    string? TextNamespace,
    string? TextKey,
    string? IconPath,
    string OuterDecodeError);

public static class ItemsEmotesBatch8Catalog
{
    private const string UiMetaDataError = "No property chain is known for /Script/EmbarkUI.UIMetaDataAsset";

    public static EmoteUiMetaDataBatch8Entry UiMetaDataRightOn { get; } = new(
        PackageName: "DA_UIMetaData_Emote_RightOn",
        AssetPath: "/Game/Pioneer/Items/Emotes/RightOn/DA_UIMetaData_Emote_RightOn",
        ExportName: "UIEmoteMetaDataItem_0",
        PersistenceDataAssetPath: null,
        TextNamespace: "/Game/Pioneer/UI/Localization/ST_Emotes.ST_Emotes",
        TextKey: "ID_EMOTES_RIGHTON",
        IconPath: "/Game/Pioneer/Items/Emotes/RightOn/T_UI_Icon_Emote_RightOn.T_UI_Icon_Emote_RightOn",
        OuterDecodeError: UiMetaDataError);
    public static EmoteItemBatch8Entry EmoteRiverDance { get; } = new(
        PackageName: "DA_Emote_RiverDance",
        AssetPath: "/Game/Pioneer/Items/Emotes/RiverDance/DA_Emote_RiverDance",
        EmoteTypeTag: null,
        HighestAllowedLocoMode: null,
        AllowInCrouch: false,
        BlockShooting: null,
        AlwaysSubtle: true,
        AlwaysLoud: null,
        Duration: 0d,
        DialogueTag: "DialogueBucket.Any.Emote.RiverDance",
        DialogueDelay: 0.29999999999999999d,
        AnimTag: "Animation.Emote.Fullbody.Dance",
        IsLooping: true,
        IsFullbody: true,
        AnimationDataPath: null,
        PersistenceDataAssetPath: null,
        Tags: ["CharacterExpression.ItemType.Action.Emote", "Online.Release.1.26"],
        DevelopmentAvailability: 2);
    public static EmotePersistenceBatch8Entry PersistenceRiverDance { get; } = new(
        PackageName: "DA_Persistence_Emote_RiverDance",
        AssetPath: "/Game/Pioneer/Items/Emotes/RiverDance/DA_Persistence_Emote_RiverDance",
        IdentifierTag: "Online.Item.Emote.RiverDance",
        AssetId: 982910925);
    public static EmoteUiMetaDataBatch8Entry UiMetaDataRiverDance { get; } = new(
        PackageName: "DA_UIMetaData_Emote_RiverDance",
        AssetPath: "/Game/Pioneer/Items/Emotes/RiverDance/DA_UIMetaData_Emote_RiverDance",
        ExportName: "UIEmoteMetaDataItem_0",
        PersistenceDataAssetPath: null,
        TextNamespace: "/Game/Pioneer/UI/Localization/ST_Emotes.ST_Emotes",
        TextKey: "ID_EMOTES_RIVERDANCE",
        IconPath: "/Game/Pioneer/Items/Emotes/RiverDance/T_UI_Icon_Emote_RiverDance.T_UI_Icon_Emote_RiverDance",
        OuterDecodeError: UiMetaDataError);
    public static EmoteItemBatch8Entry EmoteSalute { get; } = new(
        PackageName: "DA_Emote_Salute",
        AssetPath: "/Game/Pioneer/Items/Emotes/Salute/DA_Emote_Salute",
        EmoteTypeTag: null,
        HighestAllowedLocoMode: null,
        AllowInCrouch: false,
        BlockShooting: null,
        AlwaysSubtle: null,
        AlwaysLoud: null,
        Duration: 5.5d,
        DialogueTag: null,
        DialogueDelay: null,
        AnimTag: "Animation.Emote.Fullbody",
        IsLooping: null,
        IsFullbody: true,
        AnimationDataPath: null,
        PersistenceDataAssetPath: null,
        Tags: ["CharacterExpression.ItemType.Action.Emote", "Online.Release.1.7"],
        DevelopmentAvailability: 2);
    public static EmotePersistenceBatch8Entry PersistenceSalute { get; } = new(
        PackageName: "DA_Persistence_Emote_Salute",
        AssetPath: "/Game/Pioneer/Items/Emotes/Salute/DA_Persistence_Emote_Salute",
        IdentifierTag: "Online.Item.Emote.Salute",
        AssetId: 1936179156);
    public static EmoteUiMetaDataBatch8Entry UiMetaDataSalute { get; } = new(
        PackageName: "DA_UIMetaData_Emote_Salute",
        AssetPath: "/Game/Pioneer/Items/Emotes/Salute/DA_UIMetaData_Emote_Salute",
        ExportName: "UIEmoteMetaDataItem_0",
        PersistenceDataAssetPath: null,
        TextNamespace: "/Game/Pioneer/UI/Localization/ST_Emotes.ST_Emotes",
        TextKey: "ID_EMOTES_SALUTE",
        IconPath: "/Game/Pioneer/Items/Emotes/Salute/T_UI_Icon_Emote_Salute.T_UI_Icon_Emote_Salute",
        OuterDecodeError: UiMetaDataError);
    public static EmotePersistenceBatch8Entry PersistenceSaluteQuick { get; } = new(
        PackageName: "DA_Persistence_Emote_SaluteQuick",
        AssetPath: "/Game/Pioneer/Items/Emotes/SaluteQuick/DA_Persistence_Emote_SaluteQuick",
        IdentifierTag: "Online.Item.Emote.SaluteQuick",
        AssetId: 1836323255);
    public static EmotePersistenceBatch8Entry PersistenceScoutAhead00 { get; } = new(
        PackageName: "DA_Persistence_Emote_ScoutAhead_00",
        AssetPath: "/Game/Pioneer/Items/Emotes/ScoutAhead_00/DA_Persistence_Emote_ScoutAhead_00",
        IdentifierTag: "Online.Item.Emote.ScoutAhead_00",
        AssetId: 1324234344);
    public static EmoteItemBatch8Entry EmoteScoutAhead01 { get; } = new(
        PackageName: "DA_Emote_ScoutAhead_01",
        AssetPath: "/Game/Pioneer/Items/Emotes/ScoutAhead_01/DA_Emote_ScoutAhead_01",
        EmoteTypeTag: null,
        HighestAllowedLocoMode: 1,
        AllowInCrouch: null,
        BlockShooting: false,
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
    public static EmotePersistenceBatch8Entry PersistenceScoutAhead01 { get; } = new(
        PackageName: "DA_Persistence_Emote_ScoutAhead_01",
        AssetPath: "/Game/Pioneer/Items/Emotes/ScoutAhead_01/DA_Persistence_Emote_ScoutAhead_01",
        IdentifierTag: "Online.Item.Emote.ScoutAhead_01",
        AssetId: -1739608943);
    public static EmoteUiMetaDataBatch8Entry UiMetaDataScoutAhead01 { get; } = new(
        PackageName: "DA_UIMetaData_Emote_ScoutAhead_01",
        AssetPath: "/Game/Pioneer/Items/Emotes/ScoutAhead_01/DA_UIMetaData_Emote_ScoutAhead_01",
        ExportName: "UIEmoteMetaDataItem_0",
        PersistenceDataAssetPath: null,
        TextNamespace: "/Game/Pioneer/UI/Localization/ST_Emotes.ST_Emotes",
        TextKey: "ID_EMOTES_SCOUTAHEAD00",
        IconPath: "/Game/Pioneer/Items/Emotes/ScoutAhead_01/T_UI_Icon_Emote_ScoutAhead_01.T_UI_Icon_Emote_ScoutAhead_01",
        OuterDecodeError: UiMetaDataError);
    public static EmotePersistenceBatch8Entry PersistenceShotInChest { get; } = new(
        PackageName: "DA_Persistence_Emote_ShotInChest",
        AssetPath: "/Game/Pioneer/Items/Emotes/ShotInChest/DA_Persistence_Emote_ShotInChest",
        IdentifierTag: "Online.Item.Emote.ShotInChest",
        AssetId: 1387049678);
    public static EmotePersistenceBatch8Entry PersistenceShovelDirt00 { get; } = new(
        PackageName: "DA_Persistence_Emote_ShovelDirt_00",
        AssetPath: "/Game/Pioneer/Items/Emotes/ShovelDirt_00/DA_Persistence_Emote_ShovelDirt_00",
        IdentifierTag: "Online.Item.Emote.ShovelDirt_00",
        AssetId: -1172406501);
    public static EmoteItemBatch8Entry EmoteSlitThroat00 { get; } = new(
        PackageName: "DA_Emote_SlitThroat_00",
        AssetPath: "/Game/Pioneer/Items/Emotes/SlitThroat_00/DA_Emote_SlitThroat_00",
        EmoteTypeTag: null,
        HighestAllowedLocoMode: 3,
        AllowInCrouch: null,
        BlockShooting: false,
        AlwaysSubtle: null,
        AlwaysLoud: null,
        Duration: 3.2400000000000002d,
        DialogueTag: null,
        DialogueDelay: null,
        AnimTag: "Animation.Emote.Upperbody",
        IsLooping: null,
        IsFullbody: null,
        AnimationDataPath: null,
        PersistenceDataAssetPath: null,
        Tags: ["CharacterExpression.ItemType.Action.Emote", "Online.Release.1.7"],
        DevelopmentAvailability: 2);
    public static EmotePersistenceBatch8Entry PersistenceSlitThroat00 { get; } = new(
        PackageName: "DA_Persistence_Emote_SlitThroat_00",
        AssetPath: "/Game/Pioneer/Items/Emotes/SlitThroat_00/DA_Persistence_Emote_SlitThroat_00",
        IdentifierTag: "Online.Item.Emote.SlitThroat_00",
        AssetId: 708946708);
    public static EmoteUiMetaDataBatch8Entry UiMetaDataSlitThroat00 { get; } = new(
        PackageName: "DA_UIMetaData_Emote_SlitThroat_00",
        AssetPath: "/Game/Pioneer/Items/Emotes/SlitThroat_00/DA_UIMetaData_Emote_SlitThroat_00",
        ExportName: "UIEmoteMetaDataItem_0",
        PersistenceDataAssetPath: null,
        TextNamespace: "/Game/Pioneer/UI/Localization/ST_Emotes.ST_Emotes",
        TextKey: "ID_EMOTES_SLITTHROAT_00",
        IconPath: "/Game/Pioneer/Items/Emotes/SlitThroat_00/T_UI_Icon_Emote_SlitThroat_00.T_UI_Icon_Emote_SlitThroat_00",
        OuterDecodeError: UiMetaDataError);
    public static EmotePersistenceBatch8Entry PersistenceSloppySalute { get; } = new(
        PackageName: "DA_Persistence_Emote_SloppySalute",
        AssetPath: "/Game/Pioneer/Items/Emotes/SloppySalute/DA_Persistence_Emote_SloppySalute",
        IdentifierTag: "Online.Item.Emote.SloppySalute",
        AssetId: 349101777);
    public static EmoteItemBatch8Entry EmoteSlowDance { get; } = new(
        PackageName: "DA_Emote_SlowDance",
        AssetPath: "/Game/Pioneer/Items/Emotes/SlowDance/DA_Emote_SlowDance",
        EmoteTypeTag: null,
        HighestAllowedLocoMode: null,
        AllowInCrouch: false,
        BlockShooting: null,
        AlwaysSubtle: null,
        AlwaysLoud: null,
        Duration: 0d,
        DialogueTag: "DialogueBucket.Any.EmoteDance",
        DialogueDelay: 0.29999999999999999d,
        AnimTag: "Animation.Emote.Fullbody.Dance",
        IsLooping: true,
        IsFullbody: true,
        AnimationDataPath: null,
        PersistenceDataAssetPath: null,
        Tags: ["CharacterExpression.ItemType.Action.Emote", "Online.Release.1.26"],
        DevelopmentAvailability: 2);
    public static EmotePersistenceBatch8Entry PersistenceSlowDance { get; } = new(
        PackageName: "DA_Persistence_Emote_SlowDance",
        AssetPath: "/Game/Pioneer/Items/Emotes/SlowDance/DA_Persistence_Emote_SlowDance",
        IdentifierTag: "Online.Item.Emote.SlowDance",
        AssetId: 582365160);
    public static EmoteUiMetaDataBatch8Entry UiMetaDataSlowDance { get; } = new(
        PackageName: "DA_UIMetaData_Emote_SlowDance",
        AssetPath: "/Game/Pioneer/Items/Emotes/SlowDance/DA_UIMetaData_Emote_SlowDance",
        ExportName: "UIEmoteMetaDataItem_0",
        PersistenceDataAssetPath: null,
        TextNamespace: "/Game/Pioneer/UI/Localization/ST_Emotes.ST_Emotes",
        TextKey: "ID_EMOTES_SLOWDANCE",
        IconPath: "/Game/Pioneer/Items/Emotes/SlowDance/T_UI_Icon_Emote_SlowDance.T_UI_Icon_Emote_SlowDance",
        OuterDecodeError: UiMetaDataError);
    public static EmoteItemBatch8Entry EmoteSmelly { get; } = new(
        PackageName: "DA_Emote_Smelly",
        AssetPath: "/Game/Pioneer/Items/Emotes/Smelly/DA_Emote_Smelly",
        EmoteTypeTag: null,
        HighestAllowedLocoMode: 2,
        AllowInCrouch: null,
        BlockShooting: false,
        AlwaysSubtle: true,
        AlwaysLoud: null,
        Duration: 5.7999999999999998d,
        DialogueTag: "DialogueBucket.Any.Emote.Smelly",
        DialogueDelay: null,
        AnimTag: "Animation.Emote.Upperbody",
        IsLooping: null,
        IsFullbody: null,
        AnimationDataPath: null,
        PersistenceDataAssetPath: null,
        Tags: ["CharacterExpression.ItemType.Action.Emote", "Online.Release.2.0"],
        DevelopmentAvailability: 2);
    public static EmotePersistenceBatch8Entry PersistenceSmelly { get; } = new(
        PackageName: "DA_Persistence_Emote_Smelly",
        AssetPath: "/Game/Pioneer/Items/Emotes/Smelly/DA_Persistence_Emote_Smelly",
        IdentifierTag: "Online.Item.Emote.Smelly",
        AssetId: -140458547);
    public static EmoteUiMetaDataBatch8Entry UiMetaDataSmelly { get; } = new(
        PackageName: "DA_UIMetaData_Emote_Smelly",
        AssetPath: "/Game/Pioneer/Items/Emotes/Smelly/DA_UIMetaData_Emote_Smelly",
        ExportName: "UIEmoteMetaDataItem_0",
        PersistenceDataAssetPath: null,
        TextNamespace: "/Game/Pioneer/UI/Localization/ST_Emotes.ST_Emotes",
        TextKey: "ID_EMOTES_SMELLY",
        IconPath: "/Game/Pioneer/Items/Emotes/Smelly/T_UI_Icon_Emote_Smelly_A.T_UI_Icon_Emote_Smelly_A",
        OuterDecodeError: UiMetaDataError);
    public static EmoteItemBatch8Entry EmoteSmellyArmpit { get; } = new(
        PackageName: "DA_Emote_SmellyArmpit",
        AssetPath: "/Game/Pioneer/Items/Emotes/SmellyArmpit/DA_Emote_SmellyArmpit",
        EmoteTypeTag: null,
        HighestAllowedLocoMode: 2,
        AllowInCrouch: false,
        BlockShooting: false,
        AlwaysSubtle: true,
        AlwaysLoud: null,
        Duration: 6.04d,
        DialogueTag: "DialogueBucket.Any.Emote.SmellyArmpit",
        DialogueDelay: 0.25d,
        AnimTag: "Animation.Emote.Upperbody",
        IsLooping: null,
        IsFullbody: null,
        AnimationDataPath: null,
        PersistenceDataAssetPath: null,
        Tags: ["CharacterExpression.ItemType.Action.Emote", "Online.Release.1.7"],
        DevelopmentAvailability: 2);
    public static IReadOnlyList<EmoteItemBatch8Entry> EmoteEntries { get; } =
    [
        EmoteRiverDance,
        EmoteSalute,
        EmoteScoutAhead01,
        EmoteSlitThroat00,
        EmoteSlowDance,
        EmoteSmelly,
        EmoteSmellyArmpit,
    ];

    public static IReadOnlyList<EmotePersistenceBatch8Entry> PersistenceEntries { get; } =
    [
        PersistenceRiverDance,
        PersistenceSalute,
        PersistenceSaluteQuick,
        PersistenceScoutAhead00,
        PersistenceScoutAhead01,
        PersistenceShotInChest,
        PersistenceShovelDirt00,
        PersistenceSlitThroat00,
        PersistenceSloppySalute,
        PersistenceSlowDance,
        PersistenceSmelly,
    ];

    public static IReadOnlyList<EmoteUiMetaDataBatch8Entry> UiMetaDataEntries { get; } =
    [
        UiMetaDataRightOn,
        UiMetaDataRiverDance,
        UiMetaDataSalute,
        UiMetaDataScoutAhead01,
        UiMetaDataSlitThroat00,
        UiMetaDataSlowDance,
        UiMetaDataSmelly,
    ];
}
