namespace Ares.Structs.Game.Inventory;

/// <summary>
/// Extracted localization entry preserving empty source strings as <see langword="null"/>.
/// </summary>
public sealed record UiMetaDataBatch19LocalizationEntry(
    string? History,
    string? Namespace,
    string? Key,
    string? Source);

/// <summary>
/// Extracted <c>DA_Persistence_PurchasableOffer_*</c> export from <c>/Game/Pioneer/UI/MetaData/</c>.
/// </summary>
public sealed record UiMetaDataBatch19PersistenceEntry(
    string AssetName,
    string PackagePath,
    string ExportName,
    string? IdentifierTagName,
    int AssetId);

/// <summary>
/// Extracted <c>DA_PurchasableOffer_*</c> export from <c>/Game/Pioneer/UI/MetaData/</c>.
/// </summary>
public sealed record UiMetaDataBatch19OfferEntry(
    string AssetName,
    string PackagePath,
    string ExportName,
    string? PersistenceDataAsset,
    int DevelopmentAvailability);

/// <summary>
/// Extracted <c>UIPurchasableOfferMetaDataItem_0</c> export from <c>/Game/Pioneer/UI/MetaData/</c>.
/// </summary>
public sealed record UiMetaDataBatch19UiOfferEntry(
    string AssetName,
    string PackagePath,
    string ExportName,
    string? PersistenceDataAsset,
    UiMetaDataBatch19LocalizationEntry? OfferTitle,
    string? OfferImagePath,
    int OfferType);

/// <summary>
/// Undecoded outer <c>UIMetaDataAsset</c> export preserved with <see langword="null"/> properties.
/// </summary>
public sealed record UiMetaDataBatch19UndecodedExportEntry(
    string AssetName,
    string PackagePath,
    string ExportName,
    int SerialSize,
    string SchemaStatus,
    string? Properties);

/// <summary>
/// Verified catalog for extracted batch 19 from <c>/Game/Pioneer/UI/MetaData/</c> (25 packages / 34 exports).
/// </summary>
public static class UiMetaDataBatch19Catalog
{
    public const int PackageCount = 25;
    public const int ExportCount = 34;
    public const int CompleteExportCount = 25;
    public const int UndecodedExportCount = 9;

