using System.Collections.Immutable;
using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

/// <summary>
/// Focused tests verifying cooked values and explicit <c>null</c> placeholders in <see cref="OnlineItemsBatch35Catalog"/>.
/// </summary>
public sealed class OnlineItemsBatch35CatalogTests
{
    [Fact]
    public void Objects_ContainAllEightItemsWithExpectedReleaseTagsAndNullPersistenceRefs()
    {
        ImmutableArray<OnlineItemBatch35ObjectDefinition> objects = OnlineItemsBatch35Catalog.Objects;

        Assert.Equal(8, objects.Length);
        Assert.Equal(8, objects.Select(o => o.Name).Distinct(StringComparer.Ordinal).Count());
        Assert.All(objects, o =>
        {
            Assert.Equal(2, o.DevelopmentAvailability);
            Assert.Null(o.PersistenceDataAssetPath);
            Assert.Contains("Item.Flag.Unlock", o.Tags);
            Assert.Contains("Item.Flag.Persistent", o.Tags);
        });
        Assert.Contains("Online.Release.1.29", OnlineItemsBatch35Catalog.OiCraftLauncherAntiArcSingleShot01.Tags);
        Assert.Contains("Online.Release.Base", OnlineItemsBatch35Catalog.OiCraftLightweightStock.Tags);
    }

    [Fact]
    public void Persistence_ContainsAllNineUniqueAssetIdsAndIdentifiers()
    {
        ImmutableArray<OnlineItemBatch35PersistenceDefinition> persistence = OnlineItemsBatch35Catalog.Persistence;

        Assert.Equal(9, persistence.Length);
        Assert.Equal(9, persistence.Select(p => p.AssetId).Distinct().Count());
        Assert.Equal(9, persistence.Select(p => p.IdentifierTag).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal("Online.Item.Unlock.CraftHullcracker", OnlineItemsBatch35Catalog.PersistenceCraftHullcracker.IdentifierTag);
        Assert.Equal(59893416, OnlineItemsBatch35Catalog.PersistenceCraftHullcracker.AssetId);
        Assert.Equal("Online.Item.Unlock.CraftIlToro", OnlineItemsBatch35Catalog.PersistenceCraftIlToro.IdentifierTag);
        Assert.Equal(1936847679, OnlineItemsBatch35Catalog.PersistenceCraftIlToro.AssetId);
        Assert.Equal("Online.Item.Unlock.CraftImpulseMine", OnlineItemsBatch35Catalog.PersistenceCraftImpulseMine.IdentifierTag);
        Assert.Equal(-937208525, OnlineItemsBatch35Catalog.PersistenceCraftImpulseMine.AssetId);
        Assert.Equal("Online.Item.Unlock.CraftJoltMine", OnlineItemsBatch35Catalog.PersistenceCraftJoltMine.IdentifierTag);
        Assert.Equal(1736836885, OnlineItemsBatch35Catalog.PersistenceCraftJoltMine.AssetId);
        Assert.Equal("Online.Item.Unlock.CraftJumpMine", OnlineItemsBatch35Catalog.PersistenceCraftJumpMine.IdentifierTag);
        Assert.Equal(-1295524363, OnlineItemsBatch35Catalog.PersistenceCraftJumpMine.AssetId);
        Assert.Equal("Online.Item.Unlock.CraftJupiter", OnlineItemsBatch35Catalog.PersistenceCraftJupiter.IdentifierTag);
        Assert.Equal(1881542680, OnlineItemsBatch35Catalog.PersistenceCraftJupiter.AssetId);
        Assert.Equal("Online.Item.Unlock.CraftLauncherAntiARCSingleShot01", OnlineItemsBatch35Catalog.PersistenceCraftLauncherAntiArcSingleShot01.IdentifierTag);
        Assert.Equal(-356971162, OnlineItemsBatch35Catalog.PersistenceCraftLauncherAntiArcSingleShot01.AssetId);
        Assert.Equal("Online.Item.Unlock.CraftLightGunParts", OnlineItemsBatch35Catalog.PersistenceCraftLightGunParts.IdentifierTag);
        Assert.Equal(175876657, OnlineItemsBatch35Catalog.PersistenceCraftLightGunParts.AssetId);
        Assert.Equal("Online.Item.Unlock.CraftLightweightStock", OnlineItemsBatch35Catalog.PersistenceCraftLightweightStock.IdentifierTag);
        Assert.Equal(651368508, OnlineItemsBatch35Catalog.PersistenceCraftLightweightStock.AssetId);
    }

    [Fact]
    public void MetaData_ContainsAllEightItemsWithNullOuterWrapperSourceAndPersistenceRefs()
    {
        ImmutableArray<OnlineItemBatch35MetaDataDefinition> metaData = OnlineItemsBatch35Catalog.MetaData;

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
