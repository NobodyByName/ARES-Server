using Ares.Structs.Game.InventoryAssets;

namespace Ares.Structs.Tests.Game;

/// <summary>Verifies all 25 cooked assets (25 <c>complete</c> exports) from <c>next-batch-inventory-loadoutframes-30.json</c> and explicit nulls.</summary>
public sealed class InventoryLoadoutFramesBatch30CatalogTests
{
    [Fact]
    public void Catalog_contains_all_twenty_five_entries_with_expected_schema_counts()
    {
        Assert.Equal(25, InventoryLoadoutFramesBatch30Catalog.Entries.Length);
        Assert.Equal(1, InventoryLoadoutFramesBatch30Catalog.Entries.Count(static e => e.ClassId == "ScriptImport:2d424f56313d27ae"));
        Assert.Equal(6, InventoryLoadoutFramesBatch30Catalog.Entries.Count(static e => e.ClassId == "ScriptImport:25d3f0d36bf08132"));
        Assert.Equal(6, InventoryLoadoutFramesBatch30Catalog.Entries.Count(static e => e.ClassId == "ScriptImport:1eb1c2e1e6d8bb5b"));
        Assert.Equal(12, InventoryLoadoutFramesBatch30Catalog.Entries.Count(static e => e.ClassId == "ScriptImport:3a2e3362c240f94b"));
    }

    [Fact]
    public void Verbatim_utility_freeloadout_entries_preserve_nulls()
    {
        InventoryLoadoutFramesBatch30Entry frame = InventoryLoadoutFramesBatch30Catalog.Entries
            .Single(static e => e.Name == "DA_Inventory_LF_Utility_FreeLoadout");
        Assert.Null(frame.AssetId);
        Assert.NotNull(frame.ContainerCount);

        InventoryLoadoutFramesBatch30Entry pers = InventoryLoadoutFramesBatch30Catalog.Entries
            .Single(static e => e.Name == "DA_Persistence_Inventory_LF_Utility_FreeLoadout");
        Assert.Null(pers.NumSlots);
        Assert.Null(pers.DevelopmentAvailability);
        Assert.NotNull(pers.AssetId);
    }
}
