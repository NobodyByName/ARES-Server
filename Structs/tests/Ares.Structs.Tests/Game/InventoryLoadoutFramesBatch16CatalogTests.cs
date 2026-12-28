using Ares.Structs.Game.InventoryAssets;

namespace Ares.Structs.Tests.Game;

/// <summary>Verifies all 25 cooked assets (25 <c>complete</c> exports) from <c>next-batch-inventory-loadoutframes-16.json</c> and explicit nulls.</summary>
public sealed class InventoryLoadoutFramesBatch16CatalogTests
{
    [Fact]
    public void Catalog_contains_all_twenty_five_entries_with_expected_schema_counts()
    {
        Assert.Equal(25, InventoryLoadoutFramesBatch16Catalog.Entries.Length);
        Assert.Equal(10, InventoryLoadoutFramesBatch16Catalog.Entries.Count(static e => e.ClassId == "ScriptImport:3a2e3362c240f94b"));
        Assert.Equal(1, InventoryLoadoutFramesBatch16Catalog.Entries.Count(static e => e.ClassId == "ScriptImport:2d424f56313d27ae"));
        Assert.Equal(7, InventoryLoadoutFramesBatch16Catalog.Entries.Count(static e => e.ClassId == "ScriptImport:25d3f0d36bf08132"));
        Assert.Equal(7, InventoryLoadoutFramesBatch16Catalog.Entries.Count(static e => e.ClassId == "ScriptImport:1eb1c2e1e6d8bb5b"));
    }

    [Fact]
    public void Verbatim_medic_entries_preserve_nulls()
    {
        InventoryLoadoutFramesBatch16Entry medicFrame = InventoryLoadoutFramesBatch16Catalog.Entries
            .Single(static e => e.Name == "DA_Inventory_LF_Medic");
        Assert.Null(medicFrame.AssetId);
        Assert.NotNull(medicFrame.ContainerCount);

        InventoryLoadoutFramesBatch16Entry medicPers = InventoryLoadoutFramesBatch16Catalog.Entries
            .Single(static e => e.Name == "DA_Persistence_Inventory_LF_Medic");
        Assert.Null(medicPers.NumSlots);
        Assert.Null(medicPers.DevelopmentAvailability);
        Assert.NotNull(medicPers.AssetId);
    }
}
