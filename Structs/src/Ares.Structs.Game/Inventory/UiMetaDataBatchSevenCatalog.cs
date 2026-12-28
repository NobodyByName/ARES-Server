using System.Collections.Immutable;

namespace Ares.Structs.Game.Inventory;

/// <summary>Localized string reference extracted verbatim from UI metadata batch 7.</summary>
public sealed record UiMetaDataBatch7LocalizedString(string? Namespace, string? Key, string? Source);

/// <summary>Persistence record for a purchasable offer extracted from batch 7.</summary>
public sealed record UiMetaDataBatch7PurchasableOfferPersistenceItem(string PackagePath, string AssetName, string? IdentifierTag, int? AssetId);

/// <summary>Purchasable offer data asset extracted from batch 7 (unresolved import refs left null).</summary>
public sealed record UiMetaDataBatch7PurchasableOfferItem(string PackagePath, string AssetName, string? PersistenceDataAssetPath, int? DevelopmentAvailability);

/// <summary>Purchasable offer UI metadata package and inner item extracted from batch 7.</summary>
public sealed record UiMetaDataBatch7PurchasableOfferMetaDataItem(string PackagePath, string AssetName, string OuterSchemaStatus, string? OuterProperties, string ExportName, string? PersistenceDataAssetPath, UiMetaDataBatch7LocalizedString? OfferTitle, string? OfferImagePath, int? OfferType);

/// <summary>
/// Verbatim catalog of the 25 packages (34 exports: 25 complete, 9 undecoded outer UIMetaDataAsset errors left null)
/// extracted from <c>/Game/Pioneer/UI/MetaData/</c> in <c>next-batch-ui-metadata-7.json</c>.
/// </summary>
public static class UiMetaDataBatchSevenCatalog
{
    /// <summary>Exact schema error emitted for undecoded outer <c>/Script/EmbarkUI.UIMetaDataAsset</c> exports.</summary>
    public const string UiMetaDataSchemaError = "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset";

    /// <summary>All 8 <c>DA_Persistence_PurchasableOffer_*</c> packages in batch 7.</summary>
    public static ImmutableArray<UiMetaDataBatch7PurchasableOfferPersistenceItem> PurchasableOfferPersistences { get; } = [
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/ItemBundles/MedicalCrafterPackage/DA_Persistence_PurchasableOffer_ItemBundle_MedicalCrafterPackage_01", "DA_Persistence_PurchasableOffer_ItemBundle_MedicalCrafterPackage_01", "Online.PurchasableOffer.ItemBundle.MedicalCrafterPackage", 1046708803),
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/ItemBundles/MediumShield/DA_Persistence_PurchasableOffer_ItemBundle_MediumShield", "DA_Persistence_PurchasableOffer_ItemBundle_MediumShield", "Online.PurchasableOffer.ItemBundle.MediumShield", 832712949),
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/ItemBundles/MuzzleBrakeIIIRecipePackage/DA_Persistence_PurchasableOffer_ItemBundle_MuzzleBrakeIIIRecipePackage", "DA_Persistence_PurchasableOffer_ItemBundle_MuzzleBrakeIIIRecipePackage", "Online.PurchasableOffer.ItemBundle.MuzzleBrakeIIIRecipePackage", -1501140585),
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/ItemBundles/OffensiveItemPackage/DA_Persistence_PurchasableOffer_ItemBundle_OffensiveItemPackage", "DA_Persistence_PurchasableOffer_ItemBundle_OffensiveItemPackage", "Online.PurchasableOffer.ItemBundle.OffensiveItemPackage", 636983884),
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/ItemBundles/RefinerPackage/DA_Persistence_PurchasableOffer_ItemBundle_RefinerPackage_01", "DA_Persistence_PurchasableOffer_ItemBundle_RefinerPackage_01", "Online.PurchasableOffer.ItemBundle.RefinerPackage", 1481511338),
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/ItemBundles/ShotgunWeaponPackage/DA_Persistence_PurchasableOffer_ItemBundle_ShotgunWeaponPackage_01", "DA_Persistence_PurchasableOffer_ItemBundle_ShotgunWeaponPackage_01", "Online.PurchasableOffer.ItemBundle.ShotgunWeaponPackage", 1481231932),
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/ItemBundles/StableStockIIRecipePackage/DA_Persistence_PurchasableOffer_ItemBundle_StableStockIIRecipePackage", "DA_Persistence_PurchasableOffer_ItemBundle_StableStockIIRecipePackage", "Online.PurchasableOffer.ItemBundle.StableStockIIRecipePackage", 2044618902),
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/ItemBundles/TopsideMaterialPackage/DA_Persistence_PurchasableOffer_ItemBundle_TopsideMaterialPackage", "DA_Persistence_PurchasableOffer_ItemBundle_TopsideMaterialPackage", "Online.PurchasableOffer.ItemBundle.TopsideMaterialPackage", 1798557397),
    ];

