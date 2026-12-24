using Ares.Common.Game.Enemies;
using Ares.Raid.World.Collision;
using Ares.Raid.World.Navigation;
using Ares.Raid.World.Sight;
using Ares.Structs.Game.Collision;

namespace Ares.Raid.World.Enemies.Movement;

/// <summary>
/// The air navigation side of an idle flight (<see cref="ArcFlight"/>). Along its route it flies the route line where
/// that lies in free air, and smooth detours around the stretches that do not (<see cref="ArcRouteDetours"/>). Off the
/// route, when the straight way to the point it heads for is blocked, it follows a path there. Searches spend at most
/// <see cref="ArcPathingProfile.ExpansionsPerStep"/> per movement step; until a search ends, and where it fails, the flight
/// keeps to the straight way and its collision as without air navigation. Paths keep
/// <see cref="ArcPathingProfile.Clearance"/> around its body from what it collides with on the way: on its route the map
/// without foliage (it flies its route through foliage; the octree keeps paths out of trees), off it the whole map. With
/// <see cref="ArcPathingProfile.AvoidBlockers"/> it also keeps <see cref="ArcPathingProfile.BlockerMargin"/> around its
/// body from the map's bushes and tree canopies (<see cref="CollisionWorld.Blockers"/>), which have no collision: its
/// route's stretches through them count as blocked, the straight way into one is not taken, and paths avoid them where
/// they can.
/// </summary>
internal sealed class ArcFlightPathing
{
    // How far, in centimetres, a point it heads for may be moved to reach free air.
    private const double MaxTargetShift = 1000;

    // It leaves a path to a point off the route when it is this far from it, in centimetres.
    private const double LeaveDistance = 500;

    // After it finds no way back to its route, it flies straight for this many movement steps before it looks again.
    private const int RejoinPauseSteps = 30;

    private readonly AirPathfinder _finder;
    private readonly double _speed;
    private readonly ArcRouteDetours _detours;
    private readonly VisibilityBlockerIndex? _blockers;
    private readonly double _blockerMargin;
    private Double3? _goal;
    private bool _goalDirect;
    private AirPathSearch? _goalSearch;
    private AirPath? _goalPath;
    private double _goalProgress;
    private bool _rejoining;
    private int _rejoinPause;

    private ArcFlightPathing(AirOctree octree, ArcMovementProfile profile, ArcHomePoints route, CollisionWorld collision)
    {
        _finder = new AirPathfinder(octree, profile.Pathing, collision, profile.BodyRadius);
        _speed = profile.CruiseSpeed;
        _blockers = profile.Pathing.AvoidBlockers ? collision.Blockers : null;
        _blockerMargin = profile.BodyRadius + profile.Pathing.BlockerMargin;
        CollisionWorld solid = collision.WithoutFoliage;
        _detours = new ArcRouteDetours(new AirPathfinder(octree, profile.Pathing, solid, profile.BodyRadius), route, _speed,
            (from, to) => !InBlockers(from, to) && solid.SweepSphere(from.ToVector3D(), (from == to ? to + new Double3(0, 0, 1) : to).ToVector3D(), profile.BodyRadius,
                GameCollisionChannels.Minion, CollisionComplexity.Simple) is null);
    }

    /// <summary>Whether it is on its way to a point off the route along a path, or still looking for one.</summary>
    public bool FollowsPath => _goal is not null && !_goalDirect;

    /// <summary>The pathing of a flight along a route, or null when there is no air navigation for it.</summary>
    /// <param name="profile">How the ARC moves.</param>
    /// <param name="route">Its route.</param>
    /// <param name="collision">The map's collision, which its paths keep its body clear of (<see cref="CollisionWorld.Air"/> is its air navigation), or null.</param>
    public static ArcFlightPathing? For(ArcMovementProfile profile, ArcHomePoints route, CollisionWorld? collision) =>
        collision?.Air?.For(profile.BodyRadius) is { } octree ? new ArcFlightPathing(octree, profile, route, collision) : null;

    /// <summary>A point moved to the nearest free air, when it lies in blocked space and free air is near.</summary>
    public Double3 Free(Double3 point) => _finder.Octree.NearestFree(point, MaxTargetShift) ?? point;

    /// <summary>
    /// A point it picks to head for, moved out of the bushes and tree canopies it lies in (with its body and margin) into
    /// free air, by at most as far as a point may be moved to reach free air; the point itself when it lies in none; null
    /// when it cannot be moved out.
    /// </summary>
    public Double3? Unblocked(Double3 point)
    {
        if (_blockers is null || !_blockers.Inside(point, _blockerMargin))
        {
            return point;
        }

        return _blockers.Outside(point, _blockerMargin) is { } moved && (moved - point).Length() <= MaxTargetShift && _finder.Octree.Locate(moved).IsFree ? moved : null;
    }

    /// <summary>Whether a point lies in a bush or tree canopy, with its body and margin.</summary>
    public bool InBlocker(Double3 point) => _blockers?.Inside(point, _blockerMargin) == true;

    /// <summary>Whether a point of the route lies on a blocked stretch (<see cref="ArcRouteDetours.Blocked"/>).</summary>
    public bool Blocked(double along) => _detours.Blocked(along);

