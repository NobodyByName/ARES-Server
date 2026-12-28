namespace Ares.Structs.Game.Inventory;

/// <summary>
/// Extracted localization entry preserving empty source strings as <see langword="null"/>.
/// </summary>
public sealed record UiMetaDataBatch30LocalizationEntry(
    string? History,
    string? Namespace,
    string? Key,
    string? Source);

/// <summary>
/// Extracted <c>DA_Persistence_PurchasableOffer_*</c> export from <c>/Game/Pioneer/UI/MetaData/</c>.
/// </summary>
public sealed record UiMetaDataBatch30PersistenceEntry(
    string AssetName,
    string PackagePath,
    string ExportName,
    string? IdentifierTagName,
    int AssetId);

/// <summary>
/// Extracted <c>DA_PurchasableOffer_*</c> export from <c>/Game/Pioneer/UI/MetaData/</c>.
/// </summary>
public sealed record UiMetaDataBatch30OfferEntry(
    string AssetName,
    string PackagePath,
    string ExportName,
    string? PersistenceDataAsset,
    int DevelopmentAvailability);

/// <summary>
/// Extracted <c>UIPurchasableOfferMetaDataItem_*</c> export from <c>/Game/Pioneer/UI/MetaData/</c>.
/// </summary>
public sealed record UiMetaDataBatch30UiOfferEntry(
    string AssetName,
    string PackagePath,
    string ExportName,
    string? PersistenceDataAsset,
    UiMetaDataBatch30LocalizationEntry? OfferTitle,
    UiMetaDataBatch30LocalizationEntry? OfferDescription,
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
public sealed record UiMetaDataBatch30UndecodedExportEntry(
    string AssetName,
    string PackagePath,
    string ExportName,
    int SerialSize,
    string SchemaStatus,
    string? Properties);

/// <summary>
/// Verified catalog for extracted batch 30 from <c>/Game/Pioneer/UI/MetaData/</c> (25 packages / 33 exports).
/// </summary>
public static class UiMetaDataBatch30Catalog
{
    public const int PackageCount = 25;
    public const int ExportCount = 33;
    public const int CompleteExportCount = 25;
    public const int UndecodedExportCount = 8;

    public static IReadOnlyList<UiMetaDataBatch30PersistenceEntry> PersistenceEntries { get; } =
    [
        new("DA_Persistence_PurchasableOffer_StoreBundle_JunkyardAstronautSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/JunkyardAstronautSet/DA_Persistence_PurchasableOffer_StoreBundle_JunkyardAstronautSet", "DA_Persistence_PurchasableOffer_StoreBundle_JunkyardAstronautSet", "Online.PurchasableOffer.StoreBundle.JunkyardAstronautSet", 1369040788),
        new("DA_Persistence_PurchasableOffer_StoreBundle_LeviathanRefreshSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/LeviathanRefreshSet/DA_Persistence_PurchasableOffer_StoreBundle_LeviathanRefreshSet", "DA_Persistence_PurchasableOffer_StoreBundle_LeviathanRefreshSet", "Online.PurchasableOffer.StoreBundle.LeviathanRefreshSet", 1731967178),
        new("DA_Persistence_PurchasableOffer_StoreBundle_LeviathanSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/LeviathanSet/DA_Persistence_PurchasableOffer_StoreBundle_LeviathanSet", "DA_Persistence_PurchasableOffer_StoreBundle_LeviathanSet", "Online.PurchasableOffer.StoreBundle.LeviathanSet", -1745770873),
        new("DA_Persistence_PurchasableOffer_StoreBundle_LobBangs", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/LobBangs/DA_Persistence_PurchasableOffer_StoreBundle_LobBangs", "DA_Persistence_PurchasableOffer_StoreBundle_LobBangs", "Online.PurchasableOffer.StoreBundle.LobBangs", -857014428),
        new("DA_Persistence_PurchasableOffer_StoreBundle_LowBunHair", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/LowBunHair/DA_Persistence_PurchasableOffer_StoreBundle_LowBunHair", "DA_Persistence_PurchasableOffer_StoreBundle_LowBunHair", "Online.PurchasableOffer.StoreBundle.LowBunHair", 1586098696),
        new("DA_Persistence_PurchasableOffer_StoreBundle_LunaSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/LunaSet/DA_Persistence_PurchasableOffer_StoreBundle_LunaSet", "DA_Persistence_PurchasableOffer_StoreBundle_LunaSet", "Online.PurchasableOffer.StoreBundle.LunaSet", 1182642125),
        new("DA_Persistence_PurchasableOffer_StoreBundle_MacrameSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/MacrameSet/DA_Persistence_PurchasableOffer_StoreBundle_MacrameSet", "DA_Persistence_PurchasableOffer_StoreBundle_MacrameSet", "Online.PurchasableOffer.StoreBundle.MacrameSet", -457445169),
        new("DA_Persistence_PurchasableOffer_StoreBundle_MacrameSetRebundle", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/MacrameSetRebundle/DA_Persistence_PurchasableOffer_StoreBundle_MacrameSetRebundle", "DA_Persistence_PurchasableOffer_StoreBundle_MacrameSetRebundle", "Online.PurchasableOffer.StoreBundle.MacrameSetRebundle", -499296564),
    ];

    public static IReadOnlyList<UiMetaDataBatch30OfferEntry> OfferEntries { get; } =
    [
        new("DA_PurchasableOffer_HydrologistSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/HydrologistSet/DA_PurchasableOffer_HydrologistSet", "DA_PurchasableOffer_HydrologistSet", null, 2),
        new("DA_PurchasableOffer_JunkyardAstronautSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/JunkyardAstronautSet/DA_PurchasableOffer_JunkyardAstronautSet", "DA_PurchasableOffer_JunkyardAstronautSet", null, 2),
        new("DA_PurchasableOffer_LeviathanRefreshSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/LeviathanRefreshSet/DA_PurchasableOffer_LeviathanRefreshSet", "DA_PurchasableOffer_LeviathanRefreshSet", null, 2),
        new("DA_PurchasableOffer_LeviathanSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/LeviathanSet/DA_PurchasableOffer_LeviathanSet", "DA_PurchasableOffer_LeviathanSet", null, 2),
        new("DA_PurchasableOffer_LobBangs", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/LobBangs/DA_PurchasableOffer_LobBangs", "DA_PurchasableOffer_LobBangs", null, 2),
        new("DA_PurchasableOffer_LowBunHair", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/LowBunHair/DA_PurchasableOffer_LowBunHair", "DA_PurchasableOffer_LowBunHair", null, 2),
        new("DA_PurchasableOffer_LunaSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/LunaSet/DA_PurchasableOffer_LunaSet", "DA_PurchasableOffer_LunaSet", null, 2),
        new("DA_PurchasableOffer_MacrameSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/MacrameSet/DA_PurchasableOffer_MacrameSet", "DA_PurchasableOffer_MacrameSet", null, 2),
        new("DA_PurchasableOffer_MacrameSetRebundle", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/MacrameSetRebundle/DA_PurchasableOffer_MacrameSetRebundle", "DA_PurchasableOffer_MacrameSetRebundle", null, 2),
    ];

    public static IReadOnlyList<UiMetaDataBatch30UiOfferEntry> UiOfferEntries { get; } =
    [
        new("DA_UIMetadata_PurchasableOffer_StoreBundle_HydrologistSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/HydrologistSet/DA_UIMetadata_PurchasableOffer_StoreBundle_HydrologistSet", "UIPurchasableOfferMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLEOFFER_BUNDLE_THEHYDROLOGISTSET", null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLEOFFER_BUNDLE_THEHYDROLOGISTSET_DESCRIPTION", null), "/Game/Pioneer/UI/Assets/Store/Bundles_Backpack/T_UI_Store_Backpack_Bundle_Hydrologist_1x1.T_UI_Store_Backpack_Bundle_Hydrologist_1x1", "/Game/Pioneer/UI/Assets/Store/Bundles_Backpack/T_UI_Store_Backpack_Bundle_Hydrologist_1x1.T_UI_Store_Backpack_Bundle_Hydrologist_1x1", null, null, "/Game/Pioneer/UI/Assets/Store/Thumbnails/T_UI_Store_Backpack_Bundle_Hydrologist_1x1_Thumbnail.T_UI_Store_Backpack_Bundle_Hydrologist_1x1_Thumbnail", null, 6),
        new("DA_UIMetadata_PurchasableOffer_StoreBundle_JunkyardAstronautSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/JunkyardAstronautSet/DA_UIMetadata_PurchasableOffer_StoreBundle_JunkyardAstronautSet", "UIPurchasableOfferMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLEOFFER_STOREBUNDLE_THEJUNKYARDASTRONAUTSET", null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLEOFFER_STOREBUNDLE_THEJUNKYARDASTRONAUTSET_DESCRIPTION", null), "/Game/Pioneer/UI/Assets/Store_2/Store_2_Thumbnails/T_UI_StoreTile_JunkyardAstronaut_9_16_Thumbnail.T_UI_StoreTile_JunkyardAstronaut_9_16_Thumbnail", null, "/Game/Pioneer/UI/Assets/Store_2/Bundles_Outfit/T_UI_StoreTile_JunkyardAstronaut_9_16.T_UI_StoreTile_JunkyardAstronaut_9_16", null, "/Game/Pioneer/UI/Assets/Store_2/Store_2_Thumbnails/T_UI_StoreTile_JunkyardAstronaut_9_16_Thumbnail.T_UI_StoreTile_JunkyardAstronaut_9_16_Thumbnail", null, 6),
        new("DA_UIMetadata_PurchasableOffer_StoreBundle_LeviathanRefreshSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/LeviathanRefreshSet/DA_UIMetadata_PurchasableOffer_StoreBundle_LeviathanRefreshSet", "UIPurchasableOfferMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLEOFFER_STOREBUNDLE_LEVIATHANSET", null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLEOFFER_STOREBUNDLE_LEVIATHANSET_DESCRIPTION", null), "/Game/Pioneer/UI/Assets/Store_2/Store_2_Thumbnails/T_UI_StoreTile_LeviathanRecolor_9_16_Thumbnail.T_UI_StoreTile_LeviathanRecolor_9_16_Thumbnail", null, "/Game/Pioneer/UI/Assets/Store_2/Bundles_Outfit/T_UI_StoreTile_LeviathanRecolor_9_16.T_UI_StoreTile_LeviathanRecolor_9_16", "/Game/Pioneer/UI/Assets/Store_2/Bundles_Outfit/16_9/T_UI_StoreTile_LeviathanRecolor_16_9.T_UI_StoreTile_LeviathanRecolor_16_9", "/Game/Pioneer/UI/Assets/Store_2/Store_2_Thumbnails/T_UI_StoreTile_LeviathanRecolor_9_16_Thumbnail.T_UI_StoreTile_LeviathanRecolor_9_16_Thumbnail", null, 6),
        new("DA_UIMetadata_PurchasableOffer_StoreBundle_LeviathanSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/LeviathanSet/DA_UIMetadata_PurchasableOffer_StoreBundle_LeviathanSet", "UIPurchasableOfferMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLEOFFER_STOREBUNDLE_LEVIATHANSET", null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLEOFFER_STOREBUNDLE_LEVIATHANSET_DESCRIPTION", null), "/Game/Pioneer/UI/Assets/Store/Bundles/2x1/T_UI_Store_Bundle_Leviathan_2x1.T_UI_Store_Bundle_Leviathan_2x1", "/Game/Pioneer/UI/Assets/Store/Bundles/T_UI_Store_Bundle_Leviathan_1x1.T_UI_Store_Bundle_Leviathan_1x1", null, null, "/Game/Pioneer/UI/Assets/Store/Thumbnails/T_UI_Store_Bundle_Leviathan_1x1_Thumbnail.T_UI_Store_Bundle_Leviathan_1x1_Thumbnail", null, 6),
        new("DA_UIMetadata_PurchasableOffer_StoreBundle_LobBangs", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/LobBangs/DA_UIMetadata_PurchasableOffer_StoreBundle_LobBangs", "UIPurchasableOfferMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_Customization_Hair.ST_Customization_Hair", "ID_CUSTOMIZATION_HAIR_LONGBANGS", null), null, "/Game/Pioneer/UI/Assets/Store_2/Store_2_Thumbnails/T_UI_StoreTile_Hairstyle_LongBangs_9_16_Thumbnail.T_UI_StoreTile_Hairstyle_LongBangs_9_16_Thumbnail", null, "/Game/Pioneer/UI/Assets/Store_2/SingleItems/HairStyle/T_UI_StoreTile_Hairstyle_LongBangs_9_16.T_UI_StoreTile_Hairstyle_LongBangs_9_16", null, "/Game/Pioneer/UI/Assets/Store_2/Store_2_Thumbnails/T_UI_StoreTile_Hairstyle_LongBangs_9_16_Thumbnail.T_UI_StoreTile_Hairstyle_LongBangs_9_16_Thumbnail", null, 6),
        new("DA_UIMetadata_PurchasableOffer_StoreBundle_LowBunHair", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/LowBunHair/DA_UIMetadata_PurchasableOffer_StoreBundle_LowBunHair", "UIPurchasableOfferMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_Customization_Hair.ST_Customization_Hair", "ID_CUSTOMIZATION_HAIR_LOWBUN", null), null, "/Game/Pioneer/UI/Assets/Store_2/Store_2_Thumbnails/T_UI_StoreTile_Hairstyle_LowBun_9_16_Thumbnail.T_UI_StoreTile_Hairstyle_LowBun_9_16_Thumbnail", null, "/Game/Pioneer/UI/Assets/Store_2/SingleItems/HairStyle/T_UI_StoreTile_Hairstyle_LowBun_9_16.T_UI_StoreTile_Hairstyle_LowBun_9_16", null, "/Game/Pioneer/UI/Assets/Store_2/Store_2_Thumbnails/T_UI_StoreTile_Hairstyle_LowBun_9_16_Thumbnail.T_UI_StoreTile_Hairstyle_LowBun_9_16_Thumbnail", null, 6),
        new("DA_UIMetadata_PurchasableOffer_StoreBundle_LunaSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/LunaSet/DA_UIMetadata_PurchasableOffer_StoreBundle_LunaSet", "UIPurchasableOfferMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLEOFFER_STOREBUNDLE_LUNASET", null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLEOFFER_STOREBUNDLE_LUNASET_DESCRIPTION", null), "/Game/Pioneer/UI/Assets/Store_2/Store_2_Thumbnails/T_UI_StoreTile_Luna_9_16_Thumbnail.T_UI_StoreTile_Luna_9_16_Thumbnail", null, "/Game/Pioneer/UI/Assets/Store_2/Bundles_Outfit/T_UI_StoreTile_Luna_9_16.T_UI_StoreTile_Luna_9_16", null, "/Game/Pioneer/UI/Assets/Store_2/Store_2_Thumbnails/T_UI_StoreTile_Luna_9_16_Thumbnail.T_UI_StoreTile_Luna_9_16_Thumbnail", null, 6),
        new("DA_UIMetadata_PurchasableOffer_StoreBundle_MacrameSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/MacrameSet/DA_UIMetadata_PurchasableOffer_StoreBundle_MacrameSet", "UIPurchasableOfferMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLEOFFER_STOREBUNDLE_MACRAMESET", null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLEOFFER_STOREBUNDLE_MACRAMESET_DESCRIPTION", null), "/Game/Pioneer/UI/Assets/Store/Bundles/T_UI_Store_Bundle_Macrame_1x1.T_UI_Store_Bundle_Macrame_1x1", "/Game/Pioneer/UI/Assets/Store/Bundles/T_UI_Store_Bundle_Macrame_1x1.T_UI_Store_Bundle_Macrame_1x1", null, null, "/Game/Pioneer/UI/Assets/Store/Thumbnails/T_UI_Store_Bundle_Macrame_1x1_Thumbnail.T_UI_Store_Bundle_Macrame_1x1_Thumbnail", null, 6),
    ];

    public static IReadOnlyList<UiMetaDataBatch30UndecodedExportEntry> UndecodedExports { get; } =
    [
        new("DA_UIMetadata_PurchasableOffer_StoreBundle_HydrologistSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/HydrologistSet/DA_UIMetadata_PurchasableOffer_StoreBundle_HydrologistSet", "DA_UIMetadata_PurchasableOffer_StoreBundle_HydrologistSet", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetadata_PurchasableOffer_StoreBundle_JunkyardAstronautSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/JunkyardAstronautSet/DA_UIMetadata_PurchasableOffer_StoreBundle_JunkyardAstronautSet", "DA_UIMetadata_PurchasableOffer_StoreBundle_JunkyardAstronautSet", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetadata_PurchasableOffer_StoreBundle_LeviathanRefreshSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/LeviathanRefreshSet/DA_UIMetadata_PurchasableOffer_StoreBundle_LeviathanRefreshSet", "DA_UIMetadata_PurchasableOffer_StoreBundle_LeviathanRefreshSet", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetadata_PurchasableOffer_StoreBundle_LeviathanSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/LeviathanSet/DA_UIMetadata_PurchasableOffer_StoreBundle_LeviathanSet", "DA_UIMetadata_PurchasableOffer_StoreBundle_LeviathanSet", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetadata_PurchasableOffer_StoreBundle_LobBangs", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/LobBangs/DA_UIMetadata_PurchasableOffer_StoreBundle_LobBangs", "DA_UIMetadata_PurchasableOffer_StoreBundle_LobBangs", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetadata_PurchasableOffer_StoreBundle_LowBunHair", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/LowBunHair/DA_UIMetadata_PurchasableOffer_StoreBundle_LowBunHair", "DA_UIMetadata_PurchasableOffer_StoreBundle_LowBunHair", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetadata_PurchasableOffer_StoreBundle_LunaSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/LunaSet/DA_UIMetadata_PurchasableOffer_StoreBundle_LunaSet", "DA_UIMetadata_PurchasableOffer_StoreBundle_LunaSet", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetadata_PurchasableOffer_StoreBundle_MacrameSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/MacrameSet/DA_UIMetadata_PurchasableOffer_StoreBundle_MacrameSet", "DA_UIMetadata_PurchasableOffer_StoreBundle_MacrameSet", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
    ];
}
