using System.Collections.Immutable;

namespace Ares.Structs.Game.Emotes;

/// <summary>Decoded localized text reference on an emote UI metadata export.</summary>
public sealed record EmoteBatchNineLocalizedTextRecord(
    string? History,
    string? Namespace,
    string? Key,
    string? Source);

/// <summary>Decoded <c>AnimationData</c> record on an emote data export.</summary>
public sealed record EmoteBatchNineAnimationDataRecord(
    int? AnimSequenceImportIndex,
    string? ResolvedAnimSequencePath,
    string? AnimTagName);

/// <summary>Verified <c>ScriptImport:3a2e3362c240f94b</c> persistence export from <c>next-batch-items-emotes-9.json</c>.</summary>
public sealed record EmotePersistenceBatchNineDefinition(
    string PackagePath,
    int ExportIndex,
    string ExportName,
    string ClassImport,
    long SerialSize,
    bool ReadComplete,
    string? IdentifierTagName,
    long? AssetId);

/// <summary>Verified <c>ScriptImport:19ffb1aae356f055</c> UI metadata item export from <c>next-batch-items-emotes-9.json</c>.</summary>
public sealed record EmoteUiMetaDataItemBatchNineDefinition(
    string PackagePath,
    int ExportIndex,
    string ExportName,
    string ClassImport,
    long SerialSize,
    bool ReadComplete,
    int? PersistenceImportIndex,
    string? ResolvedPersistencePath,
    string? IconPath,
    EmoteBatchNineLocalizedTextRecord? Text);

/// <summary>Undecoded outer <c>/Script/EmbarkUI.UIMetaDataAsset</c> export preserved explicitly with <c>null</c> properties.</summary>
public sealed record EmoteUiMetaDataOuterBatchNineDefinition(
    string PackagePath,
    int ExportIndex,
    string ExportName,
    string ClassImport,
    long SerialSize,
    string SchemaStatus,
    string? DecodedProperties);

/// <summary>Verified <c>ScriptImport:65ec353dd6265fc</c> emote data export from <c>next-batch-items-emotes-9.json</c>.</summary>
public sealed record EmoteDataBatchNineDefinition(
    string PackagePath,
    int ExportIndex,
    string ExportName,
    string ClassImport,
    long SerialSize,
    bool ReadComplete,
    int? DevelopmentAvailability,
    int? HighestAllowedLocoMode,
    string? EmoteTypeTagName,
    bool? BlockShooting,
    bool? AllowInCrouch,
    double? Duration,
    double? DialogueDelay,
    string? DialogueTagName,
    EmoteBatchNineAnimationDataRecord? AnimationData,
    int? PersistenceImportIndex,
    string? ResolvedPersistencePath,
    ImmutableArray<string> Tags);

/// <summary>
/// Verified batch 9 items/emotes catalog extracted from cooked
/// <c>next-batch-items-emotes-9.json</c> (25 packages, 33 exports; 21 remaining).
/// </summary>
public static class ItemsEmotesBatchNineCatalog
{
    /// <summary>All 10 decoded persistence exports in batch 9.</summary>
    public static ImmutableArray<EmotePersistenceBatchNineDefinition> PersistenceAssets { get; } =
    [
        new("/Game/Pioneer/Items/Emotes/SmellyArmpit/DA_Persistence_Emote_SmellyArmpit", 0, "DA_Persistence_Emote_SmellyArmpit", "ScriptImport:3a2e3362c240f94b", 24, true, "Online.Item.Emote.SmellyArmpit", 1275837188),
        new("/Game/Pioneer/Items/Emotes/Sorry/DA_Persistence_Emote_Sorry", 0, "DA_Persistence_Emote_Sorry", "ScriptImport:3a2e3362c240f94b", 24, true, "Online.Item.Emote.Sorry", 1151095036),
        new("/Game/Pioneer/Items/Emotes/SpitInHands_00/DA_Persistence_Emote_SpitInHands_00", 0, "DA_Persistence_Emote_SpitInHands_00", "ScriptImport:3a2e3362c240f94b", 24, true, "Online.Item.Emote.SpitInHands_00", -292337301),
        new("/Game/Pioneer/Items/Emotes/Spray/DA_Persistence_Emote_Spray", 0, "DA_Persistence_Emote_Spray", "ScriptImport:3a2e3362c240f94b", 24, true, "Online.Item.Emote.Spray.Spray_01", -653314560),
        new("/Game/Pioneer/Items/Emotes/Squat/DA_Persistence_Emote_Squat", 0, "DA_Persistence_Emote_Squat", "ScriptImport:3a2e3362c240f94b", 24, true, "Online.Item.Emote.Squat", 1338292578),
        new("/Game/Pioneer/Items/Emotes/Stretching_00/DA_Persistence_Emote_Stretching_00", 0, "DA_Persistence_Emote_Stretching_00", "ScriptImport:3a2e3362c240f94b", 24, true, "Online.Item.Emote.Stretching_00", 1929193282),
        new("/Game/Pioneer/Items/Emotes/Stretching_01/DA_Persistence_Emote_Stretching_01", 0, "DA_Persistence_Emote_Stretching_01", "ScriptImport:3a2e3362c240f94b", 24, true, "Online.Item.Emote.Stretching_01", -1639787022),
        new("/Game/Pioneer/Items/Emotes/Stretching_02/DA_Persistence_Emote_Stretching_02", 0, "DA_Persistence_Emote_Stretching_02", "ScriptImport:3a2e3362c240f94b", 24, true, "Online.Item.Emote.Stretching_02", 348256746),
        new("/Game/Pioneer/Items/Emotes/TeamUp/DA_Persistence_Emote_TeamUp", 0, "DA_Persistence_Emote_TeamUp", "ScriptImport:3a2e3362c240f94b", 24, true, "Online.Item.Emote.TeamUp", 1977040370),
        new("/Game/Pioneer/Items/Emotes/Thank/DA_Persistence_Emote_Thank", 0, "DA_Persistence_Emote_Thank", "ScriptImport:3a2e3362c240f94b", 24, true, "Online.Item.Emote.Thank.Thank_01", 1560027855)
    ];

