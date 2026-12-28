namespace Ares.Structs.Game.Inventory;

/// <summary>
/// Extracted localization entry preserving empty source strings as <see langword="null"/>.
/// </summary>
public sealed record ItemsSalvageBatch21LocalizationEntry(
    string? History,
    string? Namespace,
    string? Key,
    string? Source);

/// <summary>
/// Extracted <c>DA_Persistence_Salvage_*</c> export from <c>/Game/Pioneer/Items/Salvage/</c>.
/// </summary>
public sealed record ItemsSalvageBatch21PersistenceEntry(
    string AssetName,
    string PackagePath,
    string ExportName,
    string? IdentifierTagName,
    int AssetId);

/// <summary>
/// Extracted <c>UIGameplayItemMetaDataItem_0</c> export from <c>/Game/Pioneer/Items/Salvage/</c>.
/// </summary>
public sealed record ItemsSalvageBatch21UiMetadataEntry(
    string AssetName,
    string PackagePath,
    string ExportName,
    string? PersistenceDataAsset,
    ItemsSalvageBatch21LocalizationEntry? ItemName,
    ItemsSalvageBatch21LocalizationEntry? Description,
    int? QualityLevel,
    IReadOnlyList<string> DisplayTags,
    string? IconPath,
    string? BigIconPath);

/// <summary>
/// Undecoded outer <c>UIMetaDataAsset</c> export preserved with <see langword="null"/> properties.
/// </summary>
public sealed record ItemsSalvageBatch21UndecodedExportEntry(
    string AssetName,
    string PackagePath,
    string ExportName,
    int SerialSize,
    string SchemaStatus,
    string? Properties);

/// <summary>
/// Verified catalog for extracted batch 21 from <c>/Game/Pioneer/Items/Salvage/</c> (25 packages / 36 exports).
/// </summary>
public static class ItemsSalvageBatch21Catalog
{
    public const int PackageCount = 25;
    public const int ExportCount = 36;
    public const int CompleteExportCount = 25;
    public const int UndecodedExportCount = 11;

