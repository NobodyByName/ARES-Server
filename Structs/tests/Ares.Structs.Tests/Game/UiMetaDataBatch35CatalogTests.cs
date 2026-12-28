using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

public sealed class UiMetaDataBatch35CatalogTests
{
    [Fact]
    public void CatalogCounts_MatchExtractedBatch()
    {
        Assert.Equal(25, UiMetaDataBatch35Catalog.PackageCount);
        Assert.Equal(33, UiMetaDataBatch35Catalog.ExportCount);
        Assert.Equal(25, UiMetaDataBatch35Catalog.CompleteExportCount);
        Assert.Equal(8, UiMetaDataBatch35Catalog.UndecodedExportCount);
        Assert.Equal(9, UiMetaDataBatch35Catalog.PersistenceEntries.Count);
        Assert.Equal(8, UiMetaDataBatch35Catalog.OfferEntries.Count);
        Assert.Equal(8, UiMetaDataBatch35Catalog.UiOfferEntries.Count);
        Assert.Equal(8, UiMetaDataBatch35Catalog.UndecodedExports.Count);
    }

    [Fact]
    public void PersistenceEntries_HaveUniqueNamesAndExactSampleValues()
    {
        Assert.Equal(
            UiMetaDataBatch35Catalog.PersistenceEntries.Count,
            UiMetaDataBatch35Catalog.PersistenceEntries.Select(e => e.AssetName).Distinct(StringComparer.Ordinal).Count());

        UiMetaDataBatch35PersistenceEntry sandVeil = Assert.Single(
            UiMetaDataBatch35Catalog.PersistenceEntries,
            e => e.AssetName == "DA_Persistence_PurchasableOffer_StoreBundle_SandVeilSet");
        Assert.Equal("Online.PurchasableOffer.StoreBundle.SandVeilSet", sandVeil.IdentifierTagName);
        Assert.Equal(-1712730354, sandVeil.AssetId);

        UiMetaDataBatch35PersistenceEntry slugger = Assert.Single(
            UiMetaDataBatch35Catalog.PersistenceEntries,
            e => e.AssetName == "DA_Persistence_PurchasableOffer_StoreBundle_SluggerSet");
        Assert.Equal("Online.PurchasableOffer.StoreBundle.SluggerSet", slugger.IdentifierTagName);
        Assert.Equal(-1509131980, slugger.AssetId);
    }

    [Fact]
    public void OfferEntries_PreserveNullImportsAndDevelopmentAvailability()
    {
        foreach (UiMetaDataBatch35OfferEntry entry in UiMetaDataBatch35Catalog.OfferEntries)
        {
            Assert.Null(entry.PersistenceDataAsset);
            Assert.Equal(2, entry.DevelopmentAvailability);
        }
    }

    [Fact]
    public void UiOfferEntries_PreserveExportNamesOfferTypeAndNullUnresolvedFields()
    {
        foreach (UiMetaDataBatch35UiOfferEntry entry in UiMetaDataBatch35Catalog.UiOfferEntries)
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

        UiMetaDataBatch35UiOfferEntry shepherd = Assert.Single(
            UiMetaDataBatch35Catalog.UiOfferEntries,
            e => e.AssetName == "DA_UIMetadata_PurchasableOffer_StoreBundle_ShepherdSet");
        Assert.Equal("ID_PURCHASABLE_BUNDLE_THESHEPHERDSET", shepherd.OfferTitle!.Key);
        Assert.Equal("ID_PURCHASABLE_BUNDLE_THESHEPHERDSET_DESC", shepherd.OfferDescription!.Key);
        Assert.Equal("/Game/Pioneer/UI/Assets/Store_2/Bundles_DLC/T_UI_StoreTile_Shepherd_1x1_DLC.T_UI_StoreTile_Shepherd_1x1_DLC", shepherd.OfferImage1x1Path);
        Assert.Equal("/Game/Pioneer/UI/Assets/Store_2/Bundles_DLC/T_UI_StoreTile_Shepherd_9_16_DLC.T_UI_StoreTile_Shepherd_9_16_DLC", shepherd.OfferImage9x16Path);
        Assert.Equal("/Game/Pioneer/UI/Assets/Store_2/Bundles_DLC/T_UI_StoreTile_Shepherd_16_9_DLC.T_UI_StoreTile_Shepherd_16_9_DLC", shepherd.OfferImage16x9Path);

        UiMetaDataBatch35UiOfferEntry shortSweep = Assert.Single(
            UiMetaDataBatch35Catalog.UiOfferEntries,
            e => e.AssetName == "DA_UIMetadata_PurchasableOffer_StoreBundle_ShortUpSwept");
        Assert.Equal("/Game/Pioneer/UI/Localization/ST_Customization_Hair.ST_Customization_Hair", shortSweep.OfferTitle!.Namespace);
        Assert.Equal("ID_CUSTOMIZATION_HAIR_SHORTSWEEP", shortSweep.OfferTitle.Key);
        Assert.Null(shortSweep.OfferDescription);
        Assert.Null(shortSweep.OfferImage1x1Path);

        UiMetaDataBatch35UiOfferEntry slowDance = Assert.Single(
            UiMetaDataBatch35Catalog.UiOfferEntries,
            e => e.AssetName == "DA_UIMetadata_PurchasableOffer_StoreBundle_SlowDanceSet");
        Assert.Equal("/Game/Pioneer/UI/Localization/ST_Emotes.ST_Emotes", slowDance.OfferTitle!.Namespace);
        Assert.Equal("ID_EMOTES_SLOWDANCE", slowDance.OfferTitle.Key);
        Assert.Null(slowDance.OfferDescription);
        Assert.Equal("/Game/Pioneer/UI/Assets/Store/Bundles_Emotes/T_UI_Store_Emote_Bundle_SlowDance_1x1.T_UI_Store_Emote_Bundle_SlowDance_1x1", slowDance.OfferImage1x1Path);
        Assert.Null(slowDance.OfferImage9x16Path);
    }

    [Fact]
    public void UndecodedExports_PreserveNullProperties()
    {
        foreach (UiMetaDataBatch35UndecodedExportEntry entry in UiMetaDataBatch35Catalog.UndecodedExports)
        {
            Assert.Equal(14, entry.SerialSize);
            Assert.Equal("error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", entry.SchemaStatus);
            Assert.Null(entry.Properties);
        }
    }
}
