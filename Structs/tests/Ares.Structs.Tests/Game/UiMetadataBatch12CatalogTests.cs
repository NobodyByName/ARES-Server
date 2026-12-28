using Ares.Structs.Game.UI;

namespace Ares.Structs.Tests.Game;

/// <summary>Verifies all 25 cooked assets (33 exports) from <c>next-batch-ui-metadata-12.json</c> and explicit nulls.</summary>
public sealed class UiMetadataBatch12CatalogTests
{
    [Fact]
    public void Catalog_contains_all_twenty_five_assets_and_expected_group_counts()
    {
        Assert.Equal(8, UiMetadataBatch12Catalog.PersistenceEntries.Length);
        Assert.Equal(9, UiMetadataBatch12Catalog.OfferEntries.Length);
        Assert.Equal(8, UiMetadataBatch12Catalog.UiMetaDataAssets.Length);
        Assert.Equal(25, UiMetadataBatch12Catalog.PersistenceEntries.Length + UiMetadataBatch12Catalog.OfferEntries.Length + UiMetadataBatch12Catalog.UiMetaDataAssets.Length);
        Assert.Equal(8, UiMetadataBatch12Catalog.UiMetaDataAssets.Sum(static a => a.Items.Length));
        Assert.Equal(8, UiMetadataBatch12Catalog.PersistenceEntries.Select(static e => e.AssetId).Distinct().Count());
    }

    [Fact]
    public void Verbatim_names_keys_and_explicit_nulls_match_extracted_json()
    {
        Assert.All(UiMetadataBatch12Catalog.OfferEntries, static o =>
        {
            Assert.Null(o.PersistenceDataAssetPath);
            Assert.Equal(2, o.DevelopmentAvailability);
        });

        Assert.All(UiMetadataBatch12Catalog.UiMetaDataAssets, static asset =>
        {
            Assert.StartsWith("DA_UIMetadata_", asset.Name, StringComparison.Ordinal);
            Assert.Null(asset.UndecodedPrimaryMetaData);
            Assert.All(asset.Items, static item =>
            {
                Assert.Null(item.PersistenceDataAssetPath);
                Assert.Null(item.OfferTitleSource);
            });
        });

        UiMetadataBatch12OfferMetaDataItem fuelCan = UiMetadataBatch12Catalog.UiMetaDataAssets
            .Single(static a => a.Name == "DA_UIMetadata_PurchasableOffer_Skin_FuelCan")
            .Items[0];
        Assert.Equal("ID_CHARACTER_BACKPACKATTACHMENT_FUELCANISTER01A", fuelCan.OfferTitleKey);
        Assert.Equal(1, fuelCan.OfferType);
    }
}
