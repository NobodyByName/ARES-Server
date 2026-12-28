namespace Ares.Structs.Game.Inventory;

/// <summary>
/// Extracted localization entry preserving empty source strings as <see langword="null"/>.
/// </summary>
public sealed record UiMetaDataBatch20LocalizationEntry(
    string? History,
    string? Namespace,
    string? Key,
    string? Source);

/// <summary>
/// Extracted <c>DA_Persistence_PurchasableOffer_*</c> export from <c>/Game/Pioneer/UI/MetaData/</c>.
/// </summary>
public sealed record UiMetaDataBatch20PersistenceEntry(
    string AssetName,
    string PackagePath,
    string ExportName,
    string? IdentifierTagName,
    int AssetId);

/// <summary>
/// Extracted <c>DA_PurchasableOffer_*</c> export from <c>/Game/Pioneer/UI/MetaData/</c>.
/// </summary>
public sealed record UiMetaDataBatch20OfferEntry(
    string AssetName,
    string PackagePath,
    string ExportName,
    string? PersistenceDataAsset,
    int DevelopmentAvailability);

/// <summary>
/// Extracted <c>UIPurchasableOfferMetaDataItem_0</c> export from <c>/Game/Pioneer/UI/MetaData/</c>.
/// </summary>
public sealed record UiMetaDataBatch20UiOfferEntry(
    string AssetName,
    string PackagePath,
    string ExportName,
    string? PersistenceDataAsset,
    UiMetaDataBatch20LocalizationEntry? OfferTitle,
    string? OfferImagePath,
    int OfferType);

/// <summary>
/// Undecoded outer <c>UIMetaDataAsset</c> export preserved with <see langword="null"/> properties.
/// </summary>
public sealed record UiMetaDataBatch20UndecodedExportEntry(
    string AssetName,
    string PackagePath,
    string ExportName,
    int SerialSize,
    string SchemaStatus,
    string? Properties);

/// <summary>
/// Verified catalog for extracted batch 20 from <c>/Game/Pioneer/UI/MetaData/</c> (25 packages / 32 exports).
/// </summary>
public static class UiMetaDataBatch20Catalog
{
    public const int PackageCount = 25;
    public const int ExportCount = 32;
    public const int CompleteExportCount = 25;
    public const int UndecodedExportCount = 7;

