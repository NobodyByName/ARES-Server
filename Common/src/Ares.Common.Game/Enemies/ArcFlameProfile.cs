namespace Ares.Common.Game.Enemies;

/// <summary>
/// When and how an ARC uses its flamethrower, for what the game data does not hold (its patterns, the length, reach and
/// growth of its flames and the burn come from the game data).
/// </summary>
/// <param name="FirstDelayMinSeconds">Shortest time after entering combat before its first pattern.</param>
/// <param name="FirstDelayMaxSeconds">Longest time after entering combat before its first pattern.</param>
/// <param name="ReengageMinSeconds">Shortest time from the stop of a pattern to the start of the next.</param>
/// <param name="ReengageMaxSeconds">Longest time from the stop of a pattern to the start of the next.</param>
/// <param name="SightRequired">Whether it starts only while it sees its target.</param>
/// <param name="MaxDistance">Farthest target it starts on, in centimetres.</param>
/// <param name="MaxTiltDegrees">Most tilt after a hit that it still starts with, in degrees.</param>
/// <param name="WindUpExtraSeconds">Time added to the weapon's wind-up.</param>
/// <param name="WindDownExtraSeconds">Time added to the weapon's wind-down.</param>
/// <param name="HitDelaySeconds">Time from a flame's start until it can touch anyone.</param>
/// <param name="AimHeight">Height above its target's feet that it aims at, in centimetres.</param>
/// <param name="AimTurnRate">How fast the flame's direction follows its target, in degrees per second.</param>
/// <param name="AimStampPerSecond">Steps per second of the turret aim's time stamp.</param>
/// <param name="TargetRadius">Radius of the capsule a flame must touch to burn a player, in centimetres.</param>
/// <param name="TargetHalfHeight">Half height of that capsule, in centimetres.</param>
/// <param name="ShieldBypass">Damage of each execution of its burn that goes past the player's shield, besides the effect's own; 0 for none.</param>
public sealed record ArcFlameProfile(
    double FirstDelayMinSeconds,
    double FirstDelayMaxSeconds,
    double ReengageMinSeconds,
    double ReengageMaxSeconds,
    bool SightRequired,
    double MaxDistance,
    double MaxTiltDegrees,
    double WindUpExtraSeconds,
    double WindDownExtraSeconds,
    double HitDelaySeconds,
    double AimHeight,
    double AimTurnRate,
    double AimStampPerSecond,
    double TargetRadius,
    double TargetHalfHeight,
    double ShieldBypass)
{
    /// <summary>How long its target must be out of sight to cut a pattern short, in seconds; null when that never does.</summary>
    public double? SightLossSeconds { get; init; }

    /// <summary>How its fire spreads over the ground when it dies; null for an ARC that leaves none.</summary>
    public ArcGroundFireProfile? GroundFire { get; init; }
}

/// <summary>
/// How the balls a dead ARC throws its fire with fly (their number, speeds and flames come from the game,
/// <see cref="Ares.Structs.Game.Enemies.ArcFirePatches"/>).
/// </summary>
/// <param name="BallRadius">Radius of a ball, in centimetres.</param>
/// <param name="MinPitchDegrees">Flattest a ball is thrown, in degrees above the horizon.</param>
/// <param name="MaxPitchDegrees">Steepest a ball is thrown, in degrees above the horizon.</param>
/// <param name="Bounciness">Share of its speed into a surface a ball keeps away from it, from 0 to 1.</param>
public sealed record ArcGroundFireProfile(double BallRadius, double MinPitchDegrees, double MaxPitchDegrees, double Bounciness);
