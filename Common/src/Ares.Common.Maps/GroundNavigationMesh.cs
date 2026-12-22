using System.Collections.Immutable;
using System.Numerics;

namespace Ares.Common.Maps;

/// <summary>The size of the agents a ground navigation mesh is built for, in centimetres.</summary>
/// <param name="Name">The game's name for the size.</param>
/// <param name="Radius">The agents' radius.</param>
/// <param name="Height">The agents' height.</param>
/// <param name="StepHeight">The highest step the agents climb.</param>
public sealed record GroundAgent(string Name, double Radius, double Height, double StepHeight);

/// <summary>
/// One convex polygon of a ground navigation mesh. Between its corners the ground may rise and fall: then it has height
/// points and triangles that follow it more closely.
/// </summary>
/// <param name="FirstCorner">Index of its first corner in the mesh's corner lists; its corners follow each other there.</param>
/// <param name="CornerCount">How many corners it has, at least three.</param>
/// <param name="FirstHeightPoint">Index of its first height point, the others following.</param>
/// <param name="HeightPointCount">How many height points it has.</param>
/// <param name="FirstTriangle">Index of its first triangle, the others following.</param>
/// <param name="TriangleCount">How many triangles it has, none without height points.</param>
/// <param name="Area">The game's number for the kind of ground.</param>
/// <param name="Flags">What the ground allows; an agent cannot be on ground without any flag.</param>
public readonly record struct GroundPolygon(int FirstCorner, byte CornerCount, int FirstHeightPoint, byte HeightPointCount, int FirstTriangle, byte TriangleCount,
    byte Area, ushort Flags);

/// <summary>
/// A triangle of a polygon's surface. Its ends are numbered through the polygon's corners first, then its height points.
/// </summary>
/// <param name="First">The first end.</param>
/// <param name="Second">The second end.</param>
/// <param name="Third">The third end.</param>
public readonly record struct GroundTriangle(byte First, byte Second, byte Third);

/// <summary>
/// An opening between two polygons whose edges lie along each other without sharing their corners, as where two tiles of
/// the mesh meet: agents pass where the edges overlap, both ways. An edge runs from its corner to the polygon's next one.
/// </summary>
/// <param name="Corner">Corner index of the one edge.</param>
/// <param name="OtherCorner">Corner index of the other edge.</param>
public readonly record struct GroundPassage(int Corner, int OtherCorner);

/// <summary>
/// A way between two places that the ground does not join by itself, such as through a door.
/// </summary>
/// <param name="Start">Where it starts, in world centimetres.</param>
/// <param name="End">Where it ends, in world centimetres.</param>
/// <param name="Radius">How far from the ground either end may be, in centimetres.</param>
/// <param name="TwoWay">Whether it can also be taken from its end to its start.</param>
/// <param name="Area">The game's number for the kind of link.</param>
/// <param name="Flags">What the link allows.</param>
public readonly record struct GroundLink(Vector3 Start, Vector3 End, float Radius, bool TwoWay, byte Area, ushort Flags);

/// <summary>
/// The ground agents of one size can be on, as the game ships it: convex polygons, joined along their edges. Its border is
/// already the agent's radius away from walls and ledges, so the agent's centre may go anywhere on it. Its height is close
/// to the floor's, but not the same. Lengths are centimetres, Z is up.
/// </summary>
public sealed class GroundNavigationMesh
{
    /// <summary>The neighbour of an edge that no polygon shares.</summary>
    public const int NoNeighbour = -1;

    /// <summary>The fewest corners of a polygon.</summary>
    public const int MinCorners = 3;

