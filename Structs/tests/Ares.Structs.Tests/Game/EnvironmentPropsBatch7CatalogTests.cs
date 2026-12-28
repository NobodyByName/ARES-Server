using System.Collections.Immutable;
using Ares.Structs.Game.World;

namespace Ares.Structs.Tests.Game;

/// <summary>
/// Focused tests verifying cooked values and explicit <c>null</c> placeholders in <see cref="EnvironmentPropsBatch7Catalog"/>.
/// </summary>
public sealed class EnvironmentPropsBatch7CatalogTests
{
    [Fact]
    public void AllLootContainers_ContainsTwentyFourEntriesWithNullUnresolvedRefs()
    {
        ImmutableArray<EnvironmentPropsBatch7LootContainerDefinition> entries = EnvironmentPropsBatch7Catalog.AllLootContainers;

        Assert.Equal(24, entries.Length);
        Assert.Equal(24, entries.Select(e => e.Name).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(24, entries.Select(e => e.DataAssetPackage).Distinct(StringComparer.Ordinal).Count());

        foreach (EnvironmentPropsBatch7LootContainerDefinition entry in entries)
        {
            Assert.StartsWith("/Game/Pioneer/Environment/Props/", entry.DataAssetPackage, StringComparison.Ordinal);
            Assert.Null(entry.ContainerClasses);
            Assert.Equal(2, entry.DevelopmentAvailability);
            foreach (EnvironmentPropsBatch7MaterialOverride mat in entry.MaterialOverrideContainerClasses)
            {
                Assert.Null(mat.ContainerClasses);
            }
        }
    }

    [Fact]
    public void AllLootContainers_MatchesFlagsAndOverrides()
    {
        ImmutableArray<EnvironmentPropsBatch7LootContainerDefinition> entries = EnvironmentPropsBatch7Catalog.AllLootContainers;

        Assert.Equal(4, entries.Count(e => e.IgnoreMaterialOverrides == true));
        Assert.Equal(3, entries.Single(e => e.Name == "DA_LootContainer_SeedConsole_01_A").MaxContainersPerGroup);
        Assert.Equal(4, entries.Single(e => e.Name == "DA_LootContainer_Wrh_TrailerCompressor_M_01_A").MaterialOverrideContainerClasses.Length);
        Assert.Equal(4, entries.Single(e => e.Name == "DA_LootContainer_Wrh_TrolleyTools_01_A").MaterialOverrideContainerClasses.Length);
        Assert.Equal(2, entries.Single(e => e.Name == "DA_LootContainer_Wrh_Machine_M_02_DoorLeft").MaterialOverrideContainerClasses.Length);
        Assert.Equal(2, entries.Single(e => e.Name == "DA_LootContainer_Wrh_Machine_M_02_DoorRight").MaterialOverrideContainerClasses.Length);
    }

    [Fact]
    public void BunkerSigns_HasTwoUndecodedNullEntries()
    {
        EnvironmentPropsBatch7BunkerSignsDefinition signs = EnvironmentPropsBatch7Catalog.BunkerSigns;

        Assert.Equal("DA_BunkerSigns", signs.Name);
        Assert.Equal("/Game/Pioneer/Environment/Props/_Generic/BunkerIntro_01/DA_BunkerSigns", signs.DataAssetPackage);
        Assert.Equal(100, signs.SerialSize);
        Assert.Equal(2, signs.SignData.Length);
        foreach (EnvironmentPropsBatch7SignDataEntry entry in signs.SignData)
        {
            Assert.Null(entry.KeyPayload);
            Assert.Null(entry.ValuePayload);
        }
    }
}
