using Ares.Structs.Game.Enemies;

namespace Ares.Structs.Tests.Game;

public sealed class EnemiesBatchNineCatalogTests
{
    [Fact]
    public void Catalog_contains_all_twenty_five_packages_and_seventy_three_exports()
    {
        Assert.Equal(25, EnemiesBatchNineCatalog.PackageCount);
        Assert.Equal(25, EnemiesBatchNineCatalog.Exports.Select(e => e.PackagePath).Distinct().Count());
        Assert.Equal(73, EnemiesBatchNineCatalog.Exports.Length);
        Assert.Equal(53, EnemiesBatchNineCatalog.Exports.Count(e => e.PropertiesJson is not null && e.PropertyError is null));
        Assert.Equal(20, EnemiesBatchNineCatalog.Exports.Count(e => e.PropertiesJson is null && e.PropertyError is not null));
        foreach (EnemiesBatchNineExportDefinition export in EnemiesBatchNineCatalog.Exports)
        {
            Assert.StartsWith("/Game/Pioneer/Enemies/", export.PackagePath);
        }
    }

    [Fact]
    public void Decoded_persistence_enemy_type_and_balancing_fields_match_source()
    {
        EnemiesBatchNineExportDefinition monolith = Assert.Single(
            EnemiesBatchNineCatalog.Exports,
            e => e.ExportName == "DA_Persistence_Enemy_Monolith");
        Assert.Equal("Online.Enemy.Monolith", monolith.IdentifierTagName);
        Assert.Equal(-400146311, monolith.AssetId);

        EnemiesBatchNineExportDefinition mustard = Assert.Single(
            EnemiesBatchNineCatalog.Exports,
            e => e.ExportName == "DA_Persistence_Enemy_Mustard");
        Assert.Equal("Online.Enemy.Mustard", mustard.IdentifierTagName);
        Assert.Equal(1433557427, mustard.AssetId);

        EnemiesBatchNineExportDefinition pingerType = Assert.Single(
            EnemiesBatchNineCatalog.Exports,
            e => e.ExportName == "DA_EnemyType_Pinger");
        Assert.Equal(-1562077677, pingerType.EnemyTypeId);
        Assert.Equal("Enemy.ScoutDrone.Pinger", pingerType.EnemyTag);
        Assert.Null(pingerType.CanFly);
        Assert.Equal(2, pingerType.DevelopmentAvailability);

        EnemiesBatchNineExportDefinition mustardBal = Assert.Single(
            EnemiesBatchNineCatalog.Exports,
            e => e.ExportName == "DA_Balancing_C_Mustard");
        Assert.Equal("C_Mustard", mustardBal.EntryName);
        Assert.Equal(3D, mustardBal.PullResistance);

        EnemiesBatchNineExportDefinition pingerBal = Assert.Single(
            EnemiesBatchNineCatalog.Exports,
            e => e.ExportName == "DA_Balancing_C_Pinger");
        Assert.Equal("C_Pinger", pingerBal.EntryName);
        Assert.Equal(1D, pingerBal.PullResistance);
    }
}
