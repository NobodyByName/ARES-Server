using Ares.Structs.Game.Enemies;

namespace Ares.Structs.Tests.Game;

public sealed class EnemiesBatchTwoCatalogTests
{
    [Fact]
    public void CatalogCountsAndNullUndecodedExportsMatchExtractedBatch()
    {
        Assert.Equal(25, EnemiesBatchTwoCatalog.PackageCount);
        Assert.Equal(98, EnemiesBatchTwoCatalog.ExportCount);
        Assert.Equal(87, EnemiesBatchTwoCatalog.CompleteExportCount);

        Assert.Equal(11, EnemiesBatchTwoCatalog.UndecodedExports.Length);
        Assert.All(EnemiesBatchTwoCatalog.UndecodedExports, static item =>
        {
            Assert.Null(item.Properties);
            Assert.StartsWith("error:", item.SchemaStatus, StringComparison.Ordinal);
        });
        Assert.Equal(6, EnemiesBatchTwoCatalog.UndecodedExports.Count(static item => item.SchemaStatus.Contains("BTUtilityCalculationData", StringComparison.Ordinal)));
        Assert.Equal(3, EnemiesBatchTwoCatalog.UndecodedExports.Count(static item => item.SchemaStatus.Contains("AITemplateDataAsset", StringComparison.Ordinal)));
        Assert.Equal(2, EnemiesBatchTwoCatalog.UndecodedExports.Count(static item => item.SchemaStatus.Contains("UIMetaDataAsset", StringComparison.Ordinal)));

        int accountedComplete =
            EnemiesBatchTwoCatalog.PersistenceDefinitions.Length +
            EnemiesBatchTwoCatalog.BalancingDefinitions.Length +
            EnemiesBatchTwoCatalog.PartScavengeDefinitions.Length +
            1 +
            EnemiesBatchTwoCatalog.EffectDefinitions.Length +
            EnemiesBatchTwoCatalog.UiEnemyMetaDataItems.Length +
            EnemiesBatchTwoCatalog.CapabilityUtilities.Length +
            EnemiesBatchTwoCatalog.UtilitySubExports.Length;
        Assert.Equal(EnemiesBatchTwoCatalog.CompleteExportCount, accountedComplete);
        Assert.Equal(EnemiesBatchTwoCatalog.ExportCount, accountedComplete + EnemiesBatchTwoCatalog.UndecodedExports.Length);
    }

    [Fact]
    public void VerbatimEnemyFieldsPreserveExtractedValues()
    {
        Assert.Equal(3, EnemiesBatchTwoCatalog.PersistenceDefinitions.Length);
        EnemiesBatchTwoPersistenceDefinition courierPersistence = Assert.Single(
            EnemiesBatchTwoCatalog.PersistenceDefinitions,
            static item => item.AssetName == "DA_Persistence_Enemy_Courier");
        Assert.Equal("Online.Enemy.Courier", courierPersistence.IdentifierTag);
        Assert.Equal(-1056665933, courierPersistence.AssetId);

        EnemiesBatchTwoPersistenceDefinition flamethrowerPersistence = Assert.Single(
            EnemiesBatchTwoCatalog.PersistenceDefinitions,
            static item => item.AssetName == "DA_EliteDrone_Flamethrower_Persistence");
        Assert.Equal("Online.Enemy.EliteDrone.FlameThrower", flamethrowerPersistence.IdentifierTag);
        Assert.Equal(-1524715377, flamethrowerPersistence.AssetId);

        EnemiesBatchTwoPersistenceDefinition hornetPersistence = Assert.Single(
            EnemiesBatchTwoCatalog.PersistenceDefinitions,
            static item => item.AssetName == "DA_Persistence_Enemy_LightDroneElite");
        Assert.Equal("Online.Enemy.LightDroneElite", hornetPersistence.IdentifierTag);
        Assert.Equal(664422097, hornetPersistence.AssetId);

        Assert.Equal(3, EnemiesBatchTwoCatalog.BalancingDefinitions.Length);
        EnemiesBatchTwoBalancingDefinition chonk = Assert.Single(
            EnemiesBatchTwoCatalog.BalancingDefinitions,
            static item => item.AssetName == "DA_Balancing_C_ChonkPlatform_Mortar_Training");
        Assert.Null(chonk.PullResistance);
        Assert.Equal(14, chonk.AttributeData.Length);
        Assert.Equal(2, chonk.DamageData.Length);

        EnemiesBatchTwoBalancingDefinition lightDrone = Assert.Single(
            EnemiesBatchTwoCatalog.BalancingDefinitions,
            static item => item.AssetName == "DA_Balancing_C_LightDrone_Elite");
        Assert.Equal(2, lightDrone.PullResistance);
        Assert.Equal(8, lightDrone.AttributeData.Length);

        Assert.Equal(3, EnemiesBatchTwoCatalog.PartScavengeDefinitions.Length);
        Assert.All(EnemiesBatchTwoCatalog.PartScavengeDefinitions, static item =>
        {
            Assert.Single(item.Definitions);
            Assert.All(item.Definitions[0].Quests, static q => Assert.Null(q));
        });

        Assert.Equal(0.95, EnemiesBatchTwoCatalog.DefaultDismembermentRule.ProbabilityOfBreakingOff);
        Assert.Single(EnemiesBatchTwoCatalog.DismembermentRules);

        Assert.Equal(2, EnemiesBatchTwoCatalog.UiEnemyMetaDataItems.Length);
        Assert.All(EnemiesBatchTwoCatalog.UiEnemyMetaDataItems, static item =>
        {
            Assert.Null(item.PersistenceDataAsset);
            Assert.Null(item.EnemyIcon);
        });
    }
}
