using Ares.Common.Maps;
using Ares.Structs.Game.Collision;

namespace Ares.Raid.World.Collision;

/// <summary>
/// The search trees over the triangles and hulls of a map's bodies, which let a query near a large body test only the
/// parts it can reach. They depend on the map alone, and building them takes far longer than indexing one raid's
/// placements (<see cref="CollisionWorld"/>), so they are built once and shared by every raid on the map. Read-only
/// after construction, so queries may run on any thread.
/// </summary>
public sealed class CollisionTrees
{
    private const float MinimumScale = 1e-6f;
    private const int MeshTreeMinimumTriangles = 16;
    private const int HullTreeMinimumHulls = 16;

    // Body units each hull's box grows by in its body's hull hierarchy, so rounding never drops a hull that the exact
    // bounds test would keep.
    private const double HullTreeMargin = 1;

    private readonly Dictionary<TriangleMesh, BoundingVolumeHierarchy> _meshes = new(ReferenceEqualityComparer.Instance);
    private readonly Dictionary<CollisionBody, BoundingVolumeHierarchy> _hulls = new(ReferenceEqualityComparer.Instance);

    /// <summary>Builds the trees of every body the map places where something can collide with it, in any data layer.</summary>
    /// <param name="map">The map's static collision.</param>
    /// <param name="arrivals">The shapes of what comes down during a raid, a cell for each package (<see cref="Arrival"/>); null for none.</param>
    public CollisionTrees(MapCollision map, MapCollision? arrivals = null)
    {
        ArgumentNullException.ThrowIfNull(map);
        Map = map;
        Arrivals = arrivals;
        CollisionBody[] bodies = [.. Colliding(map), .. arrivals is null ? [] : Colliding(arrivals)];
        TriangleMesh[] meshes = [.. bodies.SelectMany(body => body.TriangleMeshes.Concat(body.ComplexMeshes))
            .Where(mesh => mesh.TriangleCount > MeshTreeMinimumTriangles).Distinct<TriangleMesh>(ReferenceEqualityComparer.Instance)];
        foreach ((TriangleMesh mesh, BoundingVolumeHierarchy tree) in meshes.AsParallel().Select(mesh => (mesh, ShapeRaycasts.MeshTree(mesh))))
        {
            _meshes.Add(mesh, tree);
        }

        foreach (CollisionBody body in bodies.Where(body => body.ConvexHulls.Length >= HullTreeMinimumHulls))
        {
            _hulls.TryAdd(body, HullTree(body));
        }
    }

    /// <summary>The map the trees are of.</summary>
    public MapCollision Map { get; }

    /// <summary>The shapes of what comes down during a raid, or null for none.</summary>
    internal MapCollision? Arrivals { get; }

    /// <summary>The tree over a mesh's triangles, or null for a mesh too small for one to pay off.</summary>
    internal BoundingVolumeHierarchy? Of(TriangleMesh mesh) => _meshes.GetValueOrDefault(mesh);

    /// <summary>The tree over a body's convex hulls, or null for a body with too few for one to pay off.</summary>
    internal BoundingVolumeHierarchy? Of(CollisionBody body) => _hulls.GetValueOrDefault(body);

    /// <summary>Whether something can collide with a placement: it blocks a channel, has shapes and no zero scale component.</summary>
    internal static bool Collides(MapCollision map, in BodyPlacement placement) =>
        placement.Flags != PlacementFlags.None && HasVolume(placement) && HasShapes(map.Bodies[placement.BodyIndex]);

    private static IEnumerable<CollisionBody> Colliding(MapCollision map) =>
        map.Placements.Where(placement => Collides(map, placement)).Select(placement => placement.BodyIndex).Distinct().Select(index => map.Bodies[index]);

    private static bool HasVolume(in BodyPlacement placement) =>
        Math.Abs(placement.Scale.X) >= MinimumScale && Math.Abs(placement.Scale.Y) >= MinimumScale && Math.Abs(placement.Scale.Z) >= MinimumScale;

    private static bool HasShapes(CollisionBody body) =>
        body.Boxes.Length + body.Spheres.Length + body.Capsules.Length + body.ConvexHulls.Length + body.TriangleMeshes.Length +
        body.ComplexMeshes.Length > 0;

    private static BoundingVolumeHierarchy HullTree(CollisionBody body)
    {
        Double3 margin = new(HullTreeMargin, HullTreeMargin, HullTreeMargin);
        return BoundingVolumeHierarchy.Build(
            [.. body.ConvexHulls.Select(hull => new WorldBox(Double3.From(hull.Bounds.Minimum) - margin, Double3.From(hull.Bounds.Maximum) + margin))]);
    }
}
