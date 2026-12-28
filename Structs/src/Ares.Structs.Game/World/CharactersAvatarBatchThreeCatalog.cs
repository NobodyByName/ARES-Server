using System.Collections.Immutable;

namespace Ares.Structs.Game.World;

/// <summary>
/// Verified cooked locomotion state override extracted from an interaction animation data asset
/// in character avatar batch 3. Absent optional fields remain explicitly <see langword="null"/>.
/// </summary>
public sealed record CharacterAvatarBatchThreeLocoStateOverrideDefinition(
    int? WeaponBodyPosition,
    int? DesiredWeaponReadiness,
    int? BlendMask,
    bool? KeepPreviousBlendMode);

/// <summary>
/// Verified cooked interaction animation entry extracted from a <c>DA_InteractionAnimation_*</c>
/// or <c>DA_Onboarding_InteractionAnimation_*</c> asset in batch 3.
/// Unresolved object import references remain explicitly <see langword="null"/>.
/// </summary>
public sealed record CharacterAvatarBatchThreeAnimationEntryDefinition(
    int AnimationType,
    string? SimpleAnimationSequence,
    ImmutableArray<string> SimpleValidations,
    double TimeThreshold);

/// <summary>
/// Verified cooked interaction animation asset definition in character avatar batch 3.
/// Unresolved object import references and absent optional fields remain explicitly <see langword="null"/>.
/// </summary>
public sealed record CharacterAvatarBatchThreeInteractionAnimationDefinition(
    string PackagePath,
    string AssetName,
    int? AttachmentAlignmentType,
    bool? AllowFloatingAlignment,
    string? RequestedLocoState,
    CharacterAvatarBatchThreeLocoStateOverrideDefinition? OverrideLocoState,
    bool? OverrideLocoStateFlag,
    bool? ForceUnMirror,
    bool? FullBodyInteraction,
    double? HeightThresholdToTriggerCrouch,
    ImmutableArray<CharacterAvatarBatchThreeAnimationEntryDefinition> InteractionAnimations,
    bool? FinishInteractionWhenAnimationsFinished);

/// <summary>
/// Verified cooked idle animation entry extracted from a <c>DA_FrontendAnimation_*</c> asset.
/// Unresolved sequence references remain explicitly <see langword="null"/>.
/// </summary>
public sealed record CharacterAvatarBatchThreeFrontendIdleDefinition(
    string? Sequence,
    string? TransitionInSequence,
    string? TransitionOutSequence,
    double Weight);

/// <summary>
/// Verified cooked <c>DA_FrontendAnimation_*</c> asset definition in character avatar batch 3.
/// </summary>
public sealed record CharacterAvatarBatchThreeFrontendAnimationDefinition(
    string PackagePath,
    string AssetName,
    ImmutableArray<CharacterAvatarBatchThreeFrontendIdleDefinition> IdleAnimations);

/// <summary>
/// Verified cooked knockback magnitude entry extracted from <c>DA_KnockbackAnimations</c>.
/// Unresolved directional sequence references remain explicitly <see langword="null"/>.
/// </summary>
public sealed record CharacterAvatarBatchThreeKnockbackEntryDefinition(
    double Duration,
    int MagnitudeLevel,
    string? Forward,
    string? Left,
    string? Right,
    string? Backward,
    string? Downward);

/// <summary>
/// Verified cooked <c>DA_KnockbackAnimations</c> asset definition in character avatar batch 3.
/// </summary>
public sealed record CharacterAvatarBatchThreeKnockbackAnimationsDefinition(
    string PackagePath,
    string AssetName,
    ImmutableArray<CharacterAvatarBatchThreeKnockbackEntryDefinition> KnockbackAnimations);

/// <summary>
/// Verified cooked <c>DA_KnockoutAnimations</c> asset definition in character avatar batch 3.
/// Unresolved sequence references remain explicitly <see langword="null"/>.
/// </summary>
public sealed record CharacterAvatarBatchThreeKnockoutAnimationsDefinition(
    string PackagePath,
    string AssetName,
    ImmutableArray<string?> KnockoutAnimations);

/// <summary>
/// Verified cooked <c>DA_Ram</c> asset definition in character avatar batch 3.
/// Unresolved sequence references remain explicitly <see langword="null"/>.
/// </summary>
public sealed record CharacterAvatarBatchThreeRamDefinition(
    string PackagePath,
    string AssetName,
    double Distance,
    string? Sequence,
    double SequenceAuthoredDistance,
    string? HitSuccessSequence,
    string? HitFailSmallSequence,
    string? HitFailBigSequence,
    double HitReactionBlendTime);

