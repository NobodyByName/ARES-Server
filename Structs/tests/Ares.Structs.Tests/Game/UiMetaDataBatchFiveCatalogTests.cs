using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

public sealed class UiMetaDataBatchFiveCatalogTests
{
    [Fact]
    public void CountsMatchExtractedBatch()
    {
        Assert.Equal(9, UiMetaDataBatchFiveCatalog.PurchasableOfferPersistences.Length);
        Assert.Equal(8, UiMetaDataBatchFiveCatalog.PurchasableOffers.Length);
        Assert.Equal(8, UiMetaDataBatchFiveCatalog.PurchasableOfferMetaDataItems.Length);
    }

    [Fact]
    public void OuterErrorsAndUnresolvedReferencesRemainNull()
    {
        Assert.All(UiMetaDataBatchFiveCatalog.PurchasableOffers, item =>
        {
            Assert.Null(item.PersistenceDataAssetPath);
            Assert.Equal(2, item.DevelopmentAvailability);
        });

        Assert.All(UiMetaDataBatchFiveCatalog.PurchasableOfferMetaDataItems, item =>
        {
            Assert.Equal(UiMetaDataBatchFiveCatalog.UiMetaDataSchemaError, item.OuterSchemaStatus);
            Assert.Null(item.OuterProperties);
            Assert.Null(item.PersistenceDataAssetPath);
            Assert.NotNull(item.OfferTitle);
            Assert.Null(item.OfferTitle.Source);
            Assert.NotNull(item.OfferImagePath);
        });
    }

    [Fact]
    public void KeyVerbatimAssetNamesTagsAndOfferTypesArePreserved()
    {
        UiMetaDataBatch5PurchasableOfferPersistenceItem arpeggio = Assert.Single(UiMetaDataBatchFiveCatalog.PurchasableOfferPersistences, static x => x.AssetName == "DA_Persistence_PurchasableOffer_ItemBundle_ArpeggioRecipePackage_01");
        Assert.Equal("Online.PurchasableOffer.ItemBundle.ArpeggioRecipePackage", arpeggio.IdentifierTag);
        Assert.Equal(535664238, arpeggio.AssetId);

        UiMetaDataBatch5PurchasableOfferPersistenceItem bench = Assert.Single(UiMetaDataBatchFiveCatalog.PurchasableOfferPersistences, static x => x.AssetName == "DA_Persistence_PurchasableOffer_ItemBundle_BenchInstallationPackage_01");
        Assert.Equal("Online.PurchasableOffer.ItemBundle.BenchInstallationPackage", bench.IdentifierTag);
        Assert.Equal(-1158982509, bench.AssetId);

        UiMetaDataBatch5PurchasableOfferMetaDataItem compensatorMeta = Assert.Single(UiMetaDataBatchFiveCatalog.PurchasableOfferMetaDataItems, static x => x.AssetName == "DA_UIMetaData_PurchasableOffer_ItemBundle_CompensatorIIIRecipePackage");
        Assert.Equal("ID_PURCHASABLEOFFER_ITEMBUNDLE_COMPESATORIIIRECIPEPACK", compensatorMeta.OfferTitle?.Key);
        Assert.Equal(5, compensatorMeta.OfferType);

        UiMetaDataBatch5PurchasableOfferMetaDataItem scoutMeta = Assert.Single(UiMetaDataBatchFiveCatalog.PurchasableOfferMetaDataItems, static x => x.AssetName == "DA_UIMetadata_PurchasableOffer_Misc_EmoteScoutAhead2");
        Assert.Null(scoutMeta.OfferType);
        Assert.Equal("ID_EMOTES_SCOUTAHEAD00", scoutMeta.OfferTitle?.Key);

        UiMetaDataBatch5PurchasableOfferMetaDataItem squatMeta = Assert.Single(UiMetaDataBatchFiveCatalog.PurchasableOfferMetaDataItems, static x => x.AssetName == "DA_UIMetadata_PurchasableOffer_Emote_EmoteSquatting");
        Assert.Null(squatMeta.OfferType);
        Assert.Equal("ID_EMOTES_SQUAT", squatMeta.OfferTitle?.Key);

        UiMetaDataBatch5PurchasableOfferPersistenceItem trailing = Assert.Single(UiMetaDataBatchFiveCatalog.PurchasableOfferPersistences, static x => x.AssetName == "DA_Persistence_PurchasableOffer_ItemBundle_CompensatorIIRecipePackage");
        Assert.Equal("Online.PurchasableOffer.ItemBundle.CompensatorIIRecipePackage", trailing.IdentifierTag);
        Assert.Equal(962221709, trailing.AssetId);
    }
}
