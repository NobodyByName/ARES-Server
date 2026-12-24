using Ares.Common.Game.Enemies;
using Ares.Raid.World.Collision;
using Ares.Structs.Core.Geometry;

namespace Ares.Raid.World.Enemies.Movement;

/// <summary>What a rolling ARC wants to do in a step (<see cref="ArcRoller"/>).</summary>
/// <param name="Way">Which way it wants to go (level, unit length), or zero to brake and hold.</param>
/// <param name="Speed">How fast on level ground, in cm/s.</param>
/// <param name="Acceleration">Fastest it speeds up, in cm/s².</param>
/// <param name="Braking">Fastest it slows down, in cm/s².</param>
/// <param name="Facing">The heading it turns to on the spot while it holds, in radians, or null to keep its heading.</param>
public readonly record struct ArcRollerDrive(Vector3D Way, double Speed, double Acceleration, double Braking, double? Facing = null)
{
    /// <summary>Whether it wants to move.</summary>
    public bool Moves => Way != default && Speed > 0;

    /// <summary>Brakes and holds.</summary>
    /// <param name="braking">Fastest it slows down, in cm/s².</param>
    /// <param name="facing">The heading it turns to, in radians, or null to keep its heading.</param>
    public static ArcRollerDrive Hold(double braking, double? facing = null) => new(default, 0, 0, braking, facing);
}

/// <summary>
/// The body of an ARC that is a ball (<see cref="ArcRollingProfile"/>), run in fixed steps: a rigid body
/// (<see cref="ArcWheel"/>) that is driven like a wheel. It rolls about one axle, which is turned toward where it wants to
/// go, pushed along its heading, and kept level with the ground it is on (<see cref="ArcWheelProfile"/>); curves, leaning,
/// skidding and hops follow from that. To set off the other way it brakes straight ahead first and then rolls the other way
/// about the same axle, its head going over the top (<see cref="ArcRollingHeadProfile"/>). It can leap
/// (<see cref="Leap"/>). A hit or a shove changes its velocity at once, and a hard one leaves it tumbling freely for a
/// moment (<see cref="ArcRollingProfile.KnockSeconds"/>). Once it lies still and wants nothing it sleeps
/// (<see cref="Asleep"/>), which asks nothing of the map until something moves it. Its pose lags one step behind, so that
/// poses read at any times follow it evenly.
/// </summary>
public sealed class ArcRoller : IArcPushable
{
    /// <summary>Length of a step, in seconds.</summary>
    public const double StepSeconds = 1.0 / 30;

    private const double ToDegrees = 180 / Math.PI;

    // The body moves in this many smaller steps per step.
    private const int Substeps = 4;
    private const double SubstepSeconds = StepSeconds / Substeps;

    // Most steps one advance runs, so a stalled server does not spend the next tick catching up.
    private const int MaxStepsPerAdvance = 90;

    // It aims to be turned to its way within this long, and its turning answers this slowly (seconds).
    private const double TurnSeconds = 0.12;
    private const double TurnLag = 0.02;

    // It makes up for sliding sideways, or for going too fast, within this long (seconds).
    private const double SlipSeconds = 0.1;
    private const double BrakeSeconds = 0.05;

    // What its drive adds up fades by this share per second, faster once it is too fast, and adds up slower the farther its
    // speed is above this (cm/s).
    private const double EffortLoss = 0.2;
    private const double EffortLetGo = 5;
    private const double EffortSpeed = 100;

    // Stopping, it swings about its place as if it braked no harder than this (cm/s²). It begins to at the speed where its
    // damping alone takes this share of that, and has settled within this distance (centimetres).
    private const double SwingBraking = 700;
    private const double SwingShare = 0.65;
    private const double SwingSettled = 0.5;

    // Rolling on to one of its sides, it goes no faster than this share of the speed it begins to swing at.
    private const double SideShare = 0.8;

    // The ground it balances on is evened out over this long (seconds).
    private const double FloorSeconds = 0.08;

    // Off the ground its drive still works this close above it (centimetres).
    private const double DriveReach = 100;

