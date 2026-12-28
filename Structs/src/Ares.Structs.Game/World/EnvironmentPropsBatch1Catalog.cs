using System.Collections.Immutable;

namespace Ares.Structs.Game.World;

/// <summary>
/// Material override entry in <c>MaterialOverrideContainerClasses</c>.
/// The inner <c>PropertyBag</c> value is undecoded and remains explicitly <c>null</c>.
/// </summary>
public sealed record EnvironmentPropMaterialOverrideDefinition(
    string MaterialPath,
    string? ContainerClasses);

/// <summary>
/// Verified cooked properties for an extracted loot container prop in <c>/Game/Pioneer/Environment/Props/</c> batch 1.
/// Unresolved <c>ContainerClasses</c> import references, undecoded <c>PropertyBag</c> values, and absent optional fields
/// remain explicitly <c>null</c>.
/// </summary>
public sealed record EnvironmentPropLootContainerDefinition(
    string Name,
    string DataAssetPackage,
    string LootContainerTag,
    string? ContainerClasses,
    bool? IgnoreMaterialOverrides,
    int? MaxContainersPerGroup,
    ImmutableArray<EnvironmentPropMaterialOverrideDefinition> MaterialOverrideContainerClasses,
    int DevelopmentAvailability);

/// <summary>
/// Extracted environment prop loot container definitions (batch 1: 25 packages / 25 complete exports from
/// <c>/Game/Pioneer/Environment/Props/</c>) from cooked Arc Raiders 2.3.0 (UE 5.7.4, CL1438640) assets.
/// Unresolved and undecoded fields remain explicitly <c>null</c>.
/// </summary>
public static class EnvironmentPropsBatch1Catalog
{
    /// <summary>All 25 decoded loot container prop assets in batch 1.</summary>
    public static ImmutableArray<EnvironmentPropLootContainerDefinition> AllLootContainers { get; } = ImmutableArray.Create<EnvironmentPropLootContainerDefinition>(
        new EnvironmentPropLootContainerDefinition(
            "DA_LootContainer_Freezer_01",
            "/Game/Pioneer/Environment/Props/Cafeteria/Freezer_01/DA_LootContainer_Freezer_01",
            "Socket.LootContainer.Residential.Freezer01",
            null,
            null,
            null,
            ImmutableArray<EnvironmentPropMaterialOverrideDefinition>.Empty,
            2),
        new EnvironmentPropLootContainerDefinition(
            "DA_LootContainer_Cmr_CashRegister_01_Lid_01_A",
            "/Game/Pioneer/Environment/Props/Commercial/CashRegister_01/DA_LootContainer_Cmr_CashRegister_01_Lid_01_A",
            "Socket.LootContainer.Commercial.CashRegister",
            null,
            null,
            null,
            ImmutableArray<EnvironmentPropMaterialOverrideDefinition>.Empty,
            2),
        new EnvironmentPropLootContainerDefinition(
            "DA_LootContainer_Cmr_CoffeeMachine_01_A",
            "/Game/Pioneer/Environment/Props/Commercial/CoffeeMachine_01/DA_LootContainer_Cmr_CoffeeMachine_01_A",
            "Socket.LootContainer.Electrical.CoffeeMachine01",
            null,
            null,
            null,
            ImmutableArray.Create<EnvironmentPropMaterialOverrideDefinition>(
                item: new EnvironmentPropMaterialOverrideDefinition(
                    "/Game/Pioneer/Environment/Props/Commercial/CoffeeMachine_01/MI_FZT_Cmr_CoffeeMachine_01_A_01.MI_FZT_Cmr_CoffeeMachine_01_A_01",
                    null)),
            2),
        new EnvironmentPropLootContainerDefinition(
            "DA_LootContainer_Cmr_CupboardCafe_01_Drawer_01_A",
            "/Game/Pioneer/Environment/Props/Commercial/CupboardCafe_01/DA_LootContainer_Cmr_CupboardCafe_01_Drawer_01_A",
            "Socket.LootContainer.Commercial.CupboardCafe.DrawerA",
            null,
            true,
            1,
            ImmutableArray<EnvironmentPropMaterialOverrideDefinition>.Empty,
            2),
        new EnvironmentPropLootContainerDefinition(
            "DA_LootContainer_Cmr_CupboardCafe_01_Drawer_02_A",
            "/Game/Pioneer/Environment/Props/Commercial/CupboardCafe_01/DA_LootContainer_Cmr_CupboardCafe_01_Drawer_02_A",
            "Socket.LootContainer.Commercial.CupboardCafe.DrawerB",
            null,
            true,
            1,
            ImmutableArray<EnvironmentPropMaterialOverrideDefinition>.Empty,
            2),
        new EnvironmentPropLootContainerDefinition(
            "DA_LootContainer_Cmr_Freezer_01_Lid_01_A",
            "/Game/Pioneer/Environment/Props/Commercial/Freezer_01/DA_LootContainer_Cmr_Freezer_01_Lid_01_A",
            "Socket.LootContainer.Commercial.Freezer",
            null,
            null,
            null,
            ImmutableArray.Create<EnvironmentPropMaterialOverrideDefinition>(
                item: new EnvironmentPropMaterialOverrideDefinition(
                    "/Game/Pioneer/Environment/Props/Commercial/Freezer_01/MI_FZT_Cmr_Freezer_01_A.MI_FZT_Cmr_Freezer_01_A",
                    null)),
            2),
        new EnvironmentPropLootContainerDefinition(
            "DA_LootContainer_Cmr_Fridge_L_01_Lid_01_A",
            "/Game/Pioneer/Environment/Props/Commercial/Fridge_L_01/DA_LootContainer_Cmr_Fridge_L_01_Lid_01_A",
            "Socket.LootContainer.Commercial.Fridge",
            null,
            true,
            null,
            ImmutableArray<EnvironmentPropMaterialOverrideDefinition>.Empty,
            2),
        new EnvironmentPropLootContainerDefinition(
            "DA_LootContainer_InformationTerminal_01_Lid_01_A",
            "/Game/Pioneer/Environment/Props/Commercial/InformationTerminal_01/DA_LootContainer_InformationTerminal_01_Lid_01_A",
            "Socket.LootContainer.Tech.InformationTerminal",
            null,
            true,
            null,
            ImmutableArray<EnvironmentPropMaterialOverrideDefinition>.Empty,
            2),
        new EnvironmentPropLootContainerDefinition(
            "DA_LootContainer_LargeTicketBooth_Lid",
            "/Game/Pioneer/Environment/Props/Commercial/LargeTicketBooth_01/DA_LootContainer_LargeTicketBooth_Lid",
            "Socket.LootContainer.Electrical.LargeTicketBooth",
            null,
            null,
            null,
            ImmutableArray<EnvironmentPropMaterialOverrideDefinition>.Empty,
            2),
        new EnvironmentPropLootContainerDefinition(
            "DA_LootContainer_PhoneBoothLid",
            "/Game/Pioneer/Environment/Props/Commercial/PhoneBooth_01/DA_LootContainer_PhoneBoothLid",
            "Socket.LootContainer.Electrical.PhoneBooth",
            null,
            null,
            null,
            ImmutableArray<EnvironmentPropMaterialOverrideDefinition>.Empty,
            2),
        new EnvironmentPropLootContainerDefinition(
            "DA_LootContainer_Shrub_03_H",
            "/Game/Pioneer/Environment/Props/Commercial/Planters/DA_LootContainer_Shrub_03_H",
            "Socket.LootContainer.Nature.Planter.Cmr",
            null,
            true,
            null,
            ImmutableArray<EnvironmentPropMaterialOverrideDefinition>.Empty,
            2),
        new EnvironmentPropLootContainerDefinition(
            "DA_LootContainer_Cmr_Shelf_03_Drawer_C",
            "/Game/Pioneer/Environment/Props/Commercial/Shelf_03/DA_LootContainer_Cmr_Shelf_03_Drawer_C",
            "Socket.LootContainer.Commercial.Shelf03",
            null,
            true,
            null,
            ImmutableArray<EnvironmentPropMaterialOverrideDefinition>.Empty,
            2),
        new EnvironmentPropLootContainerDefinition(
            "DA_LootContainer_StackingBox_01_A",
            "/Game/Pioneer/Environment/Props/Commercial/StackingBoxes/DA_LootContainer_StackingBox_01_A",
            "Socket.LootContainer.Commercial.StackingBox",
            null,
            true,
            null,
            ImmutableArray<EnvironmentPropMaterialOverrideDefinition>.Empty,
            2),
        new EnvironmentPropLootContainerDefinition(
            "DA_LootContainer_StackingBox_Lid_01_A",
            "/Game/Pioneer/Environment/Props/Commercial/StackingBoxes/DA_LootContainer_StackingBox_Lid_01_A",
            "Socket.LootContainer.Commercial.StackingBox.Lid",
            null,
            true,
            null,
            ImmutableArray<EnvironmentPropMaterialOverrideDefinition>.Empty,
            2),
        new EnvironmentPropLootContainerDefinition(
            "DA_LootContainer_StackingBox_Lid_01_B",
            "/Game/Pioneer/Environment/Props/Commercial/StackingBoxes/DA_LootContainer_StackingBox_Lid_01_B",
            "Socket.LootContainer.Commercial.StackingBox.Lid2",
            null,
            true,
            null,
            ImmutableArray<EnvironmentPropMaterialOverrideDefinition>.Empty,
            2),
        new EnvironmentPropLootContainerDefinition(
            "DA_LootContainer_StackingBox_Lid_01_C",
            "/Game/Pioneer/Environment/Props/Commercial/StackingBoxes/DA_LootContainer_StackingBox_Lid_01_C",
            "Socket.LootContainer.Commercial.StackingBox.Lid3",
            null,
            true,
            null,
            ImmutableArray<EnvironmentPropMaterialOverrideDefinition>.Empty,
            2),
        new EnvironmentPropLootContainerDefinition(
            "DA_LootContainer_TrashBin_A_01",
            "/Game/Pioneer/Environment/Props/Commercial/TrashBin_01/DA_LootContainer_TrashBin_A_01",
            "Socket.LootContainer.Commercial.TrashBin.LidA",
            null,
            null,
            null,
            ImmutableArray<EnvironmentPropMaterialOverrideDefinition>.Empty,
            2),
        new EnvironmentPropLootContainerDefinition(
            "DA_LootContainer_VendingMachineDoor",
            "/Game/Pioneer/Environment/Props/Commercial/VendingMachine_01/DA_LootContainer_VendingMachineDoor",
            "Socket.LootContainer.Electrical.VendingMachine.Door",
            null,
            null,
            null,
            ImmutableArray.Create<EnvironmentPropMaterialOverrideDefinition>(
                item: new EnvironmentPropMaterialOverrideDefinition(
                    "/Game/Pioneer/Environment/Props/Commercial/VendingMachine_01/MI_FZT_VendingMachine_01.MI_FZT_VendingMachine_01",
                    null)),
            2),
        new EnvironmentPropLootContainerDefinition(
            "DA_LootContainer_Cmr_WallAdd_01_A_Lid_01",
            "/Game/Pioneer/Environment/Props/Commercial/WallAdd_01/DA_LootContainer_Cmr_WallAdd_01_A_Lid_01",
            "Socket.LootContainer.Electrical.Cmr.WallAdd_01.Lid_01",
            null,
            null,
            null,
            ImmutableArray<EnvironmentPropMaterialOverrideDefinition>.Empty,
            2),
        new EnvironmentPropLootContainerDefinition(
            "DA_LootContainer_Cmr_WallAdd_01_A_Lid_02",
            "/Game/Pioneer/Environment/Props/Commercial/WallAdd_01/DA_LootContainer_Cmr_WallAdd_01_A_Lid_02",
            "Socket.LootContainer.Electrical.Cmr.WallAdd_01.Lid_02",
            null,
            null,
            null,
            ImmutableArray<EnvironmentPropMaterialOverrideDefinition>.Empty,
            2),
        new EnvironmentPropLootContainerDefinition(
            "DA_LootContainer_Cmr_WallAdd_03_A_Lid_01",
            "/Game/Pioneer/Environment/Props/Commercial/WallAdd_03/DA_LootContainer_Cmr_WallAdd_03_A_Lid_01",
            "Socket.LootContainer.Electrical.Cmr.WallAdd_03.Lid_01",
            null,
            null,
            null,
            ImmutableArray<EnvironmentPropMaterialOverrideDefinition>.Empty,
            2),
        new EnvironmentPropLootContainerDefinition(
            "DA_LootContainer_Coms_Console_02_A",
            "/Game/Pioneer/Environment/Props/Communications/Console_02/DA_LootContainer_Coms_Console_02_A",
            "Socket.LootContainer.Tech.Coms.Console_02.Lid_01",
            null,
            null,
            1,
            ImmutableArray<EnvironmentPropMaterialOverrideDefinition>.Empty,
            2),
        new EnvironmentPropLootContainerDefinition(
            "DA_LootContainer_Coms_Console_03_A",
            "/Game/Pioneer/Environment/Props/Communications/Console_03/DA_LootContainer_Coms_Console_03_A",
            "Socket.LootContainer.Tech.Coms.Console_03.Lid_01",
            null,
            null,
            null,
            ImmutableArray<EnvironmentPropMaterialOverrideDefinition>.Empty,
            2),
        new EnvironmentPropLootContainerDefinition(
            "DA_LootContainer_Coms_Servers_01_A",
            "/Game/Pioneer/Environment/Props/Communications/Servers_01/DA_LootContainer_Coms_Servers_01_A",
            "Socket.LootContainer.Tech.Coms.Server_01.Rack_01",
            null,
            null,
            null,
            ImmutableArray<EnvironmentPropMaterialOverrideDefinition>.Empty,
            2),
        new EnvironmentPropLootContainerDefinition(
            "DA_LootContainer_Coms_Servers_02_A",
            "/Game/Pioneer/Environment/Props/Communications/Servers_02/DA_LootContainer_Coms_Servers_02_A",
            "Socket.LootContainer.Tech.Coms.Servers_02.Rack_01",
            null,
            null,
            1,
            ImmutableArray<EnvironmentPropMaterialOverrideDefinition>.Empty,
            2)
    );
}
