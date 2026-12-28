using Ares.Structs.Game.Enemies;

namespace Ares.Structs.Tests.Game;

public sealed class EnemiesBatchThreeCatalogTests
{
    [Fact]
    public void Catalog_contains_all_twenty_five_packages_and_thirty_two_exports()
    {
        Assert.Equal(25, EnemiesBatchThreeCatalog.PackageCount);
        Assert.Equal(25, EnemiesBatchThreeCatalog.Exports.Select(e => e.PackagePath).Distinct().Count());
        Assert.Equal(32, EnemiesBatchThreeCatalog.Exports.Length);
        Assert.Equal(24, EnemiesBatchThreeCatalog.Exports.Count(e => e.PropertiesJson is not null && e.PropertyError is null));
        Assert.Equal(8, EnemiesBatchThreeCatalog.Exports.Count(e => e.PropertiesJson is null && e.PropertyError is not null));
        foreach (EnemiesBatchThreeExportDefinition export in EnemiesBatchThreeCatalog.Exports)
        {
            Assert.StartsWith("/Game/Pioneer/Enemies/", export.PackagePath);
        }
    }

    [Fact]
    public void Decoded_persistence_and_balancing_fields_match_source()
    {
        EnemiesBatchThreeExportDefinition turret = Assert.Single(
            EnemiesBatchThreeCatalog.Exports,
            e => e.ExportName == "DA_Persistence_Emplacement_Turret");
        Assert.Equal("Online.Enemy.Emplacement.Turret", turret.IdentifierTagName);
        Assert.Equal(1568151646, turret.AssetId);

        EnemiesBatchThreeExportDefinition flash = Assert.Single(
            EnemiesBatchThreeCatalog.Exports,
            e => e.ExportName == "DA_Persistence_Enemy_DetonatorFlashDrone");
        Assert.Equal("Online.Enemy.KamikazeDrone.Flash", flash.IdentifierTagName);
        Assert.Equal(1105976555, flash.AssetId);

        EnemiesBatchThreeExportDefinition bomberBal = Assert.Single(
            EnemiesBatchThreeCatalog.Exports,
            e => e.ExportName == "DA_Balancing_C_HeavyDrone_Bomber");
        Assert.Equal("C_HeavyDrone_Bomber", bomberBal.EntryName);
        Assert.Equal(3D, bomberBal.PullResistance);

        EnemiesBatchThreeExportDefinition drillBal = Assert.Single(
            EnemiesBatchThreeCatalog.Exports,
            e => e.ExportName == "DA_Balancing_C_TractorDrill");
        Assert.Equal("C_TractorDrill", drillBal.EntryName);
        Assert.Null(drillBal.PullResistance);
    }
}
