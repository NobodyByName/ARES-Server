namespace Ares.Structs.Game.Inventory;

/// <summary>
/// Extracted localization entry preserving empty source strings as <see langword="null"/>.
/// </summary>
public sealed record ItemsSalvageBatch20LocalizationEntry(
    string? History,
    string? Namespace,
    string? Key,
    string? Source);

/// <summary>
/// Extracted <c>DA_Persistence_Salvage_*</c> export from <c>/Game/Pioneer/Items/Salvage/</c>.
/// </summary>
public sealed record ItemsSalvageBatch20PersistenceEntry(
    string AssetName,
    string PackagePath,
    string ExportName,
    string? IdentifierTagName,
    int AssetId);

/// <summary>
/// Extracted <c>UIGameplayItemMetaDataItem_0</c> export from <c>/Game/Pioneer/Items/Salvage/</c>.
/// </summary>
public sealed record ItemsSalvageBatch20UiMetadataEntry(
    string AssetName,
    string PackagePath,
    string ExportName,
    string? PersistenceDataAsset,
    ItemsSalvageBatch20LocalizationEntry? ItemName,
    ItemsSalvageBatch20LocalizationEntry? Description,
    int? QualityLevel,
    IReadOnlyList<string> DisplayTags,
    string? IconPath,
    string? BigIconPath);

/// <summary>
/// Undecoded outer <c>UIMetaDataAsset</c> export preserved with <see langword="null"/> properties.
/// </summary>
public sealed record ItemsSalvageBatch20UndecodedExportEntry(
    string AssetName,
    string PackagePath,
    string ExportName,
    int SerialSize,
    string SchemaStatus,
    string? Properties);

/// <summary>
/// Verified catalog for extracted batch 20 from <c>/Game/Pioneer/Items/Salvage/</c> (25 packages / 37 exports).
/// </summary>
public static class ItemsSalvageBatch20Catalog
{
    public const int PackageCount = 25;
    public const int ExportCount = 37;
    public const int CompleteExportCount = 25;
    public const int UndecodedExportCount = 12;

