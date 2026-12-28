using System.Collections.Immutable;

namespace Ares.Structs.Game.Inventory;

/// <summary>Single weighted row inside a cooked <c>DA_BreachItemSelection_*</c> data asset.</summary>
public sealed record BreachItemSelectionEntry(
    int ItemImport,
    string? ItemAssetPath,
    int StackSize,
    double ProbabilityWeight);

/// <summary>Cooked <c>DA_BreachItemSelection_*</c> table definition from <c>next-batch-interactables.json</c>.</summary>
public sealed record BreachItemSelectionTableDefinition(
    string Name,
    string DataAssetPath,
    ImmutableArray<BreachItemSelectionEntry> Entries);

/// <summary>Cooked effect data asset (<c>NiagaraSettings</c>, <c>AudioSettings</c>, <c>CameraShakeSettings</c>, <c>ForceFeedbackSettings</c>).</summary>
public sealed record InteractableEffectDefinition(
    string Name,
    string DataAssetPath,
    bool? NiagaraAttachToComponent,
    int? NiagaraAttachmentRule,
    string? NiagaraSystemPath,
    bool? AudioAttachToComponent,
    int? AudioAttachmentRule,
    int? AudioNormalOffset,
    double? AudioFadeOutTime,
    string? AudioDefaultSoundPath,
    bool? EnableCameraShake,
    int? CameraShakeClassImport,
    string? CameraShakeClassPath,
    double? CameraShakeInnerRadius,
    double? CameraShakeOuterRadius,
    bool? ForceFeedbackLooping,
    string? TrailingUnverifiedPayload);

/// <summary>Cooked ladder logic data asset (<c>DA_ExtractionLadderLogicData</c>, <c>DA_LadderLogicData</c>).</summary>
public sealed record LadderLogicDefinition(
    string Name,
    string DataAssetPath,
    int ClimableLadderBaseBpImport,
    string? ClimableLadderBaseBpPath);

/// <summary>Single entry in <c>InteractionAnimations</c> on a cooked interaction animation data asset.</summary>
public sealed record InteractionAnimationEntry(
    int AnimationType,
    int SimpleAnimationSequenceImport,
    string? SimpleAnimationSequencePath,
    int SimpleValidationCount,
    double TimeThreshold);

/// <summary>Cooked interaction animation data asset (<c>DA_Ladder_InteractionAnimation</c>, <c>DA_InteractionAnimation_ScavengeHold</c>).</summary>
public sealed record InteractionAnimationDefinition(
    string Name,
    string DataAssetPath,
    int? AttachmentAlignmentType,
    string? RequestedLocoState,
    double? HeightThresholdToTriggerCrouch,
    ImmutableArray<InteractionAnimationEntry> InteractionAnimations);

/// <summary>Single weighted requirement row inside a cooked <c>DA_RequiredItemTable_*</c> asset.</summary>
public sealed record RequiredItemEntry(
    int RequiredItemImport,
    string? RequiredItemAssetPath,
    int MinAmount,
    int MaxAmount,
    double Weight);

/// <summary>Cooked <c>DA_RequiredItemTable_*</c> definition for FloodedPowerhouse and Nightclub puzzles.</summary>
public sealed record RequiredItemTableDefinition(
    string Name,
    string DataAssetPath,
    ImmutableArray<RequiredItemEntry> Entries);

/// <summary>
/// Verified catalog of all 24 cooked <c>DA_*</c> assets under <c>/Game/Pioneer/Interactables/</c>
/// extracted from <c>next-batch-interactables.json</c>. Absent and unresolved references remain explicitly <see langword="null"/>.
/// </summary>
public static class InteractablesCatalog
{
    /// <summary>Breach item selection table for ARC interactables.</summary>
    public static BreachItemSelectionTableDefinition BreachArc { get; } = new(
        Name: "DA_BreachItemSelection_ARC",
        DataAssetPath: "/Game/Pioneer/Interactables/BreachItemSelectionTables/DA_BreachItemSelection_ARC",
        Entries:
        [
            new BreachItemSelectionEntry(-4, null, 2, 1.0),
            new BreachItemSelectionEntry(-4, null, 2, 1.0),
            new BreachItemSelectionEntry(-4, null, 2, 1.0),
            new BreachItemSelectionEntry(-5, null, 1, 0.2),
            new BreachItemSelectionEntry(-6, null, 1, 0.2),
        ]);

