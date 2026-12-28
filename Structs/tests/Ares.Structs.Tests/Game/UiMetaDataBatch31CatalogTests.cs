using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

public sealed class UiMetaDataBatch31CatalogTests
{
    [Fact]
    public void CatalogCounts_MatchExtractedBatch()
    {
        Assert.Equal(25, UiMetaDataBatch31Catalog.PackageCount);
        Assert.Equal(34, UiMetaDataBatch31Catalog.ExportCount);
        Assert.Equal(25, UiMetaDataBatch31Catalog.CompleteExportCount);
        Assert.Equal(9, UiMetaDataBatch31Catalog.UndecodedExportCount);
        Assert.Equal(8, UiMetaDataBatch31Catalog.PersistenceEntries.Count);
        Assert.Equal(8, UiMetaDataBatch31Catalog.OfferEntries.Count);
        Assert.Equal(9, UiMetaDataBatch31Catalog.UiOfferEntries.Count);
        Assert.Equal(9, UiMetaDataBatch31Catalog.UndecodedExports.Count);
    }

    [Fact]
    public void PersistenceEntries_HaveUniqueNamesAndExactSampleValues()
    {
        Assert.Equal(
            UiMetaDataBatch31Catalog.PersistenceEntries.Count,
            UiMetaDataBatch31Catalog.PersistenceEntries.Select(e => e.AssetName).Distinct(StringComparer.Ordinal).Count());

        UiMetaDataBatch31PersistenceEntry marco = Assert.Single(
            UiMetaDataBatch31Catalog.PersistenceEntries,
            e => e.AssetName == "DA_Persistence_PurchasableOffer_StoreBundle_MarcoSet");
        Assert.Equal("Online.PurchasableOffer.StoreBundle.MarcoSet", marco.IdentifierTagName);
        Assert.Equal(-1107360398, marco.AssetId);

        UiMetaDataBatch31PersistenceEntry nascosto = Assert.Single(
            UiMetaDataBatch31Catalog.PersistenceEntries,
            e => e.AssetName == "DA_Persistence_PurchasableOffer_StoreBundle_NascostoRecolor");
        Assert.Equal("Online.PurchasableOffer.StoreBundle.NascostoRecolor", nascosto.IdentifierTagName);
        Assert.Equal(1740088467, nascosto.AssetId);
    }

    [Fact]
    public void OfferEntries_PreserveNullImportsAndDevelopmentAvailability()
    {
        foreach (UiMetaDataBatch31OfferEntry entry in UiMetaDataBatch31Catalog.OfferEntries)
        {
            Assert.Null(entry.PersistenceDataAsset);
            Assert.Equal(2, entry.DevelopmentAvailability);
        }
    }

    [Fact]
    public void UiOfferEntries_PreserveExportNamesOfferTypeAndNullUnresolvedFields()
    {
        foreach (UiMetaDataBatch31UiOfferEntry entry in UiMetaDataBatch31Catalog.UiOfferEntries)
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

        UiMetaDataBatch31UiOfferEntry misthornRecolor = Assert.Single(
            UiMetaDataBatch31Catalog.UiOfferEntries,
            e => e.AssetName == "DA_UIMetadata_PurchasableOffer_StoreBundle_MisthornRecolor");
        Assert.Equal("/Game/Pioneer/UI/Assets/Store_2/Bundles_Outfit/16_9/T_UI_StoreTile_MistHorn_Recolor_16_9.T_UI_StoreTile_MistHorn_Recolor_16_9", misthornRecolor.OfferImage16x9Path);

        UiMetaDataBatch31UiOfferEntry muttonChops = Assert.Single(
            UiMetaDataBatch31Catalog.UiOfferEntries,
            e => e.AssetName == "DA_UIMetadata_PurchasableOffer_StoreBundle_MuttonChops");
        Assert.Equal("/Game/Pioneer/UI/Localization/ST_Character_FaceStyles.ST_Character_FaceStyles", muttonChops.OfferTitle!.Namespace);
        Assert.Equal("ID_FACESTYLE_MUTTONCHOPS", muttonChops.OfferTitle.Key);
        Assert.Null(muttonChops.OfferDescription);

        UiMetaDataBatch31UiOfferEntry moonstone = Assert.Single(
            UiMetaDataBatch31Catalog.UiOfferEntries,
            e => e.AssetName == "DA_UIMetadata_PurchasableOffer_StoreBundle_MoonstoneRoosterSet");
        Assert.Equal("/Game/Pioneer/UI/Assets/Store/Bundles_Scrappy/T_UI_Store_Scrappy_Bundle_MoonstoneRooster_1x1.T_UI_Store_Scrappy_Bundle_MoonstoneRooster_1x1", moonstone.OfferImage1x1Path);
        Assert.Null(moonstone.OfferImage9x16Path);

        UiMetaDataBatch31UiOfferEntry nascosto = Assert.Single(
            UiMetaDataBatch31Catalog.UiOfferEntries,
            e => e.AssetName == "DA_UIMetadata_PurchasableOffer_StoreBundle_NascostoRecolor");
        Assert.Equal("ID_PURCHASABLEOFFER_BUNDLE_NASCOSTO", nascosto.OfferTitle!.Key);
        Assert.Equal("/Game/Pioneer/UI/Assets/Store_2/Bundles_Outfit/16_9/T_UI_StoreTile_Nascosto_Recolor_16_9.T_UI_StoreTile_Nascosto_Recolor_16_9", nascosto.OfferImage16x9Path);
    }

    [Fact]
    public void UndecodedExports_PreserveNullProperties()
    {
        foreach (UiMetaDataBatch31UndecodedExportEntry entry in UiMetaDataBatch31Catalog.UndecodedExports)
        {
            Assert.Equal(14, entry.SerialSize);
            Assert.Equal("error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", entry.SchemaStatus);
            Assert.Null(entry.Properties);
        }
    }
}
