namespace Ares.Structs.Game.Inventory;

/// <summary>
/// Extracted localization entry preserving empty source strings as <see langword="null"/>.
/// </summary>
public sealed record UiMetaDataBatch27LocalizationEntry(
    string? History,
    string? Namespace,
    string? Key,
    string? Source);

/// <summary>
/// Extracted <c>DA_Persistence_PurchasableOffer_*</c> export from <c>/Game/Pioneer/UI/MetaData/</c>.
/// </summary>
public sealed record UiMetaDataBatch27PersistenceEntry(
    string AssetName,
    string PackagePath,
    string ExportName,
    string? IdentifierTagName,
    int AssetId);

/// <summary>
/// Extracted <c>DA_PurchasableOffer_*</c> export from <c>/Game/Pioneer/UI/MetaData/</c>.
/// </summary>
public sealed record UiMetaDataBatch27OfferEntry(
    string AssetName,
    string PackagePath,
    string ExportName,
    string? PersistenceDataAsset,
    int DevelopmentAvailability);

/// <summary>
/// Extracted <c>UIPurchasableOfferMetaDataItem_*</c> export from <c>/Game/Pioneer/UI/MetaData/</c>.
/// </summary>
public sealed record UiMetaDataBatch27UiOfferEntry(
    string AssetName,
    string PackagePath,
    string ExportName,
    string? PersistenceDataAsset,
    UiMetaDataBatch27LocalizationEntry? OfferTitle,
    UiMetaDataBatch27LocalizationEntry? OfferDescription,
    string? OfferImagePath,
    string? OfferImage1x1Path,
    string? OfferImage9x16Path,
    string? OfferImage16x9Path,
    string? OfferImageThumbnailPath,
    int OfferType);

/// <summary>
/// Undecoded outer <c>UIMetaDataAsset</c> export preserved with <see langword="null"/> properties.
/// </summary>
public sealed record UiMetaDataBatch27UndecodedExportEntry(
    string AssetName,
    string PackagePath,
    string ExportName,
    int SerialSize,
    string SchemaStatus,
    string? Properties);

/// <summary>
/// Verified catalog for extracted batch 27 from <c>/Game/Pioneer/UI/MetaData/</c> (25 packages / 33 exports).
/// </summary>
public static class UiMetaDataBatch27Catalog
{
    public const int PackageCount = 25;
    public const int ExportCount = 33;
    public const int CompleteExportCount = 25;
    public const int UndecodedExportCount = 8;

