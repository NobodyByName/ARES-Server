using Ares.Common.Game.Enemies;
using Ares.Raid.World.Collision;
using Ares.Structs.Core.Geometry;

namespace Ares.Raid.World.Actors;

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
/// The body of an ARC that is a ball (<see cref="ArcRollingProfile"/>), run in fixed steps. On the ground its velocity
/// follows its heading: it turns toward where it wants to go, speeds up and brakes within its limits, keeps to the ground
/// up and down slopes, rolls up low steps and slides along walls. It rolls without slipping, so its spin is square to its
/// travel and its rotation is that spin added up. Off a ledge it falls and bounces; perched on an edge or on ground too
/// steep for it, gravity takes it down. A hit or a shove changes its velocity at once, and a hard one leaves it rolling
/// freely for a moment (<see cref="ArcRollingProfile.KnockSeconds"/>). Once it lies still and wants nothing it sleeps
/// (<see cref="Asleep"/>), which asks nothing of the map until something moves it. Its pose lags one step behind, so that
/// poses read at any times follow it evenly.
/// </summary>
public sealed class ArcRoller : IArcPushable
{
    /// <summary>Length of a step, in seconds.</summary>
    public const double StepSeconds = 1.0 / 30;

    private const double ToDegrees = 180 / Math.PI;

    // Downward acceleration (cm/s²).
    private const double Gravity = 980;

    // Most steps one advance runs, so a stalled server does not spend the next tick catching up.
    private const int MaxStepsPerAdvance = 90;

    // Sweeps of one step's move, the gap kept from surfaces, and how far below it the ground still holds it (centimetres).
    private const int SlidePasses = 5;
    private const double Gap = 0.1;
    private const double GroundReach = 4;
    private const int WallNudges = 2;

    // It has rolled onto a step once its centre is this far past the edge (centimetres). Ground that turns up by more than
    // this (sine of the angle) may be the edge of a low step, unless it goes on as the same slope (cosine between the two);
    // it leaves a step it no longer rolls toward (cosine).
    private const double StepInset = 5;
    private const double StepTurn = 0.17;
    private const double SameSlope = 0.98;
    private const double StepToward = 0.5;

    // It leans on a wall for this long (seconds) after it ran into it, and then this share of its push into it goes.
    private const double WallSeconds = 0.17;
    private const double WallShare = 0.95;

    // It bounces off what it meets faster than this, and leaves the ground when it is pushed up faster than this (cm/s).
    private const double BounceSpeed = 150;
    private const double LiftSpeed = 50;

    // A ground normal whose upward part is less than this is tilted: it is on a slope or an edge.
    private const double Level = 0.9999;

    // Without wanting to move, it also comes to rest once it has stayed this close (centimetres) to a place for this long
    // (seconds): wedged between things that hold it up. It stops for good after falling for this long, out of the map.
    private const double RestDistance = 1;
    private const double RestSeconds = 0.5;
    private const double MaxFallSeconds = 10;

    private readonly ArcRollingProfile _profile;
    private readonly double _radius;

    private double? _clock;
    private double _now;
    private double _time;
    private double _knockedUntil = double.NegativeInfinity;

    private State _previous;
    private Double3 _at;
    private Double3 _velocity;
    private Double3 _rolled;
    private Quaternion _rotation;
    private Double3 _spin;


    // The ground it is on: its normal, and whether that is only an edge with nothing below its centre.
    private Double3 _normal = ArcHoverMath.Up;
    private bool _edge;

    // Where its centre will be on top of the step it is rolling up, and whether it has looked for one this step.
    private Double3? _step;
    private bool _stepSought;

