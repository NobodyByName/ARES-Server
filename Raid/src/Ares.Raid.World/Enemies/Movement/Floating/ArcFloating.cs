using Ares.Common.Game.Enemies;
using Ares.Raid.World.Collision;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Enemies;

namespace Ares.Raid.World.Enemies.Movement.Floating;

/// <summary>
/// One ARC that floats high above the ground and lands on its legs: what it does next (<see cref="ArcFloatPilot"/>), its legs
/// and the parts of it that turn without end.
/// </summary>
internal sealed class ArcFloating : ArcDrifting
{
    // The force levels of its thrusters: where it floats, where it rises or slows its fall, and where its legs take its weight.
    private const ulong FloatForces = 0b10101010;
    private const ulong RisingForces = 0b11111111;
    private const ulong SettlingForces = 0b01010101;

    private readonly ArcLandingClass _class;
    private readonly ArcLandingLegs _legs;
    private readonly ArcFloatPilot _pilot;
    private readonly Dictionary<int, int> _spinIndexes;
    private readonly Dictionary<int, (int Leg, bool Lower)> _legParts;
    private double _spinTime;

    /// <summary>An ARC that floats at a place.</summary>
    /// <param name="profile">How it moves.</param>
    /// <param name="landing">Its legs and what turns on it.</param>
    /// <param name="wreckBody">How its body falls once it is dead, or null when it stays.</param>
    /// <param name="location">Its middle, in world centimetres.</param>
    /// <param name="yaw">Where it faces, in radians.</param>
    /// <param name="collision">The map's collision, or null.</param>
    /// <param name="seed">Seed of its choices.</param>
    public ArcFloating(ArcFloatingProfile profile, ArcLandingClass landing, ArcPieceBody? wreckBody, Vector3D location, double yaw, CollisionWorld? collision, int seed)
        : base(profile, wreckBody, location, yaw, collision, seed)
    {
        _class = landing;
        _legs = new ArcLandingLegs(landing, collision);
        _pilot = new ArcFloatPilot(profile, Floater, _legs, new ArcLandingPlaces(profile, collision, Random));
        _spinIndexes = Enumerable.Range(0, landing.Spinning.Count).ToDictionary(index => landing.Spinning[index].PartId);
        _legParts = [];
        for (int index = 0; index < landing.Legs.Count; index++)
        {
            _legParts[landing.Legs[index].Upper] = (index, false);
            _legParts[landing.Legs[index].Lower] = (index, true);
        }

        Spins = new ArcSpins([.. landing.Spinning.Select(static part => new ArcSpin(0, part.CyclesPerSecond, 0))]);
    }

    /// <summary>Where its body is right now, in world centimetres.</summary>
    public Double3 BodyLocation => Double3.From(Pose.Location);

    /// <summary>Where a part's body is and how it is turned right now, in world space.</summary>
    /// <param name="partId">The part id of the body.</param>
    /// <param name="restPlace">Where it sits at rest in the ARC's body space, in centimetres.</param>
    /// <param name="restTurn">How it is turned at rest in the ARC's body space.</param>
    /// <returns>Its world location and rotation.</returns>
    public (Double3 Place, Quaternion Turn) PartPose(int partId, Double3 restPlace, Quaternion restTurn)
    {
        Double3 bodyAt = BodyLocation;
        Quaternion bodyTurn = BodyTurn;
        if (_spinIndexes.TryGetValue(partId, out int spinIndex))
        {
            double half = Spins.Spins[spinIndex].At(_spinTime) * Math.PI;
            Quaternion spinLocal = new(0, 0, Math.Sin(half), Math.Cos(half));
            return (bodyAt + ArcHoverMath.Rotate(bodyTurn, restPlace), ArcHoverMath.Multiply(bodyTurn, ArcHoverMath.Multiply(spinLocal, restTurn)));
        }

        if (_legParts.TryGetValue(partId, out (int Leg, bool Lower) legPart))
        {
            ArcLandingLegShape shape = _class.LegShape;
            ArcLandingLegParts leg = _class.Legs[legPart.Leg];
            double yaw = leg.Yaw * Math.PI / 180;
            Double3 outward = new(Math.Cos(yaw), Math.Sin(yaw), 0);
            Double3 hipLocal = (outward * shape.HipRadius) + (ArcHoverMath.Up * shape.HipHeight);
            bool unfolded = Floater.Landing is not ArcLandingState.InAir;
            ArcLandingLeg target = _legs.Targets[legPart.Leg];
            double angleDegrees = unfolded ? target.Angle * shape.AngleRange : 0;
            double swung = (angleDegrees - shape.FoldedDegrees) * Math.PI / 180;
            Double3 axis = new(outward.Y, -outward.X, 0);
            double halfSwing = swung / 2;
            double sinHalf = Math.Sin(halfSwing);
            Quaternion swingLocal = new(axis.X * sinHalf, axis.Y * sinHalf, 0, Math.Cos(halfSwing));
            Double3 localPlace = hipLocal + ArcHoverMath.Rotate(swingLocal, restPlace - hipLocal);
            if (legPart.Lower && unfolded)
            {
                double extension = target.Extension * (shape.MaxLength - shape.MinLength + shape.FootTravel);
                Double3 way = (outward * Math.Sin(swung)) - (ArcHoverMath.Up * Math.Cos(swung));
                localPlace += way * extension;
            }

            Quaternion localTurn = ArcHoverMath.Multiply(swingLocal, restTurn);
            return (bodyAt + ArcHoverMath.Rotate(bodyTurn, localPlace), ArcHoverMath.Multiply(bodyTurn, localTurn));
        }

        return (bodyAt + ArcHoverMath.Rotate(bodyTurn, restPlace), ArcHoverMath.Multiply(bodyTurn, restTurn));
    }

    /// <inheritdoc/>
    public override ArcFloatWish Wish => _pilot.Wish;

    /// <summary>Whether its core is open: from when it lays its mines until it takes off again.</summary>
    public bool OpensCore => Wish == ArcFloatWish.LayMines || Floater.Landing is ArcLandingState.Descending or ArcLandingState.NearlyLanded or ArcLandingState.Landed;

    /// <summary>Its legs, for its blackboard.</summary>
    public ArcLandingGear Gear => new(Floater.Landing, _legs.Targets);

    /// <summary>The parts of it that turn without end, for its blackboard.</summary>
    public ArcSpins Spins { get; private set; }

    /// <inheritdoc/>
    protected override ulong Forces => Floater.Landing switch
    {
        ArcLandingState.Landed => 0,
        ArcLandingState.NearlyLanded => SettlingForces,
        ArcLandingState.Descending or ArcLandingState.TakingOff => RisingForces,
        _ => FloatForces,
    };

    /// <summary>Its mines are laid, or it cannot lay any.</summary>
    public void Laid() => _pilot.Lay();

    /// <inheritdoc/>
    public override void TakeOff() => _pilot.Leave();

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
        _spinTime = worldTime;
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
    protected override void Step(double now, double seconds, ArcPerception perception, bool holdsStill) => _pilot.Step(now, seconds, perception, holdsStill);

    /// <inheritdoc/>
    protected override void Serve()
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
