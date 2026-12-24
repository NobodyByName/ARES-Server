namespace Ares.Structs.Game.Movement;

/// <summary>
/// The fixed nodes of the character's Pendulum graph, the first entries of its node list. Each value is the node's id: its
/// index in the list, which blackboard variables store biased by <see cref="CharacterGraphLayout.IdBias"/>.
/// </summary>
public enum CharacterGraphNode
{
    Root,
    Layer,
    MovementStateMachine,
    PersistentActionLayer,
    Ground,
    Ladder,
    Zipline,
    LadderClimbOffTop,
    Death,
    Downed,
    Knockback,
    Slide,
    Interact,
    Vault,
    VaultJumpOff,
    HeavyLanding,
    DodgeRoll,
    Ram,
    SnapHook,
    SwingMovement,
    WallClimb,
    SyncedAnimation,
    Interactor,
    Skill,
    Inventory,
}

/// <summary>The runs of clip nodes the graph makes from its animation assets, each a contiguous range of the node list.</summary>
public enum CharacterGraphClips
{
    /// <summary>One clip per animation of each supported interaction container, in list order.</summary>
    Interact,

    /// <summary>One clip per animation of each vault definition set, in <see cref="PawnVaultState.ClipPackageOrder"/>.</summary>
    Vault,

    /// <summary>One clip per jump off a vault, in <see cref="Movement.VaultJumpOffClip"/> order.</summary>
    VaultJumpOff,

    /// <summary>One clip per direction of each heavy, recovery and crash-pad landing level.</summary>
    HeavyLanding,

    /// <summary>One clip per dodge-roll variant, in <see cref="DodgeRollKind"/> order.</summary>
    DodgeRoll,

    /// <summary>The one clip of the ram, which <see cref="CharacterGraphLayout.RamReactionStart"/>'s nodes follow.</summary>
    Ram,
}

/// <summary>The graph transitions the server writes, each one entry of <see cref="CharacterGraphLayout.Transitions"/>.</summary>
public enum CharacterGraphTransitionKind
{
    /// <summary>Ground movement into the vault node as a fall catch.</summary>
    FallCatchEntry,

    /// <summary>Ground movement into the vault node.</summary>
    VaultEntry,

    /// <summary>Ground movement into the heavy landing.</summary>
    HeavyLandingEntry,

    /// <summary>Ground movement into the slide.</summary>
    SlideEntry,

    /// <summary>Ground movement into the interact node.</summary>
    InteractEntry,

    /// <summary>The vault back to ground movement.</summary>
    VaultExit,

    /// <summary>The vault into a jump off it.</summary>
    VaultToVaultJump,

    /// <summary>A jump off a vault back to ground movement once its animation is over.</summary>
    VaultJumpExit,

    /// <summary>A jump off a vault back to ground movement when the feet land.</summary>
    VaultJumpLanding,

    /// <summary>Ground movement into the wall run.</summary>
    WallRunEntry,

    /// <summary>The wall run back to ground movement.</summary>
    WallRunExit,

    /// <summary>The wall run into the vault node.</summary>
    WallRunToVault,

    /// <summary>The wall run into a jump off the wall.</summary>
    WallRunToVaultJump,

    /// <summary>The zipline ride back to ground movement.</summary>
    ZiplineExit,

    /// <summary>A heavy landing that played to its end back to ground movement.</summary>
    HeavyLandingFinishedExit,

    /// <summary>A heavy landing left early back to ground movement.</summary>
    HeavyLandingQuickExit,

    /// <summary>The dodge roll back to ground movement.</summary>
    DodgeRollExit,

    /// <summary>The ram back to ground movement.</summary>
    RamExit,

    /// <summary>The slide back to ground movement.</summary>
    SlideExit,

    /// <summary>The slide into a dodge roll.</summary>
    SlideToDodgeRoll,

    /// <summary>The interact node back to ground movement once its clips let it go.</summary>
    InteractExit,

    /// <summary>The interact node back to ground movement out of a failed interaction.</summary>
    InteractFailedExit,

    /// <summary>Ground movement into the death node.</summary>
    GroundToDeath,

    /// <summary>The slide into the death node.</summary>
    SlideToDeath,

    /// <summary>The dodge roll into the death node.</summary>
    DodgeRollToDeath,

    /// <summary>The ram into the death node.</summary>
    RamToDeath,

    /// <summary>A heavy landing into the death node.</summary>
    HeavyLandingToDeath,

    /// <summary>The vault into the death node.</summary>
    VaultToDeath,

    /// <summary>A jump off a vault into the death node.</summary>
    VaultJumpToDeath,

    /// <summary>The wall run into the death node.</summary>
    WallRunToDeath,

    /// <summary>The ladder into the death node.</summary>
    LadderToDeath,

    /// <summary>The zipline ride into the death node.</summary>
    ZiplineToDeath,

    /// <summary>The interact node into the death node.</summary>
    InteractToDeath,