/// <summary>
/// Verified cooked semantic-tag interaction container entry from
/// <c>DA_TagBasedInteractionAnimationContainer</c>.
/// </summary>
public sealed record CharacterAvatarBatchThreeTagContainerEntryDefinition(
    ImmutableArray<string> SemanticTags,
    string? InteractionAnimationContainer);

/// <summary>
/// Verified cooked <c>DA_TagBasedInteractionAnimationContainer</c> asset definition in batch 3.
/// Unresolved references and undecoded property bags remain explicitly <see langword="null"/>.
/// </summary>
public sealed record CharacterAvatarBatchThreeTagBasedContainerDefinition(
    string PackagePath,
    string AssetName,
    ImmutableArray<CharacterAvatarBatchThreeTagContainerEntryDefinition> InteractionContainers,
    ImmutableArray<string?> QuickInteractAnimations,
    string? DefaultQuickInteractAnimation);

/// <summary>
/// Verified cooked float curve key extracted from <c>DA_FollowCameraBoomAsset</c>.
/// </summary>
public sealed record CharacterAvatarBatchThreeCurveKeyDefinition(
    double Time,
    double Value,
    string Interpolation,
    double ArriveTangent,
    double LeaveTangent);

/// <summary>
/// Verified cooked <c>DA_FollowCameraBoomAsset</c> asset definition in character avatar batch 3.
/// </summary>
public sealed record CharacterAvatarBatchThreeCameraBoomDefinition(
    string PackagePath,
    string AssetName,
    ImmutableArray<CharacterAvatarBatchThreeCurveKeyDefinition> WidthToHeightKeys);

/// <summary>
/// Verified cooked property-bag-backed asset definition whose entries are undecoded in the
/// extractor output (<c>DA_SlopeBlendProfiles_Hip</c> and <c>DA_SyncedAnimationMap</c>).
/// </summary>
public sealed record CharacterAvatarBatchThreeUndecodedArrayAssetDefinition(
    string PackagePath,
    string AssetName,
    string PropertyName,
    ImmutableArray<string?> Entries);

/// <summary>
/// Errored <c>VaultDefinitionsDataAsset</c> export from character avatar batch 3 whose schema
/// failed on <c>RootMotionAnimMatching_PointAtTime</c>. Properties remain explicitly
/// <see langword="null"/>.
/// </summary>
public sealed record CharacterAvatarBatchThreeVaultErrorDefinition(
    string PackagePath,
    string AssetName,
    int SerialSize,
    int ErrorOffset,
    string SchemaStatus,
    string? Properties);

