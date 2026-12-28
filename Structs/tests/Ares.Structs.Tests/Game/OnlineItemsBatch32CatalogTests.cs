using System.Collections.Immutable;
using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

/// <summary>
/// Focused tests verifying cooked values and explicit <c>null</c> placeholders in <see cref="OnlineItemsBatch32Catalog"/>.
/// </summary>
public sealed class OnlineItemsBatch32CatalogTests
{
    [Fact]
    public void Objects_ContainAllEightItemsWithExpectedReleaseTagsAndNullPersistenceRefs()
    {
        ImmutableArray<OnlineItemBatch32ObjectDefinition> objects = OnlineItemsBatch32Catalog.Objects;

        Assert.Equal(8, objects.Length);
        Assert.Equal(8, objects.Select(o => o.Name).Distinct(StringComparer.Ordinal).Count());
        Assert.All(objects, o =>
        {
            Assert.Equal(2, o.DevelopmentAvailability);
            Assert.Null(o.PersistenceDataAssetPath);
            Assert.Contains("Item.Flag.Unlock", o.Tags);
            Assert.Contains("Item.Flag.Persistent", o.Tags);
        });

        Assert.Equal(7, objects.Count(o => o.Tags.Contains("Online.Release.Base")));
        Assert.Equal(1, objects.Count(o => o.Tags.Contains("Online.Release.2.0")));
        Assert.Contains("Item.Flag.Unique", OnlineItemsBatch32Catalog.OiCraftBanjo.Tags);
    }

    [Fact]
    public void Persistence_ContainsAllNineUniqueAssetIdsAndVerbatimIdentifiers()
    {
        ImmutableArray<OnlineItemBatch32PersistenceDefinition> persistence = OnlineItemsBatch32Catalog.Persistence;

        Assert.Equal(9, persistence.Length);
        Assert.Equal(9, persistence.Select(p => p.AssetId).Distinct().Count());
        Assert.Equal(9, persistence.Select(p => p.IdentifierTag).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal("Online.Item.Unlock.CraftAdvancedTechnologyComponents", OnlineItemsBatch32Catalog.PersistenceCraftAdvancedTechnologyComponents.IdentifierTag);
        Assert.Equal(1529762543, OnlineItemsBatch32Catalog.PersistenceCraftAdvancedTechnologyComponents.AssetId);
        Assert.Equal("Online.Item.Unlock.CraftBanjo", OnlineItemsBatch32Catalog.PersistenceCraftBanjo.IdentifierTag);
        Assert.Equal(579100210, OnlineItemsBatch32Catalog.PersistenceCraftBanjo.AssetId);
        Assert.Equal("Online.Item.Unlock.CraftBarricadeKit", OnlineItemsBatch32Catalog.PersistenceCraftBarricadeKit.IdentifierTag);
        Assert.Equal(1012255499, OnlineItemsBatch32Catalog.PersistenceCraftBarricadeKit.AssetId);
    }

    [Fact]
    public void MetaData_ContainsAllEightItemsWithNullOuterWrapperSourceAndPersistenceRefs()
    {
        ImmutableArray<OnlineItemBatch32MetaDataDefinition> metaData = OnlineItemsBatch32Catalog.MetaData;

        Assert.Equal(8, metaData.Length);
        Assert.Equal(8, metaData.Select(m => m.Name).Distinct(StringComparer.Ordinal).Count());
        Assert.All(metaData, m =>
        {
            Assert.Equal("/Game/Pioneer/UI/Localization/ST_Inventory.ST_Inventory", m.UnlockDescriptionNamespace);
            Assert.Equal("ID_INVENTORY_MISSING_RECIPE", m.UnlockDescriptionKey);
            Assert.Null(m.UnlockDescriptionSource);
            Assert.Null(m.PersistenceDataAssetPath);
            Assert.Null(m.OuterMetaDataProperties);
        });
    }
}
