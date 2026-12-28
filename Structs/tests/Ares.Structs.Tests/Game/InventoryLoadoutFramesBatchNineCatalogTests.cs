using Ares.Structs.Game.World;

namespace Ares.Structs.Tests.Game;

public sealed class InventoryLoadoutFramesBatchNineCatalogTests
{
    [Fact]
    public void CatalogCountsAndNullImportRefsMatchExtractedBatch()
    {
        Assert.Single(InventoryLoadoutFramesBatchNineCatalog.Frames);
        Assert.Equal(7, InventoryLoadoutFramesBatchNineCatalog.ContainerItems.Length);
        Assert.Equal(7, InventoryLoadoutFramesBatchNineCatalog.ContainerSlots.Length);
        Assert.Equal(10, InventoryLoadoutFramesBatchNineCatalog.PersistenceAssets.Length);

        LoadoutFrameBatchNineFrameDefinition frame = Assert.Single(InventoryLoadoutFramesBatchNineCatalog.Frames);
        Assert.Equal(6, frame.Containers.Length);
        Assert.Null(frame.PersistenceDataAsset);
        Assert.Equal(2, frame.DevelopmentAvailability);
        Assert.All(frame.Containers, static c => Assert.Null(c.ContainerSlotDataAsset));

        Assert.All(InventoryLoadoutFramesBatchNineCatalog.ContainerItems, static item =>
        {
            Assert.Null(item.ContentSlotAsset);
            Assert.Null(item.PersistenceDataAsset);
            Assert.Equal(2, item.DevelopmentAvailability);
        });

        Assert.All(InventoryLoadoutFramesBatchNineCatalog.ContainerSlots, static slot =>
        {
            Assert.Null(slot.DefaultContainer);
            Assert.Null(slot.PersistenceDataAsset);
            Assert.Equal(2, slot.DevelopmentAvailability);
            Assert.Equal([0, 1, 2, 2, 0, 1], slot.AllowedContainersQuery.QueryTokenStream);
        });
    }

    [Fact]
    public void VerbatimIdsAndSlotCountsMatchExtractedValues()
    {
        Assert.Equal(
            InventoryLoadoutFramesBatchNineCatalog.PersistenceAssets.Length,
            InventoryLoadoutFramesBatchNineCatalog.PersistenceAssets.Select(static item => item.AssetId).Distinct().Count());

        LoadoutFrameBatchNineContainerItemDefinition backpack = Assert.Single(
            InventoryLoadoutFramesBatchNineCatalog.ContainerItems,
            static item => item.AssetName == "DA_Inventory_LF_Defensive_ContainerItem_Backpack");
        Assert.Equal(12, backpack.NumSlots);

        LoadoutFrameBatchNineContainerItemDefinition belt = Assert.Single(
            InventoryLoadoutFramesBatchNineCatalog.ContainerItems,
            static item => item.AssetName == "DA_Inventory_LF_Defensive_ContainerItem_Belt");
        Assert.Equal(6, belt.NumSlots);

        LoadoutFrameBatchNinePersistenceDefinition framePersist = Assert.Single(
            InventoryLoadoutFramesBatchNineCatalog.PersistenceAssets,
            static item => item.AssetName == "DA_Persistence_Inventory_LF_Defensive");
        Assert.Equal("Online.Item.Loadout.Defensive.Item", framePersist.IdentifierTag);
        Assert.Equal(-960125620, framePersist.AssetId);

        LoadoutFrameBatchNinePersistenceDefinition slotBackpack = Assert.Single(
            InventoryLoadoutFramesBatchNineCatalog.PersistenceAssets,
            static item => item.AssetName == "DA_Persistence_Inventory_LF_Defensive_ContainerSlot_Backpack");
        Assert.Equal("Online.Item.Loadout.Defensive.ContainerSlot.Backpack", slotBackpack.IdentifierTag);
        Assert.Equal(1490539827, slotBackpack.AssetId);
    }
}
