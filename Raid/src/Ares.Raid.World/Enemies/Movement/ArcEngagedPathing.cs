using Ares.Common.Game.Enemies;
using Ares.Raid.World.Collision;
using Ares.Raid.World.Navigation;

namespace Ares.Raid.World.Enemies.Movement;

/// <summary>
/// The air navigation side of an engaged flight (<see cref="ArcEngagedFlight"/>): the way to the point it flies to. Where
/// the straight way there is clear of the octree's blocked space and of the map's collision (its body's sphere swept along
/// it) it flies straight; else it follows a path the air pathfinder found. A search spends at most
/// <see cref="ArcPathingProfile.ExpansionsPerStep"/> per step; until it ends the flight keeps to the path it was on, or waits
/// without one, and where it fails there is no way: flying straight on would press it against the floor or the wall between.
/// A path is kept while the point moves, as long as the point stays in clear sight of the path's end; it searches again when
/// the point moves past that, and it checks a straight way again every sixth of a second.
/// </summary>
internal sealed class ArcEngagedPathing
{
    // It leaves its path when it is this far from it, in centimetres.
    private const double LeaveDistance = 500;

    // A point this far from the one it was asked for a step before is another one, not the same one moving, in centimetres.
    private const double OtherPointDistance = 100;

    // Steps between checks that a straight way is still clear, and the steps it waits after a search found no path.
    private const int RecheckSteps = 5;
    private const int FailedPauseSteps = 150;

    // How often it halves how far ahead on its path it steers where the straight way there is blocked.
    private const int CornerCuts = 3;

    private readonly AirPathfinder _finder;
    private readonly ArcFlightSafety _safety;
    private readonly double _speed;
    private Double3? _goal;
    private Double3? _asked;
    private Double3? _failed;
    private AirPathSearch? _search;
    private AirPath? _path;
    private double _progress;
    private int _recheck;
    private bool _straight;

    private ArcEngagedPathing(AirOctree octree, ArcMovementProfile profile, ArcFlightSafety safety, CollisionWorld collision, double speed)
    {
        _finder = new AirPathfinder(octree, profile.Pathing, collision, profile.BodyRadius);
        _safety = safety;
        _speed = speed;
    }

    /// <summary>The pathing of an engaged flight, or null when there is no air navigation for it.</summary>
    /// <param name="profile">How the ARC moves.</param>
    /// <param name="safety">What keeps it clear of the world, which judges its straight ways.</param>
    /// <param name="collision">The map's collision, with its air navigation (<see cref="CollisionWorld.Air"/>), or null.</param>
    /// <param name="speed">The speed it flies its paths at, which sizes the arcs of their corners, in cm/s.</param>
    public static ArcEngagedPathing? For(ArcMovementProfile profile, ArcFlightSafety? safety, CollisionWorld? collision, double speed) =>
        safety?.Octree is { } octree && collision is not null ? new ArcEngagedPathing(octree, profile, safety, collision, speed) : null;

    /// <summary>Whether its latest search for a way to a point found none.</summary>
    /// <param name="goal">The point.</param>
    public bool Failed(Double3 goal) => _failed is { } failed && (failed - goal).Length() < 1;

    /// <summary>Whether it has no way to where it flies, as its latest search found none, and does not look for one now.</summary>
    public bool Lost => _failed is not null && _path is null && _search is null && !_straight;

    /// <summary>Forgets the way it was on.</summary>
    public void Reset() => (_goal, _asked, _search, _path, _straight) = (null, null, null, null, false);

    /// <summary>Spends one step's search budget.</summary>
    public void Step()
    {
        if (_search is not { } search || search.Continue(_finder.Settings.ExpansionsPerStep) == AirPathStatus.Searching)
        {
            return;
        }

        (_path, _search, _progress) = (search.Path, null, 0);
        if (_path is not null)
        {
            return;
        }

        _recheck = RecheckSteps - FailedPauseSteps;
        _failed = _goal;
    }

    /// <summary>
    /// The point to steer for on its way to a point and the length of the way left: the point itself where it flies straight,
    /// else the point a distance ahead on its path there (its length left is along the path, then straight on to the point);
    /// null while it has no way there: it is still looking for one, or there is none (<see cref="Failed"/>).
    /// </summary>
    /// <param name="position">Where it is.</param>
    /// <param name="goal">The point it flies to.</param>
    /// <param name="ahead">How far ahead on the path it steers, in centimetres.</param>
    public (Double3 Aim, double Remaining)? Toward(Double3 position, Double3 goal, double ahead)
    {
        if (Moved(goal) || (_path is null && _search is null && ++_recheck >= RecheckSteps))
        {
            _recheck = 0;
            (_goal, _failed) = (goal, null);
            _straight = Straight(position, goal);
            _search = _straight ? null : _finder.Begin(position, goal, _speed);
            _path = _straight ? null : _path;
        }

        _asked = goal;
        if (_path is not { } path)
        {
            return _straight ? (goal, (goal - position).Length()) : null;
        }

        _progress = Math.Clamp(path.Project(position), _progress, _progress + ahead);
        if ((position - path.At(_progress)).Length() > LeaveDistance)
        {
            // Pushed far off its path: it looks again from where it is.
            Reset();
            return null;
        }

        Double3 end = path.At(path.Length);
        double left = path.Length - _progress;
        if (left <= ahead && _search is null)
        {
            return (goal, (goal - position).Length());
        }

        // Around a corner it steers for a nearer point, or it would cut the corner.
        AirOctree octree = _finder.Octree;
        for (int cut = 0; cut < CornerCuts && !octree.SegmentClear(position, path.At(_progress + ahead)); cut++)
        {
            ahead /= 2;
        }

        return (path.At(_progress + ahead), left + (_search is null ? (goal - end).Length() : 0));
    }

    // Whether it has to look for a way to a point: a new one, or the one it is on its way to moved out of clear sight of its
    // path's end, or far where it cannot tell (the point lies in blocked space, or it is still looking). While it waits for
    // the search for its first way, only another point counts: one starting over as its point moves would never end.
    private bool Moved(Double3 goal)
    {
        if (_goal is not { } previous || _asked is not { } asked)
        {
            return true;
        }

        if (_path is null && !_straight)
        {
            return (asked - goal).Length() > OtherPointDistance || (_search is null && (previous - goal).Length() > LeaveDistance);
        }

        AirOctree octree = _finder.Octree;
        return _path is { } path && _search is null && octree.Locate(goal).IsFree
            ? !octree.SegmentClear(path.At(path.Length), goal)
            : (previous - goal).Length() > LeaveDistance;
    }

    // Whether it flies straight: the way is clear (see ArcFlightSafety.Clear), or an end lies in blocked space with nothing in
    // the way.
    private bool Straight(Double3 from, Double3 to)
    {
        AirOctree octree = _finder.Octree;
        return _safety.Clear(from, to) || ((!octree.Locate(from).IsFree || !octree.Locate(to).IsFree) && _safety.Unobstructed(from, to));
    }
}
