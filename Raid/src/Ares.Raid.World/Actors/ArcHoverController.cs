using Ares.Raid.World.Collision;
using Ares.Structs.Core.Geometry;

namespace Ares.Raid.World.Actors;

/// <summary>What steers a hovering ARC for one step.</summary>
/// <param name="MoveDestination">The point it heads for, in world centimetres (its immediate destination).</param>
/// <param name="FacingYaw">The heading it turns its nose to, in degrees, or null to keep its heading.</param>
/// <param name="Speed">Its movement speed for the step.</param>
/// <param name="Moving">Whether it is under way to a destination (only then does its speed's extra push apply).</param>
public readonly record struct ArcHoverInput(Vector3D MoveDestination, double? FacingYaw, ArcHoverSpeed Speed, bool Moving);

/// <summary>
/// The hover controller of a flying ARC (the game's hover movement component), driving an <see cref="ArcRigidBody"/>
/// with thruster forces. Each <see cref="Step"/> first clamps the body's velocities, then: it aims past its destination
/// by the destination's offset less <see cref="ArcHoverTuning.OvershootVelocityTime"/> of its velocity; the lean
/// controller sets how far it leans toward that aim (more the farther the aim lies, up to its speed's lean), the yaw
/// controller how fast it turns its nose to its facing, and the height controller the vertical acceleration it plans for;
/// the thrusters share the thrust and torque for those, each thruster's force follows its share at
/// <see cref="ArcHoverTuning.ThrusterResponse"/>, its vertical force varies randomly by
/// <see cref="ArcHoverTuning.StabilityNoise"/>, and the body takes one physics step. Hits are impulses on
/// <see cref="Body"/>; the controller then rights it and brings it back to its aim. It is deterministic for its seed.
/// </summary>
public sealed class ArcHoverController
{
    private const double ToRadians = Math.PI / 180;
    private const double ToDegrees = 180 / Math.PI;

    private readonly ArcHoverTuning _tuning;
    private readonly Random _random;
    private readonly ArcPid _heightPid;
    private readonly ArcPid _rotationPid;
    private readonly ArcPid _leanPid;
    private readonly Double3[] _offsets;
    private readonly Double3[] _locations;
    private readonly Double3[] _forces;
    private readonly double[] _applied;
    private readonly Double3[] _followed;

    // The inverse of the thrust allocation's normal matrix (total thrust and the torques about the body's X and Y axes
    // from thrust along its Z axis), and the sum of the thrusters' squared horizontal distances (for yaw torque).
    private readonly double[,] _allocation;
    private readonly double _yawLever;

    // Whether the thrusters have pushed yet (their forces follow the forces asked of them from then on).
    private bool _spooled;

    /// <summary>Places a hovering ARC at rest, level.</summary>
    /// <param name="tuning">How its body and controller behave.</param>
    /// <param name="position">Its centre of mass, in world centimetres.</param>
    /// <param name="yaw">Its heading, in degrees.</param>
    /// <param name="seed">Seed of its thrust noise.</param>
    public ArcHoverController(ArcHoverTuning tuning, Vector3D position, double yaw, int seed)
    {
        _tuning = tuning ?? throw new ArgumentNullException(nameof(tuning));
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(tuning.StepSeconds);
        ArgumentOutOfRangeException.ThrowIfZero(tuning.Thrusters.Count);
        Body = new ArcRigidBody(tuning.Mass, tuning.Inertia, tuning.LinearDamping, tuning.AngularDamping, ArcHoverTuning.GravityZ, position,
            ArcHoverMath.FromRotator(new Rotator(0, yaw, 0)));
        _random = new Random(seed);
        _heightPid = new ArcPid(tuning.HeightPid);
        _rotationPid = new ArcPid(tuning.RotationPid);
        _leanPid = new ArcPid(tuning.LeanPid);
        int count = tuning.Thrusters.Count;
        _offsets = [.. tuning.Thrusters.Select(thruster => Double3.From(thruster.Offset))];
        _locations = new Double3[count];
        _forces = new Double3[count];
        _applied = new double[count];
        _followed = new Double3[count];
        (_allocation, _yawLever) = Allocation(_offsets);
    }

