using System.Collections.Immutable;

namespace Ares.Structs.Game.Inventory;

/// <summary>Localized string reference extracted verbatim from UI metadata batch 8.</summary>
public sealed record UiMetaDataBatch8LocalizedString(string? Namespace, string? Key, string? Source);

/// <summary>Persistence record for a purchasable offer extracted from batch 8.</summary>
public sealed record UiMetaDataBatch8PurchasableOfferPersistenceItem(string PackagePath, string AssetName, string? IdentifierTag, int? AssetId);

/// <summary>Purchasable offer data asset extracted from batch 8 (unresolved import refs left null).</summary>
public sealed record UiMetaDataBatch8PurchasableOfferItem(string PackagePath, string AssetName, string? PersistenceDataAssetPath, int? DevelopmentAvailability);

/// <summary>Purchasable offer UI metadata package and inner item extracted from batch 8.</summary>
public sealed record UiMetaDataBatch8PurchasableOfferMetaDataItem(string PackagePath, string AssetName, string OuterSchemaStatus, string? OuterProperties, string ExportName, string? PersistenceDataAssetPath, UiMetaDataBatch8LocalizedString? OfferTitle, string? OfferImagePath, int? OfferType);

/// <summary>
/// Verbatim catalog of the 25 packages (33 exports: 25 complete, 8 undecoded outer UIMetaDataAsset errors left null)
/// extracted from <c>/Game/Pioneer/UI/MetaData/</c> in <c>next-batch-ui-metadata-8.json</c>.
/// </summary>
public static class UiMetaDataBatchEightCatalog
{
    /// <summary>Exact schema error emitted for undecoded outer <c>/Script/EmbarkUI.UIMetaDataAsset</c> exports.</summary>
    public const string UiMetaDataSchemaError = "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset";

    /// <summary>All 9 <c>DA_Persistence_PurchasableOffer_*</c> packages in batch 8.</summary>
    public static ImmutableArray<UiMetaDataBatch8PurchasableOfferPersistenceItem> PurchasableOfferPersistences { get; } = [
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/ItemBundles/TorrenteRecipeCrate/DA_Persistence_PurchasableOffer_ItemBundle_TorrenteRecipePackage_01", "DA_Persistence_PurchasableOffer_ItemBundle_TorrenteRecipePackage_01", "Online.PurchasableOffer.ItemBundle.TorrenteRecipePackage", -1482798098),
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/ItemBundles/VerticalGripIIRecipePackage/DA_Persistence_PurchasableOffer_ItemBundle_VerticalGripIIRecipePackage", "DA_Persistence_PurchasableOffer_ItemBundle_VerticalGripIIRecipePackage", "Online.PurchasableOffer.ItemBundle.VerticalGripIIRecipePackage", -715626837),
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/ItemBundles/WeaponsModCraftingPackage/DA_Persistence_PurchasableOffer_ItemBundle_WeaponModCraftingPackage_01", "DA_Persistence_PurchasableOffer_ItemBundle_WeaponModCraftingPackage_01", "Online.PurchasableOffer.ItemBundle.WeaponsModCraftingPackage", 1878570851),
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/ItemBundles/WeaponsPackage/DA_Persistence_PurchasableOffer_ItemBundle_WeaponsPackage", "DA_Persistence_PurchasableOffer_ItemBundle_WeaponsPackage", "Online.PurchasableOffer.ItemBundle.WeaponsPackage", -168570584),
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/ItemPackage/ARCHunterPack/DA_Persistence_PurchasableOffer_ItemPackage_ARCHunterPack", "DA_Persistence_PurchasableOffer_ItemPackage_ARCHunterPack", "Online.PurchasableOffer.ItemPackage.ARCHunterPack", -421287873),
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/ItemPackage/ARCTamerBundle/DA_Persistence_PurchasableOffer_ItemPackage_ARCTamerBundle", "DA_Persistence_PurchasableOffer_ItemPackage_ARCTamerBundle", "Online.PurchasableOffer.ItemPackage.ARCTamerBundle", 418273443),
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/ItemPackage/GenericGameplayBundle/DA_Persistence_PurchasableOffer_ItemPackage_GenericGameplayBundle", "DA_Persistence_PurchasableOffer_ItemPackage_GenericGameplayBundle", "Online.PurchasableOffer.ItemPackage.GenericGameplayBundle", -412703381),
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/ItemPackage/GenericGameplayBundleHorizontal/DA_Persistence_PurchasableOffer_ItemPackage_GenericGameplayBundleHorizontal", "DA_Persistence_PurchasableOffer_ItemPackage_GenericGameplayBundleHorizontal", "Online.PurchasableOffer.ItemPackage.GenericGameplayBundleHorizontal", -267881136),
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/ItemPackage/GoalieBundle/DA_Persistence_PurchasableOffer_ItemPackage_GoalieBundle", "DA_Persistence_PurchasableOffer_ItemPackage_GoalieBundle", "Online.PurchasableOffer.ItemPackage.GoalieBundle", 1258548330),
    ];

