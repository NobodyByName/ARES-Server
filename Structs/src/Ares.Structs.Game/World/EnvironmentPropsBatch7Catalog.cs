using System.Collections.Immutable;

namespace Ares.Structs.Game.World;

/// <summary>
/// Material override entry in <c>MaterialOverrideContainerClasses</c>.
/// The inner <c>PropertyBag</c> value is undecoded and remains explicitly <c>null</c>.
/// </summary>
public sealed record EnvironmentPropsBatch7MaterialOverride(
    string MaterialPath,
    string? ContainerClasses);

/// <summary>
/// Verified cooked properties for an extracted loot container prop in <c>/Game/Pioneer/Environment/Props/</c> batch 7.
/// </summary>
public sealed record EnvironmentPropsBatch7LootContainerDefinition(
    string Name,
    string DataAssetPackage,
    string LootContainerTag,
    string? ContainerClasses,
    bool? IgnoreMaterialOverrides,
    int? MaxContainersPerGroup,
    ImmutableArray<EnvironmentPropsBatch7MaterialOverride> MaterialOverrideContainerClasses,
    int DevelopmentAvailability);

/// <summary>
/// Undecoded entry in <c>DA_BunkerSigns.SignData</c>.
/// Both inner <c>PropertyBag</c> payloads remain explicitly <c>null</c>.
/// </summary>
public sealed record EnvironmentPropsBatch7SignDataEntry(
    string? KeyPayload,
    string? ValuePayload);

/// <summary>
/// Extracted <c>DA_BunkerSigns</c> asset with 2 undecoded <c>SignData</c> entries.
/// </summary>
public sealed record EnvironmentPropsBatch7BunkerSignsDefinition(
    string Name,
    string DataAssetPackage,
    int SerialSize,
    ImmutableArray<EnvironmentPropsBatch7SignDataEntry> SignData);

