using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

public sealed class UiMetaDataBatchSevenCatalogTests
{
    [Fact]
    public void CountsMatchExtractedBatch()
    {
        Assert.Equal(8, UiMetaDataBatchSevenCatalog.PurchasableOfferPersistences.Length);
        Assert.Equal(8, UiMetaDataBatchSevenCatalog.PurchasableOffers.Length);
        Assert.Equal(9, UiMetaDataBatchSevenCatalog.PurchasableOfferMetaDataItems.Length);
    }

    [Fact]
    public void OuterErrorsAndUnresolvedReferencesRemainNull()
    {
        Assert.All(UiMetaDataBatchSevenCatalog.PurchasableOffers, item =>
        {
            Assert.Null(item.PersistenceDataAssetPath);
            Assert.Equal(2, item.DevelopmentAvailability);
        });

        Assert.All(UiMetaDataBatchSevenCatalog.PurchasableOfferMetaDataItems, item =>
        {
            Assert.Equal(UiMetaDataBatchSevenCatalog.UiMetaDataSchemaError, item.OuterSchemaStatus);
            Assert.Null(item.OuterProperties);
            Assert.Null(item.PersistenceDataAssetPath);
            Assert.NotNull(item.OfferTitle);
            Assert.Null(item.OfferTitle.Source);
            Assert.NotNull(item.OfferImagePath);
            Assert.Equal(5, item.OfferType);
        });
    }

    [Fact]
    public void KeyVerbatimAssetNamesAndTagsArePreserved()
    {
        UiMetaDataBatch7PurchasableOfferPersistenceItem medical = Assert.Single(UiMetaDataBatchSevenCatalog.PurchasableOfferPersistences, static x => x.AssetName == "DA_Persistence_PurchasableOffer_ItemBundle_MedicalCrafterPackage_01");
        Assert.Equal("Online.PurchasableOffer.ItemBundle.MedicalCrafterPackage", medical.IdentifierTag);
        Assert.Equal(1046708803, medical.AssetId);

        UiMetaDataBatch7PurchasableOfferPersistenceItem refiner = Assert.Single(UiMetaDataBatchSevenCatalog.PurchasableOfferPersistences, static x => x.AssetName == "DA_Persistence_PurchasableOffer_ItemBundle_RefinerPackage_01");
        Assert.Equal("Online.PurchasableOffer.ItemBundle.RefinerPackage", refiner.IdentifierTag);
        Assert.Equal(1481511338, refiner.AssetId);

        UiMetaDataBatch7PurchasableOfferPersistenceItem shotgun = Assert.Single(UiMetaDataBatchSevenCatalog.PurchasableOfferPersistences, static x => x.AssetName == "DA_Persistence_PurchasableOffer_ItemBundle_ShotgunWeaponPackage_01");
        Assert.Equal("Online.PurchasableOffer.ItemBundle.ShotgunWeaponPackage", shotgun.IdentifierTag);
        Assert.Equal(1481231932, shotgun.AssetId);

        UiMetaDataBatch7PurchasableOfferMetaDataItem lightWeaponMeta = Assert.Single(UiMetaDataBatchSevenCatalog.PurchasableOfferMetaDataItems, static x => x.AssetName == "DA_UIMetaData_PurchasableOffer_ItemBundle_LightWeaponPackage_01");
        Assert.Equal("ID_PURCHASABLEOFFER_ITEMBUNDLE_LIGHTWEAPONCRATE", lightWeaponMeta.OfferTitle?.Key);
        Assert.Equal(5, lightWeaponMeta.OfferType);

        UiMetaDataBatch7PurchasableOfferMetaDataItem topsideMeta = Assert.Single(UiMetaDataBatchSevenCatalog.PurchasableOfferMetaDataItems, static x => x.AssetName == "DA_UIMetaData_PurchasableOffer_ItemBundle_TopsideMaterialPackage");
        Assert.Equal("ID_PURCHASABLE_ITEMBUNDLE_TOPSIDE", topsideMeta.OfferTitle?.Key);
        Assert.Equal(5, topsideMeta.OfferType);
    }
}
