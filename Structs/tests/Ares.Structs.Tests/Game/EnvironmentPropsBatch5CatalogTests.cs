using System.Collections.Immutable;
using Ares.Structs.Game.World;

namespace Ares.Structs.Tests.Game;

/// <summary>
/// Focused tests verifying cooked values and explicit <c>null</c> placeholders in <see cref="EnvironmentPropsBatch5Catalog"/>.
/// </summary>
public sealed class EnvironmentPropsBatch5CatalogTests
{
    [Fact]
    public void AllLootContainers_ContainsTwentyFiveEntriesWithNullUnresolvedRefs()
    {
        ImmutableArray<EnvironmentPropsBatch5LootContainerDefinition> entries = EnvironmentPropsBatch5Catalog.AllLootContainers;

        Assert.Equal(25, entries.Length);
        Assert.Equal(25, entries.Select(e => e.Name).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(25, entries.Select(e => e.DataAssetPackage).Distinct(StringComparer.Ordinal).Count());

        foreach (EnvironmentPropsBatch5LootContainerDefinition entry in entries)
        {
            Assert.StartsWith("/Game/Pioneer/Environment/Props/", entry.DataAssetPackage, StringComparison.Ordinal);
            Assert.Null(entry.ContainerClasses);
            Assert.Equal(2, entry.DevelopmentAvailability);
            foreach (EnvironmentPropsBatch5MaterialOverride mat in entry.MaterialOverrideContainerClasses)
            {
                Assert.Null(mat.ContainerClasses);
            }
        }
    }

    [Fact]
    public void AllLootContainers_MatchesFlagsAndMaxContainersPerGroup()
    {
        ImmutableArray<EnvironmentPropsBatch5LootContainerDefinition> entries = EnvironmentPropsBatch5Catalog.AllLootContainers;

        Assert.Equal(5, entries.Count(e => e.IgnoreMaterialOverrides == true));
        Assert.Equal(3, entries.Single(e => e.Name == "DA_LootContainer_SwitchGearPanel_01_DoorBreach_A").MaxContainersPerGroup);
        Assert.Equal(5, entries.Single(e => e.Name == "DA_LootContainer_Workbench_02_A").MaxContainersPerGroup);
        Assert.Equal(8, entries.Count(e => e.MaxContainersPerGroup == 1));
    }

    [Fact]
    public void AllLootContainers_MatchesDecodedMaterialOverrides()
    {
        ImmutableArray<EnvironmentPropsBatch5LootContainerDefinition> entries = EnvironmentPropsBatch5Catalog.AllLootContainers;

        Assert.Equal(4, entries.Single(e => e.Name == "DA_LootContainer_Res_Closet_02_Lid_01_A").MaterialOverrideContainerClasses.Length);
        Assert.Equal(4, entries.Single(e => e.Name == "DA_LootContainer_Res_Closet_02_Lid_02_A").MaterialOverrideContainerClasses.Length);
        EnvironmentPropsBatch5LootContainerDefinition med = entries.Single(e => e.Name == "DA_LootContainer_Res_DrawerMedical_01_A");
        Assert.Single(med.MaterialOverrideContainerClasses);
        Assert.Equal("/Game/Pioneer/Environment/Props/Village/Stair_01/MI_Vil_Stair_01_A.MI_Vil_Stair_01_A", med.MaterialOverrideContainerClasses[0].MaterialPath);
    }
}
