namespace Ares.Structs.Game.Inventory;

/// <summary>
/// Extracted localization entry preserving empty source strings as <see langword="null"/>.
/// </summary>
public sealed record UiMetaDataBatch26LocalizationEntry(
    string? History,
    string? Namespace,
    string? Key,
    string? Source);

/// <summary>
/// Extracted <c>DA_Persistence_PurchasableOffer_*</c> export from <c>/Game/Pioneer/UI/MetaData/</c>.
/// </summary>
public sealed record UiMetaDataBatch26PersistenceEntry(
    string AssetName,
    string PackagePath,
    string ExportName,
    string? IdentifierTagName,
    int AssetId);

/// <summary>
/// Extracted <c>DA_PurchasableOffer_*</c> export from <c>/Game/Pioneer/UI/MetaData/</c>.
/// </summary>
public sealed record UiMetaDataBatch26OfferEntry(
    string AssetName,
    string PackagePath,
    string ExportName,
    string? PersistenceDataAsset,
    int DevelopmentAvailability);

/// <summary>
/// Extracted <c>UIPurchasableOfferMetaDataItem_*</c> export from <c>/Game/Pioneer/UI/MetaData/</c>.
/// </summary>
public sealed record UiMetaDataBatch26UiOfferEntry(
    string AssetName,
    string PackagePath,
    string ExportName,
    string? PersistenceDataAsset,
    UiMetaDataBatch26LocalizationEntry? OfferTitle,
    UiMetaDataBatch26LocalizationEntry? OfferDescription,
    string? OfferImagePath,
    string? OfferImage1x1Path,
    string? OfferImage9x16Path,
    string? OfferImage16x9Path,
    string? OfferImageThumbnailPath,
    int OfferType);

/// <summary>
/// Undecoded outer <c>UIMetaDataAsset</c> export preserved with <see langword="null"/> properties.
/// </summary>
public sealed record UiMetaDataBatch26UndecodedExportEntry(
    string AssetName,
    string PackagePath,
    string ExportName,
    int SerialSize,
    string SchemaStatus,
    string? Properties);

/// <summary>
/// Verified catalog for extracted batch 26 from <c>/Game/Pioneer/UI/MetaData/</c> (25 packages / 33 exports).
/// </summary>
public static class UiMetaDataBatch26Catalog
{
    public const int PackageCount = 25;
    public const int ExportCount = 33;
    public const int CompleteExportCount = 25;
    public const int UndecodedExportCount = 8;

