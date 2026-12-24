using Ares.Common.Game.Enemies;
using Ares.Raid.World.Collision;
using Ares.Structs.Game.Collision;

namespace Ares.Raid.World.Enemies.Movement;

/// <summary>Another ARC near one that gives way, as it was when this tick began.</summary>
/// <param name="Location">Where it was, in world centimetres.</param>
/// <param name="Velocity">How it moved, in cm/s.</param>
/// <param name="Reach">How far the two want to stay apart, in centimetres.</param>
internal readonly record struct ArcNeighbour(Double3 Location, Double3 Velocity, double Reach);

/// <summary>
/// How a steered ARC gives way to the ARCs near it (<see cref="ArcContactProfile"/>). When the way it wants to fly passes
/// too close to one, as that one moves, it flies along the tangent past the nearest such ARC instead: on the side its way
/// passes that ARC already, and partly over it. Two that meet head-on each take their own left. It makes room for one that
/// is too close already. It does not dodge into the map: it takes another side when the first is blocked, and slows down
/// behind the other ARC when all are. Its dodge eases in and out. Every ARC sees the others where they were when the tick
/// began, moved on by their velocity, so the order the ARCs move in does not matter. It leaves the velocity exactly as it is
/// while no one is in the way.
/// </summary>
/// <param name="profile">How it meets other ARCs.</param>
/// <param name="bodyRadius">Radius of the sphere that collides with the world, in centimetres.</param>
internal sealed class ArcAvoidance(ArcContactProfile profile, double bodyRadius)
{
    // Share of the distance the two want to keep over which its dodge grows from nothing as its way passes closer.
    private const double EdgeShare = 0.25;

    // Its dodge moves this share of the way to the one it wants each step, and ends below this speed (cm/s).
    private const double Ease = 0.15;
    private const double LeastDodge = 0.1;

    // It makes room within this time (seconds), and closes in at most at the distance left over it on one it cannot pass.
    private const double RoomSeconds = 0.5;

    // An ARC slower than this (cm/s) hangs where it is.
    private const double HangingSpeed = 100;

    // How far ahead a dodge has to be clear of the map: its way over this time (seconds), at least this far (centimetres).
    private const double ClearSeconds = 0.75;
    private const double LeastClear = 150;

    // Room it leaves between its body and the map while it gives way (centimetres).
    private const double WallRoom = 20;

    private readonly List<ArcNeighbour> _neighbours = [];
    private double _age;
    private Double3 _dodge;

    /// <summary>Whether it gives way at all.</summary>
    public bool Enabled => profile.AvoidRadius > 0;

    /// <summary>Whether it gives way now, or is still coming back from it.</summary>
    public bool Dodging => _dodge != default;

    /// <summary>How far ahead it looks at a speed, in centimetres.</summary>
    /// <param name="speed">The speed it approaches another ARC at, in cm/s.</param>
    public double LookAhead(double speed) => Math.Max(profile.AvoidLookAhead, speed * profile.AvoidSeconds);

    /// <summary>Forgets the ARCs near it, for a new tick.</summary>
    public void Clear()
    {
        _neighbours.Clear();
        _age = 0;
    }

    /// <summary>Adds an ARC near it.</summary>
    /// <param name="neighbour">The ARC.</param>
    public void Add(ArcNeighbour neighbour) => _neighbours.Add(neighbour);

    /// <summary>The velocity it flies at in place of one it wants, for one step of its movement.</summary>
    /// <param name="location">Where it is, in world centimetres.</param>
    /// <param name="wanted">The velocity it wants, in cm/s.</param>
    /// <param name="fastest">The fastest it may fly to give way, in cm/s (never slower than it wants to fly).</param>
    /// <param name="stepSeconds">Length of the step, in seconds.</param>
    /// <param name="world">What it must not dodge into, or null.</param>
    /// <returns>The velocity; exactly the one it wants while no one is in the way.</returns>
    public Double3 Steer(Double3 location, Double3 wanted, double fastest, double stepSeconds, CollisionWorld? world)
    {
        _age += stepSeconds;
        Double3 dodge = _neighbours.Count == 0 ? default : Around(location, wanted, world) + Room(location, world) - wanted;
        if (dodge == default && _dodge.Length() < LeastDodge)
        {
            _dodge = default;
            return wanted;
        }

        _dodge += (dodge - _dodge) * Ease;
        Double3 steered = wanted + _dodge;
        double speed = steered.Length();
        double limit = Math.Max(fastest, wanted.Length());
        return Short(location, speed > limit ? steered * (limit / speed) : steered, world);
    }

