using Ares.Structs.Game.Enemies;

namespace Ares.Structs.Tests.Game;

public sealed class EnemiesBatchTenCatalogTests
{
    [Fact]
    public void Catalog_contains_all_twenty_five_packages_and_fifty_six_exports()
    {
        Assert.Equal(25, EnemiesBatchTenCatalog.PackageCount);
        Assert.Equal(25, EnemiesBatchTenCatalog.Exports.Select(e => e.PackagePath).Distinct().Count());
        Assert.Equal(56, EnemiesBatchTenCatalog.Exports.Length);
        Assert.Equal(41, EnemiesBatchTenCatalog.Exports.Count(e => e.PropertiesJson is not null && e.PropertyError is null));
        Assert.Equal(15, EnemiesBatchTenCatalog.Exports.Count(e => e.PropertiesJson is null && e.PropertyError is not null));
        foreach (EnemiesBatchTenExportDefinition export in EnemiesBatchTenCatalog.Exports)
        {
            Assert.StartsWith("/Game/Pioneer/Enemies/", export.PackagePath);
        }
    }

    [Fact]
    public void Decoded_persistence_enemy_type_and_balancing_fields_match_source()
    {
        EnemiesBatchTenExportDefinition runner = Assert.Single(
            EnemiesBatchTenCatalog.Exports,
            e => e.ExportName == "DA_Persistence_Enemy_Runner");
        Assert.Equal("Online.Enemy.Runner", runner.IdentifierTagName);
        Assert.Equal(2015925366, runner.AssetId);

        EnemiesBatchTenExportDefinition runnerType = Assert.Single(
            EnemiesBatchTenCatalog.Exports,
            e => e.ExportName == "DA_EnemyType_Runner");
        Assert.Equal(2015925366, runnerType.EnemyTypeId);
        Assert.Equal("Enemy.Runner.Shrapnel", runnerType.EnemyTag);
        Assert.False(runnerType.CanFly);
        Assert.Equal(2, runnerType.DevelopmentAvailability);

        EnemiesBatchTenExportDefinition runnerBal = Assert.Single(
            EnemiesBatchTenCatalog.Exports,
            e => e.ExportName == "DA_Balancing_C_Runner");
        Assert.Equal("C_Runner", runnerBal.EntryName);
        Assert.Equal(2D, runnerBal.PullResistance);

        EnemiesBatchTenExportDefinition saltBal = Assert.Single(
            EnemiesBatchTenCatalog.Exports,
            e => e.ExportName == "DA_Balancing_C_Salt");
        Assert.Equal("C_Salt", saltBal.EntryName);
        Assert.Equal(3D, saltBal.PullResistance);
    }
}
