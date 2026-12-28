using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

public sealed class InventoryLoadoutFramesBatchThreeCatalogTests
{
    [Fact]
    public void CatalogMatchesExtractedPackageExportAndSchemaCounts()
    {
        Assert.Equal(25, InventoryLoadoutFramesBatchThreeCatalog.PackageCount);
        Assert.Equal(25, InventoryLoadoutFramesBatchThreeCatalog.Exports.Length);

        int distinctPackages = InventoryLoadoutFramesBatchThreeCatalog.Exports
            .Select(static e => e.PackagePath)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .Count();
        Assert.Equal(25, distinctPackages);

        Assert.Equal(25, InventoryLoadoutFramesBatchThreeCatalog.Exports.Count(static e => e.PropertiesJson is not null && e.PropertyError is null));
        Assert.Equal(10, InventoryLoadoutFramesBatchThreeCatalog.Exports.Count(static e => e.ClassPath == "/Script/Angelscript.PersistenceDataAsset"));
        Assert.Equal(7, InventoryLoadoutFramesBatchThreeCatalog.Exports.Count(static e => e.ClassPath == "/Script/Angelscript.InventoryContainerItemDataAsset"));
        Assert.Equal(7, InventoryLoadoutFramesBatchThreeCatalog.Exports.Count(static e => e.ClassPath == "/Script/Angelscript.InventoryContainerSlotDataAsset"));
        Assert.Equal(1, InventoryLoadoutFramesBatchThreeCatalog.Exports.Count(static e => e.ClassPath == "/Script/Angelscript.LoadoutFrameItemDataAsset"));
    }

    [Fact]
    public void KeyCombatT1LoadoutFrameRecordsMatchExtractedValues()
    {
        InventoryLoadoutFramesBatchThreeExportDefinition frame = Assert.Single(InventoryLoadoutFramesBatchThreeCatalog.Exports, static e => e.ExportName == "DA_Inventory_LF_Combat_T1");
        Assert.Equal(2, frame.DevelopmentAvailability);
        Assert.Null(frame.IdentifierTagName);
        Assert.Null(frame.AssetId);

        InventoryLoadoutFramesBatchThreeExportDefinition framePersist = Assert.Single(InventoryLoadoutFramesBatchThreeCatalog.Exports, static e => e.ExportName == "DA_Persistence_Inventory_LF_Combat_T1");
        Assert.Equal("Online.Item.Loadout.Combat_T1.Item", framePersist.IdentifierTagName);
        Assert.Equal(485800788, framePersist.AssetId);

        InventoryLoadoutFramesBatchThreeExportDefinition backpackItem = Assert.Single(InventoryLoadoutFramesBatchThreeCatalog.Exports, static e => e.ExportName == "DA_Inventory_LF_Combat_T1_ContainerItem_Backpack");
        Assert.Equal(16, backpackItem.NumSlots);
        Assert.Equal(2, backpackItem.DevelopmentAvailability);

        InventoryLoadoutFramesBatchThreeExportDefinition beltItem = Assert.Single(InventoryLoadoutFramesBatchThreeCatalog.Exports, static e => e.ExportName == "DA_Inventory_LF_Combat_T1_ContainerItem_Belt");
        Assert.Equal(4, beltItem.NumSlots);
        Assert.Equal(2, beltItem.DevelopmentAvailability);

        InventoryLoadoutFramesBatchThreeExportDefinition freeLoadoutWeapon2 = Assert.Single(InventoryLoadoutFramesBatchThreeCatalog.Exports, static e => e.ExportName == "DA_Persistence_Inventory_LF_Combat_FreeLoadout_ContainerSlot_Weapon2");
        Assert.Equal("Online.Item.Loadout.Combat_FreeLoadout.ContainerSlot.Weapon2", freeLoadoutWeapon2.IdentifierTagName);
        Assert.Equal(-171297932, freeLoadoutWeapon2.AssetId);

        InventoryLoadoutFramesBatchThreeExportDefinition armorSlotPersist = Assert.Single(InventoryLoadoutFramesBatchThreeCatalog.Exports, static e => e.ExportName == "DA_Persistence_Inventory_LF_Combat_T1_ContainerSlot_Armor");
        Assert.Equal("Online.Item.Loadout.Combat_T1.ContainerSlot.Armor", armorSlotPersist.IdentifierTagName);
        Assert.Equal(-1347093084, armorSlotPersist.AssetId);
    }
}
