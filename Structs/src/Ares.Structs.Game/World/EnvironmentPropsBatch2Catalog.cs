using System.Collections.Immutable;

namespace Ares.Structs.Game.World;

/// <summary>
/// Material override entry in <c>MaterialOverrideContainerClasses</c>.
/// The inner <c>PropertyBag</c> value is undecoded and remains explicitly <c>null</c>.
/// </summary>
public sealed record EnvironmentPropsBatch2MaterialOverride(
    string MaterialPath,
    string? ContainerClasses);

/// <summary>
/// Verified cooked properties for an extracted loot container prop in <c>/Game/Pioneer/Environment/Props/</c> batch 2.
/// </summary>
public sealed record EnvironmentPropsBatch2LootContainerDefinition(
    string Name,
    string DataAssetPackage,
    string LootContainerTag,
    string? ContainerClasses,
    bool? IgnoreMaterialOverrides,
    int? MaxContainersPerGroup,
    ImmutableArray<EnvironmentPropsBatch2MaterialOverride> MaterialOverrideContainerClasses,
    int DevelopmentAvailability);

/// <summary>
/// Verified cooked properties for a <c>DA_Persistence_Workshop*</c> asset in batch 2.
/// </summary>
public sealed record EnvironmentPropsBatch2PersistenceDefinition(
    string Name,
    string DataAssetPackage,
    string IdentifierTag,
    int AssetId);

/// <summary>
/// Verified scene fog entry in <c>DA_VoidSpaceBackgroundSettings.SceneFogSettings</c>.
/// </summary>
public sealed record EnvironmentPropsBatch2SceneFogSetting(
    string SceneTag,
    bool ApplyOffset);

/// <summary>
/// Verified cooked properties for <c>DA_VoidSpaceBackgroundSettings</c>. Unresolved <c>BackdropClass</c> refs
/// and undecoded <c>BackdropSettings</c> entries remain explicitly <c>null</c>.
/// </summary>
public sealed record EnvironmentPropsBatch2VoidSpaceSettingsDefinition(
    string Name,
    string DataAssetPackage,
    string? DefaultBackdropClass,
    ImmutableArray<double> DefaultLightColor,
    int BackdropSettingsCount,
    string? BackdropSettingsData,
    ImmutableArray<EnvironmentPropsBatch2SceneFogSetting> SceneFogSettings,
    ImmutableArray<string> ScreensWithGroundFog);

