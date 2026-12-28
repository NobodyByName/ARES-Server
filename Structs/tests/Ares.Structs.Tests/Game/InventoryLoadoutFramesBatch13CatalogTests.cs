using Ares.Structs.Game.InventoryAssets;

namespace Ares.Structs.Tests.Game;

/// <summary>Verifies all 25 cooked assets (25 <c>complete</c> exports) from <c>next-batch-inventory-loadoutframes-13.json</c> and explicit nulls.</summary>
public sealed class InventoryLoadoutFramesBatch13CatalogTests
{
    [Fact]
    public void Catalog_contains_all_twenty_five_entries_with_expected_schema_counts()
    {
        Assert.Equal(25, InventoryLoadoutFramesBatch13Catalog.Entries.Length);
        Assert.Equal(17, InventoryLoadoutFramesBatch13Catalog.Entries.Count(static e => e.ClassId == "ScriptImport:3a2e3362c240f94b"));
        Assert.Equal(1, InventoryLoadoutFramesBatch13Catalog.Entries.Count(static e => e.ClassId == "ScriptImport:2d424f56313d27ae"));
        Assert.Equal(4, InventoryLoadoutFramesBatch13Catalog.Entries.Count(static e => e.ClassId == "ScriptImport:25d3f0d36bf08132"));
        Assert.Equal(3, InventoryLoadoutFramesBatch13Catalog.Entries.Count(static e => e.ClassId == "ScriptImport:1eb1c2e1e6d8bb5b"));
    }

    [Fact]
    public void Verbatim_looting_t2_and_t3_cautious_entries_preserve_nulls()
    {
        InventoryLoadoutFramesBatch13Entry lootingT2 = InventoryLoadoutFramesBatch13Catalog.Entries
            .Single(static e => e.Name == "DA_Persistence_Inventory_LF_Looting_T2");
        Assert.Null(lootingT2.NumSlots);
        Assert.Null(lootingT2.DevelopmentAvailability);
        Assert.NotNull(lootingT2.AssetId);

        InventoryLoadoutFramesBatch13Entry cautious = InventoryLoadoutFramesBatch13Catalog.Entries
            .Single(static e => e.Name == "DA_Inventory_LF_Looting_T3_Cautious");
        Assert.Null(cautious.AssetId);
        Assert.NotNull(cautious.ContainerCount);
    }
}
