using Ares.Raid.World.Collision;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Movement;

namespace Ares.Raid.World.Movement;

/// <summary>The way off a vault a press asks for.</summary>
/// <param name="Direction">World direction of the jump; down for a drop.</param>
/// <param name="Spring">Whether the character leaves from the top of the obstacle, else off the wall.</param>
public readonly record struct VaultJumpRequest(Vector3D Direction, bool Spring)
{
    /// <summary>Whether the character leaves a wall run instead of a vault.</summary>
    public bool OffWallRun { get; init; }

    /// <summary>Whether the character lets go instead of jumping.</summary>
    public bool Drops => Direction.Z < 0;
}

/// <summary>A jump off a vault under way.</summary>
/// <param name="JumpOff">Its animation and times.</param>
/// <param name="Path">The animation's root path, which moves the character until it flies.</param>
/// <param name="Launch">The velocity it flies off with.</param>
/// <param name="Launched">Whether the character flies.</param>
public sealed record VaultJumpState(VaultJumpOff JumpOff, VaultState Path, Vector3D Launch, bool Launched = false)
{
    /// <summary>Which of the jumps it is.</summary>
    public VaultJumpOffClip Kind { get; init; }

    /// <summary>Whether the last step was the jump's first.</summary>
    public bool Started => Path.Ticks == 1;
}

/// <summary>Result of one step of a jump off a vault.</summary>
/// <param name="State">The jump after the step.</param>
/// <param name="Velocity">Velocity of the step.</param>
/// <param name="Position">World position of the feet on the root path, or null once the character flies.</param>
/// <param name="Finished">Whether ground movement takes over after this step.</param>
public readonly record struct VaultJumpStep(VaultJumpState State, Vector3D Velocity, Vector3D? Position, bool Finished);

/// <summary>
/// Leaving a vault for the air. In windows of the vault's animation a jump press takes the character off the wall, or with
/// the skill for it on from the top of the obstacle, and a crouch press lets it drop. The press waits until the animation
/// lets the character go; then another animation's root path moves it, until it flies off.
/// </summary>
public static class VaultJumpMovement
{
    // Tolerance of animation times, which are stored in single precision.
    private const double TimeTolerance = 1e-5;

    /// <summary>What a tick's presses ask for while the character vaults.</summary>
    /// <param name="vault">The vault after the tick's step.</param>
    /// <param name="movement">The tick's movement input.</param>
    /// <param name="yaw">Control heading in radians.</param>
    /// <param name="canSpring">Whether the character has the skill to jump on from the top.</param>
    /// <returns>The way off, or null when the presses ask for none.</returns>
    public static VaultJumpRequest? Press(VaultState vault, MovementInput movement, double yaw, bool canSpring)
    {
        bool crouch = movement.CrouchPressed;
        bool jump = movement.JumpPressed;
        if (!crouch && !jump)
        {
            return null;
        }

        bool wall = Opens(vault, VaultJumpKind.JumpOff, VaultJumpPhase.Press);
        bool spring = Opens(vault, VaultJumpKind.Spring, VaultJumpPhase.Press);
        bool back = Opens(vault, VaultJumpKind.SpringBackwards, VaultJumpPhase.Press);
        double length = Math.Sqrt((movement.Forward * (double)movement.Forward) + (movement.Right * (double)movement.Right));
        (double forward, double right) = length > 0 ? (movement.Forward / length, movement.Right / length) : (0, 0);
        bool ahead = forward > Math.Abs(right);
        bool springs = jump && spring && (ahead || (forward > 0 && !wall));
        bool springsBack = jump && back && forward < 0;
        if (springs || springsBack || (crouch && back))
        {
            // Without the skill a jump backwards from the top only lets go, and one ahead does nothing.
            if (crouch || (springsBack && !canSpring))
            {
                return new VaultJumpRequest(new Vector3D(0, 0, -1), Spring: true);
            }

            const double Limit = VaultJumpParameters.SpringSidewaysLimit;
            (forward, right) = Math.Abs(right) > Limit ? (Limit * Math.Sign(forward), Limit * Math.Sign(right)) : (forward, right);
            return canSpring ? new VaultJumpRequest(World(forward, right, yaw), Spring: true) : null;
        }

        if (!wall)
        {
            return null;
        }

        return crouch ? new VaultJumpRequest(new Vector3D(0, 0, -1), Spring: false)
            : ahead || length <= 0 ? null
            : new VaultJumpRequest(World(forward, right, yaw), Spring: false);
    }

