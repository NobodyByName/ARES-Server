using Ares.Structs.Game.Enemies;

namespace Ares.Structs.Tests.Game;

public sealed class EnemiesBatchSevenCatalogTests
{
    [Fact]
    public void CatalogCountsAndNullUndecodedExportsMatchExtractedBatch()
    {
        Assert.Equal(25, EnemiesBatchSevenCatalog.PackageCount);
        Assert.Equal(178, EnemiesBatchSevenCatalog.ExportCount);
        Assert.Equal(167, EnemiesBatchSevenCatalog.CompleteExportCount);

        Assert.Equal(11, EnemiesBatchSevenCatalog.UndecodedExports.Length);
        Assert.All(EnemiesBatchSevenCatalog.UndecodedExports, static item =>
        {
            Assert.Null(item.Properties);
            Assert.StartsWith("error:", item.SchemaStatus, StringComparison.Ordinal);
        });
        Assert.Equal(3, EnemiesBatchSevenCatalog.UndecodedExports.Count(static item => item.SchemaStatus.Contains("BTUtilityCalculationData", StringComparison.Ordinal)));
        Assert.Equal(3, EnemiesBatchSevenCatalog.UndecodedExports.Count(static item => item.SchemaStatus.Contains("EmbarkAISenseConfig_Sight", StringComparison.Ordinal)));
        Assert.Equal(1, EnemiesBatchSevenCatalog.UndecodedExports.Count(static item => item.SchemaStatus.Contains("AITemplateDataAsset", StringComparison.Ordinal)));

        int accountedComplete =
            EnemiesBatchSevenCatalog.PersistenceDefinitions.Length +
            EnemiesBatchSevenCatalog.EnemyTypeDefinitions.Length +
            EnemiesBatchSevenCatalog.BalancingDefinitions.Length +
            EnemiesBatchSevenCatalog.CapabilityUtilities.Length +
            EnemiesBatchSevenCatalog.DecodedExports.Length;
        Assert.Equal(EnemiesBatchSevenCatalog.CompleteExportCount, accountedComplete);
        Assert.Equal(EnemiesBatchSevenCatalog.ExportCount, accountedComplete + EnemiesBatchSevenCatalog.UndecodedExports.Length);
    }

    [Fact]
    public void VerbatimEnemyFieldsPreserveExtractedValues()
    {
        Assert.Equal(2, EnemiesBatchSevenCatalog.PersistenceDefinitions.Length);
        EnemiesBatchSevenPersistenceDefinition lemon = Assert.Single(
            EnemiesBatchSevenCatalog.PersistenceDefinitions,
            static item => item.AssetName == "DA_Persistence_Enemy_Lemon_01_A_Training");
        Assert.Equal("Online.Enemy.Lemon_01_A_Training", lemon.IdentifierTag);
        Assert.Equal(565210176, lemon.AssetId);

        EnemiesBatchSevenPersistenceDefinition spearmint = Assert.Single(
            EnemiesBatchSevenCatalog.PersistenceDefinitions,
            static item => item.AssetName == "DA_Persistence_Enemy_Spearmint");
        Assert.Equal("Online.Enemy.Spearmint", spearmint.IdentifierTag);
        Assert.Equal(1225943433, spearmint.AssetId);

        EnemiesBatchSevenEnemyTypeDefinition spearmintType = Assert.Single(EnemiesBatchSevenCatalog.EnemyTypeDefinitions);
        Assert.Equal("DA_EnemyType_Spearmint", spearmintType.AssetName);
        Assert.Equal(1225943433, spearmintType.EnemyTypeId);
        Assert.Equal("Enemy.Spearmint.Summoner", spearmintType.EnemyTag);
        Assert.False(spearmintType.CanFly);
        Assert.Equal(2, spearmintType.DevelopmentAvailability);
        Assert.Null(spearmintType.PersistenceDataAsset);

        Assert.Equal(8, EnemiesBatchSevenCatalog.BalancingDefinitions.Length);
        EnemiesBatchSevenBalancingDefinition spearmintBal = Assert.Single(
            EnemiesBatchSevenCatalog.BalancingDefinitions,
            static item => item.AssetName == "DA_Balancing_C_Spearmint");
        Assert.Equal(3, spearmintBal.PullResistance);
        Assert.Equal(14, spearmintBal.AttributeData.Length);
        Assert.Single(spearmintBal.DamageData);
        Assert.Equal(5, spearmintBal.ForceDataCount);

        EnemiesBatchSevenCapabilityUtilityDefinition cap = Assert.Single(EnemiesBatchSevenCatalog.CapabilityUtilities);
        Assert.Equal(4, cap.Utilities.Length);
    }
}
