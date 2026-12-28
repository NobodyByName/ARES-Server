using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

public sealed class UiMetaDataBatch34CatalogTests
{
    [Fact]
    public void CatalogCounts_MatchExtractedBatch()
    {
        Assert.Equal(25, UiMetaDataBatch34Catalog.PackageCount);
        Assert.Equal(34, UiMetaDataBatch34Catalog.ExportCount);
        Assert.Equal(25, UiMetaDataBatch34Catalog.CompleteExportCount);
        Assert.Equal(9, UiMetaDataBatch34Catalog.UndecodedExportCount);
        Assert.Equal(8, UiMetaDataBatch34Catalog.PersistenceEntries.Count);
        Assert.Equal(8, UiMetaDataBatch34Catalog.OfferEntries.Count);
        Assert.Equal(9, UiMetaDataBatch34Catalog.UiOfferEntries.Count);
        Assert.Equal(9, UiMetaDataBatch34Catalog.UndecodedExports.Count);
    }

    [Fact]
    public void PersistenceEntries_HaveUniqueNamesAndExactSampleValues()
    {
        Assert.Equal(
            UiMetaDataBatch34Catalog.PersistenceEntries.Count,
            UiMetaDataBatch34Catalog.PersistenceEntries.Select(e => e.AssetName).Distinct(StringComparer.Ordinal).Count());

        UiMetaDataBatch34PersistenceEntry riotHammer = Assert.Single(
            UiMetaDataBatch34Catalog.PersistenceEntries,
            e => e.AssetName == "DA_Persistence_PurchasableOffer_StoreBundle_RiotSledgeHammerSet");
        Assert.Equal("Online.PurchasableOffer.StoreBundle.RiotSledgeHammerSet", riotHammer.IdentifierTagName);
        Assert.Equal(-633203200, riotHammer.AssetId);

        UiMetaDataBatch34PersistenceEntry riposta = Assert.Single(
            UiMetaDataBatch34Catalog.PersistenceEntries,
            e => e.AssetName == "DA_Persistence_PurchasableOffer_StoreBundle_Riposta");
        Assert.Equal("Online.PurchasableOffer.StoreBundle.Riposta", riposta.IdentifierTagName);
        Assert.Equal(1919414921, riposta.AssetId);
    }

    [Fact]
    public void OfferEntries_PreserveNullImportsAndDevelopmentAvailability()
    {
        foreach (UiMetaDataBatch34OfferEntry entry in UiMetaDataBatch34Catalog.OfferEntries)
        {
            Assert.Null(entry.PersistenceDataAsset);
            Assert.Equal(2, entry.DevelopmentAvailability);
        }
    }

    [Fact]
    public void UiOfferEntries_PreserveExportNamesOfferTypeAndNullUnresolvedFields()
    {
        foreach (UiMetaDataBatch34UiOfferEntry entry in UiMetaDataBatch34Catalog.UiOfferEntries)
        {
            Assert.Null(entry.PersistenceDataAsset);
            Assert.Equal("UIPurchasableOfferMetaDataItem_0", entry.ExportName);
            Assert.NotNull(entry.OfferTitle);
            Assert.Null(entry.OfferTitle.Source);
            Assert.Equal("StringTableEntry", entry.OfferTitle.History);
            Assert.NotNull(entry.OfferDescription);
            Assert.Null(entry.OfferDescription.Source);
            Assert.Equal("StringTableEntry", entry.OfferDescription.History);
            Assert.NotNull(entry.OfferImagePath);
            Assert.NotNull(entry.OfferImageThumbnailPath);
            Assert.Null(entry.OfferImageComparisonPath);
            Assert.Equal(6, entry.OfferType);
        }

        UiMetaDataBatch34UiOfferEntry reaver = Assert.Single(
            UiMetaDataBatch34Catalog.UiOfferEntries,
            e => e.AssetName == "DA_UIMetadata_PurchasableOffer_StoreBundle_ReaverSet");
        Assert.Equal("ID_PURCHASABLE_BUNDLE_THEREAVERSET", reaver.OfferTitle!.Key);
        Assert.Equal("ID_PURCHASABLE_BUNDLE_THEREAVERSET_DESC", reaver.OfferDescription!.Key);
        Assert.Equal("/Game/Pioneer/UI/Assets/Store_2/Bundles_DLC/T_UI_StoreTile_Reaver_1x1_DLC.T_UI_StoreTile_Reaver_1x1_DLC", reaver.OfferImage1x1Path);
        Assert.Equal("/Game/Pioneer/UI/Assets/Store_2/Bundles_DLC/T_UI_StoreTile_Reaver_9_16_DLC.T_UI_StoreTile_Reaver_9_16_DLC", reaver.OfferImage9x16Path);
        Assert.Equal("/Game/Pioneer/UI/Assets/Store_2/Bundles_DLC/T_UI_StoreTile_Reaver_16_9_DLC.T_UI_StoreTile_Reaver_16_9_DLC", reaver.OfferImage16x9Path);

        UiMetaDataBatch34UiOfferEntry riposta = Assert.Single(
            UiMetaDataBatch34Catalog.UiOfferEntries,
            e => e.AssetName == "DA_UIMetadata_PurchasableOffer_StoreBundle_Riposta");
        Assert.Equal("ID_PURCHASABLEOFFER_STOREBUNDLE_RIPOSTA", riposta.OfferTitle!.Key);
        Assert.Equal("/Game/Pioneer/UI/Assets/Store/Bundles/T_UI_Store_Bundle_Riposta_1x1.T_UI_Store_Bundle_Riposta_1x1", riposta.OfferImage1x1Path);
        Assert.Null(riposta.OfferImage9x16Path);
        Assert.Null(riposta.OfferImage16x9Path);

        UiMetaDataBatch34UiOfferEntry roamer = Assert.Single(
            UiMetaDataBatch34Catalog.UiOfferEntries,
            e => e.AssetName == "DA_UIMetadata_PurchasableOffer_StoreBundle_RoamerSet");
        Assert.Equal("ID_PURCHASABLE_BUNDLE_THELOOMERSET", roamer.OfferTitle!.Key);
        Assert.Equal("ID_PURCHASABLE_BUNDLE_THELOOMERSET_DESC", roamer.OfferDescription!.Key);
        Assert.Null(roamer.OfferImage1x1Path);
        Assert.Equal("/Game/Pioneer/UI/Assets/Store_2/Bundles_Outfit/16_9/T_UI_StoreTile_Roamer_16_9.T_UI_StoreTile_Roamer_16_9", roamer.OfferImage16x9Path);
    }

    [Fact]
    public void UndecodedExports_PreserveNullProperties()
    {
        foreach (UiMetaDataBatch34UndecodedExportEntry entry in UiMetaDataBatch34Catalog.UndecodedExports)
        {
            Assert.Equal(14, entry.SerialSize);
            Assert.Equal("error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", entry.SchemaStatus);
            Assert.Null(entry.Properties);
        }
    }
}
