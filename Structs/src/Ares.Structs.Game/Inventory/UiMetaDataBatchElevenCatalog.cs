using System.Collections.Immutable;

namespace Ares.Structs.Game.Inventory;

/// <summary>Localized string reference extracted verbatim from UI metadata batch 11.</summary>
public sealed record UiMetaDataBatch11LocalizedString(string? Namespace, string? Key, string? Source);

/// <summary>Persistence record for a purchasable offer extracted from batch 11.</summary>
public sealed record UiMetaDataBatch11PurchasableOfferPersistenceItem(string PackagePath, string AssetName, string? IdentifierTag, int? AssetId);

/// <summary>Purchasable offer data asset extracted from batch 11 (unresolved import refs left null).</summary>
public sealed record UiMetaDataBatch11PurchasableOfferItem(string PackagePath, string AssetName, string? PersistenceDataAssetPath, int? DevelopmentAvailability);

/// <summary>Purchasable offer UI metadata package and inner item extracted from batch 11.</summary>
public sealed record UiMetaDataBatch11PurchasableOfferMetaDataItem(string PackagePath, string AssetName, string OuterSchemaStatus, string? OuterProperties, string ExportName, string? PersistenceDataAssetPath, UiMetaDataBatch11LocalizedString? OfferTitle, string? OfferImagePath, int? OfferType);

/// <summary>
/// Verbatim catalog of the 25 packages (33 exports: 25 complete, 8 undecoded outer UIMetaDataAsset errors left null)
/// extracted from <c>/Game/Pioneer/UI/MetaData/</c> in <c>next-batch-ui-metadata-11.json</c>.
/// </summary>
public static class UiMetaDataBatchElevenCatalog
{
    /// <summary>Exact schema error emitted for undecoded outer <c>/Script/EmbarkUI.UIMetaDataAsset</c> exports.</summary>
    public const string UiMetaDataSchemaError = "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset";

    /// <summary>All 9 <c>DA_Persistence_PurchasableOffer_Skin_*</c> packages in batch 11.</summary>
    public static ImmutableArray<UiMetaDataBatch11PurchasableOfferPersistenceItem> PurchasableOfferPersistences { get; } = [
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/Skin/BattlepassHikingGreenBackpack/DA_Persistence_PurchasableOffer_Skin_BattlepassHikingGreenBackpack", "DA_Persistence_PurchasableOffer_Skin_BattlepassHikingGreenBackpack", "Online.PurchasableOffer.Skin.BattlepassHikingGreenBackpack", -1611129026),
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/Skin/BoneSaw_Charm/DA_Persistence_PurchasableOffer_Skin_BoneSaw_Charm", "DA_Persistence_PurchasableOffer_Skin_BoneSaw_Charm", "Online.PurchasableOffer.Skin.BoneSaw_Charm", 1837756990),
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/Skin/DuffleBag_Backpack/DA_Persistence_PurchasableOffer_Skin_DuffleBag_Backpack", "DA_Persistence_PurchasableOffer_Skin_DuffleBag_Backpack", "Online.PurchasableOffer.Skin.DuffleBag_Backpack", -688811398),
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/Skin/Face20/DA_Persistence_PurchasableOffer_Skin_Face20", "DA_Persistence_PurchasableOffer_Skin_Face20", "Online.PurchasableOffer.Skin.Face20", 667849033),
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/Skin/FaceBandaid/DA_Persistence_PurchasableOffer_Skin_FaceBandaid", "DA_Persistence_PurchasableOffer_Skin_FaceBandaid", "Online.PurchasableOffer.Skin.FaceBandaid", 1759766509),
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/Skin/FaceDirtSpray/DA_Persistence_PurchasableOffer_Skin_FaceDirtSpray", "DA_Persistence_PurchasableOffer_Skin_FaceDirtSpray", "Online.PurchasableOffer.Skin.FaceDirtSpray", -1251442345),
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/Skin/FaceSport/DA_Persistence_PurchasableOffer_Skin_FaceSport", "DA_Persistence_PurchasableOffer_Skin_FaceSport", "Online.PurchasableOffer.Skin.FaceSport", -242078483),
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/Skin/FirstAidKit_Attachment/DA_Persistence_PurchasableOffer_Skin_FirstAidKit_Attachment", "DA_Persistence_PurchasableOffer_Skin_FirstAidKit_Attachment", "Online.PurchasableOffer.Skin.FirstAidKit_Attachment", -1427649562),
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/Skin/FuelCan/DA_Persistence_PurchasableOffer_Skin_FuelCan", "DA_Persistence_PurchasableOffer_Skin_FuelCan", "Online.PurchasableOffer.Skin.FuelCan", 76911577),
    ];

