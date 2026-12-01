using Ares.Common.Game.Enemies;
using Ares.Raid.World.Collision;
using Ares.Raid.World.Sight;

namespace Ares.Raid.World.Navigation;

/// <summary>Where a path search stands.</summary>
public enum AirPathStatus
{
    /// <summary>Still searching; continue it.</summary>
    Searching,

    /// <summary>Found a path (<see cref="AirPathSearch.Path"/>).</summary>
    Found,

    /// <summary>
    /// No path: an end lies in blocked space with no free space near it, the search ran out of cells to try or of effort,
    /// or the path it found runs into the collision it is checked against.
    /// </summary>
    Failed,
}

/// <summary>
/// One path search through an air navigation octree, run a budget of work at a time so that a long search spreads over
/// several ticks. It is an A* search over the octree's free leaf cells, large cells in open air and voxels near geometry
/// alike: each cell is entered at its point nearest the cell it is entered from, a step costs its length (times
/// <see cref="ArcPathingProfile.ClearanceCost"/> into the two smallest cell sizes, which lie next to geometry, plus
/// <see cref="ArcPathingProfile.BlockerCost"/> less one times its length inside bushes and tree canopies, given them), and
/// the estimate to the goal is the straight-line distance times <see cref="ArcPathingProfile.HeuristicWeight"/>. The path
/// found is then shortened, dropping every point the segment between its neighbours does not need while it stays clear,
/// and its corners are rounded into arcs of radius speed times <see cref="ArcPathingProfile.CornerSeconds"/>, smaller
/// where the arc would not stay clear, sharp where even a small one would not; neither a shortcut nor an arc runs further
/// inside bushes and tree canopies than the stretch of path it replaces. A segment is clear when it runs through free
/// cells and, given a collision check, the ARC's body with its clearance can fly it: free space keeps the voxel size from
/// geometry only at voxel centres. Between the points the search went through, where a shorter way is not clear, the path
/// keeps to the octree, unless even a thin line between them runs into the collision (the octree and the collision differ
/// in a few places, such as thin planes and doors): then the path fails. Each segment check counts as
/// <see cref="SegmentCheckCost"/> cells of work.
/// </summary>
public sealed class AirPathSearch
{
    /// <summary>The work one segment check counts as, in cell expansions.</summary>
    private const int SegmentCheckCost = 25;

    // How far from a blocked end the search looks for free space, in centimetres.
    private const double MaxEndShift = 1000;

    // Most halvings of a corner's arc before the corner stays sharp, and the largest turn one arc segment covers.
    private const int ArcAttempts = 3;
    private const double ArcStepRadians = 12 * Math.PI / 180;

    // Corners straighter than this cosine are left as they are.
    private const double StraightCosine = 0.9998;

    // Centimetres inside bushes and tree canopies a shortcut or an arc may add to the path it replaces.
    private const double InsideTolerance = 1;

    private readonly AirOctree _octree;
    private readonly ArcPathingProfile _settings;
    private readonly Func<Double3, Double3, bool, bool, bool>? _bodyClear;
    private readonly VisibilityBlockerIndex? _blockers;
    private readonly double _blockerMargin;
    private readonly double _cornerRadius;
    private readonly Double3 _from;
    private readonly bool _fromBlocked;
    private readonly Double3 _start;
    private readonly Double3 _goal;
    private readonly long _goalKey;
    private readonly Dictionary<long, Entry> _entries = [];
    private readonly PriorityQueue<long, double> _open = new();
    private readonly List<AirCell> _neighbours = [];
    private readonly List<Double3> _kept = [];
    private readonly List<Double3> _curved = [];
    private List<Double3>? _found;
    private int _at;
    private int _corner = 1;
    private int _checks;

    // How far the path found runs inside bushes and tree canopies up to each of its points.
    private double[] _foundInside = [];

    internal AirPathSearch(AirOctree octree, ArcPathingProfile settings, Func<Double3, Double3, bool, bool, bool>? bodyClear, VisibilityBlockerIndex? blockers,
        double blockerMargin, Double3 from, Double3 to, double speed)
    {
        _octree = octree;
        _settings = settings;
        _bodyClear = bodyClear;
        (_blockers, _blockerMargin) = (blockers, blockerMargin);
        _cornerRadius = Math.Max(0, speed) * settings.CornerSeconds;
        _from = from;
        if (octree.NearestFree(from, MaxEndShift) is not { } start || octree.NearestFree(to, MaxEndShift) is not { } goal)
        {
            Status = AirPathStatus.Failed;
            return;
        }

        (_start, _goal, _fromBlocked) = (start, goal, (from - start).LengthSquared() > 1e-6);
        AirCell first = octree.Locate(start);
        _goalKey = octree.Locate(goal).Key;
        _entries[first.Key] = new Entry(0, start, first.Key, first, false);
        _open.Enqueue(first.Key, Estimate(start));
    }

