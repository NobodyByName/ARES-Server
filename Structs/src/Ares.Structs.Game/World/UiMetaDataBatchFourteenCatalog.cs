using System.Collections.Immutable;

namespace Ares.Structs.Game.World;

/// <summary>
/// Verified cooked persistence data for a purchasable offer skin asset extracted from
/// <c>/Game/Pioneer/UI/MetaData/PurchasableOffers/Skin/</c> in batch 14.
/// </summary>
public sealed record UiMetaDataBatchFourteenPersistenceDefinition(
    string PackagePath,
    string AssetName,
    string IdentifierTag,
    int AssetId);

/// <summary>
/// Verified cooked <c>DA_PurchasableOffer_*</c> definition extracted from
/// <c>/Game/Pioneer/UI/MetaData/PurchasableOffers/Skin/</c> in batch 14. Unresolved
/// <c>PersistenceDataAsset</c> import references remain explicitly <see langword="null"/>.
/// </summary>
public sealed record UiMetaDataBatchFourteenOfferDefinition(
    string PackagePath,
    string AssetName,
    string? PersistenceDataAsset,
    int DevelopmentAvailability);

/// <summary>
/// Verified cooked <c>UIPurchasableOfferMetaDataItem_0</c> inner export extracted from
/// <c>/Game/Pioneer/UI/MetaData/PurchasableOffers/Skin/</c> in batch 14. Undecoded outer
/// <c>UIMetaDataAsset</c> exports, unresolved <c>PersistenceDataAsset</c> references,
/// empty <c>Source</c> strings, and absent <c>OfferImage</c> fields remain explicitly
/// <see langword="null"/>.
/// </summary>
public sealed record UiMetaDataBatchFourteenOfferMetaDataItemDefinition(
    string PackagePath,
    string OuterExportName,
    string InnerExportName,
    string? OuterPayload,
    string? PersistenceDataAsset,
    string OfferTitleNamespace,
    string OfferTitleKey,
    string? OfferTitleSource,
    string? OfferImagePath,
    int OfferType);

/// <summary>
/// Records an undecoded outer <c>/Script/EmbarkUI.UIMetaDataAsset</c> export from
/// <c>next-batch-ui-metadata-14.json</c> with its decoded payload explicitly
/// <see langword="null"/>.
/// </summary>
public sealed record UiMetaDataBatchFourteenUndecodedExportDefinition(
    string PackagePath,
    string ExportName,
    string SchemaError,
    string? DecodedPayload);

/// <summary>
/// Verified UI metadata definitions (batch 14) extracted from cooked Arc Raiders 2.3.0
/// (UE 5.7.4, CL1438640) assets: 25 packages / 33 exports under
/// <c>/Game/Pioneer/UI/MetaData/PurchasableOffers/Skin/</c> covering <c>Ryder*</c> and
/// <c>Surgeon*</c> (25 <c>complete</c> exports and 8 undecoded outer
/// <c>UIMetaDataAsset</c> exports explicitly left <see langword="null"/>).
/// </summary>
public static class UiMetaDataBatchFourteenCatalog
{
    private const string PurchasableOffersNs = "/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers";
    private const string CharacterSkinsNs = "/Game/Pioneer/UI/Localization/ST_CharacterSkins.ST_CharacterSkins";
    private const string UiMetaDataError = "No property chain is known for /Script/EmbarkUI.UIMetaDataAsset";

    /// <summary>All 9 extracted <c>DA_Persistence_PurchasableOffer_Skin_*</c> definitions in batch 14.</summary>
    public static ImmutableArray<UiMetaDataBatchFourteenPersistenceDefinition> PersistenceAssets { get; } = [
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/Skin/RyderDefault/DA_Persistence_PurchasableOffer_Skin_RyderDefault", "DA_Persistence_PurchasableOffer_Skin_RyderDefault", "Online.PurchasableOffer.Skin.RyderDefault", 530507596),
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/Skin/RyderFacemask/DA_Persistence_PurchasableOffer_Skin_RyderFacemask", "DA_Persistence_PurchasableOffer_Skin_RyderFacemask", "Online.PurchasableOffer.Skin.RyderFacemask", 760321003),
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/Skin/RyderHelmet/DA_Persistence_PurchasableOffer_Skin_RyderHelmet", "DA_Persistence_PurchasableOffer_Skin_RyderHelmet", "Online.PurchasableOffer.Skin.RyderHelmet", 1995294016),
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/Skin/RyderOrangeBlack/DA_Persistence_PurchasableOffer_Skin_RyderOrangeBlack", "DA_Persistence_PurchasableOffer_Skin_RyderOrangeBlack", "Online.PurchasableOffer.Skin.RyderOrangeBlack", -792059429),
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/Skin/RyderYellow/DA_Persistence_PurchasableOffer_Skin_RyderYellow", "DA_Persistence_PurchasableOffer_Skin_RyderYellow", "Online.PurchasableOffer.Skin.RyderYellow", -2073971718),
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/Skin/SurgeonBloodToggle/DA_Persistence_PurchasableOffer_Skin_SurgeonBloodToggle", "DA_Persistence_PurchasableOffer_Skin_SurgeonBloodToggle", "Online.PurchasableOffer.Skin.SurgeonBloodToggle", -1392782838),
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/Skin/SurgeonDefault/DA_Persistence_PurchasableOffer_Skin_SurgeonDefault", "DA_Persistence_PurchasableOffer_Skin_SurgeonDefault", "Online.PurchasableOffer.Skin.SurgeonDefault", -313344039),
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/Skin/SurgeonGreen/DA_Persistence_PurchasableOffer_Skin_SurgeonGreen", "DA_Persistence_PurchasableOffer_Skin_SurgeonGreen", "Online.PurchasableOffer.Skin.SurgeonGreen", 856314217),
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/Skin/SurgeonHeadToggle/DA_Persistence_PurchasableOffer_Skin_SurgeonHeadToggle", "DA_Persistence_PurchasableOffer_Skin_SurgeonHeadToggle", "Online.PurchasableOffer.Skin.SurgeonHeadToggle", 1552393008),
    ];

