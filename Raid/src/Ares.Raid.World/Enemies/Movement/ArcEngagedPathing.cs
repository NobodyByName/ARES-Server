using Ares.Common.Game.Enemies;
using Ares.Raid.World.Collision;
using Ares.Raid.World.Navigation;

namespace Ares.Raid.World.Enemies.Movement;

/// <summary>
/// The air navigation side of an engaged flight (<see cref="ArcEngagedFlight"/>): the way to the point it flies to. Where
/// the straight way there is clear of the octree's blocked space and of the map's collision (its body's sphere swept along
/// it) it flies straight; else it follows a path the air pathfinder found. A search spends at most
/// <see cref="ArcPathingProfile.ExpansionsPerStep"/> per step; until it ends, and where it fails, the flight keeps to the
/// straight way and its collision. A path is kept while the point moves, as long as the point stays in clear sight of the
/// path's end; it searches again when the point moves past that, and it checks a straight way again every sixth of a second.
/// </summary>
internal sealed class ArcEngagedPathing
{
    // It leaves its path when it is this far from it, in centimetres.
    private const double LeaveDistance = 500;

    // Steps between checks that a straight way is still clear, and the steps it waits after a search found no path.
    private const int RecheckSteps = 5;
    private const int FailedPauseSteps = 60;

    private readonly AirPathfinder _finder;
    private readonly ArcFlightSafety _safety;
    private readonly double _speed;
    private Double3? _goal;
    private Double3? _failed;
    private AirPathSearch? _search;
    private AirPath? _path;
    private double _progress;
    private int _recheck;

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

    /// <summary>Forgets the way it was on.</summary>
    public void Reset() => (_goal, _search, _path) = (null, null, null);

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
    /// The point a distance ahead on its path to a point and the length of the way left (along the path, then straight
    /// on to the point), or null while it flies straight there.
    /// </summary>
    /// <param name="position">Where it is.</param>
    /// <param name="goal">The point it flies to.</param>
    /// <param name="ahead">How far ahead on the path it steers, in centimetres.</param>
    public (Double3 Aim, double Remaining)? Toward(Double3 position, Double3 goal, double ahead)
    {
        AirOctree octree = _finder.Octree;
        bool moved = _goal is not { } previous || (_path is { } kept ? !octree.SegmentClear(kept.At(kept.Length), goal) : (previous - goal).Length() > LeaveDistance);
        if (moved || (_path is null && _search is null && ++_recheck >= RecheckSteps))
        {
            _recheck = 0;
            _goal = goal;
            _path = null;
            _search = Straight(position, goal) ? null : _finder.Begin(position, goal, _speed);
        }

        if (_path is not { } path)
        {
            return null;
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
        return left > ahead ? (path.At(_progress + ahead), left + (goal - end).Length()) : null;
    }

    // Whether it flies straight: the way is clear (see ArcFlightSafety.Clear), or either end lies in blocked space, where the
    // free space nearest it may be out of reach (past a floor or a wall).
    private bool Straight(Double3 from, Double3 to)
    {
        AirOctree octree = _finder.Octree;
        return !octree.Locate(from).IsFree || !octree.Locate(to).IsFree || _safety.Clear(from, to);
    }
}