    // It leans on a wall for this long (seconds) after it ran into it, and then this share of its push into it goes.
    private const double WallSeconds = 0.17;
    private const double WallShare = 0.95;

    // It leaves the ground when it is pushed up faster than this (cm/s).
    private const double LiftSpeed = 50;

    // Share of its spin it keeps per step of a leap, and the most of the speed it takes off with that jolts its ring (cm/s).
    private const double LeapSpinKept = 0.6;
    private const double LeapJolt = 120;

    // A ground normal whose upward part is less than this is tilted: it is on a slope or an edge. An edge holds it no
    // longer when nothing it can roll on is this far (centimetres) below it.
    private const double Level = 0.9999;
    private const double EdgeReach = 4;

    // Without wanting to move, it comes to rest once it is this slow (cm/s) and this upright (radians), or once it has stayed
    // this close (centimetres) to a place for this long (seconds): wedged between things that hold it up. It stops for good
    // after falling for this long, out of the map.
    private const double RestSpeed = 3;
    private const double RestLean = 0.03;
    private const double RestDistance = 1;
    private const double RestSeconds = 0.5;
    private const double MaxFallSeconds = 10;

    private static readonly double s_leapSpinKept = Math.Pow(LeapSpinKept, 1.0 / Substeps);

    private readonly ArcRollingProfile _profile;
    private readonly ArcWheelProfile _handling;
    private readonly double _flipAngle;
    private readonly double _looseLean;
    private readonly ArcRollerHead _head;
    private readonly ArcWheel _body;

    private double? _clock;
    private double _now;
    private double _time;
    private double _knockedUntil = double.NegativeInfinity;
    private State _previous;

    // Which end of its axle is on the side of its Y axis when it goes along its heading: 1 or -1.
    private double _end = 1;

    // Whether it leapt and has not set off again since.
    private bool _leapt;

    // Whether it is braking to turn right around.
    private bool _turningBack;

    // The push its drive has added up while it was short of its speed, in cm/s².
    private double _effort;

    // Whether it drove since it last lay still, so that it swings when it stops, and how far along its heading it is past
    // where it means to stop, in centimetres.
    private bool _drove;
    private double _swing;

    // Whether it has chosen the side it comes to rest on since it began to stop.
    private bool _sided;

    // The way up it balances to: the normal of the ground, evened out.
    private Double3 _up = ArcHoverMath.Up;

    // Whether it is on an edge with nothing below its centre.
    private bool _edge;

    // The wall it last ran into (its level normal), and when.
    private Double3 _wall;
    private double _wallAt = double.NegativeInfinity;

    private Double3 _stillAt;
    private double _stillSeconds;
    private double _fallSeconds;
    private int _stepsAdvanced;

    /// <summary>Places a ball; it drops to the ground below it.</summary>
    /// <param name="profile">How it rolls.</param>
    /// <param name="location">Its centre, in world centimetres.</param>
    /// <param name="yaw">Its heading, in radians.</param>
    /// <param name="collision">The map's collision, or null to roll on a plane at its height with nothing in its way.</param>
    /// <param name="clock">Raid clock now, in seconds, or null to take the time of the first advance.</param>
    public ArcRoller(ArcRollingProfile profile, Vector3D location, double yaw, CollisionWorld? collision, double? clock = null)
    {
        ArgumentNullException.ThrowIfNull(profile);
        (_profile, _handling, Radius) = (profile, profile.Wheel, profile.BodyRadius);
        (_flipAngle, _looseLean) = (profile.Head.FlipAngle / ToDegrees, profile.Wheel.LooseLean / ToDegrees);
        _head = new ArcRollerHead(profile.Head, yaw, StepSeconds);
        Ground = new ArcRollerGround(profile, collision);
        _body = new ArcWheel(profile, Ground, Double3.From(location), ArcHoverMath.FromRotator(new Rotator(0, yaw * ToDegrees, 0)));
        (Heading, _stillAt) = (yaw, _body.At);
        (_clock, _now, _time) = (clock, clock ?? 0, clock ?? 0);
        _previous = Now;
    }

