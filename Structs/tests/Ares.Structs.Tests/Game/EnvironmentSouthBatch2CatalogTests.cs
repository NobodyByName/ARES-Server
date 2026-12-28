using Ares.Structs.Game.World;

namespace Ares.Structs.Tests.Game;

public sealed class EnvironmentSouthBatch2CatalogTests
{
    [Fact]
    public void Catalog_ContainsAllExtractedEnvironmentSouthBatch2PackagesAndExports()
    {
        Assert.Equal(14, EnvironmentSouthBatch2Catalog.TotalPackageCount);
        Assert.Equal(14, EnvironmentSouthBatch2Catalog.TotalExportCount);
        Assert.Equal(EnvironmentSouthBatch2Catalog.TotalExportCount, EnvironmentSouthBatch2Catalog.Exports.Length);
    }

    [Fact]
    public void Exports_PreserveLootContainerFieldsExplicitNullsAndScatterCount()
    {
        int lootContainerCount = 0;
        int scatterCount = 0;

        foreach (EnvironmentSouthBatch2Export export in EnvironmentSouthBatch2Catalog.Exports)
        {
            Assert.Equal("complete", export.SchemaStatus);
            Assert.Null(export.ContainerClassPath);

            if (export.AssetName.StartsWith("DA_LootContainer_", StringComparison.Ordinal))
            {
                lootContainerCount++;
                Assert.NotNull(export.LootContainerTag);
                Assert.Equal(-8, export.ContainerClassRef);
                Assert.Equal(2, export.DevelopmentAvailability);
                Assert.False(export.DecodedPropertyNames.IsEmpty);
            }
            else
            {
                scatterCount++;
                Assert.Null(export.LootContainerTag);
                Assert.Null(export.ContainerClassRef);
                Assert.Null(export.IgnoreMaterialOverrides);
                Assert.Null(export.MaxContainersPerGroup);
                Assert.Null(export.DevelopmentAvailability);
                Assert.True(export.DecodedPropertyNames.IsEmpty);
            }
        }

        Assert.Equal(3, lootContainerCount);
        Assert.Equal(11, scatterCount);

        Assert.Contains(
            EnvironmentSouthBatch2Catalog.Exports,
            e => e.AssetName == "DA_LootContainer_MushroomCluster_01_A"
                && e.LootContainerTag == "Socket.LootContainer.Nature.Mushroom"
                && e.IgnoreMaterialOverrides == true
                && e.MaxContainersPerGroup == 3
                && e.DevelopmentAvailability == 2);
        Assert.Contains(
            EnvironmentSouthBatch2Catalog.Exports,
            e => e.AssetName == "DA_LootContainer_Resin"
                && e.LootContainerTag == "Socket.LootContainer.Nature.Resin"
                && e.IgnoreMaterialOverrides is null
                && e.MaxContainersPerGroup is null);
        Assert.Contains(
            EnvironmentSouthBatch2Catalog.Exports,
            e => e.AssetName == "DA_LootContainer_VolcanicRock_Temp"
                && e.LootContainerTag == "Socket.LootContainer.Nature.VolcanicRock"
                && e.IgnoreMaterialOverrides is null
                && e.MaxContainersPerGroup is null);
    }
}
