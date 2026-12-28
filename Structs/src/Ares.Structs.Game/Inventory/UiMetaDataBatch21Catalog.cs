namespace Ares.Structs.Game.Inventory;

/// <summary>
/// Extracted localization entry preserving empty source strings as <see langword="null"/>.
/// </summary>
public sealed record UiMetaDataBatch21LocalizationEntry(
    string? History,
    string? Namespace,
    string? Key,
    string? Source);

/// <summary>
/// Extracted <c>DA_Persistence_PurchasableOffer_*</c> export from <c>/Game/Pioneer/UI/MetaData/</c>.
/// </summary>
public sealed record UiMetaDataBatch21PersistenceEntry(
    string AssetName,
    string PackagePath,
    string ExportName,
    string? IdentifierTagName,
    int AssetId);

/// <summary>
/// Extracted <c>DA_PurchasableOffer_*</c> export from <c>/Game/Pioneer/UI/MetaData/</c>.
/// </summary>
public sealed record UiMetaDataBatch21OfferEntry(
    string AssetName,
    string PackagePath,
    string ExportName,
    string? PersistenceDataAsset,
    int DevelopmentAvailability);

/// <summary>
/// Extracted <c>UIPurchasableOfferMetaDataItem_0</c> export from <c>/Game/Pioneer/UI/MetaData/</c>.
/// </summary>
public sealed record UiMetaDataBatch21UiOfferEntry(
    string AssetName,
    string PackagePath,
    string ExportName,
    string? PersistenceDataAsset,
    UiMetaDataBatch21LocalizationEntry? OfferTitle,
    string? OfferImagePath,
    int OfferType);

/// <summary>
/// Undecoded outer <c>UIMetaDataAsset</c> export preserved with <see langword="null"/> properties.
/// </summary>
public sealed record UiMetaDataBatch21UndecodedExportEntry(
    string AssetName,
    string PackagePath,
    string ExportName,
    int SerialSize,
    string SchemaStatus,
    string? Properties);

/// <summary>
/// Verified catalog for extracted batch 21 from <c>/Game/Pioneer/UI/MetaData/</c> (25 packages / 32 exports).
/// </summary>
public static class UiMetaDataBatch21Catalog
{
    public const int PackageCount = 25;
    public const int ExportCount = 32;
    public const int CompleteExportCount = 25;
    public const int UndecodedExportCount = 7;