    /// <summary>Default breach item selection table.</summary>
    public static BreachItemSelectionTableDefinition BreachDefault { get; } = new(
        Name: "DA_BreachItemSelection_Default",
        DataAssetPath: "/Game/Pioneer/Interactables/BreachItemSelectionTables/DA_BreachItemSelection_Default",
        Entries: [new BreachItemSelectionEntry(-4, null, 1, 1.0)]);

    /// <summary>Door breach item selection table.</summary>
    public static BreachItemSelectionTableDefinition BreachDoor { get; } = new(
        Name: "DA_BreachItemSelection_Door",
        DataAssetPath: "/Game/Pioneer/Interactables/BreachItemSelectionTables/DA_BreachItemSelection_Door",
        Entries: [new BreachItemSelectionEntry(-4, null, 2, 1.0)]);

    /// <summary>Electrical breach item selection table.</summary>
    public static BreachItemSelectionTableDefinition BreachElectrical { get; } = new(
        Name: "DA_BreachItemSelection_Electrical",
        DataAssetPath: "/Game/Pioneer/Interactables/BreachItemSelectionTables/DA_BreachItemSelection_Electrical",
        Entries:
        [
            new BreachItemSelectionEntry(-6, null, 2, 1.0),
            new BreachItemSelectionEntry(-5, null, 2, 1.0),
            new BreachItemSelectionEntry(-5, null, 2, 1.0),
            new BreachItemSelectionEntry(-4, null, 1, 0.2),
            new BreachItemSelectionEntry(-7, null, 1, 0.2),
        ]);

    /// <summary>Industrial breach item selection table.</summary>
    public static BreachItemSelectionTableDefinition BreachIndustrial { get; } = new(
        Name: "DA_BreachItemSelection_Industrial",
        DataAssetPath: "/Game/Pioneer/Interactables/BreachItemSelectionTables/DA_BreachItemSelection_Industrial",
        Entries:
        [
            new BreachItemSelectionEntry(-5, null, 2, 1.0),
            new BreachItemSelectionEntry(-4, null, 2, 1.0),
            new BreachItemSelectionEntry(-5, null, 2, 1.0),
            new BreachItemSelectionEntry(-6, null, 1, 0.2),
            new BreachItemSelectionEntry(-6, null, 1, 0.2),
        ]);

    /// <summary>Mechanical breach item selection table.</summary>
    public static BreachItemSelectionTableDefinition BreachMechanical { get; } = new(
        Name: "DA_BreachItemSelection_Mechanical",
        DataAssetPath: "/Game/Pioneer/Interactables/BreachItemSelectionTables/DA_BreachItemSelection_Mechanical",
        Entries:
        [
            new BreachItemSelectionEntry(-7, null, 2, 1.0),
            new BreachItemSelectionEntry(-6, null, 2, 1.0),
            new BreachItemSelectionEntry(-4, null, 2, 1.0),
            new BreachItemSelectionEntry(-5, null, 1, 0.2),
            new BreachItemSelectionEntry(-5, null, 1, 0.2),
        ]);

    /// <summary>Security breach item selection table.</summary>
    public static BreachItemSelectionTableDefinition BreachSecurity { get; } = new(
        Name: "DA_BreachItemSelection_Security",
        DataAssetPath: "/Game/Pioneer/Interactables/BreachItemSelectionTables/DA_BreachItemSelection_Security",
        Entries:
        [
            new BreachItemSelectionEntry(-5, null, 2, 1.0),
            new BreachItemSelectionEntry(-4, null, 2, 1.0),
            new BreachItemSelectionEntry(-5, null, 2, 1.0),
            new BreachItemSelectionEntry(-6, null, 1, 0.2),
            new BreachItemSelectionEntry(-6, null, 1, 0.2),
        ]);

