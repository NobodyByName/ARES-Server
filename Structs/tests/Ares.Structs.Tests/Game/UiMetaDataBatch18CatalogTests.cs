using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

public sealed class UiMetaDataBatch18CatalogTests
{
    [Fact]
    public void CatalogCounts_MatchExtractedBatch()
    {
        Assert.Equal(25, UiMetaDataBatch18Catalog.PackageCount);
        Assert.Equal(33, UiMetaDataBatch18Catalog.ExportCount);
        Assert.Equal(25, UiMetaDataBatch18Catalog.CompleteExportCount);
        Assert.Equal(8, UiMetaDataBatch18Catalog.UndecodedExportCount);
        Assert.Equal(9, UiMetaDataBatch18Catalog.PersistenceEntries.Count);
        Assert.Equal(8, UiMetaDataBatch18Catalog.OfferEntries.Count);
        Assert.Equal(8, UiMetaDataBatch18Catalog.UiOfferEntries.Count);
        Assert.Equal(8, UiMetaDataBatch18Catalog.UndecodedExports.Count);
    }

    [Fact]
    public void PersistenceEntries_HaveUniqueNamesAndExactSampleValues()
    {
        Assert.Equal(
            UiMetaDataBatch18Catalog.PersistenceEntries.Count,
            UiMetaDataBatch18Catalog.PersistenceEntries.Select(e => e.AssetName).Distinct(StringComparer.Ordinal).Count());

        UiMetaDataBatch18PersistenceEntry pilot2 = Assert.Single(
            UiMetaDataBatch18Catalog.PersistenceEntries,
            e => e.AssetName == "DA_Persistence_PurchasableOffer_Skin_CasualPilotOutfit_02");
        Assert.Equal("Online.PurchasableOffer.Skin.CasualPilot.CasualPilot2", pilot2.IdentifierTagName);
        Assert.Equal(536806095, pilot2.AssetId);

        UiMetaDataBatch18PersistenceEntry drum = Assert.Single(
            UiMetaDataBatch18Catalog.PersistenceEntries,
            e => e.AssetName == "DA_Persistence_PurchasableOffer_Trinket_DrumTrinket");
        Assert.Equal("Online.PurchasableOffer.Trinkets.DrumTrinket", drum.IdentifierTagName);
        Assert.Equal(-271991037, drum.AssetId);
    }

    [Fact]
    public void OfferEntries_PreserveNullImportsAndDevelopmentAvailability()
    {
        foreach (UiMetaDataBatch18OfferEntry entry in UiMetaDataBatch18Catalog.OfferEntries)
        {
            Assert.Null(entry.PersistenceDataAsset);
            Assert.Equal(2, entry.DevelopmentAvailability);
        }
    }

    [Fact]
    public void UiOfferEntries_PreserveOfferTypeAndNullUnresolvedFields()
    {
        foreach (UiMetaDataBatch18UiOfferEntry entry in UiMetaDataBatch18Catalog.UiOfferEntries)
        {
            Assert.Null(entry.PersistenceDataAsset);
            Assert.NotNull(entry.OfferTitle);
            Assert.Null(entry.OfferTitle.Source);
            Assert.Equal("StringTableEntry", entry.OfferTitle.History);
            Assert.Equal("/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", entry.OfferTitle.Namespace);
            Assert.NotNull(entry.OfferImagePath);
            Assert.Equal(1, entry.OfferType);
        }

        UiMetaDataBatch18UiOfferEntry drum = Assert.Single(
            UiMetaDataBatch18Catalog.UiOfferEntries,
            e => e.AssetName == "DA_UIMetaData_PurchasableOffer_Trinket_DrumTrinket");
        Assert.Equal("ID_PURCHASABLEOFFER_TRINKET_URN", drum.OfferTitle?.Key);
    }

    [Fact]
    public void UndecodedExports_PreserveNullProperties()
    {
        foreach (UiMetaDataBatch18UndecodedExportEntry entry in UiMetaDataBatch18Catalog.UndecodedExports)
        {
            Assert.Equal(14, entry.SerialSize);
            Assert.Equal("error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", entry.SchemaStatus);
            Assert.Null(entry.Properties);
        }
    }
}
