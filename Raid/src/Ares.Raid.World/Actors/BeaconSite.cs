using Ares.Common.Maps;
using Ares.Raid.World.Collision;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Collision;
using Ares.Structs.Game.World;
using Quaternion = System.Numerics.Quaternion;

namespace Ares.Raid.World.Actors;

/// <summary>What must be free around the place of an Emperor Beacon, by the rules the client shows its preview with.</summary>
internal static class BeaconSite
{
    // The client asks these with the trace type of what muffles sound.
    private const CollisionChannel Channel = GameCollisionChannels.AudioOcclusion;

    /// <summary>Whether a beacon can call a drop to a place: under open sky, with room above it and no other beacon near.</summary>
    /// <param name="collision">The raid's collision.</param>
    /// <param name="place">The place, in world centimetres.</param>
    /// <param name="clearance">What must be free.</param>
    /// <param name="beacons">Where the other beacons stand.</param>
    /// <returns>Whether it can.</returns>
    public static bool Allows(CollisionWorld collision, Vector3D place, BeaconClearance clearance, IEnumerable<Vector3D> beacons) =>
        beacons.All(other => LevelDistance(place, other) >= clearance.BeaconDistance) && OpenSky(collision, place, clearance) && Headroom(collision, place, clearance);

    // A ball that comes down the way of the drop may only touch something close to the ground.
    private static bool OpenSky(CollisionWorld collision, Vector3D place, BeaconClearance clearance)
    {
        CollisionHit? hit = collision.SweepSphere(Above(place, clearance.SkyHeight), Above(place, clearance.SkyRadius), clearance.SkyRadius, Channel, CollisionComplexity.Simple);
        return hit is not { } first || clearance.SkyHeight - first.Distance - clearance.SkyRadius <= clearance.SkyTolerance;
    }

    private static bool Headroom(CollisionWorld collision, Vector3D place, BeaconClearance clearance)
    {
        double half = clearance.Headroom / 2;
        return !collision.OverlapCapsule(Above(place, half + clearance.GroundOffset), Quaternion.Identity, clearance.HeadroomRadius, half, CollisionChannelMask.Of(Channel));
    }

    private static Vector3D Above(Vector3D place, double height) => place with { Z = place.Z + height };

    private static double LevelDistance(Vector3D a, Vector3D b) => Math.Sqrt(((a.X - b.X) * (a.X - b.X)) + ((a.Y - b.Y) * (a.Y - b.Y)));
}