    public static IReadOnlyList<ItemsSalvageBatch20PersistenceEntry> PersistenceEntries { get; } =
    [
        new("DA_Persistence_Salvage_Quest_BrokenCompass", "/Game/Pioneer/Items/Salvage/Quest_BrokenCompass/DA_Persistence_Salvage_Quest_BrokenCompass", "DA_Persistence_Salvage_Quest_BrokenCompass", "Online.Item.Salvage.Quest_BrokenCompass", -317226830),
        new("DA_Persistence_Salvage_Quest_CalibrationDevice", "/Game/Pioneer/Items/Salvage/Quest_CalibrationDevice/DA_Persistence_Salvage_Quest_CalibrationDevice", "DA_Persistence_Salvage_Quest_CalibrationDevice", "Online.Item.Salvage.Quest_CalibrationDevice", -1990829801),
        new("DA_Persistence_Salvage_Quest_CelesteJournal", "/Game/Pioneer/Items/Salvage/Quest_CelesteJournal/DA_Persistence_Salvage_Quest_CelesteJournal", "DA_Persistence_Salvage_Quest_CelesteJournal", "Online.Item.Salvage.Quest_CelesteJournal", 2038694529),
        new("DA_Persistence_Salvage_Quest_CollectorCircuitry", "/Game/Pioneer/Items/Salvage/Quest_CollectorCircuitry/DA_Persistence_Salvage_Quest_CollectorCircuitry", "DA_Persistence_Salvage_Quest_CollectorCircuitry", "Online.Item.Salvage.Quest_CollectorCircuitry", 2055948010),
        new("DA_Persistence_Salvage_Quest_DodgersNote", "/Game/Pioneer/Items/Salvage/Quest_DodgersNote/DA_Persistence_Salvage_Quest_DodgersNote", "DA_Persistence_Salvage_Quest_DodgersNote", "Online.Item.Salvage.Quest_DodgersNote", -1333261430),
        new("DA_Persistence_Salvage_Quest_ECMeter", "/Game/Pioneer/Items/Salvage/Quest_ECMeter/DA_Persistence_Salvage_Quest_ECMeter", "DA_Persistence_Salvage_Quest_ECMeter", "Online.Item.Salvage.Quest_ECMeter", -1841323035),
        new("DA_Persistence_Salvage_Quest_EspressoMachineParts", "/Game/Pioneer/Items/Salvage/Quest_EspressoMachineParts/DA_Persistence_Salvage_Quest_EspressoMachineParts", "DA_Persistence_Salvage_Quest_EspressoMachineParts", "Online.Item.Salvage.Quest_EspressoMachineParts", 1145275220),
        new("DA_Persistence_Salvage_Quest_ESRAnalyzer", "/Game/Pioneer/Items/Salvage/Quest_ESRAnalyzer/DA_Persistence_Salvage_Quest_ESRAnalyzer", "DA_Persistence_Salvage_Quest_ESRAnalyzer", "Online.Item.Salvage.Quest_ESRAnalyzer", -1833440778),
        new("DA_Persistence_Salvage_Quest_FirstWaveCamcorder", "/Game/Pioneer/Items/Salvage/Quest_FirstWaveCamcorder/DA_Persistence_Salvage_Quest_FirstWaveCamcorder", "DA_Persistence_Salvage_Quest_FirstWaveCamcorder", "Online.Item.Salvage.Quest_FirstWaveCamcorder", 577885066),
        new("DA_Persistence_Salvage_Quest_FirstWaveCompass", "/Game/Pioneer/Items/Salvage/Quest_FirstWaveCompass/DA_Persistence_Salvage_Quest_FirstWaveCompass", "DA_Persistence_Salvage_Quest_FirstWaveCompass", "Online.Item.Salvage.Quest_FirstWaveCompass", 1655934613),
        new("DA_Persistence_Salvage_Quest_FirstWaveRations", "/Game/Pioneer/Items/Salvage/Quest_FirstWaveRations/DA_Persistence_Salvage_Quest_FirstWaveRations", "DA_Persistence_Salvage_Quest_FirstWaveRations", "Online.Item.Salvage.Quest_FirstWaveRations", 352582521),
        new("DA_Persistence_Salvage_Quest_LibraryBook", "/Game/Pioneer/Items/Salvage/Quest_LibraryBook/DA_Persistence_Salvage_Quest_LibraryBook", "DA_Persistence_Salvage_Quest_LibraryBook", "Online.Item.Salvage.Quest_LibraryBook", -946162568),
        new("DA_Persistence_Salvage_Quest_LiDARScanner", "/Game/Pioneer/Items/Salvage/Quest_LiDARScanner/DA_Persistence_Salvage_Quest_LiDARScanner", "DA_Persistence_Salvage_Quest_LiDARScanner", "Online.Item.Salvage.Quest_LiDARScanner", -535817636),
    ];

