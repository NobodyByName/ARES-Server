namespace Ares.Structs.Game.Inventory;

/// <summary>
/// Extracted localization entry preserving empty source strings as <see langword="null"/>.
/// </summary>
public sealed record UiMetaDataBatch23LocalizationEntry(
    string? History,
    string? Namespace,
    string? Key,
    string? Source);

/// <summary>
/// Extracted <c>DA_Persistence_PurchasableOffer_*</c> export from <c>/Game/Pioneer/UI/MetaData/</c>.
/// </summary>
public sealed record UiMetaDataBatch23PersistenceEntry(
    string AssetName,
    string PackagePath,
    string ExportName,
    string? IdentifierTagName,
    int AssetId);

/// <summary>
/// Extracted <c>DA_PurchasableOffer_*</c> export from <c>/Game/Pioneer/UI/MetaData/</c>.
/// </summary>
public sealed record UiMetaDataBatch23OfferEntry(
    string AssetName,
    string PackagePath,
    string ExportName,
    string? PersistenceDataAsset,
    int DevelopmentAvailability);

/// <summary>
/// Extracted <c>UIPurchasableOfferMetaDataItem_*</c> export from <c>/Game/Pioneer/UI/MetaData/</c>.
/// </summary>
public sealed record UiMetaDataBatch23UiOfferEntry(
    string AssetName,
    string PackagePath,
    string ExportName,
    string? PersistenceDataAsset,
    UiMetaDataBatch23LocalizationEntry? OfferTitle,
    UiMetaDataBatch23LocalizationEntry? OfferDescription,
    string? OfferImagePath,
    string? OfferImage9x16Path,
    string? OfferImageThumbnailPath,
    int OfferType);

/// <summary>
/// Undecoded outer <c>UIMetaDataAsset</c> export preserved with <see langword="null"/> properties.
/// </summary>
public sealed record UiMetaDataBatch23UndecodedExportEntry(
    string AssetName,
    string PackagePath,
    string ExportName,
    int SerialSize,
    string SchemaStatus,
    string? Properties);

/// <summary>
/// Verified catalog for extracted batch 23 from <c>/Game/Pioneer/UI/MetaData/</c> (25 packages / 33 exports).
/// </summary>
public static class UiMetaDataBatch23Catalog
{
    public const int PackageCount = 25;
    public const int ExportCount = 33;
    public const int CompleteExportCount = 25;
    public const int UndecodedExportCount = 8;