    /// <summary>
    /// Where it is, how it moves and how it spins at the time of its last advance. The pose's heading is the way it travels
    /// or looks, which does not spin with the ball, and its pitch and roll are zero; how the ball itself is turned is
    /// <see cref="Rotation"/>.
    /// </summary>
    public ArcPose Pose
    {
        get
        {
            double share = Share;
            Double3 at = _previous.At + ((_body.At - _previous.At) * share);
            Double3 velocity = _previous.Velocity + ((_body.Velocity - _previous.Velocity) * share);
            Double3 spin = _previous.Spin + ((_body.Spin - _previous.Spin) * share);
            double turn = Math.IEEERemainder(Heading - _previous.Facing, 2 * Math.PI);
            return new ArcPose(at.ToVector3D(), velocity.ToVector3D(), Math.IEEERemainder(_previous.Facing + (turn * share), 2 * Math.PI), 0, false,
                AngularVelocity: spin.ToVector3D());
        }
    }

    /// <summary>How the ball is turned at the time of its last advance: its whole rolling rotation, a unit quaternion.</summary>
    public Quaternion Rotation => Between(_previous.Rotation, _body.Rotation, _body.Spin, Share);

    /// <summary>How its head is turned at the time of its last advance: a world rotation, in degrees.</summary>
    public Rotator Head => _head.Rotation(Share);

    /// <summary>How it spins at the time of its last advance, in world space, in radians per second.</summary>
    public Vector3D AngularVelocity => Pose.AngularVelocity;

    /// <summary>The ball's radius, in centimetres.</summary>
    public double Radius { get; }

    /// <summary>What points up, in the ball's own axes, on each side it comes to rest on (unit vectors across its axle); empty to rest however it lies.</summary>
    internal IReadOnlyList<Double3> RestsOn { get; set; } = [];

    /// <summary>Whether it is on ground that carries it.</summary>
    public bool OnGround => _body.OnGround;

    /// <summary>Whether it is in the air after a <see cref="Leap"/>.</summary>
    public bool Leaping { get; private set; }

    /// <summary>Whether it has come to a stop on the ground.</summary>
    public bool Stopped => Asleep || (OnGround && _body.Velocity.LengthSquared() < 1 && Math.Abs(_swing) < SwingSettled);

    /// <summary>Whether its pose, which lags a step behind, lies still too.</summary>
    public bool Rests => Asleep && _previous == Now;

    /// <summary>Whether it lies still, asking nothing of the map, until it wants to move or something pushes it.</summary>
    public bool Asleep { get; private set; }

    /// <summary>Whether it fell out of the map; it then stays where it is.</summary>
    public bool Lost { get; private set; }

    /// <summary>Hits it has taken.</summary>
    public int Hits { get; private set; }

    /// <summary>The ball's centre after its last step (a step ahead of its pose), in world centimetres.</summary>
    public Vector3D Location => _body.At.ToVector3D();

    /// <summary>Its velocity after its last step, in cm/s.</summary>
    public Vector3D Velocity => _body.Velocity.ToVector3D();

    /// <summary>Its heading after its last step, in radians.</summary>
    public double Heading { get; private set; }

    /// <summary>How far its axle is tilted from level after its last step, in radians: positive turns it about its heading from the world's Y toward its Z.</summary>
    public double Lean => Math.Asin(Math.Clamp(Axle.Z, -1, 1));

    /// <summary>How many times it and what drives it have asked the map anything: what it costs.</summary>
    public long MapQueries => Ground.Queries;

    /// <summary>The map as it meets it.</summary>
    internal ArcRollerGround Ground { get; }

    /// <summary>The ball's centre after its last step, in world centimetres.</summary>
    internal Double3 Center => _body.At;

    /// <summary>The normal of the ground it is on, or was on last.</summary>
    internal Double3 Floor => _body.Floor;

    /// <summary>Its speed after its last step, in cm/s.</summary>
    internal double Speed => _body.Velocity.Length();

    Double3 IArcPushable.Center => _body.At;

    Double3 IArcPushable.Motion => _body.Velocity;

    private double Share => _clock is { } clock ? Math.Clamp((_now - clock) / StepSeconds, 0, 1) : 1;

    private State Now => new(_body.At, _body.Velocity, _body.Rotation, _body.Spin, Heading);

