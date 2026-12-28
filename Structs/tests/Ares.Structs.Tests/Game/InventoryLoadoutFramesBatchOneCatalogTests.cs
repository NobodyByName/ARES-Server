using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

public sealed class InventoryLoadoutFramesBatchOneCatalogTests
{
    [Fact]
    public void CatalogMatchesExtractedPackageExportAndSchemaCounts()
    {
        Assert.Equal(25, InventoryLoadoutFramesBatchOneCatalog.PackageCount);
        Assert.Equal(25, InventoryLoadoutFramesBatchOneCatalog.Exports.Length);

        int distinctPackages = InventoryLoadoutFramesBatchOneCatalog.Exports
            .Select(static e => e.PackagePath)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .Count();
        Assert.Equal(25, distinctPackages);

        Assert.Equal(25, InventoryLoadoutFramesBatchOneCatalog.Exports.Count(static e => e.PropertiesJson is not null && e.PropertyError is null));
        Assert.Equal(10, InventoryLoadoutFramesBatchOneCatalog.Exports.Count(static e => e.ClassPath == "/Script/Angelscript.PersistenceDataAsset"));
        Assert.Equal(7, InventoryLoadoutFramesBatchOneCatalog.Exports.Count(static e => e.ClassPath == "/Script/Angelscript.InventoryContainerItemDataAsset"));
        Assert.Equal(7, InventoryLoadoutFramesBatchOneCatalog.Exports.Count(static e => e.ClassPath == "/Script/Angelscript.InventoryContainerSlotDataAsset"));
        Assert.Equal(1, InventoryLoadoutFramesBatchOneCatalog.Exports.Count(static e => e.ClassPath == "/Script/Angelscript.LoadoutFrameItemDataAsset"));
    }

    [Fact]
    public void KeyColonyRunLoadoutFrameRecordsMatchExtractedValues()
    {
        InventoryLoadoutFramesBatchOneExportDefinition frame = Assert.Single(InventoryLoadoutFramesBatchOneCatalog.Exports, static e => e.ExportName == "DA_Inventory_LF_ColonyRun");
        Assert.Equal(2, frame.DevelopmentAvailability);
        Assert.Equal("/Game/Pioneer/InventoryAssets/LoadoutFrames/ColonyRun/DA_Persistence_Inventory_LF_ColonyRun.DA_Persistence_Inventory_LF_ColonyRun", frame.ResolvedPersistencePath);
        Assert.Null(frame.IdentifierTagName);
        Assert.Null(frame.AssetId);

        InventoryLoadoutFramesBatchOneExportDefinition framePersist = Assert.Single(InventoryLoadoutFramesBatchOneCatalog.Exports, static e => e.ExportName == "DA_Persistence_Inventory_LF_ColonyRun");
        Assert.Equal("Online.Item.Loadout.ColonyRun.Item", framePersist.IdentifierTagName);
        Assert.Equal(-1762977188, framePersist.AssetId);

        InventoryLoadoutFramesBatchOneExportDefinition armorItem = Assert.Single(InventoryLoadoutFramesBatchOneCatalog.Exports, static e => e.ExportName == "DA_Inventory_LF_ColonyRun_ContainerItem_Armor");
        Assert.Equal(1, armorItem.NumSlots);
        Assert.Equal(2, armorItem.DevelopmentAvailability);
        Assert.Equal("/Game/Pioneer/InventoryAssets/ContentSlots/DA_Inventory_ContentSlot_Armor_Light.DA_Inventory_ContentSlot_Armor_Light", armorItem.ResolvedContentSlotPath);
        Assert.Equal("/Game/Pioneer/InventoryAssets/LoadoutFrames/ColonyRun/DA_Persistence_Inventory_LF_ColonyRun_ContainerItem_Armor.DA_Persistence_Inventory_LF_ColonyRun_ContainerItem_Armor", armorItem.ResolvedPersistencePath);

        InventoryLoadoutFramesBatchOneExportDefinition armorSlot = Assert.Single(InventoryLoadoutFramesBatchOneCatalog.Exports, static e => e.ExportName == "DA_Inventory_LF_ColonyRun_ContainerSlot_Armor");
        Assert.Equal(2, armorSlot.DevelopmentAvailability);
        Assert.Equal("/Game/Pioneer/InventoryAssets/LoadoutFrames/ColonyRun/DA_Inventory_LF_ColonyRun_ContainerItem_Armor.DA_Inventory_LF_ColonyRun_ContainerItem_Armor", armorSlot.ResolvedDefaultContainerPath);
        Assert.Equal("/Game/Pioneer/InventoryAssets/LoadoutFrames/ColonyRun/DA_Persistence_Inventory_LF_ColonyRun_ContainerSlot_Armor.DA_Persistence_Inventory_LF_ColonyRun_ContainerSlot_Armor", armorSlot.ResolvedPersistencePath);

        InventoryLoadoutFramesBatchOneExportDefinition backpackSlotPersist = Assert.Single(InventoryLoadoutFramesBatchOneCatalog.Exports, static e => e.ExportName == "DA_Persistence_Inventory_LF_ColonyRun_ContainerSlot_Backpack");
        Assert.Equal("Online.Item.Loadout.ColonyRun.ContainerSlot.Backpack", backpackSlotPersist.IdentifierTagName);
        Assert.Equal(1797852311, backpackSlotPersist.AssetId);
    }
}
