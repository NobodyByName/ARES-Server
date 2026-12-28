using System.Collections.Immutable;

namespace Ares.Structs.Game.World;

/// <summary>
/// Material override entry in <c>MaterialOverrideContainerClasses</c>.
/// The inner <c>PropertyBag</c> value is undecoded and remains explicitly <c>null</c>.
/// </summary>
public sealed record EnvironmentPropsBatch3MaterialOverride(
    string MaterialPath,
    string? ContainerClasses);

/// <summary>
/// Verified cooked properties for an extracted loot container prop in <c>/Game/Pioneer/Environment/Props/</c> batch 3.
/// </summary>
public sealed record EnvironmentPropsBatch3LootContainerDefinition(
    string Name,
    string DataAssetPackage,
    string LootContainerTag,
    string? ContainerClasses,
    bool? IgnoreMaterialOverrides,
    int? MaxContainersPerGroup,
    ImmutableArray<EnvironmentPropsBatch3MaterialOverride> MaterialOverrideContainerClasses,
    int DevelopmentAvailability);

/// <summary>
/// Verified cooked properties for an extracted FX/audio/force-feedback asset in batch 3.
/// Absent optional fields remain explicitly <c>null</c>.
/// </summary>
public sealed record EnvironmentPropsBatch3EffectDefinition(
    string Name,
    string DataAssetPackage,
    string? NiagaraSystem,
    bool? NiagaraAttachToComponent,
    int? NiagaraAttachmentRule,
    bool? NiagaraCanBePredicted,
    bool? NiagaraForceDestroyOnStop,
    string? DefaultSound,
    bool? AudioAttachToComponent,
    int? AudioAttachmentRule,
    double? AudioNormalOffset,
    double? AudioFadeOutTime,
    bool? ForceFeedbackLooping);

/// <summary>
/// Extracted empty settings asset (<c>DA_LandedProbeSettings</c>).
/// </summary>
public sealed record EnvironmentPropsBatch3EmptySettingsDefinition(
    string Name,
    string DataAssetPackage,
    int SerialSize);

