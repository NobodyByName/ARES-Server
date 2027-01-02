using Ares.Common.Game.Enemies;
using Ares.Common.Maps;
using Ares.Raid.World.Collision;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Collision;
using Ares.Structs.Game.Enemies;

namespace Ares.Raid.World.Enemies.Movement.Floating;

/// <summary>
/// The body of an ARC that floats (<see cref="ArcFloatingProfile"/>). Its velocity follows the one it wants slowly and by so
/// much at most, and its up hangs on a damped spring: it leans the way it goes, swings past when it stops, and sways a
/// little. It sinks and rises along a curve, and the last bit to the ground it settles on its legs.
/// </summary>
internal sealed class ArcFloatBody
{
    // The share of its radius with which it feels for the ground below it.
    private const double FeelShare = 0.666;

    // When it lags behind its curve it sinks or rises up to this many times faster: once from the first distance, in centimetres, fully from the second.
    private const double CatchUp = 3;
    private const double CatchUpFrom = 100;
    private const double CatchUpFull = 1000;

    // It comes no lower when it moved less than this, in centimetres.
    private const double StuckDistance = 10;

    // How far below it the ground is looked for from where it starts to sink, in centimetres.
    private const double GroundReach = 20000;

    private const double ToRadians = Math.PI / 180;

    private readonly ArcFloatingProfile _profile;
    private readonly CollisionWorld? _collision;

    // Where its two swaying motions start, in radians.
    private readonly double _swayAcross;
    private readonly double _swayAlong;

    // How far its up leans along the world's X and Y, in radians, and how fast that changes.
    private (double X, double Y) _lean;
    private (double X, double Y) _leaning;
    private double _yaw;
    private double _yawRate;
    private double _swaying;

    // Since when it is where it is between floating and standing, where it was then and how it was turned.
    private double _stageSeconds;
    private Double3 _stageStart;
    private Quaternion _stageTurn;

    // How far it has to sink, and where and how it will stand.
    private double _drop;
    private Double3 _stand;
    private Quaternion _standing;
    private Double3 _lowest;
    private double _stuck;

    /// <summary>A body that floats at a place.</summary>
    /// <param name="profile">How it moves.</param>
    /// <param name="collision">The map's collision, or null for none.</param>
    /// <param name="at">Its middle, in world centimetres.</param>
    /// <param name="yaw">Where it faces, in radians.</param>
    /// <param name="seed">Seed of how it sways.</param>
    public ArcFloatBody(ArcFloatingProfile profile, CollisionWorld? collision, Double3 at, double yaw, int seed)
    {
        Random random = new(seed);
        (_profile, _collision, At, _yaw) = (profile, collision, at, yaw);
        (_swayAcross, _swayAlong) = (random.NextDouble() * Math.Tau, random.NextDouble() * Math.Tau);
        Turn = Upright(yaw);
    }

    /// <summary>Its middle, in world centimetres.</summary>
    public Double3 At { get; private set; }

    /// <summary>Its velocity, in centimetres per second.</summary>
    public Double3 Velocity { get; private set; }

    /// <summary>How it is turned.</summary>
    public Quaternion Turn { get; private set; }

    /// <summary>How fast it turns about the world's axes, in radians per second.</summary>
    public Double3 Spin { get; private set; }

    /// <summary>Where it is between floating and standing.</summary>
    public ArcLandingState Landing { get; private set; }

    /// <summary>Whether it touched something on its latest step through the air.</summary>
    public bool Blocked { get; private set; }

    /// <summary>Where the ground was that it felt below it, and its slope's up; what its legs reach for.</summary>
    public (Double3 At, Quaternion Turn) Stand => (_stand, _standing);

    /// <summary>Floats toward a place.</summary>
    /// <param name="seconds">For how long, in seconds.</param>
    /// <param name="goal">The place for its middle; null to stop where it is.</param>
    /// <param name="speed">Its speed over the ground, in centimetres per second.</param>
    /// <param name="yawRate">How fast it is to turn about its own axis, in radians per second.</param>
    public void Float(double seconds, Double3? goal, double speed, double yawRate)
    {
        Accelerate(seconds, goal ?? At, speed, _profile.Drift.ClimbSpeed);
        Swing(seconds, yawRate);
        Move(seconds);
    }

