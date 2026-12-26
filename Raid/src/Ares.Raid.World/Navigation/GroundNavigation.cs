using Ares.Common.Maps;
using Ares.Raid.World.Collision;
using Ares.Structs.Core.Geometry;

namespace Ares.Raid.World.Navigation;

/// <summary>
/// Finds ways over a <see cref="GroundMesh"/>: an A* search over its polygons, whose way is then pulled tight, so that it
/// runs straight between corners of the mesh. Those corners are already the agent's radius away from walls and ledges.
/// It keeps its working memory between searches: ARCs that move on one thread can share it, other threads need their own.
/// </summary>
/// <remarks>
/// A search steps from polygon to polygon and enters each where the straight line to the goal, or the nearest point to
/// it, crosses the opening. A way is therefore short, but not always the shortest. Two places in different regions of the
/// mesh are known to have no way between them without searching.
/// </remarks>
public sealed class GroundNavigation : IGroundPaths
{
    /// <summary>How many polygons a search looks at before it gives up, unless told otherwise.</summary>
    private const int DefaultMaxExpansions = 8192;

    /// <summary>How far from the ground the ends of a way may be, unless told otherwise, in centimetres.</summary>
    private const double DefaultEndReach = 300;

    // Something farther than this from the ground is off it, in centimetres, and it comes back onto it from this many times its radius away.
    private const double OffGround = 30;
    private const double ReturnRadii = 2;

    // Corners nearer to each other than this are one, in centimetres.
    private const double SamePlace = 1;

    // Where a polygon without a bridge is entered from, and the first one of a way.
    private const int Anywhere = -1;

    private readonly GroundMesh _mesh;
    private readonly int _maxExpansions;
    private readonly double _endReach;
    private readonly List<Node> _nodes = [];

    // By polygon. One with a bridge has a node for each polygon it is entered from: what can be reached from one bank may be out
    // of reach from the other.
    private readonly Dictionary<(int Polygon, int From), int> _nodeOfPolygon = [];
    private readonly PriorityQueue<int, double> _open = new();
    private readonly List<GroundCrossing> _way = [];
    private readonly List<Vector3D> _corners = [];

    /// <summary>A path finder over a mesh.</summary>
    /// <param name="mesh">The mesh for the ARC's size.</param>
    /// <param name="maxExpansions">How many polygons a search looks at before it gives up and finds no way.</param>
    /// <param name="endReach">How far from the ground the ends of a way may be, in centimetres.</param>
    public GroundNavigation(GroundMesh mesh, int maxExpansions = DefaultMaxExpansions, double endReach = DefaultEndReach)
    {
        ArgumentNullException.ThrowIfNull(mesh);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(maxExpansions);
        ArgumentOutOfRangeException.ThrowIfNegative(endReach);
        _mesh = mesh;
        _maxExpansions = maxExpansions;
        _endReach = endReach;
    }

    /// <summary>How many polygons the last search looked at.</summary>
    public int Expansions { get; private set; }

    /// <summary>The bridges that move on the mesh, with whether the bridges of a group lie flat now, or null when it leads over none. No way goes over one that does not.</summary>
    public (GroundDecks Decks, Func<int, bool> IsFlat)? Bridges { get; init; }

    /// <inheritdoc/>
    public double StepHeight => _mesh.StepHeight;

    /// <inheritdoc/>
    /// <remarks>
    /// The way ends at the place nearest to <paramref name="to"/> that can be reached: beside a rock its top cannot be
    /// reached from, or before a door it cannot pass, when that is within reach. It begins with the nearest place on the
    /// mesh only when <paramref name="from"/> is further off it than the mesh keeps from walls.
    /// </remarks>
    public IReadOnlyList<Vector3D> Find(Vector3D from, Vector3D to)
    {
        Expansions = 0;
        Double3 here = Double3.From(from);
        return _mesh.Locate(here, _endReach) is { } start && _mesh.Locate(Double3.From(to), _endReach, _mesh.RegionOf(start.Polygon)) is { } goal
            ? Way(start, goal, Distance(here, start.Position) > _mesh.AgentRadius)
            : [];
    }

