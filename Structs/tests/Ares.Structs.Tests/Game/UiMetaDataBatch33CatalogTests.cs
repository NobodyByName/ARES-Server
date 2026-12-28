using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

public sealed class UiMetaDataBatch33CatalogTests
{
    [Fact]
    public void CatalogCounts_MatchExtractedBatch()
    {
        Assert.Equal(25, UiMetaDataBatch33Catalog.PackageCount);
        Assert.Equal(33, UiMetaDataBatch33Catalog.ExportCount);
        Assert.Equal(25, UiMetaDataBatch33Catalog.CompleteExportCount);
        Assert.Equal(8, UiMetaDataBatch33Catalog.UndecodedExportCount);
        Assert.Equal(8, UiMetaDataBatch33Catalog.PersistenceEntries.Count);
        Assert.Equal(9, UiMetaDataBatch33Catalog.OfferEntries.Count);
        Assert.Equal(8, UiMetaDataBatch33Catalog.UiOfferEntries.Count);
        Assert.Equal(8, UiMetaDataBatch33Catalog.UndecodedExports.Count);
    }

    [Fact]
    public void PersistenceEntries_HaveUniqueNamesAndExactSampleValues()
    {
        Assert.Equal(
            UiMetaDataBatch33Catalog.PersistenceEntries.Count,
            UiMetaDataBatch33Catalog.PersistenceEntries.Select(e => e.AssetName).Distinct(StringComparer.Ordinal).Count());

        UiMetaDataBatch33PersistenceEntry raiderXs = Assert.Single(
            UiMetaDataBatch33Catalog.PersistenceEntries,
            e => e.AssetName == "DA_Persistence_PurchasableOffer_StoreBundle_RaiderTokensXS");
        Assert.Equal("Online.PurchasableOffer.StoreBundle.RaiderTokensXS", raiderXs.IdentifierTagName);
        Assert.Equal(415240, raiderXs.AssetId);

        UiMetaDataBatch33PersistenceEntry reaver = Assert.Single(
            UiMetaDataBatch33Catalog.PersistenceEntries,
            e => e.AssetName == "DA_Persistence_PurchasableOffer_StoreBundle_ReaverSet");
        Assert.Equal("Online.PurchasableOffer.StoreBundle.ReaverSet", reaver.IdentifierTagName);
        Assert.Equal(-1996072223, reaver.AssetId);
    }

    [Fact]
    public void OfferEntries_PreserveNullImportsAndDevelopmentAvailability()
    {
        foreach (UiMetaDataBatch33OfferEntry entry in UiMetaDataBatch33Catalog.OfferEntries)
        {
            Assert.Null(entry.PersistenceDataAsset);
            Assert.Equal(2, entry.DevelopmentAvailability);
        }
    }

    [Fact]
    public void UiOfferEntries_PreserveExportNamesOfferTypeAndNullUnresolvedFields()
    {
        foreach (UiMetaDataBatch33UiOfferEntry entry in UiMetaDataBatch33Catalog.UiOfferEntries)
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

        UiMetaDataBatch33UiOfferEntry tokensXl = Assert.Single(
            UiMetaDataBatch33Catalog.UiOfferEntries,
            e => e.AssetName == "DA_UIMetadata_PurchasableOffer_StoreBundle_RaiderTokensXL");
        Assert.Equal("ID_PURCHASABLE_CURRENCY_HARD", tokensXl.OfferTitle!.Key);
        Assert.Null(tokensXl.OfferDescription);
        Assert.Equal("/Game/Pioneer/UI/Assets/Store/RaiderTokens/T_UI_Store_Bundle_13000_RaiderTokens.T_UI_Store_Bundle_13000_RaiderTokens", tokensXl.OfferImage1x1Path);
        Assert.Equal("/Game/Pioneer/Items/Currency/HardCurrency/T_UI_Currency_Hard_3d.T_UI_Currency_Hard_3d", tokensXl.OfferImageThumbnailPath);

        UiMetaDataBatch33UiOfferEntry rawHide = Assert.Single(
            UiMetaDataBatch33Catalog.UiOfferEntries,
            e => e.AssetName == "DA_UIMetadata_PurchasableOffer_StoreBundle_RawHide");
        Assert.Equal("/Game/Pioneer/UI/Localization/ST_CharacterSkins.ST_CharacterSkins", rawHide.OfferTitle!.Namespace);
        Assert.Equal("ID_PLAYERSKIN_NOMADSHROUD", rawHide.OfferTitle.Key);
        Assert.Null(rawHide.OfferDescription);
        Assert.Equal("/Game/Pioneer/UI/Assets/Store_2/Bundles_Outfit/16_9/T_UI_StoreTile_Rawhide_16_9.T_UI_StoreTile_Rawhide_16_9", rawHide.OfferImage16x9Path);

        UiMetaDataBatch33UiOfferEntry radio = Assert.Single(
            UiMetaDataBatch33Catalog.UiOfferEntries,
            e => e.AssetName == "DA_UIMetadata_PurchasableOffer_StoreBundle_RadioMountaineerSet");
        Assert.Equal("/Game/Pioneer/UI/Assets/Store/Bundles_Backpack/T_UI_Store_Backpack_Bundle_RadioMountaineer_1x1.T_UI_Store_Backpack_Bundle_RadioMountaineer_1x1", radio.OfferImage1x1Path);
        Assert.Null(radio.OfferImage9x16Path);
    }

    [Fact]
    public void UndecodedExports_PreserveNullProperties()
    {
        foreach (UiMetaDataBatch33UndecodedExportEntry entry in UiMetaDataBatch33Catalog.UndecodedExports)
        {
            Assert.Equal(14, entry.SerialSize);
            Assert.Equal("error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", entry.SchemaStatus);
            Assert.Null(entry.Properties);
        }
    }
}
