using System.Collections.Immutable;

namespace Ares.Structs.Game.World;

/// <summary>
/// Material override entry in <c>MaterialOverrideContainerClasses</c>.
/// The inner <c>PropertyBag</c> value is undecoded and remains explicitly <c>null</c>.
/// </summary>
public sealed record EnvironmentPropsBatch4MaterialOverride(
    string MaterialPath,
    string? ContainerClasses);

/// <summary>
/// Verified cooked properties for an extracted loot container prop in <c>/Game/Pioneer/Environment/Props/</c> batch 4.
/// </summary>
public sealed record EnvironmentPropsBatch4LootContainerDefinition(
    string Name,
    string DataAssetPackage,
    string LootContainerTag,
    string? ContainerClasses,
    int ContainerClassesRefCount,
    bool? IgnoreMaterialOverrides,
    int? MaxContainersPerGroup,
    ImmutableArray<EnvironmentPropsBatch4MaterialOverride> MaterialOverrideContainerClasses,
    int DevelopmentAvailability);

/// <summary>
/// Single key in a cooked float curve.
/// </summary>
public sealed record EnvironmentPropsBatch4CurveKey(
    double Time,
    double Value,
    string Interpolation,
    double ArriveTangent,
    double LeaveTangent);

/// <summary>
/// Decoded 3-component vector value.
/// </summary>
public sealed record EnvironmentPropsBatch4Vector3(
    double X,
    double Y,
    double Z);

/// <summary>
/// Surface-type decal mapping entry where the inner <c>PropertyBag</c> is undecoded (<c>null</c>).
/// </summary>
public sealed record EnvironmentPropsBatch4SurfaceDecalMapping(
    string SurfaceType,
    string? Settings);

/// <summary>
/// Verified cooked properties for <c>DA_Extractor_Laserbeacon</c>.
/// </summary>
public sealed record EnvironmentPropsBatch4LaserBeaconDefinition(
    string Name,
    string DataAssetPackage,
    bool NiagaraAttachToComponent,
    int NiagaraAttachmentRule,
    string NiagaraSystem,
    bool NiagaraCanBePredicted,
    bool NiagaraForceDestroyOnStop,
    bool AudioAttachToComponent,
    string DefaultSound);

/// <summary>
/// Verified cooked properties for <c>DA_Probe_02_IndividualRocketTakeOff</c>.
/// All unresolved import references remain explicitly <c>null</c>.
/// </summary>
public sealed record EnvironmentPropsBatch4RocketTakeOffDefinition(
    string Name,
    string DataAssetPackage,
    string? TrajectoryCurve,
    EnvironmentPropsBatch4Vector3 ShakeMaximumMagnitude,
    ImmutableArray<EnvironmentPropsBatch4CurveKey> NormalizedShakeAmountKeys,
    ImmutableArray<EnvironmentPropsBatch4CurveKey> NormalizedActorScaleKeys,
    string? ThrusterEffects,
    string? TakeOffSound,
    string? PrepareLaunchEffect,
    string? DownwashEffectData,
    string? LaserBeaconEffect,
    string? LaunchEffect);

/// <summary>
/// Verified cooked properties for <c>DA_Effect_TimedMine_NoExplosion_PreExplosion</c>.
/// Unresolved <c>CameraShakeClass</c> and undecoded <c>SurfaceTypeMappings</c> payloads remain explicitly <c>null</c>.
/// </summary>
public sealed record EnvironmentPropsBatch4TimedMinePreExplosionDefinition(
    string Name,
    string DataAssetPackage,
    bool NiagaraAttachToComponent,
    bool AudioAttachToComponent,
    double AudioNormalOffset,
    string DefaultSound,
    double AudioFadeOutTime,
    double AudioMixerMinDistance,
    double AudioMixerMaxDistance,
    string DecalMaterial,
    EnvironmentPropsBatch4Vector3 DecalRadius,
    double DecalRandomScaleFactor,
    ImmutableArray<EnvironmentPropsBatch4SurfaceDecalMapping> SurfaceTypeMappings,
    string? CameraShakeClass,
    double CameraShakeInnerRadius,
    double CameraShakeOuterRadius);