    /// <summary>Whether the vault lets the character go on its next step.</summary>
    /// <param name="vault">The vault before the step.</param>
    /// <param name="yaw">Control heading in radians.</param>
    /// <returns>True when the jump it was asked for starts.</returns>
    public static bool Leaves(VaultState vault, double yaw)
    {
        if (vault.Asked is not { } asked)
        {
            return false;
        }

        VaultState next = vault with { Ticks = vault.Ticks + 1 };
        double forward = Local(asked.Direction, yaw).Forward;
        return Opens(next, VaultJumpKind.JumpOff, VaultJumpPhase.Leave)
            || (asked.Spring && (asked.Drops
                || Opens(next, forward > 0 ? VaultJumpKind.Spring : VaultJumpKind.SpringBackwards, VaultJumpPhase.Leave)));
    }

    /// <summary>Starts the jump a vault was asked for.</summary>
    /// <param name="vault">The vault, which was asked for one.</param>
    /// <param name="jumpOffs">The jumps by <see cref="VaultJumpOffClip"/>.</param>
    /// <param name="feet">World position of the feet.</param>
    /// <param name="velocity">Velocity before the jump.</param>
    /// <param name="yaw">Control heading in radians.</param>
    /// <param name="wallLeapMultiplier">What the character's skill makes of the speed of a jump off the wall.</param>
    /// <returns>The jump before its first step.</returns>
    public static VaultJumpState Begin(VaultState vault, IReadOnlyList<VaultJumpOff> jumpOffs, Vector3D feet, Vector3D velocity, double yaw,
        double wallLeapMultiplier)
    {
        ArgumentNullException.ThrowIfNull(jumpOffs);
        VaultJumpRequest asked = vault.Asked ?? throw new ArgumentException("The vault was not asked for a jump.", nameof(vault));
        (double forward, double right) = Local(asked.Direction, yaw);
        VaultJumpOffClip kind = Clip(asked, forward, right);
        VaultJumpOff jumpOff = jumpOffs[(int)kind];
        double heading = asked is { Spring: true, Drops: false }
            ? Math.Atan2(asked.Direction.Y, asked.Direction.X) + (forward < 0 ? Math.PI : 0)
            : vault.ObstacleHeading;
        // The game looks for the start of the animation before it turns it to the jump.
        VaultState path = VaultMovement.Enter(new VaultState(jumpOff.Clip, vault.Kind, vault.Anchor, heading, 1, 0, default), vault.ObstacleHeading, feet,
            velocity, VaultJumpParameters.MatchingLeadTicks, jumpOff.Clip.MaxEntrySeconds);
        return new VaultJumpState(jumpOff, path, Launch(asked, wallLeapMultiplier)) { Kind = kind };
    }

