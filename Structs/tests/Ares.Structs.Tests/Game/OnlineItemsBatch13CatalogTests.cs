using System.Collections.Immutable;
using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

/// <summary>
/// Focused tests verifying cooked values and explicit <c>null</c> placeholders in <see cref="OnlineItemsBatch13Catalog"/>.
/// </summary>
public sealed class OnlineItemsBatch13CatalogTests
{
    [Fact]
    public void Objects_ContainAllNineItemsWithExpectedReleaseTagsAndNullPersistenceRefs()
    {
        ImmutableArray<OnlineItemBatch13ObjectDefinition> objects = OnlineItemsBatch13Catalog.Objects;

        Assert.Equal(9, objects.Length);
        Assert.Equal(9, objects.Select(o => o.Name).Distinct(StringComparer.Ordinal).Count());
        foreach (OnlineItemBatch13ObjectDefinition o in objects)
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
        ImmutableArray<OnlineItemBatch13PersistenceDefinition> persistence = OnlineItemsBatch13Catalog.Persistence;

        Assert.Equal(8, persistence.Length);
        Assert.Equal(8, persistence.Select(p => p.AssetId).Distinct().Count());
        Assert.Equal(8, persistence.Select(p => p.IdentifierTag).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal("Online.Item.Unlock.OutpostFurniture.FloorLamp_02_A", OnlineItemsBatch13Catalog.PersistenceFloorLamp02A.IdentifierTag);
        Assert.Equal(237359189, OnlineItemsBatch13Catalog.PersistenceFloorLamp02A.AssetId);
        Assert.Equal("Online.Item.Unlock.OutpostFurniture.GlassCeilingLamp_01_A", OnlineItemsBatch13Catalog.PersistenceGlassCeilingLamp01A.IdentifierTag);
        Assert.Equal(-2063212404, OnlineItemsBatch13Catalog.PersistenceGlassCeilingLamp01A.AssetId);
        Assert.Equal("Online.Item.Unlock.OutpostFurniture.Gvt_Chair_01", OnlineItemsBatch13Catalog.PersistenceGvtChair01.IdentifierTag);
        Assert.Equal(-1176643890, OnlineItemsBatch13Catalog.PersistenceGvtChair01.AssetId);
        Assert.Equal("Online.Item.Unlock.OutpostFurniture.Gvt_Chair_02_A", OnlineItemsBatch13Catalog.PersistenceGvtChair02A.IdentifierTag);
        Assert.Equal(-83028095, OnlineItemsBatch13Catalog.PersistenceGvtChair02A.AssetId);
        Assert.Equal("Online.Item.Unlock.OutpostFurniture.Gvt_LampCeiling_01_A", OnlineItemsBatch13Catalog.PersistenceGvtLampCeiling01A.IdentifierTag);
        Assert.Equal(2017623542, OnlineItemsBatch13Catalog.PersistenceGvtLampCeiling01A.AssetId);
        Assert.Equal("Online.Item.Unlock.OutpostFurniture.Gvt_Sofa_01_A", OnlineItemsBatch13Catalog.PersistenceGvtSofa01A.IdentifierTag);
        Assert.Equal(1620599393, OnlineItemsBatch13Catalog.PersistenceGvtSofa01A.AssetId);
        Assert.Equal("Online.Item.Unlock.OutpostFurniture.Gvt_Sofa_02_A", OnlineItemsBatch13Catalog.PersistenceGvtSofa02A.IdentifierTag);
        Assert.Equal(49828509, OnlineItemsBatch13Catalog.PersistenceGvtSofa02A.AssetId);
        Assert.Equal("Online.Item.Unlock.OutpostFurniture.Gvt_Sofa_03_A", OnlineItemsBatch13Catalog.PersistenceGvtSofa03A.IdentifierTag);
        Assert.Equal(-2061645142, OnlineItemsBatch13Catalog.PersistenceGvtSofa03A.AssetId);
    }

    [Fact]
    public void MetaData_ContainsAllEightItemsWithNullOuterWrapperSourceAndPersistenceRefs()
    {
        ImmutableArray<OnlineItemBatch13MetaDataDefinition> metaData = OnlineItemsBatch13Catalog.MetaData;

        Assert.Equal(8, metaData.Length);
        Assert.Equal(8, metaData.Select(m => m.Name).Distinct(StringComparer.Ordinal).Count());
        foreach (OnlineItemBatch13MetaDataDefinition m in metaData)
        {
            Assert.Equal("/Game/Pioneer/UI/Localization/ST_Inventory.ST_Inventory", m.UnlockDescriptionNamespace);
            Assert.Equal("ID_INVENTORY_MISSING_FURNITUREBLUEPRINT", m.UnlockDescriptionKey);
            Assert.Null(m.UnlockDescriptionSource);
            Assert.Null(m.PersistenceDataAssetPath);
            Assert.Null(m.OuterMetaDataProperties);
        }
    }
}
