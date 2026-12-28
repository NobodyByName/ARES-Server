using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

public sealed class ItemsRecipesBatchTwoCatalogTests
{
    [Fact]
    public void CatalogCountsAndUniquenessMatchExtractedBatch()
    {
        Assert.Equal(12, ItemsRecipesBatchTwoCatalog.PersistenceEntries.Length);
        Assert.Equal(13, ItemsRecipesBatchTwoCatalog.UiMetaDataEntries.Length);

        HashSet<string> allPackages = ItemsRecipesBatchTwoCatalog.PersistenceEntries
            .Select(static x => x.DataAssetPackage)
            .Concat(ItemsRecipesBatchTwoCatalog.UiMetaDataEntries.Select(static x => x.DataAssetPackage))
            .ToHashSet();
        Assert.Equal(25, allPackages.Count);
    }

    [Fact]
    public void PersistenceEntriesPreserveExactIdentifiersAndAssetIds()
    {
        Assert.Equal("DA_Persistence_Recipe_ExtendedBarrel02Recipe", ItemsRecipesBatchTwoCatalog.PersistenceEntries[0].Name);
        Assert.Equal("Online.Item.Recipe.ExtendedBarrel02Recipe", ItemsRecipesBatchTwoCatalog.PersistenceEntries[0].IdentifierTag);
        Assert.Equal(1721473694, ItemsRecipesBatchTwoCatalog.PersistenceEntries[0].AssetId);

        Assert.Equal("DA_Persistence_Recipe_ItemSkin_Banshee", ItemsRecipesBatchTwoCatalog.PersistenceEntries[6].Name);
        Assert.Equal("Online.Item.Recipe.ItemSkin.Banshee", ItemsRecipesBatchTwoCatalog.PersistenceEntries[6].IdentifierTag);
        Assert.Equal(951222740, ItemsRecipesBatchTwoCatalog.PersistenceEntries[6].AssetId);

        Assert.Equal("DA_Persistence_Recipe_ItemSkin_CommonYellow", ItemsRecipesBatchTwoCatalog.PersistenceEntries[^1].Name);
        Assert.Equal("Online.Item.Recipe.ItemSkin.CommonYellow", ItemsRecipesBatchTwoCatalog.PersistenceEntries[^1].IdentifierTag);
        Assert.Equal(1910585576, ItemsRecipesBatchTwoCatalog.PersistenceEntries[^1].AssetId);
    }

    [Fact]
    public void UiMetaDataEntriesPreserveUndecodedNullsQualityAndVerbatimKeys()
    {
        Assert.All(
            ItemsRecipesBatchTwoCatalog.UiMetaDataEntries,
            static item =>
            {
                Assert.Null(item.OuterMetaData);
                Assert.Null(item.PersistenceDataAssetPath);
            });

        ItemsRecipesBatch2UiMetaDataDefinition dolabra = ItemsRecipesBatchTwoCatalog.UiMetaDataEntries[0];
        Assert.Equal("ID_ITEMNAMES_RECIPES_SHOTGUN_ENERGY_ADJUSTABLE_01", dolabra.ItemNameKey);
        Assert.Null(dolabra.DescriptionKey);
        Assert.Null(dolabra.QualityLevel);

        ItemsRecipesBatch2UiMetaDataDefinition banshee = ItemsRecipesBatchTwoCatalog.UiMetaDataEntries[7];
        Assert.Equal(4, banshee.QualityLevel);
        Assert.Equal("ID_OUTFITVARIATION_EMPYREAN", banshee.ItemNameKey);
        Assert.Equal(["UI.ItemClassification.Category.Recipe.ItemSkin"], banshee.DisplayTags);

        ItemsRecipesBatch2UiMetaDataDefinition commonRed = ItemsRecipesBatchTwoCatalog.UiMetaDataEntries[11];
        Assert.Equal(2, commonRed.QualityLevel);
        Assert.Equal("ID_CUSTOMIZATION_STENCIL_COMMON_COMMON_RED", commonRed.ItemNameKey);

        ItemsRecipesBatch2UiMetaDataDefinition commonYellow = ItemsRecipesBatchTwoCatalog.UiMetaDataEntries[12];
        Assert.Equal(2, commonYellow.QualityLevel);
        Assert.Equal("ID_CUSTOMIZATION_STENCIL_COMMON_COMMON_YELLOW", commonYellow.ItemNameKey);
    }
}