/// <summary>
/// Extracted environment prop definitions (batch 7: 25 packages / 25 complete exports from
/// <c>/Game/Pioneer/Environment/Props/</c>; 33 remaining) from cooked Arc Raiders 2.3.0 (UE 5.7.4, CL1438640) assets.
/// Unresolved and undecoded fields remain explicitly <c>null</c>.
/// </summary>
public static class EnvironmentPropsBatch7Catalog
{
    /// <summary>All 24 decoded loot container prop assets in batch 7.</summary>
    public static ImmutableArray<EnvironmentPropsBatch7LootContainerDefinition> AllLootContainers { get; } = ImmutableArray.Create<EnvironmentPropsBatch7LootContainerDefinition>(
        new EnvironmentPropsBatch7LootContainerDefinition(
            "DA_LootContainer_SeedConsole_01_A",
            "/Game/Pioneer/Environment/Props/SeedVault/SeedConsole_01/DA_LootContainer_SeedConsole_01_A",
            "Socket.LootContainer.Nature.Seedvault.Console_01.Lid_01",
            null,
            null,
            3,
            ImmutableArray<EnvironmentPropsBatch7MaterialOverride>.Empty,
            2),
        new EnvironmentPropsBatch7LootContainerDefinition(
            "DA_LootContainer_ExodusTrain_Signals_Addon_Lid_02_A",
            "/Game/Pioneer/Environment/Props/Trains/ExodusTrain_LineAccessories/ExodusTrain_Signals_01/DA_LootContainer_ExodusTrain_Signals_Addon_Lid_02_A",
            "Socket.LootContainer.Electrical.Signals",
            null,
            null,
            null,
            ImmutableArray<EnvironmentPropsBatch7MaterialOverride>.Empty,
            2),
        new EnvironmentPropsBatch7LootContainerDefinition(
            "DA_LootContainer_Wrh_Computer_01_A",
            "/Game/Pioneer/Environment/Props/Warehouse/Computer_01/DA_LootContainer_Wrh_Computer_01_A",
            "Socket.LootContainer.Tech.Computer01.Screen",
            null,
            null,
            null,
            ImmutableArray.Create<EnvironmentPropsBatch7MaterialOverride>(
                item: new EnvironmentPropsBatch7MaterialOverride("/Game/Pioneer/Environment/Props/Warehouse/Computer_01/MI_Wrh_Computer_01_A_Black.MI_Wrh_Computer_01_A_Black", null)
            ),
            2),
        new EnvironmentPropsBatch7LootContainerDefinition(
            "DA_LootContainer_Wrh_Container_L_02_B",
            "/Game/Pioneer/Environment/Props/Warehouse/Container_L_02/DA_LootContainer_Wrh_Container_L_02_B",
            "Socket.LootContainer.Industrial.Wrh.ShippingCon.Drawer",
            null,
            true,
            null,
            ImmutableArray<EnvironmentPropsBatch7MaterialOverride>.Empty,
            2),
        new EnvironmentPropsBatch7LootContainerDefinition(
            "DA_LootContainer_Wrh_Desk_DrawerLarge",
            "/Game/Pioneer/Environment/Props/Warehouse/Desk_01/DA_LootContainer_Wrh_Desk_DrawerLarge",
            "Socket.LootContainer.Residential.Wrh.Desk.DrawerLarge",
            null,
            null,
            null,
            ImmutableArray.Create<EnvironmentPropsBatch7MaterialOverride>(
                item: new EnvironmentPropsBatch7MaterialOverride("/Game/Pioneer/Environment/Props/Warehouse/Desk_01/MI_Wrh_Desk_01_A_White.MI_Wrh_Desk_01_A_White", null)
            ),
            2),
        new EnvironmentPropsBatch7LootContainerDefinition(
            "DA_LootContainer_Wrh_Desk_DrawerSmall",
            "/Game/Pioneer/Environment/Props/Warehouse/Desk_01/DA_LootContainer_Wrh_Desk_DrawerSmall",
            "Socket.LootContainer.Residential.Wrh.Desk.DrawerSmall",
            null,
            null,
            null,
            ImmutableArray.Create<EnvironmentPropsBatch7MaterialOverride>(
                item: new EnvironmentPropsBatch7MaterialOverride("/Game/Pioneer/Environment/Props/Warehouse/Desk_01/MI_Wrh_Desk_01_A_White.MI_Wrh_Desk_01_A_White", null)
            ),
            2),
        new EnvironmentPropsBatch7LootContainerDefinition(
            "DA_LootContainer_Wrh_Drawers_01_A",
            "/Game/Pioneer/Environment/Props/Warehouse/Drawers_01/DA_LootContainer_Wrh_Drawers_01_A",
            "Socket.LootContainer.Commercial.Wrh.FilingCabinet.Drawer",
            null,
            null,
            null,
            ImmutableArray<EnvironmentPropsBatch7MaterialOverride>.Empty,
            2),
        new EnvironmentPropsBatch7LootContainerDefinition(
            "DA_LootContainer_IndustrialContainer_Lid_01_A",
            "/Game/Pioneer/Environment/Props/Warehouse/IndustrialContainer_01/DA_LootContainer_IndustrialContainer_Lid_01_A",
            "Socket.LootContainer.Industrial.Wrh.IndustrialContainer.Lid",
            null,
            null,
            null,
            ImmutableArray<EnvironmentPropsBatch7MaterialOverride>.Empty,
            2),
        new EnvironmentPropsBatch7LootContainerDefinition(
            "DA_LootContainer_IndustrialContainerLid_02_A",
            "/Game/Pioneer/Environment/Props/Warehouse/IndustrialContainer_02/DA_LootContainer_IndustrialContainerLid_02_A",
            "Socket.LootContainer.Industrial.Wrh.IndustrialContainer02.Lid",
            null,
            null,
            null,
            ImmutableArray<EnvironmentPropsBatch7MaterialOverride>.Empty,
            2),
        new EnvironmentPropsBatch7LootContainerDefinition(
            "DA_LootContainer_Wrh_Machine_M_02_DoorLeft",
            "/Game/Pioneer/Environment/Props/Warehouse/Machine_M_02/DA_LootContainer_Wrh_Machine_M_02_DoorLeft",
            "Socket.LootContainer.Mechanical.PressureMonitor.DoorLeft",
            null,
            null,
            null,
            ImmutableArray.Create<EnvironmentPropsBatch7MaterialOverride>(
                new EnvironmentPropsBatch7MaterialOverride("/Game/Pioneer/Environment/Props/Warehouse/Machine_M_02/MI_Wrh_Machine_M_02_A_Green_B.MI_Wrh_Machine_M_02_A_Green_B", null),
                new EnvironmentPropsBatch7MaterialOverride("/Game/Pioneer/Environment/Props/Warehouse/Machine_M_02/MI_Wrh_Machine_M_02_Snow.MI_Wrh_Machine_M_02_Snow", null)
            ),
            2),
        new EnvironmentPropsBatch7LootContainerDefinition(
            "DA_LootContainer_Wrh_Machine_M_02_DoorRight",
            "/Game/Pioneer/Environment/Props/Warehouse/Machine_M_02/DA_LootContainer_Wrh_Machine_M_02_DoorRight",
            "Socket.LootContainer.Mechanical.PressureMonitor.DoorRight",
            null,
            null,
            null,
            ImmutableArray.Create<EnvironmentPropsBatch7MaterialOverride>(
                new EnvironmentPropsBatch7MaterialOverride("/Game/Pioneer/Environment/Props/Warehouse/Machine_M_02/MI_Wrh_Machine_M_02_A_Green_B.MI_Wrh_Machine_M_02_A_Green_B", null),
                new EnvironmentPropsBatch7MaterialOverride("/Game/Pioneer/Environment/Props/Warehouse/Machine_M_02/MI_Wrh_Machine_M_02_Snow.MI_Wrh_Machine_M_02_Snow", null)
            ),
            2),
        new EnvironmentPropsBatch7LootContainerDefinition(
            "DA_LootContainer_Wrh_TrailerCompressor_M_01_A",
            "/Game/Pioneer/Environment/Props/Warehouse/TrailerCompressor_M_01/DA_LootContainer_Wrh_TrailerCompressor_M_01_A",
            "Socket.LootContainer.Mechanical.CompressorTrailer",
            null,
            null,
            null,
            ImmutableArray.Create<EnvironmentPropsBatch7MaterialOverride>(
                new EnvironmentPropsBatch7MaterialOverride("/Game/Pioneer/Environment/Props/Warehouse/TrailerCompressor_M_01/MI_Wrh_TrailerCompressor_M_01_A_Black.MI_Wrh_TrailerCompressor_M_01_A_Black", null),
                new EnvironmentPropsBatch7MaterialOverride("/Game/Pioneer/Environment/Props/Warehouse/TrailerCompressor_M_01/MI_Wrh_TrailerCompressor_M_01_A_Red.MI_Wrh_TrailerCompressor_M_01_A_Red", null),
                new EnvironmentPropsBatch7MaterialOverride("/Game/Pioneer/Environment/Props/Warehouse/TrailerCompressor_M_01/MI_Wrh_TrailerCompressor_M_01_A_White.MI_Wrh_TrailerCompressor_M_01_A_White", null),
                new EnvironmentPropsBatch7MaterialOverride("/Game/Pioneer/Environment/Props/Warehouse/TrailerCompressor_M_01/MI_FZT_Wrh_TrailerCompressor_M_01_A_Red.MI_FZT_Wrh_TrailerCompressor_M_01_A_Red", null)
            ),
            2),
        new EnvironmentPropsBatch7LootContainerDefinition(
            "DA_LootContainer_Wrh_TrolleyTools_01_A",
            "/Game/Pioneer/Environment/Props/Warehouse/TrolleyTools_01/DA_LootContainer_Wrh_TrolleyTools_01_A",
            "Socket.LootContainer.Industrial.Wrh.ToolTrolley.Tray",
            null,
            null,
            null,
            ImmutableArray.Create<EnvironmentPropsBatch7MaterialOverride>(
                new EnvironmentPropsBatch7MaterialOverride("/Game/Pioneer/Environment/Props/Warehouse/TrolleyTools_01/MI_Wrh_TrolleyTools_01_A_Blue.MI_Wrh_TrolleyTools_01_A_Blue", null),
                new EnvironmentPropsBatch7MaterialOverride("/Game/Pioneer/Environment/Props/Warehouse/TrolleyTools_01/MI_Wrh_TrolleyTools_01_A_Yellow.MI_Wrh_TrolleyTools_01_A_Yellow", null),
                new EnvironmentPropsBatch7MaterialOverride("/Game/Pioneer/Environment/Props/Warehouse/TrolleyTools_01/MI_Wrh_TrolleyTools_01_A_MCP_Assembly_Yellow_01_A.MI_Wrh_TrolleyTools_01_A_MCP_Assembly_Yellow_01_A", null),
                new EnvironmentPropsBatch7MaterialOverride("/Game/Pioneer/Environment/Props/Warehouse/TrolleyTools_01/MI_FZT_Wrh_TrolleyTools_01_A_Red.MI_FZT_Wrh_TrolleyTools_01_A_Red", null)
            ),
            2),
        new EnvironmentPropsBatch7LootContainerDefinition(
            "DA_LootContainer_Wrh_WallAdd_M_02_A",
            "/Game/Pioneer/Environment/Props/Warehouse/WallAdd_M_02/DA_LootContainer_Wrh_WallAdd_M_02_A",
            "Socket.LootContainer.Electrical.ButtonPanel",
            null,
            null,
            null,
            ImmutableArray.Create<EnvironmentPropsBatch7MaterialOverride>(
                item: new EnvironmentPropsBatch7MaterialOverride("/Game/Pioneer/Environment/Props/Warehouse/WallAdd_M_02/MI_FZT_Wrh_WallAdd_M_02_A.MI_FZT_Wrh_WallAdd_M_02_A", null)
            ),
            2),
        new EnvironmentPropsBatch7LootContainerDefinition(
            "DA_LootContainer_Wrh_WallAdd_S_01_A_PanelLarge",
            "/Game/Pioneer/Environment/Props/Warehouse/WallAdd_S_01/DA_LootContainer_Wrh_WallAdd_S_01_A_PanelLarge",
            "Socket.LootContainer.Electrical.Fusebox.PanelLarge",
            null,
            null,
            null,
            ImmutableArray.Create<EnvironmentPropsBatch7MaterialOverride>(
                item: new EnvironmentPropsBatch7MaterialOverride("/Game/Pioneer/Environment/Props/Warehouse/WallAdd_S_01/MI_FZT_Wrh_WallAdd_S_01_A.MI_FZT_Wrh_WallAdd_S_01_A", null)
            ),
            2),
        new EnvironmentPropsBatch7LootContainerDefinition(
            "DA_LootContainer_Wrh_WallAdd_S_01_A_PanelSmall",
            "/Game/Pioneer/Environment/Props/Warehouse/WallAdd_S_01/DA_LootContainer_Wrh_WallAdd_S_01_A_PanelSmall",
            "Socket.LootContainer.Electrical.Fusebox.PanelSmall",
            null,
            null,
            null,
            ImmutableArray.Create<EnvironmentPropsBatch7MaterialOverride>(
                item: new EnvironmentPropsBatch7MaterialOverride("/Game/Pioneer/Environment/Props/Warehouse/WallAdd_S_01/MI_FZT_Wrh_WallAdd_S_01_A.MI_FZT_Wrh_WallAdd_S_01_A", null)
            ),
            2),
        new EnvironmentPropsBatch7LootContainerDefinition(
            "DA_LootContainer_AirCompressor_01_A",
            "/Game/Pioneer/Environment/Props/_Generic/AirCompressor_01/DA_LootContainer_AirCompressor_01_A",
            "Socket.LootContainer.Mechanical.AirCompressor",
            null,
            true,
            null,
            ImmutableArray<EnvironmentPropsBatch7MaterialOverride>.Empty,
            2),
        new EnvironmentPropsBatch7LootContainerDefinition(
            "DA_LootContainer_AnalogDisplay_01_A",
            "/Game/Pioneer/Environment/Props/_Generic/AnalogDisplay_01/DA_LootContainer_AnalogDisplay_01_A",
            "Socket.LootContainer.Tech.AnalogDisplay",
            null,
            true,
            null,
            ImmutableArray<EnvironmentPropsBatch7MaterialOverride>.Empty,
            2),
        new EnvironmentPropsBatch7LootContainerDefinition(
            "DA_LootContainer_AntennaSet_01_Lid_01_A",
            "/Game/Pioneer/Environment/Props/_Generic/AntennaSet_01/DA_LootContainer_AntennaSet_01_Lid_01_A",
            "Socket.LootContainer.Electrical.AntennaSet.Lid1",
            null,
            null,
            null,
            ImmutableArray<EnvironmentPropsBatch7MaterialOverride>.Empty,
            2),
        new EnvironmentPropsBatch7LootContainerDefinition(
            "DA_LootContainer_BirdNest_A",
            "/Game/Pioneer/Environment/Props/_Generic/BirdNest_01/DA_LootContainer_BirdNest_A",
            "Socket.LootContainer.Nature.BirdNest.A",
            null,
            null,
            null,
            ImmutableArray<EnvironmentPropsBatch7MaterialOverride>.Empty,
            2),
        new EnvironmentPropsBatch7LootContainerDefinition(
            "DA_LootContainer_BirdNest_B",
            "/Game/Pioneer/Environment/Props/_Generic/BirdNest_01/DA_LootContainer_BirdNest_B",
            "Socket.LootContainer.Nature.BirdNest.B",
            null,
            null,
            null,
            ImmutableArray<EnvironmentPropsBatch7MaterialOverride>.Empty,
            2),
        new EnvironmentPropsBatch7LootContainerDefinition(
            "DA_LootContainer_BirdNest_C",
            "/Game/Pioneer/Environment/Props/_Generic/BirdNest_01/DA_LootContainer_BirdNest_C",
            "Socket.LootContainer.Nature.BirdNest.C",
            null,
            null,
            null,
            ImmutableArray<EnvironmentPropsBatch7MaterialOverride>.Empty,
            2),
        new EnvironmentPropsBatch7LootContainerDefinition(
            "DA_LootContainer_BroadcastCamera_01_A",
            "/Game/Pioneer/Environment/Props/_Generic/BroadcastCamera_01/DA_LootContainer_BroadcastCamera_01_A",
            "Socket.LootContainer.Electrical.BroadcastCamera.Lid01",
            null,
            null,
            null,
            ImmutableArray<EnvironmentPropsBatch7MaterialOverride>.Empty,
            2),
        new EnvironmentPropsBatch7LootContainerDefinition(
            "DA_LootContainer_Bus_01_Lid_01",
            "/Game/Pioneer/Environment/Props/_Generic/Bus_01/DA_LootContainer_Bus_01_Lid_01",
            "Socket.LootContainer.Mechanical.Bus.Lid1",
            null,
            true,
            null,
            ImmutableArray<EnvironmentPropsBatch7MaterialOverride>.Empty,
            2)
    );

    /// <summary>Extracted <c>DA_BunkerSigns</c> asset with 2 undecoded <c>SignData</c> entries left explicitly <c>null</c>.</summary>
    public static EnvironmentPropsBatch7BunkerSignsDefinition BunkerSigns { get; } = new(
        "DA_BunkerSigns",
        "/Game/Pioneer/Environment/Props/_Generic/BunkerIntro_01/DA_BunkerSigns",
        100,
        ImmutableArray.Create<EnvironmentPropsBatch7SignDataEntry>(
            new EnvironmentPropsBatch7SignDataEntry(null, null),
            new EnvironmentPropsBatch7SignDataEntry(null, null)));
}
