using System.Collections.Immutable;

namespace Ares.Structs.Game.Inventory;

/// <summary>Localized string reference extracted verbatim from UI metadata batch 6.</summary>
public sealed record UiMetaDataBatch6LocalizedString(string? Namespace, string? Key, string? Source);

/// <summary>Persistence record for a purchasable offer extracted from batch 6.</summary>
public sealed record UiMetaDataBatch6PurchasableOfferPersistenceItem(string PackagePath, string AssetName, string? IdentifierTag, int? AssetId);

/// <summary>Purchasable offer data asset extracted from batch 6 (unresolved import refs left null).</summary>
public sealed record UiMetaDataBatch6PurchasableOfferItem(string PackagePath, string AssetName, string? PersistenceDataAssetPath, int? DevelopmentAvailability);

/// <summary>Purchasable offer UI metadata package and inner item extracted from batch 6.</summary>
public sealed record UiMetaDataBatch6PurchasableOfferMetaDataItem(string PackagePath, string AssetName, string OuterSchemaStatus, string? OuterProperties, string ExportName, string? PersistenceDataAssetPath, UiMetaDataBatch6LocalizedString? OfferTitle, string? OfferImagePath, int? OfferType);

/// <summary>
/// Verbatim catalog of the 25 packages (33 exports: 25 complete, 8 undecoded outer UIMetaDataAsset errors left null)
/// extracted from <c>/Game/Pioneer/UI/MetaData/</c> in <c>next-batch-ui-metadata-6.json</c>.
/// </summary>
public static class UiMetaDataBatchSixCatalog
{
    /// <summary>Exact schema error emitted for undecoded outer <c>/Script/EmbarkUI.UIMetaDataAsset</c> exports.</summary>
    public const string UiMetaDataSchemaError = "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset";

    /// <summary>All 8 <c>DA_Persistence_PurchasableOffer_*</c> packages in batch 6.</summary>
    public static ImmutableArray<UiMetaDataBatch6PurchasableOfferPersistenceItem> PurchasableOfferPersistences { get; } = [
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/ItemBundles/ConsumablesPackage/DA_Persistence_PurchasableOffer_ItemBundle_ConsumablesPackage_01", "DA_Persistence_PurchasableOffer_ItemBundle_ConsumablesPackage_01", "Online.PurchasableOffer.ItemBundle.ConsumablesPackage", -1250536540),
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/ItemBundles/DefensiveItemPackage/DA_Persistence_PurchasableOffer_ItemBundle_DefensiveItemPackage", "DA_Persistence_PurchasableOffer_ItemBundle_DefensiveItemPackage", "Online.PurchasableOffer.ItemBundle.DefensiveItemPackage", 1212601558),
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/ItemBundles/HealingItemPackage/DA_Persistence_PurchasableOffer_ItemBundle_HealingItemPackage", "DA_Persistence_PurchasableOffer_ItemBundle_HealingItemPackage", "Online.PurchasableOffer.ItemBundle.HealingItemPackage", 620992872),
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/ItemBundles/HeavyFuzeRecipePackage/DA_Persistence_PurchasableOffer_ItemBundle_HeavyFuzeRecipePackage_01", "DA_Persistence_PurchasableOffer_ItemBundle_HeavyFuzeRecipePackage_01", "Online.PurchasableOffer.ItemBundle.HeavyFuzeRecipePackage", 380729495),
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/ItemBundles/HeavyShield/DA_Persistence_PurchasableOffer_ItemBundle_HeavyShield", "DA_Persistence_PurchasableOffer_ItemBundle_HeavyShield", "Online.PurchasableOffer.ItemBundle.HeavyShield", 868231200),
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/ItemBundles/HeavyWeaponPackage/DA_Persistence_PurchasableOffer_ItemBundle_HeavyWeaponPackage_01", "DA_Persistence_PurchasableOffer_ItemBundle_HeavyWeaponPackage_01", "Online.PurchasableOffer.ItemBundle.HeavyWeaponPackage", 134313493),
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/ItemBundles/LargeMaterialsPackage/DA_Persistence_PurchasableOffer_ItemBundle_LargeMaterialsPackage", "DA_Persistence_PurchasableOffer_ItemBundle_LargeMaterialsPackage", "Online.PurchasableOffer.ItemBundle.LargeMaterialsPackage", -1725123406),
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/ItemBundles/LightWeaponPackage/DA_Persistence_PurchasableOffer_ItemBundle_LightWeaponPackage_01", "DA_Persistence_PurchasableOffer_ItemBundle_LightWeaponPackage_01", "Online.PurchasableOffer.ItemBundle.LightWeaponPackage", 1476589738),
    ];

