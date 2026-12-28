using System.Collections.Immutable;

namespace Ares.Structs.Game.World;

/// <summary>
/// Material override entry in <c>MaterialOverrideContainerClasses</c>.
/// The inner <c>PropertyBag</c> value is undecoded and remains explicitly <c>null</c>.
/// </summary>
public sealed record EnvironmentPropsBatch9MaterialOverride(
    string MaterialPath,
    string? ContainerClasses);

/// <summary>
/// Verified cooked properties for an extracted loot container prop in <c>/Game/Pioneer/Environment/Props/</c> batch 9.
/// </summary>
public sealed record EnvironmentPropsBatch9LootContainerDefinition(
    string Name,
    string DataAssetPackage,
    string LootContainerTag,
    string? ContainerClasses,
    bool? IgnoreMaterialOverrides,
    int? MaxContainersPerGroup,
    ImmutableArray<EnvironmentPropsBatch9MaterialOverride> MaterialOverrideContainerClasses,
    int DevelopmentAvailability);

/// <summary>
/// Extracted environment prop definitions (batch 9: final 8 packages / 8 complete exports from
/// <c>/Game/Pioneer/Environment/Props/</c>; 0 remaining of 208 total) from cooked Arc Raiders 2.3.0 (UE 5.7.4, CL1438640) assets.
/// Unresolved and undecoded fields remain explicitly <c>null</c>.
/// </summary>
public static class EnvironmentPropsBatch9Catalog
{
    /// <summary>All 8 decoded loot container prop assets in final batch 9.</summary>
    public static ImmutableArray<EnvironmentPropsBatch9LootContainerDefinition> AllLootContainers { get; } = ImmutableArray.Create<EnvironmentPropsBatch9LootContainerDefinition>(
        new(
            "DA_LootContainer_SolarPanelHatch_03_B",
            "/Game/Pioneer/Environment/Props/_Generic/SolarPanel_03/DA_LootContainer_SolarPanelHatch_03_B",
            "Socket.LootContainer.Electrical.SolarPanel03.HatchB",
            null,
            null,
            null,
            ImmutableArray<EnvironmentPropsBatch9MaterialOverride>.Empty,
            2),
        new(
            "DA_LootContainer_StreetSweeper_01_A",
            "/Game/Pioneer/Environment/Props/_Generic/StreetSweeper_01/DA_LootContainer_StreetSweeper_01_A",
            "Socket.LootContainer.Mechanical.StreetSweeper.Lid",
            null,
            null,
            1,
            ImmutableArray<EnvironmentPropsBatch9MaterialOverride>.Empty,
            2),
        new(
            "DA_LootContainer_StudioSpotlight_01_A",
            "/Game/Pioneer/Environment/Props/_Generic/StudioSpotlight_01/DA_LootContainer_StudioSpotlight_01_A",
            "Socket.LootContainer.Electrical.StudioSpotlight.Lid01",
            null,
            null,
            null,
            ImmutableArray<EnvironmentPropsBatch9MaterialOverride>.Empty,
            2),
        new(
            "DA_LootContainer_TelephoneBox_01_A",
            "/Game/Pioneer/Environment/Props/_Generic/TelephoneBox_01/DA_LootContainer_TelephoneBox_01_A",
            "Socket.LootContainer.Electrical.TelephoneBox.Lid",
            null,
            true,
            null,
            ImmutableArray<EnvironmentPropsBatch9MaterialOverride>.Empty,
            2),
        new(
            "DA_LootContainer_TruckUtility_01",
            "/Game/Pioneer/Environment/Props/_Generic/TruckUtility_01/DA_LootContainer_TruckUtility_01",
            "Socket.LootContainer.Mechanical.UtilityTruck.Hatch",
            null,
            true,
            null,
            ImmutableArray<EnvironmentPropsBatch9MaterialOverride>.Empty,
            2),
        new(
            "DA_LootContainer_VentMachineLarge_01_A",
            "/Game/Pioneer/Environment/Props/_Generic/VentMachineLarge_01_A/DA_LootContainer_VentMachineLarge_01_A",
            "Socket.LootContainer.Electrical.VentMachineLarge01.Lid",
            null,
            null,
            null,
            ImmutableArray<EnvironmentPropsBatch9MaterialOverride>.Empty,
            2),
        new(
            "DA_LootContainer_VentMachineLarge_02_A",
            "/Game/Pioneer/Environment/Props/_Generic/VentMachineLarge_02_A/DA_LootContainer_VentMachineLarge_02_A",
            "Socket.LootContainer.Electrical.VentMachineLarge.Lid",
            null,
            null,
            null,
            ImmutableArray<EnvironmentPropsBatch9MaterialOverride>.Empty,
            2),
        new(
            "DA_LootContainer_Vent_03_A",
            "/Game/Pioneer/Environment/Props/_Generic/Vent_03/DA_LootContainer_Vent_03_A",
            "Socket.LootContainer.Electrical.vent03.Lid01",
            null,
            null,
            null,
            ImmutableArray.Create<EnvironmentPropsBatch9MaterialOverride>(
                item: new("/Game/Pioneer/Environment/Props/_Generic/Vent_03/MI_FZT_Vent_03_Details_01_B.MI_FZT_Vent_03_Details_01_B", null)
            ),
            2)
    );
}
