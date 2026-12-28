using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

public sealed class UiMetaDataBatchSixCatalogTests
{
    [Fact]
    public void CountsMatchExtractedBatch()
    {
        Assert.Equal(8, UiMetaDataBatchSixCatalog.PurchasableOfferPersistences.Length);
        Assert.Equal(9, UiMetaDataBatchSixCatalog.PurchasableOffers.Length);
        Assert.Equal(8, UiMetaDataBatchSixCatalog.PurchasableOfferMetaDataItems.Length);
    }

    [Fact]
    public void OuterErrorsAndUnresolvedReferencesRemainNull()
    {
        foreach (UiMetaDataBatch6PurchasableOfferItem item in UiMetaDataBatchSixCatalog.PurchasableOffers)
        {
            Assert.Null(item.PersistenceDataAssetPath);
            Assert.Equal(2, item.DevelopmentAvailability);
        }

        foreach (UiMetaDataBatch6PurchasableOfferMetaDataItem item in UiMetaDataBatchSixCatalog.PurchasableOfferMetaDataItems)
        {
            Assert.Equal(UiMetaDataBatchSixCatalog.UiMetaDataSchemaError, item.OuterSchemaStatus);
            Assert.Null(item.OuterProperties);
            Assert.Null(item.PersistenceDataAssetPath);
            Assert.NotNull(item.OfferTitle);
            Assert.Null(item.OfferTitle.Source);
            Assert.NotNull(item.OfferImagePath);
            Assert.Equal(5, item.OfferType);
        }
    }

    [Fact]
    public void KeyVerbatimAssetNamesAndTagsArePreserved()
    {
        UiMetaDataBatch6PurchasableOfferPersistenceItem consumables = Assert.Single(UiMetaDataBatchSixCatalog.PurchasableOfferPersistences, static x => x.AssetName == "DA_Persistence_PurchasableOffer_ItemBundle_ConsumablesPackage_01");
        Assert.Equal("Online.PurchasableOffer.ItemBundle.ConsumablesPackage", consumables.IdentifierTag);
        Assert.Equal(-1250536540, consumables.AssetId);

        UiMetaDataBatch6PurchasableOfferPersistenceItem heavyFuze = Assert.Single(UiMetaDataBatchSixCatalog.PurchasableOfferPersistences, static x => x.AssetName == "DA_Persistence_PurchasableOffer_ItemBundle_HeavyFuzeRecipePackage_01");
        Assert.Equal("Online.PurchasableOffer.ItemBundle.HeavyFuzeRecipePackage", heavyFuze.IdentifierTag);
        Assert.Equal(380729495, heavyFuze.AssetId);

        UiMetaDataBatch6PurchasableOfferPersistenceItem heavyWeapon = Assert.Single(UiMetaDataBatchSixCatalog.PurchasableOfferPersistences, static x => x.AssetName == "DA_Persistence_PurchasableOffer_ItemBundle_HeavyWeaponPackage_01");
        Assert.Equal("Online.PurchasableOffer.ItemBundle.HeavyWeaponPackage", heavyWeapon.IdentifierTag);
        Assert.Equal(134313493, heavyWeapon.AssetId);

        UiMetaDataBatch6PurchasableOfferPersistenceItem lightWeapon = Assert.Single(UiMetaDataBatchSixCatalog.PurchasableOfferPersistences, static x => x.AssetName == "DA_Persistence_PurchasableOffer_ItemBundle_LightWeaponPackage_01");
        Assert.Equal("Online.PurchasableOffer.ItemBundle.LightWeaponPackage", lightWeapon.IdentifierTag);
        Assert.Equal(1476589738, lightWeapon.AssetId);

        UiMetaDataBatch6PurchasableOfferMetaDataItem compensatorMeta = Assert.Single(UiMetaDataBatchSixCatalog.PurchasableOfferMetaDataItems, static x => x.AssetName == "DA_UIMetaData_PurchasableOffer_ItemBundle_CompensatorIIRecipePackage");
        Assert.Equal("ID_PURCHASABLEOFFER_ITEMBUNDLE_COMPENSATORIIRECIPE", compensatorMeta.OfferTitle?.Key);
        Assert.Equal(5, compensatorMeta.OfferType);
    }
}
