using System.Collections.Immutable;

namespace Ares.Structs.Game.Inventory;

/// <summary>Localized string reference extracted verbatim from UI metadata batch 15.</summary>
public sealed record UiMetaDataBatch15LocalizedString(string? Namespace, string? Key, string? Source);

/// <summary>Persistence record for a purchasable offer extracted from batch 15.</summary>
public sealed record UiMetaDataBatch15PurchasableOfferPersistenceItem(string PackagePath, string AssetName, string? IdentifierTag, int? AssetId);

/// <summary>Purchasable offer data asset extracted from batch 15 (unresolved import refs left null).</summary>
public sealed record UiMetaDataBatch15PurchasableOfferItem(string PackagePath, string AssetName, string? PersistenceDataAssetPath, int? DevelopmentAvailability);

/// <summary>Purchasable offer UI metadata package and inner item extracted from batch 15.</summary>
public sealed record UiMetaDataBatch15PurchasableOfferMetaDataItem(string PackagePath, string AssetName, string OuterSchemaStatus, string? OuterProperties, string ExportName, string? PersistenceDataAssetPath, UiMetaDataBatch15LocalizedString? OfferTitle, string? OfferImagePath, int? OfferType);

/// <summary>
/// Verbatim catalog of the 25 packages (33 exports: 25 complete, 8 undecoded outer UIMetaDataAsset errors left null)
/// extracted from <c>/Game/Pioneer/UI/MetaData/PurchasableOffers/Skin/</c> in <c>next-batch-ui-metadata-15.json</c>.
/// </summary>
public static class UiMetaDataBatchFifteenCatalog
{
    /// <summary>Exact schema error emitted for undecoded outer <c>/Script/EmbarkUI.UIMetaDataAsset</c> exports.</summary>
    public const string UiMetaDataSchemaError = "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset";

    /// <summary>All 8 <c>DA_Persistence_PurchasableOffer_Skin_*</c> packages in batch 15.</summary>
    public static ImmutableArray<UiMetaDataBatch15PurchasableOfferPersistenceItem> PurchasableOfferPersistences { get; } = [
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/Skin/SurgeonRed/DA_Persistence_PurchasableOffer_Skin_SurgeonRed", "DA_Persistence_PurchasableOffer_Skin_SurgeonRed", "Online.PurchasableOffer.Skin.SurgeonRed", 2054919724),
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/Skin/SurgeonRooster/DA_Persistence_PurchasableOffer_Skin_SurgeonRooster", "DA_Persistence_PurchasableOffer_Skin_SurgeonRooster", "Online.PurchasableOffer.Skin.SurgeonRooster", 1817883597),
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/Skin/SurgeonSleeveToggle/DA_Persistence_PurchasableOffer_Skin_SurgeonSleeveToggle", "DA_Persistence_PurchasableOffer_Skin_SurgeonSleeveToggle", "Online.PurchasableOffer.Skin.SurgeonSleeveToggle", 483467969),
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/Skin/SurgeonTechToggle/DA_Persistence_PurchasableOffer_Skin_SurgeonTechToggle", "DA_Persistence_PurchasableOffer_Skin_SurgeonTechToggle", "Online.PurchasableOffer.Skin.SurgeonTechToggle", -1322939397),
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/Skin/TechBagBackpack/DA_Persistence_PurchasableOffer_Skin_TechBagBackpack", "DA_Persistence_PurchasableOffer_Skin_TechBagBackpack", "Online.PurchasableOffer.Skin.TechBagBackpack", 1386674795),
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/Skin/VoyagerBlue/DA_Persistence_PurchasableOffer_Skin_VoyagerBlue", "DA_Persistence_PurchasableOffer_Skin_VoyagerBlue", "Online.PurchasableOffer.Skin.VoyagerBlue", -1686824817),
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/Skin/VoyagerDetailToggle/DA_Persistence_PurchasableOffer_Skin_VoyagerDetailToggle", "DA_Persistence_PurchasableOffer_Skin_VoyagerDetailToggle", "Online.PurchasableOffer.Skin.VoyagerDetailToggle", -1556098297),
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/Skin/VoyagerGreen/DA_Persistence_PurchasableOffer_Skin_VoyagerGreen", "DA_Persistence_PurchasableOffer_Skin_VoyagerGreen", "Online.PurchasableOffer.Skin.VoyagerGreen", 635389262),
    ];

    /// <summary>All 9 <c>DA_PurchasableOffer_*</c> packages in batch 15.</summary>
    public static ImmutableArray<UiMetaDataBatch15PurchasableOfferItem> PurchasableOffers { get; } = [
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/Skin/SurgeonHeadToggle/DA_PurchasableOffer_SurgeonHeadToggle", "DA_PurchasableOffer_SurgeonHeadToggle", null, 2),
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/Skin/SurgeonRed/DA_PurchasableOffer_SurgeonRed", "DA_PurchasableOffer_SurgeonRed", null, 2),
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/Skin/SurgeonRooster/DA_PurchasableOffer_SurgeonRooster", "DA_PurchasableOffer_SurgeonRooster", null, 2),
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/Skin/SurgeonSleeveToggle/DA_PurchasableOffer_SurgeonSleeveToggle", "DA_PurchasableOffer_SurgeonSleeveToggle", null, 2),
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/Skin/SurgeonTechToggle/DA_PurchasableOffer_SurgeonTechToggle", "DA_PurchasableOffer_SurgeonTechToggle", null, 2),
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/Skin/TechBagBackpack/DA_PurchasableOffer_TechBagBackpack", "DA_PurchasableOffer_TechBagBackpack", null, 2),
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/Skin/VoyagerBlue/DA_PurchasableOffer_VoyagerBlue", "DA_PurchasableOffer_VoyagerBlue", null, 2),
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/Skin/VoyagerDetailToggle/DA_PurchasableOffer_VoyagerDetailToggle", "DA_PurchasableOffer_VoyagerDetailToggle", null, 2),
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/Skin/VoyagerGreen/DA_PurchasableOffer_VoyagerGreen", "DA_PurchasableOffer_VoyagerGreen", null, 2),
    ];

