using Ares.Structs.Game.Items;

namespace Ares.Structs.Tests.Game;

public sealed class ItemsCharacterExpressionsBatch2CatalogTests
{
    [Fact]
    public void PersistenceEntries_PreserveAllNineVerbatimTagsAndAssetIds()
    {
        IReadOnlyList<CharacterExpressionPersistenceBatch2Entry> entries =
            ItemsCharacterExpressionsBatch2Catalog.PersistenceEntries;

        Assert.Equal(9, entries.Count);

        HashSet<string> packageNames = new(StringComparer.Ordinal);
        HashSet<string> assetPaths = new(StringComparer.Ordinal);
        HashSet<string> tags = new(StringComparer.Ordinal);
        HashSet<int> assetIds = new();

        foreach (CharacterExpressionPersistenceBatch2Entry entry in entries)
        {
            Assert.False(string.IsNullOrWhiteSpace(entry.PackageName));
            Assert.StartsWith("/Game/Pioneer/Items/CharacterExpressions/", entry.AssetPath, StringComparison.Ordinal);
            Assert.StartsWith("Online.Item.CharacterExpression.", entry.IdentifierTag, StringComparison.Ordinal);
            Assert.True(packageNames.Add(entry.PackageName));
            Assert.True(assetPaths.Add(entry.AssetPath));
            Assert.True(tags.Add(entry.IdentifierTag));
            Assert.True(assetIds.Add(entry.AssetId));
        }

        Assert.Equal(
            "Online.Item.CharacterExpression.ActionSlot.Any",
            ItemsCharacterExpressionsBatch2Catalog.PersistenceActionSlotAny.IdentifierTag);
        Assert.Equal(2009997924, ItemsCharacterExpressionsBatch2Catalog.PersistenceActionSlotAny.AssetId);
        Assert.Equal(
            "Online.Item.CharacterExpression.Wheel.Slot.Slot02",
            ItemsCharacterExpressionsBatch2Catalog.PersistenceWheelSlot02.IdentifierTag);
        Assert.Equal(-1441122968, ItemsCharacterExpressionsBatch2Catalog.PersistenceWheelSlot02.AssetId);
        Assert.Equal(2915815, ItemsCharacterExpressionsBatch2Catalog.PersistenceWheel02.AssetId);
    }

    [Fact]
    public void WheelSlotAndWheelEntries_PreserveQueriesAndNullUnresolvedRefs()
    {
        IReadOnlyList<CharacterExpressionWheelSlotBatch2Entry> slots =
            ItemsCharacterExpressionsBatch2Catalog.WheelSlotEntries;
        Assert.Equal(2, slots.Count);

        foreach (CharacterExpressionWheelSlotBatch2Entry slot in slots)
        {
            Assert.Null(slot.DefaultItemPath);
            Assert.Null(slot.PersistenceDataAssetPath);
            Assert.Equal(2, slot.DevelopmentAvailability);
            Assert.NotEmpty(slot.AllowedItemsQuery.TagDictionary);
            Assert.NotEmpty(slot.AllowedItemsQuery.QueryTokenStream);
            Assert.Contains("Item.Flag.Unique", slot.Tags);
            Assert.Contains("Item.Flag.Persistent", slot.Tags);
            Assert.Contains("Online.Release.Base", slot.Tags);
        }

        Assert.Contains(
            "CharacterExpression.WheelId.Wheel1",
            ItemsCharacterExpressionsBatch2Catalog.WheelSlot01.AllowedItemsQuery.TagDictionary);
        Assert.Contains(
            "CharacterExpression.WheelId.Wheel2",
            ItemsCharacterExpressionsBatch2Catalog.WheelSlot02.AllowedItemsQuery.TagDictionary);

        IReadOnlyList<CharacterExpressionWheelBatch2Entry> wheels =
            ItemsCharacterExpressionsBatch2Catalog.WheelEntries;
        Assert.Equal(2, wheels.Count);

        foreach (CharacterExpressionWheelBatch2Entry wheel in wheels)
        {
            Assert.Equal(8, wheel.EmoteSlotCount);
            Assert.Null(wheel.EmoteSlotPaths);
            Assert.Null(wheel.PersistenceDataAssetPath);
            Assert.Equal(2, wheel.DevelopmentAvailability);
            Assert.Contains("CharacterExpression.ItemType.Wheel", wheel.Tags);
        }
    }
}
