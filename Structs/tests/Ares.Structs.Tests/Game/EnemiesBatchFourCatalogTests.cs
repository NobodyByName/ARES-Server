using Ares.Structs.Game.Enemies;

namespace Ares.Structs.Tests.Game;

public sealed class EnemiesBatchFourCatalogTests
{
    [Fact]
    public void Catalog_contains_all_twenty_five_packages_and_seventy_one_exports()
    {
        Assert.Equal(25, EnemiesBatchFourCatalog.PackageCount);
        Assert.Equal(25, EnemiesBatchFourCatalog.Exports.Select(e => e.PackagePath).Distinct().Count());
        Assert.Equal(71, EnemiesBatchFourCatalog.Exports.Length);
        Assert.Equal(58, EnemiesBatchFourCatalog.Exports.Count(e => e.PropertiesJson is not null && e.PropertyError is null));
        Assert.Equal(13, EnemiesBatchFourCatalog.Exports.Count(e => e.PropertiesJson is null && e.PropertyError is not null));
        foreach (EnemiesBatchFourExportDefinition export in EnemiesBatchFourCatalog.Exports)
        {
            Assert.StartsWith("/Game/Pioneer/Enemies/", export.PackagePath);
        }
    }

    [Fact]
    public void Decoded_persistence_enemy_type_and_balancing_fields_match_source()
    {
        EnemiesBatchFourExportDefinition triscraper = Assert.Single(
            EnemiesBatchFourCatalog.Exports,
            e => e.ExportName == "DA_Persistence_Enemy_Triscraper");
        Assert.Equal("Online.Enemy.Triscraper", triscraper.IdentifierTagName);
        Assert.Equal(787628412, triscraper.AssetId);

        EnemiesBatchFourExportDefinition flamethrowerType = Assert.Single(
            EnemiesBatchFourCatalog.Exports,
            e => e.ExportName == "DA_EnemyType_RollBot_Flamethrower");
        Assert.Equal(299263764, flamethrowerType.EnemyTypeId);
        Assert.Equal("Enemy.MediumRollbot.Flamethrower", flamethrowerType.EnemyTag);
        Assert.False(flamethrowerType.CanFly);
        Assert.Equal(2, flamethrowerType.DevelopmentAvailability);

        EnemiesBatchFourExportDefinition gatlingerBal = Assert.Single(
            EnemiesBatchFourCatalog.Exports,
            e => e.ExportName == "DA_Balancing_C_Gatlinger");
        Assert.Equal("C_Gatlinger", gatlingerBal.EntryName);
        Assert.Equal(3D, gatlingerBal.PullResistance);

        EnemiesBatchFourExportDefinition grapplerBal = Assert.Single(
            EnemiesBatchFourCatalog.Exports,
            e => e.ExportName == "DA_Balancing_C_Grappler");
        Assert.Equal("C_Grappler", grapplerBal.EntryName);
        Assert.Null(grapplerBal.PullResistance);
    }
}
