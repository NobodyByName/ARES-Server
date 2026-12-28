using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

public sealed class InventoryLoadoutFramesBatchEightCatalogTests
{
    [Fact]
    public void CatalogMatchesExtractedPackageExportAndSchemaCounts()
    {
        Assert.Equal(25, InventoryLoadoutFramesBatchEightCatalog.PackageCount);
        Assert.Equal(25, InventoryLoadoutFramesBatchEightCatalog.Exports.Length);

        int distinctPackages = InventoryLoadoutFramesBatchEightCatalog.Exports
            .Select(static e => e.PackagePath)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .Count();
        Assert.Equal(25, distinctPackages);

        Assert.Equal(25, InventoryLoadoutFramesBatchEightCatalog.Exports.Count(static e => e.PropertiesJson is not null && e.PropertyError is null));
        Assert.Equal(0, InventoryLoadoutFramesBatchEightCatalog.Exports.Count(static e => e.PropertyError is not null));
        Assert.Equal(8, InventoryLoadoutFramesBatchEightCatalog.Exports.Count(static e => e.ClassPath == "/Script/Angelscript.InventoryContainerItemDataAsset"));
        Assert.Equal(8, InventoryLoadoutFramesBatchEightCatalog.Exports.Count(static e => e.ClassPath == "/Script/Angelscript.InventoryContainerSlotDataAsset"));
        Assert.Equal(8, InventoryLoadoutFramesBatchEightCatalog.Exports.Count(static e => e.ClassPath == "/Script/Angelscript.PersistenceDataAsset"));
        Assert.Equal(1, InventoryLoadoutFramesBatchEightCatalog.Exports.Count(static e => e.ClassPath == "/Script/Angelscript.LoadoutFrameItemDataAsset"));
    }

    [Fact]
    public void KeyLoadoutFrameRecordsMatchExtractedValues()
    {
        InventoryLoadoutFramesBatchEightExportDefinition flankingSlot1 = Assert.Single(InventoryLoadoutFramesBatchEightCatalog.Exports, static e => e.ExportName == "DA_Persistence_Inventory_LF_Combat_T3_Flanking_ContainerSlot_Weapon1");
        Assert.Equal("Online.Item.Loadout.Combat_T3_Flanking.ContainerSlot.Weapon1", flankingSlot1.IdentifierTagName);
        Assert.Equal(-1951392437, flankingSlot1.AssetId);

        InventoryLoadoutFramesBatchEightExportDefinition combatFrame = Assert.Single(InventoryLoadoutFramesBatchEightCatalog.Exports, static e => e.ExportName == "DA_Inventory_LF_Combat");
        Assert.Equal(2, combatFrame.DevelopmentAvailability);
        Assert.Null(combatFrame.NumSlots);

        InventoryLoadoutFramesBatchEightExportDefinition backpack = Assert.Single(InventoryLoadoutFramesBatchEightCatalog.Exports, static e => e.ExportName == "DA_Inventory_LF_Combat_ContainerItem_Backpack");
        Assert.Equal(2, backpack.DevelopmentAvailability);
        Assert.Equal(12, backpack.NumSlots);

        InventoryLoadoutFramesBatchEightExportDefinition belt = Assert.Single(InventoryLoadoutFramesBatchEightCatalog.Exports, static e => e.ExportName == "DA_Inventory_LF_Combat_ContainerItem_Belt");
        Assert.Equal(4, belt.NumSlots);

        InventoryLoadoutFramesBatchEightExportDefinition combatPersist = Assert.Single(InventoryLoadoutFramesBatchEightCatalog.Exports, static e => e.ExportName == "DA_Persistence_Inventory_LF_Combat");
        Assert.Equal("Online.Item.Loadout.Combat.Item", combatPersist.IdentifierTagName);
        Assert.Equal(1897376358, combatPersist.AssetId);
    }
}