    /// <summary>Its body; hits are impulses on it, and its pose and velocities are what it shows.</summary>
    public ArcRigidBody Body { get; }

    /// <summary>
    /// The size of the force each thruster pushed with in the last step, in kg·cm/s², in the order of
    /// <see cref="ArcHoverTuning.Thrusters"/>.
    /// </summary>
    public IReadOnlyList<double> ThrusterForces => _applied;

    /// <summary>
    /// The destination that makes it settle on a velocity: it aims past a destination by the destination's offset less
    /// <see cref="ArcHoverTuning.OvershootVelocityTime"/> of its velocity, so it holds still relative to its aim at this
    /// offset.
    /// </summary>
    /// <param name="velocity">The velocity wanted, in cm/s.</param>
    /// <returns>The destination for this step, in world centimetres.</returns>
    public Vector3D DestinationForVelocity(Vector3D velocity) =>
        (Body.PositionVector + (Double3.From(velocity) * (ArcHoverTuning.OvershootVelocityTime / 2))).ToVector3D();

    /// <summary>Runs one step of <see cref="ArcHoverTuning.StepSeconds"/>: the controller, then the body.</summary>
    /// <param name="input">What steers it this step.</param>
    public void Step(ArcHoverInput input)
    {
        ArgumentNullException.ThrowIfNull(input.Speed);
        ClampVelocities();
        ApplyControlInput(input);
        Body.Step(_tuning.StepSeconds);
    }

    // Past the limits, each axis of its spin and velocity is clamped.
    private void ClampVelocities()
    {
        const double MaxSpin = ArcHoverTuning.MaxAngularSpeed;
        Double3 spin = Body.AngularVelocityVector * ToDegrees;
        if (spin.LengthSquared() > MaxSpin * MaxSpin)
        {
            Double3 clamped = new(Math.Clamp(spin.X, -MaxSpin, MaxSpin), Math.Clamp(spin.Y, -MaxSpin, MaxSpin), Math.Clamp(spin.Z, -MaxSpin, MaxSpin));
            Body.AngularVelocity = (clamped * ToRadians).ToVector3D();
        }

        const double MaxSpeed = ArcHoverTuning.MaxLinearSpeed;
        Double3 velocity = Body.VelocityVector;
        if (velocity.LengthSquared() > MaxSpeed * MaxSpeed)
        {
            Body.Velocity = new Vector3D(Math.Clamp(velocity.X, -MaxSpeed, MaxSpeed), Math.Clamp(velocity.Y, -MaxSpeed, MaxSpeed), Math.Clamp(velocity.Z, -MaxSpeed, MaxSpeed));
        }
    }

    private void ApplyControlInput(ArcHoverInput input)
    {
        Quaternion orientation = Body.Orientation;
        Double3 location = Body.PositionVector;
        for (int i = 0; i < _offsets.Length; i++)
        {
            _locations[i] = location + ArcHoverMath.Rotate(orientation, _offsets[i]);
            _forces[i] = default;
        }

        ArcHoverSpeed speed = input.Speed;
        double bodyMass = Body.Mass * ArcHoverTuning.BodyMassUnderestimationFactor;
        Double3 velocity = Body.VelocityVector;
        Double3 bodyUp = ArcHoverMath.Rotate(orientation, ArcHoverMath.Up);
        Double3 bodyForward = ArcHoverMath.Rotate(orientation, new Double3(1, 0, 0));
        Double3 destination = Double3.From(input.MoveDestination);
        double additionalSpeed = input.Moving ? speed.AdditionalForce : 0;
        Double3 target = destination + (destination - (location + (velocity * ArcHoverTuning.OvershootVelocityTime)));
        if (double.IsNaN(target.X) || double.IsNaN(target.Y) || double.IsNaN(target.Z))
        {
            return;
        }

        Double3 moveVector = target - location;
        Double3 moveDirection = ArcHoverMath.SafeNormal(moveVector);
        double facingYaw = input.FacingYaw ?? Body.Rotation.Yaw;

        // It leans toward its aim: the lean controller tracks a lean that grows with the aim's horizontal distance.
        double horizontal = Math.Sqrt((moveVector.X * moveVector.X) + (moveVector.Y * moveVector.Y));
        double tilt = Math.Acos(Math.Min(1, Math.Abs(Double3.Dot(ArcHoverMath.Up, bodyUp))));
        double wantedLean = ArcHoverMath.Lerp(0, speed.MaxLean * ToRadians, Math.Clamp(horizontal / Math.Max(_tuning.MinLookAhead, 1), 0, 1));
        double lean = Math.Clamp(_leanPid.Update(tilt, wantedLean) * ToDegrees, -speed.MaxLean, speed.MaxLean);
        Double3 desiredUp = ArcHoverMath.RotateAngleAxis(ArcHoverMath.Up, lean, ArcHoverMath.SafeNormal(Double3.Cross(ArcHoverMath.Up, moveDirection)));
        Double3 desiredForward = ArcHoverMath.ForwardFromZx(desiredUp, bodyForward);
        double desiredYaw = Math.Atan2(desiredForward.Y, desiredForward.X) * ToDegrees;

        double yawRate = _rotationPid.Update(ArcHoverMath.NormalizeAxis(desiredYaw - facingYaw), 0);
        double verticalAcceleration = _heightPid.Update(location.Z, target.Z);
        CalculateThrusterForces(bodyMass, speed.RotationSpeed, bodyUp, ArcHoverMath.SafeNormal(desiredUp), yawRate, verticalAcceleration, moveVector,
            horizontal, additionalSpeed);

        FollowThrusterForces(orientation);
        ApplyThrusterForces();
    }

