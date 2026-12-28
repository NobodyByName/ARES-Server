using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

public sealed class UiMetaDataBatchFourCatalogTests
{
    [Fact]
    public void CountsMatchExtractedBatch()
    {
        Assert.Equal(3, UiMetaDataBatchFourCatalog.InventoryFilters.Length);
        Assert.Equal(7, UiMetaDataBatchFourCatalog.PlayerCardNavigationListItems.Length);
        Assert.Equal(5, UiMetaDataBatchFourCatalog.PurchasableOfferPersistences.Length);
        Assert.Equal(5, UiMetaDataBatchFourCatalog.PurchasableOffers.Length);
        Assert.Equal(5, UiMetaDataBatchFourCatalog.PurchasableOfferMetaDataItems.Length);
    }

    [Fact]
    public void OuterErrorsAndUnresolvedReferencesRemainNull()
    {
        Assert.All(UiMetaDataBatchFourCatalog.InventoryFilters, item =>
        {
            Assert.Equal(UiMetaDataBatchFourCatalog.UiMetaDataSchemaError, item.OuterSchemaStatus);
            Assert.Null(item.OuterProperties);
            Assert.NotNull(item.DisplayName);
            Assert.Null(item.DisplayName.Source);
            Assert.NotNull(item.IconPath);
            Assert.NotNull(item.FilterQuery);
        });

        Assert.All(UiMetaDataBatchFourCatalog.PlayerCardNavigationListItems, item =>
        {
            Assert.Equal(UiMetaDataBatchFourCatalog.UiMetaDataSchemaError, item.OuterSchemaStatus);
            Assert.Null(item.OuterProperties);
            Assert.NotNull(item.DisplayName);
            Assert.Null(item.DisplayName.Source);
            Assert.NotNull(item.IconPath);
        });

        Assert.All(UiMetaDataBatchFourCatalog.PurchasableOffers, item =>
        {
            Assert.Null(item.PersistenceDataAssetPath);
            Assert.Equal(2, item.DevelopmentAvailability);
        });

        Assert.All(UiMetaDataBatchFourCatalog.PurchasableOfferMetaDataItems, item =>
        {
            Assert.Equal(UiMetaDataBatchFourCatalog.UiMetaDataSchemaError, item.OuterSchemaStatus);
            Assert.Null(item.OuterProperties);
            Assert.Null(item.PersistenceDataAssetPath);
            Assert.NotNull(item.OfferTitle);
            Assert.Null(item.OfferTitle.Source);
            Assert.NotNull(item.OfferImagePath);
        });
    }

    [Fact]
    public void KeyVerbatimAssetNamesAndValuesArePreserved()
    {
        UiMetaDataBatch4InventoryFilterItem tables = Assert.Single(UiMetaDataBatchFourCatalog.InventoryFilters, static x => x.AssetName == "DA_UIMetaData_InventoryFilter_Tables");
        Assert.Equal("UI.Inventory.CategoryFilter.Furniture.Tables", tables.InventoryFilterTag);
        Assert.Equal("ID_OUTPOST_FURNITURE_TABLES", tables.DisplayName?.Key);
        Assert.Equal("/Game/Pioneer/UI/Assets/ItemCategories/T_UI_Category_Table.T_UI_Category_Table", tables.IconPath);

        UiMetaDataBatch4PurchasableOfferItem raiderLargeOffer = Assert.Single(UiMetaDataBatchFourCatalog.PurchasableOffers, static x => x.AssetName == "DA_PurchasableOffer_RaiderTokensLarge");
        Assert.Null(raiderLargeOffer.PersistenceDataAssetPath);
        Assert.Equal(2, raiderLargeOffer.DevelopmentAvailability);

        UiMetaDataBatch4PurchasableOfferItem emoteOffer = Assert.Single(UiMetaDataBatchFourCatalog.PurchasableOffers, static x => x.AssetName == "DA_PurchasableOffer_EmoteISeeYou");
        Assert.Null(emoteOffer.PersistenceDataAssetPath);
        Assert.Equal(2, emoteOffer.DevelopmentAvailability);

        UiMetaDataBatch4PurchasableOfferPersistenceItem emotePersistence = Assert.Single(UiMetaDataBatchFourCatalog.PurchasableOfferPersistences, static x => x.AssetName == "DA_Persistence_PurchasableOffer_Emote_EmoteISeeYou");
        Assert.Equal("Online.PurchasableOffer.emote.EmoteISeeYou", emotePersistence.IdentifierTag);
        Assert.Equal(-964590393, emotePersistence.AssetId);

        UiMetaDataBatch4PurchasableOfferMetaDataItem emoteMeta = Assert.Single(UiMetaDataBatchFourCatalog.PurchasableOfferMetaDataItems, static x => x.AssetName == "DA_UIMetadata_PurchasableOffer_Emote_EmoteISeeYou");
        Assert.Null(emoteMeta.OfferType);
        Assert.Equal("ID_EMOTES_ISEEYOU", emoteMeta.OfferTitle?.Key);

        UiMetaDataBatch4PurchasableOfferMetaDataItem hardMeta = Assert.Single(UiMetaDataBatchFourCatalog.PurchasableOfferMetaDataItems, static x => x.AssetName == "DA_UIMetaData_PurchasableOffer_Currency_Hard");
        Assert.Equal(4, hardMeta.OfferType);
        Assert.Equal("ID_PURCHASABLE_CURRENCY_HARD", hardMeta.OfferTitle?.Key);
    }
}