/// <summary>
/// Extracted environment prop definitions (batch 2: 25 packages / 25 complete exports from
/// <c>/Game/Pioneer/Environment/Props/</c>) from cooked Arc Raiders 2.3.0 (UE 5.7.4, CL1438640) assets.
/// Unresolved and undecoded fields remain explicitly <c>null</c>.
/// </summary>
public static class EnvironmentPropsBatch2Catalog
{
    /// <summary>All 19 decoded loot container prop assets in batch 2 (preserving verbatim <c>Antenaa</c> spelling).</summary>
    public static ImmutableArray<EnvironmentPropsBatch2LootContainerDefinition> AllLootContainers { get; } = ImmutableArray.Create<EnvironmentPropsBatch2LootContainerDefinition>(
        new EnvironmentPropsBatch2LootContainerDefinition(
            "DA_LootContainer_WheelBarrow_01",
            "/Game/Pioneer/Environment/Props/Construction/Wheelbarrow_01/DA_LootContainer_WheelBarrow_01",
            "Socket.LootContainer.Industrial.Wheelbarrow01",
            null,
            null,
            null,
            ImmutableArray<EnvironmentPropsBatch2MaterialOverride>.Empty,
            2),
        new EnvironmentPropsBatch2LootContainerDefinition(
            "DA_LootContainer_CUL_MuseumCrate_01_A",
            "/Game/Pioneer/Environment/Props/CulturalArchives/MuseumCrate_01/DA_LootContainer_CUL_MuseumCrate_01_A",
            "Socket.LootContainer.OldWorld.MuseumCrate_01.Lid_01",
            null,
            null,
            1,
            ImmutableArray<EnvironmentPropsBatch2MaterialOverride>.Empty,
            2),
        new EnvironmentPropsBatch2LootContainerDefinition(
            "DA_LootContainer_CUL_MuseumCrate_02_A",
            "/Game/Pioneer/Environment/Props/CulturalArchives/MuseumCrate_02/DA_LootContainer_CUL_MuseumCrate_02_A",
            "Socket.LootContainer.OldWorld.MuseumCrate_02.Lid_01",
            null,
            null,
            null,
            ImmutableArray<EnvironmentPropsBatch2MaterialOverride>.Empty,
            2),
        new EnvironmentPropsBatch2LootContainerDefinition(
            "DA_LootContainer_OldMovieProjectorLid_01_A",
            "/Game/Pioneer/Environment/Props/CulturalArchives/OldMovieProjector_01/DA_LootContainer_OldMovieProjectorLid_01_A",
            "Socket.LootContainer.Electrical.OldMovieProjector",
            null,
            null,
            null,
            ImmutableArray<EnvironmentPropsBatch2MaterialOverride>.Empty,
            2),
        new EnvironmentPropsBatch2LootContainerDefinition(
            "DA_LootContainer_StudyDesk_A",
            "/Game/Pioneer/Environment/Props/CulturalArchives/StudyDesk_01/DA_LootContainer_StudyDesk_A",
            "Socket.LootContainer.OldWorld.StudyDesk.Lid_01",
            null,
            true,
            1,
            ImmutableArray<EnvironmentPropsBatch2MaterialOverride>.Empty,
            2),
        new EnvironmentPropsBatch2LootContainerDefinition(
            "DA_LootContainer_StudyDesk_B",
            "/Game/Pioneer/Environment/Props/CulturalArchives/StudyDesk_01/DA_LootContainer_StudyDesk_B",
            "Socket.LootContainer.OldWorld.StudyDesk.Lid_02",
            null,
            true,
            1,
            ImmutableArray<EnvironmentPropsBatch2MaterialOverride>.Empty,
            2),
        new EnvironmentPropsBatch2LootContainerDefinition(
            "DA_LootContainer_StudyDesk_C",
            "/Game/Pioneer/Environment/Props/CulturalArchives/StudyDesk_01/DA_LootContainer_StudyDesk_C",
            "Socket.LootContainer.OldWorld.StudyDesk.Lid_03",
            null,
            true,
            1,
            ImmutableArray<EnvironmentPropsBatch2MaterialOverride>.Empty,
            2),
        new EnvironmentPropsBatch2LootContainerDefinition(
            "DA_LootContainer_StudyDesk_D",
            "/Game/Pioneer/Environment/Props/CulturalArchives/StudyDesk_01/DA_LootContainer_StudyDesk_D",
            "Socket.LootContainer.OldWorld.StudyDesk.Lid_04",
            null,
            true,
            1,
            ImmutableArray<EnvironmentPropsBatch2MaterialOverride>.Empty,
            2),
        new EnvironmentPropsBatch2LootContainerDefinition(
            "DA_LootContainer_Fertilizer",
            "/Game/Pioneer/Environment/Props/Dam/Planter_01/DA_LootContainer_Fertilizer",
            "Socket.LootContainer.Nature.Fertilizer",
            null,
            null,
            null,
            ImmutableArray<EnvironmentPropsBatch2MaterialOverride>.Empty,
            2),
        new EnvironmentPropsBatch2LootContainerDefinition(
            "DA_LootContainer_Moss",
            "/Game/Pioneer/Environment/Props/Dam/WaterTank_01/DA_LootContainer_Moss",
            "Socket.LootContainer.Nature.WaterTank",
            null,
            null,
            null,
            ImmutableArray<EnvironmentPropsBatch2MaterialOverride>.Empty,
            2),
        new EnvironmentPropsBatch2LootContainerDefinition(
            "DA_LootContainer_Antenaa_XL_01_Lid_01_A",
            "/Game/Pioneer/Environment/Props/Government/Antenna_XL_01/DA_LootContainer_Antenaa_XL_01_Lid_01_A",
            "Socket.LootContainer.Electrical.AntennaXL.Lid01",
            null,
            null,
            null,
            ImmutableArray<EnvironmentPropsBatch2MaterialOverride>.Empty,
            2),
        new EnvironmentPropsBatch2LootContainerDefinition(
            "DA_LootContainer_Antenaa_XL_01_Lid_02_A",
            "/Game/Pioneer/Environment/Props/Government/Antenna_XL_01/DA_LootContainer_Antenaa_XL_01_Lid_02_A",
            "Socket.LootContainer.Electrical.AntennaXL.Lid02",
            null,
            null,
            null,
            ImmutableArray<EnvironmentPropsBatch2MaterialOverride>.Empty,
            2),
        new EnvironmentPropsBatch2LootContainerDefinition(
            "DA_LootContainer_Gvt_BinTrash_01_A",
            "/Game/Pioneer/Environment/Props/Government/BinTrash_01/DA_LootContainer_Gvt_BinTrash_01_A",
            "Socket.LootContainer.Commercial.Gvt.Trashbin",
            null,
            null,
            null,
            ImmutableArray.Create<EnvironmentPropsBatch2MaterialOverride>(
                new EnvironmentPropsBatch2MaterialOverride("/Game/Pioneer/Environment/Props/Government/BinTrash_01/MI_Gvt_BinTrash_01_C.MI_Gvt_BinTrash_01_C", null),
                new EnvironmentPropsBatch2MaterialOverride("/Game/Pioneer/Environment/Props/Government/BinTrash_01/MI_FZT_Gvt_BinTrash_01_A.MI_FZT_Gvt_BinTrash_01_A", null)),
            2),
        new EnvironmentPropsBatch2LootContainerDefinition(
            "DA_LootContainer_Gvt_CenterBench_M_01_A",
            "/Game/Pioneer/Environment/Props/Government/CenterBench_M_01/DA_LootContainer_Gvt_CenterBench_M_01_A",
            "Socket.LootContainer.Commercial.Centerbench.Drawers",
            null,
            null,
            null,
            ImmutableArray<EnvironmentPropsBatch2MaterialOverride>.Empty,
            2),
        new EnvironmentPropsBatch2LootContainerDefinition(
            "DA_LootContainer_Gvt_Computer_01_A",
            "/Game/Pioneer/Environment/Props/Government/Computer_01/DA_LootContainer_Gvt_Computer_01_A",
            "Socket.LootContainer.Tech.Computer02.Screen",
            null,
            null,
            null,
            ImmutableArray<EnvironmentPropsBatch2MaterialOverride>.Empty,
            2),
        new EnvironmentPropsBatch2LootContainerDefinition(
            "DA_LootContainer_Gvt_Computer_03",
            "/Game/Pioneer/Environment/Props/Government/Computer_03/DA_LootContainer_Gvt_Computer_03",
            "Socket.LootContainer.Tech.Computer03.Panel",
            null,
            null,
            1,
            ImmutableArray.Create<EnvironmentPropsBatch2MaterialOverride>(
                new EnvironmentPropsBatch2MaterialOverride("/Game/Pioneer/Environment/Props/Government/Computer_03/MI_Gvt_Computer_03_A_Clean.MI_Gvt_Computer_03_A_Clean", null),
                new EnvironmentPropsBatch2MaterialOverride("/Game/Pioneer/Environment/Props/Government/Computer_03/MI_FZT_Gvt_Computer_03_A.MI_FZT_Gvt_Computer_03_A", null)),
            2),
        new EnvironmentPropsBatch2LootContainerDefinition(
            "DA_LootContainer_Gvt_Desk_01",
            "/Game/Pioneer/Environment/Props/Government/Desk_01/DA_LootContainer_Gvt_Desk_01",
            "Socket.LootContainer.Commercial.GvtDesk.Drawer",
            null,
            null,
            null,
            ImmutableArray.Create<EnvironmentPropsBatch2MaterialOverride>(
                new EnvironmentPropsBatch2MaterialOverride("/Game/Pioneer/Environment/Props/Government/Desk_01/MI_Gvt_Desk_01_A_Blue.MI_Gvt_Desk_01_A_Blue", null),
                new EnvironmentPropsBatch2MaterialOverride("/Game/Pioneer/Environment/Props/Government/Desk_01/MI_Gvt_Desk_01_Corner_A_Blue.MI_Gvt_Desk_01_Corner_A_Blue", null),
                new EnvironmentPropsBatch2MaterialOverride("/Game/Pioneer/Environment/Props/Government/Desk_01/MI_Gvt_Desk_01_A_Green.MI_Gvt_Desk_01_A_Green", null),
                new EnvironmentPropsBatch2MaterialOverride("/Game/Pioneer/Environment/Props/Government/Desk_01/MI_Gvt_Desk_01_A_Red.MI_Gvt_Desk_01_A_Red", null),
                new EnvironmentPropsBatch2MaterialOverride("/Game/Pioneer/Environment/Props/Government/Desk_01/MI_Gvt_Desk_01_Corner_A_Red.MI_Gvt_Desk_01_Corner_A_Red", null),
                new EnvironmentPropsBatch2MaterialOverride("/Game/Pioneer/Environment/Props/Government/Desk_01/MI_Gvt_Desk_01_SpaceTravelCo.MI_Gvt_Desk_01_SpaceTravelCo", null),
                new EnvironmentPropsBatch2MaterialOverride("/Game/Pioneer/Environment/Props/Government/Desk_01/MI_Gvt_Desk_01_Corner_A_SpaceTravelCo.MI_Gvt_Desk_01_Corner_A_SpaceTravelCo", null)),
            2),
        new EnvironmentPropsBatch2LootContainerDefinition(
            "DA_LootContainer_FloodlightTower_01_Lid_01_A",
            "/Game/Pioneer/Environment/Props/Government/FloodlightTower_01/DA_LootContainer_FloodlightTower_01_Lid_01_A",
            "Socket.LootContainer.Electrical.FloodLight.Lid01",
            null,
            null,
            null,
            ImmutableArray<EnvironmentPropsBatch2MaterialOverride>.Empty,
            2),
        new EnvironmentPropsBatch2LootContainerDefinition(
            "DA_LootContainer_FloodlightTower_01_Lid_02_A",
            "/Game/Pioneer/Environment/Props/Government/FloodlightTower_01/DA_LootContainer_FloodlightTower_01_Lid_02_A",
            "Socket.LootContainer.Electrical.FloodLight.Lid02",
            null,
            null,
            null,
            ImmutableArray<EnvironmentPropsBatch2MaterialOverride>.Empty,
            2)
    );

