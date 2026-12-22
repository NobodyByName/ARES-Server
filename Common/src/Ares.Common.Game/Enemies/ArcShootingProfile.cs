namespace Ares.Common.Game.Enemies;

/// <summary>
/// When and how an ARC fires its weapon at its target, for what the game data does not hold (the weapon's own timing,
/// pattern and projectile come from the game data). In combat with a target it sees, it starts a pattern a random delay
/// after entering combat, and the next one a fixed delay after the previous one stopped.
/// </summary>
/// <param name="FirstDelayMinSeconds">Shortest delay from entering combat to its first pattern, in seconds.</param>
/// <param name="FirstDelayMaxSeconds">Longest delay from entering combat to its first pattern, in seconds.</param>
/// <param name="ReengageSeconds">Delay from a pattern's stop to the next pattern's start, in seconds.</param>
/// <param name="SightRequired">Whether it starts a pattern only while it sees its target.</param>
/// <param name="MaxDistance">Farthest target it starts a pattern on, in centimetres.</param>
/// <param name="MaxTiltDegrees">Most it may tilt from level (a hit knocking it about) to start a pattern, in degrees.</param>
/// <param name="WindUpExtraSeconds">Seconds added to the weapon's wind-up before it is ready (counted from the start).</param>
/// <param name="WindDownExtraSeconds">Seconds added to the weapon's wind-down before it stops.</param>
/// <param name="InterruptOnSightLossInWindUp">Whether losing sight of the target while winding up cuts the pattern short.</param>
/// <param name="InterruptOnSightLossInBurst">Whether losing sight of the target while firing cuts the pattern short.</param>
/// <param name="SightLossGraceSeconds">How long the target may stay out of sight before that counts as losing sight, in seconds.</param>
/// <param name="AimHeight">Height above the target's feet it aims at, in centimetres.</param>
/// <param name="SpreadDegrees">Half angle of the cone around the aim each bullet flies in, in degrees.</param>
/// <param name="TrackInBurst">
/// Whether each shot of a burst aims anew: at the target (with lead) while it sees it, else straight ahead where it looks;
/// otherwise every shot goes to the point locked when it got ready.
/// </param>
/// <param name="AimStampPerSecond">How fast the turret aim's time stamp rises, per second of raid world time.</param>
/// <param name="TargetRadius">Radius of the capsule a bullet must pass through to count as reaching the target, in centimetres.</param>
/// <param name="TargetHalfHeight">Half height of that capsule, centred on the aim height, in centimetres.</param>
/// <param name="BulletEffectRange">Clients whose character is within this distance of the muzzle see the bullets, in centimetres.</param>
/// <param name="ImpactEffectRange">Clients whose character is within this distance of an impact see it, in centimetres.</param>
public sealed record ArcShootingProfile(
    double FirstDelayMinSeconds,
    double FirstDelayMaxSeconds,
    double ReengageSeconds,
    bool SightRequired,
    double MaxDistance,
    double MaxTiltDegrees,
    double WindUpExtraSeconds,
    double WindDownExtraSeconds,
    bool InterruptOnSightLossInWindUp,
    bool InterruptOnSightLossInBurst,
    double SightLossGraceSeconds,
    double AimHeight,
    double SpreadDegrees,
    bool TrackInBurst,
    double AimStampPerSecond,
    double TargetRadius,
    double TargetHalfHeight,
    double BulletEffectRange,
    double ImpactEffectRange);
