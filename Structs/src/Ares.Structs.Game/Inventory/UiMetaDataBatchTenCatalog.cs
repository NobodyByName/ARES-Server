using System.Collections.Immutable;

namespace Ares.Structs.Game.Inventory;

/// <summary>Localized string reference extracted verbatim from UI metadata batch 10.</summary>
public sealed record UiMetaDataBatch10LocalizedString(string? Namespace, string? Key, string? Source);

/// <summary>Persistence record for a purchasable offer extracted from batch 10.</summary>
public sealed record UiMetaDataBatch10PurchasableOfferPersistenceItem(string PackagePath, string AssetName, string? IdentifierTag, int? AssetId);

/// <summary>Purchasable offer data asset extracted from batch 10 (unresolved import refs left null).</summary>
public sealed record UiMetaDataBatch10PurchasableOfferItem(string PackagePath, string AssetName, string? PersistenceDataAssetPath, int? DevelopmentAvailability);

/// <summary>Purchasable offer UI metadata package and inner item extracted from batch 10.</summary>
public sealed record UiMetaDataBatch10PurchasableOfferMetaDataItem(string PackagePath, string AssetName, string OuterSchemaStatus, string? OuterProperties, string ExportName, string? PersistenceDataAssetPath, UiMetaDataBatch10LocalizedString? OfferTitle, string? OfferImagePath, int? OfferType);

/// <summary>
/// Verbatim catalog of the 25 packages (34 exports: 25 complete, 9 undecoded outer UIMetaDataAsset errors left null)
/// extracted from <c>/Game/Pioneer/UI/MetaData/</c> in <c>next-batch-ui-metadata-10.json</c>.
/// </summary>
public static class UiMetaDataBatchTenCatalog
{
    /// <summary>Exact schema error emitted for undecoded outer <c>/Script/EmbarkUI.UIMetaDataAsset</c> exports.</summary>
    public const string UiMetaDataSchemaError = "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset";

    /// <summary>All 8 <c>DA_Persistence_PurchasableOffer_*</c> packages in batch 10.</summary>
    public static ImmutableArray<UiMetaDataBatch10PurchasableOfferPersistenceItem> PurchasableOfferPersistences { get; } = [
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/ItemPackage/SkeletonKeyBundle/DA_Persistence_PurchasableOffer_ItemPackage_SkeletonKeyBundle", "DA_Persistence_PurchasableOffer_ItemPackage_SkeletonKeyBundle", "Online.PurchasableOffer.ItemPackage.SkeletonKeyBundle", -1132338464),
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/Misc/EmoteFists/DA_Persistence_PurchasableOffer_Misc_EmoteFists", "DA_Persistence_PurchasableOffer_Misc_EmoteFists", "Online.PurchasableOffer.Misc.EmoteFists", 1585329118),
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/Misc/MobilityBundle/DA_Persistence_PurchasableOffer_Misc_MobilityBundle", "DA_Persistence_PurchasableOffer_Misc_MobilityBundle", "Online.PurchasableOffer.Misc.MobilityBundle", 12443686),
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/Misc/RaiderTokens100/DA_Persistence_PurchasableOffer_Misc_RaiderTokens100", "DA_Persistence_PurchasableOffer_Misc_RaiderTokens100", "Online.PurchasableOffer.Misc.RaiderTokens100", 711460192),
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/Misc/RaiderTokens200/DA_Persistence_PurchasableOffer_Misc_RaiderTokens200", "DA_Persistence_PurchasableOffer_Misc_RaiderTokens200", "Online.PurchasableOffer.Misc.RaiderTokens200", -1194495113),
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/Misc/RaiderTokens300/DA_Persistence_PurchasableOffer_Misc_RaiderTokens300", "DA_Persistence_PurchasableOffer_Misc_RaiderTokens300", "Online.PurchasableOffer.Misc.RaiderTokens300", -304791320),
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/Misc/RaiderTokens50/DA_Persistence_PurchasableOffer_Skin_RaiderTokens50", "DA_Persistence_PurchasableOffer_Skin_RaiderTokens50", "Online.PurchasableOffer.Skin.RaiderTokens50", 1812852769),
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/Skin/BattlePassScoutBackpack/DA_Persistence_PurchasableOffer_Skin_BattlePassScoutBackpack", "DA_Persistence_PurchasableOffer_Skin_BattlePassScoutBackpack", "Online.PurchasableOffer.Skin.BattlePassScoutBackpack", -737264874),
    ];

    /// <summary>All 8 <c>DA_PurchasableOffer_*</c> packages in batch 10.</summary>
    public static ImmutableArray<UiMetaDataBatch10PurchasableOfferItem> PurchasableOffers { get; } = [
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/ItemPackage/SkeletonKeyBundle/DA_PurchasableOffer_SkeletonKeyBundle", "DA_PurchasableOffer_SkeletonKeyBundle", null, 2),
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/Misc/EmoteFists/DA_PurchasableOffer_EmoteFists", "DA_PurchasableOffer_EmoteFists", null, 2),
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/Misc/MobilityBundle/DA_PurchasableOffer_MobilityBundle", "DA_PurchasableOffer_MobilityBundle", null, 2),
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/Misc/RaiderTokens100/DA_PurchasableOffer_RaiderTokens100", "DA_PurchasableOffer_RaiderTokens100", null, 2),
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/Misc/RaiderTokens200/DA_PurchasableOffer_RaiderTokens200", "DA_PurchasableOffer_RaiderTokens200", null, 2),
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/Misc/RaiderTokens300/DA_PurchasableOffer_RaiderTokens300", "DA_PurchasableOffer_RaiderTokens300", null, 2),
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/Misc/RaiderTokens50/DA_PurchasableOffer_RaiderTokens50", "DA_PurchasableOffer_RaiderTokens50", null, 2),
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/Skin/BattlePassScoutBackpack/DA_PurchasableOffer_BattlePassScoutBackpack", "DA_PurchasableOffer_BattlePassScoutBackpack", null, 2),
    ];

