namespace Ares.Common.GameData;

/// <summary>
/// The pellets a shotgun fires with one activation, one shortly after the other (a Blueprint deriving from
/// <c>UShotgunTraceProjectileAbility</c>). They spread evenly over an ellipse around the way the gun points, but so many of
/// them go into the players in front of it, and no more. Distances are in centimetres, times in seconds and angles in degrees.
/// </summary>
/// <param name="Count">How many pellets (<c>NumProjectilesTotal</c>).</param>
/// <param name="DelaySeconds">Time from the activation to the pellets (<c>ActivationDelay</c>).</param>
/// <param name="ShotSeconds">Time before each pellet (<c>ShotDelay</c>).</param>
/// <param name="MaxDegrees">Farthest a pellet strays from the gun's direction, before the factors (<c>MaxAngleSpreadDegrees</c>).</param>
/// <param name="HorizontalFactor">How many times as far it strays to the sides (<c>HorizontalSpreadMultiplier</c>).</param>
/// <param name="VerticalFactor">How many times as far it strays up and down (<c>VerticalSpreadMultiplier</c>).</param>
/// <param name="FirstRise">How far above the gun's direction the middle of the spread is for the first pellet (<c>VerticalAngularOffsetInterpolation</c>).</param>
/// <param name="LastRise">The same for the last pellet; it moves evenly in between.</param>
/// <param name="MissDegrees">How far outside the ellipse a pellet may be turned to miss a player who took enough (<c>MaxMissDegreesOutsideEllipse</c>).</param>
/// <param name="MinHits">Fewest pellets that go into a player in front of it (<c>MinDesiredHitsPerTarget</c>).</param>
/// <param name="MaxHits">Pellets that go into a player right in front of it (<c>MaxDesiredHitsPerTarget</c>).</param>
/// <param name="HitDistance">For each such distance to the player it is one fewer (<c>RemoveDesiredHitEveryDistance</c>).</param>
/// <param name="TargetHits">How many more go at least into the player it fires at (<c>NumExtraMinHitsOnMainTarget</c>).</param>
public sealed record ArcPellets(
    int Count,
    double DelaySeconds,
    double ShotSeconds,
    double MaxDegrees,
    double HorizontalFactor,
    double VerticalFactor,
    double FirstRise,
    double LastRise,
    double MissDegrees,
    int MinHits,
    int MaxHits,
    double HitDistance,
    int TargetHits)
{
    /// <summary>Whether every value is in its range.</summary>
    internal bool Valid => Count > 0 && ShotSeconds > 0 && MaxDegrees > 0 && HorizontalFactor > 0 && VerticalFactor > 0 && HitDistance > 0 && DelaySeconds >= 0 && MissDegrees >= 0
        && MinHits >= 0 && MaxHits >= MinHits && TargetHits >= 0 && MaxDegrees * Math.Max(HorizontalFactor, VerticalFactor) < 90
        && double.IsFinite(DelaySeconds + ShotSeconds + HitDistance + MissDegrees + FirstRise + LastRise);
}

/// <summary>The class defaults of the shotgun ability script, which a shotgun takes where its cooked objects set none.</summary>
public static class ArcPelletDefaults
{
    /// <summary><c>NumProjectilesTotal</c>.</summary>
    public const int Count = 6;

    /// <summary><c>ActivationDelay</c>, in seconds.</summary>
    public const double DelaySeconds = 0.4;

    /// <summary><c>ShotDelay</c>, in seconds.</summary>
    public const double ShotSeconds = 0.05;

    /// <summary><c>MaxAngleSpreadDegrees</c>.</summary>
    public const double MaxDegrees = 10;

    /// <summary><c>HorizontalSpreadMultiplier</c> and <c>VerticalSpreadMultiplier</c>.</summary>
    public const double Factor = 1;

    /// <summary><c>MaxMissDegreesOutsideEllipse</c>.</summary>
    public const double MissDegrees = 10;

    /// <summary><c>MinDesiredHitsPerTarget</c>.</summary>
    public const int MinHits = 1;

    /// <summary><c>MaxDesiredHitsPerTarget</c>.</summary>
    public const int MaxHits = 4;

    /// <summary><c>RemoveDesiredHitEveryDistance</c>, in centimetres.</summary>
    public const double HitDistance = 1000;

    /// <summary><c>NumExtraMinHitsOnMainTarget</c>.</summary>
    public const int TargetHits = 1;
}
