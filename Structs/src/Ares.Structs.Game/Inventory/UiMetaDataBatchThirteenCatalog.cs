using System.Collections.Immutable;

namespace Ares.Structs.Game.Inventory;

/// <summary>Localized string reference extracted verbatim from UI metadata batch 13.</summary>
public sealed record UiMetaDataBatch13LocalizedString(string? Namespace, string? Key, string? Source);

/// <summary>Persistence record for a purchasable offer extracted from batch 13.</summary>
public sealed record UiMetaDataBatch13PurchasableOfferPersistenceItem(string PackagePath, string AssetName, string? IdentifierTag, int? AssetId);

/// <summary>Purchasable offer data asset extracted from batch 13 (unresolved import refs left null).</summary>
public sealed record UiMetaDataBatch13PurchasableOfferItem(string PackagePath, string AssetName, string? PersistenceDataAssetPath, int? DevelopmentAvailability);

/// <summary>Purchasable offer UI metadata package and inner item extracted from batch 13.</summary>
public sealed record UiMetaDataBatch13PurchasableOfferMetaDataItem(string PackagePath, string AssetName, string OuterSchemaStatus, string? OuterProperties, string ExportName, string? PersistenceDataAssetPath, UiMetaDataBatch13LocalizedString? OfferTitle, string? OfferImagePath, int? OfferType);

/// <summary>
/// Verbatim catalog of the 25 packages (34 exports: 25 complete, 9 undecoded outer UIMetaDataAsset errors left null)
/// extracted from <c>/Game/Pioneer/UI/MetaData/</c> in <c>next-batch-ui-metadata-13.json</c>.
/// </summary>
public static class UiMetaDataBatchThirteenCatalog
{
    /// <summary>Exact schema error emitted for undecoded outer <c>/Script/EmbarkUI.UIMetaDataAsset</c> exports.</summary>
    public const string UiMetaDataSchemaError = "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset";

    /// <summary>All 8 <c>DA_Persistence_PurchasableOffer_Skin_*</c> packages in batch 13.</summary>
    public static ImmutableArray<UiMetaDataBatch13PurchasableOfferPersistenceItem> PurchasableOfferPersistences { get; } = [
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/Skin/GoalieYellowBlack/DA_Persistence_PurchasableOffer_Skin_GoalieYellowBlack", "DA_Persistence_PurchasableOffer_Skin_GoalieYellowBlack", "Online.PurchasableOffer.Skin.GoalieYellowBlack", -361985309),
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/Skin/HairBowlCut/DA_Persistence_PurchasableOffer_Skin_HairBowlCut", "DA_Persistence_PurchasableOffer_Skin_HairBowlCut", "Online.PurchasableOffer.Skin.HairBowlCut", 582112524),
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/Skin/HairMullet/DA_Persistence_PurchasableOffer_Skin_HairMullet", "DA_Persistence_PurchasableOffer_Skin_HairMullet", "Online.PurchasableOffer.Skin.HairMullet", -283691854),
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/Skin/HairRecede/DA_Persistence_PurchasableOffer_Skin_HairRecede", "DA_Persistence_PurchasableOffer_Skin_HairRecede", "Online.PurchasableOffer.Skin.HairRecede", 1538726569),
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/Skin/HardcaseBackpackGreen/DA_Persistence_PurchasableOffer_Skin_HardcaseBackpackGreen", "DA_Persistence_PurchasableOffer_Skin_HardcaseBackpackGreen", "Online.PurchasableOffer.Skin.HardcaseBackpackGreen", -330772531),
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/Skin/HockeyRaiderTool/DA_Persistence_PurchasableOffer_Skin_HockeyRaiderTool", "DA_Persistence_PurchasableOffer_Skin_HockeyRaiderTool", "Online.PurchasableOffer.Skin.HockeyRaiderTool", 1843323629),
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/Skin/LizzardBackpackCharm/DA_Persistence_PurchasableOffer_Skin_LizzardBackpackCharm", "DA_Persistence_PurchasableOffer_Skin_LizzardBackpackCharm", "Online.PurchasableOffer.Skin.LizzardBackpackCharm", -1873499377),
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/Skin/RyderBlue/DA_Persistence_PurchasableOffer_Skin_RyderBlue", "DA_Persistence_PurchasableOffer_Skin_RyderBlue", "Online.PurchasableOffer.Skin.RyderBlue", 1038717444),
    ];