/// <summary>
/// Extracted environment prop definitions (batch 4: 25 packages / 25 complete exports from
/// <c>/Game/Pioneer/Environment/Props/</c>; 108 remaining) from cooked Arc Raiders 2.3.0 (UE 5.7.4, CL1438640) assets.
/// Unresolved and undecoded fields remain explicitly <c>null</c>.
/// </summary>
public static class EnvironmentPropsBatch4Catalog
{
    /// <summary>All 22 decoded loot container prop assets in batch 4 (preserving verbatim <c>Socket.LootCOntainer.Medical.RsrCartShelf.Drawer01</c> casing).</summary>
    public static ImmutableArray<EnvironmentPropsBatch4LootContainerDefinition> AllLootContainers { get; } = ImmutableArray.Create<EnvironmentPropsBatch4LootContainerDefinition>(
        new EnvironmentPropsBatch4LootContainerDefinition(
            "DA_LootContainer_Lux_Chest_Ornate_01_A_Lid",
            "/Game/Pioneer/Environment/Props/Luxurious/Chest_Ornate_01_A/DA_LootContainer_Lux_Chest_Ornate_01_A_Lid",
            "Socket.LootContainer.Residential.ChestOrnate_01",
            null,
            1,
            null,
            null,
            ImmutableArray<EnvironmentPropsBatch4MaterialOverride>.Empty,
            2),
        new EnvironmentPropsBatch4LootContainerDefinition(
            "DA_LootContainer_Lux_Commode_Drawer_01_A",
            "/Game/Pioneer/Environment/Props/Luxurious/Commode_01/DA_LootContainer_Lux_Commode_Drawer_01_A",
            "Socket.LootContainer.Residential.Lux_Commode_01_A.Drawer_01_A",
            null,
            4,
            null,
            4,
            ImmutableArray<EnvironmentPropsBatch4MaterialOverride>.Empty,
            2),
        new EnvironmentPropsBatch4LootContainerDefinition(
            "DA_LootContainer_Lux_CoffeeTable_01_A_Drawer",
            "/Game/Pioneer/Environment/Props/Luxurious/Lux_CoffeeTable_01/DA_LootContainer_Lux_CoffeeTable_01_A_Drawer",
            "Socket.LootContainer.Residential.CoffeeTable_01",
            null,
            1,
            null,
            null,
            ImmutableArray<EnvironmentPropsBatch4MaterialOverride>.Empty,
            2),
        new EnvironmentPropsBatch4LootContainerDefinition(
            "DA_LootContainer_Lux_Nightstand_Drawer_01_A",
            "/Game/Pioneer/Environment/Props/Luxurious/Nightstand_01/DA_LootContainer_Lux_Nightstand_Drawer_01_A",
            "Socket.LootContainer.Residential.Lux_Nightstand_01.Drawer_01",
            null,
            1,
            null,
            1,
            ImmutableArray<EnvironmentPropsBatch4MaterialOverride>.Empty,
            2),
        new EnvironmentPropsBatch4LootContainerDefinition(
            "DA_LootContainer_Lux_Nightstand_Drawer_02_A",
            "/Game/Pioneer/Environment/Props/Luxurious/Nightstand_01/DA_LootContainer_Lux_Nightstand_Drawer_02_A",
            "Socket.LootContainer.Residential.Lux_Nightstand_01.Drawer_02",
            null,
            1,
            null,
            1,
            ImmutableArray<EnvironmentPropsBatch4MaterialOverride>.Empty,
            2),
        new EnvironmentPropsBatch4LootContainerDefinition(
            "DA_LootContainer_Raider_WeaponCase_01_Lid_A",
            "/Game/Pioneer/Environment/Props/Raider/WeaponCase_01/DA_LootContainer_Raider_WeaponCase_01_Lid_A",
            "Socket.LootContainer.Raider.WeaponCase",
            null,
            1,
            true,
            null,
            ImmutableArray<EnvironmentPropsBatch4MaterialOverride>.Empty,
            2),
        new EnvironmentPropsBatch4LootContainerDefinition(
            "DA_LootContainer_Rsr_Cabinet_M_01",
            "/Game/Pioneer/Environment/Props/Research/Cabinet_M_01/DA_LootContainer_Rsr_Cabinet_M_01",
            "Socket.LootContainer.Medical.Rsr.CabinetM01.Drawer",
            null,
            1,
            null,
            null,
            ImmutableArray.Create<EnvironmentPropsBatch4MaterialOverride>(
                new EnvironmentPropsBatch4MaterialOverride("/Game/Pioneer/Environment/Props/Research/Cabinet_M_01/MI_Rsr_Cabinet_M_01_A_Green.MI_Rsr_Cabinet_M_01_A_Green", null),
                new EnvironmentPropsBatch4MaterialOverride("/Game/Pioneer/Environment/Props/Research/Cabinet_M_01/MI_Rsr_Cabinet_M_01_A_Red.MI_Rsr_Cabinet_M_01_A_Red", null),
                new EnvironmentPropsBatch4MaterialOverride("/Game/Pioneer/Environment/Props/Research/Cabinet_M_01/MI_Rsr_Cabinet_M_01_A_Yellow.MI_Rsr_Cabinet_M_01_A_Yellow", null),
                new EnvironmentPropsBatch4MaterialOverride("/Game/Pioneer/Environment/Props/Research/Cabinet_M_01/MI_Rsr_Cabinet_M_01_A_Clean_01.MI_Rsr_Cabinet_M_01_A_Clean_01", null)
            ),
            2),
        new EnvironmentPropsBatch4LootContainerDefinition(
            "DA_LootContainer_Rsr_Cabinet_S_01",
            "/Game/Pioneer/Environment/Props/Research/Cabinet_S_01/DA_LootContainer_Rsr_Cabinet_S_01",
            "Socket.LootContainer.Medical.RsrCabinetS.Door",
            null,
            1,
            null,
            null,
            ImmutableArray.Create<EnvironmentPropsBatch4MaterialOverride>(
                new EnvironmentPropsBatch4MaterialOverride("/Game/Pioneer/Environment/Props/Research/Cabinet_S_01/MI_Rsr_Cabinet_S_01_A_Green.MI_Rsr_Cabinet_S_01_A_Green", null),
                new EnvironmentPropsBatch4MaterialOverride("/Game/Pioneer/Environment/Props/Research/Cabinet_S_01/MI_Rsr_Cabinet_S_01_A_Red.MI_Rsr_Cabinet_S_01_A_Red", null),
                new EnvironmentPropsBatch4MaterialOverride("/Game/Pioneer/Environment/Props/Research/Cabinet_S_01/MI_Rsr_Cabinet_S_01_A_Yellow.MI_Rsr_Cabinet_S_01_A_Yellow", null),
                new EnvironmentPropsBatch4MaterialOverride("/Game/Pioneer/Environment/Props/Research/Cabinet_S_01/MI_Rsr_Cabinet_S_01_A_Clean_01.MI_Rsr_Cabinet_S_01_A_Clean_01", null)
            ),
            2),
        new EnvironmentPropsBatch4LootContainerDefinition(
            "DA_LootContainer_Rsr_Cabinet_S_02",
            "/Game/Pioneer/Environment/Props/Research/Cabinet_S_02/DA_LootContainer_Rsr_Cabinet_S_02",
            "Socket.LootContainer.Medical.Rsr.Cabinet.Drawer",
            null,
            1,
            null,
            null,
            ImmutableArray.Create<EnvironmentPropsBatch4MaterialOverride>(
                new EnvironmentPropsBatch4MaterialOverride("/Game/Pioneer/Environment/Props/Research/Cabinet_S_02/MI_Rsr_Cabinet_S_02_A_Green.MI_Rsr_Cabinet_S_02_A_Green", null),
                new EnvironmentPropsBatch4MaterialOverride("/Game/Pioneer/Environment/Props/Research/Cabinet_S_02/MI_Rsr_Cabinet_S_02_A_Red.MI_Rsr_Cabinet_S_02_A_Red", null),
                new EnvironmentPropsBatch4MaterialOverride("/Game/Pioneer/Environment/Props/Research/Cabinet_S_02/MI_Rsr_Cabinet_S_02_A_ResearchCompany_BC.MI_Rsr_Cabinet_S_02_A_ResearchCompany_BC", null),
                new EnvironmentPropsBatch4MaterialOverride("/Game/Pioneer/Environment/Props/Research/Cabinet_S_02/MI_Rsr_Cabinet_S_02_A_Yellow.MI_Rsr_Cabinet_S_02_A_Yellow", null)
            ),
            2),
        new EnvironmentPropsBatch4LootContainerDefinition(
            "DA_LootContainer_Rsr_CartShelf_M_01_Drawer_01",
            "/Game/Pioneer/Environment/Props/Research/CartShelf_M_01/DA_LootContainer_Rsr_CartShelf_M_01_Drawer_01",
            "Socket.LootCOntainer.Medical.RsrCartShelf.Drawer01",
            null,
            1,
            null,
            1,
            ImmutableArray.Create<EnvironmentPropsBatch4MaterialOverride>(
                new EnvironmentPropsBatch4MaterialOverride("/Game/Pioneer/Environment/Props/Research/CartShelf_M_01/MI_Rsr_CartShelf_M_01_Clean_A.MI_Rsr_CartShelf_M_01_Clean_A", null),
                new EnvironmentPropsBatch4MaterialOverride("/Game/Pioneer/Environment/Props/Research/CartShelf_M_01/MI_Rsr_CartShelf_M_01_Clean_Red.MI_Rsr_CartShelf_M_01_Clean_Red", null)
            ),
            2),
        new EnvironmentPropsBatch4LootContainerDefinition(
            "DA_LootContainer_Rsr_CartShelf_M_01_Drawer_02",
            "/Game/Pioneer/Environment/Props/Research/CartShelf_M_01/DA_LootContainer_Rsr_CartShelf_M_01_Drawer_02",
            "Socket.LootContainer.Medical.RsrCartShelf.Drawer02",
            null,
            1,
            null,
            1,
            ImmutableArray.Create<EnvironmentPropsBatch4MaterialOverride>(
                new EnvironmentPropsBatch4MaterialOverride("/Game/Pioneer/Environment/Props/Research/CartShelf_M_01/MI_Rsr_CartShelf_M_01_Clean_A.MI_Rsr_CartShelf_M_01_Clean_A", null),
                new EnvironmentPropsBatch4MaterialOverride("/Game/Pioneer/Environment/Props/Research/CartShelf_M_01/MI_Rsr_CartShelf_M_01_Clean_Red.MI_Rsr_CartShelf_M_01_Clean_Red", null)
            ),
            2),
        new EnvironmentPropsBatch4LootContainerDefinition(
            "DA_LootContainer_Rsr_CartShelf_M_01_Drawer_05",
            "/Game/Pioneer/Environment/Props/Research/CartShelf_M_01/DA_LootContainer_Rsr_CartShelf_M_01_Drawer_05",
            "Socket.LootContainer.Medical.RsrCartShelf.Drawer05",
            null,
            1,
            null,
            1,
            ImmutableArray<EnvironmentPropsBatch4MaterialOverride>.Empty,
            2),
        new EnvironmentPropsBatch4LootContainerDefinition(
            "DA_LootContainer_Rsr_CartShelf_M_01_Drawer_06",
            "/Game/Pioneer/Environment/Props/Research/CartShelf_M_01/DA_LootContainer_Rsr_CartShelf_M_01_Drawer_06",
            "Socket.LootContainer.Medical.RsrCartShelf.Drawer06",
            null,
            1,
            null,
            1,
            ImmutableArray<EnvironmentPropsBatch4MaterialOverride>.Empty,
            2),
        new EnvironmentPropsBatch4LootContainerDefinition(
            "DA_LootContainer_Console_03_A",
            "/Game/Pioneer/Environment/Props/Research/Console_03/DA_LootContainer_Console_03_A",
            "Socket.LootContainer.Medical.Console_03.Drawer",
            null,
            1,
            null,
            null,
            ImmutableArray<EnvironmentPropsBatch4MaterialOverride>.Empty,
            2),
        new EnvironmentPropsBatch4LootContainerDefinition(
            "DA_LootContainer_DiskDriveStationLid",
            "/Game/Pioneer/Environment/Props/Research/DiskDriveStation_01/DA_LootContainer_DiskDriveStationLid",
            "Socket.LootContainer.Electrical.DiskDriveStation",
            null,
            1,
            null,
            null,
            ImmutableArray<EnvironmentPropsBatch4MaterialOverride>.Empty,
            2),
        new EnvironmentPropsBatch4LootContainerDefinition(
            "DA_LootContainer_Rsr_ElectricalCabinet_01_A",
            "/Game/Pioneer/Environment/Props/Research/ElectricalCabinet_01/DA_LootContainer_Rsr_ElectricalCabinet_01_A",
            "Socket.LootContainer.Electrical.CabinetDoor",
            null,
            1,
            null,
            null,
            ImmutableArray.Create<EnvironmentPropsBatch4MaterialOverride>(
                new EnvironmentPropsBatch4MaterialOverride("/Game/Pioneer/Environment/Props/Research/ElectricalCabinet_01/MI_Rsr_ElectricalCabinet_01_Clean_A_01.MI_Rsr_ElectricalCabinet_01_Clean_A_01", null),
                new EnvironmentPropsBatch4MaterialOverride("/Game/Pioneer/Environment/Props/Research/ElectricalCabinet_01/MI_Rsr_ElectricalCabinet_01_Red_A.MI_Rsr_ElectricalCabinet_01_Red_A", null)
            ),
            2),
        new EnvironmentPropsBatch4LootContainerDefinition(
            "DA_LootContainer_FaxMachine_01_A",
            "/Game/Pioneer/Environment/Props/Research/FaxingMachine_01/DA_LootContainer_FaxMachine_01_A",
            "Socket.LootContainer.Tech.FaxMachine",
            null,
            1,
            null,
            null,
            ImmutableArray<EnvironmentPropsBatch4MaterialOverride>.Empty,
            2),
        new EnvironmentPropsBatch4LootContainerDefinition(
            "DA_LootContainer_Rsr_Lockers_01",
            "/Game/Pioneer/Environment/Props/Research/Lockers_01/DA_LootContainer_Rsr_Lockers_01",
            "Socket.LootContainer.Industrial.Lockers.Door",
            null,
            1,
            null,
            null,
            ImmutableArray.Create<EnvironmentPropsBatch4MaterialOverride>(
                new EnvironmentPropsBatch4MaterialOverride("/Game/Pioneer/Environment/Props/Research/Lockers_01/MI_Rsr_Lockers_01_A_BC_ResearchCompany.MI_Rsr_Lockers_01_A_BC_ResearchCompany", null),
                new EnvironmentPropsBatch4MaterialOverride("/Game/Pioneer/Environment/Props/Research/Lockers_01/MI_Rsr_Lockers_01_A_BC_School_01.MI_Rsr_Lockers_01_A_BC_School_01", null),
                new EnvironmentPropsBatch4MaterialOverride("/Game/Pioneer/Environment/Props/Research/Lockers_01/MI_Rsr_Lockers_01_A_BC_SpaceTravelCo_01.MI_Rsr_Lockers_01_A_BC_SpaceTravelCo_01", null),
                new EnvironmentPropsBatch4MaterialOverride("/Game/Pioneer/Environment/Props/Research/Lockers_01/MI_Rsr_Lockers_01_A_Green.MI_Rsr_Lockers_01_A_Green", null),
                new EnvironmentPropsBatch4MaterialOverride("/Game/Pioneer/Environment/Props/Research/Lockers_01/MI_Rsr_Lockers_01_A_Blue.MI_Rsr_Lockers_01_A_Blue", null)
            ),
            2),
        new EnvironmentPropsBatch4LootContainerDefinition(
            "DA_LootContainer_Lockers_02_A",
            "/Game/Pioneer/Environment/Props/Research/Lockers_02/DA_LootContainer_Lockers_02_A",
            "Socket.LootContainer.Medical.Lockers_02.Door_01",
            null,
            1,
            null,
            null,
            ImmutableArray<EnvironmentPropsBatch4MaterialOverride>.Empty,
            2),
        new EnvironmentPropsBatch4LootContainerDefinition(
            "DA_LootContainer_Lockers_02_B",
            "/Game/Pioneer/Environment/Props/Research/Lockers_02/DA_LootContainer_Lockers_02_B",
            "Socket.LootContainer.Medical.Lockers_02.Door_02",
            null,
            1,
            null,
            null,
            ImmutableArray<EnvironmentPropsBatch4MaterialOverride>.Empty,
            2),
        new EnvironmentPropsBatch4LootContainerDefinition(
            "DA_LootContainer_Lockers_03",
            "/Game/Pioneer/Environment/Props/Research/Lockers_03/DA_LootContainer_Lockers_03",
            "Socket.LootContainer.Medical.Lockers_03.Door_01",
            null,
            1,
            null,
            null,
            ImmutableArray<EnvironmentPropsBatch4MaterialOverride>.Empty,
            2),
        new EnvironmentPropsBatch4LootContainerDefinition(
            "DA_LootContainer_Rsr_Machine_M_01_A",
            "/Game/Pioneer/Environment/Props/Research/Machine_M_01/DA_LootContainer_Rsr_Machine_M_01_A",
            "Socket.LootContainer.Industrial.RsrMachineM01.Door",
            null,
            1,
            true,
            null,
            ImmutableArray<EnvironmentPropsBatch4MaterialOverride>.Empty,
            2)
    );