    /// <summary>All 8 <c>DA_PurchasableOffer_*</c> packages in batch 8.</summary>
    public static ImmutableArray<UiMetaDataBatch8PurchasableOfferItem> PurchasableOffers { get; } = [
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/ItemBundles/TorrenteRecipeCrate/DA_PurchasableOffer_ItemBundle_TorrenteRecipePackage_01", "DA_PurchasableOffer_ItemBundle_TorrenteRecipePackage_01", null, 2),
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/ItemBundles/VerticalGripIIRecipePackage/DA_PurchasableOffer_ItemBundle_VerticalGripIIRecipePackage", "DA_PurchasableOffer_ItemBundle_VerticalGripIIRecipePackage", null, 2),
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/ItemBundles/WeaponsModCraftingPackage/DA_PurchasableOffer_ItemBundle_WeaponModCrafting_01", "DA_PurchasableOffer_ItemBundle_WeaponModCrafting_01", null, 2),
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/ItemBundles/WeaponsPackage/DA_PurchasableOffer_ItemBundle_WeaponsPackage", "DA_PurchasableOffer_ItemBundle_WeaponsPackage", null, 2),
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/ItemPackage/ARCHunterPack/DA_PurchasableOffer_ARCHunterPack", "DA_PurchasableOffer_ARCHunterPack", null, 2),
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/ItemPackage/ARCTamerBundle/DA_PurchasableOffer_ARCTamerBundle", "DA_PurchasableOffer_ARCTamerBundle", null, 2),
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/ItemPackage/GenericGameplayBundle/DA_PurchasableOffer_GenericGameplayBundle", "DA_PurchasableOffer_GenericGameplayBundle", null, 2),
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/ItemPackage/GenericGameplayBundleHorizontal/DA_PurchasableOffer_GenericGameplayBundleHorizontal", "DA_PurchasableOffer_GenericGameplayBundleHorizontal", null, 2),
    ];