    /// <summary>All 8 <c>DA_PurchasableOffer_*</c> packages in batch 13.</summary>
    public static ImmutableArray<UiMetaDataBatch13PurchasableOfferItem> PurchasableOffers { get; } = [
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/Skin/GoalieYellowBlack/DA_PurchasableOffer_GoalieYellowBlack", "DA_PurchasableOffer_GoalieYellowBlack", null, 2),
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/Skin/HairBowlCut/DA_PurchasableOffer_HairBowlCut", "DA_PurchasableOffer_HairBowlCut", null, 2),
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/Skin/HairMullet/DA_PurchasableOffer_HairMullet", "DA_PurchasableOffer_HairMullet", null, 2),
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/Skin/HairRecede/DA_PurchasableOffer_HairRecede", "DA_PurchasableOffer_HairRecede", null, 2),
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/Skin/HardcaseBackpackGreen/DA_PurchasableOffer_HardcaseBackpackGreen", "DA_PurchasableOffer_HardcaseBackpackGreen", null, 2),
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/Skin/HockeyRaiderTool/DA_PurchasableOffer_HockeyRaiderTool", "DA_PurchasableOffer_HockeyRaiderTool", null, 2),
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/Skin/LizzardBackpackCharm/DA_PurchasableOffer_LizzardBackpackCharm", "DA_PurchasableOffer_LizzardBackpackCharm", null, 2),
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/Skin/RyderBlue/DA_PurchasableOffer_RyderBlue", "DA_PurchasableOffer_RyderBlue", null, 2),
    ];

