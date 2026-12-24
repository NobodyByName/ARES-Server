using Ares.Common.Game.Enemies;
using Ares.Raid.World.Collision;
using Ares.Raid.World.Navigation;
using Ares.Structs.Core.Geometry;

namespace Ares.Raid.World.Enemies.Movement;

/// <summary>
/// The way a rolling ARC takes to a goal. With ground paths it steers through a path's corners, braking for each turn; to
/// a goal that moves it looks for a new path as the goal does, and rolls straight at it while the way there is clear.
/// Without them it rolls straight for the goal and looks to the sides when something is in the way. When it stays in place
/// it first rolls to where there is most room and looks for a way again, then gives the goal up.
/// </summary>
/// <param name="profile">How it rolls.</param>
/// <param name="body">Its body.</param>
/// <param name="paths">Finds ways over the map's ground, or null.</param>
/// <param name="random">Its choices.</param>
internal sealed class ArcRollerRoute(ArcRollingProfile profile, ArcRoller body, IGroundPaths? paths, Random random)
{
    // It is at a goal once this close to it, level (centimetres).
    private const double ArriveDistance = 60;

    // A goal this far (centimetres) from where its path was made for needs a new one, and so does being this far off the path.
    private const double GoalShift = 150;
    private const double PathShift = 200;

    // It rolls straight at a moving goal no farther than this and no higher or lower than this, when the way is clear (centimetres).
    private const double StraightDistance = 1500;
    private const double StraightHeight = 200;

    // Rolling straight, it looks ahead this often (seconds), at least this far (centimetres).
    private const double LookSeconds = 0.2;
    private const double LookDistance = 300;

    // The bearings it tries to either side of the way to its goal, in degrees, and the least room worth taking (centimetres).
    private static readonly double[] s_sides = [30, 60, 90, 120, 150];
    private const double LeastRoom = 60;

    // It takes the next corner between these distances from it, by how wide it turns (centimetres).
    private const double LeastCorner = 30;
    private const double MostCorner = 150;

    // Getting on slower than this share of its speed counts as staying in place; it frees itself for this long (seconds), by
    // the roomiest of this many bearings.
    private const double StuckShare = 0.1;
    private const double FreeSeconds = 1.2;
    private const int FreeBearings = 8;

    // Its first look for a way comes up to this long (seconds) after the goal, so that a group does not look at once.
    private const double FirstLookSeconds = 0.1;

    // Slowest it goes to make a turn, in cm/s.
    private const double LeastTurnSpeed = 40;

    private IReadOnlyList<Vector3D> _corners = [];
    private int _corner;
    private Double3 _start;
    private Double3 _goal;
    private Double3? _planned;
    private bool _moving;
    private bool _straight;
    private double _nextPlan;
    private double _nextLook;
    private double _room;
    private Double3 _way;

    // The side it goes around things on its way to this goal: 1 or -1, 0 before the first; and which it tries first.
    private double _side;
    private double _first = 1;

    // How fast its goal moves, measured over a moment.
    private Double3 _goalVelocity;
    private Double3 _goalFrom;
    private double _goalAt;

    private Double3 _stuckAt;
    private double _stuckSince;
    private double _freeUntil = double.NegativeInfinity;

    // Where it last had to free itself, until it gets well away from there.
    private Double3? _freedAt;

    /// <summary>Whether it is at its goal.</summary>
    public bool Arrived { get; private set; }

    /// <summary>Whether it gave its goal up: there is no way there, or it is stuck.</summary>
    public bool Failed { get; private set; }

    /// <summary>Starts for a goal.</summary>
    /// <param name="goal">Where to go, in world centimetres.</param>
    /// <param name="clock">Raid clock, in seconds.</param>
    /// <param name="corners">The path there when it is known already, or null to look for one.</param>
    public void Begin(Double3 goal, double clock, IReadOnlyList<Vector3D>? corners = null)
    {
        Reset(goal, clock);
        if (corners is not null)
        {
            Follow(corners);
        }

        _nextPlan = clock + (random.NextDouble() * FirstLookSeconds);
    }

    /// <summary>Goes after a goal that moves: keeps to its way there while that still leads to it.</summary>
    /// <param name="goal">Where the goal is now, in world centimetres.</param>
    /// <param name="clock">Raid clock, in seconds.</param>
    public void Pursue(Double3 goal, double clock)
    {
        if (!_moving)
        {
            Begin(goal, clock);
        }

        (_goal, _moving) = (goal, true);
        double passed = clock - _goalAt;
        if (passed >= LookSeconds)
        {
            (_goalVelocity, _goalFrom, _goalAt) = ((goal - _goalFrom) * (1 / passed), goal, clock);
        }
    }

