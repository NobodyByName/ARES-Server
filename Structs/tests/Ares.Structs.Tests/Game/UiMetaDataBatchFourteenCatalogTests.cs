using Ares.Structs.Game.World;

namespace Ares.Structs.Tests.Game;

public sealed class UiMetaDataBatchFourteenCatalogTests
{
    [Fact]
    public void CatalogCountsAndNullUndecodedExportsMatchExtractedBatch()
    {
        Assert.Equal(9, UiMetaDataBatchFourteenCatalog.PersistenceAssets.Length);
        Assert.Equal(8, UiMetaDataBatchFourteenCatalog.PurchasableOffers.Length);
        Assert.Equal(8, UiMetaDataBatchFourteenCatalog.OfferMetaDataItems.Length);
        Assert.Equal(8, UiMetaDataBatchFourteenCatalog.UndecodedExports.Length);

        Assert.All(UiMetaDataBatchFourteenCatalog.UndecodedExports, static item =>
        {
            Assert.StartsWith("DA_UIMetadata_", item.ExportName);
            Assert.Null(item.DecodedPayload);
        });
        Assert.All(UiMetaDataBatchFourteenCatalog.PurchasableOffers, static item =>
        {
            Assert.Null(item.PersistenceDataAsset);
            Assert.Equal(2, item.DevelopmentAvailability);
        });
        Assert.All(UiMetaDataBatchFourteenCatalog.OfferMetaDataItems, static item =>
        {
            Assert.Null(item.OuterPayload);
            Assert.Null(item.PersistenceDataAsset);
            Assert.Null(item.OfferTitleSource);
            Assert.Equal(1, item.OfferType);
        });
    }

    [Fact]
    public void VerbatimIdsLocalizationAndAbsentOfferImageMatchExtractedValues()
    {
        Assert.Equal(
            UiMetaDataBatchFourteenCatalog.PersistenceAssets.Length,
            UiMetaDataBatchFourteenCatalog.PersistenceAssets.Select(static item => item.AssetId).Distinct().Count());

        UiMetaDataBatchFourteenPersistenceDefinition ryderDefault = Assert.Single(
            UiMetaDataBatchFourteenCatalog.PersistenceAssets,
            static item => item.AssetName == "DA_Persistence_PurchasableOffer_Skin_RyderDefault");
        Assert.Equal("Online.PurchasableOffer.Skin.RyderDefault", ryderDefault.IdentifierTag);
        Assert.Equal(530507596, ryderDefault.AssetId);

        UiMetaDataBatchFourteenPersistenceDefinition surgeonHead = Assert.Single(
            UiMetaDataBatchFourteenCatalog.PersistenceAssets,
            static item => item.AssetName == "DA_Persistence_PurchasableOffer_Skin_SurgeonHeadToggle");
        Assert.Equal("Online.PurchasableOffer.Skin.SurgeonHeadToggle", surgeonHead.IdentifierTag);
        Assert.Equal(1552393008, surgeonHead.AssetId);

        UiMetaDataBatchFourteenOfferMetaDataItemDefinition ryderDefaultMeta = Assert.Single(
            UiMetaDataBatchFourteenCatalog.OfferMetaDataItems,
            static item => item.OuterExportName == "DA_UIMetadata_PurchasableOffer_Skin_RyderDefault");
        Assert.Equal("ID_PURCHASABLE_SKIN_LEMANS", ryderDefaultMeta.OfferTitleKey);
        Assert.NotNull(ryderDefaultMeta.OfferImagePath);

        UiMetaDataBatchFourteenOfferMetaDataItemDefinition surgeonBloodMeta = Assert.Single(
            UiMetaDataBatchFourteenCatalog.OfferMetaDataItems,
            static item => item.OuterExportName == "DA_UIMetadata_PurchasableOffer_Skin_SurgeonBloodToggle");
        Assert.Equal("ID_PLAYERSKIN_NURSE", surgeonBloodMeta.OfferTitleKey);
        Assert.Null(surgeonBloodMeta.OfferImagePath);
    }
}
