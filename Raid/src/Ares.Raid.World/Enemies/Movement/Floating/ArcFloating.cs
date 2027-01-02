using Ares.Common.Game.Enemies;
using Ares.Raid.World.Collision;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Enemies;
using Ares.Structs.Game.Pendulum;
using Ares.Structs.Game.Physics;

namespace Ares.Raid.World.Enemies.Movement.Floating;

/// <summary>
/// One ARC that floats high above the ground and lands on its legs: its body (<see cref="ArcFloatBody"/>), what it does next
/// (<see cref="ArcFloatPilot"/>), its legs and the parts of it that turn without end. Dead, it falls to the ground.
/// </summary>
internal sealed class ArcFloating : ArcGround
{
    private const double StepSeconds = 1.0 / 30;

    // Most steps one advance makes up for.
    private const int MaxSteps = 15;

    // How fast it is set toppling as it falls, in radians per second.
    private const double ToppleSpin = 0.12;

    // The force levels of its thrusters, two bits each: where it floats, where it rises or slows its fall, and where its legs take its weight.
    private const ulong FloatForces = 0b10101010;
    private const ulong RisingForces = 0b11111111;
    private const ulong SettlingForces = 0b01010101;

    private readonly ArcLandingClass _class;
    private readonly ArcPieceBody? _wreckBody;
    private readonly CollisionWorld? _collision;
    private readonly Random _random;
    private readonly ArcLandingLegs _legs;
    private readonly ArcFloatPilot _pilot;
    private double? _clock;
    private ArcFallingPiece? _fall;

    /// <summary>An ARC that floats at a place.</summary>
    /// <param name="profile">How it moves.</param>
    /// <param name="landing">Its legs and what turns on it.</param>
    /// <param name="wreckBody">How its body falls once it is dead, or null when it stays.</param>
    /// <param name="location">Its middle, in world centimetres.</param>
    /// <param name="yaw">Where it faces, in radians.</param>
    /// <param name="collision">The map's collision, or null.</param>
    /// <param name="seed">Seed of its choices.</param>
    public ArcFloating(ArcFloatingProfile profile, ArcLandingClass landing, ArcPieceBody? wreckBody, Vector3D location, double yaw, CollisionWorld? collision, int seed)
    {
        (_class, _wreckBody, _collision, _random) = (landing, wreckBody, collision, new Random(seed));
        Floater = new ArcFloatBody(profile, collision, Double3.From(location), yaw, seed);
        _legs = new ArcLandingLegs(landing, collision);
        _pilot = new ArcFloatPilot(profile, Floater, _legs, new ArcLandingPlaces(profile, collision, _random));
        Spins = new ArcSpins([.. landing.Spinning.Select(static part => new ArcSpin(0, part.CyclesPerSecond, 0))]);
    }

    /// <summary>Its body.</summary>
    public ArcFloatBody Floater { get; }

    /// <summary>What it wants one of its abilities to do next.</summary>
    public ArcFloatWish Wish => _pilot.Wish;

    /// <summary>Whether it has the abilities it asks for; without, it lands and takes off by itself.</summary>
    public bool HasAbilities { get; init; } = true;

    /// <summary>Whether its core is open: from when it lays its mines until it takes off again.</summary>
    public bool OpensCore => Wish == ArcFloatWish.LayMines || Floater.Landing is ArcLandingState.Descending or ArcLandingState.NearlyLanded or ArcLandingState.Landed;

    /// <summary>Its legs, for its blackboard.</summary>
    public ArcLandingGear Gear => new(Floater.Landing, _legs.Targets);

    /// <summary>The parts of it that turn without end, for its blackboard.</summary>
    public ArcSpins Spins { get; private set; }

    /// <inheritdoc/>
    public override ArcPose Pose
    {
        get
        {
            Rotator turn = ArcHoverMath.ToRotator(_fall?.Turned ?? Floater.Turn);
            return new ArcPose(_fall?.Location ?? Floater.At.ToVector3D(), _fall is null ? Floater.Velocity.ToVector3D() : default, turn.Yaw * Math.PI / 180, turn.Pitch * Math.PI / 180,
                true, turn.Roll * Math.PI / 180, _fall is null ? Floater.Spin.ToVector3D() : default, Dead ? 0 : Forces);
        }
    }

    private ulong Forces => Floater.Landing switch
    {
        ArcLandingState.Landed => 0,
        ArcLandingState.NearlyLanded => SettlingForces,
        ArcLandingState.Descending or ArcLandingState.TakingOff => RisingForces,
        _ => FloatForces,
    };

