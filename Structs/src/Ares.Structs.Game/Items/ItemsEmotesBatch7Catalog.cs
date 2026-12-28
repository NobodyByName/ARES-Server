namespace Ares.Structs.Game.Items;

public sealed record EmoteItemBatch7Entry(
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

public sealed record EmotePersistenceBatch7Entry(
    string PackageName,
    string AssetPath,
    string IdentifierTag,
    int AssetId);

public sealed record EmoteUiMetaDataBatch7Entry(
    string PackageName,
    string AssetPath,
    string ExportName,
    string? PersistenceDataAssetPath,
    string? TextNamespace,
    string? TextKey,
    string? IconPath,
    string OuterDecodeError);

public static class ItemsEmotesBatch7Catalog
{
    private const string UiMetaDataError = "No property chain is known for /Script/EmbarkUI.UIMetaDataAsset";

    public static EmoteItemBatch7Entry EmotePatOnShoulder { get; } = new(
        PackageName: "DA_Emote_PatOnShoulder",
        AssetPath: "/Game/Pioneer/Items/Emotes/PatOnShoulder/DA_Emote_PatOnShoulder",
        EmoteTypeTag: null,
        HighestAllowedLocoMode: 2,
        AllowInCrouch: null,
        BlockShooting: null,
        AlwaysSubtle: true,
        AlwaysLoud: null,
        Duration: 3.7999999999999998d,
        DialogueTag: "DialogueBucket.Any.Emote.PatOnShoulder",
        DialogueDelay: 0.5d,
        AnimTag: "Animation.Emote.Upperbody",
        IsLooping: null,
        IsFullbody: null,
        AnimationDataPath: null,
        PersistenceDataAssetPath: null,
        Tags: ["CharacterExpression.ItemType.Action.Emote", "Online.Release.2.9"],
        DevelopmentAvailability: 2);
    public static EmotePersistenceBatch7Entry PersistencePatOnShoulder { get; } = new(
        PackageName: "DA_Persistence_Emote_PatOnShoulder",
        AssetPath: "/Game/Pioneer/Items/Emotes/PatOnShoulder/DA_Persistence_Emote_PatOnShoulder",
        IdentifierTag: "Online.Item.Emote.PatOnShoulder",
        AssetId: 1358413940);
    public static EmoteUiMetaDataBatch7Entry UiMetaDataPatOnShoulder { get; } = new(
        PackageName: "DA_UIMetaData_Emote_PatOnShoulder",
        AssetPath: "/Game/Pioneer/Items/Emotes/PatOnShoulder/DA_UIMetaData_Emote_PatOnShoulder",
        ExportName: "UIEmoteMetaDataItem_0",
        PersistenceDataAssetPath: null,
        TextNamespace: "/Game/Pioneer/UI/Localization/ST_Emotes.ST_Emotes",
        TextKey: "ID_EMOTES_PATONSHOULDER",
        IconPath: "/Game/Pioneer/Items/Emotes/PatOnShoulder/T_UI_Icon_Emote_PatOnShoulder.T_UI_Icon_Emote_PatOnShoulder",
        OuterDecodeError: UiMetaDataError);
    public static EmoteItemBatch7Entry EmotePeace { get; } = new(
        PackageName: "DA_Emote_Peace",
        AssetPath: "/Game/Pioneer/Items/Emotes/Peace/DA_Emote_Peace",
        EmoteTypeTag: null,
        HighestAllowedLocoMode: 3,
        AllowInCrouch: null,
        BlockShooting: false,
        AlwaysSubtle: null,
        AlwaysLoud: null,
        Duration: 3.2200000000000002d,
        DialogueTag: "DialogueBucket.Any.Emote.Peace",
        DialogueDelay: 0.80000000000000004d,
        AnimTag: "Animation.Emote.Upperbody.Greet",
        IsLooping: null,
        IsFullbody: null,
        AnimationDataPath: null,
        PersistenceDataAssetPath: null,
        Tags: ["CharacterExpression.ItemType.Action.Emote", "Online.Release.1.26"],
        DevelopmentAvailability: 2);
    public static EmotePersistenceBatch7Entry PersistencePeace { get; } = new(
        PackageName: "DA_Persistence_Emote_Peace",
        AssetPath: "/Game/Pioneer/Items/Emotes/Peace/DA_Persistence_Emote_Peace",
        IdentifierTag: "Online.Item.Emote.Peace",
        AssetId: -922026955);
    public static EmoteUiMetaDataBatch7Entry UiMetaDataPeace { get; } = new(
        PackageName: "DA_UIMetaData_Emote_Peace",
        AssetPath: "/Game/Pioneer/Items/Emotes/Peace/DA_UIMetaData_Emote_Peace",
        ExportName: "UIEmoteMetaDataItem_0",
        PersistenceDataAssetPath: null,
        TextNamespace: "/Game/Pioneer/UI/Localization/ST_Emotes.ST_Emotes",
        TextKey: "ID_EMOTES_PEACE",
        IconPath: "/Game/Pioneer/Items/Emotes/Peace/T_UI_Icon_Emote_Peace.T_UI_Icon_Emote_Peace",
        OuterDecodeError: UiMetaDataError);
    public static EmotePersistenceBatch7Entry PersistencePetScrappy { get; } = new(
        PackageName: "DA_Persistence_Emote_PetScrappy",
        AssetPath: "/Game/Pioneer/Items/Emotes/PetScrappy/DA_Persistence_Emote_PetScrappy",
        IdentifierTag: "Online.Item.Emote.PetScrappy",
        AssetId: 1855097177);
    public static EmoteItemBatch7Entry EmotePlantSmallFlag { get; } = new(
        PackageName: "DA_Emote_PlantSmallFlag",
        AssetPath: "/Game/Pioneer/Items/Emotes/PlantSmallFlag/DA_Emote_PlantSmallFlag",
        EmoteTypeTag: null,
        HighestAllowedLocoMode: null,
        AllowInCrouch: false,
        BlockShooting: null,
        AlwaysSubtle: null,
        AlwaysLoud: null,
        Duration: 9.5d,
        DialogueTag: null,
        DialogueDelay: null,
        AnimTag: null,
        IsLooping: null,
        IsFullbody: true,
        AnimationDataPath: null,
        PersistenceDataAssetPath: null,
        Tags: ["CharacterExpression.ItemType.Action.Emote", "Online.Release.1.7"],
        DevelopmentAvailability: 2);
    public static EmotePersistenceBatch7Entry PersistencePlantSmallFlag { get; } = new(
        PackageName: "DA_Persistence_Emote_PlantSmallFlag",
        AssetPath: "/Game/Pioneer/Items/Emotes/PlantSmallFlag/DA_Persistence_Emote_PlantSmallFlag",
        IdentifierTag: "Online.Item.Emote.PlantSmallFlag",
        AssetId: 186997349);
    public static EmoteUiMetaDataBatch7Entry UiMetaDataPlantSmallFlag { get; } = new(
        PackageName: "DA_UIMetaData_Emote_PlantSmallFlag",
        AssetPath: "/Game/Pioneer/Items/Emotes/PlantSmallFlag/DA_UIMetaData_Emote_PlantSmallFlag",
        ExportName: "UIEmoteMetaDataItem_0",
        PersistenceDataAssetPath: null,
        TextNamespace: "/Game/Pioneer/UI/Localization/ST_Emotes.ST_Emotes",
        TextKey: "ID_EMOTES_PLACEFLAG",
        IconPath: "/Game/Pioneer/Items/Emotes/PlantSmallFlag/T_UI_Icon_Emote_PlantSmallFlag.T_UI_Icon_Emote_PlantSmallFlag",
        OuterDecodeError: UiMetaDataError);
    public static EmotePersistenceBatch7Entry PersistencePlayerWasHereSpray { get; } = new(
        PackageName: "DA_Persistence_Emote_PlayerWasHereSpray",
        AssetPath: "/Game/Pioneer/Items/Emotes/PlayerWasHereSpray/DA_Persistence_Emote_PlayerWasHereSpray",
        IdentifierTag: "Online.Item.Emote.PlayerWasHere",
        AssetId: -545559436);
    public static EmoteItemBatch7Entry EmotePowerPose00 { get; } = new(
        PackageName: "DA_Emote_PowerPose_00",
        AssetPath: "/Game/Pioneer/Items/Emotes/PowerPose_00/DA_Emote_PowerPose_00",
        EmoteTypeTag: null,
        HighestAllowedLocoMode: 1,
        AllowInCrouch: false,
        BlockShooting: null,
        AlwaysSubtle: null,
        AlwaysLoud: null,
        Duration: 5.2999999999999998d,
        DialogueTag: null,
        DialogueDelay: null,
        AnimTag: "Animation.Emote.Fullbody",
        IsLooping: null,
        IsFullbody: true,
        AnimationDataPath: null,
        PersistenceDataAssetPath: null,
        Tags: ["CharacterExpression.ItemType.Action.Emote", "Online.Release.1.2"],
        DevelopmentAvailability: 2);
    public static EmotePersistenceBatch7Entry PersistencePowerPose00 { get; } = new(
        PackageName: "DA_Persistence_Emote_PowerPose_00",
        AssetPath: "/Game/Pioneer/Items/Emotes/PowerPose_00/DA_Persistence_Emote_PowerPose_00",
        IdentifierTag: "Online.Item.Emote.PowerPose_00",
        AssetId: -270221946);
    public static EmoteUiMetaDataBatch7Entry UiMetaDataPowerPose00 { get; } = new(
        PackageName: "DA_UIMetaData_Emote_PowerPose_00",
        AssetPath: "/Game/Pioneer/Items/Emotes/PowerPose_00/DA_UIMetaData_Emote_PowerPose_00",
        ExportName: "UIEmoteMetaDataItem_0",
        PersistenceDataAssetPath: null,
        TextNamespace: "/Game/Pioneer/UI/Localization/ST_Emotes.ST_Emotes",
        TextKey: "ID_EMOTES_POWERPOSE00",
        IconPath: "/Game/Pioneer/Items/Emotes/PowerPose_00/T_UI_Icon_Emote_PowerPose_00.T_UI_Icon_Emote_PowerPose_00",
        OuterDecodeError: UiMetaDataError);
    public static EmoteItemBatch7Entry EmotePunchHands { get; } = new(
        PackageName: "DA_Emote_PunchHands",
        AssetPath: "/Game/Pioneer/Items/Emotes/PunchHands/DA_Emote_PunchHands",
        EmoteTypeTag: null,
        HighestAllowedLocoMode: null,
        AllowInCrouch: false,
        BlockShooting: null,
        AlwaysSubtle: null,
        AlwaysLoud: null,
        Duration: 2.5d,
        DialogueTag: null,
        DialogueDelay: null,
        AnimTag: "Animation.Emote.Fullbody",
        IsLooping: null,
        IsFullbody: true,
        AnimationDataPath: null,
        PersistenceDataAssetPath: null,
        Tags: ["CharacterExpression.ItemType.Action.Emote", "Online.Release.Base"],
        DevelopmentAvailability: 2);
    public static EmotePersistenceBatch7Entry PersistencePunchHands { get; } = new(
        PackageName: "DA_Persistence_Emote_PunchHands",
        AssetPath: "/Game/Pioneer/Items/Emotes/PunchHands/DA_Persistence_Emote_PunchHands",
        IdentifierTag: "Online.Item.Emote.PunchHands",
        AssetId: 215376868);
    public static EmoteUiMetaDataBatch7Entry UiMetaDataPunchHands { get; } = new(
        PackageName: "DA_UIMetaData_Emote_PunchHands",
        AssetPath: "/Game/Pioneer/Items/Emotes/PunchHands/DA_UIMetaData_Emote_PunchHands",
        ExportName: "UIEmoteMetaDataItem_0",
        PersistenceDataAssetPath: null,
        TextNamespace: "/Game/Pioneer/UI/Localization/ST_Emotes.ST_Emotes",
        TextKey: "ID_EMOTES_PUNCHHANDS",
        IconPath: "/Game/Pioneer/Items/Emotes/PunchHands/T_UI_Icon_Emote_PunchHands.T_UI_Icon_Emote_PunchHands",
        OuterDecodeError: UiMetaDataError);
    public static EmoteItemBatch7Entry EmoteReloadArms00 { get; } = new(
        PackageName: "DA_Emote_ReloadArms_00",
        AssetPath: "/Game/Pioneer/Items/Emotes/ReloadArms_00/DA_Emote_ReloadArms_00",
        EmoteTypeTag: null,
        HighestAllowedLocoMode: 2,
        AllowInCrouch: null,
        BlockShooting: null,
        AlwaysSubtle: null,
        AlwaysLoud: null,
        Duration: 4d,
        DialogueTag: null,
        DialogueDelay: null,
        AnimTag: "Animation.Emote.Upperbody",
        IsLooping: null,
        IsFullbody: null,
        AnimationDataPath: null,
        PersistenceDataAssetPath: null,
        Tags: ["CharacterExpression.ItemType.Action.Emote", "Online.Release.1.36"],
        DevelopmentAvailability: 2);
    public static EmotePersistenceBatch7Entry PersistenceReloadArms00 { get; } = new(
        PackageName: "DA_Persistence_Emote_ReloadArms_00",
        AssetPath: "/Game/Pioneer/Items/Emotes/ReloadArms_00/DA_Persistence_Emote_ReloadArms_00",
        IdentifierTag: "Online.Item.Emote.ReloadArms_00",
        AssetId: -1956270476);
    public static EmoteUiMetaDataBatch7Entry UiMetaDataReloadArms00 { get; } = new(
        PackageName: "DA_UIMetaData_Emote_ReloadArms_00",
        AssetPath: "/Game/Pioneer/Items/Emotes/ReloadArms_00/DA_UIMetaData_Emote_ReloadArms_00",
        ExportName: "UIEmoteMetaDataItem_0",
        PersistenceDataAssetPath: null,
        TextNamespace: "/Game/Pioneer/UI/Localization/ST_Emotes.ST_Emotes",
        TextKey: "ID_EMOTES_RELOADARMS00",
        IconPath: "/Game/Pioneer/Items/Emotes/ReloadArms_00/T_UI_Icon_Emote_ReloadArms_00.T_UI_Icon_Emote_ReloadArms_00",
        OuterDecodeError: UiMetaDataError);
    public static EmoteItemBatch7Entry EmoteRightHere00 { get; } = new(
        PackageName: "DA_Emote_RightHere_00",
        AssetPath: "/Game/Pioneer/Items/Emotes/RightHere_00/DA_Emote_RightHere_00",
        EmoteTypeTag: null,
        HighestAllowedLocoMode: null,
        AllowInCrouch: false,
        BlockShooting: null,
        AlwaysSubtle: null,
        AlwaysLoud: null,
        Duration: 4.5d,
        DialogueTag: null,
        DialogueDelay: null,
        AnimTag: "Animation.Emote.Fullbody",
        IsLooping: null,
        IsFullbody: true,
        AnimationDataPath: null,
        PersistenceDataAssetPath: null,
        Tags: ["CharacterExpression.ItemType.Action.Emote", "Online.Release.Base"],
        DevelopmentAvailability: 2);
    public static EmotePersistenceBatch7Entry PersistenceRightHere00 { get; } = new(
        PackageName: "DA_Persistence_Emote_RightHere_00",
        AssetPath: "/Game/Pioneer/Items/Emotes/RightHere_00/DA_Persistence_Emote_RightHere_00",
        IdentifierTag: "Online.Item.Emote.RightHere_00",
        AssetId: 1885643106);
    public static EmoteUiMetaDataBatch7Entry UiMetaDataRightHere00 { get; } = new(
        PackageName: "DA_UIMetaData_Emote_RightHere_00",
        AssetPath: "/Game/Pioneer/Items/Emotes/RightHere_00/DA_UIMetaData_Emote_RightHere_00",
        ExportName: "UIEmoteMetaDataItem_0",
        PersistenceDataAssetPath: null,
        TextNamespace: "/Game/Pioneer/UI/Localization/ST_Emotes.ST_Emotes",
        TextKey: "ID_EMOTES_RIGHTHERE00",
        IconPath: "/Game/Pioneer/Items/Emotes/RightHere_00/T_UI_Icon_Emote_RightHere_00.T_UI_Icon_Emote_RightHere_00",
        OuterDecodeError: UiMetaDataError);
    public static EmoteItemBatch7Entry EmoteRightOn { get; } = new(
        PackageName: "DA_Emote_RightOn",
        AssetPath: "/Game/Pioneer/Items/Emotes/RightOn/DA_Emote_RightOn",
        EmoteTypeTag: null,
        HighestAllowedLocoMode: 3,
        AllowInCrouch: null,
        BlockShooting: false,
        AlwaysSubtle: null,
        AlwaysLoud: null,
        Duration: 2.3999999999999999d,
        DialogueTag: "DialogueBucket.Any.Emote.RightOn",
        DialogueDelay: 0.69999999999999996d,
        AnimTag: "Animation.Emote.Upperbody.Greet",
        IsLooping: null,
        IsFullbody: null,
        AnimationDataPath: null,
        PersistenceDataAssetPath: null,
        Tags: ["CharacterExpression.ItemType.Action.Emote", "Online.Release.1.26"],
        DevelopmentAvailability: 2);
    public static EmotePersistenceBatch7Entry PersistenceRightOn { get; } = new(
        PackageName: "DA_Persistence_Emote_RightOn",
        AssetPath: "/Game/Pioneer/Items/Emotes/RightOn/DA_Persistence_Emote_RightOn",
        IdentifierTag: "Online.Item.Emote.RightOn",
        AssetId: -1976290323);
    public static IReadOnlyList<EmoteItemBatch7Entry> EmoteEntries { get; } =
    [
        EmotePatOnShoulder,
        EmotePeace,
        EmotePlantSmallFlag,
        EmotePowerPose00,
        EmotePunchHands,
        EmoteReloadArms00,
        EmoteRightHere00,
        EmoteRightOn,
    ];

    public static IReadOnlyList<EmotePersistenceBatch7Entry> PersistenceEntries { get; } =
    [
        PersistencePatOnShoulder,
        PersistencePeace,
        PersistencePetScrappy,
        PersistencePlantSmallFlag,
        PersistencePlayerWasHereSpray,
        PersistencePowerPose00,
        PersistencePunchHands,
        PersistenceReloadArms00,
        PersistenceRightHere00,
        PersistenceRightOn,
    ];

    public static IReadOnlyList<EmoteUiMetaDataBatch7Entry> UiMetaDataEntries { get; } =
    [
        UiMetaDataPatOnShoulder,
        UiMetaDataPeace,
        UiMetaDataPlantSmallFlag,
        UiMetaDataPowerPose00,
        UiMetaDataPunchHands,
        UiMetaDataReloadArms00,
        UiMetaDataRightHere00,
    ];
}
