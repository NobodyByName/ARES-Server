using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

public sealed class UiMetaDataBatch16CatalogTests
{
    [Fact]
    public void CatalogCounts_MatchExtractedBatch()
    {
        Assert.Equal(25, UiMetaDataBatch16Catalog.PackageCount);
        Assert.Equal(34, UiMetaDataBatch16Catalog.ExportCount);
        Assert.Equal(25, UiMetaDataBatch16Catalog.CompleteExportCount);
        Assert.Equal(9, UiMetaDataBatch16Catalog.UndecodedExportCount);
        Assert.Equal(8, UiMetaDataBatch16Catalog.PersistenceEntries.Count);
        Assert.Equal(8, UiMetaDataBatch16Catalog.OfferEntries.Count);
        Assert.Equal(9, UiMetaDataBatch16Catalog.UiOfferEntries.Count);
        Assert.Equal(9, UiMetaDataBatch16Catalog.UndecodedExports.Count);
    }

    [Fact]
    public void PersistenceEntries_HaveUniqueNamesAndExactSampleValues()
    {
        Assert.Equal(
            UiMetaDataBatch16Catalog.PersistenceEntries.Count,
            UiMetaDataBatch16Catalog.PersistenceEntries.Select(e => e.AssetName).Distinct(StringComparer.Ordinal).Count());

        UiMetaDataBatch16PersistenceEntry headgear = Assert.Single(
            UiMetaDataBatch16Catalog.PersistenceEntries,
            e => e.AssetName == "DA_Persistence_PurchasableOffer_Skin_VoyagerHeadgear");
        Assert.Equal("Online.PurchasableOffer.Skin.VoyagerHeadgear", headgear.IdentifierTagName);
        Assert.Equal(984139299, headgear.AssetId);

        UiMetaDataBatch16PersistenceEntry bundle = Assert.Single(
            UiMetaDataBatch16Catalog.PersistenceEntries,
            e => e.AssetName == "DA_Persistence_PurchasableOffer_SkinBundle_RecruitRedBlueGreen");
        Assert.Equal("Online.PurchasableOffer.SkinBundle.Recruit.RedBlueGreen", bundle.IdentifierTagName);
        Assert.Equal(-1223068887, bundle.AssetId);
    }

    [Fact]
    public void OfferEntries_PreserveNullImportsAndDevelopmentAvailability()
    {
        foreach (UiMetaDataBatch16OfferEntry entry in UiMetaDataBatch16Catalog.OfferEntries)
        {
            Assert.Null(entry.PersistenceDataAsset);
            Assert.Equal(2, entry.DevelopmentAvailability);
        }
    }

    [Fact]
    public void UiOfferEntries_PreserveOfferTypesAndNullUnresolvedFields()
    {
        foreach (UiMetaDataBatch16UiOfferEntry entry in UiMetaDataBatch16Catalog.UiOfferEntries)
        {
            Assert.Null(entry.PersistenceDataAsset);
            Assert.NotNull(entry.OfferTitle);
            Assert.Null(entry.OfferTitle.Source);
            Assert.Equal("StringTableEntry", entry.OfferTitle.History);
            Assert.Equal("/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", entry.OfferTitle.Namespace);
            Assert.NotNull(entry.OfferImagePath);
        }

        Assert.Equal(8, UiMetaDataBatch16Catalog.UiOfferEntries.Count(e => e.OfferType == 1));
        UiMetaDataBatch16UiOfferEntry rbg = Assert.Single(
            UiMetaDataBatch16Catalog.UiOfferEntries,
            e => e.OfferType == 2);
        Assert.Equal("DA_UIMetaData_PurchasableOffer_SkinBundle_RecruitRedBlueGreen", rbg.AssetName);
        Assert.Equal("ID_PURCHASABLE_SKINBUNDLE_RECRUIT_REDBLUEGREEN", rbg.OfferTitle?.Key);
    }

    [Fact]
    public void UndecodedExports_PreserveNullProperties()
    {
        foreach (UiMetaDataBatch16UndecodedExportEntry entry in UiMetaDataBatch16Catalog.UndecodedExports)
        {
            Assert.Equal(14, entry.SerialSize);
            Assert.Equal("error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", entry.SchemaStatus);
            Assert.Null(entry.Properties);
        }
    }
}
