using System.Collections.Immutable;
using System.Numerics;
using Ares.Common.Maps;
using Ares.GameDataExtract.Bodies;
using Ares.GameDataExtract.Packages;
using Ares.GameDataExtract.Properties;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Collision;
using Ares.Structs.Game.Loot;

namespace Ares.GameDataExtract.Items;

/// <summary>
/// Reads the body each item falls with (<see cref="PickupBody"/>): the simple collision of its pickup mesh, or the outline
/// of the mesh's collision triangles when it only has those.
/// </summary>
internal static class PickupBodyReader
{
    private const int Decimals = 2;

    // The directions whose outermost points stand for the outline: the axes, the edges and the corners of a cube.
    private static readonly ImmutableArray<Vector3> s_directions =
    [
        .. from x in Enumerable.Range(-1, 3)
           from y in Enumerable.Range(-1, 3)
           from z in Enumerable.Range(-1, 3)
           where (x, y, z) != (0, 0, 0)
           select Vector3.Normalize(new Vector3(x, y, z)),
    ];

    /// <summary>Reads the bodies, in catalogue order; an item without a pickup mesh, or whose mesh has no collision, has none.</summary>
    /// <param name="packages">The game's packages.</param>
    /// <param name="items">The items.</param>
    /// <exception cref="InvalidDataException">A pickup mesh is missing or does not decode.</exception>
    public static ImmutableArray<PickupBody> Read(PackageCache packages, IEnumerable<ItemAsset> items)
    {
        BodyLibrary library = new(packages, CollisionTraceFlag.UseDefault);
        ImmutableArray<PickupBody>.Builder bodies = ImmutableArray.CreateBuilder<PickupBody>();
        foreach (ItemAsset item in items)
        {
            string mesh = item.Values.Get("DefaultPickupMesh", SoftObjectPath.Null).Path;
            if (mesh.Length == 0)
            {
                continue;
            }

            if (library.GetMeshBody(mesh).Body is { } collision && Of(item.Row.TechnicalName, collision, item.Values.Get("PickupMeshScale", Vector3D.One)) is { } body)
            {
                bodies.Add(body);
            }
        }

        return bodies.ToImmutable();
    }

    /// <summary>The body of an item whose pickup mesh has this collision, or null when the collision has no shape.</summary>
    /// <param name="item">Technical name of the item.</param>
    /// <param name="collision">The mesh's collision.</param>
    /// <param name="scale">Scale of the mesh on the pickup.</param>
    internal static PickupBody? Of(string item, CollisionBody collision, Vector3D scale)
    {
        Shape shape = Shapes(collision);
        if (shape.Points.Count == 0)
        {
            return null;
        }

        Vector3D size = Scaled((shape.Points.Aggregate(Vector3.Max) - shape.Points.Aggregate(Vector3.Min)).ToVector3D(), scale);
        return new PickupBody(item, Math.Round(Length(size) / 2, Decimals), Rounded(Scaled(shape.Center, scale)),
            [.. Outline(shape.Points).Select(point => Rounded(Scaled(point.ToVector3D(), scale))).Distinct()]);
    }

    // The points of the simple shapes and their centre of mass.
    private static Shape Shapes(CollisionBody body)
    {
        List<Vector3> points = [];
        (Vector3 moment, float mass) = (default, 0);
        foreach (CollisionBox box in body.Boxes)
        {
            AddBox(points, box);
            Weigh(box.Center, 8 * box.HalfExtents.X * box.HalfExtents.Y * box.HalfExtents.Z);
        }

        foreach (CollisionSphere sphere in body.Spheres)
        {
            points.AddRange(s_directions.Select(direction => sphere.Center + (direction * sphere.Radius)));
            Weigh(sphere.Center, 4 * MathF.PI / 3 * MathF.Pow(sphere.Radius, 3));
        }

        foreach (CollisionCapsule capsule in body.Capsules)
        {
            Vector3 half = Vector3.Transform(Vector3.UnitZ * capsule.HalfLength, capsule.Rotation);
            points.AddRange(s_directions.SelectMany(direction => (Vector3[])[capsule.Center + half + (direction * capsule.Radius), capsule.Center - half + (direction * capsule.Radius)]));
            Weigh(capsule.Center, MathF.PI * capsule.Radius * capsule.Radius * ((4 * capsule.Radius / 3) + (2 * capsule.HalfLength)));
        }

        foreach (ConvexHull hull in body.ConvexHulls)
        {
            points.AddRange(hull.Vertices);
            (Vector3 center, float volume) = Volume(hull);
            Weigh(center, volume);
        }

        if (points.Count == 0)
        {
            points.AddRange(body.TriangleMeshes.Concat(body.ComplexMeshes).SelectMany(triangles => triangles.Vertices));
        }

        Vector3 middle = mass > 0 ? moment / mass : points.Aggregate(Vector3.Zero, (sum, point) => sum + point) / Math.Max(1, points.Count);
        return new Shape(points, middle.ToVector3D());

        void Weigh(Vector3 center, float volume)
        {
            moment += center * volume;
            mass += volume;
        }
    }

    // A hull's volume and centroid, from the tetrahedra its faces span with one of its vertices.
    private static (Vector3 Center, float Volume) Volume(ConvexHull hull)
    {
        (Vector3 moment, float volume) = (default, 0);
        Vector3 apex = hull.Vertices[0];
        foreach (HullPolygon polygon in hull.Polygons)
        {
            ReadOnlySpan<byte> face = hull.PolygonVertices(polygon);
            for (int index = 2; index < face.Length; index++)
            {
                (Vector3 a, Vector3 b, Vector3 c) = (hull.Vertices[face[0]], hull.Vertices[face[index - 1]], hull.Vertices[face[index]]);
                float part = MathF.Abs(Vector3.Dot(a - apex, Vector3.Cross(b - apex, c - apex))) / 6;
                moment += (apex + a + b + c) / 4 * part;
                volume += part;
            }
        }

        return volume > 0 ? (moment / volume, volume) : (apex, 0);
    }

    private static void AddBox(List<Vector3> points, CollisionBox box)
    {
        for (int corner = 0; corner < 8; corner++)
        {
            Vector3 sign = new((corner & 1) == 0 ? -1 : 1, (corner & 2) == 0 ? -1 : 1, (corner & 4) == 0 ? -1 : 1);
            points.Add(box.Center + Vector3.Transform(box.HalfExtents * sign, box.Rotation));
        }
    }

    // The outermost point in each direction. Directions are measured on a cube around the points, so a long thin body keeps its corners.
    private static IEnumerable<Vector3> Outline(List<Vector3> points)
    {
        Vector3 size = points.Aggregate(Vector3.Max) - points.Aggregate(Vector3.Min);
        Vector3 even = Vector3.One / Vector3.Max(size, new Vector3(0.1f));
        return s_directions.Select(direction => points.MaxBy(point => Vector3.Dot(point * even, direction))).Distinct();
    }

    private static Vector3D Scaled(Vector3D value, Vector3D scale) => new(value.X * scale.X, value.Y * scale.Y, value.Z * scale.Z);

    private static Vector3D Rounded(Vector3D value) => new(Math.Round(value.X, Decimals), Math.Round(value.Y, Decimals), Math.Round(value.Z, Decimals));

    private static double Length(Vector3D value) => Math.Sqrt((value.X * value.X) + (value.Y * value.Y) + (value.Z * value.Z));

    private static Vector3D ToVector3D(this Vector3 value) => new(value.X, value.Y, value.Z);

    private sealed record Shape(List<Vector3> Points, Vector3D Center);
}
