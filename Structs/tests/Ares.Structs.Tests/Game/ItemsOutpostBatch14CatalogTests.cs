using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

public sealed class ItemsOutpostBatch14CatalogTests
{
    [Fact]
    public void CatalogCountsMatchExtractedBatch()
    {
        Assert.Equal(25, ItemsOutpostBatch14Catalog.PackageCount);
        Assert.Equal(37, ItemsOutpostBatch14Catalog.ExportCount);
        Assert.Equal(25, ItemsOutpostBatch14Catalog.CompleteExportCount);
        Assert.Equal(12, ItemsOutpostBatch14Catalog.UndecodedExportCount);

        Assert.Equal(13, ItemsOutpostBatch14Catalog.PersistenceEntries.Count);
        Assert.Equal(12, ItemsOutpostBatch14Catalog.UiMetadataEntries.Count);
        Assert.Equal(12, ItemsOutpostBatch14Catalog.UndecodedExports.Count);

        int completeCount = ItemsOutpostBatch14Catalog.PersistenceEntries.Count
            + ItemsOutpostBatch14Catalog.UiMetadataEntries.Count;
        Assert.Equal(ItemsOutpostBatch14Catalog.CompleteExportCount, completeCount);
        Assert.Equal(
            ItemsOutpostBatch14Catalog.ExportCount,
            completeCount + ItemsOutpostBatch14Catalog.UndecodedExports.Count);
    }

    [Fact]
    public void PersistenceEntriesPreserveVerbatimTagsAndAssetIds()
    {
        Assert.All(ItemsOutpostBatch14Catalog.PersistenceEntries, entry =>
        {
            Assert.StartsWith("/Game/Pioneer/Items/Outpost/FurnitureRecipes/", entry.PackagePath, StringComparison.Ordinal);
            Assert.StartsWith("Online.Item.Recipes.OutpostFurniture.", entry.IdentifierTagName, StringComparison.Ordinal);
        });

        ItemsOutpostBatch14PersistenceEntry bedTable = ItemsOutpostBatch14Catalog.PersistenceEntries
            .Single(e => e.AssetName == "DA_Persistence_OutpostFurnitureRecipe_Chambers_BedTable_01_A");
        Assert.Equal("Online.Item.Recipes.OutpostFurniture.Chambers_BedTable_01_A", bedTable.IdentifierTagName);
        Assert.Equal(-1248799183, bedTable.AssetId);

        ItemsOutpostBatch14PersistenceEntry chandelier = ItemsOutpostBatch14Catalog.PersistenceEntries
            .Single(e => e.AssetName == "DA_Persistence_OutpostFurnitureRecipe_Chandelier_01_A");
        Assert.Equal("Online.Item.Recipes.OutpostFurniture.Chandelier_01_A", chandelier.IdentifierTagName);
        Assert.Equal(1400014392, chandelier.AssetId);

        ItemsOutpostBatch14PersistenceEntry constructionLight = ItemsOutpostBatch14Catalog.PersistenceEntries
            .Single(e => e.AssetName == "DA_Persistence_OutpostFurnitureRecipe_ConstructionLight_01_A");
        Assert.Equal("Online.Item.Recipes.OutpostFurniture.ConstructionLight_01_A", constructionLight.IdentifierTagName);
        Assert.Equal(-644916964, constructionLight.AssetId);
    }

    [Fact]
    public void UiMetadataAndUndecodedExportsPreserveNullFields()
    {
        Assert.All(ItemsOutpostBatch14Catalog.UiMetadataEntries, entry =>
        {
            Assert.Null(entry.PersistenceDataAsset);
            Assert.NotNull(entry.ItemName);
            Assert.Equal("StringTableEntry", entry.ItemName.History);
            Assert.Equal("/Game/Pioneer/UI/Localization/ST_Outpost_Furniture_Recipes.ST_Outpost_Furniture_Recipes", entry.ItemName.Namespace);
            Assert.False(string.IsNullOrWhiteSpace(entry.ItemName.Key));
            Assert.Null(entry.ItemName.Source);
            Assert.Contains("UI.ItemClassification.Category.Recipe.OutpostFurniture", entry.DisplayTags);
            Assert.Equal("/Game/Pioneer/Items/Outpost/FurnitureRecipes/Shared/T_UI_Icon_FurnitureRecipes_01.T_UI_Icon_FurnitureRecipes_01", entry.IconPath);
            Assert.Equal(entry.IconPath, entry.BigIconPath);
        });

        ItemsOutpostBatch14UiMetadataEntry shelf = ItemsOutpostBatch14Catalog.UiMetadataEntries
            .Single(e => e.AssetName == "DA_UIMetaData_OutpostFurnitureRecipe_Chambers_Shelf_01_A");
        Assert.Null(shelf.QualityLevel);

        ItemsOutpostBatch14UiMetadataEntry chandelier = ItemsOutpostBatch14Catalog.UiMetadataEntries
            .Single(e => e.AssetName == "DA_UIMetaData_OutpostFurnitureRecipe_Chandelier_01_A");
        Assert.Equal(5, chandelier.QualityLevel);

        Assert.All(ItemsOutpostBatch14Catalog.UndecodedExports, entry =>
        {
            Assert.Equal("error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", entry.SchemaStatus);
            Assert.Null(entry.Properties);
            Assert.True(entry.SerialSize > 0);
        });
    }
}
