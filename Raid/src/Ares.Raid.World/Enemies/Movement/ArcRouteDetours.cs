using Ares.Common.Game.Enemies;
using Ares.Raid.World.Collision;
using Ares.Raid.World.Navigation;

namespace Ares.Raid.World.Enemies.Movement;

/// <summary>
/// The detours of an idle flight's route (<see cref="ArcFlightPathing"/>): the stretches of the route that run through
/// blocked air navigation space, into what the flight's body collides with off foliage or through the bushes and tree
/// canopies it keeps clear of, found once when the flight
/// starts, and a path around each, searched for as the flight comes within <see cref="ArcPathingProfile.LookAhead"/> of
/// it and kept for the rest of the flight.
/// </summary>
/// <remarks>
/// On a leg, the point the flight steers for on the route entering a stretch with a detour, it takes the detour when it is
/// near it, joining it where it is nearest. On a detour it steers for a point ahead of the nearest one, and the point on
/// the route moves with it in step with its share of the detour. It leaves the detour at its end, at the end of its leg,
/// when it turns back, when it is pushed far off it, or when it is held back. On a stretch it is not on the detour of, it
/// looks for a path from where it is to where the stretch ends ahead and follows that (again when held back on it, a few
/// times); without one it keeps to the route line, which the flight raises over what it runs into on blocked stretches.
/// </remarks>
internal sealed class ArcRouteDetours
{
    // The route is checked every this many centimetres along it.
    private const double ScanStep = 100;

    // It takes a detour when it is this close to it (centimetres), and leaves one when it is this far from it.
    private const double JoinDistance = 500;
    private const double LeaveDistance = 500;

    // Most paths it looks for through one stretch while it is on it.
    private const int MaxRejoins = 3;

    private readonly AirPathfinder _finder;
    private readonly ArcHomePoints _route;
    private readonly double _speed;

    // The distances a loop's points repeat at around its first lap (none for an open route).
    private readonly double[] _shifts;
    private readonly Stretch[] _stretches;
    private readonly bool _allBlocked;
    private int _searchFor = -1;
    private AirPathSearch? _search;
    private Detour? _active;
    private int _skipped = -1;
    private int _rejoinedFor = -1;
    private int _rejoins;
    private Rejoin? _rejoin;

    /// <summary>Scans a route.</summary>
    /// <param name="finder">Finds the detours, keeping the flight's body clear of what it collides with along its route.</param>
    /// <param name="route">The route.</param>
    /// <param name="speed">The speed the flight flies its detours at, in centimetres per second.</param>
    /// <param name="bodyClear">Whether the flight's body can fly straight from one point to another along the route, clear of what it collides with and of the bushes and tree canopies it avoids.</param>
    public ArcRouteDetours(AirPathfinder finder, ArcHomePoints route, double speed, Func<Double3, Double3, bool> bodyClear)
    {
        _finder = finder;
        _route = route;
        _speed = speed;
        _shifts = route.Closed ? [0, -route.Length, route.Length] : [0];
        (_stretches, _allBlocked) = route.Line.Count < 2 || route.Length <= 0 ? ([], false) : Scan(finder.Octree, route, bodyClear, finder.Settings.DetourMargin);
    }

    /// <summary>Whether a point of the route lies on a blocked stretch, or anywhere on a route that is blocked from end to end.</summary>
    public bool Blocked(double along) => _allBlocked || Containing(along) is not null;

    /// <summary>Gives up the detour or path it is on, for when it is held back on it: it looks for a path on from where it is.</summary>
    public void Abandon()
    {
        if (_active is { } active)
        {
            (_skipped, _active, _rejoinedFor) = (active.StretchIndex, null, -1);
        }
    }

    /// <summary>Forgets the detour it is on, after something else moved it.</summary>
    public void Reset() => (_active, _rejoin) = (null, null);

    /// <summary>
    /// Spends search budget on the path through the stretch it is on, or else on the detour of the nearest stretch ahead
    /// on its leg that has none yet.
    /// </summary>
    /// <param name="along">How far along the route it is on its leg.</param>
    /// <param name="direction">The way it flies along the route (1 or −1).</param>
    /// <param name="budget">Most cells to expand.</param>
    /// <returns>Cells expanded.</returns>
    public int Search(double along, int direction, int budget)
    {
        if (_rejoin is { Search.Status: AirPathStatus.Searching } rejoin)
        {
            return Spend(rejoin.Search, budget);
        }

        if (NextUnsearched(along, direction) is not { } index)
        {
            return 0;
        }

        if (_searchFor != index)
        {
            Stretch stretch = _stretches[index];
            (_searchFor, _search) = (index, _finder.Begin(Double3.From(_route.PointAt(stretch.Start)), Double3.From(_route.PointAt(stretch.End)), _speed));
        }

        AirPathSearch search = _search!;
        int spent = Spend(search, budget);
        if (search.Status == AirPathStatus.Searching)
        {
            return spent;
        }

        _stretches[_searchFor] = _stretches[_searchFor] with { Path = search.Path, Searched = true };
        (_searchFor, _search) = (-1, null);
        return spent;
    }