    /// <summary>The death node into the downed node once its animation is over.</summary>
    DeathToDowned,

    /// <summary>The downed node back to ground movement once the character stood up.</summary>
    DownedToGround,

    /// <summary>The downed node back into the death node when the character goes down again while it stands up.</summary>
    DownedToDeath,

    /// <summary>A heavy landing straight into the downed node.</summary>
    HeavyLandingToDowned,

    /// <summary>Ground movement into the knockback.</summary>
    GroundToKnockback,

    /// <summary>The slide into the knockback.</summary>
    SlideToKnockback,

    /// <summary>The dodge roll into the knockback.</summary>
    DodgeRollToKnockback,

    /// <summary>The ram into the knockback.</summary>
    RamToKnockback,

    /// <summary>A heavy landing into the knockback.</summary>
    HeavyLandingToKnockback,

    /// <summary>The vault into the knockback.</summary>
    VaultToKnockback,

    /// <summary>A jump off a vault into the knockback.</summary>
    VaultJumpToKnockback,

    /// <summary>The wall run into the knockback.</summary>
    WallRunToKnockback,

    /// <summary>The ladder into the knockback.</summary>
    LadderToKnockback,

    /// <summary>The zipline ride into the knockback.</summary>
    ZiplineToKnockback,

    /// <summary>The interact node into the knockback.</summary>
    InteractToKnockback,

    /// <summary>The Snap Hook's pull into the knockback.</summary>
    SnapHookToKnockback,

    /// <summary>The knockback back to ground movement.</summary>
    KnockbackExit,

    /// <summary>The knockback into a heavy landing.</summary>
    KnockbackToHeavyLanding,

    /// <summary>The knockback into the death node.</summary>
    KnockbackToDeath,
}

/// <summary>One transition of the graph's transition list.</summary>
/// <param name="From">The node it leaves.</param>
/// <param name="To">The node it enters.</param>
/// <param name="ClassName">Its node data class.</param>
public sealed record CharacterGraphTransition(CharacterGraphNode From, CharacterGraphNode To, string ClassName);

/// <summary>
/// How the character's Pendulum graph lays out its node list (<c>UPioneerCharacterLocalSimLogic</c>): the fixed nodes
/// (<see cref="CharacterGraphNode"/>) first, then the nodes its subtrees make from animation assets (clip runs and their
/// transitions, sized by the game data), then the transitions between fixed nodes (<see cref="Transitions"/>) last. A
/// node's id is its index in the list; blackboard variables that name a node store <see cref="IdBias"/> plus the id.
/// </summary>
public static class CharacterGraphLayout
{
    /// <summary>Bias blackboard variables add to a node id.</summary>
    public const ulong IdBias = 1UL << 31;

    /// <summary>Class of a plain transition, also the one a subtree makes between its own clips.</summary>
    public const string TransitionClass = "PendulumTransitionNodeData";

    /// <summary>Class of the clip nodes the death node makes, one per death animation.</summary>
    public const string DeathClipClass = "PendulumClipNodeData";

    /// <summary>Class of the synced-animation node's clips, which the death node's clips follow.</summary>
    public const string SyncedAnimationClipClass = "PendulumSyncedAnimClipNodeData";

    private static readonly string[] s_nodeClasses =
    [
        "PendulumRootNodeData", "PendulumLayerNodeData", "PendulumMovementStateMachineNodeData", "PendulumPersistentActionLayerData",
        "PendulumMoveonGroundASNodeData", "PendulumClimbLadderNodeData", "PendulumRideZiplineNodeData", "PendulumSimpleRootMotionNodeData",
        "PendulumDeathAnimationNodeData", "PendulumDBNOMovementNodeData", "PendulumKnockBackNodeData", "PendulumSlideNodeData",
        "PendulumInteractNodeData", "PendulumVaultASNodeData", "PendulumVaultJumpOffASNodeData", "PendulumHeavyLandingASNodeData",
        "PendulumDodgeRollNodeData", "PendulumRamNodeData", "PendulumSnapHookNodeData", "PendulumSwingMovementNodeData",
        "PendulumWallClimbASNodeData", "PendulumSyncedAnimationNodeData", "PendulumInteractorNodeData", "PendulumSkillNodeData",
        "PendulumInventoryNodeData",
    ];

