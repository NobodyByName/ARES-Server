using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

public sealed class UiMetaDataBatch23CatalogTests
{
    [Fact]
    public void CatalogCounts_MatchExtractedBatch()
    {
        Assert.Equal(25, UiMetaDataBatch23Catalog.PackageCount);
        Assert.Equal(33, UiMetaDataBatch23Catalog.ExportCount);
        Assert.Equal(25, UiMetaDataBatch23Catalog.CompleteExportCount);
        Assert.Equal(8, UiMetaDataBatch23Catalog.UndecodedExportCount);
        Assert.Equal(9, UiMetaDataBatch23Catalog.PersistenceEntries.Count);
        Assert.Equal(8, UiMetaDataBatch23Catalog.OfferEntries.Count);
        Assert.Equal(8, UiMetaDataBatch23Catalog.UiOfferEntries.Count);
        Assert.Equal(8, UiMetaDataBatch23Catalog.UndecodedExports.Count);
    }

    [Fact]
    public void PersistenceEntries_HaveUniqueNamesAndExactSampleValues()
    {
        Assert.Equal(
            UiMetaDataBatch23Catalog.PersistenceEntries.Count,
            UiMetaDataBatch23Catalog.PersistenceEntries.Select(e => e.AssetName).Distinct(StringComparer.Ordinal).Count());

        UiMetaDataBatch23PersistenceEntry wayfarer = Assert.Single(
            UiMetaDataBatch23Catalog.PersistenceEntries,
            e => e.AssetName == "DA_Persistence_PurchasableOffer_Bundle_Wayfarer");
        Assert.Equal("Online.PurchasableOffer.Bundle.Wayfarer", wayfarer.IdentifierTagName);
        Assert.Equal(1465339041, wayfarer.AssetId);

        UiMetaDataBatch23PersistenceEntry diver = Assert.Single(
            UiMetaDataBatch23Catalog.PersistenceEntries,
            e => e.AssetName == "DA_Persistence_PurchasableOffer_Skin_DeepSeaDiver_Copper");
        Assert.Equal("Online.PurchasableOffer.Skin.DeepSeaDiver.DeepSeaDiver1", diver.IdentifierTagName);
        Assert.Equal(335647597, diver.AssetId);
    }

    [Fact]
    public void OfferEntries_PreserveNullImportsAndDevelopmentAvailability()
    {
        foreach (UiMetaDataBatch23OfferEntry entry in UiMetaDataBatch23Catalog.OfferEntries)
        {
            Assert.Null(entry.PersistenceDataAsset);
            Assert.Equal(2, entry.DevelopmentAvailability);
        }
    }

    [Fact]
    public void UiOfferEntries_PreserveBundleFieldsExportNamesAndNulls()
    {
        foreach (UiMetaDataBatch23UiOfferEntry entry in UiMetaDataBatch23Catalog.UiOfferEntries)
        {
            Assert.Null(entry.PersistenceDataAsset);
            Assert.NotNull(entry.OfferTitle);
            Assert.Null(entry.OfferTitle.Source);
            Assert.Equal("StringTableEntry", entry.OfferTitle.History);
            Assert.Equal("/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", entry.OfferTitle.Namespace);
            Assert.NotNull(entry.OfferImagePath);
        }

        UiMetaDataBatch23UiOfferEntry wayfarer = Assert.Single(
            UiMetaDataBatch23Catalog.UiOfferEntries,
            e => e.AssetName == "DA_UIMetaData_PurchasableOffer_Bundle_Wayfarer");
        Assert.Equal(6, wayfarer.OfferType);
        Assert.Equal("ID_PURCHASABLEOFFER_STOREBUNDLE_MIRAGESET_DESCRIPTION", wayfarer.OfferDescription?.Key);
        Assert.Null(wayfarer.OfferDescription?.Source);
        Assert.Equal("/Game/Pioneer/UI/Assets/Store_2/Bundles_Outfit/T_UI_StoreTile_Mirage_9_16.T_UI_StoreTile_Mirage_9_16", wayfarer.OfferImage9x16Path);
        Assert.Equal("/Game/Pioneer/UI/Assets/Store_2/Store_2_Thumbnails/T_UI_StoreTile_Mirage_9_16_Thumbnail.T_UI_StoreTile_Mirage_9_16_Thumbnail", wayfarer.OfferImageThumbnailPath);

        UiMetaDataBatch23UiOfferEntry astronaut = Assert.Single(
            UiMetaDataBatch23Catalog.UiOfferEntries,
            e => e.AssetName == "DA_UIMetaData_PurchasableOffer_Skin_AbandonedAstronaut_WhiteCamo");
        Assert.Equal("UIPurchasableOfferMetaDataItem_1", astronaut.ExportName);
        Assert.Equal(1, astronaut.OfferType);
        Assert.Null(astronaut.OfferDescription);
        Assert.Null(astronaut.OfferImage9x16Path);
        Assert.Null(astronaut.OfferImageThumbnailPath);
    }

    [Fact]
    public void UndecodedExports_PreserveNullProperties()
    {
        foreach (UiMetaDataBatch23UndecodedExportEntry entry in UiMetaDataBatch23Catalog.UndecodedExports)
        {
            Assert.Equal(14, entry.SerialSize);
            Assert.Equal("error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", entry.SchemaStatus);
            Assert.Null(entry.Properties);
        }
    }
}
