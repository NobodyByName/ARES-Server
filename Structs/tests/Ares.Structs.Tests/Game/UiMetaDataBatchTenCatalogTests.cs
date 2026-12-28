using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

public sealed class UiMetaDataBatchTenCatalogTests
{
    [Fact]
    public void CountsMatchExtractedBatch()
    {
        Assert.Equal(8, UiMetaDataBatchTenCatalog.PurchasableOfferPersistences.Length);
        Assert.Equal(8, UiMetaDataBatchTenCatalog.PurchasableOffers.Length);
        Assert.Equal(9, UiMetaDataBatchTenCatalog.PurchasableOfferMetaDataItems.Length);
    }

    [Fact]
    public void OuterErrorsAndUnresolvedReferencesRemainNull()
    {
        Assert.All(UiMetaDataBatchTenCatalog.PurchasableOffers, item =>
        {
            Assert.Null(item.PersistenceDataAssetPath);
            Assert.Equal(2, item.DevelopmentAvailability);
        });

        Assert.All(UiMetaDataBatchTenCatalog.PurchasableOfferMetaDataItems, item =>
        {
            Assert.Equal(UiMetaDataBatchTenCatalog.UiMetaDataSchemaError, item.OuterSchemaStatus);
            Assert.Null(item.OuterProperties);
            Assert.Null(item.PersistenceDataAssetPath);
            Assert.NotNull(item.OfferTitle);
            Assert.Null(item.OfferTitle.Source);
            Assert.NotNull(item.OfferImagePath);
        });
    }

    [Fact]
    public void KeyVerbatimAssetNamesTagsAndOfferTypesArePreserved()
    {
        UiMetaDataBatch10PurchasableOfferMetaDataItem scoutMeta = Assert.Single(UiMetaDataBatchTenCatalog.PurchasableOfferMetaDataItems, static x => x.AssetName == "DA_UIMetadata_PurchasableOffer_ItemPackage_ScoutBundle");
        Assert.Equal(5, scoutMeta.OfferType);
        Assert.Equal("ID_PURCHASABLE_ITEMBUNDLE_SCOUT", scoutMeta.OfferTitle?.Key);

        UiMetaDataBatch10PurchasableOfferMetaDataItem skeletonMeta = Assert.Single(UiMetaDataBatchTenCatalog.PurchasableOfferMetaDataItems, static x => x.AssetName == "DA_UIMetadata_PurchasableOffer_ItemPackage_SkeletonKeyBundle");
        Assert.Equal(5, skeletonMeta.OfferType);

        UiMetaDataBatch10PurchasableOfferMetaDataItem emoteFistsMeta = Assert.Single(UiMetaDataBatchTenCatalog.PurchasableOfferMetaDataItems, static x => x.AssetName == "DA_UIMetadata_PurchasableOffer_Misc_EmoteFists");
        Assert.Null(emoteFistsMeta.OfferType);
        Assert.Equal("ID_EMOTES_FISTSHAKES_00", emoteFistsMeta.OfferTitle?.Key);

        UiMetaDataBatch10PurchasableOfferMetaDataItem mobilityMeta = Assert.Single(UiMetaDataBatchTenCatalog.PurchasableOfferMetaDataItems, static x => x.AssetName == "DA_UIMetadata_PurchasableOffer_Misc_MobilityBundle");
        Assert.Null(mobilityMeta.OfferType);
        Assert.Equal("ID_PURCHASABLE_ITEMBUNDLE_FASTPHANTOMPACK", mobilityMeta.OfferTitle?.Key);

        UiMetaDataBatch10PurchasableOfferPersistenceItem tokens50 = Assert.Single(UiMetaDataBatchTenCatalog.PurchasableOfferPersistences, static x => x.AssetName == "DA_Persistence_PurchasableOffer_Skin_RaiderTokens50");
        Assert.Equal("Online.PurchasableOffer.Skin.RaiderTokens50", tokens50.IdentifierTag);
        Assert.Equal(1812852769, tokens50.AssetId);

        UiMetaDataBatch10PurchasableOfferMetaDataItem tokens50Meta = Assert.Single(UiMetaDataBatchTenCatalog.PurchasableOfferMetaDataItems, static x => x.AssetName == "DA_UIMetadata_PurchasableOffer_Skin_RaiderTokens50");
        Assert.Equal(4, tokens50Meta.OfferType);

        UiMetaDataBatch10PurchasableOfferMetaDataItem backpackMeta = Assert.Single(UiMetaDataBatchTenCatalog.PurchasableOfferMetaDataItems, static x => x.AssetName == "DA_UIMetadata_PurchasableOffer_Skin_BattlePassScoutBackpack");
        Assert.Equal(1, backpackMeta.OfferType);
        Assert.Equal("ID_PURCHASABLEOFFER_SKIN_BACKPACK_SCOUT", backpackMeta.OfferTitle?.Key);
    }
}
