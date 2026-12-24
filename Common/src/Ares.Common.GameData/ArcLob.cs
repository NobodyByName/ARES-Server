namespace Ares.Common.GameData;

/// <summary>
/// How a mortar aims that lobs several grenades after each other (<see cref="ArcMortar.Lob"/>). Of its angles it takes the one
/// at which a grenade comes down nearest to its target, and fires even when something is in the way at each of them. The first
/// grenade goes to its target, each later one to the next target far enough away. Angles are in degrees and distances in
/// centimetres.
/// </summary>
/// <param name="IndoorAngles">The angles it tries for a target with something above it, instead of <see cref="ArcMortar.Angles"/>.</param>
/// <param name="FlightBias">How much farther from its target a grenade counts as coming down for each second it flies (<c>LowArcBias</c>).</param>
/// <param name="LeadSpeed">It aims as far ahead of a moving target as that gets in the time a grenade this fast would take, in cm/s.</param>
/// <param name="DispersionPerShot">
/// How far from its target a grenade may come down for each one fired before it in the same pattern (<c>AdditiveDispersionPerShot2D</c>).
/// </param>
/// <param name="MinDistance">Nearest to its ARC a later grenade is aimed (<c>MinimumDistance</c>).</param>
public sealed record ArcLob(IReadOnlyList<double> IndoorAngles, double FlightBias, double LeadSpeed, double DispersionPerShot, double MinDistance);

/// <summary>The defaults of the lobbed projectile ability script, which an ability takes where its cooked objects set none, and its constants.</summary>
public static class ArcLobDefaults
{
    /// <summary><c>MinimumBaseAngle</c>, in degrees.</summary>
    public const double MinDegrees = 60;

    /// <summary><c>MinimumBaseAngleIndoors</c>, in degrees.</summary>
    public const double MinDegreesIndoors = 30;

    /// <summary><c>MaxAngle</c>, in degrees.</summary>
    public const double MaxDegrees = 80;

    /// <summary><c>AmountOfFiringArcTests</c>: how many angles it tries, evenly from the least to the steepest.</summary>
    public const int AngleCount = 3;

    /// <summary>Into how many straight pieces a grenade's way is cut to see where it comes down. The script's own number is not known.</summary>
    public const int Traces = 10;

    /// <summary>The speed of <see cref="ArcLob.LeadSpeed"/>, in cm/s.</summary>
    public const double LeadSpeed = 15000;

    /// <summary>Share of a target's movement it aims ahead by.</summary>
    public const double PredictionWeight = 0.7;

    /// <summary>The angles from a least one to the steepest.</summary>
    /// <param name="least">The least one, in degrees.</param>
    /// <param name="steepest">The steepest one, in degrees.</param>
    /// <param name="count">How many, at least 2.</param>
    /// <returns>The angles, the least first.</returns>
    public static IReadOnlyList<double> Angles(double least, double steepest, int count) =>
        [.. Enumerable.Range(0, count).Select(index => least + ((steepest - least) * index / (count - 1)))];
}