    public static IReadOnlyList<UiMetaDataBatch19PersistenceEntry> PersistenceEntries { get; } =
    [
        new("DA_Persistence_PurchasableOffer_Skin_Greenhorn_03", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Skins/Greenhorn/DA_Persistence_PurchasableOffer_Skin_Greenhorn_03", "DA_Persistence_PurchasableOffer_Skin_Greenhorn_03", "Online.PurchasableOffer.Skin.Greenhorn.Greenhorn3", 70038412),
        new("DA_Persistence_PurchasableOffer_Skin_Greenhorn_04", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Skins/Greenhorn/DA_Persistence_PurchasableOffer_Skin_Greenhorn_04", "DA_Persistence_PurchasableOffer_Skin_Greenhorn_04", "Online.PurchasableOffer.Skin.Greenhorn.Greenhorn4", 148010645),
        new("DA_Persistence_PurchasableOffer_Skin_Greenhorn_05", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Skins/Greenhorn/DA_Persistence_PurchasableOffer_Skin_Greenhorn_05", "DA_Persistence_PurchasableOffer_Skin_Greenhorn_05", "Online.PurchasableOffer.Skin.Greenhorn.Greenhorn5", 1118092892),
        new("DA_Persistence_PurchasableOffer_Skin_Greenhorn_06", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Skins/Greenhorn/DA_Persistence_PurchasableOffer_Skin_Greenhorn_06", "DA_Persistence_PurchasableOffer_Skin_Greenhorn_06", "Online.PurchasableOffer.Skin.Greenhorn.Greenhorn6", 318138552),
        new("DA_Persistence_PurchasableOffer_Skin_Greenhorn_07", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Skins/Greenhorn/DA_Persistence_PurchasableOffer_Skin_Greenhorn_07", "DA_Persistence_PurchasableOffer_Skin_Greenhorn_07", "Online.PurchasableOffer.Skin.Greenhorn.Greenhorn7", -432972532),
        new("DA_Persistence_PurchasableOffer_Skin_GSuitOutfit_01", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Skins/GSuitOutfit/DA_Persistence_PurchasableOffer_Skin_GSuitOutfit_01", "DA_Persistence_PurchasableOffer_Skin_GSuitOutfit_01", "Online.PurchasableOffer.Skin.GSuit", -153143058),
        new("DA_Persistence_PurchasableOffer_Skin_HardcaseBackpack", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Skins/HardcaseBackpack/DA_Persistence_PurchasableOffer_Skin_HardcaseBackpack", "DA_Persistence_PurchasableOffer_Skin_HardcaseBackpack", "Online.PurchasableOffer.Skin.HardcaseBackpack", 1220369713),
    ];

    public static IReadOnlyList<UiMetaDataBatch19OfferEntry> OfferEntries { get; } =
    [
        new("DA_PurchasableOffer_Skin_Greenhorn_01", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Skins/Greenhorn/DA_PurchasableOffer_Skin_Greenhorn_01", "DA_PurchasableOffer_Skin_Greenhorn_01", null, 2),
        new("DA_PurchasableOffer_Skin_Greenhorn_02", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Skins/Greenhorn/DA_PurchasableOffer_Skin_Greenhorn_02", "DA_PurchasableOffer_Skin_Greenhorn_02", null, 2),
        new("DA_PurchasableOffer_Skin_Greenhorn_03", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Skins/Greenhorn/DA_PurchasableOffer_Skin_Greenhorn_03", "DA_PurchasableOffer_Skin_Greenhorn_03", null, 2),
        new("DA_PurchasableOffer_Skin_Greenhorn_04", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Skins/Greenhorn/DA_PurchasableOffer_Skin_Greenhorn_04", "DA_PurchasableOffer_Skin_Greenhorn_04", null, 2),
        new("DA_PurchasableOffer_Skin_Greenhorn_05", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Skins/Greenhorn/DA_PurchasableOffer_Skin_Greenhorn_05", "DA_PurchasableOffer_Skin_Greenhorn_05", null, 2),
        new("DA_PurchasableOffer_Skin_Greenhorn_06", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Skins/Greenhorn/DA_PurchasableOffer_Skin_Greenhorn_06", "DA_PurchasableOffer_Skin_Greenhorn_06", null, 2),
        new("DA_PurchasableOffer_Skin_Greenhorn_07", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Skins/Greenhorn/DA_PurchasableOffer_Skin_Greenhorn_07", "DA_PurchasableOffer_Skin_Greenhorn_07", null, 2),
        new("DA_PurchasableOffer_Skin_GSuitOutfit_01", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Skins/GSuitOutfit/DA_PurchasableOffer_Skin_GSuitOutfit_01", "DA_PurchasableOffer_Skin_GSuitOutfit_01", null, 2),
        new("DA_PurchasableOffer_Skin_HardcaseBackpack", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Skins/HardcaseBackpack/DA_PurchasableOffer_Skin_HardcaseBackpack", "DA_PurchasableOffer_Skin_HardcaseBackpack", null, 2),
    ];

    public static IReadOnlyList<UiMetaDataBatch19UiOfferEntry> UiOfferEntries { get; } =
    [
        new("DA_UIMetaData_PurchasableOffer_Skin_Greenhorn_01", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Skins/Greenhorn/DA_UIMetaData_PurchasableOffer_Skin_Greenhorn_01", "UIPurchasableOfferMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLEOFFER_SKIN_GREENHORN", null), "/Game/Pioneer/UI/Assets/Images/Battlepass/Skins/Greenhorn_GreyOlive.Greenhorn_GreyOlive", 1),
        new("DA_UIMetaData_PurchasableOffer_Skin_Greenhorn_02", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Skins/Greenhorn/DA_UIMetaData_PurchasableOffer_Skin_Greenhorn_02", "UIPurchasableOfferMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLEOFFER_SKIN_GREENHORN_2", null), "/Game/Pioneer/UI/Assets/Images/Battlepass/Skins/Greenhorn_GreenWhite.Greenhorn_GreenWhite", 1),
        new("DA_UIMetaData_PurchasableOffer_Skin_Greenhorn_03", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Skins/Greenhorn/DA_UIMetaData_PurchasableOffer_Skin_Greenhorn_03", "UIPurchasableOfferMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLEOFFER_SKIN_GREENHORN_3", null), "/Game/Pioneer/UI/Assets/Images/Battlepass/Skins/Greenhorn_BlueRed.Greenhorn_BlueRed", 1),
        new("DA_UIMetaData_PurchasableOffer_Skin_Greenhorn_04", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Skins/Greenhorn/DA_UIMetaData_PurchasableOffer_Skin_Greenhorn_04", "UIPurchasableOfferMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLEOFFER_SKIN_GREENHORN_4", null), "/Game/Pioneer/UI/Assets/Images/Battlepass/Skins/Greenhorn_Green.Greenhorn_Green", 1),
        new("DA_UIMetaData_PurchasableOffer_Skin_Greenhorn_05", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Skins/Greenhorn/DA_UIMetaData_PurchasableOffer_Skin_Greenhorn_05", "UIPurchasableOfferMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLEOFFER_SKIN_GREENHORN_5", null), "/Game/Pioneer/UI/Assets/Images/Battlepass/Skins/Greenhorn_BlueOrange.Greenhorn_BlueOrange", 1),
        new("DA_UIMetaData_PurchasableOffer_Skin_Greenhorn_06", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Skins/Greenhorn/DA_UIMetaData_PurchasableOffer_Skin_Greenhorn_06", "UIPurchasableOfferMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLEOFFER_SKIN_GREENHORN_6", null), "/Game/Pioneer/UI/Assets/Images/Battlepass/Skins/Greenhorn_Blue.Greenhorn_Blue", 1),
        new("DA_UIMetaData_PurchasableOffer_Skin_Greenhorn_07", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Skins/Greenhorn/DA_UIMetaData_PurchasableOffer_Skin_Greenhorn_07", "UIPurchasableOfferMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLEOFFER_SKIN_GREENHORN_7", null), "/Game/Pioneer/UI/Assets/Images/Battlepass/Skins/Greenhorn_RedWhite.Greenhorn_RedWhite", 1),
        new("DA_UIMetaData_PurchasableOffer_Skin_GSuitOutfit_01", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Skins/GSuitOutfit/DA_UIMetaData_PurchasableOffer_Skin_GSuitOutfit_01", "UIPurchasableOfferMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLEOFFER_SKIN_GSUIT", null), "/Game/Pioneer/UI/Assets/Images/Battlepass/Skins/GSuit_Basic.GSuit_Basic", 1),
        new("DA_UIMetaData_PurchasableOffer_Skin_HardcaseBackpack", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Skins/HardcaseBackpack/DA_UIMetaData_PurchasableOffer_Skin_HardcaseBackpack", "UIPurchasableOfferMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLE_SKIN_HARDCASEBACKPACK", null), "/Game/Pioneer/UI/Assets/Images/Battlepass/Backpacks/HardCase_Basic.HardCase_Basic", 1),
    ];

    public static IReadOnlyList<UiMetaDataBatch19UndecodedExportEntry> UndecodedExports { get; } =
    [
        new("DA_UIMetaData_PurchasableOffer_Skin_Greenhorn_01", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Skins/Greenhorn/DA_UIMetaData_PurchasableOffer_Skin_Greenhorn_01", "DA_UIMetaData_PurchasableOffer_Skin_Greenhorn_01", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetaData_PurchasableOffer_Skin_Greenhorn_02", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Skins/Greenhorn/DA_UIMetaData_PurchasableOffer_Skin_Greenhorn_02", "DA_UIMetaData_PurchasableOffer_Skin_Greenhorn_02", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetaData_PurchasableOffer_Skin_Greenhorn_03", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Skins/Greenhorn/DA_UIMetaData_PurchasableOffer_Skin_Greenhorn_03", "DA_UIMetaData_PurchasableOffer_Skin_Greenhorn_03", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetaData_PurchasableOffer_Skin_Greenhorn_04", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Skins/Greenhorn/DA_UIMetaData_PurchasableOffer_Skin_Greenhorn_04", "DA_UIMetaData_PurchasableOffer_Skin_Greenhorn_04", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetaData_PurchasableOffer_Skin_Greenhorn_05", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Skins/Greenhorn/DA_UIMetaData_PurchasableOffer_Skin_Greenhorn_05", "DA_UIMetaData_PurchasableOffer_Skin_Greenhorn_05", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetaData_PurchasableOffer_Skin_Greenhorn_06", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Skins/Greenhorn/DA_UIMetaData_PurchasableOffer_Skin_Greenhorn_06", "DA_UIMetaData_PurchasableOffer_Skin_Greenhorn_06", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetaData_PurchasableOffer_Skin_Greenhorn_07", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Skins/Greenhorn/DA_UIMetaData_PurchasableOffer_Skin_Greenhorn_07", "DA_UIMetaData_PurchasableOffer_Skin_Greenhorn_07", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetaData_PurchasableOffer_Skin_GSuitOutfit_01", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Skins/GSuitOutfit/DA_UIMetaData_PurchasableOffer_Skin_GSuitOutfit_01", "DA_UIMetaData_PurchasableOffer_Skin_GSuitOutfit_01", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetaData_PurchasableOffer_Skin_HardcaseBackpack", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Skins/HardcaseBackpack/DA_UIMetaData_PurchasableOffer_Skin_HardcaseBackpack", "DA_UIMetaData_PurchasableOffer_Skin_HardcaseBackpack", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
    ];
}
