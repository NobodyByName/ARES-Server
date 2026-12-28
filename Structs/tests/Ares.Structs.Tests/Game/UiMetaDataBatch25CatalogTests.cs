using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

public sealed class UiMetaDataBatch25CatalogTests
{
    [Fact]
    public void CatalogCounts_MatchExtractedBatch()
    {
        Assert.Equal(25, UiMetaDataBatch25Catalog.PackageCount);
        Assert.Equal(34, UiMetaDataBatch25Catalog.ExportCount);
        Assert.Equal(25, UiMetaDataBatch25Catalog.CompleteExportCount);
        Assert.Equal(9, UiMetaDataBatch25Catalog.UndecodedExportCount);
        Assert.Equal(8, UiMetaDataBatch25Catalog.PersistenceEntries.Count);
        Assert.Equal(8, UiMetaDataBatch25Catalog.OfferEntries.Count);
        Assert.Equal(9, UiMetaDataBatch25Catalog.UiOfferEntries.Count);
        Assert.Equal(9, UiMetaDataBatch25Catalog.UndecodedExports.Count);
    }

    [Fact]
    public void PersistenceEntries_HaveUniqueNamesAndExactSampleValues()
    {
        Assert.Equal(
            UiMetaDataBatch25Catalog.PersistenceEntries.Count,
            UiMetaDataBatch25Catalog.PersistenceEntries.Select(e => e.AssetName).Distinct(StringComparer.Ordinal).Count());

        UiMetaDataBatch25PersistenceEntry aeronaut = Assert.Single(
            UiMetaDataBatch25Catalog.PersistenceEntries,
            e => e.AssetName == "DA_Persistence_PurchasableOffer_StoreBundle_Aeronaut");
        Assert.Equal("Online.PurchasableOffer.StoreBundle.Aeronaut", aeronaut.IdentifierTagName);
        Assert.Equal(1242771098, aeronaut.AssetId);

        UiMetaDataBatch25PersistenceEntry anchorBeard = Assert.Single(
            UiMetaDataBatch25Catalog.PersistenceEntries,
            e => e.AssetName == "DA_Persistence_PurchasableOffer_StoreBundle_AnchorBeardSet");
        Assert.Equal("Online.PurchasableOffer.StoreBundle.AnchorBeardSet", anchorBeard.IdentifierTagName);
        Assert.Equal(-1601952609, anchorBeard.AssetId);
    }

    [Fact]
    public void OfferEntries_PreserveNullImportsAndDevelopmentAvailability()
    {
        foreach (UiMetaDataBatch25OfferEntry entry in UiMetaDataBatch25Catalog.OfferEntries)
        {
            Assert.Null(entry.PersistenceDataAsset);
            Assert.Equal(2, entry.DevelopmentAvailability);
        }
    }

    [Fact]
    public void UiOfferEntries_PreserveExportNamesOfferTypeAndNullUnresolvedFields()
    {
        foreach (UiMetaDataBatch25UiOfferEntry entry in UiMetaDataBatch25Catalog.UiOfferEntries)
        {
            Assert.Null(entry.PersistenceDataAsset);
            Assert.Equal("UIPurchasableOfferMetaDataItem_0", entry.ExportName);
            Assert.NotNull(entry.OfferTitle);
            Assert.Null(entry.OfferTitle.Source);
            Assert.Equal("StringTableEntry", entry.OfferTitle.History);
            Assert.NotNull(entry.OfferImagePath);
            Assert.NotNull(entry.OfferImage9x16Path);
            Assert.NotNull(entry.OfferImageThumbnailPath);
            Assert.Equal(6, entry.OfferType);
        }

        UiMetaDataBatch25UiOfferEntry anchorBeard = Assert.Single(
            UiMetaDataBatch25Catalog.UiOfferEntries,
            e => e.AssetName == "DA_UIMetadata_PurchasableOffer_StoreBundle_AnchorBeardSet");
        Assert.Equal("/Game/Pioneer/UI/Localization/ST_Character_FaceStyles.ST_Character_FaceStyles", anchorBeard.OfferTitle!.Namespace);
        Assert.Equal("ID_CUSTOMIZATION_HAIR_ANCHOR_BEARD", anchorBeard.OfferTitle.Key);
        Assert.Null(anchorBeard.OfferDescription);
        Assert.Null(anchorBeard.OfferImage16x9Path);

        UiMetaDataBatch25UiOfferEntry anchorSet = Assert.Single(
            UiMetaDataBatch25Catalog.UiOfferEntries,
            e => e.AssetName == "DA_UIMetadata_PurchasableOffer_StoreBundle_AnchorSet");
        Assert.NotNull(anchorSet.OfferDescription);
        Assert.Null(anchorSet.OfferDescription.Source);
        Assert.Equal("/Game/Pioneer/UI/Assets/Store_2/Bundles_Outfit/16_9/T_UI_StoreTile_Anchor_16_9.T_UI_StoreTile_Anchor_16_9", anchorSet.OfferImage16x9Path);

        UiMetaDataBatch25UiOfferEntry banditSet = Assert.Single(
            UiMetaDataBatch25Catalog.UiOfferEntries,
            e => e.AssetName == "DA_UIMetadata_PurchasableOffer_StoreBundle_BanditSet");
        Assert.Equal("ID_PURCHASABLE_BUNDLE_THENESSUNOSET", banditSet.OfferTitle!.Key);
        Assert.Equal("ID_PURCHASABLE_BUNDLE_THEOUTLAWSET_DESC", banditSet.OfferDescription!.Key);
        Assert.Equal("/Game/Pioneer/UI/Assets/Store_2/Bundles_Outfit/16_9/T_UI_StoreTile_Nessuno_16_9.T_UI_StoreTile_Nessuno_16_9", banditSet.OfferImage16x9Path);
    }

    [Fact]
    public void UndecodedExports_PreserveNullProperties()
    {
        foreach (UiMetaDataBatch25UndecodedExportEntry entry in UiMetaDataBatch25Catalog.UndecodedExports)
        {
            Assert.Equal(14, entry.SerialSize);
            Assert.Equal("error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", entry.SchemaStatus);
            Assert.Null(entry.Properties);
        }
    }
}
