namespace Ares.Structs.Game.Inventory;

/// <summary>
/// Extracted localization entry preserving empty source strings as <see langword="null"/>.
/// </summary>
public sealed record ItemsEmotesBatch1LocalizationEntry(
    string? History,
    string? Namespace,
    string? Key,
    string? Source);

/// <summary>
/// Extracted <c>DA_Persistence_Emote_*</c> export from <c>/Game/Pioneer/Items/Emotes/</c>.
/// </summary>
public sealed record ItemsEmotesBatch1PersistenceEntry(
    string AssetName,
    string PackagePath,
    string ExportName,
    string? IdentifierTagName,
    int AssetId);

/// <summary>
/// Extracted <c>AnimationData</c> block from a <c>DA_Emote_*</c> export.
/// </summary>
public sealed record ItemsEmotesBatch1AnimationData(
    string? AnimSequence,
    string? AnimTag,
    bool? Looping,
    bool? IsFullbody);

/// <summary>
/// Extracted <c>DA_Emote_*</c> export from <c>/Game/Pioneer/Items/Emotes/</c>.
/// </summary>
public sealed record ItemsEmotesBatch1EmoteEntry(
    string AssetName,
    string PackagePath,
    string ExportName,
    string? EmoteType,
    int? HighestAllowedLocoMode,
    bool? AllowInCrouch,
    double Duration,
    string? DialogueTag,
    double? DialogueDelay,
    bool? AlwaysLoud,
    ItemsEmotesBatch1AnimationData AnimationData,
    string? PersistenceDataAsset,
    IReadOnlyList<string> Tags,
    int DevelopmentAvailability);

/// <summary>
/// Extracted <c>UIEmoteMetaDataItem_0</c> export from <c>/Game/Pioneer/Items/Emotes/</c>.
/// </summary>
public sealed record ItemsEmotesBatch1UiMetadataEntry(
    string AssetName,
    string PackagePath,
    string ExportName,
    string? PersistenceDataAsset,
    string? IconPath,
    ItemsEmotesBatch1LocalizationEntry? Text);

/// <summary>
/// Undecoded outer <c>UIMetaDataAsset</c> export preserved with <see langword="null"/> properties.
/// </summary>
public sealed record ItemsEmotesBatch1UndecodedExportEntry(
    string AssetName,
    string PackagePath,
    string ExportName,
    int SerialSize,
    string SchemaStatus,
    string? Properties);

/// <summary>
/// Verified catalog for extracted batch 1 from <c>/Game/Pioneer/Items/Emotes/</c> (25 packages / 31 exports).
/// </summary>
public static class ItemsEmotesBatch1Catalog
{
    public const int PackageCount = 25;
    public const int ExportCount = 31;
    public const int CompleteExportCount = 25;
    public const int UndecodedExportCount = 6;

