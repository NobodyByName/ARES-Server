using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

public sealed class UiMetaDataBatch29CatalogTests
{
    [Fact]
    public void CatalogCounts_MatchExtractedBatch()
    {
        Assert.Equal(25, UiMetaDataBatch29Catalog.PackageCount);
        Assert.Equal(33, UiMetaDataBatch29Catalog.ExportCount);
        Assert.Equal(25, UiMetaDataBatch29Catalog.CompleteExportCount);
        Assert.Equal(8, UiMetaDataBatch29Catalog.UndecodedExportCount);
        Assert.Equal(9, UiMetaDataBatch29Catalog.PersistenceEntries.Count);
        Assert.Equal(8, UiMetaDataBatch29Catalog.OfferEntries.Count);
        Assert.Equal(8, UiMetaDataBatch29Catalog.UiOfferEntries.Count);
        Assert.Equal(8, UiMetaDataBatch29Catalog.UndecodedExports.Count);
    }

    [Fact]
    public void PersistenceEntries_HaveUniqueNamesAndExactSampleValues()
    {
        Assert.Equal(
            UiMetaDataBatch29Catalog.PersistenceEntries.Count,
            UiMetaDataBatch29Catalog.PersistenceEntries.Select(e => e.AssetName).Distinct(StringComparer.Ordinal).Count());

        UiMetaDataBatch29PersistenceEntry gearshift = Assert.Single(
            UiMetaDataBatch29Catalog.PersistenceEntries,
            e => e.AssetName == "DA_Persistence_PurchasableOffer_StoreBundle_GearshiftSet");
        Assert.Equal("Online.PurchasableOffer.StoreBundle.GearShiftSet", gearshift.IdentifierTagName);
        Assert.Equal(2135372812, gearshift.AssetId);

        UiMetaDataBatch29PersistenceEntry hydrologist = Assert.Single(
            UiMetaDataBatch29Catalog.PersistenceEntries,
            e => e.AssetName == "DA_Persistence_PurchasableOffer_StoreBundle_HydrologistSet");
        Assert.Equal("Online.PurchasableOffer.StoreBundle.HydrologistSet", hydrologist.IdentifierTagName);
        Assert.Equal(-1580919613, hydrologist.AssetId);
    }

    [Fact]
    public void OfferEntries_PreserveNullImportsAndDevelopmentAvailability()
    {
        foreach (UiMetaDataBatch29OfferEntry entry in UiMetaDataBatch29Catalog.OfferEntries)
        {
            Assert.Null(entry.PersistenceDataAsset);
            Assert.Equal(2, entry.DevelopmentAvailability);
        }
    }

    [Fact]
    public void UiOfferEntries_PreserveExportNamesOfferTypeAndNullUnresolvedFields()
    {
        foreach (UiMetaDataBatch29UiOfferEntry entry in UiMetaDataBatch29Catalog.UiOfferEntries)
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

        UiMetaDataBatch29UiOfferEntry flickering = Assert.Single(
            UiMetaDataBatch29Catalog.UiOfferEntries,
            e => e.AssetName == "DA_UIMetadata_PurchasableOffer_StoreBundle_FlickeringFlamesPremiumPass");
        Assert.Equal("/Game/Pioneer/UI/Localization/ST_BattlePass.ST_BattlePass", flickering.OfferTitle!.Namespace);
        Assert.Null(flickering.OfferDescription);
        Assert.Null(flickering.OfferImage9x16Path);
        Assert.Null(flickering.OfferImageComparisonPath);

        UiMetaDataBatch29UiOfferEntry frozenTrail = Assert.Single(
            UiMetaDataBatch29Catalog.UiOfferEntries,
            e => e.AssetName == "DA_UIMetadata_PurchasableOffer_StoreBundle_FrozenTrailDlc");
        Assert.Null(frozenTrail.OfferDescription);
        Assert.Equal("/Game/Pioneer/UI/Assets/Images/Battlepass/RewardPass/2_00/T_UI_Store_RP_ComparisonBG_16-9_3840x2160_FrozenTrail_RightElement.T_UI_Store_RP_ComparisonBG_16-9_3840x2160_FrozenTrail_RightElement", frozenTrail.OfferImageComparisonPath);

        UiMetaDataBatch29UiOfferEntry gilded = Assert.Single(
            UiMetaDataBatch29Catalog.UiOfferEntries,
            e => e.AssetName == "DA_UIMetadata_PurchasableOffer_StoreBundle_GildedDrifcoatSet");
        Assert.Equal("ID_PURCHASABLEOFFER_STOREBUNDLE_GILDEDDRIFCOATSET", gilded.OfferTitle!.Key);

        UiMetaDataBatch29UiOfferEntry hornet = Assert.Single(
            UiMetaDataBatch29Catalog.UiOfferEntries,
            e => e.AssetName == "DA_UIMetadata_PurchasableOffer_StoreBundle_HornetHunter");
        Assert.Equal("/Game/Pioneer/UI/Assets/Store/Bundles/T_UI_Store_Bundle_HornetHunter_1x1.T_UI_Store_Bundle_HornetHunter_1x1", hornet.OfferImage1x1Path);
        Assert.Equal("/Game/Pioneer/UI/Assets/Store_2/Bundles_Outfit/16_9/T_UI_StoreTile_HornetHunter_16_9.T_UI_StoreTile_HornetHunter_16_9", hornet.OfferImage16x9Path);
        Assert.Null(hornet.OfferImageComparisonPath);
    }

    [Fact]
    public void UndecodedExports_PreserveNullProperties()
    {
        foreach (UiMetaDataBatch29UndecodedExportEntry entry in UiMetaDataBatch29Catalog.UndecodedExports)
        {
            Assert.Equal(14, entry.SerialSize);
            Assert.Equal("error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", entry.SchemaStatus);
            Assert.Null(entry.Properties);
        }
    }
}
