namespace Ares.Structs.Game.Inventory;

/// <summary>
/// Extracted localization entry preserving empty source strings as <see langword="null"/>.
/// </summary>
public sealed record UiMetaDataBatch28LocalizationEntry(
    string? History,
    string? Namespace,
    string? Key,
    string? Source);

/// <summary>
/// Extracted <c>DA_Persistence_PurchasableOffer_*</c> export from <c>/Game/Pioneer/UI/MetaData/</c>.
/// </summary>
public sealed record UiMetaDataBatch28PersistenceEntry(
    string AssetName,
    string PackagePath,
    string ExportName,
    string? IdentifierTagName,
    int AssetId);

/// <summary>
/// Extracted <c>DA_PurchasableOffer_*</c> export from <c>/Game/Pioneer/UI/MetaData/</c>.
/// </summary>
public sealed record UiMetaDataBatch28OfferEntry(
    string AssetName,
    string PackagePath,
    string ExportName,
    string? PersistenceDataAsset,
    int DevelopmentAvailability);

/// <summary>
/// Extracted <c>UIPurchasableOfferMetaDataItem_*</c> export from <c>/Game/Pioneer/UI/MetaData/</c>.
/// </summary>
public sealed record UiMetaDataBatch28UiOfferEntry(
    string AssetName,
    string PackagePath,
    string ExportName,
    string? PersistenceDataAsset,
    UiMetaDataBatch28LocalizationEntry? OfferTitle,
    UiMetaDataBatch28LocalizationEntry? OfferDescription,
    string? OfferImagePath,
    string? OfferImage1x1Path,
    string? OfferImage9x16Path,
    string? OfferImage16x9Path,
    string? OfferImageThumbnailPath,
    int OfferType);

/// <summary>
/// Undecoded outer <c>UIMetaDataAsset</c> export preserved with <see langword="null"/> properties.
/// </summary>
public sealed record UiMetaDataBatch28UndecodedExportEntry(
    string AssetName,
    string PackagePath,
    string ExportName,
    int SerialSize,
    string SchemaStatus,
    string? Properties);

/// <summary>
/// Verified catalog for extracted batch 28 from <c>/Game/Pioneer/UI/MetaData/</c> (25 packages / 34 exports).
/// </summary>
public static class UiMetaDataBatch28Catalog
{
    public const int PackageCount = 25;
    public const int ExportCount = 34;
    public const int CompleteExportCount = 25;
    public const int UndecodedExportCount = 9;

