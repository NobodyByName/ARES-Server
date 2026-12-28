using System.Collections.Immutable;

namespace Ares.Structs.Game.UI;

/// <summary>Cooked <c>DA_Persistence_PurchasableOffer_Skin_*</c> entry from <c>next-batch-ui-metadata-12.json</c>.</summary>
public sealed record UiMetadataBatch12PersistenceDefinition(
    string Name,
    string DataAssetPath,
    string IdentifierTag,
    int AssetId);

/// <summary>Cooked <c>DA_PurchasableOffer_*</c> entry from <c>next-batch-ui-metadata-12.json</c>. Unresolved import paths remain <see langword="null"/>.</summary>
public sealed record UiMetadataBatch12OfferDefinition(
    string Name,
    string DataAssetPath,
    int? PersistenceDataAssetImport,
    string? PersistenceDataAssetPath,
    int? DevelopmentAvailability);

/// <summary>Cooked <c>UIPurchasableOfferMetaDataItem_0</c> sub-export from <c>next-batch-ui-metadata-12.json</c>.</summary>
public sealed record UiMetadataBatch12OfferMetaDataItem(
    string SubExportName,
    int? PersistenceDataAssetImport,
    string? PersistenceDataAssetPath,
    string? OfferTitleNamespace,
    string? OfferTitleKey,
    string? OfferTitleSource,
    string? OfferImagePath,
    int? OfferType);

/// <summary>Cooked <c>DA_UIMetadata_PurchasableOffer_Skin_*</c> package from <c>next-batch-ui-metadata-12.json</c>. Undecoded outer export remains <see langword="null"/>.</summary>
public sealed record UiMetadataBatch12OfferMetaDataAsset(
    string Name,
    string DataAssetPath,
    string? UndecodedPrimaryMetaData,
    ImmutableArray<UiMetadataBatch12OfferMetaDataItem> Items);