    /// <summary>Starts to sink to the ground below it.</summary>
    public void Sink()
    {
        double? ground = _collision?.GroundHeight(At.X, At.Y, At.Z, GroundReach, CollisionChannelMask.Of(GameCollisionChannels.Minion));
        _drop = Math.Max(0, At.Z - _profile.StandHeight - (ground ?? (At.Z - _profile.StandHeight)));
        Enter(ArcLandingState.Descending);
        (_lowest, _stuck) = (At, 0);
    }

    /// <summary>Rises from where it stands, or from where it gives up landing.</summary>
    public void Rise() => Enter(ArcLandingState.TakingOff);

    /// <summary>Moves it on while it lands, stands or takes off.</summary>
    /// <param name="seconds">For how long, in seconds.</param>
    /// <param name="slope">Turns where it will stand for the legs that are gone.</param>
    public void Land(double seconds, Func<Quaternion, Quaternion> slope)
    {
        _stageSeconds += seconds;
        switch (Landing)
        {
            case ArcLandingState.Descending:
                Follow(seconds, ArcCurve.At(_profile.Landing.Curve, _stageSeconds) * _drop, _profile.Landing.Speed);
                Feel(slope);
                GiveUp(seconds);
                break;
            case ArcLandingState.NearlyLanded:
                Settle(seconds);
                break;
            case ArcLandingState.TakingOff:
                Follow(seconds, ArcCurve.At(_profile.Takeoff.Curve, _stageSeconds) * _profile.Takeoff.Height, _profile.Takeoff.Speed);
                if (Below(_profile.Takeoff.Height) is null)
                {
                    Enter(ArcLandingState.InAir);
                }

                break;
        }
    }

    private void Enter(ArcLandingState landing) => (Landing, _stageSeconds, _stageStart, _stageTurn) = (landing, 0, At, Turn);

    // Sinks or rises to where its curve has it by now.
    private void Follow(double seconds, double height, double speed)
    {
        Double3 goal = _stageStart + new Double3(0, 0, height);
        double behind = Math.Clamp((Math.Abs(At.Z - goal.Z) - CatchUpFrom) / (CatchUpFull - CatchUpFrom), 0, 1);
        Accelerate(seconds, goal, _profile.Drift.Speed, speed * ArcHoverMath.Lerp(1, CatchUp, behind));
        Swing(seconds, 0);
        Move(seconds);
    }

    // Once it feels the ground it knows where it will stand and how the slope turns it.
    private void Feel(Func<Quaternion, Quaternion> slope)
    {
        if (Below(_profile.Landing.Reach) is not { } hit)
        {
            return;
        }

        Double3 up = ArcHoverMath.SafeNormal((Double3.From(hit.Normal) * (1 - _profile.Landing.UpShare)) + (ArcHoverMath.Up * _profile.Landing.UpShare));
        up = ArcHoverMath.Toward(ArcHoverMath.Up, up, _profile.Landing.MaxLean, new Double3(1, 0, 0));
        Quaternion flat = ArcHoverMath.FromZx(up, new Double3(Math.Cos(_yaw), Math.Sin(_yaw), 0));
        _stand = Double3.From(hit.Point) + (up * _profile.StandHeight);
        _standing = slope(flat);
        Enter(ArcLandingState.NearlyLanded);
    }

    // Takes off again when something keeps it from sinking.
    private void GiveUp(double seconds)
    {
        if (Landing != ArcLandingState.Descending)
        {
            return;
        }

        if ((At - _lowest).Length() > StuckDistance)
        {
            (_lowest, _stuck) = (At, 0);
            return;
        }

        _stuck += seconds;
        if (_stuck >= _profile.Landing.StuckSeconds)
        {
            Rise();
        }
    }

    // Its legs take its weight: it comes down to where it stands, evenly.
    private void Settle(double seconds)
    {
        double share = Math.Min(1, _stageSeconds / _profile.Landing.SettleSeconds);
        (Double3 before, Quaternion turned) = (At, Turn);
        At = _stageStart + ((_stand - _stageStart) * share);
        Turn = ArcHoverMath.Slerp(_stageTurn, _standing, share);
        Velocity = (At - before) * (1 / seconds);
        Spin = Between(turned, Turn) * (1 / seconds);
        if (share < 1)
        {
            return;
        }

        Enter(ArcLandingState.Landed);
        (Velocity, Spin, _yawRate, _leaning) = (default, default, 0, default);
        Double3 up = ArcHoverMath.Rotate(Turn, ArcHoverMath.Up);
        double lean = ArcHoverMath.Angle(ArcHoverMath.Up, up) * ToRadians;
        Double3 way = ArcHoverMath.SafeNormal2D(up);
        _lean = (way.X * lean, way.Y * lean);
        Double3 ahead = ArcHoverMath.Rotate(ArcHoverMath.Multiply(ArcHoverMath.Inverse(Leaned()), Turn), new Double3(1, 0, 0));
        _yaw = Math.Atan2(ahead.Y, ahead.X);
    }

