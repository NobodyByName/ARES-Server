using System.Collections.Immutable;
using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

/// <summary>
/// Focused tests verifying cooked values and explicit <c>null</c> placeholders in <see cref="OnlineItemsBatch11Catalog"/>.
/// </summary>
public sealed class OnlineItemsBatch11CatalogTests
{
    [Fact]
    public void Objects_ContainAllEightItemsWithExpectedReleaseTagsAndNullPersistenceRefs()
    {
        ImmutableArray<OnlineItemBatch11ObjectDefinition> objects = OnlineItemsBatch11Catalog.Objects;

        Assert.Equal(8, objects.Length);
        Assert.Equal(8, objects.Select(o => o.Name).Distinct(StringComparer.Ordinal).Count());
        foreach (OnlineItemBatch11ObjectDefinition o in objects)
        {
            Assert.Equal(2, o.DevelopmentAvailability);
            Assert.Null(o.PersistenceDataAssetPath);
            Assert.Contains("Item.Flag.Unlock", o.Tags);
            Assert.Contains("Item.Flag.Persistent", o.Tags);
            Assert.Contains("Outpost.ItemType.Unlock", o.Tags);
            Assert.Contains("Online.Release.2.0", o.Tags);
        }
    }

    [Fact]
    public void Persistence_ContainsAllEightUniqueAssetIdsAndIdentifiers()
    {
        ImmutableArray<OnlineItemBatch11PersistenceDefinition> persistence = OnlineItemsBatch11Catalog.Persistence;

        Assert.Equal(8, persistence.Length);
        Assert.Equal(8, persistence.Select(p => p.AssetId).Distinct().Count());
        Assert.Equal(8, persistence.Select(p => p.IdentifierTag).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal("Online.Item.Unlock.OutpostFurniture.ConsoleChest_01_A", OnlineItemsBatch11Catalog.PersistenceConsoleChest01A.IdentifierTag);
        Assert.Equal(-746684134, OnlineItemsBatch11Catalog.PersistenceConsoleChest01A.AssetId);
        Assert.Equal("Online.Item.Unlock.OutpostFurniture.ConstructionLight_01_A", OnlineItemsBatch11Catalog.PersistenceConstructionLight01A.IdentifierTag);
        Assert.Equal(-1120250667, OnlineItemsBatch11Catalog.PersistenceConstructionLight01A.AssetId);
        Assert.Equal("Online.Item.Unlock.OutpostFurniture.DebrisDraped_01", OnlineItemsBatch11Catalog.PersistenceDebrisDraped01.IdentifierTag);
        Assert.Equal(-1059685166, OnlineItemsBatch11Catalog.PersistenceDebrisDraped01.AssetId);
        Assert.Equal("Online.Item.Unlock.OutpostFurniture.DebrisDraped_06", OnlineItemsBatch11Catalog.PersistenceDebrisDraped06.IdentifierTag);
        Assert.Equal(-1658527572, OnlineItemsBatch11Catalog.PersistenceDebrisDraped06.AssetId);
    }

    [Fact]
    public void MetaData_ContainsAllNineItemsWithNullOuterWrapperSourceAndPersistenceRefs()
    {
        ImmutableArray<OnlineItemBatch11MetaDataDefinition> metaData = OnlineItemsBatch11Catalog.MetaData;

        Assert.Equal(9, metaData.Length);
        Assert.Equal(9, metaData.Select(m => m.Name).Distinct(StringComparer.Ordinal).Count());
        foreach (OnlineItemBatch11MetaDataDefinition m in metaData)
        {
            Assert.Equal("/Game/Pioneer/UI/Localization/ST_Inventory.ST_Inventory", m.UnlockDescriptionNamespace);
            Assert.Equal("ID_INVENTORY_MISSING_FURNITUREBLUEPRINT", m.UnlockDescriptionKey);
            Assert.Null(m.UnlockDescriptionSource);
            Assert.Null(m.PersistenceDataAssetPath);
            Assert.Null(m.OuterMetaDataProperties);
        }
    }
}