    /// <summary>Technological breach item selection table.</summary>
    public static BreachItemSelectionTableDefinition BreachTechnological { get; } = new(
        Name: "DA_BreachItemSelection_Technological",
        DataAssetPath: "/Game/Pioneer/Interactables/BreachItemSelectionTables/DA_BreachItemSelection_Technological",
        Entries:
        [
            new BreachItemSelectionEntry(-6, null, 2, 1.0),
            new BreachItemSelectionEntry(-5, null, 2, 1.0),
            new BreachItemSelectionEntry(-5, null, 2, 1.0),
            new BreachItemSelectionEntry(-4, null, 1, 0.2),
            new BreachItemSelectionEntry(-7, null, 1, 0.2),
        ]);

    /// <summary>All 8 breach item selection tables.</summary>
    public static ImmutableArray<BreachItemSelectionTableDefinition> BreachTables { get; } =
    [
        BreachArc,
        BreachDefault,
        BreachDoor,
        BreachElectrical,
        BreachIndustrial,
        BreachMechanical,
        BreachSecurity,
        BreachTechnological,
    ];

    /// <summary>Frigate cargo drop effect (<c>DA_Drop_Frigate_Cargo</c>).</summary>
    public static InteractableEffectDefinition FrigateDropEffect { get; } = new(
        Name: "DA_Drop_Frigate_Cargo",
        DataAssetPath: "/Game/Pioneer/Interactables/Frigate/DA_Drop_Frigate_Cargo",
        NiagaraAttachToComponent: null,
        NiagaraAttachmentRule: null,
        NiagaraSystemPath: "/Game/Pioneer/Effects/Systems/Enemies/Frigate/NS_Frigate_CargoRoom_Steam.NS_Frigate_CargoRoom_Steam",
        AudioAttachToComponent: null,
        AudioAttachmentRule: null,
        AudioNormalOffset: 150,
        AudioFadeOutTime: 5.0,
        AudioDefaultSoundPath: null,
        EnableCameraShake: null,
        CameraShakeClassImport: null,
        CameraShakeClassPath: null,
        CameraShakeInnerRadius: 250.0,
        CameraShakeOuterRadius: 5000.0,
        ForceFeedbackLooping: null,
        TrailingUnverifiedPayload: null);

    /// <summary>Frigate cargo landing impact effect (<c>DA_Impact_Frigate_Cargo</c>).</summary>
    public static InteractableEffectDefinition FrigateImpactEffect { get; } = new(
        Name: "DA_Impact_Frigate_Cargo",
        DataAssetPath: "/Game/Pioneer/Interactables/Frigate/DA_Impact_Frigate_Cargo",
        NiagaraAttachToComponent: null,
        NiagaraAttachmentRule: null,
        NiagaraSystemPath: "/Game/Pioneer/Effects/Systems/Enemies/Frigate/NS_Frigate_Cargo_LandingImpact.NS_Frigate_Cargo_LandingImpact",
        AudioAttachToComponent: true,
        AudioAttachmentRule: null,
        AudioNormalOffset: 150,
        AudioFadeOutTime: 5.0,
        AudioDefaultSoundPath: "/Game/Pioneer/Audio/Drones/Frigate/Frigate_Cargo_Impact.Frigate_Cargo_Impact",
        EnableCameraShake: true,
        CameraShakeClassImport: -3,
        CameraShakeClassPath: null,
        CameraShakeInnerRadius: 250.0,
        CameraShakeOuterRadius: 5000.0,
        ForceFeedbackLooping: null,
        TrailingUnverifiedPayload: null);

    /// <summary>Frigate cargo thrusters effect (<c>DA_Thrusters_Frigate_Cargo</c>).</summary>
    public static InteractableEffectDefinition FrigateThrustersEffect { get; } = new(
        Name: "DA_Thrusters_Frigate_Cargo",
        DataAssetPath: "/Game/Pioneer/Interactables/Frigate/DA_Thrusters_Frigate_Cargo",
        NiagaraAttachToComponent: true,
        NiagaraAttachmentRule: 2,
        NiagaraSystemPath: "/Game/Pioneer/Effects/Systems/Enemies/Frigate/NS_Frigate_Cargo_Thruster.NS_Frigate_Cargo_Thruster",
        AudioAttachToComponent: true,
        AudioAttachmentRule: 2,
        AudioNormalOffset: 200,
        AudioFadeOutTime: 10.0,
        AudioDefaultSoundPath: "/Game/Pioneer/Audio/Drones/Frigate/Frigate_Cargo_Engine.Frigate_Cargo_Engine",
        EnableCameraShake: true,
        CameraShakeClassImport: null,
        CameraShakeClassPath: null,
        CameraShakeInnerRadius: 1000.0,
        CameraShakeOuterRadius: 5000.0,
        ForceFeedbackLooping: null,
        TrailingUnverifiedPayload: null);