    /// <summary>All 5 decoded <c>DA_Persistence_Workshop*</c> assets in batch 2.</summary>
    public static ImmutableArray<EnvironmentPropsBatch2PersistenceDefinition> AllWorkshopPersistence { get; } = ImmutableArray.Create<EnvironmentPropsBatch2PersistenceDefinition>(
        new EnvironmentPropsBatch2PersistenceDefinition("DA_Persistence_Workshop", "/Game/Pioneer/Environment/Props/FrontEnd/Chambers/DA_Persistence_Workshop", "Online.Item.Workshop", -214902808),
        new EnvironmentPropsBatch2PersistenceDefinition("DA_Persistence_Workshop_Room_A_01", "/Game/Pioneer/Environment/Props/FrontEnd/Chambers/DA_Persistence_Workshop_Room_A_01", "Online.Item.Workshop.Room.A_01", -725542566),
        new EnvironmentPropsBatch2PersistenceDefinition("DA_Persistence_Workshop_Room_B_01", "/Game/Pioneer/Environment/Props/FrontEnd/Chambers/DA_Persistence_Workshop_Room_B_01", "Online.Item.Workshop.Room.B_01", -159098122),
        new EnvironmentPropsBatch2PersistenceDefinition("DA_Persistence_Workshop_Room_C_01", "/Game/Pioneer/Environment/Props/FrontEnd/Chambers/DA_Persistence_Workshop_Room_C_01", "Online.Item.Workshop.Room.C_01", -1462300809),
        new EnvironmentPropsBatch2PersistenceDefinition("DA_Persistence_Workshop_Room_D_01", "/Game/Pioneer/Environment/Props/FrontEnd/Chambers/DA_Persistence_Workshop_Room_D_01", "Online.Item.Workshop.Room.D_01", 13529440)
    );