    private CollisionHit? Below(double reach) => _collision?.SweepSphere(At.ToVector3D(), (At - (ArcHoverMath.Up * reach)).ToVector3D(), _profile.BodyRadius * FeelShare,
        GameCollisionChannels.Minion, CollisionComplexity.Simple);

    // Its velocity comes closer to the one that takes it to its goal, never by more than its thruster can do.
    private void Accelerate(double seconds, Double3 goal, double speed, double climb)
    {
        ArcDrift drift = _profile.Drift;
        Double3 way = goal - At;
        double level = Math.Sqrt((way.X * way.X) + (way.Y * way.Y));
        double rise = Math.Abs(way.Z);
        Double3 wanted = (ArcHoverMath.SafeNormal2D(way) * (speed * Math.Min(1, level / drift.EaseDistance))) with { Z = Math.Sign(way.Z) * climb * Math.Min(1, rise / drift.EaseDistance) };
        Double3 change = (wanted - Velocity) * Math.Min(1, drift.Response * seconds);
        double most = drift.MaxAcceleration * seconds;
        double length = change.Length();
        Velocity += length > most ? change * (most / length) : change;
    }

    // Its up swings toward where it leans, and it turns about its own axis.
    private void Swing(double seconds, double yawRate)
    {
        ArcFloatLean lean = _profile.Lean;
        double level = Math.Sqrt((Velocity.X * Velocity.X) + (Velocity.Y * Velocity.Y));
        double share = Math.Min(1, level / _profile.Drift.HurtSpeed);
        double most = Math.Atan2(1 - lean.UpShare, lean.UpShare) * share;
        (double x, double y) = level > 0 ? (Velocity.X / level * most, Velocity.Y / level * most) : (0, 0);
        double sway = ArcHoverMath.Lerp(lean.RestSway, lean.Sway, share) * ToRadians;
        _swaying += seconds * lean.SwayFrequency;
        _leaning.X += ((lean.Stiffness * (x - _lean.X)) - (lean.Damping * _leaning.X) + (sway * Math.Sin(_swaying + _swayAlong))) * seconds;
        _leaning.Y += ((lean.Stiffness * (y - _lean.Y)) - (lean.Damping * _leaning.Y) + (sway * Math.Sin((_swaying * 0.8) + _swayAcross))) * seconds;
        (_lean.X, _lean.Y) = (_lean.X + (_leaning.X * seconds), _lean.Y + (_leaning.Y * seconds));
        _yawRate += (yawRate - _yawRate) * Math.Min(1, _profile.Turn.Response * seconds);
        _yaw = Math.IEEERemainder(_yaw + (_yawRate * seconds), Math.Tau);
        Turn = ArcHoverMath.Normalize(ArcHoverMath.Multiply(Leaned(), Upright(_yaw)));
        Spin = new Double3(-_leaning.Y, _leaning.X, _yawRate);
    }

    private void Move(double seconds)
    {
        (Double3 at, Double3 velocity) = (At, Velocity);
        Blocked = ArcSliding.Move(_collision, _profile.BodyRadius, ref at, velocity * seconds, ref velocity);
        (At, Velocity) = (at, velocity);
    }

    private Quaternion Leaned()
    {
        double angle = double.Hypot(_lean.X, _lean.Y);
        return angle < 1e-9 ? new Quaternion(0, 0, 0, 1) : new Quaternion(-_lean.Y / angle * Math.Sin(angle / 2), _lean.X / angle * Math.Sin(angle / 2), 0, Math.Cos(angle / 2));
    }

    private static Quaternion Upright(double yaw) => new(0, 0, Math.Sin(yaw / 2), Math.Cos(yaw / 2));

    // The turn from one orientation to another about the world's axes, in radians.
    private static Double3 Between(Quaternion from, Quaternion to)
    {
        Quaternion turn = ArcHoverMath.Multiply(to, ArcHoverMath.Inverse(from));
        double sign = turn.W < 0 ? -2 : 2;
        return new Double3(turn.X * sign, turn.Y * sign, turn.Z * sign);
    }
}