    /// <summary>All 8 extracted <c>DA_PurchasableOffer_*</c> definitions in batch 14.</summary>
    public static ImmutableArray<UiMetaDataBatchFourteenOfferDefinition> PurchasableOffers { get; } = [
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/Skin/RyderDefault/DA_PurchasableOffer_RyderDefault", "DA_PurchasableOffer_RyderDefault", null, 2),
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/Skin/RyderFacemask/DA_PurchasableOffer_RyderFacemask", "DA_PurchasableOffer_RyderFacemask", null, 2),
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/Skin/RyderHelmet/DA_PurchasableOffer_RyderHelmet", "DA_PurchasableOffer_RyderHelmet", null, 2),
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/Skin/RyderOrangeBlack/DA_PurchasableOffer_RyderOrangeBlack", "DA_PurchasableOffer_RyderOrangeBlack", null, 2),
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/Skin/RyderYellow/DA_PurchasableOffer_RyderYellow", "DA_PurchasableOffer_RyderYellow", null, 2),
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/Skin/SurgeonBloodToggle/DA_PurchasableOffer_SurgeonBloodToggle", "DA_PurchasableOffer_SurgeonBloodToggle", null, 2),
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/Skin/SurgeonDefault/DA_PurchasableOffer_SurgeonDefault", "DA_PurchasableOffer_SurgeonDefault", null, 2),
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/Skin/SurgeonGreen/DA_PurchasableOffer_SurgeonGreen", "DA_PurchasableOffer_SurgeonGreen", null, 2),
    ];

