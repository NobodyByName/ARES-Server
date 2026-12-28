using Ares.Structs.Game.World;

namespace Ares.Structs.Tests.Game;

public sealed class EnvironmentSouthBatchOneCatalogTests
{
    [Fact]
    public void CatalogCountsAndUniquenessMatchExtractedBatch()
    {
        Assert.Equal(2, EnvironmentSouthBatchOneCatalog.AllLootContainers.Length);
        Assert.Equal(23, EnvironmentSouthBatchOneCatalog.AllScatters.Length);

        HashSet<string> allPackages = EnvironmentSouthBatchOneCatalog.AllLootContainers
            .Select(static x => x.DataAssetPackage)
            .Concat(EnvironmentSouthBatchOneCatalog.AllScatters.Select(static x => x.DataAssetPackage))
            .ToHashSet();
        Assert.Equal(25, allPackages.Count);
    }

    [Fact]
    public void LootContainersPreserveExactCookedValuesAndExplicitNulls()
    {
        EnvironmentSouthBatch1LootContainerDefinition moss = EnvironmentSouthBatchOneCatalog.LootContainerMossRock;
        Assert.Equal("Socket.LootContainer.Nature.Moss", moss.LootContainerTag);
        Assert.True(moss.IgnoreMaterialOverrides);
        Assert.Equal(3, moss.MaxContainersPerGroup);
        Assert.Equal(2, moss.DevelopmentAvailability);
        Assert.Null(moss.ContainerClassesPath);

        EnvironmentSouthBatch1LootContainerDefinition agave = EnvironmentSouthBatchOneCatalog.LootContainerAgave;
        Assert.Equal("Socket.LootContainer.Nature.Agave", agave.LootContainerTag);
        Assert.Null(agave.IgnoreMaterialOverrides);
        Assert.Null(agave.MaxContainersPerGroup);
        Assert.Equal(2, agave.DevelopmentAvailability);
        Assert.Null(agave.ContainerClassesPath);
    }

    [Fact]
    public void ScattersPreserveExactVerbatimNamesIncludingShubSpelling()
    {
        Assert.Contains(
            EnvironmentSouthBatchOneCatalog.AllScatters,
            static x => x.Name == "DA_South_Base_Shub_Large_01");
        Assert.Contains(
            EnvironmentSouthBatchOneCatalog.AllScatters,
            static x => x.Name == "DA_Base_GrassScatter_01");
        Assert.Contains(
            EnvironmentSouthBatchOneCatalog.AllScatters,
            static x => x.Name == "DA_South_Forest_Shrubs_Scatter_M_01");
    }
}
