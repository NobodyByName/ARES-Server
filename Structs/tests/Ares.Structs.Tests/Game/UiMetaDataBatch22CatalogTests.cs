using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

public sealed class UiMetaDataBatch22CatalogTests
{
    [Fact]
    public void CatalogCounts_MatchExtractedBatch()
    {
        Assert.Equal(25, UiMetaDataBatch22Catalog.PackageCount);
        Assert.Equal(36, UiMetaDataBatch22Catalog.ExportCount);
        Assert.Equal(25, UiMetaDataBatch22Catalog.CompleteExportCount);
        Assert.Equal(11, UiMetaDataBatch22Catalog.UndecodedExportCount);
        Assert.Equal(6, UiMetaDataBatch22Catalog.PersistenceEntries.Count);
        Assert.Equal(8, UiMetaDataBatch22Catalog.OfferEntries.Count);
        Assert.Equal(11, UiMetaDataBatch22Catalog.UiOfferEntries.Count);
        Assert.Equal(11, UiMetaDataBatch22Catalog.UndecodedExports.Count);
    }

    [Fact]
    public void PersistenceEntries_HaveUniqueNamesAndExactSampleValues()
    {
        Assert.Equal(
            UiMetaDataBatch22Catalog.PersistenceEntries.Count,
            UiMetaDataBatch22Catalog.PersistenceEntries.Select(e => e.AssetName).Distinct(StringComparer.Ordinal).Count());

        UiMetaDataBatch22PersistenceEntry theVest = Assert.Single(
            UiMetaDataBatch22Catalog.PersistenceEntries,
            e => e.AssetName == "DA_Persistence_PurchasableOffer_Skin_TheVestOutfit_01");
        Assert.Equal("Online.PurchasableOffer.Skin.TheVest", theVest.IdentifierTagName);
        Assert.Equal(-757594955, theVest.AssetId);

        UiMetaDataBatch22PersistenceEntry scout1 = Assert.Single(
            UiMetaDataBatch22Catalog.PersistenceEntries,
            e => e.AssetName == "DA_Persistence_PurchasableOffer_Skin_Backpack_Scout1");
        Assert.Equal("Online.PurchasableOffer.Skin.Backpack.Scout.Scout1", scout1.IdentifierTagName);
        Assert.Equal(2078678337, scout1.AssetId);
    }

    [Fact]
    public void OfferEntries_PreserveNullImportsAndDevelopmentAvailability()
    {
        foreach (UiMetaDataBatch22OfferEntry entry in UiMetaDataBatch22Catalog.OfferEntries)
        {
            Assert.Null(entry.PersistenceDataAsset);
            Assert.Equal(2, entry.DevelopmentAvailability);
        }
    }

    [Fact]
    public void UiOfferEntries_PreserveOfferTypeAndNullUnresolvedFields()
    {
        foreach (UiMetaDataBatch22UiOfferEntry entry in UiMetaDataBatch22Catalog.UiOfferEntries)
        {
            Assert.Null(entry.PersistenceDataAsset);
            Assert.NotNull(entry.OfferTitle);
            Assert.Null(entry.OfferTitle.Source);
            Assert.Equal("StringTableEntry", entry.OfferTitle.History);
            Assert.Equal("/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", entry.OfferTitle.Namespace);
            Assert.NotNull(entry.OfferImagePath);
            Assert.Equal(1, entry.OfferType);
        }

        UiMetaDataBatch22UiOfferEntry theKid4 = Assert.Single(
            UiMetaDataBatch22Catalog.UiOfferEntries,
            e => e.AssetName == "DA_UIMetaData_PurchasableOffer_Skin_TheKidOutfit_04");
        Assert.Equal("ID_PURCHASABLEOFFER_SKIN_THEKID_4", theKid4.OfferTitle?.Key);
        Assert.Equal("/Game/Pioneer/UI/Assets/Images/Battlepass/Skins/TheKid_YellowGraffiti.TheKid_YellowGraffiti", theKid4.OfferImagePath);

        UiMetaDataBatch22UiOfferEntry scout1 = Assert.Single(
            UiMetaDataBatch22Catalog.UiOfferEntries,
            e => e.AssetName == "DA_UIMetaData_PurchasableOffer_Skin_Backpack_Scout1");
        Assert.Equal("ID_PURCHASABLEOFFER_SKIN_BACKPACK_SCOUT", scout1.OfferTitle?.Key);
        Assert.Equal("/Game/Pioneer/Items/Characters/Skins/BackpackContainer/Scout/T_UI_BackpackContainer_Scout.T_UI_BackpackContainer_Scout", scout1.OfferImagePath);
    }

    [Fact]
    public void UndecodedExports_PreserveNullProperties()
    {
        foreach (UiMetaDataBatch22UndecodedExportEntry entry in UiMetaDataBatch22Catalog.UndecodedExports)
        {
            Assert.Equal(14, entry.SerialSize);
            Assert.Equal("error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", entry.SchemaStatus);
            Assert.Null(entry.Properties);
        }
    }
}