/// <summary>
/// Verified FINAL character avatar definitions (batch 3) extracted from cooked Arc Raiders 2.3.0
/// (UE 5.7.4, CL1438640) assets: 28 packages / 28 exports under
/// <c>/Game/Pioneer/Characters/Avatar/</c> (22 <c>complete</c> exports and 6
/// <c>VaultDefinitionsDataAsset</c> schema errors on <c>RootMotionAnimMatching_PointAtTime</c>).
/// All unresolved object import references, undecoded property bags, errored properties, and absent
/// optional fields remain explicitly <see langword="null"/>.
/// </summary>
public static class CharactersAvatarBatchThreeCatalog
{
    /// <summary>All 11 extracted interaction animation definitions in batch 3.</summary>
    public static ImmutableArray<CharacterAvatarBatchThreeInteractionAnimationDefinition> InteractionAnimations { get; } = [
        new CharacterAvatarBatchThreeInteractionAnimationDefinition(
            PackagePath: "/Game/Pioneer/Characters/Avatar/Animations/DataAssets/DA_InteractionAnimation_Quest_TurnSwitch",
            AssetName: "DA_InteractionAnimation_Quest_TurnSwitch",
            AttachmentAlignmentType: null,
            AllowFloatingAlignment: null,
            RequestedLocoState: "Animation.WeaponLocoState.HoldInteract.Loot",
            OverrideLocoState: new CharacterAvatarBatchThreeLocoStateOverrideDefinition(WeaponBodyPosition: 1, DesiredWeaponReadiness: 4, BlendMask: 7, KeepPreviousBlendMode: null),
            OverrideLocoStateFlag: null,
            ForceUnMirror: true,
            FullBodyInteraction: null,
            HeightThresholdToTriggerCrouch: null,
            InteractionAnimations: [
                new CharacterAvatarBatchThreeAnimationEntryDefinition(AnimationType: 0, SimpleAnimationSequence: null, SimpleValidations: [], TimeThreshold: 0),
                new CharacterAvatarBatchThreeAnimationEntryDefinition(AnimationType: 1, SimpleAnimationSequence: null, SimpleValidations: [], TimeThreshold: 0),
                new CharacterAvatarBatchThreeAnimationEntryDefinition(AnimationType: 4, SimpleAnimationSequence: null, SimpleValidations: [], TimeThreshold: 0),
                new CharacterAvatarBatchThreeAnimationEntryDefinition(AnimationType: 3, SimpleAnimationSequence: null, SimpleValidations: [], TimeThreshold: 0),
            ],
            FinishInteractionWhenAnimationsFinished: null),
        new CharacterAvatarBatchThreeInteractionAnimationDefinition(
            PackagePath: "/Game/Pioneer/Characters/Avatar/Animations/DataAssets/DA_InteractionAnimation_Quest_WeldingWall_00",
            AssetName: "DA_InteractionAnimation_Quest_WeldingWall_00",
            AttachmentAlignmentType: null,
            AllowFloatingAlignment: null,
            RequestedLocoState: null,
            OverrideLocoState: new CharacterAvatarBatchThreeLocoStateOverrideDefinition(WeaponBodyPosition: 1, DesiredWeaponReadiness: 4, BlendMask: 7, KeepPreviousBlendMode: null),
            OverrideLocoStateFlag: null,
            ForceUnMirror: true,
            FullBodyInteraction: null,
            HeightThresholdToTriggerCrouch: null,
            InteractionAnimations: [
                new CharacterAvatarBatchThreeAnimationEntryDefinition(AnimationType: 0, SimpleAnimationSequence: null, SimpleValidations: [], TimeThreshold: 0),
                new CharacterAvatarBatchThreeAnimationEntryDefinition(AnimationType: 1, SimpleAnimationSequence: null, SimpleValidations: [], TimeThreshold: 0),
                new CharacterAvatarBatchThreeAnimationEntryDefinition(AnimationType: 4, SimpleAnimationSequence: null, SimpleValidations: [], TimeThreshold: 0),
                new CharacterAvatarBatchThreeAnimationEntryDefinition(AnimationType: 3, SimpleAnimationSequence: null, SimpleValidations: [], TimeThreshold: 0),
            ],
            FinishInteractionWhenAnimationsFinished: null),
        new CharacterAvatarBatchThreeInteractionAnimationDefinition(
            PackagePath: "/Game/Pioneer/Characters/Avatar/Animations/DataAssets/DA_InteractionAnimation_Repair",
            AssetName: "DA_InteractionAnimation_Repair",
            AttachmentAlignmentType: null,
            AllowFloatingAlignment: null,
            RequestedLocoState: null,
            OverrideLocoState: null,
            OverrideLocoStateFlag: true,
            ForceUnMirror: null,
            FullBodyInteraction: null,
            HeightThresholdToTriggerCrouch: 60,
            InteractionAnimations: [
                new CharacterAvatarBatchThreeAnimationEntryDefinition(AnimationType: 0, SimpleAnimationSequence: null, SimpleValidations: [], TimeThreshold: 0),
                new CharacterAvatarBatchThreeAnimationEntryDefinition(AnimationType: 1, SimpleAnimationSequence: null, SimpleValidations: [], TimeThreshold: 0),
                new CharacterAvatarBatchThreeAnimationEntryDefinition(AnimationType: 3, SimpleAnimationSequence: null, SimpleValidations: [], TimeThreshold: 0),
            ],
            FinishInteractionWhenAnimationsFinished: null),
        new CharacterAvatarBatchThreeInteractionAnimationDefinition(
            PackagePath: "/Game/Pioneer/Characters/Avatar/Animations/DataAssets/DA_InteractionAnimation_SitOnObject",
            AssetName: "DA_InteractionAnimation_SitOnObject",
            AttachmentAlignmentType: 3,
            AllowFloatingAlignment: true,
            RequestedLocoState: "Animation.WeaponLocoState.Default",
            OverrideLocoState: null,
            OverrideLocoStateFlag: null,
            ForceUnMirror: null,
            FullBodyInteraction: true,
            HeightThresholdToTriggerCrouch: null,
            InteractionAnimations: [
                new CharacterAvatarBatchThreeAnimationEntryDefinition(AnimationType: 0, SimpleAnimationSequence: null, SimpleValidations: [], TimeThreshold: 0),
                new CharacterAvatarBatchThreeAnimationEntryDefinition(AnimationType: 1, SimpleAnimationSequence: null, SimpleValidations: [], TimeThreshold: 0),
                new CharacterAvatarBatchThreeAnimationEntryDefinition(AnimationType: 3, SimpleAnimationSequence: null, SimpleValidations: [], TimeThreshold: 0),
                new CharacterAvatarBatchThreeAnimationEntryDefinition(AnimationType: 4, SimpleAnimationSequence: null, SimpleValidations: [], TimeThreshold: 0),
            ],
            FinishInteractionWhenAnimationsFinished: false),
        new CharacterAvatarBatchThreeInteractionAnimationDefinition(
            PackagePath: "/Game/Pioneer/Characters/Avatar/Animations/DataAssets/DA_InteractionAnimation_SnowPile",
            AssetName: "DA_InteractionAnimation_SnowPile",
            AttachmentAlignmentType: null,
            AllowFloatingAlignment: null,
            RequestedLocoState: null,
            OverrideLocoState: null,
            OverrideLocoStateFlag: null,
            ForceUnMirror: null,
            FullBodyInteraction: null,
            HeightThresholdToTriggerCrouch: null,
            InteractionAnimations: [
                new CharacterAvatarBatchThreeAnimationEntryDefinition(AnimationType: 0, SimpleAnimationSequence: null, SimpleValidations: [], TimeThreshold: 0),
                new CharacterAvatarBatchThreeAnimationEntryDefinition(AnimationType: 1, SimpleAnimationSequence: null, SimpleValidations: [], TimeThreshold: 0),
                new CharacterAvatarBatchThreeAnimationEntryDefinition(AnimationType: 3, SimpleAnimationSequence: null, SimpleValidations: [], TimeThreshold: 0),
                new CharacterAvatarBatchThreeAnimationEntryDefinition(AnimationType: 4, SimpleAnimationSequence: null, SimpleValidations: [], TimeThreshold: 0),
            ],
            FinishInteractionWhenAnimationsFinished: null),
        new CharacterAvatarBatchThreeInteractionAnimationDefinition(
            PackagePath: "/Game/Pioneer/Characters/Avatar/Animations/DataAssets/DA_InteractionAnimation_SupplyDropBreach",
            AssetName: "DA_InteractionAnimation_SupplyDropBreach",
            AttachmentAlignmentType: 4,
            AllowFloatingAlignment: null,
            RequestedLocoState: "Animation.WeaponLocoState.HoldInteract.RaiderTool",
            OverrideLocoState: null,
            OverrideLocoStateFlag: null,
            ForceUnMirror: null,
            FullBodyInteraction: null,
            HeightThresholdToTriggerCrouch: null,
            InteractionAnimations: [
                new CharacterAvatarBatchThreeAnimationEntryDefinition(AnimationType: 0, SimpleAnimationSequence: null, SimpleValidations: [], TimeThreshold: 0),
                new CharacterAvatarBatchThreeAnimationEntryDefinition(AnimationType: 3, SimpleAnimationSequence: null, SimpleValidations: [], TimeThreshold: 0),
                new CharacterAvatarBatchThreeAnimationEntryDefinition(AnimationType: 4, SimpleAnimationSequence: null, SimpleValidations: [], TimeThreshold: 0),
                new CharacterAvatarBatchThreeAnimationEntryDefinition(AnimationType: 3, SimpleAnimationSequence: null, SimpleValidations: [], TimeThreshold: 0),
            ],
            FinishInteractionWhenAnimationsFinished: false),
        new CharacterAvatarBatchThreeInteractionAnimationDefinition(
            PackagePath: "/Game/Pioneer/Characters/Avatar/Animations/DataAssets/DA_InteractionAnimation_SupplyStationConnect",
            AssetName: "DA_InteractionAnimation_SupplyStationConnect",
            AttachmentAlignmentType: 3,
            AllowFloatingAlignment: null,
            RequestedLocoState: null,
            OverrideLocoState: null,
            OverrideLocoStateFlag: null,
            ForceUnMirror: true,
            FullBodyInteraction: true,
            HeightThresholdToTriggerCrouch: null,
            InteractionAnimations: [
                new CharacterAvatarBatchThreeAnimationEntryDefinition(AnimationType: 1, SimpleAnimationSequence: null, SimpleValidations: [], TimeThreshold: 0),
                new CharacterAvatarBatchThreeAnimationEntryDefinition(AnimationType: 0, SimpleAnimationSequence: null, SimpleValidations: [], TimeThreshold: 0),
                new CharacterAvatarBatchThreeAnimationEntryDefinition(AnimationType: 4, SimpleAnimationSequence: null, SimpleValidations: [], TimeThreshold: 0),
                new CharacterAvatarBatchThreeAnimationEntryDefinition(AnimationType: 3, SimpleAnimationSequence: null, SimpleValidations: [], TimeThreshold: 0),
            ],
            FinishInteractionWhenAnimationsFinished: false),
        new CharacterAvatarBatchThreeInteractionAnimationDefinition(
            PackagePath: "/Game/Pioneer/Characters/Avatar/Animations/DataAssets/DA_InteractionAnimation_TurnValveLeft",
            AssetName: "DA_InteractionAnimation_TurnValveLeft",
            AttachmentAlignmentType: 3,
            AllowFloatingAlignment: null,
            RequestedLocoState: null,
            OverrideLocoState: null,
            OverrideLocoStateFlag: true,
            ForceUnMirror: true,
            FullBodyInteraction: null,
            HeightThresholdToTriggerCrouch: null,
            InteractionAnimations: [
                new CharacterAvatarBatchThreeAnimationEntryDefinition(AnimationType: 0, SimpleAnimationSequence: null, SimpleValidations: [], TimeThreshold: 0),
                new CharacterAvatarBatchThreeAnimationEntryDefinition(AnimationType: 1, SimpleAnimationSequence: null, SimpleValidations: [], TimeThreshold: 0),
                new CharacterAvatarBatchThreeAnimationEntryDefinition(AnimationType: 4, SimpleAnimationSequence: null, SimpleValidations: [], TimeThreshold: 0),
                new CharacterAvatarBatchThreeAnimationEntryDefinition(AnimationType: 3, SimpleAnimationSequence: null, SimpleValidations: [], TimeThreshold: 0),
            ],
            FinishInteractionWhenAnimationsFinished: false),
        new CharacterAvatarBatchThreeInteractionAnimationDefinition(
            PackagePath: "/Game/Pioneer/Characters/Avatar/Animations/DataAssets/DA_InteractionAnimation_TurnValveRight",
            AssetName: "DA_InteractionAnimation_TurnValveRight",
            AttachmentAlignmentType: 3,
            AllowFloatingAlignment: null,
            RequestedLocoState: null,
            OverrideLocoState: null,
            OverrideLocoStateFlag: true,
            ForceUnMirror: true,
            FullBodyInteraction: null,
            HeightThresholdToTriggerCrouch: null,
            InteractionAnimations: [
                new CharacterAvatarBatchThreeAnimationEntryDefinition(AnimationType: 0, SimpleAnimationSequence: null, SimpleValidations: [], TimeThreshold: 0),
                new CharacterAvatarBatchThreeAnimationEntryDefinition(AnimationType: 1, SimpleAnimationSequence: null, SimpleValidations: [], TimeThreshold: 0),
                new CharacterAvatarBatchThreeAnimationEntryDefinition(AnimationType: 4, SimpleAnimationSequence: null, SimpleValidations: [], TimeThreshold: 0),
                new CharacterAvatarBatchThreeAnimationEntryDefinition(AnimationType: 3, SimpleAnimationSequence: null, SimpleValidations: [], TimeThreshold: 0),
            ],
            FinishInteractionWhenAnimationsFinished: false),
        new CharacterAvatarBatchThreeInteractionAnimationDefinition(
            PackagePath: "/Game/Pioneer/Characters/Avatar/Animations/DataAssets/DA_InteractionAnimation_WipeTable",
            AssetName: "DA_InteractionAnimation_WipeTable",
            AttachmentAlignmentType: 1,
            AllowFloatingAlignment: null,
            RequestedLocoState: null,
            OverrideLocoState: null,
            OverrideLocoStateFlag: null,
            ForceUnMirror: null,
            FullBodyInteraction: null,
            HeightThresholdToTriggerCrouch: 0,
            InteractionAnimations: [
                new CharacterAvatarBatchThreeAnimationEntryDefinition(AnimationType: 0, SimpleAnimationSequence: null, SimpleValidations: [], TimeThreshold: 0),
                new CharacterAvatarBatchThreeAnimationEntryDefinition(AnimationType: 1, SimpleAnimationSequence: null, SimpleValidations: [], TimeThreshold: 0),
                new CharacterAvatarBatchThreeAnimationEntryDefinition(AnimationType: 4, SimpleAnimationSequence: null, SimpleValidations: [], TimeThreshold: 0),
                new CharacterAvatarBatchThreeAnimationEntryDefinition(AnimationType: 3, SimpleAnimationSequence: null, SimpleValidations: [], TimeThreshold: 0),
            ],
            FinishInteractionWhenAnimationsFinished: null),
        new CharacterAvatarBatchThreeInteractionAnimationDefinition(
            PackagePath: "/Game/Pioneer/Characters/Avatar/Animations/DataAssets/DA_Onboarding_InteractionAnimation_DoorBreach_01",
            AssetName: "DA_Onboarding_InteractionAnimation_DoorBreach_01",
            AttachmentAlignmentType: 3,
            AllowFloatingAlignment: null,
            RequestedLocoState: "Animation.WeaponLocoState.HoldInteract.RaiderTool",
            OverrideLocoState: new CharacterAvatarBatchThreeLocoStateOverrideDefinition(WeaponBodyPosition: 1, DesiredWeaponReadiness: 0, BlendMask: null, KeepPreviousBlendMode: true),
            OverrideLocoStateFlag: null,
            ForceUnMirror: true,
            FullBodyInteraction: null,
            HeightThresholdToTriggerCrouch: null,
            InteractionAnimations: [
                new CharacterAvatarBatchThreeAnimationEntryDefinition(AnimationType: 0, SimpleAnimationSequence: null, SimpleValidations: [], TimeThreshold: 0),
                new CharacterAvatarBatchThreeAnimationEntryDefinition(AnimationType: 1, SimpleAnimationSequence: null, SimpleValidations: [], TimeThreshold: 0),
                new CharacterAvatarBatchThreeAnimationEntryDefinition(AnimationType: 4, SimpleAnimationSequence: null, SimpleValidations: [], TimeThreshold: 0),
                new CharacterAvatarBatchThreeAnimationEntryDefinition(AnimationType: 3, SimpleAnimationSequence: null, SimpleValidations: [], TimeThreshold: 0),
            ],
            FinishInteractionWhenAnimationsFinished: false),
    ];

