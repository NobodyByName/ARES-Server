using System.Collections.Immutable;

namespace Ares.Structs.Game.Inventory;

/// <summary>Localized string reference extracted verbatim from UI metadata batch 4.</summary>
public sealed record UiMetaDataBatch4LocalizedString(string? Namespace, string? Key, string? Source);

/// <summary>Gameplay tag query extracted verbatim from an inventory filter metadata item in batch 4.</summary>
public sealed record UiMetaDataBatch4FilterQuery(ImmutableArray<string> TagDictionary, ImmutableArray<int> QueryTokenStream, string? AutoDescription);

/// <summary>Inventory filter metadata package and inner item extracted from batch 4.</summary>
public sealed record UiMetaDataBatch4InventoryFilterItem(string PackagePath, string AssetName, string OuterSchemaStatus, string? OuterProperties, string ExportName, string? InventoryFilterTag, UiMetaDataBatch4LocalizedString? DisplayName, string? IconPath, UiMetaDataBatch4FilterQuery? FilterQuery);

/// <summary>Player card navigation list metadata package and inner item extracted from batch 4.</summary>
public sealed record UiMetaDataBatch4PlayerCardNavigationListItem(string PackagePath, string AssetName, string OuterSchemaStatus, string? OuterProperties, string ExportName, string? NavigationTag, UiMetaDataBatch4LocalizedString? DisplayName, string? IconPath);

/// <summary>Persistence record for a purchasable offer extracted from batch 4.</summary>
public sealed record UiMetaDataBatch4PurchasableOfferPersistenceItem(string PackagePath, string AssetName, string? IdentifierTag, int? AssetId);

/// <summary>Purchasable offer data asset extracted from batch 4 (unresolved import refs left null).</summary>
public sealed record UiMetaDataBatch4PurchasableOfferItem(string PackagePath, string AssetName, string? PersistenceDataAssetPath, int? DevelopmentAvailability);

/// <summary>Purchasable offer UI metadata package and inner item extracted from batch 4.</summary>
public sealed record UiMetaDataBatch4PurchasableOfferMetaDataItem(string PackagePath, string AssetName, string OuterSchemaStatus, string? OuterProperties, string ExportName, string? PersistenceDataAssetPath, UiMetaDataBatch4LocalizedString? OfferTitle, string? OfferImagePath, int? OfferType);

/// <summary>
/// Verbatim catalog of the 25 packages (40 exports: 25 complete, 15 undecoded outer UIMetaDataAsset errors left null)
/// extracted from <c>/Game/Pioneer/UI/MetaData/</c> in <c>next-batch-ui-metadata-4.json</c>.
/// </summary>
public static class UiMetaDataBatchFourCatalog
{
    /// <summary>Exact schema error emitted for undecoded outer <c>/Script/EmbarkUI.UIMetaDataAsset</c> exports.</summary>
    public const string UiMetaDataSchemaError = "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset";

