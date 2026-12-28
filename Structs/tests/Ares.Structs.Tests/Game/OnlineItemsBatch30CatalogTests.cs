using System.Collections.Immutable;
using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

/// <summary>
/// Focused tests verifying cooked values and explicit <c>null</c> placeholders in <see cref="OnlineItemsBatch30Catalog"/>.
/// </summary>
public sealed class OnlineItemsBatch30CatalogTests
{
    [Fact]
    public void Objects_ContainAllNineItemsWithExpectedReleaseTagsAndNullPersistenceRefs()
    {
        ImmutableArray<OnlineItemBatch30ObjectDefinition> objects = OnlineItemsBatch30Catalog.Objects;

        Assert.Equal(9, objects.Length);
        Assert.Equal(9, objects.Select(o => o.Name).Distinct(StringComparer.Ordinal).Count());
        Assert.All(objects, o =>
        {
            Assert.Equal(2, o.DevelopmentAvailability);
            Assert.Null(o.PersistenceDataAssetPath);
            Assert.Contains("Item.Flag.Unlock", o.Tags);
            Assert.Contains("Item.Flag.Persistent", o.Tags);
        });
        Assert.Contains("Online.Release.2.0", OnlineItemsBatch30Catalog.OiAdvancedCameraCraft.Tags);
        Assert.Contains("Online.Release.Base", OnlineItemsBatch30Catalog.OiCraftArcCuircuitBoard.Tags);
        Assert.Equal("DA_OI_Unlock_CraftARCCuircuitBoard", OnlineItemsBatch30Catalog.OiCraftArcCuircuitBoard.Name);
    }

    [Fact]
    public void Persistence_ContainsAllEightUniqueAssetIdsAndIdentifiers()
    {
        ImmutableArray<OnlineItemBatch30PersistenceDefinition> persistence = OnlineItemsBatch30Catalog.Persistence;

        Assert.Equal(8, persistence.Length);
        Assert.Equal(8, persistence.Select(p => p.AssetId).Distinct().Count());
        Assert.Equal(8, persistence.Select(p => p.IdentifierTag).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal("Online.Item.Unlock.AdvancedCameraCraft", OnlineItemsBatch30Catalog.PersistenceAdvancedCameraCraft.IdentifierTag);
        Assert.Equal(1871561407, OnlineItemsBatch30Catalog.PersistenceAdvancedCameraCraft.AssetId);
        Assert.Equal("Online.Item.Unlock.BattlerifleLight01Craft", OnlineItemsBatch30Catalog.PersistenceBattlerifleLight01Craft.IdentifierTag);
        Assert.Equal(214361268, OnlineItemsBatch30Catalog.PersistenceBattlerifleLight01Craft.AssetId);
        Assert.Equal("Online.Item.Unlock.BlueGate_Rounds", OnlineItemsBatch30Catalog.PersistenceBlueGateRounds.IdentifierTag);
        Assert.Equal(-736810051, OnlineItemsBatch30Catalog.PersistenceBlueGateRounds.AssetId);
        Assert.Equal("Online.Item.Unlock.BuriedCity_Rounds", OnlineItemsBatch30Catalog.PersistenceBuriedCityRounds.IdentifierTag);
        Assert.Equal(-1545942594, OnlineItemsBatch30Catalog.PersistenceBuriedCityRounds.AssetId);
        Assert.Equal("Online.Item.Unlock.CollectorKeyCraft", OnlineItemsBatch30Catalog.PersistenceCollectorKeyCraft.IdentifierTag);
        Assert.Equal(-913017921, OnlineItemsBatch30Catalog.PersistenceCollectorKeyCraft.AssetId);
        Assert.Equal("Online.Item.Unlock.CraftAdvancedMechanicalComponents", OnlineItemsBatch30Catalog.PersistenceCraftAdvancedMechanicalComponents.IdentifierTag);
        Assert.Equal(-595587163, OnlineItemsBatch30Catalog.PersistenceCraftAdvancedMechanicalComponents.AssetId);
        Assert.Equal("Online.Item.Unlock.CraftARCCuircuitBoard", OnlineItemsBatch30Catalog.PersistenceCraftArcCuircuitBoard.IdentifierTag);
        Assert.Equal(-1978698646, OnlineItemsBatch30Catalog.PersistenceCraftArcCuircuitBoard.AssetId);
        Assert.Equal("Online.Item.Unlock.CraftARCMechanism", OnlineItemsBatch30Catalog.PersistenceCraftArcMechanism.IdentifierTag);
        Assert.Equal(737449244, OnlineItemsBatch30Catalog.PersistenceCraftArcMechanism.AssetId);
    }

    [Fact]
    public void MetaData_ContainsAllEightItemsWithNullOuterWrapperSourceAndPersistenceRefs()
    {
        ImmutableArray<OnlineItemBatch30MetaDataDefinition> metaData = OnlineItemsBatch30Catalog.MetaData;

        Assert.Equal(8, metaData.Length);
        Assert.Equal(8, metaData.Select(m => m.Name).Distinct(StringComparer.Ordinal).Count());
        Assert.All(metaData, m =>
        {
            Assert.Null(m.UnlockDescriptionSource);
            Assert.Null(m.PersistenceDataAssetPath);
            Assert.Null(m.OuterMetaDataProperties);
        });
        Assert.Equal("ID_FRONTEND_ROUNDS_PLAYED", OnlineItemsBatch30Catalog.UiBlueGateRounds.UnlockDescriptionKey);
        Assert.Equal("ID_INVENTORY_MISSING_RECIPE", OnlineItemsBatch30Catalog.UiCraftArcCuircuitBoard.UnlockDescriptionKey);
    }
}
