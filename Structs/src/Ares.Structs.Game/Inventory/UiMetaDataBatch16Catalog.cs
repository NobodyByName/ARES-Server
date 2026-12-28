namespace Ares.Structs.Game.Inventory;

/// <summary>
/// Extracted localization entry preserving empty source strings as <see langword="null"/>.
/// </summary>
public sealed record UiMetaDataBatch16LocalizationEntry(
    string? History,
    string? Namespace,
    string? Key,
    string? Source);

/// <summary>
/// Extracted <c>DA_Persistence_PurchasableOffer_*</c> export from <c>/Game/Pioneer/UI/MetaData/</c>.
/// </summary>
public sealed record UiMetaDataBatch16PersistenceEntry(
    string AssetName,
    string PackagePath,
    string ExportName,
    string? IdentifierTagName,
    int AssetId);

/// <summary>
/// Extracted <c>DA_PurchasableOffer_*</c> export from <c>/Game/Pioneer/UI/MetaData/</c>.
/// </summary>
public sealed record UiMetaDataBatch16OfferEntry(
    string AssetName,
    string PackagePath,
    string ExportName,
    string? PersistenceDataAsset,
    int DevelopmentAvailability);

/// <summary>
/// Extracted <c>UIPurchasableOfferMetaDataItem_0</c> export from <c>/Game/Pioneer/UI/MetaData/</c>.
/// </summary>
public sealed record UiMetaDataBatch16UiOfferEntry(
    string AssetName,
    string PackagePath,
    string ExportName,
    string? PersistenceDataAsset,
    UiMetaDataBatch16LocalizationEntry? OfferTitle,
    string? OfferImagePath,
    int OfferType);

/// <summary>
/// Undecoded outer <c>UIMetaDataAsset</c> export preserved with <see langword="null"/> properties.
/// </summary>
public sealed record UiMetaDataBatch16UndecodedExportEntry(
    string AssetName,
    string PackagePath,
    string ExportName,
    int SerialSize,
    string SchemaStatus,
    string? Properties);

/// <summary>
/// Verified catalog for extracted batch 16 from <c>/Game/Pioneer/UI/MetaData/</c> (25 packages / 34 exports).
/// </summary>
public static class UiMetaDataBatch16Catalog
{
    public const int PackageCount = 25;
    public const int ExportCount = 34;
    public const int CompleteExportCount = 25;
    public const int UndecodedExportCount = 9;

