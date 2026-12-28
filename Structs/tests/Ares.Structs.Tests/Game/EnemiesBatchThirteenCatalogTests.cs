using Ares.Structs.Game.Enemies;

namespace Ares.Structs.Tests.Game;

public sealed class EnemiesBatchThirteenCatalogTests
{
    [Fact]
    public void CatalogMatchesExtractedPackageAndExportCounts()
    {
        Assert.Equal(17, EnemiesBatchThirteenCatalog.PackageCount);
        Assert.Equal(38, EnemiesBatchThirteenCatalog.Exports.Length);

        int distinctPackages = EnemiesBatchThirteenCatalog.Exports
            .Select(static e => e.PackagePath)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .Count();
        Assert.Equal(17, distinctPackages);

        int decoded = EnemiesBatchThirteenCatalog.Exports.Count(static e => e.PropertiesJson is not null);
        int undecoded = EnemiesBatchThirteenCatalog.Exports.Count(static e => e.PropertiesJson is null && e.PropertyError is not null);
        Assert.Equal(29, decoded);
        Assert.Equal(9, undecoded);
    }

    [Fact]
    public void KeyPersistenceEnemyTypeAndBalancingRecordsMatchExtractedValues()
    {
        EnemiesBatchThirteenExportDefinition rosePersist = Assert.Single(EnemiesBatchThirteenCatalog.Exports, static e => e.ExportName == "DA_Persistence_Enemy_Rose");
        Assert.Equal("Online.Enemy.Rose", rosePersist.IdentifierTagName);
        Assert.Equal(-1690775559, rosePersist.AssetId);

        EnemiesBatchThirteenExportDefinition wasabiDoublePersist = Assert.Single(EnemiesBatchThirteenCatalog.Exports, static e => e.ExportName == "DA_Persistence_Enemy_WasabiDoubleA");
        Assert.Equal("Online.Enemy.WasabiDouble.A", wasabiDoublePersist.IdentifierTagName);
        Assert.Equal(-473762975, wasabiDoublePersist.AssetId);

        EnemiesBatchThirteenExportDefinition wasabiHalfPersist = Assert.Single(EnemiesBatchThirteenCatalog.Exports, static e => e.ExportName == "DA_Persistence_Enemy_WasabiHalf");
        Assert.Equal("Online.Enemy.WasabiHalf", wasabiHalfPersist.IdentifierTagName);
        Assert.Equal(-524183509, wasabiHalfPersist.AssetId);

        EnemiesBatchThirteenExportDefinition turretType = Assert.Single(EnemiesBatchThirteenCatalog.Exports, static e => e.ExportName == "DA_EnemyType_TurretEnemy");
        Assert.Equal(913532953, turretType.EnemyTypeId);
        Assert.Equal("Enemy.Turret.Rifle", turretType.EnemyTag);
        Assert.False(turretType.CanFly);
        Assert.Equal(2, turretType.DevelopmentAvailability);

        EnemiesBatchThirteenExportDefinition turretBal = Assert.Single(EnemiesBatchThirteenCatalog.Exports, static e => e.ExportName == "DA_Balancing_C_TurretEnemy");
        Assert.Equal("C_TurretEnemy", turretBal.EntryName);
        Assert.Equal(3D, turretBal.PullResistance);

        EnemiesBatchThirteenExportDefinition wasabiBal = Assert.Single(EnemiesBatchThirteenCatalog.Exports, static e => e.ExportName == "DA_Balancing_C_Wasabi_01");
        Assert.Equal("C_Wasabi_01", wasabiBal.EntryName);
        Assert.Null(wasabiBal.PullResistance);

        EnemiesBatchThirteenExportDefinition wasabiTrailerBal = Assert.Single(EnemiesBatchThirteenCatalog.Exports, static e => e.ExportName == "DA_Balancing_C_Wasabi_01_Trailer");
        Assert.Equal("C_Wasabi_01_Trailer", wasabiTrailerBal.EntryName);
        Assert.Null(wasabiTrailerBal.PullResistance);

        EnemiesBatchThirteenExportDefinition tarragonScavenge = Assert.Single(EnemiesBatchThirteenCatalog.Exports, static e => e.ExportName == "Da_PartScavengeSetup_Tarragon");
        Assert.NotNull(tarragonScavenge.PropertiesJson);

        EnemiesBatchThirteenExportDefinition emptyScavenge = Assert.Single(EnemiesBatchThirteenCatalog.Exports, static e => e.ExportName == "Da_PartScavengeSetup_Empty");
        Assert.Equal("{}", emptyScavenge.PropertiesJson);
    }
}
