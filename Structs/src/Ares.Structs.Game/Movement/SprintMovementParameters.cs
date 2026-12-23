namespace Ares.Structs.Game.Movement;

/// <summary>Sprint speed and burst parameters.</summary>
public readonly record struct SprintMovementParameters(double BaseSpeed, double DurationBonus = 0, bool BurstAllowed = true)
{
    /// <summary>Sprinting with an equipped weapon.</summary>
    public static SprintMovementParameters Armed { get; } = new(550);

    /// <summary>Sprinting with empty hands.</summary>
    public static SprintMovementParameters Unarmed { get; } = new(650);

    /// <summary>Upper burst speed relative to the sustained sprint speed.</summary>
    public const double BurstSpeedMultiplier = 2;

    /// <summary>
    /// Horizontal speed, scaled by the speed attributes of a run, above which ground movement that starts with the sprint
    /// button held goes on with a sprint whose burst is over.
    /// </summary>
    public const double ResumeSpeed = 300;
}