    /// <summary>All 9 <c>DA_PurchasableOffer_*</c> packages in batch 6.</summary>
    public static ImmutableArray<UiMetaDataBatch6PurchasableOfferItem> PurchasableOffers { get; } = [
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/ItemBundles/CompensatorIIRecipePackage/DA_PurchasableOffer_ItemBundle_CompensatorIIRecipePackage", "DA_PurchasableOffer_ItemBundle_CompensatorIIRecipePackage", null, 2),
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/ItemBundles/ConsumablesPackage/DA_PurchasableOffer_ItemBundle_ConsumablesPackage_01", "DA_PurchasableOffer_ItemBundle_ConsumablesPackage_01", null, 2),
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/ItemBundles/DefensiveItemPackage/DA_PurchasableOffer_ItemBundle_DefensiveItemPackage", "DA_PurchasableOffer_ItemBundle_DefensiveItemPackage", null, 2),
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/ItemBundles/HealingItemPackage/DA_PurchasableOffer_ItemBundle_HealingItemPackage", "DA_PurchasableOffer_ItemBundle_HealingItemPackage", null, 2),
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/ItemBundles/HeavyFuzeRecipePackage/DA_PurchasableOffer_ItemBundle_HeavyFuzeRecipePackage_01", "DA_PurchasableOffer_ItemBundle_HeavyFuzeRecipePackage_01", null, 2),
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/ItemBundles/HeavyShield/DA_PurchasableOffer_ItemBundle_HeavyShield", "DA_PurchasableOffer_ItemBundle_HeavyShield", null, 2),
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/ItemBundles/HeavyWeaponPackage/DA_PurchasableOffer_ItemBundle_HeavyWeaponPackage_01", "DA_PurchasableOffer_ItemBundle_HeavyWeaponPackage_01", null, 2),
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/ItemBundles/LargeMaterialsPackage/DA_PurchasableOffer_ItemBundle_LargeMaterialsPackage", "DA_PurchasableOffer_ItemBundle_LargeMaterialsPackage", null, 2),
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/ItemBundles/LightWeaponPackage/DA_PurchasableOffer_ItemBundle_LightWeaponPackage_01", "DA_PurchasableOffer_ItemBundle_LightWeaponPackage_01", null, 2),
    ];

