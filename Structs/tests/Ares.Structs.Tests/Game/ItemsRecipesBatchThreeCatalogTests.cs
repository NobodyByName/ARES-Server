using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

public sealed class ItemsRecipesBatchThreeCatalogTests
{
    [Fact]
    public void CatalogCountsAndUniquenessMatchExtractedBatch()
    {
        Assert.Equal(13, ItemsRecipesBatchThreeCatalog.PersistenceEntries.Length);
        Assert.Equal(12, ItemsRecipesBatchThreeCatalog.UiMetaDataEntries.Length);

        HashSet<string> allPackages = ItemsRecipesBatchThreeCatalog.PersistenceEntries
            .Select(static x => x.DataAssetPackage)
            .Concat(ItemsRecipesBatchThreeCatalog.UiMetaDataEntries.Select(static x => x.DataAssetPackage))
            .ToHashSet();
        Assert.Equal(25, allPackages.Count);
    }

    [Fact]
    public void PersistenceEntriesPreserveExactIdentifiersAndAssetIds()
    {
        Assert.Equal("DA_Persistence_Recipe_ItemSkin_Corto01", ItemsRecipesBatchThreeCatalog.PersistenceEntries[0].Name);
        Assert.Equal("Online.Item.Recipe.ItemSkin_Corto01", ItemsRecipesBatchThreeCatalog.PersistenceEntries[0].IdentifierTag);
        Assert.Equal(-184462684, ItemsRecipesBatchThreeCatalog.PersistenceEntries[0].AssetId);

        Assert.Equal("DA_Persistence_Recipe_ItemSkin_Outlander", ItemsRecipesBatchThreeCatalog.PersistenceEntries[6].Name);
        Assert.Equal("Online.Item.Recipe.ItemSkin.Outlander", ItemsRecipesBatchThreeCatalog.PersistenceEntries[6].IdentifierTag);
        Assert.Equal(-500829351, ItemsRecipesBatchThreeCatalog.PersistenceEntries[6].AssetId);

        Assert.Equal("DA_Persistence_Recipe_ItemSkin_Theraphosa", ItemsRecipesBatchThreeCatalog.PersistenceEntries[^1].Name);
        Assert.Equal("Online.Item.Recipe.ItemSkin.Theraphosa", ItemsRecipesBatchThreeCatalog.PersistenceEntries[^1].IdentifierTag);
        Assert.Equal(-720862347, ItemsRecipesBatchThreeCatalog.PersistenceEntries[^1].AssetId);
    }

    [Fact]
    public void UiMetaDataEntriesPreserveUndecodedNullsQualityAndKeys()
    {
        Assert.All(
            ItemsRecipesBatchThreeCatalog.UiMetaDataEntries,
            static item =>
            {
                Assert.Null(item.OuterMetaData);
                Assert.Null(item.PersistenceDataAssetPath);
                Assert.Null(item.DescriptionNamespace);
                Assert.Null(item.DescriptionKey);
                Assert.Equal(["UI.ItemClassification.Category.Recipe.ItemSkin"], item.DisplayTags);
            });

        ItemsRecipesBatch3UiMetaDataDefinition corto = ItemsRecipesBatchThreeCatalog.UiMetaDataEntries[0];
        Assert.Equal(4, corto.QualityLevel);
        Assert.Equal("ID_CUSTOMIZATION_STENCIL_CORTO", corto.ItemNameKey);

        ItemsRecipesBatch3UiMetaDataDefinition dustStroke = ItemsRecipesBatchThreeCatalog.UiMetaDataEntries[1];
        Assert.Equal(3, dustStroke.QualityLevel);
        Assert.Equal("ID_CUSTOMIZATION_STENCIL_DUST_STROKE_CAMO", dustStroke.ItemNameKey);

        ItemsRecipesBatch3UiMetaDataDefinition outlander = ItemsRecipesBatchThreeCatalog.UiMetaDataEntries[6];
        Assert.Equal(5, outlander.QualityLevel);
        Assert.Equal("ID_CUSTOMIZATION_STENCIL_OUTLANDER", outlander.ItemNameKey);
    }
}
