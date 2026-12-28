using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

public sealed class UiMetaDataBatchNineCatalogTests
{
    [Fact]
    public void CountsMatchExtractedBatch()
    {
        Assert.Equal(8, UiMetaDataBatchNineCatalog.PurchasableOfferPersistences.Length);
        Assert.Equal(9, UiMetaDataBatchNineCatalog.PurchasableOffers.Length);
        Assert.Equal(8, UiMetaDataBatchNineCatalog.PurchasableOfferMetaDataItems.Length);
    }

    [Fact]
    public void OuterErrorsAndUnresolvedReferencesRemainNull()
    {
        Assert.All(UiMetaDataBatchNineCatalog.PurchasableOffers, item =>
        {
            Assert.Null(item.PersistenceDataAssetPath);
            Assert.Equal(2, item.DevelopmentAvailability);
        });

        Assert.All(UiMetaDataBatchNineCatalog.PurchasableOfferMetaDataItems, item =>
        {
            Assert.Equal(UiMetaDataBatchNineCatalog.UiMetaDataSchemaError, item.OuterSchemaStatus);
            Assert.Null(item.OuterProperties);
            Assert.Null(item.PersistenceDataAssetPath);
            Assert.StartsWith("DA_UIMetadata_", item.AssetName, StringComparison.Ordinal);
            Assert.NotNull(item.OfferTitle);
            Assert.Equal("/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", item.OfferTitle.Namespace);
            Assert.Null(item.OfferTitle.Source);
            Assert.Equal("/Game/Pioneer/UI/Assets/Images/Battlepass/Crates/T_UI_Deck_Crate_Generic_1x1.T_UI_Deck_Crate_Generic_1x1", item.OfferImagePath);
            Assert.Equal(5, item.OfferType);
        });
    }

    [Fact]
    public void KeyVerbatimAssetNamesAndTagsArePreserved()
    {
        UiMetaDataBatch9PurchasableOfferPersistenceItem improv = Assert.Single(UiMetaDataBatchNineCatalog.PurchasableOfferPersistences, static x => x.AssetName == "DA_Persistence_PurchasableOffer_ItemPackage_ImprovisationPack");
        Assert.Equal("Online.PurchasableOffer.ItemPackage.ImprovisationPack", improv.IdentifierTag);
        Assert.Equal(-1166445323, improv.AssetId);

        UiMetaDataBatch9PurchasableOfferPersistenceItem scout = Assert.Single(UiMetaDataBatchNineCatalog.PurchasableOfferPersistences, static x => x.AssetName == "DA_Persistence_PurchasableOffer_ItemPackage_ScoutBundle");
        Assert.Equal("Online.PurchasableOffer.ItemPackage.ScoutBundle", scout.IdentifierTag);
        Assert.Equal(1593193587, scout.AssetId);

        UiMetaDataBatch9PurchasableOfferMetaDataItem goalieMeta = Assert.Single(UiMetaDataBatchNineCatalog.PurchasableOfferMetaDataItems, static x => x.AssetName == "DA_UIMetadata_PurchasableOffer_ItemPackage_GoalieBundle");
        Assert.Equal("ID_PURCHASABLE_ITEMBUNDLE_PROTECTION", goalieMeta.OfferTitle?.Key);

        UiMetaDataBatch9PurchasableOfferMetaDataItem lootInPeaceMeta = Assert.Single(UiMetaDataBatchNineCatalog.PurchasableOfferMetaDataItems, static x => x.AssetName == "DA_UIMetadata_PurchasableOffer_ItemPackage_LootInPeaceBundle");
        Assert.Equal("ID_PURCHASABLE_ITEMBUNDLE_PROTECTION", lootInPeaceMeta.OfferTitle?.Key);

        UiMetaDataBatch9PurchasableOfferMetaDataItem partyMeta = Assert.Single(UiMetaDataBatchNineCatalog.PurchasableOfferMetaDataItems, static x => x.AssetName == "DA_UIMetadata_PurchasableOffer_ItemPackage_PartyBundle");
        Assert.Equal("ID_PURCHASABLE_ITEMBUNDLE_MAYHEM", partyMeta.OfferTitle?.Key);

        UiMetaDataBatch9PurchasableOfferMetaDataItem rockerMeta = Assert.Single(UiMetaDataBatchNineCatalog.PurchasableOfferMetaDataItems, static x => x.AssetName == "DA_UIMetadata_PurchasableOffer_ItemPackage_RockerBundle");
        Assert.Equal("ID_PURCHASABLE_ITEMBUNDLE_PYROJAMPACK", rockerMeta.OfferTitle?.Key);
    }
}