    public static IReadOnlyList<ItemsEmotesBatch1PersistenceEntry> PersistenceEntries { get; } =
    [
        new ItemsEmotesBatch1PersistenceEntry("DA_Persistence_Emote_Angry", "/Game/Pioneer/Items/Emotes/Angry/DA_Persistence_Emote_Angry", "DA_Persistence_Emote_Angry", "Online.Item.Emote.Angry", 603418267),
        new ItemsEmotesBatch1PersistenceEntry("DA_Persistence_Emote_BackpackAdjust_00", "/Game/Pioneer/Items/Emotes/BackpackAdjust_00/DA_Persistence_Emote_BackpackAdjust_00", "DA_Persistence_Emote_BackpackAdjust_00", "Online.Item.Emote.BackpackAdjust_00", 268212480),
        new ItemsEmotesBatch1PersistenceEntry("DA_Persistence_Emote_BackpackAdjust_01", "/Game/Pioneer/Items/Emotes/BackpackAdjust_01/DA_Persistence_Emote_BackpackAdjust_01", "DA_Persistence_Emote_BackpackAdjust_01", "Online.Item.Emote.BackpackAdjust_01", -859792089),
        new ItemsEmotesBatch1PersistenceEntry("DA_Persistence_Emote_BackpackAdjust_02", "/Game/Pioneer/Items/Emotes/BackpackAdjust_02/DA_Persistence_Emote_BackpackAdjust_02", "DA_Persistence_Emote_BackpackAdjust_02", "Online.Item.Emote.BackpackAdjust_02", 660621190),
        new ItemsEmotesBatch1PersistenceEntry("DA_Persistence_Emote_Beekeeper", "/Game/Pioneer/Items/Emotes/Beekeeper/DA_Persistence_Emote_Beekeeper", "DA_Persistence_Emote_Beekeeper", "Online.Item.Emote.Beekeeper", -1213451322),
        new ItemsEmotesBatch1PersistenceEntry("DA_Persistence_Emote_BeltDance", "/Game/Pioneer/Items/Emotes/BeltDance/DA_Persistence_Emote_BeltDance", "DA_Persistence_Emote_BeltDance", "Online.Item.Emote.BeltDance", 599821319),
        new ItemsEmotesBatch1PersistenceEntry("DA_Persistence_Emote_Boo", "/Game/Pioneer/Items/Emotes/Boo/DA_Persistence_Emote_Boo", "DA_Persistence_Emote_Boo", "Online.Item.Emote.Boo", 1282584552),
        new ItemsEmotesBatch1PersistenceEntry("DA_Persistence_Emote_BowAndArrow_00", "/Game/Pioneer/Items/Emotes/BowAndArrow_00/DA_Persistence_Emote_BowAndArrow_00", "DA_Persistence_Emote_BowAndArrow_00", "Online.Item.Emote.BowAndArrow_00", 1218869387),
        new ItemsEmotesBatch1PersistenceEntry("DA_Persistence_Emote_Bow_00", "/Game/Pioneer/Items/Emotes/Bow_00/DA_Persistence_Emote_Bow_00", "DA_Persistence_Emote_Bow_00", "Online.Item.Emote.Bow_00", 1772229074),
        new ItemsEmotesBatch1PersistenceEntry("DA_Persistence_Emote_Bow_01", "/Game/Pioneer/Items/Emotes/Bow_01/DA_Persistence_Emote_Bow_01", "DA_Persistence_Emote_Bow_01", "Online.Item.Emote.Bow_01", 1403830615),
        new ItemsEmotesBatch1PersistenceEntry("DA_Persistence_Emote_Bow_02", "/Game/Pioneer/Items/Emotes/Bow_02/DA_Persistence_Emote_Bow_02", "DA_Persistence_Emote_Bow_02", "Online.Item.Emote.Bow_02", -1453861865),
        new ItemsEmotesBatch1PersistenceEntry("DA_Persistence_Emote_Bow_03", "/Game/Pioneer/Items/Emotes/Bow_03/DA_Persistence_Emote_Bow_03", "DA_Persistence_Emote_Bow_03", "Online.Item.Emote.Bow_03", 1698936457),
    ];