    public static IReadOnlyList<ItemsSalvageBatch21PersistenceEntry> PersistenceEntries { get; } =
    [
        new("DA_Persistence_Salvage_Quest_MedicalRecords", "/Game/Pioneer/Items/Salvage/Quest_MedicalRecords/DA_Persistence_Salvage_Quest_MedicalRecords", "DA_Persistence_Salvage_Quest_MedicalRecords", "Online.Item.Salvage.Quest_MedicalRecords", -1450786023),
        new("DA_Persistence_Salvage_Quest_Mementos", "/Game/Pioneer/Items/Salvage/Quest_Mementos/DA_Persistence_Salvage_Quest_Mementos", "DA_Persistence_Salvage_Quest_Mementos", "Online.Item.Salvage.Quest_Mementos", 988724345),
        new("DA_Persistence_Salvage_Quest_Moisture_Probe", "/Game/Pioneer/Items/Salvage/Quest_Moisture_Probe/DA_Persistence_Salvage_Quest_Moisture_Probe", "DA_Persistence_Salvage_Quest_Moisture_Probe", "Online.Item.Salvage.Quest_Moisture_Probe", -1936062178),
        new("DA_Persistence_Salvage_Quest_NomadTechItem", "/Game/Pioneer/Items/Salvage/Quest_NomadTechItem/DA_Persistence_Salvage_Quest_NomadTechItem", "DA_Persistence_Salvage_Quest_NomadTechItem", "Online.Item.Salvage.Quest_NomadTechItem", -373456351),
        new("DA_Persistence_Salvage_Quest_Official_Shutdown_Documentation", "/Game/Pioneer/Items/Salvage/Quest_Official_Shutdown_Documentation/DA_Persistence_Salvage_Quest_Official_Shutdown_Documentation", "DA_Persistence_Salvage_Quest_Official_Shutdown_Documentation", "Online.Item.Salvage.Quest_Official_Shutdown_Documentation", -1983989674),
        new("DA_Persistence_Salvage_Quest_OldMarket_Card", "/Game/Pioneer/Items/Salvage/Quest_OldMarket_Card/DA_Persistence_Salvage_Quest_OldMarket_Card", "DA_Persistence_Salvage_Quest_OldMarket_Card", "Online.Item.Salvage.Quest_OldMarket_Card", 600159119),
        new("DA_Persistence_Salvage_Quest_OldReport", "/Game/Pioneer/Items/Salvage/Quest_OldReport/DA_Persistence_Salvage_Quest_OldReport", "DA_Persistence_Salvage_Quest_OldReport", "Online.Item.Salvage.Quest_OldReport", -674121740),
        new("DA_Persistence_Salvage_Quest_Plant", "/Game/Pioneer/Items/Salvage/Quest_Plant/DA_Persistence_Salvage_Quest_Plant", "DA_Persistence_Salvage_Quest_Plant", "Online.Item.Salvage.Quest_Plant", 211788372),
        new("DA_Persistence_Salvage_Quest_PokerCards", "/Game/Pioneer/Items/Salvage/Quest_PokerCards/DA_Persistence_Salvage_Quest_PokerCards", "DA_Persistence_Salvage_Quest_PokerCards", "Online.Item.Salvage.Quest_PokerCards", 2056326024),
        new("DA_Persistence_Salvage_Quest_PokerChips", "/Game/Pioneer/Items/Salvage/Quest_PokerChips/DA_Persistence_Salvage_Quest_PokerChips", "DA_Persistence_Salvage_Quest_PokerChips", "Online.Item.Salvage.Quest_PokerChips", 237123823),
        new("DA_Persistence_Salvage_Quest_PreciousCargo", "/Game/Pioneer/Items/Salvage/Quest_PreciousCargo/DA_Persistence_Salvage_Quest_PreciousCargo", "DA_Persistence_Salvage_Quest_PreciousCargo", "Online.Item.Salvage.Quest_PreciousCargo", -696524280),
        new("DA_Persistence_Salvage_Quest_PrecisionGimbal", "/Game/Pioneer/Items/Salvage/Quest_PrecisionGimbal/DA_Persistence_Salvage_Quest_PrecisionGimbal", "DA_Persistence_Salvage_Quest_PrecisionGimbal", "Online.Item.Salvage.Quest_PrecisionGimbal", -1082992123),
        new("DA_Persistence_Salvage_Quest_RaiderFlag", "/Game/Pioneer/Items/Salvage/Quest_RaiderFlag/DA_Persistence_Salvage_Quest_RaiderFlag", "DA_Persistence_Salvage_Quest_RaiderFlag", "Online.Item.Salvage.Quest_RaiderFlag", -2019875683),
        new("DA_Persistence_Salvage_Quest_RareBooks", "/Game/Pioneer/Items/Salvage/Quest_RareBooks/DA_Persistence_Salvage_Quest_RareBooks", "DA_Persistence_Salvage_Quest_RareBooks", "Online.Item.Salvage.Quest_RareBooks", -1475885807),
    ];

