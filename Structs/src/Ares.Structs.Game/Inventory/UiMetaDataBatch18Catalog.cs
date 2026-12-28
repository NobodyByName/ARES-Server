namespace Ares.Structs.Game.Inventory;

/// <summary>
/// Extracted localization entry preserving empty source strings as <see langword="null"/>.
/// </summary>
public sealed record UiMetaDataBatch18LocalizationEntry(
    string? History,
    string? Namespace,
    string? Key,
    string? Source);

/// <summary>
/// Extracted <c>DA_Persistence_PurchasableOffer_*</c> export from <c>/Game/Pioneer/UI/MetaData/</c>.
/// </summary>
public sealed record UiMetaDataBatch18PersistenceEntry(
    string AssetName,
    string PackagePath,
    string ExportName,
    string? IdentifierTagName,
    int AssetId);

/// <summary>
/// Extracted <c>DA_PurchasableOffer_*</c> export from <c>/Game/Pioneer/UI/MetaData/</c>.
/// </summary>
public sealed record UiMetaDataBatch18OfferEntry(
    string AssetName,
    string PackagePath,
    string ExportName,
    string? PersistenceDataAsset,
    int DevelopmentAvailability);

/// <summary>
/// Extracted <c>UIPurchasableOfferMetaDataItem_0</c> export from <c>/Game/Pioneer/UI/MetaData/</c>.
/// </summary>
public sealed record UiMetaDataBatch18UiOfferEntry(
    string AssetName,
    string PackagePath,
    string ExportName,
    string? PersistenceDataAsset,
    UiMetaDataBatch18LocalizationEntry? OfferTitle,
    string? OfferImagePath,
    int OfferType);

/// <summary>
/// Undecoded outer <c>UIMetaDataAsset</c> export preserved with <see langword="null"/> properties.
/// </summary>
public sealed record UiMetaDataBatch18UndecodedExportEntry(
    string AssetName,
    string PackagePath,
    string ExportName,
    int SerialSize,
    string SchemaStatus,
    string? Properties);

/// <summary>
/// Verified catalog for extracted batch 18 from <c>/Game/Pioneer/UI/MetaData/</c> (25 packages / 33 exports).
/// </summary>
public static class UiMetaDataBatch18Catalog
{
    public const int PackageCount = 25;
    public const int ExportCount = 33;
    public const int CompleteExportCount = 25;
    public const int UndecodedExportCount = 8;

