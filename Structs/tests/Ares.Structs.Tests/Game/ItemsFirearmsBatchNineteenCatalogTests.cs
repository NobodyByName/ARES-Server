using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

public sealed class ItemsFirearmsBatchNineteenCatalogTests
{
    [Fact]
    public void CatalogMatchesExtractedPackageExportAndSchemaCounts()
    {
        Assert.Equal(25, ItemsFirearmsBatchNineteenCatalog.PackageCount);
        Assert.Equal(31, ItemsFirearmsBatchNineteenCatalog.Exports.Length);

        int distinctPackages = ItemsFirearmsBatchNineteenCatalog.Exports
            .Select(static e => e.PackagePath)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .Count();
        Assert.Equal(25, distinctPackages);

        Assert.Equal(25, ItemsFirearmsBatchNineteenCatalog.Exports.Count(static e => e.PropertiesJson is not null && e.PropertyError is null));
        Assert.Equal(6, ItemsFirearmsBatchNineteenCatalog.Exports.Count(static e => e.PropertiesJson is null && e.PropertyError is not null));
        Assert.Equal(10, ItemsFirearmsBatchNineteenCatalog.Exports.Count(static e => e.ClassPath == "/Script/Angelscript.PersistenceDataAsset"));
        Assert.Equal(6, ItemsFirearmsBatchNineteenCatalog.Exports.Count(static e => e.ClassPath == "/Script/Angelscript.UIGameplayItemMetaDataItem"));
        Assert.Equal(4, ItemsFirearmsBatchNineteenCatalog.Exports.Count(static e => e.ClassPath == "/Script/Angelscript.ModSlotAsset"));
        Assert.Equal(1, ItemsFirearmsBatchNineteenCatalog.Exports.Count(static e => e.ClassPath == "/Script/Angelscript.DispersionStateDataAsset"));
        Assert.Equal(1, ItemsFirearmsBatchNineteenCatalog.Exports.Count(static e => e.ClassPath == "/Script/Angelscript.ItemUpgradeNodeData"));
        Assert.Equal(1, ItemsFirearmsBatchNineteenCatalog.Exports.Count(static e => e.ClassPath == "/Script/Angelscript.RecoilProfileDataAsset"));
        Assert.Equal(1, ItemsFirearmsBatchNineteenCatalog.Exports.Count(static e => e.ClassPath == "/Script/Angelscript.WeaponAnimations"));
        Assert.Equal(1, ItemsFirearmsBatchNineteenCatalog.Exports.Count(static e => e.ClassPath == "/Script/Angelscript.WeaponRedirectorAsset"));
        Assert.Equal(1, ItemsFirearmsBatchNineteenCatalog.Exports.Count(static e => e.ClassPath == "/Script/Angelscript.WeaponItemAnimationContainer"));
        Assert.Equal(5, ItemsFirearmsBatchNineteenCatalog.Exports.Count(static e => e.ClassPath == "/Script/EmbarkUI.UIMetaDataAsset"));
    }

    [Fact]
    public void KeyFirearmRecordsAndUndecodedErrorsMatchExtractedValues()
    {
        ItemsFirearmsBatchNineteenExportDefinition shotgunPersist = Assert.Single(ItemsFirearmsBatchNineteenCatalog.Exports, static e => e.ExportName == "DA_Persistence_Shotgun_Energy_Adjustable_01");
        Assert.Equal("Online.Item.Weapon.Firearm.Shotgun.Energy_Adjustable_01", shotgunPersist.IdentifierTagName);
        Assert.Equal(556377413, shotgunPersist.AssetId);

        ItemsFirearmsBatchNineteenExportDefinition modSlot = Assert.Single(ItemsFirearmsBatchNineteenCatalog.Exports, static e => e.ExportName == "DA_ModSlot_Firearm_Stock");
        Assert.Equal(2, modSlot.DevelopmentAvailability);

        ItemsFirearmsBatchNineteenExportDefinition ascendedMeta = Assert.Single(ItemsFirearmsBatchNineteenCatalog.Exports, static e => e.PackagePath.EndsWith("DA_UIMetaData_Shotgun_PumpAction_01_Ascended", StringComparison.Ordinal) && e.ExportName == "UIGameplayItemMetaDataItem_250");
        Assert.Equal(6, ascendedMeta.QualityLevel);

        ItemsFirearmsBatchNineteenExportDefinition animContainer = Assert.Single(ItemsFirearmsBatchNineteenCatalog.Exports, static e => e.ExportName == "DA_ItemAnimationContainer_Shotgun_Energy_Adjustable_01");
        Assert.Null(animContainer.PropertiesJson);
        Assert.Contains("BWABlendSettings", animContainer.PropertyError, StringComparison.Ordinal);

        ItemsFirearmsBatchNineteenExportDefinition outerUi = Assert.Single(ItemsFirearmsBatchNineteenCatalog.Exports, static e => e.ExportName == "DA_UIMetaData_Shotgun_Energy_Adjustable_01");
        Assert.Null(outerUi.PropertiesJson);
        Assert.Equal("No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", outerUi.PropertyError);
    }
}