    // Each thruster's force moves toward the force asked of it at its response (in the body's axes, as the thruster turns
    // with the body); on the first step it takes that force at once.
    private void FollowThrusterForces(Quaternion orientation)
    {
        double share = 1 - Math.Exp(-_tuning.ThrusterResponse * _tuning.StepSeconds);
        for (int i = 0; i < _forces.Length; i++)
        {
            Double3 local = ArcHoverMath.RotateInverse(orientation, _forces[i]);
            _followed[i] = _spooled ? _followed[i] + ((local - _followed[i]) * share) : local;
            _forces[i] = ArcHoverMath.Rotate(orientation, _followed[i]);
        }

        _spooled = true;
    }

    // Shares out the thrust for the planned vertical acceleration and the torque that rights it toward its wanted up axis
    // and turns it at the yaw rate: thrust along the body's up axis split by least squares to also give the tilt torque,
    // the yaw torque from sideways forces around the thrusters' ring, and the extra push spread evenly.
    private void CalculateThrusterForces(double bodyMass, double rotationSpeed, Double3 bodyUp, Double3 desiredUp, double yawRate,
        double verticalAcceleration, Double3 moveVector, double horizontal, double additionalSpeed)
    {
        if (desiredUp.LengthSquared() == 0)
        {
            desiredUp = ArcHoverMath.Up;
        }

        Double3 tiltAxis = Double3.Cross(bodyUp, desiredUp);
        double sine = tiltAxis.Length();
        double angle = Math.Atan2(sine, Double3.Dot(bodyUp, desiredUp));
        Double3 wantedTiltRate = sine > 1e-9 ? tiltAxis * (Math.Min(_tuning.TiltResponse * angle, rotationSpeed) / sine) : default;
        Double3 spin = Body.AngularVelocityVector;
        double upSpin = Double3.Dot(spin, bodyUp);
        Double3 tiltSpin = spin - (bodyUp * upSpin);
        Double3 angularAcceleration = ((wantedTiltRate - tiltSpin) * _tuning.TiltRateResponse)
            + (bodyUp * (((yawRate * ToRadians) - upSpin) * _tuning.YawRateResponse));
        Double3 torque = ArcHoverMath.RotateInverse(Body.Orientation,
            Body.ApplyInertia(angularAcceleration) * ArcHoverTuning.BodyMassUnderestimationFactor);

        double thrust = bodyMass * verticalAcceleration / Math.Max(bodyUp.Z, _tuning.MinLiftShare);
        double l0 = (_allocation[0, 0] * thrust) + (_allocation[0, 1] * torque.X) + (_allocation[0, 2] * torque.Y);
        double l1 = (_allocation[1, 0] * thrust) + (_allocation[1, 1] * torque.X) + (_allocation[1, 2] * torque.Y);
        double l2 = (_allocation[2, 0] * thrust) + (_allocation[2, 1] * torque.X) + (_allocation[2, 2] * torque.Y);
        double minThrust = -_tuning.DownforceFactorAllow * Math.Max(thrust, 0) / _offsets.Length;
        double yawShare = _yawLever > 0 ? torque.Z / _yawLever : 0;

        Double3 push = default;
        if (additionalSpeed != 0)
        {
            Double3 pushDirection = ArcHoverMath.SafeNormal(moveVector with { Z = moveVector.Z * ArcHoverTuning.AdditionalSpeedFactorZ });
            double share = Math.Clamp(horizontal / Math.Max(_tuning.MinLookAhead, 1), 0, 1);
            push = pushDirection * (bodyMass * additionalSpeed * share / _offsets.Length);
        }

        for (int i = 0; i < _offsets.Length; i++)
        {
            Double3 offset = _offsets[i];
            double axial = Math.Max(l0 + (l1 * offset.Y) - (l2 * offset.X), minThrust);
            Double3 local = new(-offset.Y * yawShare, offset.X * yawShare, axial);
            _forces[i] = ArcHoverMath.Rotate(Body.Orientation, local) + push;
        }
    }