    /// <summary>Decoded FX/audio settings for <c>DA_Extractor_Laserbeacon</c>.</summary>
    public static EnvironmentPropsBatch4LaserBeaconDefinition ExtractorLaserBeacon { get; } = new(
        "DA_Extractor_Laserbeacon",
        "/Game/Pioneer/Environment/Props/Interactables/Probe_02/DA_Extractor_Laserbeacon",
        true,
        2,
        "/Game/Pioneer/Effects/Systems/Gameplay/WorldActivities/Extractor/NS_Extractor_Beam.NS_Extractor_Beam",
        false,
        true,
        true,
        "/Game/Pioneer/Audio/Interactables/Extractor/Extractor_LaserBeacon.Extractor_LaserBeacon");

    /// <summary>Decoded trajectory/shake curves for <c>DA_Probe_02_IndividualRocketTakeOff</c>; unresolved refs remain <c>null</c>.</summary>
    public static EnvironmentPropsBatch4RocketTakeOffDefinition ProbeRocketTakeOff { get; } = new(
        "DA_Probe_02_IndividualRocketTakeOff",
        "/Game/Pioneer/Environment/Props/Interactables/Probe_02/DA_Probe_02_IndividualRocketTakeOff",
        null,
        new EnvironmentPropsBatch4Vector3(3d, 3d, 1d),
        ImmutableArray.Create<EnvironmentPropsBatch4CurveKey>(
            item1: new EnvironmentPropsBatch4CurveKey(0d, 0d, "Linear", 0d, 0d),
            item2: new EnvironmentPropsBatch4CurveKey(0.130819d, 0.787998d, "Cubic", 2.191412d, 2.191412d),
            item3: new EnvironmentPropsBatch4CurveKey(0.456327d, 1d, "Cubic", 0d, 0d)
        ),
        ImmutableArray.Create<EnvironmentPropsBatch4CurveKey>(
            item1: new EnvironmentPropsBatch4CurveKey(0d, 1d, "Linear", 0d, 0d),
            item2: new EnvironmentPropsBatch4CurveKey(0.9d, 1d, "Linear", 0d, 0d),
            item3: new EnvironmentPropsBatch4CurveKey(1d, 0d, "Linear", 0d, 0d)
        ),
        null,
        null,
        null,
        null,
        null,
        null);

