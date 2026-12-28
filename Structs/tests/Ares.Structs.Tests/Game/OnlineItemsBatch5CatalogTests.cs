using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

/// <summary>Verifies all 25 cooked assets from <c>next-batch-online-items-5.json</c> and explicit nulls.</summary>
public sealed class OnlineItemsBatch5CatalogTests
{
    [Fact]
    public void Catalog_contains_all_twenty_five_assets_across_three_groups()
    {
        int total =
            OnlineItemsBatch5Catalog.PersistenceEntries.Length +
            OnlineItemsBatch5Catalog.OnlineItems.Length +
            OnlineItemsBatch5Catalog.UiMetaDataEntries.Length;

        Assert.Equal(25, total);
        Assert.Equal(9, OnlineItemsBatch5Catalog.PersistenceEntries.Length);
        Assert.Equal(7, OnlineItemsBatch5Catalog.OnlineItems.Length);
        Assert.Equal(9, OnlineItemsBatch5Catalog.UiMetaDataEntries.Length);
    }

    [Fact]
    public void Persistence_and_online_items_match_extracted_values_and_explicit_nulls()
    {
        Assert.Equal(9, OnlineItemsBatch5Catalog.PersistenceEntries.Select(e => e.AssetId).Distinct().Count());
        Assert.Equal(443603237, OnlineItemsBatch5Catalog.PersistenceEntries[0].AssetId);
        Assert.Equal(-1539558176, OnlineItemsBatch5Catalog.PersistenceEntries[^1].AssetId);

        foreach (OnlineItemBatch5ItemDefinition item in OnlineItemsBatch5Catalog.OnlineItems)
        {
            Assert.Equal(-7, item.PersistenceDataAssetImport);
            Assert.Null(item.PersistenceDataAssetPath);
            Assert.Equal(2, item.DevelopmentAvailability);
        }

        OnlineItemBatch5ItemDefinition sofa = OnlineItemsBatch5Catalog.OnlineItems.Single(i => i.Name.EndsWith("AntiqueItalianSofa_01_A", StringComparison.Ordinal));
        Assert.Equal(5, sofa.Tags.Length);
        Assert.Contains("Item.Flag.Unique", sofa.Tags);
        Assert.Contains("Online.Release.2.9", sofa.Tags);
    }

    [Fact]
    public void Ui_metadata_leaves_undecoded_primary_exports_and_unresolved_refs_null()
    {
        foreach (OnlineItemBatch5UiMetaDataDefinition meta in OnlineItemsBatch5Catalog.UiMetaDataEntries)
        {
            Assert.Null(meta.UndecodedPrimaryMetaData);
            Assert.Null(meta.PersistenceDataAssetPath);
        }

        OnlineItemBatch5UiMetaDataDefinition codex = OnlineItemsBatch5Catalog.UiMetaDataEntries.Single(m => m.Name == "DA_UIMetaData_Unlock_OutpostCodexEntry");
        Assert.Equal("UIGameplayItemMetaDataItem_0", codex.SubExportName);
        Assert.Equal(-9, codex.PersistenceDataAssetImport);
        Assert.Equal("ID_CODEX_TITLE", codex.ItemNameKey);
        Assert.Single(codex.DisplayTags);
        Assert.NotNull(codex.IconPath);
        Assert.NotNull(codex.BigIconPath);
    }
}