    /// <summary>
    /// On a leg, the point to steer for while it follows a detour or a path through a stretch, or null while it keeps to
    /// the route line.
    /// </summary>
    /// <param name="position">Where it is.</param>
    /// <param name="along">The point it steers for on the route, a distance along it; moved along while it is on a detour.</param>
    /// <param name="end">Where its leg ends, a distance along the route.</param>
    /// <param name="ahead">How far ahead it steers, in centimetres.</param>
    public Double3? Follow(Double3 position, ref double along, double end, double ahead)
    {
        int sign = end >= along ? 1 : -1;
        if (_active is null && !Join(position, along, sign))
        {
            return null;
        }

        Detour detour = _active!;
        AirPath path = detour.Path;
        double length = path.Length;
        double projected = detour.Reversed ? length - path.Project(position) : path.Project(position);
        detour.Progress = Math.Clamp(projected, detour.Progress, detour.Progress + ahead);
        Double3 nearest = path.At(detour.Reversed ? length - detour.Progress : detour.Progress);
        bool done = detour.Progress >= length - 1;
        double share = length > 0 ? detour.Progress / length : 1;
        double moved = detour.Shift + detour.From + (share * (detour.To - detour.From));
        bool pastEnd = sign * (end - moved) <= 0;
        if (sign != detour.Sign || pastEnd || done || (position - nearest).Length() > LeaveDistance)
        {
            // Off the detour: at its end it carries on along the route from there, at its leg's end it may take it again on
            // its next leg; otherwise it keeps to the route line.
            along = pastEnd ? end : done ? detour.Shift + detour.To : along;
            (_skipped, _rejoinedFor) = done || pastEnd ? (-1, -1) : (detour.StretchIndex, _rejoinedFor);
            _active = null;
            return null;
        }

        along = moved;
        double aim = Math.Min(length, detour.Progress + ahead);
        return path.At(detour.Reversed ? length - aim : aim);
    }

    // Takes the detour of the stretch a point of the route enters when it is near it, else a path from where it is through
    // the stretch (looked for once per stretch); whether it now follows one.
    private bool Join(Double3 position, double along, int sign)
    {
        if (Containing(along) is not { } found)
        {
            (_skipped, _rejoinedFor, _rejoin, _rejoins) = (-1, -1, null, 0);
            return false;
        }

        (int index, double at) = found;

        Stretch stretch = _stretches[index];
        if (stretch.Path is not { } path)
        {
            return false;
        }

        if (index != _skipped)
        {
            double joined = path.Project(position);
            if ((position - path.At(joined)).Length() <= JoinDistance)
            {
                bool reversed = sign < 0;
                _active = new Detour(path, reversed, reversed ? stretch.End : stretch.Start, reversed ? stretch.Start : stretch.End, along - at, sign, index)
                {
                    Progress = reversed ? path.Length - joined : joined,
                };
                return true;
            }

            _skipped = index;
        }

        if (_rejoinedFor != index && _rejoins < MaxRejoins)
        {
            _rejoins++;
            double to = sign > 0 ? stretch.End : stretch.Start;
            _rejoinedFor = index;
            _rejoin = new Rejoin(_finder.Begin(position, Double3.From(_route.PointAt(to)), _speed), at, to, along - at, sign, index);
        }

        if (_rejoin is not { } rejoin || rejoin.Search.Status == AirPathStatus.Searching)
        {
            return false;
        }

        _rejoin = null;
        if (rejoin.StretchIndex != index || rejoin.Sign != sign)
        {
            // Looked for on another leg: it looks again for this one.
            _rejoinedFor = -1;
            return false;
        }

        if (rejoin.Search.Path is not { } through)
        {
            return false;
        }

        _active = new Detour(through, false, rejoin.From, rejoin.To, rejoin.Shift, sign, index);
        return true;
    }

