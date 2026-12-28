namespace Ares.Structs.Game.Inventory;

/// <summary>
/// Extracted localization entry preserving empty source strings as <see langword="null"/>.
/// </summary>
public sealed record UiMetaDataBatch31LocalizationEntry(
    string? History,
    string? Namespace,
    string? Key,
    string? Source);

/// <summary>
/// Extracted <c>DA_Persistence_PurchasableOffer_*</c> export from <c>/Game/Pioneer/UI/MetaData/</c>.
/// </summary>
public sealed record UiMetaDataBatch31PersistenceEntry(
    string AssetName,
    string PackagePath,
    string ExportName,
    string? IdentifierTagName,
    int AssetId);

/// <summary>
/// Extracted <c>DA_PurchasableOffer_*</c> export from <c>/Game/Pioneer/UI/MetaData/</c>.
/// </summary>
public sealed record UiMetaDataBatch31OfferEntry(
    string AssetName,
    string PackagePath,
    string ExportName,
    string? PersistenceDataAsset,
    int DevelopmentAvailability);

/// <summary>
/// Extracted <c>UIPurchasableOfferMetaDataItem_*</c> export from <c>/Game/Pioneer/UI/MetaData/</c>.
/// </summary>
public sealed record UiMetaDataBatch31UiOfferEntry(
    string AssetName,
    string PackagePath,
    string ExportName,
    string? PersistenceDataAsset,
    UiMetaDataBatch31LocalizationEntry? OfferTitle,
    UiMetaDataBatch31LocalizationEntry? OfferDescription,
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
public sealed record UiMetaDataBatch31UndecodedExportEntry(
    string AssetName,
    string PackagePath,
    string ExportName,
    int SerialSize,
    string SchemaStatus,
    string? Properties);

/// <summary>
/// Verified catalog for extracted batch 31 from <c>/Game/Pioneer/UI/MetaData/</c> (25 packages / 34 exports).
/// </summary>
public static class UiMetaDataBatch31Catalog
{
    public const int PackageCount = 25;
    public const int ExportCount = 34;
    public const int CompleteExportCount = 25;
    public const int UndecodedExportCount = 9;

    public static IReadOnlyList<UiMetaDataBatch31PersistenceEntry> PersistenceEntries { get; } =
    [
        new("DA_Persistence_PurchasableOffer_StoreBundle_MarcoSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/MarcoSet/DA_Persistence_PurchasableOffer_StoreBundle_MarcoSet", "DA_Persistence_PurchasableOffer_StoreBundle_MarcoSet", "Online.PurchasableOffer.StoreBundle.MarcoSet", -1107360398),
        new("DA_Persistence_PurchasableOffer_StoreBundle_MemorialistSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/MemorialistSet/DA_Persistence_PurchasableOffer_StoreBundle_MemorialistSet", "DA_Persistence_PurchasableOffer_StoreBundle_MemorialistSet", "Online.PurchasableOffer.StoreBundle.MemorialistSet", -1330939941),
        new("DA_Persistence_PurchasableOffer_StoreBundle_MirageSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/MirageSet/DA_Persistence_PurchasableOffer_StoreBundle_MirageSet", "DA_Persistence_PurchasableOffer_StoreBundle_MirageSet", "Online.PurchasableOffer.StoreBundle.MirageSet", 263134082),
        new("DA_Persistence_PurchasableOffer_StoreBundle_MisthornRecolor", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/MisthornRecolor/DA_Persistence_PurchasableOffer_StoreBundle_MisthornRecolor", "DA_Persistence_PurchasableOffer_StoreBundle_MisthornRecolor", "Online.PurchasableOffer.StoreBundle.MisthornRecolor", 549897103),
        new("DA_Persistence_PurchasableOffer_StoreBundle_MisthornSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/MisthornSet/DA_Persistence_PurchasableOffer_StoreBundle_MisthornSet", "DA_Persistence_PurchasableOffer_StoreBundle_MisthornSet", "Online.PurchasableOffer.StoreBundle.MisthornSet", -1922358442),
        new("DA_Persistence_PurchasableOffer_StoreBundle_MoonstoneRoosterSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/MoonstoneRoosterSet/DA_Persistence_PurchasableOffer_StoreBundle_MoonstoneRoosterSet", "DA_Persistence_PurchasableOffer_StoreBundle_MoonstoneRoosterSet", "Online.PurchasableOffer.StoreBundle.MoonstoneRoosterSet", -1158211442),
        new("DA_Persistence_PurchasableOffer_StoreBundle_MuttonChops", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/MuttonChops/DA_Persistence_PurchasableOffer_StoreBundle_MuttonChops", "DA_Persistence_PurchasableOffer_StoreBundle_MuttonChops", "Online.PurchasableOffer.StoreBundle.MuttonChops", 1697729514),
        new("DA_Persistence_PurchasableOffer_StoreBundle_NascostoRecolor", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/NascostoRecolor/DA_Persistence_PurchasableOffer_StoreBundle_NascostoRecolor", "DA_Persistence_PurchasableOffer_StoreBundle_NascostoRecolor", "Online.PurchasableOffer.StoreBundle.NascostoRecolor", 1740088467),
    ];

    public static IReadOnlyList<UiMetaDataBatch31OfferEntry> OfferEntries { get; } =
    [
        new("DA_PurchasableOffer_MarcoSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/MarcoSet/DA_PurchasableOffer_MarcoSet", "DA_PurchasableOffer_MarcoSet", null, 2),
        new("DA_PurchasableOffer_MemorialistSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/MemorialistSet/DA_PurchasableOffer_MemorialistSet", "DA_PurchasableOffer_MemorialistSet", null, 2),
        new("DA_PurchasableOffer_MirageSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/MirageSet/DA_PurchasableOffer_MirageSet", "DA_PurchasableOffer_MirageSet", null, 2),
        new("DA_PurchasableOffer_MisthornRecolor", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/MisthornRecolor/DA_PurchasableOffer_MisthornRecolor", "DA_PurchasableOffer_MisthornRecolor", null, 2),
        new("DA_PurchasableOffer_MisthornSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/MisthornSet/DA_PurchasableOffer_MisthornSet", "DA_PurchasableOffer_MisthornSet", null, 2),
        new("DA_PurchasableOffer_MoonstoneRoosterSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/MoonstoneRoosterSet/DA_PurchasableOffer_MoonstoneRoosterSet", "DA_PurchasableOffer_MoonstoneRoosterSet", null, 2),
        new("DA_PurchasableOffer_MuttonChops", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/MuttonChops/DA_PurchasableOffer_MuttonChops", "DA_PurchasableOffer_MuttonChops", null, 2),
        new("DA_PurchasableOffer_NascostoRecolor", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/NascostoRecolor/DA_PurchasableOffer_NascostoRecolor", "DA_PurchasableOffer_NascostoRecolor", null, 2),
    ];

    public static IReadOnlyList<UiMetaDataBatch31UiOfferEntry> UiOfferEntries { get; } =
    [
        new("DA_UIMetadata_PurchasableOffer_StoreBundle_MacrameSetRebundle", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/MacrameSetRebundle/DA_UIMetadata_PurchasableOffer_StoreBundle_MacrameSetRebundle", "UIPurchasableOfferMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLEOFFER_STOREBUNDLE_MACRAMESET", null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLEOFFER_STOREBUNDLE_MACRAMESET_DESCRIPTION", null), "/Game/Pioneer/UI/Assets/Store_2/Store_2_Thumbnails/T_UI_StoreTile_Macrame_Recolor_9_16_Thumbnail.T_UI_StoreTile_Macrame_Recolor_9_16_Thumbnail", null, "/Game/Pioneer/UI/Assets/Store_2/Bundles_Outfit/T_UI_StoreTile_Macrame_Recolor_9_16.T_UI_StoreTile_Macrame_Recolor_9_16", null, "/Game/Pioneer/UI/Assets/Store_2/Store_2_Thumbnails/T_UI_StoreTile_Macrame_Recolor_9_16_Thumbnail.T_UI_StoreTile_Macrame_Recolor_9_16_Thumbnail", null, 6),
        new("DA_UIMetadata_PurchasableOffer_StoreBundle_MarcoSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/MarcoSet/DA_UIMetadata_PurchasableOffer_StoreBundle_MarcoSet", "UIPurchasableOfferMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLEOFFER_STOREBUNDLE_MARCOSET", null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLEOFFER_STOREBUNDLE_MARCOSET_DESCRIPTION", null), "/Game/Pioneer/UI/Assets/Store_2/Store_2_Thumbnails/T_UI_StoreTile_Marco_9_16_Thumbnail.T_UI_StoreTile_Marco_9_16_Thumbnail", null, "/Game/Pioneer/UI/Assets/Store_2/Bundles_Outfit/T_UI_StoreTile_Marco_9_16.T_UI_StoreTile_Marco_9_16", null, "/Game/Pioneer/UI/Assets/Store_2/Store_2_Thumbnails/T_UI_StoreTile_Marco_9_16_Thumbnail.T_UI_StoreTile_Marco_9_16_Thumbnail", null, 6),
        new("DA_UIMetadata_PurchasableOffer_StoreBundle_MemorialistSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/MemorialistSet/DA_UIMetadata_PurchasableOffer_StoreBundle_MemorialistSet", "UIPurchasableOfferMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLEOFFER_STOREBUNDLE_THEMEMORIALISTSET", null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLEOFFER_STOREBUNDLE_THEMEMORIALISTSET_DESCRIPTION", null), "/Game/Pioneer/UI/Assets/Store/Bundles_Backpack/T_UI_Store_Backpack_Bundle_Memorial_1x1.T_UI_Store_Backpack_Bundle_Memorial_1x1", "/Game/Pioneer/UI/Assets/Store/Bundles_Backpack/T_UI_Store_Backpack_Bundle_Memorial_1x1.T_UI_Store_Backpack_Bundle_Memorial_1x1", null, null, "/Game/Pioneer/UI/Assets/Store/Thumbnails/T_UI_Store_Backpack_Bundle_Memorial_1x1_Thumbnail.T_UI_Store_Backpack_Bundle_Memorial_1x1_Thumbnail", null, 6),
        new("DA_UIMetadata_PurchasableOffer_StoreBundle_MirageSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/MirageSet/DA_UIMetadata_PurchasableOffer_StoreBundle_MirageSet", "UIPurchasableOfferMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLEOFFER_STOREBUNDLE_MIRAGESET", null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLEOFFER_STOREBUNDLE_MIRAGESET_DESCRIPTION", null), "/Game/Pioneer/UI/Assets/Store_2/Store_2_Thumbnails/T_UI_StoreTile_Mirage_9_16_Thumbnail.T_UI_StoreTile_Mirage_9_16_Thumbnail", null, "/Game/Pioneer/UI/Assets/Store_2/Bundles_Outfit/T_UI_StoreTile_Mirage_9_16.T_UI_StoreTile_Mirage_9_16", null, "/Game/Pioneer/UI/Assets/Store_2/Store_2_Thumbnails/T_UI_StoreTile_Mirage_9_16_Thumbnail.T_UI_StoreTile_Mirage_9_16_Thumbnail", null, 6),
        new("DA_UIMetadata_PurchasableOffer_StoreBundle_MisthornRecolor", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/MisthornRecolor/DA_UIMetadata_PurchasableOffer_StoreBundle_MisthornRecolor", "UIPurchasableOfferMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLEOFFER_STOREBUNDLE_THEMISTHORNSET", null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLEOFFER_STOREBUNDLE_THEMISTHORNSET_DESCRIPTION", null), "/Game/Pioneer/UI/Assets/Store_2/Bundles_Outfit/T_UI_StoreTile_MistHorn_Recolor_9_16.T_UI_StoreTile_MistHorn_Recolor_9_16", null, "/Game/Pioneer/UI/Assets/Store_2/Bundles_Outfit/T_UI_StoreTile_MistHorn_Recolor_9_16.T_UI_StoreTile_MistHorn_Recolor_9_16", "/Game/Pioneer/UI/Assets/Store_2/Bundles_Outfit/16_9/T_UI_StoreTile_MistHorn_Recolor_16_9.T_UI_StoreTile_MistHorn_Recolor_16_9", "/Game/Pioneer/UI/Assets/Store_2/Store_2_Thumbnails/T_UI_StoreTile_MistHorn_Recolor_9_16_Thumbnail.T_UI_StoreTile_MistHorn_Recolor_9_16_Thumbnail", null, 6),
        new("DA_UIMetadata_PurchasableOffer_StoreBundle_MisthornSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/MisthornSet/DA_UIMetadata_PurchasableOffer_StoreBundle_MisthornSet", "UIPurchasableOfferMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLEOFFER_STOREBUNDLE_THEMISTHORNSET", null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLEOFFER_STOREBUNDLE_THEMISTHORNSET_DESCRIPTION", null), "/Game/Pioneer/UI/Assets/Store_2/Store_2_Thumbnails/T_UI_StoreTile_Misthorn_9_16_Thumbnail.T_UI_StoreTile_Misthorn_9_16_Thumbnail", null, "/Game/Pioneer/UI/Assets/Store_2/Bundles_Outfit/T_UI_StoreTile_Misthorn_9_16.T_UI_StoreTile_Misthorn_9_16", null, "/Game/Pioneer/UI/Assets/Store_2/Store_2_Thumbnails/T_UI_StoreTile_Misthorn_9_16_Thumbnail.T_UI_StoreTile_Misthorn_9_16_Thumbnail", null, 6),
        new("DA_UIMetadata_PurchasableOffer_StoreBundle_MoonstoneRoosterSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/MoonstoneRoosterSet/DA_UIMetadata_PurchasableOffer_StoreBundle_MoonstoneRoosterSet", "UIPurchasableOfferMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLEOFFER_STOREBUNDLE_THEMOONSTONEROOSTERSET", null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLEOFFER_STOREBUNDLE_THEMOONSTONEROOSTERSET_DESCRIPTION", null), "/Game/Pioneer/UI/Assets/Store/Bundles_Scrappy/T_UI_Store_Scrappy_Bundle_MoonstoneRooster_1x1.T_UI_Store_Scrappy_Bundle_MoonstoneRooster_1x1", "/Game/Pioneer/UI/Assets/Store/Bundles_Scrappy/T_UI_Store_Scrappy_Bundle_MoonstoneRooster_1x1.T_UI_Store_Scrappy_Bundle_MoonstoneRooster_1x1", null, null, "/Game/Pioneer/UI/Assets/Store/Thumbnails/T_UI_Store_Scrappy_Bundle_MoonstoneRooster_1x1_Thumbnail.T_UI_Store_Scrappy_Bundle_MoonstoneRooster_1x1_Thumbnail", null, 6),
        new("DA_UIMetadata_PurchasableOffer_StoreBundle_MuttonChops", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/MuttonChops/DA_UIMetadata_PurchasableOffer_StoreBundle_MuttonChops", "UIPurchasableOfferMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_Character_FaceStyles.ST_Character_FaceStyles", "ID_FACESTYLE_MUTTONCHOPS", null), null, "/Game/Pioneer/UI/Assets/Store_2/Store_2_Thumbnails/T_UI_StoreTile_FacialHair_MuttonChops_9_16_Thumbnail.T_UI_StoreTile_FacialHair_MuttonChops_9_16_Thumbnail", null, "/Game/Pioneer/UI/Assets/Store_2/SingleItems/FacialHair/T_UI_StoreTile_FacialHair_MuttonChops_9_16.T_UI_StoreTile_FacialHair_MuttonChops_9_16", null, "/Game/Pioneer/UI/Assets/Store_2/Store_2_Thumbnails/T_UI_StoreTile_FacialHair_MuttonChops_9_16_Thumbnail.T_UI_StoreTile_FacialHair_MuttonChops_9_16_Thumbnail", null, 6),
        new("DA_UIMetadata_PurchasableOffer_StoreBundle_NascostoRecolor", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/NascostoRecolor/DA_UIMetadata_PurchasableOffer_StoreBundle_NascostoRecolor", "UIPurchasableOfferMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLEOFFER_BUNDLE_NASCOSTO", null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLEOFFER_BUNDLE_NASCOSTO_DESCRIPTION", null), "/Game/Pioneer/UI/Assets/Store_2/Store_2_Thumbnails/T_UI_StoreTile_Nascosto_Recolor_9_16_Thumbnail.T_UI_StoreTile_Nascosto_Recolor_9_16_Thumbnail", null, "/Game/Pioneer/UI/Assets/Store_2/Bundles_Outfit/T_UI_StoreTile_Nascosto_Recolor_9_16.T_UI_StoreTile_Nascosto_Recolor_9_16", "/Game/Pioneer/UI/Assets/Store_2/Bundles_Outfit/16_9/T_UI_StoreTile_Nascosto_Recolor_16_9.T_UI_StoreTile_Nascosto_Recolor_16_9", "/Game/Pioneer/UI/Assets/Store_2/Store_2_Thumbnails/T_UI_StoreTile_Nascosto_Recolor_9_16_Thumbnail.T_UI_StoreTile_Nascosto_Recolor_9_16_Thumbnail", null, 6),
    ];

    public static IReadOnlyList<UiMetaDataBatch31UndecodedExportEntry> UndecodedExports { get; } =
    [
        new("DA_UIMetadata_PurchasableOffer_StoreBundle_MacrameSetRebundle", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/MacrameSetRebundle/DA_UIMetadata_PurchasableOffer_StoreBundle_MacrameSetRebundle", "DA_UIMetadata_PurchasableOffer_StoreBundle_MacrameSetRebundle", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetadata_PurchasableOffer_StoreBundle_MarcoSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/MarcoSet/DA_UIMetadata_PurchasableOffer_StoreBundle_MarcoSet", "DA_UIMetadata_PurchasableOffer_StoreBundle_MarcoSet", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetadata_PurchasableOffer_StoreBundle_MemorialistSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/MemorialistSet/DA_UIMetadata_PurchasableOffer_StoreBundle_MemorialistSet", "DA_UIMetadata_PurchasableOffer_StoreBundle_MemorialistSet", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetadata_PurchasableOffer_StoreBundle_MirageSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/MirageSet/DA_UIMetadata_PurchasableOffer_StoreBundle_MirageSet", "DA_UIMetadata_PurchasableOffer_StoreBundle_MirageSet", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetadata_PurchasableOffer_StoreBundle_MisthornRecolor", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/MisthornRecolor/DA_UIMetadata_PurchasableOffer_StoreBundle_MisthornRecolor", "DA_UIMetadata_PurchasableOffer_StoreBundle_MisthornRecolor", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetadata_PurchasableOffer_StoreBundle_MisthornSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/MisthornSet/DA_UIMetadata_PurchasableOffer_StoreBundle_MisthornSet", "DA_UIMetadata_PurchasableOffer_StoreBundle_MisthornSet", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetadata_PurchasableOffer_StoreBundle_MoonstoneRoosterSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/MoonstoneRoosterSet/DA_UIMetadata_PurchasableOffer_StoreBundle_MoonstoneRoosterSet", "DA_UIMetadata_PurchasableOffer_StoreBundle_MoonstoneRoosterSet", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetadata_PurchasableOffer_StoreBundle_MuttonChops", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/MuttonChops/DA_UIMetadata_PurchasableOffer_StoreBundle_MuttonChops", "DA_UIMetadata_PurchasableOffer_StoreBundle_MuttonChops", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetadata_PurchasableOffer_StoreBundle_NascostoRecolor", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/NascostoRecolor/DA_UIMetadata_PurchasableOffer_StoreBundle_NascostoRecolor", "DA_UIMetadata_PurchasableOffer_StoreBundle_NascostoRecolor", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
    ];
}