    /// <summary>The transitions between fixed nodes, in list order; the graph's node list ends with them.</summary>
    public static IReadOnlyList<CharacterGraphTransition> Transitions { get; } =
    [
        new(CharacterGraphNode.Ground, CharacterGraphNode.Vault, "PendulumOnGroundToFallCatchTransitionNodeData"),
        new(CharacterGraphNode.Ground, CharacterGraphNode.Vault, "PendulumOnGroundToVaultTransitionNodeData"),
        new(CharacterGraphNode.Ground, CharacterGraphNode.WallClimb, "PendulumToWallClimbTransitionNodeData"),
        new(CharacterGraphNode.Ground, CharacterGraphNode.HeavyLanding, "PendulumOnGroundToHeavyLandingTransitionNodeData"),
        new(CharacterGraphNode.Ground, CharacterGraphNode.DodgeRoll, "PendulumToDodgeRollTransitionNodeData"),
        new(CharacterGraphNode.Ground, CharacterGraphNode.Ram, "PendulumToRamTransitionNodeData"),
        new(CharacterGraphNode.Ground, CharacterGraphNode.Slide, "PendulumToSlideTransitionNodeData"),
        new(CharacterGraphNode.Ground, CharacterGraphNode.SyncedAnimation, "PendulumToSyncedAnimationTransitionNodeData"),
        new(CharacterGraphNode.Ground, CharacterGraphNode.Death, "PendulumTransitionNodeData"),
        new(CharacterGraphNode.Ground, CharacterGraphNode.Zipline, "PendulumToZipLineTransitionNodeData"),
        new(CharacterGraphNode.Ground, CharacterGraphNode.Ladder, "PendulumToLadderTransitionNodeData"),
        new(CharacterGraphNode.Ground, CharacterGraphNode.Knockback, "PendulumKnockbackTransitionNodeData"),
        new(CharacterGraphNode.Ground, CharacterGraphNode.Interact, "PendulumToInteractionTransitionNodeData"),
        new(CharacterGraphNode.Ground, CharacterGraphNode.SnapHook, "PendulumToSnapHookTransitionNodeData"),
        new(CharacterGraphNode.Ground, CharacterGraphNode.SwingMovement, "PendulumToSwingMovementTransitionNodeData"),
        new(CharacterGraphNode.Vault, CharacterGraphNode.VaultJumpOff, "PendulumVaultJumpOffTransitionNodeData"),
        new(CharacterGraphNode.Vault, CharacterGraphNode.Ground, "PendulumTransitionNodeData"),
        new(CharacterGraphNode.Vault, CharacterGraphNode.Death, "PendulumTransitionNodeData"),
        new(CharacterGraphNode.Vault, CharacterGraphNode.Knockback, "PendulumKnockbackTransitionNodeData"),
        new(CharacterGraphNode.VaultJumpOff, CharacterGraphNode.Ground, "PendulumVaultJumpOffToLandOnGroundTransitionNodeData"),
        new(CharacterGraphNode.VaultJumpOff, CharacterGraphNode.Ground, "PendulumTransitionNodeData"),
        new(CharacterGraphNode.VaultJumpOff, CharacterGraphNode.Death, "PendulumTransitionNodeData"),
        new(CharacterGraphNode.VaultJumpOff, CharacterGraphNode.Zipline, "PendulumToZipLineTransitionNodeData"),
        new(CharacterGraphNode.VaultJumpOff, CharacterGraphNode.Ladder, "PendulumToLadderTransitionNodeData"),
        new(CharacterGraphNode.VaultJumpOff, CharacterGraphNode.Knockback, "PendulumKnockbackTransitionNodeData"),
        new(CharacterGraphNode.Zipline, CharacterGraphNode.HeavyLanding, "PendulumOnGroundToHeavyLandingTransitionNodeData"),
        new(CharacterGraphNode.Zipline, CharacterGraphNode.Knockback, "PendulumKnockbackTransitionNodeData"),
        new(CharacterGraphNode.Zipline, CharacterGraphNode.SnapHook, "PendulumToSnapHookTransitionNodeData"),
        new(CharacterGraphNode.Zipline, CharacterGraphNode.SwingMovement, "PendulumToSwingMovementTransitionNodeData"),
        new(CharacterGraphNode.Zipline, CharacterGraphNode.Ground, "PendulumTransitionNodeData"),
        new(CharacterGraphNode.Zipline, CharacterGraphNode.Death, "PendulumTransitionNodeData"),
        new(CharacterGraphNode.Ladder, CharacterGraphNode.Ground, "PendulumTransitionNodeData"),
        new(CharacterGraphNode.Ladder, CharacterGraphNode.Ground, "PendulumTransitionNodeData"),
        new(CharacterGraphNode.Ladder, CharacterGraphNode.LadderClimbOffTop, "PendulumLadderClimbOffTopTransitionNodeData"),
        new(CharacterGraphNode.Ladder, CharacterGraphNode.SnapHook, "PendulumToSnapHookTransitionNodeData"),
        new(CharacterGraphNode.Ladder, CharacterGraphNode.SwingMovement, "PendulumToSwingMovementTransitionNodeData"),
        new(CharacterGraphNode.Ladder, CharacterGraphNode.VaultJumpOff, "PendulumVaultJumpOffTransitionNodeData"),
        new(CharacterGraphNode.Ladder, CharacterGraphNode.HeavyLanding, "PendulumOnGroundToHeavyLandingTransitionNodeData"),
        new(CharacterGraphNode.Ladder, CharacterGraphNode.Knockback, "PendulumKnockbackTransitionNodeData"),
        new(CharacterGraphNode.Ladder, CharacterGraphNode.Death, "PendulumTransitionNodeData"),
        new(CharacterGraphNode.LadderClimbOffTop, CharacterGraphNode.Ground, "PendulumTransitionNodeData"),
        new(CharacterGraphNode.LadderClimbOffTop, CharacterGraphNode.Ground, "PendulumLadderClimbOffTopExitEarlyNodeData"),
        new(CharacterGraphNode.LadderClimbOffTop, CharacterGraphNode.Knockback, "PendulumKnockbackTransitionNodeData"),
        new(CharacterGraphNode.LadderClimbOffTop, CharacterGraphNode.Death, "PendulumTransitionNodeData"),
        new(CharacterGraphNode.HeavyLanding, CharacterGraphNode.Ground, "PendulumTransitionNodeData"),
        new(CharacterGraphNode.HeavyLanding, CharacterGraphNode.Ground, "PendulumTransitionNodeData"),
        new(CharacterGraphNode.HeavyLanding, CharacterGraphNode.Knockback, "PendulumKnockbackTransitionNodeData"),
        new(CharacterGraphNode.HeavyLanding, CharacterGraphNode.Downed, "PendulumDBNOTransitionNodeData"),
        new(CharacterGraphNode.HeavyLanding, CharacterGraphNode.Death, "PendulumTransitionNodeData"),
        new(CharacterGraphNode.DodgeRoll, CharacterGraphNode.Ground, "PendulumTransitionNodeData"),
        new(CharacterGraphNode.DodgeRoll, CharacterGraphNode.HeavyLanding, "PendulumOnGroundToHeavyLandingTransitionNodeData"),
        new(CharacterGraphNode.DodgeRoll, CharacterGraphNode.Knockback, "PendulumKnockbackTransitionNodeData"),
        new(CharacterGraphNode.DodgeRoll, CharacterGraphNode.Death, "PendulumTransitionNodeData"),
        new(CharacterGraphNode.Ram, CharacterGraphNode.Ground, "PendulumTransitionNodeData"),
        new(CharacterGraphNode.Ram, CharacterGraphNode.HeavyLanding, "PendulumOnGroundToHeavyLandingTransitionNodeData"),
        new(CharacterGraphNode.Ram, CharacterGraphNode.Knockback, "PendulumKnockbackTransitionNodeData"),
        new(CharacterGraphNode.Ram, CharacterGraphNode.Death, "PendulumTransitionNodeData"),
        new(CharacterGraphNode.Slide, CharacterGraphNode.Ground, "PendulumTransitionNodeData"),
        new(CharacterGraphNode.Slide, CharacterGraphNode.HeavyLanding, "PendulumOnGroundToHeavyLandingTransitionNodeData"),
        new(CharacterGraphNode.Slide, CharacterGraphNode.DodgeRoll, "PendulumToDodgeRollTransitionNodeData"),
        new(CharacterGraphNode.Slide, CharacterGraphNode.Zipline, "PendulumToZipLineTransitionNodeData"),
        new(CharacterGraphNode.Slide, CharacterGraphNode.SwingMovement, "PendulumToSwingMovementTransitionNodeData"),
        new(CharacterGraphNode.Slide, CharacterGraphNode.Knockback, "PendulumKnockbackTransitionNodeData"),
        new(CharacterGraphNode.Slide, CharacterGraphNode.Death, "PendulumTransitionNodeData"),
        new(CharacterGraphNode.Death, CharacterGraphNode.Downed, "PendulumDeathToDBNOTransitionData"),
        new(CharacterGraphNode.Downed, CharacterGraphNode.Ground, "PendulumTransitionNodeData"),
        new(CharacterGraphNode.Downed, CharacterGraphNode.HeavyLanding, "PendulumOnGroundToHeavyLandingTransitionNodeData"),
        new(CharacterGraphNode.Downed, CharacterGraphNode.Knockback, "PendulumKnockbackTransitionNodeData"),
        new(CharacterGraphNode.Downed, CharacterGraphNode.Death, "PendulumDBNOToDeathTransitionNodeData"),
        new(CharacterGraphNode.Downed, CharacterGraphNode.Interact, "PendulumToInteractionTransitionNodeData"),
        new(CharacterGraphNode.Knockback, CharacterGraphNode.HeavyLanding, "PendulumOnGroundToHeavyLandingTransitionNodeData"),
        new(CharacterGraphNode.Knockback, CharacterGraphNode.Ground, "PendulumTransitionNodeData"),
        new(CharacterGraphNode.Knockback, CharacterGraphNode.Death, "PendulumTransitionNodeData"),
        new(CharacterGraphNode.Interact, CharacterGraphNode.Ground, "PendulumTransitionNodeData"),
        new(CharacterGraphNode.Interact, CharacterGraphNode.Ground, "PendulumTransitionNodeData"),
        new(CharacterGraphNode.Interact, CharacterGraphNode.Knockback, "PendulumKnockbackTransitionNodeData"),
        new(CharacterGraphNode.Interact, CharacterGraphNode.Death, "PendulumDeathTransitionNodeData"),
        new(CharacterGraphNode.Interact, CharacterGraphNode.Downed, "PendulumDBNOTransitionNodeData"),
        new(CharacterGraphNode.Interact, CharacterGraphNode.Interact, "PendulumInbetweenInteractionsTransitionNodeData"),
        new(CharacterGraphNode.SnapHook, CharacterGraphNode.HeavyLanding, "PendulumOnGroundToHeavyLandingTransitionNodeData"),
        new(CharacterGraphNode.SnapHook, CharacterGraphNode.Ground, "PendulumTransitionNodeData"),
        new(CharacterGraphNode.SnapHook, CharacterGraphNode.Vault, "PendulumOnGroundToVaultTransitionNodeData"),
        new(CharacterGraphNode.SnapHook, CharacterGraphNode.Knockback, "PendulumKnockbackTransitionNodeData"),
        new(CharacterGraphNode.SnapHook, CharacterGraphNode.Death, "PendulumTransitionNodeData"),
        new(CharacterGraphNode.SwingMovement, CharacterGraphNode.HeavyLanding, "PendulumOnGroundToHeavyLandingTransitionNodeData"),
        new(CharacterGraphNode.SwingMovement, CharacterGraphNode.Ground, "PendulumTransitionNodeData"),
        new(CharacterGraphNode.SwingMovement, CharacterGraphNode.Vault, "PendulumOnGroundToVaultTransitionNodeData"),
        new(CharacterGraphNode.SwingMovement, CharacterGraphNode.Knockback, "PendulumKnockbackTransitionNodeData"),
        new(CharacterGraphNode.SwingMovement, CharacterGraphNode.Death, "PendulumTransitionNodeData"),
        new(CharacterGraphNode.WallClimb, CharacterGraphNode.Ground, "PendulumTransitionNodeData"),
        new(CharacterGraphNode.WallClimb, CharacterGraphNode.Vault, "PendulumOnGroundToVaultTransitionNodeData"),
        new(CharacterGraphNode.WallClimb, CharacterGraphNode.VaultJumpOff, "PendulumVaultJumpOffTransitionNodeData"),
        new(CharacterGraphNode.WallClimb, CharacterGraphNode.HeavyLanding, "PendulumOnGroundToHeavyLandingTransitionNodeData"),
        new(CharacterGraphNode.WallClimb, CharacterGraphNode.Knockback, "PendulumKnockbackTransitionNodeData"),
        new(CharacterGraphNode.WallClimb, CharacterGraphNode.Zipline, "PendulumToZipLineTransitionNodeData"),
        new(CharacterGraphNode.WallClimb, CharacterGraphNode.Ladder, "PendulumToLadderTransitionNodeData"),
        new(CharacterGraphNode.WallClimb, CharacterGraphNode.Death, "PendulumTransitionNodeData"),
        new(CharacterGraphNode.SyncedAnimation, CharacterGraphNode.Ground, "PendulumFromSyncedAnimationTransitionNodeData"),
        new(CharacterGraphNode.SyncedAnimation, CharacterGraphNode.Ground, "PendulumTransitionNodeData"),
        new(CharacterGraphNode.SyncedAnimation, CharacterGraphNode.Death, "PendulumDeathTransitionNodeData"),
        new(CharacterGraphNode.SyncedAnimation, CharacterGraphNode.Knockback, "PendulumKnockbackTransitionNodeData"),
    ];

