using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Movement;

namespace Ares.Raid.World.Movement;

/// <summary>The ram of the Bull Rush skill (<see cref="RamMovement"/>).</summary>
public sealed partial class CharacterSimulation
{
    // A tick of a ram: the ram after it, what its node does (a dodge roll's steps), and the velocity it moves the character with.
    private readonly record struct RamTick(RamState? Ram, RollNodeStep Node, Vector3D Velocity)
    {
        // Whether the ram moves the character on this tick instead of the ground movement.
        public bool Moves => Node is RollNodeStep.Rolling or RollNodeStep.Exit;
    }

    /// <summary>
    /// The ram's part of a tick of ground movement: a step of the ram that runs, the blend out of it, or the start of one.
    /// </summary>
    /// <param name="input">What the tick asks for.</param>
    /// <param name="ready">Whether the ground movement lets a ram start: a sprint on the ground that no other move ends on this tick.</param>
    /// <param name="body">The character's body before the tick's move.</param>
    /// <param name="ground">The velocity of the tick's ground movement.</param>
    /// <param name="seconds">Simulation step duration.</param>
    /// <param name="frame">The tick's input frame.</param>
    /// <returns>What the ram does on the tick.</returns>
    private RamTick StepRam(RamInput input, bool ready, BodyState? body, Vector3D ground, double seconds, uint frame)
    {
        RamTick none = new(null, RollNodeStep.None, ground);
        if (_data.Movement.Ram is not { } sequence)
        {
            return none;
        }

        switch (State.Ram)
        {
            case { ExitTicks: 0 } running:
                // The tick after the last step still moves with the ram's animation, and starts the blend out of it.
                (RamState stepped, Vector3D velocity) = RamMovement.Step(sequence, running, State.Body?.Position ?? State.Position, State.Velocity,
                    body is { AgainstWall: true }, input.Hits, seconds);
                return new RamTick(stepped with { ExitTicks = running.Finished ? 1 : 0 }, running.Finished ? RollNodeStep.Exit : RollNodeStep.Rolling, velocity);
            case { ExitTicks: < RamParameters.ExitTicks } leaving:
                RamState blending = leaving with { Ticks = leaving.Ticks + 1, ReactionTicks = leaving.Reaction is null ? 0 : leaving.ReactionTicks + 1 };
                Vector3D blended = Blend(RamMovement.Velocity(sequence, blending, seconds), ground, leaving.ExitTicks / (double)RamParameters.ExitTicks);
                return new RamTick(leaving.ExitTicks + 1 < RamParameters.ExitTicks ? blending with { ExitTicks = leaving.ExitTicks + 1 } : null, RollNodeStep.None, blended);
            case null when ready && input.Pressed && _skills.BullRush && !State.Exhausted && body is not { AgainstWall: true } && RamMovement.FastEnough(ground):
                // The tick of the press keeps its ground movement; the ram steps from the next one.
                return none with { Ram = RamMovement.Begin(sequence, ground, frame, State.Stamina.Stamina, State.GroundNode.SprintBoosted), Node = RollNodeStep.Start };
            default:
                return none;
        }
    }
}
