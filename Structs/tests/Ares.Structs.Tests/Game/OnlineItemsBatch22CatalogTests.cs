using System.Collections.Immutable;
using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

/// <summary>
/// Focused tests verifying cooked values and explicit <c>null</c> placeholders in <see cref="OnlineItemsBatch22Catalog"/>.
/// </summary>
public sealed class OnlineItemsBatch22CatalogTests
{
    [Fact]
    public void Objects_ContainAllEightItemsWithExpectedReleaseTagsAndNullPersistenceRefs()
    {
        ImmutableArray<OnlineItemBatch22ObjectDefinition> objects = OnlineItemsBatch22Catalog.Objects;

        Assert.Equal(8, objects.Length);
        Assert.Equal(8, objects.Select(o => o.Name).Distinct(StringComparer.Ordinal).Count());
        foreach (OnlineItemBatch22ObjectDefinition o in objects)
        {
            Assert.Equal(2, o.DevelopmentAvailability);
            Assert.Null(o.PersistenceDataAssetPath);
            Assert.Contains("Item.Flag.Unlock", o.Tags);
            Assert.Contains("Item.Flag.Persistent", o.Tags);
        }

        Assert.Equal(7, objects.Count(o => o.Tags.Contains("Online.Release.Base")));
        Assert.Equal(1, objects.Count(o => o.Tags.Contains("Online.Release.1.26")));
        Assert.Contains("Online.Release.1.26", OnlineItemsBatch22Catalog.OiCraftWhiteFlag.Tags);
    }

    [Fact]
    public void Persistence_ContainsAllNineUniqueAssetIdsAndVerbatimIdentifiers()
    {
        ImmutableArray<OnlineItemBatch22PersistenceDefinition> persistence = OnlineItemsBatch22Catalog.Persistence;

        Assert.Equal(9, persistence.Length);
        Assert.Equal(9, persistence.Select(p => p.AssetId).Distinct().Count());
        Assert.Equal(9, persistence.Select(p => p.IdentifierTag).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal("Online.Item.Unlock.CraftWolfPack", OnlineItemsBatch22Catalog.PersistenceCraftWolfPack.IdentifierTag);
        Assert.Equal(1626855254, OnlineItemsBatch22Catalog.PersistenceCraftWolfPack.AssetId);
        Assert.Equal("Online.Item.Unlock.CraftWhiteFlag", OnlineItemsBatch22Catalog.PersistenceCraftWhiteFlag.IdentifierTag);
        Assert.Equal(-1409265407, OnlineItemsBatch22Catalog.PersistenceCraftWhiteFlag.AssetId);
        Assert.Equal("Online.Item.Unlock.CraftUtilityAugmentT3Smoke", OnlineItemsBatch22Catalog.PersistenceCraftUtilityAugmentT3Smoke.IdentifierTag);
        Assert.Equal(28032992, OnlineItemsBatch22Catalog.PersistenceCraftUtilityAugmentT3Smoke.AssetId);
    }

    [Fact]
    public void MetaData_ContainsAllEightItemsWithNullOuterWrapperSourceAndPersistenceRefs()
    {
        ImmutableArray<OnlineItemBatch22MetaDataDefinition> metaData = OnlineItemsBatch22Catalog.MetaData;

        Assert.Equal(8, metaData.Length);
        Assert.Equal(8, metaData.Select(m => m.Name).Distinct(StringComparer.Ordinal).Count());
        foreach (OnlineItemBatch22MetaDataDefinition m in metaData)
        {
            Assert.Equal("/Game/Pioneer/UI/Localization/ST_Inventory.ST_Inventory", m.UnlockDescriptionNamespace);
            Assert.Equal("ID_INVENTORY_MISSING_RECIPE", m.UnlockDescriptionKey);
            Assert.Null(m.UnlockDescriptionSource);
            Assert.Null(m.PersistenceDataAssetPath);
            Assert.Null(m.OuterMetaDataProperties);
        }
    }
}