    /// <summary>All 3 <c>DA_UIMetaData_InventoryFilter_*</c> packages in batch 4.</summary>
    public static ImmutableArray<UiMetaDataBatch4InventoryFilterItem> InventoryFilters { get; } = [
        new UiMetaDataBatch4InventoryFilterItem("/Game/Pioneer/UI/MetaData/InventoryFilter/DA_UIMetaData_InventoryFilter_Tables", "DA_UIMetaData_InventoryFilter_Tables", UiMetaDataSchemaError, null, "UIInventoryFilterMetaDataItem_0", "UI.Inventory.CategoryFilter.Furniture.Tables", new UiMetaDataBatch4LocalizedString("/Game/Pioneer/UI/Localization/ST_Outpost_Furniture.ST_Outpost_Furniture", "ID_OUTPOST_FURNITURE_TABLES", null), "/Game/Pioneer/UI/Assets/ItemCategories/T_UI_Category_Table.T_UI_Category_Table", new UiMetaDataBatch4FilterQuery(["UI.ItemClassification.Category.Furniture.Tables"], [0, 1, 1, 1, 0], " ANY( UI.ItemClassification.Category.Furniture.Tables )")),
        new UiMetaDataBatch4InventoryFilterItem("/Game/Pioneer/UI/MetaData/InventoryFilter/DA_UIMetaData_InventoryFilter_Utility", "DA_UIMetaData_InventoryFilter_Utility", UiMetaDataSchemaError, null, "UIInventoryFilterMetaDataItem_0", "UI.Inventory.CategoryFilter.Utilities", new UiMetaDataBatch4LocalizedString("/Game/Pioneer/UI/Localization/ST_Inventory.ST_Inventory", "ID_INVENTORY_FILTER_QUICKUSE", null), "/Game/Pioneer/UI/Assets/ItemCategories/T_UI_ItemCategory_Utility.T_UI_ItemCategory_Utility", new UiMetaDataBatch4FilterQuery(["UI.ItemClassification.Category.Gadget", "UI.ItemClassification.Category.Utility.Tools", "UI.ItemClassification.Category.Utility.Regenerative", "UI.ItemClassification.Category.Utility.Mine", "UI.ItemClassification.Category.Utility.Grenade"], [0, 1, 1, 5, 0, 1, 2, 3, 4], " ANY( UI.ItemClassification.Category.Gadget,\n UI.ItemClassification.Category.Utility.Tools,\n UI.ItemClassification.Category.Utility.Regenerative,\n UI.ItemClassification.Category.Utility.Mine,\n UI.ItemClassification.Category.Utility.Grenade )")),
        new UiMetaDataBatch4InventoryFilterItem("/Game/Pioneer/UI/MetaData/InventoryFilter/DA_UIMetaData_InventoryFilter_Weapons", "DA_UIMetaData_InventoryFilter_Weapons", UiMetaDataSchemaError, null, "UIInventoryFilterMetaDataItem_0", "UI.Inventory.CategoryFilter.Weapons", new UiMetaDataBatch4LocalizedString("/Game/Pioneer/UI/Localization/ST_Inventory.ST_Inventory", "ID_INVENTORY_FILTER_WEAPONS", null), "/Game/Pioneer/UI/Assets/ItemCategories/T_UI_ItemCategory_Weapon.T_UI_ItemCategory_Weapon", new UiMetaDataBatch4FilterQuery(["UI.ItemClassification.Category.Firearm"], [0, 1, 1, 1, 0], " ANY( UI.ItemClassification.Category.Firearm )")),
    ];

