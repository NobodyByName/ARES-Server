using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

public sealed class UiMetaDataBatchFifteenCatalogTests
{
    [Fact]
    public void CountsMatchExtractedBatch()
    {
        Assert.Equal(8, UiMetaDataBatchFifteenCatalog.PurchasableOfferPersistences.Length);
        Assert.Equal(9, UiMetaDataBatchFifteenCatalog.PurchasableOffers.Length);
        Assert.Equal(8, UiMetaDataBatchFifteenCatalog.PurchasableOfferMetaDataItems.Length);
    }

    [Fact]
    public void OuterErrorsAndUnresolvedReferencesRemainNull()
    {
        Assert.All(UiMetaDataBatchFifteenCatalog.PurchasableOffers, item =>
        {
            Assert.Null(item.PersistenceDataAssetPath);
            Assert.Equal(2, item.DevelopmentAvailability);
        });

        Assert.All(UiMetaDataBatchFifteenCatalog.PurchasableOfferMetaDataItems, item =>
        {
            Assert.Equal(UiMetaDataBatchFifteenCatalog.UiMetaDataSchemaError, item.OuterSchemaStatus);
            Assert.Null(item.OuterProperties);
            Assert.Null(item.PersistenceDataAssetPath);
            Assert.StartsWith("DA_UIMetadata_", item.AssetName, StringComparison.Ordinal);
            Assert.NotNull(item.OfferTitle);
            Assert.Null(item.OfferTitle.Source);
            Assert.Equal(1, item.OfferType);
        });
    }

    [Fact]
    public void KeyVerbatimAssetNamesAndNullImagesArePreserved()
    {
        UiMetaDataBatch15PurchasableOfferMetaDataItem surgeonHead = Assert.Single(UiMetaDataBatchFifteenCatalog.PurchasableOfferMetaDataItems, static x => x.AssetName == "DA_UIMetadata_PurchasableOffer_Skin_SurgeonHeadToggle");
        Assert.Equal("ID_PLAYERSKIN_NURSE", surgeonHead.OfferTitle?.Key);

        UiMetaDataBatch15PurchasableOfferMetaDataItem surgeonSleeve = Assert.Single(UiMetaDataBatchFifteenCatalog.PurchasableOfferMetaDataItems, static x => x.AssetName == "DA_UIMetadata_PurchasableOffer_Skin_SurgeonSleeveToggle");
        Assert.Equal("ID_PLAYERSKIN_NURSE", surgeonSleeve.OfferTitle?.Key);
        Assert.Null(surgeonSleeve.OfferImagePath);

        UiMetaDataBatch15PurchasableOfferMetaDataItem surgeonRooster = Assert.Single(UiMetaDataBatchFifteenCatalog.PurchasableOfferMetaDataItems, static x => x.AssetName == "DA_UIMetadata_PurchasableOffer_Skin_SurgeonRooster");
        Assert.Equal("ID_CUSTOMIZATION_SCRAPPY_NURSESHAT", surgeonRooster.OfferTitle?.Key);

        UiMetaDataBatch15PurchasableOfferMetaDataItem voyagerBlue = Assert.Single(UiMetaDataBatchFifteenCatalog.PurchasableOfferMetaDataItems, static x => x.AssetName == "DA_UIMetadata_PurchasableOffer_Skin_VoyagerBlue");
        Assert.Equal("ID_PURCHASABLEOFFER_SKIN_WELDER", voyagerBlue.OfferTitle?.Key);

        UiMetaDataBatch15PurchasableOfferMetaDataItem voyagerDetail = Assert.Single(UiMetaDataBatchFifteenCatalog.PurchasableOfferMetaDataItems, static x => x.AssetName == "DA_UIMetadata_PurchasableOffer_Skin_VoyagerDetailToggle");
        Assert.Equal("ID_PURCHASABLEOFFER_SKIN_WELDER", voyagerDetail.OfferTitle?.Key);

        UiMetaDataBatch15PurchasableOfferPersistenceItem surgeonRed = Assert.Single(UiMetaDataBatchFifteenCatalog.PurchasableOfferPersistences, static x => x.AssetName == "DA_Persistence_PurchasableOffer_Skin_SurgeonRed");
        Assert.Equal(2054919724, surgeonRed.AssetId);

        UiMetaDataBatch15PurchasableOfferPersistenceItem voyagerGreen = Assert.Single(UiMetaDataBatchFifteenCatalog.PurchasableOfferPersistences, static x => x.AssetName == "DA_Persistence_PurchasableOffer_Skin_VoyagerGreen");
        Assert.Equal(635389262, voyagerGreen.AssetId);
    }
}
