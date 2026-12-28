using System.Collections.Immutable;

namespace Ares.Structs.Game.Inventory;

/// <summary>Localized string reference extracted verbatim from UI metadata batch 5.</summary>
public sealed record UiMetaDataBatch5LocalizedString(string? Namespace, string? Key, string? Source);

/// <summary>Persistence record for a purchasable offer extracted from batch 5.</summary>
public sealed record UiMetaDataBatch5PurchasableOfferPersistenceItem(string PackagePath, string AssetName, string? IdentifierTag, int? AssetId);

/// <summary>Purchasable offer data asset extracted from batch 5 (unresolved import refs left null).</summary>
public sealed record UiMetaDataBatch5PurchasableOfferItem(string PackagePath, string AssetName, string? PersistenceDataAssetPath, int? DevelopmentAvailability);

/// <summary>Purchasable offer UI metadata package and inner item extracted from batch 5.</summary>
public sealed record UiMetaDataBatch5PurchasableOfferMetaDataItem(string PackagePath, string AssetName, string OuterSchemaStatus, string? OuterProperties, string ExportName, string? PersistenceDataAssetPath, UiMetaDataBatch5LocalizedString? OfferTitle, string? OfferImagePath, int? OfferType);

/// <summary>
/// Verbatim catalog of the 25 packages (33 exports: 25 complete, 8 undecoded outer UIMetaDataAsset errors left null)
/// extracted from <c>/Game/Pioneer/UI/MetaData/</c> in <c>next-batch-ui-metadata-5.json</c>.
/// </summary>
public static class UiMetaDataBatchFiveCatalog
{
    /// <summary>Exact schema error emitted for undecoded outer <c>/Script/EmbarkUI.UIMetaDataAsset</c> exports.</summary>
    public const string UiMetaDataSchemaError = "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset";

    /// <summary>All 9 <c>DA_Persistence_PurchasableOffer_*</c> packages in batch 5.</summary>
    public static ImmutableArray<UiMetaDataBatch5PurchasableOfferPersistenceItem> PurchasableOfferPersistences { get; } = [
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/Emote/EmoteScoutAhead2/DA_Persistence_PurchasableOffer_Misc_EmoteScoutAhead2", "DA_Persistence_PurchasableOffer_Misc_EmoteScoutAhead2", "Online.PurchasableOffer.Misc.EmoteScoutAhead2", 645748377),
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/Emote/EmoteSquatting/DA_Persistence_PurchasableOffer_Emote_EmoteSquatting", "DA_Persistence_PurchasableOffer_Emote_EmoteSquatting", "Online.PurchasableOffer.emote.EmoteSquatting", -1213527521),
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/ItemBundles/AdvancedItemPackage/DA_Persistence_PurchasableOffer_ItemBundle_AdvancedItemPackage", "DA_Persistence_PurchasableOffer_ItemBundle_AdvancedItemPackage", "Online.PurchasableOffer.ItemBundle.AdvancedItemPackage", -1185363994),
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/ItemBundles/AngledGripIIIRecipePackage/DA_Persistence_PurchasableOffer_ItemBundle_AngledGripIIIRecipePackage", "DA_Persistence_PurchasableOffer_ItemBundle_AngledGripIIIRecipePackage", "Online.PurchasableOffer.ItemBundle.AngledGripIIIRecipePackage", 1804639173),
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/ItemBundles/ArpeggioRecipePackage/DA_Persistence_PurchasableOffer_ItemBundle_ArpeggioRecipePackage_01", "DA_Persistence_PurchasableOffer_ItemBundle_ArpeggioRecipePackage_01", "Online.PurchasableOffer.ItemBundle.ArpeggioRecipePackage", 535664238),
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/ItemBundles/BasicMaterialPackage/DA_Persistence_PurchasableOffer_ItemBundle_BasicMaterialPackage", "DA_Persistence_PurchasableOffer_ItemBundle_BasicMaterialPackage", "Online.PurchasableOffer.ItemBundle.BasicMaterialPackage", -404019041),
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/ItemBundles/BenchInstallationPackage/DA_Persistence_PurchasableOffer_ItemBundle_BenchInstallationPackage_01", "DA_Persistence_PurchasableOffer_ItemBundle_BenchInstallationPackage_01", "Online.PurchasableOffer.ItemBundle.BenchInstallationPackage", -1158982509),
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/ItemBundles/CompensatorIIIRecipePackage/DA_Persistence_PurchasableOffer_ItemBundle_CompensatorIIIRecipePackage", "DA_Persistence_PurchasableOffer_ItemBundle_CompensatorIIIRecipePackage", "Online.PurchasableOffer.ItemBundle.CompensatorIIIRecipePackage", -374663410),
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/ItemBundles/CompensatorIIRecipePackage/DA_Persistence_PurchasableOffer_ItemBundle_CompensatorIIRecipePackage", "DA_Persistence_PurchasableOffer_ItemBundle_CompensatorIIRecipePackage", "Online.PurchasableOffer.ItemBundle.CompensatorIIRecipePackage", 962221709),
    ];

