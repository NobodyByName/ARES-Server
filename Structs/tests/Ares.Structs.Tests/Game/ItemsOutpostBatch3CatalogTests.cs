using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

public sealed class ItemsOutpostBatch3CatalogTests
{
    [Fact]
    public void CatalogCountsMatchExtractedBatch()
    {
        Assert.Equal(25, ItemsOutpostBatch3Catalog.PackageCount);
        Assert.Equal(25, ItemsOutpostBatch3Catalog.ExportCount);
        Assert.Equal(25, ItemsOutpostBatch3Catalog.CompleteExportCount);
        Assert.Equal(0, ItemsOutpostBatch3Catalog.UndecodedExportCount);

        Assert.Equal(12, ItemsOutpostBatch3Catalog.PersistenceEntries.Count);
        Assert.Equal(13, ItemsOutpostBatch3Catalog.FurnitureEntries.Count);
        Assert.Equal(
            ItemsOutpostBatch3Catalog.ExportCount,
            ItemsOutpostBatch3Catalog.PersistenceEntries.Count + ItemsOutpostBatch3Catalog.FurnitureEntries.Count);
    }

    [Fact]
    public void PersistenceEntriesPreserveVerbatimIds()
    {
        ItemsOutpostBatch3PersistenceEntry barTable = ItemsOutpostBatch3Catalog.PersistenceEntries
            .Single(e => e.AssetName == "DA_Outpost_Furniture_BarTable_01_A_Persistence");
        Assert.Equal("Online.Outpost.Furniture.BarTable_01_A", barTable.IdentifierTagName);
        Assert.Equal(2025599214, barTable.AssetId);

        ItemsOutpostBatch3PersistenceEntry cafeteria = ItemsOutpostBatch3Catalog.PersistenceEntries
            .Single(e => e.AssetName == "DA_Outpost_Furniture_CafeteriaTable_01_A_Persistence");
        Assert.Equal("Online.Outpost.Furniture.CafeteriaTable_01_A", cafeteria.IdentifierTagName);
        Assert.Equal(-1642636068, cafeteria.AssetId);

        ItemsOutpostBatch3PersistenceEntry resChair03 = ItemsOutpostBatch3Catalog.PersistenceEntries
            .Single(e => e.AssetName == "DA_Outpost_Furniture_Res_Chair_03_A_Persistence");
        Assert.Equal("Online.Outpost.Furniture.Res_Chair_03_A", resChair03.IdentifierTagName);
        Assert.Equal(-161813741, resChair03.AssetId);
    }

    [Fact]
    public void FurnitureEntriesPreserveDecodedFieldsAndNullUnresolvedRefs()
    {
        Assert.All(ItemsOutpostBatch3Catalog.FurnitureEntries, entry =>
        {
            Assert.Null(entry.PersistenceDataAsset);
            Assert.Equal(2, entry.DevelopmentAvailability);
            Assert.Contains("Outpost.ItemType.Furniture.Floor", entry.Tags);
            Assert.Contains("Online.Release.2.0", entry.Tags);
            if (entry.Slots is not null)
            {
                Assert.All(entry.Slots, slot => Assert.Null(slot.SlotDataAsset));
            }
        });

        ItemsOutpostBatch3FurnitureEntry barTable = ItemsOutpostBatch3Catalog.FurnitureEntries
            .Single(e => e.AssetName == "DA_Outpost_Furniture_BarTable_01_A");
        Assert.Null(barTable.ItemType);
        Assert.NotNull(barTable.MeshPath);
        Assert.Null(barTable.ActorClassPath);
        Assert.Equal(0, barTable.RandomYawRange);
        Assert.NotNull(barTable.Slots);
        Assert.Equal(6, barTable.Slots.Count);
        Assert.NotNull(barTable.AnimationOffset);
        Assert.NotNull(barTable.CharacterAnimationsPath);

        ItemsOutpostBatch3FurnitureEntry cafeteria = ItemsOutpostBatch3Catalog.FurnitureEntries
            .Single(e => e.AssetName == "DA_Outpost_Furniture_CafeteriaTable_01_A");
        Assert.Equal(1, cafeteria.ItemType);
        Assert.Null(cafeteria.MeshPath);
        Assert.NotNull(cafeteria.ActorClassPath);
        Assert.Equal(false, cafeteria.AutomaticallyCalculateSizeTags);
        Assert.NotNull(cafeteria.Slots);
        Assert.Equal(14, cafeteria.Slots.Count);
        Assert.Null(cafeteria.AnimationOffset);
        Assert.Null(cafeteria.CharacterAnimationsPath);

        Assert.Equal(55, ItemsOutpostBatch3Catalog.FurnitureEntries.Sum(e => e.Slots?.Count ?? 0));
    }
}
