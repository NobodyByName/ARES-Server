using System.Collections.Immutable;
using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

/// <summary>
/// Focused tests verifying cooked values and explicit <c>null</c> placeholders in <see cref="OnlineItemsBatch27Catalog"/>.
/// </summary>
public sealed class OnlineItemsBatch27CatalogTests
{
    [Fact]
    public void Objects_ContainAllEightItemsWithExpectedReleaseTagsAndNullPersistenceRefs()
    {
        ImmutableArray<OnlineItemBatch27ObjectDefinition> objects = OnlineItemsBatch27Catalog.Objects;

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
        Assert.Equal(1, objects.Count(o => o.Tags.Contains("Online.Release.1.22")));
        Assert.Contains("Online.Release.1.22", OnlineItemsBatch27Catalog.OiCraftSurgeCoil.Tags);
    }

    [Fact]
    public void Persistence_ContainsAllEightUniqueAssetIdsAndVerbatimIdentifiers()
    {
        ImmutableArray<OnlineItemBatch27PersistenceDefinition> persistence = OnlineItemsBatch27Catalog.Persistence;

        Assert.Equal(8, persistence.Length);
        Assert.Equal(8, persistence.Select(p => p.AssetId).Distinct().Count());
        Assert.Equal(8, persistence.Select(p => p.IdentifierTag).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal("Online.Item.Unlock.CraftSurgeCoil", OnlineItemsBatch27Catalog.PersistenceCraftSurgeCoil.IdentifierTag);
        Assert.Equal(627013108, OnlineItemsBatch27Catalog.PersistenceCraftSurgeCoil.AssetId);
        Assert.Equal("Online.Item.Unlock.CraftSterilizedBandage", OnlineItemsBatch27Catalog.PersistenceCraftSterilizedBandage.IdentifierTag);
        Assert.Equal(645449183, OnlineItemsBatch27Catalog.PersistenceCraftSterilizedBandage.AssetId);
        Assert.Equal("Online.Item.Unlock.CraftSilencerII", OnlineItemsBatch27Catalog.PersistenceCraftSilencerII.IdentifierTag);
        Assert.Equal(-663779021, OnlineItemsBatch27Catalog.PersistenceCraftSilencerII.AssetId);
    }

    [Fact]
    public void MetaData_ContainsAllNineItemsWithNullOuterWrapperSourceAndPersistenceRefs()
    {
        ImmutableArray<OnlineItemBatch27MetaDataDefinition> metaData = OnlineItemsBatch27Catalog.MetaData;

        Assert.Equal(9, metaData.Length);
        Assert.Equal(9, metaData.Select(m => m.Name).Distinct(StringComparer.Ordinal).Count());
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