    /// <summary>All 8 <c>DA_PurchasableOffer_*</c> packages in batch 5.</summary>
    public static ImmutableArray<UiMetaDataBatch5PurchasableOfferItem> PurchasableOffers { get; } = [
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/Emote/EmoteScoutAhead2/DA_PurchasableOffer_EmoteScoutAhead2", "DA_PurchasableOffer_EmoteScoutAhead2", null, 2),
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/Emote/EmoteSquatting/DA_PurchasableOffer_EmoteSquatting", "DA_PurchasableOffer_EmoteSquatting", null, 2),
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/ItemBundles/AdvancedItemPackage/DA_PurchasableOffer_ItemBundle_AdvancedItemPackage", "DA_PurchasableOffer_ItemBundle_AdvancedItemPackage", null, 2),
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/ItemBundles/AngledGripIIIRecipePackage/DA_PurchasableOffer_ItemBundle_AngledGripIIIRecipePackage", "DA_PurchasableOffer_ItemBundle_AngledGripIIIRecipePackage", null, 2),
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/ItemBundles/ArpeggioRecipePackage/DA_PurchasableOffer_ItemBundle_ArpeggioRecipePackage_01", "DA_PurchasableOffer_ItemBundle_ArpeggioRecipePackage_01", null, 2),
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/ItemBundles/BasicMaterialPackage/DA_PurchasableOffer_ItemBundle_BasicMaterialPackage", "DA_PurchasableOffer_ItemBundle_BasicMaterialPackage", null, 2),
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/ItemBundles/BenchInstallationPackage/DA_PurchasableOffer_ItemBundle_BenchInstallationPackage_01", "DA_PurchasableOffer_ItemBundle_BenchInstallationPackage_01", null, 2),
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/ItemBundles/CompensatorIIIRecipePackage/DA_PurchasableOffer_ItemBundle_CompensatorIIIRecipePackage", "DA_PurchasableOffer_ItemBundle_CompensatorIIIRecipePackage", null, 2),
    ];