    /// <summary>All 8 <c>DA_PurchasableOffer_*</c> packages in batch 11.</summary>
    public static ImmutableArray<UiMetaDataBatch11PurchasableOfferItem> PurchasableOffers { get; } = [
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/Skin/BattlepassHikingGreenBackpack/DA_PurchasableOffer_BattlepassHikingGreenBackpack", "DA_PurchasableOffer_BattlepassHikingGreenBackpack", null, 2),
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/Skin/BoneSaw_Charm/DA_PurchasableOffer_BoneSaw_Charm", "DA_PurchasableOffer_BoneSaw_Charm", null, 2),
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/Skin/DuffleBag_Backpack/DA_PurchasableOffer_DuffleBag_Backpack", "DA_PurchasableOffer_DuffleBag_Backpack", null, 2),
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/Skin/Face20/DA_PurchasableOffer_Face20", "DA_PurchasableOffer_Face20", null, 2),
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/Skin/FaceBandaid/DA_PurchasableOffer_FaceBandaid", "DA_PurchasableOffer_FaceBandaid", null, 2),
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/Skin/FaceDirtSpray/DA_PurchasableOffer_FaceDirtSpray", "DA_PurchasableOffer_FaceDirtSpray", null, 2),
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/Skin/FaceSport/DA_PurchasableOffer_FaceSport", "DA_PurchasableOffer_FaceSport", null, 2),
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/Skin/FirstAidKit_Attachment/DA_PurchasableOffer_FirstAidKit_Attachment", "DA_PurchasableOffer_FirstAidKit_Attachment", null, 2),
    ];

