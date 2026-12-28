using System.Collections.Immutable;
using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

/// <summary>
/// Focused tests verifying cooked values and explicit <c>null</c> placeholders in <see cref="InventoryAssetsRootBatch1Catalog"/>.
/// </summary>
public sealed class InventoryAssetsRootBatch1CatalogTests
{
    [Fact]
    public void CatalogCounts_MatchExtractedSixteenPackagesAndZeroRemaining()
    {
        int totalPackages =
            InventoryAssetsRootBatch1Catalog.ContainerSlots.Length +
            InventoryAssetsRootBatch1Catalog.RootStructures.Length +
            InventoryAssetsRootBatch1Catalog.PersistenceAssets.Length +
            InventoryAssetsRootBatch1Catalog.StashSlotUiMetaData.Length;

        Assert.Equal(InventoryAssetsRootBatch1Catalog.PackageCount, totalPackages);
        Assert.Equal(16, totalPackages);
        Assert.Equal(18, InventoryAssetsRootBatch1Catalog.ExportCount);
        Assert.Equal(16, InventoryAssetsRootBatch1Catalog.CompleteExportCount);
        Assert.Equal(2, InventoryAssetsRootBatch1Catalog.ErrorExportCount);
        Assert.Equal(0, InventoryAssetsRootBatch1Catalog.RemainingUnextractedCount);
    }

    [Fact]
    public void ContainerSlotsAndRootStructures_PreserveVerbatimTagsAndNullRefs()
    {
        ImmutableArray<InventoryAssetsRootBatch1ContainerSlotEntry> slots = InventoryAssetsRootBatch1Catalog.ContainerSlots;
        Assert.Equal(5, slots.Length);
        foreach (InventoryAssetsRootBatch1ContainerSlotEntry slot in slots)
        {
            Assert.Equal(2, slot.DevelopmentAvailability);
            Assert.Null(slot.DefaultContainerRef);
            Assert.Null(slot.PersistenceDataAssetRef);
            Assert.Equal(5, slot.QueryTokenStream.Length);
            Assert.Contains("Item.Flag.Persistent", slot.Tags);
            Assert.Contains("Item.Flag.Unique", slot.Tags);
        }

        InventoryAssetsRootBatch1ContainerSlotEntry expedition =
            slots.Single(s => s.Name == "DA_Inventory_ContainerSlot_ExpeditionStash");
        Assert.False(expedition.HasDefaultContainer);
        Assert.Contains("Online.Release.1.7", expedition.Tags);

        InventoryAssetsRootBatch1RootStructureEntry treeRoot =
            InventoryAssetsRootBatch1Catalog.RootStructures.Single(r => r.Name == "DA_Inventory_TreeRoot");
        Assert.Equal(6, treeRoot.SlotPropertyNames.Length);
        Assert.Null(treeRoot.PersistenceDataAssetRef);
        Assert.Equal(2, treeRoot.DevelopmentAvailability);
    }

    [Fact]
    public void PersistenceAndStashSlotUiMetaData_PreserveIdsKeysAndNulls()
    {
        Assert.Equal(7, InventoryAssetsRootBatch1Catalog.PersistenceAssets.Length);
        Assert.Equal(7, InventoryAssetsRootBatch1Catalog.PersistenceAssets.Select(p => p.AssetId).Distinct().Count());
        Assert.Equal(1173010504, InventoryAssetsRootBatch1Catalog.PersistenceAssets.Single(p => p.Name == "DA_Persistence_Inventory_TreeRoot").AssetId);
        Assert.Equal(-2121050171, InventoryAssetsRootBatch1Catalog.PersistenceAssets.Single(p => p.Name == "DA_Persistence_Inventory_StashSlot").AssetId);

        Assert.Equal(2, InventoryAssetsRootBatch1Catalog.StashSlotUiMetaData.Length);
        foreach (InventoryAssetsRootBatch1StashSlotUiMetaDataEntry ui in InventoryAssetsRootBatch1Catalog.StashSlotUiMetaData)
        {
            Assert.Null(ui.OuterMetaDataAssetProperties);
            Assert.Null(ui.PersistenceDataAssetRef);
            Assert.Equal("UIStashSlotMetaDataItem_0", ui.ExportName);
            Assert.Null(ui.DisplayName.Source);
            Assert.Null(ui.Description.Source);
            Assert.Null(ui.EffectFormatText.Source);
        }
    }
}
