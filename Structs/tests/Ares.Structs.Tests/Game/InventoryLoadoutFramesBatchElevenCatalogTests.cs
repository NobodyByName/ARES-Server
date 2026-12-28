using Ares.Structs.Game.World;

namespace Ares.Structs.Tests.Game;

public sealed class InventoryLoadoutFramesBatchElevenCatalogTests
{
    [Fact]
    public void CatalogCountsAndNullImportRefsMatchExtractedBatch()
    {
        Assert.Single(InventoryLoadoutFramesBatchElevenCatalog.Frames);
        Assert.Equal(7, InventoryLoadoutFramesBatchElevenCatalog.ContainerItems.Length);
        Assert.Equal(7, InventoryLoadoutFramesBatchElevenCatalog.ContainerSlots.Length);
        Assert.Equal(10, InventoryLoadoutFramesBatchElevenCatalog.PersistenceAssets.Length);

        LoadoutFrameBatchElevenFrameDefinition frame = Assert.Single(InventoryLoadoutFramesBatchElevenCatalog.Frames);
        Assert.Equal("DA_Inventory_LF_Looting_T1", frame.AssetName);
        Assert.Equal(7, frame.Containers.Length);
        Assert.Equal([2, 3, 4, 6, 7, 9, 8], frame.Containers.Select(static c => c.Type));
        Assert.Null(frame.PersistenceDataAsset);
        Assert.Equal(2, frame.DevelopmentAvailability);
        Assert.All(frame.Containers, static c => Assert.Null(c.ContainerSlotDataAsset));

        Assert.All(InventoryLoadoutFramesBatchElevenCatalog.ContainerItems, static item =>
        {
            Assert.Null(item.ContentSlotAsset);
            Assert.Null(item.PersistenceDataAsset);
            Assert.Equal(2, item.DevelopmentAvailability);
        });

        Assert.All(InventoryLoadoutFramesBatchElevenCatalog.ContainerSlots, static slot =>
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
            InventoryLoadoutFramesBatchElevenCatalog.PersistenceAssets.Length,
            InventoryLoadoutFramesBatchElevenCatalog.PersistenceAssets.Select(static item => item.AssetId).Distinct().Count());

        LoadoutFrameBatchElevenContainerItemDefinition backpack = Assert.Single(
            InventoryLoadoutFramesBatchElevenCatalog.ContainerItems,
            static item => item.AssetName == "DA_Inventory_LF_Looting_T1_ContainerItem_Backpack");
        Assert.Equal(18, backpack.NumSlots);

        LoadoutFrameBatchElevenContainerItemDefinition belt = Assert.Single(
            InventoryLoadoutFramesBatchElevenCatalog.ContainerItems,
            static item => item.AssetName == "DA_Inventory_LF_Looting_T1_ContainerItem_Belt");
        Assert.Equal(4, belt.NumSlots);

        LoadoutFrameBatchElevenPersistenceDefinition freeArmor = Assert.Single(
            InventoryLoadoutFramesBatchElevenCatalog.PersistenceAssets,
            static item => item.AssetName == "DA_Persistence_Inventory_LF_Looting_FreeLoadout_ContainerSlot_Armor");
        Assert.Equal("Online.Item.Loadout.Looting_FreeLoadout.ContainerSlot.Armor", freeArmor.IdentifierTag);
        Assert.Equal(2040446547, freeArmor.AssetId);

        LoadoutFrameBatchElevenPersistenceDefinition framePersist = Assert.Single(
            InventoryLoadoutFramesBatchElevenCatalog.PersistenceAssets,
            static item => item.AssetName == "DA_Persistence_Inventory_LF_Looting_T1");
        Assert.Equal("Online.Item.Loadout.Looting_T1.Item", framePersist.IdentifierTag);
        Assert.Equal(-448345380, framePersist.AssetId);

        LoadoutFrameBatchElevenPersistenceDefinition beltPersist = Assert.Single(
            InventoryLoadoutFramesBatchElevenCatalog.PersistenceAssets,
            static item => item.AssetName == "DA_Persistence_Inventory_LF_Looting_T1_ContainerItem_Belt");
        Assert.Equal("Online.Item.Loadout.Looting_T1.Container.Belt", beltPersist.IdentifierTag);
        Assert.Equal(1454995512, beltPersist.AssetId);
    }
}