    // Whether it touched something in its last step through the air.
    private bool _touching;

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
        (_profile, _radius) = (profile, profile.BodyRadius);
        Ground = new ArcRollerGround(profile, collision);
        _at = Double3.From(location);
        (Heading, _stillAt) = (yaw, _at);
        _rotation = ArcHoverMath.FromRotator(new Rotator(0, yaw * ToDegrees, 0));
        (_clock, _now, _time) = (clock, clock ?? 0, clock ?? 0);
        OnGround = collision is null;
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
            Double3 at = _previous.At + ((_at - _previous.At) * share);
            Double3 velocity = _previous.Velocity + ((_rolled - _previous.Velocity) * share);
            Double3 spin = _previous.Spin + ((_spin - _previous.Spin) * share);
            double turn = Math.IEEERemainder(Heading - _previous.Facing, 2 * Math.PI);
            return new ArcPose(at.ToVector3D(), velocity.ToVector3D(), Math.IEEERemainder(_previous.Facing + (turn * share), 2 * Math.PI), 0, false,
                AngularVelocity: spin.ToVector3D());
        }
    }

    /// <summary>How the ball is turned at the time of its last advance: its whole rolling rotation, a unit quaternion.</summary>
    public Quaternion Rotation => Turned(_previous.Rotation, _spin, StepSeconds * Share);

    /// <summary>How it spins at the time of its last advance, in world space, in radians per second.</summary>
    public Vector3D AngularVelocity => Pose.AngularVelocity;

    /// <summary>Whether it is on ground that carries it.</summary>
    public bool OnGround { get; private set; }

    /// <summary>Whether it has come to a stop on the ground.</summary>
    public bool Stopped => Asleep || (OnGround && _velocity.LengthSquared() < 1);

    /// <summary>Whether it lies still, asking nothing of the map, until it wants to move or something pushes it.</summary>
    public bool Asleep { get; private set; }

    /// <summary>Whether it fell out of the map; it then stays where it is.</summary>
    public bool Lost { get; private set; }

    /// <summary>Hits it has taken.</summary>
    public int Hits { get; private set; }

    /// <summary>The ball's centre after its last step (a step ahead of its pose), in world centimetres.</summary>
    public Vector3D Location => _at.ToVector3D();

    /// <summary>Its velocity after its last step, in cm/s.</summary>
    public Vector3D Velocity => _velocity.ToVector3D();

    /// <summary>Its heading after its last step, in radians.</summary>
    public double Heading { get; private set; }

    /// <summary>How many times it and what drives it have asked the map anything: what it costs.</summary>
    public long MapQueries => Ground.Queries;

    /// <summary>The map as it meets it.</summary>
    internal ArcRollerGround Ground { get; }

    /// <summary>The ball's centre after its last step, in world centimetres.</summary>
    internal Double3 Center => _at;

    /// <summary>Its speed after its last step, in cm/s.</summary>
    internal double Speed => _velocity.Length();

    Double3 IArcPushable.Center => _at;

    Double3 IArcPushable.Motion => _velocity;

    private double Share => _clock is { } clock ? Math.Clamp((_now - clock) / StepSeconds, 0, 1) : 1;

    private State Now => new(_at, _rolled, _rotation, _spin, Heading);

    /// <summary>
    /// A hit: an impulse at once, after which it rolls freely for a moment and then steers on. It wakes a ball that lies still.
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

    /// <summary>Changes its velocity at once.</summary>
    /// <param name="change">The change, in cm/s.</param>
    /// <param name="knocked">Whether it then rolls freely for a moment, as after a hit.</param>
    public void Push(Vector3D change, bool knocked) => Shove(Double3.From(change), knocked);

    void IArcPushable.Push(Double3 change, bool knocked) => Shove(change, knocked);

    /// <summary>Moves it aside, as far as the map lets it.</summary>
    /// <param name="by">Which way and how far, in centimetres.</param>
    /// <returns>How far it moved.</returns>
    public Vector3D Shift(Vector3D by) => Aside(Double3.From(by)).ToVector3D();

    Double3 IArcPushable.Shift(Double3 by) => Aside(by);

    private Double3 Aside(Double3 by)
    {
        Double3 move = by.LengthSquared() > 0 ? Swept(by) : default;
        _at += move;
        // Of several steps in one advance none but the last is clear of the other ARCs, so the one before moves too.
        if (_stepsAdvanced != 1)
        {
            _previous = _previous with { At = _previous.At + move };
        }

        Asleep = Asleep && move == default;
        return move;
    }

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
        _velocity += change;
        if (OnGround)
        {
            double off = Double3.Dot(_velocity, _normal);
            if (off > LiftSpeed && Ground.Exists)
            {
                (OnGround, _step) = (false, null);
            }
            else
            {
                _velocity -= _normal * off;
            }
        }

        if (knocked)
        {
            _knockedUntil = _time + _profile.KnockSeconds;
        }
    }

    private void Step(ArcRollerDrive drive)
    {
        _previous = Now;
        if (Lost || (Asleep && !drive.Moves))
        {
            Face(drive);
            return;
        }

        Asleep = false;
        _stepSought = false;
        Double3 before = _at;
        Double3 pushedOut;
        if (OnGround)
        {
            pushedOut = Roll(drive);
            _fallSeconds = 0;
        }
        else
        {
            pushedOut = Fall(drive);
            _fallSeconds = _touching ? 0 : _fallSeconds + StepSeconds;
        }

        Double3 moved = (_at - before - pushedOut) * (1 / StepSeconds);
        if (OnGround)
        {
            (_rolled, _spin) = (moved, Double3.Cross(_normal, moved) * (1 / _radius));
        }
        else
        {
            (_rolled, _spin) = (_velocity, _spin * (1 - (_profile.AngularDamping * StepSeconds)));
        }

        _rotation = Turned(_rotation, _spin, StepSeconds);
        Settle(drive);
    }

    // Falls asleep once it lies still without wanting to move, or has fallen out of the map.
    private void Settle(ArcRollerDrive drive)
    {
        Lost = _fallSeconds >= MaxFallSeconds;
        if (drive.Moves || (_at - _stillAt).LengthSquared() > RestDistance * RestDistance)
        {
            (_stillAt, _stillSeconds) = (_at, 0);
        }
        else
        {
            _stillSeconds += StepSeconds;
        }

        bool stands = OnGround && !_edge && _step is null && _velocity == default;
        if (!Lost && (drive.Moves || (!stands && _stillSeconds < RestSeconds)))
        {
            return;
        }

        (_velocity, _rolled, _spin, _step, _stillSeconds, _fallSeconds) = (default, default, default, null, 0, 0);
        Asleep = true;
    }

    // One step on the ground; returns how far it was pushed out of something it was inside.
    private Double3 Roll(ArcRollerDrive drive)
    {
        Double3 tilt = ArcHoverMath.SafeNormal2D(_normal);
        bool perched = _edge && _step is null && !(drive.Moves && Double3.Dot(Double3.From(drive.Way), tilt) < 0);
        Double3 level = Flat(_velocity);
        if (_time < _knockedUntil)
        {
            level *= 1 - (_profile.LinearDamping * StepSeconds);
        }
        else
        {
            Face(drive);
            level = drive.Moves ? Steer(level, drive) : perched ? level : Slowed(level, drive.Braking * StepSeconds);
        }

        if (perched)
        {
            level += tilt * (Gravity * Math.Sqrt(Math.Max(0, 1 - (_normal.Z * _normal.Z))) * StepSeconds);
        }

        _velocity = Along(level, _normal);
        Double3 pushedOut = Slide(_velocity * StepSeconds, true, out _);
        Support();
        return pushedOut;
    }

    // One step through the air; returns how far it was pushed out of something it was inside.
    private Double3 Fall(ArcRollerDrive drive)
    {
        _velocity = (_velocity - (ArcHoverMath.Up * (Gravity * StepSeconds))) * (1 - (_profile.LinearDamping * StepSeconds));
        if (_touching && drive.Moves && _time >= _knockedUntil)
        {
            // Held up by things too steep to roll on: it pushes itself along them.
            _velocity += Double3.From(drive.Way) * (drive.Acceleration * StepSeconds);
        }

        _touching = false;
        Double3 pushedOut = Slide(_velocity * StepSeconds, false, out bool landed);
        if (!landed)
        {
            return pushedOut;
        }

        OnGround = true;
        Support();
        return pushedOut;
    }

    // Turns its heading toward where it wants to go or look, no faster than its grip allows at its speed.
    private void Face(ArcRollerDrive drive)
    {
        if ((drive.Moves ? Math.Atan2(drive.Way.Y, drive.Way.X) : drive.Facing) is not { } wanted)
        {
            return;
        }

        double speed = _velocity.Length();
        double rate = speed > 0 ? Math.Min(_profile.TurnRate, _profile.Grip / speed) : _profile.TurnRate;
        double most = rate * StepSeconds;
        Heading = Math.IEEERemainder(Heading + Math.Clamp(Math.IEEERemainder(wanted - Heading, 2 * Math.PI), -most, most), 2 * Math.PI);
    }

    // Its velocity along the ground after a step of steering: along its heading toward the speed it wants, less in a sharp
    // turn and on a slope, while its grip takes the rest away.
    private Double3 Steer(Double3 level, ArcRollerDrive drive)
    {
        (double sin, double cos) = Math.SinCos(Heading);
        Double3 heading = new(cos, sin, 0);
        double wanted = drive.Speed * Math.Clamp(Double3.Dot(heading, Double3.From(drive.Way)), _profile.MinTurnFactor, 1);
        if (_time - _wallAt <= WallSeconds && Double3.Dot(heading, _wall) is < 0 and var into)
        {
            // It pushes along the wall it leans on, keeping just a little of its push into it.
            heading -= _wall * (into * WallShare);
            wanted *= heading.Length();
            heading = ArcHoverMath.SafeNormal2D(heading);
        }

        wanted *= _profile.SlopeFactor(Math.Asin(Math.Clamp(Along(heading, _normal).Z, -1, 1)) * ToDegrees);
        double along = Double3.Dot(level, heading);
        Double3 side = level - (heading * along);
        along += Math.Clamp(wanted - along, -drive.Braking * StepSeconds, drive.Acceleration * StepSeconds);
        return (heading * along) + Slowed(side, _profile.Grip * StepSeconds);
    }

    private static Double3 Slowed(Double3 velocity, double by)
    {
        double speed = velocity.Length();
        return speed > by ? velocity * (1 - (by / speed)) : default;
    }

    // Moves it as far as the map lets it, along what it meets; returns how far it was pushed out of what it was inside.
    private Double3 Slide(Double3 rest, bool rolling, out bool landed)
    {
        landed = false;
        Double3 pushedOut = default;
        for (int pass = 0; pass < SlidePasses && rest.LengthSquared() > 1e-8; pass++)
        {
            if (Ground.Sweep(_at, rest) is not { } hit)
            {
                _at += rest;
                break;
            }

            Double3 normal = Double3.From(hit.Normal);
            if (hit.StartPenetrating)
            {
                Double3 way = normal * (hit.PenetrationDepth + Gap);
                (_at, pushedOut) = (_at + way, pushedOut + way);
                continue;
            }

            Double3 travel = rest * (Math.Max(0, hit.Distance - Gap) / rest.Length());
            (_at, rest) = (_at + travel, rest - travel);
            if (!rolling)
            {
                rest -= normal * Math.Min(0, Double3.Dot(rest, normal));
                _touching = true;
                if (!Bounced(normal) && normal.Z >= Ground.LeastFloorNormal)
                {
                    (landed, _normal) = (true, normal);
                }
            }
            else if (Climb(hit, rest) is { } rise)
            {
                double length = rest.Length();
                rise = Math.Min(rise, length);
                _at += Swept(ArcHoverMath.Up * rise);
                rest *= 1 - (rise / length);
            }
            else if (normal.Z >= Ground.LeastFloorNormal)
            {
                rest = Along(Flat(rest), normal);
                Follow(normal);
            }
            else
            {
                Double3 wall = ArcHoverMath.SafeNormal2D(normal);
                if (wall == default)
                {
                    break;
                }

                rest -= wall * Math.Min(0, Double3.Dot(rest, wall));
                _ = Bounced(wall);
                (_wall, _wallAt) = (wall, _time);
            }
        }

        return pushedOut;
    }

    // Takes the speed into a surface away, or turns part of it back when it is fast and nothing steers it.
    private bool Bounced(Double3 normal)
    {
        double into = -Double3.Dot(_velocity, normal);
        if (into <= 0)
        {
            return false;
        }

        bool bounces = into > BounceSpeed && _profile.Bounciness > 0 && (!OnGround || _time < _knockedUntil);
        _velocity += normal * (into * (bounces ? 1 + _profile.Bounciness : 1));
        return bounces;
    }

    // How far it still has to rise to roll onto the step it ran into, or null when it cannot or it is no step but a slope:
    // the ball, lifted by the highest step it can take, must have room above the edge and ground to stand on there.
    private double? Climb(CollisionHit hit, Double3 rest)
    {
        Double3 normal = Double3.From(hit.Normal);
        Double3 toward = -ArcHoverMath.SafeNormal2D(normal);
        if (toward == default || Double3.Dot(rest, toward) <= 0)
        {
            return null;
        }

        if (_step is { } known && Double3.Dot(known - _at, toward) > 0 && known.Z > _at.Z)
        {
            return known.Z - _at.Z;
        }

        bool floorlike = normal.Z >= Ground.LeastFloorNormal;
        if (_stepSought || (floorlike && Double3.Dot(rest, normal) > -StepTurn * rest.Length()))
        {
            return null;
        }

        _stepSought = true;
        Double3 top = _at + Swept(ArcHoverMath.Up * _profile.StepHeight);
        Double3 over = toward * (Double3.Dot(Double3.From(hit.Point) - _at, toward) + StepInset);
        if (Ground.Sweep(top, over) is not null)
        {
            return null;
        }

        top += over;
        if (Ground.Sweep(top, ArcHoverMath.Up * -(top.Z - _at.Z)) is not { StartPenetrating: false } floor)
        {
            return null;
        }

        Double3 onto = top with { Z = top.Z - Math.Max(0, floor.Distance - Gap) };
        bool slope = floorlike && Double3.Dot(Double3.From(floor.Normal), normal) > SameSlope;
        if (slope || (floor.Normal.Z < Ground.LeastFloorNormal && Ground.FloorBelow(onto, _radius + _profile.StepHeight) is null))
        {
            return null;
        }

        double rise = onto.Z - _at.Z;
        _step = rise > Gap ? onto : null;
        return rise > Gap ? rise : null;
    }

    // Keeps it on the ground just below it, or lets it fall when there is none.
    private void Support()
    {
        if (!Ground.Exists)
        {
            return;
        }

        Double3 travel = ArcHoverMath.SafeNormal2D(_velocity);
        if (_step is { } step && Double3.Dot(ArcHoverMath.SafeNormal2D(step - _at), travel) > StepToward)
        {
            // Held up on its way onto the step.
            return;
        }

        (_step, _edge) = (null, false);
        CollisionHit? below = Ground.Sweep(_at, ArcHoverMath.Up * -GroundReach);
        for (int nudge = 0; nudge < WallNudges && below is { StartPenetrating: false } steep && steep.Normal.Z < Ground.LeastFloorNormal; nudge++)
        {
            // It leans on something steep that is in the way of the look down: look again a hair away from it.
            _at += Swept(ArcHoverMath.SafeNormal2D(Double3.From(steep.Normal)) * (2 * Gap));
            below = Ground.Sweep(_at, ArcHoverMath.Up * -GroundReach);
        }

        if (below is not { StartPenetrating: false } hit || hit.Normal.Z < Ground.LeastFloorNormal)
        {
            OnGround = false;
            return;
        }

        Double3 normal = Double3.From(hit.Normal);
        Double3 onto = _at with { Z = _at.Z - hit.Distance + Gap };
        _edge = normal.Z < Level && Ground.FloorBelow(onto, (_radius / normal.Z) + GroundReach) is null;
        if (_edge && Double3.Dot(travel, normal) > 0 && _velocity.LengthSquared() > Gravity * _radius * normal.Z)
        {
            // Too fast to roll around the edge: it flies off it.
            (OnGround, _edge) = (false, false);
            return;
        }

        _at = onto;
        Follow(normal);
    }

    // Goes on along ground with another slope at the same speed.
    private void Follow(Double3 normal)
    {
        _velocity = Along(Flat(_velocity), normal);
        _normal = normal;
    }

    // How much of a move the map lets it make.
    private Double3 Swept(Double3 move) =>
        Ground.Sweep(_at, move) is { StartPenetrating: false } hit ? move * (Math.Max(0, hit.Distance - Gap) / move.Length()) : move;

    // A velocity along the ground as its level direction and its whole speed.
    private static Double3 Flat(Double3 velocity) => ArcHoverMath.SafeNormal2D(velocity) * velocity.Length();

    // The velocity along ground with a normal of one given as its level direction and its whole speed.
    private static Double3 Along(Double3 level, Double3 normal)
    {
        double speed = level.Length();
        return speed > 0 ? (level with { Z = -((level.X * normal.X) + (level.Y * normal.Y)) / normal.Z }).Normalized() * speed : default;
    }

    // A rotation after spinning for a while.
    private static Quaternion Turned(Quaternion rotation, Double3 spin, double seconds)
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

    private readonly record struct State(Double3 At, Double3 Velocity, Quaternion Rotation, Double3 Spin, double Facing);
}