    public static IReadOnlyList<UiMetaDataBatch18PersistenceEntry> PersistenceEntries { get; } =
    [
        new("DA_Persistence_PurchasableOffer_Skin_CasualPilotOutfit_02", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Skins/CasualPilot/DA_Persistence_PurchasableOffer_Skin_CasualPilotOutfit_02", "DA_Persistence_PurchasableOffer_Skin_CasualPilotOutfit_02", "Online.PurchasableOffer.Skin.CasualPilot.CasualPilot2", 536806095),
        new("DA_Persistence_PurchasableOffer_Skin_CasualPilotOutfit_03", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Skins/CasualPilot/DA_Persistence_PurchasableOffer_Skin_CasualPilotOutfit_03", "DA_Persistence_PurchasableOffer_Skin_CasualPilotOutfit_03", "Online.PurchasableOffer.Skin.CasualPilot.CasualPilot3", -1308842721),
        new("DA_Persistence_PurchasableOffer_Skin_CasualPilotOutfit_04", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Skins/CasualPilot/DA_Persistence_PurchasableOffer_Skin_CasualPilotOutfit_04", "DA_Persistence_PurchasableOffer_Skin_CasualPilotOutfit_04", "Online.PurchasableOffer.Skin.CasualPilot.CasualPilot4", 1336688359),
        new("DA_Persistence_PurchasableOffer_Skin_CasualPilotOutfit_05", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Skins/CasualPilot/DA_Persistence_PurchasableOffer_Skin_CasualPilotOutfit_05", "DA_Persistence_PurchasableOffer_Skin_CasualPilotOutfit_05", "Online.PurchasableOffer.Skin.CasualPilot.CasualPilot5", 814342029),
        new("DA_Persistence_PurchasableOffer_Skin_CasualPilotOutfit_06", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Skins/CasualPilot/DA_Persistence_PurchasableOffer_Skin_CasualPilotOutfit_06", "DA_Persistence_PurchasableOffer_Skin_CasualPilotOutfit_06", "Online.PurchasableOffer.Skin.CasualPilot.CasualPilot6", 1655989037),
        new("DA_Persistence_PurchasableOffer_Haircut_CurlyShort_01", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Skins/CurlyShortHaircut/DA_Persistence_PurchasableOffer_Haircut_CurlyShort_01", "DA_Persistence_PurchasableOffer_Haircut_CurlyShort_01", "Online.PurchasableOffer.Skin.CurlyShortHaircut", 568631394),
        new("DA_Persistence_PurchasableOffer_Trinket_DrumTrinket", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Skins/DrumTrinket/DA_Persistence_PurchasableOffer_Trinket_DrumTrinket", "DA_Persistence_PurchasableOffer_Trinket_DrumTrinket", "Online.PurchasableOffer.Trinkets.DrumTrinket", -271991037),
        new("DA_Persistence_PurchasableOffer_Skin_Greenhorn_01", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Skins/Greenhorn/DA_Persistence_PurchasableOffer_Skin_Greenhorn_01", "DA_Persistence_PurchasableOffer_Skin_Greenhorn_01", "Online.PurchasableOffer.Skin.Greenhorn", -330996099),
        new("DA_Persistence_PurchasableOffer_Skin_Greenhorn_02", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Skins/Greenhorn/DA_Persistence_PurchasableOffer_Skin_Greenhorn_02", "DA_Persistence_PurchasableOffer_Skin_Greenhorn_02", "Online.PurchasableOffer.Skin.Greenhorn.Greenhorn2", 1158589484),
    ];

    public static IReadOnlyList<UiMetaDataBatch18OfferEntry> OfferEntries { get; } =
    [
        new("DA_PurchasableOffer_Skin_CasualPilotOutfit_01", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Skins/CasualPilot/DA_PurchasableOffer_Skin_CasualPilotOutfit_01", "DA_PurchasableOffer_Skin_CasualPilotOutfit_01", null, 2),
        new("DA_PurchasableOffer_Skin_CasualPilotOutfit_02", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Skins/CasualPilot/DA_PurchasableOffer_Skin_CasualPilotOutfit_02", "DA_PurchasableOffer_Skin_CasualPilotOutfit_02", null, 2),
        new("DA_PurchasableOffer_Skin_CasualPilotOutfit_03", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Skins/CasualPilot/DA_PurchasableOffer_Skin_CasualPilotOutfit_03", "DA_PurchasableOffer_Skin_CasualPilotOutfit_03", null, 2),
        new("DA_PurchasableOffer_Skin_CasualPilotOutfit_04", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Skins/CasualPilot/DA_PurchasableOffer_Skin_CasualPilotOutfit_04", "DA_PurchasableOffer_Skin_CasualPilotOutfit_04", null, 2),
        new("DA_PurchasableOffer_Skin_CasualPilotOutfit_05", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Skins/CasualPilot/DA_PurchasableOffer_Skin_CasualPilotOutfit_05", "DA_PurchasableOffer_Skin_CasualPilotOutfit_05", null, 2),
        new("DA_PurchasableOffer_Skin_CasualPilotOutfit_06", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Skins/CasualPilot/DA_PurchasableOffer_Skin_CasualPilotOutfit_06", "DA_PurchasableOffer_Skin_CasualPilotOutfit_06", null, 2),
        new("DA_PurchasableOffer_Hair_CurlyShort_01", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Skins/CurlyShortHaircut/DA_PurchasableOffer_Hair_CurlyShort_01", "DA_PurchasableOffer_Hair_CurlyShort_01", null, 2),
        new("DA_PurchasableOffer_Trinket_DrumTrinket", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Skins/DrumTrinket/DA_PurchasableOffer_Trinket_DrumTrinket", "DA_PurchasableOffer_Trinket_DrumTrinket", null, 2),
    ];

    public static IReadOnlyList<UiMetaDataBatch18UiOfferEntry> UiOfferEntries { get; } =
    [
        new("DA_UIMetaData_PurchasableOffer_Skin_CasualPilotOutfit_01", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Skins/CasualPilot/DA_UIMetaData_PurchasableOffer_Skin_CasualPilotOutfit_01", "UIPurchasableOfferMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLEOFFER_SKIN_CASUALPILOT", null), "/Game/Pioneer/UI/Assets/Images/Battlepass/Skins/CasualPilot_YellowBlue.CasualPilot_YellowBlue", 1),
        new("DA_UIMetaData_PurchasableOffer_Skin_CasualPilotOutfit_02", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Skins/CasualPilot/DA_UIMetaData_PurchasableOffer_Skin_CasualPilotOutfit_02", "UIPurchasableOfferMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLEOFFER_SKIN_CASUALPILOT_2", null), "/Game/Pioneer/UI/Assets/Images/Battlepass/Skins/CasualPilot_GreenWhite.CasualPilot_GreenWhite", 1),
        new("DA_UIMetaData_PurchasableOffer_Skin_CasualPilotOutfit_03", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Skins/CasualPilot/DA_UIMetaData_PurchasableOffer_Skin_CasualPilotOutfit_03", "UIPurchasableOfferMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLEOFFER_SKIN_CASUALPILOT_3", null), "/Game/Pioneer/UI/Assets/Images/Battlepass/Skins/CasualPilot_WhiteTeal.CasualPilot_WhiteTeal", 1),
        new("DA_UIMetaData_PurchasableOffer_Skin_CasualPilotOutfit_04", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Skins/CasualPilot/DA_UIMetaData_PurchasableOffer_Skin_CasualPilotOutfit_04", "UIPurchasableOfferMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLEOFFER_SKIN_CASUALPILOT_4", null), "/Game/Pioneer/UI/Assets/Images/Battlepass/Skins/CasualPilot_RedBlack.CasualPilot_RedBlack", 1),
        new("DA_UIMetaData_PurchasableOffer_Skin_CasualPilotOutfit_05", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Skins/CasualPilot/DA_UIMetaData_PurchasableOffer_Skin_CasualPilotOutfit_05", "UIPurchasableOfferMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLEOFFER_SKIN_CASUALPILOT_5", null), "/Game/Pioneer/UI/Assets/Images/Battlepass/Skins/CasualPilot_RedWhite.CasualPilot_RedWhite", 1),
        new("DA_UIMetaData_PurchasableOffer_Skin_CasualPilotOutfit_06", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Skins/CasualPilot/DA_UIMetaData_PurchasableOffer_Skin_CasualPilotOutfit_06", "UIPurchasableOfferMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLEOFFER_SKIN_CASUALPILOT_6", null), "/Game/Pioneer/UI/Assets/Images/Battlepass/Skins/CasualPilot_BlackOrange.CasualPilot_BlackOrange", 1),
        new("DA_UIMetaData_PurchasableOffer_Hair_CurlyShort_01", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Skins/CurlyShortHaircut/DA_UIMetaData_PurchasableOffer_Hair_CurlyShort_01", "UIPurchasableOfferMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLEOFFER_HAIRCUT_CURLYSHORT", null), "/Game/Pioneer/Items/Characters/Skins/Hair/CurlyShort/T_UI_Hair_CurlyShort.T_UI_Hair_CurlyShort", 1),
        new("DA_UIMetaData_PurchasableOffer_Trinket_DrumTrinket", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Skins/DrumTrinket/DA_UIMetaData_PurchasableOffer_Trinket_DrumTrinket", "UIPurchasableOfferMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLEOFFER_TRINKET_URN", null), "/Game/Pioneer/UI/Assets/Images/Battlepass/Attachments/Drum_Basic.Drum_Basic", 1),
    ];

    public static IReadOnlyList<UiMetaDataBatch18UndecodedExportEntry> UndecodedExports { get; } =
    [
        new("DA_UIMetaData_PurchasableOffer_Skin_CasualPilotOutfit_01", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Skins/CasualPilot/DA_UIMetaData_PurchasableOffer_Skin_CasualPilotOutfit_01", "DA_UIMetaData_PurchasableOffer_Skin_CasualPilotOutfit_01", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetaData_PurchasableOffer_Skin_CasualPilotOutfit_02", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Skins/CasualPilot/DA_UIMetaData_PurchasableOffer_Skin_CasualPilotOutfit_02", "DA_UIMetaData_PurchasableOffer_Skin_CasualPilotOutfit_02", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetaData_PurchasableOffer_Skin_CasualPilotOutfit_03", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Skins/CasualPilot/DA_UIMetaData_PurchasableOffer_Skin_CasualPilotOutfit_03", "DA_UIMetaData_PurchasableOffer_Skin_CasualPilotOutfit_03", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetaData_PurchasableOffer_Skin_CasualPilotOutfit_04", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Skins/CasualPilot/DA_UIMetaData_PurchasableOffer_Skin_CasualPilotOutfit_04", "DA_UIMetaData_PurchasableOffer_Skin_CasualPilotOutfit_04", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetaData_PurchasableOffer_Skin_CasualPilotOutfit_05", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Skins/CasualPilot/DA_UIMetaData_PurchasableOffer_Skin_CasualPilotOutfit_05", "DA_UIMetaData_PurchasableOffer_Skin_CasualPilotOutfit_05", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetaData_PurchasableOffer_Skin_CasualPilotOutfit_06", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Skins/CasualPilot/DA_UIMetaData_PurchasableOffer_Skin_CasualPilotOutfit_06", "DA_UIMetaData_PurchasableOffer_Skin_CasualPilotOutfit_06", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetaData_PurchasableOffer_Hair_CurlyShort_01", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Skins/CurlyShortHaircut/DA_UIMetaData_PurchasableOffer_Hair_CurlyShort_01", "DA_UIMetaData_PurchasableOffer_Hair_CurlyShort_01", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetaData_PurchasableOffer_Trinket_DrumTrinket", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Skins/DrumTrinket/DA_UIMetaData_PurchasableOffer_Trinket_DrumTrinket", "DA_UIMetaData_PurchasableOffer_Trinket_DrumTrinket", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
    ];
}
