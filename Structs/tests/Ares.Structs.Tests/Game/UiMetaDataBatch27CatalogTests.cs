using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

public sealed class UiMetaDataBatch27CatalogTests
{
    [Fact]
    public void CatalogCounts_MatchExtractedBatch()
    {
        Assert.Equal(25, UiMetaDataBatch27Catalog.PackageCount);
        Assert.Equal(33, UiMetaDataBatch27Catalog.ExportCount);
        Assert.Equal(25, UiMetaDataBatch27Catalog.CompleteExportCount);
        Assert.Equal(8, UiMetaDataBatch27Catalog.UndecodedExportCount);
        Assert.Equal(8, UiMetaDataBatch27Catalog.PersistenceEntries.Count);
        Assert.Equal(9, UiMetaDataBatch27Catalog.OfferEntries.Count);
        Assert.Equal(8, UiMetaDataBatch27Catalog.UiOfferEntries.Count);
        Assert.Equal(8, UiMetaDataBatch27Catalog.UndecodedExports.Count);
    }

    [Fact]
    public void PersistenceEntries_HaveUniqueNamesAndExactSampleValues()
    {
        Assert.Equal(
            UiMetaDataBatch27Catalog.PersistenceEntries.Count,
            UiMetaDataBatch27Catalog.PersistenceEntries.Select(e => e.AssetName).Distinct(StringComparer.Ordinal).Count());

        UiMetaDataBatch27PersistenceEntry craftsman = Assert.Single(
            UiMetaDataBatch27Catalog.PersistenceEntries,
            e => e.AssetName == "DA_Persistence_PurchasableOffer_StoreBundle_CraftsmanSet");
        Assert.Equal("Online.PurchasableOffer.StoreBundle.CraftsmanSet", craftsman.IdentifierTagName);
        Assert.Equal(-601902659, craftsman.AssetId);

        UiMetaDataBatch27PersistenceEntry diver = Assert.Single(
            UiMetaDataBatch27Catalog.PersistenceEntries,
            e => e.AssetName == "DA_Persistence_PurchasableOffer_StoreBundle_DiverBundleSet");
        Assert.Equal("Online.PurchasableOffer.StoreBundle.DiverBundleSet", diver.IdentifierTagName);
        Assert.Equal(1000422864, diver.AssetId);
    }

    [Fact]
    public void OfferEntries_PreserveNullImportsAndDevelopmentAvailability()
    {
        foreach (UiMetaDataBatch27OfferEntry entry in UiMetaDataBatch27Catalog.OfferEntries)
        {
            Assert.Null(entry.PersistenceDataAsset);
            Assert.Equal(2, entry.DevelopmentAvailability);
        }
    }

    [Fact]
    public void UiOfferEntries_PreserveExportNamesOfferTypeAndNullUnresolvedFields()
    {
        foreach (UiMetaDataBatch27UiOfferEntry entry in UiMetaDataBatch27Catalog.UiOfferEntries)
        {
            Assert.Null(entry.PersistenceDataAsset);
            Assert.Equal("UIPurchasableOfferMetaDataItem_0", entry.ExportName);
            Assert.NotNull(entry.OfferTitle);
            Assert.Null(entry.OfferTitle.Source);
            Assert.Equal("StringTableEntry", entry.OfferTitle.History);
            Assert.NotNull(entry.OfferImagePath);
            Assert.NotNull(entry.OfferImageThumbnailPath);
            Assert.Equal(6, entry.OfferType);
        }

        UiMetaDataBatch27UiOfferEntry curlyShort = Assert.Single(
            UiMetaDataBatch27Catalog.UiOfferEntries,
            e => e.AssetName == "DA_UIMetadata_PurchasableOffer_StoreBundle_CurlyShortHair");
        Assert.Equal("/Game/Pioneer/UI/Localization/ST_CharacterCustomizationOptions.ST_CharacterCustomizationOptions", curlyShort.OfferTitle!.Namespace);
        Assert.Null(curlyShort.OfferDescription);
        Assert.Null(curlyShort.OfferImage1x1Path);
        Assert.Null(curlyShort.OfferImage16x9Path);

        UiMetaDataBatch27UiOfferEntry mullet = Assert.Single(
            UiMetaDataBatch27Catalog.UiOfferEntries,
            e => e.AssetName == "DA_UIMetadata_PurchasableOffer_StoreBundle_CurlyShortMullet");
        Assert.Equal("/Game/Pioneer/UI/Localization/ST_Customization_Hair.ST_Customization_Hair", mullet.OfferTitle!.Namespace);
        Assert.Null(mullet.OfferDescription);

        UiMetaDataBatch27UiOfferEntry deadEye = Assert.Single(
            UiMetaDataBatch27Catalog.UiOfferEntries,
            e => e.AssetName == "DA_UIMetadata_PurchasableOffer_StoreBundle_DeadEyeSet");
        Assert.Equal("/Game/Pioneer/UI/Assets/Store_2/Bundles_Outfit/16_9/T_UI_StoreTile_Deadeye_16_9.T_UI_StoreTile_Deadeye_16_9", deadEye.OfferImage16x9Path);
        Assert.Equal("ID_PURCHASABLE_BUNDLE_THEBUTTEROSET", deadEye.OfferTitle!.Key);

        UiMetaDataBatch27UiOfferEntry deepSeaBird = Assert.Single(
            UiMetaDataBatch27Catalog.UiOfferEntries,
            e => e.AssetName == "DA_UIMetadata_PurchasableOffer_StoreBundle_DeepSeaBirdSet");
        Assert.Equal("/Game/Pioneer/UI/Assets/Store/Bundles_Scrappy/T_UI_Store_Scrappy_Bundle_DeepSeaBird_1x1.T_UI_Store_Scrappy_Bundle_DeepSeaBird_1x1", deepSeaBird.OfferImage1x1Path);
        Assert.Null(deepSeaBird.OfferImage9x16Path);
    }

    [Fact]
    public void UndecodedExports_PreserveNullProperties()
    {
        foreach (UiMetaDataBatch27UndecodedExportEntry entry in UiMetaDataBatch27Catalog.UndecodedExports)
        {
            Assert.Equal(14, entry.SerialSize);
            Assert.Equal("error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", entry.SchemaStatus);
            Assert.Null(entry.Properties);
        }
    }
}
