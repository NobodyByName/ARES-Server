namespace Ares.Structs.Game.Inventory;

/// <summary>
/// Extracted localization entry preserving empty source strings as <see langword="null"/>.
/// </summary>
public sealed record UiMetaDataBatch32LocalizationEntry(
    string? History,
    string? Namespace,
    string? Key,
    string? Source);

/// <summary>
/// Extracted <c>DA_Persistence_PurchasableOffer_*</c> export from <c>/Game/Pioneer/UI/MetaData/</c>.
/// </summary>
public sealed record UiMetaDataBatch32PersistenceEntry(
    string AssetName,
    string PackagePath,
    string ExportName,
    string? IdentifierTagName,
    int AssetId);

/// <summary>
/// Extracted <c>DA_PurchasableOffer_*</c> export from <c>/Game/Pioneer/UI/MetaData/</c>.
/// </summary>
public sealed record UiMetaDataBatch32OfferEntry(
    string AssetName,
    string PackagePath,
    string ExportName,
    string? PersistenceDataAsset,
    int DevelopmentAvailability);

/// <summary>
/// Extracted <c>UIPurchasableOfferMetaDataItem_*</c> export from <c>/Game/Pioneer/UI/MetaData/</c>.
/// </summary>
public sealed record UiMetaDataBatch32UiOfferEntry(
    string AssetName,
    string PackagePath,
    string ExportName,
    string? PersistenceDataAsset,
    UiMetaDataBatch32LocalizationEntry? OfferTitle,
    UiMetaDataBatch32LocalizationEntry? OfferDescription,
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
public sealed record UiMetaDataBatch32UndecodedExportEntry(
    string AssetName,
    string PackagePath,
    string ExportName,
    int SerialSize,
    string SchemaStatus,
    string? Properties);

/// <summary>
/// Verified catalog for extracted batch 32 from <c>/Game/Pioneer/UI/MetaData/</c> (25 packages / 33 exports).
/// </summary>
public static class UiMetaDataBatch32Catalog
{
    public const int PackageCount = 25;
    public const int ExportCount = 33;
    public const int CompleteExportCount = 25;
    public const int UndecodedExportCount = 8;

    public static IReadOnlyList<UiMetaDataBatch32PersistenceEntry> PersistenceEntries { get; } =
    [
        new("DA_Persistence_PurchasableOffer_StoreBundle_NascostoSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/NascostoSet/DA_Persistence_PurchasableOffer_StoreBundle_NascostoSet", "DA_Persistence_PurchasableOffer_StoreBundle_NascostoSet", "Online.PurchasableOffer.StoreBundle.NascostoSet", 543001337),
        new("DA_Persistence_PurchasableOffer_StoreBundle_NoxiousSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/NoxiousSet/DA_Persistence_PurchasableOffer_StoreBundle_NoxiousSet", "DA_Persistence_PurchasableOffer_StoreBundle_NoxiousSet", "Online.PurchasableOffer.StoreBundle.NoxiousSet", -815576913),
        new("DA_Persistence_PurchasableOffer_StoreBundle_OmbraSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/OmbraSet/DA_Persistence_PurchasableOffer_StoreBundle_OmbraSet", "DA_Persistence_PurchasableOffer_StoreBundle_OmbraSet", "Online.PurchasableOffer.StoreBundle.OmbraSet", 1577771362),
        new("DA_Persistence_PurchasableOffer_StoreBundle_PassengerSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/PassengerSet/DA_Persistence_PurchasableOffer_StoreBundle_PassengerSet", "DA_Persistence_PurchasableOffer_StoreBundle_PassengerSet", "Online.PurchasableOffer.StoreBundle.PassengerSet", -1517220943),
        new("DA_Persistence_PurchasableOffer_StoreBundle_Pauldroid", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/Pauldroid/DA_Persistence_PurchasableOffer_StoreBundle_Pauldroid", "DA_Persistence_PurchasableOffer_StoreBundle_Pauldroid", "Online.PurchasableOffer.StoreBundle.TorpedoSet", -1364499184),
        new("DA_Persistence_PurchasableOffer_StoreBundle_PauldroidRecolor", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/PauldroidRecolor/DA_Persistence_PurchasableOffer_StoreBundle_PauldroidRecolor", "DA_Persistence_PurchasableOffer_StoreBundle_PauldroidRecolor", "Online.PurchasableOffer.StoreBundle.PauldroidRecolor", 1853108009),
        new("DA_Persistence_PurchasableOffer_StoreBundle_PremiumFrozenTrailPass", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/PremiumFrozenTrailPass/DA_Persistence_PurchasableOffer_StoreBundle_PremiumFrozenTrailPass", "DA_Persistence_PurchasableOffer_StoreBundle_PremiumFrozenTrailPass", "Online.PurchasableOffer.StoreBundle.PremiumFrozenTrailPass", 606936214),
        new("DA_Persistence_PurchasableOffer_StoreBundle_RachettaRecolorSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/RachettaRecolorSet/DA_Persistence_PurchasableOffer_StoreBundle_RachettaRecolorSet", "DA_Persistence_PurchasableOffer_StoreBundle_RachettaRecolorSet", "Online.PurchasableOffer.StoreBundle.RachettaRecolorSet", 952059579),
        new("DA_Persistence_PurchasableOffer_StoreBundle_RachettaSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/RachettaSet/DA_Persistence_PurchasableOffer_StoreBundle_RachettaSet", "DA_Persistence_PurchasableOffer_StoreBundle_RachettaSet", "Online.PurchasableOffer.StoreBundle.RachettaSet", 1541743257),
    ];

    public static IReadOnlyList<UiMetaDataBatch32OfferEntry> OfferEntries { get; } =
    [
        new("DA_PurchasableOffer_NascostoSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/NascostoSet/DA_PurchasableOffer_NascostoSet", "DA_PurchasableOffer_NascostoSet", null, 2),
        new("DA_PurchasableOffer_NoxiousSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/NoxiousSet/DA_PurchasableOffer_NoxiousSet", "DA_PurchasableOffer_NoxiousSet", null, 2),
        new("DA_PurchasableOffer_OmbraSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/OmbraSet/DA_PurchasableOffer_OmbraSet", "DA_PurchasableOffer_OmbraSet", null, 2),
        new("DA_PurchasableOffer_PassengerSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/PassengerSet/DA_PurchasableOffer_PassengerSet", "DA_PurchasableOffer_PassengerSet", null, 2),
        new("DA_PurchasableOffer_Pauldroid", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/Pauldroid/DA_PurchasableOffer_Pauldroid", "DA_PurchasableOffer_Pauldroid", null, 2),
        new("DA_PurchasableOffer_PauldroidRecolor", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/PauldroidRecolor/DA_PurchasableOffer_PauldroidRecolor", "DA_PurchasableOffer_PauldroidRecolor", null, 2),
        new("DA_PurchasableOffer_PremiumFrozenTrailPass", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/PremiumFrozenTrailPass/DA_PurchasableOffer_PremiumFrozenTrailPass", "DA_PurchasableOffer_PremiumFrozenTrailPass", null, 2),
        new("DA_PurchasableOffer_RachettaRecolorSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/RachettaRecolorSet/DA_PurchasableOffer_RachettaRecolorSet", "DA_PurchasableOffer_RachettaRecolorSet", null, 2),
    ];

    public static IReadOnlyList<UiMetaDataBatch32UiOfferEntry> UiOfferEntries { get; } =
    [
        new("DA_UIMetadata_PurchasableOffer_StoreBundle_NascostoSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/NascostoSet/DA_UIMetadata_PurchasableOffer_StoreBundle_NascostoSet", "UIPurchasableOfferMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLEOFFER_BUNDLE_NASCOSTO", null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLEOFFER_BUNDLE_NASCOSTO_DESCRIPTION", null), "/Game/Pioneer/UI/Assets/Store_2/Store_2_Thumbnails/T_UI_StoreTile_Nascosto_9_16_Thumbnail.T_UI_StoreTile_Nascosto_9_16_Thumbnail", null, "/Game/Pioneer/UI/Assets/Store_2/Bundles_Outfit/T_UI_StoreTile_Nascosto_9_16.T_UI_StoreTile_Nascosto_9_16", null, "/Game/Pioneer/UI/Assets/Store_2/Store_2_Thumbnails/T_UI_StoreTile_Nascosto_9_16_Thumbnail.T_UI_StoreTile_Nascosto_9_16_Thumbnail", null, 6),
        new("DA_UIMetadata_PurchasableOffer_StoreBundle_NoxiousSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/NoxiousSet/DA_UIMetadata_PurchasableOffer_StoreBundle_NoxiousSet", "UIPurchasableOfferMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLE_BUNDLE_THENOXIOUSSET", null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLE_BUNDLE_THENOXIOUSSET_DESC", null), "/Game/Pioneer/UI/Assets/Store_2/Store_2_Thumbnails/T_UI_StoreTile_Noxious_9_16_Thumbnail.T_UI_StoreTile_Noxious_9_16_Thumbnail", null, "/Game/Pioneer/UI/Assets/Store_2/Bundles_Outfit/T_UI_StoreTile_Noxious_9_16.T_UI_StoreTile_Noxious_9_16", "/Game/Pioneer/UI/Assets/Store_2/Bundles_Outfit/16_9/T_UI_StoreTile_Noxious_16_9.T_UI_StoreTile_Noxious_16_9", "/Game/Pioneer/UI/Assets/Store_2/Store_2_Thumbnails/T_UI_StoreTile_Noxious_9_16_Thumbnail.T_UI_StoreTile_Noxious_9_16_Thumbnail", null, 6),
        new("DA_UIMetadata_PurchasableOffer_StoreBundle_OmbraSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/OmbraSet/DA_UIMetadata_PurchasableOffer_StoreBundle_OmbraSet", "UIPurchasableOfferMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLEOFFER_STOREBUNDLE_OMBRASET", null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLEOFFER_STOREBUNDLE_OMBRASET_DESCRIPTION", null), "/Game/Pioneer/UI/Assets/Store_2/Store_2_Thumbnails/T_UI_StoreTile_Ombra_9_16_Thumbnail.T_UI_StoreTile_Ombra_9_16_Thumbnail", null, "/Game/Pioneer/UI/Assets/Store_2/Bundles_Outfit/T_UI_StoreTile_Ombra_9_16.T_UI_StoreTile_Ombra_9_16", null, "/Game/Pioneer/UI/Assets/Store_2/Store_2_Thumbnails/T_UI_StoreTile_Ombra_9_16_Thumbnail.T_UI_StoreTile_Ombra_9_16_Thumbnail", null, 6),
        new("DA_UIMetadata_PurchasableOffer_StoreBundle_PassengerSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/PassengerSet/DA_UIMetadata_PurchasableOffer_StoreBundle_PassengerSet", "UIPurchasableOfferMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLEOFFER_STOREBUNDLE_THEPASSENGERSET", null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLEOFFER_STOREBUNDLE_THEPASSENGERSET_DESCRIPTION", null), "/Game/Pioneer/UI/Assets/Store/Bundles_Backpack/T_UI_Store_BackpackBundle_Passenger_1x1.T_UI_Store_BackpackBundle_Passenger_1x1", "/Game/Pioneer/UI/Assets/Store/Bundles_Backpack/T_UI_Store_BackpackBundle_Passenger_1x1.T_UI_Store_BackpackBundle_Passenger_1x1", null, null, "/Game/Pioneer/UI/Assets/Store/Thumbnails/T_UI_Store_BackpackBundle_Passenger_1x1_Thumbnail.T_UI_Store_BackpackBundle_Passenger_1x1_Thumbnail", null, 6),
        new("DA_UIMetadata_PurchasableOffer_StoreBundle_Pauldroid", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/Pauldroid/DA_UIMetadata_PurchasableOffer_StoreBundle_Pauldroid", "UIPurchasableOfferMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLEOFFER_STOREBUNDLE_ANDROIDSET", null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLEOFFER_STOREBUNDLE_ANDROIDSET_DESCRIPTION", null), "/Game/Pioneer/UI/Assets/Store_2/Store_2_Thumbnails/T_UI_StoreTile_Torpedo_9_16_Thumbnail.T_UI_StoreTile_Torpedo_9_16_Thumbnail", null, "/Game/Pioneer/UI/Assets/Store_2/Bundles_Outfit/T_UI_StoreTile_Torpedo_9_16.T_UI_StoreTile_Torpedo_9_16", null, "/Game/Pioneer/UI/Assets/Store_2/Store_2_Thumbnails/T_UI_StoreTile_Torpedo_9_16_Thumbnail.T_UI_StoreTile_Torpedo_9_16_Thumbnail", null, 6),
        new("DA_UIMetadata_PurchasableOffer_StoreBundle_PauldroidRecolor", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/PauldroidRecolor/DA_UIMetadata_PurchasableOffer_StoreBundle_PauldroidRecolor", "UIPurchasableOfferMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLEOFFER_STOREBUNDLE_ANDROIDSET", null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLEOFFER_STOREBUNDLE_ANDROIDSET_DESCRIPTION", null), "/Game/Pioneer/UI/Assets/Store_2/Store_2_Thumbnails/T_UI_StoreTile_Torpedo_Recolor_9_16_Thumbnail.T_UI_StoreTile_Torpedo_Recolor_9_16_Thumbnail", null, "/Game/Pioneer/UI/Assets/Store_2/Bundles_Outfit/T_UI_StoreTile_Torpedo_Recolor_9_16.T_UI_StoreTile_Torpedo_Recolor_9_16", null, "/Game/Pioneer/UI/Assets/Store_2/Store_2_Thumbnails/T_UI_StoreTile_Torpedo_Recolor_9_16_Thumbnail.T_UI_StoreTile_Torpedo_Recolor_9_16_Thumbnail", null, 6),
        new("DA_UIMetadata_PurchasableOffer_StoreBundle_PremiumFrozenTrailPass", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/PremiumFrozenTrailPass/DA_UIMetadata_PurchasableOffer_StoreBundle_PremiumFrozenTrailPass", "UIPurchasableOfferMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_BattlePass.ST_BattlePass", "ID_BATTLEPASS_COMPLETE_HEADING_FROZEN_TRAIL_PREMIUM", null), null, "/Game/Pioneer/UI/Assets/Images/Battlepass/RewardPass/2_00/RP_Tiles/T_UI_RP_Tile_1x1_FrozenTrail_Premium_1024x1024.T_UI_RP_Tile_1x1_FrozenTrail_Premium_1024x1024", null, null, null, "/Game/Pioneer/UI/Assets/Images/Battlepass/RewardPass/2_00/RP_Tiles/T_UI_RP_Tile_1x1_FrozenTrail_Premium_1024x1024.T_UI_RP_Tile_1x1_FrozenTrail_Premium_1024x1024", "/Game/Pioneer/UI/Assets/Images/Battlepass/RewardPass/2_00/T_UI_Store_RP_ComparisonBG_16-9_3840x2160_FrozenTrail_LeftElement.T_UI_Store_RP_ComparisonBG_16-9_3840x2160_FrozenTrail_LeftElement", 6),
        new("DA_UIMetadata_PurchasableOffer_StoreBundle_RachettaRecolorSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/RachettaRecolorSet/DA_UIMetadata_PurchasableOffer_StoreBundle_RachettaRecolorSet", "UIPurchasableOfferMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLEOFFER_BUNDLE_RACHETTA", null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLEOFFER_BUNDLE_RACHETTA_DESCRIPTION", null), "/Game/Pioneer/UI/Assets/Store_2/Store_2_Thumbnails/T_UI_StoreTile_Rachetta_Recolor_9_16_Thumbnail.T_UI_StoreTile_Rachetta_Recolor_9_16_Thumbnail", null, "/Game/Pioneer/UI/Assets/Store_2/Bundles_Outfit/T_UI_StoreTile_Rachetta_Recolor_9_16.T_UI_StoreTile_Rachetta_Recolor_9_16", "/Game/Pioneer/UI/Assets/Store_2/Bundles_Outfit/16_9/T_UI_StoreTile_Rachetta_Recolor_16_9.T_UI_StoreTile_Rachetta_Recolor_16_9", "/Game/Pioneer/UI/Assets/Store_2/Store_2_Thumbnails/T_UI_StoreTile_Rachetta_Recolor_9_16_Thumbnail.T_UI_StoreTile_Rachetta_Recolor_9_16_Thumbnail", null, 6),
    ];

    public static IReadOnlyList<UiMetaDataBatch32UndecodedExportEntry> UndecodedExports { get; } =
    [
        new("DA_UIMetadata_PurchasableOffer_StoreBundle_NascostoSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/NascostoSet/DA_UIMetadata_PurchasableOffer_StoreBundle_NascostoSet", "DA_UIMetadata_PurchasableOffer_StoreBundle_NascostoSet", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetadata_PurchasableOffer_StoreBundle_NoxiousSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/NoxiousSet/DA_UIMetadata_PurchasableOffer_StoreBundle_NoxiousSet", "DA_UIMetadata_PurchasableOffer_StoreBundle_NoxiousSet", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetadata_PurchasableOffer_StoreBundle_OmbraSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/OmbraSet/DA_UIMetadata_PurchasableOffer_StoreBundle_OmbraSet", "DA_UIMetadata_PurchasableOffer_StoreBundle_OmbraSet", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetadata_PurchasableOffer_StoreBundle_PassengerSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/PassengerSet/DA_UIMetadata_PurchasableOffer_StoreBundle_PassengerSet", "DA_UIMetadata_PurchasableOffer_StoreBundle_PassengerSet", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetadata_PurchasableOffer_StoreBundle_Pauldroid", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/Pauldroid/DA_UIMetadata_PurchasableOffer_StoreBundle_Pauldroid", "DA_UIMetadata_PurchasableOffer_StoreBundle_Pauldroid", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetadata_PurchasableOffer_StoreBundle_PauldroidRecolor", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/PauldroidRecolor/DA_UIMetadata_PurchasableOffer_StoreBundle_PauldroidRecolor", "DA_UIMetadata_PurchasableOffer_StoreBundle_PauldroidRecolor", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetadata_PurchasableOffer_StoreBundle_PremiumFrozenTrailPass", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/PremiumFrozenTrailPass/DA_UIMetadata_PurchasableOffer_StoreBundle_PremiumFrozenTrailPass", "DA_UIMetadata_PurchasableOffer_StoreBundle_PremiumFrozenTrailPass", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetadata_PurchasableOffer_StoreBundle_RachettaRecolorSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/RachettaRecolorSet/DA_UIMetadata_PurchasableOffer_StoreBundle_RachettaRecolorSet", "DA_UIMetadata_PurchasableOffer_StoreBundle_RachettaRecolorSet", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
    ];
}