/// <summary>
/// Extracted environment prop definitions (batch 3: 25 packages / 25 complete exports from
/// <c>/Game/Pioneer/Environment/Props/</c>; 133 remaining) from cooked Arc Raiders 2.3.0 (UE 5.7.4, CL1438640) assets.
/// Unresolved and undecoded fields remain explicitly <c>null</c>.
/// </summary>
public static class EnvironmentPropsBatch3Catalog
{
    /// <summary>All 15 decoded loot container prop assets in batch 3.</summary>
    public static ImmutableArray<EnvironmentPropsBatch3LootContainerDefinition> AllLootContainers { get; } = ImmutableArray.Create<EnvironmentPropsBatch3LootContainerDefinition>(
        new EnvironmentPropsBatch3LootContainerDefinition(
            "DA_LootContainer_Generator_M_02_Lid_01",
            "/Game/Pioneer/Environment/Props/Government/Generator_M_02/DA_LootContainer_Generator_M_02_Lid_01",
            "Socket.LootContainer.Electrical.GeneratorM02.Lid01",
            null,
            true,
            null,
            ImmutableArray<EnvironmentPropsBatch3MaterialOverride>.Empty,
            2),
        new EnvironmentPropsBatch3LootContainerDefinition(
            "DA_LootContainer_Gvt_Generator_M_02_A",
            "/Game/Pioneer/Environment/Props/Government/Generator_M_02/DA_LootContainer_Gvt_Generator_M_02_A",
            "Socket.LootContainer.Electrical.GeneratorM02.Lid02",
            null,
            null,
            null,
            ImmutableArray.Create<EnvironmentPropsBatch3MaterialOverride>(
                item1: new EnvironmentPropsBatch3MaterialOverride("/Game/Pioneer/Environment/Props/Government/Generator_M_02/MI_Gvt_Generator_M_02_Green.MI_Gvt_Generator_M_02_Green", null),
                item2: new EnvironmentPropsBatch3MaterialOverride("/Game/Pioneer/Environment/Props/Government/Generator_M_02/MI_Gvt_Generator_M_02_Orange.MI_Gvt_Generator_M_02_Orange", null),
                item3: new EnvironmentPropsBatch3MaterialOverride("/Game/Pioneer/Environment/Props/Government/Generator_M_02/MI_FZT_Gvt_Generator_M.MI_FZT_Gvt_Generator_M", null)),
            2),
        new EnvironmentPropsBatch3LootContainerDefinition(
            "DA_LootContainer_Gvt_Machine_M_01_A",
            "/Game/Pioneer/Environment/Props/Government/Machine_M_01/DA_LootContainer_Gvt_Machine_M_01_A",
            "Socket.LootContainer.Tech.TapeDrive01.Lid",
            null,
            true,
            null,
            ImmutableArray<EnvironmentPropsBatch3MaterialOverride>.Empty,
            2),
        new EnvironmentPropsBatch3LootContainerDefinition(
            "DA_LootContainer_Gvt_Machine_M_02_A_LargePanel",
            "/Game/Pioneer/Environment/Props/Government/Machine_M_02/DA_LootContainer_Gvt_Machine_M_02_A_LargePanel",
            "Socket.LootContainer.Tech.TapeDrive02.PanelLarge",
            null,
            true,
            null,
            ImmutableArray<EnvironmentPropsBatch3MaterialOverride>.Empty,
            2),
        new EnvironmentPropsBatch3LootContainerDefinition(
            "DA_LootContainer_Gvt_Machine_M_02_A_SmallPanel",
            "/Game/Pioneer/Environment/Props/Government/Machine_M_02/DA_LootContainer_Gvt_Machine_M_02_A_SmallPanel",
            "Socket.LootContainer.Tech.TapeDrive02.PanelSmall",
            null,
            true,
            null,
            ImmutableArray<EnvironmentPropsBatch3MaterialOverride>.Empty,
            2),
        new EnvironmentPropsBatch3LootContainerDefinition(
            "DA_LootContainer_Gvt_Machine_M_04_A_PanelLarge",
            "/Game/Pioneer/Environment/Props/Government/Machine_M_04/DA_LootContainer_Gvt_Machine_M_04_A_PanelLarge",
            "Socket.LootContainer.Tech.TapeDrive04.PanelLarge",
            null,
            null,
            null,
            ImmutableArray.Create<EnvironmentPropsBatch3MaterialOverride>(
                new EnvironmentPropsBatch3MaterialOverride("/Game/Pioneer/Environment/Props/Government/Machine_M_04/MI_Gvt_Machine_M_04_A_SpaceTravelCo_01.MI_Gvt_Machine_M_04_A_SpaceTravelCo_01", null),
                new EnvironmentPropsBatch3MaterialOverride("/Game/Pioneer/Environment/Props/Government/Machine_M_04/MI_Gvt_Machine_M_04_A_Green.MI_Gvt_Machine_M_04_A_Green", null)),
            2),
        new EnvironmentPropsBatch3LootContainerDefinition(
            "DA_LootContainer_Gvt_Machine_M_04_A_PanelSmall",
            "/Game/Pioneer/Environment/Props/Government/Machine_M_04/DA_LootContainer_Gvt_Machine_M_04_A_PanelSmall",
            "Socket.LootContainer.Tech.TapeDrive04.PanelSmall",
            null,
            null,
            null,
            ImmutableArray.Create<EnvironmentPropsBatch3MaterialOverride>(
                new EnvironmentPropsBatch3MaterialOverride("/Game/Pioneer/Environment/Props/Government/Machine_M_04/MI_Gvt_Machine_M_04_A_SpaceTravelCo_01.MI_Gvt_Machine_M_04_A_SpaceTravelCo_01", null),
                new EnvironmentPropsBatch3MaterialOverride("/Game/Pioneer/Environment/Props/Government/Machine_M_04/MI_Gvt_Machine_M_04_A_Green.MI_Gvt_Machine_M_04_A_Green", null)),
            2),
        new EnvironmentPropsBatch3LootContainerDefinition(
            "DA_LootContainer_Gvt_Server_01_x400z250_Door",
            "/Game/Pioneer/Environment/Props/Government/Server_01/DA_LootContainer_Gvt_Server_01_x400z250_Door",
            "Socket.LootContainer.Tech.Server.Door",
            null,
            null,
            null,
            ImmutableArray.Create<EnvironmentPropsBatch3MaterialOverride>(
                new EnvironmentPropsBatch3MaterialOverride("/Game/Pioneer/Environment/Props/Government/Server_01/MI_Gvt_Server_01_x400z250_A_Black.MI_Gvt_Server_01_x400z250_A_Black", null),
                new EnvironmentPropsBatch3MaterialOverride("/Game/Pioneer/Environment/Props/Government/Server_01/MI_Gvt_Server_01_x400z250_A_Green.MI_Gvt_Server_01_x400z250_A_Green", null),
                new EnvironmentPropsBatch3MaterialOverride("/Game/Pioneer/Environment/Props/Government/Server_01/MI_Gvt_Server_01_x400z250_A_Red2.MI_Gvt_Server_01_x400z250_A_Red2", null),
                new EnvironmentPropsBatch3MaterialOverride("/Game/Pioneer/Environment/Props/Government/Server_01/MI_Gvt_Server_01_x400z250_A_Red.MI_Gvt_Server_01_x400z250_A_Red", null),
                new EnvironmentPropsBatch3MaterialOverride("/Game/Pioneer/Environment/Props/Government/Server_01/MI_Gvt_Server_01_x400z250_A_Clean.MI_Gvt_Server_01_x400z250_A_Clean", null),
                new EnvironmentPropsBatch3MaterialOverride("/Game/Pioneer/Environment/Props/Government/Server_01/MI_Gvt_Server_01_x400z250_A_MCP_01.MI_Gvt_Server_01_x400z250_A_MCP_01", null),
                new EnvironmentPropsBatch3MaterialOverride("/Game/Pioneer/Environment/Props/Government/Server_01/MI_Gvt_Server_01_x400z250_B.MI_Gvt_Server_01_x400z250_B", null)),
            2),
        new EnvironmentPropsBatch3LootContainerDefinition(
            "DA_LootContainer_TimeStamp_01_A",
            "/Game/Pioneer/Environment/Props/Government/TimeStampRecorder_01/DA_LootContainer_TimeStamp_01_A",
            "Socket.LootContainer.Generic.TimeStampLocker",
            null,
            null,
            null,
            ImmutableArray<EnvironmentPropsBatch3MaterialOverride>.Empty,
            2),
        new EnvironmentPropsBatch3LootContainerDefinition(
            "DA_LootContainer_TimeStamp_03_A",
            "/Game/Pioneer/Environment/Props/Government/TimeStampRecorder_01/DA_LootContainer_TimeStamp_03_A",
            "Socket.LootContainer.Generic.TimeStampDrawer",
            null,
            true,
            1,
            ImmutableArray<EnvironmentPropsBatch3MaterialOverride>.Empty,
            2),
        new EnvironmentPropsBatch3LootContainerDefinition(
            "DA_LootContainer_Android_01_Lid_A",
            "/Game/Pioneer/Environment/Props/Interactables/Android_01/DA_LootContainer_Android_01_Lid_A",
            "Socket.LootContainer.Electrical.Android.Lid1",
            null,
            true,
            null,
            ImmutableArray<EnvironmentPropsBatch3MaterialOverride>.Empty,
            2),
        new EnvironmentPropsBatch3LootContainerDefinition(
            "DA_LootContainer_Android_01_Lid_B",
            "/Game/Pioneer/Environment/Props/Interactables/Android_01/DA_LootContainer_Android_01_Lid_B",
            "Socket.LootContainer.Electrical.Android.Lid2",
            null,
            true,
            null,
            ImmutableArray<EnvironmentPropsBatch3MaterialOverride>.Empty,
            2),
        new EnvironmentPropsBatch3LootContainerDefinition(
            "DA_LootContainer_ArcPayload_01",
            "/Game/Pioneer/Environment/Props/Interactables/ArcPayloadDamaged_01/DA_LootContainer_ArcPayload_01",
            "Socket.LootContainer.ARC.Payload01",
            null,
            null,
            3,
            ImmutableArray<EnvironmentPropsBatch3MaterialOverride>.Empty,
            2),
        new EnvironmentPropsBatch3LootContainerDefinition(
            "DA_LootContainer_Destroyed_Robot_01_TorsoLid_A",
            "/Game/Pioneer/Environment/Props/Interactables/DestroyedRobot_01/DA_LootContainer_Destroyed_Robot_01_TorsoLid_A",
            "Socket.LootContainer.Electrical.DroidTorso",
            null,
            null,
            null,
            ImmutableArray<EnvironmentPropsBatch3MaterialOverride>.Empty,
            2),
        new EnvironmentPropsBatch3LootContainerDefinition(
            "DA_LootContainer_WasabiPanel",
            "/Game/Pioneer/Environment/Props/Interactables/ParasiticContainer_Arc_01/DA_LootContainer_WasabiPanel",
            "Socket.LootContainer.ARC.Parasitic.Lid",
            null,
            null,
            null,
            ImmutableArray<EnvironmentPropsBatch3MaterialOverride>.Empty,
            2)
    );

