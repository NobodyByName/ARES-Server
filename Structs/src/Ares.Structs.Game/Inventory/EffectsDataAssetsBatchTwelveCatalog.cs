using System.Collections.Immutable;

namespace Ares.Structs.Game.Inventory;

/// <summary>
/// Verified cooked <c>NiagaraSettings</c> properties for an effects data asset in batch 12.
/// Absent fields remain explicitly <c>null</c>.
/// </summary>
public sealed record EffectsDataAssetsBatch12NiagaraSettings(
    bool? AttachToComponent,
    int? AttachmentRule,
    string? DefaultNiagaraSystemPath,
    bool? CastShadow);

/// <summary>
/// Verified cooked <c>AudioSettings</c> properties for an effects data asset in batch 12.
/// Absent fields remain explicitly <c>null</c>.
/// </summary>
public sealed record EffectsDataAssetsBatch12AudioSettings(
    bool? AttachToComponent,
    int? AttachmentRule,
    double? NormalOffset,
    string? DefaultSoundPath,
    double? FadeInTime,
    double? FadeOutTime,
    double? RandomMaxStartTime);

/// <summary>
/// Verified cooked <c>CameraShakeSettings</c> properties for an effects data asset in batch 12.
/// Unresolved import target paths and absent fields remain explicitly <c>null</c>.
/// </summary>
public sealed record EffectsDataAssetsBatch12CameraShakeSettings(
    bool? EnableCameraShake,
    int? CameraShakeClassImport,
    string? CameraShakeClassPath,
    double? CameraShakeInnerRadius,
    double? CameraShakeOuterRadius);

/// <summary>
/// Verified cooked properties for an effects data asset (<c>DA_*</c>) in batch 12.
/// Absent setting groups remain explicitly <c>null</c>.
/// </summary>
public sealed record EffectsDataAssetsBatch12Definition(
    string Name,
    string Category,
    string DataAssetPackage,
    EffectsDataAssetsBatch12NiagaraSettings? NiagaraSettings,
    EffectsDataAssetsBatch12AudioSettings? AudioSettings,
    EffectsDataAssetsBatch12CameraShakeSettings? CameraShakeSettings);

