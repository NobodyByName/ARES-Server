using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

public sealed class ItemsRecipesBatchOneCatalogTests
{
    [Fact]
    public void CatalogCountsAndUniquenessMatchExtractedBatch()
    {
        Assert.Equal(13, ItemsRecipesBatchOneCatalog.PersistenceEntries.Length);
        Assert.Equal(12, ItemsRecipesBatchOneCatalog.UiMetaDataEntries.Length);

        HashSet<string> allPackages = ItemsRecipesBatchOneCatalog.PersistenceEntries
            .Select(static x => x.DataAssetPackage)
            .Concat(ItemsRecipesBatchOneCatalog.UiMetaDataEntries.Select(static x => x.DataAssetPackage))
            .ToHashSet();
        Assert.Equal(25, allPackages.Count);
    }

    [Fact]
    public void PersistenceEntriesPreserveExactIdentifiersAndAssetIds()
    {
        Assert.Equal("DA_Persistence_Recipe_AdvancedCameraRecipe", ItemsRecipesBatchOneCatalog.PersistenceEntries[0].Name);
        Assert.Equal("Online.Item.Recipe.AdvancedCameraRecipe", ItemsRecipesBatchOneCatalog.PersistenceEntries[0].IdentifierTag);
        Assert.Equal(-218898552, ItemsRecipesBatchOneCatalog.PersistenceEntries[0].AssetId);

        Assert.Equal("DA_Persistence_Recipe_CombatAgumentIIIFlankingRecipe", ItemsRecipesBatchOneCatalog.PersistenceEntries[8].Name);
        Assert.Equal("Online.Item.Recipe.CombatAgumentIIIFlankingRecipe", ItemsRecipesBatchOneCatalog.PersistenceEntries[8].IdentifierTag);
        Assert.Equal(-553283088, ItemsRecipesBatchOneCatalog.PersistenceEntries[8].AssetId);

        Assert.Equal("DA_Persistence_Recipe_DolabraRecipe", ItemsRecipesBatchOneCatalog.PersistenceEntries[^1].Name);
        Assert.Equal("Online.Item.Recipe.DolabraRecipe", ItemsRecipesBatchOneCatalog.PersistenceEntries[^1].IdentifierTag);
        Assert.Equal(-979794626, ItemsRecipesBatchOneCatalog.PersistenceEntries[^1].AssetId);
    }

    [Fact]
    public void UiMetaDataEntriesPreserveUndecodedNullsAndDisplayMetadata()
    {
        Assert.All(
            ItemsRecipesBatchOneCatalog.UiMetaDataEntries,
            static item =>
            {
                Assert.Null(item.OuterMetaData);
                Assert.Null(item.PersistenceDataAssetPath);
                Assert.Equal(["UI.ItemClassification.Category.Recipe"], item.DisplayTags);
                Assert.Equal("/Game/Pioneer/Items/Shared/T_UI_Icon_Recipe.T_UI_Icon_Recipe", item.IconPath);
                Assert.Equal("/Game/Pioneer/Items/Shared/T_UI_Icon_Recipe.T_UI_Icon_Recipe", item.BigIconPath);
            });

        Assert.Equal("ID_ITEMNAMES_RECIPES_ADVANCEDCAMERARECIPE", ItemsRecipesBatchOneCatalog.UiMetaDataEntries[0].ItemNameKey);
        Assert.Equal("ID_ITEMDESCRIPTIONS_RECIPES_ADVANCEDCAMERARECIPE_DESCRIPTION", ItemsRecipesBatchOneCatalog.UiMetaDataEntries[0].DescriptionKey);

        Assert.Equal("ID_ITEMNAMES_RECIPES_BETTINA_BLUEPRINT", ItemsRecipesBatchOneCatalog.UiMetaDataEntries[1].ItemNameKey);
        Assert.Null(ItemsRecipesBatchOneCatalog.UiMetaDataEntries[1].DescriptionNamespace);
        Assert.Null(ItemsRecipesBatchOneCatalog.UiMetaDataEntries[1].DescriptionKey);
    }
}