    /// <summary>All 4 extracted <c>DA_FrontendAnimation_*</c> definitions in batch 3.</summary>
    public static ImmutableArray<CharacterAvatarBatchThreeFrontendAnimationDefinition> FrontendAnimations { get; } = [
        new CharacterAvatarBatchThreeFrontendAnimationDefinition(
            PackagePath: "/Game/Pioneer/Characters/Avatar/Animations/DataAssets/FrontEnd/DA_FrontendAnimation_Outpost_Furniture_BarTable_01_A",
            AssetName: "DA_FrontendAnimation_Outpost_Furniture_BarTable_01_A",
            IdleAnimations: [
                new CharacterAvatarBatchThreeFrontendIdleDefinition(Sequence: null, TransitionInSequence: null, TransitionOutSequence: null, Weight: 1),
            ]),
        new CharacterAvatarBatchThreeFrontendAnimationDefinition(
            PackagePath: "/Game/Pioneer/Characters/Avatar/Animations/DataAssets/FrontEnd/DA_FrontendAnimation_Outpost_Furniture_Chair",
            AssetName: "DA_FrontendAnimation_Outpost_Furniture_Chair",
            IdleAnimations: [
                new CharacterAvatarBatchThreeFrontendIdleDefinition(Sequence: null, TransitionInSequence: null, TransitionOutSequence: null, Weight: 1),
            ]),
        new CharacterAvatarBatchThreeFrontendAnimationDefinition(
            PackagePath: "/Game/Pioneer/Characters/Avatar/Animations/DataAssets/FrontEnd/DA_FrontendAnimation_Outpost_Furniture_SofaNoArmrests_00",
            AssetName: "DA_FrontendAnimation_Outpost_Furniture_SofaNoArmrests_00",
            IdleAnimations: [
                new CharacterAvatarBatchThreeFrontendIdleDefinition(Sequence: null, TransitionInSequence: null, TransitionOutSequence: null, Weight: 1),
            ]),
        new CharacterAvatarBatchThreeFrontendAnimationDefinition(
            PackagePath: "/Game/Pioneer/Characters/Avatar/Animations/DataAssets/FrontEnd/DA_FrontendAnimation_Outpost_Furniture_Sofa_00",
            AssetName: "DA_FrontendAnimation_Outpost_Furniture_Sofa_00",
            IdleAnimations: [
                new CharacterAvatarBatchThreeFrontendIdleDefinition(Sequence: null, TransitionInSequence: null, TransitionOutSequence: null, Weight: 1),
            ]),
    ];

