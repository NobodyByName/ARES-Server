using Ares.Structs.Game.InventoryAssets;

namespace Ares.Structs.Tests.Game;

/// <summary>Verifies all 25 cooked assets (25 <c>complete</c> exports) from <c>next-batch-inventory-loadoutframes-25.json</c> and explicit nulls.</summary>
public sealed class InventoryLoadoutFramesBatch25CatalogTests
{
    [Fact]
    public void Catalog_contains_all_twenty_five_entries_with_expected_schema_counts()
    {
        Assert.Equal(25, InventoryLoadoutFramesBatch25Catalog.Entries.Length);
        Assert.Equal(8, InventoryLoadoutFramesBatch25Catalog.Entries.Count(static e => e.ClassId == "ScriptImport:3a2e3362c240f94b"));
        Assert.Equal(8, InventoryLoadoutFramesBatch25Catalog.Entries.Count(static e => e.ClassId == "ScriptImport:25d3f0d36bf08132"));
        Assert.Equal(9, InventoryLoadoutFramesBatch25Catalog.Entries.Count(static e => e.ClassId == "ScriptImport:1eb1c2e1e6d8bb5b"));
    }

    [Fact]
    public void Verbatim_standard_entries_preserve_nulls()
    {
        InventoryLoadoutFramesBatch25Entry augmentItem = InventoryLoadoutFramesBatch25Catalog.Entries
            .Single(static e => e.Name == "DA_Inventory_LF_Standard_ContainerItem_Augment");
        Assert.Null(augmentItem.AssetId);
        Assert.NotNull(augmentItem.NumSlots);

        InventoryLoadoutFramesBatch25Entry standardPers = InventoryLoadoutFramesBatch25Catalog.Entries
            .Single(static e => e.Name == "DA_Persistence_Inventory_LF_Standard");
        Assert.Null(standardPers.NumSlots);
        Assert.Null(standardPers.DevelopmentAvailability);
        Assert.NotNull(standardPers.AssetId);
    }
}
