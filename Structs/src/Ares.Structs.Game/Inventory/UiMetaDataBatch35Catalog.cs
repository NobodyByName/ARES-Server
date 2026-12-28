namespace Ares.Structs.Game.Inventory;

/// <summary>
/// Extracted localization entry preserving empty source strings as <see langword="null"/>.
/// </summary>
public sealed record UiMetaDataBatch35LocalizationEntry(
    string? History,
    string? Namespace,
    string? Key,
    string? Source);

/// <summary>
/// Extracted <c>DA_Persistence_PurchasableOffer_*</c> export from <c>/Game/Pioneer/UI/MetaData/</c>.
/// </summary>
public sealed record UiMetaDataBatch35PersistenceEntry(
    string AssetName,
    string PackagePath,
    string ExportName,
    string? IdentifierTagName,
    int AssetId);

/// <summary>
/// Extracted <c>DA_PurchasableOffer_*</c> export from <c>/Game/Pioneer/UI/MetaData/</c>.
/// </summary>
public sealed record UiMetaDataBatch35OfferEntry(
    string AssetName,
    string PackagePath,
    string ExportName,
    string? PersistenceDataAsset,
    int DevelopmentAvailability);

/// <summary>
/// Extracted <c>UIPurchasableOfferMetaDataItem_*</c> export from <c>/Game/Pioneer/UI/MetaData/</c>.
/// </summary>
public sealed record UiMetaDataBatch35UiOfferEntry(
    string AssetName,
    string PackagePath,
    string ExportName,
    string? PersistenceDataAsset,
    UiMetaDataBatch35LocalizationEntry? OfferTitle,
    UiMetaDataBatch35LocalizationEntry? OfferDescription,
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
public sealed record UiMetaDataBatch35UndecodedExportEntry(
    string AssetName,
    string PackagePath,
    string ExportName,
    int SerialSize,
    string SchemaStatus,
    string? Properties);

/// <summary>
/// Verified catalog for extracted batch 35 from <c>/Game/Pioneer/UI/MetaData/</c> (25 packages / 33 exports).
/// </summary>
public static class UiMetaDataBatch35Catalog
{
    public const int PackageCount = 25;
    public const int ExportCount = 33;
    public const int CompleteExportCount = 25;
    public const int UndecodedExportCount = 8;

    public static IReadOnlyList<UiMetaDataBatch35PersistenceEntry> PersistenceEntries { get; } =
    [
        new("DA_Persistence_PurchasableOffer_StoreBundle_SandVeilSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/SandVeilSet/DA_Persistence_PurchasableOffer_StoreBundle_SandVeilSet", "DA_Persistence_PurchasableOffer_StoreBundle_SandVeilSet", "Online.PurchasableOffer.StoreBundle.SandVeilSet", -1712730354),
        new("DA_Persistence_PurchasableOffer_StoreBundle_SandwalkerRecolor", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/SandwalkerRecolor/DA_Persistence_PurchasableOffer_StoreBundle_SandwalkerRecolor", "DA_Persistence_PurchasableOffer_StoreBundle_SandwalkerRecolor", "Online.PurchasableOffer.StoreBundle.SandwalkerRecolor", 737766267),
        new("DA_Persistence_PurchasableOffer_StoreBundle_SandwalkerSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/SandwalkerSet/DA_Persistence_PurchasableOffer_StoreBundle_SandwalkerSet", "DA_Persistence_PurchasableOffer_StoreBundle_SandwalkerSet", "Online.PurchasableOffer.StoreBundle.SandwalkerSet", -69195985),
        new("DA_Persistence_PurchasableOffer_StoreBundle_Sheath", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/Sheath/DA_Persistence_PurchasableOffer_StoreBundle_Sheath", "DA_Persistence_PurchasableOffer_StoreBundle_Sheath", "Online.PurchasableOffer.StoreBundle.Sheath", 597318826),
        new("DA_Persistence_PurchasableOffer_StoreBundle_ShepherdSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/ShepherdSet/DA_Persistence_PurchasableOffer_StoreBundle_ShepherdSet", "DA_Persistence_PurchasableOffer_StoreBundle_ShepherdSet", "Online.PurchasableOffer.StoreBundle.ShepherdSet", 1083112794),
        new("DA_Persistence_PurchasableOffer_StoreBundle_ShortUpSwept", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/ShortUpSwept/DA_Persistence_PurchasableOffer_StoreBundle_ShortUpSwept", "DA_Persistence_PurchasableOffer_StoreBundle_ShortUpSwept", "Online.PurchasableOffer.StoreBundle.ShortUpSwept", 575653378),
        new("DA_Persistence_PurchasableOffer_StoreBundle_Sideburns", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/Sideburns/DA_Persistence_PurchasableOffer_StoreBundle_Sideburns", "DA_Persistence_PurchasableOffer_StoreBundle_Sideburns", "Online.PurchasableOffer.StoreBundle.Sideburns", -623488194),
        new("DA_Persistence_PurchasableOffer_StoreBundle_SlowDanceSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/SlowDanceSet/DA_Persistence_PurchasableOffer_StoreBundle_SlowDanceSet", "DA_Persistence_PurchasableOffer_StoreBundle_SlowDanceSet", "Online.PurchasableOffer.StoreBundle.SlowDanceSet", -643131676),
        new("DA_Persistence_PurchasableOffer_StoreBundle_SluggerSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/SluggerSet/DA_Persistence_PurchasableOffer_StoreBundle_SluggerSet", "DA_Persistence_PurchasableOffer_StoreBundle_SluggerSet", "Online.PurchasableOffer.StoreBundle.SluggerSet", -1509131980),
    ];

    public static IReadOnlyList<UiMetaDataBatch35OfferEntry> OfferEntries { get; } =
    [
        new("DA_PurchasableOffer_SandVeilSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/SandVeilSet/DA_PurchasableOffer_SandVeilSet", "DA_PurchasableOffer_SandVeilSet", null, 2),
        new("DA_PurchasableOffer_SandwalkerRecolor", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/SandwalkerRecolor/DA_PurchasableOffer_SandwalkerRecolor", "DA_PurchasableOffer_SandwalkerRecolor", null, 2),
        new("DA_PurchasableOffer_SandwalkerSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/SandwalkerSet/DA_PurchasableOffer_SandwalkerSet", "DA_PurchasableOffer_SandwalkerSet", null, 2),
        new("DA_PurchasableOffer_Sheath", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/Sheath/DA_PurchasableOffer_Sheath", "DA_PurchasableOffer_Sheath", null, 2),
        new("DA_PurchasableOffer_ShepherdSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/ShepherdSet/DA_PurchasableOffer_ShepherdSet", "DA_PurchasableOffer_ShepherdSet", null, 2),
        new("DA_PurchasableOffer_ShortUpSwept", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/ShortUpSwept/DA_PurchasableOffer_ShortUpSwept", "DA_PurchasableOffer_ShortUpSwept", null, 2),
        new("DA_PurchasableOffer_Sideburns", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/Sideburns/DA_PurchasableOffer_Sideburns", "DA_PurchasableOffer_Sideburns", null, 2),
        new("DA_PurchasableOffer_SlowDanceSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/SlowDanceSet/DA_PurchasableOffer_SlowDanceSet", "DA_PurchasableOffer_SlowDanceSet", null, 2),
    ];

    public static IReadOnlyList<UiMetaDataBatch35UiOfferEntry> UiOfferEntries { get; } =
    [
        new("DA_UIMetadata_PurchasableOffer_StoreBundle_SandVeilSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/SandVeilSet/DA_UIMetadata_PurchasableOffer_StoreBundle_SandVeilSet", "UIPurchasableOfferMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLEOFFER_BUNDLE_SANDVEIL", null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLEOFFER_BUNDLE_SANDVEIL_DESCRIPTION", null), "/Game/Pioneer/UI/Assets/Store_2/Store_2_Thumbnails/T_UI_StoreTile_Sandveil_9_16_Thumbnail.T_UI_StoreTile_Sandveil_9_16_Thumbnail", null, "/Game/Pioneer/UI/Assets/Store_2/Bundles_Outfit/T_UI_StoreTile_Sandveil_9_16.T_UI_StoreTile_Sandveil_9_16", null, "/Game/Pioneer/UI/Assets/Store_2/Store_2_Thumbnails/T_UI_StoreTile_Sandveil_9_16_Thumbnail.T_UI_StoreTile_Sandveil_9_16_Thumbnail", null, 6),
        new("DA_UIMetadata_PurchasableOffer_StoreBundle_SandwalkerRecolor", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/SandwalkerRecolor/DA_UIMetadata_PurchasableOffer_StoreBundle_SandwalkerRecolor", "UIPurchasableOfferMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLEOFFER_BUNDLE_THESANDWALKERSET", null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLEOFFER_BUNDLE_THESANDWALKERSET_DESCRIPTION", null), "/Game/Pioneer/UI/Assets/Store_2/Store_2_Thumbnails/T_UI_StoreTile_Sandwalker_Recolor_9_16_Thumbnail.T_UI_StoreTile_Sandwalker_Recolor_9_16_Thumbnail", null, "/Game/Pioneer/UI/Assets/Store_2/Bundles_Outfit/T_UI_StoreTile_Sandwalker_Recolor_9_16.T_UI_StoreTile_Sandwalker_Recolor_9_16", "/Game/Pioneer/UI/Assets/Store_2/Bundles_Outfit/16_9/T_UI_StoreTile_Sandwalker_Recolor_16_9.T_UI_StoreTile_Sandwalker_Recolor_16_9", "/Game/Pioneer/UI/Assets/Store_2/Store_2_Thumbnails/T_UI_StoreTile_Sandwalker_Recolor_9_16_Thumbnail.T_UI_StoreTile_Sandwalker_Recolor_9_16_Thumbnail", null, 6),
        new("DA_UIMetadata_PurchasableOffer_StoreBundle_SandwalkerSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/SandwalkerSet/DA_UIMetadata_PurchasableOffer_StoreBundle_SandwalkerSet", "UIPurchasableOfferMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLEOFFER_BUNDLE_THESANDWALKERSET", null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLEOFFER_BUNDLE_THESANDWALKERSET_DESCRIPTION", null), "/Game/Pioneer/UI/Assets/Store_2/Store_2_Thumbnails/T_UI_StoreTile_Sandwalker_9_16_Thumbnail.T_UI_StoreTile_Sandwalker_9_16_Thumbnail", null, "/Game/Pioneer/UI/Assets/Store_2/Bundles_Outfit/T_UI_StoreTile_Sandwalker_9_16.T_UI_StoreTile_Sandwalker_9_16", null, "/Game/Pioneer/UI/Assets/Store_2/Store_2_Thumbnails/T_UI_StoreTile_Sandwalker_9_16_Thumbnail.T_UI_StoreTile_Sandwalker_9_16_Thumbnail", null, 6),
        new("DA_UIMetadata_PurchasableOffer_StoreBundle_Sheath", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/Sheath/DA_UIMetadata_PurchasableOffer_StoreBundle_Sheath", "UIPurchasableOfferMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLE_BUNDLE_THESHEATHSET", null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLE_BUNDLE_THESHEATHSET_DESC", null), "/Game/Pioneer/UI/Assets/Store_2/Store_2_Thumbnails/T_UI_StoreTile_Sheath_9_16_Thumbnail.T_UI_StoreTile_Sheath_9_16_Thumbnail", null, "/Game/Pioneer/UI/Assets/Store_2/Bundles_Outfit/T_UI_StoreTile_Sheath_9_16.T_UI_StoreTile_Sheath_9_16", null, "/Game/Pioneer/UI/Assets/Store_2/Store_2_Thumbnails/T_UI_StoreTile_Sheath_9_16_Thumbnail.T_UI_StoreTile_Sheath_9_16_Thumbnail", null, 6),
        new("DA_UIMetadata_PurchasableOffer_StoreBundle_ShepherdSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/ShepherdSet/DA_UIMetadata_PurchasableOffer_StoreBundle_ShepherdSet", "UIPurchasableOfferMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLE_BUNDLE_THESHEPHERDSET", null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLE_BUNDLE_THESHEPHERDSET_DESC", null), "/Game/Pioneer/UI/Assets/Store_2/Bundles_DLC/T_UI_StoreTile_Shepherd_1x1_DLC.T_UI_StoreTile_Shepherd_1x1_DLC", "/Game/Pioneer/UI/Assets/Store_2/Bundles_DLC/T_UI_StoreTile_Shepherd_1x1_DLC.T_UI_StoreTile_Shepherd_1x1_DLC", "/Game/Pioneer/UI/Assets/Store_2/Bundles_DLC/T_UI_StoreTile_Shepherd_9_16_DLC.T_UI_StoreTile_Shepherd_9_16_DLC", "/Game/Pioneer/UI/Assets/Store_2/Bundles_DLC/T_UI_StoreTile_Shepherd_16_9_DLC.T_UI_StoreTile_Shepherd_16_9_DLC", "/Game/Pioneer/UI/Assets/Store_2/Store_2_Thumbnails/T_UI_StoreTile_Shepherd_9_16_DLC_Thumbnail.T_UI_StoreTile_Shepherd_9_16_DLC_Thumbnail", null, 6),
        new("DA_UIMetadata_PurchasableOffer_StoreBundle_ShortUpSwept", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/ShortUpSwept/DA_UIMetadata_PurchasableOffer_StoreBundle_ShortUpSwept", "UIPurchasableOfferMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_Customization_Hair.ST_Customization_Hair", "ID_CUSTOMIZATION_HAIR_SHORTSWEEP", null), null, "/Game/Pioneer/UI/Assets/Store_2/Store_2_Thumbnails/T_UI_StoreTile_Hairstyle_ShortUpswept_9_16_Thumbnail.T_UI_StoreTile_Hairstyle_ShortUpswept_9_16_Thumbnail", null, "/Game/Pioneer/UI/Assets/Store_2/SingleItems/HairStyle/T_UI_StoreTile_Hairstyle_ShortUpswept_9_16.T_UI_StoreTile_Hairstyle_ShortUpswept_9_16", null, "/Game/Pioneer/UI/Assets/Store_2/Store_2_Thumbnails/T_UI_StoreTile_Hairstyle_ShortUpswept_9_16_Thumbnail.T_UI_StoreTile_Hairstyle_ShortUpswept_9_16_Thumbnail", null, 6),
        new("DA_UIMetadata_PurchasableOffer_StoreBundle_Sideburns", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/Sideburns/DA_UIMetadata_PurchasableOffer_StoreBundle_Sideburns", "UIPurchasableOfferMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_Character_FaceStyles.ST_Character_FaceStyles", "ID_FACESTYLE_SIDEBURNS", null), null, "/Game/Pioneer/UI/Assets/Store_2/Store_2_Thumbnails/T_UI_StoreTile_FacialHair_Sideburns_9_16_Thumbnail.T_UI_StoreTile_FacialHair_Sideburns_9_16_Thumbnail", null, "/Game/Pioneer/UI/Assets/Store_2/SingleItems/FacialHair/T_UI_StoreTile_FacialHair_Sideburns_9_16.T_UI_StoreTile_FacialHair_Sideburns_9_16", null, "/Game/Pioneer/UI/Assets/Store_2/Store_2_Thumbnails/T_UI_StoreTile_FacialHair_Sideburns_9_16_Thumbnail.T_UI_StoreTile_FacialHair_Sideburns_9_16_Thumbnail", null, 6),
        new("DA_UIMetadata_PurchasableOffer_StoreBundle_SlowDanceSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/SlowDanceSet/DA_UIMetadata_PurchasableOffer_StoreBundle_SlowDanceSet", "UIPurchasableOfferMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_Emotes.ST_Emotes", "ID_EMOTES_SLOWDANCE", null), null, "/Game/Pioneer/UI/Assets/Store/Bundles_Emotes/T_UI_Store_Emote_Bundle_SlowDance_1x1.T_UI_Store_Emote_Bundle_SlowDance_1x1", "/Game/Pioneer/UI/Assets/Store/Bundles_Emotes/T_UI_Store_Emote_Bundle_SlowDance_1x1.T_UI_Store_Emote_Bundle_SlowDance_1x1", null, null, "/Game/Pioneer/UI/Assets/Store/Thumbnails/T_UI_Store_Emote_Bundle_SlowDance_1x1_Thumbnail.T_UI_Store_Emote_Bundle_SlowDance_1x1_Thumbnail", null, 6),
    ];

    public static IReadOnlyList<UiMetaDataBatch35UndecodedExportEntry> UndecodedExports { get; } =
    [
        new("DA_UIMetadata_PurchasableOffer_StoreBundle_SandVeilSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/SandVeilSet/DA_UIMetadata_PurchasableOffer_StoreBundle_SandVeilSet", "DA_UIMetadata_PurchasableOffer_StoreBundle_SandVeilSet", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetadata_PurchasableOffer_StoreBundle_SandwalkerRecolor", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/SandwalkerRecolor/DA_UIMetadata_PurchasableOffer_StoreBundle_SandwalkerRecolor", "DA_UIMetadata_PurchasableOffer_StoreBundle_SandwalkerRecolor", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetadata_PurchasableOffer_StoreBundle_SandwalkerSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/SandwalkerSet/DA_UIMetadata_PurchasableOffer_StoreBundle_SandwalkerSet", "DA_UIMetadata_PurchasableOffer_StoreBundle_SandwalkerSet", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetadata_PurchasableOffer_StoreBundle_Sheath", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/Sheath/DA_UIMetadata_PurchasableOffer_StoreBundle_Sheath", "DA_UIMetadata_PurchasableOffer_StoreBundle_Sheath", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetadata_PurchasableOffer_StoreBundle_ShepherdSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/ShepherdSet/DA_UIMetadata_PurchasableOffer_StoreBundle_ShepherdSet", "DA_UIMetadata_PurchasableOffer_StoreBundle_ShepherdSet", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetadata_PurchasableOffer_StoreBundle_ShortUpSwept", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/ShortUpSwept/DA_UIMetadata_PurchasableOffer_StoreBundle_ShortUpSwept", "DA_UIMetadata_PurchasableOffer_StoreBundle_ShortUpSwept", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetadata_PurchasableOffer_StoreBundle_Sideburns", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/Sideburns/DA_UIMetadata_PurchasableOffer_StoreBundle_Sideburns", "DA_UIMetadata_PurchasableOffer_StoreBundle_Sideburns", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetadata_PurchasableOffer_StoreBundle_SlowDanceSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/SlowDanceSet/DA_UIMetadata_PurchasableOffer_StoreBundle_SlowDanceSet", "DA_UIMetadata_PurchasableOffer_StoreBundle_SlowDanceSet", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
    ];
}
