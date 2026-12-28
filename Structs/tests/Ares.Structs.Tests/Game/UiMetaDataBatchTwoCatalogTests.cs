using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

public sealed class UiMetaDataBatchTwoCatalogTests
{
    [Fact]
    public void CatalogCountsMatchAll25PackagesAnd402Exports()
    {
        int completeExports =
            UiMetaDataBatchTwoCatalog.GridLayouts.Length +
            UiMetaDataBatchTwoCatalog.BattlepassMetaData.Length +
            UiMetaDataBatchTwoCatalog.EnvironmentalDamageSources.Length +
            UiMetaDataBatchTwoCatalog.FiringModes.Length +
            UiMetaDataBatchTwoCatalog.InteractQuests.Length +
            UiMetaDataBatchTwoCatalog.InventoryContainers.Length +
            UiMetaDataBatchTwoCatalog.ItemDisplayTags.Length +
            UiMetaDataBatchTwoCatalog.ItemStats.Length +
            UiMetaDataBatchTwoCatalog.GenericMedia.Length +
            UiMetaDataBatchTwoCatalog.ProjectVideos.Length;

        Assert.Equal(25, UiMetaDataBatchTwoCatalog.OuterErrors.Length);
        Assert.Equal(377, completeExports);
        Assert.Equal(402, completeExports + UiMetaDataBatchTwoCatalog.OuterErrors.Length);
        Assert.Equal(5, UiMetaDataBatchTwoCatalog.GridLayouts.Length);
        Assert.Equal(12, UiMetaDataBatchTwoCatalog.BattlepassMetaData.Length);
        Assert.Equal(4, UiMetaDataBatchTwoCatalog.EnvironmentalDamageSources.Length);
        Assert.Equal(5, UiMetaDataBatchTwoCatalog.FiringModes.Length);
        Assert.Equal(2, UiMetaDataBatchTwoCatalog.InteractQuests.Length);
        Assert.Equal(11, UiMetaDataBatchTwoCatalog.InventoryContainers.Length);
        Assert.Equal(70, UiMetaDataBatchTwoCatalog.ItemDisplayTags.Length);
        Assert.Equal(6, UiMetaDataBatchTwoCatalog.ItemStats.Length);
        Assert.Equal(259, UiMetaDataBatchTwoCatalog.GenericMedia.Length);
        Assert.Equal(3, UiMetaDataBatchTwoCatalog.ProjectVideos.Length);
    }

    [Fact]
    public void KeyDecodedEntriesPreserveVerbatimValues()
    {
        Assert.All(UiMetaDataBatchTwoCatalog.GridLayouts, static g =>
        {
            Assert.Null(g.OuterProperties);
            Assert.Null(g.PersistenceDataAssetPath);
            Assert.Equal(9, g.TileList.Sum(static t => t.RowSpan * t.ColumnSpan));
        });

        UiMetaDataBatch2BattlepassDefinition flickering = Assert.Single(
            UiMetaDataBatchTwoCatalog.BattlepassMetaData,
            static b => b.OuterAssetName == "DA_BattlepassMetaData_FlickeringFlames");
        Assert.NotNull(flickering.BattlepassName);
        Assert.Equal("ID_BATTLEPASS_FLICKERING_FLAMES_PASS", flickering.BattlepassName.Key);
        Assert.NotNull(flickering.BattlepassPremiumColor);
        Assert.Equal(1, flickering.BattlepassPremiumColor.A);

        Assert.Contains(
            UiMetaDataBatchTwoCatalog.ItemStats,
            static s => s.StatKey == "Range" && s.Title != null && s.Title.Key == "ID_STATS_RANGE");

        Assert.All(UiMetaDataBatchTwoCatalog.ProjectVideos, static v =>
        {
            Assert.Null(v.PersistenceDataAssetPath);
            Assert.Equal(1, v.MediaType);
            Assert.NotNull(v.VideoAssetPath);
        });
    }

    [Fact]
    public void UndecodedOuterExportsAndUnresolvedRefsRemainNull()
    {
        Assert.All(UiMetaDataBatchTwoCatalog.OuterErrors, static e =>
        {
            Assert.Null(e.Properties);
            Assert.Contains("UIMetaDataAsset", e.SchemaStatus, StringComparison.Ordinal);
        });
        Assert.All(UiMetaDataBatchTwoCatalog.EnvironmentalDamageSources, static e => Assert.Null(e.PersistenceDataAssetPath));
        Assert.All(UiMetaDataBatchTwoCatalog.InteractQuests, static q => Assert.Null(q.InteractQuestDataAssetPath));
        Assert.All(UiMetaDataBatchTwoCatalog.InventoryContainers, static c =>
        {
            Assert.Null(c.ItemAddedSoundPath);
            Assert.Null(c.ItemRemovedSoundPath);
        });
        Assert.All(UiMetaDataBatchTwoCatalog.GenericMedia, static m => Assert.Null(m.PersistenceDataAssetPath));
    }
}
