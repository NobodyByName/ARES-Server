using Ares.Structs.Game.Enemies;

namespace Ares.Structs.Tests.Game;

public sealed class EnemiesBatchSixCatalogTests
{
    [Fact]
    public void Catalog_contains_all_twenty_five_packages_and_sixty_seven_exports()
    {
        Assert.Equal(25, EnemiesBatchSixCatalog.PackageCount);
        Assert.Equal(25, EnemiesBatchSixCatalog.Exports.Select(e => e.PackagePath).Distinct().Count());
        Assert.Equal(67, EnemiesBatchSixCatalog.Exports.Length);
        Assert.Equal(55, EnemiesBatchSixCatalog.Exports.Count(e => e.PropertiesJson is not null && e.PropertyError is null));
        Assert.Equal(12, EnemiesBatchSixCatalog.Exports.Count(e => e.PropertiesJson is null && e.PropertyError is not null));
        foreach (EnemiesBatchSixExportDefinition export in EnemiesBatchSixCatalog.Exports)
        {
            Assert.StartsWith("/Game/Pioneer/Enemies/", export.PackagePath);
        }
    }

    [Fact]
    public void Decoded_persistence_enemy_type_and_balancing_fields_match_source()
    {
        EnemiesBatchSixExportDefinition lightDrone = Assert.Single(
            EnemiesBatchSixCatalog.Exports,
            e => e.ExportName == "DA_Persistence_Enemy_LightDrone_02");
        Assert.Equal("Online.Enemy.LightDrone.Iteration", lightDrone.IdentifierTagName);
        Assert.Equal(672378114, lightDrone.AssetId);

        EnemiesBatchSixExportDefinition meerkatType = Assert.Single(
            EnemiesBatchSixCatalog.Exports,
            e => e.ExportName == "DA_EnemyType_Meerkat");
        Assert.Equal(836476952, meerkatType.EnemyTypeId);
        Assert.Equal("Enemy.Meerkat.Meerkat", meerkatType.EnemyTag);
        Assert.False(meerkatType.CanFly);
        Assert.Equal(2, meerkatType.DevelopmentAvailability);

        EnemiesBatchSixExportDefinition peppermintType = Assert.Single(
            EnemiesBatchSixCatalog.Exports,
            e => e.ExportName == "DA_EnemyType_Peppermint");
        Assert.Equal(-1166795672, peppermintType.EnemyTypeId);
        Assert.Equal("Enemy.Peppermint.Laser", peppermintType.EnemyTag);
        Assert.False(peppermintType.CanFly);
        Assert.Equal(2, peppermintType.DevelopmentAvailability);

        EnemiesBatchSixExportDefinition meerkatBal = Assert.Single(
            EnemiesBatchSixCatalog.Exports,
            e => e.ExportName == "DA_Balancing_C_Meerkat");
        Assert.Equal("C_Meerkat", meerkatBal.EntryName);
        Assert.Equal(2D, meerkatBal.PullResistance);

        EnemiesBatchSixExportDefinition miniCrabBal = Assert.Single(
            EnemiesBatchSixCatalog.Exports,
            e => e.ExportName == "DA_Balancing_C_MiniCrab_01");
        Assert.Equal("C_MiniCrab_01", miniCrabBal.EntryName);
        Assert.Null(miniCrabBal.PullResistance);
    }
}