    public static IReadOnlyList<UiMetaDataBatch21PersistenceEntry> PersistenceEntries { get; } =
    [
        new("DA_Persistence_PurchasableOffer_Skin_Lemans_05", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Skins/Lemans/DA_Persistence_PurchasableOffer_Skin_Lemans_05", "DA_Persistence_PurchasableOffer_Skin_Lemans_05", "Online.PurchasableOffer.Skin.Lemans.Lemans5", 503253597),
        new("DA_Persistence_PurchasableOffer_Skin_ScoutBackpack", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Skins/ScoutBackpack/DA_Persistence_PurchasableOffer_Skin_ScoutBackpack", "DA_Persistence_PurchasableOffer_Skin_ScoutBackpack", "Online.PurchasableOffer.Skin.ScoutBackpack", -1577772193),
        new("DA_Persistence_PurchasableOffer_Skin_SurvivalBackpack", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Skins/SurvivalBackpack/DA_Persistence_PurchasableOffer_Skin_SurvivalBackpack", "DA_Persistence_PurchasableOffer_Skin_SurvivalBackpack", "Online.PurchasableOffer.Skin.SurvivalBackpack", -1892340432),
        new("DA_Persistence_PurchasableOffer_Skin_TheKidOutfit_01", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Skins/TheKid/DA_Persistence_PurchasableOffer_Skin_TheKidOutfit_01", "DA_Persistence_PurchasableOffer_Skin_TheKidOutfit_01", "Online.PurchasableOffer.Skin.TheKid", 476119107),
        new("DA_Persistence_PurchasableOffer_Skin_TheKidOutfit_02", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Skins/TheKid/DA_Persistence_PurchasableOffer_Skin_TheKidOutfit_02", "DA_Persistence_PurchasableOffer_Skin_TheKidOutfit_02", "Online.PurchasableOffer.Skin.TheKid.TheKid2", 1457094455),
        new("DA_Persistence_PurchasableOffer_Skin_TheKidOutfit_03", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Skins/TheKid/DA_Persistence_PurchasableOffer_Skin_TheKidOutfit_03", "DA_Persistence_PurchasableOffer_Skin_TheKidOutfit_03", "Online.PurchasableOffer.Skin.TheKid.TheKid3", 885180165),
        new("DA_Persistence_PurchasableOffer_Skin_TheKidOutfit_04", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Skins/TheKid/DA_Persistence_PurchasableOffer_Skin_TheKidOutfit_04", "DA_Persistence_PurchasableOffer_Skin_TheKidOutfit_04", "Online.PurchasableOffer.Skin.TheKid.TheKid4", -1367977234),
        new("DA_Persistence_PurchasableOffer_Skin_TheKidOutfit_05", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Skins/TheKid/DA_Persistence_PurchasableOffer_Skin_TheKidOutfit_05", "DA_Persistence_PurchasableOffer_Skin_TheKidOutfit_05", "Online.PurchasableOffer.Skin.TheKid.TheKid5", -1855010401),
    ];

    public static IReadOnlyList<UiMetaDataBatch21OfferEntry> OfferEntries { get; } =
    [
        new("DA_PurchasableOffer_Skin_Lemans", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Skins/Lemans/DA_PurchasableOffer_Skin_Lemans", "DA_PurchasableOffer_Skin_Lemans", null, 2),
        new("DA_PurchasableOffer_Skin_Lemans_02", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Skins/Lemans/DA_PurchasableOffer_Skin_Lemans_02", "DA_PurchasableOffer_Skin_Lemans_02", null, 2),
        new("DA_PurchasableOffer_Skin_Lemans_03", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Skins/Lemans/DA_PurchasableOffer_Skin_Lemans_03", "DA_PurchasableOffer_Skin_Lemans_03", null, 2),
        new("DA_PurchasableOffer_Skin_Lemans_04", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Skins/Lemans/DA_PurchasableOffer_Skin_Lemans_04", "DA_PurchasableOffer_Skin_Lemans_04", null, 2),
        new("DA_PurchasableOffer_Skin_Lemans_05", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Skins/Lemans/DA_PurchasableOffer_Skin_Lemans_05", "DA_PurchasableOffer_Skin_Lemans_05", null, 2),
        new("DA_PurchasableOffer_Skin_ScoutBackpack", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Skins/ScoutBackpack/DA_PurchasableOffer_Skin_ScoutBackpack", "DA_PurchasableOffer_Skin_ScoutBackpack", null, 2),
        new("DA_PurchasableOffer_Skin_SurvivalBackpack", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Skins/SurvivalBackpack/DA_PurchasableOffer_Skin_SurvivalBackpack", "DA_PurchasableOffer_Skin_SurvivalBackpack", null, 2),
        new("DA_PurchasableOffer_Skin_TheKidOutfit_01", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Skins/TheKid/DA_PurchasableOffer_Skin_TheKidOutfit_01", "DA_PurchasableOffer_Skin_TheKidOutfit_01", null, 2),
        new("DA_PurchasableOffer_Skin_TheKidOutfit_02", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Skins/TheKid/DA_PurchasableOffer_Skin_TheKidOutfit_02", "DA_PurchasableOffer_Skin_TheKidOutfit_02", null, 2),
        new("DA_PurchasableOffer_Skin_TheKidOutfit_03", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Skins/TheKid/DA_PurchasableOffer_Skin_TheKidOutfit_03", "DA_PurchasableOffer_Skin_TheKidOutfit_03", null, 2),
    ];

    public static IReadOnlyList<UiMetaDataBatch21UiOfferEntry> UiOfferEntries { get; } =
    [
        new("DA_UIMetaData_PurchasableOffer_Skin_Lemans", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Skins/Lemans/DA_UIMetaData_PurchasableOffer_Skin_Lemans", "UIPurchasableOfferMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLE_SKIN_LEMANS", null), "/Game/Pioneer/UI/Assets/Images/Battlepass/Skins/Lemans_WhiteRed.Lemans_WhiteRed", 1),
        new("DA_UIMetaData_PurchasableOffer_Skin_Lemans_02", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Skins/Lemans/DA_UIMetaData_PurchasableOffer_Skin_Lemans_02", "UIPurchasableOfferMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_CharacterSkins.ST_CharacterSkins", "ID_PLAYERSKIN_LEMANS", null), "/Game/Pioneer/UI/Assets/Images/Battlepass/Skins/Lemans_Blue.Lemans_Blue", 1),
        new("DA_UIMetaData_PurchasableOffer_Skin_Lemans_03", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Skins/Lemans/DA_UIMetaData_PurchasableOffer_Skin_Lemans_03", "UIPurchasableOfferMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_CharacterSkins.ST_CharacterSkins", "ID_PLAYERSKIN_LEMANS", null), "/Game/Pioneer/UI/Assets/Images/Battlepass/Skins/Lemans_Yellow.Lemans_Yellow", 1),
        new("DA_UIMetaData_PurchasableOffer_Skin_Lemans_04", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Skins/Lemans/DA_UIMetaData_PurchasableOffer_Skin_Lemans_04", "UIPurchasableOfferMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_CharacterSkins.ST_CharacterSkins", "ID_PLAYERSKIN_LEMANS", null), "/Game/Pioneer/UI/Assets/Images/Battlepass/Skins/Lemans_WhiteOrange.Lemans_WhiteOrange", 1),
        new("DA_UIMetaData_PurchasableOffer_Skin_Lemans_05", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Skins/Lemans/DA_UIMetaData_PurchasableOffer_Skin_Lemans_05", "UIPurchasableOfferMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_CharacterSkins.ST_CharacterSkins", "ID_PLAYERSKIN_LEMANS", null), "/Game/Pioneer/UI/Assets/Images/Battlepass/Skins/Lemans_BlackOrange.Lemans_BlackOrange", 1),
        new("DA_UIMetaData_PurchasableOffer_Skin_ScoutBackpack", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Skins/ScoutBackpack/DA_UIMetaData_PurchasableOffer_Skin_ScoutBackpack", "UIPurchasableOfferMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLE_SKIN_SCOUTBACKPACK", null), "/Game/Pioneer/Items/Characters/Skins/BackpackContainer/Scout/T_UI_BackpackContainer_Scout.T_UI_BackpackContainer_Scout", 1),
        new("DA_UIMetaData_PurchasableOffer_Skin_SurvivalBackpack", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Skins/SurvivalBackpack/DA_UIMetaData_PurchasableOffer_Skin_SurvivalBackpack", "UIPurchasableOfferMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLE_SKIN_SURVIVALBACKPACK", null), "/Game/Pioneer/UI/Assets/Images/Battlepass/Backpacks/SurvivalBag_Basic.SurvivalBag_Basic", 1),
    ];

    public static IReadOnlyList<UiMetaDataBatch21UndecodedExportEntry> UndecodedExports { get; } =
    [
        new("DA_UIMetaData_PurchasableOffer_Skin_Lemans", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Skins/Lemans/DA_UIMetaData_PurchasableOffer_Skin_Lemans", "DA_UIMetaData_PurchasableOffer_Skin_Lemans", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetaData_PurchasableOffer_Skin_Lemans_02", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Skins/Lemans/DA_UIMetaData_PurchasableOffer_Skin_Lemans_02", "DA_UIMetaData_PurchasableOffer_Skin_Lemans_02", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetaData_PurchasableOffer_Skin_Lemans_03", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Skins/Lemans/DA_UIMetaData_PurchasableOffer_Skin_Lemans_03", "DA_UIMetaData_PurchasableOffer_Skin_Lemans_03", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetaData_PurchasableOffer_Skin_Lemans_04", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Skins/Lemans/DA_UIMetaData_PurchasableOffer_Skin_Lemans_04", "DA_UIMetaData_PurchasableOffer_Skin_Lemans_04", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetaData_PurchasableOffer_Skin_Lemans_05", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Skins/Lemans/DA_UIMetaData_PurchasableOffer_Skin_Lemans_05", "DA_UIMetaData_PurchasableOffer_Skin_Lemans_05", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetaData_PurchasableOffer_Skin_ScoutBackpack", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Skins/ScoutBackpack/DA_UIMetaData_PurchasableOffer_Skin_ScoutBackpack", "DA_UIMetaData_PurchasableOffer_Skin_ScoutBackpack", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetaData_PurchasableOffer_Skin_SurvivalBackpack", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Skins/SurvivalBackpack/DA_UIMetaData_PurchasableOffer_Skin_SurvivalBackpack", "DA_UIMetaData_PurchasableOffer_Skin_SurvivalBackpack", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
    ];
}
