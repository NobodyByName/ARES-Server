namespace Ares.Common.GameData;

/// <summary>
/// How a weapon's missiles find their target by themselves (<see cref="ArcMissile.Homing"/>). A missile first flies the way it
/// left, pushed along that and pulled down by its gravity. Past its highest point it locks on to its target as soon as it has a
/// free way there, or when it is low, and homes in on it from then on. Distances are in centimetres, angles in degrees and
/// times in seconds.
/// </summary>
/// <param name="Muzzles">
/// The sockets its launcher may fire from. Which of them it uses, and how fast the missiles leave, is not in the game data: the
/// ARC's content file says so.
/// </param>
/// <param name="TiltDegrees">How far a missile leaves off its socket's direction toward its target (<c>AngularTiltTowardsTarget</c>).</param>
/// <param name="SpreadDegrees">How far off that it leaves at most, at random (<c>MaxRandomAngularOffset</c>).</param>
/// <param name="NeedsOpenSky">Whether the ARC fires only under open sky (<c>bUtilityRequireOutdoor</c>).</param>
/// <param name="Acceleration">What pushes a missile that has not locked on, in cm/s² (<c>AccelerationMagnitude</c>).</param>
/// <param name="ReachedDistance">How near its target a missile no longer turns back for it (<c>ReachedTargetDistance</c>).</param>
/// <param name="LockSeconds">Time after its highest point before a missile locks on (<c>MinLockInDelay</c>).</param>
/// <param name="LockSpeed">The fastest a missile that locked on flies, in cm/s (<c>LockInMaxSpeed</c>).</param>
/// <param name="LockAcceleration">What pushes a missile that locked on to its target, in cm/s² (<c>LockInAcceleration</c>).</param>
/// <param name="LockHeight">
/// How low over the ground a missile locks on without a free way, to where its target was last seen (<c>MinDistanceToGroundBeforeLockIn</c>).
/// </param>
/// <param name="LockHeightOverTarget">The same, over its target (<c>MinDistanceZToTargetBeforeLockIn</c>).</param>
/// <param name="FinalSeconds">How long before it arrives a missile no longer follows its target (<c>FinalApproachLockTime</c>).</param>
public sealed record ArcHoming(
    IReadOnlyList<ArcMuzzle> Muzzles,
    double TiltDegrees,
    double SpreadDegrees,
    bool NeedsOpenSky,
    double Acceleration,
    double ReachedDistance,
    double LockSeconds,
    double LockSpeed,
    double LockAcceleration,
    double LockHeight,
    double LockHeightOverTarget,
    double FinalSeconds);

/// <summary>
/// The defaults of the scripts of homing missiles and of the ability that fires them, which they take where their cooked
/// objects set none, and their constants.
/// </summary>
public static class ArcHomingDefaults
{
    /// <summary><c>AngularTiltTowardsTarget</c>, in degrees.</summary>
    public const double TiltDegrees = 0;

    /// <summary><c>MaxRandomAngularOffset</c>, in degrees.</summary>
    public const double SpreadDegrees = 5;

    /// <summary><c>bUtilityRequireOutdoor</c>.</summary>
    public const bool NeedsOpenSky = true;

    /// <summary><c>PredictionWeight</c> of an ability that fires world items.</summary>
    public const double PredictionWeight = 0.7;

    /// <summary><c>AccelerationMagnitude</c>, in cm/s².</summary>
    public const double Acceleration = 10000;

    /// <summary><c>ModifiedGravity</c>.</summary>
    public const double GravityScale = 1;

    /// <summary><c>ReachedTargetDistance</c>, in centimetres.</summary>
    public const double ReachedDistance = 150;

    /// <summary><c>MinLockInDelay</c>, in seconds.</summary>
    public const double LockSeconds = 0.2;

    /// <summary><c>LockInMaxSpeed</c>, in cm/s.</summary>
    public const double LockSpeed = 10000;

    /// <summary><c>LockInAcceleration</c>, in cm/s².</summary>
    public const double LockAcceleration = 8000;

    /// <summary><c>MinDistanceToGroundBeforeLockIn</c>, in centimetres.</summary>
    public const double LockHeight = 1200;

    /// <summary><c>MinDistanceZToTargetBeforeLockIn</c>, in centimetres.</summary>
    public const double LockHeightOverTarget = 1200;

    /// <summary><c>FinalApproachLockTime</c>, in seconds.</summary>
    public const double FinalSeconds = 1;

    /// <summary>Share of its acceleration by which a missile that locked on takes back what does not lead to its target.</summary>
    public const double CorrectionShare = 0.5;

    /// <summary>Time between two looks for a free way to its target, in seconds (<c>TraceCooldown</c>).</summary>
    public const double LookSeconds = 0.5;

    /// <summary>The last stretch before its target that has to be free, in centimetres.</summary>
    public const double LookDistance = 5000;

    /// <summary>Radius of the ball that must fit along it, in centimetres.</summary>
    public const double LookRadius = 20;

    /// <summary>Time a missile that locked on follows its target at least, in seconds.</summary>
    public const double FollowSeconds = 0.3;

    /// <summary>Time after which a missile that locked on no longer turns back for a target it passed, in seconds.</summary>
    public const double TurnBackSeconds = 1;

    /// <summary>Time after which its push begins to fade, in seconds.</summary>
    public const double FadeAfterSeconds = 1.5;

    /// <summary>Time its push takes to fade, in seconds. After that it flies on without a target.</summary>
    public const double FadeSeconds = 2;
}
