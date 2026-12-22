namespace Ares.Common.Game.Raids;

/// <summary>
/// What a raid shows of the distant ARC activity (<c>distant-landings.json</c>). The game files hold the landings, their
/// times and the places around which they hit; these are the choices they do not hold.
/// </summary>
/// <param name="Landings">Whether the big landings of the raid's last minutes come.</param>
/// <param name="StartEarlySeconds">
/// Seconds before a landing's time at which its trail starts to fall. As long as the trail takes to fall, it hits at its time.
/// </param>
/// <param name="SkyLights">Whether lights cross the sky, as the raid starts and once more later.</param>
/// <param name="SecondFlightEarliest">Earliest second of the raid at which the lights cross the sky again.</param>
/// <param name="SecondFlightLatest">Latest second of the raid at which they do.</param>
/// <param name="SmokeColumn">Whether a smoke column stands on the horizon.</param>
/// <param name="GreatestSmokeTilt">Most degrees the smoke column leans, one way or the other.</param>
public sealed record DistantLandingRules(bool Landings, double StartEarlySeconds, bool SkyLights, double SecondFlightEarliest, double SecondFlightLatest,
    bool SmokeColumn, double GreatestSmokeTilt)
{
    /// <summary>
    /// Seconds between the last elevator shutting down (or, when it was called in time, leaving) and the death of everyone
    /// still in the raid. The end of the raid's grace period kills them in any case.
    /// </summary>
    public double DeathDelaySeconds { get; init; }
}
