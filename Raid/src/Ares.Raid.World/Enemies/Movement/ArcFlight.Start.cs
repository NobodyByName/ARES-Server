using Ares.Common.Game.Enemies;
using Ares.Raid.World.Collision;
using Ares.Structs.Core.Geometry;

namespace Ares.Raid.World.Enemies.Movement;

/// <summary>Where an ARC that starts somewhere along its route, instead of at one of its home points, begins its idle flight.</summary>
public sealed partial class ArcFlight
{
    /// <summary>
    /// The heights a route is raised to over what it runs into, foliage aside. They depend only on the route's line, the
    /// ARC's body radius and the collision, so ARCs of one size on one route can share them.
    /// </summary>
    /// <param name="profile">How the ARC moves.</param>
    /// <param name="route">The route.</param>
    /// <param name="collision">The map's collision, or null.</param>
    /// <returns>The heights at even steps along the route; null without collision or without a route.</returns>
    internal static double[]? RouteLift(ArcMovementProfile profile, ArcHomePoints route, CollisionWorld? collision)
    {
        ArgumentNullException.ThrowIfNull(profile);
        ArgumentNullException.ThrowIfNull(route);
        return collision is null || route.Line.Count < 2 || route.Length <= 0 ? null : Lift(collision.WithoutFoliage, route, profile.BodyRadius);
    }

    /// <summary>The place an ARC can fly from at a point: the point, raised out of the ground and out of anything solid there.</summary>
    /// <param name="profile">How the ARC moves.</param>
    /// <param name="point">The point, in world centimetres.</param>
    /// <param name="collision">The map's collision, or null.</param>
    /// <returns>The place.</returns>
    internal static Vector3D StartPlace(ArcMovementProfile profile, Vector3D point, CollisionWorld? collision) =>
        collision is null ? point : point with { Z = Above(collision.WithoutFoliage, Double3.From(point), profile.BodyRadius) };

    /// <summary>Starts it along its route, before it first moves: it flies along the route to its home point from there.</summary>
    /// <param name="start">Where it starts.</param>
    internal void StartAlong(ArcRouteStart start)
    {
        StartAt(start.Location);
        double length = _route.Length;
        if (_route.Points.Count < 2 || !(length > 0))
        {
            return;
        }

        double end = _route.Distances[Home];
        end = _route.Closed ? start.Along + Math.IEEERemainder(end - start.Along, length) : end;
        _direction = end >= start.Along ? 1 : -1;
        (_along, _legEnd) = (start.Along, end);
    }
}