    public static IReadOnlyList<ItemsEmotesBatch1EmoteEntry> EmoteEntries { get; } =
    [
        new ItemsEmotesBatch1EmoteEntry(
            "DA_Emote_Angry",
            "/Game/Pioneer/Items/Emotes/Angry/DA_Emote_Angry",
            "DA_Emote_Angry",
            null,
            2,
            null,
            2.55,
            "DialogueBucket.Any.Emote.Angry",
            0.3,
            null,
            new ItemsEmotesBatch1AnimationData(null, "Animation.Emote.Upperbody", null, null),
            null,
            ["CharacterExpression.ItemType.Action.Emote", "Online.Release.Base"],
            2),
        new ItemsEmotesBatch1EmoteEntry(
            "DA_Emote_BackpackAdjust_02",
            "/Game/Pioneer/Items/Emotes/BackpackAdjust_02/DA_Emote_BackpackAdjust_02",
            "DA_Emote_BackpackAdjust_02",
            null,
            2,
            false,
            3.9,
            null,
            null,
            null,
            new ItemsEmotesBatch1AnimationData(null, "Animation.Emote.Upperbody", null, null),
            null,
            ["CharacterExpression.ItemType.Action.Emote", "Online.Release.Base"],
            2),
        new ItemsEmotesBatch1EmoteEntry(
            "DA_Emote_Beekeeper",
            "/Game/Pioneer/Items/Emotes/Beekeeper/DA_Emote_Beekeeper",
            "DA_Emote_Beekeeper",
            null,
            null,
            false,
            9.6,
            null,
            null,
            null,
            new ItemsEmotesBatch1AnimationData(null, "Animation.Emote.Fullbody", null, true),
            null,
            ["CharacterExpression.ItemType.Action.Emote", "Online.Release.Base"],
            2),
        new ItemsEmotesBatch1EmoteEntry(
            "DA_Emote_BeltDance",
            "/Game/Pioneer/Items/Emotes/BeltDance/DA_Emote_BeltDance",
            "DA_Emote_BeltDance",
            "EmoteType.Celebrate",
            null,
            false,
            0,
            "DialogueBucket.Any.EmoteDance",
            0.3,
            null,
            new ItemsEmotesBatch1AnimationData(null, "Animation.Emote.Fullbody.Dance", true, true),
            null,
            ["CharacterExpression.ItemType.Action.Emote", "Online.Release.1.26"],
            2),
        new ItemsEmotesBatch1EmoteEntry(
            "DA_Emote_Boo",
            "/Game/Pioneer/Items/Emotes/Boo/DA_Emote_Boo",
            "DA_Emote_Boo",
            null,
            2,
            null,
            5.3,
            "DialogueBucket.Any.Emote.Boo",
            2.15,
            true,
            new ItemsEmotesBatch1AnimationData(null, "Animation.Emote.Fullbody", null, null),
            null,
            ["CharacterExpression.ItemType.Action.Emote", "Online.Release.1.13"],
            2),
        new ItemsEmotesBatch1EmoteEntry(
            "DA_Emote_BowAndArrow_00",
            "/Game/Pioneer/Items/Emotes/BowAndArrow_00/DA_Emote_BowAndArrow_00",
            "DA_Emote_BowAndArrow_00",
            null,
            2,
            false,
            6.35,
            null,
            null,
            null,
            new ItemsEmotesBatch1AnimationData(null, "Animation.Emote.Upperbody", null, null),
            null,
            ["CharacterExpression.ItemType.Action.Emote", "Online.Release.Base"],
            2),
        new ItemsEmotesBatch1EmoteEntry(
            "DA_Emote_Bow_04",
            "/Game/Pioneer/Items/Emotes/Bow_04/DA_Emote_Bow_04",
            "DA_Emote_Bow_04",
            "EmoteType.Greet",
            null,
            false,
            5,
            null,
            null,
            null,
            new ItemsEmotesBatch1AnimationData(null, "Animation.Emote.Fullbody", null, true),
            null,
            ["CharacterExpression.ItemType.Action.Emote", "Online.Release.Base"],
            2),
    ];