    /// <summary>All 9 <c>DA_UIMetadata_PurchasableOffer_*</c> packages in batch 10.</summary>
    public static ImmutableArray<UiMetaDataBatch10PurchasableOfferMetaDataItem> PurchasableOfferMetaDataItems { get; } = [
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/ItemPackage/ScoutBundle/DA_UIMetadata_PurchasableOffer_ItemPackage_ScoutBundle", "DA_UIMetadata_PurchasableOffer_ItemPackage_ScoutBundle", UiMetaDataSchemaError, null, "UIPurchasableOfferMetaDataItem_0", null, new("/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLE_ITEMBUNDLE_SCOUT", null), "/Game/Pioneer/UI/Assets/Images/Battlepass/Crates/T_UI_Deck_Crate_Generic_1x1.T_UI_Deck_Crate_Generic_1x1", 5),
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/ItemPackage/SkeletonKeyBundle/DA_UIMetadata_PurchasableOffer_ItemPackage_SkeletonKeyBundle", "DA_UIMetadata_PurchasableOffer_ItemPackage_SkeletonKeyBundle", UiMetaDataSchemaError, null, "UIPurchasableOfferMetaDataItem_0", null, new("/Game/Pioneer/UI/Localization/ST_BattlePass.ST_BattlePass", "ID_BATTLEPASS_ITEM_PACK", null), "/Game/Pioneer/UI/Assets/Images/Battlepass/Crates/T_UI_Deck_Crate_Generic_1x1.T_UI_Deck_Crate_Generic_1x1", 5),
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/Misc/EmoteFists/DA_UIMetadata_PurchasableOffer_Misc_EmoteFists", "DA_UIMetadata_PurchasableOffer_Misc_EmoteFists", UiMetaDataSchemaError, null, "UIPurchasableOfferMetaDataItem_0", null, new("/Game/Pioneer/UI/Localization/ST_Emotes.ST_Emotes", "ID_EMOTES_FISTSHAKES_00", null), "/Game/Pioneer/Items/Emotes/FistShakes_00/T_UI_Icon_Emote_FistShakes_00.T_UI_Icon_Emote_FistShakes_00", null),
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/Misc/MobilityBundle/DA_UIMetadata_PurchasableOffer_Misc_MobilityBundle", "DA_UIMetadata_PurchasableOffer_Misc_MobilityBundle", UiMetaDataSchemaError, null, "UIPurchasableOfferMetaDataItem_0", null, new("/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLE_ITEMBUNDLE_FASTPHANTOMPACK", null), "/Game/Pioneer/UI/Assets/Images/Battlepass/Crates/T_UI_Deck_Crate_Generic_1x1.T_UI_Deck_Crate_Generic_1x1", null),
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/Misc/RaiderTokens100/DA_UIMetadata_PurchasableOffer_Misc_RaiderTokens100", "DA_UIMetadata_PurchasableOffer_Misc_RaiderTokens100", UiMetaDataSchemaError, null, "UIPurchasableOfferMetaDataItem_0", null, new("/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLE_CURRENCY_HARD", null), "/Game/Pioneer/UI/Assets/Images/Battlepass/Currency/T_UI_Currency_RaiderDeck_100.T_UI_Currency_RaiderDeck_100", 4),
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/Misc/RaiderTokens200/DA_UIMetadata_PurchasableOffer_Misc_RaiderTokens200", "DA_UIMetadata_PurchasableOffer_Misc_RaiderTokens200", UiMetaDataSchemaError, null, "UIPurchasableOfferMetaDataItem_0", null, new("/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLE_CURRENCY_HARD", null), "/Game/Pioneer/UI/Assets/Images/Battlepass/Currency/T_UI_Currency_RaiderDeck_200.T_UI_Currency_RaiderDeck_200", 4),
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/Misc/RaiderTokens300/DA_UIMetadata_PurchasableOffer_Misc_RaiderTokens300", "DA_UIMetadata_PurchasableOffer_Misc_RaiderTokens300", UiMetaDataSchemaError, null, "UIPurchasableOfferMetaDataItem_0", null, new("/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLE_CURRENCY_HARD", null), "/Game/Pioneer/UI/Assets/Images/Battlepass/Currency/T_UI_Currency_RaiderDeck_300.T_UI_Currency_RaiderDeck_300", 4),
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/Misc/RaiderTokens50/DA_UIMetadata_PurchasableOffer_Skin_RaiderTokens50", "DA_UIMetadata_PurchasableOffer_Skin_RaiderTokens50", UiMetaDataSchemaError, null, "UIPurchasableOfferMetaDataItem_0", null, new("/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLE_CURRENCY_HARD", null), "/Game/Pioneer/UI/Assets/Images/Battlepass/Currency/T_UI_Currency_RaiderDeck_50.T_UI_Currency_RaiderDeck_50", 4),
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/Skin/BattlePassScoutBackpack/DA_UIMetadata_PurchasableOffer_Skin_BattlePassScoutBackpack", "DA_UIMetadata_PurchasableOffer_Skin_BattlePassScoutBackpack", UiMetaDataSchemaError, null, "UIPurchasableOfferMetaDataItem_0", null, new("/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLEOFFER_SKIN_BACKPACK_SCOUT", null), "/Game/Pioneer/UI/Assets/Images/Battlepass/Backpacks/PurchasableOffer_Ryder_Backpack_1-2.PurchasableOffer_Ryder_Backpack_1-2", 1),
    ];
}