    // The axle it rolls about, in world space: a quarter turn from its heading.
    private Double3 Axle => _body.Axle * _end;

    /// <summary>
    /// A hit: an impulse at once, after which it tumbles freely for a moment and then steers on. It wakes a ball that lies still.
    /// </summary>
    /// <param name="direction">The way the hit pushes (any length).</param>
    /// <param name="impulse">The impulse, in kg·cm/s (<see cref="ArcRollingProfile.HitImpulse"/>).</param>
    /// <returns>False when the hit has no direction or no impulse and so does nothing.</returns>
    public bool Hit(Vector3D direction, double impulse)
    {
        Double3 along = ArcHoverMath.SafeNormal(Double3.From(direction));
        if (along == default || !(impulse > 0) || !double.IsFinite(impulse) || Lost)
        {
            return false;
        }

        Shove(along * (impulse / _profile.Mass), true);
        Hits++;
        return true;
    }

    /// <summary>
    /// Leaps off the ground toward a place, whatever its speed was. It leaps along the slope it is on, so it clears that the
    /// same uphill. Just off the ground after a bump it leaps too, only as much higher as it would get from the ground.
    /// </summary>
    /// <param name="toward">The place, in world centimetres; how far it gets depends on the speeds alone.</param>
    /// <param name="forwardSpeed">Speed along the ground it leaps with, in cm/s.</param>
    /// <param name="upSpeed">Upward speed it leaps with, in cm/s.</param>
    /// <returns>False when it is higher off the ground than it leaps, or leaping already, and so stays as it is.</returns>
    public bool Leap(Vector3D toward, double forwardSpeed, double upSpeed)
    {
        if (Leaping || !Ground.Exists || Lost)
        {
            return false;
        }

        (double height, Double3 floor) = (0, _body.Floor);
        if (!OnGround)
        {
            double most = upSpeed * upSpeed / (2 * ArcWheel.Gravity);
            if (Ground.Sweep(_body.At, ArcHoverMath.Up * -most) is not { } below || below.Normal.Z < Ground.LeastFloorNormal)
            {
                return false;
            }

            (height, floor) = (Math.Min(below.Distance, most), Double3.From(below.Normal));
        }

        double up = Math.Sqrt((upSpeed * upSpeed) - (2 * ArcWheel.Gravity * height));
        Double3 before = _body.Velocity;
        _body.Velocity = (Along(ArcHoverMath.SafeNormal2D(Double3.From(toward) - _body.At), floor) * forwardSpeed) + (ArcHoverMath.Up * up);
        _body.TakeOff();
        (Asleep, Leaping, _leapt, _edge) = (false, true, true, false);
        Double3 change = (_body.Velocity - before) with { Z = 0 };
        _head.Jolt(change * Math.Min(1, LeapJolt / Math.Max(change.Length(), 1)));
        return true;
    }

    /// <summary>Runs into someone who does not budge: it is moved out of them and loses its speed into them, so it drops at their feet.</summary>
    /// <param name="way">The way out of them (unit).</param>
    /// <param name="depth">How far it is inside them, in centimetres.</param>
    public void Strike(Vector3D way, double depth)
    {
        Double3 normal = Double3.From(way);
        _ = Aside(normal * depth);
        double into = -Double3.Dot(_body.Velocity, normal);
        if (into <= 0)
        {
            return;
        }

        _body.Velocity += normal * into;
        _head.Jolt(normal * into);
    }

    /// <summary>Changes its velocity at once.</summary>
    /// <param name="change">The change, in cm/s.</param>
    /// <param name="knocked">Whether it then tumbles freely for a moment, as after a hit.</param>
    public void Push(Vector3D change, bool knocked) => Shove(Double3.From(change), knocked);

    void IArcPushable.Push(Double3 change, bool knocked) => Shove(change, knocked);

    double IArcPushable.Friction => _handling.Friction;

    Double3 IArcPushable.Surface(Double3 side) => _body.Surface(side);

    void IArcPushable.Rub(Double3 side, Double3 change)
    {
        Shove(change, false);
        _body.Rub(side, change);
    }

