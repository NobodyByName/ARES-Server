using System.Collections.Immutable;
using Ares.Structs.Game.World;

namespace Ares.Structs.Tests.Game;

/// <summary>
/// Focused tests verifying cooked values and explicit <c>null</c> placeholders in <see cref="EnvironmentPropsBatch6Catalog"/>.
/// </summary>
public sealed class EnvironmentPropsBatch6CatalogTests
{
    [Fact]
    public void AllLootContainers_ContainsTwentyFiveEntriesWithNullUnresolvedRefs()
    {
        ImmutableArray<EnvironmentPropsBatch6LootContainerDefinition> entries = EnvironmentPropsBatch6Catalog.AllLootContainers;

        Assert.Equal(25, entries.Length);
        Assert.Equal(25, entries.Select(e => e.Name).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(25, entries.Select(e => e.DataAssetPackage).Distinct(StringComparer.Ordinal).Count());

        foreach (EnvironmentPropsBatch6LootContainerDefinition entry in entries)
        {
            Assert.StartsWith("/Game/Pioneer/Environment/Props/", entry.DataAssetPackage, StringComparison.Ordinal);
            Assert.Null(entry.ContainerClasses);
            Assert.Equal(2, entry.DevelopmentAvailability);
            foreach (EnvironmentPropsBatch6MaterialOverride mat in entry.MaterialOverrideContainerClasses)
            {
                Assert.Null(mat.ContainerClasses);
            }
        }
    }

    [Fact]
    public void AllLootContainers_PreservesVerbatimKitchenBenchTagMapping()
    {
        ImmutableArray<EnvironmentPropsBatch6LootContainerDefinition> entries = EnvironmentPropsBatch6Catalog.AllLootContainers;

        Assert.Equal("Socket.LootContainer.Residential.KitchenBench.LidC", entries.Single(e => e.Name == "DA_LootContainer_Res_BenchKitchen_01_175x125_Lid_01_C").LootContainerTag);
        Assert.Equal("Socket.LootContainer.Residential.KitchenBench.LidD", entries.Single(e => e.Name == "DA_LootContainer_Res_BenchKitchen_01_Lid_01_175x125_C").LootContainerTag);
        Assert.Equal("Socket.LootContainer.Residential.KitchenBench.LidE", entries.Single(e => e.Name == "DA_LootContainer_Res_BenchKitchen_01_175x125_D").LootContainerTag);
    }

    [Fact]
    public void AllLootContainers_MatchesFlagsRefCountsAndOverrides()
    {
        ImmutableArray<EnvironmentPropsBatch6LootContainerDefinition> entries = EnvironmentPropsBatch6Catalog.AllLootContainers;

        Assert.Equal(1, entries.Count(e => e.IgnoreMaterialOverrides == true));
        Assert.Equal(3, entries.Count(e => e.MaxContainersPerGroup == 1));
        Assert.Equal(2, entries.Single(e => e.Name == "DA_LootContainer_VintageFridgeUpperDoor_01_A").ContainerClassesRefCount);
        Assert.Equal(2, entries.Single(e => e.Name == "DA_LootContainer_SM_Res_CupboardKitchen_Lid_01_175x100_A").MaterialOverrideContainerClasses.Length);
        Assert.Equal(2, entries.Single(e => e.Name == "DA_LootContainer_SM_Res_CupboardKitchen_Lid_01_300x100_B").MaterialOverrideContainerClasses.Length);
    }
}