    /// <summary>All 9 decoded FX/audio/force-feedback assets in batch 3 (preserving verbatim <c>DA_DeforesterStartButtonEfffect</c>).</summary>
    public static ImmutableArray<EnvironmentPropsBatch3EffectDefinition> AllEffects { get; } = ImmutableArray.Create<EnvironmentPropsBatch3EffectDefinition>(
        new EnvironmentPropsBatch3EffectDefinition(
            "DA_DeforesterActivation",
            "/Game/Pioneer/Environment/Props/Interactables/DeforesterHusk_01/DA_DeforesterActivation",
            null,
            null,
            null,
            null,
            null,
            "/Game/Pioneer/Audio/Interactables/Deforester/Deforester_Activation.Deforester_Activation",
            null,
            null,
            null,
            null,
            true),
        new EnvironmentPropsBatch3EffectDefinition(
            "DA_DeforesterBreachEffect",
            "/Game/Pioneer/Environment/Props/Interactables/DeforesterHusk_01/DA_DeforesterBreachEffect",
            "/Game/Pioneer/Effects/Systems/Gameplay/WorldActivities/NS_Deforester_Interact_Electricity.NS_Deforester_Interact_Electricity",
            null,
            null,
            null,
            null,
            "/Game/Pioneer/Audio/Interactables/Deforester/Deforester_ElectricalSparks.Deforester_ElectricalSparks",
            null,
            null,
            null,
            0.3d,
            true),
        new EnvironmentPropsBatch3EffectDefinition(
            "DA_DeforesterLootBreach",
            "/Game/Pioneer/Environment/Props/Interactables/DeforesterHusk_01/DA_DeforesterLootBreach",
            "/Game/Pioneer/Effects/Breakables/Systems/NS_Break_Electronic.NS_Break_Electronic",
            null,
            null,
            null,
            null,
            "/Game/Pioneer/Audio/Explosions/Ignite/Grenade_Ignite.Grenade_Ignite",
            null,
            null,
            50d,
            1.5d,
            true),
        new EnvironmentPropsBatch3EffectDefinition(
            "DA_DeforesterStartButtonEfffect",
            "/Game/Pioneer/Environment/Props/Interactables/DeforesterHusk_01/DA_DeforesterStartButtonEfffect",
            "/Game/Pioneer/Effects/Systems/Gameplay/WorldActivities/NS_Deforester_Interact_Electricity.NS_Deforester_Interact_Electricity",
            null,
            null,
            null,
            null,
            "/Game/Pioneer/Audio/Interactables/Deforester/Deforester_ElectricalSparks.Deforester_ElectricalSparks",
            null,
            null,
            null,
            null,
            true),
        new EnvironmentPropsBatch3EffectDefinition(
            "DA_DeforesterUninitialize",
            "/Game/Pioneer/Environment/Props/Interactables/DeforesterHusk_01/DA_DeforesterUninitialize",
            null,
            null,
            null,
            null,
            null,
            "/Game/Pioneer/Audio/Interactables/Deforester/Deforester_Deactivation.Deforester_Deactivation",
            null,
            null,
            null,
            null,
            true),
        new EnvironmentPropsBatch3EffectDefinition(
            "DA_DeforesterVentingEffect",
            "/Game/Pioneer/Environment/Props/Interactables/DeforesterHusk_01/DA_DeforesterVentingEffect",
            "/Game/Pioneer/Effects/Systems/Gameplay/WorldActivities/NS_Deforester_Vent_Allround.NS_Deforester_Vent_Allround",
            null,
            null,
            null,
            null,
            "/Game/Pioneer/Audio/Interactables/Deforester/Deforester_Venting.Deforester_Venting",
            null,
            null,
            -40d,
            1.5d,
            true),
        new EnvironmentPropsBatch3EffectDefinition(
            "DA_DeforesterVentingEffectLooping",
            "/Game/Pioneer/Environment/Props/Interactables/DeforesterHusk_01/DA_DeforesterVentingEffectLooping",
            "/Game/Pioneer/Effects/Systems/Gameplay/WorldActivities/NS_Deforester_Vent_Section.NS_Deforester_Vent_Section",
            null,
            null,
            null,
            null,
            "/Game/Pioneer/Audio/Interactables/Deforester/Deforester_Venting.Deforester_Venting",
            null,
            null,
            50d,
            1.5d,
            true),
        new EnvironmentPropsBatch3EffectDefinition(
            "DA_FX_ExtractionBroken",
            "/Game/Pioneer/Environment/Props/Interactables/ExtractionElevator_01/DA_FX_ExtractionBroken",
            "/Game/Pioneer/Effects/Systems/Gameplay/WorldActivities/NS_Extraction_Broken.NS_Extraction_Broken",
            null,
            null,
            null,
            null,
            "/Game/Pioneer/Audio/Interactables/ExtractionPoints/ExtractionCallStation_BrokenSparks.ExtractionCallStation_BrokenSparks",
            true,
            0,
            170d,
            null,
            true),
        new EnvironmentPropsBatch3EffectDefinition(
            "DA_Extractor_IndividualRocket_Launch",
            "/Game/Pioneer/Environment/Props/Interactables/Probe_02/DA_Extractor_IndividualRocket_Launch",
            "/Game/Pioneer/Effects/Systems/Gameplay/WorldActivities/Extractor/NS_Extractor_IndividualRockets_Launch.NS_Extractor_IndividualRockets_Launch",
            true,
            2,
            false,
            true,
            null,
            null,
            null,
            null,
            null,
            null)
    );

    /// <summary>Empty settings asset <c>DA_LandedProbeSettings</c>.</summary>
    public static EnvironmentPropsBatch3EmptySettingsDefinition LandedProbeSettings { get; } = new(
        "DA_LandedProbeSettings",
        "/Game/Pioneer/Environment/Props/Interactables/Probe_01/DA_LandedProbeSettings",
        6);
}