    /// <summary>The class of a fixed node.</summary>
    /// <param name="node">The node.</param>
    /// <returns>Its node data class.</returns>
    public static string NodeClass(CharacterGraphNode node) => s_nodeClasses[(int)node];

    /// <summary>The class of a run's clip nodes.</summary>
    /// <param name="clips">The run.</param>
    /// <returns>Its clip node data class.</returns>
    public static string ClipClass(CharacterGraphClips clips) => clips switch
    {
        CharacterGraphClips.Interact => "PendulumInteractClipNodeData",
        CharacterGraphClips.Vault => "PendulumVaultClipNodeData",
        CharacterGraphClips.VaultJumpOff => "PendulumVaultJumpOffClipNodeData",
        CharacterGraphClips.HeavyLanding => "PendulumHeavyLandingClipNodeData",
        CharacterGraphClips.DodgeRoll => "PendulumDodgeRollClipNodeData",
        CharacterGraphClips.Ram => "PendulumRamClipNodeData",
        _ => throw new ArgumentOutOfRangeException(nameof(clips)),
    };

    /// <summary>The index of a transition in <see cref="Transitions"/>.</summary>
    /// <param name="kind">The transition.</param>
    /// <returns>Its index.</returns>
    public static int TransitionIndex(CharacterGraphTransitionKind kind)
    {
        (CharacterGraphNode from, CharacterGraphNode to, string className, int occurrence) = kind switch
        {
            CharacterGraphTransitionKind.FallCatchEntry => (CharacterGraphNode.Ground, CharacterGraphNode.Vault, "PendulumOnGroundToFallCatchTransitionNodeData", 0),
            CharacterGraphTransitionKind.VaultEntry => (CharacterGraphNode.Ground, CharacterGraphNode.Vault, "PendulumOnGroundToVaultTransitionNodeData", 0),
            CharacterGraphTransitionKind.HeavyLandingEntry => (CharacterGraphNode.Ground, CharacterGraphNode.HeavyLanding, "PendulumOnGroundToHeavyLandingTransitionNodeData", 0),
            CharacterGraphTransitionKind.SlideEntry => (CharacterGraphNode.Ground, CharacterGraphNode.Slide, "PendulumToSlideTransitionNodeData", 0),
            CharacterGraphTransitionKind.InteractEntry => (CharacterGraphNode.Ground, CharacterGraphNode.Interact, "PendulumToInteractionTransitionNodeData", 0),
            CharacterGraphTransitionKind.VaultExit => (CharacterGraphNode.Vault, CharacterGraphNode.Ground, TransitionClass, 0),
            CharacterGraphTransitionKind.VaultToVaultJump => (CharacterGraphNode.Vault, CharacterGraphNode.VaultJumpOff, "PendulumVaultJumpOffTransitionNodeData", 0),
            CharacterGraphTransitionKind.VaultJumpExit => (CharacterGraphNode.VaultJumpOff, CharacterGraphNode.Ground, TransitionClass, 0),
            CharacterGraphTransitionKind.VaultJumpLanding => (CharacterGraphNode.VaultJumpOff, CharacterGraphNode.Ground, "PendulumVaultJumpOffToLandOnGroundTransitionNodeData", 0),
            CharacterGraphTransitionKind.WallRunEntry => (CharacterGraphNode.Ground, CharacterGraphNode.WallClimb, "PendulumToWallClimbTransitionNodeData", 0),
            CharacterGraphTransitionKind.WallRunExit => (CharacterGraphNode.WallClimb, CharacterGraphNode.Ground, TransitionClass, 0),
            CharacterGraphTransitionKind.WallRunToVault => (CharacterGraphNode.WallClimb, CharacterGraphNode.Vault, "PendulumOnGroundToVaultTransitionNodeData", 0),
            CharacterGraphTransitionKind.WallRunToVaultJump => (CharacterGraphNode.WallClimb, CharacterGraphNode.VaultJumpOff, "PendulumVaultJumpOffTransitionNodeData", 0),
            CharacterGraphTransitionKind.ZiplineExit => (CharacterGraphNode.Zipline, CharacterGraphNode.Ground, TransitionClass, 0),
            CharacterGraphTransitionKind.HeavyLandingFinishedExit => (CharacterGraphNode.HeavyLanding, CharacterGraphNode.Ground, TransitionClass, 0),
            CharacterGraphTransitionKind.HeavyLandingQuickExit => (CharacterGraphNode.HeavyLanding, CharacterGraphNode.Ground, TransitionClass, 1),
            CharacterGraphTransitionKind.DodgeRollExit => (CharacterGraphNode.DodgeRoll, CharacterGraphNode.Ground, TransitionClass, 0),
            CharacterGraphTransitionKind.RamExit => (CharacterGraphNode.Ram, CharacterGraphNode.Ground, TransitionClass, 0),
            CharacterGraphTransitionKind.SlideExit => (CharacterGraphNode.Slide, CharacterGraphNode.Ground, TransitionClass, 0),
            CharacterGraphTransitionKind.SlideToDodgeRoll => (CharacterGraphNode.Slide, CharacterGraphNode.DodgeRoll, "PendulumToDodgeRollTransitionNodeData", 0),
            CharacterGraphTransitionKind.InteractExit => (CharacterGraphNode.Interact, CharacterGraphNode.Ground, TransitionClass, 0),
            CharacterGraphTransitionKind.InteractFailedExit => (CharacterGraphNode.Interact, CharacterGraphNode.Ground, TransitionClass, 1),
            CharacterGraphTransitionKind.GroundToDeath => (CharacterGraphNode.Ground, CharacterGraphNode.Death, TransitionClass, 0),
            CharacterGraphTransitionKind.SlideToDeath => (CharacterGraphNode.Slide, CharacterGraphNode.Death, TransitionClass, 0),
            CharacterGraphTransitionKind.DodgeRollToDeath => (CharacterGraphNode.DodgeRoll, CharacterGraphNode.Death, TransitionClass, 0),
            CharacterGraphTransitionKind.RamToDeath => (CharacterGraphNode.Ram, CharacterGraphNode.Death, TransitionClass, 0),
            CharacterGraphTransitionKind.HeavyLandingToDeath => (CharacterGraphNode.HeavyLanding, CharacterGraphNode.Death, TransitionClass, 0),
            CharacterGraphTransitionKind.VaultToDeath => (CharacterGraphNode.Vault, CharacterGraphNode.Death, TransitionClass, 0),
            CharacterGraphTransitionKind.VaultJumpToDeath => (CharacterGraphNode.VaultJumpOff, CharacterGraphNode.Death, TransitionClass, 0),
            CharacterGraphTransitionKind.WallRunToDeath => (CharacterGraphNode.WallClimb, CharacterGraphNode.Death, TransitionClass, 0),
            CharacterGraphTransitionKind.LadderToDeath => (CharacterGraphNode.Ladder, CharacterGraphNode.Death, TransitionClass, 0),
            CharacterGraphTransitionKind.ZiplineToDeath => (CharacterGraphNode.Zipline, CharacterGraphNode.Death, TransitionClass, 0),
            CharacterGraphTransitionKind.InteractToDeath => (CharacterGraphNode.Interact, CharacterGraphNode.Death, "PendulumDeathTransitionNodeData", 0),
            CharacterGraphTransitionKind.DeathToDowned => (CharacterGraphNode.Death, CharacterGraphNode.Downed, "PendulumDeathToDBNOTransitionData", 0),
            CharacterGraphTransitionKind.DownedToGround => (CharacterGraphNode.Downed, CharacterGraphNode.Ground, TransitionClass, 0),
            CharacterGraphTransitionKind.DownedToDeath => (CharacterGraphNode.Downed, CharacterGraphNode.Death, "PendulumDBNOToDeathTransitionNodeData", 0),
            CharacterGraphTransitionKind.HeavyLandingToDowned => (CharacterGraphNode.HeavyLanding, CharacterGraphNode.Downed, "PendulumDBNOTransitionNodeData", 0),
            CharacterGraphTransitionKind.GroundToKnockback => IntoKnockback(CharacterGraphNode.Ground),
            CharacterGraphTransitionKind.SlideToKnockback => IntoKnockback(CharacterGraphNode.Slide),
            CharacterGraphTransitionKind.DodgeRollToKnockback => IntoKnockback(CharacterGraphNode.DodgeRoll),
            CharacterGraphTransitionKind.RamToKnockback => IntoKnockback(CharacterGraphNode.Ram),
            CharacterGraphTransitionKind.HeavyLandingToKnockback => IntoKnockback(CharacterGraphNode.HeavyLanding),
            CharacterGraphTransitionKind.VaultToKnockback => IntoKnockback(CharacterGraphNode.Vault),
            CharacterGraphTransitionKind.VaultJumpToKnockback => IntoKnockback(CharacterGraphNode.VaultJumpOff),
            CharacterGraphTransitionKind.WallRunToKnockback => IntoKnockback(CharacterGraphNode.WallClimb),
            CharacterGraphTransitionKind.LadderToKnockback => IntoKnockback(CharacterGraphNode.Ladder),
            CharacterGraphTransitionKind.ZiplineToKnockback => IntoKnockback(CharacterGraphNode.Zipline),
            CharacterGraphTransitionKind.InteractToKnockback => IntoKnockback(CharacterGraphNode.Interact),
            CharacterGraphTransitionKind.SnapHookToKnockback => IntoKnockback(CharacterGraphNode.SnapHook),
            CharacterGraphTransitionKind.KnockbackExit => (CharacterGraphNode.Knockback, CharacterGraphNode.Ground, TransitionClass, 0),
            CharacterGraphTransitionKind.KnockbackToHeavyLanding => (CharacterGraphNode.Knockback, CharacterGraphNode.HeavyLanding, "PendulumOnGroundToHeavyLandingTransitionNodeData", 0),
            CharacterGraphTransitionKind.KnockbackToDeath => (CharacterGraphNode.Knockback, CharacterGraphNode.Death, TransitionClass, 0),
            _ => throw new ArgumentOutOfRangeException(nameof(kind)),
        };
        return Transitions.Select((transition, index) => (transition, index))
            .Where(entry => entry.transition.From == from && entry.transition.To == to && entry.transition.ClassName == className)
            .Select(entry => entry.index).ElementAt(occurrence);

        static (CharacterGraphNode From, CharacterGraphNode To, string ClassName, int Occurrence) IntoKnockback(CharacterGraphNode node) =>
            (node, CharacterGraphNode.Knockback, "PendulumKnockbackTransitionNodeData", 0);
    }