/// <summary>
/// Verified catalog of all 25 cooked assets (33 exports) in <c>next-batch-ui-metadata-12.json</c>
/// from <c>/Game/Pioneer/UI/MetaData/</c> (8 <c>DA_Persistence_PurchasableOffer_Skin_*</c>, 9 <c>DA_PurchasableOffer_*</c>, 8 <c>DA_UIMetadata_PurchasableOffer_Skin_*</c>; 666 remaining).
/// All 8 undecoded outer <c>/Script/EmbarkUI.UIMetaDataAsset</c> exports, empty <c>Source</c> strings, absent fields, and unresolved import refs remain explicitly <see langword="null"/>.
/// </summary>
public static class UiMetadataBatch12Catalog
{
    /// <summary>All 8 purchasable offer skin persistence definitions in batch 12.</summary>
    public static ImmutableArray<UiMetadataBatch12PersistenceDefinition> PersistenceEntries { get; } =
    [
        new("DA_Persistence_PurchasableOffer_Skin_FullBeard", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Skin/FullBeard/DA_Persistence_PurchasableOffer_Skin_FullBeard", "Online.PurchasableOffer.Skin.FullBeard", -1547451009),
        new("DA_Persistence_PurchasableOffer_Skin_GasCanister", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Skin/GasCanister/DA_Persistence_PurchasableOffer_Skin_GasCanister", "Online.PurchasableOffer.Skin.GasCanister", 1168073014),
        new("DA_Persistence_PurchasableOffer_Skin_GoalieBlue", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Skin/GoalieBlue/DA_Persistence_PurchasableOffer_Skin_GoalieBlue", "Online.PurchasableOffer.Skin.GoalieBlue", -383128483),
        new("DA_Persistence_PurchasableOffer_Skin_GoalieDefault", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Skin/GoalieDefault/DA_Persistence_PurchasableOffer_Skin_GoalieDefault", "Online.PurchasableOffer.Skin.GoalieDefault", -744463260),
        new("DA_Persistence_PurchasableOffer_Skin_GoalieDetailToggle", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Skin/GoalieDetailToggle/DA_Persistence_PurchasableOffer_Skin_GoalieDetailToggle", "Online.PurchasableOffer.Skin.GoalieDetailToggle", -1174003797),
        new("DA_Persistence_PurchasableOffer_Skin_GoalieGreen", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Skin/GoalieGreen/DA_Persistence_PurchasableOffer_Skin_GoalieGreen", "Online.PurchasableOffer.Skin.GoalieGreen", -1514910351),
        new("DA_Persistence_PurchasableOffer_Skin_GoalieHeadToggle", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Skin/GoalieHeadToggle/DA_Persistence_PurchasableOffer_Skin_GoalieHeadToggle", "Online.PurchasableOffer.Skin.GoalieHeadToggle", 1849820777),
        new("DA_Persistence_PurchasableOffer_Skin_GoalieJacketToggle", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Skin/GoalieJacketToggle/DA_Persistence_PurchasableOffer_Skin_GoalieJacketToggle", "Online.PurchasableOffer.Skin.GoalieJacketToggle", 1871159528),
    ];

    /// <summary>All 9 purchasable offer definitions in batch 12.</summary>
    public static ImmutableArray<UiMetadataBatch12OfferDefinition> OfferEntries { get; } =
    [
        new("DA_PurchasableOffer_FuelCan", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Skin/FuelCan/DA_PurchasableOffer_FuelCan", -5, null, 2),
        new("DA_PurchasableOffer_FullBeard", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Skin/FullBeard/DA_PurchasableOffer_FullBeard", -5, null, 2),
        new("DA_PurchasableOffer_GasCanister", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Skin/GasCanister/DA_PurchasableOffer_GasCanister", -5, null, 2),
        new("DA_PurchasableOffer_GoalieBlue", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Skin/GoalieBlue/DA_PurchasableOffer_GoalieBlue", -5, null, 2),
        new("DA_PurchasableOffer_GoalieDefault", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Skin/GoalieDefault/DA_PurchasableOffer_GoalieDefault", -5, null, 2),
        new("DA_PurchasableOffer_GoalieDetailToggle", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Skin/GoalieDetailToggle/DA_PurchasableOffer_GoalieDetailToggle", -5, null, 2),
        new("DA_PurchasableOffer_GoalieGreen", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Skin/GoalieGreen/DA_PurchasableOffer_GoalieGreen", -5, null, 2),
        new("DA_PurchasableOffer_GoalieHeadToggle", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Skin/GoalieHeadToggle/DA_PurchasableOffer_GoalieHeadToggle", -5, null, 2),
        new("DA_PurchasableOffer_GoalieJacketToggle", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Skin/GoalieJacketToggle/DA_PurchasableOffer_GoalieJacketToggle", -5, null, 2),
    ];

    /// <summary>All 8 UI metadata packages (8 complete sub-exports, 8 undecoded outer exports) in batch 12.</summary>
    public static ImmutableArray<UiMetadataBatch12OfferMetaDataAsset> UiMetaDataAssets { get; } =
    [
        new("DA_UIMetadata_PurchasableOffer_Skin_FuelCan", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Skin/FuelCan/DA_UIMetadata_PurchasableOffer_Skin_FuelCan", null,
        [
            new("UIPurchasableOfferMetaDataItem_0", -8, null, "/Game/Pioneer/UI/Localization/ST_Character_BackpackAttachments.ST_Character_BackpackAttachments", "ID_CHARACTER_BACKPACKATTACHMENT_FUELCANISTER01A", null, "/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/FuelCanister_01_A/T_UI_Icon_BackpackAttachment_FuelCanister_01_A.T_UI_Icon_BackpackAttachment_FuelCanister_01_A", 1),
        ]),
        new("DA_UIMetadata_PurchasableOffer_Skin_FullBeard", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Skin/FullBeard/DA_UIMetadata_PurchasableOffer_Skin_FullBeard", null,
        [
            new("UIPurchasableOfferMetaDataItem_0", -8, null, "/Game/Pioneer/UI/Localization/ST_Character_FaceStyles.ST_Character_FaceStyles", "ID_FACESTYLE_BEARDFULL", null, "/Game/Pioneer/UI/Assets/Images/Battlepass/Skins/PurchasableOffer_Nurse_1-1_Beard.PurchasableOffer_Nurse_1-1_Beard", 1),
        ]),
        new("DA_UIMetadata_PurchasableOffer_Skin_GasCanister", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Skin/GasCanister/DA_UIMetadata_PurchasableOffer_Skin_GasCanister", null,
        [
            new("UIPurchasableOfferMetaDataItem_0", -8, null, "/Game/Pioneer/UI/Localization/ST_Character_BackpackAttachments.ST_Character_BackpackAttachments", "ID_CHARACTER_BACKPACKATTACHMENT_GASCANISTER01A", null, "/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/GasCanister_01_A/T_UI_Icon_BackpackAttachment_GasCanister_01_A.T_UI_Icon_BackpackAttachment_GasCanister_01_A", 1),
        ]),
        new("DA_UIMetadata_PurchasableOffer_Skin_GoalieBlue", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Skin/GoalieBlue/DA_UIMetadata_PurchasableOffer_Skin_GoalieBlue", null,
        [
            new("UIPurchasableOfferMetaDataItem_0", -8, null, "/Game/Pioneer/UI/Localization/ST_CharacterSkins.ST_CharacterSkins", "ID_PLAYERSKIN_GOALIE", null, "/Game/Pioneer/UI/Assets/Images/Battlepass/Skins/PurchasableOffer_Goalie_Outfit_Blue_1-2.PurchasableOffer_Goalie_Outfit_Blue_1-2", 1),
        ]),
        new("DA_UIMetadata_PurchasableOffer_Skin_GoalieDefault", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Skin/GoalieDefault/DA_UIMetadata_PurchasableOffer_Skin_GoalieDefault", null,
        [
            new("UIPurchasableOfferMetaDataItem_0", -8, null, "/Game/Pioneer/UI/Localization/ST_CharacterSkins.ST_CharacterSkins", "ID_PLAYERSKIN_GOALIE", null, "/Game/Pioneer/UI/Assets/Images/Battlepass/Skins/PurchasableOffer_Goalie_Outfit_Basic_1-2.PurchasableOffer_Goalie_Outfit_Basic_1-2", 1),
        ]),
        new("DA_UIMetadata_PurchasableOffer_Skin_GoalieDetailToggle", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Skin/GoalieDetailToggle/DA_UIMetadata_PurchasableOffer_Skin_GoalieDetailToggle", null,
        [
            new("UIPurchasableOfferMetaDataItem_0", -8, null, "/Game/Pioneer/UI/Localization/ST_CharacterSkins.ST_CharacterSkins", "ID_PLAYERSKIN_GOALIE", null, "/Game/Pioneer/UI/Assets/Images/Battlepass/Skins/PurchasableOffer_Goalie_Toggle_Pauldrons_1-1.PurchasableOffer_Goalie_Toggle_Pauldrons_1-1", 1),
        ]),
        new("DA_UIMetadata_PurchasableOffer_Skin_GoalieGreen", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Skin/GoalieGreen/DA_UIMetadata_PurchasableOffer_Skin_GoalieGreen", null,
        [
            new("UIPurchasableOfferMetaDataItem_0", -8, null, "/Game/Pioneer/UI/Localization/ST_CharacterSkins.ST_CharacterSkins", "ID_PLAYERSKIN_GOALIE", null, "/Game/Pioneer/UI/Assets/Images/Battlepass/Skins/PurchasableOffer_Goalie_Outfit_Green_1-2.PurchasableOffer_Goalie_Outfit_Green_1-2", 1),
        ]),
        new("DA_UIMetadata_PurchasableOffer_Skin_GoalieHeadToggle", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Skin/GoalieHeadToggle/DA_UIMetadata_PurchasableOffer_Skin_GoalieHeadToggle", null,
        [
            new("UIPurchasableOfferMetaDataItem_0", -8, null, "/Game/Pioneer/UI/Localization/ST_CharacterSkins.ST_CharacterSkins", "ID_PLAYERSKIN_GOALIE", null, "/Game/Pioneer/Items/Salvage/Trinket_FoodWrapper/T_UI_Icon_FoodWrapper.T_UI_Icon_FoodWrapper", 1),
        ]),
    ];
}