    /// <summary>What it steers for this step.</summary>
    /// <param name="clock">Raid clock, in seconds.</param>
    /// <param name="gait">How fast it goes.</param>
    /// <param name="maxDrop">Deepest ledge it goes over by its own choice, in centimetres.</param>
    /// <param name="allowed">Whether it may steer to a place around something in its way, or null when it may go anywhere.</param>
    public ArcRollerDrive Steer(double clock, ArcRollingGait gait, double maxDrop, Func<Double3, bool>? allowed = null)
    {
        Double3 at = body.Center;
        if (Failed && _moving && clock >= _nextPlan)
        {
            Reset(_goal, clock);
            _moving = true;
        }

        Double3 end = _corners.Count > 0 && !Reaches() ? Double3.From(_corners[^1]) : _goal;
        Arrived = !Failed && Distance(at, end) <= ArriveDistance && Math.Abs(at.Z - end.Z) <= StraightHeight;
        if (Arrived || Failed)
        {
            (_stuckAt, _stuckSince) = (at, clock);
            return ArcRollerDrive.Hold(gait.Braking, Arrived && _moving ? Bearing(end - at) : null);
        }

        if (clock < _freeUntil)
        {
            return new ArcRollerDrive(_way.ToVector3D(), profile.Idle.Speed, gait.Acceleration, gait.Braking);
        }

        if (clock >= _nextPlan && NeedsPlan(at))
        {
            Plan(at, clock, maxDrop);
        }

        ArcRollerDrive drive = Failed ? ArcRollerDrive.Hold(gait.Braking) : _corners.Count > 0 ? Along(at, gait) : Straight(at, clock, gait, maxDrop, allowed);
        return Stuck(at, clock, gait) ? ArcRollerDrive.Hold(gait.Braking) : drive;
    }

    private static double Bearing(Double3 way) => Math.Atan2(way.Y, way.X);

    private static double Distance(Double3 a, Double3 b) => ((a - b) with { Z = 0 }).Length();

    private static Double3 Turned(Double3 way, double degrees) => ArcHoverMath.RotateAngleAxis(way, degrees, ArcHoverMath.Up);

    // The least speed that comes down to another within a distance.
    private static double Braked(double speed, double distance, double braking) => Math.Sqrt((speed * speed) + (2 * braking * Math.Max(0, distance)));

    private void Reset(Double3 goal, double clock)
    {
        (_goal, _planned, _moving, _straight, _corners, _corner, _start) = (goal, null, false, false, [], 0, body.Center);
        (Arrived, Failed, _freedAt, _nextLook, _freeUntil) = (false, false, null, clock, double.NegativeInfinity);
        (_stuckAt, _stuckSince) = (body.Center, clock);
        (_goalVelocity, _goalFrom, _goalAt) = (default, goal, clock);
        (_side, _first) = (0, random.Next(2) == 0 ? 1 : -1);
    }

    // Slow enough to stop at a goal this far on, or to come up to one that moves away.
    private double Arriving(Double3 way, double distance, ArcRollingGait gait) => Braked(0, distance, gait.Braking) + Math.Max(0, Double3.Dot(_goalVelocity, way));

    private void Follow(IReadOnlyList<Vector3D> corners)
    {
        (_corners, _corner, _start, _planned) = (corners, 0, body.Center, _goal);
    }

    // Whether its path leads to its goal: near enough to steer for the goal itself at its end.
    private bool Reaches() => _planned is { } planned && Distance(Double3.From(_corners[^1]), planned) <= ArriveDistance && Distance(_goal, planned) <= 2 * GoalShift;

    private bool NeedsPlan(Double3 at)
    {
        if (_planned is not { } planned || (_moving && (_straight || Distance(_goal, planned) > GoalShift)))
        {
            return true;
        }

        if (_corners.Count == 0)
        {
            return false;
        }

        // How far it is off the piece of its path it is on.
        Double3 from = _corner == 0 ? _start : Double3.From(_corners[_corner - 1]);
        Double3 piece = (Double3.From(_corners[_corner]) - from) with { Z = 0 };
        Double3 gone = (at - from) with { Z = 0 };
        double squared = piece.LengthSquared();
        double share = squared > 0 ? Math.Clamp(Double3.Dot(gone, piece) / squared, 0, 1) : 0;
        return (gone - (piece * share)).Length() > PathShift;
    }