    /// <summary>
    /// Checks that a node list (each node's class, in id order) is laid out as this type describes: the fixed nodes first,
    /// <see cref="Transitions"/> last, each clip run present and contiguous, and the interact run preceded by the
    /// transition its node plays between clips.
    /// </summary>
    /// <param name="nodes">The node classes.</param>
    /// <returns>Why the list does not fit, or <see langword="null"/> when it does.</returns>
    public static string? Validate(IReadOnlyList<string> nodes)
    {
        ArgumentNullException.ThrowIfNull(nodes);
        if (nodes.Count < s_nodeClasses.Length + Transitions.Count)
        {
            return $"{nodes.Count} nodes, fewer than the fixed nodes and transitions";
        }

        for (int node = 0; node < s_nodeClasses.Length; node++)
        {
            if (nodes[node] != s_nodeClasses[node])
            {
                return $"node {node} is {nodes[node]}, expected {s_nodeClasses[node]}";
            }
        }

        int first = nodes.Count - Transitions.Count;
        for (int transition = 0; transition < Transitions.Count; transition++)
        {
            if (nodes[first + transition] != Transitions[transition].ClassName)
            {
                return $"node {first + transition} is {nodes[first + transition]}, expected transition {Transitions[transition].ClassName}";
            }
        }

        foreach (CharacterGraphClips clips in Enum.GetValues<CharacterGraphClips>())
        {
            string className = ClipClass(clips);
            int start = IndexOf(nodes, className);
            int end = start;
            while (end < nodes.Count && nodes[end] == className)
            {
                end++;
            }

            if (start < 0 || nodes.Skip(end).Contains(className))
            {
                return $"the {className} nodes are missing or not contiguous";
            }
        }

        int interact = IndexOf(nodes, ClipClass(CharacterGraphClips.Interact));
        return nodes[interact - 1] == TransitionClass ? null : $"node {interact - 1} before the interaction clips is {nodes[interact - 1]}, expected {TransitionClass}";
    }

