using Ares.Structs.Game.Enemies;

namespace Ares.Structs.Tests.Game;

public sealed class EnemiesBatchOneCatalogTests
{
    [Fact]
    public void Catalog_contains_all_twenty_five_packages_and_sixty_six_exports()
    {
        Assert.Equal(25, EnemiesBatchOneCatalog.PackageCount);
        Assert.Equal(25, EnemiesBatchOneCatalog.Exports.Select(e => e.PackagePath).Distinct().Count());
        Assert.Equal(66, EnemiesBatchOneCatalog.Exports.Length);
        Assert.Equal(35, EnemiesBatchOneCatalog.Exports.Count(e => e.PropertiesJson is not null && e.PropertyError is null));
        Assert.Equal(31, EnemiesBatchOneCatalog.Exports.Count(e => e.PropertiesJson is null && e.PropertyError is not null));
        foreach (EnemiesBatchOneExportDefinition export in EnemiesBatchOneCatalog.Exports)
        {
            Assert.StartsWith("/Game/Pioneer/Enemies/", export.PackagePath);
        }
    }

    [Fact]
    public void Decoded_persistence_enemy_type_and_balancing_fields_match_source()
    {
        EnemiesBatchOneExportDefinition bullCrab = Assert.Single(
            EnemiesBatchOneCatalog.Exports,
            e => e.ExportName == "DA_Persistence_Enemy_BullCrab");
        Assert.Equal("Online.Enemy.BullCrab", bullCrab.IdentifierTagName);
        Assert.Equal(-541195755, bullCrab.AssetId);

        EnemiesBatchOneExportDefinition chonk = Assert.Single(
            EnemiesBatchOneCatalog.Exports,
            e => e.ExportName == "DA_Chonk_Persistence");
        Assert.Equal("Online.Enemy.Chonk", chonk.IdentifierTagName);
        Assert.Equal(-1616729167, chonk.AssetId);

        EnemiesBatchOneExportDefinition mortarType = Assert.Single(
            EnemiesBatchOneCatalog.Exports,
            e => e.ExportName == "DA_EnemyType_ChonkPlatform_Mortar");
        Assert.Equal(-1311527696, mortarType.EnemyTypeId);
        Assert.Equal("Enemy.Monk.Mortar", mortarType.EnemyTag);
        Assert.False(mortarType.CanFly);
        Assert.Equal(2, mortarType.DevelopmentAvailability);

        EnemiesBatchOneExportDefinition bullBal = Assert.Single(
            EnemiesBatchOneCatalog.Exports,
            e => e.ExportName == "DA_Balancing_C_BullCrab_01");
        Assert.Equal("C_BullCrab_01", bullBal.EntryName);
        Assert.Equal(3D, bullBal.PullResistance);

        EnemiesBatchOneExportDefinition bullTrain = Assert.Single(
            EnemiesBatchOneCatalog.Exports,
            e => e.ExportName == "DA_Balancing_C_BullCrab_01_Training");
        Assert.Equal("C_BullCrab_01_Training", bullTrain.EntryName);
        Assert.Null(bullTrain.PullResistance);
    }
}
