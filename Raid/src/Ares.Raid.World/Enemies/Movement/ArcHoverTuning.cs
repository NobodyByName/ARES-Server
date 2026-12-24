using Ares.Common.Game.Enemies;
using Ares.Structs.Core.Geometry;

namespace Ares.Raid.World.Enemies.Movement;

/// <summary>Gains and limits of a PID controller (the game's <c>FPid</c>), updated once per step with a unit time step.</summary>
/// <param name="Proportional">Gain on the error.</param>
/// <param name="Integral">Gain on the accumulated error.</param>
/// <param name="Derivative">Gain on the change of the error since the last update.</param>
/// <param name="MinOutput">Lowest output; also the lowest the accumulated error goes.</param>
/// <param name="MaxOutput">Highest output; also the highest the accumulated error goes.</param>
/// <param name="InitialIntegral">Accumulated error it starts with.</param>
/// <param name="IntegralGainScalar">Share of each error added to the accumulated error.</param>
public sealed record ArcPidGains(
    double Proportional,
    double Integral,
    double Derivative,
    double MinOutput = -2000,
    double MaxOutput = 2000,
    double InitialIntegral = 0,
    double IntegralGainScalar = 1);

/// <summary>A movement speed of a hovering ARC (the game's <c>FHoverMovementSpeed</c>).</summary>
/// <param name="MaxLean">Steepest lean into its travel, in degrees.</param>
/// <param name="RotationSpeed">Fastest it turns, in radians per second.</param>
/// <param name="AdditionalForce">Extra push toward its target while it moves, in cm/s² of acceleration.</param>
public sealed record ArcHoverSpeed(double MaxLean, double RotationSpeed, double AdditionalForce);

/// <summary>A thruster: where it pushes from, in the body's own axes relative to its centre of mass (centimetres).</summary>
/// <param name="Offset">Its position in the body's axes, in centimetres.</param>
/// <param name="Bone">The bone of its part, or null when it has no name.</param>
public sealed record ArcThruster(Vector3D Offset, string? Bone = null);

/// <summary>
/// Everything that shapes how a hovering ARC's body and hover controller behave (see <see cref="ArcHoverController"/>).
/// Distances are in centimetres, masses in kilograms, angles in degrees unless named otherwise.
/// </summary>
public sealed record ArcHoverTuning
{
    /// <summary>Length of one controller and physics step, in seconds; the PID gains act per step.</summary>
    public double StepSeconds { get; init; } = 1.0 / 30;

    /// <summary>Body mass, in kilograms.</summary>
    public double Mass { get; private init; } = 40;

    /// <summary>Moments of inertia about the body's X, Y and Z axes, in kg·cm².</summary>
    public Vector3D Inertia { get; private init; } = new(24000, 24000, 42000);

    /// <summary>Linear damping of the body, per second.</summary>
    public double LinearDamping { get; private init; } = 0.01;

    /// <summary>Angular damping of the body, per second.</summary>
    public double AngularDamping { get; private init; }

    /// <summary>Gravity along world Z, in cm/s².</summary>
    public const double GravityZ = -980;

    /// <summary>The thrusters, in the body's axes.</summary>
    public IReadOnlyList<ArcThruster> Thrusters { get; private init; } =
    [
        new(new Vector3D(35, 35, 0)),
        new(new Vector3D(35, -35, 0)),
        new(new Vector3D(-35, -35, 0)),
        new(new Vector3D(-35, 35, 0)),
    ];

    /// <summary>Share of its real mass the controller plans its thrust for.</summary>
    public const double BodyMassUnderestimationFactor = 0.788;

    /// <summary>
    /// How far ahead its own velocity carries it, in seconds: the controller aims past its target by the target's offset
    /// less this much of its velocity, which brakes it as it closes in.
    /// </summary>
    public const double OvershootVelocityTime = 0.8;

    /// <summary>Share of the extra push that acts vertically.</summary>
    public const double AdditionalSpeedFactorZ = 0.3;

    /// <summary>Horizontal distance to its aim at which it leans as far as its speed allows (and its extra push is full).</summary>
    public double MinLookAhead { get; private init; } = 100;

    /// <summary>Random spread of each thruster's vertical force per step (0.2 = ±10 %).</summary>
    public const double StabilityNoise = 0.2;

    /// <summary>Fastest angular speed per axis, in degrees per second, enforced before each step once exceeded.</summary>
    public const double MaxAngularSpeed = 720;

    /// <summary>Fastest speed per axis, in cm/s, enforced before each step once exceeded.</summary>
    public const double MaxLinearSpeed = 30000;

    /// <summary>Height controller: its output is the vertical acceleration it plans for, in cm/s².</summary>
    public ArcPidGains HeightPid { get; } = new(100, 1, 1000, MinOutput: 490, InitialIntegral: 980);

    /// <summary>Yaw controller: its output is the yaw rate it turns at, in degrees per second.</summary>
    public ArcPidGains RotationPid { get; } = new(20, 0.1, 1, MinOutput: -50, MaxOutput: 50);

