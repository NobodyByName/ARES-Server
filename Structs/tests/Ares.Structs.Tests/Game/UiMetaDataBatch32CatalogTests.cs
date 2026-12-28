using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

public sealed class UiMetaDataBatch32CatalogTests
{
    [Fact]
    public void CatalogCounts_MatchExtractedBatch()
    {
        Assert.Equal(25, UiMetaDataBatch32Catalog.PackageCount);
        Assert.Equal(33, UiMetaDataBatch32Catalog.ExportCount);
        Assert.Equal(25, UiMetaDataBatch32Catalog.CompleteExportCount);
        Assert.Equal(8, UiMetaDataBatch32Catalog.UndecodedExportCount);
        Assert.Equal(9, UiMetaDataBatch32Catalog.PersistenceEntries.Count);
        Assert.Equal(8, UiMetaDataBatch32Catalog.OfferEntries.Count);
        Assert.Equal(8, UiMetaDataBatch32Catalog.UiOfferEntries.Count);
        Assert.Equal(8, UiMetaDataBatch32Catalog.UndecodedExports.Count);
    }

    [Fact]
    public void PersistenceEntries_HaveUniqueNamesAndExactSampleValues()
    {
        Assert.Equal(
            UiMetaDataBatch32Catalog.PersistenceEntries.Count,
            UiMetaDataBatch32Catalog.PersistenceEntries.Select(e => e.AssetName).Distinct(StringComparer.Ordinal).Count());

        UiMetaDataBatch32PersistenceEntry pauldroid = Assert.Single(
            UiMetaDataBatch32Catalog.PersistenceEntries,
            e => e.AssetName == "DA_Persistence_PurchasableOffer_StoreBundle_Pauldroid");
        Assert.Equal("Online.PurchasableOffer.StoreBundle.TorpedoSet", pauldroid.IdentifierTagName);
        Assert.Equal(-1364499184, pauldroid.AssetId);

        UiMetaDataBatch32PersistenceEntry rachetta = Assert.Single(
            UiMetaDataBatch32Catalog.PersistenceEntries,
            e => e.AssetName == "DA_Persistence_PurchasableOffer_StoreBundle_RachettaSet");
        Assert.Equal("Online.PurchasableOffer.StoreBundle.RachettaSet", rachetta.IdentifierTagName);
        Assert.Equal(1541743257, rachetta.AssetId);
    }

    [Fact]
    public void OfferEntries_PreserveNullImportsAndDevelopmentAvailability()
    {
        foreach (UiMetaDataBatch32OfferEntry entry in UiMetaDataBatch32Catalog.OfferEntries)
        {
            Assert.Null(entry.PersistenceDataAsset);
            Assert.Equal(2, entry.DevelopmentAvailability);
        }
    }

    [Fact]
    public void UiOfferEntries_PreserveExportNamesOfferTypeAndNullUnresolvedFields()
    {
        foreach (UiMetaDataBatch32UiOfferEntry entry in UiMetaDataBatch32Catalog.UiOfferEntries)
        {
            Assert.Null(entry.PersistenceDataAsset);
            Assert.Equal("UIPurchasableOfferMetaDataItem_0", entry.ExportName);
            Assert.NotNull(entry.OfferTitle);
            Assert.Null(entry.OfferTitle.Source);
            Assert.Equal("StringTableEntry", entry.OfferTitle.History);
            Assert.NotNull(entry.OfferImagePath);
            Assert.NotNull(entry.OfferImageThumbnailPath);
            Assert.Equal(6, entry.OfferType);
        }

        UiMetaDataBatch32UiOfferEntry noxious = Assert.Single(
            UiMetaDataBatch32Catalog.UiOfferEntries,
            e => e.AssetName == "DA_UIMetadata_PurchasableOffer_StoreBundle_NoxiousSet");
        Assert.Equal("/Game/Pioneer/UI/Assets/Store_2/Bundles_Outfit/16_9/T_UI_StoreTile_Noxious_16_9.T_UI_StoreTile_Noxious_16_9", noxious.OfferImage16x9Path);

        UiMetaDataBatch32UiOfferEntry passenger = Assert.Single(
            UiMetaDataBatch32Catalog.UiOfferEntries,
            e => e.AssetName == "DA_UIMetadata_PurchasableOffer_StoreBundle_PassengerSet");
        Assert.Equal("/Game/Pioneer/UI/Assets/Store/Bundles_Backpack/T_UI_Store_BackpackBundle_Passenger_1x1.T_UI_Store_BackpackBundle_Passenger_1x1", passenger.OfferImage1x1Path);
        Assert.Null(passenger.OfferImage9x16Path);

        UiMetaDataBatch32UiOfferEntry frozenTrail = Assert.Single(
            UiMetaDataBatch32Catalog.UiOfferEntries,
            e => e.AssetName == "DA_UIMetadata_PurchasableOffer_StoreBundle_PremiumFrozenTrailPass");
        Assert.Equal("/Game/Pioneer/UI/Localization/ST_BattlePass.ST_BattlePass", frozenTrail.OfferTitle!.Namespace);
        Assert.Null(frozenTrail.OfferDescription);
        Assert.Equal("/Game/Pioneer/UI/Assets/Images/Battlepass/RewardPass/2_00/T_UI_Store_RP_ComparisonBG_16-9_3840x2160_FrozenTrail_LeftElement.T_UI_Store_RP_ComparisonBG_16-9_3840x2160_FrozenTrail_LeftElement", frozenTrail.OfferImageComparisonPath);

        UiMetaDataBatch32UiOfferEntry rachettaRecolor = Assert.Single(
            UiMetaDataBatch32Catalog.UiOfferEntries,
            e => e.AssetName == "DA_UIMetadata_PurchasableOffer_StoreBundle_RachettaRecolorSet");
        Assert.Equal("ID_PURCHASABLEOFFER_BUNDLE_RACHETTA", rachettaRecolor.OfferTitle!.Key);
        Assert.Equal("/Game/Pioneer/UI/Assets/Store_2/Bundles_Outfit/16_9/T_UI_StoreTile_Rachetta_Recolor_16_9.T_UI_StoreTile_Rachetta_Recolor_16_9", rachettaRecolor.OfferImage16x9Path);
    }

    [Fact]
    public void UndecodedExports_PreserveNullProperties()
    {
        foreach (UiMetaDataBatch32UndecodedExportEntry entry in UiMetaDataBatch32Catalog.UndecodedExports)
        {
            Assert.Equal(14, entry.SerialSize);
            Assert.Equal("error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", entry.SchemaStatus);
            Assert.Null(entry.Properties);
        }
    }
}
