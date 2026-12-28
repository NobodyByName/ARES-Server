namespace Ares.Structs.Game.Inventory;

/// <summary>
/// Extracted localization entry preserving empty source strings as <see langword="null"/>.
/// </summary>
public sealed record UiMetaDataBatch25LocalizationEntry(
    string? History,
    string? Namespace,
    string? Key,
    string? Source);

/// <summary>
/// Extracted <c>DA_Persistence_PurchasableOffer_*</c> export from <c>/Game/Pioneer/UI/MetaData/</c>.
/// </summary>
public sealed record UiMetaDataBatch25PersistenceEntry(
    string AssetName,
    string PackagePath,
    string ExportName,
    string? IdentifierTagName,
    int AssetId);

/// <summary>
/// Extracted <c>DA_PurchasableOffer_*</c> export from <c>/Game/Pioneer/UI/MetaData/</c>.
/// </summary>
public sealed record UiMetaDataBatch25OfferEntry(
    string AssetName,
    string PackagePath,
    string ExportName,
    string? PersistenceDataAsset,
    int DevelopmentAvailability);

/// <summary>
/// Extracted <c>UIPurchasableOfferMetaDataItem_*</c> export from <c>/Game/Pioneer/UI/MetaData/</c>.
/// </summary>
public sealed record UiMetaDataBatch25UiOfferEntry(
    string AssetName,
    string PackagePath,
    string ExportName,
    string? PersistenceDataAsset,
    UiMetaDataBatch25LocalizationEntry? OfferTitle,
    UiMetaDataBatch25LocalizationEntry? OfferDescription,
    string? OfferImagePath,
    string? OfferImage9x16Path,
    string? OfferImage16x9Path,
    string? OfferImageThumbnailPath,
    int OfferType);

/// <summary>
/// Undecoded outer <c>UIMetaDataAsset</c> export preserved with <see langword="null"/> properties.
/// </summary>
public sealed record UiMetaDataBatch25UndecodedExportEntry(
    string AssetName,
    string PackagePath,
    string ExportName,
    int SerialSize,
    string SchemaStatus,
    string? Properties);

/// <summary>
/// Verified catalog for extracted batch 25 from <c>/Game/Pioneer/UI/MetaData/</c> (25 packages / 34 exports).
/// </summary>
public static class UiMetaDataBatch25Catalog
{
    public const int PackageCount = 25;
    public const int ExportCount = 34;
    public const int CompleteExportCount = 25;
    public const int UndecodedExportCount = 9;

