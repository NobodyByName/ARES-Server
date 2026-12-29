using Ares.Structs.Game.Movement;

namespace Ares.Raid.World.Movement;

/// <summary>What a tick does with the interact node: the interaction's event on the tick and, to start the node, what it plays.</summary>
/// <param name="Event">The interaction's last event on the tick.</param>
/// <param name="Start">The interaction to play when no interact node runs yet, or null to start none.</param>
public readonly record struct InteractNodeStep(LastInteractionEvent Event, InteractNode? Start = null)
{
    /// <summary>Whether the event keeps the character in the interaction (<c>IsInteracting</c>).</summary>
    public bool Interacting => Event is LastInteractionEvent.AlignmentStarted or LastInteractionEvent.Started or LastInteractionEvent.Restaged;
}

/// <summary>A clip the interact node plays.</summary>
/// <param name="Slot">Slot of its variable.</param>
/// <param name="Index">Its animation's index in the container.</param>
/// <param name="Start">Its first tick.</param>
/// <param name="First">Whether it is the node's first clip.</param>
public readonly record struct InteractClip(int Slot, int Index, uint Start, bool First);

/// <summary>The node slots of an interaction's interact node and what they show.</summary>
/// <param name="Node">The interaction.</param>
/// <param name="Entry">Slot of the transition into the node, or -1 once it is over.</param>
/// <param name="EntryFrom">Slot of the node variable the transition into the node blends from.</param>
/// <param name="EntryTicks">Ticks the transition into the node has lasted after its first one.</param>
/// <param name="NodeSlot">Slot of the node's variable.</param>
/// <param name="Clip">The clip it plays, or null for none.</param>
public readonly record struct InteractSlots(InteractNode Node, int Entry, int EntryFrom, int EntryTicks, int NodeSlot, InteractClip? Clip)
{
    /// <summary>Slot of the transition from the clip before to <see cref="Clip"/>, or -1 when none runs.</summary>
    public int Inner { get; init; } = -1;

    /// <summary>The clip the transition between clips blends from, which ends with it.</summary>
    public InteractClip? InnerFrom { get; init; }

    /// <summary>First tick of the transition between clips.</summary>
    public uint InnerStart { get; init; }

    /// <summary>Ticks the transition between clips has lasted after its first one.</summary>
    public int InnerTicks { get; init; }

    /// <summary>Whether the character was down when it entered the node.</summary>
    public bool EnteredDowned { get; init; }

    /// <summary>Whether the node plays the pre-exit clip.</summary>
    public bool PreExit { get; init; }

    /// <summary>Whether the node plays the interaction's exit clip (it no longer names the container, unless the interaction is unending).</summary>
    public bool Exiting { get; init; }

    /// <summary>Slot of the transition back to ground movement, or -1 before it starts.</summary>
    public int Exit { get; init; } = -1;

    /// <summary>Slot of the ground node the transition back to ground movement blends to.</summary>
    public int ExitTo { get; init; } = -1;

    /// <summary>First tick of the transition back to ground movement.</summary>
    public uint ExitStart { get; init; }

    /// <summary>Ticks the transition back to ground movement has lasted after its first one.</summary>
    public int ExitTicks { get; init; }

    /// <summary>Whether the transition back to ground movement leaves a failed interaction.</summary>
    public bool Failed { get; init; }
}

