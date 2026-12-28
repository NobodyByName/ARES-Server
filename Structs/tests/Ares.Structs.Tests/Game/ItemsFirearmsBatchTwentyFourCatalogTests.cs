using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

public sealed class ItemsFirearmsBatchTwentyFourCatalogTests
{
    [Fact]
    public void CatalogMatchesExtractedPackageExportAndSchemaCounts()
    {
        Assert.Equal(25, ItemsFirearmsBatchTwentyFourCatalog.PackageCount);
        Assert.Equal(33, ItemsFirearmsBatchTwentyFourCatalog.Exports.Length);

        int distinctPackages = ItemsFirearmsBatchTwentyFourCatalog.Exports
            .Select(static e => e.PackagePath)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .Count();
        Assert.Equal(25, distinctPackages);

        Assert.Equal(22, ItemsFirearmsBatchTwentyFourCatalog.Exports.Count(static e => e.PropertiesJson is not null && e.PropertyError is null));
        Assert.Equal(11, ItemsFirearmsBatchTwentyFourCatalog.Exports.Count(static e => e.PropertiesJson is null && e.PropertyError is not null));
        Assert.Equal(10, ItemsFirearmsBatchTwentyFourCatalog.Exports.Count(static e => e.ClassPath == "/Script/Angelscript.PersistenceDataAsset"));
        Assert.Equal(7, ItemsFirearmsBatchTwentyFourCatalog.Exports.Count(static e => e.ClassPath == "/Script/Angelscript.UIGameplayItemMetaDataItem"));
        Assert.Equal(1, ItemsFirearmsBatchTwentyFourCatalog.Exports.Count(static e => e.ClassPath == "/Script/Angelscript.DispersionStateDataAsset"));
        Assert.Equal(1, ItemsFirearmsBatchTwentyFourCatalog.Exports.Count(static e => e.ClassPath == "/Script/Angelscript.RecoilProfileDataAsset"));
        Assert.Equal(1, ItemsFirearmsBatchTwentyFourCatalog.Exports.Count(static e => e.ClassPath == "/Script/Angelscript.UIStatsMetaDataItem"));
        Assert.Equal(1, ItemsFirearmsBatchTwentyFourCatalog.Exports.Count(static e => e.ClassPath == "/Script/Angelscript.WeaponAnimations"));
        Assert.Equal(1, ItemsFirearmsBatchTwentyFourCatalog.Exports.Count(static e => e.ClassPath == "/Script/Angelscript.WeaponRedirectorAsset"));
        Assert.Equal(4, ItemsFirearmsBatchTwentyFourCatalog.Exports.Count(static e => e.ClassPath == "/Script/Angelscript.WeaponItemAnimationContainer"));
        Assert.Equal(7, ItemsFirearmsBatchTwentyFourCatalog.Exports.Count(static e => e.ClassPath == "/Script/EmbarkUI.UIMetaDataAsset"));
    }

    [Fact]
    public void KeyFirearmRecordsAndUndecodedErrorsMatchExtractedValues()
    {
        ItemsFirearmsBatchTwentyFourExportDefinition beamPersist = Assert.Single(ItemsFirearmsBatchTwentyFourCatalog.Exports, static e => e.ExportName == "DA_Persistence_Special_BeamRifle_01");
        Assert.Equal("Online.Item.Weapon.Firearm.Special.BeamRifle_01", beamPersist.IdentifierTagName);
        Assert.Equal(1372066888, beamPersist.AssetId);

        ItemsFirearmsBatchTwentyFourExportDefinition beamMeta = Assert.Single(ItemsFirearmsBatchTwentyFourCatalog.Exports, static e => e.ExportName == "UIGameplayItemMetaDataItem_18");
        Assert.Equal(5, beamMeta.QualityLevel);

        ItemsFirearmsBatchTwentyFourExportDefinition railgunPersist = Assert.Single(ItemsFirearmsBatchTwentyFourCatalog.Exports, static e => e.ExportName == "DA_Persistence_Special_Railgun_01_Ascended");
        Assert.Equal("Online.Item.Weapon.Firearm.Special.Railgun_01.Ascended", railgunPersist.IdentifierTagName);
        Assert.Equal(1742442408, railgunPersist.AssetId);

        ItemsFirearmsBatchTwentyFourExportDefinition railgunMeta = Assert.Single(ItemsFirearmsBatchTwentyFourCatalog.Exports, static e => e.PackagePath.EndsWith("DA_UIMetaData_Special_Railgun_01_Ascended", StringComparison.Ordinal) && e.ExportName == "UIGameplayItemMetaDataItem_250");
        Assert.Equal(6, railgunMeta.QualityLevel);

        ItemsFirearmsBatchTwentyFourExportDefinition animErr = Assert.Single(ItemsFirearmsBatchTwentyFourCatalog.Exports, static e => e.ExportName == "DA_ItemAnimationContainer_Special_BeamRifle_01");
        Assert.Null(animErr.PropertiesJson);
        Assert.Contains("BWABlendSettings", animErr.PropertyError, StringComparison.Ordinal);

        ItemsFirearmsBatchTwentyFourExportDefinition outerUi = Assert.Single(ItemsFirearmsBatchTwentyFourCatalog.Exports, static e => e.ExportName == "DA_UIMetaData_Special_BeamRifle_01");
        Assert.Null(outerUi.PropertiesJson);
        Assert.Equal("No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", outerUi.PropertyError);
    }
}
