namespace Ares.Structs.Game.Movement;

/// <summary>Script constants of leaving a vault for the air (<c>UPendulumVaultASNodeData</c> and <c>UPendulumVaultJumpOffASNodeData</c>).</summary>
public static class VaultJumpParameters
{
    /// <summary>Horizontal speed of a jump off the wall.</summary>
    public const double WallSpeed = 300;

    /// <summary>Upward speed of a jump off the wall.</summary>
    public const double WallRise = 300;

    /// <summary>Horizontal speed of a jump from the top of the obstacle.</summary>
    public const double SpringSpeed = 650;

    /// <summary>Upward speed of a jump from the top of the obstacle.</summary>
    public const double SpringRise = 400;

    /// <summary>Downward speed a drop starts with.</summary>
    public const double DropSpeed = 100;

    /// <summary>Share of the character's horizontal speed a drop keeps.</summary>
    public const double DropKeptShare = 0.33;

    /// <summary>Largest sideways part of the direction of a jump from the top; a wider one is taken as diagonal.</summary>
    public const double SpringSidewaysLimit = 0.7;

    /// <summary>Downward part of a direction from which a jump off the wall counts as a drop.</summary>
    public const double DropDirection = -0.5;

    /// <summary>Blend time from the vault into the jump, which the launch speed makes up for.</summary>
    public const double BlendSeconds = 0.3f;

    /// <summary>Shortest time since the start of the jump the launch speed makes up for.</summary>
    public const double ShortestBlendSeconds = 0.1f;

    /// <summary>Ticks ahead the start position is predicted for distance matching.</summary>
    public const int MatchingLeadTicks = 10;

    /// <summary>Seconds after a drop during which no vault starts and crouch presses do nothing.</summary>
    public const double DropBlockSeconds = 0.3f;
}
