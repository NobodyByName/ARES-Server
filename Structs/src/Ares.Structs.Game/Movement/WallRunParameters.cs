namespace Ares.Structs.Game.Movement;

/// <summary>Script constants of running up a wall (<c>UPendulumWallClimbASNodeData</c>).</summary>
public static class WallRunParameters
{
    /// <summary>
    /// Bit of the character claims flags (<see cref="Pendulum.PendulumInput.CharacterClaimsFlagsField"/>) a client sets to
    /// request a wall run.
    /// </summary>
    public const int RequestBit = 8;

    /// <summary>Slowest horizontal speed a wall run starts from.</summary>
    public const double SlowestEntrySpeed = 400;

    /// <summary>Largest angle, in degrees, between the way the character heads and the way into the wall.</summary>
    public const double WidestApproachAngle = 45;

    /// <summary>Distance ahead of the capsule within which a run finds its wall.</summary>
    public const double EntryReach = 100;

    /// <summary>Distance ahead of the capsule within which a running character still has its wall.</summary>
    public const double HoldReach = 25;

    /// <summary>Share of the capsule's radius and half height the probe for the wall has; it covers the upper half.</summary>
    public const double ProbeShare = 0.5;

    /// <summary>Ticks in a row without a wall after which the run ends on the next one.</summary>
    public const int LostWallTicks = 2;

    /// <summary>Largest turn of the wall, in degrees, from one tick to the next.</summary>
    public const double WidestTurn = 8;

    /// <summary>Fastest climb a run holds.</summary>
    public const double FastestClimb = 500;

    /// <summary>Seconds over which the run stops holding its climb and gravity returns.</summary>
    public const double SupportSeconds = 1;

    /// <summary>Acceleration that holds the climb at the start of the run.</summary>
    public const double SupportAcceleration = 3000;

    /// <summary>Share of gravity that acts at the start of the run.</summary>
    public const double StartingGravityShare = 0.5;

    /// <summary>Share of the speed along the wall but not up it that the run loses per second.</summary>
    public const double SidewaysDamping = 2.5;

    /// <summary>Speed that keeps the character against the wall.</summary>
    public const double HoldSpeed = 100;

    /// <summary>Speed away from the wall a character falls off it with.</summary>
    public const double FallOffSpeed = 150;

    /// <summary>Height above walkable ground at which the run ends on it.</summary>
    public const double LandingHeight = 5;

    /// <summary>Largest angle, in degrees, between a jump off the wall and the way straight away from it.</summary>
    public const double WidestJumpAngle = 45;

    /// <summary>Stamina per second of a wall run.</summary>
    public const double StaminaPerSecond = 10;

    /// <summary>Share of its speed the run gives to the blend into the movement that takes over.</summary>
    public const double HandOverShare = 0.5;

    /// <summary>Seconds over which the ground movement's velocity replaces the run's.</summary>
    public const double ExitBlendSeconds = 0.1f;

    /// <summary>Seconds the transitions into the run and from it to ground movement last.</summary>
    public const double TransitionSeconds = 0.3f;

    /// <summary>Blend time from the run into a vault, which is shorter than from ground movement.</summary>
    public const double VaultBlendSeconds = 0.1f;

    /// <summary>Stamina change of one execution of the run's drain effect.</summary>
    public static double DrainMagnitude => -StaminaPerSecond * StaminaParameters.DrainPeriodSeconds;
}
