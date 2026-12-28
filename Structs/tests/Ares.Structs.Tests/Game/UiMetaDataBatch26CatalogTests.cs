using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

public sealed class UiMetaDataBatch26CatalogTests
{
    [Fact]
    public void CatalogCounts_MatchExtractedBatch()
    {
        Assert.Equal(25, UiMetaDataBatch26Catalog.PackageCount);
        Assert.Equal(33, UiMetaDataBatch26Catalog.ExportCount);
        Assert.Equal(25, UiMetaDataBatch26Catalog.CompleteExportCount);
        Assert.Equal(8, UiMetaDataBatch26Catalog.UndecodedExportCount);
        Assert.Equal(9, UiMetaDataBatch26Catalog.PersistenceEntries.Count);
        Assert.Equal(8, UiMetaDataBatch26Catalog.OfferEntries.Count);
        Assert.Equal(8, UiMetaDataBatch26Catalog.UiOfferEntries.Count);
        Assert.Equal(8, UiMetaDataBatch26Catalog.UndecodedExports.Count);
    }

    [Fact]
    public void PersistenceEntries_HaveUniqueNamesAndExactSampleValues()
    {
        Assert.Equal(
            UiMetaDataBatch26Catalog.PersistenceEntries.Count,
            UiMetaDataBatch26Catalog.PersistenceEntries.Select(e => e.AssetName).Distinct(StringComparer.Ordinal).Count());

        UiMetaDataBatch26PersistenceEntry bogWalker = Assert.Single(
            UiMetaDataBatch26Catalog.PersistenceEntries,
            e => e.AssetName == "DA_Persistence_PurchasableOffer_StoreBundle_BogWalkerSet");
        Assert.Equal("Online.PurchasableOffer.StoreBundle.BogWalkerSet", bogWalker.IdentifierTagName);
        Assert.Equal(-788591002, bogWalker.AssetId);

        UiMetaDataBatch26PersistenceEntry corsario = Assert.Single(
            UiMetaDataBatch26Catalog.PersistenceEntries,
            e => e.AssetName == "DA_Persistence_PurchasableOffer_StoreBundle_CorsarioSet");
        Assert.Equal("Online.PurchasableOffer.StoreBundle.CorsarioSet", corsario.IdentifierTagName);
        Assert.Equal(123530003, corsario.AssetId);
    }

    [Fact]
    public void OfferEntries_PreserveNullImportsAndDevelopmentAvailability()
    {
        foreach (UiMetaDataBatch26OfferEntry entry in UiMetaDataBatch26Catalog.OfferEntries)
        {
            Assert.Null(entry.PersistenceDataAsset);
            Assert.Equal(2, entry.DevelopmentAvailability);
        }
    }

    [Fact]
    public void UiOfferEntries_PreserveExportNamesOfferTypeAndNullUnresolvedFields()
    {
        foreach (UiMetaDataBatch26UiOfferEntry entry in UiMetaDataBatch26Catalog.UiOfferEntries)
        {
            Assert.Null(entry.PersistenceDataAsset);
            Assert.Equal("UIPurchasableOfferMetaDataItem_0", entry.ExportName);
            Assert.NotNull(entry.OfferTitle);
            Assert.Null(entry.OfferTitle.Source);
            Assert.Equal("StringTableEntry", entry.OfferTitle.History);
            Assert.Equal("/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", entry.OfferTitle.Namespace);
            Assert.NotNull(entry.OfferDescription);
            Assert.Null(entry.OfferDescription.Source);
            Assert.Equal("StringTableEntry", entry.OfferDescription.History);
            Assert.Equal("/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", entry.OfferDescription.Namespace);
            Assert.NotNull(entry.OfferImagePath);
            Assert.NotNull(entry.OfferImageThumbnailPath);
            Assert.Equal(6, entry.OfferType);
        }

        UiMetaDataBatch26UiOfferEntry bonecrown = Assert.Single(
            UiMetaDataBatch26Catalog.UiOfferEntries,
            e => e.AssetName == "DA_UIMetadata_PurchasableOffer_StoreBundle_BonecrownSet");
        Assert.Equal("/Game/Pioneer/UI/Assets/Store_2/Bundles_DLC/T_UI_StoreTile_BoneCrown_1x1_DLC.T_UI_StoreTile_BoneCrown_1x1_DLC", bonecrown.OfferImage1x1Path);
        Assert.Equal("/Game/Pioneer/UI/Assets/Store_2/Bundles_DLC/T_UI_StoreTile_BoneCrown_16_9_DLC.T_UI_StoreTile_BoneCrown_16_9_DLC", bonecrown.OfferImage16x9Path);

        UiMetaDataBatch26UiOfferEntry cartographer = Assert.Single(
            UiMetaDataBatch26Catalog.UiOfferEntries,
            e => e.AssetName == "DA_UIMetadata_PurchasableOffer_StoreBundle_CartographerSet");
        Assert.Equal("/Game/Pioneer/UI/Assets/Store/Bundles_Backpack/T_UI_Store_Backpack_Bundle_Cartographer_1x1.T_UI_Store_Backpack_Bundle_Cartographer_1x1", cartographer.OfferImage1x1Path);
        Assert.Null(cartographer.OfferImage9x16Path);
        Assert.Null(cartographer.OfferImage16x9Path);

        UiMetaDataBatch26UiOfferEntry castAway = Assert.Single(
            UiMetaDataBatch26Catalog.UiOfferEntries,
            e => e.AssetName == "DA_UIMetadata_PurchasableOffer_StoreBundle_CastAwaySet");
        Assert.Equal("/Game/Pioneer/UI/Assets/Store_2/Bundles_Outfit/T_UI_StoreTile_Castaway_9-16.T_UI_StoreTile_Castaway_9-16", castAway.OfferImage9x16Path);
    }

    [Fact]
    public void UndecodedExports_PreserveNullProperties()
    {
        foreach (UiMetaDataBatch26UndecodedExportEntry entry in UiMetaDataBatch26Catalog.UndecodedExports)
        {
            Assert.Equal(14, entry.SerialSize);
            Assert.Equal("error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", entry.SchemaStatus);
            Assert.Null(entry.Properties);
        }
    }
}
