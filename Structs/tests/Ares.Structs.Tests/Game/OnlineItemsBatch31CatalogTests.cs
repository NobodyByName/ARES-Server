using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

/// <summary>Verifies all 25 cooked assets (33 exports) from <c>next-batch-online-items-31.json</c> and explicit nulls.</summary>
public sealed class OnlineItemsBatch31CatalogTests
{
    [Fact]
    public void Catalog_contains_all_twenty_five_assets_across_three_groups()
    {
        int total =
            OnlineItemsBatch31Catalog.PersistenceEntries.Length +
            OnlineItemsBatch31Catalog.OnlineItems.Length +
            OnlineItemsBatch31Catalog.UiMetaDataEntries.Length;

        Assert.Equal(25, total);
        Assert.Equal(8, OnlineItemsBatch31Catalog.PersistenceEntries.Length);
        Assert.Equal(9, OnlineItemsBatch31Catalog.OnlineItems.Length);
        Assert.Equal(8, OnlineItemsBatch31Catalog.UiMetaDataEntries.Length);
    }

    [Fact]
    public void Persistence_and_online_items_preserve_flare_vs_flair_and_release_tags()
    {
        Assert.Equal(8, OnlineItemsBatch31Catalog.PersistenceEntries.Select(e => e.AssetId).Distinct().Count());
        Assert.Equal(-1902161080, OnlineItemsBatch31Catalog.PersistenceEntries[0].AssetId);
        Assert.Equal(-1641712795, OnlineItemsBatch31Catalog.PersistenceEntries[^1].AssetId);

        Assert.Contains(OnlineItemsBatch31Catalog.OnlineItems, i => i.Name == "DA_OI_Unlock_CraftRemoteRaiderFlare");
        Assert.Contains(OnlineItemsBatch31Catalog.OnlineItems, i => i.Name == "DA_OI_Unlock_CraftRemoteRaiderFlair");
        Assert.Equal(6, OnlineItemsBatch31Catalog.OnlineItems.Count(i => i.Tags.Contains("Online.Release.Base")));
        Assert.Equal(2, OnlineItemsBatch31Catalog.OnlineItems.Count(i => i.Tags.Contains("Online.Release.1.13")));
        Assert.Equal(1, OnlineItemsBatch31Catalog.OnlineItems.Count(i => i.Tags.Contains("Online.Release.1.26")));

        Assert.All(OnlineItemsBatch31Catalog.OnlineItems, item =>
        {
            Assert.Equal(-7, item.PersistenceDataAssetImport);
            Assert.Null(item.PersistenceDataAssetPath);
            Assert.Equal(2, item.DevelopmentAvailability);
        });
    }

    [Fact]
    public void Ui_metadata_leaves_undecoded_exports_unresolved_refs_and_empty_sources_null()
    {
        Assert.All(OnlineItemsBatch31Catalog.UiMetaDataEntries, meta =>
        {
            Assert.Null(meta.UndecodedPrimaryMetaData);
            Assert.Equal("UIUnlockMetaDataItem_0", meta.SubExportName);
            Assert.Equal(-8, meta.PersistenceDataAssetImport);
            Assert.Null(meta.PersistenceDataAssetPath);
            Assert.Equal("/Game/Pioneer/UI/Localization/ST_Inventory.ST_Inventory", meta.UnlockDescriptionNamespace);
            Assert.Equal("ID_INVENTORY_MISSING_RECIPE", meta.UnlockDescriptionKey);
            Assert.Null(meta.UnlockDescriptionSource);
        });
    }
}
