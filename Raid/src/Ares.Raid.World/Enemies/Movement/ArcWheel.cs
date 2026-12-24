using Ares.Common.Game.Enemies;
using Ares.Raid.World.Collision;
using Ares.Structs.Core.Geometry;

namespace Ares.Raid.World.Enemies.Movement;

/// <summary>
/// The rigid body of a rolling ARC (<see cref="ArcRoller"/>): a solid ball with a place, a velocity, a rotation and a spin.
/// Pushes change its velocity and spin, gravity pulls it, and where it meets the map it is stopped, bounces when it is
/// fast, and is gripped by friction, which is what turns speed into rolling and back. It rolls up a low step it is driven
/// against. Units are centimetres and seconds; pushes are accelerations, so its mass does not matter here.
/// </summary>
internal sealed class ArcWheel
{
    /// <summary>Downward acceleration, in cm/s².</summary>
    public const double Gravity = 980;

    // Moment of inertia of a solid ball over its mass and radius squared.
    private const double Solid = 0.4;

    // Moves of one step, and the gap kept from surfaces (centimetres).
    private const int SlidePasses = 5;
    private const double Gap = 0.1;

    // It bounces off what it meets faster than this (cm/s), and counts as on the ground for this long after it last pressed
    // on it (seconds): rolling, it presses on it every few steps.
    private const double BounceSpeed = 150;
    private const double GroundedSeconds = 0.05;

    // Share of its friction it has on what is too steep to roll on, so that it does not drive up walls.
    private const double WallFriction = 0.2;

    // It is on top of a step once its centre is this far past the edge (centimetres). Ground that turns up by more than this
    // (sine of the angle) may be the edge of a low step, unless it goes on as the same slope (cosine between the two).
    private const double StepInset = 5;
    private const double StepTurn = 0.17;
    private const double SameSlope = 0.98;

    // Going up a step it keeps this share of its speed, rises this much too high (centimetres) and at most this fast once it
    // is up (cm/s), and gives up after this long (seconds). A normal steeper than this is still the step's edge.
    private const double StepSpeedKept = 0.95;
    private const double StepMargin = 1;
    private const double StepTopSpeed = 30;
    private const double StepSeconds = 0.4;
    private const double StepEdge = 0.98;

    private readonly ArcRollingProfile _profile;
    private readonly double _radius;
    private readonly ArcRollerGround _ground;

    private double _sinceFloor = double.PositiveInfinity;
    private double _top;
    private double _climbSeconds;
    private bool _stepSought;

    /// <summary>A ball at rest.</summary>
    /// <param name="profile">How it rolls.</param>
    /// <param name="ground">The map as it meets it.</param>
    /// <param name="at">Its centre, in world centimetres.</param>
    /// <param name="rotation">How it is turned.</param>
    public ArcWheel(ArcRollingProfile profile, ArcRollerGround ground, Double3 at, Quaternion rotation)
    {
        (_profile, _radius, _ground, At, Rotation) = (profile, profile.BodyRadius, ground, at, rotation);
        if (!ground.Exists)
        {
            _sinceFloor = 0;
        }
    }

    /// <summary>Its centre, in world centimetres.</summary>
    public Double3 At { get; private set; }

    /// <summary>Its velocity, in cm/s.</summary>
    public Double3 Velocity { get; set; }

    /// <summary>Its spin about the world axes, in radians per second.</summary>
    public Double3 Spin { get; set; }

    /// <summary>How it is turned (a unit quaternion).</summary>
    public Quaternion Rotation { get; private set; }

    /// <summary>The normal of the ground it last pressed on.</summary>
    public Double3 Floor { get; private set; } = ArcHoverMath.Up;

    /// <summary>Whether it is on ground that carries it.</summary>
    public bool OnGround => _sinceFloor <= GroundedSeconds;

    /// <summary>Whether it touched anything in its last step.</summary>
    public bool Touching { get; private set; }

    /// <summary>The level normal of the wall it met in its last step, or zero.</summary>
    public Double3 Wall { get; private set; }

    /// <summary>The axle it rolls about, in world space (a unit vector).</summary>
    public Double3 Axle => ArcHoverMath.Rotate(Rotation, new Double3(0, 1, 0));

    /// <summary>Whether something turns its axle, so that its rolling goes with the axle; otherwise it spins on as it did.</summary>
    public bool Steered { get; set; }

    /// <summary>Whether something drives it on, so that it rolls up steps.</summary>
    public bool Driven { get; set; }

    /// <summary>It is off the ground from now on, until it comes down.</summary>
    public void TakeOff() => (_sinceFloor, _climbSeconds) = (double.PositiveInfinity, 0);

    /// <summary>Comes to rest where it is.</summary>
    public void Halt() => (Velocity, Spin, _climbSeconds) = (default, default, 0);

    /// <summary>Allows it one more look for a step.</summary>
    public void SeekStep() => _stepSought = false;

