using Ares.Structs.Game.Movement;

namespace Ares.Raid.World.Movement;

/// <summary>What a tick does with the death and downed nodes.</summary>
public enum DeathNodeAction : byte
{
    /// <summary>Nothing starts; a running transition goes on.</summary>
    None,

    /// <summary>The death node starts, with a transition from the active node.</summary>
    Death,

    /// <summary>The downed node starts, with a transition from the death node (or from the active node without one).</summary>
    Downed,

    /// <summary>The downed node sets its temporary variable that sends the character back to the death node.</summary>
    DiedAgain,

    /// <summary>The character stood up: the transition from the downed node back to ground movement and a new ground node start.</summary>
    Revived,
}

/// <summary>The animation a death node's variables show.</summary>
/// <param name="ClipId">The stored id of the clip node it plays.</param>
/// <param name="Heading">The fixed heading of its root motion, in radians.</param>
/// <param name="SteeringAngle">The stored start steering angle (<see cref="PawnDeathNodeState.SteeringAngle"/>).</param>
public readonly record struct DeathNode(ulong ClipId, double Heading, ulong SteeringAngle);

/// <summary>What a tick does with the death and downed nodes.</summary>
/// <param name="Action">The step.</param>
/// <param name="Kind">The transition a <see cref="DeathNodeAction.Death"/> or <see cref="DeathNodeAction.Downed"/> step starts with.</param>
/// <param name="Node">The animation a <see cref="DeathNodeAction.Death"/> step shows.</param>
/// <param name="Duration">Ticks the started transition lasts, its first included.</param>
public readonly record struct DeathNodeStep(DeathNodeAction Action, CharacterGraphTransitionKind Kind = default, DeathNode Node = default, int Duration = 0)
{
    /// <summary>The step of a ground tick: the transition back from a downed node the character has stood up in, else none.</summary>
    /// <param name="before">The character before the tick.</param>
    /// <returns>The step.</returns>
    public static DeathNodeStep Of(CharacterState before) =>
        before.Downed is { Exited: true } ? new DeathNodeStep(DeathNodeAction.Revived, CharacterGraphTransitionKind.DownedToGround, Duration: DeathMovementParameters.RevivedTicks) : new DeathNodeStep(DeathNodeAction.None);
}

/// <summary>A transition the death and downed nodes run.</summary>
/// <param name="Slot">Its slot.</param>
/// <param name="Kind">The transition.</param>
/// <param name="Start">Its first tick.</param>
/// <param name="From">Slot of the node variable it blends from, which ends with it.</param>
/// <param name="To">Slot of the node variable it blends to.</param>
/// <param name="Duration">Ticks it lasts, its first included.</param>
/// <param name="Ticks">Ticks it has lasted after its first.</param>
public readonly record struct DeathTransition(int Slot, CharacterGraphTransitionKind Kind, uint Start, int From, int To, int Duration, int Ticks = 0);

/// <summary>The node slots of the death and downed nodes.</summary>
/// <param name="Transition">The running transition into, between or out of them, or null.</param>
/// <param name="Node">Slot of the death node's variable, or -1.</param>
/// <param name="Clip">Slot of the death node's clip node variable, or -1.</param>
/// <param name="NodeStart">The death node's first tick.</param>
/// <param name="Death">The animation the death node shows.</param>
/// <param name="Downed">Slot of the downed node's variable, or -1.</param>
/// <param name="DownedStart">The downed node's first tick.</param>
/// <param name="Query">Slot of the downed node's temporary variable on the tick it is set, or -1.</param>
/// <param name="Left">Slot of the node the transition into the death node left, which the downed node takes; -1 for none.</param>
public readonly record struct DeathSlots(DeathTransition? Transition, int Node, int Clip, uint NodeStart, DeathNode Death, int Downed, uint DownedStart, int Query = -1,
    int Left = -1);

