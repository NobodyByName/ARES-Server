using Ares.Common.Game.Enemies;
using Ares.Raid.World.Collision;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Collision;
using Ares.Structs.Game.Enemies;

namespace Ares.Raid.World.Actors;

/// <summary>
/// An ARC reacting to hits (see <see cref="ArcPhysicsProfile"/>): its rigid body under its hover controller
/// (<see cref="ArcHoverController"/>), run in the controller's fixed steps. It starts from the pose of the movement it takes
/// over from and heads for its destination at its recovery speed; each hit is an impulse at its impact point, after which
/// its controller rights it and holds it where it was hit (with its speed's extra push when
/// <see cref="ArcPhysicsProfile.RecoveryPush"/>), turning back to the heading it had when it took over. Its collision sphere stops at what it flies into and slides along it; it moves freely while it
/// starts inside something, as its idle movement flies through foliage. Its pose lags one step behind, so that poses read
/// at any times follow it evenly; it carries its body's velocities, its thrusters' force levels (each thruster's force
/// as a share of the strongest thruster force of the last moments) and its hit alertness. It is deterministic for its
/// seed.
/// </summary>
public sealed class ArcHitFlight
{
    private const double ToRadians = Math.PI / 180;
    private const double ToDegrees = 180 / Math.PI;

    // Most steps one advance runs, so a stalled server does not spend the next tick catching up.
    private const int MaxStepsPerAdvance = 90;

    // The strongest thruster force it measures its thrusters' force levels against starts at this (kg·cm/s²), takes any
    // stronger force a thruster pushes with, and fades by this factor each step; below the least it measures nothing.
    private const double InitialHighestForce = 10;
    private const double HighestForceFade = 0.993;
    private const double LeastHighestForce = 1e-4;

    // Each thruster's force share before its first step: that of its idle flight.
    private const double IdleThrusterShare = 0.5;

    // Sweeps of one step's move: to a surface, then sliding along up to two more; the gap kept from surfaces (centimetres).
    private const int SlidePasses = 3;
    private const double ContactGap = 1;

    private const CollisionChannel Channel = GameCollisionChannels.Minion;

    private readonly ArcPhysicsProfile _physics;
    private readonly ArcHoverController _controller;
    private readonly ArcHoverSpeed _speed;
    private readonly Double3 _centerOfMass;
    private readonly double _radius;
    private readonly double _arriveDistance;
    private readonly double _stepSeconds;
    private readonly double _facing;
    private readonly CollisionWorld? _collision;

    private readonly double[] _thrusterShares;
    private readonly Double3 _destination;

    private Double3? _hold;
    private Double3 _previousLocation;
    private Quaternion _previousOrientation;
    private Double3 _previousVelocity;
    private Double3 _previousSpin;
    private double _highestForce = InitialHighestForce;
    private double _time;
    private double _lastHitAt;
    private double? _clock;
    private double _now;

    /// <summary>Takes over an ARC at a pose.</summary>
    /// <param name="profile">How it moves; its <see cref="ArcMovementProfile.Physics"/> shapes its body and controller.</param>
    /// <param name="pose">Where it is and how it moves: its location, rotation, velocity and angular velocity.</param>
    /// <param name="destination">Where it heads, as a location of the actor, in world centimetres.</param>
    /// <param name="collision">The map's collision, or null to fly through everything.</param>
    /// <param name="clock">Raid clock at the pose, in seconds, or null to take the time of the first <see cref="Advance"/>.</param>
    /// <param name="seed">Seed of its thrust noise.</param>
    public ArcHitFlight(ArcMovementProfile profile, ArcPose pose, Vector3D destination, CollisionWorld? collision, double? clock, int seed)
    {
        ArgumentNullException.ThrowIfNull(profile);
        _physics = profile.Physics;
        ArcHoverTuning tuning = ArcHoverTuning.From(_physics);
        _stepSeconds = tuning.StepSeconds;
        _speed = new ArcHoverSpeed(_physics.RecoverySpeed.MaxLean, _physics.RecoverySpeed.RotationSpeed, _physics.RecoverySpeed.AdditionalForce);
        _centerOfMass = Double3.From(_physics.CenterOfMass);
        _radius = profile.BodyRadius;
        _arriveDistance = profile.ArriveDistance;
        _collision = collision;
        _facing = pose.Yaw * ToDegrees;
        _controller = new ArcHoverController(tuning, pose.Location, _facing, seed);
        ArcRigidBody body = _controller.Body;
        body.Orientation = ArcHoverMath.FromRotator(new Rotator(pose.Pitch * ToDegrees, pose.Yaw * ToDegrees, pose.Roll * ToDegrees));
        body.Position = (Double3.From(pose.Location) + ArcHoverMath.Rotate(body.Orientation, _centerOfMass)).ToVector3D();
        body.Velocity = pose.Velocity;
        body.AngularVelocity = pose.AngularVelocity;
        _destination = Double3.From(destination);
        _previousLocation = Location();
        _previousOrientation = body.Orientation;
        _previousVelocity = Double3.From(pose.Velocity);
        _previousSpin = Double3.From(pose.AngularVelocity);
        _thrusterShares = new double[tuning.Thrusters.Count];
        Array.Fill(_thrusterShares, IdleThrusterShare);
        (_clock, _now) = (clock, clock ?? 0);
        _lastHitAt = double.NegativeInfinity;
    }

