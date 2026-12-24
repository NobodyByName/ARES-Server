using System.Numerics;
using Ares.Common.Maps;

namespace Ares.Common.Testing;

/// <summary>
/// Builds made-up ground navigation meshes for logic tests from their polygons: those that share an edge are joined, and
/// edges that only overlap are joined by the passages given.
/// </summary>
public static class SyntheticGround
{
    /// <summary>The name of the agent size the meshes are for.</summary>
    public const string Agent = "Test";

    /// <summary>The radius of the agents the meshes are for.</summary>
    public const double AgentRadius = 50;

    /// <summary>Builds a mesh.</summary>
    /// <param name="polygons">Each polygon's corners, with the polygon to the right of its edges (X to the right, Y up).</param>
    /// <param name="passages">The passages between corners, counted through the polygons.</param>
    /// <param name="links">The links.</param>
    /// <param name="closed">Polygons without any flag.</param>
    /// <param name="agent">The name of the agent size it is for.</param>
    public static GroundNavigationMesh Build(IReadOnlyList<Vector3[]> polygons, IReadOnlyList<GroundPassage>? passages = null, IReadOnlyList<GroundLink>? links = null,
        IReadOnlyCollection<int>? closed = null, string agent = Agent)
    {
        List<Vector3> vertices = [.. polygons.SelectMany(polygon => polygon).Distinct()];
        Dictionary<(Vector3 From, Vector3 To), int> edges = [];
        List<GroundPolygon> shapes = [];
        int corners = 0;
        for (int index = 0; index < polygons.Count; index++)
        {
            Vector3[] polygon = polygons[index];
            shapes.Add(new GroundPolygon(corners, (byte)polygon.Length, 0, 0, 0, 0, 63, (ushort)(closed?.Contains(index) == true ? 0 : 1)));
            corners += polygon.Length;
            for (int corner = 0; corner < polygon.Length; corner++)
            {
                edges.Add((polygon[corner], polygon[(corner + 1) % polygon.Length]), index);
            }
        }

        return new GroundNavigationMesh(new GroundAgent(agent, AgentRadius, 100, 40), [.. vertices], [.. shapes],
            [.. polygons.SelectMany(polygon => polygon).Select(corner => vertices.IndexOf(corner))],
            [
                .. polygons.SelectMany(polygon => polygon.Select((corner, at) =>
                    edges.GetValueOrDefault((polygon[(at + 1) % polygon.Length], corner), GroundNavigationMesh.NoNeighbour))),
            ],
            [], [], [.. passages ?? []], [.. links ?? []]);
    }

    /// <summary>An upright rectangle at a height.</summary>
    /// <param name="lowX">Its lesser X.</param>
    /// <param name="lowY">Its lesser Y.</param>
    /// <param name="highX">Its greater X.</param>
    /// <param name="highY">Its greater Y.</param>
    /// <param name="z">Its height.</param>
    /// <returns>Its corners from the lowest one along the lesser X, the greater Y, the greater X and the lesser Y.</returns>
    public static Vector3[] Rectangle(float lowX, float lowY, float highX, float highY, float z = 0) =>
        [new(lowX, lowY, z), new(lowX, highY, z), new(highX, highY, z), new(highX, lowY, z)];
}
