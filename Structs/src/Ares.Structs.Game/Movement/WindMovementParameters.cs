namespace Ares.Structs.Game.Movement;

/// <summary>What a strong wind does to a character's movement, at its full intensity.</summary>
public static class WindMovementParameters
{
    /// <summary>Acceleration along the wind of a character off the ground, in world units per second squared.</summary>
    public const double AirAcceleration = 400;

    /// <summary>Factor on the maximum ground speed of a character moving straight against the wind.</summary>
    public const double AgainstSpeedFactor = 0.75;

    /// <summary>Factor on the maximum ground speed of a character moving straight along the wind.</summary>
    public const double AlongSpeedFactor = 1.25;

    /// <summary>The most the wind takes off the maximum ground speed, in world units per second.</summary>
    public const double MostSlowdown = 200;

    /// <summary>The most the wind adds to the maximum ground speed, in world units per second.</summary>
    public const double MostSpeedup = 100;

    /// <summary>Factor on the input of a slide straight against the wind.</summary>
    public const double AgainstSlideFactor = 0.9;

    /// <summary>Factor on the input of a slide straight along the wind.</summary>
    public const double AlongSlideFactor = 1.05;
}
