using Ares.Structs.Game.InventoryAssets;

namespace Ares.Structs.Tests.Game;

/// <summary>Verifies all 25 cooked assets (25 <c>complete</c> exports) from <c>next-batch-inventory-loadoutframes-14.json</c> and explicit nulls.</summary>
public sealed class InventoryLoadoutFramesBatch14CatalogTests
{
    [Fact]
    public void Catalog_contains_all_twenty_five_entries_with_expected_schema_counts()
    {
        Assert.Equal(25, InventoryLoadoutFramesBatch14Catalog.Entries.Length);
        Assert.Equal(15, InventoryLoadoutFramesBatch14Catalog.Entries.Count(static e => e.ClassId == "ScriptImport:3a2e3362c240f94b"));
        Assert.Equal(3, InventoryLoadoutFramesBatch14Catalog.Entries.Count(static e => e.ClassId == "ScriptImport:25d3f0d36bf08132"));
        Assert.Equal(7, InventoryLoadoutFramesBatch14Catalog.Entries.Count(static e => e.ClassId == "ScriptImport:1eb1c2e1e6d8bb5b"));
    }

    [Fact]
    public void Verbatim_looting_t3_cautious_entries_preserve_nulls()
    {
        InventoryLoadoutFramesBatch14Entry cautiousPers = InventoryLoadoutFramesBatch14Catalog.Entries
            .Single(static e => e.Name == "DA_Persistence_Inventory_LF_Looting_T3_Cautious");
        Assert.Null(cautiousPers.NumSlots);
        Assert.Null(cautiousPers.DevelopmentAvailability);
        Assert.NotNull(cautiousPers.AssetId);

        InventoryLoadoutFramesBatch14Entry safePocket = InventoryLoadoutFramesBatch14Catalog.Entries
            .Single(static e => e.Name == "DA_Inventory_LF_Looting_T3_Cautious_ContainerItem_SafePocket");
        Assert.Null(safePocket.AssetId);
        Assert.NotNull(safePocket.NumSlots);
    }
}