    /// <summary>Flooded Powerhouse empty puzzle relay effect.</summary>
    public static InteractableEffectDefinition FloodedPowerhouseRelayEmpty { get; } = new(
        Name: "DA_PuzzleRelay_FloodedPowerhouse_Empty",
        DataAssetPath: "/Game/Pioneer/Interactables/Puzzles/FloodedPowerhouse/DA_PuzzleRelay_FloodedPowerhouse_Empty",
        NiagaraAttachToComponent: true,
        NiagaraAttachmentRule: 2,
        NiagaraSystemPath: null,
        AudioAttachToComponent: true,
        AudioAttachmentRule: 2,
        AudioNormalOffset: 50,
        AudioFadeOutTime: null,
        AudioDefaultSoundPath: null,
        EnableCameraShake: null,
        CameraShakeClassImport: null,
        CameraShakeClassPath: null,
        CameraShakeInnerRadius: null,
        CameraShakeOuterRadius: null,
        ForceFeedbackLooping: null,
        TrailingUnverifiedPayload: null);

    /// <summary>Flooded Powerhouse failure puzzle relay effect.</summary>
    public static InteractableEffectDefinition FloodedPowerhouseRelayFailure { get; } = new(
        Name: "DA_PuzzleRelay_FloodedPowerhouse_Failure",
        DataAssetPath: "/Game/Pioneer/Interactables/Puzzles/FloodedPowerhouse/DA_PuzzleRelay_FloodedPowerhouse_Failure",
        NiagaraAttachToComponent: true,
        NiagaraAttachmentRule: 2,
        NiagaraSystemPath: null,
        AudioAttachToComponent: true,
        AudioAttachmentRule: 2,
        AudioNormalOffset: 50,
        AudioFadeOutTime: null,
        AudioDefaultSoundPath: null,
        EnableCameraShake: null,
        CameraShakeClassImport: null,
        CameraShakeClassPath: null,
        CameraShakeInnerRadius: null,
        CameraShakeOuterRadius: null,
        ForceFeedbackLooping: null,
        TrailingUnverifiedPayload: null);

    /// <summary>Flooded Powerhouse incremental puzzle relay effect.</summary>
    public static InteractableEffectDefinition FloodedPowerhouseRelayIncremental { get; } = new(
        Name: "DA_PuzzleRelay_FloodedPowerhouse_Incremental",
        DataAssetPath: "/Game/Pioneer/Interactables/Puzzles/FloodedPowerhouse/DA_PuzzleRelay_FloodedPowerhouse_Incremental",
        NiagaraAttachToComponent: true,
        NiagaraAttachmentRule: 2,
        NiagaraSystemPath: null,
        AudioAttachToComponent: true,
        AudioAttachmentRule: 2,
        AudioNormalOffset: 50,
        AudioFadeOutTime: null,
        AudioDefaultSoundPath: "/Game/Pioneer/Audio/Interactables/DoorPuzzle/DoorPuzzle_RelayLight_Success.DoorPuzzle_RelayLight_Success",
        EnableCameraShake: null,
        CameraShakeClassImport: null,
        CameraShakeClassPath: null,
        CameraShakeInnerRadius: null,
        CameraShakeOuterRadius: null,
        ForceFeedbackLooping: null,
        TrailingUnverifiedPayload: null);