    public static IReadOnlyList<UiMetaDataBatch25PersistenceEntry> PersistenceEntries { get; } =
    [
        new("DA_Persistence_PurchasableOffer_StoreBundle_Aeronaut", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/Aeronaut/DA_Persistence_PurchasableOffer_StoreBundle_Aeronaut", "DA_Persistence_PurchasableOffer_StoreBundle_Aeronaut", "Online.PurchasableOffer.StoreBundle.Aeronaut", 1242771098),
        new("DA_Persistence_PurchasableOffer_StoreBundle_AlpineRescueSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/AlpineRescueSet/DA_Persistence_PurchasableOffer_StoreBundle_AlpineRescueSet", "DA_Persistence_PurchasableOffer_StoreBundle_AlpineRescueSet", "Online.PurchasableOffer.StoreBundle.AlpineRescueSet", 95935778),
        new("DA_Persistence_PurchasableOffer_StoreBundle_AnchorBeardSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/AnchorBeardSet/DA_Persistence_PurchasableOffer_StoreBundle_AnchorBeardSet", "DA_Persistence_PurchasableOffer_StoreBundle_AnchorBeardSet", "Online.PurchasableOffer.StoreBundle.AnchorBeardSet", -1601952609),
        new("DA_Persistence_PurchasableOffer_StoreBundle_AnchorSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/AnchorSet/DA_Persistence_PurchasableOffer_StoreBundle_AnchorSet", "DA_Persistence_PurchasableOffer_StoreBundle_AnchorSet", "Online.PurchasableOffer.StoreBundle.AnchorSet", 15572796),
        new("DA_Persistence_PurchasableOffer_StoreBundle_AstroliteRoosterSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/AstroliteRoosterSet/DA_Persistence_PurchasableOffer_StoreBundle_AstroliteRoosterSet", "DA_Persistence_PurchasableOffer_StoreBundle_AstroliteRoosterSet", "Online.PurchasableOffer.StoreBundle.AstroliteRoosterSet", 1804573592),
        new("DA_Persistence_PurchasableOffer_StoreBundle_AstroliteSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/AstroliteSet/DA_Persistence_PurchasableOffer_StoreBundle_AstroliteSet", "DA_Persistence_PurchasableOffer_StoreBundle_AstroliteSet", "Online.PurchasableOffer.StoreBundle.AstroliteSet", 308120393),
        new("DA_Persistence_PurchasableOffer_StoreBundle_BanditSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/BanditSet/DA_Persistence_PurchasableOffer_StoreBundle_BanditSet", "DA_Persistence_PurchasableOffer_StoreBundle_BanditSet", "Online.PurchasableOffer.StoreBundle.BanditSet", 100036678),
        new("DA_Persistence_PurchasableOffer_StoreBundle_BeachsideSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/BeachsideSet/DA_Persistence_PurchasableOffer_StoreBundle_BeachsideSet", "DA_Persistence_PurchasableOffer_StoreBundle_BeachsideSet", "Online.PurchasableOffer.StoreBundle.BeachsideSet", -711413053),
    ];

    public static IReadOnlyList<UiMetaDataBatch25OfferEntry> OfferEntries { get; } =
    [
        new("DA_PurchasableOffer_Aeronaut", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/Aeronaut/DA_PurchasableOffer_Aeronaut", "DA_PurchasableOffer_Aeronaut", null, 2),
        new("DA_PurchasableOffer_AlpineRescueSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/AlpineRescueSet/DA_PurchasableOffer_AlpineRescueSet", "DA_PurchasableOffer_AlpineRescueSet", null, 2),
        new("DA_PurchasableOffer_AnchorBeardSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/AnchorBeardSet/DA_PurchasableOffer_AnchorBeardSet", "DA_PurchasableOffer_AnchorBeardSet", null, 2),
        new("DA_PurchasableOffer_AnchorSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/AnchorSet/DA_PurchasableOffer_AnchorSet", "DA_PurchasableOffer_AnchorSet", null, 2),
        new("DA_PurchasableOffer_AstroliteRoosterSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/AstroliteRoosterSet/DA_PurchasableOffer_AstroliteRoosterSet", "DA_PurchasableOffer_AstroliteRoosterSet", null, 2),
        new("DA_PurchasableOffer_AstroliteSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/AstroliteSet/DA_PurchasableOffer_AstroliteSet", "DA_PurchasableOffer_AstroliteSet", null, 2),
        new("DA_PurchasableOffer_BanditSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/BanditSet/DA_PurchasableOffer_BanditSet", "DA_PurchasableOffer_BanditSet", null, 2),
        new("DA_PurchasableOffer_BeachsideSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/BeachsideSet/DA_PurchasableOffer_BeachsideSet", "DA_PurchasableOffer_BeachsideSet", null, 2),
    ];

    public static IReadOnlyList<UiMetaDataBatch25UiOfferEntry> UiOfferEntries { get; } =
    [
        new("DA_UIMetadata_PurchasableOffer_StoreBundle_AbyssSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/AbyssSet/DA_UIMetadata_PurchasableOffer_StoreBundle_AbyssSet", "UIPurchasableOfferMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLEOFFER_BUNDLE_THEABYSSSET", null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLEOFFER_BUNDLE_THEABYSSSET_DESCRIPTION", null), "/Game/Pioneer/UI/Assets/Store_2/Store_2_Thumbnails/T_UI_StoreTile_Abyss_9_16_Thumbnail.T_UI_StoreTile_Abyss_9_16_Thumbnail", "/Game/Pioneer/UI/Assets/Store_2/Bundles_Outfit/T_UI_StoreTile_Abyss_9_16.T_UI_StoreTile_Abyss_9_16", null, "/Game/Pioneer/UI/Assets/Store_2/Store_2_Thumbnails/T_UI_StoreTile_Abyss_9_16_Thumbnail.T_UI_StoreTile_Abyss_9_16_Thumbnail", 6),
        new("DA_UIMetadata_PurchasableOffer_StoreBundle_Aeronaut", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/Aeronaut/DA_UIMetadata_PurchasableOffer_StoreBundle_Aeronaut", "UIPurchasableOfferMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLE_BUNDLE_THEAERONAUTSET", null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLE_BUNDLE_THEAERONAUTSET_DESC", null), "/Game/Pioneer/UI/Assets/Store_2/Store_2_Thumbnails/T_UI_StoreTile_JetPilot_9_16_Thumbnail.T_UI_StoreTile_JetPilot_9_16_Thumbnail", "/Game/Pioneer/UI/Assets/Store_2/Bundles_Outfit/T_UI_StoreTile_JetPilot_9_16.T_UI_StoreTile_JetPilot_9_16", null, "/Game/Pioneer/UI/Assets/Store_2/Store_2_Thumbnails/T_UI_StoreTile_JetPilot_9_16_Thumbnail.T_UI_StoreTile_JetPilot_9_16_Thumbnail", 6),
        new("DA_UIMetadata_PurchasableOffer_StoreBundle_AlpineRescueSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/AlpineRescueSet/DA_UIMetadata_PurchasableOffer_StoreBundle_AlpineRescueSet", "UIPurchasableOfferMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLEOFFER_BUNDLE_THEALPINERESCUESET", null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLEOFFER_BUNDLE_THEALPINERESCUESET_DESCRIPTION", null), "/Game/Pioneer/UI/Assets/Store_2/Store_2_Thumbnails/T_UI_StoreTile_RaiderTool_SnowRescue_9_16_Thumbnail.T_UI_StoreTile_RaiderTool_SnowRescue_9_16_Thumbnail", "/Game/Pioneer/UI/Assets/Store_2/Bundles_RaiderTool/T_UI_StoreTile_RaiderTool_SnowRescue_9_16.T_UI_StoreTile_RaiderTool_SnowRescue_9_16", null, "/Game/Pioneer/UI/Assets/Store_2/Store_2_Thumbnails/T_UI_StoreTile_RaiderTool_SnowRescue_9_16_Thumbnail.T_UI_StoreTile_RaiderTool_SnowRescue_9_16_Thumbnail", 6),
        new("DA_UIMetadata_PurchasableOffer_StoreBundle_AnchorBeardSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/AnchorBeardSet/DA_UIMetadata_PurchasableOffer_StoreBundle_AnchorBeardSet", "UIPurchasableOfferMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_Character_FaceStyles.ST_Character_FaceStyles", "ID_CUSTOMIZATION_HAIR_ANCHOR_BEARD", null), null, "/Game/Pioneer/UI/Assets/Store_2/Store_2_Thumbnails/T_UI_StoreTile_FacialHair_AnchorBeard_9_16_Thumbnail.T_UI_StoreTile_FacialHair_AnchorBeard_9_16_Thumbnail", "/Game/Pioneer/UI/Assets/Store_2/SingleItems/FacialHair/T_UI_StoreTile_FacialHair_AnchorBeard_9_16.T_UI_StoreTile_FacialHair_AnchorBeard_9_16", null, "/Game/Pioneer/UI/Assets/Store_2/Store_2_Thumbnails/T_UI_StoreTile_FacialHair_AnchorBeard_9_16_Thumbnail.T_UI_StoreTile_FacialHair_AnchorBeard_9_16_Thumbnail", 6),
        new("DA_UIMetadata_PurchasableOffer_StoreBundle_AnchorSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/AnchorSet/DA_UIMetadata_PurchasableOffer_StoreBundle_AnchorSet", "UIPurchasableOfferMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLE_BUNDLE_THEPATCHERSET", null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLE_BUNDLE_THEPATCHERSET_DESC", null), "/Game/Pioneer/UI/Assets/Store_2/Store_2_Thumbnails/T_UI_StoreTile_Anchor_9_16_Thumbnail.T_UI_StoreTile_Anchor_9_16_Thumbnail", "/Game/Pioneer/UI/Assets/Store_2/Bundles_Outfit/T_UI_StoreTile_Anchor_9_16.T_UI_StoreTile_Anchor_9_16", "/Game/Pioneer/UI/Assets/Store_2/Bundles_Outfit/16_9/T_UI_StoreTile_Anchor_16_9.T_UI_StoreTile_Anchor_16_9", "/Game/Pioneer/UI/Assets/Store_2/Store_2_Thumbnails/T_UI_StoreTile_Anchor_9_16_Thumbnail.T_UI_StoreTile_Anchor_9_16_Thumbnail", 6),
        new("DA_UIMetadata_PurchasableOffer_StoreBundle_AstroliteRoosterSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/AstroliteRoosterSet/DA_UIMetadata_PurchasableOffer_StoreBundle_AstroliteRoosterSet", "UIPurchasableOfferMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLEOFFER_STOREBUNDLE_ASTROLITEROOSTERSET", null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLEOFFER_STOREBUNDLE_ASTROLITEROOSTERSET_DESCRIPTION", null), "/Game/Pioneer/UI/Assets/Store_2/Store_2_Thumbnails/T_UI_StoreTile_Astrolite_9_16_Thumbnail.T_UI_StoreTile_Astrolite_9_16_Thumbnail", "/Game/Pioneer/UI/Assets/Store_2/Bundles_Outfit/T_UI_StoreTile_Astrolite_9_16.T_UI_StoreTile_Astrolite_9_16", null, "/Game/Pioneer/UI/Assets/Store_2/Store_2_Thumbnails/T_UI_StoreTile_Astrolite_9_16_Thumbnail.T_UI_StoreTile_Astrolite_9_16_Thumbnail", 6),
        new("DA_UIMetadata_PurchasableOffer_StoreBundle_AstroliteSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/AstroliteSet/DA_UIMetadata_PurchasableOffer_StoreBundle_AstroliteSet", "UIPurchasableOfferMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLEOFFER_STOREBUNDLE_ASTROLITESET", null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLEOFFER_STOREBUNDLE_ASTROLITESET_DESCRIPTION", null), "/Game/Pioneer/UI/Assets/Store_2/Store_2_Thumbnails/T_UI_StoreTile_Astrolite_9_16_Thumbnail.T_UI_StoreTile_Astrolite_9_16_Thumbnail", "/Game/Pioneer/UI/Assets/Store_2/Bundles_Outfit/T_UI_StoreTile_Astrolite_9_16.T_UI_StoreTile_Astrolite_9_16", null, "/Game/Pioneer/UI/Assets/Store_2/Store_2_Thumbnails/T_UI_StoreTile_Astrolite_9_16_Thumbnail.T_UI_StoreTile_Astrolite_9_16_Thumbnail", 6),
        new("DA_UIMetadata_PurchasableOffer_StoreBundle_BanditSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/BanditSet/DA_UIMetadata_PurchasableOffer_StoreBundle_BanditSet", "UIPurchasableOfferMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLE_BUNDLE_THENESSUNOSET", null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLE_BUNDLE_THEOUTLAWSET_DESC", null), "/Game/Pioneer/UI/Assets/Store_2/Store_2_Thumbnails/T_UI_StoreTile_Nessuno_9_16_Thumbnail.T_UI_StoreTile_Nessuno_9_16_Thumbnail", "/Game/Pioneer/UI/Assets/Store_2/Bundles_Outfit/T_UI_StoreTile_Nessuno_9_16.T_UI_StoreTile_Nessuno_9_16", "/Game/Pioneer/UI/Assets/Store_2/Bundles_Outfit/16_9/T_UI_StoreTile_Nessuno_16_9.T_UI_StoreTile_Nessuno_16_9", "/Game/Pioneer/UI/Assets/Store_2/Store_2_Thumbnails/T_UI_StoreTile_Nessuno_9_16_Thumbnail.T_UI_StoreTile_Nessuno_9_16_Thumbnail", 6),
        new("DA_UIMetadata_PurchasableOffer_StoreBundle_BeachsideSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/BeachsideSet/DA_UIMetadata_PurchasableOffer_StoreBundle_BeachsideSet", "UIPurchasableOfferMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLEOFFER_STOREBUNDLE_THEBEACHSIDESET", null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLEOFFER_STOREBUNDLE_THEBEACHSIDESET_DESCRIPTION", null), "/Game/Pioneer/UI/Assets/Store_2/Store_2_Thumbnails/T_UI_StoreTile_RaiderTool_BoatHook_9_16_Thumbnail.T_UI_StoreTile_RaiderTool_BoatHook_9_16_Thumbnail", "/Game/Pioneer/UI/Assets/Store_2/Bundles_RaiderTool/T_UI_StoreTile_RaiderTool_BoatHook_9_16.T_UI_StoreTile_RaiderTool_BoatHook_9_16", null, "/Game/Pioneer/UI/Assets/Store_2/Store_2_Thumbnails/T_UI_StoreTile_RaiderTool_BoatHook_9_16_Thumbnail.T_UI_StoreTile_RaiderTool_BoatHook_9_16_Thumbnail", 6),
    ];

    public static IReadOnlyList<UiMetaDataBatch25UndecodedExportEntry> UndecodedExports { get; } =
    [
        new("DA_UIMetadata_PurchasableOffer_StoreBundle_AbyssSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/AbyssSet/DA_UIMetadata_PurchasableOffer_StoreBundle_AbyssSet", "DA_UIMetadata_PurchasableOffer_StoreBundle_AbyssSet", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetadata_PurchasableOffer_StoreBundle_Aeronaut", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/Aeronaut/DA_UIMetadata_PurchasableOffer_StoreBundle_Aeronaut", "DA_UIMetadata_PurchasableOffer_StoreBundle_Aeronaut", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetadata_PurchasableOffer_StoreBundle_AlpineRescueSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/AlpineRescueSet/DA_UIMetadata_PurchasableOffer_StoreBundle_AlpineRescueSet", "DA_UIMetadata_PurchasableOffer_StoreBundle_AlpineRescueSet", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetadata_PurchasableOffer_StoreBundle_AnchorBeardSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/AnchorBeardSet/DA_UIMetadata_PurchasableOffer_StoreBundle_AnchorBeardSet", "DA_UIMetadata_PurchasableOffer_StoreBundle_AnchorBeardSet", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetadata_PurchasableOffer_StoreBundle_AnchorSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/AnchorSet/DA_UIMetadata_PurchasableOffer_StoreBundle_AnchorSet", "DA_UIMetadata_PurchasableOffer_StoreBundle_AnchorSet", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetadata_PurchasableOffer_StoreBundle_AstroliteRoosterSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/AstroliteRoosterSet/DA_UIMetadata_PurchasableOffer_StoreBundle_AstroliteRoosterSet", "DA_UIMetadata_PurchasableOffer_StoreBundle_AstroliteRoosterSet", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetadata_PurchasableOffer_StoreBundle_AstroliteSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/AstroliteSet/DA_UIMetadata_PurchasableOffer_StoreBundle_AstroliteSet", "DA_UIMetadata_PurchasableOffer_StoreBundle_AstroliteSet", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetadata_PurchasableOffer_StoreBundle_BanditSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/BanditSet/DA_UIMetadata_PurchasableOffer_StoreBundle_BanditSet", "DA_UIMetadata_PurchasableOffer_StoreBundle_BanditSet", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetadata_PurchasableOffer_StoreBundle_BeachsideSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/BeachsideSet/DA_UIMetadata_PurchasableOffer_StoreBundle_BeachsideSet", "DA_UIMetadata_PurchasableOffer_StoreBundle_BeachsideSet", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
    ];
}
