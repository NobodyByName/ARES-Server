using Ares.Common.GameData;
using Ares.Structs.Game.Movement;
using Ares.Structs.Game.Pendulum;

namespace Ares.Raid.World.Movement;

/// <summary>What a tick does with the heavy landing's node.</summary>
public enum HeavyLandingNodeAction : byte
{
    /// <summary>No landing runs on this tick; a landing node still running ends with a transition back to ground movement.</summary>
    None,

    /// <summary>A landing step runs on this tick; without a landing node running, the landing's variables start.</summary>
    Landing,

    /// <summary>The tick after the landing's last step: the transition back to ground movement and a new ground node start.</summary>
    Exit,
}

/// <summary>The landing a heavy landing's node shows.</summary>
/// <param name="ClipId">Id of the clip node the landing plays (<see cref="PawnHeavyLandingState.ClipId"/>).</param>
/// <param name="Heading">Heading the clip's root motion plays along, in radians.</param>
/// <param name="Recovery">Whether a recovery roll softens the landing.</param>
/// <param name="KilledByFall">Whether the fall downed the character.</param>
public readonly record struct HeavyLandingNode(ulong ClipId, double Heading, bool Recovery, bool KilledByFall = false);

/// <summary>What a tick does with the heavy landing's node, and the landing it shows.</summary>
/// <param name="Action">The node step.</param>
/// <param name="Node">The landing a <see cref="HeavyLandingNodeAction.Landing"/> step shows.</param>
/// <param name="QuickExit">Whether an <see cref="HeavyLandingNodeAction.Exit"/> step leaves a landing that ended early.</param>
public readonly record struct HeavyLandingNodeStep(HeavyLandingNodeAction Action, HeavyLandingNode Node = default, bool QuickExit = false)
{
    /// <summary>The node step of a tick: the exit after the landing's last step, else the landing step the tick ran.</summary>
    /// <param name="data">The game data: the landing levels the clip ids count.</param>
    /// <param name="before">The character before the tick.</param>
    /// <param name="stepped">The landing after the tick's landing step, or null when the tick ran none.</param>
    /// <returns>The step.</returns>
    public static HeavyLandingNodeStep Of(GameDataSet data, CharacterState before, HeavyLandingState? stepped)
    {
        ArgumentNullException.ThrowIfNull(data);
        if (before is { LandingFinished: true, Landing: { } ended })
        {
            return new HeavyLandingNodeStep(HeavyLandingNodeAction.Exit, QuickExit: HeavyLandingMovement.ExitOf(ended) == HeavyLandingTransientState.QuickExit);
        }

        return stepped is { } landing
            ? new HeavyLandingNodeStep(HeavyLandingNodeAction.Landing,
                new HeavyLandingNode(data.Movement.HeavyLandingClipId(landing.Clip), landing.Heading,
                    landing.Recovery, landing.Fatal))
            : default;
    }
}

/// <summary>The node slots of a heavy landing's variables.</summary>
/// <param name="Entry">Slot of the transition into the landing, or -1 once it is over.</param>
/// <param name="EntryFrom">Slot of the node variable the transition into the landing blends from.</param>
/// <param name="EntryTicks">Ticks the transition into the landing has lasted after its first one.</param>
/// <param name="Node">Slot of the landing node's variable.</param>
/// <param name="Clip">Slot of the landing's clip node variable.</param>
/// <param name="Start">The landing's first tick, which its node and the transition into it count from.</param>
/// <param name="Landing">The landing the variables show.</param>
/// <param name="Exit">Slot of the transition out of the landing, or -1 before it starts.</param>
/// <param name="ExitTo">Slot of what the transition out of the landing blends to: the ground node, or what took its place.</param>
/// <param name="ExitStart">First tick of the transition out of the landing.</param>
/// <param name="ExitTicks">Ticks the transition out of the landing has lasted after its first one.</param>
/// <param name="QuickExit">Whether the transition out of the landing leaves one that ended early.</param>
/// <param name="OutOfKnockback">Whether the transition into the landing leaves a knockback instead of ground movement.</param>
public readonly record struct HeavyLandingSlots(
    int Entry,
    int EntryFrom,
    int EntryTicks,
    int Node,
    int Clip,
    uint Start,
    HeavyLandingNode Landing,
    int Exit = -1,
    int ExitTo = -1,
    uint ExitStart = 0,
    int ExitTicks = 0,
    bool QuickExit = false,
    bool OutOfKnockback = false);

