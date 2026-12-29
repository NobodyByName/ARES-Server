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
    double ImpactEffectRange)
{
    /// <summary>The <see cref="MaxFacingDegrees"/> of an ARC that fires whichever way it faces.</summary>
    public const double AnyFacingDegrees = 180;

    /// <summary>The <see cref="MaxPitchDegrees"/> of an ARC whose gun reaches straight up, and below zero the <see cref="MinPitchDegrees"/> of one that reaches straight down.</summary>
    public const double AnyPitchDegrees = 90;

    /// <summary>Nearest target it starts a pattern on, in centimetres.</summary>
    public double MinDistance { get; init; }

    /// <summary>
    /// Most a flying ARC's heading may be off the way to its target for its gun to fire, in degrees; while it is off more, it
    /// starts no pattern and a burst waits. Missiles that find their target by themselves and mortars leave whichever way it faces.
    /// </summary>
    public double MaxFacingDegrees { get; init; } = AnyFacingDegrees;

    /// <summary>
    /// How far down a flying ARC's gun reaches from the plane of its body, in degrees (negative is down). While its target
    /// is outside its reach it starts no pattern and a burst waits, as with <see cref="MaxFacingDegrees"/>.
    /// </summary>
    public double MinPitchDegrees { get; init; } = -AnyPitchDegrees;

    /// <summary>How far up a flying ARC's gun reaches from the plane of its body, in degrees (see <see cref="MinPitchDegrees"/>).</summary>
    public double MaxPitchDegrees { get; init; } = AnyPitchDegrees;

    /// <summary>Whether it stops where it can fire at its target and stays there as long as it can, instead of going nearer between its patterns.</summary>
    public bool HoldsPosition { get; init; }

    /// <summary>How its grenades bounce, for an ARC whose shells burst into some; null for any other.</summary>
    public ArcGrenadeProfile? Grenades { get; init; }

    /// <summary>How its missiles leave, for an ARC whose missiles find their target by themselves; without it such an ARC fires none.</summary>
    public ArcMissileLaunchProfile? Missiles { get; init; }
}

/// <summary>How the missiles of an ARC that find their target by themselves leave, which the game data does not hold.</summary>
/// <param name="Sockets">The sockets they leave from, one after the other: those whose name starts with this.</param>
/// <param name="Speed">How fast they leave, and the fastest they fly before they lock on, in centimetres per second.</param>
public sealed record ArcMissileLaunchProfile(string Sockets, double Speed);

/// <summary>How the grenades of an ARC bounce about the level.</summary>
/// <param name="Radius">Radius of a grenade, in centimetres.</param>
/// <param name="Bounciness">Share of its speed into a surface that comes back.</param>
/// <param name="Friction">Speed along a surface it loses there, as a share of the speed it hits it with.</param>
public sealed record ArcGrenadeProfile(double Radius, double Bounciness, double Friction);
