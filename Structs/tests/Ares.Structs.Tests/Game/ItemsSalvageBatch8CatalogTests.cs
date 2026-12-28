using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

/// <summary>Verifies all 25 cooked assets (37 exports) from <c>next-batch-items-salvage-8.json</c> and explicit nulls.</summary>
public sealed class ItemsSalvageBatch8CatalogTests
{
    [Fact]
    public void Catalog_contains_all_twenty_five_assets_and_expected_group_counts()
    {
        Assert.Equal(13, ItemsSalvageBatch8Catalog.PersistenceEntries.Length);
        Assert.Equal(12, ItemsSalvageBatch8Catalog.UiMetaDataAssets.Length);
        Assert.Equal(25, ItemsSalvageBatch8Catalog.PersistenceEntries.Length + ItemsSalvageBatch8Catalog.UiMetaDataAssets.Length);
        Assert.Equal(12, ItemsSalvageBatch8Catalog.UiMetaDataAssets.Sum(static a => a.Items.Length));
        Assert.Equal(13, ItemsSalvageBatch8Catalog.PersistenceEntries.Select(static e => e.AssetId).Distinct().Count());
    }

    [Fact]
    public void Verbatim_keys_ids_and_explicit_nulls_match_extracted_json()
    {
        Assert.Equal(42589958, ItemsSalvageBatch8Catalog.PersistenceEntries[0].AssetId);
        Assert.Equal(1018894577, ItemsSalvageBatch8Catalog.PersistenceEntries[^1].AssetId);

        Assert.All(ItemsSalvageBatch8Catalog.UiMetaDataAssets, static asset =>
        {
            Assert.Null(asset.UndecodedPrimaryMetaData);
            Assert.All(asset.Items, static item =>
            {
                Assert.Null(item.PersistenceDataAssetPath);
                Assert.Null(item.ItemNameSource);
                Assert.Null(item.DescriptionSource);
            });
        });

        ItemsSalvageBatch8UiMetaDataItem shoesSilver = ItemsSalvageBatch8Catalog.UiMetaDataAssets
            .Single(static a => a.Name == "DA_UIMetaData_Salvage_FootballShoes_01_Silver")
            .Items[0];
        Assert.Equal(5, shoesSilver.QualityLevel);
        Assert.Equal("ID_TRINKET_FOOTBALLERSHOES", shoesSilver.ItemNameKey);

        ItemsSalvageBatch8UiMetaDataItem frigateMem = ItemsSalvageBatch8Catalog.UiMetaDataAssets
            .Single(static a => a.Name == "DA_UIMetaData_Salvage_FrigateMemoryModule")
            .Items[0];
        Assert.Equal(5, frigateMem.QualityLevel);
        Assert.Equal("ID_ITEMNAMES_FRIGATEMEMORYMODULE", frigateMem.ItemNameKey);
    }
}
