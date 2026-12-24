using Ares.Raid.World.Collision;
using Ares.Raid.World.Enemies.Movement;
using Ares.Raid.World.Navigation;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Collision;
using Ares.Structs.Game.World;

namespace Ares.Raid.World.Loot;

/// <summary>
/// Finds the places of the containers a dynamic loot spawner puts in its volumes (<see cref="DynamicLootVolumePlacement"/>)
/// on the raid's static collision. Containers do not block one another.
/// </summary>
/// <param name="collision">The raid's static collision.</param>
/// <param name="mesh">The ground navigation mesh, or null: a spawner that asks for it then uses any point of its volume.</param>
public sealed class LootVolumePlacer(CollisionWorld collision, GroundMesh? mesh)
{
    // Radius of the sphere that looks for the ground, in centimetres.
    private const double ProbeRadius = 10;

    // The game tests the middle of the container's bounds, which the game data does not have: a sphere of a small
    // container's size instead, high enough to stay clear of the steepest ground the spawners allow.
    private const double ClearanceRadius = 15;
    private const double ClearanceHeight = 20;

    private const CollisionChannel Channel = CollisionChannel.Visibility;

    private readonly CollisionWorld _collision = collision ?? throw new ArgumentNullException(nameof(collision));

    /// <summary>Looks for a place for one container.</summary>
    /// <param name="placement">The spawner's volumes and limits.</param>
    /// <param name="randomRotation">Whether the container gets a random yaw (unless it stands along the ground's normal).</param>
    /// <param name="random">The raid's random numbers.</param>
    /// <returns>Where the container stands, or null when no attempt found a place.</returns>
    public (Vector3D Location, Rotator Rotation)? Find(DynamicLootVolumePlacement placement, bool randomRotation, Random random)
    {
        ArgumentNullException.ThrowIfNull(placement);
        ArgumentNullException.ThrowIfNull(random);
        double leastUp = Math.Cos(double.DegreesToRadians(placement.MaxTilt));
        for (int attempt = 0; attempt < placement.Attempts; attempt++)
        {
            DynamicLootVolume volume = placement.Volumes[DynamicLootRuns.Weighted(placement.Volumes.Select(FloorArea), random)];
            if (Start(volume, placement.OnNavigationMesh, random) is not { } start
                || _collision.SweepSphere(start, start with { Z = Math.Min(volume.Location.Z - volume.HalfSize.Z, start.Z - 1) }, ProbeRadius, Channel, CollisionComplexity.Simple) is not { } ground
                || ground.Normal.Z < leastUp
                || (placement.AvoidOverlap && IsTaken(ground.Point)))
            {
                continue;
            }

            Rotator rotation = placement.AlignToGround ? ArcHoverMath.ToRotator(ArcHoverMath.FindBetween(ArcHoverMath.Up, Double3.From(ground.Normal).Normalized()))
                : new Rotator(0, randomRotation ? random.NextDouble() * 360 : 0, 0);
            return (ground.Point, rotation);
        }

        return null;
    }

    private static double FloorArea(DynamicLootVolume volume) => volume.Shape == DynamicLootVolumeShape.Cylinder
        ? Math.PI * Radius(volume) * Radius(volume)
        : volume.HalfSize.X * volume.HalfSize.Y;

    private static double Radius(DynamicLootVolume cylinder) => Math.Max(cylinder.HalfSize.X, cylinder.HalfSize.Y);

    // Where the look for the ground starts: a point of the navigation mesh inside the cylinder, else the top of the volume
    // over a random point of its floor.
    private Vector3D? Start(DynamicLootVolume volume, bool onMesh, Random random)
    {
        Vector3D centre = volume.Location;
        if (volume.Shape == DynamicLootVolumeShape.Box)
        {
            if (onMesh)
            {
                return null;
            }

            (double sin, double cos) = Math.SinCos(double.DegreesToRadians(volume.Yaw));
            double x = ((2 * random.NextDouble()) - 1) * volume.HalfSize.X;
            double y = ((2 * random.NextDouble()) - 1) * volume.HalfSize.Y;
            return new Vector3D(centre.X + (x * cos) - (y * sin), centre.Y + (x * sin) + (y * cos), centre.Z + volume.HalfSize.Z);
        }

        // Without the mesh the distance from the centre is uniform, as in the game, so places crowd towards the middle.
        double radius = Radius(volume);
        double distance = radius * (onMesh ? Math.Sqrt(random.NextDouble()) : random.NextDouble());
        (double sine, double cosine) = Math.SinCos(random.NextDouble() * Math.Tau);
        Vector3D point = new(centre.X + (distance * cosine), centre.Y + (distance * sine), centre.Z);
        return !onMesh || mesh is null ? point with { Z = centre.Z + volume.HalfSize.Z }
            : mesh.Nearest(point, radius + volume.HalfSize.Z) is { } place && Math.Abs(place.Z - centre.Z) <= volume.HalfSize.Z
                && Math.Pow(place.X - centre.X, 2) + Math.Pow(place.Y - centre.Y, 2) <= radius * radius

                // The mesh lies on the ground: the sphere starts clear of it, else its first touch is no place to stand on.
                ? place with { Z = place.Z + (2 * ProbeRadius) }
            : null;
    }

    private bool IsTaken(Vector3D place)
    {
        Vector3D middle = place with { Z = place.Z + ClearanceHeight };
        return _collision.SweepSphere(middle, middle with { Z = middle.Z + 1 }, ClearanceRadius, Channel, CollisionComplexity.Simple) is not null;
    }
}