    /// <inheritdoc/>
    public IReadOnlyList<Vector3D> Approach(Vector3D from, Vector3D to, double reach)
    {
        Expansions = 0;
        (Double3 here, Double3 there) = (Double3.From(from), Double3.From(to));
        double back = Math.Max(_endReach, ReturnRadii * _mesh.AgentRadius);
        if (_mesh.Locate(here, back) is not { } start)
        {
            return [];
        }

        bool off = Distance(here, start.Position) > OffGround;
        GroundPlace? goal = _mesh.Locate(there, reach, _mesh.RegionOf(start.Polygon));

        // Off the ground, it need not come back onto the nearest piece, such as the top of a rock, when that does not lead there.
        if (off && _mesh.Locate(there, reach) is { } nearest && _mesh.RegionOf(nearest.Polygon) != _mesh.RegionOf(start.Polygon)
            && _mesh.Locate(here, back, _mesh.RegionOf(nearest.Polygon), level: true) is { } other)
        {
            (start, goal) = (other, nearest);
        }

        return goal is { } end ? Way(start, end, off) : [];
    }

    // The corners from one place to another, with the first place when the ARC has to come there first.
    private IReadOnlyList<Vector3D> Way(GroundPlace start, GroundPlace goal, bool comesBack)
    {
        if (!Search(start, goal))
        {
            return [];
        }

        _corners.Clear();
        if (comesBack)
        {
            _corners.Add(start.Position.ToVector3D());
        }

        Double3 at = start.Position;
        int first = 0;
        for (int index = 0; index < _way.Count; index++)
        {
            if (_way[index] is not { IsLink: true } link)
            {
                continue;
            }

            Pull(at, link.Left, first, index);
            _corners.Add(link.Right.ToVector3D());
            (at, first) = (link.Right, index + 1);
        }

        Pull(at, goal.Position, first, _way.Count);
        return [.. _corners];
    }

    /// <inheritdoc/>
    public Vector3D? Nearest(Vector3D point, double maxDistance) => _mesh.Nearest(point, maxDistance);

    /// <inheritdoc/>
    public GroundSpot? Spot(Vector3D point, double maxDistance, int? piece) =>
        _mesh.Locate(Double3.From(point), maxDistance, piece, level: true) is { } place ? new GroundSpot(place.Position.ToVector3D(), _mesh.RegionOf(place.Polygon)) : null;

    /// <inheritdoc/>
    public bool IsRoomy(int piece) => _mesh.IsRoomy(piece);

    /// <inheritdoc/>
    public Vector3D? Start(Vector3D near, IReadOnlyList<Vector3D> places, double maxDistance)
    {
        ArgumentNullException.ThrowIfNull(places);
        if (places.Select(place => _mesh.Locate(Double3.From(place), maxDistance)).OfType<GroundPlace>().GroupBy(place => _mesh.RegionOf(place.Polygon)).MaxBy(region => region.Count()) is not { } most)
        {
            return null;
        }

        Double3 from = Double3.From(near);
        return (_mesh.Locate(from, maxDistance, most.Key)?.Position ?? most.MinBy(place => (place.Position - from).LengthSquared()).Position).ToVector3D();
    }

    // Distance seen from above.
    private static double Distance(Double3 from, Double3 to) => Math.Sqrt(((to.X - from.X) * (to.X - from.X)) + ((to.Y - from.Y) * (to.Y - from.Y)));

    // Positive when the point is to the left of the line from one place to another, negative to its right.
    private static double Turn(Double3 from, Double3 to, Double3 point) => ((to.X - from.X) * (point.Y - from.Y)) - ((to.Y - from.Y) * (point.X - from.X));

    // Where the straight line from a place to the goal crosses an opening, or the end of the opening nearest to that.
    private static Double3 Enter(GroundCrossing opening, Double3 from, Double3 goal)
    {
        double left = Turn(from, goal, opening.Left);
        double right = Turn(from, goal, opening.Right);
        double share = left > 0 && right < 0 ? left / (left - right) : left <= 0 && right < 0 ? 0 : left > 0 ? 1 : 0.5;
        return opening.Left + ((opening.Right - opening.Left) * share);
    }

    // Whether a step on a polygon goes over a bridge that does not lie flat.
    private bool OverGap(int polygon, Double3 from, Double3 to) => Bridges is { } bridges && bridges.Decks.Crosses(polygon, from, to, bridges.IsFlat);