    /// <summary>All 8 extracted <c>UIPurchasableOfferMetaDataItem_0</c> inner exports in batch 14.</summary>
    public static ImmutableArray<UiMetaDataBatchFourteenOfferMetaDataItemDefinition> OfferMetaDataItems { get; } = [
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/Skin/RyderDefault/DA_UIMetadata_PurchasableOffer_Skin_RyderDefault", "DA_UIMetadata_PurchasableOffer_Skin_RyderDefault", "UIPurchasableOfferMetaDataItem_0", null, null, PurchasableOffersNs, "ID_PURCHASABLE_SKIN_LEMANS", null, "/Game/Pioneer/UI/Assets/Images/Battlepass/Skins/PurchasableOffer_Ryder_OutfitBasic_1-2.PurchasableOffer_Ryder_OutfitBasic_1-2", 1),
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/Skin/RyderFacemask/DA_UIMetadata_PurchasableOffer_Skin_RyderFacemask", "DA_UIMetadata_PurchasableOffer_Skin_RyderFacemask", "UIPurchasableOfferMetaDataItem_0", null, null, CharacterSkinsNs, "ID_PLAYERSKIN_LEMANS", null, "/Game/Pioneer/UI/Assets/Images/Battlepass/Skins/PurchasableOffer_Ryder_ToggleGeneral_1-1.PurchasableOffer_Ryder_ToggleGeneral_1-1", 1),
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/Skin/RyderHelmet/DA_UIMetadata_PurchasableOffer_Skin_RyderHelmet", "DA_UIMetadata_PurchasableOffer_Skin_RyderHelmet", "UIPurchasableOfferMetaDataItem_0", null, null, CharacterSkinsNs, "ID_PLAYERSKIN_LEMANS", null, "/Game/Pioneer/UI/Assets/Images/Battlepass/Skins/PurchasableOffer_Ryder_ToggleHelmet_1-1.PurchasableOffer_Ryder_ToggleHelmet_1-1", 1),
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/Skin/RyderOrangeBlack/DA_UIMetadata_PurchasableOffer_Skin_RyderOrangeBlack", "DA_UIMetadata_PurchasableOffer_Skin_RyderOrangeBlack", "UIPurchasableOfferMetaDataItem_0", null, null, CharacterSkinsNs, "ID_PLAYERSKIN_LEMANS", null, "/Game/Pioneer/UI/Assets/Images/Battlepass/Skins/PurchasableOffer_Ryder_OutfitOrangeBlack_1-2.PurchasableOffer_Ryder_OutfitOrangeBlack_1-2", 1),
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/Skin/RyderYellow/DA_UIMetadata_PurchasableOffer_Skin_RyderYellow", "DA_UIMetadata_PurchasableOffer_Skin_RyderYellow", "UIPurchasableOfferMetaDataItem_0", null, null, CharacterSkinsNs, "ID_PLAYERSKIN_LEMANS", null, "/Game/Pioneer/UI/Assets/Images/Battlepass/Skins/PurchasableOffer_Ryder_OutfitYellow_1-2.PurchasableOffer_Ryder_OutfitYellow_1-2", 1),
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/Skin/SurgeonBloodToggle/DA_UIMetadata_PurchasableOffer_Skin_SurgeonBloodToggle", "DA_UIMetadata_PurchasableOffer_Skin_SurgeonBloodToggle", "UIPurchasableOfferMetaDataItem_0", null, null, CharacterSkinsNs, "ID_PLAYERSKIN_NURSE", null, null, 1),
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/Skin/SurgeonDefault/DA_UIMetadata_PurchasableOffer_Skin_SurgeonDefault", "DA_UIMetadata_PurchasableOffer_Skin_SurgeonDefault", "UIPurchasableOfferMetaDataItem_0", null, null, CharacterSkinsNs, "ID_PLAYERSKIN_NURSE", null, "/Game/Pioneer/UI/Assets/Images/Battlepass/Skins/PurchasableOffer_Nurse_1-1_Base.PurchasableOffer_Nurse_1-1_Base", 1),
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/Skin/SurgeonGreen/DA_UIMetadata_PurchasableOffer_Skin_SurgeonGreen", "DA_UIMetadata_PurchasableOffer_Skin_SurgeonGreen", "UIPurchasableOfferMetaDataItem_0", null, null, CharacterSkinsNs, "ID_PLAYERSKIN_NURSE", null, "/Game/Pioneer/UI/Assets/Images/Battlepass/Skins/PurchasableOffer_Nurse_1-2_Cyan.PurchasableOffer_Nurse_1-2_Cyan", 1),
    ];

    /// <summary>All 8 undecoded outer <c>UIMetaDataAsset</c> exports recorded explicitly as <see langword="null"/>.</summary>
    public static ImmutableArray<UiMetaDataBatchFourteenUndecodedExportDefinition> UndecodedExports { get; } = [
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/Skin/RyderDefault/DA_UIMetadata_PurchasableOffer_Skin_RyderDefault", "DA_UIMetadata_PurchasableOffer_Skin_RyderDefault", UiMetaDataError, null),
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/Skin/RyderFacemask/DA_UIMetadata_PurchasableOffer_Skin_RyderFacemask", "DA_UIMetadata_PurchasableOffer_Skin_RyderFacemask", UiMetaDataError, null),
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/Skin/RyderHelmet/DA_UIMetadata_PurchasableOffer_Skin_RyderHelmet", "DA_UIMetadata_PurchasableOffer_Skin_RyderHelmet", UiMetaDataError, null),
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/Skin/RyderOrangeBlack/DA_UIMetadata_PurchasableOffer_Skin_RyderOrangeBlack", "DA_UIMetadata_PurchasableOffer_Skin_RyderOrangeBlack", UiMetaDataError, null),
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/Skin/RyderYellow/DA_UIMetadata_PurchasableOffer_Skin_RyderYellow", "DA_UIMetadata_PurchasableOffer_Skin_RyderYellow", UiMetaDataError, null),
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/Skin/SurgeonBloodToggle/DA_UIMetadata_PurchasableOffer_Skin_SurgeonBloodToggle", "DA_UIMetadata_PurchasableOffer_Skin_SurgeonBloodToggle", UiMetaDataError, null),
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/Skin/SurgeonDefault/DA_UIMetadata_PurchasableOffer_Skin_SurgeonDefault", "DA_UIMetadata_PurchasableOffer_Skin_SurgeonDefault", UiMetaDataError, null),
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/Skin/SurgeonGreen/DA_UIMetadata_PurchasableOffer_Skin_SurgeonGreen", "DA_UIMetadata_PurchasableOffer_Skin_SurgeonGreen", UiMetaDataError, null),
    ];
}
