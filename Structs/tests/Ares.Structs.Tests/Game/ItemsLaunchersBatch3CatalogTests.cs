using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

/// <summary>Verifies all 21 remaining cooked assets (24 exports) from <c>next-batch-items-launchers-3.json</c> and explicit nulls.</summary>
public sealed class ItemsLaunchersBatch3CatalogTests
{
    [Fact]
    public void Catalog_contains_all_twenty_one_assets_and_expected_group_counts()
    {
        int total =
            ItemsLaunchersBatch3Catalog.PersistenceEntries.Length +
            ItemsLaunchersBatch3Catalog.Redirectors.Length +
            ItemsLaunchersBatch3Catalog.WeaponVisuals.Length +
            ItemsLaunchersBatch3Catalog.UiMetaDataAssets.Length;

        Assert.Equal(21, total);
        Assert.Equal(9, ItemsLaunchersBatch3Catalog.PersistenceEntries.Length);
        Assert.Equal(4, ItemsLaunchersBatch3Catalog.Redirectors.Length);
        Assert.Equal(5, ItemsLaunchersBatch3Catalog.WeaponVisuals.Length);
        Assert.Equal(3, ItemsLaunchersBatch3Catalog.UiMetaDataAssets.Length);
        Assert.Equal(3, ItemsLaunchersBatch3Catalog.UiMetaDataAssets.Sum(a => a.Items.Length));
    }

    [Fact]
    public void Persistence_redirectors_and_visuals_preserve_exact_values_and_unresolved_nulls()
    {
        Assert.Equal(9, ItemsLaunchersBatch3Catalog.PersistenceEntries.Select(e => e.AssetId).Distinct().Count());
        Assert.Equal(1343472835, ItemsLaunchersBatch3Catalog.PersistenceEntries[0].AssetId);
        Assert.Equal("Online.Item.Weapon.Launcher.AntiARC_01.T3", ItemsLaunchersBatch3Catalog.PersistenceEntries[0].IdentifierTag);
        Assert.Equal(1877975004, ItemsLaunchersBatch3Catalog.PersistenceEntries[1].AssetId);
        Assert.Equal(-323832101, ItemsLaunchersBatch3Catalog.PersistenceEntries[2].AssetId);
        Assert.Equal(733706452, ItemsLaunchersBatch3Catalog.PersistenceEntries[^1].AssetId);

        Assert.All(ItemsLaunchersBatch3Catalog.Redirectors, r =>
        {
            Assert.Null(r.PersistenceDataAssetPath);
            Assert.Null(r.ActualItemPath);
        });
        Assert.Null(ItemsLaunchersBatch3Catalog.Redirectors.Single(r => r.Name.EndsWith("_T0", StringComparison.Ordinal)).QualityLevel);
        Assert.Equal(3, ItemsLaunchersBatch3Catalog.Redirectors.Single(r => r.Name.EndsWith("_T3", StringComparison.Ordinal)).QualityLevel);

        Assert.All(ItemsLaunchersBatch3Catalog.WeaponVisuals.Take(4), v =>
        {
            Assert.Null(v.PartsToRemove);
            Assert.Null(v.WeaponParts);
            Assert.All(v.MaterialOverrides, m => Assert.Null(m.MaterialPath));
        });

        ItemsLaunchersBatch3WeaponVisualsDefinition outlander = ItemsLaunchersBatch3Catalog.WeaponVisuals
            .Single(v => v.Name == "DA_WeaponVisuals_Launcher_AntiArc_Medium_01_A_Outlander");
        Assert.Equal(["Weapon.Visual.Part.Sensor"], outlander.PartsToRemove!.Value);
        Assert.Equal(3, outlander.WeaponParts!.Value.Length);
        Assert.All(outlander.WeaponParts.Value, p =>
        {
            Assert.Null(p.MeshPath);
            Assert.Equal("weapon_root", p.AttachmentSocket);
            Assert.Equal(3, p.MaxMergedLodIndex);
        });
    }

    [Fact]
    public void Undecoded_exports_and_empty_sources_remain_explicitly_null()
    {
        Assert.All(ItemsLaunchersBatch3Catalog.UiMetaDataAssets, asset =>
        {
            Assert.Null(asset.UndecodedPrimaryMetaData);
            Assert.All(asset.Items, item =>
            {
                Assert.Null(item.PersistenceDataAssetPath);
                Assert.Null(item.ItemNameSource);
                Assert.Null(item.DescriptionSource);
                Assert.Equal(6, item.QualityLevel);
                Assert.Equal(5, item.UpgradeLevel);
                Assert.All(item.Traits, t =>
                {
                    Assert.Null(t.HeaderSource);
                    Assert.Null(t.DescriptionSource);
                });
                Assert.All(item.Effects, e =>
                {
                    Assert.Null(e.StaticTitleKey);
                    Assert.Null(e.TextFormatSource);
                    Assert.Equal(20, e.ModifierValue);
                });
            });
        });
    }
}