    /// <summary>
    /// Gives up the detour it is on and its path to the point it heads for, flying straight there: for when it is held
    /// back on its way.
    /// </summary>
    public void Abandon()
    {
        _detours.Abandon();
        if (_goal is not null)
        {
            (_goalPath, _goalSearch, _goalDirect) = (null, null, true);
        }
    }

    /// <summary>Forgets the detour it is on and the way to the point it headed for, after something else moved it.</summary>
    public void Reset()
    {
        _detours.Reset();
        (_goal, _goalSearch, _goalPath, _rejoining) = (null, null, null, false);
    }

    /// <summary>Spends one movement step's search budget: first on its route's detours, then on its way to the point it heads for.</summary>
    /// <param name="along">How far along the route it is on its leg, or null off the route.</param>
    /// <param name="direction">The way it flies along the route (1 or −1).</param>
    public void Step(double? along, int direction)
    {
        int budget = _finder.Settings.ExpansionsPerStep;
        if (along is { } at)
        {
            budget -= _detours.Search(at, direction, budget);
        }

        if (budget <= 0 || _goalSearch is not { } search || search.Continue(budget) == AirPathStatus.Searching)
        {
            return;
        }

        (_goalPath, _goalSearch, _goalProgress) = (search.Path, null, 0);
        _goalDirect = _goalPath is null;
    }

    /// <summary>On a leg, the point to steer for while it follows a detour, or null while it keeps to the route line (<see cref="ArcRouteDetours.Follow"/>).</summary>
    public Double3? Follow(Double3 position, ref double along, double end, double ahead)
    {
        if (_detours.Follow(position, ref along, end, ahead) is not { } point)
        {
            return null;
        }

        // On a detour it no longer heads back to the route.
        if (_rejoining)
        {
            (_rejoining, _goal, _goalSearch, _goalPath) = (false, null, null, null);
        }

        return point;
    }

    /// <summary>
    /// On a leg off its detours, when the straight way to the point it steers for on the route is blocked: the point to
    /// steer for on a path to that point (kept while it follows the path, even as the point on the route moves on), or null
    /// while it flies straight, looks for a path, or after it found none.
    /// </summary>
    /// <param name="position">Where it is.</param>
    /// <param name="aim">The point it steers for on the route.</param>
    /// <param name="ahead">How far ahead on the path it steers, in centimetres.</param>
    public Double3? Rejoin(Double3 position, Double3 aim, double ahead)
    {
        if (_rejoining && _goal is { } goal)
        {
            if (Toward(position, goal, ahead) is { } way && way.Remaining > ahead)
            {
                return way.Aim;
            }

            if (_goalSearch is not null)
            {
                return null;
            }

            // At the path's end, or without a path: back to the route.
            _rejoinPause = _goalPath is null ? RejoinPauseSteps : 0;
            (_rejoining, _goal, _goalPath) = (false, null, null);
            return null;
        }

        if (_rejoinPause > 0)
        {
            _rejoinPause--;
            return null;
        }

        AirOctree octree = _finder.Octree;
        if ((octree.SegmentClear(position, aim) && !InBlockers(position, aim)) || !octree.Locate(position).IsFree || !octree.Locate(aim).IsFree)
        {
            return null;
        }

        _rejoining = true;
        _ = Toward(position, aim, ahead);
        return null;
    }

    /// <summary>
    /// Off the route, on its way to a point: the point a distance ahead on its path there and the length of path left, or
    /// null while it flies straight (the straight way was clear when the point was picked, or either end lay in blocked
    /// space), is still looking for a path, or found none.
    /// </summary>
    /// <param name="position">Where it is.</param>
    /// <param name="target">The point it heads for.</param>
    /// <param name="ahead">How far ahead on the path it steers, in centimetres.</param>
    public (Double3 Aim, double Remaining)? Toward(Double3 position, Double3 target, double ahead)
    {
        if (_goal != target)
        {
            (_goal, _goalSearch, _goalPath) = (target, null, null);
            // Where either end lies in blocked space, the free space nearest it may be out of reach (past a floor or a
            // wall), so it flies straight there with its collision.
            AirOctree octree = _finder.Octree;
            _goalDirect = (octree.SegmentClear(position, target) && !InBlockers(position, target)) || !octree.Locate(position).IsFree || !octree.Locate(target).IsFree;
            _goalSearch = _goalDirect ? null : _finder.Begin(position, target, _speed);
        }

        if (_goalPath is not { } path)
        {
            return null;
        }

        _goalProgress = Math.Clamp(path.Project(position), _goalProgress, _goalProgress + ahead);
        if ((position - path.At(_goalProgress)).Length() <= LeaveDistance)
        {
            return (path.At(_goalProgress + ahead), path.Length - _goalProgress);
        }

        // Pushed far off its path: it flies straight on.
        (_goalPath, _goalDirect) = (null, true);
        return null;
    }

    // Whether the way from one point to another, or the point it ends at, lies in bushes or tree canopies (with its body
    // and margin).
    private bool InBlockers(Double3 from, Double3 to) => _blockers is not null && (_blockers.Inside(to, _blockerMargin) || _blockers.InsideLength(from, to, _blockerMargin) > 0);
}
