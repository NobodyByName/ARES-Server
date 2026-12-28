namespace Ares.Structs.Game.Inventory;

/// <summary>
/// Extracted localization entry preserving empty source strings as <see langword="null"/>.
/// </summary>
public sealed record UiMetaDataBatch22LocalizationEntry(
    string? History,
    string? Namespace,
    string? Key,
    string? Source);

/// <summary>
/// Extracted <c>DA_Persistence_PurchasableOffer_*</c> export from <c>/Game/Pioneer/UI/MetaData/</c>.
/// </summary>
public sealed record UiMetaDataBatch22PersistenceEntry(
    string AssetName,
    string PackagePath,
    string ExportName,
    string? IdentifierTagName,
    int AssetId);

/// <summary>
/// Extracted <c>DA_PurchasableOffer_*</c> export from <c>/Game/Pioneer/UI/MetaData/</c>.
/// </summary>
public sealed record UiMetaDataBatch22OfferEntry(
    string AssetName,
    string PackagePath,
    string ExportName,
    string? PersistenceDataAsset,
    int DevelopmentAvailability);

/// <summary>
/// Extracted <c>UIPurchasableOfferMetaDataItem_0</c> export from <c>/Game/Pioneer/UI/MetaData/</c>.
/// </summary>
public sealed record UiMetaDataBatch22UiOfferEntry(
    string AssetName,
    string PackagePath,
    string ExportName,
    string? PersistenceDataAsset,
    UiMetaDataBatch22LocalizationEntry? OfferTitle,
    string? OfferImagePath,
    int OfferType);

/// <summary>
/// Undecoded outer <c>UIMetaDataAsset</c> export preserved with <see langword="null"/> properties.
/// </summary>
public sealed record UiMetaDataBatch22UndecodedExportEntry(
    string AssetName,
    string PackagePath,
    string ExportName,
    int SerialSize,
    string SchemaStatus,
    string? Properties);

/// <summary>
/// Verified catalog for extracted batch 22 from <c>/Game/Pioneer/UI/MetaData/</c> (25 packages / 36 exports).
/// </summary>
public static class UiMetaDataBatch22Catalog
{
    public const int PackageCount = 25;
    public const int ExportCount = 36;
    public const int CompleteExportCount = 25;
    public const int UndecodedExportCount = 11;