    public static IReadOnlyList<UiMetaDataBatch28PersistenceEntry> PersistenceEntries { get; } =
    [
        new("DA_Persistence_PurchasableOffer_StoreBundle_DriftcoatRecolor", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/DriftcoatRecolor/DA_Persistence_PurchasableOffer_StoreBundle_DriftcoatRecolor", "DA_Persistence_PurchasableOffer_StoreBundle_DriftcoatRecolor", "Online.PurchasableOffer.StoreBundle.DriftcoatRecolor", -1041150251),
        new("DA_Persistence_PurchasableOffer_StoreBundle_Dweller", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/Dweller/DA_Persistence_PurchasableOffer_StoreBundle_Dweller", "DA_Persistence_PurchasableOffer_StoreBundle_Dweller", "Online.PurchasableOffer.StoreBundle.Dweller", -1186855775),
        new("DA_Persistence_PurchasableOffer_StoreBundle_ElectricianSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/ElectricianSet/DA_Persistence_PurchasableOffer_StoreBundle_ElectricianSet", "DA_Persistence_PurchasableOffer_StoreBundle_ElectricianSet", "Online.PurchasableOffer.StoreBundle.ElectricianSet", 1994646670),
        new("DA_Persistence_PurchasableOffer_StoreBundle_EmoteSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/EmoteSet/DA_Persistence_PurchasableOffer_StoreBundle_EmoteSet", "DA_Persistence_PurchasableOffer_StoreBundle_EmoteSet", "Online.PurchasableOffer.StoreBundle.EmoteSet", 1869610531),
        new("DA_Persistence_PurchasableOffer_StoreBundle_EngineerSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/EngineerSet/DA_Persistence_PurchasableOffer_StoreBundle_EngineerSet", "DA_Persistence_PurchasableOffer_StoreBundle_EngineerSet", "Online.PurchasableOffer.StoreBundle.EngineerSet", 991355633),
        new("DA_Persistence_PurchasableOffer_StoreBundle_EnvoySet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/EnvoySet/DA_Persistence_PurchasableOffer_StoreBundle_EnvoySet", "DA_Persistence_PurchasableOffer_StoreBundle_EnvoySet", "Online.PurchasableOffer.StoreBundle.EnvoySet", 543395685),
        new("DA_Persistence_PurchasableOffer_StoreBundle_FarmerSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/FarmerSet/DA_Persistence_PurchasableOffer_StoreBundle_FarmerSet", "DA_Persistence_PurchasableOffer_StoreBundle_FarmerSet", "Online.PurchasableOffer.StoreBundle.FarmetSet", 126583637),
        new("DA_Persistence_PurchasableOffer_StoreBundle_FieroSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/FieroSet/DA_Persistence_PurchasableOffer_StoreBundle_FieroSet", "DA_Persistence_PurchasableOffer_StoreBundle_FieroSet", "Online.PurchasableOffer.StoreBundle.FieroSet", -3879906),
    ];

    public static IReadOnlyList<UiMetaDataBatch28OfferEntry> OfferEntries { get; } =
    [
        new("DA_PurchasableOffer_DriftcoatRecolor", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/DriftcoatRecolor/DA_PurchasableOffer_DriftcoatRecolor", "DA_PurchasableOffer_DriftcoatRecolor", null, 2),
        new("DA_PurchasableOffer_Dweller", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/Dweller/DA_PurchasableOffer_Dweller", "DA_PurchasableOffer_Dweller", null, 2),
        new("DA_PurchasableOffer_ElectricianSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/ElectricianSet/DA_PurchasableOffer_ElectricianSet", "DA_PurchasableOffer_ElectricianSet", null, 2),
        new("DA_PurchasableOffer_EmoteSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/EmoteSet/DA_PurchasableOffer_EmoteSet", "DA_PurchasableOffer_EmoteSet", null, 2),
        new("DA_PurchasableOffer_EngineerSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/EngineerSet/DA_PurchasableOffer_EngineerSet", "DA_PurchasableOffer_EngineerSet", null, 2),
        new("DA_PurchasableOffer_EnvoySet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/EnvoySet/DA_PurchasableOffer_EnvoySet", "DA_PurchasableOffer_EnvoySet", null, 2),
        new("DA_PurchasableOffer_FarmerSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/FarmerSet/DA_PurchasableOffer_FarmerSet", "DA_PurchasableOffer_FarmerSet", null, 2),
        new("DA_PurchasableOffer_FieroSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/FieroSet/DA_PurchasableOffer_FieroSet", "DA_PurchasableOffer_FieroSet", null, 2),
    ];

    public static IReadOnlyList<UiMetaDataBatch28UiOfferEntry> UiOfferEntries { get; } =
    [
        new("DA_UIMetadata_PurchasableOffer_StoreBundle_DiverBundleSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/DiverBundleSet/DA_UIMetadata_PurchasableOffer_StoreBundle_DiverBundleSet", "UIPurchasableOfferMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLEOFFER_BUNDLE_THEDIVERSET", null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLEOFFER_BUNDLE_THEDIVERSET_DESCRIPTION", null), "/Game/Pioneer/UI/Assets/Store/Bundles_Backpack/T_UI_Store_Backpack_Bundle_Diver_1x1.T_UI_Store_Backpack_Bundle_Diver_1x1", "/Game/Pioneer/UI/Assets/Store/Bundles_Backpack/T_UI_Store_Backpack_Bundle_Diver_1x1.T_UI_Store_Backpack_Bundle_Diver_1x1", null, null, "/Game/Pioneer/UI/Assets/Store/Thumbnails/T_UI_Store_Backpack_Bundle_Diver_1x1_Thumbnail.T_UI_Store_Backpack_Bundle_Diver_1x1_Thumbnail", 6),
        new("DA_UIMetadata_PurchasableOffer_StoreBundle_DriftcoatRecolor", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/DriftcoatRecolor/DA_UIMetadata_PurchasableOffer_StoreBundle_DriftcoatRecolor", "UIPurchasableOfferMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLEOFFER_STOREBUNDLE_GILDEDDRIFCOATSET", null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLEOFFER_STOREBUNDLE_GILDEDDRIFCOATSET_DESCRIPTION", null), "/Game/Pioneer/UI/Assets/Store_2/Store_2_Thumbnails/T_UI_StoreTile_Driftcoat_Recolor_9_16_Thumbnail.T_UI_StoreTile_Driftcoat_Recolor_9_16_Thumbnail", null, "/Game/Pioneer/UI/Assets/Store_2/Bundles_Outfit/T_UI_StoreTile_Driftcoat_Recolor_9_16.T_UI_StoreTile_Driftcoat_Recolor_9_16", null, "/Game/Pioneer/UI/Assets/Store_2/Store_2_Thumbnails/T_UI_StoreTile_Driftcoat_Recolor_9_16_Thumbnail.T_UI_StoreTile_Driftcoat_Recolor_9_16_Thumbnail", 6),
        new("DA_UIMetadata_PurchasableOffer_StoreBundle_Dweller", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/Dweller/DA_UIMetadata_PurchasableOffer_StoreBundle_Dweller", "UIPurchasableOfferMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLE_BUNDLE_THEDWELLERSET", null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLE_BUNDLE_THEDWELLERSET_DESC", null), "/Game/Pioneer/UI/Assets/Store_2/Store_2_Thumbnails/T_UI_StoreTile_Dweller_9_16_Thumbnail.T_UI_StoreTile_Dweller_9_16_Thumbnail", null, "/Game/Pioneer/UI/Assets/Store_2/Bundles_Outfit/T_UI_StoreTile_Dweller_9_16.T_UI_StoreTile_Dweller_9_16", "/Game/Pioneer/UI/Assets/Store_2/Bundles_Outfit/16_9/T_UI_StoreTile_Dweller_16_9.T_UI_StoreTile_Dweller_16_9", "/Game/Pioneer/UI/Assets/Store_2/Store_2_Thumbnails/T_UI_StoreTile_Dweller_9_16_Thumbnail.T_UI_StoreTile_Dweller_9_16_Thumbnail", 6),
        new("DA_UIMetadata_PurchasableOffer_StoreBundle_ElectricianSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/ElectricianSet/DA_UIMetadata_PurchasableOffer_StoreBundle_ElectricianSet", "UIPurchasableOfferMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLEOFFER_STOREBUNDLE_ELECTRICIANSET", null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLEOFFER_STOREBUNDLE_ELECTRICIANSET_DESCRIPTION", null), "/Game/Pioneer/UI/Assets/Store/Bundles_Backpack/T_UI_Store_Backpack_Bundle_Electrician_1x1.T_UI_Store_Backpack_Bundle_Electrician_1x1", "/Game/Pioneer/UI/Assets/Store/Bundles_Backpack/T_UI_Store_Backpack_Bundle_Electrician_1x1.T_UI_Store_Backpack_Bundle_Electrician_1x1", null, null, "/Game/Pioneer/UI/Assets/Store/Thumbnails/T_UI_Store_Backpack_Bundle_Electrician_1x1_Thumbnail.T_UI_Store_Backpack_Bundle_Electrician_1x1_Thumbnail", 6),
        new("DA_UIMetadata_PurchasableOffer_StoreBundle_EmoteSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/EmoteSet/DA_UIMetadata_PurchasableOffer_StoreBundle_EmoteSet", "UIPurchasableOfferMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLE_BUNDLE_EMOTES", null), null, "/Game/Pioneer/UI/Assets/Store_2/Store_2_Thumbnails/T_UI_StoreTile_EmoteSet01_9_16_Thumbnail.T_UI_StoreTile_EmoteSet01_9_16_Thumbnail", null, "/Game/Pioneer/UI/Assets/Store_2/Bundles_Emotes/T_UI_StoreTile_Emote_Greet01_9_16.T_UI_StoreTile_Emote_Greet01_9_16", null, "/Game/Pioneer/UI/Assets/Store_2/Store_2_Thumbnails/T_UI_StoreTile_EmoteSet01_9_16_Thumbnail.T_UI_StoreTile_EmoteSet01_9_16_Thumbnail", 6),
        new("DA_UIMetadata_PurchasableOffer_StoreBundle_EngineerSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/EngineerSet/DA_UIMetadata_PurchasableOffer_StoreBundle_EngineerSet", "UIPurchasableOfferMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLEOFFER_STOREBUNDLE_THEENGINEERSET", null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLEOFFER_STOREBUNDLE_THEENGINEERSET_DESCRIPTION", null), "/Game/Pioneer/UI/Assets/Store/Bundles_Backpack/T_UI_Store_Backpack_Bundle_Engineer_1x1.T_UI_Store_Backpack_Bundle_Engineer_1x1", "/Game/Pioneer/UI/Assets/Store/Bundles_Backpack/T_UI_Store_Backpack_Bundle_Engineer_1x1.T_UI_Store_Backpack_Bundle_Engineer_1x1", null, null, "/Game/Pioneer/UI/Assets/Store/Thumbnails/T_UI_Store_Backpack_Bundle_Engineer_1x1_Thumbnail.T_UI_Store_Backpack_Bundle_Engineer_1x1_Thumbnail", 6),
        new("DA_UIMetadata_PurchasableOffer_StoreBundle_EnvoySet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/EnvoySet/DA_UIMetadata_PurchasableOffer_StoreBundle_EnvoySet", "UIPurchasableOfferMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLEOFFER_STOREBUNDLE_ENVOYSET", null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLEOFFER_STOREBUNDLE_ENVOYSET_DESCRIPTION", null), "/Game/Pioneer/UI/Assets/Store/Bundles_Backpack/T_UI_Store_Backpack_Bundle_Envoy_1x1.T_UI_Store_Backpack_Bundle_Envoy_1x1", "/Game/Pioneer/UI/Assets/Store/Bundles_Backpack/T_UI_Store_Backpack_Bundle_Envoy_1x1.T_UI_Store_Backpack_Bundle_Envoy_1x1", null, null, "/Game/Pioneer/UI/Assets/Store/Thumbnails/T_UI_Store_Backpack_Bundle_Envoy_1x1_Thumbnail.T_UI_Store_Backpack_Bundle_Envoy_1x1_Thumbnail", 6),
        new("DA_UIMetadata_PurchasableOffer_StoreBundle_FarmerSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/FarmerSet/DA_UIMetadata_PurchasableOffer_StoreBundle_FarmerSet", "UIPurchasableOfferMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLEOFFER_STOREBUNDLE_THEFARMERSET", null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLEOFFER_STOREBUNDLE_THEFARMERSET_DESCRIPTION", null), "/Game/Pioneer/UI/Assets/Store/Bundles_Backpack/T_UI_Store_Backpack_Bundle_Farmer_1x1.T_UI_Store_Backpack_Bundle_Farmer_1x1", "/Game/Pioneer/UI/Assets/Store/Bundles_Backpack/T_UI_Store_Backpack_Bundle_Farmer_1x1.T_UI_Store_Backpack_Bundle_Farmer_1x1", null, null, "/Game/Pioneer/UI/Assets/Store/Thumbnails/T_UI_Store_Backpack_Bundle_Farmer_1x1_Thumbnail.T_UI_Store_Backpack_Bundle_Farmer_1x1_Thumbnail", 6),
        new("DA_UIMetadata_PurchasableOffer_StoreBundle_FieroSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/FieroSet/DA_UIMetadata_PurchasableOffer_StoreBundle_FieroSet", "UIPurchasableOfferMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLEOFFER_BUNDLE_THEFIEROSET", null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLEOFFER_BUNDLE_THEFIEROSET_DESCRIPTION", null), "/Game/Pioneer/UI/Assets/Store_2/Store_2_Thumbnails/T_UI_StoreTile_Fiero_9_16_Thumbnail.T_UI_StoreTile_Fiero_9_16_Thumbnail", null, "/Game/Pioneer/UI/Assets/Store_2/Bundles_Outfit/T_UI_StoreTile_Fiero_9_16.T_UI_StoreTile_Fiero_9_16", null, "/Game/Pioneer/UI/Assets/Store_2/Store_2_Thumbnails/T_UI_StoreTile_Fiero_9_16_Thumbnail.T_UI_StoreTile_Fiero_9_16_Thumbnail", 6),
    ];

    public static IReadOnlyList<UiMetaDataBatch28UndecodedExportEntry> UndecodedExports { get; } =
    [
        new("DA_UIMetadata_PurchasableOffer_StoreBundle_DiverBundleSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/DiverBundleSet/DA_UIMetadata_PurchasableOffer_StoreBundle_DiverBundleSet", "DA_UIMetadata_PurchasableOffer_StoreBundle_DiverBundleSet", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetadata_PurchasableOffer_StoreBundle_DriftcoatRecolor", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/DriftcoatRecolor/DA_UIMetadata_PurchasableOffer_StoreBundle_DriftcoatRecolor", "DA_UIMetadata_PurchasableOffer_StoreBundle_DriftcoatRecolor", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetadata_PurchasableOffer_StoreBundle_Dweller", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/Dweller/DA_UIMetadata_PurchasableOffer_StoreBundle_Dweller", "DA_UIMetadata_PurchasableOffer_StoreBundle_Dweller", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetadata_PurchasableOffer_StoreBundle_ElectricianSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/ElectricianSet/DA_UIMetadata_PurchasableOffer_StoreBundle_ElectricianSet", "DA_UIMetadata_PurchasableOffer_StoreBundle_ElectricianSet", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetadata_PurchasableOffer_StoreBundle_EmoteSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/EmoteSet/DA_UIMetadata_PurchasableOffer_StoreBundle_EmoteSet", "DA_UIMetadata_PurchasableOffer_StoreBundle_EmoteSet", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetadata_PurchasableOffer_StoreBundle_EngineerSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/EngineerSet/DA_UIMetadata_PurchasableOffer_StoreBundle_EngineerSet", "DA_UIMetadata_PurchasableOffer_StoreBundle_EngineerSet", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetadata_PurchasableOffer_StoreBundle_EnvoySet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/EnvoySet/DA_UIMetadata_PurchasableOffer_StoreBundle_EnvoySet", "DA_UIMetadata_PurchasableOffer_StoreBundle_EnvoySet", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetadata_PurchasableOffer_StoreBundle_FarmerSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/FarmerSet/DA_UIMetadata_PurchasableOffer_StoreBundle_FarmerSet", "DA_UIMetadata_PurchasableOffer_StoreBundle_FarmerSet", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetadata_PurchasableOffer_StoreBundle_FieroSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/FieroSet/DA_UIMetadata_PurchasableOffer_StoreBundle_FieroSet", "DA_UIMetadata_PurchasableOffer_StoreBundle_FieroSet", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
    ];
}