    public static IReadOnlyList<UiMetaDataBatch16PersistenceEntry> PersistenceEntries { get; } =
    [
        new("DA_Persistence_PurchasableOffer_Skin_VoyagerHeadgear", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Skin/VoyagerHeadgear/DA_Persistence_PurchasableOffer_Skin_VoyagerHeadgear", "DA_Persistence_PurchasableOffer_Skin_VoyagerHeadgear", "Online.PurchasableOffer.Skin.VoyagerHeadgear", 984139299),
        new("DA_Persistence_PurchasableOffer_Skin_VoyagerWhite", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Skin/VoyagerWhite/DA_Persistence_PurchasableOffer_Skin_VoyagerWhite", "DA_Persistence_PurchasableOffer_Skin_VoyagerWhite", "Online.PurchasableOffer.Skin.VoyagerWhite", 590355081),
        new("DA_Persistence_PurchasableOffer_SkinBundle_HikingBackpack", "/Game/Pioneer/UI/MetaData/PurchasableOffers/SkinBundles/HikingBackpack/DA_Persistence_PurchasableOffer_SkinBundle_HikingBackpack", "DA_Persistence_PurchasableOffer_SkinBundle_HikingBackpack", "Online.PurchasableOffer.SkinBundle.HikingBackpack", -1767654536),
        new("DA_Persistence_PurchasableOffer_SkinBundle_RecruitBlack", "/Game/Pioneer/UI/MetaData/PurchasableOffers/SkinBundles/RecruitBlack/DA_Persistence_PurchasableOffer_SkinBundle_RecruitBlack", "DA_Persistence_PurchasableOffer_SkinBundle_RecruitBlack", "Online.PurchasableOffer.SkinBundle.Recruit.Black", 1482194339),
        new("DA_Persistence_PurchasableOffer_SkinBundle_RecruitBlue", "/Game/Pioneer/UI/MetaData/PurchasableOffers/SkinBundles/RecruitBlue/DA_Persistence_PurchasableOffer_SkinBundle_RecruitBlue", "DA_Persistence_PurchasableOffer_SkinBundle_RecruitBlue", "Online.PurchasableOffer.SkinBundle.Recruit.Blue", -1856584650),
        new("DA_Persistence_PurchasableOffer_SkinBundle_RecruitGreen", "/Game/Pioneer/UI/MetaData/PurchasableOffers/SkinBundles/RecruitGreen/DA_Persistence_PurchasableOffer_SkinBundle_RecruitGreen", "DA_Persistence_PurchasableOffer_SkinBundle_RecruitGreen", "Online.PurchasableOffer.SkinBundle.Recruit.Green", 1760151815),
        new("DA_Persistence_PurchasableOffer_SkinBundle_RecruitOrange", "/Game/Pioneer/UI/MetaData/PurchasableOffers/SkinBundles/RecruitOrange/DA_Persistence_PurchasableOffer_SkinBundle_RecruitOrange", "DA_Persistence_PurchasableOffer_SkinBundle_RecruitOrange", "Online.PurchasableOffer.SkinBundle.Recruit.Orange", 1939516745),
        new("DA_Persistence_PurchasableOffer_SkinBundle_RecruitRedBlueGreen", "/Game/Pioneer/UI/MetaData/PurchasableOffers/SkinBundles/RecruitRedBlueGreen/DA_Persistence_PurchasableOffer_SkinBundle_RecruitRedBlueGreen", "DA_Persistence_PurchasableOffer_SkinBundle_RecruitRedBlueGreen", "Online.PurchasableOffer.SkinBundle.Recruit.RedBlueGreen", -1223068887),
    ];

    public static IReadOnlyList<UiMetaDataBatch16OfferEntry> OfferEntries { get; } =
    [
        new("DA_PurchasableOffer_VoyagerHeadgear", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Skin/VoyagerHeadgear/DA_PurchasableOffer_VoyagerHeadgear", "DA_PurchasableOffer_VoyagerHeadgear", null, 2),
        new("DA_PurchasableOffer_VoyagerWhite", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Skin/VoyagerWhite/DA_PurchasableOffer_VoyagerWhite", "DA_PurchasableOffer_VoyagerWhite", null, 2),
        new("DA_PurchasableOffer_SkinBundle_HikingBackpack", "/Game/Pioneer/UI/MetaData/PurchasableOffers/SkinBundles/HikingBackpack/DA_PurchasableOffer_SkinBundle_HikingBackpack", "DA_PurchasableOffer_SkinBundle_HikingBackpack", null, 2),
        new("DA_PurchasableOffer_SkinBundle_RecruitBlack", "/Game/Pioneer/UI/MetaData/PurchasableOffers/SkinBundles/RecruitBlack/DA_PurchasableOffer_SkinBundle_RecruitBlack", "DA_PurchasableOffer_SkinBundle_RecruitBlack", null, 2),
        new("DA_PurchasableOffer_SkinBundle_RecruitBlue", "/Game/Pioneer/UI/MetaData/PurchasableOffers/SkinBundles/RecruitBlue/DA_PurchasableOffer_SkinBundle_RecruitBlue", "DA_PurchasableOffer_SkinBundle_RecruitBlue", null, 2),
        new("DA_PurchasableOffer_SkinBundle_RecruitGreen", "/Game/Pioneer/UI/MetaData/PurchasableOffers/SkinBundles/RecruitGreen/DA_PurchasableOffer_SkinBundle_RecruitGreen", "DA_PurchasableOffer_SkinBundle_RecruitGreen", null, 2),
        new("DA_PurchasableOffer_SkinBundle_RecruitOrange", "/Game/Pioneer/UI/MetaData/PurchasableOffers/SkinBundles/RecruitOrange/DA_PurchasableOffer_SkinBundle_RecruitOrange", "DA_PurchasableOffer_SkinBundle_RecruitOrange", null, 2),
        new("DA_PurchasableOffer_SkinBundle_RecruitRedBlueGreen", "/Game/Pioneer/UI/MetaData/PurchasableOffers/SkinBundles/RecruitRedBlueGreen/DA_PurchasableOffer_SkinBundle_RecruitRedBlueGreen", "DA_PurchasableOffer_SkinBundle_RecruitRedBlueGreen", null, 2),
    ];

    public static IReadOnlyList<UiMetaDataBatch16UiOfferEntry> UiOfferEntries { get; } =
    [
        new("DA_UIMetadata_PurchasableOffer_Skin_VoyagerGreen", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Skin/VoyagerGreen/DA_UIMetadata_PurchasableOffer_Skin_VoyagerGreen", "UIPurchasableOfferMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLEOFFER_SKIN_WELDER", null), "/Game/Pioneer/UI/Assets/Images/Battlepass/Skins/PurchasableOffer_Voyager_OutfitGreen_1-2.PurchasableOffer_Voyager_OutfitGreen_1-2", 1),
        new("DA_UIMetadata_PurchasableOffer_Skin_VoyagerHeadgear", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Skin/VoyagerHeadgear/DA_UIMetadata_PurchasableOffer_Skin_VoyagerHeadgear", "UIPurchasableOfferMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLEOFFER_SKIN_WELDER", null), "/Game/Pioneer/UI/Assets/Images/Battlepass/Skins/PurchasableOffer_Voyager_Helmet_1-1.PurchasableOffer_Voyager_Helmet_1-1", 1),
        new("DA_UIMetadata_PurchasableOffer_Skin_VoyagerWhite", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Skin/VoyagerWhite/DA_UIMetadata_PurchasableOffer_Skin_VoyagerWhite", "UIPurchasableOfferMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLEOFFER_SKIN_WELDER", null), "/Game/Pioneer/UI/Assets/Images/Battlepass/Skins/PurchasableOffer_Voyager_OutfitWhite_1-2.PurchasableOffer_Voyager_OutfitWhite_1-2", 1),
        new("DA_UIMetaData_PurchasableOffer_SkinBundle_HikingBackpack", "/Game/Pioneer/UI/MetaData/PurchasableOffers/SkinBundles/HikingBackpack/DA_UIMetaData_PurchasableOffer_SkinBundle_HikingBackpack", "UIPurchasableOfferMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLE_SKINBUNDLE_HIKINGBACKPACK", null), "/Game/Pioneer/Items/Characters/Skins/BackpackContainer/HikingBag/T_UI_BackpackContainer_HikingBag.T_UI_BackpackContainer_HikingBag", 1),
        new("DA_UIMetaData_PurchasableOffer_SkinBundle_RecruitBlack", "/Game/Pioneer/UI/MetaData/PurchasableOffers/SkinBundles/RecruitBlack/DA_UIMetaData_PurchasableOffer_SkinBundle_RecruitBlack", "UIPurchasableOfferMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLE_SKINBUNDLE_RECRUIT_BLACK", null), "/Game/Pioneer/UI/Assets/Images/Battlepass/Skins/Recruit_BlackWhite.Recruit_BlackWhite", 1),
        new("DA_UIMetaData_PurchasableOffer_SkinBundle_RecruitBlue", "/Game/Pioneer/UI/MetaData/PurchasableOffers/SkinBundles/RecruitBlue/DA_UIMetaData_PurchasableOffer_SkinBundle_RecruitBlue", "UIPurchasableOfferMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLEOFFER_SKINBUNDLE_ROOKIERAIDERBLUE", null), "/Game/Pioneer/UI/Assets/Images/Battlepass/Skins/Recruit_Blue.Recruit_Blue", 1),
        new("DA_UIMetaData_PurchasableOffer_SkinBundle_RecruitGreen", "/Game/Pioneer/UI/MetaData/PurchasableOffers/SkinBundles/RecruitGreen/DA_UIMetaData_PurchasableOffer_SkinBundle_RecruitGreen", "UIPurchasableOfferMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLEOFFER_SKINBUNDLE_ROOKIERAIDERGREEN", null), "/Game/Pioneer/UI/Assets/Images/Battlepass/Skins/Recruit_Green.Recruit_Green", 1),
        new("DA_UIMetaData_PurchasableOffer_SkinBundle_RecruitOrange", "/Game/Pioneer/UI/MetaData/PurchasableOffers/SkinBundles/RecruitOrange/DA_UIMetaData_PurchasableOffer_SkinBundle_RecruitOrange", "UIPurchasableOfferMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLE_SKINBUNDLE_RECRUIT_ORANGE", null), "/Game/Pioneer/UI/MetaData/PurchasableOffers/SkinBundles/RecruitOrange/T_UI_Outfit_Recruit_OrangeCamo.T_UI_Outfit_Recruit_OrangeCamo", 1),
        new("DA_UIMetaData_PurchasableOffer_SkinBundle_RecruitRedBlueGreen", "/Game/Pioneer/UI/MetaData/PurchasableOffers/SkinBundles/RecruitRedBlueGreen/DA_UIMetaData_PurchasableOffer_SkinBundle_RecruitRedBlueGreen", "UIPurchasableOfferMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLE_SKINBUNDLE_RECRUIT_REDBLUEGREEN", null), "/Game/Pioneer/UI/MetaData/PurchasableOffers/SkinBundles/RecruitRedBlueGreen/T_UI_Outfit_Recruit_RedBlueGreen.T_UI_Outfit_Recruit_RedBlueGreen", 2),
    ];

    public static IReadOnlyList<UiMetaDataBatch16UndecodedExportEntry> UndecodedExports { get; } =
    [
        new("DA_UIMetadata_PurchasableOffer_Skin_VoyagerGreen", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Skin/VoyagerGreen/DA_UIMetadata_PurchasableOffer_Skin_VoyagerGreen", "DA_UIMetadata_PurchasableOffer_Skin_VoyagerGreen", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetadata_PurchasableOffer_Skin_VoyagerHeadgear", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Skin/VoyagerHeadgear/DA_UIMetadata_PurchasableOffer_Skin_VoyagerHeadgear", "DA_UIMetadata_PurchasableOffer_Skin_VoyagerHeadgear", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetadata_PurchasableOffer_Skin_VoyagerWhite", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Skin/VoyagerWhite/DA_UIMetadata_PurchasableOffer_Skin_VoyagerWhite", "DA_UIMetadata_PurchasableOffer_Skin_VoyagerWhite", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetaData_PurchasableOffer_SkinBundle_HikingBackpack", "/Game/Pioneer/UI/MetaData/PurchasableOffers/SkinBundles/HikingBackpack/DA_UIMetaData_PurchasableOffer_SkinBundle_HikingBackpack", "DA_UIMetaData_PurchasableOffer_SkinBundle_HikingBackpack", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetaData_PurchasableOffer_SkinBundle_RecruitBlack", "/Game/Pioneer/UI/MetaData/PurchasableOffers/SkinBundles/RecruitBlack/DA_UIMetaData_PurchasableOffer_SkinBundle_RecruitBlack", "DA_UIMetaData_PurchasableOffer_SkinBundle_RecruitBlack", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetaData_PurchasableOffer_SkinBundle_RecruitBlue", "/Game/Pioneer/UI/MetaData/PurchasableOffers/SkinBundles/RecruitBlue/DA_UIMetaData_PurchasableOffer_SkinBundle_RecruitBlue", "DA_UIMetaData_PurchasableOffer_SkinBundle_RecruitBlue", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetaData_PurchasableOffer_SkinBundle_RecruitGreen", "/Game/Pioneer/UI/MetaData/PurchasableOffers/SkinBundles/RecruitGreen/DA_UIMetaData_PurchasableOffer_SkinBundle_RecruitGreen", "DA_UIMetaData_PurchasableOffer_SkinBundle_RecruitGreen", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetaData_PurchasableOffer_SkinBundle_RecruitOrange", "/Game/Pioneer/UI/MetaData/PurchasableOffers/SkinBundles/RecruitOrange/DA_UIMetaData_PurchasableOffer_SkinBundle_RecruitOrange", "DA_UIMetaData_PurchasableOffer_SkinBundle_RecruitOrange", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetaData_PurchasableOffer_SkinBundle_RecruitRedBlueGreen", "/Game/Pioneer/UI/MetaData/PurchasableOffers/SkinBundles/RecruitRedBlueGreen/DA_UIMetaData_PurchasableOffer_SkinBundle_RecruitRedBlueGreen", "DA_UIMetaData_PurchasableOffer_SkinBundle_RecruitRedBlueGreen", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
    ];
}
