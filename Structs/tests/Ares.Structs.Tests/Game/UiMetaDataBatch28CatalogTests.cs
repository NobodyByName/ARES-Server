using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

public sealed class UiMetaDataBatch28CatalogTests
{
    [Fact]
    public void CatalogCounts_MatchExtractedBatch()
    {
        Assert.Equal(25, UiMetaDataBatch28Catalog.PackageCount);
        Assert.Equal(34, UiMetaDataBatch28Catalog.ExportCount);
        Assert.Equal(25, UiMetaDataBatch28Catalog.CompleteExportCount);
        Assert.Equal(9, UiMetaDataBatch28Catalog.UndecodedExportCount);
        Assert.Equal(8, UiMetaDataBatch28Catalog.PersistenceEntries.Count);
        Assert.Equal(8, UiMetaDataBatch28Catalog.OfferEntries.Count);
        Assert.Equal(9, UiMetaDataBatch28Catalog.UiOfferEntries.Count);
        Assert.Equal(9, UiMetaDataBatch28Catalog.UndecodedExports.Count);
    }

    [Fact]
    public void PersistenceEntries_HaveUniqueNamesAndExactSampleValues()
    {
        Assert.Equal(
            UiMetaDataBatch28Catalog.PersistenceEntries.Count,
            UiMetaDataBatch28Catalog.PersistenceEntries.Select(e => e.AssetName).Distinct(StringComparer.Ordinal).Count());

        UiMetaDataBatch28PersistenceEntry farmer = Assert.Single(
            UiMetaDataBatch28Catalog.PersistenceEntries,
            e => e.AssetName == "DA_Persistence_PurchasableOffer_StoreBundle_FarmerSet");
        Assert.Equal("Online.PurchasableOffer.StoreBundle.FarmetSet", farmer.IdentifierTagName);
        Assert.Equal(126583637, farmer.AssetId);

        UiMetaDataBatch28PersistenceEntry fiero = Assert.Single(
            UiMetaDataBatch28Catalog.PersistenceEntries,
            e => e.AssetName == "DA_Persistence_PurchasableOffer_StoreBundle_FieroSet");
        Assert.Equal("Online.PurchasableOffer.StoreBundle.FieroSet", fiero.IdentifierTagName);
        Assert.Equal(-3879906, fiero.AssetId);
    }

    [Fact]
    public void OfferEntries_PreserveNullImportsAndDevelopmentAvailability()
    {
        foreach (UiMetaDataBatch28OfferEntry entry in UiMetaDataBatch28Catalog.OfferEntries)
        {
            Assert.Null(entry.PersistenceDataAsset);
            Assert.Equal(2, entry.DevelopmentAvailability);
        }
    }

    [Fact]
    public void UiOfferEntries_PreserveExportNamesOfferTypeAndNullUnresolvedFields()
    {
        foreach (UiMetaDataBatch28UiOfferEntry entry in UiMetaDataBatch28Catalog.UiOfferEntries)
        {
            Assert.Null(entry.PersistenceDataAsset);
            Assert.Equal("UIPurchasableOfferMetaDataItem_0", entry.ExportName);
            Assert.NotNull(entry.OfferTitle);
            Assert.Null(entry.OfferTitle.Source);
            Assert.Equal("StringTableEntry", entry.OfferTitle.History);
            Assert.Equal("/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", entry.OfferTitle.Namespace);
            Assert.NotNull(entry.OfferImagePath);
            Assert.NotNull(entry.OfferImageThumbnailPath);
            Assert.Equal(6, entry.OfferType);
        }

        UiMetaDataBatch28UiOfferEntry driftcoat = Assert.Single(
            UiMetaDataBatch28Catalog.UiOfferEntries,
            e => e.AssetName == "DA_UIMetadata_PurchasableOffer_StoreBundle_DriftcoatRecolor");
        Assert.Equal("ID_PURCHASABLEOFFER_STOREBUNDLE_GILDEDDRIFCOATSET", driftcoat.OfferTitle!.Key);
        Assert.Equal("ID_PURCHASABLEOFFER_STOREBUNDLE_GILDEDDRIFCOATSET_DESCRIPTION", driftcoat.OfferDescription!.Key);

        UiMetaDataBatch28UiOfferEntry dweller = Assert.Single(
            UiMetaDataBatch28Catalog.UiOfferEntries,
            e => e.AssetName == "DA_UIMetadata_PurchasableOffer_StoreBundle_Dweller");
        Assert.Equal("/Game/Pioneer/UI/Assets/Store_2/Bundles_Outfit/16_9/T_UI_StoreTile_Dweller_16_9.T_UI_StoreTile_Dweller_16_9", dweller.OfferImage16x9Path);

        UiMetaDataBatch28UiOfferEntry emoteSet = Assert.Single(
            UiMetaDataBatch28Catalog.UiOfferEntries,
            e => e.AssetName == "DA_UIMetadata_PurchasableOffer_StoreBundle_EmoteSet");
        Assert.Null(emoteSet.OfferDescription);
        Assert.Null(emoteSet.OfferImage1x1Path);
        Assert.Null(emoteSet.OfferImage16x9Path);
    }

    [Fact]
    public void UndecodedExports_PreserveNullProperties()
    {
        foreach (UiMetaDataBatch28UndecodedExportEntry entry in UiMetaDataBatch28Catalog.UndecodedExports)
        {
            Assert.Equal(14, entry.SerialSize);
            Assert.Equal("error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", entry.SchemaStatus);
            Assert.Null(entry.Properties);
        }
    }
}
