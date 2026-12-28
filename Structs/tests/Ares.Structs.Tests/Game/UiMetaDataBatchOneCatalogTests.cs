using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

public sealed class UiMetaDataBatchOneCatalogTests
{
    [Fact]
    public void CatalogCountsMatchExtractedBatch()
    {
        int totalPackages =
            UiMetaDataBatchOneCatalog.PersistenceDefinitions.Length +
            UiMetaDataBatchOneCatalog.LayoutMetaDataDefinitions.Length;

        int totalExports = totalPackages + UiMetaDataBatchOneCatalog.LayoutMetaDataDefinitions.Length;

        Assert.Equal(25, totalPackages);
        Assert.Equal(35, totalExports);
        Assert.Equal(15, UiMetaDataBatchOneCatalog.PersistenceDefinitions.Length);
        Assert.Equal(10, UiMetaDataBatchOneCatalog.LayoutMetaDataDefinitions.Length);
    }

    [Fact]
    public void PersistenceDefinitionsPreserveVerbatimMismatchAndAssetIds()
    {
        Assert.All(UiMetaDataBatchOneCatalog.PersistenceDefinitions, static p =>
        {
            Assert.StartsWith("Online.BattlepassGridLayout.", p.IdentifierTagName, StringComparison.Ordinal);
        });

        UiMetaDataBatch1PersistenceDefinition mismatch = Assert.Single(
            UiMetaDataBatchOneCatalog.PersistenceDefinitions,
            static p => p.AssetName == "DA_Persistence_BattlepassGridLayout_Layout_5_1V_1VH_03");
        Assert.Equal("Online.BattlepassGridLayout.Layout_5_1V_1VH_3", mismatch.IdentifierTagName);
        Assert.Equal(981764183, mismatch.AssetId);

        UiMetaDataBatch1PersistenceDefinition layout1 = Assert.Single(
            UiMetaDataBatchOneCatalog.PersistenceDefinitions,
            static p => p.AssetName == "DA_Persistence_BattlepassGridLayout_Layout_1");
        Assert.Equal(2009759482, layout1.AssetId);

        UiMetaDataBatch1PersistenceDefinition layout8H = Assert.Single(
            UiMetaDataBatchOneCatalog.PersistenceDefinitions,
            static p => p.AssetName == "DA_Persistence_BattlepassGridLayout_Layout_8_1H_7");
        Assert.Equal(-2037595939, layout8H.AssetId);
    }

    [Fact]
    public void LayoutMetaDataDefinitionsPreserveTilesAndNullOuterExports()
    {
        Assert.All(UiMetaDataBatchOneCatalog.LayoutMetaDataDefinitions, static item =>
        {
            Assert.Null(item.OuterProperties);
            Assert.Null(item.PersistenceDataAssetPath);
            Assert.Equal("UIBattlepassGridLayoutMetaDataItem_0", item.InnerExportName);
            Assert.Equal(9, item.TileList.Sum(static t => t.RowSpan * t.ColumnSpan));
        });

        UiMetaDataBatch1LayoutMetaDataDefinition layout1 = Assert.Single(
            UiMetaDataBatchOneCatalog.LayoutMetaDataDefinitions,
            static item => item.OuterAssetName == "DA_UIMetaData_BattlepassGridLayout_Layout_1");
        Assert.Single(layout1.TileList);
        Assert.Equal(new UiMetaDataBatch1Tile(0, 0, 3, 3), layout1.TileList[0]);

        UiMetaDataBatch1LayoutMetaDataDefinition mismatchUi = Assert.Single(
            UiMetaDataBatchOneCatalog.LayoutMetaDataDefinitions,
            static item => item.OuterAssetName == "DA_UIMetaData_BattlepassGridLayout_Layout_5_1V_1VH_03");
        Assert.Equal(5, mismatchUi.TileList.Length);
        Assert.Equal(
            "/Game/Pioneer/UI/Assets/BattlepassLayouts/Layout_5_1V_1VH_3.Layout_5_1V_1VH_3",
            mismatchUi.PreviewImagePath);
    }
}