/// <summary>
/// The heavy landing's node slots. A landing's first tick adds the transition into it from the ground node, its node
/// and its clip node in the three lowest free slots; a transition still blending into the ground node blends into the
/// new one instead. When the transition into the landing is over, it ends together with the ground node it left (a
/// transition that blended into it then blends into the landing's node). The tick after the landing's last step adds the
/// transition out of it and a new ground node in the lowest free slots; a move that starts while that
/// transition blends takes the ground node's place in it. When the transition is over, it ends together with the landing's
/// variables.
/// </summary>
public readonly partial record struct NodeLayout
{
    /// <summary>Whether a heavy landing runs: its node is laid out and the transition out of it has not started.</summary>
    public bool HeavyLandingRunning => HeavyLanding is { Exit: < 0 };

    // The active node while a landing's variables are laid out: the transition out of it, else a transition that started
    // before it (null here), else the transition into it, else its node.
    private int? HeavyLandingActiveSlot => HeavyLanding switch
    {
        { Exit: >= 0 } landing => landing.Exit,
        not null when TransitionSlot >= 0 => null,
        { Entry: >= 0 } landing => landing.Entry,
        { } landing => landing.Node,
        null => null,
    };

    // Whether a slot holds one of the landing's variables.
    private bool HoldsHeavyLanding(int slot) =>
        HeavyLanding is { } landing && (slot == landing.Entry || slot == landing.Node || slot == landing.Clip || slot == landing.Exit);

    // The landing's step on a tick, after the other nodes' steps; a transition that starts on this tick counts from the next.
    private NodeLayout StepHeavyLanding(uint frame, HeavyLandingNodeStep step)
    {
        NodeLayout next = step.Action switch
        {
            HeavyLandingNodeAction.Landing when !HeavyLandingRunning => StartHeavyLanding(frame, step.Node),
            // A fall found fatal after the landing started plays another animation from then on.
            HeavyLandingNodeAction.Landing when HeavyLanding is { } running && running.Landing != step.Node => this with { HeavyLanding = running with { Landing = step.Node } },
            HeavyLandingNodeAction.Exit or HeavyLandingNodeAction.None when HeavyLandingRunning => ExitHeavyLanding(frame, step.QuickExit),
            _ => this,
        };
        if (next.HeavyLanding is not { } landing)
        {
            return next;
        }

        if (landing.Entry >= 0 && landing.Start != frame)
        {
            next = landing.EntryTicks + 1 < PawnHeavyLandingState.EntryTicks
                ? next with { HeavyLanding = landing with { EntryTicks = landing.EntryTicks + 1 } }
                : next.EndHeavyLandingEntry();
        }

        if (next.HeavyLanding is not { Exit: >= 0 } leaving || leaving.ExitStart == frame)
        {
            return next;
        }

        int ticks = leaving.QuickExit ? PawnHeavyLandingState.QuickExitTicks : PawnHeavyLandingState.FinishedExitTicks;
        return leaving.ExitTicks + 1 < ticks
            ? next with { HeavyLanding = leaving with { ExitTicks = leaving.ExitTicks + 1, ExitTo = next.MovementActiveSlot } }
            : next with { HeavyLanding = null };
    }

    // The landing's first tick. A landing that starts while the last one's exit still blends ends that one's variables first.
    private NodeLayout StartHeavyLanding(uint frame, HeavyLandingNode node)
    {
        // One out of a knockback ends what that one still blended out of.
        bool pushed = KnockbackRunning;
        NodeLayout next = pushed ? EndKnockbackEntry() : this with { HeavyLanding = null };
        int entry = next.Free();
        int landing = next.Free(entry);
        int clip = next.Free(entry, landing);
        int from = pushed ? next.Knockback!.Value.Node : next.GroundSlot >= 0 ? next.GroundSlot : next.ActiveSlot;
        bool retarget = next.TransitionSlot >= 0 && next.TransitionSlots.To == from;
        return next with
        {
            LaidOut = next.LaidOut | (1UL << entry) | (1UL << landing) | (1UL << clip),
            HeavyLanding = new HeavyLandingSlots(entry, from, 0, landing, clip, frame, node, OutOfKnockback: pushed),
            Knockback = pushed ? next.Knockback!.Value with { Landed = true } : next.Knockback,
            TransitionSlots = retarget ? (next.TransitionSlots.From, entry) : next.TransitionSlots,
        };
    }

    // The transition into the landing is over: it ends with the ground node it left, and a transition that blended into it
    // blends into the landing's node.
    private NodeLayout EndHeavyLandingEntry()
    {
        HeavyLandingSlots landing = HeavyLanding!.Value;
        return this with
        {
            HeavyLanding = landing with { Entry = -1, EntryTicks = 0 },
            Knockback = landing.OutOfKnockback ? null : Knockback,
            GroundSlot = GroundSlot == landing.EntryFrom ? -1 : GroundSlot,
            TransitionSlots = TransitionSlot >= 0 && TransitionSlots.To == landing.Entry ? (TransitionSlots.From, landing.Node) : TransitionSlots,
        };
    }

    // The tick after the landing's last step: the transition out of it and a new ground node.
    private NodeLayout ExitHeavyLanding(uint frame, bool quick)
    {
        NodeLayout next = HeavyLanding is { Entry: >= 0 } ? EndHeavyLandingEntry() : this;
        int exit = next.Free();
        int ground = next.GroundSlot >= 0 ? next.GroundSlot : next.Free(exit);
        return next with
        {
            LaidOut = next.LaidOut | (1UL << exit) | (1UL << ground),
            HeavyLanding = next.HeavyLanding!.Value with { Exit = exit, ExitTo = ground, ExitStart = frame, ExitTicks = 0, QuickExit = quick },
            GroundSlot = ground,
            GroundAdded = next.GroundSlot < 0,
        };
    }

    // The landing's variables and the transitions into and out of it as a frame holds them.
    private static NodeLayout ReadHeavyLanding(NodeLayout layout, IReadOnlyDictionary<int, PendulumSlot> frame, uint tick, Func<int, int> logical, CharacterGraph graph)
    {
        if (frame.Values.FirstOrDefault(slot => slot.DescriptorId == PawnHeavyLandingState.DescriptorId) is not { } node)
        {
            return layout;
        }

        IReadOnlyList<PendulumField> fields = PendulumRegistry.Descriptors[PawnHeavyLandingState.DescriptorId].Fields;
        IReadOnlyList<PendulumField> clipFields = PendulumRegistry.Descriptors[PawnHeavyLandingState.ClipDescriptorId].Fields;
        PendulumSlot? clip = frame.Values.FirstOrDefault(slot => slot.DescriptorId == PawnHeavyLandingState.ClipDescriptorId);
        HeavyLandingNode values = clip is null ? default : new HeavyLandingNode(PendulumCodec.Integer(clipFields[PawnHeavyLandingState.ClipIdField], clip.Value),
            PendulumRotations.Yaw(PendulumCodec.Quaternion((PendulumQuaternionField)clipFields[PawnHeavyLandingState.ClipOrientationField], clip.Value),
                (PendulumQuaternionField)clipFields[PawnHeavyLandingState.ClipOrientationField]),
            (PendulumCodec.Integer(fields[PawnHeavyLandingState.FlagsField], node.Value) & PawnHeavyLandingState.RecoveryRollFlag) != 0,
            (PendulumCodec.Integer(fields[PawnHeavyLandingState.FlagsField], node.Value) & PawnHeavyLandingState.KilledByFallFlag) != 0);
        HeavyLandingSlots landing = new(-1, -1, 0, logical(node.Slot), logical(clip?.Slot ?? -1), Time(fields[PawnHeavyLandingState.StartTimeField], node.Value), values);
        IReadOnlyList<PendulumField> transitionFields = PendulumRegistry.Descriptors[PawnTransitionState.DescriptorId].Fields;
        foreach (PendulumSlot transition in frame.Values.Where(slot => slot.DescriptorId == PawnTransitionState.DescriptorId))
        {
            ulong kind = PendulumCodec.Integer(transitionFields[PawnTransitionState.UnknownField0], transition.Value);
            uint start = Time(transitionFields[PawnTransitionState.StartTimeField], transition.Value);
            int from = logical((int)PendulumCodec.Integer(transitionFields[PawnTransitionState.FromSlotField], transition.Value));
            int to = logical((int)PendulumCodec.Integer(transitionFields[PawnTransitionState.ToSlotField], transition.Value));
            ulong quickExit = graph.Transition(CharacterGraphTransitionKind.HeavyLandingQuickExit);
            bool pushed = kind == graph.Transition(CharacterGraphTransitionKind.KnockbackToHeavyLanding);
            if (pushed || kind == graph.Transition(CharacterGraphTransitionKind.HeavyLandingEntry))
            {
                landing = landing with { Entry = logical(transition.Slot), EntryFrom = from, EntryTicks = (int)(tick - start), OutOfKnockback = pushed };
            }
            else if (kind == quickExit || kind == graph.Transition(CharacterGraphTransitionKind.HeavyLandingFinishedExit))
            {
                landing = landing with { Exit = logical(transition.Slot), ExitTo = to, ExitStart = start, ExitTicks = (int)(tick - start), QuickExit = kind == quickExit };
            }
        }

        return layout with { HeavyLanding = landing };

        static uint Time(PendulumField field, byte[] value) => (uint)((PendulumCodec.Integer(field, value) - PawnSlideState.TimeBias) / PawnBlackboard.TimePerTick);
    }
}
