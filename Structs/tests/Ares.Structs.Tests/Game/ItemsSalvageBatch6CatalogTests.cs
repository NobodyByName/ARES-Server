using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

/// <summary>Verifies all 25 cooked assets (35 exports) from <c>next-batch-items-salvage-6.json</c> and explicit nulls.</summary>
public sealed class ItemsSalvageBatch6CatalogTests
{
    [Fact]
    public void Catalog_contains_all_twenty_five_assets_and_expected_group_counts()
    {
        Assert.Equal(13, ItemsSalvageBatch6Catalog.PersistenceEntries.Length);
        Assert.Equal(10, ItemsSalvageBatch6Catalog.UiMetaDataAssets.Length);
        Assert.Equal(2, ItemsSalvageBatch6Catalog.AnimationAssets.Length);
        Assert.Equal(25, ItemsSalvageBatch6Catalog.PersistenceEntries.Length + ItemsSalvageBatch6Catalog.UiMetaDataAssets.Length + ItemsSalvageBatch6Catalog.AnimationAssets.Length);
        Assert.Equal(10, ItemsSalvageBatch6Catalog.UiMetaDataAssets.Sum(static a => a.Items.Length));
        Assert.Equal(13, ItemsSalvageBatch6Catalog.PersistenceEntries.Select(static e => e.AssetId).Distinct().Count());
    }

    [Fact]
    public void Verbatim_keys_ids_and_explicit_nulls_match_extracted_json()
    {
        Assert.Equal(447242639, ItemsSalvageBatch6Catalog.PersistenceEntries[0].AssetId);
        Assert.Equal(-373455872, ItemsSalvageBatch6Catalog.PersistenceEntries[^1].AssetId);

        Assert.All(ItemsSalvageBatch6Catalog.UiMetaDataAssets, static asset =>
        {
            Assert.Null(asset.UndecodedPrimaryMetaData);
            Assert.All(asset.Items, static item =>
            {
                Assert.Null(item.PersistenceDataAssetPath);
                Assert.Null(item.ItemNameSource);
                Assert.Null(item.DescriptionSource);
            });
        });

        ItemsSalvageBatch6UiMetaDataItem damagedHeatSink = ItemsSalvageBatch6Catalog.UiMetaDataAssets
            .Single(static a => a.Name == "DA_UIMetaData_Salvage_DamagedHeatSink")
            .Items[0];
        Assert.Equal(3, damagedHeatSink.QualityLevel);
        Assert.Equal("ID_ITEMNAMES_DAMAGED_HEAT_SINK", damagedHeatSink.ItemNameKey);

        ItemsSalvageBatch6UiMetaDataItem epicModule = ItemsSalvageBatch6Catalog.UiMetaDataAssets
            .Single(static a => a.Name == "DA_UIMetaData_Salvage_EpicAscensionModule")
            .Items[0];
        Assert.Equal(6, epicModule.QualityLevel);
        Assert.Equal("ID_ITEMNAMES_AMPLIFICATION_MODULE_MK4", epicModule.ItemNameKey);

        Assert.All(ItemsSalvageBatch6Catalog.AnimationAssets, static anim =>
        {
            Assert.False(string.IsNullOrEmpty(anim.PropertiesJson));
        });
    }
}
