using System.Collections.Immutable;
using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

/// <summary>
/// Focused tests verifying cooked values and explicit <c>null</c> placeholders in <see cref="OnlineItemsBatch23Catalog"/>.
/// </summary>
public sealed class OnlineItemsBatch23CatalogTests
{
    [Fact]
    public void Objects_ContainAllEightItemsWithExpectedReleaseTagsAndNullPersistenceRefs()
    {
        ImmutableArray<OnlineItemBatch23ObjectDefinition> objects = OnlineItemsBatch23Catalog.Objects;

        Assert.Equal(8, objects.Length);
        Assert.Equal(8, objects.Select(o => o.Name).Distinct(StringComparer.Ordinal).Count());
        Assert.All(objects, o =>
        {
            Assert.Equal(2, o.DevelopmentAvailability);
            Assert.Null(o.PersistenceDataAssetPath);
            Assert.Contains("Item.Flag.Unlock", o.Tags);
            Assert.Contains("Item.Flag.Persistent", o.Tags);
            Assert.Contains("Outpost.ItemType.Unlock", o.Tags);
            Assert.Contains("Online.Release.2.0", o.Tags);
        });
    }

    [Fact]
    public void Persistence_ContainsAllEightUniqueAssetIdsAndIdentifiers()
    {
        ImmutableArray<OnlineItemBatch23PersistenceDefinition> persistence = OnlineItemsBatch23Catalog.Persistence;

        Assert.Equal(8, persistence.Length);
        Assert.Equal(8, persistence.Select(p => p.AssetId).Distinct().Count());
        Assert.Equal(8, persistence.Select(p => p.IdentifierTag).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal("Online.Item.Unlock.OutpostFurniture.Rsr_Cabinet_M_02_X100cm_B", OnlineItemsBatch23Catalog.PersistenceRsrCabinetM02X100cmB.IdentifierTag);
        Assert.Equal(1303791869, OnlineItemsBatch23Catalog.PersistenceRsrCabinetM02X100cmB.AssetId);
        Assert.Equal("Online.Item.Unlock.OutpostFurniture.Rsr_Cabinet_M_02_X200cm_B", OnlineItemsBatch23Catalog.PersistenceRsrCabinetM02X200cmB.IdentifierTag);
        Assert.Equal(513700364, OnlineItemsBatch23Catalog.PersistenceRsrCabinetM02X200cmB.AssetId);
        Assert.Equal("Online.Item.Unlock.OutpostFurniture.Rsr_Cabinet_S_01_B", OnlineItemsBatch23Catalog.PersistenceRsrCabinetS01B.IdentifierTag);
        Assert.Equal(368336147, OnlineItemsBatch23Catalog.PersistenceRsrCabinetS01B.AssetId);
        Assert.Equal("Online.Item.Unlock.OutpostFurniture.Rsr_Cabinet_S_02_A_Blue", OnlineItemsBatch23Catalog.PersistenceRsrCabinetS02ABlue.IdentifierTag);
        Assert.Equal(-940317268, OnlineItemsBatch23Catalog.PersistenceRsrCabinetS02ABlue.AssetId);
        Assert.Equal("Online.Item.Unlock.OutpostFurniture.Rsr_CeilingLight_01_A", OnlineItemsBatch23Catalog.PersistenceRsrCeilingLight01A.IdentifierTag);
        Assert.Equal(-206625251, OnlineItemsBatch23Catalog.PersistenceRsrCeilingLight01A.AssetId);
        Assert.Equal("Online.Item.Unlock.OutpostFurniture.Rsr_Chair_01_A", OnlineItemsBatch23Catalog.PersistenceRsrChair01A.IdentifierTag);
        Assert.Equal(1593637807, OnlineItemsBatch23Catalog.PersistenceRsrChair01A.AssetId);
        Assert.Equal("Online.Item.Unlock.OutpostFurniture.Rsr_Chair_02_A", OnlineItemsBatch23Catalog.PersistenceRsrChair02A.IdentifierTag);
        Assert.Equal(1306325514, OnlineItemsBatch23Catalog.PersistenceRsrChair02A.AssetId);
        Assert.Equal("Online.Item.Unlock.OutpostFurniture.Rsr_Stool_01_A", OnlineItemsBatch23Catalog.PersistenceRsrStool01A.IdentifierTag);
        Assert.Equal(488118813, OnlineItemsBatch23Catalog.PersistenceRsrStool01A.AssetId);
    }

    [Fact]
    public void MetaData_ContainsAllNineItemsWithNullOuterWrapperSourceAndPersistenceRefs()
    {
        ImmutableArray<OnlineItemBatch23MetaDataDefinition> metaData = OnlineItemsBatch23Catalog.MetaData;

        Assert.Equal(9, metaData.Length);
        Assert.Equal(9, metaData.Select(m => m.Name).Distinct(StringComparer.Ordinal).Count());
        Assert.All(metaData, m =>
        {
            Assert.Equal("/Game/Pioneer/UI/Localization/ST_Inventory.ST_Inventory", m.UnlockDescriptionNamespace);
            Assert.Equal("ID_INVENTORY_MISSING_FURNITUREBLUEPRINT", m.UnlockDescriptionKey);
            Assert.Null(m.UnlockDescriptionSource);
            Assert.Null(m.PersistenceDataAssetPath);
            Assert.Null(m.OuterMetaDataProperties);
        });
    }
}