    /// <summary>All 7 <c>DA_UIMetaData_PlayerCardNavigationListItem_*</c> packages in batch 4.</summary>
    public static ImmutableArray<UiMetaDataBatch4PlayerCardNavigationListItem> PlayerCardNavigationListItems { get; } = [
        new UiMetaDataBatch4PlayerCardNavigationListItem("/Game/Pioneer/UI/MetaData/PlayerCard/DA_UIMetaData_PlayerCardNavigationListItem_Background", "DA_UIMetaData_PlayerCardNavigationListItem_Background", UiMetaDataSchemaError, null, "UIPlayerCardNavigationListMetaDataItem_0", "UI.PlayerProfile.Card.Tab.Background", new UiMetaDataBatch4LocalizedString("/Game/Pioneer/UI/Localization/ST_PlayerProfile.ST_PlayerProfile", "ID_PLAYERPROFILE_BACKGROUNDS", null), "/Game/Pioneer/Core/UI/UI_Elements/Icons/Harvesters/T_IconHarverster.T_IconHarverster"),
        new UiMetaDataBatch4PlayerCardNavigationListItem("/Game/Pioneer/UI/MetaData/PlayerCard/DA_UIMetaData_PlayerCardNavigationListItem_Badge_First", "DA_UIMetaData_PlayerCardNavigationListItem_Badge_First", UiMetaDataSchemaError, null, "UIPlayerCardNavigationListMetaDataItem_0", "UI.PlayerProfile.Card.Tab.BadgeSlot_First", new UiMetaDataBatch4LocalizedString("/Game/Pioneer/UI/Localization/ST_PlayerProfile.ST_PlayerProfile", "ID_PLAYERPROFILE_BADGE_SLOT_FIRST", null), "/Game/Pioneer/Core/UI/UI_Elements/Icons/Harvesters/T_IconHarverster.T_IconHarverster"),
        new UiMetaDataBatch4PlayerCardNavigationListItem("/Game/Pioneer/UI/MetaData/PlayerCard/DA_UIMetaData_PlayerCardNavigationListItem_Badge_Second", "DA_UIMetaData_PlayerCardNavigationListItem_Badge_Second", UiMetaDataSchemaError, null, "UIPlayerCardNavigationListMetaDataItem_0", "UI.PlayerProfile.Card.Tab.BadgeSlot_Second", new UiMetaDataBatch4LocalizedString("/Game/Pioneer/UI/Localization/ST_PlayerProfile.ST_PlayerProfile", "ID_PLAYERPROFILE_BADGE_SLOT_SECOND", null), "/Game/Pioneer/Core/UI/UI_Elements/Icons/Harvesters/T_IconHarverster.T_IconHarverster"),
        new UiMetaDataBatch4PlayerCardNavigationListItem("/Game/Pioneer/UI/MetaData/PlayerCard/DA_UIMetaData_PlayerCardNavigationListItem_Badge_Third", "DA_UIMetaData_PlayerCardNavigationListItem_Badge_Third", UiMetaDataSchemaError, null, "UIPlayerCardNavigationListMetaDataItem_0", "UI.PlayerProfile.Card.Tab.BadgeSlot_Third", new UiMetaDataBatch4LocalizedString("/Game/Pioneer/UI/Localization/ST_PlayerProfile.ST_PlayerProfile", "ID_PLAYERPROFILE_BADGE_SLOT_THIRD", null), "/Game/Pioneer/Core/UI/UI_Elements/Icons/Harvesters/T_IconHarverster.T_IconHarverster"),
        new UiMetaDataBatch4PlayerCardNavigationListItem("/Game/Pioneer/UI/MetaData/PlayerCard/DA_UIMetaData_PlayerCardNavigationListItem_Frame", "DA_UIMetaData_PlayerCardNavigationListItem_Frame", UiMetaDataSchemaError, null, "UIPlayerCardNavigationListMetaDataItem_0", "UI.PlayerProfile.Card.Tab.Frame", new UiMetaDataBatch4LocalizedString("/Game/Pioneer/UI/Localization/ST_PlayerProfile.ST_PlayerProfile", "ID_PLAYERPROFILE_FRAMES", null), "/Game/Pioneer/Core/UI/UI_Elements/Icons/Harvesters/T_IconHarverster.T_IconHarverster"),
        new UiMetaDataBatch4PlayerCardNavigationListItem("/Game/Pioneer/UI/MetaData/PlayerCard/DA_UIMetaData_PlayerCardNavigationListItem_Pose", "DA_UIMetaData_PlayerCardNavigationListItem_Pose", UiMetaDataSchemaError, null, "UIPlayerCardNavigationListMetaDataItem_0", "UI.PlayerProfile.Card.Tab.Pose", new UiMetaDataBatch4LocalizedString("/Game/Pioneer/UI/Localization/ST_PlayerProfile.ST_PlayerProfile", "ID_PLAYERPROFILE_RAIDER_POSE", null), "/Game/Pioneer/Core/UI/UI_Elements/Icons/Harvesters/T_IconHarverster.T_IconHarverster"),
        new UiMetaDataBatch4PlayerCardNavigationListItem("/Game/Pioneer/UI/MetaData/PlayerCard/DA_UIMetaData_PlayerCardNavigationListItem_Title", "DA_UIMetaData_PlayerCardNavigationListItem_Title", UiMetaDataSchemaError, null, "UIPlayerCardNavigationListMetaDataItem_0", "UI.PlayerProfile.Card.Tab.Title", new UiMetaDataBatch4LocalizedString("/Game/Pioneer/UI/Localization/ST_PlayerProfile.ST_PlayerProfile", "ID_PLAYERPROFILE_TITLES", null), "/Game/Pioneer/Core/UI/UI_Elements/Icons/Harvesters/T_IconHarverster.T_IconHarverster"),
    ];