/// <summary>
/// The interact node's slots. An interaction that enters the node adds the transition into it from the ground node (or the
/// downed node), the node and its first clip in the three lowest free slots; when that transition is over, it ends together
/// with the node it left. The node plays its clips one after the other: the first, then a loop each time a clip finishes, a pre-exit
/// clip a set time before the hold ends, and an exit clip when the interaction ends. Each later clip adds a transition
/// from the clip before and the clip in the two lowest free slots; when that transition is over, it ends together with
/// the clip it left. The node leaves when its exit clip lets it go (or at once when there is no clip to play, or the
/// interaction failed): the transition back to ground movement and a new ground node take the lowest free slots, the
/// node's clips stop, and when that transition is over it ends together with the node's variables.
/// </summary>
public readonly partial record struct NodeLayout
{
    /// <summary>Whether the interact node holds the character: it runs and the transition back to ground movement has not started.</summary>
    public bool InteractRunning => Interact is { Exit: < 0 };

    // The active node while the interact node's variables are laid out: the transition out of it, else the transition
    // into it, else the node.
    private int? InteractActiveSlot => Interact switch
    {
        { Exit: >= 0 } interact => interact.Exit,
        { Entry: >= 0 } interact => interact.Entry,
        { } interact => interact.NodeSlot,
        null => null,
    };

    // Whether a slot holds one of the interact node's variables.
    private bool HoldsInteract(int slot) =>
        Interact is { } interact && (slot == interact.Entry || slot == interact.NodeSlot || slot == interact.Clip?.Slot || slot == interact.Inner
            || slot == interact.InnerFrom?.Slot || slot == interact.Exit);

    /// <summary>The layout after the interact node's step on a tick (after the other nodes' steps).</summary>
    /// <param name="frame">The tick.</param>
    /// <param name="step">The interaction on the tick.</param>
    /// <returns>The next layout.</returns>
    public NodeLayout StepInteract(uint frame, InteractNodeStep step)
    {
        if (Interact is not { } interact)
        {
            return step is { Start: { } node, Interacting: true } ? StartInteract(frame, node) : this;
        }

        NodeLayout next = this;
        if (interact.Entry >= 0)
        {
            if (interact.EntryTicks + 1 < PawnInteractNodeState.EntryTicks)
            {
                interact = interact with { EntryTicks = interact.EntryTicks + 1 };
            }
            else
            {
                next = next.EndInteractEntry();
                interact = next.Interact!.Value;
            }
        }

        // Once the node leaves, its clips stop; its variables end with the transition back to ground movement.
        if (interact.Exit >= 0)
        {
            return interact.ExitTicks + 1 < (interact.Failed ? PawnInteractNodeState.FailedExitTicks : PawnInteractNodeState.ExitTicks)
                ? next with { Interact = interact with { ExitTicks = interact.ExitTicks + 1 } }
                : next with { Interact = null };
        }

        if (interact.Inner >= 0)
        {
            interact = interact.InnerTicks + 1 < PawnInteractNodeState.ClipTransitionTicks
                ? interact with { InnerTicks = interact.InnerTicks + 1 }
                : interact with { Inner = -1, InnerFrom = null, InnerTicks = 0 };
        }

        return (next with { Interact = interact }).RunInteract(frame, step.Event, interact);
    }

    // The node's own update on a tick (SimUpdateSelfBP): an ended interaction plays its exit clip (a failed one leaves at
    // once), a finished clip gives way to the loop, the pre-exit clip starts a set time before the hold ends, and a finished
    // exit clip lets the node go, except in an unending interaction, which holds the clip's last pose. An exit clip the game
    // data has no length of counts as finished, as it would hold the character forever.
    private NodeLayout RunInteract(uint frame, LastInteractionEvent @event, InteractSlots interact)
    {
        InteractNode node = interact.Node;
        double elapsed = (frame - node.Start) * PawnBlackboard.TickSeconds;
        bool finished = interact.Clip is { } clip && node.Finished(clip.Index, frame - clip.Start, clip.First);
        if (interact.Exiting)
        {
            bool endless = interact.Clip is { } exiting && node.Source.Container.Animations[exiting.Index] is { Length: null, ExitWindow: null };
            return (finished || endless) && !node.Source.Unending ? LeaveInteract(frame, failed: false) : this;
        }

        bool succeeded = @event == LastInteractionEvent.Succeeded || (node.Source.Restages && @event == LastInteractionEvent.Restaged);
        if (succeeded || @event == LastInteractionEvent.Failed)
        {
            int exit = node.Find(succeeded ? InteractionAnimationType.DetachmentSuccess : InteractionAnimationType.Detachment, elapsed);
            if (exit < 0)
            {
                return LeaveInteract(frame, failed: false);
            }

            NodeLayout playing = PlayInteractClip(frame, exit, interact with { Exiting = true });
            return succeeded ? playing : playing.LeaveInteract(frame, failed: true);
        }

        if (interact.PreExit)
        {
            return this;
        }

        if (finished)
        {
            int loop = node.Find(InteractionAnimationType.Loop, elapsed);
            return loop < 0 ? LeaveInteract(frame, failed: false) : PlayInteractClip(frame, loop, interact);
        }

        // Only the container's first pre-exit animation counts.
        InteractNodeAnimation? preExit = node.Source.Container.Animations.FirstOrDefault(animation => animation.Type == InteractionAnimationType.PreExit);
        if (preExit is null || elapsed - node.Source.AlignmentSeconds <= node.Source.HoldSeconds - preExit.TimeThreshold)
        {
            return this;
        }

        int index = node.Find(InteractionAnimationType.PreExit, preExit.TimeThreshold);
        return index < 0 ? this : PlayInteractClip(frame, index, interact with { PreExit = true });
    }

    // The node's first tick: the transition into it, the node and its first clip in the lowest free slots, the ground
    // node (or the downed node) still holding its own; a transition still blending into that node blends into the new one instead.
    private NodeLayout StartInteract(uint frame, InteractNode node)
    {
        int entry = Free();
        int nodeSlot = Free(entry);
        int first = node.Find(InteractionAnimationType.Attachment, 0);
        int clip = first < 0 ? -1 : Free(entry, nodeSlot);
        int downed = Death?.Downed ?? -1;
        int from = downed >= 0 ? downed : GroundSlot >= 0 ? GroundSlot : ActiveSlot;
        bool retarget = TransitionSlot >= 0 && TransitionSlots.To == from;
        return this with
        {
            LaidOut = LaidOut | (1UL << entry) | (1UL << nodeSlot) | (clip >= 0 ? 1UL << clip : 0),
            Interact = new InteractSlots(node with { Start = frame }, entry, from, 0, nodeSlot, first < 0 ? null : new InteractClip(clip, first, frame, true))
            {
                EnteredDowned = downed >= 0,
            },
            TransitionSlots = retarget ? (TransitionSlots.From, entry) : TransitionSlots,
            Death = downed >= 0 && Death is { Transition: { } falling } death ? death with { Transition = falling with { To = entry } } : Death,
        };
    }

    // The transition into the node is over: it ends with the ground or downed node it left.
    private NodeLayout EndInteractEntry()
    {
        InteractSlots interact = Interact!.Value;
        return this with
        {
            GroundSlot = GroundSlot == interact.EntryFrom || interact.EnteredDowned ? -1 : GroundSlot,
            Death = interact.EnteredDowned ? null : Death,
            Interact = interact with { Entry = -1, EntryTicks = 0 },
        };
    }

    // A clip after the first: the transition from the clip before and the clip take the lowest free slots. A transition
    // between clips still running ends first, with the clip it left.
    private NodeLayout PlayInteractClip(uint frame, int index, InteractSlots interact)
    {
        NodeLayout next = this with { Interact = interact with { Inner = -1, InnerFrom = null, InnerTicks = 0 } };
        if (interact.Clip is not { } before)
        {
            int alone = next.Free();
            return next with { LaidOut = next.LaidOut | (1UL << alone), Interact = next.Interact!.Value with { Clip = new InteractClip(alone, index, frame, false) } };
        }

        int inner = next.Free();
        int clip = next.Free(inner);
        return next with
        {
            LaidOut = next.LaidOut | (1UL << inner) | (1UL << clip),
            Interact = next.Interact!.Value with
            {
                Clip = new InteractClip(clip, index, frame, false),
                Inner = inner,
                InnerFrom = before,
                InnerStart = frame,
            },
        };
    }

    // The node lets the character go: the transition back to ground movement and a new ground node in the lowest free
    // slots. A transition into the node still running ends with the node it left.
    private NodeLayout LeaveInteract(uint frame, bool failed)
    {
        NodeLayout next = Interact is { Entry: >= 0 } ? EndInteractEntry() : this;
        InteractSlots interact = next.Interact!.Value;
        int exit = next.Free();
        int ground = next.Free(exit);
        return next with
        {
            LaidOut = next.LaidOut | (1UL << exit) | (1UL << ground),
            GroundSlot = ground,
            GroundAdded = true,
            Interact = interact with { Exit = exit, ExitTo = ground, ExitStart = frame, ExitTicks = 0, Failed = failed },
        };
    }
}
