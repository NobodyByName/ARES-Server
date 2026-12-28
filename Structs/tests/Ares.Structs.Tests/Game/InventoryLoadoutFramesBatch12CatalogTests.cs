using Ares.Structs.Game.InventoryAssets;

namespace Ares.Structs.Tests.Game;

/// <summary>Verifies all 25 cooked assets (25 <c>complete</c> exports) from <c>next-batch-inventory-loadoutframes-12.json</c> and explicit nulls.</summary>
public sealed class InventoryLoadoutFramesBatch12CatalogTests
{
    [Fact]
    public void Catalog_contains_all_twenty_five_entries_with_expected_schema_counts()
    {
        Assert.Equal(25, InventoryLoadoutFramesBatch12Catalog.Entries.Length);
        Assert.Equal(11, InventoryLoadoutFramesBatch12Catalog.Entries.Count(static e => e.ClassId == "ScriptImport:3a2e3362c240f94b"));
        Assert.Equal(1, InventoryLoadoutFramesBatch12Catalog.Entries.Count(static e => e.ClassId == "ScriptImport:2d424f56313d27ae"));
        Assert.Equal(8, InventoryLoadoutFramesBatch12Catalog.Entries.Count(static e => e.ClassId == "ScriptImport:25d3f0d36bf08132"));
        Assert.Equal(5, InventoryLoadoutFramesBatch12Catalog.Entries.Count(static e => e.ClassId == "ScriptImport:1eb1c2e1e6d8bb5b"));
    }

    [Fact]
    public void Persistence_ids_frame_container_count_and_absent_fields_match_extracted_json()
    {
        InventoryLoadoutFramesBatch12Entry meleePersistence = InventoryLoadoutFramesBatch12Catalog.Entries
            .Single(static e => e.Name == "DA_Persistence_Inventory_LF_Looting_T1_ContainerItem_Melee");
        Assert.Equal("Online.Item.Loadout.Looting_T1.Container.Melee", meleePersistence.IdentifierTagName);
        Assert.Equal(-1989158897, meleePersistence.AssetId);
        Assert.Null(meleePersistence.NumSlots);
        Assert.Null(meleePersistence.DevelopmentAvailability);

        InventoryLoadoutFramesBatch12Entry lootingT2 = InventoryLoadoutFramesBatch12Catalog.Entries
            .Single(static e => e.Name == "DA_Inventory_LF_Looting_T2");
        Assert.Equal(8, lootingT2.ContainerCount);
        Assert.Equal(-25, lootingT2.PersistenceDataAssetImport);
        Assert.Equal(2, lootingT2.DevelopmentAvailability);
        Assert.Null(lootingT2.AssetId);
    }
}