    /// <summary>Moves it aside, as far as the map lets it.</summary>
    /// <param name="by">Which way and how far, in centimetres.</param>
    /// <returns>How far it moved.</returns>
    public Vector3D Shift(Vector3D by) => Aside(Double3.From(by)).ToVector3D();

    Double3 IArcPushable.Shift(Double3 by) => Aside(by);

    private Double3 Aside(Double3 by)
    {
        Double3 move = by.LengthSquared() > 0 ? _body.Shift(by) : default;
        // Of several steps in one advance none but the last is clear of the other ARCs, so the one before moves too.
        if (_stepsAdvanced != 1)
        {
            _previous = _previous with { At = _previous.At + move };
        }

        Asleep = Asleep && move == default;
        return move;
    }

    /// <summary>Goes on from a time on the raid clock as if none had passed since its last advance.</summary>
    /// <param name="now">Raid clock, in seconds.</param>
    public void Wake(double now) => _clock = now;

    /// <summary>Moves it on to a time on the raid clock; without a clock, the first call only sets it.</summary>
    /// <param name="now">Raid clock, in seconds.</param>
    /// <param name="driver">What it wants to do in the step that ends at a time on the raid clock, or null to brake and hold.</param>
    public void Advance(double now, Func<double, ArcRollerDrive>? driver)
    {
        (_now, _stepsAdvanced) = (now, 0);
        double clock = _clock ?? now;
        while (clock + StepSeconds <= now + 1e-9)
        {
            if (_stepsAdvanced == MaxStepsPerAdvance)
            {
                clock = now;
                break;
            }

            clock += StepSeconds;
            _time = clock;
            _stepsAdvanced++;
            Step(driver?.Invoke(clock) ?? ArcRollerDrive.Hold(_profile.StopBraking));
        }

        _clock = clock;
    }

    private void Shove(Double3 change, bool knocked)
    {
        if (Lost || change == default)
        {
            return;
        }

        Asleep = false;
        _body.Velocity += change;
        if (OnGround && Ground.Exists && Double3.Dot(_body.Velocity, _body.Floor) > LiftSpeed)
        {
            _body.TakeOff();
        }

        if (!knocked)
        {
            return;
        }

        _knockedUntil = _time + _profile.KnockSeconds;
        _head.Jolt(change);
    }

    /// <summary>Wakes it up in the air, when it slept on placed bodies that are gone.</summary>
    /// <param name="gone">The bodies, by index in the map's placements.</param>
    /// <returns>Whether it falls.</returns>
    public bool DropFrom(IReadOnlyList<int> gone)
    {
        if (Lost || !Asleep || !Ground.LayOn(gone, _body.At))
        {
            return false;
        }

        Asleep = false;
        _body.TakeOff();
        return true;
    }

    private void Step(ArcRollerDrive drive)
    {
        _previous = Now;
        drive = AlongWall(drive);
        bool knocked = _time < _knockedUntil;
        if (!knocked)
        {
            TurnBack(drive);
        }

        // After a leap the ring stays as it was tipped until the ball sets off again.
        _leapt &= Leaping || !drive.Moves;
        bool loose = knocked || _leapt;
        if (Lost || (Asleep && !drive.Moves))
        {
            TurnAtRest(drive);
            _head.Step(Heading, Lean, 0, 0, loose);
            return;
        }

        Double3 before = _body.Velocity;
        Asleep = false;
        _edge = OnEdge(drive);
        bool drives = !knocked && !Leaping && (OnGround || (drive.Moves && Ground.FloorBelow(_body.At, Radius + DriveReach) is not null));
        (_body.Steered, _body.Driven) = (!knocked, drives && drive.Moves);
        _body.SeekStep();
        bool touching = false;
        for (int substep = 0; substep < Substeps; substep++)
        {
            if (!knocked)
            {
                Steer(drive, drives);
            }

            if (Leaping)
            {
                _body.Spin *= s_leapSpinKept;
            }

            _body.Step(SubstepSeconds);
            touching |= _body.Touching;
            if (_body.Wall != default)
            {
                (_wall, _wallAt) = (_body.Wall, _time);
            }

            Leaping &= !OnGround;
            double even = Math.Min(1, SubstepSeconds / FloorSeconds);
            _up = ArcHoverMath.SafeNormal(_up + (((OnGround ? _body.Floor : ArcHoverMath.Up) - _up) * even));
        }

        _fallSeconds = OnGround || touching ? 0 : _fallSeconds + StepSeconds;
        if (loose)
        {
            _head.Jolt((_body.Velocity - before) with { Z = 0 });
        }

        _head.Step(Heading, Lean, (_body.Velocity.X * Math.Cos(Heading)) + (_body.Velocity.Y * Math.Sin(Heading)), _body.Velocity.Z, loose);
        Settle(drive);
    }

