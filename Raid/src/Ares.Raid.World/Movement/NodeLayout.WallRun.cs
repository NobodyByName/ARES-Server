using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Movement;

namespace Ares.Raid.World.Movement;

/// <summary>What a tick does with the node of a wall run.</summary>
public enum WallRunNodeStep : byte
{
    /// <summary>No wall run on this tick; a node still running ends with a transition back to ground movement.</summary>
    None,

    /// <summary>The run's first tick: the transition from the ground node into it and its node start.</summary>
    Start,

    /// <summary>The run goes on.</summary>
    Running,

    /// <summary>The run's last tick: the transition back to ground movement and a new ground node start.</summary>
    Exit,
}

/// <summary>What the node of a wall run shows.</summary>
/// <param name="Normal">Direction out of the wall.</param>
/// <param name="EntryClimb">Speed up the wall the run started with.</param>
/// <param name="LostTicks">Ticks in a row that found no wall.</param>
/// <param name="JumpTime">Simulation time of the jump off the wall, or <see cref="PawnWallRunState.JumpHeld"/> or <see cref="PawnWallRunState.JumpReleased"/>.</param>
public readonly record struct WallRunNode(Vector3D Normal, double EntryClimb, int LostTicks, long JumpTime)
{
    /// <summary>What the node of a run shows after a tick.</summary>
    /// <param name="run">The run.</param>
    /// <returns>The node.</returns>
    public static WallRunNode Of(WallRunState run) =>
        new(run.Normal, run.EntryClimb, run.LostTicks, run.JumpReleased ? PawnWallRunState.JumpReleased : PawnWallRunState.JumpHeld);
}

/// <summary>The slots of a wall run.</summary>
/// <param name="Entry">Slot of the transition from the ground node into it, or -1 once it is over.</param>
/// <param name="Ground">Slot of the ground node that transition blends from, or -1 once it is over.</param>
/// <param name="Node">Slot of its node.</param>
/// <param name="EntryTicks">Ticks the transition into it has lasted after its first one.</param>
/// <param name="Leaving">Ticks until its variables end, once another node has taken over; 0 while it runs.</param>
public readonly record struct WallRunSlots(int Entry, int Ground, int Node, int EntryTicks = 0, int Leaving = 0)
{
    /// <summary>The slot the transition into it blends to: its node, or the transition that leaves it.</summary>
    public int EntryTo { get; init; } = Node;

    /// <summary>The run's first tick, which its node and the transition into it count from.</summary>
    public uint Start { get; init; }

    /// <summary>What its node shows.</summary>
    public WallRunNode Shown { get; init; }
}

/// <summary>
/// The wall run's node slots. Its first tick adds the transition into it from the ground node and its node; the ground node
/// ends with that transition. Its last tick adds the transition out of it and a new ground node; a vault or a jump that takes
/// over adds its own. The run's variables end with the transition that leaves it.
/// </summary>
public readonly partial record struct NodeLayout
{
    // Ticks the transitions into the run and from it to ground movement last, their first included.
    private static readonly int s_wallRunTicks = (int)Math.Round(WallRunParameters.TransitionSeconds / PawnBlackboard.TickSeconds);

    // Whether a slot holds one of the variables of a wall run, or the ground node it started from.
    private bool HoldsWallRun(int slot) => WallRun is { } run && (slot == run.Entry || slot == run.Ground || slot == run.Node);

    // The run's step on a tick, before the vault's: a vault or a jump that starts on the tick takes over from the run.
    private NodeLayout StepWallRun(uint frame, WallRunNodeStep step, WallRunNode? shown, VaultNodeStep vault)
    {
        if (step == WallRunNodeStep.Start)
        {
            return StartWallRun(frame, shown ?? default);
        }

        if (WallRun is not { } run)
        {
            return this;
        }

        // When the transition into the run is over, an older one that blends into it blends into what follows it.
        bool entered = run.Entry >= 0 && run.EntryTicks + 1 >= s_wallRunTicks;
        NodeLayout next = entered ? Redirect(run.Entry, run.EntryTo) : this;
        run = run with
        {
            Shown = shown ?? run.Shown,
            Entry = entered ? -1 : run.Entry,
            Ground = entered ? -1 : run.Ground,
            EntryTicks = run.EntryTicks + 1,
        };
        return run.Leaving switch
        {
            1 => next with { WallRun = null },
            > 1 => next with { WallRun = run with { Leaving = run.Leaving - 1 } },
            _ when vault == VaultNodeStep.Start => next with { WallRun = run with { Leaving = PawnTransitionState.Ticks } },
            _ when vault == VaultNodeStep.JumpOff => next with
            {
                WallRun = run with { Leaving = s_jumpEntryTicks, Shown = run.Shown with { JumpTime = (long)frame * PawnBlackboard.TimePerTick } },
            },
            _ when step == WallRunNodeStep.Running => next with { WallRun = run },
            _ => (next with { WallRun = run with { Leaving = s_wallRunTicks } }).ExitTo(frame, run.Node, NodeTransition.WallRunExit),
        };
    }

    // The run's first tick. A transition still blending into the ground node blends into the new one instead, but the one out
    // of an earlier run ends with that run's variables.
    private NodeLayout StartWallRun(uint frame, WallRunNode shown)
    {
        bool leaving = TransitionSlot >= 0 && Transition == NodeTransition.WallRunExit;
        NodeLayout next = this with { WallRun = null, TransitionSlot = leaving ? -1 : TransitionSlot, TransitionTicks = leaving ? 0 : TransitionTicks };
        int entry = next.Free();
        int node = next.Free(entry);
        bool retarget = next.TransitionSlot >= 0 && next.TransitionSlots.To == next.GroundSlot;
        return next with
        {
            LaidOut = next.LaidOut | (1UL << entry) | (1UL << node),
            WallRun = new WallRunSlots(entry, next.GroundSlot, node) { Start = frame, Shown = shown },
            GroundSlot = -1,
            TransitionSlots = retarget ? (next.TransitionSlots.From, entry) : next.TransitionSlots,
        };
    }
}
