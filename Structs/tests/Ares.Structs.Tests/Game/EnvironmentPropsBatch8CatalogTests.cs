using System.Collections.Immutable;
using Ares.Structs.Game.World;

namespace Ares.Structs.Tests.Game;

/// <summary>
/// Focused tests verifying cooked values and explicit <c>null</c> placeholders in <see cref="EnvironmentPropsBatch8Catalog"/>.
/// </summary>
public sealed class EnvironmentPropsBatch8CatalogTests
{
    [Fact]
    public void AllLootContainers_ContainsTwentyFiveEntriesWithNullUnresolvedRefs()
    {
        ImmutableArray<EnvironmentPropsBatch8LootContainerDefinition> entries = EnvironmentPropsBatch8Catalog.AllLootContainers;

        Assert.Equal(25, entries.Length);
        Assert.Equal(25, entries.Select(e => e.Name).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(25, entries.Select(e => e.DataAssetPackage).Distinct(StringComparer.Ordinal).Count());

        foreach (EnvironmentPropsBatch8LootContainerDefinition entry in entries)
        {
            Assert.StartsWith("/Game/Pioneer/Environment/Props/", entry.DataAssetPackage, StringComparison.Ordinal);
            Assert.Null(entry.ContainerClasses);
            Assert.Equal(2, entry.DevelopmentAvailability);
            foreach (EnvironmentPropsBatch8MaterialOverride mat in entry.MaterialOverrideContainerClasses)
            {
                Assert.Null(mat.ContainerClasses);
            }
        }
    }

    [Fact]
    public void AllLootContainers_MatchesFlagsAndMaxContainersPerGroup()
    {
        ImmutableArray<EnvironmentPropsBatch8LootContainerDefinition> entries = EnvironmentPropsBatch8Catalog.AllLootContainers;

        Assert.Equal(4, entries.Count(e => e.IgnoreMaterialOverrides == true));
        Assert.Equal(3, entries.Single(e => e.Name == "DA_LootContainer_Car_03_A").MaxContainersPerGroup);
        Assert.Equal(1, entries.Single(e => e.Name == "DA_LootContainer_DataStorageContainer_01_A").MaxContainersPerGroup);
        Assert.Equal(4, entries.Single(e => e.Name == "DA_LootContainer_Sct_SecurityCamera_01_A").MaxContainersPerGroup);
    }

    [Fact]
    public void AllLootContainers_MatchesMaterialOverrideCounts()
    {
        ImmutableArray<EnvironmentPropsBatch8LootContainerDefinition> entries = EnvironmentPropsBatch8Catalog.AllLootContainers;

        Assert.Equal(15, entries.Sum(e => e.MaterialOverrideContainerClasses.Length));
        Assert.Equal(5, entries.Count(e => e.MaterialOverrideContainerClasses.Length > 0));
        Assert.Equal(7, entries.Single(e => e.Name == "DA_LootContainer_Car_01").MaterialOverrideContainerClasses.Length);
        Assert.Equal(5, entries.Single(e => e.Name == "DA_LootContainer_Car_02").MaterialOverrideContainerClasses.Length);
        Assert.Single(entries.Single(e => e.Name == "DA_LootContainer_Car_03_A").MaterialOverrideContainerClasses);
        Assert.Single(entries.Single(e => e.Name == "DA_LootContainer_Crate_M_01_A").MaterialOverrideContainerClasses);
        Assert.Single(entries.Single(e => e.Name == "DA_LootContainer_FuseBox_01_A").MaterialOverrideContainerClasses);
    }
}