    // Falls asleep once it lies still without wanting to move, or has fallen out of the map.
    private void Settle(ArcRollerDrive drive)
    {
        Lost = _fallSeconds >= MaxFallSeconds;
        if (drive.Moves || (_body.At - _stillAt).LengthSquared() > RestDistance * RestDistance)
        {
            (_stillAt, _stillSeconds) = (_body.At, 0);
        }
        else
        {
            _stillSeconds += StepSeconds;
        }

        Double3 along = _body.Velocity - (_body.Floor * Double3.Dot(_body.Velocity, _body.Floor));
        bool stands = OnGround && along.Length() < RestSpeed && Math.Abs(_swing) < SwingSettled && Math.Abs(Double3.Dot(Axle, _up)) < RestLean && !OnEdge(drive);
        if (!Lost && (drive.Moves || (!stands && _stillSeconds < RestSeconds)))
        {
            return;
        }

        _body.Halt();
        (_stillSeconds, _fallSeconds, _swing, _sided, _drove, Asleep) = (0, 0, 0, false, false, true);
    }

    // Which heading it wants, or null to keep the one it has.
    private static double? Wanted(ArcRollerDrive drive) => drive.Moves ? Math.Atan2(drive.Way.Y, drive.Way.X) : drive.Facing;

    // To go or look too far around it keeps its heading while it brakes, and then goes the other way about the same axle.
    private void TurnBack(ArcRollerDrive drive)
    {
        _turningBack = Wanted(drive) is { } wanted && Math.Abs(Math.IEEERemainder(wanted - Heading, 2 * Math.PI)) > _flipAngle;
        if (!_turningBack || Speed > _profile.Head.FlipSpeed)
        {
            return;
        }

        (Heading, _end, _turningBack) = (Math.IEEERemainder(Heading + Math.PI, 2 * Math.PI), -_end, false);
        _head.TurnOver();
    }

    // How fast it turns: toward the heading it wants, no faster than its grip allows at its speed. Holding, it turns only a
    // little on the spot.
    private double TurnRate(ArcRollerDrive drive)
    {
        if (_turningBack || Wanted(drive) is not { } wanted)
        {
            return 0;
        }

        double off = Math.IEEERemainder(wanted - Heading, 2 * Math.PI);
        if (!drive.Moves && Math.Abs(off) * ToDegrees > _handling.SpotTurnAngle)
        {
            return 0;
        }

        double most = Math.Min(_profile.TurnRate, _profile.Grip / Math.Max(1, Speed));
        return Math.Clamp(off / TurnSeconds, -most, most);
    }

    // Turns on the spot while it asks nothing of the map.
    private void TurnAtRest(ArcRollerDrive drive)
    {
        double rate = Lost ? 0 : TurnRate(drive);
        _body.Spin = ArcHoverMath.Up * rate;
        _body.Turn(_body.Spin, StepSeconds);
        Heading = Math.IEEERemainder(Heading + (rate * StepSeconds), 2 * Math.PI);
    }

