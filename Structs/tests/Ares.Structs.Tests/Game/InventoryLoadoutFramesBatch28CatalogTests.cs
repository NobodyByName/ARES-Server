using Ares.Structs.Game.InventoryAssets;

namespace Ares.Structs.Tests.Game;

/// <summary>Verifies all 25 cooked assets (25 <c>complete</c> exports) from <c>next-batch-inventory-loadoutframes-28.json</c> and explicit nulls.</summary>
public sealed class InventoryLoadoutFramesBatch28CatalogTests
{
    [Fact]
    public void Catalog_contains_all_twenty_five_entries_with_expected_schema_counts()
    {
        Assert.Equal(25, InventoryLoadoutFramesBatch28Catalog.Entries.Length);
        Assert.Equal(17, InventoryLoadoutFramesBatch28Catalog.Entries.Count(static e => e.ClassId == "ScriptImport:3a2e3362c240f94b"));
        Assert.Equal(8, InventoryLoadoutFramesBatch28Catalog.Entries.Count(static e => e.ClassId == "ScriptImport:1eb1c2e1e6d8bb5b"));
    }

    [Fact]
    public void Verbatim_t4_safekeeper_entries_preserve_nulls()
    {
        InventoryLoadoutFramesBatch28Entry slotArmor = InventoryLoadoutFramesBatch28Catalog.Entries
            .Single(static e => e.Name == "DA_Inventory_LF_Raider_T4_Safekeeper_ContainerSlot_Armor");
        Assert.Null(slotArmor.AssetId);
        Assert.NotNull(slotArmor.DefaultContainerImport);

        InventoryLoadoutFramesBatch28Entry safekeeperPers = InventoryLoadoutFramesBatch28Catalog.Entries
            .Single(static e => e.Name == "DA_Persistence_Inventory_LF_Raider_T4_Safekeeper");
        Assert.Null(safekeeperPers.NumSlots);
        Assert.Null(safekeeperPers.DevelopmentAvailability);
        Assert.NotNull(safekeeperPers.AssetId);
    }
}
