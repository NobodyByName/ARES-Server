using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

/// <summary>Verifies all 25 cooked assets (36 exports) from <c>next-batch-items-launchers-2.json</c> and explicit nulls.</summary>
public sealed class ItemsLaunchersBatch2CatalogTests
{
    [Fact]
    public void Catalog_contains_all_twenty_five_assets_and_expected_group_counts()
    {
        int total =
            ItemsLaunchersBatch2Catalog.PersistenceEntries.Length +
            ItemsLaunchersBatch2Catalog.Redirectors.Length +
            ItemsLaunchersBatch2Catalog.UiMetaDataAssets.Length +
            ItemsLaunchersBatch2Catalog.Upgrades.Length +
            ItemsLaunchersBatch2Catalog.SupportAssets.Length;

        Assert.Equal(25, total);
        Assert.Equal(6, ItemsLaunchersBatch2Catalog.PersistenceEntries.Length);
        Assert.Equal(4, ItemsLaunchersBatch2Catalog.Redirectors.Length);
        Assert.Equal(7, ItemsLaunchersBatch2Catalog.UiMetaDataAssets.Length);
        Assert.Equal(4, ItemsLaunchersBatch2Catalog.Upgrades.Length);
        Assert.Equal(4, ItemsLaunchersBatch2Catalog.SupportAssets.Length);
        Assert.Equal(11, ItemsLaunchersBatch2Catalog.UiMetaDataAssets.Sum(a => a.Items.Length));
    }

    [Fact]
    public void Persistence_and_redirectors_preserve_exact_ids_and_unresolved_nulls()
    {
        Assert.Equal(6, ItemsLaunchersBatch2Catalog.PersistenceEntries.Select(e => e.AssetId).Distinct().Count());
        Assert.Equal(562831704, ItemsLaunchersBatch2Catalog.PersistenceEntries[0].AssetId);
        Assert.Equal(979354624, ItemsLaunchersBatch2Catalog.PersistenceEntries[^1].AssetId);

        Assert.All(ItemsLaunchersBatch2Catalog.Redirectors, r =>
        {
            Assert.Null(r.PersistenceDataAssetPath);
            Assert.Null(r.ActualItemPath);
        });
        Assert.Null(ItemsLaunchersBatch2Catalog.Redirectors.Single(r => r.Name.EndsWith("_T0", StringComparison.Ordinal)).QualityLevel);
        Assert.Equal(3, ItemsLaunchersBatch2Catalog.Redirectors.Single(r => r.Name.EndsWith("_T3", StringComparison.Ordinal)).QualityLevel);
    }

    [Fact]
    public void Undecoded_exports_and_empty_sources_remain_explicitly_null()
    {
        Assert.All(ItemsLaunchersBatch2Catalog.UiMetaDataAssets, asset =>
        {
            Assert.Null(asset.UndecodedPrimaryMetaData);
            Assert.All(asset.Items, item =>
            {
                Assert.Null(item.PersistenceDataAssetPath);
                Assert.Null(item.ItemNameSource);
                Assert.Null(item.DescriptionSource);
            });
        });

        ItemsLaunchersBatch2SupportAsset animContainer = ItemsLaunchersBatch2Catalog.SupportAssets
            .Single(a => a.Name == "DA_ItemAnimationContainer_Launcher_AntiArc_SingleShot_01");
        Assert.False(animContainer.IsComplete);
        Assert.Equal("Struct BWABlendSettings has no known layout", animContainer.UndecodedReason);

        Assert.Equal(3, ItemsLaunchersBatch2Catalog.SupportAssets.Count(a => a.IsComplete && a.UndecodedReason is null));
    }
}
