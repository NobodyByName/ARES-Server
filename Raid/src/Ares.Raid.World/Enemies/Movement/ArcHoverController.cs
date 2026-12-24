using Ares.Common.Game.Enemies;
using Ares.Raid.World.Collision;
using Ares.Structs.Core.Geometry;

namespace Ares.Raid.World.Enemies.Movement;

/// <summary>What steers a hovering ARC for one step.</summary>
/// <param name="MoveDestination">The point it heads for, in world centimetres (its immediate destination).</param>
/// <param name="FacingYaw">The heading it turns its nose to, in degrees, or null to keep its heading.</param>
/// <param name="Speed">Its movement speed for the step.</param>
/// <param name="Moving">Whether it is under way to a destination (only then does its speed's extra push apply).</param>
/// <param name="YawRateResponse">
/// How fast its yaw rate follows the yaw rate its controller wants, per second, in place of
/// <see cref="ArcHoverTuning.YawRateResponse"/>; null for that.
/// </param>
/// <param name="YawRate">
/// The yaw rate it wants, in degrees per second, in place of the one its rotation controller wants for
/// <paramref name="FacingYaw"/> (a pilot that turns it itself); null for that.
/// </param>
/// <param name="PushesUp">
/// Whether its speed's extra push is full toward a destination straight above it too, instead of growing with the level
/// distance to it.
/// </param>
public readonly record struct ArcHoverInput(Vector3D MoveDestination, double? FacingYaw, ArcHoverSpeed Speed, bool Moving, double? YawRateResponse = null, double? YawRate = null,
    bool PushesUp = false);

/// <summary>
/// The hover controller of a flying ARC (the game's hover movement component), driving an <see cref="ArcRigidBody"/>
/// with thruster forces. Each <see cref="Step"/> first clamps the body's velocities, then: it aims past its destination
/// by the destination's offset less <see cref="ArcHoverTuning.OvershootVelocityTime"/> of its velocity; the lean
/// controller sets how far it leans toward that aim (more the farther the aim lies, up to its speed's lean), the yaw
/// controller how fast it turns its nose to its facing (unless its input sets the yaw rate), and the height controller the vertical acceleration it plans for;
/// the working thrusters share the thrust and torque for those within their limits (see <see cref="ArcThrustAllocator"/>),
/// with their axial thrust compensating the tilt torque of sideways yaw and movement forces whether or not any thruster
/// is broken; each thruster's force follows its share at <see cref="ArcHoverTuning.ThrusterResponse"/>, its vertical force varies
/// randomly by <see cref="ArcHoverTuning.StabilityNoise"/>, it pushes from where it sits on the body, and the body takes one
/// physics step. Hits are impulses on <see cref="Body"/>; the controller then rights it and brings it back to its aim.
/// A broken thruster (<see cref="BreakThruster"/>) pushes no more and the rest share the work; the attitude it wants is
/// drawn toward a noisy direction, down and toward its broken thrusters, by the broken share of its thrusters times
/// <see cref="ArcHoverTuning.DestroyedThrusterUnstableFactor"/>, and when the rest cannot give the whole torque it gives
/// up thrust down to <see cref="ArcHoverTuning.KeptThrustShare"/>, then rights itself more slowly, and once it cannot even offset its
/// sideways forces they give way. With too few thrusters left it cannot hold itself up and tumbles. Without power
/// (<see cref="PowerOff"/>) it is a plain body under gravity. It is deterministic for its seed.
/// </summary>
public sealed class ArcHoverController
{
    private const double ToRadians = Math.PI / 180;
    private const double ToDegrees = 180 / Math.PI;

    // Halvings in the search for the largest share of its righting torque or sideways forces that fits.
    private const int ShareSearchSteps = 10;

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
    private readonly double[] _axial;
    private readonly ArcThrustAllocator _allocator;

    // Whether the thrusters have pushed yet (their forces follow the forces asked of them from then on).
    private bool _spooled;

