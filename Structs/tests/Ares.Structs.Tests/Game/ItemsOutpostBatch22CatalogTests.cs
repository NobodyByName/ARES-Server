using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

public sealed class ItemsOutpostBatch22CatalogTests
{
    [Fact]
    public void CatalogCountsMatchExtractedBatch()
    {
        Assert.Equal(25, ItemsOutpostBatch22Catalog.PackageCount);
        Assert.Equal(30, ItemsOutpostBatch22Catalog.ExportCount);
        Assert.Equal(25, ItemsOutpostBatch22Catalog.CompleteExportCount);
        Assert.Equal(5, ItemsOutpostBatch22Catalog.UndecodedExportCount);

        Assert.Equal(7, ItemsOutpostBatch22Catalog.PersistenceEntries.Count);
        Assert.Equal(6, ItemsOutpostBatch22Catalog.SlotEntries.Count);
        Assert.Equal(5, ItemsOutpostBatch22Catalog.RoomEntries.Count);
        Assert.Equal(5, ItemsOutpostBatch22Catalog.RoomUiMetadataEntries.Count);
        Assert.Equal(2, ItemsOutpostBatch22Catalog.MannequinEntries.Count);
        Assert.Equal(5, ItemsOutpostBatch22Catalog.UndecodedExports.Count);

        int completeCount = ItemsOutpostBatch22Catalog.PersistenceEntries.Count
            + ItemsOutpostBatch22Catalog.SlotEntries.Count
            + ItemsOutpostBatch22Catalog.RoomEntries.Count
            + ItemsOutpostBatch22Catalog.RoomUiMetadataEntries.Count
            + ItemsOutpostBatch22Catalog.MannequinEntries.Count;
        Assert.Equal(ItemsOutpostBatch22Catalog.CompleteExportCount, completeCount);
        Assert.Equal(
            ItemsOutpostBatch22Catalog.ExportCount,
            completeCount + ItemsOutpostBatch22Catalog.UndecodedExports.Count);
    }

    [Fact]
    public void MannequinAndRoomEntriesPreserveDecodedPropertiesAndNullRefs()
    {
        ItemsOutpostBatch22MannequinItemEntry backpack = ItemsOutpostBatch22Catalog.MannequinEntries
            .Single(e => e.AssetName == "DA_OI_Mannequin_BackpackContainer");
        Assert.Null(backpack.PersistenceDataAsset);
        Assert.Equal("slot_container", backpack.AttachToSocket);
        Assert.NotNull(backpack.ItemsQuery);
        Assert.NotNull(backpack.DefaultItemQuery);
        Assert.Equal(2, backpack.DevelopmentAvailability);

        ItemsOutpostBatch22RoomEntry baseRoom = ItemsOutpostBatch22Catalog.RoomEntries
            .Single(e => e.AssetName == "DA_OutpostRoom_Base");
        Assert.Null(baseRoom.PersistenceDataAsset);
        Assert.Equal("/Game/Pioneer/Items/Outpost/Rooms/Base/Level_OutpostRoom_Base.Level_OutpostRoom_Base", baseRoom.WorldAssetPath);

        Assert.All(ItemsOutpostBatch22Catalog.RoomUiMetadataEntries, entry =>
        {
            Assert.Equal("UIOutpostItemMetaDataItem_0", entry.ExportName);
            Assert.Null(entry.PersistenceDataAsset);
            Assert.NotNull(entry.IconPath);
            Assert.NotNull(entry.DisplayName);
            Assert.Null(entry.DisplayName.Source);
        });
    }

    [Fact]
    public void SlotAndUndecodedExportsPreserveRangesAndNulls()
    {
        ItemsOutpostBatch22SlotEntry decoItem = ItemsOutpostBatch22Catalog.SlotEntries
            .Single(e => e.AssetName == "DA_OutpostSlot_Decoration_Item");
        Assert.Null(decoItem.PersistenceDataAsset);
        Assert.NotNull(decoItem.AllowedItemsQuery);
        Assert.NotNull(decoItem.RandomRotationRange);
        Assert.Equal(90, decoItem.RandomRotationRange.Yaw);
        Assert.NotNull(decoItem.RandomTranslationRange);
        Assert.Equal(8, decoItem.RandomTranslationRange.X);
        Assert.Equal(8, decoItem.RandomTranslationRange.Y);
        Assert.Null(decoItem.SupportsSize);

        ItemsOutpostBatch22SlotEntry chair = ItemsOutpostBatch22Catalog.SlotEntries
            .Single(e => e.AssetName == "DA_OutpostSlot_Furniture_Floor_Chair_X50_Y50");
        Assert.True(chair.SupportsSize);
        Assert.Null(chair.RandomRotationRange);
        Assert.Null(chair.RandomTranslationRange);

        Assert.All(ItemsOutpostBatch22Catalog.UndecodedExports, entry =>
        {
            Assert.Equal("error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", entry.SchemaStatus);
            Assert.Null(entry.Properties);
            Assert.Equal(14, entry.SerialSize);
        });
    }
}
