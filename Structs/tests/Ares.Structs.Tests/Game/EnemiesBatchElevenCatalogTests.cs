using Ares.Structs.Game.Enemies;

namespace Ares.Structs.Tests.Game;

public sealed class EnemiesBatchElevenCatalogTests
{
    [Fact]
    public void CatalogCountsAndNullUndecodedExportsMatchExtractedBatch()
    {
        Assert.Equal(25, EnemiesBatchElevenCatalog.PackageCount);
        Assert.Equal(72, EnemiesBatchElevenCatalog.ExportCount);
        Assert.Equal(59, EnemiesBatchElevenCatalog.DecodedExportCount);

        Assert.Equal(13, EnemiesBatchElevenCatalog.UndecodedExports.Length);
        Assert.All(EnemiesBatchElevenCatalog.UndecodedExports, static item =>
        {
            Assert.Null(item.Properties);
            Assert.False(string.IsNullOrWhiteSpace(item.PropertyError));
        });
        Assert.Equal(3, EnemiesBatchElevenCatalog.UndecodedExports.Count(static item => item.PropertyError.Contains("EmbarkAISenseConfig_Sight", StringComparison.Ordinal)));
        Assert.Equal(3, EnemiesBatchElevenCatalog.UndecodedExports.Count(static item => item.PropertyError.Contains("BTUtilityCalculationData", StringComparison.Ordinal)));
        Assert.Equal(2, EnemiesBatchElevenCatalog.UndecodedExports.Count(static item => item.PropertyError.Contains("UIMetaDataAsset", StringComparison.Ordinal)));

        int accountedDecoded =
            EnemiesBatchElevenCatalog.PersistenceDefinitions.Length +
            EnemiesBatchElevenCatalog.EnemyTypeDefinitions.Length +
            EnemiesBatchElevenCatalog.BalancingDefinitions.Length +
            EnemiesBatchElevenCatalog.DecodedExports.Length;
        Assert.Equal(EnemiesBatchElevenCatalog.DecodedExportCount, accountedDecoded);
        Assert.Equal(EnemiesBatchElevenCatalog.ExportCount, accountedDecoded + EnemiesBatchElevenCatalog.UndecodedExports.Length);
    }

    [Fact]
    public void VerbatimEnemyFieldsPreserveExtractedValues()
    {
        Assert.Equal(4, EnemiesBatchElevenCatalog.PersistenceDefinitions.Length);
        EnemiesBatchElevenPersistenceDefinition salt = Assert.Single(
            EnemiesBatchElevenCatalog.PersistenceDefinitions,
            static item => item.AssetName == "DA_Persistence_Enemy_Salt");
        Assert.Equal("Online.Enemy.Salt", salt.IdentifierTag);
        Assert.Equal(2041946890, salt.AssetId);

        EnemiesBatchElevenPersistenceDefinition sniper = Assert.Single(
            EnemiesBatchElevenCatalog.PersistenceDefinitions,
            static item => item.AssetName == "DA_Sniper_Persistence");
        Assert.Equal("Online.Enemy.Sniper", sniper.IdentifierTag);
        Assert.Equal(-1122989322, sniper.AssetId);

        EnemiesBatchElevenPersistenceDefinition snitch = Assert.Single(
            EnemiesBatchElevenCatalog.PersistenceDefinitions,
            static item => item.AssetName == "DA_Persistence_Enemy_SnitchBot");
        Assert.Equal("Online.Enemy.ScoutDrone", snitch.IdentifierTag);
        Assert.Equal(1786451563, snitch.AssetId);

        EnemiesBatchElevenPersistenceDefinition payload = Assert.Single(
            EnemiesBatchElevenCatalog.PersistenceDefinitions,
            static item => item.AssetName == "DA_Persistence_Enemy_Snitch_DataPayload");
        Assert.Equal("Online.Enemy.ScoutDroneDataPayload", payload.IdentifierTag);
        Assert.Equal(973403528, payload.AssetId);

        EnemiesBatchElevenEnemyTypeDefinition sniperType = Assert.Single(EnemiesBatchElevenCatalog.EnemyTypeDefinitions);
        Assert.Equal("DA_EnemyType_Sniper", sniperType.AssetName);
        Assert.Equal(-1122989322, sniperType.EnemyTypeId);
        Assert.Equal("Enemy.Sniper.RailGun", sniperType.EnemyTag);
        Assert.False(sniperType.CanFly);
        Assert.Equal(2, sniperType.DevelopmentAvailability);

        Assert.Equal(3, EnemiesBatchElevenCatalog.BalancingDefinitions.Length);
        EnemiesBatchElevenBalancingDefinition sniperBal = Assert.Single(
            EnemiesBatchElevenCatalog.BalancingDefinitions,
            static item => item.AssetName == "DA_Balancing_C_Sniper");
        Assert.Equal(3, sniperBal.PullResistance);
        Assert.Equal(3, sniperBal.AttributeData.Length);
        Assert.Single(sniperBal.DamageData);
        Assert.Equal(2, sniperBal.ForceDataCount);

        EnemiesBatchElevenBalancingDefinition payloadBal = Assert.Single(
            EnemiesBatchElevenCatalog.BalancingDefinitions,
            static item => item.AssetName == "DA_Balancing_C_Snitch_DataPayload");
        Assert.Equal(2, payloadBal.PullResistance);
        Assert.Equal(5, payloadBal.AttributeData.Length);
        Assert.Empty(payloadBal.DamageData);
        Assert.Equal(2, payloadBal.ForceDataCount);

        EnemiesBatchElevenBalancingDefinition infectedBal = Assert.Single(
            EnemiesBatchElevenCatalog.BalancingDefinitions,
            static item => item.AssetName == "DA_Balancing_C_Snitch_Infected");
        Assert.Equal(2, infectedBal.PullResistance);
        Assert.Equal(5, infectedBal.AttributeData.Length);
        Assert.Empty(infectedBal.DamageData);
        Assert.Equal(2, infectedBal.ForceDataCount);

        Assert.Contains(
            EnemiesBatchElevenCatalog.DecodedExports,
            static item => item.ExportName == "Da_PartScavengeSetup_Empty");
    }
}
