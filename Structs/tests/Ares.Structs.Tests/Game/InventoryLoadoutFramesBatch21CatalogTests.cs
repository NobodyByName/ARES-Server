using Ares.Structs.Game.InventoryAssets;

namespace Ares.Structs.Tests.Game;

/// <summary>Verifies all 25 cooked assets (25 <c>complete</c> exports) from <c>next-batch-inventory-loadoutframes-21.json</c> and explicit nulls.</summary>
public sealed class InventoryLoadoutFramesBatch21CatalogTests
{
    [Fact]
    public void Catalog_contains_all_twenty_five_entries_with_expected_schema_counts()
    {
        Assert.Equal(25, InventoryLoadoutFramesBatch21Catalog.Entries.Length);
        Assert.Equal(10, InventoryLoadoutFramesBatch21Catalog.Entries.Count(static e => e.ClassId == "ScriptImport:3a2e3362c240f94b"));
        Assert.Equal(1, InventoryLoadoutFramesBatch21Catalog.Entries.Count(static e => e.ClassId == "ScriptImport:2d424f56313d27ae"));
        Assert.Equal(7, InventoryLoadoutFramesBatch21Catalog.Entries.Count(static e => e.ClassId == "ScriptImport:25d3f0d36bf08132"));
        Assert.Equal(7, InventoryLoadoutFramesBatch21Catalog.Entries.Count(static e => e.ClassId == "ScriptImport:1eb1c2e1e6d8bb5b"));
    }

    [Fact]
    public void Verbatim_raider03_entries_preserve_nulls()
    {
        InventoryLoadoutFramesBatch21Entry raiderFrame = InventoryLoadoutFramesBatch21Catalog.Entries
            .Single(static e => e.Name == "DA_Inventory_LF_Raider_03");
        Assert.Null(raiderFrame.AssetId);
        Assert.NotNull(raiderFrame.ContainerCount);

        InventoryLoadoutFramesBatch21Entry raiderPers = InventoryLoadoutFramesBatch21Catalog.Entries
            .Single(static e => e.Name == "DA_Persistence_Inventory_LF_Raider03");
        Assert.Null(raiderPers.NumSlots);
        Assert.Null(raiderPers.DevelopmentAvailability);
        Assert.NotNull(raiderPers.AssetId);
    }
}