    /// <summary>Decoded <c>DA_VoidSpaceBackgroundSettings</c> asset in batch 2.</summary>
    public static EnvironmentPropsBatch2VoidSpaceSettingsDefinition VoidSpaceBackgroundSettings { get; } = new(
        "DA_VoidSpaceBackgroundSettings",
        "/Game/Pioneer/Environment/Props/FrontEnd/VoidSpace_Plane_Backdrop/DA_VoidSpaceBackgroundSettings",
        null,
        ImmutableArray.Create(0.840997d, 0.845257d, 1d, 1d),
        3,
        null,
        ImmutableArray.Create<EnvironmentPropsBatch2SceneFogSetting>(
            new EnvironmentPropsBatch2SceneFogSetting("FE.Background.Character.Void.Customization", false),
            new EnvironmentPropsBatch2SceneFogSetting("FE.Background.Character.Void.Customization.Emote", false),
            new EnvironmentPropsBatch2SceneFogSetting("FE.Background.Character.Void.Ground", true),
            new EnvironmentPropsBatch2SceneFogSetting("FE.Background.Character.Void.Customization.RaiderTool", false)),
        ImmutableArray.Create(
            "UI.Nav.Store.Bundle",
            "UI.Nav.LiveEventRewards",
            "UI.Nav.Mastery.SeasonRewards",
            "UI.Nav.BattlePassV2.Details"));
}
