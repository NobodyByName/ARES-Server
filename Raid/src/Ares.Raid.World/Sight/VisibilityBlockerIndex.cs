using Ares.Common.Game.Enemies;
using Ares.Common.Maps;
using Ares.Raid.World.Collision;
using Ares.Structs.Core.Geometry;

namespace Ares.Raid.World.Sight;

/// <summary>
/// The visibility blockers one raid's sight lines cross: a sphere around each blocker of the map's base cells and of the
/// raid's active data layers, its radius the tag's (<see cref="VisibilityBlockerRadii"/>) times the largest component of
/// its scale. They are the map's bushes and tree canopies, which have no collision, so flying ARCs also keep clear of
/// them. Indexed in a grid of vertical columns. Read-only after construction, so queries may run on any thread.
/// </summary>
public sealed class VisibilityBlockerIndex
{
    // Edge of a grid column, in centimetres.
    private const double CellSize = 1000;

    /// <summary>Most spheres <see cref="Outside"/> moves a point out of.</summary>
    private const int MaxEscapes = 6;

    private readonly Sphere[] _spheres;
    private readonly int[] _cellStarts;
    private readonly int[] _cellSpheres;

    // The lowest bottom and highest top of the spheres of each column.
    private readonly double[] _cellLows;
    private readonly double[] _cellHighs;
    private readonly double _minX;
    private readonly double _minY;
    private readonly int _columns;
    private readonly int _rows;

    /// <summary>Indexes a map's blockers for one raid.</summary>
    /// <param name="blockers">The map's blockers.</param>
    /// <param name="radii">The blockers' sizes.</param>
    /// <param name="activeDataLayers">Names of the raid's active data layers; blockers of other layers are left out. Null keeps the base map only.</param>
    public VisibilityBlockerIndex(MapVisibilityBlockers blockers, VisibilityBlockerRadii radii, IReadOnlyCollection<string>? activeDataLayers = null)
    {
        ArgumentNullException.ThrowIfNull(blockers);
        ArgumentNullException.ThrowIfNull(radii);
        HashSet<string> active = new(activeDataLayers ?? [], StringComparer.Ordinal);
        double[] tagRadii = [.. blockers.Tags.Select(radii.RadiusOf)];
        _spheres = [.. blockers.Blockers
            .Where(blocker => blocker.DataLayer == MapVisibilityBlockers.BaseMap || active.Contains(blockers.DataLayers[blocker.DataLayer]))
            .Select(blocker => new Sphere(Double3.From(blocker.Location),
                tagRadii[blocker.Tag] * Math.Max(Math.Abs(blocker.Scale.X), Math.Max(Math.Abs(blocker.Scale.Y), Math.Abs(blocker.Scale.Z)))))
            .Where(sphere => sphere.Radius > 0)];
        if (_spheres.Length == 0)
        {
            (_cellStarts, _cellSpheres, _cellLows, _cellHighs, _columns, _rows) = ([0, 0], [], [0], [0], 1, 1);
            return;
        }

        _minX = _spheres.Min(sphere => sphere.Center.X - sphere.Radius);
        _minY = _spheres.Min(sphere => sphere.Center.Y - sphere.Radius);
        _columns = Column(_spheres.Max(sphere => sphere.Center.X + sphere.Radius), _minX) + 1;
        _rows = Column(_spheres.Max(sphere => sphere.Center.Y + sphere.Radius), _minY) + 1;
        int[] counts = new int[(_columns * _rows) + 1];
        ForEachCell((_, cell) => counts[cell + 1]++);
        for (int cell = 1; cell < counts.Length; cell++)
        {
            counts[cell] += counts[cell - 1];
        }

        _cellStarts = counts;
        _cellSpheres = new int[counts[^1]];
        int[] filled = new int[_columns * _rows];
        ForEachCell((sphere, cell) => _cellSpheres[_cellStarts[cell] + filled[cell]++] = sphere);
        _cellLows = new double[_columns * _rows];
        _cellHighs = new double[_columns * _rows];
        Array.Fill(_cellLows, double.PositiveInfinity);
        Array.Fill(_cellHighs, double.NegativeInfinity);
        ForEachCell((index, cell) =>
        {
            Sphere sphere = _spheres[index];
            _cellLows[cell] = Math.Min(_cellLows[cell], sphere.Center.Z - sphere.Radius);
            _cellHighs[cell] = Math.Max(_cellHighs[cell], sphere.Center.Z + sphere.Radius);
        });
    }

