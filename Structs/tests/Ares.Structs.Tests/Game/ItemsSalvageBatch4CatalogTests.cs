using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

/// <summary>Verifies all 25 cooked assets (36 exports) from <c>next-batch-items-salvage-4.json</c> and explicit nulls.</summary>
public sealed class ItemsSalvageBatch4CatalogTests
{
    [Fact]
    public void Catalog_contains_all_twenty_five_assets_and_expected_group_counts()
    {
        Assert.Equal(14, ItemsSalvageBatch4Catalog.PersistenceEntries.Length);
        Assert.Equal(11, ItemsSalvageBatch4Catalog.UiMetaDataAssets.Length);
        Assert.Equal(25, ItemsSalvageBatch4Catalog.PersistenceEntries.Length + ItemsSalvageBatch4Catalog.UiMetaDataAssets.Length);
        Assert.Equal(11, ItemsSalvageBatch4Catalog.UiMetaDataAssets.Sum(a => a.Items.Length));
        Assert.Equal(14, ItemsSalvageBatch4Catalog.PersistenceEntries.Select(e => e.AssetId).Distinct().Count());
    }

    [Fact]
    public void Verbatim_keys_ids_and_explicit_nulls_match_extracted_json()
    {
        Assert.Equal(1793382961, ItemsSalvageBatch4Catalog.PersistenceEntries[0].AssetId);
        Assert.Equal(-1916425237, ItemsSalvageBatch4Catalog.PersistenceEntries[^1].AssetId);

        Assert.All(ItemsSalvageBatch4Catalog.UiMetaDataAssets, asset =>
        {
            Assert.Null(asset.UndecodedPrimaryMetaData);
            Assert.All(asset.Items, item =>
            {
                Assert.Null(item.PersistenceDataAssetPath);
                Assert.Null(item.ItemNameSource);
                Assert.Null(item.DescriptionSource);
            });
        });

        ItemsSalvageBatch4UiMetaDataItem module = ItemsSalvageBatch4Catalog.UiMetaDataAssets
            .Single(a => a.Name == "DA_UIMetaData_Salvage_CommonAscensionModule")
            .Items[0];
        Assert.Equal(6, module.QualityLevel);
        Assert.Equal("ID_ITEMNAMES_AMPLIFICATION_MODULE_MK1", module.ItemNameKey);
        Assert.Equal("ID_ITEMDESC_AMPLIFICATION_MODULE_MK1", module.DescriptionKey);
    }
}