    /// <summary>Extracted <c>DA_KnockbackAnimations</c> definition in batch 3.</summary>
    public static CharacterAvatarBatchThreeKnockbackAnimationsDefinition KnockbackAnimations { get; } = new(
        PackagePath: "/Game/Pioneer/Characters/Avatar/Animations/DataAssets/DA_KnockbackAnimations",
        AssetName: "DA_KnockbackAnimations",
        KnockbackAnimations: [
            new CharacterAvatarBatchThreeKnockbackEntryDefinition(Duration: 0.8, MagnitudeLevel: 1, Forward: null, Left: null, Right: null, Backward: null, Downward: null),
            new CharacterAvatarBatchThreeKnockbackEntryDefinition(Duration: 2, MagnitudeLevel: 2, Forward: null, Left: null, Right: null, Backward: null, Downward: null),
            new CharacterAvatarBatchThreeKnockbackEntryDefinition(Duration: 2.5, MagnitudeLevel: 3, Forward: null, Left: null, Right: null, Backward: null, Downward: null),
            new CharacterAvatarBatchThreeKnockbackEntryDefinition(Duration: 4, MagnitudeLevel: 4, Forward: null, Left: null, Right: null, Backward: null, Downward: null),
        ]);

    /// <summary>Extracted <c>DA_KnockoutAnimations</c> definition in batch 3.</summary>
    public static CharacterAvatarBatchThreeKnockoutAnimationsDefinition KnockoutAnimations { get; } = new(
        PackagePath: "/Game/Pioneer/Characters/Avatar/Animations/DataAssets/DA_KnockoutAnimations",
        AssetName: "DA_KnockoutAnimations",
        KnockoutAnimations: [null]);

