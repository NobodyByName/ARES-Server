using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

public sealed class UiMetaDataBatch21CatalogTests
{
    [Fact]
    public void CatalogCounts_MatchExtractedBatch()
    {
        Assert.Equal(25, UiMetaDataBatch21Catalog.PackageCount);
        Assert.Equal(32, UiMetaDataBatch21Catalog.ExportCount);
        Assert.Equal(25, UiMetaDataBatch21Catalog.CompleteExportCount);
        Assert.Equal(7, UiMetaDataBatch21Catalog.UndecodedExportCount);
        Assert.Equal(8, UiMetaDataBatch21Catalog.PersistenceEntries.Count);
        Assert.Equal(10, UiMetaDataBatch21Catalog.OfferEntries.Count);
        Assert.Equal(7, UiMetaDataBatch21Catalog.UiOfferEntries.Count);
        Assert.Equal(7, UiMetaDataBatch21Catalog.UndecodedExports.Count);
    }

    [Fact]
    public void PersistenceEntries_HaveUniqueNamesAndExactSampleValues()
    {
        Assert.Equal(
            UiMetaDataBatch21Catalog.PersistenceEntries.Count,
            UiMetaDataBatch21Catalog.PersistenceEntries.Select(e => e.AssetName).Distinct(StringComparer.Ordinal).Count());

        UiMetaDataBatch21PersistenceEntry lemans5 = Assert.Single(
            UiMetaDataBatch21Catalog.PersistenceEntries,
            e => e.AssetName == "DA_Persistence_PurchasableOffer_Skin_Lemans_05");
        Assert.Equal("Online.PurchasableOffer.Skin.Lemans.Lemans5", lemans5.IdentifierTagName);
        Assert.Equal(503253597, lemans5.AssetId);

        UiMetaDataBatch21PersistenceEntry scout = Assert.Single(
            UiMetaDataBatch21Catalog.PersistenceEntries,
            e => e.AssetName == "DA_Persistence_PurchasableOffer_Skin_ScoutBackpack");
        Assert.Equal("Online.PurchasableOffer.Skin.ScoutBackpack", scout.IdentifierTagName);
        Assert.Equal(-1577772193, scout.AssetId);

        UiMetaDataBatch21PersistenceEntry theKid5 = Assert.Single(
            UiMetaDataBatch21Catalog.PersistenceEntries,
            e => e.AssetName == "DA_Persistence_PurchasableOffer_Skin_TheKidOutfit_05");
        Assert.Equal("Online.PurchasableOffer.Skin.TheKid.TheKid5", theKid5.IdentifierTagName);
        Assert.Equal(-1855010401, theKid5.AssetId);
    }

    [Fact]
    public void OfferEntries_PreserveNullImportsAndDevelopmentAvailability()
    {
        foreach (UiMetaDataBatch21OfferEntry entry in UiMetaDataBatch21Catalog.OfferEntries)
        {
            Assert.Null(entry.PersistenceDataAsset);
            Assert.Equal(2, entry.DevelopmentAvailability);
        }
    }

    [Fact]
    public void UiOfferEntries_PreserveNamespacesOfferTypeAndNullUnresolvedFields()
    {
        foreach (UiMetaDataBatch21UiOfferEntry entry in UiMetaDataBatch21Catalog.UiOfferEntries)
        {
            Assert.Null(entry.PersistenceDataAsset);
            Assert.NotNull(entry.OfferTitle);
            Assert.Null(entry.OfferTitle.Source);
            Assert.Equal("StringTableEntry", entry.OfferTitle.History);
            Assert.NotNull(entry.OfferImagePath);
            Assert.Equal(1, entry.OfferType);
        }

        UiMetaDataBatch21UiOfferEntry lemans = Assert.Single(
            UiMetaDataBatch21Catalog.UiOfferEntries,
            e => e.AssetName == "DA_UIMetaData_PurchasableOffer_Skin_Lemans");
        Assert.Equal("/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", lemans.OfferTitle?.Namespace);
        Assert.Equal("ID_PURCHASABLE_SKIN_LEMANS", lemans.OfferTitle?.Key);

        UiMetaDataBatch21UiOfferEntry lemans2 = Assert.Single(
            UiMetaDataBatch21Catalog.UiOfferEntries,
            e => e.AssetName == "DA_UIMetaData_PurchasableOffer_Skin_Lemans_02");
        Assert.Equal("/Game/Pioneer/UI/Localization/ST_CharacterSkins.ST_CharacterSkins", lemans2.OfferTitle?.Namespace);
        Assert.Equal("ID_PLAYERSKIN_LEMANS", lemans2.OfferTitle?.Key);

        UiMetaDataBatch21UiOfferEntry scout = Assert.Single(
            UiMetaDataBatch21Catalog.UiOfferEntries,
            e => e.AssetName == "DA_UIMetaData_PurchasableOffer_Skin_ScoutBackpack");
        Assert.Equal("/Game/Pioneer/Items/Characters/Skins/BackpackContainer/Scout/T_UI_BackpackContainer_Scout.T_UI_BackpackContainer_Scout", scout.OfferImagePath);
    }

    [Fact]
    public void UndecodedExports_PreserveNullProperties()
    {
        foreach (UiMetaDataBatch21UndecodedExportEntry entry in UiMetaDataBatch21Catalog.UndecodedExports)
        {
            Assert.Equal(14, entry.SerialSize);
            Assert.Equal("error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", entry.SchemaStatus);
            Assert.Null(entry.Properties);
        }
    }
}
