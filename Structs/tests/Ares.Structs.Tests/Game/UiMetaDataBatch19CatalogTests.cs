using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

public sealed class UiMetaDataBatch19CatalogTests
{
    [Fact]
    public void CatalogCounts_MatchExtractedBatch()
    {
        Assert.Equal(25, UiMetaDataBatch19Catalog.PackageCount);
        Assert.Equal(34, UiMetaDataBatch19Catalog.ExportCount);
        Assert.Equal(25, UiMetaDataBatch19Catalog.CompleteExportCount);
        Assert.Equal(9, UiMetaDataBatch19Catalog.UndecodedExportCount);
        Assert.Equal(7, UiMetaDataBatch19Catalog.PersistenceEntries.Count);
        Assert.Equal(9, UiMetaDataBatch19Catalog.OfferEntries.Count);
        Assert.Equal(9, UiMetaDataBatch19Catalog.UiOfferEntries.Count);
        Assert.Equal(9, UiMetaDataBatch19Catalog.UndecodedExports.Count);
    }

    [Fact]
    public void PersistenceEntries_HaveUniqueNamesAndExactSampleValues()
    {
        Assert.Equal(
            UiMetaDataBatch19Catalog.PersistenceEntries.Count,
            UiMetaDataBatch19Catalog.PersistenceEntries.Select(e => e.AssetName).Distinct(StringComparer.Ordinal).Count());

        UiMetaDataBatch19PersistenceEntry greenhorn3 = Assert.Single(
            UiMetaDataBatch19Catalog.PersistenceEntries,
            e => e.AssetName == "DA_Persistence_PurchasableOffer_Skin_Greenhorn_03");
        Assert.Equal("Online.PurchasableOffer.Skin.Greenhorn.Greenhorn3", greenhorn3.IdentifierTagName);
        Assert.Equal(70038412, greenhorn3.AssetId);

        UiMetaDataBatch19PersistenceEntry gsuit = Assert.Single(
            UiMetaDataBatch19Catalog.PersistenceEntries,
            e => e.AssetName == "DA_Persistence_PurchasableOffer_Skin_GSuitOutfit_01");
        Assert.Equal("Online.PurchasableOffer.Skin.GSuit", gsuit.IdentifierTagName);
        Assert.Equal(-153143058, gsuit.AssetId);
    }

    [Fact]
    public void OfferEntries_PreserveNullImportsAndDevelopmentAvailability()
    {
        foreach (UiMetaDataBatch19OfferEntry entry in UiMetaDataBatch19Catalog.OfferEntries)
        {
            Assert.Null(entry.PersistenceDataAsset);
            Assert.Equal(2, entry.DevelopmentAvailability);
        }
    }

    [Fact]
    public void UiOfferEntries_PreserveOfferTypeAndNullUnresolvedFields()
    {
        foreach (UiMetaDataBatch19UiOfferEntry entry in UiMetaDataBatch19Catalog.UiOfferEntries)
        {
            Assert.Null(entry.PersistenceDataAsset);
            Assert.NotNull(entry.OfferTitle);
            Assert.Null(entry.OfferTitle.Source);
            Assert.Equal("StringTableEntry", entry.OfferTitle.History);
            Assert.Equal("/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", entry.OfferTitle.Namespace);
            Assert.NotNull(entry.OfferImagePath);
            Assert.Equal(1, entry.OfferType);
        }

        UiMetaDataBatch19UiOfferEntry backpack = Assert.Single(
            UiMetaDataBatch19Catalog.UiOfferEntries,
            e => e.AssetName == "DA_UIMetaData_PurchasableOffer_Skin_HardcaseBackpack");
        Assert.Equal("ID_PURCHASABLE_SKIN_HARDCASEBACKPACK", backpack.OfferTitle?.Key);
    }

    [Fact]
    public void UndecodedExports_PreserveNullProperties()
    {
        foreach (UiMetaDataBatch19UndecodedExportEntry entry in UiMetaDataBatch19Catalog.UndecodedExports)
        {
            Assert.Equal(14, entry.SerialSize);
            Assert.Equal("error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", entry.SchemaStatus);
            Assert.Null(entry.Properties);
        }
    }
}