    /// <summary>Extracted <c>DA_Ram</c> definition in batch 3.</summary>
    public static CharacterAvatarBatchThreeRamDefinition Ram { get; } = new(
        PackagePath: "/Game/Pioneer/Characters/Avatar/Animations/DataAssets/DA_Ram",
        AssetName: "DA_Ram",
        Distance: 300,
        Sequence: null,
        SequenceAuthoredDistance: 450,
        HitSuccessSequence: null,
        HitFailSmallSequence: null,
        HitFailBigSequence: null,
        HitReactionBlendTime: 0.05);

    /// <summary>Extracted <c>DA_TagBasedInteractionAnimationContainer</c> definition in batch 3.</summary>
    public static CharacterAvatarBatchThreeTagBasedContainerDefinition TagBasedInteractionContainer { get; } = new(
        PackagePath: "/Game/Pioneer/Characters/Avatar/Animations/DataAssets/DA_TagBasedInteractionAnimationContainer",
        AssetName: "DA_TagBasedInteractionAnimationContainer",
        InteractionContainers: [
            new CharacterAvatarBatchThreeTagContainerEntryDefinition(SemanticTags: [], InteractionAnimationContainer: null),
            new CharacterAvatarBatchThreeTagContainerEntryDefinition(SemanticTags: ["Interaction.Semantic.LootContainer.Electrical"], InteractionAnimationContainer: null),
            new CharacterAvatarBatchThreeTagContainerEntryDefinition(SemanticTags: ["Interaction.Semantic.LootContainer.Cabinet"], InteractionAnimationContainer: null),
            new CharacterAvatarBatchThreeTagContainerEntryDefinition(SemanticTags: ["Interaction.Semantic.LootContainer.Locker"], InteractionAnimationContainer: null),
            new CharacterAvatarBatchThreeTagContainerEntryDefinition(
                SemanticTags: [
                    "Interaction.Semantic.LootContainer.Body",
                    "Interaction.Semantic.LootContainer.Arc",
                ],
                InteractionAnimationContainer: null),
            new CharacterAvatarBatchThreeTagContainerEntryDefinition(SemanticTags: ["Animation.Interaction.Container.OpenLid"], InteractionAnimationContainer: null),
            new CharacterAvatarBatchThreeTagContainerEntryDefinition(SemanticTags: ["Animation.Interaction.Container"], InteractionAnimationContainer: null),
            new CharacterAvatarBatchThreeTagContainerEntryDefinition(SemanticTags: ["Interaction.Semantic.TetherRemoval"], InteractionAnimationContainer: null),
        ],
        QuickInteractAnimations: [null],
        DefaultQuickInteractAnimation: null);