    // Looks for a way: straight at a moving goal close by, else a path, else straight when nothing is in the way.
    private void Plan(Double3 at, double clock, double maxDrop)
    {
        _nextPlan = clock + (profile.ReplanSeconds * (0.75 + (0.5 * random.NextDouble())));
        (_planned, _corners, _corner, _straight) = (_goal, [], 0, false);
        if (paths is null)
        {
            return;
        }

        double distance = Distance(at, _goal);
        bool level = Math.Abs(at.Z - _goal.Z) <= StraightHeight;
        bool close = _moving && level && distance <= StraightDistance;
        bool clear = close && Open(at, distance, maxDrop);
        if (!clear)
        {
            IReadOnlyList<Vector3D> corners = paths.Find((at with { Z = at.Z - profile.BodyRadius }).ToVector3D(), _goal.ToVector3D());
            if (corners.Count > 0)
            {
                Follow(corners);
                return;
            }

            clear = !close && level && Open(at, distance, maxDrop);
        }

        (_straight, Failed) = (clear, !clear);
        _nextLook = clock;
    }

    private bool Open(Double3 at, double distance, double maxDrop)
    {
        double needed = Math.Max(0, distance - ArriveDistance);
        return body.Ground.Clear(at, ArcHoverMath.SafeNormal2D(_goal - at), needed, maxDrop) >= needed;
    }

    // Steers through its path's corners.
    private ArcRollerDrive Along(Double3 at, ArcRollingGait gait)
    {
        while (_corner < _corners.Count - 1 && Takes(at, gait))
        {
            _corner++;
        }

        bool last = _corner == _corners.Count - 1;
        Double3 aim = last && Reaches() ? _goal : Double3.From(_corners[_corner]);
        double distance = Distance(at, aim);
        double speed = gait.Speed;

        // Slow enough for each turn within the distance it brakes in.
        double ahead = distance;
        for (int i = _corner; i < _corners.Count - 1 && Braked(0, ahead, gait.Braking) < gait.Speed; i++)
        {
            speed = Math.Min(speed, Braked(TurnSpeed(i, gait), ahead, gait.Braking));
            ahead += Distance(Double3.From(_corners[i]), Double3.From(_corners[i + 1]));
        }

        Double3 way = ArcHoverMath.SafeNormal2D(aim - at);
        return Toward(way, distance, Math.Min(speed, Arriving(way, ahead, gait)), gait);
    }

    // Whether it is close enough to the corner it steers for to turn for the next, or already past it.
    private bool Takes(Double3 at, ArcRollingGait gait)
    {
        Double3 corner = Double3.From(_corners[_corner]);
        double speed = TurnSpeed(_corner, gait);
        double width = Math.Max(speed / profile.TurnRate, speed * speed / profile.Grip) * Math.Tan(Math.Min(Turn(_corner), 150) * Math.PI / 360);
        double distance = Distance(at, corner);
        Double3 from = _corner == 0 ? _start : Double3.From(_corners[_corner - 1]);
        return distance <= Math.Clamp(width, LeastCorner, MostCorner)
            || (distance <= MostCorner && Double3.Dot((at - corner) with { Z = 0 }, (corner - from) with { Z = 0 }) > 0);
    }

    // How far its path turns at a corner, in degrees.
    private double Turn(int index)
    {
        Double3 corner = Double3.From(_corners[index]);
        Double3 into = ArcHoverMath.SafeNormal2D(corner - (index == 0 ? _start : Double3.From(_corners[index - 1])));
        Double3 outOf = ArcHoverMath.SafeNormal2D(Double3.From(_corners[index + 1]) - corner);
        return into == default || outOf == default ? 0 : Math.Acos(Math.Clamp(Double3.Dot(into, outOf), -1, 1)) * 180 / Math.PI;
    }

    private double TurnSpeed(int index, ArcRollingGait gait) => gait.Speed * Math.Clamp(1 - (Turn(index) / 90), profile.MinTurnFactor, 1);

