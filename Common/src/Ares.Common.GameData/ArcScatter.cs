using Ares.Structs.Core.Geometry;

namespace Ares.Common.GameData;

/// <summary>
/// How a mortar's shell bursts into grenades on its way (<see cref="ArcMortar.Scatter"/>), instead of exploding where it
/// hits. The grenades keep its speed: the first flies straight on, the others in a ring around it.
/// </summary>
/// <param name="MinSeconds">Earliest it bursts, in seconds after it was fired (<c>MinTimeBeforeTrigger</c>).</param>
/// <param name="MaxSeconds">Latest it bursts (<c>MaxTimeBeforeTrigger</c>).</param>
/// <param name="Distance">How near it must be to where it was fired at to burst in between, in centimetres (<c>DistFromImpactToTrigger</c>).</param>
/// <param name="Count">How many grenades it bursts into (<c>ScatterAmount</c>).</param>
/// <param name="MinSpeed">Slowest the grenades leave it, in centimetres per second (<c>MinimumInitialSpeedFromOwner</c>).</param>
/// <param name="MinDegrees">Least the grenades after the first turn away from its way, in degrees (<c>MinScatterAngleDegreesFraction</c> of the most).</param>
/// <param name="MaxDegrees">Most they do (<c>MaxScatterAngleDegrees</c>).</param>
/// <param name="StartOffset">How far from it a grenade starts, along the grenade's way, in centimetres (<c>Server_InitialSpawnOffset</c>).</param>
/// <param name="Grenade">The grenades.</param>
public sealed record ArcScatter(
    double MinSeconds,
    double MaxSeconds,
    double Distance,
    int Count,
    double MinSpeed,
    double MinDegrees,
    double MaxDegrees,
    double StartOffset,
    ArcGrenade Grenade);

/// <summary>
/// A grenade a shell bursts into. It bounces about; a while after it first touched something it hops, and then it explodes.
/// </summary>
/// <param name="ProjectileClass">Class path of the grenade.</param>
/// <param name="HopSeconds">From its first touch to its hop (<c>ImpactToSelfImpulseDelay</c>).</param>
/// <param name="ExplodeSeconds">From its first touch to its explosion (<c>ImpactToExplosionDelay</c>).</param>
/// <param name="RandomSeconds">Most both are put off at random (<c>RandomDelayMaxOffset</c>).</param>
/// <param name="Hop">The push of its hop (<c>SelfImpulse</c>).</param>
/// <param name="MinKeptSpeed">Least share of its speed it keeps at its first touch (<c>ArtificialFrictionVelocityMultiplierRange</c>).</param>
/// <param name="MaxKeptSpeed">Most it keeps.</param>
/// <param name="RepelForce">
/// Hardest push between two such grenades (<c>RepelMaxForce</c>); 0 when they do not push each other apart. ARES does not
/// apply it: how it acts is not known.
/// </param>
/// <param name="RepelDistance">How near two of them must be for that push, in centimetres (<c>RepelMaxDistance</c>).</param>
public sealed record ArcGrenade(
    string ProjectileClass,
    double HopSeconds,
    double ExplodeSeconds,
    double RandomSeconds,
    Vector3D Hop,
    double MinKeptSpeed,
    double MaxKeptSpeed,
    double RepelForce,
    double RepelDistance);

/// <summary>The defaults of the scripts of a shell that bursts and of its grenades, for what their cooked objects do not set.</summary>
public static class ArcScatterDefaults
{
    /// <summary><c>MinTimeBeforeTrigger</c>, in seconds.</summary>
    public const double MinSeconds = 1;

    /// <summary><c>MaxTimeBeforeTrigger</c>, in seconds.</summary>
    public const double MaxSeconds = 7;

    /// <summary><c>DistFromImpactToTrigger</c>, in centimetres.</summary>
    public const double Distance = 2000;

    /// <summary><c>ScatterAmount</c>.</summary>
    public const int Count = 15;

    /// <summary><c>MinimumInitialSpeedFromOwner</c>, in cm/s.</summary>
    public const double MinSpeed = 500;

    /// <summary><c>MaxScatterAngleDegrees</c>.</summary>
    public const double MaxDegrees = 45;

    /// <summary><c>MinScatterAngleDegreesFraction</c>.</summary>
    public const double MinDegreesShare = 0.3;

    /// <summary><c>ImpactToSelfImpulseDelay</c>, in seconds.</summary>
    public const double HopSeconds = 2.5;

    /// <summary><c>ImpactToExplosionDelay</c>, in seconds.</summary>
    public const double ExplodeSeconds = 3;

    /// <summary><c>RandomDelayMaxOffset</c>, in seconds.</summary>
    public const double RandomSeconds = 0.75;

    /// <summary>The upward part of <c>SelfImpulse</c>, its only one.</summary>
    public const double HopUp = 1000;

    /// <summary>The start of <c>ArtificialFrictionVelocityMultiplierRange</c>.</summary>
    public const double MinKeptSpeed = 0.2;

    /// <summary>The end of <c>ArtificialFrictionVelocityMultiplierRange</c>.</summary>
    public const double MaxKeptSpeed = 1;

    /// <summary><c>RepelMaxForce</c>.</summary>
    public const double RepelForce = 7000;

    /// <summary><c>RepelMaxDistance</c>, in centimetres.</summary>
    public const double RepelDistance = 1300;
}
