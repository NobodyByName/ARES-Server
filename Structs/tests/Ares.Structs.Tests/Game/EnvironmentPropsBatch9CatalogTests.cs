using System.Collections.Immutable;
using Ares.Structs.Game.World;

namespace Ares.Structs.Tests.Game;

/// <summary>
/// Focused tests verifying cooked values and explicit <c>null</c> placeholders in <see cref="EnvironmentPropsBatch9Catalog"/>.
/// </summary>
public sealed class EnvironmentPropsBatch9CatalogTests
{
    [Fact]
    public void AllLootContainers_ContainsEightEntriesWithNullUnresolvedRefs()
    {
        ImmutableArray<EnvironmentPropsBatch9LootContainerDefinition> entries = EnvironmentPropsBatch9Catalog.AllLootContainers;

        Assert.Equal(8, entries.Length);
        Assert.Equal(8, entries.Select(e => e.Name).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(8, entries.Select(e => e.DataAssetPackage).Distinct(StringComparer.Ordinal).Count());

        foreach (EnvironmentPropsBatch9LootContainerDefinition entry in entries)
        {
            Assert.StartsWith("/Game/Pioneer/Environment/Props/", entry.DataAssetPackage, StringComparison.Ordinal);
            Assert.Null(entry.ContainerClasses);
            Assert.Equal(2, entry.DevelopmentAvailability);
            foreach (EnvironmentPropsBatch9MaterialOverride mat in entry.MaterialOverrideContainerClasses)
            {
                Assert.Null(mat.ContainerClasses);
            }
        }
    }

    [Fact]
    public void AllLootContainers_MatchesFlagsAndMaxContainersPerGroup()
    {
        ImmutableArray<EnvironmentPropsBatch9LootContainerDefinition> entries = EnvironmentPropsBatch9Catalog.AllLootContainers;

        Assert.Equal(2, entries.Count(e => e.IgnoreMaterialOverrides == true));
        Assert.Equal(1, entries.Single(e => e.Name == "DA_LootContainer_StreetSweeper_01_A").MaxContainersPerGroup);
    }

    [Fact]
    public void Vent03_PreservesVerbatimTagAndMaterialOverride()
    {
        EnvironmentPropsBatch9LootContainerDefinition vent = EnvironmentPropsBatch9Catalog.AllLootContainers.Single(e => e.Name == "DA_LootContainer_Vent_03_A");

        Assert.Equal("Socket.LootContainer.Electrical.vent03.Lid01", vent.LootContainerTag);
        EnvironmentPropsBatch9MaterialOverride mat = Assert.Single(vent.MaterialOverrideContainerClasses);
        Assert.Equal("/Game/Pioneer/Environment/Props/_Generic/Vent_03/MI_FZT_Vent_03_Details_01_B.MI_FZT_Vent_03_Details_01_B", mat.MaterialPath);
        Assert.Null(mat.ContainerClasses);
    }
}
