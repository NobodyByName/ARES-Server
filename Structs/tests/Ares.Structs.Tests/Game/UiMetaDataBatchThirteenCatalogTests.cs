using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

public sealed class UiMetaDataBatchThirteenCatalogTests
{
    [Fact]
    public void CountsMatchExtractedBatch()
    {
        Assert.Equal(8, UiMetaDataBatchThirteenCatalog.PurchasableOfferPersistences.Length);
        Assert.Equal(8, UiMetaDataBatchThirteenCatalog.PurchasableOffers.Length);
        Assert.Equal(9, UiMetaDataBatchThirteenCatalog.PurchasableOfferMetaDataItems.Length);
    }

    [Fact]
    public void OuterErrorsAndUnresolvedReferencesRemainNull()
    {
        Assert.All(UiMetaDataBatchThirteenCatalog.PurchasableOffers, item =>
        {
            Assert.Null(item.PersistenceDataAssetPath);
            Assert.Equal(2, item.DevelopmentAvailability);
        });

        Assert.All(UiMetaDataBatchThirteenCatalog.PurchasableOfferMetaDataItems, item =>
        {
            Assert.Equal(UiMetaDataBatchThirteenCatalog.UiMetaDataSchemaError, item.OuterSchemaStatus);
            Assert.Null(item.OuterProperties);
            Assert.Null(item.PersistenceDataAssetPath);
            Assert.StartsWith("DA_UIMetadata_", item.AssetName, StringComparison.Ordinal);
            Assert.NotNull(item.OfferTitle);
            Assert.Null(item.OfferTitle.Source);
            Assert.NotNull(item.OfferImagePath);
            Assert.Equal(1, item.OfferType);
        });
    }

    [Fact]
    public void KeyVerbatimAssetNamesAndQuirksArePreserved()
    {
        UiMetaDataBatch13PurchasableOfferPersistenceItem lizzardPers = Assert.Single(UiMetaDataBatchThirteenCatalog.PurchasableOfferPersistences, static x => x.AssetName == "DA_Persistence_PurchasableOffer_Skin_LizzardBackpackCharm");
        Assert.Equal("Online.PurchasableOffer.Skin.LizzardBackpackCharm", lizzardPers.IdentifierTag);
        Assert.Equal(-1873499377, lizzardPers.AssetId);

        UiMetaDataBatch13PurchasableOfferMetaDataItem lizzardMeta = Assert.Single(UiMetaDataBatchThirteenCatalog.PurchasableOfferMetaDataItems, static x => x.AssetName == "DA_UIMetadata_PurchasableOffer_Skin_LizzardBackpackCharm");
        Assert.Equal("ID_CUSTOMIZATION_CHARM_TOYLIZARD", lizzardMeta.OfferTitle?.Key);
        Assert.Equal("/Game/Pioneer/Items/Salvage/Trinket_FoodWrapper/T_UI_Icon_FoodWrapper.T_UI_Icon_FoodWrapper", lizzardMeta.OfferImagePath);

        UiMetaDataBatch13PurchasableOfferMetaDataItem hardcaseMeta = Assert.Single(UiMetaDataBatchThirteenCatalog.PurchasableOfferMetaDataItems, static x => x.AssetName == "DA_UIMetadata_PurchasableOffer_Skin_HardcaseBackpackGreen");
        Assert.Equal("/Game/Pioneer/UI/Assets/Images/Battlepass/Backpacks/PurchasableOffers_Voyager_Backpack_1-2.PurchasableOffers_Voyager_Backpack_1-2", hardcaseMeta.OfferImagePath);

        UiMetaDataBatch13PurchasableOfferMetaDataItem ryderMeta = Assert.Single(UiMetaDataBatchThirteenCatalog.PurchasableOfferMetaDataItems, static x => x.AssetName == "DA_UIMetadata_PurchasableOffer_Skin_RyderBlue");
        Assert.Equal("ID_PLAYERSKIN_LEMANS", ryderMeta.OfferTitle?.Key);

        UiMetaDataBatch13PurchasableOfferPersistenceItem ryderPers = Assert.Single(UiMetaDataBatchThirteenCatalog.PurchasableOfferPersistences, static x => x.AssetName == "DA_Persistence_PurchasableOffer_Skin_RyderBlue");
        Assert.Equal(1038717444, ryderPers.AssetId);
    }
}