    /// <inheritdoc/>
    public override IArcPushable? Body => null;

    /// <inheritdoc/>
    public override bool AtRest => Dead && (_wreckBody is null || _fall is { AtRest: true });

    /// <summary>It is seen from far away and goes on by itself, so it never sleeps before it lies still.</summary>
    public override bool Settled => Dead;

    /// <inheritdoc/>
    public override bool NeverSettles => !Dead;

    /// <inheritdoc/>
    public override bool FiresOnTheMove => true;

    /// <inheritdoc/>
    public override void Advance(double now, ArcPerception perception, bool holdsStill)
    {
        if (Dead)
        {
            _ = _fall?.Advance(now);
            _clock = now;
            return;
        }

        double clock = Math.Max(_clock ?? now, now - (MaxSteps * StepSeconds));
        for (; clock + StepSeconds <= now + 1e-9; clock += StepSeconds)
        {
            _pilot.Step(clock + StepSeconds, StepSeconds, perception, holdsStill);
            if (!HasAbilities)
            {
                Serve();
            }
        }

        _clock = clock;
    }

    /// <summary>Its mines are laid, or it cannot lay any.</summary>
    public void Laid() => _pilot.Lay();

    /// <summary>It takes off now.</summary>
    public void TakeOff() => _pilot.Leave();

    /// <summary>A player touches it.</summary>
    /// <param name="now">Raid clock, in seconds.</param>
    public void Touch(double now) => _pilot.Touch(now);

    /// <inheritdoc/>
    public override void Hurt(double now, double damage) => _pilot.Hurt(now, damage);

    /// <summary>Has the parts that turn without end go on as fast as they can with the health they have: the first slows down with it, each stops once it is broken.</summary>
    /// <param name="worldTime">Seconds since the raid's world started, which is what clients are told.</param>
    /// <param name="health">The health of its parts now, as a share of their full health.</param>
    public void Spin(double worldTime, Func<int, double> health)
    {
        ArcSpin[]? changed = null;
        for (int part = 0; part < _class.Spinning.Count; part++)
        {
            (int id, double speed) = _class.Spinning[part];
            double left = health(id);
            double wanted = part == 0 ? speed * left : left > 0 ? speed : 0;
            if (Spins.Spins[part].CyclesPerSecond.Equals(wanted))
            {
                continue;
            }

            changed ??= [.. Spins.Spins];
            changed[part] = changed[part].To(worldTime, wanted);
        }

        Spins = changed is null ? Spins : new ArcSpins(changed);
    }

    /// <inheritdoc/>
    public override void Broke(Func<int, bool> attached, Func<int, bool> broken) => _legs.Look(attached);

    /// <inheritdoc/>
    public override void Wake(double now) => _clock = now;

    /// <inheritdoc/>
    public override bool DropFrom(IReadOnlyList<int> gone, double now) => Dead && _fall?.DropFrom(gone, now) == true;

    /// <inheritdoc/>
    public override void Die(double now)
    {
        ArcPose pose = Pose;
        base.Die(now);
        if (_wreckBody is null)
        {
            return;
        }

        double way = _random.NextDouble() * Math.Tau;
        _fall ??= new ArcFallingPiece(_wreckBody, pose, default, new Double3(Math.Cos(way), Math.Sin(way), 0) * ToppleSpin, _collision, now);
    }

    /// <summary>It is too heavy for a bullet to move.</summary>
    /// <param name="direction">The way the bullet flew.</param>
    /// <param name="magnitude">The bullet's force class.</param>
    /// <returns>False.</returns>
    public override bool Hit(Vector3D direction, ForceMagnitude magnitude) => false;

    /// <inheritdoc/>
    public override PendulumQuaternion Rotation(PendulumQuaternionField field)
    {
        Quaternion turn = _fall?.Turned ?? Floater.Turn;
        return PendulumRotations.FromComponents(turn.X, turn.Y, turn.Z, turn.W, field);
    }

    /// <inheritdoc/>
    public override IReadOnlyList<PendulumValue> Transform(ArcPose pose, int index) =>
        new ArcFloatTransform(Rotation(ArcFloatTransform.RotationField), pose.Velocity, pose.AngularVelocity, pose.Location, (ushort)(pose.ThrusterForces ?? 0), Floater.Landing).Values();

    private void Serve()
    {
        switch (Wish)
        {
            case ArcFloatWish.LayMines:
                Laid();
                break;
            case ArcFloatWish.Takeoff or ArcFloatWish.EmergencyTakeoff:
                TakeOff();
                break;
        }
    }
}