    /// <summary>All 8 <c>DA_PurchasableOffer_*</c> packages in batch 7.</summary>
    public static ImmutableArray<UiMetaDataBatch7PurchasableOfferItem> PurchasableOffers { get; } = [
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/ItemBundles/MedicalCrafterPackage/DA_PurchasableOffer_ItemBundle_MedicalCrafterPackage_01", "DA_PurchasableOffer_ItemBundle_MedicalCrafterPackage_01", null, 2),
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/ItemBundles/MediumShield/DA_PurchasableOffer_ItemBundle_MediumShield", "DA_PurchasableOffer_ItemBundle_MediumShield", null, 2),
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/ItemBundles/MuzzleBrakeIIIRecipePackage/DA_PurchasableOffer_ItemBundle_MuzzleBrakeIIIRecipePackage", "DA_PurchasableOffer_ItemBundle_MuzzleBrakeIIIRecipePackage", null, 2),
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/ItemBundles/OffensiveItemPackage/DA_PurchasableOffer_ItemBundle_OffensiveItemPackage", "DA_PurchasableOffer_ItemBundle_OffensiveItemPackage", null, 2),
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/ItemBundles/RefinerPackage/DA_PurchasableOffer_ItemBundle_RefinerPackage_01", "DA_PurchasableOffer_ItemBundle_RefinerPackage_01", null, 2),
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/ItemBundles/ShotgunWeaponPackage/DA_PurchasableOffer_ItemBundle_ShotgunWeaponPackage_01", "DA_PurchasableOffer_ItemBundle_ShotgunWeaponPackage_01", null, 2),
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/ItemBundles/StableStockIIRecipePackage/DA_PurchasableOffer_ItemBundle_StableStockIIRecipePackage", "DA_PurchasableOffer_ItemBundle_StableStockIIRecipePackage", null, 2),
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/ItemBundles/TopsideMaterialPackage/DA_PurchasableOffer_ItemBundle_TopsideMaterialPackage", "DA_PurchasableOffer_ItemBundle_TopsideMaterialPackage", null, 2),
    ];

