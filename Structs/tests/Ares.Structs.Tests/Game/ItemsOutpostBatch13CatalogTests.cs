using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

public sealed class ItemsOutpostBatch13CatalogTests
{
    [Fact]
    public void CatalogCountsMatchExtractedBatch()
    {
        Assert.Equal(25, ItemsOutpostBatch13Catalog.PackageCount);
        Assert.Equal(37, ItemsOutpostBatch13Catalog.ExportCount);
        Assert.Equal(25, ItemsOutpostBatch13Catalog.CompleteExportCount);
        Assert.Equal(12, ItemsOutpostBatch13Catalog.UndecodedExportCount);

        Assert.Equal(11, ItemsOutpostBatch13Catalog.PersistenceEntries.Count);
        Assert.Equal(2, ItemsOutpostBatch13Catalog.FurnitureEntries.Count);
        Assert.Equal(12, ItemsOutpostBatch13Catalog.UiMetadataEntries.Count);
        Assert.Equal(12, ItemsOutpostBatch13Catalog.UndecodedExports.Count);

        int completeCount = ItemsOutpostBatch13Catalog.PersistenceEntries.Count
            + ItemsOutpostBatch13Catalog.FurnitureEntries.Count
            + ItemsOutpostBatch13Catalog.UiMetadataEntries.Count;
        Assert.Equal(ItemsOutpostBatch13Catalog.CompleteExportCount, completeCount);
        Assert.Equal(
            ItemsOutpostBatch13Catalog.ExportCount,
            completeCount + ItemsOutpostBatch13Catalog.UndecodedExports.Count);
    }

    [Fact]
    public void PersistenceEntriesPreserveVerbatimTagsAndAssetIds()
    {
        Assert.All(ItemsOutpostBatch13Catalog.PersistenceEntries, entry =>
        {
            Assert.False(string.IsNullOrWhiteSpace(entry.AssetName));
            Assert.StartsWith("/Game/Pioneer/Items/Outpost/", entry.PackagePath, StringComparison.Ordinal);
            Assert.False(string.IsNullOrWhiteSpace(entry.IdentifierTagName));
        });

        ItemsOutpostBatch13PersistenceEntry desk = ItemsOutpostBatch13Catalog.PersistenceEntries
            .Single(e => e.AssetName == "DA_Persistence_OutpostFurniture_Wrh_Desk_01_A");
        Assert.Equal("Online.Item.OutpostFurniture.SM_Wrh_Desk_01_A", desk.IdentifierTagName);

        ItemsOutpostBatch13PersistenceEntry recipe = ItemsOutpostBatch13Catalog.PersistenceEntries
            .Single(e => e.AssetName == "DA_Persistence_OutpostFurnitureRecipe_AlpineWardrobe_01");
        Assert.Equal("Online.Item.Recipes.OutpostFurniture.AlpineWardrobe_01", recipe.IdentifierTagName);
        Assert.Equal(-1644779904, recipe.AssetId);
    }

    [Fact]
    public void FurnitureEntriesPreserveSlotsAndNullAbsentFields()
    {
        Assert.All(ItemsOutpostBatch13Catalog.FurnitureEntries, entry =>
        {
            Assert.Equal(2, entry.DevelopmentAvailability);
            Assert.NotNull(entry.MeshPath);
            Assert.Null(entry.PersistenceDataAsset);
            Assert.Contains("Online.Release.2.0", entry.Tags);
            Assert.All(entry.Slots, slot => Assert.Null(slot.SlotDataAsset));
        });

        ItemsOutpostBatch13FurnitureEntry desk = ItemsOutpostBatch13Catalog.FurnitureEntries
            .Single(e => e.AssetName == "DA_OutpostFurniture_Wrh_Desk_01_A");
        Assert.Equal(4, desk.Slots.Count);
        Assert.Equal("/Game/Pioneer/Environment/Props/Warehouse/Desk_01/SM_Wrh_Desk_01_A.SM_Wrh_Desk_01_A", desk.MeshPath);
        Assert.Equal(5, desk.RandomYawRange);

        ItemsOutpostBatch13FurnitureEntry drawers = ItemsOutpostBatch13Catalog.FurnitureEntries
            .Single(e => e.AssetName == "DA_OutpostFurniture_Wrh_Drawers_01_A");
        Assert.Equal(5, drawers.Slots.Count);
        Assert.Equal("/Game/Pioneer/Environment/Props/Warehouse/Drawers_01/SM_Wrh_Drawers_01_A.SM_Wrh_Drawers_01_A", drawers.MeshPath);
    }

    [Fact]
    public void UiMetadataAndUndecodedExportsPreserveNullFields()
    {
        Assert.All(ItemsOutpostBatch13Catalog.UiMetadataEntries, entry =>
        {
            Assert.Null(entry.PersistenceDataAsset);
            Assert.NotNull(entry.IconPath);
            Assert.NotEmpty(entry.DisplayTags);
            Assert.NotNull(entry.QualityLevel);
            if (entry.ExportName == "UIOutpostItemMetaDataItem_0")
            {
                Assert.NotNull(entry.DisplayName);
                Assert.Null(entry.ItemName);
                Assert.Null(entry.BigIconPath);
                Assert.Null(entry.DisplayName.Source);
            }
            else
            {
                Assert.Equal("UIGameplayItemMetaDataItem_0", entry.ExportName);
                Assert.NotNull(entry.ItemName);
                Assert.Null(entry.DisplayName);
                Assert.NotNull(entry.BigIconPath);
                Assert.Null(entry.ItemName.Source);
            }
        });

        Assert.All(ItemsOutpostBatch13Catalog.UndecodedExports, entry =>
        {
            Assert.Equal("error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", entry.SchemaStatus);
            Assert.Null(entry.Properties);
            Assert.True(entry.SerialSize > 0);
        });
    }
}
