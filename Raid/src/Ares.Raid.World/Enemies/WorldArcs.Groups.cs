using Ares.Common.Game.Enemies;
using Ares.Common.Maps;
using Ares.Raid.World.Collision;
using Ares.Raid.World.Enemies.Movement;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Collision;
using Ares.Structs.Game.Enemies;
using Ares.Structs.Game.World;

namespace Ares.Raid.World.Enemies;

/// <summary>Where along its route an ARC starts.</summary>
/// <param name="Location">The place, in world centimetres.</param>
/// <param name="Along">How far along the route's line (<see cref="ArcHomePoints.Line"/>) it lies, in centimetres; 0 without a route.</param>
public readonly record struct ArcRouteStart(Vector3D Location, double Along)
{
    /// <summary>The post it stands at, for an ARC of a spawner that has some.</summary>
    public ArcPost? Post { get; init; }
}

/// <summary>
/// ARCs that spawn as a group: each on the route its group shares, at a place of its own. The ARCs of one spawner share
/// their alerts (<see cref="WorldArc.Spawner"/>), so a group is what was spawned with the same spawner.
/// </summary>
public sealed partial class WorldArcs
{
    // How far above and below a rolling ARC's start point its ground is looked for, in centimetres.
    private const double StartRise = 200;

    // The raised heights of the routes ARCs flew so far, by collision, route name and body radius.
    private readonly Dictionary<(CollisionWorld Collision, string Route, double BodyRadius), double[]?> _routeLifts = [];

    /// <summary>
    /// Spawns an ARC of a spawner's group at a place along its group's route, with no rotation, flying its idle movement
    /// along the route from there; when another ARC is there, it starts beside or above that one.
    /// </summary>
    /// <param name="arc">The ARC.</param>
    /// <param name="spawner">The spawner.</param>
    /// <param name="route">The group's route, one of the spawner's; null when it stays around the spawner.</param>
    /// <param name="start">Where it starts.</param>
    /// <param name="profile">How the ARC moves.</param>
    /// <param name="collision">The map's collision, or null.</param>
    /// <param name="seed">Seed of its movement.</param>
    /// <returns>The spawned ARC, or null when the raid spawned <see cref="MaxArcs"/> already.</returns>
    public WorldArc? Spawn(ArcClass arc, ArcSpawner spawner, SplinePathPlacement? route, ArcRouteStart start, IArcMovement profile, CollisionWorld? collision, int seed)
    {
        ArgumentNullException.ThrowIfNull(arc);
        ArgumentNullException.ThrowIfNull(spawner);
        ArgumentNullException.ThrowIfNull(profile);
        return _arcs.Count >= MaxArcs ? null : Launch(arc, spawner, route, start, profile, collision, new Random(seed));
    }

    // Adds an ARC flying the idle movement of a spawner's route, from a place along it or from the home point nearest the
    // spawner, or beside or above the ARC that is there.
    private WorldArc Launch(ArcClass arc, ArcSpawner spawner, SplinePathPlacement? route, ArcRouteStart? start, IArcMovement movement, CollisionWorld? collision, Random random)
    {
        if (movement.GroundHeight is not null)
        {
            ArcPost? post = start?.Post ?? (spawner.Posts.Count == 0 ? null : spawner.Posts[random.Next(spawner.Posts.Count)]);
            Vector3D floor = post?.Location ?? Beside(movement, start?.Location ?? StartPlace(movement, spawner.Location, collision), collision);
            WorldArc settled = new(_arcs.Count, arc, FirstGuid + (GuidStride * (ulong)_arcs.Count), floor, default) { Spawner = spawner };
            return AddGround(settled, movement, spawner.Yaw * Math.PI / 180, collision, random.Next(), post,
                route is null ? null : ArcRoutes.HomePoints(spawner, route, ArcRoutes.SampleSpacing));
        }

        ArcMovementProfile profile = Flying(movement);
        ArcHomePoints homes = Homes(spawner, route, profile);
        int home = start is { } along ? NearestAlong(homes, along.Along) : homes.Nearest(spawner.Location);
        WorldArc spawned = new(_arcs.Count, arc, FirstGuid + (GuidStride * (ulong)_arcs.Count), start?.Location ?? homes.Points[home], default) { Spawner = spawner };
        ArcFlight flight = new(profile, homes, home, spawner.GroupSearchRadius, collision, random.Next(), RouteLift(route, homes, profile, collision));
        if (start is { } from)
        {
            flight.StartAlong(from);
        }

        Vector3D begin = flight.Pose.Location;
        if (Beside(profile, begin, collision) is var place && place != begin)
        {
            flight.StartAt(place);
        }

        _arcs.Add(spawned);
        _motions.Add(Motion(spawned, flight, profile, collision, random.Next()));
        return spawned;
    }