    /// <summary>Advances a jump by one simulation tick.</summary>
    /// <param name="vault">The vault it left, which still plays under the first ticks.</param>
    /// <param name="jump">The jump.</param>
    /// <param name="feet">World position of the feet before the step.</param>
    /// <param name="velocity">Velocity before the step.</param>
    /// <param name="seconds">Simulation step duration.</param>
    /// <returns>The step.</returns>
    public static VaultJumpStep Step(VaultState vault, VaultJumpState jump, Vector3D feet, Vector3D velocity, double seconds)
    {
        ArgumentNullException.ThrowIfNull(jump);
        VaultStep along = VaultMovement.Step(jump.Path, feet, seconds);
        int tick = along.State.Ticks;
        double time = VaultMovement.AnimationSeconds(along.State, tick) + TimeTolerance;
        bool finished = time >= jump.JumpOff.ExitSeconds;
        if (time < jump.JumpOff.LaunchSeconds)
        {
            return new VaultJumpStep(jump with { Path = along.State }, along.Velocity, along.Position, finished);
        }

        // The jump's velocity replaces the vault's over the blend; the launch is faster by what that takes from it.
        const double Blend = VaultJumpParameters.BlendSeconds;
        double elapsed = tick * PawnBlackboard.TickSeconds;
        double makeUp = Blend / Math.Clamp(elapsed, VaultJumpParameters.ShortestBlendSeconds, Blend);
        Double3 before = Double3.From(velocity);
        Double3 own = jump switch
        {
            { Launched: true } => new Double3(before.X * makeUp, before.Y * makeUp, before.Z - (AirMovementParameters.FallAcceleration * seconds)),
            { Launch.Z: < 0 } => new Double3(before.X * VaultJumpParameters.DropKeptShare, before.Y * VaultJumpParameters.DropKeptShare, jump.Launch.Z),
            _ => Double3.From(jump.Launch) * makeUp,
        };
        double share = Math.Min(1, elapsed / Blend);
        Double3 left = share >= 1 ? own : vault.Asked is { OffWallRun: true } ? before * WallRunParameters.HandOverShare : PathVelocity(vault, tick, seconds);
        Double3 blended = (own * share) + (left * (1 - share));
        return new VaultJumpStep(jump with { Path = along.State, Launched = true }, blended.ToVector3D(), null, finished);
    }

    private static VaultJumpOffClip Clip(VaultJumpRequest asked, double forward, double right) => asked switch
    {
        { Spring: true, Drops: true } => VaultJumpOffClip.SpringDown,
        { Spring: true } => forward <= 0 ? VaultJumpOffClip.SpringBackwards : VaultJumpOffClip.SpringForwards,
        { Direction.Z: < VaultJumpParameters.DropDirection } => VaultJumpOffClip.Down,
        _ when Math.Abs(right) <= Math.Abs(forward) => VaultJumpOffClip.Backwards,
        _ => right <= 0 ? VaultJumpOffClip.Left : VaultJumpOffClip.Right,
    };

    private static Vector3D Launch(VaultJumpRequest asked, double wallLeapMultiplier)
    {
        if (asked.Drops)
        {
            return new Vector3D(0, 0, -VaultJumpParameters.DropSpeed);
        }

        (double speed, double rise) = asked.Spring
            ? (VaultJumpParameters.SpringSpeed, VaultJumpParameters.SpringRise)
            : (VaultJumpParameters.WallSpeed * wallLeapMultiplier, VaultJumpParameters.WallRise);
        Double3 direction = Double3.From(asked.Direction).Normalized();
        return new Vector3D(direction.X * speed, direction.Y * speed, rise);
    }

    // Whether a window of the vault's animation is open at its current time.
    private static bool Opens(VaultState vault, VaultJumpKind kind, VaultJumpPhase phase)
    {
        double time = VaultMovement.AnimationSeconds(vault, vault.Ticks);
        return vault.Clip.Sequence.JumpWindows.Any(window => window.Kind == kind && window.Phase == phase && time >= window.Start && time <= window.End);
    }

    // The velocity of the vault's own animation on a tick after the character left it.
    private static Double3 PathVelocity(VaultState vault, int tick, double seconds) =>
        (Double3.From(VaultMovement.Position(vault, VaultMovement.AnimationSeconds(vault, vault.Ticks + tick)))
            - Double3.From(VaultMovement.Position(vault, VaultMovement.AnimationSeconds(vault, vault.Ticks + tick - 1)))) * (1 / seconds);

    // A direction in the control heading's frame as a world direction, and back.
    private static Vector3D World(double forward, double right, double yaw)
    {
        (double sin, double cos) = Math.SinCos(yaw);
        return new Vector3D((forward * cos) - (right * sin), (forward * sin) + (right * cos), 0);
    }

    private static (double Forward, double Right) Local(Vector3D direction, double yaw)
    {
        (double sin, double cos) = Math.SinCos(yaw);
        return ((direction.X * cos) + (direction.Y * sin), (direction.Y * cos) - (direction.X * sin));
    }
}
