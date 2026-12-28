using System.Collections.Immutable;

namespace Ares.Structs.Game.World;

/// <summary>
/// Material override entry in <c>MaterialOverrideContainerClasses</c>.
/// The inner <c>PropertyBag</c> value is undecoded and remains explicitly <c>null</c>.
/// </summary>
public sealed record EnvironmentPropsBatch8MaterialOverride(
    string MaterialPath,
    string? ContainerClasses);

/// <summary>
/// Verified cooked properties for an extracted loot container prop in <c>/Game/Pioneer/Environment/Props/</c> batch 8.
/// </summary>
public sealed record EnvironmentPropsBatch8LootContainerDefinition(
    string Name,
    string DataAssetPackage,
    string LootContainerTag,
    string? ContainerClasses,
    bool? IgnoreMaterialOverrides,
    int? MaxContainersPerGroup,
    ImmutableArray<EnvironmentPropsBatch8MaterialOverride> MaterialOverrideContainerClasses,
    int DevelopmentAvailability);

/// <summary>
/// Extracted environment prop definitions (batch 8: 25 packages / 25 complete exports from
/// <c>/Game/Pioneer/Environment/Props/</c>; 8 remaining) from cooked Arc Raiders 2.3.0 (UE 5.7.4, CL1438640) assets.
/// Unresolved and undecoded fields remain explicitly <c>null</c>.
/// </summary>
public static class EnvironmentPropsBatch8Catalog
{
    /// <summary>All 25 decoded loot container prop assets in batch 8.</summary>
    public static ImmutableArray<EnvironmentPropsBatch8LootContainerDefinition> AllLootContainers { get; } = ImmutableArray.Create<EnvironmentPropsBatch8LootContainerDefinition>(
        new EnvironmentPropsBatch8LootContainerDefinition(
            "DA_LootContainer_Bus_01_Lid_02",
            "/Game/Pioneer/Environment/Props/_Generic/Bus_01/DA_LootContainer_Bus_01_Lid_02",
            "Socket.LootContainer.Mechanical.Bus.Lid2",
            null,
            true,
            null,
            ImmutableArray<EnvironmentPropsBatch8MaterialOverride>.Empty,
            2),
        new EnvironmentPropsBatch8LootContainerDefinition(
            "DA_LootContainer_Car_01",
            "/Game/Pioneer/Environment/Props/_Generic/Car_01/DA_LootContainer_Car_01",
            "Socket.LootContainer.Mechanical.Car01.Trunk",
            null,
            null,
            null,
            ImmutableArray.Create<EnvironmentPropsBatch8MaterialOverride>(
                new EnvironmentPropsBatch8MaterialOverride("/Game/Pioneer/Environment/Props/_Generic/Car_01/MI_Car_01_B.MI_Car_01_B", null),
                new EnvironmentPropsBatch8MaterialOverride("/Game/Pioneer/Environment/Props/_Generic/Car_01/MI_Car_01_C.MI_Car_01_C", null),
                new EnvironmentPropsBatch8MaterialOverride("/Game/Pioneer/Environment/Props/_Generic/Car_01/MI_Car_01_D.MI_Car_01_D", null),
                new EnvironmentPropsBatch8MaterialOverride("/Game/Pioneer/Environment/Props/_Generic/Car_01/MI_FZT_Car_01_A.MI_FZT_Car_01_A", null),
                new EnvironmentPropsBatch8MaterialOverride("/Game/Pioneer/Environment/Props/_Generic/Car_01/MI_FZT_Car_01_B.MI_FZT_Car_01_B", null),
                new EnvironmentPropsBatch8MaterialOverride("/Game/Pioneer/Environment/Props/_Generic/Car_01/MI_FZT_Car_01_C.MI_FZT_Car_01_C", null),
                new EnvironmentPropsBatch8MaterialOverride("/Game/Pioneer/Environment/Props/_Generic/Car_01/MI_FZT_Car_01_D.MI_FZT_Car_01_D", null)
            ),
            2),
        new EnvironmentPropsBatch8LootContainerDefinition(
            "DA_LootContainer_Car_02",
            "/Game/Pioneer/Environment/Props/_Generic/Car_02/DA_LootContainer_Car_02",
            "Socket.LootContainer.Mechanical.Car02.LidA",
            null,
            null,
            null,
            ImmutableArray.Create<EnvironmentPropsBatch8MaterialOverride>(
                new EnvironmentPropsBatch8MaterialOverride("/Game/Pioneer/Environment/Props/_Generic/Car_02/MI_Car_02_B.MI_Car_02_B", null),
                new EnvironmentPropsBatch8MaterialOverride("/Game/Pioneer/Environment/Props/_Generic/Car_02/MI_Car_02_C.MI_Car_02_C", null),
                new EnvironmentPropsBatch8MaterialOverride("/Game/Pioneer/Environment/Props/_Generic/Car_02/MI_FZT_Car_02_A.MI_FZT_Car_02_A", null),
                new EnvironmentPropsBatch8MaterialOverride("/Game/Pioneer/Environment/Props/_Generic/Car_02/MI_FZT_Car_02_B.MI_FZT_Car_02_B", null),
                new EnvironmentPropsBatch8MaterialOverride("/Game/Pioneer/Environment/Props/_Generic/Car_02/MI_FZT_Car_02_C.MI_FZT_Car_02_C", null)
            ),
            2),
        new EnvironmentPropsBatch8LootContainerDefinition(
            "DA_LootContainer_Car_03_A",
            "/Game/Pioneer/Environment/Props/_Generic/Car_03/DA_LootContainer_Car_03_A",
            "Socket.LootContainer.Mechanical.Car03.Trunk",
            null,
            null,
            3,
            ImmutableArray.Create<EnvironmentPropsBatch8MaterialOverride>(
                item: new EnvironmentPropsBatch8MaterialOverride("/Game/Pioneer/Environment/Props/_Generic/Car_03/MI_FZT_Car_03_A.MI_FZT_Car_03_A", null)
            ),
            2),
        new EnvironmentPropsBatch8LootContainerDefinition(
            "DA_LootContainer_CrateCart_01_A",
            "/Game/Pioneer/Environment/Props/_Generic/CrateCart_01/DA_LootContainer_CrateCart_01_A",
            "Socket.LootContainer.Generic.CrateCart",
            null,
            null,
            null,
            ImmutableArray<EnvironmentPropsBatch8MaterialOverride>.Empty,
            2),
        new EnvironmentPropsBatch8LootContainerDefinition(
            "DA_LootContainer_Crate_M_01_A",
            "/Game/Pioneer/Environment/Props/_Generic/Crate_M_01/DA_LootContainer_Crate_M_01_A",
            "Socket.LootContainer.Industrial.Crate.TopLid",
            null,
            null,
            null,
            ImmutableArray.Create<EnvironmentPropsBatch8MaterialOverride>(
                item: new EnvironmentPropsBatch8MaterialOverride("/Game/Pioneer/Environment/Props/_Generic/Crate_M_01/MI_Crate_M_01_B.MI_Crate_M_01_B", null)
            ),
            2),
        new EnvironmentPropsBatch8LootContainerDefinition(
            "DA_LootContainer_DataStorageContainer_01_A",
            "/Game/Pioneer/Environment/Props/_Generic/DataStorageContainer_01/DA_LootContainer_DataStorageContainer_01_A",
            "Socket.LootContainer.Tech.DataStorageContainer",
            null,
            true,
            1,
            ImmutableArray<EnvironmentPropsBatch8MaterialOverride>.Empty,
            2),
        new EnvironmentPropsBatch8LootContainerDefinition(
            "DA_LootContainer_DisplayTimeBoard_02_A",
            "/Game/Pioneer/Environment/Props/_Generic/DisplayTimeBoard_01/DA_LootContainer_DisplayTimeBoard_02_A",
            "Socket.LootContainer.Electrical.DisplayTimeBoard_02.Lid_01",
            null,
            null,
            null,
            ImmutableArray<EnvironmentPropsBatch8MaterialOverride>.Empty,
            2),
        new EnvironmentPropsBatch8LootContainerDefinition(
            "DA_LootContainer_EnemyWreck_02_A",
            "/Game/Pioneer/Environment/Props/_Generic/EnemyWreck_02/DA_LootContainer_EnemyWreck_02_A",
            "Socket.LootContainer.ARC.Wreck02",
            null,
            null,
            null,
            ImmutableArray<EnvironmentPropsBatch8MaterialOverride>.Empty,
            2),
        new EnvironmentPropsBatch8LootContainerDefinition(
            "DA_LootContainer_FruitBasket_01",
            "/Game/Pioneer/Environment/Props/_Generic/FruitBasket_01/DA_LootContainer_FruitBasket_01",
            "Socket.LootContainer.Nature.FruitBasket",
            null,
            null,
            null,
            ImmutableArray<EnvironmentPropsBatch8MaterialOverride>.Empty,
            2),
        new EnvironmentPropsBatch8LootContainerDefinition(
            "DA_LootContainer_FuelSilo_01",
            "/Game/Pioneer/Environment/Props/_Generic/FuelSilo_01/DA_LootContainer_FuelSilo_01",
            "Socket.LootContainer.Mechanical.FuelSilo",
            null,
            true,
            null,
            ImmutableArray<EnvironmentPropsBatch8MaterialOverride>.Empty,
            2),
        new EnvironmentPropsBatch8LootContainerDefinition(
            "DA_LootContainer_FuseBox_01_A",
            "/Game/Pioneer/Environment/Props/_Generic/FuseBox_01/DA_LootContainer_FuseBox_01_A",
            "Socket.LootContainer.Electrical.Fusebox2.Lid",
            null,
            null,
            null,
            ImmutableArray.Create<EnvironmentPropsBatch8MaterialOverride>(
                item: new EnvironmentPropsBatch8MaterialOverride("/Game/Pioneer/Environment/Props/_Generic/FuseBox_01/MI_FZT_FuseBox_01_A.MI_FZT_FuseBox_01_A", null)
            ),
            2),
        new EnvironmentPropsBatch8LootContainerDefinition(
            "DA_LootContainer_HighwayAddon_Antenna_01",
            "/Game/Pioneer/Environment/Props/_Generic/Highway_01/DA_LootContainer_HighwayAddon_Antenna_01",
            "Socket.LootContainer.Electrical.HighwayAntenna",
            null,
            null,
            null,
            ImmutableArray<EnvironmentPropsBatch8MaterialOverride>.Empty,
            2),
        new EnvironmentPropsBatch8LootContainerDefinition(
            "DA_LootContainer_PaintBuckets_01_A",
            "/Game/Pioneer/Environment/Props/_Generic/PaintBuckets_01/DA_LootContainer_PaintBuckets_01_A",
            "Socket.LootContainer.Residential.PaintBuckets.Lid",
            null,
            true,
            null,
            ImmutableArray<EnvironmentPropsBatch8MaterialOverride>.Empty,
            2),
        new EnvironmentPropsBatch8LootContainerDefinition(
            "DA_LootContainer_PowerBox_01_A_Lid_A",
            "/Game/Pioneer/Environment/Props/_Generic/PowerBox_01_A/DA_LootContainer_PowerBox_01_A_Lid_A",
            "Socket.LootContainer.Electrical.PowerBox_01",
            null,
            null,
            null,
            ImmutableArray<EnvironmentPropsBatch8MaterialOverride>.Empty,
            2),
        new EnvironmentPropsBatch8LootContainerDefinition(
            "DA_LootContainer_PowerBox_02_A_Lid_A",
            "/Game/Pioneer/Environment/Props/_Generic/PowerBox_02_A/DA_LootContainer_PowerBox_02_A_Lid_A",
            "Socket.LootContainer.Electrical.PowerBox_02",
            null,
            null,
            null,
            ImmutableArray<EnvironmentPropsBatch8MaterialOverride>.Empty,
            2),
        new EnvironmentPropsBatch8LootContainerDefinition(
            "DA_LootContainer_PowerGenerator_01_A",
            "/Game/Pioneer/Environment/Props/_Generic/PowerGenerator_01/DA_LootContainer_PowerGenerator_01_A",
            "Socket.LootContainer.Electrical.PowerGenerator.Lid01",
            null,
            null,
            null,
            ImmutableArray<EnvironmentPropsBatch8MaterialOverride>.Empty,
            2),
        new EnvironmentPropsBatch8LootContainerDefinition(
            "DA_LootContainer_RoadBarrier_03_Lid_01_A",
            "/Game/Pioneer/Environment/Props/_Generic/RoadBarrier_03/DA_LootContainer_RoadBarrier_03_Lid_01_A",
            "Socket.LootContainer.Electrical.RoadBarrier03.Lid01",
            null,
            null,
            null,
            ImmutableArray<EnvironmentPropsBatch8MaterialOverride>.Empty,
            2),
        new EnvironmentPropsBatch8LootContainerDefinition(
            "DA_LootContainer_RoadBarrier_03_Lid_02_A",
            "/Game/Pioneer/Environment/Props/_Generic/RoadBarrier_03/DA_LootContainer_RoadBarrier_03_Lid_02_A",
            "Socket.LootContainer.Electrical.RoadBarrier03.Lid02",
            null,
            null,
            null,
            ImmutableArray<EnvironmentPropsBatch8MaterialOverride>.Empty,
            2),
        new EnvironmentPropsBatch8LootContainerDefinition(
            "DA_LootContainer_RoadBarrier_03_Lid_03_A",
            "/Game/Pioneer/Environment/Props/_Generic/RoadBarrier_03/DA_LootContainer_RoadBarrier_03_Lid_03_A",
            "Socket.LootContainer.Electrical.RoadBarrier03.Lid03",
            null,
            null,
            null,
            ImmutableArray<EnvironmentPropsBatch8MaterialOverride>.Empty,
            2),
        new EnvironmentPropsBatch8LootContainerDefinition(
            "DA_LootContainer_RoadBarrier_03_Lid_04_A",
            "/Game/Pioneer/Environment/Props/_Generic/RoadBarrier_03/DA_LootContainer_RoadBarrier_03_Lid_04_A",
            "Socket.LootContainer.Electrical.RoadBarrier03.Lid04",
            null,
            null,
            null,
            ImmutableArray<EnvironmentPropsBatch8MaterialOverride>.Empty,
            2),
        new EnvironmentPropsBatch8LootContainerDefinition(
            "DA_LootContainer_Sosbooth_01_A",
            "/Game/Pioneer/Environment/Props/_Generic/SOS_Booth_01/DA_LootContainer_Sosbooth_01_A",
            "Socket.LootContainer.Electrical.SosBooth_01",
            null,
            null,
            null,
            ImmutableArray<EnvironmentPropsBatch8MaterialOverride>.Empty,
            2),
        new EnvironmentPropsBatch8LootContainerDefinition(
            "DA_LootContainer_Sct_SecurityCamera_01_A",
            "/Game/Pioneer/Environment/Props/_Generic/SecurityCamera_01/DA_LootContainer_Sct_SecurityCamera_01_A",
            "Socket.LootContainer.Security.SecurityCamera01",
            null,
            null,
            4,
            ImmutableArray<EnvironmentPropsBatch8MaterialOverride>.Empty,
            2),
        new EnvironmentPropsBatch8LootContainerDefinition(
            "DA_LootContainer_ServerComputer_01_A",
            "/Game/Pioneer/Environment/Props/_Generic/ServerComputer_01_A/DA_LootContainer_ServerComputer_01_A",
            "Socket.LootContainer.Electrical.ServerComputer",
            null,
            null,
            null,
            ImmutableArray<EnvironmentPropsBatch8MaterialOverride>.Empty,
            2),
        new EnvironmentPropsBatch8LootContainerDefinition(
            "DA_LootContainer_SolarPanelHatch_03_A",
            "/Game/Pioneer/Environment/Props/_Generic/SolarPanel_03/DA_LootContainer_SolarPanelHatch_03_A",
            "Socket.LootContainer.Electrical.SolarPanel03.HatchA",
            null,
            null,
            null,
            ImmutableArray<EnvironmentPropsBatch8MaterialOverride>.Empty,
            2)
    );
}
