namespace Ares.Structs.Game.Movement;

/// <summary>The persistent action layer's scramble state on steep ground (<c>EScrambleState</c>).</summary>
public enum ScrambleState : byte
{
    /// <summary>Neither scrambling nor tumbling.</summary>
    None = 0,

    /// <summary>Scrambling up steep ground, kept up by the sprint.</summary>
    Sustained = 1,

    /// <summary>Scrambling, running out.</summary>
    Decaying = 2,

    /// <summary>Tumbling down steep ground.</summary>
    Tumbling = 3,
}

/// <summary>
/// Scrambling and tumbling on steep ground (<c>UpdateScramblingAndTumbling</c>, <c>ModVelocityVecWithScrambleAndTumble</c>).
/// Ground steeper than <see cref="TriggerDegrees"/> starts a scramble, or a tumble where the node forces one (the death
/// and downed nodes do); a tumble pushes the character down the slope with a force that builds up over time, and the
/// state ends on ground shallower than the trigger angle less <see cref="ScrambleEndMarginDegrees"/> (or
/// <see cref="TumbleEndMarginDegrees"/> while tumbling) and in the air. Timers count pendulum time units
/// (<see cref="PawnBlackboard.TimePerTick"/> per tick).
/// </summary>
public static class ScrambleParameters
{
    /// <summary>Ground slope, in degrees, above which the character scrambles or tumbles.</summary>
    public const double TriggerDegrees = 44.9;

    /// <summary>Margin below <see cref="TriggerDegrees"/> under which a scramble ends.</summary>
    public const double ScrambleEndMarginDegrees = 2;

    /// <summary>Margin below <see cref="TriggerDegrees"/> under which a tumble ends.</summary>
    public const double TumbleEndMarginDegrees = 5;

    /// <summary>Ground slope, in degrees, above which a scramble always becomes a tumble.</summary>
    public const double TumbleDegrees = 65;

    /// <summary>Seconds a tumble's timer starts with (<c>TumbleTicks</c>).</summary>
    public const double TumbleSeconds = 1;

    /// <summary>Slope, in degrees, at which the tumble force is <see cref="MinimumTumbleForce"/>.</summary>
    public const double TumbleForceLowDegrees = 44.9;

    /// <summary>Slope, in degrees, at which the tumble force is <see cref="MaximumTumbleForce"/>.</summary>
    public const double TumbleForceHighDegrees = 65;

    /// <summary>Tumble force (acceleration at full build-up) at <see cref="TumbleForceLowDegrees"/>.</summary>
    public const double MinimumTumbleForce = 6000;

    /// <summary>Tumble force at <see cref="TumbleForceHighDegrees"/>.</summary>
    public const double MaximumTumbleForce = 12000;

    /// <summary>Highest speed a tumble pushes the character to, and the speed its velocity is clamped to.</summary>
    public const double MaximumTumbleSpeed = 800;

    /// <summary>Build-up rate of the tumble force per second, scaled by the slope over <see cref="TumbleForceHighDegrees"/> (at least half).</summary>
    public const double ForceBuildUpRate = 2;

    /// <summary>Lowest share of <see cref="ForceBuildUpRate"/> the slope scales it by.</summary>
    public const double MinimumBuildUpShare = 0.5;

    /// <summary>Squared speed under which a running scramble becomes a tumble.</summary>
    public const double ScrambleStallSpeedSquared = 100;
}
