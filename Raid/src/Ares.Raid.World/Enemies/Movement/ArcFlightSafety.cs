using Ares.Common.Game.Enemies;
using Ares.Raid.World.Collision;
using Ares.Raid.World.Navigation;
using Ares.Raid.World.Sight;
using Ares.Structs.Game.Collision;

namespace Ares.Raid.World.Enemies.Movement;

/// <summary>
/// What keeps an engaged ARC (<see cref="ArcEngagedFlight"/>) clear of the world: the map's whole collision on the
/// <see cref="GameCollisionChannels.Minion"/> channel (foliage included, as its body collides with it), the air navigation's
/// blocked space and, with <see cref="ArcPathingProfile.AvoidBlockers"/>, the bushes and tree canopies
/// (<see cref="CollisionWorld.Blockers"/>) grown by its body and <see cref="ArcPathingProfile.BlockerMargin"/>. It says
/// whether a point is a spot to fly to (its body with <see cref="ArcEngagementProfile.Clearance"/> more touches nothing
/// there) and whether it is under cover, finds the ground below a point, says whether a straight way is clear for that body,
/// and caps a velocity so that the ARC can still stop short of what lies ahead along it.
/// </summary>
internal sealed class ArcFlightSafety
{
    // How far above a point (cm) a roof makes it covered.
    private const double CoverHeight = 3000;

    // How many surfaces its body is pushed clear of at most before it sets off.
    private const int MaxPushes = 4;

    // Least speed (cm/s) worth looking ahead along.
    private const double LeastLookSpeed = 20;

    private readonly CollisionWorld _collision;
    private readonly VisibilityBlockerIndex? _blockers;
    private readonly double _radius;
    private readonly double _clearance;
    private readonly double _blockerMargin;

    private ArcFlightSafety(ArcMovementProfile profile, CollisionWorld collision)
    {
        _collision = collision;
        Octree = collision.Air?.For(profile.BodyRadius);
        _blockers = profile.Pathing.AvoidBlockers ? collision.Blockers : null;
        _radius = profile.BodyRadius;
        _clearance = profile.Engagement.Clearance;
        _blockerMargin = profile.BodyRadius + profile.Pathing.BlockerMargin;
    }

    /// <summary>The safety of an ARC in a world, or null without collision (nothing to keep clear of).</summary>
    /// <param name="profile">How the ARC moves.</param>
    /// <param name="collision">The map's collision, or null.</param>
    public static ArcFlightSafety? For(ArcMovementProfile profile, CollisionWorld? collision) => collision is null ? null : new ArcFlightSafety(profile, collision);

    /// <summary>The octree its pathing uses, or null when the map has none for its size.</summary>
    public AirOctree? Octree { get; }

    /// <summary>Whether a point lies in free air and outside bushes (the cheap part of <see cref="IsSpot"/>).</summary>
    /// <param name="point">The point, in world centimetres.</param>
    public bool IsOpen(Double3 point) => Octree?.Locate(point).IsFree != false && _blockers?.Inside(point, _blockerMargin) != true;

    /// <summary>Whether a point is a spot to fly to and hold: free air, its body with its clearance touching nothing, outside bushes.</summary>
    /// <param name="point">The point, in world centimetres.</param>
    public bool IsSpot(Double3 point) => IsOpen(point) && Sweep(point, point, _radius + _clearance) is null;

    /// <summary>
    /// Whether a point is under cover: something other than foliage (a roof, a floor above, an overhang) lies within 30 m
    /// straight above it. The points an ARC in the open looks from are not, so it looks into a building from outside, through
    /// its door or holes, instead of flying in.
    /// </summary>
    /// <param name="point">The point, in world centimetres.</param>
    public bool Covered(Double3 point) =>
        _collision.WithoutFoliage.Raycast(point.ToVector3D(), System.Numerics.Vector3.UnitZ, CoverHeight, GameCollisionChannels.Minion, CollisionComplexity.Simple) is not null;

    /// <summary>The ground (what stops its body) straight below a point, within a drop, or null.</summary>
    /// <param name="point">The point, in world centimetres.</param>
    /// <param name="drop">How far below it to look, in centimetres.</param>
    public Double3? Ground(Double3 point, double drop) =>
        _collision.Raycast(point.ToVector3D(), -System.Numerics.Vector3.UnitZ, drop, GameCollisionChannels.Minion, CollisionComplexity.Simple) is { } hit
            ? point with { Z = point.Z - hit.Distance }
            : null;