    // Rolls straight for its goal, or without ground paths around what is in the way.
    private ArcRollerDrive Straight(Double3 at, double clock, ArcRollingGait gait, double maxDrop, Func<Double3, bool>? allowed)
    {
        double distance = Distance(at, _goal);
        Double3 toGoal = ArcHoverMath.SafeNormal2D(_goal - at);
        if (clock >= _nextLook)
        {
            _nextLook = clock + LookSeconds;
            // Far enough to stop in from the speed it can have by the next look.
            double speed = Math.Min(gait.Speed, body.Speed + (gait.Acceleration * LookSeconds));
            double look = Math.Min(distance, Math.Max(LookDistance, (speed * speed / (2 * gait.Braking)) + (speed * LookSeconds) + (2 * profile.BodyRadius)));
            _room = body.Ground.Clear(at, toGoal, look, maxDrop);
            _way = default;
            if (_room < Math.Min(look, distance - ArriveDistance))
            {
                if (paths is not null)
                {
                    // Something is in the way now: it needs a path.
                    (_planned, _nextPlan) = (null, Math.Min(_nextPlan, clock + LookSeconds));
                }
                else
                {
                    Around(at, toGoal, maxDrop, allowed);
                }
            }
        }

        bool aside = _way != default;
        double most = aside || _room < distance - ArriveDistance ? Braked(0, _room - profile.BodyRadius, gait.Braking) : gait.Speed;
        _room = Math.Max(0, _room - (body.Speed * ArcRoller.StepSeconds));
        double arrive = Arriving(toGoal, distance, gait);
        return Toward(aside ? _way : toGoal, aside ? LookDistance : distance, Math.Min(Math.Min(gait.Speed, most), arrive), gait);
    }

    // Picks the bearing nearest the way to its goal with room, on the side it already goes around when that has any.
    private void Around(Double3 at, Double3 toGoal, double maxDrop, Func<Double3, bool>? allowed)
    {
        double best = LeastRoom;
        double kept = _side;
        for (int i = 0; i < 2 * s_sides.Length; i++)
        {
            // Every bearing on the side it goes around before any on the other; both sides in turn while it has none.
            (double degrees, double side) = kept == 0
                ? (s_sides[i / 2], i % 2 == 0 ? _first : -_first)
                : (s_sides[i % s_sides.Length], i < s_sides.Length ? kept : -kept);
            Double3 way = Turned(toGoal, degrees * side);
            double room = body.Ground.Clear(at, way, LookDistance, maxDrop);
            if (room <= best || allowed?.Invoke(at + (way * room)) == false)
            {
                continue;
            }

            (best, _room, _way, _side) = (room, room, way, side);
            if (room >= LookDistance)
            {
                return;
            }
        }
    }

    // Goes a way, slow enough to turn onto it before it passes what it steers for.
    private ArcRollerDrive Toward(Double3 way, double distance, double speed, ArcRollingGait gait)
    {
        double off = Math.Abs(Math.IEEERemainder(Bearing(way) - body.Heading, 2 * Math.PI));
        double sine = off < Math.PI / 2 ? Math.Sin(off) : 1;
        double turning = sine > 1e-3 ? Math.Max(LeastTurnSpeed, profile.TurnRate * distance / (2 * sine)) : double.PositiveInfinity;
        return new ArcRollerDrive(way.ToVector3D(), Math.Min(speed, turning), gait.Acceleration, gait.Braking);
    }

    // Watches that it gets on: held in one place it first frees itself and looks for a way again, then gives up.
    private bool Stuck(Double3 at, double clock, ArcRollingGait gait)
    {
        double least = StuckShare * gait.Speed * profile.StuckSeconds;
        if (Distance(at, _stuckAt) > least)
        {
            (_stuckAt, _stuckSince) = (at, clock);
        }

        if (_freedAt is { } freed && Distance(at, freed) > 2 * least)
        {
            _freedAt = null;
        }

        if (clock - _stuckSince < profile.StuckSeconds)
        {
            return false;
        }

        _stuckSince = clock;
        if (_freedAt is not null)
        {
            (Failed, _nextPlan) = (true, clock + profile.StuckSeconds);
            return true;
        }

        _freedAt = at;
        double first = 360 * random.NextDouble();
        double most = -1;
        for (int i = 0; i < FreeBearings; i++)
        {
            Double3 way = Turned(new Double3(1, 0, 0), first + (360.0 * i / FreeBearings));
            double room = body.Ground.Clear(at, way, PathShift, profile.MaxIdleDrop);
            if (room > most)
            {
                (most, _way) = (room, way);
            }
        }

        // No longer than there is room.
        double until = clock + Math.Min(FreeSeconds, most / profile.Idle.Speed);
        (_freeUntil, _nextPlan, _nextLook, _planned) = (until, until, until, null);
        return true;
    }
}
