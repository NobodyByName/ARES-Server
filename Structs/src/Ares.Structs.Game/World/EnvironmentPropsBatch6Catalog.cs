using System.Collections.Immutable;

namespace Ares.Structs.Game.World;

/// <summary>
/// Material override entry in <c>MaterialOverrideContainerClasses</c>.
/// The inner <c>PropertyBag</c> value is undecoded and remains explicitly <c>null</c>.
/// </summary>
public sealed record EnvironmentPropsBatch6MaterialOverride(
    string MaterialPath,
    string? ContainerClasses);

/// <summary>
/// Verified cooked properties for an extracted loot container prop in <c>/Game/Pioneer/Environment/Props/</c> batch 6.
/// </summary>
public sealed record EnvironmentPropsBatch6LootContainerDefinition(
    string Name,
    string DataAssetPackage,
    string LootContainerTag,
    string? ContainerClasses,
    int ContainerClassesRefCount,
    bool? IgnoreMaterialOverrides,
    int? MaxContainersPerGroup,
    ImmutableArray<EnvironmentPropsBatch6MaterialOverride> MaterialOverrideContainerClasses,
    int DevelopmentAvailability);

/// <summary>
/// Extracted environment prop definitions (batch 6: 25 packages / 25 complete loot container exports from
/// <c>/Game/Pioneer/Environment/Props/</c>; 58 remaining) from cooked Arc Raiders 2.3.0 (UE 5.7.4, CL1438640) assets.
/// Unresolved and undecoded fields remain explicitly <c>null</c>.
/// </summary>
public static class EnvironmentPropsBatch6Catalog
{
    /// <summary>All 25 decoded loot container prop assets in batch 6 (including verbatim <c>KitchenBench</c> LidC/LidD/LidE mapping).</summary>
    public static ImmutableArray<EnvironmentPropsBatch6LootContainerDefinition> AllLootContainers { get; } = ImmutableArray.Create<EnvironmentPropsBatch6LootContainerDefinition>(
        new EnvironmentPropsBatch6LootContainerDefinition(
            "DA_LootContainer_Res_Dumpster_Lid_01",
            "/Game/Pioneer/Environment/Props/Residential/Dumpster_01/DA_LootContainer_Res_Dumpster_Lid_01",
            "Socket.LootContainer.Commercial.Dumpster.Lid",
            null,
            1,
            null,
            null,
            ImmutableArray.Create<EnvironmentPropsBatch6MaterialOverride>(
                item: new EnvironmentPropsBatch6MaterialOverride("/Game/Pioneer/Environment/Props/Residential/Dumpster_01/MI_Res_FZT_Dumpster_02.MI_Res_FZT_Dumpster_02", null)
            ),
            2),
        new EnvironmentPropsBatch6LootContainerDefinition(
            "DA_LootContainer_Res_BenchKitchen_01_175x125_D",
            "/Game/Pioneer/Environment/Props/Residential/ModulesKitchen/DA_LootContainer_Res_BenchKitchen_01_175x125_D",
            "Socket.LootContainer.Residential.KitchenBench.LidE",
            null,
            1,
            null,
            null,
            ImmutableArray.Create<EnvironmentPropsBatch6MaterialOverride>(
                item: new EnvironmentPropsBatch6MaterialOverride("/Game/Pioneer/Environment/POI/FrozenTrail/Village/MI_FZT_Village_TrimWood_01_B.MI_FZT_Village_TrimWood_01_B", null)
            ),
            2),
        new EnvironmentPropsBatch6LootContainerDefinition(
            "DA_LootContainer_Res_BenchKitchen_01_175x125_Lid_01_C",
            "/Game/Pioneer/Environment/Props/Residential/ModulesKitchen/DA_LootContainer_Res_BenchKitchen_01_175x125_Lid_01_C",
            "Socket.LootContainer.Residential.KitchenBench.LidC",
            null,
            1,
            null,
            null,
            ImmutableArray.Create<EnvironmentPropsBatch6MaterialOverride>(
                item: new EnvironmentPropsBatch6MaterialOverride("/Game/Pioneer/Environment/POI/FrozenTrail/Village/MI_FZT_Village_TrimWood_01_B.MI_FZT_Village_TrimWood_01_B", null)
            ),
            2),
        new EnvironmentPropsBatch6LootContainerDefinition(
            "DA_LootContainer_Res_BenchKitchen_01_Lid_01_175x125_C",
            "/Game/Pioneer/Environment/Props/Residential/ModulesKitchen/DA_LootContainer_Res_BenchKitchen_01_Lid_01_175x125_C",
            "Socket.LootContainer.Residential.KitchenBench.LidD",
            null,
            1,
            null,
            null,
            ImmutableArray.Create<EnvironmentPropsBatch6MaterialOverride>(
                item: new EnvironmentPropsBatch6MaterialOverride("/Game/Pioneer/Environment/POI/FrozenTrail/Village/MI_FZT_Village_TrimWood_01_B.MI_FZT_Village_TrimWood_01_B", null)
            ),
            2),
        new EnvironmentPropsBatch6LootContainerDefinition(
            "DA_LootContainer_Res_BenchKitchen_175x125_Lid_01_A",
            "/Game/Pioneer/Environment/Props/Residential/ModulesKitchen/DA_LootContainer_Res_BenchKitchen_175x125_Lid_01_A",
            "Socket.LootContainer.Residential.KitchenBench.LidA",
            null,
            1,
            null,
            null,
            ImmutableArray.Create<EnvironmentPropsBatch6MaterialOverride>(
                item: new EnvironmentPropsBatch6MaterialOverride("/Game/Pioneer/Environment/POI/FrozenTrail/Village/MI_FZT_Village_TrimWood_01_B.MI_FZT_Village_TrimWood_01_B", null)
            ),
            2),
        new EnvironmentPropsBatch6LootContainerDefinition(
            "DA_LootContainer_Res_BenchKitchen_175x125_Lid_01_B",
            "/Game/Pioneer/Environment/Props/Residential/ModulesKitchen/DA_LootContainer_Res_BenchKitchen_175x125_Lid_01_B",
            "Socket.LootContainer.Residential.KitchenBench.LidB",
            null,
            1,
            null,
            null,
            ImmutableArray.Create<EnvironmentPropsBatch6MaterialOverride>(
                item: new EnvironmentPropsBatch6MaterialOverride("/Game/Pioneer/Environment/POI/FrozenTrail/Village/MI_FZT_Village_TrimWood_01_B.MI_FZT_Village_TrimWood_01_B", null)
            ),
            2),
        new EnvironmentPropsBatch6LootContainerDefinition(
            "DA_LootContainer_Res_Refrigerator_01_Lid_01_A",
            "/Game/Pioneer/Environment/Props/Residential/ModulesKitchen/DA_LootContainer_Res_Refrigerator_01_Lid_01_A",
            "Socket.LootContainer.Residential.Refrigerator_01",
            null,
            1,
            true,
            null,
            ImmutableArray<EnvironmentPropsBatch6MaterialOverride>.Empty,
            2),
        new EnvironmentPropsBatch6LootContainerDefinition(
            "DA_LootContainer_SM_Res_CupboardKitchen_Lid_01_175x100_A",
            "/Game/Pioneer/Environment/Props/Residential/ModulesKitchen/DA_LootContainer_SM_Res_CupboardKitchen_Lid_01_175x100_A",
            "Socket.LootContainer.Residential.CupboardKitchen.lidA",
            null,
            1,
            null,
            null,
            ImmutableArray.Create<EnvironmentPropsBatch6MaterialOverride>(
                new EnvironmentPropsBatch6MaterialOverride("/Game/Pioneer/Environment/POI/FrozenTrail/Village/MI_FZT_Village_TrimWood_01_B.MI_FZT_Village_TrimWood_01_B", null),
                new EnvironmentPropsBatch6MaterialOverride("/Game/Pioneer/Environment/Props/Residential/TrimInteriorCeiling_02/MI_TrimInteriorCeiling_02_A.MI_TrimInteriorCeiling_02_A", null)
            ),
            2),
        new EnvironmentPropsBatch6LootContainerDefinition(
            "DA_LootContainer_SM_Res_CupboardKitchen_Lid_01_175x100_B",
            "/Game/Pioneer/Environment/Props/Residential/ModulesKitchen/DA_LootContainer_SM_Res_CupboardKitchen_Lid_01_175x100_B",
            "Socket.LootContainer.Residential.CupboardKitchen.lidB",
            null,
            1,
            null,
            null,
            ImmutableArray.Create<EnvironmentPropsBatch6MaterialOverride>(
                item: new EnvironmentPropsBatch6MaterialOverride("/Game/Pioneer/Environment/POI/FrozenTrail/Village/MI_FZT_Village_TrimWood_01_B.MI_FZT_Village_TrimWood_01_B", null)
            ),
            2),
        new EnvironmentPropsBatch6LootContainerDefinition(
            "DA_LootContainer_SM_Res_CupboardKitchen_Lid_01_300x100_A",
            "/Game/Pioneer/Environment/Props/Residential/ModulesKitchen/DA_LootContainer_SM_Res_CupboardKitchen_Lid_01_300x100_A",
            "Socket.LootContainer.Residential.CupboardKitchen.lidC",
            null,
            1,
            null,
            null,
            ImmutableArray.Create<EnvironmentPropsBatch6MaterialOverride>(
                item: new EnvironmentPropsBatch6MaterialOverride("/Game/Pioneer/Environment/POI/FrozenTrail/Village/MI_FZT_Village_TrimWood_01_B.MI_FZT_Village_TrimWood_01_B", null)
            ),
            2),
        new EnvironmentPropsBatch6LootContainerDefinition(
            "DA_LootContainer_SM_Res_CupboardKitchen_Lid_01_300x100_B",
            "/Game/Pioneer/Environment/Props/Residential/ModulesKitchen/DA_LootContainer_SM_Res_CupboardKitchen_Lid_01_300x100_B",
            "Socket.LootContainer.Residential.CupboardKitchen.lidD",
            null,
            1,
            null,
            null,
            ImmutableArray.Create<EnvironmentPropsBatch6MaterialOverride>(
                new EnvironmentPropsBatch6MaterialOverride("/Game/Pioneer/Environment/POI/FrozenTrail/Village/MI_FZT_Village_TrimWood_01_B.MI_FZT_Village_TrimWood_01_B", null),
                new EnvironmentPropsBatch6MaterialOverride("/Game/Pioneer/Environment/Props/Residential/TrimInteriorCeiling_02/MI_TrimInteriorCeiling_02_A.MI_TrimInteriorCeiling_02_A", null)
            ),
            2),
        new EnvironmentPropsBatch6LootContainerDefinition(
            "DA_LootContainer_Res_Suitcase_01_Lid_A",
            "/Game/Pioneer/Environment/Props/Residential/Suitcase_01/DA_LootContainer_Res_Suitcase_01_Lid_A",
            "Socket.LootContainer.Residential.Suitcase.Lid",
            null,
            1,
            null,
            null,
            ImmutableArray.Create<EnvironmentPropsBatch6MaterialOverride>(
                new EnvironmentPropsBatch6MaterialOverride("/Game/Pioneer/Environment/Props/Residential/Suitcase_01/MI_Res_Suitcase_02.MI_Res_Suitcase_02", null),
                new EnvironmentPropsBatch6MaterialOverride("/Game/Pioneer/Environment/Props/Residential/Suitcase_01/MI_Res_Suitcase_03.MI_Res_Suitcase_03", null)
            ),
            2),
        new EnvironmentPropsBatch6LootContainerDefinition(
            "DA_LootContainer_Res_TrashBin_01_Lid",
            "/Game/Pioneer/Environment/Props/Residential/Trashbin_01/DA_LootContainer_Res_TrashBin_01_Lid",
            "Socket.LootContainer.Residential.Trashbin",
            null,
            1,
            null,
            null,
            ImmutableArray.Create<EnvironmentPropsBatch6MaterialOverride>(
                new EnvironmentPropsBatch6MaterialOverride("/Game/Pioneer/Environment/Props/Residential/Trashbin_01/MI_Res_Trashbin_01_Green.MI_Res_Trashbin_01_Green", null),
                new EnvironmentPropsBatch6MaterialOverride("/Game/Pioneer/Environment/Props/Residential/Trashbin_01/MI_Res_Trashbin_01_Yellow.MI_Res_Trashbin_01_Yellow", null)
            ),
            2),
        new EnvironmentPropsBatch6LootContainerDefinition(
            "DA_LootContainer_Res_TvUnit_01_A_Lid_01",
            "/Game/Pioneer/Environment/Props/Residential/TvUnit_01/DA_LootContainer_Res_TvUnit_01_A_Lid_01",
            "Socket.LootContainer.Residential.TVUnit.Lid",
            null,
            1,
            null,
            null,
            ImmutableArray<EnvironmentPropsBatch6MaterialOverride>.Empty,
            2),
        new EnvironmentPropsBatch6LootContainerDefinition(
            "DA_LootContainer_Res_Tv_02_A",
            "/Game/Pioneer/Environment/Props/Residential/Tv_02/DA_LootContainer_Res_Tv_02_A",
            "Socket.LootContainer.Tech.Tv01",
            null,
            1,
            null,
            null,
            ImmutableArray<EnvironmentPropsBatch6MaterialOverride>.Empty,
            2),
        new EnvironmentPropsBatch6LootContainerDefinition(
            "DA_LootContainer_Res_Tv_03",
            "/Game/Pioneer/Environment/Props/Residential/Tv_03/DA_LootContainer_Res_Tv_03",
            "Socket.LootContainer.Tech.Tv02",
            null,
            1,
            null,
            null,
            ImmutableArray<EnvironmentPropsBatch6MaterialOverride>.Empty,
            2),
        new EnvironmentPropsBatch6LootContainerDefinition(
            "DA_LootContainer_VenetianDrawer_01_A",
            "/Game/Pioneer/Environment/Props/Residential/VenetianDrawer_01/DA_LootContainer_VenetianDrawer_01_A",
            "Socket.LootContainer.Residential.VenetianDrawer",
            null,
            1,
            null,
            null,
            ImmutableArray<EnvironmentPropsBatch6MaterialOverride>.Empty,
            2),
        new EnvironmentPropsBatch6LootContainerDefinition(
            "DA_LootContainer_VintageFridgeLowerDoor_01_A",
            "/Game/Pioneer/Environment/Props/Residential/VintageFridge_01/DA_LootContainer_VintageFridgeLowerDoor_01_A",
            "Socket.LootContainer.Residential.VintageFridge.LowerDoor",
            null,
            1,
            null,
            1,
            ImmutableArray.Create<EnvironmentPropsBatch6MaterialOverride>(
                new EnvironmentPropsBatch6MaterialOverride("/Game/Pioneer/Environment/Props/Residential/VintageFridge_01/MI_VintageFridge_01_B.MI_VintageFridge_01_B", null),
                new EnvironmentPropsBatch6MaterialOverride("/Game/Pioneer/Environment/Props/Residential/VintageFridge_01/MI_VintageFridge_01_C.MI_VintageFridge_01_C", null)
            ),
            2),
        new EnvironmentPropsBatch6LootContainerDefinition(
            "DA_LootContainer_VintageFridgeUpperDoor_01_A",
            "/Game/Pioneer/Environment/Props/Residential/VintageFridge_01/DA_LootContainer_VintageFridgeUpperDoor_01_A",
            "Socket.LootContainer.Residential.VintageFridge.UpperDoor",
            null,
            2,
            null,
            1,
            ImmutableArray.Create<EnvironmentPropsBatch6MaterialOverride>(
                new EnvironmentPropsBatch6MaterialOverride("/Game/Pioneer/Environment/Props/Residential/VintageFridge_01/MI_VintageFridge_01_B.MI_VintageFridge_01_B", null),
                new EnvironmentPropsBatch6MaterialOverride("/Game/Pioneer/Environment/Props/Residential/VintageFridge_01/MI_VintageFridge_01_C.MI_VintageFridge_01_C", null)
            ),
            2),
        new EnvironmentPropsBatch6LootContainerDefinition(
            "DA_LootContainer_Sct_Crate_01_A",
            "/Game/Pioneer/Environment/Props/Security/Crate_01/DA_LootContainer_Sct_Crate_01_A",
            "Socket.LootContainer.Security.Crate01",
            null,
            1,
            null,
            null,
            ImmutableArray<EnvironmentPropsBatch6MaterialOverride>.Empty,
            2),
        new EnvironmentPropsBatch6LootContainerDefinition(
            "DA_LootContainer_Sct_LockerMedical_01_A",
            "/Game/Pioneer/Environment/Props/Security/LockerMedical_01/DA_LootContainer_Sct_LockerMedical_01_A",
            "Socket.LootContainer.Security.LockerMedical01",
            null,
            1,
            null,
            null,
            ImmutableArray<EnvironmentPropsBatch6MaterialOverride>.Empty,
            2),
        new EnvironmentPropsBatch6LootContainerDefinition(
            "DA_LootContainer_Sct_Locker_01_A",
            "/Game/Pioneer/Environment/Props/Security/Locker_01/DA_LootContainer_Sct_Locker_01_A",
            "Socket.LootContainer.Security.Locker01",
            null,
            1,
            null,
            null,
            ImmutableArray<EnvironmentPropsBatch6MaterialOverride>.Empty,
            2),
        new EnvironmentPropsBatch6LootContainerDefinition(
            "DA_LootContainer_TruckScanner_01_Lid_A",
            "/Game/Pioneer/Environment/Props/Security/TruckScanner_01/DA_LootContainer_TruckScanner_01_Lid_A",
            "Socket.LootContainer.Security.TruckScannerLeft01",
            null,
            1,
            null,
            null,
            ImmutableArray<EnvironmentPropsBatch6MaterialOverride>.Empty,
            2),
        new EnvironmentPropsBatch6LootContainerDefinition(
            "DA_LootContainer_TruckScanner_01_Lid_B",
            "/Game/Pioneer/Environment/Props/Security/TruckScanner_01/DA_LootContainer_TruckScanner_01_Lid_B",
            "Socket.LootContainer.Security.TruckScannerRight01",
            null,
            1,
            null,
            null,
            ImmutableArray<EnvironmentPropsBatch6MaterialOverride>.Empty,
            2),
        new EnvironmentPropsBatch6LootContainerDefinition(
            "DA_LootContainer_SeedBox_01_A",
            "/Game/Pioneer/Environment/Props/SeedVault/SeedBox_01/DA_LootContainer_SeedBox_01_A",
            "Socket.LootContainer.Nature.Seedbox_01.Drawer_01",
            null,
            1,
            null,
            1,
            ImmutableArray<EnvironmentPropsBatch6MaterialOverride>.Empty,
            2)
    );
}