    // Finds the crossings from one place to another.
    private bool Search(GroundPlace start, GroundPlace goal)
    {
        _nodes.Clear();
        _nodeOfPolygon.Clear();
        _open.Clear();
        _way.Clear();
        Visit(start.Polygon, Anywhere, new Node(start.Position, 0, -1, default, false), goal.Position);
        while (_open.TryDequeue(out int index, out _))
        {
            Node node = _nodes[index];
            if (node.Closed)
            {
                continue;
            }

            int polygon = index == 0 ? start.Polygon : node.Crossing.Polygon;
            if (polygon == goal.Polygon && !OverGap(polygon, node.Position, goal.Position))
            {
                for (; index != 0; index = _nodes[index].Parent)
                {
                    _way.Add(_nodes[index].Crossing);
                }

                _way.Reverse();
                return true;
            }

            if (++Expansions >= _maxExpansions)
            {
                return false;
            }

            _nodes[index] = node with { Closed = true };
            for (int side = 0; _mesh.TryCrossing(polygon, side, out int number); side++)
            {
                GroundCrossing crossing = _mesh.Crossing(polygon, number);
                if (crossing.Polygon == GroundNavigationMesh.NoNeighbour)
                {
                    continue;
                }

                Double3 leaves = crossing.IsLink ? crossing.Left : Enter(crossing, node.Position, goal.Position);
                Double3 enters = crossing.IsLink ? crossing.Right : leaves;
                if (OverGap(polygon, node.Position, leaves))
                {
                    continue;
                }

                double cost = node.Cost + (leaves - node.Position).Length() + (enters - leaves).Length();
                Visit(crossing.Polygon, polygon, new Node(enters, cost, index, crossing, false), goal.Position);
            }
        }

        return false;
    }

    // Keeps a way to a polygon when it is the first or a shorter one.
    private void Visit(int polygon, int from, Node node, Double3 goal)
    {
        (int, int) key = (polygon, Bridges is { } bridges && bridges.Decks.LiesOn(polygon) ? from : Anywhere);
        if (!_nodeOfPolygon.TryGetValue(key, out int index))
        {
            index = _nodes.Count;
            _nodeOfPolygon[key] = index;
            _nodes.Add(node);
        }
        else if (!_nodes[index].Closed && node.Cost < _nodes[index].Cost)
        {
            _nodes[index] = node;
        }
        else
        {
            return;
        }

        _open.Enqueue(index, node.Cost + (goal - node.Position).Length());
    }

    // Pulls the way through some of the openings tight and adds its corners and its end. Seen from the last corner, the
    // openings so far leave a wedge between a left and a right side; an opening beyond one side makes that side a corner.
    private void Pull(Double3 from, Double3 to, int first, int end)
    {
        (Double3 corner, Double3 left, Double3 right) = (from, from, from);
        (int leftAt, int rightAt) = (first - 1, first - 1);
        int before = _corners.Count;
        for (int index = first; index <= end; index++)
        {
            (Double3 nextLeft, Double3 nextRight) = index < end ? (_way[index].Left, _way[index].Right) : (to, to);
            if (Turn(corner, right, nextRight) >= 0)
            {
                if (Distance(corner, right) > SamePlace && Turn(corner, left, nextRight) >= 0)
                {
                    AddCorner(left, corner);
                    (corner, right, index, rightAt) = (left, left, leftAt, leftAt);
                    continue;
                }

                (right, rightAt) = (nextRight, index);
            }

            if (Turn(corner, left, nextLeft) > 0)
            {
                continue;
            }

            if (Distance(corner, left) > SamePlace && Turn(corner, right, nextLeft) <= 0)
            {
                AddCorner(right, corner);
                (corner, left, index, leftAt) = (right, right, rightAt, rightAt);
                continue;
            }

            (left, leftAt) = (nextLeft, index);
        }

        // The end can already be the last corner: it is one when it closes the wedge.
        if (_corners.Count == before || Distance(corner, to) > SamePlace)
        {
            _corners.Add(to.ToVector3D());
        }
    }

    // Adds a corner unless it is where the way already is.
    private void AddCorner(Double3 corner, Double3 before)
    {
        if (Distance(before, corner) > SamePlace)
        {
            _corners.Add(corner.ToVector3D());
        }
    }

    /// <summary>A polygon the search has reached: where it is entered, the length of the way there, the node and the crossing it is entered from, and whether it has been looked at.</summary>
    private readonly record struct Node(Double3 Position, double Cost, int Parent, GroundCrossing Crossing, bool Closed);
}
