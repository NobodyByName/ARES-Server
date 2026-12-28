using System.Collections.Immutable;
using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

/// <summary>
/// Focused tests verifying cooked values and explicit <c>null</c> placeholders in <see cref="OnlineItemsBatch7Catalog"/>.
/// </summary>
public sealed class OnlineItemsBatch7CatalogTests
{
    [Fact]
    public void Objects_ContainAllNineItemsWithExpectedReleaseTagsAndNullPersistenceRefs()
    {
        ImmutableArray<OnlineItemBatch7ObjectDefinition> objects = OnlineItemsBatch7Catalog.Objects;

        Assert.Equal(9, objects.Length);
        Assert.Equal(9, objects.Select(o => o.Name).Distinct(StringComparer.Ordinal).Count());
        foreach (OnlineItemBatch7ObjectDefinition o in objects)
        {
            Assert.Equal(2, o.DevelopmentAvailability);
            Assert.Null(o.PersistenceDataAssetPath);
            Assert.Contains("Item.Flag.Unlock", o.Tags);
            Assert.Contains("Item.Flag.Persistent", o.Tags);
            Assert.Contains("Outpost.ItemType.Unlock", o.Tags);
        }

        Assert.Equal(8, objects.Count(o => o.Tags.Contains("Online.Release.2.0")));
        Assert.Equal(1, objects.Count(o => o.Tags.Contains("Online.Release.2.9")));
        Assert.Contains("Item.Flag.Unique", OnlineItemsBatch7Catalog.OiCastIronStove.Tags);
    }

    [Fact]
    public void Persistence_ContainsAllEightUniqueAssetIdsAndIdentifiers()
    {
        ImmutableArray<OnlineItemBatch7PersistenceDefinition> persistence = OnlineItemsBatch7Catalog.Persistence;

        Assert.Equal(8, persistence.Length);
        Assert.Equal(8, persistence.Select(p => p.AssetId).Distinct().Count());
        Assert.Equal(8, persistence.Select(p => p.IdentifierTag).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal("Online.Item.Unlock.OutpostFurniture.BarTable_01_A", OnlineItemsBatch7Catalog.PersistenceBarTable01A.IdentifierTag);
        Assert.Equal(-828630404, OnlineItemsBatch7Catalog.PersistenceBarTable01A.AssetId);
        Assert.Equal("Online.Item.Unlock.OutpostFurniture.CastIronStove", OnlineItemsBatch7Catalog.PersistenceCastIronStove.IdentifierTag);
        Assert.Equal(-136747816, OnlineItemsBatch7Catalog.PersistenceCastIronStove.AssetId);
    }

    [Fact]
    public void MetaData_ContainsAllEightItemsWithNullOuterWrapperAndPersistenceRefs()
    {
        ImmutableArray<OnlineItemBatch7MetaDataDefinition> metaData = OnlineItemsBatch7Catalog.MetaData;

        Assert.Equal(8, metaData.Length);
        foreach (OnlineItemBatch7MetaDataDefinition m in metaData)
        {
            Assert.Equal("ID_INVENTORY_MISSING_FURNITUREBLUEPRINT", m.UnlockDescriptionKey);
            Assert.Null(m.PersistenceDataAssetPath);
            Assert.Null(m.OuterMetaDataProperties);
        }
    }
}