    /// <summary>Nightclub broken sparks effect (<c>DA_NightclubBrokenEffect</c>).</summary>
    public static InteractableEffectDefinition NightclubBrokenEffect { get; } = new(
        Name: "DA_NightclubBrokenEffect",
        DataAssetPath: "/Game/Pioneer/Interactables/Puzzles/Nightclub/DA_NightclubBrokenEffect",
        NiagaraAttachToComponent: null,
        NiagaraAttachmentRule: null,
        NiagaraSystemPath: "/Game/Pioneer/Effects/Systems/Gameplay/WorldActivities/NS_GenericSparks.NS_GenericSparks",
        AudioAttachToComponent: null,
        AudioAttachmentRule: null,
        AudioNormalOffset: null,
        AudioFadeOutTime: null,
        AudioDefaultSoundPath: "/Game/Pioneer/Audio/Interactables/Deforester/Deforester_ElectricalSparks.Deforester_ElectricalSparks",
        EnableCameraShake: null,
        CameraShakeClassImport: null,
        CameraShakeClassPath: null,
        CameraShakeInnerRadius: null,
        CameraShakeOuterRadius: null,
        ForceFeedbackLooping: true,
        TrailingUnverifiedPayload: null);

    /// <summary>All 7 interactable effect definitions (3 Frigate, 3 FloodedPowerhouse relays, 1 Nightclub).</summary>
    public static ImmutableArray<InteractableEffectDefinition> Effects { get; } =
    [
        FrigateDropEffect,
        FrigateImpactEffect,
        FrigateThrustersEffect,
        FloodedPowerhouseRelayEmpty,
        FloodedPowerhouseRelayFailure,
        FloodedPowerhouseRelayIncremental,
        NightclubBrokenEffect,
    ];

    /// <summary>Extraction ladder logic data (<c>DA_ExtractionLadderLogicData</c>).</summary>
    public static LadderLogicDefinition ExtractionLadderLogic { get; } = new(
        Name: "DA_ExtractionLadderLogicData",
        DataAssetPath: "/Game/Pioneer/Interactables/Ladder/DA_ExtractionLadderLogicData",
        ClimableLadderBaseBpImport: -6,
        ClimableLadderBaseBpPath: null);

    /// <summary>Standard ladder logic data (<c>DA_LadderLogicData</c>).</summary>
    public static LadderLogicDefinition LadderLogic { get; } = new(
        Name: "DA_LadderLogicData",
        DataAssetPath: "/Game/Pioneer/Interactables/Ladder/DA_LadderLogicData",
        ClimableLadderBaseBpImport: -6,
        ClimableLadderBaseBpPath: null);

    /// <summary>Both ladder logic definitions.</summary>
    public static ImmutableArray<LadderLogicDefinition> LadderLogics { get; } =
    [
        ExtractionLadderLogic,
        LadderLogic,
    ];

    /// <summary>Ladder interaction animation (<c>DA_Ladder_InteractionAnimation</c>).</summary>
    public static InteractionAnimationDefinition LadderInteractionAnimation { get; } = new(
        Name: "DA_Ladder_InteractionAnimation",
        DataAssetPath: "/Game/Pioneer/Interactables/Ladder/DA_Ladder_InteractionAnimation",
        AttachmentAlignmentType: 4,
        RequestedLocoState: null,
        HeightThresholdToTriggerCrouch: null,
        InteractionAnimations: [new InteractionAnimationEntry(0, -1, null, 0, 0.0)]);

    /// <summary>Scavenge hold interaction animation (<c>DA_InteractionAnimation_ScavengeHold</c>).</summary>
    public static InteractionAnimationDefinition ScavengeHoldInteractionAnimation { get; } = new(
        Name: "DA_InteractionAnimation_ScavengeHold",
        DataAssetPath: "/Game/Pioneer/Interactables/Scavengeables/DA_InteractionAnimation_ScavengeHold",
        AttachmentAlignmentType: null,
        RequestedLocoState: "Animation.WeaponLocoState.HoldInteract.Loot",
        HeightThresholdToTriggerCrouch: 75.0,
        InteractionAnimations:
        [
            new InteractionAnimationEntry(0, -1, null, 0, 0.0),
            new InteractionAnimationEntry(1, -3, null, 0, 0.0),
            new InteractionAnimationEntry(4, -2, null, 0, 0.0),
            new InteractionAnimationEntry(3, -2, null, 0, 0.0),
        ]);

    /// <summary>Both interaction animation definitions.</summary>
    public static ImmutableArray<InteractionAnimationDefinition> InteractionAnimations { get; } =
    [
        LadderInteractionAnimation,
        ScavengeHoldInteractionAnimation,
    ];