    /// <summary>Where the search stands.</summary>
    public AirPathStatus Status { get; private set; }

    /// <summary>
    /// The path once found: from the start given (through the nearest free point when it lies in blocked space) to the
    /// free point nearest the goal.
    /// </summary>
    public AirPath? Path { get; private set; }

    // Cells expanded so far.
    private int _expansions;

    /// <summary>Work done so far, in cell expansions (segment checks count as <see cref="SegmentCheckCost"/> each).</summary>
    public int Work => _expansions + (_checks * SegmentCheckCost);

    /// <summary>Runs the search on for about <paramref name="budget"/> cell expansions of work (one step of shaping the path may run over).</summary>
    /// <param name="budget">Work to do now, in cell expansions.</param>
    /// <returns>Where the search stands.</returns>
    public AirPathStatus Continue(int budget)
    {
        int stop = Work + budget;
        while (Status == AirPathStatus.Searching && Work < stop)
        {
            if (_found is null)
            {
                Search();
            }
            else if (_at < _found.Count - 1)
            {
                ShortcutStep();
            }
            else
            {
                CurveStep();
            }
        }

        return Status;
    }

    // Expands the next open cell.
    private void Search()
    {
        if (!_open.TryDequeue(out long key, out _))
        {
            Status = AirPathStatus.Failed;
            return;
        }

        Entry entry = _entries[key];
        if (entry.Closed)
        {
            return;
        }

        _entries[key] = entry with { Closed = true };
        _expansions++;
        if (key == _goalKey)
        {
            _found = Trace(key);
            _foundInside = new double[_found.Count];
            for (int index = 1; index < _found.Count; index++)
            {
                _foundInside[index] = _foundInside[index - 1] + Inside(_found[index - 1], _found[index]);
            }

            _kept.Add(_found[0]);
            return;
        }

        if (_expansions >= _settings.MaxExpansions)
        {
            Status = AirPathStatus.Failed;
            return;
        }

        Expand(entry);
    }

    private void Expand(Entry entry)
    {
        _neighbours.Clear();
        _octree.FreeNeighbours(entry.Cell, _neighbours);
        int fineDepth = _octree.Depth - 1;
        foreach (AirCell cell in _neighbours)
        {
            long key = cell.Key;
            bool known = _entries.TryGetValue(key, out Entry existing);
            if (known && existing.Closed)
            {
                continue;
            }

            Double3 position = key == _goalKey ? _goal : Nearest(cell, entry.Position);
            double step = ((position - entry.Position).Length() * (cell.Depth >= fineDepth ? _settings.ClearanceCost : 1))
                + ((_settings.BlockerCost - 1) * Inside(entry.Position, position));
            double cost = entry.Cost + step;
            if (known && cost >= existing.Cost)
            {
                continue;
            }

            _entries[key] = new Entry(cost, position, entry.Cell.Key, cell, false);
            _open.Enqueue(key, cost + Estimate(position));
        }
    }

    // The point of a cell nearest a point, kept half a voxel inside it (its centre for a voxel).
    private Double3 Nearest(AirCell cell, Double3 point)
    {
        double size = _octree.SizeAt(cell.Depth);
        double margin = Math.Min(size, _octree.VoxelSize) / 2;
        Double3 low = _octree.Minimum(cell) + (new Double3(1, 1, 1) * margin);
        Double3 high = low + (new Double3(1, 1, 1) * (size - (2 * margin)));
        return Double3.Max(low, Double3.Min(high, point));
    }

    private double Estimate(Double3 position) => (_goal - position).Length() * _settings.HeuristicWeight;

    // How far a segment runs inside bushes and tree canopies (grown by the body and its margin).
    private double Inside(Double3 from, Double3 to) => _blockers?.InsideLength(from, to, _blockerMargin) ?? 0;

    // Whether the straight way between two of the points the search went through runs no further inside bushes and tree
    // canopies than the path between them.
    private bool Shortcut(int from, int to) =>
        _blockers is null || Inside(_found![from], _found[to]) <= _foundInside[to] - _foundInside[from] + InsideTolerance;

    // The points the search went through, from the start given to the goal.
    private List<Double3> Trace(long goalKey)
    {
        List<Double3> points = [];
        long key = goalKey;
        while (true)
        {
            Entry entry = _entries[key];
            points.Add(entry.Position);
            if (entry.Parent == key)
            {
                break;
            }

            key = entry.Parent;
        }

        points.Reverse();
        if (points.Count == 1)
        {
            points.Insert(0, _start);
        }

        points[^1] = _goal;
        if (_fromBlocked)
        {
            points.Insert(0, _from);
        }

        return points;
    }

