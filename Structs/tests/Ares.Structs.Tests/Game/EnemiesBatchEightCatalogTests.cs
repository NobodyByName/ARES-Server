using Ares.Structs.Game.Enemies;

namespace Ares.Structs.Tests.Game;

public sealed class EnemiesBatchEightCatalogTests
{
    [Fact]
    public void CatalogCountsAndNullUndecodedExportsMatchExtractedBatch()
    {
        Assert.Equal(25, EnemiesBatchEightCatalog.PackageCount);
        Assert.Equal(56, EnemiesBatchEightCatalog.ExportCount);
        Assert.Equal(34, EnemiesBatchEightCatalog.DecodedExportCount);

        Assert.Equal(22, EnemiesBatchEightCatalog.UndecodedExports.Length);
        Assert.All(EnemiesBatchEightCatalog.UndecodedExports, static item =>
        {
            Assert.Null(item.Properties);
            Assert.False(string.IsNullOrWhiteSpace(item.PropertyError));
        });
        Assert.Equal(5, EnemiesBatchEightCatalog.UndecodedExports.Count(static item => item.PropertyError.Contains("EmbarkAISenseConfig_Sight", StringComparison.Ordinal)));
        Assert.Equal(3, EnemiesBatchEightCatalog.UndecodedExports.Count(static item => item.PropertyError.Contains("UIMetaDataAsset", StringComparison.Ordinal)));
        Assert.Equal(2, EnemiesBatchEightCatalog.UndecodedExports.Count(static item => item.PropertyError.Contains("BTUtilityCalculationData", StringComparison.Ordinal)));
        Assert.Equal(2, EnemiesBatchEightCatalog.UndecodedExports.Count(static item => item.PropertyError.Contains("AITemplateDataAsset", StringComparison.Ordinal)));

        int accountedDecoded =
            EnemiesBatchEightCatalog.PersistenceDefinitions.Length +
            EnemiesBatchEightCatalog.EnemyTypeDefinitions.Length +
            EnemiesBatchEightCatalog.BalancingDefinitions.Length +
            EnemiesBatchEightCatalog.DecodedExports.Length;
        Assert.Equal(EnemiesBatchEightCatalog.DecodedExportCount, accountedDecoded);
        Assert.Equal(EnemiesBatchEightCatalog.ExportCount, accountedDecoded + EnemiesBatchEightCatalog.UndecodedExports.Length);
    }

    [Fact]
    public void VerbatimEnemyFieldsPreserveExtractedValues()
    {
        Assert.Equal(3, EnemiesBatchEightCatalog.PersistenceDefinitions.Length);
        EnemiesBatchEightPersistenceDefinition popPersist = Assert.Single(
            EnemiesBatchEightCatalog.PersistenceDefinitions,
            static item => item.AssetName == "DA_RollBot_Pop_Persistence");
        Assert.Equal("Online.Enemy.Rollbot.Pop", popPersist.IdentifierTag);
        Assert.Equal(-504231823, popPersist.AssetId);

        EnemiesBatchEightPersistenceDefinition boomPersist = Assert.Single(
            EnemiesBatchEightCatalog.PersistenceDefinitions,
            static item => item.AssetName == "DA_Persistence_Enemy_Rollbot_Boom");
        Assert.Equal("Online.Enemy.Rollbot_Boom", boomPersist.IdentifierTag);
        Assert.Equal(-1780443771, boomPersist.AssetId);

        EnemiesBatchEightPersistenceDefinition normalPersist = Assert.Single(
            EnemiesBatchEightCatalog.PersistenceDefinitions,
            static item => item.AssetName == "DA_Persistence_Enemy_RollBot_Normal");
        Assert.Equal("Online.Enemy.RollBot.Normal", normalPersist.IdentifierTag);
        Assert.Equal(1143392102, normalPersist.AssetId);

        Assert.Equal(3, EnemiesBatchEightCatalog.EnemyTypeDefinitions.Length);
        EnemiesBatchEightEnemyTypeDefinition popType = Assert.Single(
            EnemiesBatchEightCatalog.EnemyTypeDefinitions,
            static item => item.AssetName == "DA_EnemyType_RollBot_Pop");
        Assert.Equal(-504231823, popType.EnemyTypeId);
        Assert.Equal("Enemy.Pop.Explode", popType.EnemyTag);
        Assert.False(popType.CanFly);
        Assert.Equal(2, popType.DevelopmentAvailability);

        EnemiesBatchEightEnemyTypeDefinition boomType = Assert.Single(
            EnemiesBatchEightCatalog.EnemyTypeDefinitions,
            static item => item.AssetName == "DA_EnemyType_Rollbot_Boom");
        Assert.Equal(-1780443771, boomType.EnemyTypeId);
        Assert.Equal("Enemy.HeavyRollbot.Boom", boomType.EnemyTag);
        Assert.False(boomType.CanFly);
        Assert.Equal(2, boomType.DevelopmentAvailability);

        EnemiesBatchEightEnemyTypeDefinition normalType = Assert.Single(
            EnemiesBatchEightCatalog.EnemyTypeDefinitions,
            static item => item.AssetName == "DA_EnemyType_RollBot");
        Assert.Equal(1143392102, normalType.EnemyTypeId);
        Assert.Equal("Enemy.HeavyRollbot.Surveyor", normalType.EnemyTag);
        Assert.False(normalType.CanFly);
        Assert.Equal(2, normalType.DevelopmentAvailability);

        Assert.Equal(3, EnemiesBatchEightCatalog.BalancingDefinitions.Length);
        EnemiesBatchEightBalancingDefinition popBal = Assert.Single(
            EnemiesBatchEightCatalog.BalancingDefinitions,
            static item => item.AssetName == "DA_Balancing_C_RollBot_Pop");
        Assert.Equal(1, popBal.PullResistance);
        Assert.Equal(5, popBal.AttributeData.Length);
        Assert.Empty(popBal.DamageData);
        Assert.Equal(2, popBal.ForceDataCount);

        EnemiesBatchEightBalancingDefinition boomBal = Assert.Single(
            EnemiesBatchEightCatalog.BalancingDefinitions,
            static item => item.AssetName == "DA_Balancing_C_Rollbot_Boom");
        Assert.Equal(2, boomBal.PullResistance);
        Assert.Equal(7, boomBal.AttributeData.Length);
        Assert.Empty(boomBal.DamageData);
        Assert.Equal(2, boomBal.ForceDataCount);

        EnemiesBatchEightBalancingDefinition normalBal = Assert.Single(
            EnemiesBatchEightCatalog.BalancingDefinitions,
            static item => item.AssetName == "DA_Balancing_C_RollBot_01_Blockout_Normal");
        Assert.Equal(3, normalBal.PullResistance);
        Assert.Equal(7, normalBal.AttributeData.Length);
        Assert.Empty(normalBal.DamageData);
        Assert.Equal(2, normalBal.ForceDataCount);
    }
}