    /// <summary>Flooded Powerhouse puzzle required item table A.</summary>
    public static RequiredItemTableDefinition FloodedPowerhouseRequiredItemsA { get; } = new(
        Name: "DA_RequiredItemTable_FloodedPowerhousePuzzle_A",
        DataAssetPath: "/Game/Pioneer/Interactables/Puzzles/FloodedPowerhouse/DA_RequiredItemTable_FloodedPowerhousePuzzle_A",
        Entries:
        [
            new RequiredItemEntry(-5, null, 1, 1, 1.0),
            new RequiredItemEntry(-2, null, 1, 1, 1.0),
            new RequiredItemEntry(-3, null, 1, 1, 1.0),
            new RequiredItemEntry(-4, null, 1, 1, 1.0),
        ]);

    /// <summary>Flooded Powerhouse puzzle required item table B.</summary>
    public static RequiredItemTableDefinition FloodedPowerhouseRequiredItemsB { get; } = new(
        Name: "DA_RequiredItemTable_FloodedPowerhousePuzzle_B",
        DataAssetPath: "/Game/Pioneer/Interactables/Puzzles/FloodedPowerhouse/DA_RequiredItemTable_FloodedPowerhousePuzzle_B",
        Entries:
        [
            new RequiredItemEntry(-3, null, 3, 3, 1.0),
            new RequiredItemEntry(-2, null, 3, 3, 1.0),
            new RequiredItemEntry(-5, null, 3, 3, 1.0),
            new RequiredItemEntry(-4, null, 12, 12, 1.0),
        ]);

    /// <summary>Nightclub puzzle required item table 01.</summary>
    public static RequiredItemTableDefinition NightclubRequiredItems01 { get; } = new(
        Name: "DA_RequiredItemTable_Nightclub_01",
        DataAssetPath: "/Game/Pioneer/Interactables/Puzzles/Nightclub/DA_RequiredItemTable_Nightclub_01",
        Entries:
        [
            new RequiredItemEntry(-3, null, 1, 1, 1.0),
            new RequiredItemEntry(-4, null, 1, 1, 1.0),
            new RequiredItemEntry(-5, null, 1, 1, 1.0),
            new RequiredItemEntry(-6, null, 2, 2, 1.0),
            new RequiredItemEntry(-2, null, 1, 1, 1.0),
        ]);

    /// <summary>Nightclub puzzle required item table 02.</summary>
    public static RequiredItemTableDefinition NightclubRequiredItems02 { get; } = new(
        Name: "DA_RequiredItemTable_Nightclub_02",
        DataAssetPath: "/Game/Pioneer/Interactables/Puzzles/Nightclub/DA_RequiredItemTable_Nightclub_02",
        Entries:
        [
            new RequiredItemEntry(-2, null, 1, 1, 1.0),
            new RequiredItemEntry(-4, null, 1, 1, 1.0),
            new RequiredItemEntry(-3, null, 1, 1, 1.0),
            new RequiredItemEntry(-5, null, 1, 1, 1.0),
            new RequiredItemEntry(-6, null, 3, 3, 1.0),
        ]);

    /// <summary>Nightclub puzzle required item table 03.</summary>
    public static RequiredItemTableDefinition NightclubRequiredItems03 { get; } = new(
        Name: "DA_RequiredItemTable_Nightclub_03",
        DataAssetPath: "/Game/Pioneer/Interactables/Puzzles/Nightclub/DA_RequiredItemTable_Nightclub_03",
        Entries:
        [
            new RequiredItemEntry(-2, null, 2, 2, 1.0),
            new RequiredItemEntry(-3, null, 2, 2, 1.0),
            new RequiredItemEntry(-4, null, 2, 2, 1.0),
            new RequiredItemEntry(-5, null, 2, 2, 1.0),
            new RequiredItemEntry(-6, null, 3, 3, 1.0),
        ]);

    /// <summary>All 5 required item tables (2 FloodedPowerhouse, 3 Nightclub).</summary>
    public static ImmutableArray<RequiredItemTableDefinition> RequiredItemTables { get; } =
    [
        FloodedPowerhouseRequiredItemsA,
        FloodedPowerhouseRequiredItemsB,
        NightclubRequiredItems01,
        NightclubRequiredItems02,
        NightclubRequiredItems03,
    ];
}
