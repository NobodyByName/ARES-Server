using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

public sealed class ItemsOutpostBatchTwentyThreeCatalogTests
{
    [Fact]
    public void CountsMatchExtractedBatch()
    {
        Assert.Equal(18, ItemsOutpostBatchTwentyThreeCatalog.PersistenceItems.Length);
        Assert.Equal(12, ItemsOutpostBatchTwentyThreeCatalog.SlotItems.Length);
    }

    [Fact]
    public void UnresolvedReferencesAndAbsentFieldsRemainNull()
    {
        Assert.All(ItemsOutpostBatchTwentyThreeCatalog.SlotItems, static item =>
        {
            Assert.Null(item.PersistenceDataAssetPath);
            Assert.NotNull(item.AllowedItemsQueryJson);
        });

        ItemsOutpostBatch23SlotItem room = Assert.Single(ItemsOutpostBatchTwentyThreeCatalog.SlotItems, static x => x.AssetName == "DA_OutpostSlot_Room");
        Assert.Null(room.SupportsSize);

        ItemsOutpostBatch23SlotItem workbench = Assert.Single(ItemsOutpostBatchTwentyThreeCatalog.SlotItems, static x => x.AssetName == "DA_OutpostSlot_Workbench");
        Assert.Null(workbench.SupportsSize);
    }

    [Fact]
    public void KeyVerbatimAssetNamesAndValuesArePreserved()
    {
        ItemsOutpostBatch23PersistenceItem decoItem = Assert.Single(ItemsOutpostBatchTwentyThreeCatalog.PersistenceItems, static x => x.AssetName == "DA_Persistence_OutpostSlot_Decoration_Item");
        Assert.Equal("Online.Outpost.Slot.Decoration.Item", decoItem.IdentifierTag);
        Assert.Equal(-1313541807, decoItem.AssetId);

        ItemsOutpostBatch23PersistenceItem roomPersistence = Assert.Single(ItemsOutpostBatchTwentyThreeCatalog.PersistenceItems, static x => x.AssetName == "DA_Persistence_OutpostSlot_Room");
        Assert.Equal("Online.Outpost.Slot.Room", roomPersistence.IdentifierTag);
        Assert.Equal(525937097, roomPersistence.AssetId);

        ItemsOutpostBatch23PersistenceItem workbenchPersistence = Assert.Single(ItemsOutpostBatchTwentyThreeCatalog.PersistenceItems, static x => x.AssetName == "DA_Persistence_OutpostSlot_Workbench");
        Assert.Equal("Online.Outpost.Slot.Workbench", workbenchPersistence.IdentifierTag);
        Assert.Equal(-1099421936, workbenchPersistence.AssetId);

        ItemsOutpostBatch23SlotItem wallSlot = Assert.Single(ItemsOutpostBatchTwentyThreeCatalog.SlotItems, static x => x.AssetName == "DA_OutpostSlot_Furniture_Wall_X100_Y200");
        Assert.NotNull(wallSlot.SupportsSize);
    }
}