/// <summary>
/// Effects data assets batch 12 (25 packages / 25 complete <c>ScriptImport:8161d736ce20790</c>
/// exports under <c>Gameplay/</c>; 147 remaining) extracted from cooked Arc Raiders 2.3.0
/// (UE 5.7.4, CL1438640) assets under <c>/Game/Pioneer/Effects/DataAssets/</c>.
/// </summary>
public static class EffectsDataAssetsBatchTwelveCatalog
{
    /// <summary>All 25 extracted effects data asset definitions in batch 12.</summary>
    public static ImmutableArray<EffectsDataAssetsBatch12Definition> All { get; } =
    [
        new(
            Name: "DA_LandedProbe_BlowHatch",
            Category: "Gameplay",
            DataAssetPackage: "/Game/Pioneer/Effects/DataAssets/Gameplay/DA_LandedProbe_BlowHatch",
            NiagaraSettings: new EffectsDataAssetsBatch12NiagaraSettings(
                AttachToComponent: true,
                AttachmentRule: 2,
                DefaultNiagaraSystemPath: "/Game/Pioneer/Effects/Systems/Enemies/Wasabi/Damage/PSN_PartDestruction_XS.PSN_PartDestruction_XS",
                CastShadow: null),
            AudioSettings: new EffectsDataAssetsBatch12AudioSettings(
                AttachToComponent: true,
                AttachmentRule: 2,
                NormalOffset: null,
                DefaultSoundPath: "/Game/Pioneer/Audio/Interactables/ARCProbe/ARC_CargoShip_BlowHatch.ARC_CargoShip_BlowHatch",
                FadeInTime: null,
                FadeOutTime: null,
                RandomMaxStartTime: null),
            CameraShakeSettings: null),
        new(
            Name: "DA_LandedProbe_BreachComplete",
            Category: "Gameplay",
            DataAssetPackage: "/Game/Pioneer/Effects/DataAssets/Gameplay/DA_LandedProbe_BreachComplete",
            NiagaraSettings: null,
            AudioSettings: new EffectsDataAssetsBatch12AudioSettings(
                AttachToComponent: true,
                AttachmentRule: 2,
                NormalOffset: null,
                DefaultSoundPath: "/Game/Pioneer/Audio/Interactables/DoorBreach/DoorBreach_Complete.DoorBreach_Complete",
                FadeInTime: null,
                FadeOutTime: null,
                RandomMaxStartTime: null),
            CameraShakeSettings: null),
        new(
            Name: "DA_LandedProbe_BreachLoop",
            Category: "Gameplay",
            DataAssetPackage: "/Game/Pioneer/Effects/DataAssets/Gameplay/DA_LandedProbe_BreachLoop",
            NiagaraSettings: null,
            AudioSettings: new EffectsDataAssetsBatch12AudioSettings(
                AttachToComponent: true,
                AttachmentRule: 2,
                NormalOffset: null,
                DefaultSoundPath: "/Game/Pioneer/Audio/Interactables/ARCProbe/ARCProbe_BreachProgress.ARCProbe_BreachProgress",
                FadeInTime: null,
                FadeOutTime: null,
                RandomMaxStartTime: null),
            CameraShakeSettings: null),
        new(
            Name: "DA_LandedProbe_LensFlare",
            Category: "Gameplay",
            DataAssetPackage: "/Game/Pioneer/Effects/DataAssets/Gameplay/DA_LandedProbe_LensFlare",
            NiagaraSettings: new EffectsDataAssetsBatch12NiagaraSettings(
                AttachToComponent: true,
                AttachmentRule: 2,
                DefaultNiagaraSystemPath: "/Game/Pioneer/Effects/Systems/Lensflare/NS_Lensflare_Simple_Blinking.NS_Lensflare_Simple_Blinking",
                CastShadow: null),
            AudioSettings: null,
            CameraShakeSettings: null),
        new(
            Name: "DA_LightningStrikeAnticipationBlockout",
            Category: "Gameplay",
            DataAssetPackage: "/Game/Pioneer/Effects/DataAssets/Gameplay/DA_LightningStrikeAnticipationBlockout",
            NiagaraSettings: new EffectsDataAssetsBatch12NiagaraSettings(
                AttachToComponent: null,
                AttachmentRule: null,
                DefaultNiagaraSystemPath: "/Game/Pioneer/Effects/Systems/Environment/NS_LightningStrike_Anticipation.NS_LightningStrike_Anticipation",
                CastShadow: null),
            AudioSettings: new EffectsDataAssetsBatch12AudioSettings(
                AttachToComponent: null,
                AttachmentRule: null,
                NormalOffset: null,
                DefaultSoundPath: "/Game/Pioneer/Audio/World/Ambience/Weather/Thunder/PreLightning.PreLightning",
                FadeInTime: null,
                FadeOutTime: null,
                RandomMaxStartTime: null),
            CameraShakeSettings: null),
        new(
            Name: "DA_LightningStrikeBlockout",
            Category: "Gameplay",
            DataAssetPackage: "/Game/Pioneer/Effects/DataAssets/Gameplay/DA_LightningStrikeBlockout",
            NiagaraSettings: new EffectsDataAssetsBatch12NiagaraSettings(
                AttachToComponent: null,
                AttachmentRule: null,
                DefaultNiagaraSystemPath: "/Game/Pioneer/Effects/Systems/Environment/NS_LightningStrike.NS_LightningStrike",
                CastShadow: null),
            AudioSettings: null,
            CameraShakeSettings: null),
        new(
            Name: "DA_Monolith_IntroSequence",
            Category: "Gameplay",
            DataAssetPackage: "/Game/Pioneer/Effects/DataAssets/Gameplay/DA_Monolith_IntroSequence",
            NiagaraSettings: new EffectsDataAssetsBatch12NiagaraSettings(
                AttachToComponent: null,
                AttachmentRule: null,
                DefaultNiagaraSystemPath: "/Game/Pioneer/Effects/Systems/Enemies/Monolith/NS_Monolith_HeatShield.NS_Monolith_HeatShield",
                CastShadow: null),
            AudioSettings: new EffectsDataAssetsBatch12AudioSettings(
                AttachToComponent: true,
                AttachmentRule: 2,
                NormalOffset: 200,
                DefaultSoundPath: "/Game/Pioneer/Audio/Drones/Monolith/Monolith_OrbitalEntry.Monolith_OrbitalEntry",
                FadeInTime: null,
                FadeOutTime: 20,
                RandomMaxStartTime: null),
            CameraShakeSettings: new EffectsDataAssetsBatch12CameraShakeSettings(
                EnableCameraShake: true,
                CameraShakeClassImport: null,
                CameraShakeClassPath: null,
                CameraShakeInnerRadius: 1000,
                CameraShakeOuterRadius: 5000)),
        new(
            Name: "DA_NightclubCompletionEffect",
            Category: "Gameplay",
            DataAssetPackage: "/Game/Pioneer/Effects/DataAssets/Gameplay/DA_NightclubCompletionEffect",
            NiagaraSettings: null,
            AudioSettings: null,
            CameraShakeSettings: null),
        new(
            Name: "DA_PowerStation_Activate",
            Category: "Gameplay",
            DataAssetPackage: "/Game/Pioneer/Effects/DataAssets/Gameplay/DA_PowerStation_Activate",
            NiagaraSettings: new EffectsDataAssetsBatch12NiagaraSettings(
                AttachToComponent: true,
                AttachmentRule: 2,
                DefaultNiagaraSystemPath: "/Game/Pioneer/Effects/Systems/Explosion/DynamicObjects/NS_ElectricalBox_Short.NS_ElectricalBox_Short",
                CastShadow: null),
            AudioSettings: new EffectsDataAssetsBatch12AudioSettings(
                AttachToComponent: null,
                AttachmentRule: null,
                NormalOffset: null,
                DefaultSoundPath: "/Game/Pioneer/Audio/Interactables/PowerStation/PowerStation_InsertBatteryActivate.PowerStation_InsertBatteryActivate",
                FadeInTime: null,
                FadeOutTime: 2,
                RandomMaxStartTime: null),
            CameraShakeSettings: null),
        new(
            Name: "DA_PuzzleRelay_Activate",
            Category: "Gameplay",
            DataAssetPackage: "/Game/Pioneer/Effects/DataAssets/Gameplay/DA_PuzzleRelay_Activate",
            NiagaraSettings: new EffectsDataAssetsBatch12NiagaraSettings(
                AttachToComponent: true,
                AttachmentRule: 2,
                DefaultNiagaraSystemPath: null,
                CastShadow: null),
            AudioSettings: new EffectsDataAssetsBatch12AudioSettings(
                AttachToComponent: true,
                AttachmentRule: 2,
                NormalOffset: 50,
                DefaultSoundPath: "/Game/Pioneer/Audio/Interactables/DoorPuzzle/DoorPuzzle_RelayLight_Success.DoorPuzzle_RelayLight_Success",
                FadeInTime: null,
                FadeOutTime: null,
                RandomMaxStartTime: null),
            CameraShakeSettings: null),
        new(
            Name: "DA_PuzzleRelay_Complete",
            Category: "Gameplay",
            DataAssetPackage: "/Game/Pioneer/Effects/DataAssets/Gameplay/DA_PuzzleRelay_Complete",
            NiagaraSettings: new EffectsDataAssetsBatch12NiagaraSettings(
                AttachToComponent: true,
                AttachmentRule: 2,
                DefaultNiagaraSystemPath: null,
                CastShadow: null),
            AudioSettings: new EffectsDataAssetsBatch12AudioSettings(
                AttachToComponent: true,
                AttachmentRule: 2,
                NormalOffset: 50,
                DefaultSoundPath: "/Game/Pioneer/Audio/Interactables/DoorPuzzle/DoorPuzzle_RelayLight_SuccessComplete.DoorPuzzle_RelayLight_SuccessComplete",
                FadeInTime: null,
                FadeOutTime: null,
                RandomMaxStartTime: null),
            CameraShakeSettings: null),
        new(
            Name: "DA_Redirection_CollectorTransmitter_Beam",
            Category: "Gameplay",
            DataAssetPackage: "/Game/Pioneer/Effects/DataAssets/Gameplay/DA_Redirection_CollectorTransmitter_Beam",
            NiagaraSettings: new EffectsDataAssetsBatch12NiagaraSettings(
                AttachToComponent: true,
                AttachmentRule: null,
                DefaultNiagaraSystemPath: "/Game/Pioneer/Effects/Systems/Gameplay/NS_MapCondition_Beam_Wide_Local_Flickering.NS_MapCondition_Beam_Wide_Local_Flickering",
                CastShadow: null),
            AudioSettings: new EffectsDataAssetsBatch12AudioSettings(
                AttachToComponent: true,
                AttachmentRule: 2,
                NormalOffset: null,
                DefaultSoundPath: "/Game/Pioneer/Audio/Gadgets/Transmitter/Transmitter_Flicker.Transmitter_Flicker",
                FadeInTime: null,
                FadeOutTime: null,
                RandomMaxStartTime: null),
            CameraShakeSettings: null),
        new(
            Name: "DA_Redirection_RandomDebris_DebrisShower",
            Category: "Gameplay",
            DataAssetPackage: "/Game/Pioneer/Effects/DataAssets/Gameplay/DA_Redirection_RandomDebris_DebrisShower",
            NiagaraSettings: new EffectsDataAssetsBatch12NiagaraSettings(
                AttachToComponent: null,
                AttachmentRule: null,
                DefaultNiagaraSystemPath: "/Game/Pioneer/Effects/Prototype/Redirection/NS_Redirection_RandomDebris_DebrisShower.NS_Redirection_RandomDebris_DebrisShower",
                CastShadow: null),
            AudioSettings: new EffectsDataAssetsBatch12AudioSettings(
                AttachToComponent: null,
                AttachmentRule: 2,
                NormalOffset: null,
                DefaultSoundPath: "/Game/Pioneer/Audio/Effects/IncomingDebris/SonicBoom.SonicBoom",
                FadeInTime: null,
                FadeOutTime: null,
                RandomMaxStartTime: null),
            CameraShakeSettings: null),
        new(
            Name: "DA_Redirection_TransmitterBeacon_Beam",
            Category: "Gameplay",
            DataAssetPackage: "/Game/Pioneer/Effects/DataAssets/Gameplay/DA_Redirection_TransmitterBeacon_Beam",
            NiagaraSettings: new EffectsDataAssetsBatch12NiagaraSettings(
                AttachToComponent: true,
                AttachmentRule: null,
                DefaultNiagaraSystemPath: "/Game/Pioneer/Effects/Systems/Gameplay/NS_MapCondition_Beam_Local.NS_MapCondition_Beam_Local",
                CastShadow: null),
            AudioSettings: new EffectsDataAssetsBatch12AudioSettings(
                AttachToComponent: null,
                AttachmentRule: 2,
                NormalOffset: 30,
                DefaultSoundPath: "/Game/Pioneer/Audio/Gadgets/Transmitter/Transmitter.Transmitter",
                FadeInTime: null,
                FadeOutTime: 0.1,
                RandomMaxStartTime: null),
            CameraShakeSettings: null),
        new(
            Name: "DA_Redirection_TransmitterBeacon_HarmlessDebris",
            Category: "Gameplay",
            DataAssetPackage: "/Game/Pioneer/Effects/DataAssets/Gameplay/DA_Redirection_TransmitterBeacon_HarmlessDebris",
            NiagaraSettings: new EffectsDataAssetsBatch12NiagaraSettings(
                AttachToComponent: true,
                AttachmentRule: null,
                DefaultNiagaraSystemPath: "/Game/Pioneer/Effects/Prototype/Redirection/NS_Redirection_DebrisShower.NS_Redirection_DebrisShower",
                CastShadow: null),
            AudioSettings: new EffectsDataAssetsBatch12AudioSettings(
                AttachToComponent: null,
                AttachmentRule: 2,
                NormalOffset: null,
                DefaultSoundPath: null,
                FadeInTime: null,
                FadeOutTime: null,
                RandomMaxStartTime: null),
            CameraShakeSettings: null),
        new(
            Name: "DA_ResupplyDrop_Contrail",
            Category: "Gameplay",
            DataAssetPackage: "/Game/Pioneer/Effects/DataAssets/Gameplay/DA_ResupplyDrop_Contrail",
            NiagaraSettings: new EffectsDataAssetsBatch12NiagaraSettings(
                AttachToComponent: true,
                AttachmentRule: 0,
                DefaultNiagaraSystemPath: "/Game/Pioneer/Effects/Systems/Gameplay/NS_ResupplyDrop_Contrails.NS_ResupplyDrop_Contrails",
                CastShadow: null),
            AudioSettings: new EffectsDataAssetsBatch12AudioSettings(
                AttachToComponent: true,
                AttachmentRule: 2,
                NormalOffset: null,
                DefaultSoundPath: "/Game/Pioneer/Audio/Interactables/SupplyDrops/SupplyDrop_ConTrail.SupplyDrop_ConTrail",
                FadeInTime: 1,
                FadeOutTime: 1,
                RandomMaxStartTime: 2),
            CameraShakeSettings: null),
        new(
            Name: "DA_ResupplyDrop_ParachuteLoop",
            Category: "Gameplay",
            DataAssetPackage: "/Game/Pioneer/Effects/DataAssets/Gameplay/DA_ResupplyDrop_ParachuteLoop",
            NiagaraSettings: null,
            AudioSettings: new EffectsDataAssetsBatch12AudioSettings(
                AttachToComponent: true,
                AttachmentRule: 2,
                NormalOffset: null,
                DefaultSoundPath: "/Game/Pioneer/Audio/Interactables/SupplyDrops/SupplyDrop_Parachute.SupplyDrop_Parachute",
                FadeInTime: 2,
                FadeOutTime: 1.5,
                RandomMaxStartTime: null),
            CameraShakeSettings: new EffectsDataAssetsBatch12CameraShakeSettings(
                EnableCameraShake: true,
                CameraShakeClassImport: -2,
                CameraShakeClassPath: null,
                CameraShakeInnerRadius: 300,
                CameraShakeOuterRadius: 3000)),
        new(
            Name: "DA_ResupplyDrop_TetherLineBreak",
            Category: "Gameplay",
            DataAssetPackage: "/Game/Pioneer/Effects/DataAssets/Gameplay/DA_ResupplyDrop_TetherLineBreak",
            NiagaraSettings: new EffectsDataAssetsBatch12NiagaraSettings(
                AttachToComponent: null,
                AttachmentRule: 2,
                DefaultNiagaraSystemPath: "/Game/Pioneer/Effects/Systems/Gameplay/NS_ResupplyDrop_Balloon.NS_ResupplyDrop_Balloon",
                CastShadow: true),
            AudioSettings: new EffectsDataAssetsBatch12AudioSettings(
                AttachToComponent: null,
                AttachmentRule: 2,
                NormalOffset: null,
                DefaultSoundPath: "/Game/Pioneer/Audio/Interactables/SupplyDrops/SupplyDrop_CableBreak.SupplyDrop_CableBreak",
                FadeInTime: null,
                FadeOutTime: null,
                RandomMaxStartTime: null),
            CameraShakeSettings: null),
        new(
            Name: "DA_Skybucket_IntroSmoke",
            Category: "Gameplay",
            DataAssetPackage: "/Game/Pioneer/Effects/DataAssets/Gameplay/DA_Skybucket_IntroSmoke",
            NiagaraSettings: new EffectsDataAssetsBatch12NiagaraSettings(
                AttachToComponent: true,
                AttachmentRule: null,
                DefaultNiagaraSystemPath: "/Game/Pioneer/Effects/Systems/Gameplay/NS_Skybucket_IntroSmoke.NS_Skybucket_IntroSmoke",
                CastShadow: null),
            AudioSettings: new EffectsDataAssetsBatch12AudioSettings(
                AttachToComponent: null,
                AttachmentRule: null,
                NormalOffset: null,
                DefaultSoundPath: "/Game/Pioneer/Audio/Interactables/ExtractionPoints/Extraction_SkyBucket_Smoke.Extraction_SkyBucket_Smoke",
                FadeInTime: null,
                FadeOutTime: null,
                RandomMaxStartTime: null),
            CameraShakeSettings: null),
        new(
            Name: "DA_Skybucket_Thrusters",
            Category: "Gameplay",
            DataAssetPackage: "/Game/Pioneer/Effects/DataAssets/Gameplay/DA_Skybucket_Thrusters",
            NiagaraSettings: new EffectsDataAssetsBatch12NiagaraSettings(
                AttachToComponent: true,
                AttachmentRule: null,
                DefaultNiagaraSystemPath: "/Game/Pioneer/Effects/Systems/Gameplay/NS_Skybucket_Thrusters.NS_Skybucket_Thrusters",
                CastShadow: null),
            AudioSettings: new EffectsDataAssetsBatch12AudioSettings(
                AttachToComponent: null,
                AttachmentRule: null,
                NormalOffset: null,
                DefaultSoundPath: "/Game/Pioneer/Audio/Interactables/ExtractionPoints/Extraction_SkyBucket_RocketBoosters.Extraction_SkyBucket_RocketBoosters",
                FadeInTime: null,
                FadeOutTime: 3,
                RandomMaxStartTime: null),
            CameraShakeSettings: null),
        new(
            Name: "DA_SmallFlyingDrone_IntroSequence",
            Category: "Gameplay",
            DataAssetPackage: "/Game/Pioneer/Effects/DataAssets/Gameplay/DA_SmallFlyingDrone_IntroSequence",
            NiagaraSettings: new EffectsDataAssetsBatch12NiagaraSettings(
                AttachToComponent: true,
                AttachmentRule: null,
                DefaultNiagaraSystemPath: "/Game/Pioneer/Effects/Systems/Enemies/Drone/NS_Drone_SoftLandingSequence_Small.NS_Drone_SoftLandingSequence_Small",
                CastShadow: null),
            AudioSettings: new EffectsDataAssetsBatch12AudioSettings(
                AttachToComponent: true,
                AttachmentRule: 2,
                NormalOffset: 200,
                DefaultSoundPath: "/Game/Pioneer/Audio/Drones/Drone_AirDrop/Drone_AirDrop_Small_Incoming.Drone_AirDrop_Small_Incoming",
                FadeInTime: null,
                FadeOutTime: 20,
                RandomMaxStartTime: null),
            CameraShakeSettings: new EffectsDataAssetsBatch12CameraShakeSettings(
                EnableCameraShake: true,
                CameraShakeClassImport: null,
                CameraShakeClassPath: null,
                CameraShakeInnerRadius: 1000,
                CameraShakeOuterRadius: 5000)),
        new(
            Name: "DA_ToxicSludgeEffect",
            Category: "Gameplay",
            DataAssetPackage: "/Game/Pioneer/Effects/DataAssets/Gameplay/DA_ToxicSludgeEffect",
            NiagaraSettings: new EffectsDataAssetsBatch12NiagaraSettings(
                AttachToComponent: null,
                AttachmentRule: null,
                DefaultNiagaraSystemPath: "/Game/Pioneer/Effects/Systems/Gameplay/WorldActivities/NS_ToxicSwamp_SludgeBubbles.NS_ToxicSwamp_SludgeBubbles",
                CastShadow: null),
            AudioSettings: null,
            CameraShakeSettings: null),
        new(
            Name: "DA_TubeRequestTerminal_Activate",
            Category: "Gameplay",
            DataAssetPackage: "/Game/Pioneer/Effects/DataAssets/Gameplay/DA_TubeRequestTerminal_Activate",
            NiagaraSettings: null,
            AudioSettings: new EffectsDataAssetsBatch12AudioSettings(
                AttachToComponent: true,
                AttachmentRule: 2,
                NormalOffset: null,
                DefaultSoundPath: null,
                FadeInTime: null,
                FadeOutTime: 1,
                RandomMaxStartTime: null),
            CameraShakeSettings: null),
        new(
            Name: "DA_TubeRequestTerminal_Delivery",
            Category: "Gameplay",
            DataAssetPackage: "/Game/Pioneer/Effects/DataAssets/Gameplay/DA_TubeRequestTerminal_Delivery",
            NiagaraSettings: null,
            AudioSettings: new EffectsDataAssetsBatch12AudioSettings(
                AttachToComponent: true,
                AttachmentRule: 2,
                NormalOffset: null,
                DefaultSoundPath: "/Game/Pioneer/Audio/Interactables/TubeDelivery/TubeDelivery_Terminal_TubeDelivered.TubeDelivery_Terminal_TubeDelivered",
                FadeInTime: null,
                FadeOutTime: 2,
                RandomMaxStartTime: null),
            CameraShakeSettings: null),
        new(
            Name: "DA_Turbulence_Flyover",
            Category: "Gameplay",
            DataAssetPackage: "/Game/Pioneer/Effects/DataAssets/Gameplay/DA_Turbulence_Flyover",
            NiagaraSettings: new EffectsDataAssetsBatch12NiagaraSettings(
                AttachToComponent: true,
                AttachmentRule: 0,
                DefaultNiagaraSystemPath: "/Game/Pioneer/Effects/Systems/Environment/NS_Turbulence_Flyover.NS_Turbulence_Flyover",
                CastShadow: null),
            AudioSettings: new EffectsDataAssetsBatch12AudioSettings(
                AttachToComponent: true,
                AttachmentRule: 2,
                NormalOffset: null,
                DefaultSoundPath: "/Game/Pioneer/Audio/Drones/Frigate/Frigate_Intro.Frigate_Intro",
                FadeInTime: null,
                FadeOutTime: 5,
                RandomMaxStartTime: null),
            CameraShakeSettings: null),
    ];
}