    /// <summary>Its rigid body: where it is and how it moves now (its centre of mass, not its actor's location).</summary>
    public ArcRigidBody Body => _controller.Body;

    /// <summary>Hits it has taken.</summary>
    public int Hits { get; private set; }

    /// <summary>
    /// Whether it may go back to its idle movement: no hit for <see cref="ArcPhysicsProfile.CalmSeconds"/>, and it turns
    /// slower than <see cref="ArcPhysicsProfile.SettledSpin"/> and tilts less than <see cref="ArcPhysicsProfile.SettledTilt"/>.
    /// </summary>
    public bool Calm
    {
        get
        {
            ArcRigidBody body = _controller.Body;
            double spin = body.AngularVelocityVector.Length() * ToDegrees;
            double tilt = Math.Acos(Math.Clamp(body.Up.Z, -1, 1)) * ToDegrees;
            return _time - _lastHitAt >= _physics.CalmSeconds && spin < _physics.SettledSpin && tilt < _physics.SettledTilt;
        }
    }

    /// <summary>
    /// Where it is at the time of its last <see cref="Advance"/>: between its last two steps, one step behind, with its body's
    /// velocities between those steps, its thrusters' force levels and its hit alertness.
    /// </summary>
    public ArcPose Pose
    {
        get
        {
            double share = _clock is { } clock ? Math.Clamp((_now - clock) / _stepSeconds, 0, 1) : 1;
            Double3 location = _previousLocation + ((Location() - _previousLocation) * share);
            ArcRigidBody body = _controller.Body;
            Rotator rotation = ArcHoverMath.ToRotator(Blend(_previousOrientation, body.Orientation, share));
            Double3 velocity = _previousVelocity + ((body.VelocityVector - _previousVelocity) * share);
            Double3 spin = _previousSpin + ((body.AngularVelocityVector - _previousSpin) * share);
            return new ArcPose(location.ToVector3D(), velocity.ToVector3D(), rotation.Yaw * ToRadians, rotation.Pitch * ToRadians, true, rotation.Roll * ToRadians,
                spin.ToVector3D(), ArcTransform.ThrusterForces(_thrusterShares), _physics.HitAlertness);
        }
    }

    /// <summary>
    /// A hit: an impulse at a point, at once; from then on it holds where it was hit. A point farther from its centre of
    /// mass than its body radius is taken at that radius.
    /// </summary>
    /// <param name="point">Where it was hit, in world centimetres.</param>
    /// <param name="direction">The way the hit pushes (any length).</param>
    /// <param name="impulse">The impulse, in kg·cm/s.</param>
    /// <returns>False when the hit has no direction or no impulse and so does nothing.</returns>
    public bool Hit(Vector3D point, Vector3D direction, double impulse)
    {
        Double3 along = ArcHoverMath.SafeNormal(Double3.From(direction));
        if (along.LengthSquared() == 0 || !(impulse > 0) || !double.IsFinite(impulse))
        {
            return false;
        }

        ArcRigidBody body = _controller.Body;
        Double3 center = body.PositionVector;
        Double3 offset = Double3.From(point) - center;
        if (offset.Length() > _radius)
        {
            offset *= _radius / offset.Length();
        }

        body.AddImpulseAtLocation((along * impulse).ToVector3D(), (center + offset).ToVector3D());
        _hold = center;
        _lastHitAt = _time;
        Hits++;
        return true;
    }

