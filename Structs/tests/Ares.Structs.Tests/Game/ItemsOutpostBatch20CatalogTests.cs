using System.Collections.Immutable;
using Ares.Structs.Game.Items;

namespace Ares.Structs.Tests.Game;

/// <summary>
/// Focused tests verifying cooked values and explicit <c>null</c> placeholders in <see cref="ItemsOutpostBatch20Catalog"/>.
/// </summary>
public sealed class ItemsOutpostBatch20CatalogTests
{
    [Fact]
    public void PersistenceEntries_ContainsThirteenEntriesWithVerbatimAssetIds()
    {
        ImmutableArray<ItemsOutpostBatch20PersistenceEntry> entries = ItemsOutpostBatch20Catalog.PersistenceEntries;

        Assert.Equal(13, entries.Length);
        Assert.Equal(13, entries.Select(e => e.Name).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(-1286522686, entries.Single(e => e.Name == "DA_Persistence_OutpostFurnitureRecipe_Shelves_02_A").AssetId);
        Assert.Equal(-1371890901, entries.Single(e => e.Name == "DA_Persistence_OutpostFurnitureRecipe_WeaponDisplay_01_A").AssetId);
    }

    [Fact]
    public void UiMetaDataEntries_ContainsTwelveEntriesWithNullUndecodedFields()
    {
        ImmutableArray<ItemsOutpostBatch20UiMetaDataEntry> entries = ItemsOutpostBatch20Catalog.UiMetaDataEntries;

        Assert.Equal(12, entries.Length);
        Assert.Equal(12, entries.Select(e => e.Name).Distinct(StringComparer.Ordinal).Count());
        Assert.DoesNotContain(entries, e => e.Name.Contains("WeaponDisplay_01_A", StringComparison.Ordinal));

        foreach (ItemsOutpostBatch20UiMetaDataEntry entry in entries)
        {
            Assert.Null(entry.OuterMetaDataAssetProperties);
            Assert.Equal("UIGameplayItemMetaDataItem_0", entry.ExportName);
            Assert.Null(entry.PersistenceDataAsset);
            Assert.Null(entry.ItemName.Source);
            Assert.Null(entry.TinyIconPath);
            Assert.Equal("/Game/Pioneer/UI/Localization/ST_Outpost_Furniture_Recipes.ST_Outpost_Furniture_Recipes", entry.ItemName.Namespace);
            Assert.Equal("UI.ItemClassification.Category.Recipe.OutpostFurniture", Assert.Single(entry.DisplayTags));
            Assert.Equal("/Game/Pioneer/Items/Outpost/FurnitureRecipes/Shared/T_UI_Icon_FurnitureRecipes_01.T_UI_Icon_FurnitureRecipes_01", entry.IconPath);
            Assert.Equal(entry.IconPath, entry.BigIconPath);
        }

        Assert.Equal(1, entries.Single(e => e.Name == "DA_UIMetaData_OutpostFurnitureRecipe_Stash_01_A").QualityLevel);
        Assert.Equal(2, entries.Single(e => e.Name == "DA_UIMetaData_OutpostFurnitureRecipe_Stash_01_B").QualityLevel);
        Assert.Equal(3, entries.Single(e => e.Name == "DA_UIMetaData_OutpostFurnitureRecipe_Stash_01_C").QualityLevel);
        Assert.Equal(4, entries.Single(e => e.Name == "DA_UIMetaData_OutpostFurnitureRecipe_Stash_01_D").QualityLevel);
    }
}
