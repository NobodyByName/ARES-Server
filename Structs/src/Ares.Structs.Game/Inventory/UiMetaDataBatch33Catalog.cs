namespace Ares.Structs.Game.Inventory;

/// <summary>
/// Extracted localization entry preserving empty source strings as <see langword="null"/>.
/// </summary>
public sealed record UiMetaDataBatch33LocalizationEntry(
    string? History,
    string? Namespace,
    string? Key,
    string? Source);

/// <summary>
/// Extracted <c>DA_Persistence_PurchasableOffer_*</c> export from <c>/Game/Pioneer/UI/MetaData/</c>.
/// </summary>
public sealed record UiMetaDataBatch33PersistenceEntry(
    string AssetName,
    string PackagePath,
    string ExportName,
    string? IdentifierTagName,
    int AssetId);

/// <summary>
/// Extracted <c>DA_PurchasableOffer_*</c> export from <c>/Game/Pioneer/UI/MetaData/</c>.
/// </summary>
public sealed record UiMetaDataBatch33OfferEntry(
    string AssetName,
    string PackagePath,
    string ExportName,
    string? PersistenceDataAsset,
    int DevelopmentAvailability);

/// <summary>
/// Extracted <c>UIPurchasableOfferMetaDataItem_*</c> export from <c>/Game/Pioneer/UI/MetaData/</c>.
/// </summary>
public sealed record UiMetaDataBatch33UiOfferEntry(
    string AssetName,
    string PackagePath,
    string ExportName,
    string? PersistenceDataAsset,
    UiMetaDataBatch33LocalizationEntry? OfferTitle,
    UiMetaDataBatch33LocalizationEntry? OfferDescription,
    string? OfferImagePath,
    string? OfferImage1x1Path,
    string? OfferImage9x16Path,
    string? OfferImage16x9Path,
    string? OfferImageThumbnailPath,
    string? OfferImageComparisonPath,
    int OfferType);

/// <summary>
/// Undecoded outer <c>UIMetaDataAsset</c> export preserved with <see langword="null"/> properties.
/// </summary>
public sealed record UiMetaDataBatch33UndecodedExportEntry(
    string AssetName,
    string PackagePath,
    string ExportName,
    int SerialSize,
    string SchemaStatus,
    string? Properties);

/// <summary>
/// Verified catalog for extracted batch 33 from <c>/Game/Pioneer/UI/MetaData/</c> (25 packages / 33 exports).
/// </summary>
public static class UiMetaDataBatch33Catalog
{
    public const int PackageCount = 25;
    public const int ExportCount = 33;
    public const int CompleteExportCount = 25;
    public const int UndecodedExportCount = 8;