    /// <summary>All 5 <c>DA_Persistence_PurchasableOffer_*</c> packages in batch 4.</summary>
    public static ImmutableArray<UiMetaDataBatch4PurchasableOfferPersistenceItem> PurchasableOfferPersistences { get; } = [
        new UiMetaDataBatch4PurchasableOfferPersistenceItem("/Game/Pioneer/UI/MetaData/PurchasableOffers/Currencies/HardCurrency/DA_Persistence_PurchasableOffer_Currency_Hard", "DA_Persistence_PurchasableOffer_Currency_Hard", "Online.PurchasableOffer.Currency.Hard", -1865020628),
        new UiMetaDataBatch4PurchasableOfferPersistenceItem("/Game/Pioneer/UI/MetaData/PurchasableOffers/Currencies/SkillPoint/DA_Persistence_PurchasableOffer_Currency_SkillPoint", "DA_Persistence_PurchasableOffer_Currency_SkillPoint", "Online.PurchasableOffer.Currency.SkillPoint", 1866525791),
        new UiMetaDataBatch4PurchasableOfferPersistenceItem("/Game/Pioneer/UI/MetaData/PurchasableOffers/Currencies/SoftCurrency/DA_Persistence_PurchasableOffer_Currency_Soft", "DA_Persistence_PurchasableOffer_Currency_Soft", "Online.PurchasableOffer.Currency.Soft", 1083711880),
        new UiMetaDataBatch4PurchasableOfferPersistenceItem("/Game/Pioneer/UI/MetaData/PurchasableOffers/Currency/RaiderTokensLarge/DA_Persistence_PurchasableOffer_Currency_RaiderTokensLarge", "DA_Persistence_PurchasableOffer_Currency_RaiderTokensLarge", "Online.PurchasableOffer.Currency.RaiderTokensLarge", -864185711),
        new UiMetaDataBatch4PurchasableOfferPersistenceItem("/Game/Pioneer/UI/MetaData/PurchasableOffers/Emote/EmoteISeeYou/DA_Persistence_PurchasableOffer_Emote_EmoteISeeYou", "DA_Persistence_PurchasableOffer_Emote_EmoteISeeYou", "Online.PurchasableOffer.emote.EmoteISeeYou", -964590393),
    ];

    /// <summary>All 5 <c>DA_PurchasableOffer_*</c> packages in batch 4.</summary>
    public static ImmutableArray<UiMetaDataBatch4PurchasableOfferItem> PurchasableOffers { get; } = [
        new UiMetaDataBatch4PurchasableOfferItem("/Game/Pioneer/UI/MetaData/PurchasableOffers/Currencies/HardCurrency/DA_PurchasableOffer_Currency_Hard", "DA_PurchasableOffer_Currency_Hard", null, 2),
        new UiMetaDataBatch4PurchasableOfferItem("/Game/Pioneer/UI/MetaData/PurchasableOffers/Currencies/SkillPoint/DA_PurchasableOffer_Currency_SkillPoint", "DA_PurchasableOffer_Currency_SkillPoint", null, 2),
        new UiMetaDataBatch4PurchasableOfferItem("/Game/Pioneer/UI/MetaData/PurchasableOffers/Currencies/SoftCurrency/DA_PurchasableOffer_Currency_Soft", "DA_PurchasableOffer_Currency_Soft", null, 2),
        new UiMetaDataBatch4PurchasableOfferItem("/Game/Pioneer/UI/MetaData/PurchasableOffers/Currency/RaiderTokensLarge/DA_PurchasableOffer_RaiderTokensLarge", "DA_PurchasableOffer_RaiderTokensLarge", null, 2),
        new UiMetaDataBatch4PurchasableOfferItem("/Game/Pioneer/UI/MetaData/PurchasableOffers/Emote/EmoteISeeYou/DA_PurchasableOffer_EmoteISeeYou", "DA_PurchasableOffer_EmoteISeeYou", null, 2),
    ];