    /// <summary>Decoded FX/audio/decal/camera-shake settings for <c>DA_Effect_TimedMine_NoExplosion_PreExplosion</c>.</summary>
    public static EnvironmentPropsBatch4TimedMinePreExplosionDefinition TimedMinePreExplosion { get; } = new(
        "DA_Effect_TimedMine_NoExplosion_PreExplosion",
        "/Game/Pioneer/Environment/Props/Interactables/Quests/Release2_0/Quest_SpawnedItem_TimedMine_NoExplosion/DA_Effect_TimedMine_NoExplosion_PreExplosion",
        true,
        true,
        30d,
        "/Game/Pioneer/Audio/Gadgets/TimedBomb/TimedBomb_Triggered.TimedBomb_Triggered",
        0.1d,
        5000d,
        15000d,
        "/Game/Pioneer/Items/Projectiles/Shared/Blockout/projectile_materials/M_ProjectileImpactDecal_Generic.M_ProjectileImpactDecal_Generic",
        new EnvironmentPropsBatch4Vector3(4d, 16d, 16d),
        2d,
        ImmutableArray.Create<EnvironmentPropsBatch4SurfaceDecalMapping>(
            item: new EnvironmentPropsBatch4SurfaceDecalMapping("SurfaceType9", null)),
        null,
        5000d,
        20000d);
}