    // The direction the attitude it wants is drawn toward while thrusters are broken (smoothed noise, starting down).
    private Double3 _impairment = new(0, 0, -1);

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
        _axial = new double[count];
        _allocator = new ArcThrustAllocator(_offsets);
    }

    /// <summary>Its body; hits are impulses on it, and its pose and velocities are what it shows.</summary>
    public ArcRigidBody Body { get; }

    /// <summary>
    /// The size of the force each thruster pushed with in the last step, in kg·cm/s², in the order of
    /// <see cref="ArcHoverTuning.Thrusters"/>.
    /// </summary>
    public IReadOnlyList<double> ThrusterForces => _applied;

    /// <summary>How many of its thrusters are broken.</summary>
    public int BrokenThrusters => _offsets.Length - _allocator.Working;

    /// <summary>Whether its thrusters push (until <see cref="PowerOff"/>).</summary>
    public bool Powered { get; private set; } = true;

    /// <summary>The share of the force asked of them that its thrusters push with.</summary>
    public double Thrust { get; set; } = 1;

    /// <summary>Whether a thruster is broken.</summary>
    /// <param name="index">The thruster, in the order of <see cref="ArcHoverTuning.Thrusters"/>.</param>
    public bool IsBroken(int index) => !_allocator.IsWorking(index);

    /// <summary>Breaks a thruster for good: from the next step it pushes no more and the others share its work.</summary>
    /// <param name="index">The thruster, in the order of <see cref="ArcHoverTuning.Thrusters"/>.</param>
    /// <returns>False when it was broken already.</returns>
    public bool BreakThruster(int index)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(index);
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(index, _offsets.Length);
        if (!_allocator.Remove(index))
        {
            return false;
        }

        _followed[index] = default;
        _applied[index] = 0;
        return true;
    }

    /// <summary>Stops every thruster for good: from the next step it only falls and tumbles under gravity.</summary>
    public void PowerOff()
    {
        Powered = false;
        Array.Clear(_applied);
    }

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
        if (Powered && _allocator.Working > 0)
        {
            ApplyControlInput(input with { Speed = Impaired(input.Speed) });
        }
        else
        {
            Array.Clear(_applied);
        }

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
        if (_tuning.OmniDirectional && BrokenThrusters > 0)
        {
            facingYaw = AwayFromWorkingThrusters(location, facingYaw);
        }

        // It leans toward its aim: the lean controller tracks a lean that grows with the aim's horizontal distance. With broken
        // thrusters it measures its lean from the attitude its impairment alone wants, so that lean is not taken for one
        // toward its aim.
        double horizontal = Math.Sqrt((moveVector.X * moveVector.X) + (moveVector.Y * moveVector.Y));
        double tilt = Math.Acos(Math.Min(1, Math.Abs(Double3.Dot(ArcHoverMath.Up, bodyUp))));
        if (BrokenThrusters > 0)
        {
            UpdateImpairment(orientation);
            (Double3 unsettledUp, _) = Unsettled(ArcHoverMath.Up, ArcHoverMath.ForwardFromZx(ArcHoverMath.Up, bodyForward));
            tilt = Math.Acos(Math.Clamp(Double3.Dot(unsettledUp, bodyUp), -1, 1));
        }

        double wantedLean = ArcHoverMath.Lerp(0, speed.MaxLean * ToRadians, Math.Clamp(horizontal / Math.Max(_tuning.MinLookAhead, 1), 0, 1));
        double lean = Math.Clamp(_leanPid.Update(tilt, wantedLean) * ToDegrees, -speed.MaxLean, speed.MaxLean);
        Double3 desiredUp = ArcHoverMath.RotateAngleAxis(ArcHoverMath.Up, lean, ArcHoverMath.SafeNormal(Double3.Cross(ArcHoverMath.Up, moveDirection)));
        Double3 desiredForward = ArcHoverMath.ForwardFromZx(desiredUp, bodyForward);
        if (BrokenThrusters > 0)
        {
            (desiredUp, desiredForward) = Unsettled(desiredUp, desiredForward);
        }

        double desiredYaw = Math.Atan2(desiredForward.Y, desiredForward.X) * ToDegrees;

        double yawRate = input.YawRate ?? _rotationPid.Update(ArcHoverMath.NormalizeAxis(desiredYaw - facingYaw), 0);
        double verticalAcceleration = _heightPid.Update(location.Z, target.Z);
        CalculateThrusterForces(bodyMass, speed.RotationSpeed, bodyUp, ArcHoverMath.SafeNormal(desiredUp), yawRate, input.YawRateResponse ?? _tuning.YawRateResponse,
            verticalAcceleration, moveVector, input.PushesUp ? _tuning.MinLookAhead : horizontal, additionalSpeed);

        FollowThrusterForces(orientation);
        ApplyThrusterForces();
    }

    // Its speed with its broken thrusters' multipliers.
    private ArcHoverSpeed Impaired(ArcHoverSpeed speed)
    {
        IReadOnlyList<ArcHoverSpeedMultipliers> multipliers = _tuning.BrokenThrusterSpeedMultipliers;
        int broken = BrokenThrusters;
        if (broken == 0 || multipliers.Count == 0)
        {
            return speed;
        }

        ArcHoverSpeedMultipliers scale = multipliers[Math.Min(broken, multipliers.Count) - 1];
        return new ArcHoverSpeed(speed.MaxLean * scale.MaxLean, speed.RotationSpeed * scale.RotationSpeed, speed.AdditionalForce * scale.AdditionalForce);
    }

    // With broken thrusters the attitude it wants is drawn toward its impairment direction: each step that direction moves
    // a tenth of the way toward down plus the horizontal direction of its broken thrusters plus a random unit vector.
    private void UpdateImpairment(Quaternion orientation)
    {
        Double3 toBroken = _offsets.Where((_, i) => !_allocator.IsWorking(i))
            .Aggregate(default(Double3), (sum, offset) => sum + ArcHoverMath.SafeNormal2D(ArcHoverMath.Rotate(orientation, offset)));

        Double3 noisy = ArcHoverMath.SafeNormal(ArcHoverMath.SafeNormal(toBroken) + new Double3(0, 0, -1) + ArcHoverMath.RandomUnit(_random));
        _impairment = ArcHoverMath.SafeNormal(_impairment + ((noisy - _impairment) * 0.1));
    }

    // The wanted rotation blended toward the rotation taking up to its impairment direction by the broken share of its
    // thrusters times the unstable factor.
    private (Double3 Up, Double3 Forward) Unsettled(Double3 desiredUp, Double3 desiredForward)
    {
        double share = BrokenThrusters / (double)_offsets.Length * _tuning.DestroyedThrusterUnstableFactor;
        Quaternion wanted = ArcHoverMath.FastLerp(ArcHoverMath.FromZx(desiredUp, desiredForward), ArcHoverMath.FindBetween(ArcHoverMath.Up, _impairment), share);
        return (ArcHoverMath.Rotate(wanted, ArcHoverMath.Up), ArcHoverMath.Rotate(wanted, new Double3(1, 0, 0)));
    }

    // The heading that turns its nose mostly away from its working thrusters: seven tenths of the way from its facing to
    // the horizontal direction from them to its centre of mass.
    private double AwayFromWorkingThrusters(Double3 location, double facingYaw)
    {
        Double3 away = default;
        for (int i = 0; i < _offsets.Length; i++)
        {
            if (_allocator.IsWorking(i))
            {
                away += ArcHoverMath.SafeNormal2D(location - _locations[i]);
            }
        }

        (double sine, double cosine) = Math.SinCos(facingYaw * ToRadians);
        Double3 facing = new(cosine, sine, 0);
        Double3 heading = ArcHoverMath.SafeNormal(ArcHoverMath.SafeNormal(away) + ((facing - ArcHoverMath.SafeNormal(away)) * 0.3));
        return heading.LengthSquared() > 0 ? Math.Atan2(heading.Y, heading.X) * ToDegrees : facingYaw;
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
    // and turns it at the yaw rate among the working thrusters: thrust along the body's up axis shared to also give the tilt
    // torque, the yaw torque from sideways forces around the thrusters' ring, and the extra push spread evenly; no
    // thruster's force goes past the strongest a thruster gives.
    private void CalculateThrusterForces(double bodyMass, double rotationSpeed, Double3 bodyUp, Double3 desiredUp, double yawRate, double yawRateResponse,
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
            + (bodyUp * (((yawRate * ToRadians) - upSpin) * yawRateResponse));
        Double3 torque = ArcHoverMath.RotateInverse(Body.Orientation,
            Body.ApplyInertia(angularAcceleration) * ArcHoverTuning.BodyMassUnderestimationFactor);

        double thrust = bodyMass * verticalAcceleration / Math.Max(bodyUp.Z, _tuning.MinLiftShare);
        int working = _allocator.Working;
        double most = _tuning.MaxThrusterForce;
        double minThrust = -_tuning.DownforceFactorAllow * Math.Max(thrust, 0) / working;
        double least = Math.Max(minThrust, -most);
        double yawLever = _allocator.YawLever;
        double yawShare = yawLever > 0 ? torque.Z / yawLever : 0;

        Double3 push = default;
        if (additionalSpeed != 0)
        {
            Double3 pushDirection = ArcHoverMath.SafeNormal(moveVector with { Z = moveVector.Z * ArcHoverTuning.AdditionalSpeedFactorZ });
            double share = Math.Clamp(horizontal / Math.Max(_tuning.MinLookAhead, 1), 0, 1);
            push = pushDirection * (bodyMass * additionalSpeed * share / working);
        }

        // Sideways yaw and movement forces act above and away from the centre of mass, so their roll and pitch torque
        // must be removed from the torque the axial thrust is asked to produce, even with every thruster working.
        Double3 localPush = ArcHoverMath.RotateInverse(Body.Orientation, push);
        Double3 sidewaysTorque = SidewaysTorque(yawShare, localPush);
        double kept = 1;
        if (BrokenThrusters > 0)
        {
            kept = ShareImpaired(thrust, torque, sidewaysTorque, least, most);
        }
        else
        {
            _allocator.Share(thrust, torque.X - sidewaysTorque.X, torque.Y - sidewaysTorque.Y, least, most, _axial);
        }

        for (int i = 0; i < _offsets.Length; i++)
        {
            if (!_allocator.IsWorking(i))
            {
                continue;
            }

            Double3 offset = _offsets[i];
            Double3 axial = ArcHoverMath.Rotate(Body.Orientation, new Double3(0, 0, _axial[i]));
            Double3 sideways = (ArcHoverMath.Rotate(Body.Orientation, new Double3(-offset.Y * yawShare, offset.X * yawShare, 0)) + push) * kept;
            _forces[i] = axial + (sideways * SidewaysShare(axial, sideways, most));
        }
    }

    // The thrust along the body's Z axis always offsets the tilt torque its sideways forces (yaw and extra push, in the
    // body's axes) give from the thrusters' heights and off-centre spread. With broken thrusters, when the rest cannot give
    // the whole torque even with the thrust lowered to its kept share (ArcHoverTuning.KeptThrustShare), it gives the largest
    // share of the righting torque it can beside that offset; when not even the offset fits, the sideways forces give way
    // until it can give the whole righting torque beside what is left of them. Returns the share of the sideways forces
    // it keeps.
    private double ShareImpaired(double thrust, Double3 torque, Double3 sideways, double least, double most)
    {
        double leastThrust = Math.Max(thrust, 0) * _tuning.KeptThrustShare;
        if (Share(1, 1))
        {
            return 1;
        }

        if (Share(0, 1))
        {
            Share(LargestShare(righting => Share(righting, 1)), 1);
            return 1;
        }

        double keptSideways = LargestShare(kept => Share(1, kept));
        Share(1, keptSideways);
        return keptSideways;

        bool Share(double righting, double kept) =>
            _allocator.Share(thrust, (torque.X * righting) - (sideways.X * kept), (torque.Y * righting) - (sideways.Y * kept), least, most, _axial, leastThrust);
    }

    // The tilt torque given by the sideways yaw forces and extra push at the working thrusters.
    private Double3 SidewaysTorque(double yawShare, Double3 localPush) =>
        Enumerable.Range(0, _offsets.Length)
            .Where(_allocator.IsWorking)
            .Select(i => Double3.Cross(_offsets[i], new Double3(-_offsets[i].Y * yawShare, _offsets[i].X * yawShare, 0) + localPush))
            .Aggregate(default(Double3), (sum, torqueOfOne) => sum + torqueOfOne);

    // The largest share from 0 to 1 that fits (to within 2^-10), for a fit that holds up to some share and fails beyond it.
    private static double LargestShare(Func<double, bool> fits)
    {
        double fit = 0;
        double fail = 1;
        for (int step = 0; step < ShareSearchSteps; step++)
        {
            double share = (fit + fail) / 2;
            if (fits(share))
            {
                fit = share;
            }
            else
            {
                fail = share;
            }
        }

        return fit;
    }

    // The share of its sideways force (yaw and extra push) a thruster keeps so its whole force stays within the strongest a
    // thruster gives: all of it when it fits, else as much as fits beside its thrust along the body's Z axis.
    private static double SidewaysShare(Double3 axial, Double3 sideways, double most)
    {
        double whole = (axial + sideways).LengthSquared();
        double squared = sideways.LengthSquared();
        if (whole <= most * most || squared == 0)
        {
            return 1;
        }

        double along = Double3.Dot(axial, sideways);
        double room = (along * along) - (squared * (axial.LengthSquared() - (most * most)));
        return room > 0 ? Math.Clamp((-along + Math.Sqrt(room)) / squared, 0, 1) : 0;
    }

    private void ApplyThrusterForces()
    {
        const double Noise = ArcHoverTuning.StabilityNoise;
        const double Low = 1 - (Noise / 2);
        for (int i = 0; i < _forces.Length; i++)
        {
            if (!_allocator.IsWorking(i))
            {
                _applied[i] = 0;
                continue;
            }

            Double3 force = (_forces[i] with { Z = _forces[i].Z * (Low + (Noise * _random.NextDouble())) }) * Thrust;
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
}