    /// <summary>All 8 <c>DA_UIMetadata_PurchasableOffer_Skin_*</c> packages in batch 15.</summary>
    public static ImmutableArray<UiMetaDataBatch15PurchasableOfferMetaDataItem> PurchasableOfferMetaDataItems { get; } = [
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/Skin/SurgeonHeadToggle/DA_UIMetadata_PurchasableOffer_Skin_SurgeonHeadToggle", "DA_UIMetadata_PurchasableOffer_Skin_SurgeonHeadToggle", UiMetaDataSchemaError, null, "UIPurchasableOfferMetaDataItem_0", null, new("/Game/Pioneer/UI/Localization/ST_CharacterSkins.ST_CharacterSkins", "ID_PLAYERSKIN_NURSE", null), "/Game/Pioneer/UI/Assets/Images/Battlepass/Skins/PurchasableOffer_Nurse_1-1_Headgear.PurchasableOffer_Nurse_1-1_Headgear", 1),
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/Skin/SurgeonRed/DA_UIMetadata_PurchasableOffer_Skin_SurgeonRed", "DA_UIMetadata_PurchasableOffer_Skin_SurgeonRed", UiMetaDataSchemaError, null, "UIPurchasableOfferMetaDataItem_0", null, new("/Game/Pioneer/UI/Localization/ST_CharacterSkins.ST_CharacterSkins", "ID_PLAYERSKIN_NURSE", null), "/Game/Pioneer/UI/Assets/Images/Battlepass/Skins/PurchasableOffer_Nurse_1-2_Red.PurchasableOffer_Nurse_1-2_Red", 1),
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/Skin/SurgeonRooster/DA_UIMetadata_PurchasableOffer_Skin_SurgeonRooster", "DA_UIMetadata_PurchasableOffer_Skin_SurgeonRooster", UiMetaDataSchemaError, null, "UIPurchasableOfferMetaDataItem_0", null, new("/Game/Pioneer/UI/Localization/ST_Customization_Scrappy.ST_Customization_Scrappy", "ID_CUSTOMIZATION_SCRAPPY_NURSESHAT", null), "/Game/Pioneer/UI/Assets/Images/Battlepass/Skins/PurchasableOffer_Nurse_1-1_Scrappy.PurchasableOffer_Nurse_1-1_Scrappy", 1),
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/Skin/SurgeonSleeveToggle/DA_UIMetadata_PurchasableOffer_Skin_SurgeonSleeveToggle", "DA_UIMetadata_PurchasableOffer_Skin_SurgeonSleeveToggle", UiMetaDataSchemaError, null, "UIPurchasableOfferMetaDataItem_0", null, new("/Game/Pioneer/UI/Localization/ST_CharacterSkins.ST_CharacterSkins", "ID_PLAYERSKIN_NURSE", null), null, 1),
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/Skin/SurgeonTechToggle/DA_UIMetadata_PurchasableOffer_Skin_SurgeonTechToggle", "DA_UIMetadata_PurchasableOffer_Skin_SurgeonTechToggle", UiMetaDataSchemaError, null, "UIPurchasableOfferMetaDataItem_0", null, new("/Game/Pioneer/UI/Localization/ST_CharacterSkins.ST_CharacterSkins", "ID_PLAYERSKIN_NURSE", null), "/Game/Pioneer/UI/Assets/Images/Battlepass/Skins/PurchasableOffer_Nurse_1-1_Tech.PurchasableOffer_Nurse_1-1_Tech", 1),
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/Skin/TechBagBackpack/DA_UIMetadata_PurchasableOffer_Skin_TechBagBackpack", "DA_UIMetadata_PurchasableOffer_Skin_TechBagBackpack", UiMetaDataSchemaError, null, "UIPurchasableOfferMetaDataItem_0", null, new("/Game/Pioneer/UI/Localization/ST_Customization_Backpacks.ST_Customization_Backpacks", "ID_CUSTOMIZATION_BACKPACK_TECHBAG", null), "/Game/Pioneer/UI/Assets/Images/Battlepass/Backpacks/Store_BP_Goalie_1-2_770x1548_Backpack.Store_BP_Goalie_1-2_770x1548_Backpack", 1),
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/Skin/VoyagerBlue/DA_UIMetadata_PurchasableOffer_Skin_VoyagerBlue", "DA_UIMetadata_PurchasableOffer_Skin_VoyagerBlue", UiMetaDataSchemaError, null, "UIPurchasableOfferMetaDataItem_0", null, new("/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLEOFFER_SKIN_WELDER", null), "/Game/Pioneer/UI/Assets/Images/Battlepass/Skins/PurchasableOffer_Voyager_OutfitBlue_1-2.PurchasableOffer_Voyager_OutfitBlue_1-2", 1),
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/Skin/VoyagerDetailToggle/DA_UIMetadata_PurchasableOffer_Skin_VoyagerDetailToggle", "DA_UIMetadata_PurchasableOffer_Skin_VoyagerDetailToggle", UiMetaDataSchemaError, null, "UIPurchasableOfferMetaDataItem_0", null, new("/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLEOFFER_SKIN_WELDER", null), "/Game/Pioneer/UI/Assets/Images/Battlepass/Skins/PurchasableOffer_Voyager_GeneralToggle_1-1.PurchasableOffer_Voyager_GeneralToggle_1-1", 1),
    ];
}