    /// <summary>All 8 <c>DA_UIMetaData_PurchasableOffer_*</c> packages in batch 6.</summary>
    public static ImmutableArray<UiMetaDataBatch6PurchasableOfferMetaDataItem> PurchasableOfferMetaDataItems { get; } = [
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/ItemBundles/CompensatorIIRecipePackage/DA_UIMetaData_PurchasableOffer_ItemBundle_CompensatorIIRecipePackage", "DA_UIMetaData_PurchasableOffer_ItemBundle_CompensatorIIRecipePackage", UiMetaDataSchemaError, null, "UIPurchasableOfferMetaDataItem_0", null, new UiMetaDataBatch6LocalizedString("/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLEOFFER_ITEMBUNDLE_COMPENSATORIIRECIPE", null), "/Game/Pioneer/UI/Assets/Images/Battlepass/Crates/Misc_RecipeCrate.Misc_RecipeCrate", 5),
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/ItemBundles/ConsumablesPackage/DA_UIMetaData_PurchasableOffer_ItemBundle_ConsumablesPackage_01", "DA_UIMetaData_PurchasableOffer_ItemBundle_ConsumablesPackage_01", UiMetaDataSchemaError, null, "UIPurchasableOfferMetaDataItem_0", null, new UiMetaDataBatch6LocalizedString("/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLEOFFER_ITEMBUNDLE_CONSUMABLES", null), "/Game/Pioneer/UI/Assets/Images/Battlepass/Crates/Misc_CrateBlue.Misc_CrateBlue", 5),
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/ItemBundles/DefensiveItemPackage/DA_UIMetaData_PurchasableOffer_ItemBundle_DefensiveItemPackage", "DA_UIMetaData_PurchasableOffer_ItemBundle_DefensiveItemPackage", UiMetaDataSchemaError, null, "UIPurchasableOfferMetaDataItem_0", null, new UiMetaDataBatch6LocalizedString("/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLE_ITEMBUNDLE_DEFENSIVE", null), "/Game/Pioneer/UI/Assets/Images/Battlepass/Crates/Misc_CrateBlue.Misc_CrateBlue", 5),
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/ItemBundles/HealingItemPackage/DA_UIMetaData_PurchasableOffer_ItemBundle_HealingItemPackage", "DA_UIMetaData_PurchasableOffer_ItemBundle_HealingItemPackage", UiMetaDataSchemaError, null, "UIPurchasableOfferMetaDataItem_0", null, new UiMetaDataBatch6LocalizedString("/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLE_ITEMBUNDLE_HEALING", null), "/Game/Pioneer/UI/Assets/Images/Battlepass/Crates/Misc_CrateBlue.Misc_CrateBlue", 5),
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/ItemBundles/HeavyFuzeRecipePackage/DA_UIMetaData_PurchasableOffer_ItemBundle_HeavyFuzeRecipePackage_01", "DA_UIMetaData_PurchasableOffer_ItemBundle_HeavyFuzeRecipePackage_01", UiMetaDataSchemaError, null, "UIPurchasableOfferMetaDataItem_0", null, new UiMetaDataBatch6LocalizedString("/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLEOFFER_ITEMBUNDLE_HEAVYFUZERECIPE", null), "/Game/Pioneer/UI/Assets/Images/Battlepass/Crates/Misc_RecipeCrate.Misc_RecipeCrate", 5),
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/ItemBundles/HeavyShield/DA_UIMetaData_PurchasableOffer_ItemBundle_HeavyShield", "DA_UIMetaData_PurchasableOffer_ItemBundle_HeavyShield", UiMetaDataSchemaError, null, "UIPurchasableOfferMetaDataItem_0", null, new UiMetaDataBatch6LocalizedString("/Game/Pioneer/UI/Localization/ST_ItemNames_Armors.ST_ItemNames_Armors", "ID_ITEMNAMES_ARMORS_HEAVY_SHIELD", null), "/Game/Pioneer/UI/Assets/Images/Battlepass/Crates/Misc_HeavyShield.Misc_HeavyShield", 5),
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/ItemBundles/HeavyWeaponPackage/DA_UIMetaData_PurchasableOffer_ItemBundle_HeavyWeaponPackage_01", "DA_UIMetaData_PurchasableOffer_ItemBundle_HeavyWeaponPackage_01", UiMetaDataSchemaError, null, "UIPurchasableOfferMetaDataItem_0", null, new UiMetaDataBatch6LocalizedString("/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLEOFFER_ITEMBUNDLE_HEAVYWEAPONCRATE", null), "/Game/Pioneer/UI/Assets/Images/Battlepass/Crates/Misc_WeaponCrate.Misc_WeaponCrate", 5),
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/ItemBundles/LargeMaterialsPackage/DA_UIMetaData_PurchasableOffer_ItemBundle_LargeMaterialsPackage", "DA_UIMetaData_PurchasableOffer_ItemBundle_LargeMaterialsPackage", UiMetaDataSchemaError, null, "UIPurchasableOfferMetaDataItem_0", null, new UiMetaDataBatch6LocalizedString("/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLEOFFER_ITEMBUNDLE_LARGEMATERIALSCRATE", null), "/Game/Pioneer/UI/Assets/Images/Battlepass/Crates/T_UI_Bundle_Generic.T_UI_Bundle_Generic", 5),
    ];
}