    /// <summary>All 5 <c>DA_UIMeta[Dd]ata_PurchasableOffer_*</c> packages in batch 4.</summary>
    public static ImmutableArray<UiMetaDataBatch4PurchasableOfferMetaDataItem> PurchasableOfferMetaDataItems { get; } = [
        new UiMetaDataBatch4PurchasableOfferMetaDataItem("/Game/Pioneer/UI/MetaData/PurchasableOffers/Currencies/HardCurrency/DA_UIMetaData_PurchasableOffer_Currency_Hard", "DA_UIMetaData_PurchasableOffer_Currency_Hard", UiMetaDataSchemaError, null, "UIPurchasableOfferMetaDataItem_0", null, new UiMetaDataBatch4LocalizedString("/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLE_CURRENCY_HARD", null), "/Game/Pioneer/Items/Currency/HardCurrency/T_UI_Currency_Hard_3d.T_UI_Currency_Hard_3d", 4),
        new UiMetaDataBatch4PurchasableOfferMetaDataItem("/Game/Pioneer/UI/MetaData/PurchasableOffers/Currencies/SkillPoint/DA_UIMetaData_PurchasableOffer_Currency_SkillPoint", "DA_UIMetaData_PurchasableOffer_Currency_SkillPoint", UiMetaDataSchemaError, null, "UIPurchasableOfferMetaDataItem_0", null, new UiMetaDataBatch4LocalizedString("/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLE_CURRENCY_SKILLPOINT", null), "/Game/Pioneer/Items/Currency/SkillPoints/T_UI_Currency_Skillpoint_3d.T_UI_Currency_Skillpoint_3d", 4),
        new UiMetaDataBatch4PurchasableOfferMetaDataItem("/Game/Pioneer/UI/MetaData/PurchasableOffers/Currencies/SoftCurrency/DA_UIMetaData_PurchasableOffer_Currency_Soft", "DA_UIMetaData_PurchasableOffer_Currency_Soft", UiMetaDataSchemaError, null, "UIPurchasableOfferMetaDataItem_0", null, new UiMetaDataBatch4LocalizedString("/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLE_CURRENCY_SOFT", null), "/Game/Pioneer/Items/_GENERATED_/P2Prototype/GrindCurrency/T_UI_Currency_Grind_3d.T_UI_Currency_Grind_3d", 4),
        new UiMetaDataBatch4PurchasableOfferMetaDataItem("/Game/Pioneer/UI/MetaData/PurchasableOffers/Currency/RaiderTokensLarge/DA_UIMetadata_PurchasableOffer_Currency_RaiderTokensLarge", "DA_UIMetadata_PurchasableOffer_Currency_RaiderTokensLarge", UiMetaDataSchemaError, null, "UIPurchasableOfferMetaDataItem_0", null, new UiMetaDataBatch4LocalizedString("/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLE_CURRENCY_HARD", null), "/Game/Pioneer/Items/Currency/HardCurrency/T_UI_Currency_Hard_3d.T_UI_Currency_Hard_3d", 4),
        new UiMetaDataBatch4PurchasableOfferMetaDataItem("/Game/Pioneer/UI/MetaData/PurchasableOffers/Emote/EmoteISeeYou/DA_UIMetadata_PurchasableOffer_Emote_EmoteISeeYou", "DA_UIMetadata_PurchasableOffer_Emote_EmoteISeeYou", UiMetaDataSchemaError, null, "UIPurchasableOfferMetaDataItem_0", null, new UiMetaDataBatch4LocalizedString("/Game/Pioneer/UI/Localization/ST_Emotes.ST_Emotes", "ID_EMOTES_ISEEYOU", null), "/Game/Pioneer/Items/Emotes/ISeeYou/T_UI_Icon_Emote_ISeeYou.T_UI_Icon_Emote_ISeeYou", null),
    ];
}