    /// <summary>
    /// Works out what an ARC's flight along a route needs of the map, which takes far longer than the rest of a spawn. Called
    /// while the raid is prepared, it keeps later spawns on that route short.
    /// </summary>
    /// <param name="spawner">The spawner.</param>
    /// <param name="route">The route, one of the spawner's, or null.</param>
    /// <param name="profile">How the ARC moves.</param>
    /// <param name="collision">The map's collision, or null.</param>
    internal void Prepare(ArcSpawner spawner, SplinePathPlacement? route, IArcMovement profile, CollisionWorld? collision)
    {
        if (profile is ArcMovementProfile flying)
        {
            _ = RouteLift(route, Homes(spawner, route, flying), flying, collision);
        }
    }

    /// <summary>Where an ARC starts at a point: a flying one raised out of the ground, any other on the ground below.</summary>
    /// <param name="movement">How it moves.</param>
    /// <param name="point">The point, in world centimetres.</param>
    /// <param name="collision">The map's collision, or null.</param>
    /// <returns>The place of its middle.</returns>
    internal static Vector3D StartPlace(IArcMovement movement, Vector3D point, CollisionWorld? collision)
    {
        if (movement.GroundHeight is not { } height)
        {
            return ArcFlight.StartPlace(Flying(movement), point, collision);
        }

        double floor = collision?.GroundHeight(point.X, point.Y, point.Z + StartRise, 2 * StartRise, CollisionChannelMask.Of(GameCollisionChannels.Minion)) ?? point.Z;
        return point with { Z = floor + height };
    }

    private static ArcMovementProfile Flying(IArcMovement movement) =>
        movement as ArcMovementProfile ?? throw new ArgumentException("Not a flying movement", nameof(movement));

    private static ArcHomePoints Homes(ArcSpawner spawner, SplinePathPlacement? route, ArcMovementProfile profile) =>
        ArcRoutes.HomePoints(spawner, route, Math.Max(profile.HomePointSpacing * spawner.GroupSearchRadius, profile.MinHomePointSpacing));

    // The raised heights of a route, worked out once for each body radius.
    private double[]? RouteLift(SplinePathPlacement? route, ArcHomePoints homes, ArcMovementProfile profile, CollisionWorld? collision)
    {
        if (route is null || collision is null)
        {
            return null;
        }

        (CollisionWorld, string, double) key = (collision, route.Name, profile.BodyRadius);
        if (_routeLifts.TryGetValue(key, out double[]? lift))
        {
            return lift;
        }

        lift = ArcFlight.RouteLift(profile, homes, collision);
        _routeLifts[key] = lift;
        return lift;
    }

    // The home point nearest a place on the route, measured along it.
    private static int NearestAlong(ArcHomePoints homes, double along)
    {
        int nearest = 0;
        double best = double.PositiveInfinity;
        for (int index = 0; index < homes.Distances.Count; index++)
        {
            double way = homes.Distances[index] - along;
            double distance = Math.Abs(homes is { Closed: true, Length: > 0 } ? Math.IEEERemainder(way, homes.Length) : way);
            if (distance < best)
            {
                (nearest, best) = (index, distance);
            }
        }

        return nearest;
    }
}
