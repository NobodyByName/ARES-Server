using Ares.Structs.Game.Enemies;

namespace Ares.Structs.Tests.Game;

public sealed class EnemiesBatchFiveCatalogTests
{
    [Fact]
    public void CatalogCountsAndNullUndecodedExportsMatchExtractedBatch()
    {
        Assert.Equal(25, EnemiesBatchFiveCatalog.PackageCount);
        Assert.Equal(81, EnemiesBatchFiveCatalog.ExportCount);
        Assert.Equal(50, EnemiesBatchFiveCatalog.CompleteExportCount);

        Assert.Equal(31, EnemiesBatchFiveCatalog.UndecodedExports.Length);
        Assert.All(EnemiesBatchFiveCatalog.UndecodedExports, static item =>
        {
            Assert.Null(item.Properties);
            Assert.StartsWith("error:", item.SchemaStatus, StringComparison.Ordinal);
        });
        Assert.Equal(8, EnemiesBatchFiveCatalog.UndecodedExports.Count(static item => item.SchemaStatus.Contains("EmbarkAISenseConfig_Sight", StringComparison.Ordinal)));
        Assert.Equal(3, EnemiesBatchFiveCatalog.UndecodedExports.Count(static item => item.SchemaStatus.Contains("AITemplateDataAsset", StringComparison.Ordinal)));
        Assert.Equal(3, EnemiesBatchFiveCatalog.UndecodedExports.Count(static item => item.SchemaStatus.Contains("BTUtilityCalculationData", StringComparison.Ordinal)));
        Assert.Equal(2, EnemiesBatchFiveCatalog.UndecodedExports.Count(static item => item.SchemaStatus.Contains("UIMetaDataAsset", StringComparison.Ordinal)));

        int accountedComplete =
            EnemiesBatchFiveCatalog.PersistenceDefinitions.Length +
            EnemiesBatchFiveCatalog.EnemyTypeDefinitions.Length +
            EnemiesBatchFiveCatalog.BalancingDefinitions.Length +
            EnemiesBatchFiveCatalog.PartScavengeDefinitions.Length +
            1 +
            EnemiesBatchFiveCatalog.UiEnemyMetaDataItems.Length +
            EnemiesBatchFiveCatalog.CapabilityUtilities.Length +
            EnemiesBatchFiveCatalog.UtilitySubExports.Length;
        Assert.Equal(EnemiesBatchFiveCatalog.CompleteExportCount, accountedComplete);
        Assert.Equal(EnemiesBatchFiveCatalog.ExportCount, accountedComplete + EnemiesBatchFiveCatalog.UndecodedExports.Length);
    }

    [Fact]
    public void VerbatimEnemyFieldsPreserveExtractedValues()
    {
        Assert.Equal(2, EnemiesBatchFiveCatalog.PersistenceDefinitions.Length);
        EnemiesBatchFivePersistenceDefinition heavy = Assert.Single(
            EnemiesBatchFiveCatalog.PersistenceDefinitions,
            static item => item.AssetName == "DA_Persistence_Enemy_HeavyDroneMissile");
        Assert.Equal("Online.Enemy.HeavyDroneMissile", heavy.IdentifierTag);
        Assert.Equal(903845622, heavy.AssetId);

        EnemiesBatchFivePersistenceDefinition kebab = Assert.Single(
            EnemiesBatchFiveCatalog.PersistenceDefinitions,
            static item => item.AssetName == "DA_Persistence_Enemy_Kebab_Gatling");
        Assert.Equal("Online.Enemy.Kebab.Gatling", kebab.IdentifierTag);
        Assert.Equal(1895600671, kebab.AssetId);

        EnemiesBatchFiveEnemyTypeDefinition kebabType = Assert.Single(EnemiesBatchFiveCatalog.EnemyTypeDefinitions);
        Assert.Equal("DA_EnemyType_Kebab_Gatling", kebabType.AssetName);
        Assert.Equal(1895600671, kebabType.EnemyTypeId);
        Assert.Equal("Enemy.Kebab.Gatling", kebabType.EnemyTag);
        Assert.False(kebabType.CanFly);
        Assert.Equal(2, kebabType.DevelopmentAvailability);
        Assert.Null(kebabType.PersistenceDataAsset);

        Assert.Equal(7, EnemiesBatchFiveCatalog.BalancingDefinitions.Length);
        EnemiesBatchFiveBalancingDefinition hunter = Assert.Single(
            EnemiesBatchFiveCatalog.BalancingDefinitions,
            static item => item.AssetName == "DA_Balancing_C_Hunter");
        Assert.Null(hunter.PullResistance);
        Assert.Equal(2, hunter.AttributeData.Length);
        Assert.Empty(hunter.DamageData);

        Assert.Equal(1, EnemiesBatchFiveCatalog.DefaultDismembermentRule.ProbabilityOfBreakingOff);
        Assert.Single(EnemiesBatchFiveCatalog.DismembermentRules);
    }
}