    /// <summary>All 8 decoded UI metadata item exports in batch 9.</summary>
    public static ImmutableArray<EmoteUiMetaDataItemBatchNineDefinition> UiMetaDataItems { get; } =
    [
        new("/Game/Pioneer/Items/Emotes/SmellyArmpit/DA_UIMetaData_Emote_SmellyArmpit", 0, "UIEmoteMetaDataItem_0", "ScriptImport:19ffb1aae356f055", 70, true, -8, null, "/Game/Pioneer/Items/Emotes/SmellyArmpit/T_UI_Icon_Emote_SmellyArmpit.T_UI_Icon_Emote_SmellyArmpit", new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_Emotes.ST_Emotes", "ID_EMOTES_SMELLYARMPIT", null)),
        new("/Game/Pioneer/Items/Emotes/Sorry/DA_UIMetaData_Emote_Sorry", 0, "UIEmoteMetaDataItem_0", "ScriptImport:19ffb1aae356f055", 63, true, -8, null, "/Game/Pioneer/UI/Assets/Images/Emotes/T_UI_Icon_Emote_Sorry.T_UI_Icon_Emote_Sorry", new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_Emotes.ST_Emotes", "ID_EMOTES_SORRY", null)),
        new("/Game/Pioneer/Items/Emotes/SpitInHands_00/DA_UIMetaData_Emote_SpitInHands_00", 0, "UIEmoteMetaDataItem_0", "ScriptImport:19ffb1aae356f055", 72, true, -8, null, "/Game/Pioneer/Items/Emotes/SpitInHands_00/T_UI_Icon_Emote_SpitInHands_00.T_UI_Icon_Emote_SpitInHands_00", new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_Emotes.ST_Emotes", "ID_EMOTES_SPITINHANDS_00", null)),
        new("/Game/Pioneer/Items/Emotes/Squat/DA_UIMetaData_Emote_Squat", 0, "UIEmoteMetaDataItem_0", "ScriptImport:19ffb1aae356f055", 63, true, -8, null, "/Game/Pioneer/Items/Emotes/Squat/T_UI_Icon_Emote_Squat.T_UI_Icon_Emote_Squat", new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_Emotes.ST_Emotes", "ID_EMOTES_SQUAT", null)),
        new("/Game/Pioneer/Items/Emotes/Stretching_01/DA_UIMetaData_Emote_Stretching_01", 0, "UIEmoteMetaDataItem_0", "ScriptImport:19ffb1aae356f055", 70, true, -8, null, "/Game/Pioneer/Items/Emotes/Stretching_01/T_UI_Icon_Emote_Stretching_01.T_UI_Icon_Emote_Stretching_01", new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_Emotes.ST_Emotes", "ID_EMOTES_STRETCHING01", null)),
        new("/Game/Pioneer/Items/Emotes/Stretching_02/DA_UIMetaData_Emote_Stretching_02", 0, "UIEmoteMetaDataItem_0", "ScriptImport:19ffb1aae356f055", 70, true, -8, null, "/Game/Pioneer/Items/Emotes/Stretching_02/T_UI_Icon_Emote_Stretching_02.T_UI_Icon_Emote_Stretching_02", new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_Emotes.ST_Emotes", "ID_EMOTES_STRETCHING02", null)),
        new("/Game/Pioneer/Items/Emotes/TeamUp/DA_UIMetaData_Emote_TeamUp", 0, "UIEmoteMetaDataItem_0", "ScriptImport:19ffb1aae356f055", 65, true, -8, null, "/Game/Pioneer/UI/Assets/Images/Emotes/T_UI_Icon_Emote_TeamUp.T_UI_Icon_Emote_TeamUp", new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_Emotes.ST_Emotes", "ID_EMOTES_TEAM_UP", null)),
        new("/Game/Pioneer/Items/Emotes/Thank/DA_UIMetaData_Emote_Thank", 0, "UIEmoteMetaDataItem_0", "ScriptImport:19ffb1aae356f055", 67, true, -8, null, "/Game/Pioneer/UI/Assets/Images/Emotes/T_UI_Icon_Emote_ThumbsUp.T_UI_Icon_Emote_ThumbsUp", new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_Emotes.ST_Emotes", "ID_EMOTES_THANK_YOU", null))
    ];

    /// <summary>All 8 undecoded outer <c>/Script/EmbarkUI.UIMetaDataAsset</c> exports in batch 9.</summary>
    public static ImmutableArray<EmoteUiMetaDataOuterBatchNineDefinition> UiMetaDataOuters { get; } =
    [
        new("/Game/Pioneer/Items/Emotes/SmellyArmpit/DA_UIMetaData_Emote_SmellyArmpit", 1, "DA_UIMetaData_Emote_SmellyArmpit", "ScriptImport:2b79c39079edd6b7", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("/Game/Pioneer/Items/Emotes/Sorry/DA_UIMetaData_Emote_Sorry", 1, "DA_UIMetaData_Emote_Sorry", "ScriptImport:2b79c39079edd6b7", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("/Game/Pioneer/Items/Emotes/SpitInHands_00/DA_UIMetaData_Emote_SpitInHands_00", 1, "DA_UIMetaData_Emote_SpitInHands_00", "ScriptImport:2b79c39079edd6b7", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("/Game/Pioneer/Items/Emotes/Squat/DA_UIMetaData_Emote_Squat", 1, "DA_UIMetaData_Emote_Squat", "ScriptImport:2b79c39079edd6b7", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("/Game/Pioneer/Items/Emotes/Stretching_01/DA_UIMetaData_Emote_Stretching_01", 1, "DA_UIMetaData_Emote_Stretching_01", "ScriptImport:2b79c39079edd6b7", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("/Game/Pioneer/Items/Emotes/Stretching_02/DA_UIMetaData_Emote_Stretching_02", 1, "DA_UIMetaData_Emote_Stretching_02", "ScriptImport:2b79c39079edd6b7", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("/Game/Pioneer/Items/Emotes/TeamUp/DA_UIMetaData_Emote_TeamUp", 1, "DA_UIMetaData_Emote_TeamUp", "ScriptImport:2b79c39079edd6b7", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("/Game/Pioneer/Items/Emotes/Thank/DA_UIMetaData_Emote_Thank", 1, "DA_UIMetaData_Emote_Thank", "ScriptImport:2b79c39079edd6b7", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null)
    ];

    /// <summary>All 7 decoded emote data exports in batch 9.</summary>
    public static ImmutableArray<EmoteDataBatchNineDefinition> Emotes { get; } =
    [
        new(
            PackagePath: "/Game/Pioneer/Items/Emotes/Sorry/DA_Emote_Sorry",
            ExportIndex: 0,
            ExportName: "DA_Emote_Sorry",
            ClassImport: "ScriptImport:65ec353dd6265fc",
            SerialSize: 83,
            ReadComplete: true,
            DevelopmentAvailability: 2,
            HighestAllowedLocoMode: 3,
            EmoteTypeTagName: null,
            BlockShooting: false,
            AllowInCrouch: null,
            Duration: 2.366666793823242,
            DialogueDelay: null,
            DialogueTagName: "DialogueBucket.Any.EmoteSorry",
            AnimationData: new(-1, null, "Animation.Emote.Upperbody.Thank"),
            PersistenceImportIndex: -9,
            ResolvedPersistencePath: null,
            Tags: ["CharacterExpression.ItemType.Action.Emote", "Online.Release.Base"]),
        new(
            PackagePath: "/Game/Pioneer/Items/Emotes/SpitInHands_00/DA_Emote_SpitInHands_00",
            ExportIndex: 0,
            ExportName: "DA_Emote_SpitInHands_00",
            ClassImport: "ScriptImport:65ec353dd6265fc",
            SerialSize: 71,
            ReadComplete: true,
            DevelopmentAvailability: 2,
            HighestAllowedLocoMode: null,
            EmoteTypeTagName: null,
            BlockShooting: null,
            AllowInCrouch: false,
            Duration: 6.4,
            DialogueDelay: null,
            DialogueTagName: null,
            AnimationData: new(-1, null, "Animation.Emote.Fullbody"),
            PersistenceImportIndex: -9,
            ResolvedPersistencePath: null,
            Tags: ["CharacterExpression.ItemType.Action.Emote", "Online.Release.1.2"]),
        new(
            PackagePath: "/Game/Pioneer/Items/Emotes/Squat/DA_Emote_Squat",
            ExportIndex: 0,
            ExportName: "DA_Emote_Squat",
            ClassImport: "ScriptImport:65ec353dd6265fc",
            SerialSize: 71,
            ReadComplete: true,
            DevelopmentAvailability: 2,
            HighestAllowedLocoMode: null,
            EmoteTypeTagName: null,
            BlockShooting: null,
            AllowInCrouch: false,
            Duration: 8.5,
            DialogueDelay: null,
            DialogueTagName: null,
            AnimationData: new(-1, null, "Animation.Emote.Fullbody"),
            PersistenceImportIndex: -9,
            ResolvedPersistencePath: null,
            Tags: ["CharacterExpression.ItemType.Action.Emote", "Online.Release.Base"]),
        new(
            PackagePath: "/Game/Pioneer/Items/Emotes/Stretching_01/DA_Emote_Stretching_01",
            ExportIndex: 0,
            ExportName: "DA_Emote_Stretching_01",
            ClassImport: "ScriptImport:65ec353dd6265fc",
            SerialSize: 71,
            ReadComplete: true,
            DevelopmentAvailability: 2,
            HighestAllowedLocoMode: null,
            EmoteTypeTagName: null,
            BlockShooting: null,
            AllowInCrouch: false,
            Duration: 6.8,
            DialogueDelay: null,
            DialogueTagName: null,
            AnimationData: new(-1, null, "Animation.Emote.Fullbody"),
            PersistenceImportIndex: -9,
            ResolvedPersistencePath: null,
            Tags: ["CharacterExpression.ItemType.Action.Emote", "Online.Release.Base"]),
        new(
            PackagePath: "/Game/Pioneer/Items/Emotes/Stretching_02/DA_Emote_Stretching_02",
            ExportIndex: 0,
            ExportName: "DA_Emote_Stretching_02",
            ClassImport: "ScriptImport:65ec353dd6265fc",
            SerialSize: 71,
            ReadComplete: true,
            DevelopmentAvailability: 2,
            HighestAllowedLocoMode: null,
            EmoteTypeTagName: null,
            BlockShooting: false,
            AllowInCrouch: false,
            Duration: 9,
            DialogueDelay: null,
            DialogueTagName: null,
            AnimationData: new(-1, null, "Animation.Emote.Fullbody"),
            PersistenceImportIndex: -9,
            ResolvedPersistencePath: null,
            Tags: ["CharacterExpression.ItemType.Action.Emote", "Online.Release.Base"]),
        new(
            PackagePath: "/Game/Pioneer/Items/Emotes/TeamUp/DA_Emote_TeamUp",
            ExportIndex: 0,
            ExportName: "DA_Emote_TeamUp",
            ClassImport: "ScriptImport:65ec353dd6265fc",
            SerialSize: 91,
            ReadComplete: true,
            DevelopmentAvailability: 2,
            HighestAllowedLocoMode: 3,
            EmoteTypeTagName: null,
            BlockShooting: false,
            AllowInCrouch: null,
            Duration: 2.7,
            DialogueDelay: null,
            DialogueTagName: "DialogueBucket.Any.EmoteTeamup",
            AnimationData: new(-1, null, "Animation.Emote.Upperbody.Greet"),
            PersistenceImportIndex: -9,
            ResolvedPersistencePath: null,
            Tags: ["CharacterExpression.ItemType.Action.Emote", "CharacterExpression.SlotEarmark.Emote.TeamUp", "Online.Release.Base"]),
        new(
            PackagePath: "/Game/Pioneer/Items/Emotes/Thank/DA_Emote_Thank",
            ExportIndex: 0,
            ExportName: "DA_Emote_Thank",
            ClassImport: "ScriptImport:65ec353dd6265fc",
            SerialSize: 103,
            ReadComplete: true,
            DevelopmentAvailability: 2,
            HighestAllowedLocoMode: 3,
            EmoteTypeTagName: "EmoteType.Thank",
            BlockShooting: false,
            AllowInCrouch: null,
            Duration: 2.6000001430511475,
            DialogueDelay: 0.3,
            DialogueTagName: "DialogueBucket.Any.EmoteThank",
            AnimationData: new(-1, null, "Animation.Emote.Upperbody.Thank"),
            PersistenceImportIndex: -9,
            ResolvedPersistencePath: null,
            Tags: ["CharacterExpression.ItemType.Action.Emote", "Online.Release.Base"])
    ];
}