    /// <summary>Lean controller: its output is the lean it aims for, in radians.</summary>
    public ArcPidGains LeanPid { get; } = new(0.75, 0.04, 4, MinOutput: -0.9, MaxOutput: 0.9);

    /// <summary>Movement speeds from slowest to fastest; the controller is given one each step.</summary>
    public IReadOnlyList<ArcHoverSpeed> Speeds { get; private init; } =
    [
        new(20, 2, 0),
        new(27.5, 2.5, 0),
        new(35, 3, 400),
        new(40, 3.5, 1300),
        new(45, 4, 2000),
    ];

    /// <summary>How fast it wants to close a lean error, per second (its tilt rate is this times the error, up to its rotation speed).</summary>
    public double TiltResponse { get; private init; } = 6;

    /// <summary>How fast its tilt rate follows the tilt rate it wants, per second.</summary>
    public double TiltRateResponse { get; private init; } = 15;

    /// <summary>How fast its yaw rate follows the yaw controller's output, per second.</summary>
    public double YawRateResponse { get; private init; } = 10;

    /// <summary>
    /// Smallest share of its thrust it counts as lifting when it plans for its vertical acceleration (thrust is divided by
    /// how upright it is, down to this).
    /// </summary>
    public double MinLiftShare { get; private init; } = 0.5;

    /// <summary>
    /// How fast each thruster's force follows the force the controller asks of it, per second: the gap between them shrinks
    /// e-fold in one over this many seconds; infinite for at once.
    /// </summary>
    public double ThrusterResponse { get; private init; } = double.PositiveInfinity;

    /// <summary>
    /// Share of the average thrust of its working thrusters a thruster may pull down with to make a torque (0 = push only).
    /// </summary>
    public double DownforceFactorAllow { get; private init; }

    /// <summary>Strongest force one thruster pushes with, in kg·cm/s² (infinite for no limit).</summary>
    public double MaxThrusterForce { get; private init; } = double.PositiveInfinity;

    /// <summary>
    /// How far broken thrusters unsettle it: the attitude it wants is drawn toward its noisy impairment direction by the
    /// broken share of its thrusters times this.
    /// </summary>
    public double DestroyedThrusterUnstableFactor { get; private init; }

    /// <summary>
    /// With broken thrusters, the least share of its planned thrust it keeps while its working thrusters cannot give the whole
    /// torque that rights it: it gives up thrust for the torque down to this share, and torque beyond it.
    /// </summary>
    public double KeptThrustShare { get; private init; }

    /// <summary>Whether with broken thrusters it turns its nose mostly away from its working thrusters.</summary>
    public bool OmniDirectional { get; private init; }

    /// <summary>
    /// What its movement speed is multiplied by with broken thrusters: the first entry with one broken, the next with two
    /// and so on, the last for any more; none leaves its speeds as they are.
    /// </summary>
    public IReadOnlyList<ArcHoverSpeedMultipliers> BrokenThrusterSpeedMultipliers { get; private init; } = [];

    /// <summary>
    /// The tuning of an ARC's physics profile: its body, thrusters (moved to be relative to its centre of mass, named by
    /// their bones when it names them), speeds, look-ahead, controller responses, thruster limits and what broken thrusters
    /// do to it; everything else keeps its default.
    /// </summary>
    /// <param name="physics">The profile.</param>
    /// <returns>The tuning.</returns>
    public static ArcHoverTuning From(ArcPhysicsProfile physics)
    {
        ArgumentNullException.ThrowIfNull(physics);
        Vector3D center = physics.CenterOfMass;
        IReadOnlyList<string> bones = physics.ThrusterBones;
        return new ArcHoverTuning
        {
            Mass = physics.Mass,
            Inertia = physics.Inertia,
            LinearDamping = physics.LinearDamping,
            AngularDamping = physics.AngularDamping,
            Thrusters =
            [
                .. physics.Thrusters.Select((thruster, index) => new ArcThruster(new Vector3D(thruster.X - center.X, thruster.Y - center.Y, thruster.Z - center.Z),
                    index < bones.Count ? bones[index] : null)),
            ],
            Speeds = [.. physics.Speeds.Select(speed => new ArcHoverSpeed(speed.MaxLean, speed.RotationSpeed, speed.AdditionalForce))],
            TiltResponse = physics.TiltResponse,
            TiltRateResponse = physics.TiltRateResponse,
            YawRateResponse = physics.YawRateResponse,
            MinLiftShare = physics.MinLiftShare,
            MinLookAhead = physics.MinLookAhead,
            ThrusterResponse = physics.ThrusterResponse,
            DownforceFactorAllow = physics.DownforceFactorAllow,
            MaxThrusterForce = physics.MaxThrusterForce ?? double.PositiveInfinity,
            DestroyedThrusterUnstableFactor = physics.DestroyedThrusterUnstableFactor,
            KeptThrustShare = physics.KeptThrustShare,
            OmniDirectional = physics.OmniDirectional,
            BrokenThrusterSpeedMultipliers = physics.BrokenThrusterSpeedMultipliers,
        };
    }
}
