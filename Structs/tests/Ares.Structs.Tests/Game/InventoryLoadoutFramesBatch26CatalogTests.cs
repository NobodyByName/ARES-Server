using Ares.Structs.Game.InventoryAssets;

namespace Ares.Structs.Tests.Game;

/// <summary>Verifies all 25 cooked assets (25 <c>complete</c> exports) from <c>next-batch-inventory-loadoutframes-26.json</c> and explicit nulls.</summary>
public sealed class InventoryLoadoutFramesBatch26CatalogTests
{
    [Fact]
    public void Catalog_contains_all_twenty_five_entries_with_expected_schema_counts()
    {
        Assert.Equal(25, InventoryLoadoutFramesBatch26Catalog.Entries.Length);
        Assert.Equal(11, InventoryLoadoutFramesBatch26Catalog.Entries.Count(static e => e.ClassId == "ScriptImport:3a2e3362c240f94b"));
        Assert.Equal(1, InventoryLoadoutFramesBatch26Catalog.Entries.Count(static e => e.ClassId == "ScriptImport:2d424f56313d27ae"));
        Assert.Equal(7, InventoryLoadoutFramesBatch26Catalog.Entries.Count(static e => e.ClassId == "ScriptImport:25d3f0d36bf08132"));
        Assert.Equal(6, InventoryLoadoutFramesBatch26Catalog.Entries.Count(static e => e.ClassId == "ScriptImport:1eb1c2e1e6d8bb5b"));
    }

    [Fact]
    public void Verbatim_t4_revival_and_standard_entries_preserve_nulls()
    {
        InventoryLoadoutFramesBatch26Entry revivalFrame = InventoryLoadoutFramesBatch26Catalog.Entries
            .Single(static e => e.Name == "DA_Inventory_LF_Raider_T4_Revival");
        Assert.Null(revivalFrame.AssetId);
        Assert.NotNull(revivalFrame.ContainerCount);

        InventoryLoadoutFramesBatch26Entry standardPers = InventoryLoadoutFramesBatch26Catalog.Entries
            .Single(static e => e.Name == "DA_Persistence_Inventory_LF_Standard_ContainerItem_MeleeWeapon");
        Assert.Null(standardPers.NumSlots);
        Assert.Null(standardPers.DevelopmentAvailability);
        Assert.NotNull(standardPers.AssetId);
    }
}