    /// <summary>Creates a mesh and checks its structure.</summary>
    /// <param name="agent">The agents it is for.</param>
    /// <param name="vertices">The vertices.</param>
    /// <param name="polygons">The polygons, their corners, height points and triangles following each other in the lists.</param>
    /// <param name="cornerVertices">Each corner's vertex.</param>
    /// <param name="cornerNeighbours">The polygon across the edge from each corner to the next, or <see cref="NoNeighbour"/>.</param>
    /// <param name="heightPoints">The polygons' height points.</param>
    /// <param name="triangles">The polygons' triangles.</param>
    /// <param name="passages">The openings between edges that do not share their corners.</param>
    /// <param name="links">The ways between places the ground does not join.</param>
    /// <exception cref="ArgumentException">A value is out of range, or the parts do not fit together.</exception>
    public GroundNavigationMesh(GroundAgent agent, ImmutableArray<Vector3> vertices, ImmutableArray<GroundPolygon> polygons, ImmutableArray<int> cornerVertices,
        ImmutableArray<int> cornerNeighbours, ImmutableArray<Vector3> heightPoints, ImmutableArray<GroundTriangle> triangles, ImmutableArray<GroundPassage> passages,
        ImmutableArray<GroundLink> links)
    {
        ArgumentNullException.ThrowIfNull(agent);
        ArgumentException.ThrowIfNullOrEmpty(agent.Name);
        if (agent is not { Radius: >= 0, Height: >= 0, StepHeight: >= 0 } || !double.IsFinite(agent.Radius + agent.Height + agent.StepHeight))
        {
            throw new ArgumentException("The agent's size is not a size.", nameof(agent));
        }

        if (vertices.IsDefault || polygons.IsDefault || cornerVertices.IsDefault || cornerNeighbours.IsDefault || heightPoints.IsDefault || triangles.IsDefault
            || passages.IsDefault || links.IsDefault)
        {
            throw new ArgumentException("A part of the mesh is missing.", nameof(vertices));
        }

        Agent = agent;
        Vertices = vertices;
        Polygons = polygons;
        CornerVertices = cornerVertices;
        CornerNeighbours = cornerNeighbours;
        HeightPoints = heightPoints;
        Triangles = triangles;
        Passages = passages;
        Links = links;
        CheckLists();
        CheckPolygons();
    }

    /// <summary>The agents the mesh is built for.</summary>
    public GroundAgent Agent { get; }

    /// <summary>The vertices.</summary>
    public ImmutableArray<Vector3> Vertices { get; }

    /// <summary>
    /// The polygons, in the order of their corners. A polygon lies to the right of its edges, with X to the right and Y up.
    /// </summary>
    public ImmutableArray<GroundPolygon> Polygons { get; }

    /// <summary>Each corner's vertex.</summary>
    public ImmutableArray<int> CornerVertices { get; }

    /// <summary>The polygon across the edge from each corner to the polygon's next one, or <see cref="NoNeighbour"/>.</summary>
    public ImmutableArray<int> CornerNeighbours { get; }

    /// <summary>The polygons' height points: places on them, or on their edges, where the ground is not level with their corners.</summary>
    public ImmutableArray<Vector3> HeightPoints { get; }

    /// <summary>The triangles of the polygons that have height points.</summary>
    public ImmutableArray<GroundTriangle> Triangles { get; }

    /// <summary>The openings between edges that do not share their corners.</summary>
    public ImmutableArray<GroundPassage> Passages { get; }

    /// <summary>The ways between places the ground does not join.</summary>
    public ImmutableArray<GroundLink> Links { get; }

    private static bool IsFinite(Vector3 value) => float.IsFinite(value.X) && float.IsFinite(value.Y) && float.IsFinite(value.Z);

    // The polygons cover the lists of corners, height points and triangles exactly, and every place is finite.
    private void CheckLists()
    {
        (long corners, long heightPoints, long triangles) = (0, 0, 0);
        foreach (GroundPolygon polygon in Polygons)
        {
            if (polygon.CornerCount < MinCorners || polygon.FirstCorner != corners || polygon.FirstHeightPoint != heightPoints || polygon.FirstTriangle != triangles
                || (polygon.HeightPointCount == 0) != (polygon.TriangleCount == 0))
            {
                throw new ArgumentException($"A polygon of {Agent.Name} does not follow the one before it: {polygon}.");
            }

            corners += polygon.CornerCount;
            heightPoints += polygon.HeightPointCount;
            triangles += polygon.TriangleCount;
        }

        if (corners != CornerVertices.Length || corners != CornerNeighbours.Length || heightPoints != HeightPoints.Length || triangles != Triangles.Length)
        {
            throw new ArgumentException($"The polygons of {Agent.Name} have {corners} corners, {heightPoints} height points and {triangles} triangles, its lists do not.");
        }

        if (!Vertices.All(IsFinite) || !HeightPoints.All(IsFinite)
            || !Links.All(link => IsFinite(link.Start) && IsFinite(link.End) && float.IsFinite(link.Radius) && link.Radius >= 0))
        {
            throw new ArgumentException($"A place in {Agent.Name} is not finite.");
        }
    }

