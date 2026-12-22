using Ares.Common.Game.Enemies;
using Ares.Common.Maps;
using Ares.Raid.World.Collision;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Collision;
using Ares.Structs.Game.Enemies;

namespace Ares.Raid.World.Actors;

/// <summary>An ARC on its way down: its smoke trail falls to a place, where the ARC spawns once it hits.</summary>
/// <param name="Number">Its number in the raid, from 0.</param>
/// <param name="Guid">Actor id of the trail; its component's follows.</param>
/// <param name="Class">The ARC that arrives.</param>
/// <param name="Location">Where it arrives.</param>
/// <param name="LandsAt">Raid clock at which it does.</param>
public sealed record WorldArrival(int Number, ulong Guid, ArcClass Class, Vector3D Location, double LandsAt)
{
    /// <summary>Id of the trail's component (<see cref="ArcArrivals.SplineComponent"/>).</summary>
    public ulong Spline => Guid + 2;

    /// <summary>Raid clock at which the trail is destroyed.</summary>
    public double EndsAt => LandsAt + ArcArrivals.SecondsAfterImpact;
}

/// <summary>
/// ARCs that arrive while the raid is on, seen by its players: groups that come back or come late, and the ones another ARC
/// calls in. Each is announced here with its place and time, and spawned by whoever announced it at that time and place;
/// until then there is only its trail, so nothing can move, shoot or be hit.
/// </summary>
public sealed partial class WorldArcs
{
    // Actor ids of the trails, clear of the other actors' ranges: each takes its own and its component's.
    private const ulong FirstArrivalGuid = 0x38000000;
    private const ulong ArrivalGuidStride = 4;

    private readonly List<WorldArrival> _arrivals = [];
    private int _announced;

    /// <summary>The arrivals whose trail is falling or has just hit.</summary>
    public IReadOnlyList<WorldArrival> Arrivals => _arrivals;

    /// <summary>Starts the trail of an ARC that will arrive.</summary>
    /// <param name="arc">The ARC.</param>
    /// <param name="place">Where it will spawn (see <see cref="LandingPlace"/>).</param>
    /// <param name="now">Raid clock, in seconds.</param>
    /// <param name="seconds">Seconds until it does.</param>
    /// <returns>The arrival.</returns>
    public WorldArrival Announce(ArcClass arc, Vector3D place, double now, double seconds)
    {
        ArgumentNullException.ThrowIfNull(arc);
        WorldArrival arrival = new(_announced, FirstArrivalGuid + (ArrivalGuidStride * (ulong)_announced), arc, place, now + seconds);
        _announced++;
        _arrivals.Add(arrival);
        return arrival;
    }

    /// <summary>Takes back an arrival whose ARC does not come after all: its trail disappears.</summary>
    /// <param name="arrival">The arrival.</param>
    internal void Withdraw(WorldArrival arrival) => _arrivals.Remove(arrival);

    /// <summary>Where an ARC lands below a point: a flying one some way above the ground, a rolling one on it.</summary>
    /// <param name="movement">How it moves.</param>
    /// <param name="point">The point, in world centimetres; without collision or ground below it, a flying ARC arrives there.</param>
    /// <param name="height">How far above the ground a flying ARC arrives, in centimetres.</param>
    /// <param name="collision">The map's collision, or null.</param>
    /// <returns>The place.</returns>
    public static Vector3D LandingPlace(IArcMovement movement, Vector3D point, double height, CollisionWorld? collision) => StartPlace(movement,
        collision?.GroundHeight(point.X, point.Y, point.Z, GroundReach, CollisionChannelMask.Of(GameCollisionChannels.Minion)) is { } ground
            ? point with { Z = movement is ArcRollingProfile ? ground : ground + height }
            : point, collision);

    // Forgets the trails that are over.
    private void EndArrivals(double now) => _arrivals.RemoveAll(arrival => arrival.EndsAt <= now);
}