    /// <summary>Extracted <c>DA_FollowCameraBoomAsset</c> definition in batch 3.</summary>
    public static CharacterAvatarBatchThreeCameraBoomDefinition FollowCameraBoom { get; } = new(
        PackagePath: "/Game/Pioneer/Characters/Avatar/DA_FollowCameraBoomAsset",
        AssetName: "DA_FollowCameraBoomAsset",
        WidthToHeightKeys: [
            new CharacterAvatarBatchThreeCurveKeyDefinition(Time: 0, Value: 0, Interpolation: "Linear", ArriveTangent: 0, LeaveTangent: 0),
            new CharacterAvatarBatchThreeCurveKeyDefinition(Time: 1, Value: 0, Interpolation: "Linear", ArriveTangent: 0, LeaveTangent: 0),
        ]);

    /// <summary>Extracted <c>DA_SlopeBlendProfiles_Hip</c> and <c>DA_SyncedAnimationMap</c> definitions with undecoded entries.</summary>
    public static ImmutableArray<CharacterAvatarBatchThreeUndecodedArrayAssetDefinition> UndecodedArrayAssets { get; } = [
        new CharacterAvatarBatchThreeUndecodedArrayAssetDefinition(
            PackagePath: "/Game/Pioneer/Characters/Avatar/DA_SlopeBlendProfiles_Hip",
            AssetName: "DA_SlopeBlendProfiles_Hip",
            PropertyName: "SlopeBlendProfiles",
            Entries: [null, null, null, null, null]),
        new CharacterAvatarBatchThreeUndecodedArrayAssetDefinition(
            PackagePath: "/Game/Pioneer/Characters/Avatar/DA_SyncedAnimationMap",
            AssetName: "DA_SyncedAnimationMap",
            PropertyName: "SyncedAnimMap",
            Entries: [null, null, null, null, null, null, null, null, null, null]),
    ];