    // From the last kept point, keeps the farthest later point it reaches in a straight line that stays clear: the reach
    // doubles until a segment is not clear, then halves between the last clear and that one. When not even the next point
    // is clear, the path fails.
    private void ShortcutStep()
    {
        List<Double3> points = _found!;
        int last = points.Count - 1;
        Double3 from = points[_at];
        bool setOff = _at == 0;
        if (!Clear(from, points[_at + 1], setOff) && !Clear(from, points[_at + 1], setOff, withBody: false))
        {
            Status = AirPathStatus.Failed;
            return;
        }

        int clear = _at + 1;
        int blocked = -1;
        for (int reach = 2; blocked < 0 && clear < last; reach *= 2)
        {
            int probe = Math.Min(_at + reach, last);
            if (Clear(from, points[probe], setOff) && Shortcut(_at, probe))
            {
                clear = probe;
            }
            else
            {
                blocked = probe;
            }
        }

        while (blocked > clear + 1)
        {
            int middle = (clear + blocked) / 2;
            if (Clear(from, points[middle], setOff) && Shortcut(_at, middle))
            {
                clear = middle;
            }
            else
            {
                blocked = middle;
            }
        }

        _kept.Add(points[clear]);
        _at = clear;
    }

    // Rounds the next corner of the kept points into a quadratic arc between points on its two segments, as far from the
    // corner as the radius needs for the turn (at most half of either segment); an arc that does not stay clear is tried
    // smaller. After the last corner the path is done.
    private void CurveStep()
    {
        if (_curved.Count == 0)
        {
            _curved.Add(_kept[0]);
        }

        if (_corner >= _kept.Count - 1)
        {
            _curved.Add(_kept[^1]);
            Path = new AirPath(_curved);
            Status = AirPathStatus.Found;
            return;
        }

        Double3 corner = _kept[_corner];
        Double3 incoming = corner - _kept[_corner - 1];
        Double3 outgoing = _kept[_corner + 1] - corner;
        _corner++;
        double inLength = incoming.Length();
        double outLength = outgoing.Length();
        double cosine = inLength > 0 && outLength > 0 ? Double3.Dot(incoming, outgoing) / (inLength * outLength) : 1;
        if (_cornerRadius <= 0 || cosine > StraightCosine)
        {
            _curved.Add(corner);
            return;
        }

        double turn = Math.Acos(Math.Clamp(cosine, -1, 1));
        double reach = Math.Min(_cornerRadius * Math.Tan(Math.Min(turn, Math.PI * 0.9) / 2), Math.Min(inLength, outLength) / 2);
        List<Double3>? arc = null;
        for (int attempt = 0; attempt < ArcAttempts && arc is null; attempt++, reach /= 2)
        {
            arc = Arc(corner - (incoming * (reach / inLength)), corner, corner + (outgoing * (reach / outLength)), turn);
        }

        _curved.AddRange(arc ?? [corner]);
    }

    // The quadratic curve from one point to another bent toward a corner, in steps of at most ArcStepRadians of turn, or
    // null when a step does not stay clear.
    private List<Double3>? Arc(Double3 from, Double3 corner, Double3 to, double turn)
    {
        int steps = Math.Max(2, (int)Math.Ceiling(turn / ArcStepRadians));
        List<Double3> arc = [from];
        double inside = Inside(from, corner) + Inside(corner, to) + InsideTolerance;
        for (int step = 1; step <= steps; step++)
        {
            double t = (double)step / steps;
            Double3 point = (from * ((1 - t) * (1 - t))) + (corner * (2 * (1 - t) * t)) + (to * (t * t));
            inside -= Inside(arc[^1], point);
            if (!Clear(arc[^1], point, false) || inside < 0)
            {
                return null;
            }

            arc.Add(point);
        }

        return arc;
    }

    // Whether a segment runs through free cells and passes the collision check for the body with its clearance (one from
    // where the path sets off may start touching something, and in blocked space when the start given lies there), or,
    // between two points the search went through (which lie in neighbouring free cells), whether a thin line passes it.
    private bool Clear(Double3 from, Double3 to, bool setOff, bool withBody = true)
    {
        _checks++;
        return (!withBody || (setOff && _fromBlocked) || _octree.SegmentClear(from, to)) && (_bodyClear?.Invoke(from, to, setOff, withBody) ?? true);
    }

    /// <summary>A cell the search has reached: its cost from the start, where it is entered, the cell it is entered from (itself for the start), and whether it is expanded.</summary>
    private readonly record struct Entry(double Cost, Double3 Position, long Parent, AirCell Cell, bool Closed);
}
