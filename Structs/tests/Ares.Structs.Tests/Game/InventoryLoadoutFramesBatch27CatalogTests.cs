using Ares.Structs.Game.InventoryAssets;

namespace Ares.Structs.Tests.Game;

/// <summary>Verifies all 25 cooked assets (25 <c>complete</c> exports) from <c>next-batch-inventory-loadoutframes-27.json</c> and explicit nulls.</summary>
public sealed class InventoryLoadoutFramesBatch27CatalogTests
{
    [Fact]
    public void Catalog_contains_all_twenty_five_entries_with_expected_schema_counts()
    {
        Assert.Equal(25, InventoryLoadoutFramesBatch27Catalog.Entries.Length);
        Assert.Equal(15, InventoryLoadoutFramesBatch27Catalog.Entries.Count(static e => e.ClassId == "ScriptImport:3a2e3362c240f94b"));
        Assert.Equal(1, InventoryLoadoutFramesBatch27Catalog.Entries.Count(static e => e.ClassId == "ScriptImport:2d424f56313d27ae"));
        Assert.Equal(8, InventoryLoadoutFramesBatch27Catalog.Entries.Count(static e => e.ClassId == "ScriptImport:25d3f0d36bf08132"));
        Assert.Equal(1, InventoryLoadoutFramesBatch27Catalog.Entries.Count(static e => e.ClassId == "ScriptImport:1eb1c2e1e6d8bb5b"));
    }

    [Fact]
    public void Verbatim_t4_safekeeper_and_revival_entries_preserve_nulls()
    {
        InventoryLoadoutFramesBatch27Entry safekeeperFrame = InventoryLoadoutFramesBatch27Catalog.Entries
            .Single(static e => e.Name == "DA_Inventory_LF_Raider_T4_Safekeeper");
        Assert.Null(safekeeperFrame.AssetId);
        Assert.NotNull(safekeeperFrame.ContainerCount);

        InventoryLoadoutFramesBatch27Entry revivalPers = InventoryLoadoutFramesBatch27Catalog.Entries
            .Single(static e => e.Name == "DA_Persistence_Inventory_LF_Raider_T4_Revival");
        Assert.Null(revivalPers.NumSlots);
        Assert.Null(revivalPers.DevelopmentAvailability);
        Assert.NotNull(revivalPers.AssetId);
    }
}