    public static IReadOnlyList<UiMetaDataBatch23PersistenceEntry> PersistenceEntries { get; } =
    [
        new("DA_Persistence_PurchasableOffer_Skin_Backpack_TechBag1", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Store/Backpacks/TechBag/DA_Persistence_PurchasableOffer_Skin_Backpack_TechBag1", "DA_Persistence_PurchasableOffer_Skin_Backpack_TechBag1", "Online.PurchasableOffer.Skin.Backpack.TechBag.TechBag1", 338229996),
        new("DA_Persistence_PurchasableOffer_Skin_Backpack_TreasureChest1", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Store/Backpacks/TreasureChest/DA_Persistence_PurchasableOffer_Skin_Backpack_TreasureChest1", "DA_Persistence_PurchasableOffer_Skin_Backpack_TreasureChest1", "Online.PurchasableOffer.Skin.Backpack.TreasureChest.TreasureChest1", -174058312),
        new("DA_Persistence_PurchasableOffer_Skin_Backpack_Urn1", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Store/Backpacks/Urn/DA_Persistence_PurchasableOffer_Skin_Backpack_Urn1", "DA_Persistence_PurchasableOffer_Skin_Backpack_Urn1", "Online.PurchasableOffer.Skin.Backpack.Urn.Urn1", 1029449946),
        new("DA_Persistence_PurchasableOffer_Skin_Backpack_Utility1", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Store/Backpacks/Utility/DA_Persistence_PurchasableOffer_Skin_Backpack_Utility1", "DA_Persistence_PurchasableOffer_Skin_Backpack_Utility1", "Online.PurchasableOffer.Skin.Backpack.Utility.Utility1", -2112257047),
        new("DA_Persistence_PurchasableOffer_Bundle_Wayfarer", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Store/Bundles/Wayfarer/DA_Persistence_PurchasableOffer_Bundle_Wayfarer", "DA_Persistence_PurchasableOffer_Bundle_Wayfarer", "Online.PurchasableOffer.Bundle.Wayfarer", 1465339041),
        new("DA_Persistence_PurchasableOffer_Skin_AbandonedAstronaut_WhiteCamo", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Store/Skins/AbandonedAstronaut/DA_Persistence_PurchasableOffer_Skin_AbandonedAstronaut_WhiteCamo", "DA_Persistence_PurchasableOffer_Skin_AbandonedAstronaut_WhiteCamo", "Online.PurchasableOffer.Skin.AbandonedAstronaut.AbandonedAstronaut1", -20714549),
        new("DA_Persistence_PurchasableOffer_Skin_Cosmonaut_White", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Store/Skins/Cosmonaut/DA_Persistence_PurchasableOffer_Skin_Cosmonaut_White", "DA_Persistence_PurchasableOffer_Skin_Cosmonaut_White", "Online.PurchasableOffer.Skin.Cosmonaut.Cosmonaut1", 1952790778),
        new("DA_Persistence_PurchasableOffer_Skin_CowboyMissionary_YellowGreen", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Store/Skins/CowboyMissionary/DA_Persistence_PurchasableOffer_Skin_CowboyMissionary_YellowGreen", "DA_Persistence_PurchasableOffer_Skin_CowboyMissionary_YellowGreen", "Online.PurchasableOffer.Skin.CowboyMissionary.CowboyMissionary1", -138902890),
        new("DA_Persistence_PurchasableOffer_Skin_DeepSeaDiver_Copper", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Store/Skins/DeepSeaDiver/DA_Persistence_PurchasableOffer_Skin_DeepSeaDiver_Copper", "DA_Persistence_PurchasableOffer_Skin_DeepSeaDiver_Copper", "Online.PurchasableOffer.Skin.DeepSeaDiver.DeepSeaDiver1", 335647597),
    ];

    public static IReadOnlyList<UiMetaDataBatch23OfferEntry> OfferEntries { get; } =
    [
        new("DA_PurchasableOffer_Skin_Backpack_TechBag1", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Store/Backpacks/TechBag/DA_PurchasableOffer_Skin_Backpack_TechBag1", "DA_PurchasableOffer_Skin_Backpack_TechBag1", null, 2),
        new("DA_PurchasableOffer_Skin_Backpack_TreasureChest1", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Store/Backpacks/TreasureChest/DA_PurchasableOffer_Skin_Backpack_TreasureChest1", "DA_PurchasableOffer_Skin_Backpack_TreasureChest1", null, 2),
        new("DA_PurchasableOffer_Skin_Backpack_Urn1", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Store/Backpacks/Urn/DA_PurchasableOffer_Skin_Backpack_Urn1", "DA_PurchasableOffer_Skin_Backpack_Urn1", null, 2),
        new("DA_PurchasableOffer_Skin_Backpack_Utility1", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Store/Backpacks/Utility/DA_PurchasableOffer_Skin_Backpack_Utility1", "DA_PurchasableOffer_Skin_Backpack_Utility1", null, 2),
        new("DA_PurchasableOffer_Bundle_Wayfarer", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Store/Bundles/Wayfarer/DA_PurchasableOffer_Bundle_Wayfarer", "DA_PurchasableOffer_Bundle_Wayfarer", null, 2),
        new("DA_PurchasableOffer_Skin_AbandonedAstronaut_WhiteCamo", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Store/Skins/AbandonedAstronaut/DA_PurchasableOffer_Skin_AbandonedAstronaut_WhiteCamo", "DA_PurchasableOffer_Skin_AbandonedAstronaut_WhiteCamo", null, 2),
        new("DA_PurchasableOffer_Skin_Cosmonaut_White", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Store/Skins/Cosmonaut/DA_PurchasableOffer_Skin_Cosmonaut_White", "DA_PurchasableOffer_Skin_Cosmonaut_White", null, 2),
        new("DA_PurchasableOffer_Skin_CowboyMissionary_YellowGreen", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Store/Skins/CowboyMissionary/DA_PurchasableOffer_Skin_CowboyMissionary_YellowGreen", "DA_PurchasableOffer_Skin_CowboyMissionary_YellowGreen", null, 2),
    ];

    public static IReadOnlyList<UiMetaDataBatch23UiOfferEntry> UiOfferEntries { get; } =
    [
        new("DA_UIMetaData_PurchasableOffer_Skin_Backpack_TechBag1", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Store/Backpacks/TechBag/DA_UIMetaData_PurchasableOffer_Skin_Backpack_TechBag1", "UIPurchasableOfferMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLEOFFER_SKIN_BACKPACK_TECHBAG", null), null, "/Game/Pioneer/Items/Characters/Skins/BackpackContainer/TechBag/T_UI_BackpackContainer_TechBag.T_UI_BackpackContainer_TechBag", null, null, 1),
        new("DA_UIMetaData_PurchasableOffer_Skin_Backpack_TreasureChest1", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Store/Backpacks/TreasureChest/DA_UIMetaData_PurchasableOffer_Skin_Backpack_TreasureChest1", "UIPurchasableOfferMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLEOFFER_SKIN_BACKPACK_TREASURECHEST", null), null, "/Game/Pioneer/Items/Characters/Skins/BackpackContainer/TreasureChest/T_UI_BackpackContainer_TreasureChest.T_UI_BackpackContainer_TreasureChest", null, null, 1),
        new("DA_UIMetaData_PurchasableOffer_Skin_Backpack_Urn1", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Store/Backpacks/Urn/DA_UIMetaData_PurchasableOffer_Skin_Backpack_Urn1", "UIPurchasableOfferMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLEOFFER_SKIN_BACKPACK_URN", null), null, "/Game/Pioneer/Items/Characters/Skins/BackpackContainer/Urn/T_UI_BackpackContainer_Urn.T_UI_BackpackContainer_Urn", null, null, 1),
        new("DA_UIMetaData_PurchasableOffer_Skin_Backpack_Utility1", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Store/Backpacks/Utility/DA_UIMetaData_PurchasableOffer_Skin_Backpack_Utility1", "UIPurchasableOfferMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLEOFFER_SKIN_BACKPACK_UTILITY", null), null, "/Game/Pioneer/Items/Characters/Skins/BackpackContainer/Utility/T_UI_BackpackContainer_Utility.T_UI_BackpackContainer_Utility", null, null, 1),
        new("DA_UIMetaData_PurchasableOffer_Bundle_Wayfarer", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Store/Bundles/Wayfarer/DA_UIMetaData_PurchasableOffer_Bundle_Wayfarer", "UIPurchasableOfferMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLEOFFER_BUNDLE_WAYFARER", null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLEOFFER_STOREBUNDLE_MIRAGESET_DESCRIPTION", null), "/Game/Pioneer/UI/Assets/Store_2/Store_2_Thumbnails/T_UI_StoreTile_Mirage_9_16_Thumbnail.T_UI_StoreTile_Mirage_9_16_Thumbnail", "/Game/Pioneer/UI/Assets/Store_2/Bundles_Outfit/T_UI_StoreTile_Mirage_9_16.T_UI_StoreTile_Mirage_9_16", "/Game/Pioneer/UI/Assets/Store_2/Store_2_Thumbnails/T_UI_StoreTile_Mirage_9_16_Thumbnail.T_UI_StoreTile_Mirage_9_16_Thumbnail", 6),
        new("DA_UIMetaData_PurchasableOffer_Skin_AbandonedAstronaut_WhiteCamo", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Store/Skins/AbandonedAstronaut/DA_UIMetaData_PurchasableOffer_Skin_AbandonedAstronaut_WhiteCamo", "UIPurchasableOfferMetaDataItem_1", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLEOFFER_SKIN_ABANDONEDASTRONAUT", null), null, "/Game/Pioneer/Items/Characters/Skins/Outfit/AbandonedAstronaut/T_UI_Outfit_AbandonedAstronaut.T_UI_Outfit_AbandonedAstronaut", null, null, 1),
        new("DA_UIMetaData_PurchasableOffer_Skin_Cosmonaut_White", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Store/Skins/Cosmonaut/DA_UIMetaData_PurchasableOffer_Skin_Cosmonaut_White", "UIPurchasableOfferMetaDataItem_1", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLEOFFER_SKIN_COSMONAUT", null), null, "/Game/Pioneer/Items/Characters/Skins/Outfit/Cosmonaut/T_UI_Outfit_Cosmonaut.T_UI_Outfit_Cosmonaut", null, null, 1),
        new("DA_UIMetaData_PurchasableOffer_Skin_CowboyMissionary_YellowGreen", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Store/Skins/CowboyMissionary/DA_UIMetaData_PurchasableOffer_Skin_CowboyMissionary_YellowGreen", "UIPurchasableOfferMetaDataItem_1", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLEOFFER_SKIN_COWBOYMISSIONARY", null), null, "/Game/Pioneer/Items/Characters/Skins/Outfit/CowboyMissionary/T_UI_Outfit_CowboyMissionary.T_UI_Outfit_CowboyMissionary", null, null, 1),
    ];

    public static IReadOnlyList<UiMetaDataBatch23UndecodedExportEntry> UndecodedExports { get; } =
    [
        new("DA_UIMetaData_PurchasableOffer_Skin_Backpack_TechBag1", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Store/Backpacks/TechBag/DA_UIMetaData_PurchasableOffer_Skin_Backpack_TechBag1", "DA_UIMetaData_PurchasableOffer_Skin_Backpack_TechBag1", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetaData_PurchasableOffer_Skin_Backpack_TreasureChest1", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Store/Backpacks/TreasureChest/DA_UIMetaData_PurchasableOffer_Skin_Backpack_TreasureChest1", "DA_UIMetaData_PurchasableOffer_Skin_Backpack_TreasureChest1", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetaData_PurchasableOffer_Skin_Backpack_Urn1", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Store/Backpacks/Urn/DA_UIMetaData_PurchasableOffer_Skin_Backpack_Urn1", "DA_UIMetaData_PurchasableOffer_Skin_Backpack_Urn1", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetaData_PurchasableOffer_Skin_Backpack_Utility1", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Store/Backpacks/Utility/DA_UIMetaData_PurchasableOffer_Skin_Backpack_Utility1", "DA_UIMetaData_PurchasableOffer_Skin_Backpack_Utility1", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetaData_PurchasableOffer_Bundle_Wayfarer", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Store/Bundles/Wayfarer/DA_UIMetaData_PurchasableOffer_Bundle_Wayfarer", "DA_UIMetaData_PurchasableOffer_Bundle_Wayfarer", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetaData_PurchasableOffer_Skin_AbandonedAstronaut_WhiteCamo", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Store/Skins/AbandonedAstronaut/DA_UIMetaData_PurchasableOffer_Skin_AbandonedAstronaut_WhiteCamo", "DA_UIMetaData_PurchasableOffer_Skin_AbandonedAstronaut_WhiteCamo", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetaData_PurchasableOffer_Skin_Cosmonaut_White", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Store/Skins/Cosmonaut/DA_UIMetaData_PurchasableOffer_Skin_Cosmonaut_White", "DA_UIMetaData_PurchasableOffer_Skin_Cosmonaut_White", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetaData_PurchasableOffer_Skin_CowboyMissionary_YellowGreen", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Store/Skins/CowboyMissionary/DA_UIMetaData_PurchasableOffer_Skin_CowboyMissionary_YellowGreen", "DA_UIMetaData_PurchasableOffer_Skin_CowboyMissionary_YellowGreen", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
    ];
}