    /// <summary>All 8 <c>DA_UIMeta[Dd]ata_PurchasableOffer_*</c> packages in batch 8.</summary>
    public static ImmutableArray<UiMetaDataBatch8PurchasableOfferMetaDataItem> PurchasableOfferMetaDataItems { get; } = [
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/ItemBundles/TorrenteRecipeCrate/DA_UIMetaData_PurchasableOffer_ItemBundle_TorrenteRecipePackage_01", "DA_UIMetaData_PurchasableOffer_ItemBundle_TorrenteRecipePackage_01", UiMetaDataSchemaError, null, "UIPurchasableOfferMetaDataItem_0", null, new("/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLEOFFER_ITEMBUNDLE_TORRENTERECIPECRATE", null), "/Game/Pioneer/UI/Assets/Images/Battlepass/Crates/T_UI_Bundle_Generic.T_UI_Bundle_Generic", 5),
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/ItemBundles/VerticalGripIIRecipePackage/DA_UIMetaData_PurchasableOffer_ItemBundle_VerticalGripIIRecipePackage", "DA_UIMetaData_PurchasableOffer_ItemBundle_VerticalGripIIRecipePackage", UiMetaDataSchemaError, null, "UIPurchasableOfferMetaDataItem_0", null, new("/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLEOFFER_ITEMBUNDLE_VERTICALGRIPIIRECIPE", null), "/Game/Pioneer/UI/Assets/Images/Battlepass/Crates/Misc_RecipeCrate.Misc_RecipeCrate", 5),
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/ItemBundles/WeaponsModCraftingPackage/DA_UIMetaData_PurchasableOffer_ItemBundle_WeaponModCrafting_01", "DA_UIMetaData_PurchasableOffer_ItemBundle_WeaponModCrafting_01", UiMetaDataSchemaError, null, "UIPurchasableOfferMetaDataItem_0", null, new("/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLEOFFER_ITEMBUNDLE_WEAPONMODCRAFTING", null), "/Game/Pioneer/UI/Assets/Images/Battlepass/Crates/Misc_CrateBlue.Misc_CrateBlue", 5),
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/ItemBundles/WeaponsPackage/DA_UIMetaData_PurchasableOffer_ItemBundle_WeaponsPackage", "DA_UIMetaData_PurchasableOffer_ItemBundle_WeaponsPackage", UiMetaDataSchemaError, null, "UIPurchasableOfferMetaDataItem_0", null, new("/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLEOFFER_WEAPONS_PACKAGE_NAME", null), "/Game/Pioneer/UI/Assets/Images/Battlepass/Crates/Misc_WeaponCrate.Misc_WeaponCrate", 5),
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/ItemPackage/ARCHunterPack/DA_UIMetadata_PurchasableOffer_ItemPackage_ARCHunterPack", "DA_UIMetadata_PurchasableOffer_ItemPackage_ARCHunterPack", UiMetaDataSchemaError, null, "UIPurchasableOfferMetaDataItem_0", null, new("/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLE_ITEMBUNDLE_ARCHUNTER", null), "/Game/Pioneer/UI/Assets/Images/Battlepass/Crates/T_UI_Deck_Crate_Generic_1x1.T_UI_Deck_Crate_Generic_1x1", 5),
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/ItemPackage/ARCTamerBundle/DA_UIMetadata_PurchasableOffer_ItemPackage_ARCTamerBundle", "DA_UIMetadata_PurchasableOffer_ItemPackage_ARCTamerBundle", UiMetaDataSchemaError, null, "UIPurchasableOfferMetaDataItem_0", null, new("/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLE_ITEMBUNDLE_ARCTAMERPACK", null), "/Game/Pioneer/UI/Assets/Images/Battlepass/Crates/T_UI_Deck_Crate_Generic_1x1.T_UI_Deck_Crate_Generic_1x1", 5),
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/ItemPackage/GenericGameplayBundle/DA_UIMetadata_PurchasableOffer_ItemPackage_GenericGameplayBundle", "DA_UIMetadata_PurchasableOffer_ItemPackage_GenericGameplayBundle", UiMetaDataSchemaError, null, "UIPurchasableOfferMetaDataItem_0", null, new("/Game/Pioneer/UI/Localization/ST_BattlePass.ST_BattlePass", "ID_BATTLEPASS_ITEM_PACK", null), "/Game/Pioneer/UI/Assets/Images/Battlepass/Crates/Misc_CrateCommon.Misc_CrateCommon", 5),
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/ItemPackage/GenericGameplayBundleHorizontal/DA_UIMetadata_PurchasableOffer_ItemPackage_GenericGameplayBundleHorizontal", "DA_UIMetadata_PurchasableOffer_ItemPackage_GenericGameplayBundleHorizontal", UiMetaDataSchemaError, null, "UIPurchasableOfferMetaDataItem_0", null, new("/Game/Pioneer/UI/Localization/ST_BattlePass.ST_BattlePass", "ID_BATTLEPASS_ITEM_PACK", null), "/Game/Pioneer/UI/Assets/Images/Battlepass/Crates/T_UI_Bundle_Generic_Horizontal.T_UI_Bundle_Generic_Horizontal", 5),
    ];
}
