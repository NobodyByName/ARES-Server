using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

/// <summary>Verifies all 25 cooked assets (33 exports) from <c>next-batch-items-itemskins-1.json</c> and explicit nulls.</summary>
public sealed class ItemsItemSkinsBatch1CatalogTests
{
    [Fact]
    public void Catalog_contains_all_twenty_five_assets_across_three_groups()
    {
        int total =
            ItemsItemSkinsBatch1Catalog.SkinEntries.Length +
            ItemsItemSkinsBatch1Catalog.PersistenceEntries.Length +
            ItemsItemSkinsBatch1Catalog.UiMetaDataEntries.Length;

        Assert.Equal(25, total);
        Assert.Equal(9, ItemsItemSkinsBatch1Catalog.SkinEntries.Length);
        Assert.Equal(8, ItemsItemSkinsBatch1Catalog.PersistenceEntries.Length);
        Assert.Equal(8, ItemsItemSkinsBatch1Catalog.UiMetaDataEntries.Length);
    }

    [Fact]
    public void Persistence_entries_preserve_exact_tags_and_unique_asset_ids()
    {
        Assert.Equal(8,
            ItemsItemSkinsBatch1Catalog.PersistenceEntries
                .Select(e => e.AssetId)
                .Distinct()
                .Count());

        ItemsItemSkinsBatch1PersistenceDefinition corto = ItemsItemSkinsBatch1Catalog.PersistenceEntries
            .Single(e => e.Name == "DA_Persistence_ItemSkin_Corto");
        Assert.Equal("Online.Item.ItemSkin.Corto01", corto.IdentifierTag);
        Assert.Equal(-1647256886, corto.AssetId);
    }

    [Fact]
    public void Skin_entries_preserve_exact_release_tags_skinnable_sets_and_explicit_nulls()
    {
        Assert.All(ItemsItemSkinsBatch1Catalog.SkinEntries, skin =>
        {
            Assert.Equal(-7, skin.PersistenceDataAssetImport);
            Assert.Null(skin.PersistenceDataAssetPath);
            Assert.Equal(2, skin.DevelopmentAvailability);
            Assert.Equal(
                skin.Tags.Count(t => t.StartsWith("ItemSkin.SkinnableItem.", StringComparison.Ordinal)),
                skin.VisualAssetPaths.Length);
            Assert.All(skin.VisualAssetPaths, path =>
                Assert.StartsWith("/Game/Pioneer/Items/", path, StringComparison.Ordinal));
        });

        ItemsItemSkinsBatch1SkinDefinition commonBlue = ItemsItemSkinsBatch1Catalog.SkinEntries
            .Single(s => s.Name == "DA_ItemSkin_CommonBlue");
        Assert.Equal("Online.Release.2.0", commonBlue.ReleaseTag);
        Assert.Contains("ItemSkin.SkinnableItem.AssaultRifleHeavy01", commonBlue.Tags);
        Assert.Equal(21, commonBlue.VisualAssetPaths.Length);

        ItemsItemSkinsBatch1SkinDefinition commonGreen = ItemsItemSkinsBatch1Catalog.SkinEntries
            .Single(s => s.Name == "DA_ItemSkin_CommonGreen");
        Assert.Equal("Online.Release.2.6", commonGreen.ReleaseTag);
        Assert.DoesNotContain("ItemSkin.SkinnableItem.AssaultRifleHeavy01", commonGreen.Tags);
        Assert.Equal(20, commonGreen.VisualAssetPaths.Length);

        ItemsItemSkinsBatch1SkinDefinition commonRed = ItemsItemSkinsBatch1Catalog.SkinEntries
            .Single(s => s.Name == "DA_ItemSkin_CommonRed");
        Assert.Equal("Online.Release.2.0", commonRed.ReleaseTag);
        Assert.Contains("ItemSkin.SkinnableItem.AssaultRifleHeavy01", commonRed.Tags);
        Assert.Equal(21, commonRed.VisualAssetPaths.Length);

        ItemsItemSkinsBatch1SkinDefinition commonYellow = ItemsItemSkinsBatch1Catalog.SkinEntries
            .Single(s => s.Name == "DA_ItemSkin_CommonYellow");
        Assert.Equal("Online.Release.2.0", commonYellow.ReleaseTag);
        Assert.Contains("ItemSkin.SkinnableItem.AssaultRifleHeavy01", commonYellow.Tags);
        Assert.Equal(21, commonYellow.VisualAssetPaths.Length);

        ItemsItemSkinsBatch1SkinDefinition corto = ItemsItemSkinsBatch1Catalog.SkinEntries
            .Single(s => s.Name == "DA_ItemSkin_Corto");
        Assert.Equal("ItemSkin.Identity.Corto", corto.IdentityTag);
        Assert.Equal(3, corto.VisualAssetPaths.Length);

        ItemsItemSkinsBatch1SkinDefinition dustStroke = ItemsItemSkinsBatch1Catalog.SkinEntries
            .Single(s => s.Name == "DA_ItemSkin_DustStrokeCamo");
        Assert.Equal(6, dustStroke.VisualAssetPaths.Length);

        ItemsItemSkinsBatch1SkinDefinition fulgurite = ItemsItemSkinsBatch1Catalog.SkinEntries
            .Single(s => s.Name == "DA_ItemSkin_Fulgurite");
        Assert.Equal("Online.Release.2.9", fulgurite.ReleaseTag);
        Assert.Single(fulgurite.VisualAssetPaths);
        Assert.Null(fulgurite.PersistenceEntryName);
        Assert.Null(fulgurite.UiMetaDataEntryName);
    }

    [Fact]
    public void Ui_metadata_leaves_undecoded_exports_unresolved_refs_and_empty_sources_null()
    {
        Assert.All(ItemsItemSkinsBatch1Catalog.UiMetaDataEntries, meta =>
        {
            Assert.Null(meta.UndecodedPrimaryMetaData);
            Assert.Equal("UIItemSkinMetaDataItem_0", meta.SubExportName);
            Assert.Equal(-8, meta.PersistenceDataAssetImport);
            Assert.Null(meta.PersistenceDataAssetPath);
            Assert.Null(meta.DisplayNameSource);
        });
    }
}