    /// <summary>
    /// Whether its body with its clearance flies straight from one point to the other touching nothing (setting off from
    /// where its clearance already touches something, without running into anything more), through free air and outside
    /// bushes.
    /// </summary>
    /// <param name="from">Where it sets off, in world centimetres.</param>
    /// <param name="to">Where it flies to.</param>
    public bool Clear(Double3 from, Double3 to)
    {
        if (Octree?.SegmentClear(from, to) == false)
        {
            return false;
        }

        if (_blockers is not null && _blockers.InsideLength(from, to, _blockerMargin) > 0 && !_blockers.Inside(from, _blockerMargin))
        {
            return false;
        }

        return Unobstructed(from, to);
    }

    /// <summary>
    /// Whether its body with its clearance flies straight from one point to the other touching nothing (setting off as
    /// <see cref="Clear"/> does), whatever its pathing makes of the air there: its cells are coarse, so a point beside a
    /// railing can lie in a blocked one with nothing in its way.
    /// </summary>
    /// <param name="from">Where it sets off, in world centimetres.</param>
    /// <param name="to">Where it flies to.</param>
    public bool Unobstructed(Double3 from, Double3 to) =>
        Sweep(from, to, _radius + _clearance) is not { } hit || (hit.StartPenetrating && Sweep(from, to, _radius) is not { StartPenetrating: false });

    /// <summary>
    /// Whether its body alone, without its clearance, gets straight from one point to the other touching nothing, once it is
    /// pushed clear of what it already leans into where it sets off.
    /// </summary>
    /// <param name="from">Where it sets off, in world centimetres.</param>
    /// <param name="to">Where it flies to.</param>
    public bool Reaches(Double3 from, Double3 to)
    {
        for (int push = 0; push < MaxPushes; push++)
        {
            if (Sweep(from, to, _radius) is not { } met)
            {
                return true;
            }

            if (!met.StartPenetrating || met.PenetrationDepth > _radius / 2)
            {
                return false;
            }

            from += Double3.From(met.Normal) * (met.PenetrationDepth + 1);
        }

        return false;
    }

    /// <summary>
    /// A velocity capped so that the ARC can still stop short of what its body would run into or graze along it: looking
    /// ahead the distance it brakes in plus its reaction time's travel and its clearance, with its body grown by half its
    /// clearance, the part of the velocity into the surface it would meet is cut to the speed it can brake from in the room
    /// left to that surface (measured along the surface's normal) after travelling its reaction time at that speed (its body
    /// lags behind the velocity it means to fly at), so it slides along the surface instead; already within
    /// that half clearance of it, it no longer closes in on it.
    /// </summary>
    /// <param name="location">Where it is, in world centimetres.</param>
    /// <param name="velocity">The velocity it means to fly at, in cm/s.</param>
    /// <param name="braking">The deceleration it brakes at, in cm/s².</param>
    /// <param name="reaction">Its reaction time, in seconds.</param>
    public Double3 Brake(Double3 location, Double3 velocity, double braking, double reaction)
    {
        double speed = velocity.Length();
        if (speed < LeastLookSpeed)
        {
            return velocity;
        }

        double ahead = (speed * speed / (2 * braking)) + (speed * reaction) + _clearance;
        Double3 end = location + (velocity * (ahead / speed));
        if (Sweep(location, end, _radius + (_clearance / 2)) is not { } met)
        {
            return velocity;
        }

        Double3 normal = Double3.From(met.Normal);
        double into = -Double3.Dot(velocity, normal);
        double room = met.StartPenetrating ? 0 : met.Distance * into / speed;
        // The speed it can close in at and still stop in the room left after its reaction time's travel at that speed.
        double allowed = braking * (Math.Sqrt((reaction * reaction) + (2 * Math.Max(0, room) / braking)) - reaction);
        return into > allowed ? velocity + (normal * (into - allowed)) : velocity;
    }

    // The first thing a sphere of a radius sweeping straight from one point to the other touches, or null.
    private CollisionHit? Sweep(Double3 from, Double3 to, double radius) =>
        _collision.SweepSphere(from.ToVector3D(), (from == to ? to + new Double3(0, 0, 1) : to).ToVector3D(), radius, GameCollisionChannels.Minion, CollisionComplexity.Simple);
}
