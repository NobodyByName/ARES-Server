using Ares.Structs.Game.InventoryAssets;

namespace Ares.Structs.Tests.Game;

/// <summary>Verifies all 25 cooked assets (25 <c>complete</c> exports) from <c>next-batch-inventory-loadoutframes-29.json</c> and explicit nulls.</summary>
public sealed class InventoryLoadoutFramesBatch29CatalogTests
{
    [Fact]
    public void Catalog_contains_all_twenty_five_entries_with_expected_schema_counts()
    {
        Assert.Equal(25, InventoryLoadoutFramesBatch29Catalog.Entries.Length);
        Assert.Equal(1, InventoryLoadoutFramesBatch29Catalog.Entries.Count(static e => e.ClassId == "ScriptImport:2d424f56313d27ae"));
        Assert.Equal(7, InventoryLoadoutFramesBatch29Catalog.Entries.Count(static e => e.ClassId == "ScriptImport:25d3f0d36bf08132"));
        Assert.Equal(7, InventoryLoadoutFramesBatch29Catalog.Entries.Count(static e => e.ClassId == "ScriptImport:1eb1c2e1e6d8bb5b"));
        Assert.Equal(10, InventoryLoadoutFramesBatch29Catalog.Entries.Count(static e => e.ClassId == "ScriptImport:3a2e3362c240f94b"));
    }

    [Fact]
    public void Verbatim_transport_entries_preserve_nulls()
    {
        InventoryLoadoutFramesBatch29Entry frame = InventoryLoadoutFramesBatch29Catalog.Entries
            .Single(static e => e.Name == "DA_Inventory_LF_Transport");
        Assert.Null(frame.AssetId);
        Assert.NotNull(frame.ContainerCount);

        InventoryLoadoutFramesBatch29Entry transportPers = InventoryLoadoutFramesBatch29Catalog.Entries
            .Single(static e => e.Name == "DA_Persistence_Inventory_LF_Transport");
        Assert.Null(transportPers.NumSlots);
        Assert.Null(transportPers.DevelopmentAvailability);
        Assert.NotNull(transportPers.AssetId);
    }
}
