using Ares.Structs.Game.Enemies;

namespace Ares.Structs.Tests.Game;

public sealed class EnemiesBatchTwelveCatalogTests
{
    [Fact]
    public void CatalogMatchesExtractedPackageAndExportCounts()
    {
        Assert.Equal(25, EnemiesBatchTwelveCatalog.PackageCount);
        Assert.Equal(63, EnemiesBatchTwelveCatalog.Exports.Length);

        int distinctPackages = EnemiesBatchTwelveCatalog.Exports
            .Select(static e => e.PackagePath)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .Count();
        Assert.Equal(25, distinctPackages);

        int decoded = EnemiesBatchTwelveCatalog.Exports.Count(static e => e.PropertiesJson is not null);
        int undecoded = EnemiesBatchTwelveCatalog.Exports.Count(static e => e.PropertiesJson is null && e.PropertyError is not null);
        Assert.Equal(42, decoded);
        Assert.Equal(21, undecoded);
    }

    [Fact]
    public void KeyPersistenceEnemyTypeAndBalancingRecordsMatchExtractedValues()
    {
        EnemiesBatchTwelveExportDefinition tarragonPersist = Assert.Single(EnemiesBatchTwelveCatalog.Exports, static e => e.ExportName == "DA_Persistence_Enemy_Tarragon_01");
        Assert.Equal("Online.Enemy.Tarragon_01", tarragonPersist.IdentifierTagName);
        Assert.Equal(-12981809, tarragonPersist.AssetId);

        EnemiesBatchTwelveExportDefinition tarragonType = Assert.Single(EnemiesBatchTwelveCatalog.Exports, static e => e.ExportName == "DA_EnemyType_Tarragon_01");
        Assert.Equal(-12981809, tarragonType.EnemyTypeId);
        Assert.Equal("Enemy.Tarragon.Tarragon", tarragonType.EnemyTag);
        Assert.False(tarragonType.CanFly);
        Assert.Equal(2, tarragonType.DevelopmentAvailability);

        EnemiesBatchTwelveExportDefinition tarragonBal = Assert.Single(EnemiesBatchTwelveCatalog.Exports, static e => e.ExportName == "DA_Balancing_C_Tarragon_01");
        Assert.Equal("C_Tarragon_01", tarragonBal.EntryName);
        Assert.Equal(3D, tarragonBal.PullResistance);

        EnemiesBatchTwelveExportDefinition tarragonTrainBal = Assert.Single(EnemiesBatchTwelveCatalog.Exports, static e => e.ExportName == "DA_Balancing_C_Tarragon_01_Training");
        Assert.Equal("C_Tarragon_01_Training", tarragonTrainBal.EntryName);
        Assert.Null(tarragonTrainBal.PullResistance);

        EnemiesBatchTwelveExportDefinition tickPersist = Assert.Single(EnemiesBatchTwelveCatalog.Exports, static e => e.ExportName == "DA_Persistence_Enemy_TickBot");
        Assert.Equal("Online.Enemy.TickBot.Poison", tickPersist.IdentifierTagName);
        Assert.Equal(-352140120, tickPersist.AssetId);

        EnemiesBatchTwelveExportDefinition nuTickPersist = Assert.Single(EnemiesBatchTwelveCatalog.Exports, static e => e.ExportName == "DA_Persistence_Enemy_NuTickBot");
        Assert.Equal("Online.Enemy.TickBot.Nu", nuTickPersist.IdentifierTagName);
        Assert.Equal(-38805131, nuTickPersist.AssetId);

        EnemiesBatchTwelveExportDefinition tickType = Assert.Single(EnemiesBatchTwelveCatalog.Exports, static e => e.ExportName == "DA_EnemyType_Tick");
        Assert.Equal(-352140120, tickType.EnemyTypeId);
        Assert.Equal("Enemy.Tick.Crabber", tickType.EnemyTag);
        Assert.False(tickType.CanFly);
        Assert.Equal(2, tickType.DevelopmentAvailability);

        EnemiesBatchTwelveExportDefinition tickBal = Assert.Single(EnemiesBatchTwelveCatalog.Exports, static e => e.ExportName == "DA_Balancing_C_TickBot");
        Assert.Equal("C_TickBot", tickBal.EntryName);
        Assert.Equal(1D, tickBal.PullResistance);
    }
}
