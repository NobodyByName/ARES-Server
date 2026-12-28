using Ares.Structs.Game.InventoryAssets;

namespace Ares.Structs.Tests.Game;

/// <summary>Verifies all 25 cooked assets (25 <c>complete</c> exports) from <c>next-batch-inventory-loadoutframes-15.json</c> and explicit nulls.</summary>
public sealed class InventoryLoadoutFramesBatch15CatalogTests
{
    [Fact]
    public void Catalog_contains_all_twenty_five_entries_with_expected_schema_counts()
    {
        Assert.Equal(25, InventoryLoadoutFramesBatch15Catalog.Entries.Length);
        Assert.Equal(8, InventoryLoadoutFramesBatch15Catalog.Entries.Count(static e => e.ClassId == "ScriptImport:3a2e3362c240f94b"));
        Assert.Equal(1, InventoryLoadoutFramesBatch15Catalog.Entries.Count(static e => e.ClassId == "ScriptImport:2d424f56313d27ae"));
        Assert.Equal(8, InventoryLoadoutFramesBatch15Catalog.Entries.Count(static e => e.ClassId == "ScriptImport:25d3f0d36bf08132"));
        Assert.Equal(8, InventoryLoadoutFramesBatch15Catalog.Entries.Count(static e => e.ClassId == "ScriptImport:1eb1c2e1e6d8bb5b"));
    }

    [Fact]
    public void Verbatim_looting_t3_dbno_entries_preserve_nulls()
    {
        InventoryLoadoutFramesBatch15Entry dbnoFrame = InventoryLoadoutFramesBatch15Catalog.Entries
            .Single(static e => e.Name == "DA_Inventory_LF_Looting_T3_DBNO");
        Assert.Null(dbnoFrame.AssetId);
        Assert.NotNull(dbnoFrame.ContainerCount);

        InventoryLoadoutFramesBatch15Entry dbnoPers = InventoryLoadoutFramesBatch15Catalog.Entries
            .Single(static e => e.Name == "DA_Persistence_Inventory_LF_Looting_T3_DBNO");
        Assert.Null(dbnoPers.NumSlots);
        Assert.Null(dbnoPers.DevelopmentAvailability);
        Assert.NotNull(dbnoPers.AssetId);
    }
}