    /// <summary>All 8 <c>DA_UIMeta[Dd]ata_PurchasableOffer_*</c> packages in batch 5.</summary>
    public static ImmutableArray<UiMetaDataBatch5PurchasableOfferMetaDataItem> PurchasableOfferMetaDataItems { get; } = [
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/Emote/EmoteScoutAhead2/DA_UIMetadata_PurchasableOffer_Misc_EmoteScoutAhead2", "DA_UIMetadata_PurchasableOffer_Misc_EmoteScoutAhead2", UiMetaDataSchemaError, null, "UIPurchasableOfferMetaDataItem_0", null, new("/Game/Pioneer/UI/Localization/ST_Emotes.ST_Emotes", "ID_EMOTES_SCOUTAHEAD00", null), "/Game/Pioneer/Items/Emotes/ScoutAhead_01/T_UI_Icon_Emote_ScoutAhead_01.T_UI_Icon_Emote_ScoutAhead_01", null),
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/Emote/EmoteSquatting/DA_UIMetadata_PurchasableOffer_Emote_EmoteSquatting", "DA_UIMetadata_PurchasableOffer_Emote_EmoteSquatting", UiMetaDataSchemaError, null, "UIPurchasableOfferMetaDataItem_0", null, new("/Game/Pioneer/UI/Localization/ST_Emotes.ST_Emotes", "ID_EMOTES_SQUAT", null), "/Game/Pioneer/Items/Emotes/Squat/T_UI_Icon_Emote_Squat.T_UI_Icon_Emote_Squat", null),
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/ItemBundles/AdvancedItemPackage/DA_UIMetaData_PurchasableOffer_ItemBundle_AdvancedItemPackage", "DA_UIMetaData_PurchasableOffer_ItemBundle_AdvancedItemPackage", UiMetaDataSchemaError, null, "UIPurchasableOfferMetaDataItem_0", null, new("/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLE_ITEMBUNDLE_ADVANCED", null), "/Game/Pioneer/UI/Assets/Images/Battlepass/Crates/Misc_CrateGold.Misc_CrateGold", 5),
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/ItemBundles/AngledGripIIIRecipePackage/DA_UIMetaData_PurchasableOffer_ItemBundle_AngledGripIIIRecipePackage", "DA_UIMetaData_PurchasableOffer_ItemBundle_AngledGripIIIRecipePackage", UiMetaDataSchemaError, null, "UIPurchasableOfferMetaDataItem_0", null, new("/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLEOFFER_ITEMBUNDLE_ANGLEDGRIPIIIRECIPECRATE", null), "/Game/Pioneer/UI/Assets/Images/Battlepass/Crates/Misc_RecipeCrate.Misc_RecipeCrate", 5),
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/ItemBundles/ArpeggioRecipePackage/DA_UIMetaData_PurchasableOffer_ItemBundle_ArpeggioRecipePackage_01", "DA_UIMetaData_PurchasableOffer_ItemBundle_ArpeggioRecipePackage_01", UiMetaDataSchemaError, null, "UIPurchasableOfferMetaDataItem_0", null, new("/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLEOFFER_ITEMBUNDLE_ARPEGGIORECIPEPACKAGE", null), "/Game/Pioneer/UI/Assets/Images/Battlepass/Crates/T_UI_Bundle_Generic.T_UI_Bundle_Generic", 5),
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/ItemBundles/BasicMaterialPackage/DA_UIMetaData_PurchasableOffer_ItemBundle_BasicMaterialPackage", "DA_UIMetaData_PurchasableOffer_ItemBundle_BasicMaterialPackage", UiMetaDataSchemaError, null, "UIPurchasableOfferMetaDataItem_0", null, new("/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLE_ITEMBUNDLE_BASICMATERIAL", null), "/Game/Pioneer/UI/Assets/Images/Battlepass/Crates/T_UI_Bundle_Generic.T_UI_Bundle_Generic", 5),
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/ItemBundles/BenchInstallationPackage/DA_UIMetaData_PurchasableOffer_ItemBundle_BenchInstallationPackage_01", "DA_UIMetaData_PurchasableOffer_ItemBundle_BenchInstallationPackage_01", UiMetaDataSchemaError, null, "UIPurchasableOfferMetaDataItem_0", null, new("/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLEOFFER_ITEMBUNDLE_BENCHINSTALLATION", null), "/Game/Pioneer/UI/Assets/Images/Battlepass/Crates/Misc_CratePink.Misc_CratePink", 5),
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/ItemBundles/CompensatorIIIRecipePackage/DA_UIMetaData_PurchasableOffer_ItemBundle_CompensatorIIIRecipePackage", "DA_UIMetaData_PurchasableOffer_ItemBundle_CompensatorIIIRecipePackage", UiMetaDataSchemaError, null, "UIPurchasableOfferMetaDataItem_0", null, new("/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLEOFFER_ITEMBUNDLE_COMPESATORIIIRECIPEPACK", null), "/Game/Pioneer/UI/Assets/Images/Battlepass/Crates/Misc_RecipeCrate.Misc_RecipeCrate", 5),
    ];
}