    /// <summary>Pushes it for a while, at a height above its centre: the higher, the more the push also turns it.</summary>
    /// <param name="acceleration">The push, in cm/s².</param>
    /// <param name="up">Which way is up from the ground.</param>
    /// <param name="height">The height, in centimetres.</param>
    /// <param name="seconds">For how long.</param>
    public void Push(Double3 acceleration, Double3 up, double height, double seconds)
    {
        Velocity += acceleration * seconds;
        Spin += Double3.Cross(up, acceleration) * (height * seconds / (Solid * _radius * _radius));
    }

    /// <summary>How its surface moves on one side because it spins, in cm/s.</summary>
    /// <param name="side">The side, seen from its centre (unit length).</param>
    /// <returns>The speed.</returns>
    public Double3 Surface(Double3 side) => Double3.Cross(Spin, side * _radius);

    /// <summary>Spins it as much as a push on its surface does that changes its velocity by so much.</summary>
    /// <param name="side">The side pushed, seen from its centre (unit length).</param>
    /// <param name="change">That change of its velocity, in cm/s.</param>
    public void Rub(Double3 side, Double3 change) => Spin += Double3.Cross(side, change) * (1 / (Solid * _radius));

    /// <summary>Drives it for a while: pushes it on and turns it about its axle as much as that rolls it, so it needs no friction for it.</summary>
    /// <param name="acceleration">The push, in cm/s².</param>
    /// <param name="axle">The same push along the axle instead.</param>
    /// <param name="seconds">For how long.</param>
    public void Drive(Double3 acceleration, Double3 axle, double seconds)
    {
        Velocity += acceleration * seconds;
        Spin += axle * (seconds / _radius);
    }

    /// <summary>Turns it on the spot, whatever its spin.</summary>
    /// <param name="spin">The spin, in radians per second.</param>
    /// <param name="seconds">For how long.</param>
    public void Turn(Double3 spin, double seconds) => Rotation = Turned(Rotation, spin, seconds);

    /// <summary>Moves it aside, as far as the map lets it.</summary>
    /// <param name="move">Which way and how far, in centimetres.</param>
    /// <returns>How far it moved.</returns>
    public Double3 Shift(Double3 move)
    {
        Double3 swept = Swept(move);
        At += swept;
        return swept;
    }

    /// <summary>Moves it on by a step.</summary>
    /// <param name="seconds">Length of the step.</param>
    public void Step(double seconds)
    {
        (Touching, Wall) = (false, default);
        _sinceFloor += seconds;
        _climbSeconds = Math.Max(0, _climbSeconds - seconds);
        double kept = 1 - (_profile.LinearDamping * seconds);
        Velocity = (Velocity - (ArcHoverMath.Up * (Gravity * seconds))) * kept;
        if (!OnGround)
        {
            Spin *= 1 - (_profile.AngularDamping * seconds);
        }

        if (_ground.Exists)
        {
            Slide(seconds);
        }
        else
        {
            Meet(ArcHoverMath.Up);
            At += (Velocity with { Z = 0 }) * seconds;
        }

        // First about its axle, then the axle itself: at speed it rolls so far in a step that one turn for both would tip it over.
        Double3 axle = Axle;
        double rolling = Double3.Dot(Spin, axle);
        Double3 swing = Spin - (axle * rolling);
        Rotation = Turned(Turned(Rotation, axle * rolling, seconds), swing, seconds);
        if (Steered)
        {
            Spin = swing + (Axle * rolling);
        }
    }

    /// <summary>A rotation after spinning for a while.</summary>
    /// <param name="rotation">The rotation.</param>
    /// <param name="spin">The spin, in radians per second.</param>
    /// <param name="seconds">For how long.</param>
    public static Quaternion Turned(Quaternion rotation, Double3 spin, double seconds)
    {
        double rate = spin.Length();
        if (rate * seconds < 1e-12)
        {
            return rotation;
        }

        (double sin, double cos) = Math.SinCos(rate * seconds / 2);
        Double3 axis = spin * (sin / rate);
        return ArcHoverMath.Normalize(ArcHoverMath.Multiply(new Quaternion(axis.X, axis.Y, axis.Z, cos), rotation));
    }

    // Moves it along its velocity, which what it meets changes.
    private void Slide(double seconds)
    {
        Double3 motion = Velocity;
        for (int pass = 0; pass < SlidePasses && seconds > 0; pass++)
        {
            Double3 move = motion * seconds;
            double length = move.Length();
            if (length < 1e-6)
            {
                return;
            }

            if (_ground.Sweep(At, move) is not { } hit)
            {
                At += move;
                EndClimb();
                return;
            }

            Touching = true;
            Double3 normal = Double3.From(hit.Normal);
            // The gap is kept off the surface, not back along the way: a move that only grazes it would end too close to go on.
            double share = hit.StartPenetrating ? 0 : Math.Clamp(hit.Distance / length, 0, 1);
            At += (move * share) + (normal * (hit.StartPenetrating ? hit.PenetrationDepth + Gap : Gap));
            seconds *= 1 - share;

            if (Climbs(hit, normal))
            {
                // It goes up along the edge and keeps the speed it goes on with on top.
                motion -= normal * Math.Min(0, Double3.Dot(motion, normal));
                continue;
            }

            Meet(normal);
            motion = Velocity;
        }
    }