    public static IReadOnlyList<UiMetaDataBatch33PersistenceEntry> PersistenceEntries { get; } =
    [
        new("DA_Persistence_PurchasableOffer_StoreBundle_RadioMountaineerSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/RadioMountaineerSet/DA_Persistence_PurchasableOffer_StoreBundle_RadioMountaineerSet", "DA_Persistence_PurchasableOffer_StoreBundle_RadioMountaineerSet", "Online.PurchasableOffer.StoreBundle.RadioMountaineerSet", 2008221073),
        new("DA_Persistence_PurchasableOffer_StoreBundle_RaiderTokensL", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/RaiderTokensL/DA_Persistence_PurchasableOffer_StoreBundle_RaiderTokensL", "DA_Persistence_PurchasableOffer_StoreBundle_RaiderTokensL", "Online.PurchasableOffer.StoreBundle.RaiderTokensL", 161541469),
        new("DA_Persistence_PurchasableOffer_StoreBundle_RaiderTokensM", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/RaiderTokensM/DA_Persistence_PurchasableOffer_StoreBundle_RaiderTokensM", "DA_Persistence_PurchasableOffer_StoreBundle_RaiderTokensM", "Online.PurchasableOffer.StoreBundle.RaiderTokensM", -329868074),
        new("DA_Persistence_PurchasableOffer_StoreBundle_RaiderTokensS", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/RaiderTokensS/DA_Persistence_PurchasableOffer_StoreBundle_RaiderTokensS", "DA_Persistence_PurchasableOffer_StoreBundle_RaiderTokensS", "Online.PurchasableOffer.StoreBundle.RaiderTokensS", -1521495220),
        new("DA_Persistence_PurchasableOffer_StoreBundle_RaiderTokensXL", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/RaiderTokensXL/DA_Persistence_PurchasableOffer_StoreBundle_RaiderTokensXL", "DA_Persistence_PurchasableOffer_StoreBundle_RaiderTokensXL", "Online.PurchasableOffer.StoreBundle.RaiderTokensXL", -1564974694),
        new("DA_Persistence_PurchasableOffer_StoreBundle_RaiderTokensXS", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/RaiderTokensXS/DA_Persistence_PurchasableOffer_StoreBundle_RaiderTokensXS", "DA_Persistence_PurchasableOffer_StoreBundle_RaiderTokensXS", "Online.PurchasableOffer.StoreBundle.RaiderTokensXS", 415240),
        new("DA_Persistence_PurchasableOffer_StoreBundle_RawHide", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/RawHide/DA_Persistence_PurchasableOffer_StoreBundle_RawHide", "DA_Persistence_PurchasableOffer_StoreBundle_RawHide", "Online.PurchasableOffer.StoreBundle.RawHide", -536890212),
        new("DA_Persistence_PurchasableOffer_StoreBundle_ReaverSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/ReaverSet/DA_Persistence_PurchasableOffer_StoreBundle_ReaverSet", "DA_Persistence_PurchasableOffer_StoreBundle_ReaverSet", "Online.PurchasableOffer.StoreBundle.ReaverSet", -1996072223),
    ];

    public static IReadOnlyList<UiMetaDataBatch33OfferEntry> OfferEntries { get; } =
    [
        new("DA_PurchasableOffer_RachettaSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/RachettaSet/DA_PurchasableOffer_RachettaSet", "DA_PurchasableOffer_RachettaSet", null, 2),
        new("DA_PurchasableOffer_RadioMountaineerSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/RadioMountaineerSet/DA_PurchasableOffer_RadioMountaineerSet", "DA_PurchasableOffer_RadioMountaineerSet", null, 2),
        new("DA_PurchasableOffer_RaiderTokensL", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/RaiderTokensL/DA_PurchasableOffer_RaiderTokensL", "DA_PurchasableOffer_RaiderTokensL", null, 2),
        new("DA_PurchasableOffer_RaiderTokensM", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/RaiderTokensM/DA_PurchasableOffer_RaiderTokensM", "DA_PurchasableOffer_RaiderTokensM", null, 2),
        new("DA_PurchasableOffer_RaiderTokensS", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/RaiderTokensS/DA_PurchasableOffer_RaiderTokensS", "DA_PurchasableOffer_RaiderTokensS", null, 2),
        new("DA_PurchasableOffer_RaiderTokensXL", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/RaiderTokensXL/DA_PurchasableOffer_RaiderTokensXL", "DA_PurchasableOffer_RaiderTokensXL", null, 2),
        new("DA_PurchasableOffer_RaiderTokensXS", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/RaiderTokensXS/DA_PurchasableOffer_RaiderTokensXS", "DA_PurchasableOffer_RaiderTokensXS", null, 2),
        new("DA_PurchasableOffer_RawHide", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/RawHide/DA_PurchasableOffer_RawHide", "DA_PurchasableOffer_RawHide", null, 2),
        new("DA_PurchasableOffer_ReaverSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/ReaverSet/DA_PurchasableOffer_ReaverSet", "DA_PurchasableOffer_ReaverSet", null, 2),
    ];

    public static IReadOnlyList<UiMetaDataBatch33UiOfferEntry> UiOfferEntries { get; } =
    [
        new("DA_UIMetadata_PurchasableOffer_StoreBundle_RachettaSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/RachettaSet/DA_UIMetadata_PurchasableOffer_StoreBundle_RachettaSet", "UIPurchasableOfferMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLEOFFER_BUNDLE_RACHETTA", null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLEOFFER_BUNDLE_RACHETTA_DESCRIPTION", null), "/Game/Pioneer/UI/Assets/Store_2/Store_2_Thumbnails/T_UI_StoreTile_Rachetta_9_16_Thumbnail.T_UI_StoreTile_Rachetta_9_16_Thumbnail", null, "/Game/Pioneer/UI/Assets/Store_2/Bundles_Outfit/T_UI_StoreTile_Rachetta_9_16.T_UI_StoreTile_Rachetta_9_16", null, "/Game/Pioneer/UI/Assets/Store_2/Store_2_Thumbnails/T_UI_StoreTile_Rachetta_9_16_Thumbnail.T_UI_StoreTile_Rachetta_9_16_Thumbnail", null, 6),
        new("DA_UIMetadata_PurchasableOffer_StoreBundle_RadioMountaineerSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/RadioMountaineerSet/DA_UIMetadata_PurchasableOffer_StoreBundle_RadioMountaineerSet", "UIPurchasableOfferMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLEOFFER_STOREBUNDLE_RADIOMOUNTAINEERSET", null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLEOFFER_STOREBUNDLE_RADIOMOUNTAINEERSET_DESCRIPTION", null), "/Game/Pioneer/UI/Assets/Store/Bundles_Backpack/T_UI_Store_Backpack_Bundle_RadioMountaineer_1x1.T_UI_Store_Backpack_Bundle_RadioMountaineer_1x1", "/Game/Pioneer/UI/Assets/Store/Bundles_Backpack/T_UI_Store_Backpack_Bundle_RadioMountaineer_1x1.T_UI_Store_Backpack_Bundle_RadioMountaineer_1x1", null, null, "/Game/Pioneer/UI/Assets/Store/Thumbnails/T_UI_Store_Backpack_Bundle_RadioMountaineer_1x1_Thumbnail.T_UI_Store_Backpack_Bundle_RadioMountaineer_1x1_Thumbnail", null, 6),
        new("DA_UIMetadata_PurchasableOffer_StoreBundle_RaiderTokensL", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/RaiderTokensL/DA_UIMetadata_PurchasableOffer_StoreBundle_RaiderTokensL", "UIPurchasableOfferMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLE_CURRENCY_HARD", null), null, "/Game/Pioneer/UI/Assets/Store/RaiderTokens/T_UI_Store_Bundle_6250_RaiderTokens.T_UI_Store_Bundle_6250_RaiderTokens", "/Game/Pioneer/UI/Assets/Store/RaiderTokens/T_UI_Store_Bundle_6250_RaiderTokens.T_UI_Store_Bundle_6250_RaiderTokens", null, null, "/Game/Pioneer/Items/Currency/HardCurrency/T_UI_Currency_Hard_3d.T_UI_Currency_Hard_3d", null, 6),
        new("DA_UIMetadata_PurchasableOffer_StoreBundle_RaiderTokensM", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/RaiderTokensM/DA_UIMetadata_PurchasableOffer_StoreBundle_RaiderTokensM", "UIPurchasableOfferMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLE_CURRENCY_HARD", null), null, "/Game/Pioneer/UI/Assets/Store/RaiderTokens/T_UI_Store_Bundle_2400_RaiderTokens.T_UI_Store_Bundle_2400_RaiderTokens", "/Game/Pioneer/UI/Assets/Store/RaiderTokens/T_UI_Store_Bundle_2400_RaiderTokens.T_UI_Store_Bundle_2400_RaiderTokens", null, null, "/Game/Pioneer/Items/Currency/HardCurrency/T_UI_Currency_Hard_3d.T_UI_Currency_Hard_3d", null, 6),
        new("DA_UIMetadata_PurchasableOffer_StoreBundle_RaiderTokensS", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/RaiderTokensS/DA_UIMetadata_PurchasableOffer_StoreBundle_RaiderTokensS", "UIPurchasableOfferMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLE_CURRENCY_HARD", null), null, "/Game/Pioneer/UI/Assets/Store/RaiderTokens/T_UI_Store_Bundle_1150_RaiderTokens.T_UI_Store_Bundle_1150_RaiderTokens", "/Game/Pioneer/UI/Assets/Store/RaiderTokens/T_UI_Store_Bundle_1150_RaiderTokens.T_UI_Store_Bundle_1150_RaiderTokens", null, null, "/Game/Pioneer/Items/Currency/HardCurrency/T_UI_Currency_Hard_3d.T_UI_Currency_Hard_3d", null, 6),
        new("DA_UIMetadata_PurchasableOffer_StoreBundle_RaiderTokensXL", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/RaiderTokensXL/DA_UIMetadata_PurchasableOffer_StoreBundle_RaiderTokensXL", "UIPurchasableOfferMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLE_CURRENCY_HARD", null), null, "/Game/Pioneer/UI/Assets/Store/RaiderTokens/T_UI_Store_Bundle_13000_RaiderTokens.T_UI_Store_Bundle_13000_RaiderTokens", "/Game/Pioneer/UI/Assets/Store/RaiderTokens/T_UI_Store_Bundle_13000_RaiderTokens.T_UI_Store_Bundle_13000_RaiderTokens", null, null, "/Game/Pioneer/Items/Currency/HardCurrency/T_UI_Currency_Hard_3d.T_UI_Currency_Hard_3d", null, 6),
        new("DA_UIMetadata_PurchasableOffer_StoreBundle_RaiderTokensXS", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/RaiderTokensXS/DA_UIMetadata_PurchasableOffer_StoreBundle_RaiderTokensXS", "UIPurchasableOfferMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLE_CURRENCY_HARD", null), null, "/Game/Pioneer/UI/Assets/Store/RaiderTokens/T_UI_Store_Bundle_500_RaiderTokens.T_UI_Store_Bundle_500_RaiderTokens", "/Game/Pioneer/UI/Assets/Store/RaiderTokens/T_UI_Store_Bundle_500_RaiderTokens.T_UI_Store_Bundle_500_RaiderTokens", null, null, "/Game/Pioneer/Items/Currency/HardCurrency/T_UI_Currency_Hard_3d.T_UI_Currency_Hard_3d", null, 6),
        new("DA_UIMetadata_PurchasableOffer_StoreBundle_RawHide", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/RawHide/DA_UIMetadata_PurchasableOffer_StoreBundle_RawHide", "UIPurchasableOfferMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_CharacterSkins.ST_CharacterSkins", "ID_PLAYERSKIN_NOMADSHROUD", null), null, "/Game/Pioneer/UI/Assets/Store_2/Store_2_Thumbnails/T_UI_StoreTile_Rawhide_9_16_Thumbnail.T_UI_StoreTile_Rawhide_9_16_Thumbnail", null, "/Game/Pioneer/UI/Assets/Store_2/Bundles_Outfit/T_UI_StoreTile_Rawhide_9_16.T_UI_StoreTile_Rawhide_9_16", "/Game/Pioneer/UI/Assets/Store_2/Bundles_Outfit/16_9/T_UI_StoreTile_Rawhide_16_9.T_UI_StoreTile_Rawhide_16_9", "/Game/Pioneer/UI/Assets/Store_2/Store_2_Thumbnails/T_UI_StoreTile_Rawhide_9_16_Thumbnail.T_UI_StoreTile_Rawhide_9_16_Thumbnail", null, 6),
    ];

    public static IReadOnlyList<UiMetaDataBatch33UndecodedExportEntry> UndecodedExports { get; } =
    [
        new("DA_UIMetadata_PurchasableOffer_StoreBundle_RachettaSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/RachettaSet/DA_UIMetadata_PurchasableOffer_StoreBundle_RachettaSet", "DA_UIMetadata_PurchasableOffer_StoreBundle_RachettaSet", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetadata_PurchasableOffer_StoreBundle_RadioMountaineerSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/RadioMountaineerSet/DA_UIMetadata_PurchasableOffer_StoreBundle_RadioMountaineerSet", "DA_UIMetadata_PurchasableOffer_StoreBundle_RadioMountaineerSet", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetadata_PurchasableOffer_StoreBundle_RaiderTokensL", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/RaiderTokensL/DA_UIMetadata_PurchasableOffer_StoreBundle_RaiderTokensL", "DA_UIMetadata_PurchasableOffer_StoreBundle_RaiderTokensL", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetadata_PurchasableOffer_StoreBundle_RaiderTokensM", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/RaiderTokensM/DA_UIMetadata_PurchasableOffer_StoreBundle_RaiderTokensM", "DA_UIMetadata_PurchasableOffer_StoreBundle_RaiderTokensM", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetadata_PurchasableOffer_StoreBundle_RaiderTokensS", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/RaiderTokensS/DA_UIMetadata_PurchasableOffer_StoreBundle_RaiderTokensS", "DA_UIMetadata_PurchasableOffer_StoreBundle_RaiderTokensS", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetadata_PurchasableOffer_StoreBundle_RaiderTokensXL", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/RaiderTokensXL/DA_UIMetadata_PurchasableOffer_StoreBundle_RaiderTokensXL", "DA_UIMetadata_PurchasableOffer_StoreBundle_RaiderTokensXL", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetadata_PurchasableOffer_StoreBundle_RaiderTokensXS", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/RaiderTokensXS/DA_UIMetadata_PurchasableOffer_StoreBundle_RaiderTokensXS", "DA_UIMetadata_PurchasableOffer_StoreBundle_RaiderTokensXS", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetadata_PurchasableOffer_StoreBundle_RawHide", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/RawHide/DA_UIMetadata_PurchasableOffer_StoreBundle_RawHide", "DA_UIMetadata_PurchasableOffer_StoreBundle_RawHide", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
    ];
}