    public static IReadOnlyList<UiMetaDataBatch27PersistenceEntry> PersistenceEntries { get; } =
    [
        new("DA_Persistence_PurchasableOffer_StoreBundle_CraftsmanSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/CraftsmanSet/DA_Persistence_PurchasableOffer_StoreBundle_CraftsmanSet", "DA_Persistence_PurchasableOffer_StoreBundle_CraftsmanSet", "Online.PurchasableOffer.StoreBundle.CraftsmanSet", -601902659),
        new("DA_Persistence_PurchasableOffer_StoreBundle_CurlyShortHair", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/CurlyShortHair/DA_Persistence_PurchasableOffer_StoreBundle_CurlyShortHair", "DA_Persistence_PurchasableOffer_StoreBundle_CurlyShortHair", "Online.PurchasableOffer.StoreBundle.CurlyShortHair", -1966989172),
        new("DA_Persistence_PurchasableOffer_StoreBundle_CurlyShortMullet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/CurlyShortMullet/DA_Persistence_PurchasableOffer_StoreBundle_CurlyShortMullet", "DA_Persistence_PurchasableOffer_StoreBundle_CurlyShortMullet", "Online.PurchasableOffer.StoreBundle.CurlyShortMullet", -1863210409),
        new("DA_Persistence_PurchasableOffer_StoreBundle_CurtainFadeHair", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/CurtainFadeHair/DA_Persistence_PurchasableOffer_StoreBundle_CurtainFadeHair", "DA_Persistence_PurchasableOffer_StoreBundle_CurtainFadeHair", "Online.PurchasableOffer.StoreBundle.CurtainFadeHair", -1513015505),
        new("DA_Persistence_PurchasableOffer_StoreBundle_DeadEyeSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/DeadEyeSet/DA_Persistence_PurchasableOffer_StoreBundle_DeadEyeSet", "DA_Persistence_PurchasableOffer_StoreBundle_DeadEyeSet", "Online.PurchasableOffer.StoreBundle.DeadEyeSet", 1332421263),
        new("DA_Persistence_PurchasableOffer_StoreBundle_DeepSeaBirdSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/DeepSeaBirdSet/DA_Persistence_PurchasableOffer_StoreBundle_DeepSeaBirdSet", "DA_Persistence_PurchasableOffer_StoreBundle_DeepSeaBirdSet", "Online.PurchasableOffer.StoreBundle.DeepSeaBirdSet", 1041748782),
        new("DA_Persistence_PurchasableOffer_StoreBundle_DevoteeSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/DevoteeSet/DA_Persistence_PurchasableOffer_StoreBundle_DevoteeSet", "DA_Persistence_PurchasableOffer_StoreBundle_DevoteeSet", "Online.PurchasableOffer.StoreBundle.DevoteeSet", 1945028985),
        new("DA_Persistence_PurchasableOffer_StoreBundle_DiverBundleSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/DiverBundleSet/DA_Persistence_PurchasableOffer_StoreBundle_DiverBundleSet", "DA_Persistence_PurchasableOffer_StoreBundle_DiverBundleSet", "Online.PurchasableOffer.StoreBundle.DiverBundleSet", 1000422864),
    ];

    public static IReadOnlyList<UiMetaDataBatch27OfferEntry> OfferEntries { get; } =
    [
        new("DA_PurchasableOffer_CorsarioSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/CorsarioSet/DA_PurchasableOffer_CorsarioSet", "DA_PurchasableOffer_CorsarioSet", null, 2),
        new("DA_PurchasableOffer_CraftsmanSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/CraftsmanSet/DA_PurchasableOffer_CraftsmanSet", "DA_PurchasableOffer_CraftsmanSet", null, 2),
        new("DA_PurchasableOffer_CurlyShortHair", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/CurlyShortHair/DA_PurchasableOffer_CurlyShortHair", "DA_PurchasableOffer_CurlyShortHair", null, 2),
        new("DA_PurchasableOffer_CurlyShortMullet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/CurlyShortMullet/DA_PurchasableOffer_CurlyShortMullet", "DA_PurchasableOffer_CurlyShortMullet", null, 2),
        new("DA_PurchasableOffer_CurtainFadeHair", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/CurtainFadeHair/DA_PurchasableOffer_CurtainFadeHair", "DA_PurchasableOffer_CurtainFadeHair", null, 2),
        new("DA_PurchasableOffer_DeadEyeSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/DeadEyeSet/DA_PurchasableOffer_DeadEyeSet", "DA_PurchasableOffer_DeadEyeSet", null, 2),
        new("DA_PurchasableOffer_DeepSeaBirdSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/DeepSeaBirdSet/DA_PurchasableOffer_DeepSeaBirdSet", "DA_PurchasableOffer_DeepSeaBirdSet", null, 2),
        new("DA_PurchasableOffer_DevoteeSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/DevoteeSet/DA_PurchasableOffer_DevoteeSet", "DA_PurchasableOffer_DevoteeSet", null, 2),
        new("DA_PurchasableOffer_DiverBundleSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/DiverBundleSet/DA_PurchasableOffer_DiverBundleSet", "DA_PurchasableOffer_DiverBundleSet", null, 2),
    ];

    public static IReadOnlyList<UiMetaDataBatch27UiOfferEntry> UiOfferEntries { get; } =
    [
        new("DA_UIMetadata_PurchasableOffer_StoreBundle_CorsarioSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/CorsarioSet/DA_UIMetadata_PurchasableOffer_StoreBundle_CorsarioSet", "UIPurchasableOfferMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLEOFFER_BUNDLE_CORSARO", null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLEOFFER_BUNDLE_CORSARO_DESCRIPTION", null), "/Game/Pioneer/UI/Assets/Store_2/Store_2_Thumbnails/T_UI_StoreTile_Corsaro_9_16_Thumbnail.T_UI_StoreTile_Corsaro_9_16_Thumbnail", null, "/Game/Pioneer/UI/Assets/Store_2/Bundles_Outfit/T_UI_StoreTile_Corsaro_9_16.T_UI_StoreTile_Corsaro_9_16", null, "/Game/Pioneer/UI/Assets/Store_2/Store_2_Thumbnails/T_UI_StoreTile_Corsaro_9_16_Thumbnail.T_UI_StoreTile_Corsaro_9_16_Thumbnail", 6),
        new("DA_UIMetadata_PurchasableOffer_StoreBundle_CraftsmanSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/CraftsmanSet/DA_UIMetadata_PurchasableOffer_StoreBundle_CraftsmanSet", "UIPurchasableOfferMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLEOFFER_STOREBUNDLE_THECRAFTSMANSET", null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLEOFFER_STOREBUNDLE_THECRAFTSMANSET_DESCRIPTION", null), "/Game/Pioneer/UI/Assets/Store/Bundles_Backpack/T_UI_Store_BackpackBundle_Craftsman_1x1.T_UI_Store_BackpackBundle_Craftsman_1x1", "/Game/Pioneer/UI/Assets/Store/Bundles_Backpack/T_UI_Store_BackpackBundle_Craftsman_1x1.T_UI_Store_BackpackBundle_Craftsman_1x1", null, null, "/Game/Pioneer/UI/Assets/Store/Thumbnails/T_UI_Store_BackpackBundle_Craftsman_1x1_Thumbnail.T_UI_Store_BackpackBundle_Craftsman_1x1_Thumbnail", 6),
        new("DA_UIMetadata_PurchasableOffer_StoreBundle_CurlyShortHair", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/CurlyShortHair/DA_UIMetadata_PurchasableOffer_StoreBundle_CurlyShortHair", "UIPurchasableOfferMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_CharacterCustomizationOptions.ST_CharacterCustomizationOptions", "ID_CHARACTERCUSTOMIZATIONOPTIONS_CURLYSHORT", null), null, "/Game/Pioneer/UI/Assets/Store_2/Store_2_Thumbnails/T_UI_StoreTile_Hairstyle_ShortCurly_9_16_Thumbnail.T_UI_StoreTile_Hairstyle_ShortCurly_9_16_Thumbnail", null, "/Game/Pioneer/UI/Assets/Store_2/SingleItems/HairStyle/T_UI_StoreTile_Hairstyle_ShortCurly_9_16.T_UI_StoreTile_Hairstyle_ShortCurly_9_16", null, "/Game/Pioneer/UI/Assets/Store_2/Store_2_Thumbnails/T_UI_StoreTile_Hairstyle_ShortCurly_9_16_Thumbnail.T_UI_StoreTile_Hairstyle_ShortCurly_9_16_Thumbnail", 6),
        new("DA_UIMetadata_PurchasableOffer_StoreBundle_CurlyShortMullet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/CurlyShortMullet/DA_UIMetadata_PurchasableOffer_StoreBundle_CurlyShortMullet", "UIPurchasableOfferMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_Customization_Hair.ST_Customization_Hair", "ID_CUSTOMIZATION_HAIR_MULLETCURLY", null), null, "/Game/Pioneer/UI/Assets/Store_2/Store_2_Thumbnails/T_UI_StoreTile_Hairstyle_MulletCurly_9_16_Thumbnail.T_UI_StoreTile_Hairstyle_MulletCurly_9_16_Thumbnail", null, "/Game/Pioneer/UI/Assets/Store_2/SingleItems/HairStyle/T_UI_StoreTile_Hairstyle_MulletCurly_9_16.T_UI_StoreTile_Hairstyle_MulletCurly_9_16", null, "/Game/Pioneer/UI/Assets/Store_2/Store_2_Thumbnails/T_UI_StoreTile_Hairstyle_MulletCurly_9_16_Thumbnail.T_UI_StoreTile_Hairstyle_MulletCurly_9_16_Thumbnail", 6),
        new("DA_UIMetadata_PurchasableOffer_StoreBundle_CurtainFadeHair", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/CurtainFadeHair/DA_UIMetadata_PurchasableOffer_StoreBundle_CurtainFadeHair", "UIPurchasableOfferMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_Customization_Hair.ST_Customization_Hair", "ID_CUSTOMIZATION_HAIR_CURTAINFADE", null), null, "/Game/Pioneer/UI/Assets/Store_2/Store_2_Thumbnails/T_UI_StoreTile_Hairstyle_CurtainFade_9_16_Thumbnail.T_UI_StoreTile_Hairstyle_CurtainFade_9_16_Thumbnail", null, "/Game/Pioneer/UI/Assets/Store_2/SingleItems/HairStyle/T_UI_StoreTile_Hairstyle_CurtainFade_9_16.T_UI_StoreTile_Hairstyle_CurtainFade_9_16", null, "/Game/Pioneer/UI/Assets/Store_2/Store_2_Thumbnails/T_UI_StoreTile_Hairstyle_CurtainFade_9_16_Thumbnail.T_UI_StoreTile_Hairstyle_CurtainFade_9_16_Thumbnail", 6),
        new("DA_UIMetadata_PurchasableOffer_StoreBundle_DeadEyeSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/DeadEyeSet/DA_UIMetadata_PurchasableOffer_StoreBundle_DeadEyeSet", "UIPurchasableOfferMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLE_BUNDLE_THEBUTTEROSET", null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLE_BUNDLE_THEBUTTEROSET_DESC", null), "/Game/Pioneer/UI/Assets/Store_2/Store_2_Thumbnails/T_UI_StoreTile_DeadEye_9_16_Thumbnail.T_UI_StoreTile_DeadEye_9_16_Thumbnail", null, "/Game/Pioneer/UI/Assets/Store_2/Bundles_Outfit/T_UI_StoreTile_DeadEye_9_16.T_UI_StoreTile_DeadEye_9_16", "/Game/Pioneer/UI/Assets/Store_2/Bundles_Outfit/16_9/T_UI_StoreTile_Deadeye_16_9.T_UI_StoreTile_Deadeye_16_9", "/Game/Pioneer/UI/Assets/Store_2/Store_2_Thumbnails/T_UI_StoreTile_DeadEye_9_16_Thumbnail.T_UI_StoreTile_DeadEye_9_16_Thumbnail", 6),
        new("DA_UIMetadata_PurchasableOffer_StoreBundle_DeepSeaBirdSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/DeepSeaBirdSet/DA_UIMetadata_PurchasableOffer_StoreBundle_DeepSeaBirdSet", "UIPurchasableOfferMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLEOFFER_STOREBUNDLE_DEEPSEABIRDSET", null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLEOFFER_STOREBUNDLE_DEEPSEABIRDSET_DESCRIPTION", null), "/Game/Pioneer/UI/Assets/Store/Bundles_Scrappy/T_UI_Store_Scrappy_Bundle_DeepSeaBird_1x1.T_UI_Store_Scrappy_Bundle_DeepSeaBird_1x1", "/Game/Pioneer/UI/Assets/Store/Bundles_Scrappy/T_UI_Store_Scrappy_Bundle_DeepSeaBird_1x1.T_UI_Store_Scrappy_Bundle_DeepSeaBird_1x1", null, null, "/Game/Pioneer/UI/Assets/Store/Thumbnails/T_UI_Store_Scrappy_Bundle_DeepSeaBird_1x1_Thumbnail.T_UI_Store_Scrappy_Bundle_DeepSeaBird_1x1_Thumbnail", 6),
        new("DA_UIMetadata_PurchasableOffer_StoreBundle_DevoteeSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/DevoteeSet/DA_UIMetadata_PurchasableOffer_StoreBundle_DevoteeSet", "UIPurchasableOfferMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLEOFFER_BUNDLE_YARNFACE", null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLEOFFER_BUNDLE_YARNFACE_DESCRIPTION", null), "/Game/Pioneer/UI/Assets/Store_2/Store_2_Thumbnails/T_UI_StoreTile_Yarnface_9_16_Thumbnail.T_UI_StoreTile_Yarnface_9_16_Thumbnail", null, "/Game/Pioneer/UI/Assets/Store_2/Bundles_Outfit/T_UI_StoreTile_Yarnface_9_16.T_UI_StoreTile_Yarnface_9_16", null, "/Game/Pioneer/UI/Assets/Store_2/Store_2_Thumbnails/T_UI_StoreTile_Yarnface_9_16_Thumbnail.T_UI_StoreTile_Yarnface_9_16_Thumbnail", 6),
    ];

    public static IReadOnlyList<UiMetaDataBatch27UndecodedExportEntry> UndecodedExports { get; } =
    [
        new("DA_UIMetadata_PurchasableOffer_StoreBundle_CorsarioSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/CorsarioSet/DA_UIMetadata_PurchasableOffer_StoreBundle_CorsarioSet", "DA_UIMetadata_PurchasableOffer_StoreBundle_CorsarioSet", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetadata_PurchasableOffer_StoreBundle_CraftsmanSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/CraftsmanSet/DA_UIMetadata_PurchasableOffer_StoreBundle_CraftsmanSet", "DA_UIMetadata_PurchasableOffer_StoreBundle_CraftsmanSet", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetadata_PurchasableOffer_StoreBundle_CurlyShortHair", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/CurlyShortHair/DA_UIMetadata_PurchasableOffer_StoreBundle_CurlyShortHair", "DA_UIMetadata_PurchasableOffer_StoreBundle_CurlyShortHair", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetadata_PurchasableOffer_StoreBundle_CurlyShortMullet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/CurlyShortMullet/DA_UIMetadata_PurchasableOffer_StoreBundle_CurlyShortMullet", "DA_UIMetadata_PurchasableOffer_StoreBundle_CurlyShortMullet", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetadata_PurchasableOffer_StoreBundle_CurtainFadeHair", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/CurtainFadeHair/DA_UIMetadata_PurchasableOffer_StoreBundle_CurtainFadeHair", "DA_UIMetadata_PurchasableOffer_StoreBundle_CurtainFadeHair", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetadata_PurchasableOffer_StoreBundle_DeadEyeSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/DeadEyeSet/DA_UIMetadata_PurchasableOffer_StoreBundle_DeadEyeSet", "DA_UIMetadata_PurchasableOffer_StoreBundle_DeadEyeSet", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetadata_PurchasableOffer_StoreBundle_DeepSeaBirdSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/DeepSeaBirdSet/DA_UIMetadata_PurchasableOffer_StoreBundle_DeepSeaBirdSet", "DA_UIMetadata_PurchasableOffer_StoreBundle_DeepSeaBirdSet", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetadata_PurchasableOffer_StoreBundle_DevoteeSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/DevoteeSet/DA_UIMetadata_PurchasableOffer_StoreBundle_DevoteeSet", "DA_UIMetadata_PurchasableOffer_StoreBundle_DevoteeSet", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
    ];
}
