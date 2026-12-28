using Ares.Structs.Game.InventoryAssets;

namespace Ares.Structs.Tests.Game;

/// <summary>Verifies all 25 cooked assets (25 <c>complete</c> exports) from <c>next-batch-inventory-loadoutframes-22.json</c> and explicit nulls.</summary>
public sealed class InventoryLoadoutFramesBatch22CatalogTests
{
    [Fact]
    public void Catalog_contains_all_twenty_five_entries_with_expected_schema_counts()
    {
        Assert.Equal(25, InventoryLoadoutFramesBatch22Catalog.Entries.Length);
        Assert.Equal(10, InventoryLoadoutFramesBatch22Catalog.Entries.Count(static e => e.ClassId == "ScriptImport:3a2e3362c240f94b"));
        Assert.Equal(1, InventoryLoadoutFramesBatch22Catalog.Entries.Count(static e => e.ClassId == "ScriptImport:2d424f56313d27ae"));
        Assert.Equal(7, InventoryLoadoutFramesBatch22Catalog.Entries.Count(static e => e.ClassId == "ScriptImport:25d3f0d36bf08132"));
        Assert.Equal(7, InventoryLoadoutFramesBatch22Catalog.Entries.Count(static e => e.ClassId == "ScriptImport:1eb1c2e1e6d8bb5b"));
    }

    [Fact]
    public void Verbatim_raider04_entries_preserve_nulls()
    {
        InventoryLoadoutFramesBatch22Entry raiderFrame = InventoryLoadoutFramesBatch22Catalog.Entries
            .Single(static e => e.Name == "DA_Inventory_LF_Raider_04");
        Assert.Null(raiderFrame.AssetId);
        Assert.NotNull(raiderFrame.ContainerCount);

        InventoryLoadoutFramesBatch22Entry raiderPers = InventoryLoadoutFramesBatch22Catalog.Entries
            .Single(static e => e.Name == "DA_Persistence_Inventory_LF_Raider04");
        Assert.Null(raiderPers.NumSlots);
        Assert.Null(raiderPers.DevelopmentAvailability);
        Assert.NotNull(raiderPers.AssetId);
    }
}