    // What turns, balances and drives it in a small step.
    private void Steer(ArcRollerDrive drive, bool drives)
    {
        Double3 axle = Axle;
        Double3 ahead = ArcHoverMath.SafeNormal(Double3.Cross(axle, _up));
        if (ahead == default)
        {
            // Its axle stands upright: it comes down the way it faced.
            (double sin, double cos) = Math.SinCos(Heading);
            ahead = Along(new Double3(cos, sin, 0), _up);
        }

        Heading = Math.Atan2(ahead.Y, ahead.X);
        Double3 side = Double3.Cross(_up, ahead);

        // Its spin is its rolling about the axle, its turning, and its tipping over sideways.
        Double3 raised = Double3.Cross(ahead, axle);
        double rolling = Double3.Dot(_body.Spin, axle);
        double turn = Double3.Dot(_body.Spin, raised);
        double tipping = Double3.Dot(_body.Spin, ahead);
        if (drives)
        {
            turn += (TurnRate(drive) - turn) * Math.Min(1, SubstepSeconds / TurnLag);
        }

        double lean = Math.Asin(Math.Clamp(Double3.Dot(axle, _up), -1, 1));
        double loose = drive.Moves ? Math.Clamp(lean, -_looseLean, _looseLean) : 0;
        double upright = Math.Clamp((loose - lean) / _handling.BalanceSeconds, -_handling.BalanceRate, _handling.BalanceRate) - (loose / _handling.LooseSeconds);
        tipping += (upright - tipping) * Math.Min(1, SubstepSeconds / _handling.BalanceLag);

        _body.Spin = (raised * turn) + (ahead * tipping) + (axle * rolling);
        if (!drives || !drive.Moves || _turningBack)
        {
            _effort = 0;
        }

        if (!drives || drive.Moves)
        {
            (_swing, _sided) = (0, false);
            _drove |= drive.Moves;
        }

        if (!drives || (_edge && !drive.Moves))
        {
            return;
        }

        double speed = Double3.Dot(_body.Velocity, ahead);
        double slope = -ArcWheel.Gravity * ahead.Z;
        double push = drive.Moves ? Driven(drive, speed, ahead) - (_handling.SlopeAssist * slope) : Held(drive, speed, ahead) - (OnGround ? slope : 0);
        _body.Drive(ahead * push, axle * push, SubstepSeconds);
        double aside = (speed * turn) - (Double3.Dot(_body.Velocity, side) / SlipSeconds);
        _body.Push(side * Math.Clamp(aside, -_profile.Grip, _profile.Grip), _up, _handling.PushHeight, SubstepSeconds);
        if (OnGround)
        {
            // A wheel does not roll sideways down a slope.
            _body.Push(side * Math.Clamp(ArcWheel.Gravity * side.Z, -_profile.Grip, _profile.Grip), _up, 0, SubstepSeconds);
        }
    }

    // How hard it brakes. Its last bit of speed carries it a little past where it means to stop, and it rolls back there. One
    // that rests on its sides means to stop where it lies on the nearest of them, and rolls on or back to there.
    private double Held(ArcRollerDrive drive, double speed, Double3 ahead)
    {
        double spring = _handling.StopSpring;
        if (spring <= 0 || !_drove)
        {
            return -Math.Clamp(speed / SubstepSeconds, -drive.Braking, drive.Braking);
        }

        double braking = Math.Min(drive.Braking, SwingBraking);
        double slow = SwingShare * braking / _handling.StopDamping;
        if (Math.Abs(speed) > slow)
        {
            (_swing, _sided) = (Math.Sign(speed) * (1 - SwingShare) * braking / spring, false);
            return -Math.Clamp((Math.Abs(speed) - slow) / SubstepSeconds, braking, drive.Braking) * Math.Sign(speed);
        }

        if (!_sided && RestsOn.Count > 0)
        {
            (_swing, _sided) = (-ToSide(-_swing, ahead), true);
        }

        // Far from there it goes no faster than it began to swing at.
        double most = SideShare * SwingShare * braking / spring;
        double push = (-_handling.StopDamping * speed) - (spring * (_sided ? Math.Clamp(_swing, -most, most) : _swing));
        _swing += speed * SubstepSeconds;
        return Math.Clamp(push, -drive.Braking, drive.Braking);
    }