    private void ApplyThrusterForces()
    {
        const double Noise = ArcHoverTuning.StabilityNoise;
        const double Low = 1 - (Noise / 2);
        for (int i = 0; i < _forces.Length; i++)
        {
            Double3 force = _forces[i] with { Z = _forces[i].Z * (Low + (Noise * _random.NextDouble())) };
            if (double.IsNaN(force.X) || double.IsNaN(force.Y) || double.IsNaN(force.Z))
            {
                continue;
            }

            if (force.LengthSquared() > 100)
            {
                Body.AddForceAtLocation(force, _locations[i]);
            }

            _applied[i] = force.Length();
        }
    }

    // Least-squares allocation of thrust along the body's Z axis: the thrusters give total thrust T = sum f, and torques
    // about X and Y of sum f*y and -sum f*x. The smallest set of thrusts giving (T, tx, ty) is f = A^T (A A^T)^-1 b;
    // this returns (A A^T)^-1, lightly regularized so thrusters in a line still give their total thrust.
    private static (double[,] Inverse, double YawLever) Allocation(Double3[] offsets)
    {
        double n = offsets.Length;
        double sy = 0;
        double sx = 0;
        double syy = 0;
        double sxx = 0;
        double sxy = 0;
        foreach (Double3 offset in offsets)
        {
            sx += offset.X;
            sy += offset.Y;
            sxx += offset.X * offset.X;
            syy += offset.Y * offset.Y;
            sxy += offset.X * offset.Y;
        }

        double regularization = 1e-9 * (n + sxx + syy);
        double[,] m =
        {
            { n + regularization, sy, -sx },
            { sy, syy + regularization, -sxy },
            { -sx, -sxy, sxx + regularization },
        };
        double c00 = (m[1, 1] * m[2, 2]) - (m[1, 2] * m[2, 1]);
        double c01 = (m[1, 2] * m[2, 0]) - (m[1, 0] * m[2, 2]);
        double c02 = (m[1, 0] * m[2, 1]) - (m[1, 1] * m[2, 0]);
        double determinant = (m[0, 0] * c00) + (m[0, 1] * c01) + (m[0, 2] * c02);
        double[,] inverse =
        {
            { c00 / determinant, ((m[0, 2] * m[2, 1]) - (m[0, 1] * m[2, 2])) / determinant, ((m[0, 1] * m[1, 2]) - (m[0, 2] * m[1, 1])) / determinant },
            { c01 / determinant, ((m[0, 0] * m[2, 2]) - (m[0, 2] * m[2, 0])) / determinant, ((m[0, 2] * m[1, 0]) - (m[0, 0] * m[1, 2])) / determinant },
            { c02 / determinant, ((m[0, 1] * m[2, 0]) - (m[0, 0] * m[2, 1])) / determinant, ((m[0, 0] * m[1, 1]) - (m[0, 1] * m[1, 0])) / determinant },
        };
        return (inverse, sxx + syy);
    }
}
