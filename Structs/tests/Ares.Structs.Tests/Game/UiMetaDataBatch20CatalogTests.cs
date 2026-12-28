using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

public sealed class UiMetaDataBatch20CatalogTests
{
    [Fact]
    public void CatalogCounts_MatchExtractedBatch()
    {
        Assert.Equal(25, UiMetaDataBatch20Catalog.PackageCount);
        Assert.Equal(32, UiMetaDataBatch20Catalog.ExportCount);
        Assert.Equal(25, UiMetaDataBatch20Catalog.CompleteExportCount);
        Assert.Equal(7, UiMetaDataBatch20Catalog.UndecodedExportCount);
        Assert.Equal(11, UiMetaDataBatch20Catalog.PersistenceEntries.Count);
        Assert.Equal(7, UiMetaDataBatch20Catalog.OfferEntries.Count);
        Assert.Equal(7, UiMetaDataBatch20Catalog.UiOfferEntries.Count);
        Assert.Equal(7, UiMetaDataBatch20Catalog.UndecodedExports.Count);
    }

    [Fact]
    public void PersistenceEntries_HaveUniqueNamesAndExactSampleValues()
    {
        Assert.Equal(
            UiMetaDataBatch20Catalog.PersistenceEntries.Count,
            UiMetaDataBatch20Catalog.PersistenceEntries.Select(e => e.AssetName).Distinct(StringComparer.Ordinal).Count());

        UiMetaDataBatch20PersistenceEntry hydroscav = Assert.Single(
            UiMetaDataBatch20Catalog.PersistenceEntries,
            e => e.AssetName == "DA_Persistence_PurchasableOffer_Skin_Hydroscav_01");
        Assert.Equal("Online.PurchasableOffer.Skin.Hydroscav", hydroscav.IdentifierTagName);
        Assert.Equal(-2144226839, hydroscav.AssetId);

        UiMetaDataBatch20PersistenceEntry lemans = Assert.Single(
            UiMetaDataBatch20Catalog.PersistenceEntries,
            e => e.AssetName == "DA_Persistence_PurchasableOffer_Skin_Lemans");
        Assert.Equal("Online.PurchasableOffer.Skin.Lemans", lemans.IdentifierTagName);
        Assert.Equal(1974637564, lemans.AssetId);

        UiMetaDataBatch20PersistenceEntry lemans4 = Assert.Single(
            UiMetaDataBatch20Catalog.PersistenceEntries,
            e => e.AssetName == "DA_Persistence_PurchasableOffer_Skin_Lemans_04");
        Assert.Equal("Online.PurchasableOffer.Skin.Lemans.Lemans4", lemans4.IdentifierTagName);
        Assert.Equal(-1537037763, lemans4.AssetId);
    }

    [Fact]
    public void OfferEntries_PreserveNullImportsAndDevelopmentAvailability()
    {
        foreach (UiMetaDataBatch20OfferEntry entry in UiMetaDataBatch20Catalog.OfferEntries)
        {
            Assert.Null(entry.PersistenceDataAsset);
            Assert.Equal(2, entry.DevelopmentAvailability);
        }
    }

    [Fact]
    public void UiOfferEntries_PreserveOfferTypeAndNullUnresolvedFields()
    {
        foreach (UiMetaDataBatch20UiOfferEntry entry in UiMetaDataBatch20Catalog.UiOfferEntries)
        {
            Assert.Null(entry.PersistenceDataAsset);
            Assert.NotNull(entry.OfferTitle);
            Assert.Null(entry.OfferTitle.Source);
            Assert.Equal("StringTableEntry", entry.OfferTitle.History);
            Assert.Equal("/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", entry.OfferTitle.Namespace);
            Assert.NotNull(entry.OfferImagePath);
            Assert.Equal(1, entry.OfferType);
        }

        UiMetaDataBatch20UiOfferEntry janitor6 = Assert.Single(
            UiMetaDataBatch20Catalog.UiOfferEntries,
            e => e.AssetName == "DA_UIMetaData_PurchasableOffer_Skin_JanitorOutfit_06");
        Assert.Equal("ID_PURCHASABLEOFFER_SKIN_JANITOR_6", janitor6.OfferTitle?.Key);
        Assert.Equal("/Game/Pioneer/UI/Assets/Images/Battlepass/Skins/Janitor_PatchWorkBlue.Janitor_PatchWorkBlue", janitor6.OfferImagePath);
    }

    [Fact]
    public void UndecodedExports_PreserveNullProperties()
    {
        foreach (UiMetaDataBatch20UndecodedExportEntry entry in UiMetaDataBatch20Catalog.UndecodedExports)
        {
            Assert.Equal(14, entry.SerialSize);
            Assert.Equal("error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", entry.SchemaStatus);
            Assert.Null(entry.Properties);
        }
    }
}