    // What a surface does to its velocity and spin.
    private void Meet(Double3 normal)
    {
        double into = -Double3.Dot(Velocity, normal);
        bool floor = normal.Z >= _ground.LeastFloorNormal;
        if (!floor && ArcHoverMath.SafeNormal2D(normal) is var wall && wall != default)
        {
            Wall = wall;
        }

        if (into <= 0)
        {
            return;
        }

        bool bounces = into > BounceSpeed && _profile.Bounciness > 0;
        double press = into * (bounces ? 1 + _profile.Bounciness : 1);
        Velocity += normal * press;
        if (floor && !bounces)
        {
            (Floor, _sinceFloor) = (normal, 0);
        }

        // Friction works against the sliding of the point it touches with, at most until that rolls.
        Double3 slip = Velocity - (Double3.Cross(Spin, normal) * _radius);
        slip -= normal * Double3.Dot(slip, normal);
        double sliding = slip.Length();
        if (sliding < 1e-9)
        {
            return;
        }

        double most = press * _profile.Wheel.Friction * (floor ? 1 : WallFriction);
        Double3 grip = slip * (-Math.Min(most, sliding * Solid / (1 + Solid)) / sliding);
        Velocity += grip;
        Spin -= Double3.Cross(normal, grip) * (1 / (Solid * _radius));
    }

    // Whether what it met is the edge of a step it goes up: then it gets the lift for it.
    private bool Climbs(CollisionHit hit, Double3 normal)
    {
        if (_climbSeconds > 0)
        {
            return normal.Z < StepEdge && Double3.Dot(normal, Velocity with { Z = 0 }) < 0;
        }

        if (!Driven || !OnGround || Rise(hit, normal) is not { } rise)
        {
            return false;
        }

        Velocity = (Velocity with { Z = 0 }) * StepSpeedKept;
        Velocity = Velocity with { Z = Math.Sqrt(2 * Gravity * (rise + StepMargin)) };
        (_top, _climbSeconds) = (At.Z + rise, StepSeconds);
        return true;
    }

    // Up on the step, it rolls on.
    private void EndClimb()
    {
        if (_climbSeconds <= 0 || At.Z < _top)
        {
            return;
        }

        _climbSeconds = 0;
        Velocity = Velocity with { Z = Math.Min(Velocity.Z, StepTopSpeed) };
    }

    // How far it has to rise to roll onto the step it ran into, or null when it cannot or it is no step but a slope: the
    // ball, lifted by the highest step it can take, must have room above the edge and ground to stand on there.
    private double? Rise(CollisionHit hit, Double3 normal)
    {
        Double3 toward = -ArcHoverMath.SafeNormal2D(normal);
        if (_stepSought || toward == default || Double3.Dot(Velocity, toward) <= 0)
        {
            return null;
        }

        bool floorlike = normal.Z >= _ground.LeastFloorNormal;
        if (floorlike && Double3.Dot(Velocity, normal) > -StepTurn * Velocity.Length())
        {
            return null;
        }

        _stepSought = true;
        Double3 top = At + Swept(ArcHoverMath.Up * _profile.StepHeight);
        Double3 over = toward * (Double3.Dot(Double3.From(hit.Point) - At, toward) + StepInset);
        if (_ground.Sweep(top, over) is not null)
        {
            return null;
        }

        top += over;
        if (_ground.Sweep(top, ArcHoverMath.Up * -(top.Z - At.Z)) is not { StartPenetrating: false } floor)
        {
            return null;
        }

        Double3 onto = top with { Z = top.Z - Math.Max(0, floor.Distance - Gap) };
        bool slope = floorlike && Double3.Dot(Double3.From(floor.Normal), normal) > SameSlope;
        if (slope || (floor.Normal.Z < _ground.LeastFloorNormal && _ground.FloorBelow(onto, _radius + _profile.StepHeight) is null))
        {
            return null;
        }

        double rise = onto.Z - At.Z;
        return rise > Gap ? rise : null;
    }

    // How much of a move the map lets it make. Already in something, it can go out of it and along it, but no deeper.
    private Double3 Swept(Double3 move)
    {
        if (_ground.Sweep(At, move) is not { } hit)
        {
            return move;
        }

        Double3 normal = Double3.From(hit.Normal);
        return hit.StartPenetrating ? move - (normal * Math.Min(0, Double3.Dot(move, normal))) : move * (Math.Max(0, hit.Distance - Gap) / move.Length());
    }
}