    public static IReadOnlyList<ItemsEmotesBatch1UiMetadataEntry> UiMetadataEntries { get; } =
    [
        new ItemsEmotesBatch1UiMetadataEntry("DA_UIMetaData_Emote_Angry", "/Game/Pioneer/Items/Emotes/Angry/DA_UIMetaData_Emote_Angry", "UIEmoteMetaDataItem_0", null, "/Game/Pioneer/Items/Emotes/Angry/T_UI_Icon_Emote_Angry_A.T_UI_Icon_Emote_Angry_A", new ItemsEmotesBatch1LocalizationEntry("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_Emotes.ST_Emotes", "ID_EMOTES_ANGRY", null)),
        new ItemsEmotesBatch1UiMetadataEntry("DA_UIMetaData_Emote_BackpackAdjust_02", "/Game/Pioneer/Items/Emotes/BackpackAdjust_02/DA_UIMetaData_Emote_BackpackAdjust_02", "UIEmoteMetaDataItem_0", null, "/Game/Pioneer/Items/Emotes/BackpackAdjust_02/T_UI_Icon_Emote_BackpackAdjust_02.T_UI_Icon_Emote_BackpackAdjust_02", new ItemsEmotesBatch1LocalizationEntry("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_Emotes.ST_Emotes", "ID_EMOTES_BACKPACKADJUST_02", null)),
        new ItemsEmotesBatch1UiMetadataEntry("DA_UIMetaData_Emote_Beekeeper", "/Game/Pioneer/Items/Emotes/Beekeeper/DA_UIMetaData_Emote_Beekeeper", "UIEmoteMetaDataItem_0", null, "/Game/Pioneer/Items/Emotes/Beekeeper/T_UI_Icon_Emote_Beekeeper.T_UI_Icon_Emote_Beekeeper", new ItemsEmotesBatch1LocalizationEntry("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_Emotes.ST_Emotes", "ID_EMOTES_BEEKEEPER", null)),
        new ItemsEmotesBatch1UiMetadataEntry("DA_UIMetaData_Emote_BeltDance", "/Game/Pioneer/Items/Emotes/BeltDance/DA_UIMetaData_Emote_BeltDance", "UIEmoteMetaDataItem_0", null, "/Game/Pioneer/Items/Emotes/BeltDance/T_UI_Icon_Emote_BeltDance.T_UI_Icon_Emote_BeltDance", new ItemsEmotesBatch1LocalizationEntry("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_Emotes.ST_Emotes", "ID_EMOTES_BELTDANCE", null)),
        new ItemsEmotesBatch1UiMetadataEntry("DA_UIMetaData_Emote_Boo", "/Game/Pioneer/Items/Emotes/Boo/DA_UIMetaData_Emote_Boo", "UIEmoteMetaDataItem_0", null, "/Game/Pioneer/Items/Emotes/Boo/T_UI_Icon_Emote_Boo.T_UI_Icon_Emote_Boo", new ItemsEmotesBatch1LocalizationEntry("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_Emotes.ST_Emotes", "ID_EMOTES_BOO", null)),
        new ItemsEmotesBatch1UiMetadataEntry("DA_UIMetaData_Emote_BowAndArrow_00", "/Game/Pioneer/Items/Emotes/BowAndArrow_00/DA_UIMetaData_Emote_BowAndArrow_00", "UIEmoteMetaDataItem_0", null, "/Game/Pioneer/Items/Emotes/BowAndArrow_00/T_UI_Icon_Emote_BowAndArrow_00.T_UI_Icon_Emote_BowAndArrow_00", new ItemsEmotesBatch1LocalizationEntry("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_Emotes.ST_Emotes", "ID_EMOTES_BOWANDARROW00", null)),
    ];

    public static IReadOnlyList<ItemsEmotesBatch1UndecodedExportEntry> UndecodedExports { get; } =
    [
        new ItemsEmotesBatch1UndecodedExportEntry("DA_UIMetaData_Emote_Angry", "/Game/Pioneer/Items/Emotes/Angry/DA_UIMetaData_Emote_Angry", "DA_UIMetaData_Emote_Angry", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new ItemsEmotesBatch1UndecodedExportEntry("DA_UIMetaData_Emote_BackpackAdjust_02", "/Game/Pioneer/Items/Emotes/BackpackAdjust_02/DA_UIMetaData_Emote_BackpackAdjust_02", "DA_UIMetaData_Emote_BackpackAdjust_02", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new ItemsEmotesBatch1UndecodedExportEntry("DA_UIMetaData_Emote_Beekeeper", "/Game/Pioneer/Items/Emotes/Beekeeper/DA_UIMetaData_Emote_Beekeeper", "DA_UIMetaData_Emote_Beekeeper", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new ItemsEmotesBatch1UndecodedExportEntry("DA_UIMetaData_Emote_BeltDance", "/Game/Pioneer/Items/Emotes/BeltDance/DA_UIMetaData_Emote_BeltDance", "DA_UIMetaData_Emote_BeltDance", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new ItemsEmotesBatch1UndecodedExportEntry("DA_UIMetaData_Emote_Boo", "/Game/Pioneer/Items/Emotes/Boo/DA_UIMetaData_Emote_Boo", "DA_UIMetaData_Emote_Boo", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new ItemsEmotesBatch1UndecodedExportEntry("DA_UIMetaData_Emote_BowAndArrow_00", "/Game/Pioneer/Items/Emotes/BowAndArrow_00/DA_UIMetaData_Emote_BowAndArrow_00", "DA_UIMetaData_Emote_BowAndArrow_00", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
    ];
}