    public static IReadOnlyList<UiMetaDataBatch22PersistenceEntry> PersistenceEntries { get; } =
    [
        new("DA_Persistence_PurchasableOffer_Skin_TheVestOutfit_01", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Skins/TheVestOutfit/DA_Persistence_PurchasableOffer_Skin_TheVestOutfit_01", "DA_Persistence_PurchasableOffer_Skin_TheVestOutfit_01", "Online.PurchasableOffer.Skin.TheVest", -757594955),
        new("DA_Persistence_PurchasableOffer_Skin_TheVestOutfit_02", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Skins/TheVestOutfit/DA_Persistence_PurchasableOffer_Skin_TheVestOutfit_02", "DA_Persistence_PurchasableOffer_Skin_TheVestOutfit_02", "Online.PurchasableOffer.Skin.TheVest.TheVest2", 558206892),
        new("DA_Persistence_PurchasableOffer_Skin_TheVestOutfit_03", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Skins/TheVestOutfit/DA_Persistence_PurchasableOffer_Skin_TheVestOutfit_03", "DA_Persistence_PurchasableOffer_Skin_TheVestOutfit_03", "Online.PurchasableOffer.Skin.TheVest.TheVest3", 1952133227),
        new("DA_Persistence_PurchasableOffer_Skin_TheVestOutfit_04", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Skins/TheVestOutfit/DA_Persistence_PurchasableOffer_Skin_TheVestOutfit_04", "DA_Persistence_PurchasableOffer_Skin_TheVestOutfit_04", "Online.PurchasableOffer.Skin.TheVest.TheVest4", -1321448490),
        new("DA_Persistence_PurchasableOffer_Skin_TheVestOutfit_05", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Skins/TheVestOutfit/DA_Persistence_PurchasableOffer_Skin_TheVestOutfit_05", "DA_Persistence_PurchasableOffer_Skin_TheVestOutfit_05", "Online.PurchasableOffer.Skin.TheVest.TheVest5", 1727139441),
        new("DA_Persistence_PurchasableOffer_Skin_Backpack_Scout1", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Store/Backpacks/Scout/DA_Persistence_PurchasableOffer_Skin_Backpack_Scout1", "DA_Persistence_PurchasableOffer_Skin_Backpack_Scout1", "Online.PurchasableOffer.Skin.Backpack.Scout.Scout1", 2078678337),
    ];

    public static IReadOnlyList<UiMetaDataBatch22OfferEntry> OfferEntries { get; } =
    [
        new("DA_PurchasableOffer_Skin_TheKidOutfit_04", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Skins/TheKid/DA_PurchasableOffer_Skin_TheKidOutfit_04", "DA_PurchasableOffer_Skin_TheKidOutfit_04", null, 2),
        new("DA_PurchasableOffer_Skin_TheKidOutfit_05", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Skins/TheKid/DA_PurchasableOffer_Skin_TheKidOutfit_05", "DA_PurchasableOffer_Skin_TheKidOutfit_05", null, 2),
        new("DA_PurchasableOffer_Skin_TheVestOutfit_01", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Skins/TheVestOutfit/DA_PurchasableOffer_Skin_TheVestOutfit_01", "DA_PurchasableOffer_Skin_TheVestOutfit_01", null, 2),
        new("DA_PurchasableOffer_Skin_TheVestOutfit_02", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Skins/TheVestOutfit/DA_PurchasableOffer_Skin_TheVestOutfit_02", "DA_PurchasableOffer_Skin_TheVestOutfit_02", null, 2),
        new("DA_PurchasableOffer_Skin_TheVestOutfit_03", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Skins/TheVestOutfit/DA_PurchasableOffer_Skin_TheVestOutfit_03", "DA_PurchasableOffer_Skin_TheVestOutfit_03", null, 2),
        new("DA_PurchasableOffer_Skin_TheVestOutfit_04", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Skins/TheVestOutfit/DA_PurchasableOffer_Skin_TheVestOutfit_04", "DA_PurchasableOffer_Skin_TheVestOutfit_04", null, 2),
        new("DA_PurchasableOffer_Skin_TheVestOutfit_05", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Skins/TheVestOutfit/DA_PurchasableOffer_Skin_TheVestOutfit_05", "DA_PurchasableOffer_Skin_TheVestOutfit_05", null, 2),
        new("DA_PurchasableOffer_Skin_Backpack_Scout1", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Store/Backpacks/Scout/DA_PurchasableOffer_Skin_Backpack_Scout1", "DA_PurchasableOffer_Skin_Backpack_Scout1", null, 2),
    ];

    public static IReadOnlyList<UiMetaDataBatch22UiOfferEntry> UiOfferEntries { get; } =
    [
        new("DA_UIMetaData_PurchasableOffer_Skin_TheKidOutfit_01", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Skins/TheKid/DA_UIMetaData_PurchasableOffer_Skin_TheKidOutfit_01", "UIPurchasableOfferMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLEOFFER_SKIN_THEKID", null), "/Game/Pioneer/UI/Assets/Images/Battlepass/Skins/TheKid_Orange.TheKid_Orange", 1),
        new("DA_UIMetaData_PurchasableOffer_Skin_TheKidOutfit_02", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Skins/TheKid/DA_UIMetaData_PurchasableOffer_Skin_TheKidOutfit_02", "UIPurchasableOfferMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLEOFFER_SKIN_THEKID_2", null), "/Game/Pioneer/UI/Assets/Images/Battlepass/Skins/TheKid_Blue.TheKid_Blue", 1),
        new("DA_UIMetaData_PurchasableOffer_Skin_TheKidOutfit_03", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Skins/TheKid/DA_UIMetaData_PurchasableOffer_Skin_TheKidOutfit_03", "UIPurchasableOfferMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLEOFFER_SKIN_THEKID_3", null), "/Game/Pioneer/UI/Assets/Images/Battlepass/Skins/TheKid_OrangeTeal.TheKid_OrangeTeal", 1),
        new("DA_UIMetaData_PurchasableOffer_Skin_TheKidOutfit_04", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Skins/TheKid/DA_UIMetaData_PurchasableOffer_Skin_TheKidOutfit_04", "UIPurchasableOfferMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLEOFFER_SKIN_THEKID_4", null), "/Game/Pioneer/UI/Assets/Images/Battlepass/Skins/TheKid_YellowGraffiti.TheKid_YellowGraffiti", 1),
        new("DA_UIMetaData_PurchasableOffer_Skin_TheKidOutfit_05", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Skins/TheKid/DA_UIMetaData_PurchasableOffer_Skin_TheKidOutfit_05", "UIPurchasableOfferMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLEOFFER_SKIN_THEKID_5", null), "/Game/Pioneer/UI/Assets/Images/Battlepass/Skins/TheKid_BabyBlue.TheKid_BabyBlue", 1),
        new("DA_UIMetaData_PurchasableOffer_Skin_TheVestOutfit_01", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Skins/TheVestOutfit/DA_UIMetaData_PurchasableOffer_Skin_TheVestOutfit_01", "UIPurchasableOfferMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLEOFFER_SKIN_THEVEST", null), "/Game/Pioneer/UI/Assets/Images/Battlepass/Skins/Vest_Basic.Vest_Basic", 1),
        new("DA_UIMetaData_PurchasableOffer_Skin_TheVestOutfit_02", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Skins/TheVestOutfit/DA_UIMetaData_PurchasableOffer_Skin_TheVestOutfit_02", "UIPurchasableOfferMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLEOFFER_SKIN_THEVEST_2", null), "/Game/Pioneer/UI/Assets/Images/Battlepass/Skins/Vest_BlueBrown.Vest_BlueBrown", 1),
        new("DA_UIMetaData_PurchasableOffer_Skin_TheVestOutfit_03", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Skins/TheVestOutfit/DA_UIMetaData_PurchasableOffer_Skin_TheVestOutfit_03", "UIPurchasableOfferMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLEOFFER_SKIN_THEVEST_3", null), "/Game/Pioneer/UI/Assets/Images/Battlepass/Skins/Vest_TealBeige.Vest_TealBeige", 1),
        new("DA_UIMetaData_PurchasableOffer_Skin_TheVestOutfit_04", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Skins/TheVestOutfit/DA_UIMetaData_PurchasableOffer_Skin_TheVestOutfit_04", "UIPurchasableOfferMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLEOFFER_SKIN_THEVEST_4", null), "/Game/Pioneer/UI/Assets/Images/Battlepass/Skins/Vest_YellowGreen.Vest_YellowGreen", 1),
        new("DA_UIMetaData_PurchasableOffer_Skin_TheVestOutfit_05", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Skins/TheVestOutfit/DA_UIMetaData_PurchasableOffer_Skin_TheVestOutfit_05", "UIPurchasableOfferMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLEOFFER_SKIN_THEVEST_5", null), "/Game/Pioneer/UI/Assets/Images/Battlepass/Skins/Vest_RedBlack.Vest_RedBlack", 1),
        new("DA_UIMetaData_PurchasableOffer_Skin_Backpack_Scout1", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Store/Backpacks/Scout/DA_UIMetaData_PurchasableOffer_Skin_Backpack_Scout1", "UIPurchasableOfferMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLEOFFER_SKIN_BACKPACK_SCOUT", null), "/Game/Pioneer/Items/Characters/Skins/BackpackContainer/Scout/T_UI_BackpackContainer_Scout.T_UI_BackpackContainer_Scout", 1),
    ];

    public static IReadOnlyList<UiMetaDataBatch22UndecodedExportEntry> UndecodedExports { get; } =
    [
        new("DA_UIMetaData_PurchasableOffer_Skin_TheKidOutfit_01", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Skins/TheKid/DA_UIMetaData_PurchasableOffer_Skin_TheKidOutfit_01", "DA_UIMetaData_PurchasableOffer_Skin_TheKidOutfit_01", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetaData_PurchasableOffer_Skin_TheKidOutfit_02", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Skins/TheKid/DA_UIMetaData_PurchasableOffer_Skin_TheKidOutfit_02", "DA_UIMetaData_PurchasableOffer_Skin_TheKidOutfit_02", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetaData_PurchasableOffer_Skin_TheKidOutfit_03", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Skins/TheKid/DA_UIMetaData_PurchasableOffer_Skin_TheKidOutfit_03", "DA_UIMetaData_PurchasableOffer_Skin_TheKidOutfit_03", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetaData_PurchasableOffer_Skin_TheKidOutfit_04", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Skins/TheKid/DA_UIMetaData_PurchasableOffer_Skin_TheKidOutfit_04", "DA_UIMetaData_PurchasableOffer_Skin_TheKidOutfit_04", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetaData_PurchasableOffer_Skin_TheKidOutfit_05", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Skins/TheKid/DA_UIMetaData_PurchasableOffer_Skin_TheKidOutfit_05", "DA_UIMetaData_PurchasableOffer_Skin_TheKidOutfit_05", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetaData_PurchasableOffer_Skin_TheVestOutfit_01", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Skins/TheVestOutfit/DA_UIMetaData_PurchasableOffer_Skin_TheVestOutfit_01", "DA_UIMetaData_PurchasableOffer_Skin_TheVestOutfit_01", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetaData_PurchasableOffer_Skin_TheVestOutfit_02", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Skins/TheVestOutfit/DA_UIMetaData_PurchasableOffer_Skin_TheVestOutfit_02", "DA_UIMetaData_PurchasableOffer_Skin_TheVestOutfit_02", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetaData_PurchasableOffer_Skin_TheVestOutfit_03", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Skins/TheVestOutfit/DA_UIMetaData_PurchasableOffer_Skin_TheVestOutfit_03", "DA_UIMetaData_PurchasableOffer_Skin_TheVestOutfit_03", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetaData_PurchasableOffer_Skin_TheVestOutfit_04", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Skins/TheVestOutfit/DA_UIMetaData_PurchasableOffer_Skin_TheVestOutfit_04", "DA_UIMetaData_PurchasableOffer_Skin_TheVestOutfit_04", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetaData_PurchasableOffer_Skin_TheVestOutfit_05", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Skins/TheVestOutfit/DA_UIMetaData_PurchasableOffer_Skin_TheVestOutfit_05", "DA_UIMetaData_PurchasableOffer_Skin_TheVestOutfit_05", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetaData_PurchasableOffer_Skin_Backpack_Scout1", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Store/Backpacks/Scout/DA_UIMetaData_PurchasableOffer_Skin_Backpack_Scout1", "DA_UIMetaData_PurchasableOffer_Skin_Backpack_Scout1", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
    ];
}
