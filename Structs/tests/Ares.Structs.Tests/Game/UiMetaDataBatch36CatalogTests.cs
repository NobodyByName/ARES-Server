using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

public sealed class UiMetaDataBatch36CatalogTests
{
    [Fact]
    public void CatalogCounts_MatchExtractedBatch()
    {
        Assert.Equal(25, UiMetaDataBatch36Catalog.PackageCount);
        Assert.Equal(33, UiMetaDataBatch36Catalog.ExportCount);
        Assert.Equal(25, UiMetaDataBatch36Catalog.CompleteExportCount);
        Assert.Equal(8, UiMetaDataBatch36Catalog.UndecodedExportCount);
        Assert.Equal(8, UiMetaDataBatch36Catalog.PersistenceEntries.Count);
        Assert.Equal(9, UiMetaDataBatch36Catalog.OfferEntries.Count);
        Assert.Equal(8, UiMetaDataBatch36Catalog.UiOfferEntries.Count);
        Assert.Equal(8, UiMetaDataBatch36Catalog.UndecodedExports.Count);
    }

    [Fact]
    public void PersistenceEntries_HaveUniqueNamesAndExactSampleValues()
    {
        Assert.Equal(
            UiMetaDataBatch36Catalog.PersistenceEntries.Count,
            UiMetaDataBatch36Catalog.PersistenceEntries.Select(e => e.AssetName).Distinct(StringComparer.Ordinal).Count());

        UiMetaDataBatch36PersistenceEntry staticSet = Assert.Single(
            UiMetaDataBatch36Catalog.PersistenceEntries,
            e => e.AssetName == "DA_Persistence_PurchasableOffer_StoreBundle_StaticSet");
        Assert.Equal("Online.PurchasableOffer.StoreBundle.StaticSet", staticSet.IdentifierTagName);
        Assert.Equal(-2019836631, staticSet.AssetId);

        UiMetaDataBatch36PersistenceEntry tickHunter = Assert.Single(
            UiMetaDataBatch36Catalog.PersistenceEntries,
            e => e.AssetName == "DA_Persistence_PurchasableOffer_StoreBundle_TickHunter");
        Assert.Equal("Online.PurchasableOffer.StoreBundle.TickHunter", tickHunter.IdentifierTagName);
        Assert.Equal(190103691, tickHunter.AssetId);
    }

    [Fact]
    public void OfferEntries_PreserveNullImportsAndDevelopmentAvailability()
    {
        foreach (UiMetaDataBatch36OfferEntry entry in UiMetaDataBatch36Catalog.OfferEntries)
        {
            Assert.Null(entry.PersistenceDataAsset);
            Assert.Equal(2, entry.DevelopmentAvailability);
        }
    }

    [Fact]
    public void UiOfferEntries_PreserveExportNamesOfferTypeAndNullUnresolvedFields()
    {
        foreach (UiMetaDataBatch36UiOfferEntry entry in UiMetaDataBatch36Catalog.UiOfferEntries)
        {
            Assert.Null(entry.PersistenceDataAsset);
            Assert.Equal("UIPurchasableOfferMetaDataItem_0", entry.ExportName);
            Assert.NotNull(entry.OfferTitle);
            Assert.Null(entry.OfferTitle.Source);
            Assert.Equal("StringTableEntry", entry.OfferTitle.History);
            Assert.NotNull(entry.OfferImagePath);
            Assert.NotNull(entry.OfferImageThumbnailPath);
            Assert.Null(entry.OfferImageComparisonPath);
            Assert.Equal(6, entry.OfferType);
        }

        UiMetaDataBatch36UiOfferEntry slugger = Assert.Single(
            UiMetaDataBatch36Catalog.UiOfferEntries,
            e => e.AssetName == "DA_UIMetadata_PurchasableOffer_StoreBundle_SluggerSet");
        Assert.Equal("ID_PURCHASABLEOFFER_BUNDLE_THESLUGGERSET", slugger.OfferTitle!.Key);
        Assert.Equal("/Game/Pioneer/UI/Assets/Store/Bundles_Scrappy/T_UI_Store_Scrappy_Bundle_Slugger_1x1.T_UI_Store_Scrappy_Bundle_Slugger_1x1", slugger.OfferImage1x1Path);
        Assert.Null(slugger.OfferImage9x16Path);

        UiMetaDataBatch36UiOfferEntry staticSet = Assert.Single(
            UiMetaDataBatch36Catalog.UiOfferEntries,
            e => e.AssetName == "DA_UIMetadata_PurchasableOffer_StoreBundle_StaticSet");
        Assert.Equal("ID_PURCHASABLE_BUNDLE_THESHOCKWARDENSET", staticSet.OfferTitle!.Key);
        Assert.Equal("/Game/Pioneer/UI/Assets/Store_2/Bundles_Outfit/T_UI_StoreTile_Static_9_16_.T_UI_StoreTile_Static_9_16_", staticSet.OfferImage9x16Path);
        Assert.Equal("/Game/Pioneer/UI/Assets/Store_2/Bundles_Outfit/16_9/T_UI_StoreTile_Static_16_9.T_UI_StoreTile_Static_16_9", staticSet.OfferImage16x9Path);

        UiMetaDataBatch36UiOfferEntry mustache = Assert.Single(
            UiMetaDataBatch36Catalog.UiOfferEntries,
            e => e.AssetName == "DA_UIMetadata_PurchasableOffer_StoreBundle_ThickMustache");
        Assert.Equal("/Game/Pioneer/UI/Localization/ST_Character_FaceStyles.ST_Character_FaceStyles", mustache.OfferTitle!.Namespace);
        Assert.Equal("ID_FACESTYLE_THICKMUSTACHE", mustache.OfferTitle.Key);
        Assert.Null(mustache.OfferDescription);
        Assert.Null(mustache.OfferImage1x1Path);
    }

    [Fact]
    public void UndecodedExports_PreserveNullProperties()
    {
        foreach (UiMetaDataBatch36UndecodedExportEntry entry in UiMetaDataBatch36Catalog.UndecodedExports)
        {
            Assert.Equal(14, entry.SerialSize);
            Assert.Equal("error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", entry.SchemaStatus);
            Assert.Null(entry.Properties);
        }
    }
}
