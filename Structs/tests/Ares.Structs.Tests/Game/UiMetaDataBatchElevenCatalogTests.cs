using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

public sealed class UiMetaDataBatchElevenCatalogTests
{
    [Fact]
    public void CountsMatchExtractedBatch()
    {
        Assert.Equal(9, UiMetaDataBatchElevenCatalog.PurchasableOfferPersistences.Length);
        Assert.Equal(8, UiMetaDataBatchElevenCatalog.PurchasableOffers.Length);
        Assert.Equal(8, UiMetaDataBatchElevenCatalog.PurchasableOfferMetaDataItems.Length);
    }

    [Fact]
    public void OuterErrorsAndUnresolvedReferencesRemainNull()
    {
        Assert.All(UiMetaDataBatchElevenCatalog.PurchasableOffers, item =>
        {
            Assert.Null(item.PersistenceDataAssetPath);
            Assert.Equal(2, item.DevelopmentAvailability);
        });

        Assert.All(UiMetaDataBatchElevenCatalog.PurchasableOfferMetaDataItems, item =>
        {
            Assert.Equal(UiMetaDataBatchElevenCatalog.UiMetaDataSchemaError, item.OuterSchemaStatus);
            Assert.Null(item.OuterProperties);
            Assert.Null(item.PersistenceDataAssetPath);
            Assert.StartsWith("DA_UIMetadata_", item.AssetName, StringComparison.Ordinal);
            Assert.NotNull(item.OfferTitle);
            Assert.Null(item.OfferTitle.Source);
            Assert.Equal(1, item.OfferType);
        });
    }

    [Fact]
    public void KeyVerbatimAssetNamesQuirksAndNullImagesArePreserved()
    {
        UiMetaDataBatch11PurchasableOfferPersistenceItem hiking = Assert.Single(UiMetaDataBatchElevenCatalog.PurchasableOfferPersistences, static x => x.AssetName == "DA_Persistence_PurchasableOffer_Skin_BattlepassHikingGreenBackpack");
        Assert.Equal("Online.PurchasableOffer.Skin.BattlepassHikingGreenBackpack", hiking.IdentifierTag);
        Assert.Equal(-1611129026, hiking.AssetId);

        UiMetaDataBatch11PurchasableOfferPersistenceItem fuelCan = Assert.Single(UiMetaDataBatchElevenCatalog.PurchasableOfferPersistences, static x => x.AssetName == "DA_Persistence_PurchasableOffer_Skin_FuelCan");
        Assert.Equal("Online.PurchasableOffer.Skin.FuelCan", fuelCan.IdentifierTag);
        Assert.Equal(76911577, fuelCan.AssetId);

        UiMetaDataBatch11PurchasableOfferMetaDataItem boneSaw = Assert.Single(UiMetaDataBatchElevenCatalog.PurchasableOfferMetaDataItems, static x => x.AssetName == "DA_UIMetadata_PurchasableOffer_Skin_BoneSaw_Charm");
        Assert.Null(boneSaw.OfferImagePath);

        UiMetaDataBatch11PurchasableOfferMetaDataItem firstAid = Assert.Single(UiMetaDataBatchElevenCatalog.PurchasableOfferMetaDataItems, static x => x.AssetName == "DA_UIMetadata_PurchasableOffer_Skin_FirstAidKit_Attachment");
        Assert.Null(firstAid.OfferImagePath);

        UiMetaDataBatch11PurchasableOfferMetaDataItem face20 = Assert.Single(UiMetaDataBatchElevenCatalog.PurchasableOfferMetaDataItems, static x => x.AssetName == "DA_UIMetadata_PurchasableOffer_Skin_Face20");
        Assert.Equal("ID_CHARACTERCUSTOMIZATIONOPTIONS_FACE_18", face20.OfferTitle?.Key);

        UiMetaDataBatch11PurchasableOfferMetaDataItem bandaid = Assert.Single(UiMetaDataBatchElevenCatalog.PurchasableOfferMetaDataItems, static x => x.AssetName == "DA_UIMetadata_PurchasableOffer_Skin_FaceBandaid");
        Assert.Equal("/Game/Pioneer/UI/Assets/Images/Battlepass/Skins/PuchasableOffer_Ryder_BandaidCheek_1-1.PuchasableOffer_Ryder_BandaidCheek_1-1", bandaid.OfferImagePath);
    }
}