    public static IReadOnlyList<ItemsSalvageBatch21UiMetadataEntry> UiMetadataEntries { get; } =
    [
        new("DA_UIMetaData_Salvage_Quest_Mementos", "/Game/Pioneer/Items/Salvage/Quest_Mementos/DA_UIMetaData_Salvage_Quest_Mementos", "UIGameplayItemMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemNames_QuestItems.ST_ItemNames_QuestItems", "ID_ITEMNAMES_QUESTITEM_AIVASMEMENTOS", null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_QuestItems.ST_ItemDescriptions_QuestItems", "ID_ITEMDESC_QUESTITEM_AIVASMEMENTOS", null), null, ["UI.ItemClassification.Category.Misc.Trinket"], "/Game/Pioneer/Items/Salvage/Quest_Mementos/T_UI_Icon_Salvage_Quest_Mementos.T_UI_Icon_Salvage_Quest_Mementos", "/Game/Pioneer/Items/Salvage/Quest_Mementos/T_UI_Icon_Salvage_Quest_Mementos.T_UI_Icon_Salvage_Quest_Mementos"),
        new("DA_UIMetaData_Salvage_Quest_Moisture_Probe", "/Game/Pioneer/Items/Salvage/Quest_Moisture_Probe/DA_UIMetaData_Salvage_Quest_Moisture_Probe", "UIGameplayItemMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemNames_QuestItems.ST_ItemNames_QuestItems", "ID_ITEMNAMES_QUESTITEMS_MOISTURE_METER", null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_QuestItems.ST_ItemDescriptions_QuestItems", "ID_ITEMDESC_QUESTITEM_MOISTURE_METER", null), null, ["UI.ItemClassification.Category.Misc.Trinket"], "/Game/Pioneer/Items/Salvage/Quest_Moisture_Probe/T_UI_Icon_Salvage_Quest_Moisture_Probe.T_UI_Icon_Salvage_Quest_Moisture_Probe", "/Game/Pioneer/Items/Salvage/Quest_Moisture_Probe/T_UI_Icon_Salvage_Quest_Moisture_Probe.T_UI_Icon_Salvage_Quest_Moisture_Probe"),
        new("DA_UIMetaData_Salvage_Quest_NomadTechItem", "/Game/Pioneer/Items/Salvage/Quest_NomadTechItem/DA_UIMetaData_Salvage_Quest_NomadTechItem", "UIGameplayItemMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemNames_QuestItems.ST_ItemNames_QuestItems", "ID_ITEMNAMES_QUESTITEMS_NOMAD_TECH_ITEM", null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_QuestItems.ST_ItemDescriptions_QuestItems", "ID_ITEMDESCRIPTIONS_QUESTITEMS_NOMADTECHITEM", null), null, ["UI.ItemClassification.Category.Misc.Trinket"], "/Game/Pioneer/Core/UI/UI_Elements/Icons/Items/T_UI_Icon-Noicon.T_UI_Icon-Noicon", "/Game/Pioneer/Core/UI/UI_Elements/Icons/Items/T_UI_Icon-Noicon.T_UI_Icon-Noicon"),
        new("DA_UIMetaData_Salvage_Quest_Official_Shutdown_Documentation", "/Game/Pioneer/Items/Salvage/Quest_Official_Shutdown_Documentation/DA_UIMetaData_Salvage_Quest_Official_Shutdown_Documentation", "UIGameplayItemMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemNames_QuestItems.ST_ItemNames_QuestItems", "ID_ITEMNAMES_QUESTITEMS_OFFICIAL_SHUTDOWN_DOCUMENTATION", null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_QuestItems.ST_ItemDescriptions_QuestItems", "ID_ITEMDESCRIPTIONS_QUESTITEMS_OFFICIALSHUTDOWNDOCUMENTATION", null), null, ["UI.ItemClassification.Category.Misc.Trinket"], "/Game/Pioneer/Items/Salvage/Quest_Official_Shutdown_Documentation/T_UI_Icon_Salvage_Quest_Official_Shutdown_Documentation.T_UI_Icon_Salvage_Quest_Official_Shutdown_Documentation", "/Game/Pioneer/Items/Salvage/Quest_Official_Shutdown_Documentation/T_UI_Icon_Salvage_Quest_Official_Shutdown_Documentation.T_UI_Icon_Salvage_Quest_Official_Shutdown_Documentation"),
        new("DA_UIMetaData_Salvage_Quest_OldMarket_Card", "/Game/Pioneer/Items/Salvage/Quest_OldMarket_Card/DA_UIMetaData_Salvage_Quest_OldMarket_Card", "UIGameplayItemMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemNames_QuestItems.ST_ItemNames_QuestItems", "ID_ITEMNAMES_QUESTITEMS_BUSINESSCARD", null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_QuestItems.ST_ItemDescriptions_QuestItems", "ID_ITEMDESC_QUESTITEM_MERCHANTBUSINESSCARD", null), null, ["UI.ItemClassification.Category.Misc.Trinket"], "/Game/Pioneer/Items/Salvage/Quest_OldMarket_Card/T_UI_Icon_Salvage_Quest_OldMarket_Card.T_UI_Icon_Salvage_Quest_OldMarket_Card", "/Game/Pioneer/Items/Salvage/Quest_OldMarket_Card/T_UI_Icon_Salvage_Quest_OldMarket_Card.T_UI_Icon_Salvage_Quest_OldMarket_Card"),
        new("DA_UIMetaData_Salvage_Quest_OldReport", "/Game/Pioneer/Items/Salvage/Quest_OldReport/DA_UIMetaData_Salvage_Quest_OldReport", "UIGameplayItemMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_WorldObjects.ST_WorldObjects", "ID_WORLDOBJECT_BLUEPRINTS_EVERGREEN", null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_QuestItems.ST_ItemDescriptions_QuestItems", "ID_ITEMDESCRIPTIONS_QUESTITEMS_USED_IN_QUEST_STABLE_HOUSING", null), null, ["UI.ItemClassification.Category.Misc.Trinket"], "/Game/Pioneer/Items/Salvage/Quest_OldReport/T_UI_Icon_Salvage_Quest_OldReport.T_UI_Icon_Salvage_Quest_OldReport", "/Game/Pioneer/Items/Salvage/Quest_OldReport/T_UI_Icon_Salvage_Quest_OldReport.T_UI_Icon_Salvage_Quest_OldReport"),
        new("DA_UIMetaData_Salvage_Quest_Plant", "/Game/Pioneer/Items/Salvage/Quest_Plant/DA_UIMetaData_Salvage_Quest_Plant", "UIGameplayItemMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemNames_QuestItems.ST_ItemNames_QuestItems", "ID_ITEMNAMES_QUESTITEM_NEWPLANT", null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_QuestItems.ST_ItemDescriptions_QuestItems", "ID_ITEMDESC_QUESTITEM_NEWPLANT", null), null, ["UI.ItemClassification.Category.Misc.Trinket"], "/Game/Pioneer/Items/Salvage/Quest_Plant/T_UI_Icon_Salvage_Quest_Plant.T_UI_Icon_Salvage_Quest_Plant", "/Game/Pioneer/Items/Salvage/Quest_Plant/T_UI_Icon_Salvage_Quest_Plant.T_UI_Icon_Salvage_Quest_Plant"),
        new("DA_UIMetaData_Salvage_Quest_PreciousCargo", "/Game/Pioneer/Items/Salvage/Quest_PreciousCargo/DA_UIMetaData_Salvage_Quest_PreciousCargo", "UIGameplayItemMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemNames_QuestItems.ST_ItemNames_QuestItems", "ID_ITEMNAMES_QUESTITEM_PATHOSMODULE", null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemNames_QuestItems.ST_ItemNames_QuestItems", "ID_ITEMNAMES_QUESTITEM_PATHOSMODULE_DESC", null), null, ["UI.ItemClassification.Category.Misc.Trinket"], "/Game/Pioneer/Items/Salvage/Quest_PreciousCargo/T_UI_Icon_PreciousHardDrive.T_UI_Icon_PreciousHardDrive", "/Game/Pioneer/Items/Salvage/Quest_PreciousCargo/T_UI_Icon_PreciousHardDrive.T_UI_Icon_PreciousHardDrive"),
        new("DA_UIMetaData_Salvage_Quest_PrecisionGimbal", "/Game/Pioneer/Items/Salvage/Quest_PrecisionGimbal/DA_UIMetaData_Salvage_Quest_PrecisionGimbal", "UIGameplayItemMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemNames_QuestItems.ST_ItemNames_QuestItems", "ID_ITEMNAMES_QUESTITEMS_PRECISION_GIMBAL", null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_QuestItems.ST_ItemDescriptions_QuestItems", "ID_ITEMDESC_QUESTITEM_PRECISIONGIMBAL", null), null, ["UI.ItemClassification.Category.Misc.Trinket"], "/Game/Pioneer/Items/Salvage/Quest_PrecisionGimbal/T_UI_Icon_Salvage_Quest_PrecisionGimbal.T_UI_Icon_Salvage_Quest_PrecisionGimbal", "/Game/Pioneer/Items/Salvage/Quest_PrecisionGimbal/T_UI_Icon_Salvage_Quest_PrecisionGimbal.T_UI_Icon_Salvage_Quest_PrecisionGimbal"),
        new("DA_UIMetaData_Salvage_Quest_RaiderFlag", "/Game/Pioneer/Items/Salvage/Quest_RaiderFlag/DA_UIMetaData_Salvage_Quest_RaiderFlag", "UIGameplayItemMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemNames_QuestItems.ST_ItemNames_QuestItems", "ID_ITEMNAMES_QUESTITEM_RAIDERFLAG", null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_QuestItems.ST_ItemDescriptions_QuestItems", "ID_ITEMDESC_QUESTITEM_RAIDERFLAG", null), null, ["UI.ItemClassification.Category.Misc.Trinket"], "/Game/Pioneer/Items/Salvage/Quest_RaiderFlag/T_UI_Icon_Salvage_Quest_RaiderFlag.T_UI_Icon_Salvage_Quest_RaiderFlag", "/Game/Pioneer/Items/Salvage/Quest_RaiderFlag/T_UI_Icon_Salvage_Quest_RaiderFlag.T_UI_Icon_Salvage_Quest_RaiderFlag"),
        new("DA_UIMetaData_Salvage_Quest_RareBooks", "/Game/Pioneer/Items/Salvage/Quest_RareBooks/DA_UIMetaData_Salvage_Quest_RareBooks", "UIGameplayItemMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemNames_QuestItems.ST_ItemNames_QuestItems", "ID_ITEMNAMES_QUESTITEMS_RARE_BOOKS", null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_QuestItems.ST_ItemDescriptions_QuestItems", "ID_ITEMDESC_QUESTITEM_RARE_BOOKS", null), null, ["UI.ItemClassification.Category.Misc.Trinket"], "/Game/Pioneer/Items/Salvage/Quest_RareBooks/T_UI_Icon_Salvage_Quest_RareBooks.T_UI_Icon_Salvage_Quest_RareBooks", "/Game/Pioneer/Items/Salvage/Quest_RareBooks/T_UI_Icon_Salvage_Quest_RareBooks.T_UI_Icon_Salvage_Quest_RareBooks"),
    ];

    public static IReadOnlyList<ItemsSalvageBatch21UndecodedExportEntry> UndecodedExports { get; } =
    [
        new("DA_UIMetaData_Salvage_Quest_Mementos", "/Game/Pioneer/Items/Salvage/Quest_Mementos/DA_UIMetaData_Salvage_Quest_Mementos", "DA_UIMetaData_Salvage_Quest_Mementos", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetaData_Salvage_Quest_Moisture_Probe", "/Game/Pioneer/Items/Salvage/Quest_Moisture_Probe/DA_UIMetaData_Salvage_Quest_Moisture_Probe", "DA_UIMetaData_Salvage_Quest_Moisture_Probe", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetaData_Salvage_Quest_NomadTechItem", "/Game/Pioneer/Items/Salvage/Quest_NomadTechItem/DA_UIMetaData_Salvage_Quest_NomadTechItem", "DA_UIMetaData_Salvage_Quest_NomadTechItem", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetaData_Salvage_Quest_Official_Shutdown_Documentation", "/Game/Pioneer/Items/Salvage/Quest_Official_Shutdown_Documentation/DA_UIMetaData_Salvage_Quest_Official_Shutdown_Documentation", "DA_UIMetaData_Salvage_Quest_Official_Shutdown_Documentation", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetaData_Salvage_Quest_OldMarket_Card", "/Game/Pioneer/Items/Salvage/Quest_OldMarket_Card/DA_UIMetaData_Salvage_Quest_OldMarket_Card", "DA_UIMetaData_Salvage_Quest_OldMarket_Card", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetaData_Salvage_Quest_OldReport", "/Game/Pioneer/Items/Salvage/Quest_OldReport/DA_UIMetaData_Salvage_Quest_OldReport", "DA_UIMetaData_Salvage_Quest_OldReport", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetaData_Salvage_Quest_Plant", "/Game/Pioneer/Items/Salvage/Quest_Plant/DA_UIMetaData_Salvage_Quest_Plant", "DA_UIMetaData_Salvage_Quest_Plant", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetaData_Salvage_Quest_PreciousCargo", "/Game/Pioneer/Items/Salvage/Quest_PreciousCargo/DA_UIMetaData_Salvage_Quest_PreciousCargo", "DA_UIMetaData_Salvage_Quest_PreciousCargo", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetaData_Salvage_Quest_PrecisionGimbal", "/Game/Pioneer/Items/Salvage/Quest_PrecisionGimbal/DA_UIMetaData_Salvage_Quest_PrecisionGimbal", "DA_UIMetaData_Salvage_Quest_PrecisionGimbal", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetaData_Salvage_Quest_RaiderFlag", "/Game/Pioneer/Items/Salvage/Quest_RaiderFlag/DA_UIMetaData_Salvage_Quest_RaiderFlag", "DA_UIMetaData_Salvage_Quest_RaiderFlag", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetaData_Salvage_Quest_RareBooks", "/Game/Pioneer/Items/Salvage/Quest_RareBooks/DA_UIMetaData_Salvage_Quest_RareBooks", "DA_UIMetaData_Salvage_Quest_RareBooks", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
    ];
}
