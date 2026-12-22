namespace Ares.Common.Game.Enemies;

/// <summary>What every ARC's movement has in common, however it moves (<see cref="ArcMovementProfile"/>).</summary>
public interface IArcMovement
{
    /// <summary>Its mass, in kilograms.</summary>
    double Mass { get; }

    /// <summary>Fastest idle speed, in centimetres per second.</summary>
    double IdleSpeed { get; }

    /// <summary>How it meets other ARCs.</summary>
    ArcContactProfile Contact { get; }
}