    /// <summary>All 9 <c>DA_UIMetadata_PurchasableOffer_Skin_*</c> packages in batch 13.</summary>
    public static ImmutableArray<UiMetaDataBatch13PurchasableOfferMetaDataItem> PurchasableOfferMetaDataItems { get; } = [
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/Skin/GoalieJacketToggle/DA_UIMetadata_PurchasableOffer_Skin_GoalieJacketToggle", "DA_UIMetadata_PurchasableOffer_Skin_GoalieJacketToggle", UiMetaDataSchemaError, null, "UIPurchasableOfferMetaDataItem_0", null, new("/Game/Pioneer/UI/Localization/ST_CharacterSkins.ST_CharacterSkins", "ID_PLAYERSKIN_GOALIE", null), "/Game/Pioneer/Items/Salvage/Trinket_FoodWrapper/T_UI_Icon_FoodWrapper.T_UI_Icon_FoodWrapper", 1),
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/Skin/GoalieYellowBlack/DA_UIMetadata_PurchasableOffer_Skin_GoalieYellowBlack", "DA_UIMetadata_PurchasableOffer_Skin_GoalieYellowBlack", UiMetaDataSchemaError, null, "UIPurchasableOfferMetaDataItem_0", null, new("/Game/Pioneer/UI/Localization/ST_CharacterSkins.ST_CharacterSkins", "ID_PLAYERSKIN_GOALIE", null), "/Game/Pioneer/UI/Assets/Images/Battlepass/Skins/PurchasableOffer_Goalie_Outfit_Gold_1-1.PurchasableOffer_Goalie_Outfit_Gold_1-1", 1),
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/Skin/HairBowlCut/DA_UIMetadata_PurchasableOffer_Skin_HairBowlCut", "DA_UIMetadata_PurchasableOffer_Skin_HairBowlCut", UiMetaDataSchemaError, null, "UIPurchasableOfferMetaDataItem_0", null, new("/Game/Pioneer/UI/Localization/ST_Customization_Hair.ST_Customization_Hair", "ID_CUSTOMIZATION_HAIR_BOWLCUT", null), "/Game/Pioneer/UI/Assets/Images/Battlepass/Skins/PurchasableOffer_Goalie_HairBowl_1-1.PurchasableOffer_Goalie_HairBowl_1-1", 1),
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/Skin/HairMullet/DA_UIMetadata_PurchasableOffer_Skin_HairMullet", "DA_UIMetadata_PurchasableOffer_Skin_HairMullet", UiMetaDataSchemaError, null, "UIPurchasableOfferMetaDataItem_0", null, new("/Game/Pioneer/UI/Localization/ST_CharacterCustomizationOptions.ST_CharacterCustomizationOptions", "ID_CHARACTERCUSTOMIZATIONOPTIONS_MULLET", null), "/Game/Pioneer/UI/Assets/Images/Battlepass/Skins/PurchasableOffer_Ryder_HairMullet_1-1.PurchasableOffer_Ryder_HairMullet_1-1", 1),
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/Skin/HairRecede/DA_UIMetadata_PurchasableOffer_Skin_HairRecede", "DA_UIMetadata_PurchasableOffer_Skin_HairRecede", UiMetaDataSchemaError, null, "UIPurchasableOfferMetaDataItem_0", null, new("/Game/Pioneer/UI/Localization/ST_CharacterCustomizationOptions.ST_CharacterCustomizationOptions", "ID_CHARACTERCUSTOMIZATIONOPTIONS_RECEDE", null), "/Game/Pioneer/UI/Assets/Images/Battlepass/Skins/PurchasableOffer_Voyager_HairRecede_1-1.PurchasableOffer_Voyager_HairRecede_1-1", 1),
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/Skin/HardcaseBackpackGreen/DA_UIMetadata_PurchasableOffer_Skin_HardcaseBackpackGreen", "DA_UIMetadata_PurchasableOffer_Skin_HardcaseBackpackGreen", UiMetaDataSchemaError, null, "UIPurchasableOfferMetaDataItem_0", null, new("/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLE_SKIN_HARDCASEBACKPACK", null), "/Game/Pioneer/UI/Assets/Images/Battlepass/Backpacks/PurchasableOffers_Voyager_Backpack_1-2.PurchasableOffers_Voyager_Backpack_1-2", 1),
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/Skin/HockeyRaiderTool/DA_UIMetadata_PurchasableOffer_Skin_HockeyRaiderTool", "DA_UIMetadata_PurchasableOffer_Skin_HockeyRaiderTool", UiMetaDataSchemaError, null, "UIPurchasableOfferMetaDataItem_0", null, new("/Game/Pioneer/UI/Localization/ST_Customization_RaiderToolSkins.ST_Customization_RaiderToolSkins", "ID_RAIDERTOOLCOSMETIC_HOCKEYSTICKAXEOPTION2", null), "/Game/Pioneer/UI/Assets/Images/Battlepass/Skins/PurchasableOffer_Goalie_RaiderTool_1-1.PurchasableOffer_Goalie_RaiderTool_1-1", 1),
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/Skin/LizzardBackpackCharm/DA_UIMetadata_PurchasableOffer_Skin_LizzardBackpackCharm", "DA_UIMetadata_PurchasableOffer_Skin_LizzardBackpackCharm", UiMetaDataSchemaError, null, "UIPurchasableOfferMetaDataItem_0", null, new("/Game/Pioneer/UI/Localization/ST_Customization_Charms.ST_Customization_Charms", "ID_CUSTOMIZATION_CHARM_TOYLIZARD", null), "/Game/Pioneer/Items/Salvage/Trinket_FoodWrapper/T_UI_Icon_FoodWrapper.T_UI_Icon_FoodWrapper", 1),
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/Skin/RyderBlue/DA_UIMetadata_PurchasableOffer_Skin_RyderBlue", "DA_UIMetadata_PurchasableOffer_Skin_RyderBlue", UiMetaDataSchemaError, null, "UIPurchasableOfferMetaDataItem_0", null, new("/Game/Pioneer/UI/Localization/ST_CharacterSkins.ST_CharacterSkins", "ID_PLAYERSKIN_LEMANS", null), "/Game/Pioneer/UI/Assets/Images/Battlepass/Skins/PurchasableOffer_Ryder_OutfitBlue_1-2.PurchasableOffer_Ryder_OutfitBlue_1-2", 1),
    ];
}