    public static IReadOnlyList<ItemsSalvageBatch20UiMetadataEntry> UiMetadataEntries { get; } =
    [
        new("DA_UIMetaData_Salvage_Quest_BrokenCompass", "/Game/Pioneer/Items/Salvage/Quest_BrokenCompass/DA_UIMetaData_Salvage_Quest_BrokenCompass", "UIGameplayItemMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemNames_QuestItems.ST_ItemNames_QuestItems", "ID_ITEMNAMES_QUESTITEMS_BROKEN_COMPASS", null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_QuestItems.ST_ItemDescriptions_QuestItems", "ID_ITEMDESCRIPTIONS_QUESTITEMS_BROKEN_COMPASS", null), null, ["UI.ItemClassification.Category.Misc.Trinket"], "/Game/Pioneer/Items/Salvage/Quest_BrokenCompass/T_UI_Icon_Salvage_Quest_BrokenCompass.T_UI_Icon_Salvage_Quest_BrokenCompass", "/Game/Pioneer/Items/Salvage/Quest_BrokenCompass/T_UI_Icon_Salvage_Quest_BrokenCompass.T_UI_Icon_Salvage_Quest_BrokenCompass"),
        new("DA_UIMetaData_Salvage_Quest_CelesteJournal", "/Game/Pioneer/Items/Salvage/Quest_CelesteJournal/DA_UIMetaData_Salvage_Quest_CelesteJournal", "UIGameplayItemMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemNames_QuestItems.ST_ItemNames_QuestItems", "ID_ITEMNAMES_QUESTITEM_CELESTEJOURNAL", null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_QuestItems.ST_ItemDescriptions_QuestItems", "ID_ITEMDESC_QUESTITEM_CELESTESJOURNAL", null), null, ["UI.ItemClassification.Category.Misc.Trinket"], "/Game/Pioneer/Items/Salvage/Quest_CelesteJournal/T_UI_Icon_Salvage_Quest_CelesteJournal.T_UI_Icon_Salvage_Quest_CelesteJournal", "/Game/Pioneer/Items/Salvage/Quest_CelesteJournal/T_UI_Icon_Salvage_Quest_CelesteJournal.T_UI_Icon_Salvage_Quest_CelesteJournal"),
        new("DA_UIMetaData_Salvage_Quest_CollectorCircuitry", "/Game/Pioneer/Items/Salvage/Quest_CollectorCircuitry/DA_UIMetaData_Salvage_Quest_CollectorCircuitry", "UIGameplayItemMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemNames_QuestItems.ST_ItemNames_QuestItems", "ID_ITEMNAMES_QUESTITEMS_COLLECTOR_CIRCUITRY", null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_QuestItems.ST_ItemDescriptions_QuestItems", "ID_ITEMDESCRIPTIONS_QUESTITEMS_COLLECTOR_CIRCUITRY", null), null, ["UI.ItemClassification.Category.Misc.Trinket"], "/Game/Pioneer/Items/Salvage/Quest_CollectorCircuitry/T_UI_Icon_Salvage_Quest_CollectorCircuitry.T_UI_Icon_Salvage_Quest_CollectorCircuitry", "/Game/Pioneer/Items/Salvage/Quest_CollectorCircuitry/T_UI_Icon_Salvage_Quest_CollectorCircuitry.T_UI_Icon_Salvage_Quest_CollectorCircuitry"),
        new("DA_UIMetaData_Salvage_Quest_DodgersNote", "/Game/Pioneer/Items/Salvage/Quest_DodgersNote/DA_UIMetaData_Salvage_Quest_DodgersNote", "UIGameplayItemMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemNames_QuestItems.ST_ItemNames_QuestItems", "ID_ITEMNAMES_QUESTITEMS_DODGER_S_NOTE", null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_QuestItems.ST_ItemDescriptions_QuestItems", "ID_ITEMDESCRIPTIONS_DODGERSNOTE", null), null, ["UI.ItemClassification.Category.Misc.Trinket"], "/Game/Pioneer/Items/Salvage/Quest_DodgersNote/T_UI_Icon_Salvage_Quest_DodgersNote.T_UI_Icon_Salvage_Quest_DodgersNote", "/Game/Pioneer/Items/Salvage/Quest_DodgersNote/T_UI_Icon_Salvage_Quest_DodgersNote.T_UI_Icon_Salvage_Quest_DodgersNote"),
        new("DA_UIMetaData_Salvage_Quest_ECMeter", "/Game/Pioneer/Items/Salvage/Quest_ECMeter/DA_UIMetaData_Salvage_Quest_ECMeter", "UIGameplayItemMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemNames_QuestItems.ST_ItemNames_QuestItems", "ID_ITEMNAMES_QUESTITEMS_NUTRIENT_METER", null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_QuestItems.ST_ItemDescriptions_QuestItems", "ID_ITEMDESC_QUESTITEM_NUTRIENT_METER", null), null, ["UI.ItemClassification.Category.Misc.Trinket"], "/Game/Pioneer/Items/Salvage/Quest_ECMeter/T_UI_Icon_Salvage_Quest_ECMeter.T_UI_Icon_Salvage_Quest_ECMeter", "/Game/Pioneer/Items/Salvage/Quest_ECMeter/T_UI_Icon_Salvage_Quest_ECMeter.T_UI_Icon_Salvage_Quest_ECMeter"),
        new("DA_UIMetaData_Salvage_Quest_EspressoMachineParts", "/Game/Pioneer/Items/Salvage/Quest_EspressoMachineParts/DA_UIMetaData_Salvage_Quest_EspressoMachineParts", "UIGameplayItemMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemNames_QuestItems.ST_ItemNames_QuestItems", "ID_ITEMNAMES_QUESTITEM_ESPRESSOPARTS", null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_QuestItems.ST_ItemDescriptions_QuestItems", "ID_ITEMDESC_QUESTITEM_ESPRESSOPARTS", null), null, ["UI.ItemClassification.Category.Misc.Trinket"], "/Game/Pioneer/Items/Salvage/Quest_EspressoMachineParts/T_UI_Icon_Salvage_Quest_EspressoMachineParts.T_UI_Icon_Salvage_Quest_EspressoMachineParts", "/Game/Pioneer/Items/Salvage/Quest_EspressoMachineParts/T_UI_Icon_Salvage_Quest_EspressoMachineParts.T_UI_Icon_Salvage_Quest_EspressoMachineParts"),
        new("DA_UIMetaData_Salvage_Quest_ESRAnalyzer", "/Game/Pioneer/Items/Salvage/Quest_ESRAnalyzer/DA_UIMetaData_Salvage_Quest_ESRAnalyzer", "UIGameplayItemMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemNames_QuestItems.ST_ItemNames_QuestItems", "ID_ITEMNAMES_QUESTITEM_ESRANALYZER", null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_QuestItems.ST_ItemDescriptions_QuestItems", "ID_ITEMDESC_QUESTITEM_ESRANALYZER", null), null, ["UI.ItemClassification.Category.Misc.Trinket"], "/Game/Pioneer/Items/Salvage/Quest_ESRAnalyzer/T_UI_Icon_Salvage_Quest_ESRAnalyzer.T_UI_Icon_Salvage_Quest_ESRAnalyzer", "/Game/Pioneer/Items/Salvage/Quest_ESRAnalyzer/T_UI_Icon_Salvage_Quest_ESRAnalyzer.T_UI_Icon_Salvage_Quest_ESRAnalyzer"),
        new("DA_UIMetaData_Salvage_Quest_FirstWaveCamcorder", "/Game/Pioneer/Items/Salvage/Quest_FirstWaveCamcorder/DA_UIMetaData_Salvage_Quest_FirstWaveCamcorder", "UIGameplayItemMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemNames_QuestItems.ST_ItemNames_QuestItems", "ID_ITEMNAMES_QUESTITEM_FIRSTWAVECAMCORDER", null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_QuestItems.ST_ItemDescriptions_QuestItems", "ID_ITEMDESC_QUESTITEM_FIRSTWAVECAMCORDER", null), null, ["UI.ItemClassification.Category.Misc.Trinket"], "/Game/Pioneer/Items/Salvage/Quest_FirstWaveCamcorder/T_UI_Icon_Salvage_Quest_FirstWaveCamcorder.T_UI_Icon_Salvage_Quest_FirstWaveCamcorder", "/Game/Pioneer/Items/Salvage/Quest_FirstWaveCamcorder/T_UI_Icon_Salvage_Quest_FirstWaveCamcorder.T_UI_Icon_Salvage_Quest_FirstWaveCamcorder"),
        new("DA_UIMetaData_Salvage_Quest_FirstWaveCompass", "/Game/Pioneer/Items/Salvage/Quest_FirstWaveCompass/DA_UIMetaData_Salvage_Quest_FirstWaveCompass", "UIGameplayItemMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemNames_QuestItems.ST_ItemNames_QuestItems", "ID_ITEMNAMES_QUESTITEM_FIRSTWAVECOMPASS", null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_QuestItems.ST_ItemDescriptions_QuestItems", "ID_ITEMDESC_QUESTITEM_FIRSTWAVECOMPASS", null), null, ["UI.ItemClassification.Category.Misc.Trinket"], "/Game/Pioneer/Items/Salvage/Quest_FirstWaveCompass/T_UI_Icon_Salvage_Quest_FirstWaveCompass.T_UI_Icon_Salvage_Quest_FirstWaveCompass", "/Game/Pioneer/Items/Salvage/Quest_FirstWaveCompass/T_UI_Icon_Salvage_Quest_FirstWaveCompass.T_UI_Icon_Salvage_Quest_FirstWaveCompass"),
        new("DA_UIMetaData_Salvage_Quest_FirstWaveRations", "/Game/Pioneer/Items/Salvage/Quest_FirstWaveRations/DA_UIMetaData_Salvage_Quest_FirstWaveRations", "UIGameplayItemMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemNames_QuestItems.ST_ItemNames_QuestItems", "ID_ITEMNAMES_QUESTITEM_FIRSTWAVERATIONS", null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_QuestItems.ST_ItemDescriptions_QuestItems", "ID_ITEMDESC_QUESTITEM_FIRSTWAVERATIONS", null), null, ["UI.ItemClassification.Category.Misc.Trinket"], "/Game/Pioneer/Items/Salvage/Quest_FirstWaveRations/T_UI_Icon_Salvage_Quest_FirstWaveRations.T_UI_Icon_Salvage_Quest_FirstWaveRations", "/Game/Pioneer/Items/Salvage/Quest_FirstWaveRations/T_UI_Icon_Salvage_Quest_FirstWaveRations.T_UI_Icon_Salvage_Quest_FirstWaveRations"),
        new("DA_UIMetaData_Salvage_Quest_LibraryBook", "/Game/Pioneer/Items/Salvage/Quest_LibraryBook/DA_UIMetaData_Salvage_Quest_LibraryBook", "UIGameplayItemMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemNames_QuestItems.ST_ItemNames_QuestItems", "ID_ITEMNAMES_QUESTITEM_LIBRARYBOOK", null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_QuestItems.ST_ItemDescriptions_QuestItems", "ID_ITEMDESC_QUESTITEM_LIBRARYBOOK", null), null, ["UI.ItemClassification.Category.Misc.Trinket"], "/Game/Pioneer/Items/Salvage/Quest_LibraryBook/T_UI_Icon_Salvage_Quest_LibraryBook.T_UI_Icon_Salvage_Quest_LibraryBook", "/Game/Pioneer/Items/Salvage/Quest_LibraryBook/T_UI_Icon_Salvage_Quest_LibraryBook.T_UI_Icon_Salvage_Quest_LibraryBook"),
        new("DA_UIMetaData_Salvage_Quest_LiDARScanner", "/Game/Pioneer/Items/Salvage/Quest_LiDARScanner/DA_UIMetaData_Salvage_Quest_LiDARScanner", "UIGameplayItemMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemNames_QuestItems.ST_ItemNames_QuestItems", "ID_ITEMNAMES_QUESTITEM_LIDARSCANNER", null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_QuestItems.ST_ItemDescriptions_QuestItems", "ID_ITEMDESC_QUESTITEM_LIDARSCANNER", null), null, ["UI.ItemClassification.Category.Misc.Trinket"], "/Game/Pioneer/Items/Salvage/Quest_LiDARScanner/T_UI_Icon_Salvage_Quest_LiDARScanner.T_UI_Icon_Salvage_Quest_LiDARScanner", "/Game/Pioneer/Items/Salvage/Quest_LiDARScanner/T_UI_Icon_Salvage_Quest_LiDARScanner.T_UI_Icon_Salvage_Quest_LiDARScanner"),
    ];

    public static IReadOnlyList<ItemsSalvageBatch20UndecodedExportEntry> UndecodedExports { get; } =
    [
        new("DA_UIMetaData_Salvage_Quest_BrokenCompass", "/Game/Pioneer/Items/Salvage/Quest_BrokenCompass/DA_UIMetaData_Salvage_Quest_BrokenCompass", "DA_UIMetaData_Salvage_Quest_BrokenCompass", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetaData_Salvage_Quest_CelesteJournal", "/Game/Pioneer/Items/Salvage/Quest_CelesteJournal/DA_UIMetaData_Salvage_Quest_CelesteJournal", "DA_UIMetaData_Salvage_Quest_CelesteJournal", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetaData_Salvage_Quest_CollectorCircuitry", "/Game/Pioneer/Items/Salvage/Quest_CollectorCircuitry/DA_UIMetaData_Salvage_Quest_CollectorCircuitry", "DA_UIMetaData_Salvage_Quest_CollectorCircuitry", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetaData_Salvage_Quest_DodgersNote", "/Game/Pioneer/Items/Salvage/Quest_DodgersNote/DA_UIMetaData_Salvage_Quest_DodgersNote", "DA_UIMetaData_Salvage_Quest_DodgersNote", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetaData_Salvage_Quest_ECMeter", "/Game/Pioneer/Items/Salvage/Quest_ECMeter/DA_UIMetaData_Salvage_Quest_ECMeter", "DA_UIMetaData_Salvage_Quest_ECMeter", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetaData_Salvage_Quest_EspressoMachineParts", "/Game/Pioneer/Items/Salvage/Quest_EspressoMachineParts/DA_UIMetaData_Salvage_Quest_EspressoMachineParts", "DA_UIMetaData_Salvage_Quest_EspressoMachineParts", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetaData_Salvage_Quest_ESRAnalyzer", "/Game/Pioneer/Items/Salvage/Quest_ESRAnalyzer/DA_UIMetaData_Salvage_Quest_ESRAnalyzer", "DA_UIMetaData_Salvage_Quest_ESRAnalyzer", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetaData_Salvage_Quest_FirstWaveCamcorder", "/Game/Pioneer/Items/Salvage/Quest_FirstWaveCamcorder/DA_UIMetaData_Salvage_Quest_FirstWaveCamcorder", "DA_UIMetaData_Salvage_Quest_FirstWaveCamcorder", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetaData_Salvage_Quest_FirstWaveCompass", "/Game/Pioneer/Items/Salvage/Quest_FirstWaveCompass/DA_UIMetaData_Salvage_Quest_FirstWaveCompass", "DA_UIMetaData_Salvage_Quest_FirstWaveCompass", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetaData_Salvage_Quest_FirstWaveRations", "/Game/Pioneer/Items/Salvage/Quest_FirstWaveRations/DA_UIMetaData_Salvage_Quest_FirstWaveRations", "DA_UIMetaData_Salvage_Quest_FirstWaveRations", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetaData_Salvage_Quest_LibraryBook", "/Game/Pioneer/Items/Salvage/Quest_LibraryBook/DA_UIMetaData_Salvage_Quest_LibraryBook", "DA_UIMetaData_Salvage_Quest_LibraryBook", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetaData_Salvage_Quest_LiDARScanner", "/Game/Pioneer/Items/Salvage/Quest_LiDARScanner/DA_UIMetaData_Salvage_Quest_LiDARScanner", "DA_UIMetaData_Salvage_Quest_LiDARScanner", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
    ];
}
