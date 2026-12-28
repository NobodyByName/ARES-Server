namespace Ares.Structs.Game.Inventory;

/// <summary>
/// Extracted localization entry preserving empty source strings as <see langword="null"/>.
/// </summary>
public sealed record UiMetaDataBatch34LocalizationEntry(
    string? History,
    string? Namespace,
    string? Key,
    string? Source);

/// <summary>
/// Extracted <c>DA_Persistence_PurchasableOffer_*</c> export from <c>/Game/Pioneer/UI/MetaData/</c>.
/// </summary>
public sealed record UiMetaDataBatch34PersistenceEntry(
    string AssetName,
    string PackagePath,
    string ExportName,
    string? IdentifierTagName,
    int AssetId);

/// <summary>
/// Extracted <c>DA_PurchasableOffer_*</c> export from <c>/Game/Pioneer/UI/MetaData/</c>.
/// </summary>
public sealed record UiMetaDataBatch34OfferEntry(
    string AssetName,
    string PackagePath,
    string ExportName,
    string? PersistenceDataAsset,
    int DevelopmentAvailability);

/// <summary>
/// Extracted <c>UIPurchasableOfferMetaDataItem_*</c> export from <c>/Game/Pioneer/UI/MetaData/</c>.
/// </summary>
public sealed record UiMetaDataBatch34UiOfferEntry(
    string AssetName,
    string PackagePath,
    string ExportName,
    string? PersistenceDataAsset,
    UiMetaDataBatch34LocalizationEntry? OfferTitle,
    UiMetaDataBatch34LocalizationEntry? OfferDescription,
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
public sealed record UiMetaDataBatch34UndecodedExportEntry(
    string AssetName,
    string PackagePath,
    string ExportName,
    int SerialSize,
    string SchemaStatus,
    string? Properties);

/// <summary>
/// Verified catalog for extracted batch 34 from <c>/Game/Pioneer/UI/MetaData/</c> (25 packages / 34 exports).
/// </summary>
public static class UiMetaDataBatch34Catalog
{
    public const int PackageCount = 25;
    public const int ExportCount = 34;
    public const int CompleteExportCount = 25;
    public const int UndecodedExportCount = 9;

    public static IReadOnlyList<UiMetaDataBatch34PersistenceEntry> PersistenceEntries { get; } =
    [
        new("DA_Persistence_PurchasableOffer_StoreBundle_RemnantStencilSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/RemnantStencilSet/DA_Persistence_PurchasableOffer_StoreBundle_RemnantStencilSet", "DA_Persistence_PurchasableOffer_StoreBundle_RemnantStencilSet", "Online.PurchasableOffer.StoreBundle.RemnantStencilSet", 559909891),
        new("DA_Persistence_PurchasableOffer_StoreBundle_RenegadeMoonSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/RenegadeMoonSet/DA_Persistence_PurchasableOffer_StoreBundle_RenegadeMoonSet", "DA_Persistence_PurchasableOffer_StoreBundle_RenegadeMoonSet", "Online.PurchasableOffer.StoreBundle.RenegadeMoonSet", 227219154),
        new("DA_Persistence_PurchasableOffer_StoreBundle_RiotSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/RiotSet/DA_Persistence_PurchasableOffer_StoreBundle_RiotSet", "DA_Persistence_PurchasableOffer_StoreBundle_RiotSet", "Online.PurchasableOffer.StoreBundle.RiotSet", 617861629),
        new("DA_Persistence_PurchasableOffer_StoreBundle_RiotSledgeHammerSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/RiotSledgeHammerSet/DA_Persistence_PurchasableOffer_StoreBundle_RiotSledgeHammerSet", "DA_Persistence_PurchasableOffer_StoreBundle_RiotSledgeHammerSet", "Online.PurchasableOffer.StoreBundle.RiotSledgeHammerSet", -633203200),
        new("DA_Persistence_PurchasableOffer_StoreBundle_Riposta", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/Riposta/DA_Persistence_PurchasableOffer_StoreBundle_Riposta", "DA_Persistence_PurchasableOffer_StoreBundle_Riposta", "Online.PurchasableOffer.StoreBundle.Riposta", 1919414921),
        new("DA_Persistence_PurchasableOffer_StoreBundle_RipostaRecolorSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/RipostaRecolorSet/DA_Persistence_PurchasableOffer_StoreBundle_RipostaRecolorSet", "DA_Persistence_PurchasableOffer_StoreBundle_RipostaRecolorSet", "Online.PurchasableOffer.StoreBundle.RipostaRecolorSet", 1079659455),
        new("DA_Persistence_PurchasableOffer_StoreBundle_RoamerSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/RoamerSet/DA_Persistence_PurchasableOffer_StoreBundle_RoamerSet", "DA_Persistence_PurchasableOffer_StoreBundle_RoamerSet", "Online.PurchasableOffer.StoreBundle.RoamerSet", 452968806),
        new("DA_Persistence_PurchasableOffer_StoreBundle_RogueHawkSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/RogueHawkSet/DA_Persistence_PurchasableOffer_StoreBundle_RogueHawkSet", "DA_Persistence_PurchasableOffer_StoreBundle_RogueHawkSet", "Online.PurchasableOffer.StoreBundle.RogueHawkSet", 386538697),
    ];

    public static IReadOnlyList<UiMetaDataBatch34OfferEntry> OfferEntries { get; } =
    [
        new("DA_PurchasableOffer_RemnantStencilSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/RemnantStencilSet/DA_PurchasableOffer_RemnantStencilSet", "DA_PurchasableOffer_RemnantStencilSet", null, 2),
        new("DA_PurchasableOffer_RenegadeMoonSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/RenegadeMoonSet/DA_PurchasableOffer_RenegadeMoonSet", "DA_PurchasableOffer_RenegadeMoonSet", null, 2),
        new("DA_PurchasableOffer_RiotSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/RiotSet/DA_PurchasableOffer_RiotSet", "DA_PurchasableOffer_RiotSet", null, 2),
        new("DA_PurchasableOffer_RiotSledgeHammerSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/RiotSledgeHammerSet/DA_PurchasableOffer_RiotSledgeHammerSet", "DA_PurchasableOffer_RiotSledgeHammerSet", null, 2),
        new("DA_PurchasableOffer_Riposta", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/Riposta/DA_PurchasableOffer_Riposta", "DA_PurchasableOffer_Riposta", null, 2),
        new("DA_PurchasableOffer_RipostaRecolorSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/RipostaRecolorSet/DA_PurchasableOffer_RipostaRecolorSet", "DA_PurchasableOffer_RipostaRecolorSet", null, 2),
        new("DA_PurchasableOffer_RoamerSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/RoamerSet/DA_PurchasableOffer_RoamerSet", "DA_PurchasableOffer_RoamerSet", null, 2),
        new("DA_PurchasableOffer_RogueHawkSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/RogueHawkSet/DA_PurchasableOffer_RogueHawkSet", "DA_PurchasableOffer_RogueHawkSet", null, 2),
    ];

    public static IReadOnlyList<UiMetaDataBatch34UiOfferEntry> UiOfferEntries { get; } =
    [
        new("DA_UIMetadata_PurchasableOffer_StoreBundle_ReaverSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/ReaverSet/DA_UIMetadata_PurchasableOffer_StoreBundle_ReaverSet", "UIPurchasableOfferMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLE_BUNDLE_THEREAVERSET", null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLE_BUNDLE_THEREAVERSET_DESC", null), "/Game/Pioneer/UI/Assets/Store_2/Bundles_DLC/T_UI_StoreTile_Reaver_1x1_DLC.T_UI_StoreTile_Reaver_1x1_DLC", "/Game/Pioneer/UI/Assets/Store_2/Bundles_DLC/T_UI_StoreTile_Reaver_1x1_DLC.T_UI_StoreTile_Reaver_1x1_DLC", "/Game/Pioneer/UI/Assets/Store_2/Bundles_DLC/T_UI_StoreTile_Reaver_9_16_DLC.T_UI_StoreTile_Reaver_9_16_DLC", "/Game/Pioneer/UI/Assets/Store_2/Bundles_DLC/T_UI_StoreTile_Reaver_16_9_DLC.T_UI_StoreTile_Reaver_16_9_DLC", "/Game/Pioneer/UI/Assets/Store_2/Store_2_Thumbnails/T_UI_StoreTile_Reaver_9_16_DLC_Thumbnail.T_UI_StoreTile_Reaver_9_16_DLC_Thumbnail", null, 6),
        new("DA_UIMetadata_PurchasableOffer_StoreBundle_RemnantStencilSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/RemnantStencilSet/DA_UIMetadata_PurchasableOffer_StoreBundle_RemnantStencilSet", "UIPurchasableOfferMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLE_BUNDLE_THEREMNANTSTENCILSET", null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLE_BUNDLE_THEREMNANTSTENCILSET_DESC", null), "/Game/Pioneer/UI/Assets/Store_2/Store_2_Thumbnails/T_UI_StoreTile_WS_Remnant_9_16_Thumbnail.T_UI_StoreTile_WS_Remnant_9_16_Thumbnail", null, "/Game/Pioneer/UI/Assets/Store_2/Bundles_WeaponStencils/T_UI_StoreTile_WS_Remnant_9_16.T_UI_StoreTile_WS_Remnant_9_16", "/Game/Pioneer/UI/Assets/Store_2/Bundles_WeaponStencils/16_9/T_UI_StoreTile_WS_Remnant_16_9.T_UI_StoreTile_WS_Remnant_16_9", "/Game/Pioneer/UI/Assets/Store_2/Store_2_Thumbnails/T_UI_StoreTile_WS_Remnant_9_16_Thumbnail.T_UI_StoreTile_WS_Remnant_9_16_Thumbnail", null, 6),
        new("DA_UIMetadata_PurchasableOffer_StoreBundle_RenegadeMoonSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/RenegadeMoonSet/DA_UIMetadata_PurchasableOffer_StoreBundle_RenegadeMoonSet", "UIPurchasableOfferMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLEOFFER_STOREBUNDLE_RENEGADEMOONSET", null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLEOFFER_STOREBUNDLE_RENEGADEMOONSET_DESCRIPTION", null), "/Game/Pioneer/UI/Assets/Store_2/Store_2_Thumbnails/T_UI_StoreTile_RenegadeMoon_9_16_Thumbnail.T_UI_StoreTile_RenegadeMoon_9_16_Thumbnail", null, "/Game/Pioneer/UI/Assets/Store_2/Bundles_Outfit/T_UI_StoreTile_RenegadeMoon_9_16.T_UI_StoreTile_RenegadeMoon_9_16", null, "/Game/Pioneer/UI/Assets/Store_2/Store_2_Thumbnails/T_UI_StoreTile_RenegadeMoon_9_16_Thumbnail.T_UI_StoreTile_RenegadeMoon_9_16_Thumbnail", null, 6),
        new("DA_UIMetadata_PurchasableOffer_StoreBundle_RiotSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/RiotSet/DA_UIMetadata_PurchasableOffer_StoreBundle_RiotSet", "UIPurchasableOfferMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLEOFFER_STOREBUNDLE_RIOTSET", null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLEOFFER_STOREBUNDLE_RIOTSET_DESCRIPTION", null), "/Game/Pioneer/UI/Assets/Store_2/Store_2_Thumbnails/T_UI_StoreTile_Riot_9_16_Thumbnail.T_UI_StoreTile_Riot_9_16_Thumbnail", null, "/Game/Pioneer/UI/Assets/Store_2/Bundles_Outfit/T_UI_StoreTile_Riot_9_16.T_UI_StoreTile_Riot_9_16", null, "/Game/Pioneer/UI/Assets/Store_2/Store_2_Thumbnails/T_UI_StoreTile_Riot_9_16_Thumbnail.T_UI_StoreTile_Riot_9_16_Thumbnail", null, 6),
        new("DA_UIMetadata_PurchasableOffer_StoreBundle_RiotSledgeHammerSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/RiotSledgeHammerSet/DA_UIMetadata_PurchasableOffer_StoreBundle_RiotSledgeHammerSet", "UIPurchasableOfferMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLEOFFER_BUNDLE_RAMPAGE", null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLEOFFER_BUNDLE_RAMPAGE_DESCRIPTION", null), "/Game/Pioneer/UI/Assets/Store_2/Store_2_Thumbnails/T_UI_StoreTile_RaiderTool_Sledgehammer_9_16_Thumbnail.T_UI_StoreTile_RaiderTool_Sledgehammer_9_16_Thumbnail", null, "/Game/Pioneer/UI/Assets/Store_2/Bundles_RaiderTool/T_UI_StoreTile_RaiderTool_Sledgehammer_9_16.T_UI_StoreTile_RaiderTool_Sledgehammer_9_16", null, "/Game/Pioneer/UI/Assets/Store_2/Store_2_Thumbnails/T_UI_StoreTile_RaiderTool_Sledgehammer_9_16_Thumbnail.T_UI_StoreTile_RaiderTool_Sledgehammer_9_16_Thumbnail", null, 6),
        new("DA_UIMetadata_PurchasableOffer_StoreBundle_Riposta", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/Riposta/DA_UIMetadata_PurchasableOffer_StoreBundle_Riposta", "UIPurchasableOfferMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLEOFFER_STOREBUNDLE_RIPOSTA", null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLEOFFER_STOREBUNDLE_RIPOSTA_DESCRIPTION", null), "/Game/Pioneer/UI/Assets/Store/Bundles/T_UI_Store_Bundle_Riposta_1x1.T_UI_Store_Bundle_Riposta_1x1", "/Game/Pioneer/UI/Assets/Store/Bundles/T_UI_Store_Bundle_Riposta_1x1.T_UI_Store_Bundle_Riposta_1x1", null, null, "/Game/Pioneer/UI/Assets/Store/Thumbnails/T_UI_Store_Bundle_Riposta_1x1_Thumbnail.T_UI_Store_Bundle_Riposta_1x1_Thumbnail", null, 6),
        new("DA_UIMetadata_PurchasableOffer_StoreBundle_RipostaRecolorSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/RipostaRecolorSet/DA_UIMetadata_PurchasableOffer_StoreBundle_RipostaRecolorSet", "UIPurchasableOfferMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLEOFFER_STOREBUNDLE_RIPOSTA", null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLEOFFER_STOREBUNDLE_RIPOSTA_DESCRIPTION", null), "/Game/Pioneer/UI/Assets/Store_2/Store_2_Thumbnails/T_UI_StoreTile_Riposta_Recolor_9_16_Thumbnail.T_UI_StoreTile_Riposta_Recolor_9_16_Thumbnail", null, "/Game/Pioneer/UI/Assets/Store_2/Bundles_Outfit/T_UI_StoreTile_Riposta_Recolor_9_16.T_UI_StoreTile_Riposta_Recolor_9_16", null, "/Game/Pioneer/UI/Assets/Store_2/Store_2_Thumbnails/T_UI_StoreTile_Riposta_Recolor_9_16_Thumbnail.T_UI_StoreTile_Riposta_Recolor_9_16_Thumbnail", null, 6),
        new("DA_UIMetadata_PurchasableOffer_StoreBundle_RoamerSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/RoamerSet/DA_UIMetadata_PurchasableOffer_StoreBundle_RoamerSet", "UIPurchasableOfferMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLE_BUNDLE_THELOOMERSET", null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLE_BUNDLE_THELOOMERSET_DESC", null), "/Game/Pioneer/UI/Assets/Store_2/Store_2_Thumbnails/T_UI_StoreTile_Roamer_9_16_Thumbnail.T_UI_StoreTile_Roamer_9_16_Thumbnail", null, "/Game/Pioneer/UI/Assets/Store_2/Bundles_Outfit/T_UI_StoreTile_Roamer_9_16.T_UI_StoreTile_Roamer_9_16", "/Game/Pioneer/UI/Assets/Store_2/Bundles_Outfit/16_9/T_UI_StoreTile_Roamer_16_9.T_UI_StoreTile_Roamer_16_9", "/Game/Pioneer/UI/Assets/Store_2/Store_2_Thumbnails/T_UI_StoreTile_Roamer_9_16_Thumbnail.T_UI_StoreTile_Roamer_9_16_Thumbnail", null, 6),
        new("DA_UIMetadata_PurchasableOffer_StoreBundle_RogueHawkSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/RogueHawkSet/DA_UIMetadata_PurchasableOffer_StoreBundle_RogueHawkSet", "UIPurchasableOfferMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLEOFFER_STOREBUNDLE_ROGUEHAWKSET", null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLEOFFER_STOREBUNDLE_ROGUEHAWKSET_DESCRIPTION", null), "/Game/Pioneer/UI/Assets/Store_2/Store_2_Thumbnails/T_UI_StoreTile_RogueHawk_9_16_Thumbnail.T_UI_StoreTile_RogueHawk_9_16_Thumbnail", null, "/Game/Pioneer/UI/Assets/Store_2/Bundles_Outfit/T_UI_StoreTile_RogueHawk_9_16.T_UI_StoreTile_RogueHawk_9_16", null, "/Game/Pioneer/UI/Assets/Store_2/Store_2_Thumbnails/T_UI_StoreTile_RogueHawk_9_16_Thumbnail.T_UI_StoreTile_RogueHawk_9_16_Thumbnail", null, 6),
    ];

    public static IReadOnlyList<UiMetaDataBatch34UndecodedExportEntry> UndecodedExports { get; } =
    [
        new("DA_UIMetadata_PurchasableOffer_StoreBundle_ReaverSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/ReaverSet/DA_UIMetadata_PurchasableOffer_StoreBundle_ReaverSet", "DA_UIMetadata_PurchasableOffer_StoreBundle_ReaverSet", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetadata_PurchasableOffer_StoreBundle_RemnantStencilSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/RemnantStencilSet/DA_UIMetadata_PurchasableOffer_StoreBundle_RemnantStencilSet", "DA_UIMetadata_PurchasableOffer_StoreBundle_RemnantStencilSet", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetadata_PurchasableOffer_StoreBundle_RenegadeMoonSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/RenegadeMoonSet/DA_UIMetadata_PurchasableOffer_StoreBundle_RenegadeMoonSet", "DA_UIMetadata_PurchasableOffer_StoreBundle_RenegadeMoonSet", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetadata_PurchasableOffer_StoreBundle_RiotSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/RiotSet/DA_UIMetadata_PurchasableOffer_StoreBundle_RiotSet", "DA_UIMetadata_PurchasableOffer_StoreBundle_RiotSet", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetadata_PurchasableOffer_StoreBundle_RiotSledgeHammerSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/RiotSledgeHammerSet/DA_UIMetadata_PurchasableOffer_StoreBundle_RiotSledgeHammerSet", "DA_UIMetadata_PurchasableOffer_StoreBundle_RiotSledgeHammerSet", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetadata_PurchasableOffer_StoreBundle_Riposta", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/Riposta/DA_UIMetadata_PurchasableOffer_StoreBundle_Riposta", "DA_UIMetadata_PurchasableOffer_StoreBundle_Riposta", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetadata_PurchasableOffer_StoreBundle_RipostaRecolorSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/RipostaRecolorSet/DA_UIMetadata_PurchasableOffer_StoreBundle_RipostaRecolorSet", "DA_UIMetadata_PurchasableOffer_StoreBundle_RipostaRecolorSet", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetadata_PurchasableOffer_StoreBundle_RoamerSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/RoamerSet/DA_UIMetadata_PurchasableOffer_StoreBundle_RoamerSet", "DA_UIMetadata_PurchasableOffer_StoreBundle_RoamerSet", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetadata_PurchasableOffer_StoreBundle_RogueHawkSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/RogueHawkSet/DA_UIMetadata_PurchasableOffer_StoreBundle_RogueHawkSet", "DA_UIMetadata_PurchasableOffer_StoreBundle_RogueHawkSet", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
    ];
}
