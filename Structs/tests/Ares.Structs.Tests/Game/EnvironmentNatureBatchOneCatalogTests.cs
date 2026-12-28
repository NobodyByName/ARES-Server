using System.Collections.Immutable;
using Ares.Structs.Game.World;

namespace Ares.Structs.Tests.Game;

public sealed class EnvironmentNatureBatchOneCatalogTests
{
    [Fact]
    public void CatalogHasExpectedPackageAndExportCounts()
    {
        ImmutableArray<EnvironmentNatureBatchOneExportDefinition> exports = EnvironmentNatureBatchOneCatalog.Exports;

        Assert.Equal(8, EnvironmentNatureBatchOneCatalog.PackageCount);
        Assert.Equal(8, exports.Length);
        Assert.Equal(8, exports.Select(static e => e.PackagePath).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(5, exports.Count(static e => e.ClassPath == "/Script/Angelscript.LootContainerDataAsset"));
        Assert.Equal(3, exports.Count(static e => e.ClassPath == "/Script/Angelscript.ObjectScatterDataAsset"));
        Assert.Equal(8, exports.Count(static e => e.PropertyError is null && e.PropertiesJson is not null));
    }

    [Fact]
    public void LootContainerTagsAndScatterNullsMatchExtraction()
    {
        ImmutableArray<EnvironmentNatureBatchOneExportDefinition> exports = EnvironmentNatureBatchOneCatalog.Exports;

        EnvironmentNatureBatchOneExportDefinition mullein = Assert.Single(exports, static e => e.ExportName == "DA_LootContainer_TorchGinger");
        Assert.Equal("Socket.LootContainer.Nature.GreatMullein", mullein.LootContainerTag);
        Assert.Equal(5, mullein.MaxContainersPerGroup);
        Assert.True(mullein.IgnoreMaterialOverrides);
        Assert.Equal(2, mullein.DevelopmentAvailability);

        EnvironmentNatureBatchOneExportDefinition candleBerries = Assert.Single(exports, static e => e.ExportName == "DA_LootContainer_CandleBerries");
        Assert.Equal("Socket.LootContainer.Nature.Candleberries", candleBerries.LootContainerTag);
        Assert.Null(candleBerries.MaxContainersPerGroup);
        Assert.Null(candleBerries.IgnoreMaterialOverrides);

        EnvironmentNatureBatchOneExportDefinition grassScatter = Assert.Single(exports, static e => e.ExportName == "DA_TBG_GrassCluster_01");
        Assert.Null(grassScatter.LootContainerTag);
        Assert.Null(grassScatter.PrimaryContainerClassRef);
        Assert.Equal("{}", grassScatter.PropertiesJson);
    }
}