    // Every index points at something.
    private void CheckPolygons()
    {
        if (CornerVertices.Any(vertex => vertex < 0 || vertex >= Vertices.Length))
        {
            throw new ArgumentException($"A corner of {Agent.Name} is not one of its vertices.");
        }

        if (Passages.Any(passage => passage.Corner < 0 || passage.Corner >= CornerVertices.Length || passage.OtherCorner < 0 || passage.OtherCorner >= CornerVertices.Length))
        {
            throw new ArgumentException($"A passage of {Agent.Name} is not between two of its edges.");
        }

        for (int index = 0; index < Polygons.Length; index++)
        {
            GroundPolygon polygon = Polygons[index];
            foreach (int neighbour in CornerNeighbours.AsSpan(polygon.FirstCorner, polygon.CornerCount))
            {
                if (neighbour < NoNeighbour || neighbour >= Polygons.Length || neighbour == index)
                {
                    throw new ArgumentException($"The neighbour {neighbour} of polygon {index} of {Agent.Name} is not another of its polygons.");
                }
            }

            int ends = polygon.CornerCount + polygon.HeightPointCount;
            foreach (GroundTriangle triangle in Triangles.AsSpan(polygon.FirstTriangle, polygon.TriangleCount))
            {
                if (triangle.First >= ends || triangle.Second >= ends || triangle.Third >= ends)
                {
                    throw new ArgumentException($"A triangle of polygon {index} of {Agent.Name} is not between its {ends} corners and height points.");
                }
            }
        }
    }
}

/// <summary>The ground navigation meshes of one map, one per agent size. A map the game gives none has none.</summary>
public sealed class MapGroundNavigation
{
    /// <summary>Creates the meshes of a map.</summary>
    /// <param name="gameBuildId">The game build they were read from.</param>
    /// <param name="mapName">The map's world name.</param>
    /// <param name="meshes">The meshes, each for another agent size; they are ordered by its name.</param>
    /// <exception cref="ArgumentException">Two meshes are for the same agent size.</exception>
    public MapGroundNavigation(int gameBuildId, string mapName, IEnumerable<GroundNavigationMesh> meshes)
    {
        ArgumentException.ThrowIfNullOrEmpty(mapName);
        ArgumentNullException.ThrowIfNull(meshes);
        GameBuildId = gameBuildId;
        MapName = mapName;
        Meshes = [.. meshes.OrderBy(mesh => mesh.Agent.Name, StringComparer.Ordinal)];
        for (int index = 1; index < Meshes.Length; index++)
        {
            if (Meshes[index].Agent.Name == Meshes[index - 1].Agent.Name)
            {
                throw new ArgumentException($"{mapName} has two ground navigation meshes for {Meshes[index].Agent.Name}.", nameof(meshes));
            }
        }
    }

    /// <summary>The game build they were read from.</summary>
    public int GameBuildId { get; }

    /// <summary>The map's world name.</summary>
    public string MapName { get; }

    /// <summary>The agent size small ARCs on the ground use, such as rolling ones.</summary>
    public const string SmallAgent = "XS";

    /// <summary>The meshes, ordered by the name of their agent size.</summary>
    public ImmutableArray<GroundNavigationMesh> Meshes { get; }

    /// <summary>The mesh for an agent size, or null when the map has none for it.</summary>
    /// <param name="agent">The game's name for the size.</param>
    public GroundNavigationMesh? For(string agent) => Meshes.FirstOrDefault(mesh => mesh.Agent.Name == agent);
}
