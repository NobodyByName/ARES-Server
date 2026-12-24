namespace Ares.Structs.Game.Physics;

/// <summary>A class of force the game applies (its <c>EForceMagnitude</c>): a projectile's impact, a blast, a push.</summary>
public enum ForceMagnitude
{
    /// <summary>The lightest class.</summary>
    VerySmall = 0,

    /// <summary>A small force.</summary>
    Small = 1,

    /// <summary>A medium force.</summary>
    Medium = 2,

    /// <summary>A heavy force.</summary>
    Heavy = 3,

    /// <summary>The heaviest class.</summary>
    VeryHeavy = 4,

    /// <summary>A force given by its own value instead of a class.</summary>
    Custom = 5,

    /// <summary>No force.</summary>
    None = 6,
}

/// <summary>The force and the reach of each <see cref="ForceMagnitude"/> class, in the game's force specification.</summary>
public static class ForceMagnitudes
{
    /// <summary>The classes that stand for a fixed force, lightest first.</summary>
    public static IReadOnlyList<ForceMagnitude> Fixed { get; } =
        [ForceMagnitude.VerySmall, ForceMagnitude.Small, ForceMagnitude.Medium, ForceMagnitude.Heavy, ForceMagnitude.VeryHeavy];

    /// <summary>The force of a class, in kg·cm/s² (newtons times 100).</summary>
    /// <param name="magnitude">The class.</param>
    /// <returns>The force; 0 for <see cref="ForceMagnitude.None"/> and <see cref="ForceMagnitude.Custom"/>, which have no fixed value.</returns>
    public static double Force(ForceMagnitude magnitude) => magnitude switch
    {
        ForceMagnitude.VerySmall => 10000,
        ForceMagnitude.Small => 40000,
        ForceMagnitude.Medium => 160000,
        ForceMagnitude.Heavy => 320000,
        ForceMagnitude.VeryHeavy => 800000,
        _ => 0,
    };

    /// <summary>How far a push whose reach is given as a class goes, in centimetres.</summary>
    /// <param name="magnitude">The class.</param>
    /// <returns>The radius; 0 for <see cref="ForceMagnitude.None"/> and <see cref="ForceMagnitude.Custom"/>, which have no fixed value.</returns>
    public static double Radius(ForceMagnitude magnitude) => magnitude switch
    {
        ForceMagnitude.VerySmall => 100,
        ForceMagnitude.Small => 300,
        ForceMagnitude.Medium => 800,
        ForceMagnitude.Heavy => 1200,
        ForceMagnitude.VeryHeavy => 1600,
        _ => 0,
    };
}
