namespace Ares.Structs.Game.Inventory;

/// <summary>
/// Extracted localization entry preserving empty source strings as <see langword="null"/>.
/// </summary>
public sealed record UiMetaDataBatch29LocalizationEntry(
    string? History,
    string? Namespace,
    string? Key,
    string? Source);

/// <summary>
/// Extracted <c>DA_Persistence_PurchasableOffer_*</c> export from <c>/Game/Pioneer/UI/MetaData/</c>.
/// </summary>
public sealed record UiMetaDataBatch29PersistenceEntry(
    string AssetName,
    string PackagePath,
    string ExportName,
    string? IdentifierTagName,
    int AssetId);

/// <summary>
/// Extracted <c>DA_PurchasableOffer_*</c> export from <c>/Game/Pioneer/UI/MetaData/</c>.
/// </summary>
public sealed record UiMetaDataBatch29OfferEntry(
    string AssetName,
    string PackagePath,
    string ExportName,
    string? PersistenceDataAsset,
    int DevelopmentAvailability);

/// <summary>
/// Extracted <c>UIPurchasableOfferMetaDataItem_*</c> export from <c>/Game/Pioneer/UI/MetaData/</c>.
/// </summary>
public sealed record UiMetaDataBatch29UiOfferEntry(
    string AssetName,
    string PackagePath,
    string ExportName,
    string? PersistenceDataAsset,
    UiMetaDataBatch29LocalizationEntry? OfferTitle,
    UiMetaDataBatch29LocalizationEntry? OfferDescription,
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
public sealed record UiMetaDataBatch29UndecodedExportEntry(
    string AssetName,
    string PackagePath,
    string ExportName,
    int SerialSize,
    string SchemaStatus,
    string? Properties);

/// <summary>
/// Verified catalog for extracted batch 29 from <c>/Game/Pioneer/UI/MetaData/</c> (25 packages / 33 exports).
/// </summary>
public static class UiMetaDataBatch29Catalog
{
    public const int PackageCount = 25;
    public const int ExportCount = 33;
    public const int CompleteExportCount = 25;
    public const int UndecodedExportCount = 8;

    public static IReadOnlyList<UiMetaDataBatch29PersistenceEntry> PersistenceEntries { get; } =
    [
        new("DA_Persistence_PurchasableOffer_StoreBundle_FlickeringFlamesPremiumPass", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/FlickeringFlamesPremiumPass/DA_Persistence_PurchasableOffer_StoreBundle_FlickeringFlamesPremiumPass", "DA_Persistence_PurchasableOffer_StoreBundle_FlickeringFlamesPremiumPass", "Online.PurchasableOffer.StoreBundle.FlickeringFlamesPremiumPass", -1138392752),
        new("DA_Persistence_PurchasableOffer_StoreBundle_ForestRangerSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/ForestRangerSet/DA_Persistence_PurchasableOffer_StoreBundle_ForestRangerSet", "DA_Persistence_PurchasableOffer_StoreBundle_ForestRangerSet", "Online.PurchasableOffer.StoreBundle.ForestRangerSet", 309331749),
        new("DA_Persistence_PurchasableOffer_StoreBundle_FrozenTrailDlc", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/FrozenTrailDlc/DA_Persistence_PurchasableOffer_StoreBundle_FrozenTrailDlc", "DA_Persistence_PurchasableOffer_StoreBundle_FrozenTrailDlc", "Online.PurchasableOffer.StoreBundle.FrozenTrailDlc", 1930074516),
        new("DA_Persistence_PurchasableOffer_StoreBundle_GearshiftSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/GearshiftSet/DA_Persistence_PurchasableOffer_StoreBundle_GearshiftSet", "DA_Persistence_PurchasableOffer_StoreBundle_GearshiftSet", "Online.PurchasableOffer.StoreBundle.GearShiftSet", 2135372812),
        new("DA_Persistence_PurchasableOffer_StoreBundle_GildedDrifcoatSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/GildedDrifcoatSet/DA_Persistence_PurchasableOffer_StoreBundle_GildedDrifcoatSet", "DA_Persistence_PurchasableOffer_StoreBundle_GildedDrifcoatSet", "Online.PurchasableOffer.StoreBundle.GildedDrifcoatSet", 1515790354),
        new("DA_Persistence_PurchasableOffer_StoreBundle_HiveKeeperRecolorSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/HiveKeeperRecolorSet/DA_Persistence_PurchasableOffer_StoreBundle_HiveKeeperRecolorSet", "DA_Persistence_PurchasableOffer_StoreBundle_HiveKeeperRecolorSet", "Online.PurchasableOffer.StoreBundle.HiveKeeperRecolorSet", -1265643386),
        new("DA_Persistence_PurchasableOffer_StoreBundle_HivekeeperSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/HivekeeperSet/DA_Persistence_PurchasableOffer_StoreBundle_HivekeeperSet", "DA_Persistence_PurchasableOffer_StoreBundle_HivekeeperSet", "Online.PurchasableOffer.StoreBundle.HivekeeperSet", 1416274629),
        new("DA_Persistence_PurchasableOffer_StoreBundle_HornetHunter", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/HornetHunter/DA_Persistence_PurchasableOffer_StoreBundle_HornetHunter", "DA_Persistence_PurchasableOffer_StoreBundle_HornetHunter", "Online.PurchasableOffer.StoreBundle.HornetHunter", 1469321052),
        new("DA_Persistence_PurchasableOffer_StoreBundle_HydrologistSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/HydrologistSet/DA_Persistence_PurchasableOffer_StoreBundle_HydrologistSet", "DA_Persistence_PurchasableOffer_StoreBundle_HydrologistSet", "Online.PurchasableOffer.StoreBundle.HydrologistSet", -1580919613),
    ];

    public static IReadOnlyList<UiMetaDataBatch29OfferEntry> OfferEntries { get; } =
    [
        new("DA_PurchasableOffer_FlickeringFlamesPremiumPass", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/FlickeringFlamesPremiumPass/DA_PurchasableOffer_FlickeringFlamesPremiumPass", "DA_PurchasableOffer_FlickeringFlamesPremiumPass", null, 2),
        new("DA_PurchasableOffer_ForestRangerSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/ForestRangerSet/DA_PurchasableOffer_ForestRangerSet", "DA_PurchasableOffer_ForestRangerSet", null, 2),
        new("DA_PurchasableOffer_FrozenTrailDlc", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/FrozenTrailDlc/DA_PurchasableOffer_FrozenTrailDlc", "DA_PurchasableOffer_FrozenTrailDlc", null, 2),
        new("DA_PurchasableOffer_GearshiftSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/GearshiftSet/DA_PurchasableOffer_GearshiftSet", "DA_PurchasableOffer_GearshiftSet", null, 2),
        new("DA_PurchasableOffer_GildedDrifcoatSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/GildedDrifcoatSet/DA_PurchasableOffer_GildedDrifcoatSet", "DA_PurchasableOffer_GildedDrifcoatSet", null, 2),
        new("DA_PurchasableOffer_HiveKeeperRecolorSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/HiveKeeperRecolorSet/DA_PurchasableOffer_HiveKeeperRecolorSet", "DA_PurchasableOffer_HiveKeeperRecolorSet", null, 2),
        new("DA_PurchasableOffer_HivekeeperSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/HivekeeperSet/DA_PurchasableOffer_HivekeeperSet", "DA_PurchasableOffer_HivekeeperSet", null, 2),
        new("DA_PurchasableOffer_HornetHunter", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/HornetHunter/DA_PurchasableOffer_HornetHunter", "DA_PurchasableOffer_HornetHunter", null, 2),
    ];

    public static IReadOnlyList<UiMetaDataBatch29UiOfferEntry> UiOfferEntries { get; } =
    [
        new("DA_UIMetadata_PurchasableOffer_StoreBundle_FlickeringFlamesPremiumPass", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/FlickeringFlamesPremiumPass/DA_UIMetadata_PurchasableOffer_StoreBundle_FlickeringFlamesPremiumPass", "UIPurchasableOfferMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_BattlePass.ST_BattlePass", "ID_BATTLEPASS_CARD_FLICKERING_FLAMES_HEADER_PREMIUM", null), null, "/Game/Pioneer/UI/Assets/Images/Battlepass/RewardPass/2_09/Thumbnails/T_UI_RP_FlickeringFlame_01_Thumbnail.T_UI_RP_FlickeringFlame_01_Thumbnail", null, null, null, "/Game/Pioneer/UI/Assets/Images/Battlepass/RewardPass/2_09/Thumbnails/T_UI_RP_FlickeringFlame_01_Thumbnail.T_UI_RP_FlickeringFlame_01_Thumbnail", null, 6),
        new("DA_UIMetadata_PurchasableOffer_StoreBundle_ForestRangerSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/ForestRangerSet/DA_UIMetadata_PurchasableOffer_StoreBundle_ForestRangerSet", "UIPurchasableOfferMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLEOFFER_STOREBUNDLE_FORESTRANGERSET", null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLEOFFER_STOREBUNDLE_FORESTRANGERSET_DESCRIPTION", null), "/Game/Pioneer/UI/Assets/Store_2/Store_2_Thumbnails/T_UI_StoreTile_Chap_9_16_Thumbnail.T_UI_StoreTile_Chap_9_16_Thumbnail", null, "/Game/Pioneer/UI/Assets/Store_2/Bundles_Outfit/T_UI_StoreTile_Chap_9_16.T_UI_StoreTile_Chap_9_16", null, "/Game/Pioneer/UI/Assets/Store_2/Store_2_Thumbnails/T_UI_StoreTile_Chap_9_16_Thumbnail.T_UI_StoreTile_Chap_9_16_Thumbnail", null, 6),
        new("DA_UIMetadata_PurchasableOffer_StoreBundle_FrozenTrailDlc", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/FrozenTrailDlc/DA_UIMetadata_PurchasableOffer_StoreBundle_FrozenTrailDlc", "UIPurchasableOfferMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLEOFFER_STOREBUNDLE_FROZENTRAILDLC", null), null, "/Game/Pioneer/UI/Assets/Store_2/Bundles_DLC/T_UI_StoreTile_Renzo_1x1_DLC.T_UI_StoreTile_Renzo_1x1_DLC", "/Game/Pioneer/UI/Assets/Store_2/Bundles_DLC/T_UI_StoreTile_Renzo_1x1_DLC.T_UI_StoreTile_Renzo_1x1_DLC", "/Game/Pioneer/UI/Assets/Store_2/Bundles_DLC/T_UI_StoreTile_Renzo_9_16_DLC.T_UI_StoreTile_Renzo_9_16_DLC", "/Game/Pioneer/UI/Assets/Store_2/Bundles_DLC/T_UI_StoreTile_Renzo_16_9_DLC.T_UI_StoreTile_Renzo_16_9_DLC", "/Game/Pioneer/UI/Assets/Store_2/Store_2_Thumbnails/T_UI_StoreTile_Renzo_9_16_DLC_Thumbnail.T_UI_StoreTile_Renzo_9_16_DLC_Thumbnail", "/Game/Pioneer/UI/Assets/Images/Battlepass/RewardPass/2_00/T_UI_Store_RP_ComparisonBG_16-9_3840x2160_FrozenTrail_RightElement.T_UI_Store_RP_ComparisonBG_16-9_3840x2160_FrozenTrail_RightElement", 6),
        new("DA_UIMetadata_PurchasableOffer_StoreBundle_GearshiftSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/GearshiftSet/DA_UIMetadata_PurchasableOffer_StoreBundle_GearshiftSet", "UIPurchasableOfferMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLEOFFER_STOREBUNDLE_GEARSHIFTERSET", null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLEOFFER_STOREBUNDLE_GEARSHIFTERSET_DESCRIPTION", null), "/Game/Pioneer/UI/Assets/Store_2/Store_2_Thumbnails/T_UI_StoreTile_Gearshifter_9_16_Thumbnail.T_UI_StoreTile_Gearshifter_9_16_Thumbnail", null, "/Game/Pioneer/UI/Assets/Store_2/Bundles_Outfit/T_UI_StoreTile_Gearshifter_9_16.T_UI_StoreTile_Gearshifter_9_16", null, "/Game/Pioneer/UI/Assets/Store_2/Store_2_Thumbnails/T_UI_StoreTile_Gearshifter_9_16_Thumbnail.T_UI_StoreTile_Gearshifter_9_16_Thumbnail", null, 6),
        new("DA_UIMetadata_PurchasableOffer_StoreBundle_GildedDrifcoatSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/GildedDrifcoatSet/DA_UIMetadata_PurchasableOffer_StoreBundle_GildedDrifcoatSet", "UIPurchasableOfferMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLEOFFER_STOREBUNDLE_GILDEDDRIFCOATSET", null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLEOFFER_STOREBUNDLE_GILDEDDRIFCOATSET_DESCRIPTION", null), "/Game/Pioneer/UI/Assets/Store_2/Store_2_Thumbnails/T_UI_StoreTile_Driftcoat_9_16_Thumbnail.T_UI_StoreTile_Driftcoat_9_16_Thumbnail", null, "/Game/Pioneer/UI/Assets/Store_2/Bundles_Outfit/T_UI_StoreTile_Driftcoat_9_16.T_UI_StoreTile_Driftcoat_9_16", null, "/Game/Pioneer/UI/Assets/Store_2/Store_2_Thumbnails/T_UI_StoreTile_Driftcoat_9_16_Thumbnail.T_UI_StoreTile_Driftcoat_9_16_Thumbnail", null, 6),
        new("DA_UIMetadata_PurchasableOffer_StoreBundle_HiveKeeperRecolorSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/HiveKeeperRecolorSet/DA_UIMetadata_PurchasableOffer_StoreBundle_HiveKeeperRecolorSet", "UIPurchasableOfferMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLEOFFER_STOREBUNDLE_HIVEKEEPERSET", null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLEOFFER_STOREBUNDLE_HIVEKEEPERSET_DESCRIPTION", null), "/Game/Pioneer/UI/Assets/Store_2/Store_2_Thumbnails/T_UI_StoreTile_HiveKeeper_Recolor_9_16_Thumbnail.T_UI_StoreTile_HiveKeeper_Recolor_9_16_Thumbnail", null, "/Game/Pioneer/UI/Assets/Store_2/Bundles_Outfit/T_UI_StoreTile_HiveKeeper_Recolor_9_16.T_UI_StoreTile_HiveKeeper_Recolor_9_16", null, "/Game/Pioneer/UI/Assets/Store_2/Store_2_Thumbnails/T_UI_StoreTile_HiveKeeper_Recolor_9_16_Thumbnail.T_UI_StoreTile_HiveKeeper_Recolor_9_16_Thumbnail", null, 6),
        new("DA_UIMetadata_PurchasableOffer_StoreBundle_HivekeeperSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/HivekeeperSet/DA_UIMetadata_PurchasableOffer_StoreBundle_HivekeeperSet", "UIPurchasableOfferMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLEOFFER_STOREBUNDLE_HIVEKEEPERSET", null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLEOFFER_STOREBUNDLE_HIVEKEEPERSET_DESCRIPTION", null), "/Game/Pioneer/UI/Assets/Store_2/Store_2_Thumbnails/T_UI_StoreTile_Boonie_9_16_Thumbnail.T_UI_StoreTile_Boonie_9_16_Thumbnail", null, "/Game/Pioneer/UI/Assets/Store_2/Bundles_Outfit/T_UI_StoreTile_Boonie_9_16.T_UI_StoreTile_Boonie_9_16", null, "/Game/Pioneer/UI/Assets/Store_2/Store_2_Thumbnails/T_UI_StoreTile_Boonie_9_16_Thumbnail.T_UI_StoreTile_Boonie_9_16_Thumbnail", null, 6),
        new("DA_UIMetadata_PurchasableOffer_StoreBundle_HornetHunter", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/HornetHunter/DA_UIMetadata_PurchasableOffer_StoreBundle_HornetHunter", "UIPurchasableOfferMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLE_BUNDLE_THEHORNETHUNTERSET", null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLE_BUNDLE_THEHORNETHUNTERSET_DESC", null), "/Game/Pioneer/UI/Assets/Store_2/Store_2_Thumbnails/T_UI_StoreTile_HornetHunter_9_16_Thumbnail.T_UI_StoreTile_HornetHunter_9_16_Thumbnail", "/Game/Pioneer/UI/Assets/Store/Bundles/T_UI_Store_Bundle_HornetHunter_1x1.T_UI_Store_Bundle_HornetHunter_1x1", "/Game/Pioneer/UI/Assets/Store_2/Bundles_Outfit/T_UI_StoreTile_HornetHunter_9_16.T_UI_StoreTile_HornetHunter_9_16", "/Game/Pioneer/UI/Assets/Store_2/Bundles_Outfit/16_9/T_UI_StoreTile_HornetHunter_16_9.T_UI_StoreTile_HornetHunter_16_9", "/Game/Pioneer/UI/Assets/Store_2/Store_2_Thumbnails/T_UI_StoreTile_HornetHunter_9_16_Thumbnail.T_UI_StoreTile_HornetHunter_9_16_Thumbnail", null, 6),
    ];

    public static IReadOnlyList<UiMetaDataBatch29UndecodedExportEntry> UndecodedExports { get; } =
    [
        new("DA_UIMetadata_PurchasableOffer_StoreBundle_FlickeringFlamesPremiumPass", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/FlickeringFlamesPremiumPass/DA_UIMetadata_PurchasableOffer_StoreBundle_FlickeringFlamesPremiumPass", "DA_UIMetadata_PurchasableOffer_StoreBundle_FlickeringFlamesPremiumPass", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetadata_PurchasableOffer_StoreBundle_ForestRangerSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/ForestRangerSet/DA_UIMetadata_PurchasableOffer_StoreBundle_ForestRangerSet", "DA_UIMetadata_PurchasableOffer_StoreBundle_ForestRangerSet", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetadata_PurchasableOffer_StoreBundle_FrozenTrailDlc", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/FrozenTrailDlc/DA_UIMetadata_PurchasableOffer_StoreBundle_FrozenTrailDlc", "DA_UIMetadata_PurchasableOffer_StoreBundle_FrozenTrailDlc", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetadata_PurchasableOffer_StoreBundle_GearshiftSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/GearshiftSet/DA_UIMetadata_PurchasableOffer_StoreBundle_GearshiftSet", "DA_UIMetadata_PurchasableOffer_StoreBundle_GearshiftSet", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetadata_PurchasableOffer_StoreBundle_GildedDrifcoatSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/GildedDrifcoatSet/DA_UIMetadata_PurchasableOffer_StoreBundle_GildedDrifcoatSet", "DA_UIMetadata_PurchasableOffer_StoreBundle_GildedDrifcoatSet", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetadata_PurchasableOffer_StoreBundle_HiveKeeperRecolorSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/HiveKeeperRecolorSet/DA_UIMetadata_PurchasableOffer_StoreBundle_HiveKeeperRecolorSet", "DA_UIMetadata_PurchasableOffer_StoreBundle_HiveKeeperRecolorSet", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetadata_PurchasableOffer_StoreBundle_HivekeeperSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/HivekeeperSet/DA_UIMetadata_PurchasableOffer_StoreBundle_HivekeeperSet", "DA_UIMetadata_PurchasableOffer_StoreBundle_HivekeeperSet", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetadata_PurchasableOffer_StoreBundle_HornetHunter", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/HornetHunter/DA_UIMetadata_PurchasableOffer_StoreBundle_HornetHunter", "DA_UIMetadata_PurchasableOffer_StoreBundle_HornetHunter", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
    ];
}
