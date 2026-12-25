using Ares.Common.GameData;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Movement;
using Ares.Structs.Game.Pendulum;
using Ares.Structs.Game.Physics;

namespace Ares.Raid.World.Movement;

/// <summary>The push a knockback's node shows.</summary>
/// <param name="ClipId">Id of the clip node the knockback plays (<see cref="MovementTuning.KnockbackClipId"/>); a throw plays none.</param>
/// <param name="Heading">Heading the clip's root motion plays along, in radians.</param>
/// <param name="Push">The push.</param>
public readonly record struct KnockbackNode(ulong ClipId, double Heading, Push Push);

/// <summary>The node slots of a knockback's variables.</summary>
/// <param name="Entry">Slot of the transition into the knockback, or -1 once it is over.</param>
/// <param name="EntryFrom">Slot of the node variable the transition into the knockback leaves.</param>
/// <param name="EntryKind">The transition into the knockback.</param>
/// <param name="Node">Slot of the knockback node's variable.</param>
/// <param name="Clip">Slot of the knockback's clip node variable, or -1 for a throw, which plays no clip.</param>
/// <param name="Start">The knockback's first tick, which its node and the transition into it count from.</param>
/// <param name="Knockback">The push the variables show.</param>
public readonly record struct KnockbackSlots(int Entry, int EntryFrom, CharacterGraphTransitionKind EntryKind, int Node, int Clip, uint Start, KnockbackNode Knockback)
{
    /// <summary>Slot of the transition back to ground movement, or -1 before it starts.</summary>
    public int Exit { get; init; } = -1;

    /// <summary>Slot of what the transition back blends to: the ground node, or what took its place.</summary>
    public int ExitTo { get; init; } = -1;

    /// <summary>First tick of the transition back to ground movement.</summary>
    public uint ExitStart { get; init; }

    /// <summary>Whether a heavy landing took over, whose transition out of the knockback ends the knockback's variables.</summary>
    public bool Landed { get; init; }
}