/// <summary>
/// The death and downed nodes' slots. The death node's first tick adds the transition into it from the active node, its
/// node and its clip node in the three lowest free slots, and ends every other movement node but the one the transition
/// leaves (<see cref="LeftNode"/>), which keeps its variables until then. The downed node's first tick adds the transition
/// from the death node in the lowest free slot and the downed node in the slot of the node the death node replaced, or the
/// next free one while that slot is taken. A transition ends, after its duration, together with the node it left: the
/// transition into the downed node with the death node and its clip, the one back to ground movement with the downed node.
/// </summary>
public readonly partial record struct NodeLayout
{
    // The active node while the death or downed node is laid out: the running transition, else the death node, else the downed node.
    private int? DeathActiveSlot => Death switch
    {
        { Transition: { } transition } => transition.Slot,
        { Node: >= 0 } death => death.Node,
        { Downed: >= 0 } death => death.Downed,
        _ => null,
    };

    /// <summary>
    /// The movement node a character that dies, goes down or is pushed leaves: the one that runs, even while the transition
    /// into it still blends. A node whose transition back to ground movement blends has given way to the ground node.
    /// </summary>
    private (int Slot, CharacterGraphNode Node) LeftMove => this switch
    {
        { Interact: { Exit: < 0 } interact } => (interact.NodeSlot, CharacterGraphNode.Interact),
        { KnockbackRunning: true, Knockback: { } knockback } => (knockback.Node, CharacterGraphNode.Knockback),
        { HeavyLanding: { Exit: < 0 } landing } => (landing.Node, CharacterGraphNode.HeavyLanding),
        { RollSlot: >= 0, LeavingRoll: false } => (RollSlot, Ram is null ? CharacterGraphNode.DodgeRoll : CharacterGraphNode.Ram),
        { VaultRunning: true, VaultJump: { } jump } => (jump.Node, CharacterGraphNode.VaultJumpOff),
        { VaultRunning: true } => (VaultSlot, CharacterGraphNode.Vault),
        { WallRun: { Leaving: 0 } run } => (run.Node, CharacterGraphNode.WallClimb),
        { SlideSlot: >= 0 } and not { TransitionSlot: >= 0, TransitionOut: true } => (SlideSlot, CharacterGraphNode.Slide),
        _ => (GroundSlot >= 0 ? GroundSlot : ActiveSlot, CharacterGraphNode.Ground),
    };

    /// <summary>The movement node a character that dies or goes down leaves, and the transition from it into the death node.</summary>
    public (int Slot, CharacterGraphTransitionKind IntoDeath) LeftNode => (LeftMove.Slot, LeftMove.Node switch
    {
        CharacterGraphNode.Interact => CharacterGraphTransitionKind.InteractToDeath,
        CharacterGraphNode.Knockback => CharacterGraphTransitionKind.KnockbackToDeath,
        CharacterGraphNode.HeavyLanding => CharacterGraphTransitionKind.HeavyLandingToDeath,
        CharacterGraphNode.DodgeRoll => CharacterGraphTransitionKind.DodgeRollToDeath,
        CharacterGraphNode.Ram => CharacterGraphTransitionKind.RamToDeath,
        CharacterGraphNode.VaultJumpOff => CharacterGraphTransitionKind.VaultJumpToDeath,
        CharacterGraphNode.Vault => CharacterGraphTransitionKind.VaultToDeath,
        CharacterGraphNode.WallClimb => CharacterGraphTransitionKind.WallRunToDeath,
        CharacterGraphNode.Slide => CharacterGraphTransitionKind.SlideToDeath,
        _ => CharacterGraphTransitionKind.GroundToDeath,
    });

    // Whether a slot holds one of the death and downed nodes' variables, or the node a transition of theirs leaves.
    private bool HoldsDeath(int slot) =>
        Death is { } death && (slot == death.Node || slot == death.Clip || slot == death.Downed || slot == death.Query
            || (death.Transition is { } transition && (slot == transition.Slot || slot == transition.From || slot == transition.To)));

    // The death and downed nodes' step on a tick, after the other nodes' steps; a transition that starts on this tick
    // counts from the next.
    private NodeLayout StepDeath(uint frame, DeathNodeStep step)
    {
        NodeLayout next = Death is { Query: >= 0 } running ? this with { Death = running with { Query = -1 } } : this;
        next = step.Action switch
        {
            DeathNodeAction.Death => next.StartDeath(frame, step),
            DeathNodeAction.Downed when next.Death is not { Downed: >= 0 } => next.StartDowned(frame, step),
            DeathNodeAction.DiedAgain when next.Death is { } downed => next with { Death = downed with { Query = next.Free() } },
            DeathNodeAction.Revived when next.Death is { Downed: >= 0 } => next.Revive(frame, step),
            _ => next,
        };
        if (next.Death is not { Transition: { } transition } slots || transition.Start == frame)
        {
            return next;
        }

        if (transition.Ticks + 1 < transition.Duration)
        {
            return next with { Death = slots with { Transition = transition with { Ticks = transition.Ticks + 1 } } };
        }

        // The transition is over and ends with the node it left.
        bool leftMovement = transition.From != slots.Node && transition.From != slots.Downed;
        DeathSlots ended = slots with
        {
            Transition = null,
            Node = transition.From == slots.Node ? -1 : slots.Node,
            Clip = transition.From == slots.Node ? -1 : slots.Clip,
            Downed = transition.From == slots.Downed ? -1 : slots.Downed,
        };
        next = leftMovement ? next.Only(-1) : next;
        return next with { Death = ended is { Node: < 0, Downed: < 0, Query: < 0 } ? null : ended };
    }

    // The layout with the variables of one movement node (-1 for none), without the transitions into and out of it.
    private NodeLayout Only(int node)
    {
        return this with
        {
            GroundSlot = Kept(GroundSlot),
            SlideSlot = Kept(SlideSlot),
            Slide = Kept(SlideSlot) >= 0 ? Slide : null,
            TransitionSlot = -1,
            TransitionTicks = 0,
            RollSlot = Kept(RollSlot),
            RollClipSlot = Kept(RollSlot) >= 0 ? RollClipSlot : -1,
            RollEntrySlot = -1,
            Roll = Kept(RollSlot) >= 0 ? Roll : null,
            Ram = Kept(RollSlot) >= 0 ? Ram : null,
            VaultEntrySlot = -1,
            VaultEntryTicks = 0,
            VaultSlot = Kept(VaultSlot),
            VaultClipSlot = Kept(VaultSlot) >= 0 ? VaultClipSlot : -1,
            Vault = Kept(VaultSlot) >= 0 ? Vault : null,
            VaultJump = VaultJump is { } jump && jump.Node == node ? jump with { Entry = -1 } : null,
            WallRun = WallRun is { } run && run.Node == node ? run with { Entry = -1, Ground = -1 } : null,
            Knockback = Knockback is { } knockback && knockback.Node == node ? knockback with { Entry = -1, Exit = -1 } : null,
            HeavyLanding = HeavyLanding is { } landing && landing.Node == node ? landing with { Entry = -1, Exit = -1 } : null,
            Interact = Interact is { } interact && interact.NodeSlot == node ? interact with { Entry = -1, Inner = -1, InnerFrom = null, Exit = -1 } : null,
        };

        int Kept(int slot) => slot == node ? slot : -1;
    }

    // The death node's first tick: every other movement node ends but the one the transition leaves.
    private NodeLayout StartDeath(uint frame, DeathNodeStep step)
    {
        DeathSlots? downed = step.Kind == CharacterGraphTransitionKind.DownedToDeath ? Death : null;
        int from = downed?.Downed ?? LeftNode.Slot;
        NodeLayout next = Only(from) with
        {
            Death = new DeathSlots(new DeathTransition(-1, step.Kind, frame, from, -1, 0), -1, -1, frame, step.Node, downed?.Downed ?? -1, downed?.DownedStart ?? 0,
                Left: from),
        };
        int transition = next.Free();
        int node = next.Free(transition);
        int clip = next.Free(transition, node);
        return next with
        {
            LaidOut = next.LaidOut | (1UL << transition) | (1UL << node) | (1UL << clip),
            Death = next.Death!.Value with
            {
                Transition = new DeathTransition(transition, step.Kind, frame, from, node, step.Duration),
                Node = node,
                Clip = clip,
            },
        };
    }

    // The downed node's first tick: from the death node, or straight from the node that runs (a heavy landing).
    private NodeLayout StartDowned(uint frame, DeathNodeStep step)
    {
        NodeLayout next;
        int from;
        if (Death is { Node: >= 0 } death)
        {
            from = death.Node;
            next = Only(GroundSlot);
        }
        else
        {
            from = LeftNode.Slot;
            next = Only(from) with { Death = new DeathSlots(new DeathTransition(-1, step.Kind, frame, from, -1, 0), -1, -1, frame, default, -1, frame) };
        }

        // The downed node takes the slot of the node the death node replaced once that slot is free; the transition the
        // lowest other free slot.
        int left = next.Death?.Left ?? -1;
        bool replaces = left >= 0 && next.Unheld(left);
        int transition = next.Free(replaces ? left : -1);
        int downed = replaces ? left : next.Free(transition);
        return next with
        {
            LaidOut = next.LaidOut | (1UL << transition) | (1UL << downed),
            Death = (next.Death ?? default) with
            {
                Transition = new DeathTransition(transition, step.Kind, frame, from, downed, step.Duration),
                Downed = downed,
                DownedStart = frame,
                Query = -1,
            },
        };
    }

    // The character stood up: the transition back to ground movement and a new ground node.
    private NodeLayout Revive(uint frame, DeathNodeStep step)
    {
        DeathSlots death = Death!.Value with { Transition = null };
        NodeLayout next = this with { Death = death };
        int transition = next.Free();
        int ground = next.GroundSlot >= 0 ? next.GroundSlot : next.Free(transition);
        return next with
        {
            LaidOut = next.LaidOut | (1UL << transition) | (1UL << ground),
            Death = death with { Transition = new DeathTransition(transition, step.Kind, frame, death.Downed, ground, step.Duration) },
            GroundSlot = ground,
            GroundAdded = next.GroundSlot < 0,
        };
    }
}