    public static IReadOnlyList<UiMetaDataBatch20PersistenceEntry> PersistenceEntries { get; } =
    [
        new("DA_Persistence_PurchasableOffer_Skin_Hydroscav_01", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Skins/Hydroscav/DA_Persistence_PurchasableOffer_Skin_Hydroscav_01", "DA_Persistence_PurchasableOffer_Skin_Hydroscav_01", "Online.PurchasableOffer.Skin.Hydroscav", -2144226839),
        new("DA_Persistence_PurchasableOffer_Skin_JanitorOutfit_01", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Skins/JanitorOutfit/DA_Persistence_PurchasableOffer_Skin_JanitorOutfit_01", "DA_Persistence_PurchasableOffer_Skin_JanitorOutfit_01", "Online.PurchasableOffer.Skin.Janitor", 1548124221),
        new("DA_Persistence_PurchasableOffer_Skin_JanitorOutfit_02", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Skins/JanitorOutfit/DA_Persistence_PurchasableOffer_Skin_JanitorOutfit_02", "DA_Persistence_PurchasableOffer_Skin_JanitorOutfit_02", "Online.PurchasableOffer.Skin.Janitor.Janitor2", 315170274),
        new("DA_Persistence_PurchasableOffer_Skin_JanitorOutfit_03", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Skins/JanitorOutfit/DA_Persistence_PurchasableOffer_Skin_JanitorOutfit_03", "DA_Persistence_PurchasableOffer_Skin_JanitorOutfit_03", "Online.PurchasableOffer.Skin.Janitor.Janitor3", 1479216340),
        new("DA_Persistence_PurchasableOffer_Skin_JanitorOutfit_04", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Skins/JanitorOutfit/DA_Persistence_PurchasableOffer_Skin_JanitorOutfit_04", "DA_Persistence_PurchasableOffer_Skin_JanitorOutfit_04", "Online.PurchasableOffer.Skin.Janitor.Janitor4", 1561368433),
        new("DA_Persistence_PurchasableOffer_Skin_JanitorOutfit_05", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Skins/JanitorOutfit/DA_Persistence_PurchasableOffer_Skin_JanitorOutfit_05", "DA_Persistence_PurchasableOffer_Skin_JanitorOutfit_05", "Online.PurchasableOffer.Skin.Janitor.Janitor5", 662387632),
        new("DA_Persistence_PurchasableOffer_Skin_JanitorOutfit_06", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Skins/JanitorOutfit/DA_Persistence_PurchasableOffer_Skin_JanitorOutfit_06", "DA_Persistence_PurchasableOffer_Skin_JanitorOutfit_06", "Online.PurchasableOffer.Skin.Janitor.Janitor6", -297090809),
        new("DA_Persistence_PurchasableOffer_Skin_Lemans", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Skins/Lemans/DA_Persistence_PurchasableOffer_Skin_Lemans", "DA_Persistence_PurchasableOffer_Skin_Lemans", "Online.PurchasableOffer.Skin.Lemans", 1974637564),
        new("DA_Persistence_PurchasableOffer_Skin_Lemans_02", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Skins/Lemans/DA_Persistence_PurchasableOffer_Skin_Lemans_02", "DA_Persistence_PurchasableOffer_Skin_Lemans_02", "Online.PurchasableOffer.Skin.Lemans.Lemans2", -413667323),
        new("DA_Persistence_PurchasableOffer_Skin_Lemans_03", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Skins/Lemans/DA_Persistence_PurchasableOffer_Skin_Lemans_03", "DA_Persistence_PurchasableOffer_Skin_Lemans_03", "Online.PurchasableOffer.Skin.Lemans.Lemans3", 668759903),
        new("DA_Persistence_PurchasableOffer_Skin_Lemans_04", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Skins/Lemans/DA_Persistence_PurchasableOffer_Skin_Lemans_04", "DA_Persistence_PurchasableOffer_Skin_Lemans_04", "Online.PurchasableOffer.Skin.Lemans.Lemans4", -1537037763),
    ];

    public static IReadOnlyList<UiMetaDataBatch20OfferEntry> OfferEntries { get; } =
    [
        new("DA_PurchasableOffer_Skin_Hydroscav_01", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Skins/Hydroscav/DA_PurchasableOffer_Skin_Hydroscav_01", "DA_PurchasableOffer_Skin_Hydroscav_01", null, 2),
        new("DA_PurchasableOffer_Skin_JanitorOutfit_01", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Skins/JanitorOutfit/DA_PurchasableOffer_Skin_JanitorOutfit_01", "DA_PurchasableOffer_Skin_JanitorOutfit_01", null, 2),
        new("DA_PurchasableOffer_Skin_JanitorOutfit_02", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Skins/JanitorOutfit/DA_PurchasableOffer_Skin_JanitorOutfit_02", "DA_PurchasableOffer_Skin_JanitorOutfit_02", null, 2),
        new("DA_PurchasableOffer_Skin_JanitorOutfit_03", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Skins/JanitorOutfit/DA_PurchasableOffer_Skin_JanitorOutfit_03", "DA_PurchasableOffer_Skin_JanitorOutfit_03", null, 2),
        new("DA_PurchasableOffer_Skin_JanitorOutfit_04", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Skins/JanitorOutfit/DA_PurchasableOffer_Skin_JanitorOutfit_04", "DA_PurchasableOffer_Skin_JanitorOutfit_04", null, 2),
        new("DA_PurchasableOffer_Skin_JanitorOutfit_05", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Skins/JanitorOutfit/DA_PurchasableOffer_Skin_JanitorOutfit_05", "DA_PurchasableOffer_Skin_JanitorOutfit_05", null, 2),
        new("DA_PurchasableOffer_Skin_JanitorOutfit_06", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Skins/JanitorOutfit/DA_PurchasableOffer_Skin_JanitorOutfit_06", "DA_PurchasableOffer_Skin_JanitorOutfit_06", null, 2),
    ];

    public static IReadOnlyList<UiMetaDataBatch20UiOfferEntry> UiOfferEntries { get; } =
    [
        new("DA_UIMetaData_PurchasableOffer_Skin_Hydroscav_01", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Skins/Hydroscav/DA_UIMetaData_PurchasableOffer_Skin_Hydroscav_01", "UIPurchasableOfferMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLEOFFER_SKIN_HYDROSCAV", null), "/Game/Pioneer/UI/Assets/Images/Battlepass/Skins/Hydroscav_Basic.Hydroscav_Basic", 1),
        new("DA_UIMetaData_PurchasableOffer_Skin_JanitorOutfit_01", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Skins/JanitorOutfit/DA_UIMetaData_PurchasableOffer_Skin_JanitorOutfit_01", "UIPurchasableOfferMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLEOFFER_SKIN_JANITOR", null), "/Game/Pioneer/UI/Assets/Images/Battlepass/Skins/Janitor_Blue.Janitor_Blue", 1),
        new("DA_UIMetaData_PurchasableOffer_Skin_JanitorOutfit_02", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Skins/JanitorOutfit/DA_UIMetaData_PurchasableOffer_Skin_JanitorOutfit_02", "UIPurchasableOfferMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLEOFFER_SKIN_JANITOR_2", null), "/Game/Pioneer/UI/Assets/Images/Battlepass/Skins/Janitor_Brown.Janitor_Brown", 1),
        new("DA_UIMetaData_PurchasableOffer_Skin_JanitorOutfit_03", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Skins/JanitorOutfit/DA_UIMetaData_PurchasableOffer_Skin_JanitorOutfit_03", "UIPurchasableOfferMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLEOFFER_SKIN_JANITOR_3", null), "/Game/Pioneer/UI/Assets/Images/Battlepass/Skins/Janitor_Green.Janitor_Green", 1),
        new("DA_UIMetaData_PurchasableOffer_Skin_JanitorOutfit_04", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Skins/JanitorOutfit/DA_UIMetaData_PurchasableOffer_Skin_JanitorOutfit_04", "UIPurchasableOfferMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLEOFFER_SKIN_JANITOR_4", null), "/Game/Pioneer/UI/Assets/Images/Battlepass/Skins/Janitor_SportBlue.Janitor_SportBlue", 1),
        new("DA_UIMetaData_PurchasableOffer_Skin_JanitorOutfit_05", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Skins/JanitorOutfit/DA_UIMetaData_PurchasableOffer_Skin_JanitorOutfit_05", "UIPurchasableOfferMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLEOFFER_SKIN_JANITOR_5", null), "/Game/Pioneer/UI/Assets/Images/Battlepass/Skins/Janitor_White.Janitor_White", 1),
        new("DA_UIMetaData_PurchasableOffer_Skin_JanitorOutfit_06", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Skins/JanitorOutfit/DA_UIMetaData_PurchasableOffer_Skin_JanitorOutfit_06", "UIPurchasableOfferMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLEOFFER_SKIN_JANITOR_6", null), "/Game/Pioneer/UI/Assets/Images/Battlepass/Skins/Janitor_PatchWorkBlue.Janitor_PatchWorkBlue", 1),
    ];

    public static IReadOnlyList<UiMetaDataBatch20UndecodedExportEntry> UndecodedExports { get; } =
    [
        new("DA_UIMetaData_PurchasableOffer_Skin_Hydroscav_01", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Skins/Hydroscav/DA_UIMetaData_PurchasableOffer_Skin_Hydroscav_01", "DA_UIMetaData_PurchasableOffer_Skin_Hydroscav_01", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetaData_PurchasableOffer_Skin_JanitorOutfit_01", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Skins/JanitorOutfit/DA_UIMetaData_PurchasableOffer_Skin_JanitorOutfit_01", "DA_UIMetaData_PurchasableOffer_Skin_JanitorOutfit_01", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetaData_PurchasableOffer_Skin_JanitorOutfit_02", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Skins/JanitorOutfit/DA_UIMetaData_PurchasableOffer_Skin_JanitorOutfit_02", "DA_UIMetaData_PurchasableOffer_Skin_JanitorOutfit_02", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetaData_PurchasableOffer_Skin_JanitorOutfit_03", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Skins/JanitorOutfit/DA_UIMetaData_PurchasableOffer_Skin_JanitorOutfit_03", "DA_UIMetaData_PurchasableOffer_Skin_JanitorOutfit_03", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetaData_PurchasableOffer_Skin_JanitorOutfit_04", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Skins/JanitorOutfit/DA_UIMetaData_PurchasableOffer_Skin_JanitorOutfit_04", "DA_UIMetaData_PurchasableOffer_Skin_JanitorOutfit_04", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetaData_PurchasableOffer_Skin_JanitorOutfit_05", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Skins/JanitorOutfit/DA_UIMetaData_PurchasableOffer_Skin_JanitorOutfit_05", "DA_UIMetaData_PurchasableOffer_Skin_JanitorOutfit_05", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetaData_PurchasableOffer_Skin_JanitorOutfit_06", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Skins/JanitorOutfit/DA_UIMetaData_PurchasableOffer_Skin_JanitorOutfit_06", "DA_UIMetaData_PurchasableOffer_Skin_JanitorOutfit_06", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
    ];
}