    /// <summary>Moves it on to a time on the raid clock; without a clock, the first call only sets it.</summary>
    /// <param name="now">Raid clock, in seconds.</param>
    public void Advance(double now)
    {
        _now = now;
        if (_clock is not { } clock)
        {
            _clock = now;
            return;
        }

        int steps = 0;
        while (clock + _stepSeconds <= now && steps < MaxStepsPerAdvance)
        {
            Step();
            clock += _stepSeconds;
            steps++;
        }

        _clock = steps == MaxStepsPerAdvance ? now : clock;
    }

    private void Step()
    {
        ArcRigidBody body = _controller.Body;
        _previousLocation = Location();
        _previousOrientation = body.Orientation;
        _previousVelocity = body.VelocityVector;
        _previousSpin = body.AngularVelocityVector;
        Double3 before = body.PositionVector;
        Double3 destination;
        bool moving;
        if (_hold is { } hold)
        {
            (destination, moving) = (hold, _physics.RecoveryPush);
        }
        else
        {
            destination = _destination + ArcHoverMath.Rotate(body.Orientation, _centerOfMass);
            Double3 toDestination = destination - before;
            moving = Math.Sqrt((toDestination.X * toDestination.X) + (toDestination.Y * toDestination.Y)) > _arriveDistance;
        }

        _controller.Step(new ArcHoverInput(destination.ToVector3D(), _facing, _speed, moving));
        Collide(before);
        MeasureThrusters();
        _time += _stepSeconds;
    }

    // Each thruster's force as a share of the strongest thruster force of the last moments, which then fades.
    private void MeasureThrusters()
    {
        IReadOnlyList<double> forces = _controller.ThrusterForces;
        for (int i = 0; i < _thrusterShares.Length; i++)
        {
            _highestForce = Math.Max(forces[i], _highestForce);
            if (_highestForce > LeastHighestForce)
            {
                _thrusterShares[i] = forces[i] / _highestForce;
            }
        }

        _highestForce *= HighestForceFade;
    }

    // Takes back the part of the step's move that went into the world, and the velocity into what it touched.
    private void Collide(Double3 before)
    {
        ArcRigidBody body = _controller.Body;
        Double3 rest = body.PositionVector - before;
        if (_collision is null || rest.LengthSquared() < 1e-6)
        {
            return;
        }

        Double3 total = default;
        Double3 at = before;
        Double3 velocity = body.VelocityVector;
        for (int pass = 0; pass < SlidePasses && rest.LengthSquared() > 1e-6; pass++)
        {
            CollisionHit? found = _collision.SweepSphere(at.ToVector3D(), (at + rest).ToVector3D(), _radius, Channel, CollisionComplexity.Simple);
            if (found is not { } hit || hit.StartPenetrating)
            {
                total += rest;
                break;
            }

            Double3 normal = Double3.From(hit.Normal);
            double length = rest.Length();
            Double3 travel = rest * (Math.Max(0, hit.Distance - ContactGap) / length);
            (total, at, rest) = (total + travel, at + travel, rest - travel);
            double into = Double3.Dot(rest, normal);
            if (into < 0)
            {
                rest -= normal * into;
            }

            double against = Double3.Dot(velocity, normal);
            if (against < 0)
            {
                velocity -= normal * against;
            }
        }

        body.Position = (before + total).ToVector3D();
        body.Velocity = velocity.ToVector3D();
    }

    // Its actor's location: its centre of mass less its offset.
    private Double3 Location()
    {
        ArcRigidBody body = _controller.Body;
        return body.PositionVector - ArcHoverMath.Rotate(body.Orientation, _centerOfMass);
    }

    // The rotation a share of the way from one to another (normalized linear blend along the shorter way).
    private static Quaternion Blend(Quaternion from, Quaternion to, double share)
    {
        double sign = (from.X * to.X) + (from.Y * to.Y) + (from.Z * to.Z) + (from.W * to.W) < 0 ? -1 : 1;
        return ArcHoverMath.Normalize(new Quaternion(
            from.X + (((sign * to.X) - from.X) * share),
            from.Y + (((sign * to.Y) - from.Y) * share),
            from.Z + (((sign * to.Z) - from.Z) * share),
            from.W + (((sign * to.W) - from.W) * share)));
    }
}