/// <summary>
/// The knockback's node slots. A knockback's first tick adds the transition into it from the movement node that runs, its node
/// and its clip node, which a throw has not, in the lowest free slots, and ends every other movement node but the one it leaves
/// (<see cref="LeftMove"/>), which ends with that transition. The tick after the knockback's last step adds the transition back
/// to ground movement and a new ground node; the knockback's variables end with that transition, or with the one into the
/// heavy landing that takes over.
/// </summary>
public readonly partial record struct NodeLayout
{
    /// <summary>Whether a knockback runs: its node is laid out and nothing has taken over from it.</summary>
    public bool KnockbackRunning => Knockback is { Exit: < 0, Landed: false };

    // The active node while a knockback's variables are laid out: the transition out of it, else the one into it, else its node.
    private int? KnockbackActiveSlot => Knockback switch
    {
        { Exit: >= 0 } knockback => knockback.Exit,
        null or { Landed: true } => null,
        { Entry: >= 0 } knockback => knockback.Entry,
        { } knockback => knockback.Node,
    };

    /// <summary>The layout after a tick of a knockback, which no other movement node shares.</summary>
    /// <param name="frame">The tick's input frame.</param>
    /// <param name="started">The push whose knockback starts on this tick, or null when one goes on.</param>
    /// <param name="onLadder">Whether the character it starts for is on a ladder.</param>
    /// <param name="onZipline">Whether the character it starts for rides a zipline.</param>
    /// <param name="pulled">Whether a Snap Hook pulls the character it starts for.</param>
    /// <param name="death">What the tick does with the downed node: a character pushed as it has stood up leaves it first.</param>
    /// <returns>The next layout.</returns>
    public NodeLayout NextKnockback(uint frame, KnockbackNode? started, bool onLadder = false, bool onZipline = false, bool pulled = false,
        DeathNodeStep death = default)
    {
        NodeLayout next = (this with { GroundAdded = false }).StepDeath(frame, death);
        if (started is not { } push)
        {
            return next.Knockback is { Entry: >= 0 } entering && frame - entering.Start >= KnockbackParameters.EntryTicks ? next.EndKnockbackEntry() : next;
        }

        CharacterGraphTransitionKind? carried = onLadder ? CharacterGraphTransitionKind.LadderToKnockback
            : onZipline ? CharacterGraphTransitionKind.ZiplineToKnockback
            : pulled ? CharacterGraphTransitionKind.SnapHookToKnockback
            : null;
        return next.StartKnockback(frame, push, carried);
    }

    // Whether a slot holds one of the knockback's variables.
    private bool HoldsKnockback(int slot) =>
        Knockback is { } knockback && (slot == knockback.Entry || slot == knockback.Node || slot == knockback.Clip || slot == knockback.Exit);

    // The knockback's first tick: every other movement node ends but the one the transition leaves.
    private NodeLayout StartKnockback(uint frame, KnockbackNode push, CharacterGraphTransitionKind? carried)
    {
        (int from, CharacterGraphNode move) = LeftMove;
        NodeLayout next = Only(from);
        int entry = next.Free();
        int node = next.Free(entry);
        int clip = push.Push.Throws ? -1 : next.Free(entry, node);
        return next with
        {
            LaidOut = next.LaidOut | (1UL << entry) | (1UL << node) | (clip < 0 ? 0 : 1UL << clip),
            Knockback = new KnockbackSlots(entry, from, carried ?? IntoKnockback(move), node, clip, frame, push),
            // Someone who has just stood up still blends out of the downed node, now into this transition.
            Death = next.Death is { Transition: { } standing } death ? death with { Transition = standing with { To = entry } } : next.Death,
        };
    }

    // The transition into the knockback is over: it ends with the node it left, and with what still led there from the downed node.
    private NodeLayout EndKnockbackEntry() => Only(Knockback!.Value.Node) with { Death = null };

    // The tick after the knockback's last step: the transition back to ground movement and a new ground node.
    private NodeLayout ExitKnockback(uint frame)
    {
        if (!KnockbackRunning)
        {
            return this with { GroundAdded = false };
        }

        NodeLayout next = EndKnockbackEntry();
        int exit = next.Free();
        int ground = next.Free(exit);
        return next with
        {
            LaidOut = next.LaidOut | (1UL << exit) | (1UL << ground),
            Knockback = next.Knockback!.Value with { Exit = exit, ExitTo = ground, ExitStart = frame },
            GroundSlot = ground,
            GroundAdded = true,
        };
    }

    // The transition back to ground movement on a tick, after the other nodes' steps: a move that started takes the ground
    // node's place in it, and when it is over the knockback's variables end with it.
    private NodeLayout StepKnockbackExit(uint frame) => Knockback is not { Exit: >= 0 } leaving ? this
        : frame - leaving.ExitStart >= KnockbackParameters.ExitTicks ? this with { Knockback = null }
        : this with { Knockback = leaving with { ExitTo = HeavyLandingActiveSlot ?? MovementActiveSlot } };

    private static CharacterGraphTransitionKind IntoKnockback(CharacterGraphNode move) => move switch
    {
        CharacterGraphNode.Interact => CharacterGraphTransitionKind.InteractToKnockback,
        CharacterGraphNode.HeavyLanding => CharacterGraphTransitionKind.HeavyLandingToKnockback,
        CharacterGraphNode.DodgeRoll => CharacterGraphTransitionKind.DodgeRollToKnockback,
        CharacterGraphNode.Ram => CharacterGraphTransitionKind.RamToKnockback,
        CharacterGraphNode.VaultJumpOff => CharacterGraphTransitionKind.VaultJumpToKnockback,
        CharacterGraphNode.Vault => CharacterGraphTransitionKind.VaultToKnockback,
        CharacterGraphNode.WallClimb => CharacterGraphTransitionKind.WallRunToKnockback,
        CharacterGraphNode.Slide => CharacterGraphTransitionKind.SlideToKnockback,
        _ => CharacterGraphTransitionKind.GroundToKnockback,
    };

    // The knockback's variables and the transitions into and out of it as a frame holds them.
    private static NodeLayout ReadKnockback(NodeLayout layout, IReadOnlyDictionary<int, PendulumSlot> frame, Func<int, int> logical, CharacterGraph graph)
    {
        if (frame.Values.FirstOrDefault(slot => slot.DescriptorId == PawnKnockbackState.DescriptorId) is not { } node)
        {
            return layout;
        }

        int clipSlot = (int)Integer(node, PawnKnockbackState.ClipSlotField);
        KnockbackNode values = default;
        PendulumQuaternionField directionField = (PendulumQuaternionField)Fields(node)[PawnKnockbackState.DirectionField];
        PendulumQuaternion direction = PendulumCodec.Quaternion(directionField, node.Value);
        (double yaw, double pitch) = (PendulumRotations.Yaw(direction, directionField), PendulumRotations.Pitch(direction, directionField));
        Push push = new((ForceMagnitude)Integer(node, PawnKnockbackState.StrengthField),
            new Vector3D(Math.Cos(yaw) * Math.Cos(pitch), Math.Sin(yaw) * Math.Cos(pitch), Math.Sin(pitch)));
        if (push.Throws)
        {
            values = new KnockbackNode(0, 0, push with { Speed = KnockbackNodeValues.CustomSpeed.Value(Integer(node, PawnKnockbackState.CustomSpeedField)) });
        }
        else if (frame.TryGetValue(clipSlot, out PendulumSlot? clip) && clip.DescriptorId == PawnDeathClipState.DescriptorId)
        {
            PendulumQuaternionField orientation = (PendulumQuaternionField)Fields(clip)[PawnDeathClipState.OrientationField];
            values = new KnockbackNode(Integer(clip, PawnDeathClipState.ClipIdField), PendulumRotations.Yaw(PendulumCodec.Quaternion(orientation, clip.Value), orientation), push);
        }

        KnockbackSlots knockback = new(-1, -1, CharacterGraphTransitionKind.GroundToKnockback, logical(node.Slot), push.Throws ? -1 : logical(clipSlot),
            Time(node, PawnKnockbackState.StartTimeField), values);
        foreach (PendulumSlot transition in frame.Values.Where(slot => slot.DescriptorId == PawnTransitionState.DescriptorId))
        {
            int from = logical((int)Integer(transition, PawnTransitionState.FromSlotField));
            int to = logical((int)Integer(transition, PawnTransitionState.ToSlotField));
            ulong kind = Integer(transition, PawnTransitionState.UnknownField0);
            if (to == knockback.Node)
            {
                knockback = knockback with
                {
                    Entry = logical(transition.Slot),
                    EntryFrom = from,
                    EntryKind = Enum.GetValues<CharacterGraphTransitionKind>().First(known => graph.Transition(known) == kind),
                };
            }
            else if (from == knockback.Node)
            {
                knockback = kind == graph.Transition(CharacterGraphTransitionKind.KnockbackExit)
                    ? knockback with { Exit = logical(transition.Slot), ExitTo = to, ExitStart = Time(transition, PawnTransitionState.StartTimeField) }
                    : knockback with { Landed = kind == graph.Transition(CharacterGraphTransitionKind.KnockbackToHeavyLanding) };
            }
        }

        return layout with { Knockback = knockback };

        static IReadOnlyList<PendulumField> Fields(PendulumSlot variable) => PendulumRegistry.Descriptors[variable.DescriptorId!.Value].Fields;
        static ulong Integer(PendulumSlot variable, int field) => PendulumCodec.Integer(Fields(variable)[field], variable.Value);
        static uint Time(PendulumSlot variable, int field) => (uint)((Integer(variable, field) - PawnSlideState.TimeBias) / PawnBlackboard.TimePerTick);
    }
}
