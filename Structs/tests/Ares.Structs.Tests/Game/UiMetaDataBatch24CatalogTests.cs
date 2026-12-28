using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

public sealed class UiMetaDataBatch24CatalogTests
{
    [Fact]
    public void CatalogCounts_MatchExtractedBatch()
    {
        Assert.Equal(25, UiMetaDataBatch24Catalog.PackageCount);
        Assert.Equal(33, UiMetaDataBatch24Catalog.ExportCount);
        Assert.Equal(25, UiMetaDataBatch24Catalog.CompleteExportCount);
        Assert.Equal(8, UiMetaDataBatch24Catalog.UndecodedExportCount);
        Assert.Equal(8, UiMetaDataBatch24Catalog.PersistenceEntries.Count);
        Assert.Equal(9, UiMetaDataBatch24Catalog.OfferEntries.Count);
        Assert.Equal(8, UiMetaDataBatch24Catalog.UiOfferEntries.Count);
        Assert.Equal(8, UiMetaDataBatch24Catalog.UndecodedExports.Count);
    }

    [Fact]
    public void PersistenceEntries_HaveUniqueNamesAndExactSampleValues()
    {
        Assert.Equal(
            UiMetaDataBatch24Catalog.PersistenceEntries.Count,
            UiMetaDataBatch24Catalog.PersistenceEntries.Select(e => e.AssetName).Distinct(StringComparer.Ordinal).Count());

        UiMetaDataBatch24PersistenceEntry enforcer = Assert.Single(
            UiMetaDataBatch24Catalog.PersistenceEntries,
            e => e.AssetName == "DA_Persistence_PurchasableOffer_Skin_Enforcer_Red");
        Assert.Equal("Online.PurchasableOffer.Skin.Enforcer.Enforcer1", enforcer.IdentifierTagName);
        Assert.Equal(-2128028149, enforcer.AssetId);

        UiMetaDataBatch24PersistenceEntry abyss = Assert.Single(
            UiMetaDataBatch24Catalog.PersistenceEntries,
            e => e.AssetName == "DA_Persistence_PurchasableOffer_StoreBundle_AbyssSet");
        Assert.Equal("Online.PurchasableOffer.StoreBundle.AbyssSet", abyss.IdentifierTagName);
        Assert.Equal(-1360638530, abyss.AssetId);
    }

    [Fact]
    public void OfferEntries_PreserveNullImportsAndDevelopmentAvailability()
    {
        foreach (UiMetaDataBatch24OfferEntry entry in UiMetaDataBatch24Catalog.OfferEntries)
        {
            Assert.Null(entry.PersistenceDataAsset);
            Assert.Equal(2, entry.DevelopmentAvailability);
        }
    }

    [Fact]
    public void UiOfferEntries_PreserveExportNamesOfferTypeAndNullUnresolvedFields()
    {
        foreach (UiMetaDataBatch24UiOfferEntry entry in UiMetaDataBatch24Catalog.UiOfferEntries)
        {
            Assert.Null(entry.PersistenceDataAsset);
            Assert.NotNull(entry.OfferTitle);
            Assert.Null(entry.OfferTitle.Source);
            Assert.Equal("StringTableEntry", entry.OfferTitle.History);
            Assert.Equal("/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", entry.OfferTitle.Namespace);
            Assert.NotNull(entry.OfferImagePath);
            Assert.Equal(1, entry.OfferType);
        }

        UiMetaDataBatch24UiOfferEntry mountaineer = Assert.Single(
            UiMetaDataBatch24Catalog.UiOfferEntries,
            e => e.AssetName == "DA_UIMetaData_PurchasableOffer_Skin_Mountaineer1");
        Assert.Equal("UIPurchasableOfferMetaDataItem_0", mountaineer.ExportName);

        UiMetaDataBatch24UiOfferEntry welder = Assert.Single(
            UiMetaDataBatch24Catalog.UiOfferEntries,
            e => e.AssetName == "DA_UIMetaData_PurchasableOffer_Skin_Welder_Yellow");
        Assert.Equal("UIPurchasableOfferMetaDataItem_1", welder.ExportName);
        Assert.Equal("/Game/Pioneer/UI/Assets/Images/Battlepass/Skins/PurchasableOffer_Voyager_OutfitBasic_1-2.PurchasableOffer_Voyager_OutfitBasic_1-2", welder.OfferImagePath);
    }

    [Fact]
    public void UndecodedExports_PreserveNullProperties()
    {
        foreach (UiMetaDataBatch24UndecodedExportEntry entry in UiMetaDataBatch24Catalog.UndecodedExports)
        {
            Assert.Equal(14, entry.SerialSize);
            Assert.Equal("error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", entry.SchemaStatus);
            Assert.Null(entry.Properties);
        }
    }
}