    // How far ahead it lies on one of its sides, in centimetres: the one nearest to where it would stop.
    private double ToSide(double stop, Double3 ahead)
    {
        double best = stop;
        double nearest = double.PositiveInfinity;
        foreach (Double3 side in RestsOn)
        {
            Double3 up = ArcHoverMath.Rotate(_body.Rotation, side);
            double tipped = Math.Atan2(Double3.Dot(up, ahead), Double3.Dot(up, _up));
            double off = Math.IEEERemainder((stop / Radius) + tipped, 2 * Math.PI);
            if (Math.Abs(off) < nearest)
            {
                (nearest, best) = (Math.Abs(off), stop - (off * Radius));
            }
        }

        return best;
    }

    // How hard it is driven along its heading: harder the farther it is from the speed it wants, which is less while it does
    // not face its way yet and on a slope.
    private double Driven(ArcRollerDrive drive, double speed, Double3 ahead)
    {
        Double3 way = Double3.From(drive.Way);
        double off = Math.Acos(Math.Clamp(Double3.Dot(ArcHoverMath.SafeNormal2D(ahead), way), -1, 1)) * ToDegrees;
        double wanted = _turningBack ? 0 : drive.Speed;
        wanted *= 1 - Math.Clamp((off - _handling.SlowAngle) / (_profile.Head.FlipAngle - _handling.SlowAngle), 0, 1);
        wanted *= _profile.SlopeFactor(Math.Asin(Math.Clamp(ahead.Z, -1, 1)) * ToDegrees);
        double missing = wanted - speed;
        double push = (missing >= 0 ? missing * _handling.DriveGain : missing / BrakeSeconds) + _effort;
        if (push > -drive.Braking && push < drive.Acceleration)
        {
            AddEffort(missing, speed);
        }

        return Math.Clamp(push, -drive.Braking, drive.Acceleration);
    }

    // What it is still short of adds up, which carries it up slopes; once it is fast enough it lets go.
    private void AddEffort(double missing, double speed)
    {
        double gain = _handling.EffortGain / Math.Max(1, Math.Abs(speed) / EffortSpeed);
        double loss = missing < 0 && _effort > 0 ? EffortLetGo : EffortLoss;
        _effort += ((missing * gain) - (_effort * loss)) * SubstepSeconds;
    }

    // Along the wall it leans on, keeping just a little of its push into it.
    private ArcRollerDrive AlongWall(ArcRollerDrive drive)
    {
        Double3 way = Double3.From(drive.Way);
        double away = Double3.Dot(way, _wall);
        if (!drive.Moves || _time - _wallAt > WallSeconds || away >= 0)
        {
            return drive;
        }

        way -= _wall * (away * WallShare);
        return drive with { Way = way.Normalized().ToVector3D(), Speed = drive.Speed * way.Length() };
    }

    // Whether it holds on an edge with nothing below its centre, where nothing keeps it from rolling off.
    private bool OnEdge(ArcRollerDrive drive) =>
        !drive.Moves && Ground.Exists && OnGround && _body.Floor.Z < Level && Ground.FloorBelow(_body.At, (Radius / _body.Floor.Z) + EdgeReach) is null;

    // The way along ground with a normal that is a level way seen from above (unit).
    private static Double3 Along(Double3 level, Double3 normal) =>
        (level with { Z = -((level.X * normal.X) + (level.Y * normal.Y)) / normal.Z }).Normalized();

    // How it is turned a share of the way from one rotation to the next, the way around that its spin takes.
    private static Quaternion Between(Quaternion from, Quaternion to, Double3 spin, double share)
    {
        Quaternion turn = ArcHoverMath.Multiply(to, new Quaternion(-from.X, -from.Y, -from.Z, from.W));
        Double3 axis = ArcHoverMath.SafeNormal(new Double3(turn.X, turn.Y, turn.Z));
        if (axis == default)
        {
            return to;
        }

        double angle = 2 * Math.Atan2(Double3.Dot(new Double3(turn.X, turn.Y, turn.Z), axis), turn.W);
        double turned = Double3.Dot(spin, axis) * StepSeconds;
        angle += 2 * Math.PI * Math.Round((turned - angle) / (2 * Math.PI));
        return ArcWheel.Turned(from, axis * angle, share);
    }

    private readonly record struct State(Double3 At, Double3 Velocity, Quaternion Rotation, Double3 Spin, double Facing);
}
