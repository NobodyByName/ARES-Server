using Ares.Raid.World.Movement;
using Ares.Structs.Game.Movement;

namespace Ares.Raid.World.Players;

/// <summary>
/// The interact node other players see a character play a root-motion interaction in (a pry, a kick, a door breach).
/// The character's own simulation does not run the node, so the movement other players get takes its node layout from
/// here while the node runs: from the tick the interaction lines up, the layout steps on from the simulation's layout of
/// that tick, each tick with the interaction's event as the server has it then, until the transition back to ground
/// movement is over. A roll, slide, vault, landing, knockback or death of the character, or another interaction, ends it early.
/// </summary>
/// <param name="Layout">The node layout other players see, or null while no interact node runs.</param>
/// <param name="Tick">The tick <paramref name="Layout"/> is at.</param>
/// <param name="Sequence">The shown interaction the latest node played, which does not play again.</param>
internal readonly record struct ObservedInteractNodes(NodeLayout? Layout, uint Tick, uint Sequence)
{
    /// <summary>The character's state at a tick with the interact node other players see.</summary>
    /// <param name="character">The simulated state at the tick.</param>
    /// <param name="tick">The tick (later than the last one applied).</param>
    /// <param name="shown">The interaction other players see on the tick, or null.</param>
    /// <param name="source">What the interaction plays in the interact node, or null when it does not enter it.</param>
    /// <param name="aligning">Whether the interaction has started lining up the character.</param>
    /// <returns>The next tracker and the state other players see.</returns>
    public (ObservedInteractNodes Next, CharacterState Character) Apply(CharacterState character, uint tick, PawnInteraction? shown, InteractNodeSource? source,
        bool aligning)
    {
        NodeLayout simulated = character.Nodes;
        bool busy = simulated.RollSlot >= 0 || simulated.SlideSlot >= 0 || simulated.VaultSlot >= 0 || simulated.HeavyLandingRunning || simulated.KnockbackRunning
            || simulated.Death is { Node: >= 0 };
        if (Layout is { } layout)
        {
            // An unending interaction (the seat of a capsule) goes on however long the client was silent: its node steps over the
            // last ticks of the gap only.
            bool unending = layout.Interact is { Node.Source.Unending: true };
            bool gap = tick > Tick && tick - Tick > InputHistory.MostSkippedFrames;
            if (busy || shown is not { } current || current.Sequence != Sequence || tick <= Tick || (gap && !unending))
            {
                return (this with { Layout = null }, character);
            }

            for (uint step = gap ? tick - InputHistory.MostSkippedFrames : Tick + 1; step <= tick; step++)
            {
                layout = layout.Next(step, null, 0).StepInteract(step, new InteractNodeStep(current.Event));
            }

            // A character that is still down goes back to its downed node, not to ground movement.
            bool over = layout.Interact is null || (layout.Interact is { Exit: >= 0 } && character.Downed is { Exited: false });
            return over ? (this with { Layout = null, Tick = tick }, character) : (this with { Layout = layout, Tick = tick }, character with { Nodes = layout });
        }

        if (busy || !aligning || source is null || shown is not { } started || started.Sequence == Sequence)
        {
            return (this, character);
        }

        InteractNodeStep start = new(started.Event, new InteractNode(source, tick, character.Position,
            character.Stance == CharacterStance.Crouch ? PawnInteractNodeState.CrouchingHalfHeight : PawnInteractNodeState.StandingHalfHeight));
        if (!start.Interacting)
        {
            return (this, character);
        }

        NodeLayout entered = simulated.StepInteract(tick, start);
        return (new ObservedInteractNodes(entered, tick, started.Sequence), character with { Nodes = entered });
    }
}