    // A velocity cut so that it stops short of the map.
    private Double3 Short(Double3 location, Double3 velocity, CollisionWorld? world)
    {
        if (Hit(world, location, location + (velocity * ClearSeconds)) is not { } hit)
        {
            return velocity;
        }

        Double3 normal = Double3.From(hit.Normal);
        double into = -Double3.Dot(velocity, normal);
        double room = hit.Distance * into / velocity.Length();
        double excess = into - (Math.Max(0, room - WallRoom) / RoomSeconds);
        return into > 0 && excess > 0 ? velocity + (normal * excess) : velocity;
    }

    /// <summary>How far from a point it has to stay because another ARC is at it, in centimetres; 0 when the point is free.</summary>
    /// <param name="point">The point, in world centimetres.</param>
    public double Held(Double3 point) => _neighbours.Count == 0
        ? 0
        : _neighbours.Where(neighbour => Offset(neighbour, point).Length() < neighbour.Reach).Select(static neighbour => neighbour.Reach).DefaultIfEmpty().Max();

    /// <summary>Where it stops instead of at a point that another ARC hangs at: on its own side of that ARC, clear of it.</summary>
    /// <param name="point">The point, in world centimetres.</param>
    /// <param name="location">Where it is, in world centimetres.</param>
    /// <param name="world">What it must not stop in, or null.</param>
    /// <returns>The place, or null when no ARC hangs at the point.</returns>
    public Double3? Beside(Double3 point, Double3 location, CollisionWorld? world)
    {
        Double3? place = null;
        double nearest = double.MaxValue;
        foreach (ArcNeighbour neighbour in _neighbours)
        {
            Double3 offset = Offset(neighbour, location);
            double distance = offset.Length();
            if (distance >= 1 && distance < nearest && neighbour.Velocity.Length() < HangingSpeed && Offset(neighbour, point).Length() < neighbour.Reach)
            {
                (nearest, place) = (distance, location + (offset * (1 - (neighbour.Reach / distance))));
            }
        }

        // It stops short of the map, by as much room as its body takes again.
        return place is { } there && Hit(world, location, there) is { } hit
            ? location + (ArcHoverMath.SafeNormal(there - location) * Math.Max(0, hit.Distance - bodyRadius))
            : place;
    }

    private Double3 Offset(ArcNeighbour neighbour, Double3 location) => neighbour.Location + (neighbour.Velocity * _age) - location;

    // The velocity that takes it past the nearest ARC in its way, or the one it wants when none is.
    private Double3 Around(Double3 location, Double3 wanted, CollisionWorld? world)
    {
        Meeting? nearestMet = null;
        foreach (ArcNeighbour neighbour in _neighbours)
        {
            // Seen from the other ARC: as if that one stood still.
            Double3 approach = wanted - neighbour.Velocity;
            double speed = approach.Length();
            if (speed < 1)
            {
                continue;
            }

            Double3 ahead = approach * (1 / speed);
            Double3 offset = Offset(neighbour, location);
            double distance = offset.Length();
            double along = Double3.Dot(offset, ahead);
            Double3 miss = (ahead * along) - offset;
            double beyond = LookAhead(speed) + neighbour.Reach - along;
            if (distance >= 1 && !(distance >= nearestMet?.Distance) && along > 0 && beyond > 0 && miss.Length() < neighbour.Reach)
            {
                nearestMet = new Meeting(neighbour, distance, offset * (1 / distance), ahead, speed, miss, beyond);
            }
        }

        if (nearestMet is not { } met)
        {
            return wanted;
        }

        double reach = met.Other.Reach;
        double share = Math.Clamp((1 - (met.Miss.Length() / reach)) / EdgeShare, 0, 1) * Math.Clamp(met.Beyond / reach, 0, 1);
        Double3 side = Side(met.Toward, met.Miss);
        Double3 above = ArcHoverMath.SafeNormal(ArcHoverMath.Up - (met.Ahead * met.Ahead.Z));
        Double3 around = wanted;
        foreach (Double3 way in (ReadOnlySpan<Double3>)[(side * (1 - profile.UpBias)) + (above * profile.UpBias), side, above, -side])
        {
            Double3 past = met.Other.Velocity + (Past(met.Ahead, met.Toward, way, Math.Min(1, reach / met.Distance)) * met.Speed);
            if (!Clear(world, location, past, LeastClear))
            {
                continue;
            }

            around = past;
            break;
        }

        // It comes no closer than it can stop, but does not turn back for that: close by it slides around the other, or
        // waits for it when it cannot pass on any side.
        double closing = Double3.Dot(around - met.Other.Velocity, met.Toward);
        double excess = Math.Min(closing - Math.Max(0, (met.Distance - reach) / RoomSeconds), Double3.Dot(around, met.Toward));
        around = excess > 0 ? around - (met.Toward * excess) : around;
        return wanted + ((around - wanted) * share);
    }

