using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

public sealed class InventoryContentSlotsBatch1CatalogTests
{
    [Fact]
    public void ContentSlotEntries_ContainAllSixteenExtractedEntriesWithNullUnresolvedRefs()
    {
        IReadOnlyList<InventoryContentSlotBatch1Entry> entries =
            InventoryContentSlotsBatch1Catalog.ContentSlotEntries;

        Assert.Equal(16, entries.Count);

        HashSet<string> packageNames = new(StringComparer.Ordinal);
        HashSet<string> assetPaths = new(StringComparer.Ordinal);

        foreach (InventoryContentSlotBatch1Entry entry in entries)
        {
            Assert.False(string.IsNullOrWhiteSpace(entry.PackageName));
            Assert.StartsWith("/Game/Pioneer/InventoryAssets/ContentSlots/", entry.AssetPath, StringComparison.Ordinal);
            Assert.Null(entry.PersistenceDataAssetPath);
            Assert.NotEmpty(entry.AllowedItemsQuery.TagDictionary);
            Assert.NotEmpty(entry.AllowedItemsQuery.QueryTokenStream);
            Assert.False(string.IsNullOrWhiteSpace(entry.AllowedItemsQuery.AutoDescription));
            Assert.Equal(2, entry.DevelopmentAvailability);
            Assert.Contains("Item.Flag.Persistent", entry.Tags);
            Assert.Contains("Online.Release.Base", entry.Tags);
            Assert.True(packageNames.Add(entry.PackageName));
            Assert.True(assetPaths.Add(entry.AssetPath));
        }

        Assert.Equal(
            " ANY( Inventory.ItemType )",
            InventoryContentSlotsBatch1Catalog.ContentSlotAnyItem.AllowedItemsQuery.AutoDescription);
        Assert.Equal(
            3,
            InventoryContentSlotsBatch1Catalog.ContentSlotArmorHeavy.AllowedItemsQuery.TagDictionary.Count);
        Assert.Contains(
            "Inventory.ItemType.Weapon",
            InventoryContentSlotsBatch1Catalog.ContentSlotSafePocket.AllowedItemsQuery.TagDictionary);
    }

    [Fact]
    public void PersistenceEntries_PreserveVerbatimTagsAndAssetIds()
    {
        IReadOnlyList<InventoryContentSlotPersistenceBatch1Entry> entries =
            InventoryContentSlotsBatch1Catalog.PersistenceEntries;

        Assert.Equal(9, entries.Count);

        HashSet<string> packageNames = new(StringComparer.Ordinal);
        HashSet<string> assetPaths = new(StringComparer.Ordinal);
        HashSet<string> tags = new(StringComparer.Ordinal);
        HashSet<int> assetIds = new();

        foreach (InventoryContentSlotPersistenceBatch1Entry entry in entries)
        {
            Assert.False(string.IsNullOrWhiteSpace(entry.PackageName));
            Assert.StartsWith("/Game/Pioneer/InventoryAssets/ContentSlots/", entry.AssetPath, StringComparison.Ordinal);
            Assert.StartsWith("Online.Item.Inventory.ContentSlot.", entry.IdentifierTag, StringComparison.Ordinal);
            Assert.True(packageNames.Add(entry.PackageName));
            Assert.True(assetPaths.Add(entry.AssetPath));
            Assert.True(tags.Add(entry.IdentifierTag));
            Assert.True(assetIds.Add(entry.AssetId));
        }

        Assert.Equal(
            "Online.Item.Inventory.ContentSlot.Generic",
            InventoryContentSlotsBatch1Catalog.PersistenceAnyItem.IdentifierTag);
        Assert.Equal(1440007245, InventoryContentSlotsBatch1Catalog.PersistenceAnyItem.AssetId);

        Assert.Equal(
            "Online.Item.Inventory.ContentSlot.Armor.Any",
            InventoryContentSlotsBatch1Catalog.PersistenceArmorGeneric.IdentifierTag);
        Assert.Equal(-729631616, InventoryContentSlotsBatch1Catalog.PersistenceArmorGeneric.AssetId);

        Assert.Equal(
            "Online.Item.Inventory.ContentSlot.Auxiliary.Trinket",
            InventoryContentSlotsBatch1Catalog.PersistenceAuxiliaryTrinket.IdentifierTag);
        Assert.Equal(-385059589, InventoryContentSlotsBatch1Catalog.PersistenceAuxiliaryTrinket.AssetId);
    }
}
