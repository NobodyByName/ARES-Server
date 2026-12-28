using System.Collections.Immutable;
using Ares.Structs.Game.World;

namespace Ares.Structs.Tests.Game;

public sealed class EnvironmentPoiBatchOneCatalogTests
{
    [Fact]
    public void CatalogHasExpectedPackageAndExportCounts()
    {
        ImmutableArray<EnvironmentPoiBatchOneExportDefinition> exports = EnvironmentPoiBatchOneCatalog.Exports;

        Assert.Equal(7, EnvironmentPoiBatchOneCatalog.PackageCount);
        Assert.Equal(7, exports.Length);
        Assert.Equal(7, exports.Select(static e => e.PackagePath).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(7, exports.Count(static e => e.ClassPath == "/Script/Angelscript.LootContainerDataAsset"));
        Assert.Equal(7, exports.Count(static e => e.PropertyError is null && e.PropertiesJson is not null));
    }

    [Fact]
    public void PoiContainerTagsAndNullLimitsMatchExtraction()
    {
        ImmutableArray<EnvironmentPoiBatchOneExportDefinition> exports = EnvironmentPoiBatchOneCatalog.Exports;

        EnvironmentPoiBatchOneExportDefinition rover = Assert.Single(exports, static e => e.ExportName == "DA_LootContainer_Rover_01");
        Assert.Equal("Socket.LootContainer.Mechanical.Rover.Lid", rover.LootContainerTag);
        Assert.Equal(2, rover.DevelopmentAvailability);
        Assert.Null(rover.MaxContainersPerGroup);

        EnvironmentPoiBatchOneExportDefinition rocketPart2 = Assert.Single(exports, static e => e.ExportName == "DA_LootContainer_Rocketparts_02_Lid_01");
        Assert.Equal("Socket.LootContainer.Exodus.Rocketparts_02.Lid_01", rocketPart2.LootContainerTag);
        Assert.Equal(1, rocketPart2.MaxContainersPerGroup);

        EnvironmentPoiBatchOneExportDefinition supportStructure = Assert.Single(exports, static e => e.ExportName == "DA_LootContainer_SupportStructure_Small_01");
        Assert.Equal("Socket.LootContainer.Electrical.SupportStructure.Lid", supportStructure.LootContainerTag);
        Assert.Null(supportStructure.MaxContainersPerGroup);
    }
}
