using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

public sealed class UiMetaDataBatchEightCatalogTests
{
    [Fact]
    public void CountsMatchExtractedBatch()
    {
        Assert.Equal(9, UiMetaDataBatchEightCatalog.PurchasableOfferPersistences.Length);
        Assert.Equal(8, UiMetaDataBatchEightCatalog.PurchasableOffers.Length);
        Assert.Equal(8, UiMetaDataBatchEightCatalog.PurchasableOfferMetaDataItems.Length);
    }

    [Fact]
    public void OuterErrorsAndUnresolvedReferencesRemainNull()
    {
        Assert.All(UiMetaDataBatchEightCatalog.PurchasableOffers, item =>
        {
            Assert.Null(item.PersistenceDataAssetPath);
            Assert.Equal(2, item.DevelopmentAvailability);
        });

        Assert.All(UiMetaDataBatchEightCatalog.PurchasableOfferMetaDataItems, item =>
        {
            Assert.Equal(UiMetaDataBatchEightCatalog.UiMetaDataSchemaError, item.OuterSchemaStatus);
            Assert.Null(item.OuterProperties);
            Assert.Null(item.PersistenceDataAssetPath);
            Assert.NotNull(item.OfferTitle);
            Assert.Null(item.OfferTitle.Source);
            Assert.NotNull(item.OfferImagePath);
            Assert.Equal(5, item.OfferType);
        });
    }

    [Fact]
    public void KeyVerbatimAssetNamesAndTagsArePreserved()
    {
        UiMetaDataBatch8PurchasableOfferPersistenceItem torrente = Assert.Single(UiMetaDataBatchEightCatalog.PurchasableOfferPersistences, static x => x.AssetName == "DA_Persistence_PurchasableOffer_ItemBundle_TorrenteRecipePackage_01");
        Assert.Equal("Online.PurchasableOffer.ItemBundle.TorrenteRecipePackage", torrente.IdentifierTag);
        Assert.Equal(-1482798098, torrente.AssetId);

        UiMetaDataBatch8PurchasableOfferPersistenceItem weaponMod = Assert.Single(UiMetaDataBatchEightCatalog.PurchasableOfferPersistences, static x => x.AssetName == "DA_Persistence_PurchasableOffer_ItemBundle_WeaponModCraftingPackage_01");
        Assert.Equal("Online.PurchasableOffer.ItemBundle.WeaponsModCraftingPackage", weaponMod.IdentifierTag);
        Assert.Equal(1878570851, weaponMod.AssetId);

        UiMetaDataBatch8PurchasableOfferItem weaponModOffer = Assert.Single(UiMetaDataBatchEightCatalog.PurchasableOffers, static x => x.AssetName == "DA_PurchasableOffer_ItemBundle_WeaponModCrafting_01");
        Assert.Null(weaponModOffer.PersistenceDataAssetPath);
        Assert.Equal(2, weaponModOffer.DevelopmentAvailability);

        UiMetaDataBatch8PurchasableOfferMetaDataItem arcHunterMeta = Assert.Single(UiMetaDataBatchEightCatalog.PurchasableOfferMetaDataItems, static x => x.AssetName == "DA_UIMetadata_PurchasableOffer_ItemPackage_ARCHunterPack");
        Assert.Equal("ID_PURCHASABLE_ITEMBUNDLE_ARCHUNTER", arcHunterMeta.OfferTitle?.Key);
        Assert.Equal(5, arcHunterMeta.OfferType);

        UiMetaDataBatch8PurchasableOfferPersistenceItem goalie = Assert.Single(UiMetaDataBatchEightCatalog.PurchasableOfferPersistences, static x => x.AssetName == "DA_Persistence_PurchasableOffer_ItemPackage_GoalieBundle");
        Assert.Equal("Online.PurchasableOffer.ItemPackage.GoalieBundle", goalie.IdentifierTag);
        Assert.Equal(1258548330, goalie.AssetId);
    }
}