    private static int Spend(AirPathSearch search, int budget)
    {
        int before = search.Work;
        search.Continue(budget);
        return Math.Max(1, search.Work - before);
    }

    // The stretch with no search result yet nearest ahead of a point of the route (or around it) within the look-ahead.
    private int? NextUnsearched(double along, int direction)
    {
        int? best = null;
        double nearest = double.PositiveInfinity;
        for (int index = 0; index < _stretches.Length; index++)
        {
            if (_stretches[index].Searched)
            {
                continue;
            }

            double ahead = AheadOf(along, direction, _stretches[index]);
            if (ahead <= _finder.Settings.LookAhead && ahead < nearest)
            {
                (best, nearest) = (index, ahead);
            }
        }

        return best;
    }

    // How far ahead along the route a stretch begins (0 inside it), following the route's loop.
    private double AheadOf(double along, int direction, Stretch stretch) =>
        _shifts.Select(shift => (Start: stretch.Start + shift, End: stretch.End + shift))
            .Select(span => along >= span.Start && along <= span.End ? 0 : direction > 0 ? span.Start - along : along - span.End)
            .Where(distance => distance >= 0)
            .DefaultIfEmpty(double.PositiveInfinity)
            .Min();

    // The stretch a point of the route lies on, and the point's distance in the stretch's terms.
    private (int Index, double Along)? Containing(double along)
    {
        for (int index = 0; index < _stretches.Length; index++)
        {
            foreach (double shift in _shifts)
            {
                double at = along - shift;
                if (at >= _stretches[index].Start && at <= _stretches[index].End)
                {
                    return (index, at);
                }
            }
        }

        return null;
    }

    // The stretches of the route that run through blocked space or into what the body collides with: the runs of points
    // every ScanStep that are blocked, or whose way from the point before is, each widened by the margin at both ends and
    // merged where they then overlap, and whether the whole route is blocked. A loop is scanned for one lap from a free
    // point, so a stretch may run past its end.
    private static (Stretch[] Stretches, bool AllBlocked) Scan(AirOctree octree, ArcHomePoints route, Func<Double3, Double3, bool> bodyClear, double margin)
    {
        double length = route.Length;
        int count = (int)Math.Ceiling(length / ScanStep) + (route.Closed ? 0 : 1);
        bool[] blocked = new bool[count];
        Double3 previous = Double3.From(route.PointAt(0));
        for (int index = 0; index < count; index++)
        {
            Double3 point = Double3.From(route.PointAt(route.Closed ? index * ScanStep : Math.Min(index * ScanStep, length)));
            Double3 from = index == 0 ? point : previous;
            blocked[index] = !octree.SegmentClear(from, point) || !bodyClear(from, point);
            previous = point;
        }

        int first = route.Closed ? Array.IndexOf(blocked, false) : 0;
        if (first < 0 || !blocked.Contains(false))
        {
            return ([], true);
        }

        List<Stretch> stretches = [];
        int? runStart = null;
        for (int step = 0; step <= count; step++)
        {
            int index = first + step;
            bool isBlocked = step < count && blocked[index % count];
            if (isBlocked)
            {
                runStart ??= index;
                continue;
            }

            if (runStart is not { } start)
            {
                continue;
            }

            double from = ((start - 1) * ScanStep) - margin;
            double to = (index * ScanStep) + margin;
            (from, to) = route.Closed ? (from, to) : (Math.Max(0, from), Math.Min(length, to));
            if (stretches.Count > 0 && from <= stretches[^1].End)
            {
                stretches[^1] = stretches[^1] with { End = to };
            }
            else
            {
                stretches.Add(new Stretch(from, to, null, false));
            }

            runStart = null;
        }

        return ([.. stretches], false);
    }

    /// <summary>A stretch of the route between two distances along it, its detour once searched, and whether it was searched.</summary>
    private readonly record struct Stretch(double Start, double End, AirPath? Path, bool Searched);

    /// <summary>
    /// A detour or path it follows: the path (flown end to start when reversed), the route distances (in the stretch's
    /// terms) where it sets off and arrives, the shift from those to the flight's own, the way it flies along the route, the
    /// stretch, and how far along the path it has come.
    /// </summary>
    private sealed record Detour(AirPath Path, bool Reversed, double From, double To, double Shift, int Sign, int StretchIndex)
    {
        public double Progress { get; set; }
    }

    /// <summary>A search for a path from where it is through a stretch, with where the path sets off and arrives on the route.</summary>
    private sealed record Rejoin(AirPathSearch Search, double From, double To, double Shift, int Sign, int StretchIndex);
}
