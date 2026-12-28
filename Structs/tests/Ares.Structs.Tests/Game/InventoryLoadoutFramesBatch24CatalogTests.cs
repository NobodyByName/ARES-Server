using Ares.Structs.Game.InventoryAssets;

namespace Ares.Structs.Tests.Game;

/// <summary>Verifies all 25 cooked assets (25 <c>complete</c> exports) from <c>next-batch-inventory-loadoutframes-24.json</c> and explicit nulls.</summary>
public sealed class InventoryLoadoutFramesBatch24CatalogTests
{
    [Fact]
    public void Catalog_contains_all_twenty_five_entries_with_expected_schema_counts()
    {
        Assert.Equal(25, InventoryLoadoutFramesBatch24Catalog.Entries.Length);
        Assert.Equal(17, InventoryLoadoutFramesBatch24Catalog.Entries.Count(static e => e.ClassId == "ScriptImport:3a2e3362c240f94b"));
        Assert.Equal(1, InventoryLoadoutFramesBatch24Catalog.Entries.Count(static e => e.ClassId == "ScriptImport:2d424f56313d27ae"));
        Assert.Equal(1, InventoryLoadoutFramesBatch24Catalog.Entries.Count(static e => e.ClassId == "ScriptImport:25d3f0d36bf08132"));
        Assert.Equal(6, InventoryLoadoutFramesBatch24Catalog.Entries.Count(static e => e.ClassId == "ScriptImport:1eb1c2e1e6d8bb5b"));
    }

    [Fact]
    public void Verbatim_standard_and_rookie_entries_preserve_nulls()
    {
        InventoryLoadoutFramesBatch24Entry standardFrame = InventoryLoadoutFramesBatch24Catalog.Entries
            .Single(static e => e.Name == "DA_Inventory_LF_Standard");
        Assert.Null(standardFrame.AssetId);
        Assert.NotNull(standardFrame.ContainerCount);

        InventoryLoadoutFramesBatch24Entry rookiePers = InventoryLoadoutFramesBatch24Catalog.Entries
            .Single(static e => e.Name == "DA_Persistence_Inventory_LF_Rookie");
        Assert.Null(rookiePers.NumSlots);
        Assert.Null(rookiePers.DevelopmentAvailability);
        Assert.NotNull(rookiePers.AssetId);
    }
}