    /// <summary>All 6 errored <c>VaultDefinitionsDataAsset</c> exports in batch 3.</summary>
    public static ImmutableArray<CharacterAvatarBatchThreeVaultErrorDefinition> VaultErrors { get; } = [
        new CharacterAvatarBatchThreeVaultErrorDefinition(
            PackagePath: "/Game/Pioneer/Characters/Avatar/DA_ExhaustedVaultDefinitions",
            AssetName: "DA_ExhaustedVaultDefinitions",
            SerialSize: 25158,
            ErrorOffset: 2362,
            SchemaStatus: "error: /Game/Pioneer/Characters/Avatar/DA_ExhaustedVaultDefinitions: VaultDefinitionsDataAsset.FallToVaultDefinitions at offset 2362: Struct RootMotionAnimMatching_PointAtTime has no known layout",
            Properties: null),
        new CharacterAvatarBatchThreeVaultErrorDefinition(
            PackagePath: "/Game/Pioneer/Characters/Avatar/DA_VaultDefinition_Weapon",
            AssetName: "DA_VaultDefinition_Weapon",
            SerialSize: 25787,
            ErrorOffset: 2922,
            SchemaStatus: "error: /Game/Pioneer/Characters/Avatar/DA_VaultDefinition_Weapon: VaultDefinitionsDataAsset.FallToVaultDefinitions at offset 2922: Struct RootMotionAnimMatching_PointAtTime has no known layout",
            Properties: null),
        new CharacterAvatarBatchThreeVaultErrorDefinition(
            PackagePath: "/Game/Pioneer/Characters/Avatar/DA_VaultDefinitions",
            AssetName: "DA_VaultDefinitions",
            SerialSize: 33560,
            ErrorOffset: 4081,
            SchemaStatus: "error: /Game/Pioneer/Characters/Avatar/DA_VaultDefinitions: VaultDefinitionsDataAsset.FallToVaultDefinitions at offset 4081: Struct RootMotionAnimMatching_PointAtTime has no known layout",
            Properties: null),
        new CharacterAvatarBatchThreeVaultErrorDefinition(
            PackagePath: "/Game/Pioneer/Characters/Avatar/DA_VaultDefinitions_Unarmed",
            AssetName: "DA_VaultDefinitions_Unarmed",
            SerialSize: 32880,
            ErrorOffset: 4101,
            SchemaStatus: "error: /Game/Pioneer/Characters/Avatar/DA_VaultDefinitions_Unarmed: VaultDefinitionsDataAsset.FallToVaultDefinitions at offset 4101: Struct RootMotionAnimMatching_PointAtTime has no known layout",
            Properties: null),
        new CharacterAvatarBatchThreeVaultErrorDefinition(
            PackagePath: "/Game/Pioneer/Characters/Avatar/DA_VaultDefinitions_Unarmed_Exhausted",
            AssetName: "DA_VaultDefinitions_Unarmed_Exhausted",
            SerialSize: 32566,
            ErrorOffset: 3976,
            SchemaStatus: "error: /Game/Pioneer/Characters/Avatar/DA_VaultDefinitions_Unarmed_Exhausted: VaultDefinitionsDataAsset.FallToVaultDefinitions at offset 3976: Struct RootMotionAnimMatching_PointAtTime has no known layout",
            Properties: null),
        new CharacterAvatarBatchThreeVaultErrorDefinition(
            PackagePath: "/Game/Pioneer/Characters/Avatar/DA_VaultDefinitions_Weapon_Exhausted",
            AssetName: "DA_VaultDefinitions_Weapon_Exhausted",
            SerialSize: 25298,
            ErrorOffset: 2233,
            SchemaStatus: "error: /Game/Pioneer/Characters/Avatar/DA_VaultDefinitions_Weapon_Exhausted: VaultDefinitionsDataAsset.FallToVaultDefinitions at offset 2233: Struct RootMotionAnimMatching_PointAtTime has no known layout",
            Properties: null),
    ];
}