    /// <summary>
    /// The index of the death node's first clip in a node list: the death node makes one plain clip node
    /// (<see cref="DeathClipClass"/>) per animation of its death animation database, right after the synced-animation
    /// clips (<see cref="SyncedAnimationClipClass"/>), which the downed node's subtree (it makes no nodes) separates
    /// from them.
    /// </summary>
    /// <param name="nodes">The node classes.</param>
    /// <param name="clips">The number of death animations.</param>
    /// <returns>The index, or -1 when the list has no such run of <paramref name="clips"/> clips.</returns>
    public static int DeathClipStart(IReadOnlyList<string> nodes, int clips)
    {
        ArgumentNullException.ThrowIfNull(nodes);
        int synced = IndexOf(nodes, SyncedAnimationClipClass);
        if (synced < 0 || clips <= 0)
        {
            return -1;
        }

        int start = synced;
        while (start < nodes.Count && nodes[start] == SyncedAnimationClipClass)
        {
            start++;
        }

        return start + clips <= nodes.Count && Enumerable.Range(start, clips).All(index => nodes[index] == DeathClipClass) ? start : -1;
    }

    /// <summary>
    /// The index of the knockback node's first clip in a node list: the node makes one plain clip node per animation of each
    /// level (<see cref="PawnKnockbackState.ClipIndex"/>), right after the death node's clips.
    /// </summary>
    /// <param name="nodes">The node classes.</param>
    /// <param name="deathClips">The number of death animations.</param>
    /// <param name="clips">The number of knockback animations.</param>
    /// <returns>The index, or -1 when the list has no such run of <paramref name="clips"/> clips.</returns>
    public static int KnockbackClipStart(IReadOnlyList<string> nodes, int deathClips, int clips)
    {
        int death = DeathClipStart(nodes, deathClips);
        int start = death + deathClips;
        return death >= 0 && clips > 0 && start + clips <= nodes.Count && Enumerable.Range(start, clips).All(index => nodes[index] == DeathClipClass) ? start : -1;
    }

    /// <summary>
    /// The index of the ram node's first reaction clip in a node list: the node makes one plain clip node per
    /// <see cref="RamReaction"/> right after its own clip, and then the transition into them.
    /// </summary>
    /// <param name="nodes">The node classes.</param>
    /// <returns>The index, or -1 when the list has no such run.</returns>
    public static int RamReactionStart(IReadOnlyList<string> nodes)
    {
        int start = IndexOf(nodes, ClipClass(CharacterGraphClips.Ram)) + 1;
        int transition = start + RamParameters.Reactions;
        return start > 0 && transition < nodes.Count && nodes[transition] == TransitionClass
            && Enumerable.Range(start, RamParameters.Reactions).All(index => nodes[index] == DeathClipClass) ? start : -1;
    }

    /// <summary>The first index of a class in a node list, or -1.</summary>
    /// <param name="nodes">The node classes.</param>
    /// <param name="className">The class.</param>
    /// <returns>The index.</returns>
    public static int IndexOf(IReadOnlyList<string> nodes, string className)
    {
        ArgumentNullException.ThrowIfNull(nodes);
        for (int node = 0; node < nodes.Count; node++)
        {
            if (nodes[node] == className)
            {
                return node;
            }
        }

        return -1;
    }
}
