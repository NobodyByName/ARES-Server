using Ares.Structs.Game.InventoryAssets;

namespace Ares.Structs.Tests.Game;

/// <summary>Verifies all 25 cooked assets (25 <c>complete</c> exports) from <c>next-batch-inventory-loadoutframes-18.json</c> and explicit nulls.</summary>
public sealed class InventoryLoadoutFramesBatch18CatalogTests
{
    [Fact]
    public void Catalog_contains_all_twenty_five_entries_with_expected_schema_counts()
    {
        Assert.Equal(25, InventoryLoadoutFramesBatch18Catalog.Entries.Length);
        Assert.Equal(15, InventoryLoadoutFramesBatch18Catalog.Entries.Count(static e => e.ClassId == "ScriptImport:3a2e3362c240f94b"));
        Assert.Equal(6, InventoryLoadoutFramesBatch18Catalog.Entries.Count(static e => e.ClassId == "ScriptImport:25d3f0d36bf08132"));
        Assert.Equal(4, InventoryLoadoutFramesBatch18Catalog.Entries.Count(static e => e.ClassId == "ScriptImport:1eb1c2e1e6d8bb5b"));
    }

    [Fact]
    public void Verbatim_mobility_and_raider01_entries_preserve_nulls()
    {
        InventoryLoadoutFramesBatch18Entry mobilityPers = InventoryLoadoutFramesBatch18Catalog.Entries
            .Single(static e => e.Name == "DA_Persistence_Inventory_LF_Mobility");
        Assert.Null(mobilityPers.NumSlots);
        Assert.Null(mobilityPers.DevelopmentAvailability);
        Assert.NotNull(mobilityPers.AssetId);

        InventoryLoadoutFramesBatch18Entry raiderArmor = InventoryLoadoutFramesBatch18Catalog.Entries
            .Single(static e => e.Name == "DA_Inventory_LF_Raider01_ContainerItem_Armor");
        Assert.Null(raiderArmor.AssetId);
        Assert.NotNull(raiderArmor.NumSlots);
    }
}