    /// <summary>Number of blockers in the raid.</summary>
    public int Count => _spheres.Length;

    /// <summary>
    /// The length of a segment that lies inside blocker spheres, in centimetres: where spheres overlap, the shared stretch
    /// counts once.
    /// </summary>
    /// <param name="from">Start of the segment (an eye), in world centimetres.</param>
    /// <param name="to">End of the segment (a target), in world centimetres.</param>
    public double CrossedLength(Vector3D from, Vector3D to)
    {
        Double3 start = Double3.From(from);
        Double3 way = Double3.From(to) - start;
        double length = way.Length();
        if (length <= 0 || _spheres.Length == 0)
        {
            return 0;
        }

        Double3 direction = way * (1 / length);
        List<(double Enter, double Leave)> spans = [];
        foreach (int cell in Cells(start, Double3.From(to)))
        {
            for (int at = _cellStarts[cell]; at < _cellStarts[cell + 1]; at++)
            {
                Sphere sphere = _spheres[_cellSpheres[at]];
                Double3 offset = start - sphere.Center;
                double along = Double3.Dot(offset, direction);
                double discriminant = (along * along) - (offset.LengthSquared() - (sphere.Radius * sphere.Radius));
                if (discriminant <= 0)
                {
                    continue;
                }

                double root = Math.Sqrt(discriminant);
                double enter = Math.Max(0, -along - root);
                double leave = Math.Min(length, -along + root);
                if (leave > enter)
                {
                    spans.Add((enter, leave));
                }
            }
        }

        spans.Sort();
        double crossed = 0;
        double reached = 0;
        foreach ((double enter, double leave) in spans)
        {
            double begin = Math.Max(enter, reached);
            if (leave <= begin)
            {
                continue;
            }

            crossed += leave - begin;
            reached = leave;
        }

        return crossed;
    }

    /// <summary>
    /// The length of a segment that lies inside the spheres grown by a margin, in centimetres, each sphere counted on its
    /// own (where grown spheres overlap, the shared stretch counts for each).
    /// </summary>
    internal double InsideLength(Double3 from, Double3 to, double margin)
    {
        Double3 way = to - from;
        double length = way.Length();
        if (length <= 0 || _spheres.Length == 0)
        {
            return 0;
        }

        Double3 direction = way * (1 / length);
        (int x0, int x1, int y0, int y1) = Columns(Double3.Min(from, to), Double3.Max(from, to), margin);
        double low = Math.Min(from.Z, to.Z) - margin;
        double high = Math.Max(from.Z, to.Z) + margin;
        double inside = 0;
        for (int y = y0; y <= y1; y++)
        {
            for (int x = x0; x <= x1; x++)
            {
                int cell = (y * _columns) + x;
                if (high < _cellLows[cell] || low > _cellHighs[cell])
                {
                    continue;
                }

                for (int at = _cellStarts[cell]; at < _cellStarts[cell + 1]; at++)
                {
                    Sphere sphere = _spheres[_cellSpheres[at]];
                    Double3 offset = from - sphere.Center;
                    double radius = sphere.Radius + margin;
                    double along = Double3.Dot(offset, direction);
                    double discriminant = (along * along) - (offset.LengthSquared() - (radius * radius));
                    // A sphere filed in several of the columns counts in the first of them.
                    if (discriminant <= 0 || x != Math.Max(x0, Column(sphere.Center.X - sphere.Radius, _minX)) || y != Math.Max(y0, Column(sphere.Center.Y - sphere.Radius, _minY)))
                    {
                        continue;
                    }

                    double root = Math.Sqrt(discriminant);
                    inside += Math.Max(0, Math.Min(length, -along + root) - Math.Max(0, -along - root));
                }
            }
        }

        return inside;
    }

    /// <summary>Whether a point lies inside a sphere grown by a margin.</summary>
    internal bool Inside(Double3 point, double margin) => Containing(point, margin) >= 0;

    /// <summary>
    /// A point moved out of the spheres grown by a margin it lies in: straight away from each one's centre, but never down,
    /// to a centimetre outside it, again for a sphere that moves it into another, at most <see cref="MaxEscapes"/> times; or
    /// null when it is still inside one then.
    /// </summary>
    internal Double3? Outside(Double3 point, double margin)
    {
        for (int pass = 0; pass < MaxEscapes; pass++)
        {
            int index = Containing(point, margin);
            if (index < 0)
            {
                return point;
            }

            Sphere sphere = _spheres[index];
            Double3 offset = point - sphere.Center;
            Double3 away = offset with { Z = Math.Max(0, offset.Z) };
            away = away.LengthSquared() > 1e-6 ? away.Normalized() : new Double3(1, 0, 0);
            double radius = sphere.Radius + margin;
            double along = Double3.Dot(offset, away);
            double leave = -along + Math.Sqrt(Math.Max(0, (along * along) - (offset.LengthSquared() - (radius * radius))));
            point += away * (leave + 1);
        }

        return Containing(point, margin) < 0 ? point : null;
    }

