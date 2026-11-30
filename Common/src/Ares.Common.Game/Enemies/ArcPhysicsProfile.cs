using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Physics;

namespace Ares.Common.Game.Enemies;

/// <summary>A movement speed of a hovering ARC's controller.</summary>
/// <param name="MaxLean">Steepest lean into its travel, in degrees.</param>
/// <param name="RotationSpeed">Fastest it turns, in radians per second.</param>
/// <param name="AdditionalForce">Extra push toward its destination while it moves, in centimetres per second per second.</param>
public sealed record ArcHoverSpeedProfile(double MaxLean, double RotationSpeed, double AdditionalForce);

/// <summary>
/// An ARC's body and hover controller, which take over from its idle movement when it is hit: its rigid body takes the
/// hit, its controller rights it and holds it where it was hit, and once it has been calm for a while it flies its idle
/// movement again. Positions are in its own axes (X forward, Z up), in centimetres from its
/// actor's origin.
/// </summary>
/// <param name="Mass">Mass, in kilograms.</param>
/// <param name="CenterOfMass">Centre of mass.</param>
/// <param name="Inertia">Moments of inertia about its X, Y and Z axes through its centre of mass, in kg·cm².</param>
/// <param name="LinearDamping">Linear damping, per second.</param>
/// <param name="AngularDamping">Angular damping, per second.</param>
/// <param name="Thrusters">Where its thrusters push from.</param>
/// <param name="Speeds">Its controller's movement speeds, slowest first (very slow, slow, normal, fast, very fast).</param>
/// <param name="RecoverySpeed">The speed its controller uses after a hit (one of <paramref name="Speeds"/>).</param>
/// <param name="RecoveryPush">Whether its recovery speed's extra push drives it back to where it was hit.</param>
/// <param name="HitMultipliers">How much of each force class's force a hit gives it, by class.</param>
/// <param name="CalmSeconds">Seconds without a hit after which it may go back to its idle movement.</param>
/// <param name="SettledSpin">It goes back only while it turns slower than this, in degrees per second.</param>
/// <param name="SettledTilt">It goes back only while it tilts less than this from level, in degrees.</param>
/// <param name="TiltResponse">How fast its controller wants to close a lean error, per second.</param>
/// <param name="TiltRateResponse">How fast its tilt rate follows the tilt rate its controller wants, per second.</param>
/// <param name="YawRateResponse">How fast its yaw rate follows the yaw rate its controller wants, per second.</param>
/// <param name="MinLiftShare">Smallest share of its thrust its controller counts as lifting when it is tilted (0 to 1).</param>
/// <param name="ThrusterResponse">How fast each thruster's force follows the force its controller asks of it, per second.</param>
/// <param name="MinLookAhead">Horizontal distance to its controller's aim at which it leans as far as its speed allows, in centimetres.</param>
/// <param name="HitAlertness">Its alertness while it reacts to hits (0 idle, 1 alerted, 2 in combat).</param>
public sealed record ArcPhysicsProfile(
    double Mass,
    Vector3D CenterOfMass,
    Vector3D Inertia,
    double LinearDamping,
    double AngularDamping,
    IReadOnlyList<Vector3D> Thrusters,
    IReadOnlyList<ArcHoverSpeedProfile> Speeds,
    ArcHoverSpeedProfile RecoverySpeed,
    bool RecoveryPush,
    IReadOnlyDictionary<ForceMagnitude, double> HitMultipliers,
    double CalmSeconds,
    double SettledSpin,
    double SettledTilt,
    double TiltResponse,
    double TiltRateResponse,
    double YawRateResponse,
    double MinLiftShare,
    double ThrusterResponse,
    double MinLookAhead,
    int HitAlertness)
{
    /// <summary>
    /// The impulse a hit of a force class gives it at the impact point: the class's force times its multiplier, applied at
    /// once as an impulse (the game's instant force).
    /// </summary>
    /// <param name="magnitude">The hit's force class.</param>
    /// <returns>The impulse, in kg·cm/s; 0 for a class without a fixed force.</returns>
    public double HitImpulse(ForceMagnitude magnitude) => ForceMagnitudes.Force(magnitude) * HitMultipliers.GetValueOrDefault(magnitude);
}

/// <summary>The force class of the bullets each firearm fires, by the firearm's technical name.</summary>
/// <param name="Default">The class of a firearm not listed.</param>
/// <param name="Firearms">The class of each listed firearm.</param>
public sealed record BulletImpacts(ForceMagnitude Default, IReadOnlyDictionary<string, ForceMagnitude> Firearms)
{
    /// <summary>The force class of a firearm's bullets.</summary>
    /// <param name="firearm">The firearm's technical name, or null when unknown.</param>
    /// <returns>Its class, or <see cref="Default"/>.</returns>
    public ForceMagnitude Of(string? firearm) => firearm is not null && Firearms.TryGetValue(firearm, out ForceMagnitude magnitude) ? magnitude : Default;
}
