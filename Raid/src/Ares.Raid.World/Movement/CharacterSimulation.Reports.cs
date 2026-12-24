using Ares.Structs.Game.Movement;

namespace Ares.Raid.World.Movement;

/// <summary>What the client's reports of its place do to the character simulation.</summary>
public sealed partial class CharacterSimulation
{
    /// <summary>
    /// Continues the running ladder climb, heavy landing, knockback or ram from a body the client reported, for the rest of that
    /// move: its path has left the client's.
    /// </summary>
    /// <param name="body">The body at the reported position.</param>
    /// <param name="stands">Whether the client's character hardly moved on the tick.</param>
    /// <returns>The resulting character state.</returns>
    public CharacterState FollowReport(BodyState body, bool stands)
    {
        State = State with
        {
            Body = State.Ladder is not null ? body with { Airborne = false } : body,
            Position = body.Position,
            Velocity = body.Velocity,
            LadderDiverged = State.Ladder is not null || State.LadderDiverged,
            LandingFollowed = State.Landing is not null,
            Knockback = State.Knockback is { Running: true } running ? running with { Followed = true } : State.Knockback,
            Ram = State is { Ramming: true, Ram: { } ram } ? RamMovement.Follow(ram, stands) : State.Ram,
        };
        return State;
    }

    /// <summary>Replaces the body, keeping the rest of the state.</summary>
    /// <param name="body">The body to continue from.</param>
    /// <returns>The resulting character state.</returns>
    public CharacterState Reseat(BodyState body)
    {
        // A body in the air put down on the ground has landed, heavily when it fell far enough: this tick counts as the
        // landing's first, and its animation moves the character from the next one.
        HeavyLandingState? landing = State.Landing;
        int ticks = State.HeavyLandingTicks;
        if (landing is null && State is { Downed: null, Body: { Airborne: true } falling } && !body.Airborne && MeasuresLandings && LandsHeavily(falling))
        {
            bool pressed = State.RecoveryPressedAt is { } at && State.SimulationSeconds - at <= HeavyLandingParameters.RecoveryRollPressSeconds;
            landing = BeginLanding(falling, State.Yaw, pressed, blocked: false, State.Frame) with { Ticks = 1 };
            ticks = 1;
        }

        State = State with
        {
            Body = body,
            Position = body.Position,
            Velocity = body.Velocity,
            Landing = landing,
            HeavyLandingTicks = ticks,
            LandingRecoveryTag = ticks == 1 && landing is { } started ? started.Recovery : State.LandingRecoveryTag,
            // The re-seated body decides as well: in the air, landing or about to jump, frames wait.
            Unsettled = State.Unsettled || landing is not null || body.Airborne || body.Landing || body.JumpRequestedAt is not null,
        };
        return State;
    }
}
