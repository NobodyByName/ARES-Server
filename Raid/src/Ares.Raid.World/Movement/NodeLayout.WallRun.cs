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

/// <summary>The slots of a wall run.</summary>
/// <param name="Entry">Slot of the transition from the ground node into it, or -1 once it is over.</param>
/// <param name="Ground">Slot of the ground node that transition blends from, or -1 once it is over.</param>
/// <param name="Node">Slot of its node.</param>
/// <param name="EntryTicks">Ticks the transition into it has lasted after its first one.</param>
/// <param name="Leaving">Ticks until its variables end, once another node has taken over; 0 while it runs.</param>
public readonly record struct WallRunSlots(int Entry, int Ground, int Node, int EntryTicks = 0, int Leaving = 0)
{
    /// <summary>Slot of the active node: the transition while it runs, else the run's node.</summary>
    public int ActiveSlot => Entry >= 0 ? Entry : Node;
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
    private NodeLayout StepWallRun(uint frame, WallRunNodeStep step, VaultNodeStep vault)
    {
        if (step == WallRunNodeStep.Start)
        {
            return StartWallRun();
        }

        if (WallRun is not { } run)
        {
            return this;
        }

        run = run.Entry < 0 ? run
            : run.EntryTicks + 1 < s_wallRunTicks ? run with { EntryTicks = run.EntryTicks + 1 }
            : run with { Entry = -1, Ground = -1 };
        return run.Leaving switch
        {
            1 => this with { WallRun = null },
            > 1 => this with { WallRun = run with { Leaving = run.Leaving - 1 } },
            _ when vault == VaultNodeStep.Start => this with { WallRun = run with { Leaving = PawnTransitionState.Ticks } },
            _ when vault == VaultNodeStep.JumpOff => this with { WallRun = run with { Leaving = s_jumpEntryTicks } },
            _ when step == WallRunNodeStep.Running => this with { WallRun = run },
            _ => (this with { WallRun = run with { Leaving = s_wallRunTicks } }).ExitTo(frame, run.Node, NodeTransition.WallRunExit),
        };
    }

    // The run's first tick. A transition still blending into the ground node blends into the new one instead.
    private NodeLayout StartWallRun()
    {
        NodeLayout next = this with { WallRun = null };
        int entry = next.Free();
        int node = next.Free(entry);
        bool retarget = next.TransitionSlot >= 0 && next.TransitionSlots.To == next.GroundSlot;
        return next with
        {
            LaidOut = next.LaidOut | (1UL << entry) | (1UL << node),
            WallRun = new WallRunSlots(entry, next.GroundSlot, node),
            GroundSlot = -1,
            TransitionSlots = retarget ? (next.TransitionSlots.From, entry) : next.TransitionSlots,
        };
    }
}
