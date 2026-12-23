namespace Ares.Raid.World.Movement;

/// <summary>
/// The layout as other players see it. The values of a wall run's node and of a jump off a vault's nodes are not known, so
/// while one of them holds the character its slot shows the ground node, in the air, and the transitions into and out of it are
/// left out.
/// </summary>
public readonly partial record struct NodeLayout
{
    /// <summary>The layout other players see: every node in it, the active one above all, has values to show.</summary>
    public NodeLayout Observed
    {
        get
        {
            // The way out of a heavy landing may still blend into the move that is not shown.
            NodeLayout next = WithoutWallMoves();
            return next.HeavyLanding is { Exit: >= 0 } landing ? next with { HeavyLanding = landing with { ExitTo = next.MovementActiveSlot } } : next;
        }
    }

    // The layout with the ground node in place of a wall run or a jump off a vault.
    private NodeLayout WithoutWallMoves()
    {
        int running = WallRun is { Leaving: 0 } run ? run.Node : VaultJump is { } jump && VaultRunning ? jump.Node : -1;
        if (running >= 0)
        {
            return EndVault().EndRoll() with
            {
                TransitionSlot = -1,
                TransitionTicks = 0,
                VaultEntrySlot = -1,
                VaultEntryTicks = 0,
                SlideSlot = -1,
                Slide = null,
                WallRun = null,
                GroundSlot = running,
            };
        }

        // A vault out of a run blends from the run's slot, which its transition shows as the ground node.
        NodeLayout next = this with { WallRun = null };
        return TransitionSlot < 0 ? next : Transition switch
        {
            NodeTransition.VaultJumpExit => next.EndVault() with { TransitionSlot = -1, TransitionTicks = 0, VaultEntrySlot = -1, VaultEntryTicks = 0 },
            NodeTransition.WallRunExit => next with { TransitionSlot = -1, TransitionTicks = 0 },
            _ => next,
        };
    }
}
