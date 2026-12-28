using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

/// <summary>Verifies all 25 cooked assets from <c>next-batch-online-items-16.json</c> and explicit nulls.</summary>
public sealed class OnlineItemsBatch16CatalogTests
{
    [Fact]
    public void Catalog_contains_all_twenty_five_assets_across_three_groups()
    {
        int total =
            OnlineItemsBatch16Catalog.PersistenceEntries.Length +
            OnlineItemsBatch16Catalog.OnlineItems.Length +
            OnlineItemsBatch16Catalog.UiMetaDataEntries.Length;

        Assert.Equal(25, total);
        Assert.Equal(9, OnlineItemsBatch16Catalog.PersistenceEntries.Length);
        Assert.Equal(8, OnlineItemsBatch16Catalog.OnlineItems.Length);
        Assert.Equal(8, OnlineItemsBatch16Catalog.UiMetaDataEntries.Length);
    }

    [Fact]
    public void Persistence_and_online_items_preserve_exact_tags_casing_and_nulls()
    {
        Assert.Equal(9, OnlineItemsBatch16Catalog.PersistenceEntries.Select(e => e.AssetId).Distinct().Count());
        Assert.Equal(-1032535842, OnlineItemsBatch16Catalog.PersistenceEntries[0].AssetId);
        Assert.Equal(-340206720, OnlineItemsBatch16Catalog.PersistenceEntries[^1].AssetId);

        OnlineItemBatch16PersistenceDefinition tortoise = OnlineItemsBatch16Catalog.PersistenceEntries.Single(e => e.Name == "DA_Persistence_Unlock_ItemSkin_Tortoise01");
        Assert.Equal("Online.Item.Unlock.ItemSkin_Tortoise01", tortoise.IdentifierTag);
        Assert.Equal(1561460193, tortoise.AssetId);

        foreach (OnlineItemBatch16ItemDefinition item in OnlineItemsBatch16Catalog.OnlineItems)
        {
            Assert.Equal(-7, item.PersistenceDataAssetImport);
            Assert.Null(item.PersistenceDataAssetPath);
            Assert.Equal(2, item.DevelopmentAvailability);
        }

        OnlineItemBatch16ItemDefinition level12 = OnlineItemsBatch16Catalog.OnlineItems.Single(i => i.Name == "DA_OI_Unlock_Level12");
        Assert.Equal(12, level12.RequiredLevel);
        Assert.Equal(["Item.Flag.Unlock", "Item.Flag.Persistent", "Online.Release.Base"], level12.Tags);

        foreach (OnlineItemBatch16ItemDefinition item in OnlineItemsBatch16Catalog.OnlineItems.Where(i => i.Name != "DA_OI_Unlock_Level12"))
        {
            Assert.Null(item.RequiredLevel);
            Assert.Equal(6, item.Tags.Length);
        }
    }

    [Fact]
    public void Ui_metadata_leaves_undecoded_primary_exports_and_unresolved_refs_null()
    {
        foreach (OnlineItemBatch16UiMetaDataDefinition meta in OnlineItemsBatch16Catalog.UiMetaDataEntries)
        {
            Assert.Null(meta.UndecodedPrimaryMetaData);
            Assert.Equal("UIUnlockMetaDataItem_0", meta.SubExportName);
            Assert.Equal(-8, meta.PersistenceDataAssetImport);
            Assert.Null(meta.PersistenceDataAssetPath);
            Assert.Equal("/Game/Pioneer/UI/Localization/ST_ItemSkins.ST_ItemSkins", meta.UnlockDescriptionNamespace);
        }

        Assert.Equal("ID_ITEMSKINS_YETI_UNLOCK_REQUIREMENT", OnlineItemsBatch16Catalog.UiMetaDataEntries[0].UnlockDescriptionKey);
        Assert.Equal("ID_ITEMSKINS_RELICTERRACOTTA_UNLOCK_REQUIREMENT", OnlineItemsBatch16Catalog.UiMetaDataEntries[^1].UnlockDescriptionKey);
    }
}
