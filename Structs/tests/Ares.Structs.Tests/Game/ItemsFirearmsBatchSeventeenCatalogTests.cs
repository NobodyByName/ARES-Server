using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

public sealed class ItemsFirearmsBatchSeventeenCatalogTests
{
    [Fact]
    public void CatalogMatchesExtractedPackageExportAndSchemaCounts()
    {
        Assert.Equal(25, ItemsFirearmsBatchSeventeenCatalog.PackageCount);
        Assert.Equal(25, ItemsFirearmsBatchSeventeenCatalog.Exports.Length);

        int distinctPackages = ItemsFirearmsBatchSeventeenCatalog.Exports
            .Select(static e => e.PackagePath)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .Count();
        Assert.Equal(25, distinctPackages);

        Assert.Equal(22, ItemsFirearmsBatchSeventeenCatalog.Exports.Count(static e => e.PropertiesJson is not null && e.PropertyError is null));
        Assert.Equal(3, ItemsFirearmsBatchSeventeenCatalog.Exports.Count(static e => e.PropertiesJson is null && e.PropertyError is not null));
        Assert.Equal(8, ItemsFirearmsBatchSeventeenCatalog.Exports.Count(static e => e.ClassPath == "/Script/Angelscript.WeaponAnimations"));
        Assert.Equal(8, ItemsFirearmsBatchSeventeenCatalog.Exports.Count(static e => e.ClassPath == "/Script/Angelscript.WeaponModVisualizationAsset"));
        Assert.Equal(4, ItemsFirearmsBatchSeventeenCatalog.Exports.Count(static e => e.ClassPath == "/Script/Angelscript.ModSlotAsset"));
        Assert.Equal(2, ItemsFirearmsBatchSeventeenCatalog.Exports.Count(static e => e.ClassPath == "/Script/Angelscript.MeleeMetricsDataAsset"));
        Assert.Equal(3, ItemsFirearmsBatchSeventeenCatalog.Exports.Count(static e => e.ClassPath == "/Script/Angelscript.AnimationLocoStateDataAsset"));
    }

    [Fact]
    public void KeyFirearmRecordsAndUndecodedErrorsMatchExtractedValues()
    {
        ItemsFirearmsBatchSeventeenExportDefinition modSlot = Assert.Single(ItemsFirearmsBatchSeventeenCatalog.Exports, static e => e.ExportName == "DA_ModSlot_Firearm_MagazineLight");
        Assert.Equal(2, modSlot.DevelopmentAvailability);
        Assert.NotNull(modSlot.PropertiesJson);

        ItemsFirearmsBatchSeventeenExportDefinition magVis = Assert.Single(ItemsFirearmsBatchSeventeenCatalog.Exports, static e => e.ExportName == "DA_Visual_WeaponMod_Mag_Light_Pistol_01");
        Assert.True(magVis.IsVisualPart);
        Assert.Equal("weapon_mag", magVis.AttachmentSocket);
        Assert.Equal("/Game/Pioneer/Items/Firearms/Shared/Magazines/Mag_Light_Pistol_01/SM_Mag_Light_Pistol_01_A.SM_Mag_Light_Pistol_01_A", magVis.ResolvedMeshPath);

        ItemsFirearmsBatchSeventeenExportDefinition lmgMelee = Assert.Single(ItemsFirearmsBatchSeventeenCatalog.Exports, static e => e.ExportName == "DA_FirearmMeleeWeapon_LMG_Metrics");
        Assert.Equal(6981L, lmgMelee.SerialSize);
        Assert.NotNull(lmgMelee.PropertiesJson);

        ItemsFirearmsBatchSeventeenExportDefinition locoDeploy = Assert.Single(ItemsFirearmsBatchSeventeenCatalog.Exports, static e => e.ExportName == "DA_AnimationLocoState_Deployables_Archetype");
        Assert.Null(locoDeploy.PropertiesJson);
        Assert.Contains("BWABlendSettings", locoDeploy.PropertyError, StringComparison.Ordinal);
    }
}