    // The index of a sphere grown by a margin that a point lies inside, or -1.
    private int Containing(Double3 point, double margin)
    {
        if (_spheres.Length == 0)
        {
            return -1;
        }

        (int x0, int x1, int y0, int y1) = Columns(point, point, margin);
        for (int y = y0; y <= y1; y++)
        {
            for (int x = x0; x <= x1; x++)
            {
                int cell = (y * _columns) + x;
                if (point.Z + margin < _cellLows[cell] || point.Z - margin > _cellHighs[cell])
                {
                    continue;
                }

                for (int at = _cellStarts[cell]; at < _cellStarts[cell + 1]; at++)
                {
                    int index = _cellSpheres[at];
                    Sphere sphere = _spheres[index];
                    double radius = sphere.Radius + margin;
                    if ((point - sphere.Center).LengthSquared() < radius * radius)
                    {
                        return index;
                    }
                }
            }
        }

        return -1;
    }

    // The columns a box grown by a margin overlaps, clamped to the grid (an empty range when it lies outside it).
    private (int X0, int X1, int Y0, int Y1) Columns(Double3 low, Double3 high, double margin) =>
        (Math.Max(0, Column(low.X - margin, _minX)), Math.Min(_columns - 1, Column(high.X + margin, _minX)),
            Math.Max(0, Column(low.Y - margin, _minY)), Math.Min(_rows - 1, Column(high.Y + margin, _minY)));

    private static int Column(double value, double minimum) => (int)Math.Floor((value - minimum) / CellSize);

    // Calls back with every sphere and every grid cell its bounding square overlaps.
    private void ForEachCell(Action<int, int> visit)
    {
        for (int index = 0; index < _spheres.Length; index++)
        {
            Sphere sphere = _spheres[index];
            int x0 = Column(sphere.Center.X - sphere.Radius, _minX);
            int x1 = Column(sphere.Center.X + sphere.Radius, _minX);
            int y0 = Column(sphere.Center.Y - sphere.Radius, _minY);
            int y1 = Column(sphere.Center.Y + sphere.Radius, _minY);
            for (int x = x0; x <= x1; x++)
            {
                for (int y = y0; y <= y1; y++)
                {
                    visit(index, (y * _columns) + x);
                }
            }
        }
    }

    // The grid cells a segment's horizontal projection passes through, in order (a cell may come twice at a corner).
    private IEnumerable<int> Cells(Double3 from, Double3 to)
    {
        double fx = (from.X - _minX) / CellSize;
        double fy = (from.Y - _minY) / CellSize;
        double dx = ((to.X - _minX) / CellSize) - fx;
        double dy = ((to.Y - _minY) / CellSize) - fy;
        int x = (int)Math.Floor(fx);
        int y = (int)Math.Floor(fy);
        int endX = (int)Math.Floor(fx + dx);
        int endY = (int)Math.Floor(fy + dy);
        int stepX = Math.Sign(dx);
        int stepY = Math.Sign(dy);
        double deltaX = dx != 0 ? Math.Abs(1 / dx) : double.PositiveInfinity;
        double deltaY = dy != 0 ? Math.Abs(1 / dy) : double.PositiveInfinity;
        double nextX = dx > 0 ? (x + 1 - fx) * deltaX : dx < 0 ? (fx - x) * deltaX : double.PositiveInfinity;
        double nextY = dy > 0 ? (y + 1 - fy) * deltaY : dy < 0 ? (fy - y) * deltaY : double.PositiveInfinity;
        int limit = Math.Abs(endX - x) + Math.Abs(endY - y) + 1;
        for (int visited = 0; visited < limit; visited++)
        {
            if (x >= 0 && y >= 0 && x < _columns && y < _rows)
            {
                yield return (y * _columns) + x;
            }

            if (nextX < nextY)
            {
                (x, nextX) = (x + stepX, nextX + deltaX);
            }
            else
            {
                (y, nextY) = (y + stepY, nextY + deltaY);
            }
        }
    }

    private readonly record struct Sphere(Double3 Center, double Radius);
}