    /// <summary>All 8 <c>DA_UIMetadata_PurchasableOffer_Skin_*</c> packages in batch 11.</summary>
    public static ImmutableArray<UiMetaDataBatch11PurchasableOfferMetaDataItem> PurchasableOfferMetaDataItems { get; } = [
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/Skin/BattlepassHikingGreenBackpack/DA_UIMetadata_PurchasableOffer_Skin_BattlepassHikingGreenBackpack", "DA_UIMetadata_PurchasableOffer_Skin_BattlepassHikingGreenBackpack", UiMetaDataSchemaError, null, "UIPurchasableOfferMetaDataItem_0", null, new("/Game/Pioneer/UI/Localization/ST_Customization_Backpacks.ST_Customization_Backpacks", "ID_CUSTOMIZATION_BACKPACK_HIKING", null), "/Game/Pioneer/UI/Assets/Images/Battlepass/Backpacks/T_UI_HikingBag_01_Green_2x1.T_UI_HikingBag_01_Green_2x1", 1),
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/Skin/BoneSaw_Charm/DA_UIMetadata_PurchasableOffer_Skin_BoneSaw_Charm", "DA_UIMetadata_PurchasableOffer_Skin_BoneSaw_Charm", UiMetaDataSchemaError, null, "UIPurchasableOfferMetaDataItem_0", null, new("/Game/Pioneer/UI/Localization/ST_Customization_Charms.ST_Customization_Charms", "ID_CUSTOMIZATION_CHARM_BONESAW", null), null, 1),
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/Skin/DuffleBag_Backpack/DA_UIMetadata_PurchasableOffer_Skin_DuffleBag_Backpack", "DA_UIMetadata_PurchasableOffer_Skin_DuffleBag_Backpack", UiMetaDataSchemaError, null, "UIPurchasableOfferMetaDataItem_0", null, new("/Game/Pioneer/UI/Localization/ST_CharacterCustomizationOptions.ST_CharacterCustomizationOptions", "ID_CHARACTERCUSTOMIZATIONOPTIONS_BAG", null), "/Game/Pioneer/UI/Assets/Images/Battlepass/Skins/PurchasableOffer_Nurse_1-2_Backpack.PurchasableOffer_Nurse_1-2_Backpack", 1),
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/Skin/Face20/DA_UIMetadata_PurchasableOffer_Skin_Face20", "DA_UIMetadata_PurchasableOffer_Skin_Face20", UiMetaDataSchemaError, null, "UIPurchasableOfferMetaDataItem_0", null, new("/Game/Pioneer/UI/Localization/ST_CharacterCustomizationOptions.ST_CharacterCustomizationOptions", "ID_CHARACTERCUSTOMIZATIONOPTIONS_FACE_18", null), "/Game/Pioneer/UI/Assets/Images/Battlepass/Skins/PurchasableOffer_Face_20_Pio.PurchasableOffer_Face_20_Pio", 1),
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/Skin/FaceBandaid/DA_UIMetadata_PurchasableOffer_Skin_FaceBandaid", "DA_UIMetadata_PurchasableOffer_Skin_FaceBandaid", UiMetaDataSchemaError, null, "UIPurchasableOfferMetaDataItem_0", null, new("/Game/Pioneer/UI/Localization/ST_Character_FaceStyles.ST_Character_FaceStyles", "ID_FACESTYLE_BANDAIDCHEEK", null), "/Game/Pioneer/UI/Assets/Images/Battlepass/Skins/PuchasableOffer_Ryder_BandaidCheek_1-1.PuchasableOffer_Ryder_BandaidCheek_1-1", 1),
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/Skin/FaceDirtSpray/DA_UIMetadata_PurchasableOffer_Skin_FaceDirtSpray", "DA_UIMetadata_PurchasableOffer_Skin_FaceDirtSpray", UiMetaDataSchemaError, null, "UIPurchasableOfferMetaDataItem_0", null, new("/Game/Pioneer/UI/Localization/ST_Character_FaceStyles.ST_Character_FaceStyles", "ID_FACESTYLE_DIRTSPRAY", null), "/Game/Pioneer/UI/Assets/Images/Battlepass/Skins/PurchasableOffer_Voyager_DirtSpray_1-1.PurchasableOffer_Voyager_DirtSpray_1-1", 1),
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/Skin/FaceSport/DA_UIMetadata_PurchasableOffer_Skin_FaceSport", "DA_UIMetadata_PurchasableOffer_Skin_FaceSport", UiMetaDataSchemaError, null, "UIPurchasableOfferMetaDataItem_0", null, new("/Game/Pioneer/UI/Localization/ST_Character_FaceStyles.ST_Character_FaceStyles", "ID_FACESTYLE_SPORTFACEPAINT", null), "/Game/Pioneer/UI/Assets/Images/Battlepass/Skins/PurchasableOffer_Goalie_Sport_1-1.PurchasableOffer_Goalie_Sport_1-1", 1),
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/Skin/FirstAidKit_Attachment/DA_UIMetadata_PurchasableOffer_Skin_FirstAidKit_Attachment", "DA_UIMetadata_PurchasableOffer_Skin_FirstAidKit_Attachment", UiMetaDataSchemaError, null, "UIPurchasableOfferMetaDataItem_0", null, new("/Game/Pioneer/UI/Localization/ST_Character_BackpackAttachments.ST_Character_BackpackAttachments", "ID_CHARACTER_BACKPACKATTACHMENT_FIRSTAIDKIT", null), null, 1),
    ];
}
