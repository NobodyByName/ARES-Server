namespace Ares.Structs.Game.Inventory;

/// <summary>
/// Extracted localization entry preserving empty source strings as <see langword="null"/>.
/// </summary>
public sealed record UiMetaDataBatch36LocalizationEntry(
    string? History,
    string? Namespace,
    string? Key,
    string? Source);

/// <summary>
/// Extracted <c>DA_Persistence_PurchasableOffer_*</c> export from <c>/Game/Pioneer/UI/MetaData/</c>.
/// </summary>
public sealed record UiMetaDataBatch36PersistenceEntry(
    string AssetName,
    string PackagePath,
    string ExportName,
    string? IdentifierTagName,
    int AssetId);

/// <summary>
/// Extracted <c>DA_PurchasableOffer_*</c> export from <c>/Game/Pioneer/UI/MetaData/</c>.
/// </summary>
public sealed record UiMetaDataBatch36OfferEntry(
    string AssetName,
    string PackagePath,
    string ExportName,
    string? PersistenceDataAsset,
    int DevelopmentAvailability);

/// <summary>
/// Extracted <c>UIPurchasableOfferMetaDataItem_*</c> export from <c>/Game/Pioneer/UI/MetaData/</c>.
/// </summary>
public sealed record UiMetaDataBatch36UiOfferEntry(
    string AssetName,
    string PackagePath,
    string ExportName,
    string? PersistenceDataAsset,
    UiMetaDataBatch36LocalizationEntry? OfferTitle,
    UiMetaDataBatch36LocalizationEntry? OfferDescription,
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
public sealed record UiMetaDataBatch36UndecodedExportEntry(
    string AssetName,
    string PackagePath,
    string ExportName,
    int SerialSize,
    string SchemaStatus,
    string? Properties);

/// <summary>
/// Verified catalog for extracted batch 36 from <c>/Game/Pioneer/UI/MetaData/</c> (25 packages / 33 exports).
/// </summary>
public static class UiMetaDataBatch36Catalog
{
    public const int PackageCount = 25;
    public const int ExportCount = 33;
    public const int CompleteExportCount = 25;
    public const int UndecodedExportCount = 8;

    public static IReadOnlyList<UiMetaDataBatch36PersistenceEntry> PersistenceEntries { get; } =
    [
        new("DA_Persistence_PurchasableOffer_StoreBundle_SolareSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/SolareSet/DA_Persistence_PurchasableOffer_StoreBundle_SolareSet", "DA_Persistence_PurchasableOffer_StoreBundle_SolareSet", "Online.PurchasableOffer.StoreBundle.SolareSet", 1148173359),
        new("DA_Persistence_PurchasableOffer_StoreBundle_SpeckledSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/SpeckledSet/DA_Persistence_PurchasableOffer_StoreBundle_SpeckledSet", "DA_Persistence_PurchasableOffer_StoreBundle_SpeckledSet", "Online.PurchasableOffer.StoreBundle.SpeckledSet", -1437779031),
        new("DA_Persistence_PurchasableOffer_StoreBundle_SpyglassSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/SpyglassSet/DA_Persistence_PurchasableOffer_StoreBundle_SpyglassSet", "DA_Persistence_PurchasableOffer_StoreBundle_SpyglassSet", "Online.PurchasableOffer.StoreBundle.SpyglassSet", 2016713357),
        new("DA_Persistence_PurchasableOffer_StoreBundle_StaticSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/StaticSet/DA_Persistence_PurchasableOffer_StoreBundle_StaticSet", "DA_Persistence_PurchasableOffer_StoreBundle_StaticSet", "Online.PurchasableOffer.StoreBundle.StaticSet", -2019836631),
        new("DA_Persistence_PurchasableOffer_StoreBundle_StencilSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/StencilSet/DA_Persistence_PurchasableOffer_StoreBundle_StencilSet", "DA_Persistence_PurchasableOffer_StoreBundle_StencilSet", "Online.PurchasableOffer.StoreBundle.StencilSet", -164659304),
        new("DA_Persistence_PurchasableOffer_StoreBundle_StubbleBeard", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/StubbleBeard/DA_Persistence_PurchasableOffer_StoreBundle_StubbleBeard", "DA_Persistence_PurchasableOffer_StoreBundle_StubbleBeard", "Online.PurchasableOffer.StoreBundle.StubbleBeard", -1082549297),
        new("DA_Persistence_PurchasableOffer_StoreBundle_ThickMustache", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/ThickMustache/DA_Persistence_PurchasableOffer_StoreBundle_ThickMustache", "DA_Persistence_PurchasableOffer_StoreBundle_ThickMustache", "Online.PurchasableOffer.StoreBundle.ThickMustache", 1749837144),
        new("DA_Persistence_PurchasableOffer_StoreBundle_TickHunter", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/TickHunter/DA_Persistence_PurchasableOffer_StoreBundle_TickHunter", "DA_Persistence_PurchasableOffer_StoreBundle_TickHunter", "Online.PurchasableOffer.StoreBundle.TickHunter", 190103691),
    ];

    public static IReadOnlyList<UiMetaDataBatch36OfferEntry> OfferEntries { get; } =
    [
        new("DA_PurchasableOffer_SluggerSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/SluggerSet/DA_PurchasableOffer_SluggerSet", "DA_PurchasableOffer_SluggerSet", null, 2),
        new("DA_PurchasableOffer_SolareSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/SolareSet/DA_PurchasableOffer_SolareSet", "DA_PurchasableOffer_SolareSet", null, 2),
        new("DA_PurchasableOffer_SpeckledSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/SpeckledSet/DA_PurchasableOffer_SpeckledSet", "DA_PurchasableOffer_SpeckledSet", null, 2),
        new("DA_PurchasableOffer_SpyglassSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/SpyglassSet/DA_PurchasableOffer_SpyglassSet", "DA_PurchasableOffer_SpyglassSet", null, 2),
        new("DA_PurchasableOffer_StaticSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/StaticSet/DA_PurchasableOffer_StaticSet", "DA_PurchasableOffer_StaticSet", null, 2),
        new("DA_PurchasableOffer_StencilSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/StencilSet/DA_PurchasableOffer_StencilSet", "DA_PurchasableOffer_StencilSet", null, 2),
        new("DA_PurchasableOffer_StubbleBeard", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/StubbleBeard/DA_PurchasableOffer_StubbleBeard", "DA_PurchasableOffer_StubbleBeard", null, 2),
        new("DA_PurchasableOffer_ThickMustache", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/ThickMustache/DA_PurchasableOffer_ThickMustache", "DA_PurchasableOffer_ThickMustache", null, 2),
        new("DA_PurchasableOffer_TickHunter", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/TickHunter/DA_PurchasableOffer_TickHunter", "DA_PurchasableOffer_TickHunter", null, 2),
    ];

    public static IReadOnlyList<UiMetaDataBatch36UiOfferEntry> UiOfferEntries { get; } =
    [
        new("DA_UIMetadata_PurchasableOffer_StoreBundle_SluggerSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/SluggerSet/DA_UIMetadata_PurchasableOffer_StoreBundle_SluggerSet", "UIPurchasableOfferMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLEOFFER_BUNDLE_THESLUGGERSET", null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLEOFFER_BUNDLE_THESLUGGERSET_DESCRIPTION", null), "/Game/Pioneer/UI/Assets/Store/Bundles_Scrappy/T_UI_Store_Scrappy_Bundle_Slugger_1x1.T_UI_Store_Scrappy_Bundle_Slugger_1x1", "/Game/Pioneer/UI/Assets/Store/Bundles_Scrappy/T_UI_Store_Scrappy_Bundle_Slugger_1x1.T_UI_Store_Scrappy_Bundle_Slugger_1x1", null, null, "/Game/Pioneer/UI/Assets/Store/Thumbnails/T_UI_Store_Bundle_Slugger_1x1_Thumbnail.T_UI_Store_Bundle_Slugger_1x1_Thumbnail", null, 6),
        new("DA_UIMetadata_PurchasableOffer_StoreBundle_SolareSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/SolareSet/DA_UIMetadata_PurchasableOffer_StoreBundle_SolareSet", "UIPurchasableOfferMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLEOFFER_BUNDLE_SOLARE", null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLEOFFER_BUNDLE_SOLARE_DESCRIPTION", null), "/Game/Pioneer/UI/Assets/Store_2/Store_2_Thumbnails/T_UI_StoreTile_Solare_9_16_Thumbnail.T_UI_StoreTile_Solare_9_16_Thumbnail", null, "/Game/Pioneer/UI/Assets/Store_2/Bundles_Outfit/T_UI_StoreTile_Solare_9_16.T_UI_StoreTile_Solare_9_16", "/Game/Pioneer/UI/Assets/Store_2/Bundles_Outfit/16_9/T_UI_StoreTile_Solare_16_9.T_UI_StoreTile_Solare_16_9", "/Game/Pioneer/UI/Assets/Store_2/Store_2_Thumbnails/T_UI_StoreTile_Solare_9_16_Thumbnail.T_UI_StoreTile_Solare_9_16_Thumbnail", null, 6),
        new("DA_UIMetadata_PurchasableOffer_StoreBundle_SpeckledSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/SpeckledSet/DA_UIMetadata_PurchasableOffer_StoreBundle_SpeckledSet", "UIPurchasableOfferMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLEOFFER_BUNDLE_SPECKLED", null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLEOFFER_BUNDLE_SPECKLED_DESCRIPTION", null), "/Game/Pioneer/UI/Assets/Store/Bundles_Scrappy/T_UI_Store_Scrappy_Bundle_Speckled_1x1.T_UI_Store_Scrappy_Bundle_Speckled_1x1", "/Game/Pioneer/UI/Assets/Store/Bundles_Scrappy/T_UI_Store_Scrappy_Bundle_Speckled_1x1.T_UI_Store_Scrappy_Bundle_Speckled_1x1", null, null, "/Game/Pioneer/UI/Assets/Store/Thumbnails/T_UI_Store_Scrappy_Bundle_Speckled_1x1_Thumbnail.T_UI_Store_Scrappy_Bundle_Speckled_1x1_Thumbnail", null, 6),
        new("DA_UIMetadata_PurchasableOffer_StoreBundle_SpyglassSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/SpyglassSet/DA_UIMetadata_PurchasableOffer_StoreBundle_SpyglassSet", "UIPurchasableOfferMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLEOFFER_BUNDLE_SPYGLASSSET", null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLEOFFER_BUNDLE_SPYGLASSSET_DESCRIPTION", null), "/Game/Pioneer/UI/Assets/Store_2/Store_2_Thumbnails/T_UI_StoreTile_RaiderTool_SpyglassStaff_9_16_Thumbnail.T_UI_StoreTile_RaiderTool_SpyglassStaff_9_16_Thumbnail", null, "/Game/Pioneer/UI/Assets/Store_2/Bundles_RaiderTool/T_UI_StoreTile_RaiderTool_SpyglassStaff_9_16.T_UI_StoreTile_RaiderTool_SpyglassStaff_9_16", null, "/Game/Pioneer/UI/Assets/Store_2/Store_2_Thumbnails/T_UI_StoreTile_RaiderTool_SpyglassStaff_9_16_Thumbnail.T_UI_StoreTile_RaiderTool_SpyglassStaff_9_16_Thumbnail", null, 6),
        new("DA_UIMetadata_PurchasableOffer_StoreBundle_StaticSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/StaticSet/DA_UIMetadata_PurchasableOffer_StoreBundle_StaticSet", "UIPurchasableOfferMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLE_BUNDLE_THESHOCKWARDENSET", null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLE_BUNDLE_THESHOCKWARDENSET_DESC", null), "/Game/Pioneer/UI/Assets/Store_2/Store_2_Thumbnails/T_UI_StoreTile_Static_9_16__Thumbnail.T_UI_StoreTile_Static_9_16__Thumbnail", null, "/Game/Pioneer/UI/Assets/Store_2/Bundles_Outfit/T_UI_StoreTile_Static_9_16_.T_UI_StoreTile_Static_9_16_", "/Game/Pioneer/UI/Assets/Store_2/Bundles_Outfit/16_9/T_UI_StoreTile_Static_16_9.T_UI_StoreTile_Static_16_9", "/Game/Pioneer/UI/Assets/Store_2/Store_2_Thumbnails/T_UI_StoreTile_Static_9_16__Thumbnail.T_UI_StoreTile_Static_9_16__Thumbnail", null, 6),
        new("DA_UIMetadata_PurchasableOffer_StoreBundle_StencilSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/StencilSet/DA_UIMetadata_PurchasableOffer_StoreBundle_StencilSet", "UIPurchasableOfferMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLE_BUNDLE_THEOUTLAWSTENCILSET", null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLE_BUNDLE_THEOUTLAWSTENCILSET_DESC", null), "/Game/Pioneer/UI/Assets/Store_2/Store_2_Thumbnails/T_UI_StoreTile_WS_Outlaw_9_16_Thumbnail.T_UI_StoreTile_WS_Outlaw_9_16_Thumbnail", null, "/Game/Pioneer/UI/Assets/Store_2/Bundles_WeaponStencils/T_UI_StoreTile_WS_Outlaw_9_16.T_UI_StoreTile_WS_Outlaw_9_16", "/Game/Pioneer/UI/Assets/Store_2/Bundles_WeaponStencils/16_9/T_UI_StoreTile_WS_Outlaw_16_9.T_UI_StoreTile_WS_Outlaw_16_9", "/Game/Pioneer/UI/Assets/Store_2/Store_2_Thumbnails/T_UI_StoreTile_WS_Outlaw_9_16_Thumbnail.T_UI_StoreTile_WS_Outlaw_9_16_Thumbnail", null, 6),
        new("DA_UIMetadata_PurchasableOffer_StoreBundle_StubbleBeard", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/StubbleBeard/DA_UIMetadata_PurchasableOffer_StoreBundle_StubbleBeard", "UIPurchasableOfferMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_Character_FaceStyles.ST_Character_FaceStyles", "ID_FACESTYLE_STUBBLEBEARD", null), null, "/Game/Pioneer/UI/Assets/Store_2/Store_2_Thumbnails/T_UI_StoreTile_FacialHair_Stubblebeard_9_16_Thumbnail.T_UI_StoreTile_FacialHair_Stubblebeard_9_16_Thumbnail", null, "/Game/Pioneer/UI/Assets/Store_2/SingleItems/FacialHair/T_UI_StoreTile_FacialHair_Stubblebeard_9_16.T_UI_StoreTile_FacialHair_Stubblebeard_9_16", null, "/Game/Pioneer/UI/Assets/Store_2/Store_2_Thumbnails/T_UI_StoreTile_FacialHair_Stubblebeard_9_16_Thumbnail.T_UI_StoreTile_FacialHair_Stubblebeard_9_16_Thumbnail", null, 6),
        new("DA_UIMetadata_PurchasableOffer_StoreBundle_ThickMustache", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/ThickMustache/DA_UIMetadata_PurchasableOffer_StoreBundle_ThickMustache", "UIPurchasableOfferMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_Character_FaceStyles.ST_Character_FaceStyles", "ID_FACESTYLE_THICKMUSTACHE", null), null, "/Game/Pioneer/UI/Assets/Store_2/Store_2_Thumbnails/T_UI_StoreTile_FacialHair_ThickMustache_9_16_Thumbnail.T_UI_StoreTile_FacialHair_ThickMustache_9_16_Thumbnail", null, "/Game/Pioneer/UI/Assets/Store_2/SingleItems/FacialHair/T_UI_StoreTile_FacialHair_ThickMustache_9_16.T_UI_StoreTile_FacialHair_ThickMustache_9_16", null, "/Game/Pioneer/UI/Assets/Store_2/Store_2_Thumbnails/T_UI_StoreTile_FacialHair_ThickMustache_9_16_Thumbnail.T_UI_StoreTile_FacialHair_ThickMustache_9_16_Thumbnail", null, 6),
    ];

    public static IReadOnlyList<UiMetaDataBatch36UndecodedExportEntry> UndecodedExports { get; } =
    [
        new("DA_UIMetadata_PurchasableOffer_StoreBundle_SluggerSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/SluggerSet/DA_UIMetadata_PurchasableOffer_StoreBundle_SluggerSet", "DA_UIMetadata_PurchasableOffer_StoreBundle_SluggerSet", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetadata_PurchasableOffer_StoreBundle_SolareSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/SolareSet/DA_UIMetadata_PurchasableOffer_StoreBundle_SolareSet", "DA_UIMetadata_PurchasableOffer_StoreBundle_SolareSet", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetadata_PurchasableOffer_StoreBundle_SpeckledSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/SpeckledSet/DA_UIMetadata_PurchasableOffer_StoreBundle_SpeckledSet", "DA_UIMetadata_PurchasableOffer_StoreBundle_SpeckledSet", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetadata_PurchasableOffer_StoreBundle_SpyglassSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/SpyglassSet/DA_UIMetadata_PurchasableOffer_StoreBundle_SpyglassSet", "DA_UIMetadata_PurchasableOffer_StoreBundle_SpyglassSet", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetadata_PurchasableOffer_StoreBundle_StaticSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/StaticSet/DA_UIMetadata_PurchasableOffer_StoreBundle_StaticSet", "DA_UIMetadata_PurchasableOffer_StoreBundle_StaticSet", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetadata_PurchasableOffer_StoreBundle_StencilSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/StencilSet/DA_UIMetadata_PurchasableOffer_StoreBundle_StencilSet", "DA_UIMetadata_PurchasableOffer_StoreBundle_StencilSet", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetadata_PurchasableOffer_StoreBundle_StubbleBeard", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/StubbleBeard/DA_UIMetadata_PurchasableOffer_StoreBundle_StubbleBeard", "DA_UIMetadata_PurchasableOffer_StoreBundle_StubbleBeard", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetadata_PurchasableOffer_StoreBundle_ThickMustache", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/ThickMustache/DA_UIMetadata_PurchasableOffer_StoreBundle_ThickMustache", "DA_UIMetadata_PurchasableOffer_StoreBundle_ThickMustache", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
    ];
}
