using System.Collections.Immutable;
using Ares.Structs.Game.World;

namespace Ares.Structs.Tests.Game;

/// <summary>
/// Focused tests verifying cooked values and explicit <c>null</c> placeholders in <see cref="EnvironmentPropsBatch1Catalog"/>.
/// </summary>
public sealed class EnvironmentPropsBatch1CatalogTests
{
    [Fact]
    public void AllLootContainers_ContainsTwentyFiveUniqueEntriesWithNullContainerClasses()
    {
        ImmutableArray<EnvironmentPropLootContainerDefinition> entries = EnvironmentPropsBatch1Catalog.AllLootContainers;

        Assert.Equal(25, entries.Length);
        Assert.Equal(25, entries.Select(e => e.Name).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(25, entries.Select(e => e.DataAssetPackage).Distinct(StringComparer.Ordinal).Count());

        foreach (EnvironmentPropLootContainerDefinition entry in entries)
        {
            Assert.StartsWith("/Game/Pioneer/Environment/Props/", entry.DataAssetPackage, StringComparison.Ordinal);
            Assert.Null(entry.ContainerClasses);
            Assert.Equal(2, entry.DevelopmentAvailability);
            Assert.StartsWith("Socket.LootContainer.", entry.LootContainerTag, StringComparison.Ordinal);
        }
    }

    [Fact]
    public void OptionalFlagsAndGroupLimits_MatchExtractedData()
    {
        ImmutableArray<EnvironmentPropLootContainerDefinition> entries = EnvironmentPropsBatch1Catalog.AllLootContainers;

        Assert.Equal(10, entries.Count(e => e.IgnoreMaterialOverrides == true));
        Assert.Equal(15, entries.Count(e => e.IgnoreMaterialOverrides is null));
        Assert.Equal(4, entries.Count(e => e.MaxContainersPerGroup == 1));
        Assert.Equal(21, entries.Count(e => e.MaxContainersPerGroup is null));

        EnvironmentPropLootContainerDefinition drawerA = entries.Single(e => e.Name == "DA_LootContainer_Cmr_CupboardCafe_01_Drawer_01_A");
        Assert.True(drawerA.IgnoreMaterialOverrides);
        Assert.Equal(1, drawerA.MaxContainersPerGroup);

        EnvironmentPropLootContainerDefinition servers2 = entries.Single(e => e.Name == "DA_LootContainer_Coms_Servers_02_A");
        Assert.Null(servers2.IgnoreMaterialOverrides);
        Assert.Equal(1, servers2.MaxContainersPerGroup);
    }

    [Fact]
    public void MaterialOverrides_KeepMaterialPathsAndNullUndecodedPropertyBags()
    {
        ImmutableArray<EnvironmentPropLootContainerDefinition> withOverrides = EnvironmentPropsBatch1Catalog.AllLootContainers
            .Where(e => !e.MaterialOverrideContainerClasses.IsEmpty)
            .ToImmutableArray();

        Assert.Equal(3, withOverrides.Length);

        EnvironmentPropLootContainerDefinition coffee = withOverrides.Single(e => e.Name == "DA_LootContainer_Cmr_CoffeeMachine_01_A");
        Assert.Single(coffee.MaterialOverrideContainerClasses);
        Assert.EndsWith("MI_FZT_Cmr_CoffeeMachine_01_A_01", coffee.MaterialOverrideContainerClasses[0].MaterialPath, StringComparison.Ordinal);
        Assert.Null(coffee.MaterialOverrideContainerClasses[0].ContainerClasses);

        EnvironmentPropLootContainerDefinition freezer = withOverrides.Single(e => e.Name == "DA_LootContainer_Cmr_Freezer_01_Lid_01_A");
        Assert.Single(freezer.MaterialOverrideContainerClasses);
        Assert.EndsWith("MI_FZT_Cmr_Freezer_01_A", freezer.MaterialOverrideContainerClasses[0].MaterialPath, StringComparison.Ordinal);
        Assert.Null(freezer.MaterialOverrideContainerClasses[0].ContainerClasses);

        EnvironmentPropLootContainerDefinition vending = withOverrides.Single(e => e.Name == "DA_LootContainer_VendingMachineDoor");
        Assert.Single(vending.MaterialOverrideContainerClasses);
        Assert.EndsWith("MI_FZT_VendingMachine_01", vending.MaterialOverrideContainerClasses[0].MaterialPath, StringComparison.Ordinal);
        Assert.Null(vending.MaterialOverrideContainerClasses[0].ContainerClasses);
    }
}