    // The direction along the tangent past an ARC on a side, turned back toward its own way the more it would leave it.
    private static Double3 Past(Double3 ahead, Double3 toward, Double3 side, double sine)
    {
        Double3 across = ArcHoverMath.SafeNormal(side - (toward * Double3.Dot(side, toward)));
        Double3 tangent = (toward * Math.Sqrt(1 - (sine * sine))) + (across * sine);
        double share = (Double3.Dot(tangent, ahead) + 1) / 2;
        return ArcHoverMath.SafeNormal(ahead + ((tangent - ahead) * share));
    }

    // The side its way passes an ARC on; its left when it heads straight at it.
    private static Double3 Side(Double3 toward, Double3 miss)
    {
        if (miss.Length() > 1)
        {
            return miss * (1 / miss.Length());
        }

        Double3 left = ArcHoverMath.SafeNormal(Double3.Cross(toward, ArcHoverMath.Up));
        return left == default ? new Double3(toward.Z > 0 ? 1 : -1, 0, 0) : left;
    }

    private bool Clear(CollisionWorld? world, Double3 location, Double3 velocity, double least) =>
        Hit(world, location, location + (ArcHoverMath.SafeNormal(velocity) * Math.Max(velocity.Length() * ClearSeconds, least))) is null;

    // What of the map its body meets on a way, or null; nothing counts while it is in contact already.
    private CollisionHit? Hit(CollisionWorld? world, Double3 from, Double3 to) =>
        world?.SweepSphere(from.ToVector3D(), to.ToVector3D(), bodyRadius, GameCollisionChannels.Minion, CollisionComplexity.Simple) is { StartPenetrating: false } hit ? hit : null;

    // The velocity that makes room for the ARCs closer than it wants, no faster than for the closest of them; upward when
    // the map is in the way.
    private Double3 Room(Double3 location, CollisionWorld? world)
    {
        Double3 room = default;
        double most = 0;
        foreach (ArcNeighbour neighbour in _neighbours)
        {
            Double3 offset = Offset(neighbour, location);
            double distance = offset.Length();
            if (distance >= neighbour.Reach || distance < 1)
            {
                continue;
            }

            double missing = neighbour.Reach - distance;
            room -= offset * (missing / distance);
            most = Math.Max(most, missing);
        }

        double length = room.Length();
        if (length < 1e-6)
        {
            return default;
        }

        room *= Math.Min(1, most / length) / RoomSeconds;
        return Clear(world, location, room, 0) ? room : ArcHoverMath.Up * room.Length();
    }

    // The ARC in its way: how far off and which way it is, the direction and speed it approaches it at, by how much it would
    // miss it (from that ARC) and how far inside its look-ahead they would meet.
    private readonly record struct Meeting(ArcNeighbour Other, double Distance, Double3 Toward, Double3 Ahead, double Speed, Double3 Miss, double Beyond);
}
