using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

public sealed class ItemsRecipesBatchFourCatalogTests
{
    [Fact]
    public void CatalogCountsAndUniquenessMatchExtractedBatch()
    {
        Assert.Equal(14, ItemsRecipesBatchFourCatalog.PersistenceEntries.Length);
        Assert.Equal(11, ItemsRecipesBatchFourCatalog.UiMetaDataEntries.Length);

        HashSet<string> allPackages = ItemsRecipesBatchFourCatalog.PersistenceEntries
            .Select(static x => x.DataAssetPackage)
            .Concat(ItemsRecipesBatchFourCatalog.UiMetaDataEntries.Select(static x => x.DataAssetPackage))
            .ToHashSet();
        Assert.Equal(25, allPackages.Count);
    }

    [Fact]
    public void PersistenceEntriesPreserveExactIdentifiersAndAssetIds()
    {
        Assert.Equal("DA_Persistence_Recipe_ItemSkin_Tortoise01", ItemsRecipesBatchFourCatalog.PersistenceEntries[0].Name);
        Assert.Equal("Online.Item.Recipe.ItemSkin_Tortoise01", ItemsRecipesBatchFourCatalog.PersistenceEntries[0].IdentifierTag);
        Assert.Equal(-1617680963, ItemsRecipesBatchFourCatalog.PersistenceEntries[0].AssetId);

        Assert.Equal("DA_Persistence_Recipe_ItemSkin_Yeti", ItemsRecipesBatchFourCatalog.PersistenceEntries[1].Name);
        Assert.Equal("Online.Item.Recipe.ItemSkin.Yeti", ItemsRecipesBatchFourCatalog.PersistenceEntries[1].IdentifierTag);
        Assert.Equal(2023639655, ItemsRecipesBatchFourCatalog.PersistenceEntries[1].AssetId);

        Assert.Equal("DA_Persistence_Recipe_Recipe_ARCCuircuitBoard", ItemsRecipesBatchFourCatalog.PersistenceEntries[6].Name);
        Assert.Equal("Online.Item.Recipe.Recipe_ARCCuircuitBoard", ItemsRecipesBatchFourCatalog.PersistenceEntries[6].IdentifierTag);
        Assert.Equal(915460764, ItemsRecipesBatchFourCatalog.PersistenceEntries[6].AssetId);

        Assert.Equal("DA_Persistence_Recipe_Recipe_Anvil", ItemsRecipesBatchFourCatalog.PersistenceEntries[^1].Name);
        Assert.Equal("Online.Item.Recipe.Recipe_Anvil", ItemsRecipesBatchFourCatalog.PersistenceEntries[^1].IdentifierTag);
        Assert.Equal(-348089449, ItemsRecipesBatchFourCatalog.PersistenceEntries[^1].AssetId);
    }

    [Fact]
    public void UiMetaDataEntriesPreserveUndecodedNullsQualityAndKeys()
    {
        Assert.All(
            ItemsRecipesBatchFourCatalog.UiMetaDataEntries,
            static item =>
            {
                Assert.Null(item.OuterMetaData);
                Assert.Null(item.PersistenceDataAssetPath);
            });

        ItemsRecipesBatch4UiMetaDataDefinition tortoise = ItemsRecipesBatchFourCatalog.UiMetaDataEntries[1];
        Assert.Equal(4, tortoise.QualityLevel);
        Assert.Equal("ID_CUSTOMIZATION_STENCIL_TORTOISE", tortoise.ItemNameKey);
        Assert.Equal(["UI.ItemClassification.Category.Recipe.ItemSkin"], tortoise.DisplayTags);
        Assert.Equal(
            "/Game/Pioneer/Items/Recipes/ItemSkin_Tortoise01/T_UI_Icon_Recipe_ItemSkin_Tortoise01.T_UI_Icon_Recipe_ItemSkin_Tortoise01",
            tortoise.IconPath);

        ItemsRecipesBatch4UiMetaDataDefinition launcher = ItemsRecipesBatchFourCatalog.UiMetaDataEntries[3];
        Assert.Null(launcher.QualityLevel);
        Assert.Equal("ID_ITEMNAMES_RECIPES_LAUNCHER_ANTIARC_SINGLESHOT_01_ALTERNATIVE2", launcher.ItemNameKey);
        Assert.Equal("ID_ITEMDESCRIPTIONS_RECIPES_LAUNCHER_ANTIARC_SINGLESHOT_01_ALTERNATIVE2", launcher.DescriptionKey);
        Assert.Equal(["UI.ItemClassification.Category.Recipe"], launcher.DisplayTags);

        ItemsRecipesBatch4UiMetaDataDefinition looting = ItemsRecipesBatchFourCatalog.UiMetaDataEntries[5];
        Assert.Null(looting.QualityLevel);
        Assert.Null(looting.DescriptionNamespace);
        Assert.Null(looting.DescriptionKey);
        Assert.Equal("ID_ITEMNAMES_RECIPES_LOOTING_AGUMENT_III_DBNO_RECIPE", looting.ItemNameKey);

        ItemsRecipesBatch4UiMetaDataDefinition descender = ItemsRecipesBatchFourCatalog.UiMetaDataEntries[6];
        Assert.Equal("ID_ITEMDESCRIPTIONS_RECIPES_POWERED_DESCENDER_RECIPE", descender.DescriptionKey);
    }
}