    /// <summary>All 9 <c>DA_UIMetaData_PurchasableOffer_*</c> packages in batch 7.</summary>
    public static ImmutableArray<UiMetaDataBatch7PurchasableOfferMetaDataItem> PurchasableOfferMetaDataItems { get; } = [
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/ItemBundles/LightWeaponPackage/DA_UIMetaData_PurchasableOffer_ItemBundle_LightWeaponPackage_01", "DA_UIMetaData_PurchasableOffer_ItemBundle_LightWeaponPackage_01", UiMetaDataSchemaError, null, "UIPurchasableOfferMetaDataItem_0", null, new("/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLEOFFER_ITEMBUNDLE_LIGHTWEAPONCRATE", null), "/Game/Pioneer/UI/Assets/Images/Battlepass/Crates/Misc_WeaponCrate.Misc_WeaponCrate", 5),
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/ItemBundles/MedicalCrafterPackage/DA_UIMetaData_PurchasableOffer_ItemBundle_MedicalCrafterPackage_01", "DA_UIMetaData_PurchasableOffer_ItemBundle_MedicalCrafterPackage_01", UiMetaDataSchemaError, null, "UIPurchasableOfferMetaDataItem_0", null, new("/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLEOFFER_ITEMBUNDLE_MEDICALCRAFTERPACKAGE", null), "/Game/Pioneer/UI/Assets/Images/Battlepass/Crates/T_UI_Bundle_Generic.T_UI_Bundle_Generic", 5),
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/ItemBundles/MediumShield/DA_UIMetaData_PurchasableOffer_ItemBundle_MediumShield", "DA_UIMetaData_PurchasableOffer_ItemBundle_MediumShield", UiMetaDataSchemaError, null, "UIPurchasableOfferMetaDataItem_0", null, new("/Game/Pioneer/UI/Localization/ST_ItemNames_Armors.ST_ItemNames_Armors", "ID_ITEMNAMES_ARMORS_MEDIUM_SHIELD", null), "/Game/Pioneer/UI/Assets/Images/Battlepass/Crates/Misc_MediumShield.Misc_MediumShield", 5),
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/ItemBundles/MuzzleBrakeIIIRecipePackage/DA_UIMetaData_PurchasableOffer_ItemBundle_MuzzleBrakeIIIRecipePackage", "DA_UIMetaData_PurchasableOffer_ItemBundle_MuzzleBrakeIIIRecipePackage", UiMetaDataSchemaError, null, "UIPurchasableOfferMetaDataItem_0", null, new("/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLEOFFER_ITEMBUNDLE_MUZZLEBRAKEIIIRECIPEPACK", null), "/Game/Pioneer/UI/Assets/Images/Battlepass/Crates/Misc_RecipeCrate.Misc_RecipeCrate", 5),
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/ItemBundles/OffensiveItemPackage/DA_UIMetaData_PurchasableOffer_ItemBundle_OffensiveItemPackage", "DA_UIMetaData_PurchasableOffer_ItemBundle_OffensiveItemPackage", UiMetaDataSchemaError, null, "UIPurchasableOfferMetaDataItem_0", null, new("/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLE_ITEMBUNDLE_OFFENSIVE", null), "/Game/Pioneer/UI/Assets/Images/Battlepass/Crates/Misc_CrateBlue.Misc_CrateBlue", 5),
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/ItemBundles/RefinerPackage/DA_UIMetaData_PurchasableOffer_ItemBundle_RefinerPackage_01", "DA_UIMetaData_PurchasableOffer_ItemBundle_RefinerPackage_01", UiMetaDataSchemaError, null, "UIPurchasableOfferMetaDataItem_0", null, new("/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLEOFFER_ITEMBUNDLE_REFINER", null), "/Game/Pioneer/UI/Assets/Images/Battlepass/Crates/Misc_CratePink.Misc_CratePink", 5),
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/ItemBundles/ShotgunWeaponPackage/DA_UIMetaData_PurchasableOffer_ItemBundle_ShotgunWeaponPackage_01", "DA_UIMetaData_PurchasableOffer_ItemBundle_ShotgunWeaponPackage_01", UiMetaDataSchemaError, null, "UIPurchasableOfferMetaDataItem_0", null, new("/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLEOFFER_ITEMBUNDLE_SHOTGUNWEAPONCRATE", null), "/Game/Pioneer/UI/Assets/Images/Battlepass/Crates/Misc_WeaponCrate.Misc_WeaponCrate", 5),
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/ItemBundles/StableStockIIRecipePackage/DA_UIMetaData_PurchasableOffer_ItemBundle_StableStockIIRecipePackage", "DA_UIMetaData_PurchasableOffer_ItemBundle_StableStockIIRecipePackage", UiMetaDataSchemaError, null, "UIPurchasableOfferMetaDataItem_0", null, new("/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLEOFFER_ITEMBUNDLE_STABLESTOCKIIRECIPECRATE", null), "/Game/Pioneer/UI/Assets/Images/Battlepass/Crates/Misc_RecipeCrate.Misc_RecipeCrate", 5),
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/ItemBundles/TopsideMaterialPackage/DA_UIMetaData_PurchasableOffer_ItemBundle_TopsideMaterialPackage", "DA_UIMetaData_PurchasableOffer_ItemBundle_TopsideMaterialPackage", UiMetaDataSchemaError, null, "UIPurchasableOfferMetaDataItem_0", null, new("/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLE_ITEMBUNDLE_TOPSIDE", null), "/Game/Pioneer/UI/Assets/Images/Battlepass/Crates/T_UI_Bundle_Generic.T_UI_Bundle_Generic", 5),
    ];
}