    public static IReadOnlyList<UiMetaDataBatch26PersistenceEntry> PersistenceEntries { get; } =
    [
        new("DA_Persistence_PurchasableOffer_StoreBundle_BogWalkerSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/BogWalkerSet/DA_Persistence_PurchasableOffer_StoreBundle_BogWalkerSet", "DA_Persistence_PurchasableOffer_StoreBundle_BogWalkerSet", "Online.PurchasableOffer.StoreBundle.BogWalkerSet", -788591002),
        new("DA_Persistence_PurchasableOffer_StoreBundle_BogWalkerSetRebundle", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/BogWalkerSetRebundle/DA_Persistence_PurchasableOffer_StoreBundle_BogWalkerSetRebundle", "DA_Persistence_PurchasableOffer_StoreBundle_BogWalkerSetRebundle", "Online.PurchasableOffer.StoreBundle.BogWalkerSetRebundle", -1473447269),
        new("DA_Persistence_PurchasableOffer_StoreBundle_BonecrownSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/BonecrownSet/DA_Persistence_PurchasableOffer_StoreBundle_BonecrownSet", "DA_Persistence_PurchasableOffer_StoreBundle_BonecrownSet", "Online.PurchasableOffer.StoreBundle.BonecrownSet", -1838635998),
        new("DA_Persistence_PurchasableOffer_StoreBundle_BrigadeSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/BrigadeSet/DA_Persistence_PurchasableOffer_StoreBundle_BrigadeSet", "DA_Persistence_PurchasableOffer_StoreBundle_BrigadeSet", "Online.PurchasableOffer.StoreBundle.BrigadeSet", -1384876054),
        new("DA_Persistence_PurchasableOffer_StoreBundle_CarrionSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/CarrionSet/DA_Persistence_PurchasableOffer_StoreBundle_CarrionSet", "DA_Persistence_PurchasableOffer_StoreBundle_CarrionSet", "Online.PurchasableOffer.StoreBundle.CarrionSet", -322203209),
        new("DA_Persistence_PurchasableOffer_StoreBundle_CartographerSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/CartographerSet/DA_Persistence_PurchasableOffer_StoreBundle_CartographerSet", "DA_Persistence_PurchasableOffer_StoreBundle_CartographerSet", "Online.PurchasableOffer.StoreBundle.CartographerSet", 1627490994),
        new("DA_Persistence_PurchasableOffer_StoreBundle_CastAwaySet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/CastAwaySet/DA_Persistence_PurchasableOffer_StoreBundle_CastAwaySet", "DA_Persistence_PurchasableOffer_StoreBundle_CastAwaySet", "Online.PurchasableOffer.StoreBundle.CastAwaySet", -2038332178),
        new("DA_Persistence_PurchasableOffer_StoreBundle_CavalierSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/CavalierSet/DA_Persistence_PurchasableOffer_StoreBundle_CavalierSet", "DA_Persistence_PurchasableOffer_StoreBundle_CavalierSet", "Online.PurchasableOffer.StoreBundle.CavalierSet", -1795885753),
        new("DA_Persistence_PurchasableOffer_StoreBundle_CorsarioSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/CorsarioSet/DA_Persistence_PurchasableOffer_StoreBundle_CorsarioSet", "DA_Persistence_PurchasableOffer_StoreBundle_CorsarioSet", "Online.PurchasableOffer.StoreBundle.CorsarioSet", 123530003),
    ];

    public static IReadOnlyList<UiMetaDataBatch26OfferEntry> OfferEntries { get; } =
    [
        new("DA_PurchasableOffer_BogWalkerSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/BogWalkerSet/DA_PurchasableOffer_BogWalkerSet", "DA_PurchasableOffer_BogWalkerSet", null, 2),
        new("DA_PurchasableOffer_BogWalkerSetRebundle", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/BogWalkerSetRebundle/DA_PurchasableOffer_BogWalkerSetRebundle", "DA_PurchasableOffer_BogWalkerSetRebundle", null, 2),
        new("DA_PurchasableOffer_BonecrownSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/BonecrownSet/DA_PurchasableOffer_BonecrownSet", "DA_PurchasableOffer_BonecrownSet", null, 2),
        new("DA_PurchasableOffer_BrigadeSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/BrigadeSet/DA_PurchasableOffer_BrigadeSet", "DA_PurchasableOffer_BrigadeSet", null, 2),
        new("DA_PurchasableOffer_CarrionSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/CarrionSet/DA_PurchasableOffer_CarrionSet", "DA_PurchasableOffer_CarrionSet", null, 2),
        new("DA_PurchasableOffer_CartographerSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/CartographerSet/DA_PurchasableOffer_CartographerSet", "DA_PurchasableOffer_CartographerSet", null, 2),
        new("DA_PurchasableOffer_CastAwaySet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/CastAwaySet/DA_PurchasableOffer_CastAwaySet", "DA_PurchasableOffer_CastAwaySet", null, 2),
        new("DA_PurchasableOffer_CavalierSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/CavalierSet/DA_PurchasableOffer_CavalierSet", "DA_PurchasableOffer_CavalierSet", null, 2),
    ];

    public static IReadOnlyList<UiMetaDataBatch26UiOfferEntry> UiOfferEntries { get; } =
    [
        new("DA_UIMetadata_PurchasableOffer_StoreBundle_BogWalkerSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/BogWalkerSet/DA_UIMetadata_PurchasableOffer_StoreBundle_BogWalkerSet", "UIPurchasableOfferMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLEOFFER_STOREBUNDLE_BOGWALKERSET", null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLEOFFER_STOREBUNDLE_BOGWALKERSET_DESCRIPTION", null), "/Game/Pioneer/UI/Assets/Store_2/Store_2_Thumbnails/T_UI_StoreTile_Bogwalker_9_16_Thumbnail.T_UI_StoreTile_Bogwalker_9_16_Thumbnail", null, "/Game/Pioneer/UI/Assets/Store_2/Bundles_Outfit/T_UI_StoreTile_Bogwalker_9_16.T_UI_StoreTile_Bogwalker_9_16", null, "/Game/Pioneer/UI/Assets/Store_2/Store_2_Thumbnails/T_UI_StoreTile_Bogwalker_9_16_Thumbnail.T_UI_StoreTile_Bogwalker_9_16_Thumbnail", 6),
        new("DA_UIMetadata_PurchasableOffer_StoreBundle_BogWalkerSetRebundle", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/BogWalkerSetRebundle/DA_UIMetadata_PurchasableOffer_StoreBundle_BogWalkerSetRebundle", "UIPurchasableOfferMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLEOFFER_STOREBUNDLE_BOGWALKERSET", null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLEOFFER_STOREBUNDLE_BOGWALKERSET_DESCRIPTION", null), "/Game/Pioneer/UI/Assets/Store_2/Store_2_Thumbnails/T_UI_StoreTile_Bogwalker_Recolor_9_16_Thumbnail.T_UI_StoreTile_Bogwalker_Recolor_9_16_Thumbnail", null, "/Game/Pioneer/UI/Assets/Store_2/Bundles_Outfit/T_UI_StoreTile_Bogwalker_Recolor_9_16.T_UI_StoreTile_Bogwalker_Recolor_9_16", null, "/Game/Pioneer/UI/Assets/Store_2/Store_2_Thumbnails/T_UI_StoreTile_Bogwalker_Recolor_9_16_Thumbnail.T_UI_StoreTile_Bogwalker_Recolor_9_16_Thumbnail", 6),
        new("DA_UIMetadata_PurchasableOffer_StoreBundle_BonecrownSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/BonecrownSet/DA_UIMetadata_PurchasableOffer_StoreBundle_BonecrownSet", "UIPurchasableOfferMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLEOFFER_STOREBUNDLE_THEBONECROWNSET", null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLEOFFER_STOREBUNDLE_THEBONECROWNSET_DESCRIPTION", null), "/Game/Pioneer/UI/Assets/Store_2/Bundles_DLC/T_UI_StoreTile_BoneCrown_1x1_DLC.T_UI_StoreTile_BoneCrown_1x1_DLC", "/Game/Pioneer/UI/Assets/Store_2/Bundles_DLC/T_UI_StoreTile_BoneCrown_1x1_DLC.T_UI_StoreTile_BoneCrown_1x1_DLC", "/Game/Pioneer/UI/Assets/Store_2/Bundles_DLC/T_UI_StoreTile_BoneCrown_9_16_DLC.T_UI_StoreTile_BoneCrown_9_16_DLC", "/Game/Pioneer/UI/Assets/Store_2/Bundles_DLC/T_UI_StoreTile_BoneCrown_16_9_DLC.T_UI_StoreTile_BoneCrown_16_9_DLC", "/Game/Pioneer/UI/Assets/Store_2/Store_2_Thumbnails/T_UI_StoreTile_BoneCrown_9_16_DLC_Thumbnail.T_UI_StoreTile_BoneCrown_9_16_DLC_Thumbnail", 6),
        new("DA_UIMetadata_PurchasableOffer_StoreBundle_BrigadeSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/BrigadeSet/DA_UIMetadata_PurchasableOffer_StoreBundle_BrigadeSet", "UIPurchasableOfferMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLEOFFER_BUNDLE_BRIGADE", null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLEOFFER_BUNDLE_BRIGADE_DESCRIPTION", null), "/Game/Pioneer/UI/Assets/Store_2/Store_2_Thumbnails/T_UI_StoreTile_Brigade_9_16_Thumbnail.T_UI_StoreTile_Brigade_9_16_Thumbnail", null, "/Game/Pioneer/UI/Assets/Store_2/Bundles_Outfit/T_UI_StoreTile_Brigade_9_16.T_UI_StoreTile_Brigade_9_16", "/Game/Pioneer/UI/Assets/Store_2/Bundles_Outfit/16_9/T_UI_StoreTile_Brigade_16_9.T_UI_StoreTile_Brigade_16_9", "/Game/Pioneer/UI/Assets/Store_2/Store_2_Thumbnails/T_UI_StoreTile_Brigade_9_16_Thumbnail.T_UI_StoreTile_Brigade_9_16_Thumbnail", 6),
        new("DA_UIMetadata_PurchasableOffer_StoreBundle_CarrionSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/CarrionSet/DA_UIMetadata_PurchasableOffer_StoreBundle_CarrionSet", "UIPurchasableOfferMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLE_BUNDLE_THECARRIONSET", null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLE_BUNDLE_THECARRIONSET_DESC", null), "/Game/Pioneer/UI/Assets/Store_2/Store_2_Thumbnails/T_UI_StoreTile_Carrion_9_16_Thumbnail.T_UI_StoreTile_Carrion_9_16_Thumbnail", null, "/Game/Pioneer/UI/Assets/Store_2/Bundles_Outfit/T_UI_StoreTile_Carrion_9_16.T_UI_StoreTile_Carrion_9_16", "/Game/Pioneer/UI/Assets/Store_2/Bundles_Outfit/16_9/T_UI_StoreTile_Carrion_16_9.T_UI_StoreTile_Carrion_16_9", "/Game/Pioneer/UI/Assets/Store_2/Store_2_Thumbnails/T_UI_StoreTile_Carrion_9_16_Thumbnail.T_UI_StoreTile_Carrion_9_16_Thumbnail", 6),
        new("DA_UIMetadata_PurchasableOffer_StoreBundle_CartographerSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/CartographerSet/DA_UIMetadata_PurchasableOffer_StoreBundle_CartographerSet", "UIPurchasableOfferMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLEOFFER_BUNDLE_CARTOGRAPHER", null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLEOFFER_BUNDLE_CARTOGRAPHER_DESCRIPTION", null), "/Game/Pioneer/UI/Assets/Store/Bundles_Backpack/T_UI_Store_Backpack_Bundle_Cartographer_1x1.T_UI_Store_Backpack_Bundle_Cartographer_1x1", "/Game/Pioneer/UI/Assets/Store/Bundles_Backpack/T_UI_Store_Backpack_Bundle_Cartographer_1x1.T_UI_Store_Backpack_Bundle_Cartographer_1x1", null, null, "/Game/Pioneer/UI/Assets/Store/Thumbnails/T_UI_Store_Backpack_Bundle_Cartographer_1x1_Thumbnail.T_UI_Store_Backpack_Bundle_Cartographer_1x1_Thumbnail", 6),
        new("DA_UIMetadata_PurchasableOffer_StoreBundle_CastAwaySet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/CastAwaySet/DA_UIMetadata_PurchasableOffer_StoreBundle_CastAwaySet", "UIPurchasableOfferMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLEOFFER_BUNDLE_CASTAWAY", null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLEOFFER_BUNDLE_CASTAWAY_DESCRIPTION", null), "/Game/Pioneer/UI/Assets/Store_2/Store_2_Thumbnails/T_UI_StoreTile_Castaway_9-16_Thumbnail.T_UI_StoreTile_Castaway_9-16_Thumbnail", null, "/Game/Pioneer/UI/Assets/Store_2/Bundles_Outfit/T_UI_StoreTile_Castaway_9-16.T_UI_StoreTile_Castaway_9-16", null, "/Game/Pioneer/UI/Assets/Store_2/Store_2_Thumbnails/T_UI_StoreTile_Castaway_9-16_Thumbnail.T_UI_StoreTile_Castaway_9-16_Thumbnail", 6),
        new("DA_UIMetadata_PurchasableOffer_StoreBundle_CavalierSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/CavalierSet/DA_UIMetadata_PurchasableOffer_StoreBundle_CavalierSet", "UIPurchasableOfferMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLEOFFER_STOREBUNDLE_THECAVALIERSET", null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLEOFFER_STOREBUNDLE_THECAVALIERSET_DESCRIPTION", null), "/Game/Pioneer/UI/Assets/Store_2/Store_2_Thumbnails/T_UI_StoreTile_Cavalier_9_16_Thumbnail.T_UI_StoreTile_Cavalier_9_16_Thumbnail", null, "/Game/Pioneer/UI/Assets/Store_2/Bundles_Outfit/T_UI_StoreTile_Cavalier_9_16.T_UI_StoreTile_Cavalier_9_16", "/Game/Pioneer/UI/Assets/Store_2/Bundles_Outfit/16_9/T_UI_StoreTile_Cavalier_16_9.T_UI_StoreTile_Cavalier_16_9", "/Game/Pioneer/UI/Assets/Store_2/Store_2_Thumbnails/T_UI_StoreTile_Cavalier_9_16_Thumbnail.T_UI_StoreTile_Cavalier_9_16_Thumbnail", 6),
    ];

    public static IReadOnlyList<UiMetaDataBatch26UndecodedExportEntry> UndecodedExports { get; } =
    [
        new("DA_UIMetadata_PurchasableOffer_StoreBundle_BogWalkerSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/BogWalkerSet/DA_UIMetadata_PurchasableOffer_StoreBundle_BogWalkerSet", "DA_UIMetadata_PurchasableOffer_StoreBundle_BogWalkerSet", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetadata_PurchasableOffer_StoreBundle_BogWalkerSetRebundle", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/BogWalkerSetRebundle/DA_UIMetadata_PurchasableOffer_StoreBundle_BogWalkerSetRebundle", "DA_UIMetadata_PurchasableOffer_StoreBundle_BogWalkerSetRebundle", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetadata_PurchasableOffer_StoreBundle_BonecrownSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/BonecrownSet/DA_UIMetadata_PurchasableOffer_StoreBundle_BonecrownSet", "DA_UIMetadata_PurchasableOffer_StoreBundle_BonecrownSet", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetadata_PurchasableOffer_StoreBundle_BrigadeSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/BrigadeSet/DA_UIMetadata_PurchasableOffer_StoreBundle_BrigadeSet", "DA_UIMetadata_PurchasableOffer_StoreBundle_BrigadeSet", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetadata_PurchasableOffer_StoreBundle_CarrionSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/CarrionSet/DA_UIMetadata_PurchasableOffer_StoreBundle_CarrionSet", "DA_UIMetadata_PurchasableOffer_StoreBundle_CarrionSet", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetadata_PurchasableOffer_StoreBundle_CartographerSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/CartographerSet/DA_UIMetadata_PurchasableOffer_StoreBundle_CartographerSet", "DA_UIMetadata_PurchasableOffer_StoreBundle_CartographerSet", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetadata_PurchasableOffer_StoreBundle_CastAwaySet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/CastAwaySet/DA_UIMetadata_PurchasableOffer_StoreBundle_CastAwaySet", "DA_UIMetadata_PurchasableOffer_StoreBundle_CastAwaySet", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetadata_PurchasableOffer_StoreBundle_CavalierSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/CavalierSet/DA_UIMetadata_PurchasableOffer_StoreBundle_CavalierSet", "DA_UIMetadata_PurchasableOffer_StoreBundle_CavalierSet", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
    ];
}
