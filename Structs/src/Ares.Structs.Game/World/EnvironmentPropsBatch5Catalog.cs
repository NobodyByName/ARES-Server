using System.Collections.Immutable;

namespace Ares.Structs.Game.World;

/// <summary>
/// Material override entry in <c>MaterialOverrideContainerClasses</c>.
/// The inner <c>PropertyBag</c> value is undecoded and remains explicitly <c>null</c>.
/// </summary>
public sealed record EnvironmentPropsBatch5MaterialOverride(
    string MaterialPath,
    string? ContainerClasses);

/// <summary>
/// Verified cooked properties for an extracted loot container prop in <c>/Game/Pioneer/Environment/Props/</c> batch 5.
/// </summary>
public sealed record EnvironmentPropsBatch5LootContainerDefinition(
    string Name,
    string DataAssetPackage,
    string LootContainerTag,
    string? ContainerClasses,
    bool? IgnoreMaterialOverrides,
    int? MaxContainersPerGroup,
    ImmutableArray<EnvironmentPropsBatch5MaterialOverride> MaterialOverrideContainerClasses,
    int DevelopmentAvailability);

/// <summary>
/// Extracted environment prop definitions (batch 5: 25 packages / 25 complete loot container exports from
/// <c>/Game/Pioneer/Environment/Props/</c>; 83 remaining) from cooked Arc Raiders 2.3.0 (UE 5.7.4, CL1438640) assets.
/// Unresolved and undecoded fields remain explicitly <c>null</c>.
/// </summary>
public static class EnvironmentPropsBatch5Catalog
{
    /// <summary>All 25 decoded loot container prop assets in batch 5.</summary>
    public static ImmutableArray<EnvironmentPropsBatch5LootContainerDefinition> AllLootContainers { get; } = ImmutableArray.Create<EnvironmentPropsBatch5LootContainerDefinition>(
        new(
            "DA_LootContainer_DeskMonitor_01_A",
            "/Game/Pioneer/Environment/Props/Research/Monitor_01/DA_LootContainer_DeskMonitor_01_A",
            "Socket.LootContainer.Tech.DeskMonitor",
            null,
            null,
            null,
            ImmutableArray<EnvironmentPropsBatch5MaterialOverride>.Empty,
            2),
        new(
            "DA_LootContainer_SwitchGearPanel_01_DoorBreach_A",
            "/Game/Pioneer/Environment/Props/Research/SwitchGearPanel_01/DA_LootContainer_SwitchGearPanel_01_DoorBreach_A",
            "Socket.LootContainer.Tech.SwitchGearPanel.BreachPanel",
            null,
            true,
            3,
            ImmutableArray<EnvironmentPropsBatch5MaterialOverride>.Empty,
            2),
        new(
            "DA_LootContainer_SwitchGearPanel_01_ExtendLid_A",
            "/Game/Pioneer/Environment/Props/Research/SwitchGearPanel_01/DA_LootContainer_SwitchGearPanel_01_ExtendLid_A",
            "Socket.LootContainer.Tech.SwitchGearPanel.ExtendLid",
            null,
            true,
            null,
            ImmutableArray<EnvironmentPropsBatch5MaterialOverride>.Empty,
            2),
        new(
            "DA_LootContainer_SwitchGearPanel_01_UpperLid_A",
            "/Game/Pioneer/Environment/Props/Research/SwitchGearPanel_01/DA_LootContainer_SwitchGearPanel_01_UpperLid_A",
            "Socket.LootContainer.Tech.SwitchGearPanel.UpperLid",
            null,
            true,
            1,
            ImmutableArray<EnvironmentPropsBatch5MaterialOverride>.Empty,
            2),
        new(
            "DA_LootContainer_Trashcan_01",
            "/Game/Pioneer/Environment/Props/Research/TrashCan_01/DA_LootContainer_Trashcan_01",
            "Socket.LootContainer.Medical.TrashCan_01.Lid_01",
            null,
            null,
            1,
            ImmutableArray<EnvironmentPropsBatch5MaterialOverride>.Empty,
            2),
        new(
            "DA_LootContainer_Wrh_WallAdd_L_01_A_LargePanel",
            "/Game/Pioneer/Environment/Props/Research/WallAdd_L_01/DA_LootContainer_Wrh_WallAdd_L_01_A_LargePanel",
            "Socket.LootContainer.Electrical.Transformer.PanelLarge",
            null,
            null,
            1,
            ImmutableArray<EnvironmentPropsBatch5MaterialOverride>.Empty,
            2),
        new(
            "DA_LootContainer_Wrh_WallAdd_L_01_A_MainPanel",
            "/Game/Pioneer/Environment/Props/Research/WallAdd_L_01/DA_LootContainer_Wrh_WallAdd_L_01_A_MainPanel",
            "Socket.LootContainer.Electrical.Transformer.PanelMain",
            null,
            null,
            null,
            ImmutableArray<EnvironmentPropsBatch5MaterialOverride>.Empty,
            2),
        new(
            "DA_LootContainer_Wrh_WallAdd_L_01_A_SmallPanel",
            "/Game/Pioneer/Environment/Props/Research/WallAdd_L_01/DA_LootContainer_Wrh_WallAdd_L_01_A_SmallPanel",
            "Socket.LootContainer.Electrical.Transformer.PanelSmall",
            null,
            null,
            null,
            ImmutableArray<EnvironmentPropsBatch5MaterialOverride>.Empty,
            2),
        new(
            "DA_LootContainer_Rsr_WeaponsRack_01_DoorLeft_A",
            "/Game/Pioneer/Environment/Props/Research/WeaponsRack_01/DA_LootContainer_Rsr_WeaponsRack_01_DoorLeft_A",
            "Socket.LootContainer.Military.WeaponLocker.DoorLeft",
            null,
            null,
            null,
            ImmutableArray<EnvironmentPropsBatch5MaterialOverride>.Empty,
            2),
        new(
            "DA_LootContainer_Rsr_WeaponsRack_01_DoorRight_A",
            "/Game/Pioneer/Environment/Props/Research/WeaponsRack_01/DA_LootContainer_Rsr_WeaponsRack_01_DoorRight_A",
            "Socket.LootContainer.Military.WeaponLocker.DoorRight",
            null,
            null,
            null,
            ImmutableArray<EnvironmentPropsBatch5MaterialOverride>.Empty,
            2),
        new(
            "DA_LootContainer_Workbench_01_A",
            "/Game/Pioneer/Environment/Props/Research/Workbench_01/DA_LootContainer_Workbench_01_A",
            "Socket.LootContainer.Medical.Workbench_01.Drawer",
            null,
            null,
            null,
            ImmutableArray<EnvironmentPropsBatch5MaterialOverride>.Empty,
            2),
        new(
            "DA_LootContainer_Workbench_02_A",
            "/Game/Pioneer/Environment/Props/Research/Workbench_02/DA_LootContainer_Workbench_02_A",
            "Socket.LootContainer.Medical.Workbench_02.Drawer",
            null,
            null,
            5,
            ImmutableArray<EnvironmentPropsBatch5MaterialOverride>.Empty,
            2),
        new(
            "DA_LootContainer_AlpineWardrobeDoor_01",
            "/Game/Pioneer/Environment/Props/Residential/AlpineWardrobe_01/DA_LootContainer_AlpineWardrobeDoor_01",
            "Socket.LootContainer.Residential.AlpineWardrobe",
            null,
            null,
            null,
            ImmutableArray<EnvironmentPropsBatch5MaterialOverride>.Empty,
            2),
        new(
            "DA_LootContainer_Cabinet_A",
            "/Game/Pioneer/Environment/Props/Residential/Cabinet_01/DA_LootContainer_Cabinet_A",
            "Socket.LootContainer.Residential.Cabinet_01_A",
            null,
            true,
            1,
            ImmutableArray<EnvironmentPropsBatch5MaterialOverride>.Empty,
            2),
        new(
            "DA_LootContainer_Cabinet_B",
            "/Game/Pioneer/Environment/Props/Residential/Cabinet_01/DA_LootContainer_Cabinet_B",
            "Socket.LootContainer.Residential.Cabinet_01_B",
            null,
            true,
            1,
            ImmutableArray<EnvironmentPropsBatch5MaterialOverride>.Empty,
            2),
        new(
            "DA_LootContainer_CastIronStove_01",
            "/Game/Pioneer/Environment/Props/Residential/CastIronStove_01/DA_LootContainer_CastIronStove_01",
            "Socket.LootContainer.Residential.CastIronStove",
            null,
            null,
            null,
            ImmutableArray<EnvironmentPropsBatch5MaterialOverride>.Empty,
            2),
        new(
            "DA_LootContainer_Res_Closet_01_A_Lid_01_A",
            "/Game/Pioneer/Environment/Props/Residential/Closet_01/DA_LootContainer_Res_Closet_01_A_Lid_01_A",
            "Socket.LootContainer.Residential.Closet",
            null,
            null,
            null,
            ImmutableArray<EnvironmentPropsBatch5MaterialOverride>.Empty,
            2),
        new(
            "DA_LootContainer_Res_Closet_02_Lid_01_A",
            "/Game/Pioneer/Environment/Props/Residential/Closet_02/DA_LootContainer_Res_Closet_02_Lid_01_A",
            "Socket.LootContainer.Residential.Closet02.Lid01",
            null,
            null,
            null,
            ImmutableArray.Create<EnvironmentPropsBatch5MaterialOverride>(
                new("/Game/Pioneer/Environment/POI/FrozenTrail/Village/MI_FZT_Village_TrimWood_01_B.MI_FZT_Village_TrimWood_01_B", null),
                new("/Game/Pioneer/Environment/POI/FrozenTrail/Village/MI_FZT_Village_TrimWood_01_A.MI_FZT_Village_TrimWood_01_A", null),
                new("/Game/Pioneer/Environment/Props/Village/Stair_01/MI_Vil_Stair_01_A.MI_Vil_Stair_01_A", null),
                new("/Game/Pioneer/Environment/POI/FrozenTrail/Village/MI_FZT_Village_TrimWood_01_C.MI_FZT_Village_TrimWood_01_C", null)
            ),
            2),
        new(
            "DA_LootContainer_Res_Closet_02_Lid_02_A",
            "/Game/Pioneer/Environment/Props/Residential/Closet_02/DA_LootContainer_Res_Closet_02_Lid_02_A",
            "Socket.LootContainer.Residential.Closet02.Lid02",
            null,
            null,
            null,
            ImmutableArray.Create<EnvironmentPropsBatch5MaterialOverride>(
                new("/Game/Pioneer/Environment/POI/FrozenTrail/Village/MI_FZT_Village_TrimWood_01_B.MI_FZT_Village_TrimWood_01_B", null),
                new("/Game/Pioneer/Environment/POI/FrozenTrail/Village/MI_FZT_Village_TrimWood_01_A.MI_FZT_Village_TrimWood_01_A", null),
                new("/Game/Pioneer/Environment/Props/Village/Stair_01/MI_Vil_Stair_01_A.MI_Vil_Stair_01_A", null),
                new("/Game/Pioneer/Environment/POI/FrozenTrail/Village/MI_FZT_Village_TrimWood_01_C.MI_FZT_Village_TrimWood_01_C", null)
            ),
            2),
        new(
            "DA_LootContainer_Res_Closet_03_DoubleLid",
            "/Game/Pioneer/Environment/Props/Residential/Closet_03/DA_LootContainer_Res_Closet_03_DoubleLid",
            "Socket.LootContainer.Residential.Closet03.DoubleLid",
            null,
            null,
            1,
            ImmutableArray<EnvironmentPropsBatch5MaterialOverride>.Empty,
            2),
        new(
            "DA_LootContainer_Res_Closet_03_Lid_A",
            "/Game/Pioneer/Environment/Props/Residential/Closet_03/DA_LootContainer_Res_Closet_03_Lid_A",
            "Socket.LootContainer.Residential.Closet03.Lid01",
            null,
            null,
            1,
            ImmutableArray<EnvironmentPropsBatch5MaterialOverride>.Empty,
            2),
        new(
            "DA_LootContainer_Res_Closet_03_Lid_B",
            "/Game/Pioneer/Environment/Props/Residential/Closet_03/DA_LootContainer_Res_Closet_03_Lid_B",
            "Socket.LootContainer.Residential.Closet03.Lid02",
            null,
            null,
            1,
            ImmutableArray<EnvironmentPropsBatch5MaterialOverride>.Empty,
            2),
        new(
            "DA_LootContainer_ConsoleChestDrawer_01",
            "/Game/Pioneer/Environment/Props/Residential/ConsoleChest_01/DA_LootContainer_ConsoleChestDrawer_01",
            "Socket.LootContainer.Residential.ConsoleChest",
            null,
            null,
            null,
            ImmutableArray<EnvironmentPropsBatch5MaterialOverride>.Empty,
            2),
        new(
            "DA_LootContainer_Res_DrawerMedical_01_A",
            "/Game/Pioneer/Environment/Props/Residential/DrawerMedical_01/DA_LootContainer_Res_DrawerMedical_01_A",
            "Socket.LootContainer.Residential.DrawerMedical.lid1",
            null,
            null,
            null,
            ImmutableArray.Create<EnvironmentPropsBatch5MaterialOverride>(
                item: new("/Game/Pioneer/Environment/Props/Village/Stair_01/MI_Vil_Stair_01_A.MI_Vil_Stair_01_A", null)
            ),
            2),
        new(
            "DA_LootContainer_Res_Drawer_01_Shelf_A",
            "/Game/Pioneer/Environment/Props/Residential/Drawer_01/DA_LootContainer_Res_Drawer_01_Shelf_A",
            "Socket.LootContainer.Residential.Drawer.Drawer",
            null,
            null,
            null,
            ImmutableArray<EnvironmentPropsBatch5MaterialOverride>.Empty,
            2)
    );
}
