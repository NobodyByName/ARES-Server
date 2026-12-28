using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

public sealed class UiMetaDataBatch30CatalogTests
{
    [Fact]
    public void CatalogCounts_MatchExtractedBatch()
    {
        Assert.Equal(25, UiMetaDataBatch30Catalog.PackageCount);
        Assert.Equal(33, UiMetaDataBatch30Catalog.ExportCount);
        Assert.Equal(25, UiMetaDataBatch30Catalog.CompleteExportCount);
        Assert.Equal(8, UiMetaDataBatch30Catalog.UndecodedExportCount);
        Assert.Equal(8, UiMetaDataBatch30Catalog.PersistenceEntries.Count);
        Assert.Equal(9, UiMetaDataBatch30Catalog.OfferEntries.Count);
        Assert.Equal(8, UiMetaDataBatch30Catalog.UiOfferEntries.Count);
        Assert.Equal(8, UiMetaDataBatch30Catalog.UndecodedExports.Count);
    }

    [Fact]
    public void PersistenceEntries_HaveUniqueNamesAndExactSampleValues()
    {
        Assert.Equal(
            UiMetaDataBatch30Catalog.PersistenceEntries.Count,
            UiMetaDataBatch30Catalog.PersistenceEntries.Select(e => e.AssetName).Distinct(StringComparer.Ordinal).Count());

        UiMetaDataBatch30PersistenceEntry junkyard = Assert.Single(
            UiMetaDataBatch30Catalog.PersistenceEntries,
            e => e.AssetName == "DA_Persistence_PurchasableOffer_StoreBundle_JunkyardAstronautSet");
        Assert.Equal("Online.PurchasableOffer.StoreBundle.JunkyardAstronautSet", junkyard.IdentifierTagName);
        Assert.Equal(1369040788, junkyard.AssetId);

        UiMetaDataBatch30PersistenceEntry macrameRebundle = Assert.Single(
            UiMetaDataBatch30Catalog.PersistenceEntries,
            e => e.AssetName == "DA_Persistence_PurchasableOffer_StoreBundle_MacrameSetRebundle");
        Assert.Equal("Online.PurchasableOffer.StoreBundle.MacrameSetRebundle", macrameRebundle.IdentifierTagName);
        Assert.Equal(-499296564, macrameRebundle.AssetId);
    }

    [Fact]
    public void OfferEntries_PreserveNullImportsAndDevelopmentAvailability()
    {
        foreach (UiMetaDataBatch30OfferEntry entry in UiMetaDataBatch30Catalog.OfferEntries)
        {
            Assert.Null(entry.PersistenceDataAsset);
            Assert.Equal(2, entry.DevelopmentAvailability);
        }
    }

    [Fact]
    public void UiOfferEntries_PreserveExportNamesOfferTypeAndNullUnresolvedFields()
    {
        foreach (UiMetaDataBatch30UiOfferEntry entry in UiMetaDataBatch30Catalog.UiOfferEntries)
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

        UiMetaDataBatch30UiOfferEntry leviathanRefresh = Assert.Single(
            UiMetaDataBatch30Catalog.UiOfferEntries,
            e => e.AssetName == "DA_UIMetadata_PurchasableOffer_StoreBundle_LeviathanRefreshSet");
        Assert.Equal("ID_PURCHASABLEOFFER_STOREBUNDLE_LEVIATHANSET", leviathanRefresh.OfferTitle!.Key);
        Assert.Equal("/Game/Pioneer/UI/Assets/Store_2/Bundles_Outfit/16_9/T_UI_StoreTile_LeviathanRecolor_16_9.T_UI_StoreTile_LeviathanRecolor_16_9", leviathanRefresh.OfferImage16x9Path);

        UiMetaDataBatch30UiOfferEntry lobBangs = Assert.Single(
            UiMetaDataBatch30Catalog.UiOfferEntries,
            e => e.AssetName == "DA_UIMetadata_PurchasableOffer_StoreBundle_LobBangs");
        Assert.Equal("/Game/Pioneer/UI/Localization/ST_Customization_Hair.ST_Customization_Hair", lobBangs.OfferTitle!.Namespace);
        Assert.Equal("ID_CUSTOMIZATION_HAIR_LONGBANGS", lobBangs.OfferTitle.Key);
        Assert.Null(lobBangs.OfferDescription);

        UiMetaDataBatch30UiOfferEntry lowBun = Assert.Single(
            UiMetaDataBatch30Catalog.UiOfferEntries,
            e => e.AssetName == "DA_UIMetadata_PurchasableOffer_StoreBundle_LowBunHair");
        Assert.Equal("/Game/Pioneer/UI/Localization/ST_Customization_Hair.ST_Customization_Hair", lowBun.OfferTitle!.Namespace);
        Assert.Equal("ID_CUSTOMIZATION_HAIR_LOWBUN", lowBun.OfferTitle.Key);
        Assert.Null(lowBun.OfferDescription);

        UiMetaDataBatch30UiOfferEntry macrame = Assert.Single(
            UiMetaDataBatch30Catalog.UiOfferEntries,
            e => e.AssetName == "DA_UIMetadata_PurchasableOffer_StoreBundle_MacrameSet");
        Assert.Equal("/Game/Pioneer/UI/Assets/Store/Bundles/T_UI_Store_Bundle_Macrame_1x1.T_UI_Store_Bundle_Macrame_1x1", macrame.OfferImage1x1Path);
        Assert.Null(macrame.OfferImage9x16Path);
    }

    [Fact]
    public void UndecodedExports_PreserveNullProperties()
    {
        foreach (UiMetaDataBatch30UndecodedExportEntry entry in UiMetaDataBatch30Catalog.UndecodedExports)
        {
            Assert.Equal(14, entry.SerialSize);
            Assert.Equal("error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", entry.SchemaStatus);
            Assert.Null(entry.Properties);
        }
    }
}
