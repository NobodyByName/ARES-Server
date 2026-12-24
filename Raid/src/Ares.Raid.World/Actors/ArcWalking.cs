using Ares.Common.Game.Enemies;
using Ares.Common.GameData;
using Ares.Raid.World.Collision;
using Ares.Raid.World.Navigation;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Enemies;
using Ares.Structs.Game.Pendulum;
using Ares.Structs.Game.Physics;

namespace Ares.Raid.World.Actors;

/// <summary>
/// One ARC that walks on its legs: where its body (<see cref="ArcStride"/>) goes by what it perceives. Idle it walks along
/// its spawner's route, to and fro or round and round, and stands where it has none. Alert it turns to what it noticed, or
/// goes there when that is near enough; in combat it goes after its target and faces it once it is near. A head that turns on
/// its body (<see cref="ArcHead"/>) looks at what it noticed all the while, and lets it walk on while it fires. A leg that breaks
/// falls off and it limps on; dead, it falls down.
/// </summary>
internal sealed class ArcWalking : ArcGround
{
    /// <summary>Seconds a step of its body takes.</summary>
    public const double StepSeconds = 1.0 / 30;

    // Most steps one advance makes up for.
    private const int MaxSteps = 15;

    // It walks toward the place this far ahead on its way, in centimetres: near enough to keep to its way, and far enough not to cut to and fro.
    private const double LookAhead = 200;

    // The next stretch of its route is added when less than this is left of its way, and leads this far along the route (centimetres).
    private const double RouteAhead = 1000;
    private const double RouteStretch = 2500;

    // A shorter route is none, and one is walked in at least this many stretches.
    private const double ShortestRoute = 1000;
    private const int LeastStops = 3;

    // This near to where its way ends it is not stuck when it gets no further, and this near it stops, in centimetres.
    private const double Arrived = 50;
    private const double Reached = 5;

    // The longest piece of its route it leaves out to go on behind it, in centimetres, and how many times as long as the
    // piece of the route the way there may be.
    private const double RouteGap = 10000;
    private const double MostDetour = 2;

    // How far from what it goes after its way may end, and how far from a stop on its route, in centimetres.
    private const double ChaseReach = 5000;
    private const double StopReach = 300;

    // How far from its route the ground it walks on may be, in centimetres.
    private const double RouteReach = 2500;

    // A goal this far from the one before needs a new way, and so does being this far off the way, in centimetres.
    private const double MovedDistance = 150;
    private const double OffDistance = 300;

    // How far ahead of its head the place is that it looks at when it noticed nothing, in centimetres.
    private const double LookDistance = 1000;

    // A piece that falls off it, other than a part of a leg, falls as something this long, in centimetres. An estimate.
    private const double PieceLength = 20;

    // When it finds no way, it looks again after this many seconds.
    private const double RetrySeconds = 5;

    private readonly ArcWalkingProfile _profile;
    private readonly CollisionWorld? _collision;
    private readonly IGroundPaths? _paths;
    private readonly ArcHomePoints? _route;
    private readonly ArcWay _way = new();
    private double? _clock;

    // The goal its way leads to, and when it may look for another way.
    private Double3? _goal;
    private double _planAt;

    // Whether it found no way there because it is off the ground it can walk on.
    private bool _astray;

    // Whether that is its target in combat.
    private bool _chases;

    // How far along its route its way leads, and which way it goes along it; null when its way is not one along its route.
    private double? _along;
    private double _direction;
    private readonly double _stretch;

    private readonly ArcHead? _head;

    // The part of its body, and the other parts that sit on it or on its head.
    private readonly int _body;
    private readonly IReadOnlyList<ArcWalkerPart> _carried;

    // What its head turns to, or null while that is nothing.
    private Vector3D? _noticed;

    // The parts that fell off it, by their number.
    private readonly Dictionary<int, ArcFallingLimb> _fallen = [];

    /// <summary>A walking ARC at a place.</summary>
    /// <param name="profile">How it walks.</param>
    /// <param name="walker">Its bodies and joints.</param>
    /// <param name="location">Its middle, in world centimetres; it is put on the ground below, or on ground nearby that its route can be reached from.</param>
    /// <param name="yaw">Where it faces, in radians.</param>
    /// <param name="collision">The map's collision, or null.</param>
    /// <param name="paths">Finds ways over the map's ground for its size, or null to go straight.</param>
    /// <param name="route">The route it walks when idle, or null.</param>
    /// <param name="seed">Seed of its choices.</param>
    public ArcWalking(ArcWalkingProfile profile, ArcWalker walker, Vector3D location, double yaw, CollisionWorld? collision, IGroundPaths? paths, ArcHomePoints? route, int seed)
    {
        (_profile, _collision, _paths, _route) = (profile, collision, paths, route is { Length: >= ShortestRoute } ? route : null);
        _stretch = Math.Min(RouteStretch, (_route?.Length ?? 0) / LeastStops);
        _direction = new Random(seed).Next(2) == 0 ? 1 : -1;
        Stride = new ArcStride(profile, walker, collision, paths);
        (_body, _carried) = (walker.Bodies[0].PartId, walker.Carried);
        _head = profile.Head is { } head ? new ArcHead(head, walker, yaw * 180 / Math.PI) : null;
        Double3 ground = Double3.From(location) - (ArcHoverMath.Up * profile.Height);
        if (_route is not null && _paths?.Start(ground.ToVector3D(), _route.Points, RouteReach) is { } start)
        {
            // Where most of its route can be reached.
            ground = Double3.From(start);
        }

        Stride.Place(ground, yaw * 180 / Math.PI);
    }

    /// <summary>Its body.</summary>
    public ArcStride Stride { get; }

    /// <summary>How high its middle is above the ground it stands on, in centimetres.</summary>
    public double Height => _profile.Height;

    /// <summary>Whether it is on its way, or would be if it found one from where it is.</summary>
    public bool Wants { get; private set; }

    /// <summary>How many times longer its way to its target is than the straight line; infinite when it has none, and 0 while it goes after no one.</summary>
    public double Detour
    {
        get
        {
            if (!_chases || _goal is not { } goal)
            {
                return 0;
            }

            return _way.Exists ? _way.Follow(Stride.Ground, 0).Left / Math.Max(Level(goal - Stride.Ground), 1) : double.PositiveInfinity;
        }
    }

    /// <inheritdoc/>
    public override ArcPose Pose
    {
        get
        {
            Rotator turn = ArcHoverMath.ToRotator(Stride.Turn);
            return new ArcPose(Stride.Location.ToVector3D(), Stride.Velocity.ToVector3D(), turn.Yaw * Math.PI / 180, turn.Pitch * Math.PI / 180, false,
                turn.Roll * Math.PI / 180, Stride.Spin.ToVector3D());
        }
    }

    /// <inheritdoc/>
    public override ArcPose GunPose
    {
        get
        {
            if (_head is null)
            {
                return Pose;
            }

            (Double3 place, Quaternion turned) = _head.Carried(Stride.Location, Stride.Turn);
            Rotator turn = ArcHoverMath.ToRotator(turned);
            return Pose with { Location = place.ToVector3D(), Yaw = turn.Yaw * Math.PI / 180, Pitch = turn.Pitch * Math.PI / 180, Roll = turn.Roll * Math.PI / 180 };
        }
    }

    /// <inheritdoc/>
    public override (Vector3D Eye, Vector3D Gaze)? Sight
    {
        get
        {
            if (_head is null)
            {
                return null;
            }

            Double3 eye = _head.Place(Stride.Location, Stride.Turn).Location;
            return (eye.ToVector3D(), (eye + _head.Gaze).ToVector3D());
        }
    }

    /// <inheritdoc/>
    public override IArcPushable? Body => null;

    /// <inheritdoc/>
    public override Vector3D? LooksAt => _head is null || Dead ? null
        : Aim ?? _noticed ?? (_head.Place(Stride.Location, Stride.Turn).Location + (_head.Gaze * LookDistance)).ToVector3D();

    /// <inheritdoc/>
    public override bool FiresOnTheMove => _head is not null;

    /// <inheritdoc/>
    public override bool AtRest => Dead && Stride.AtRest && Lie();

    /// <inheritdoc/>
    public override bool Lost => Stride.Lost;

    /// <inheritdoc/>
    public override bool Settled => Lie() && (Dead ? Stride.AtRest : Stride.Still && _head is not { Still: false });

    /// <inheritdoc/>
    public override void Die(double now)
    {
        base.Die(now);
        _head?.Fix(Stride.Turn);
        _clock = now;
    }

    /// <inheritdoc/>
    public override void Advance(double now, ArcPerception perception, bool holdsStill)
    {
        double clock = Math.Max(_clock ?? now, now - (MaxSteps * StepSeconds));
        for (; clock + StepSeconds <= now + 1e-9; clock += StepSeconds)
        {
            foreach (ArcFallingLimb limb in _fallen.Values)
            {
                limb.Step(StepSeconds);
            }

            if (Dead)
            {
                Stride.Fall(StepSeconds);
                continue;
            }

            if (Stride.Airborne)
            {
                Stride.Fly(StepSeconds);
                _ = Stand(null);
                continue;
            }

            Stride.Step(StepSeconds, Next(clock + StepSeconds, perception, holdsStill));
            Look(perception);
        }

        _clock = clock;
    }

    /// <inheritdoc/>
    public override void Wake(double now) => _clock = now;

    /// <inheritdoc/>
    public override bool DropFrom(IReadOnlyList<int> gone, double now)
    {
        bool falls = Dead && Stride.DropFrom(gone);
        int limbs = _fallen.Values.Count(limb => limb.DropFrom(gone));
        return falls || limbs > 0;
    }

    /// <inheritdoc/>
    public override void Broke(Func<int, bool> attached)
    {
        for (int leg = 0; leg < Stride.Legs.Count; leg++)
        {
            (ArcLeg shape, ArcLegPose pose) = (Stride.Legs[leg], Stride.Poses[leg]);
            if (_fallen.ContainsKey(shape.LowerPartId) || attached(shape.LowerPartId))
            {
                // A leg without its lower part may still lose its upper one.
                if (_fallen.ContainsKey(shape.LowerPartId) && !attached(shape.UpperPartId))
                {
                    Drop(shape.UpperPartId, pose.Hip, pose.Knee, pose.Upper);
                }

                continue;
            }

            Stride.Lose(leg);
            Drop(shape.LowerPartId, pose.Knee, pose.Foot, pose.Lower);
            if (!attached(shape.UpperPartId))
            {
                Drop(shape.UpperPartId, pose.Hip, pose.Knee, pose.Upper);
            }
        }

        foreach (ArcWalkerPart part in _carried)
        {
            if (!attached(part.PartId) && Place(part) is { } place)
            {
                Drop(part.PartId, place, place + (ArcHoverMath.Up * PieceLength), Stride.Turn);
            }
        }
    }

    /// <summary>A bullet does not move it: it is too heavy.</summary>
    /// <param name="direction">The way the bullet flew.</param>
    /// <param name="magnitude">The bullet's force class.</param>
    /// <returns>False.</returns>
    public override bool Hit(Vector3D direction, ForceMagnitude magnitude) => false;

    /// <inheritdoc/>
    public override PendulumQuaternion Rotation(PendulumQuaternionField field) => Wire(Stride.Turn, field);

    /// <inheritdoc/>
    public override bool HoldsFire(Vector3D muzzle, Vector3D point, double within) =>
        _head is not null && (!Points(_head, Double3.From(point) - Double3.From(muzzle), within) || Barred(_head, Double3.From(muzzle)));

    /// <inheritdoc/>
    public override Vector3D AimPoint(Vector3D muzzle, Vector3D point, double within)
    {
        Double3 way = Double3.From(point) - Double3.From(muzzle);
        if (_head is null || Points(_head, way, within))
        {
            return point;
        }

        Double3 ahead = Double3.From(muzzle) + (_head.Gaze * Math.Max(Level(way), LookDistance));
        return new Vector3D(ahead.X, ahead.Y, point.Z);
    }

    /// <inheritdoc/>
    public override IReadOnlyList<PendulumValue> PartPoses(IReadOnlyList<int> gone) =>
        new ArcPartPoses([.. Enumerable.Range(0, Stride.Legs.Count).SelectMany(Leg).Concat(Head()).Select(part => gone.Contains(part.PartId) ? part with { State = ArcPartPose.Gone } : part)]).Values();

    /// <inheritdoc/>
    public override Vector3D? PartLocation(int partId)
    {
        if (_fallen.TryGetValue(partId, out ArcFallingLimb? fallen))
        {
            return fallen.Location.ToVector3D();
        }

        for (int leg = 0; leg < Stride.Legs.Count; leg++)
        {
            (ArcLeg shape, ArcLegPose pose) = (Stride.Legs[leg], Stride.Poses[leg]);
            if (partId == shape.UpperPartId || partId == shape.LowerPartId)
            {
                return (partId == shape.UpperPartId ? pose.Hip : pose.Knee).ToVector3D();
            }
        }

        return partId == _head?.PartId ? _head.Place(Stride.Location, Stride.Turn).Location.ToVector3D()
            : _carried.FirstOrDefault(part => part.PartId == partId) is { } carried ? Place(carried)?.ToVector3D()
            : null;
    }

    // Where a part is that sits on its head or its body; null for one on a leg, which has no place of its own.
    private Double3? Place(ArcWalkerPart part)
    {
        if (part.BodyPartId != _head?.PartId)
        {
            return part.BodyPartId == _body ? Stride.Location + ArcHoverMath.Rotate(Stride.Turn, Double3.From(part.Location)) : null;
        }

        (Double3 place, Quaternion turned) = _head.Carried(Stride.Location, Stride.Turn);
        return place + ArcHoverMath.Rotate(turned, Double3.From(part.Location));
    }

    // Whether its gun points where a shot has to go, with its head turned as it is and as far as the gun tilts.
    private bool Points(ArcHead head, Double3 way, double within)
    {
        double level = Level(way);
        return Double3.Dot(head.Gaze, way) >= level * Math.Cos(within * Math.PI / 180)
            && Math.Abs(way.Z) <= level * Math.Tan(_profile.Head!.GunTilt * Math.PI / 180);
    }

    // Whether something is between its head and the muzzle, such as a wall the barrel sticks through.
    private bool Barred(ArcHead head, Double3 muzzle)
    {
        Double3 eye = head.Place(Stride.Location, Stride.Turn).Location;
        Double3 barrel = muzzle - eye;
        return _collision?.Raycast(eye.ToVector3D(), barrel.Normalized().ToVector3(), barrel.Length(), ArcWeaponDefaults.BulletTraceChannel, CollisionComplexity.Complex) is not null;
    }

    private IEnumerable<ArcPartPose> Head()
    {
        if (_head is null)
        {
            yield break;
        }

        (Double3 head, Quaternion turned) = _head.Place(Stride.Location, Stride.Turn);
        yield return new ArcPartPose(_head.PartId, Wire(turned, ArcPartPoses.RotationField), head.ToVector3D());
    }

    private IEnumerable<ArcPartPose> Leg(int leg)
    {
        (ArcLeg shape, ArcLegPose pose) = (Stride.Legs[leg], Stride.Poses[leg]);
        yield return Part(shape.UpperPartId, pose.Upper, pose.Hip);
        yield return Part(shape.LowerPartId, pose.Lower, pose.Knee);
    }

    // A part of a leg: where the leg has it, or where it fell.
    private ArcPartPose Part(int part, Quaternion turn, Double3 place) => _fallen.TryGetValue(part, out ArcFallingLimb? limb)
        ? new ArcPartPose(part, Wire(limb.Turn, ArcPartPoses.RotationField), limb.Location.ToVector3D())
        : new ArcPartPose(part, Wire(turn, ArcPartPoses.RotationField), place.ToVector3D());

    private void Drop(int part, Double3 start, Double3 end, Quaternion turn) =>
        _fallen.TryAdd(part, new ArcFallingLimb(start, end, turn, Stride.Velocity, _collision, Stride.Ground.Z));

    // Whether every part that fell off it lies still.
    private bool Lie() => _fallen.Count == 0 || _fallen.Values.All(static limb => limb.AtRest);

    private static PendulumQuaternion Wire(Quaternion turn, PendulumQuaternionField field) => PendulumRotations.FromComponents(turn.X, turn.Y, turn.Z, turn.W, field);

    private static double Level(Double3 way) => Math.Sqrt((way.X * way.X) + (way.Y * way.Y));

    // Its head turns to what it noticed, and ahead while there is nothing.
    private void Look(ArcPerception perception)
    {
        if (_head is null)
        {
            return;
        }

        _noticed = perception.Alertness == ArcAiState.Idle ? null : perception.TargetLocation ?? perception.LastKnownLocation ?? perception.Stimulus;
        Double3 way = (Aim ?? _noticed) is { } place ? Double3.From(place) - Stride.Location : default;
        _head.Turn(Level(way) > 1 ? Math.Atan2(way.Y, way.X) * 180 / Math.PI : ArcHoverMath.ToRotator(Stride.Turn).Yaw, StepSeconds);
    }

    // Where it goes in its next step.
    private ArcStrideOrder Next(double clock, ArcPerception perception, bool holdsStill)
    {
        Vector3D? known = perception.TargetLocation ?? perception.LastKnownLocation;
        Double3? target = known is { } place ? Double3.From(place) : null;
        _chases = perception.Alertness == ArcAiState.Combat;
        if (holdsStill)
        {
            return Stand(target);
        }

        switch (perception.Alertness)
        {
            case ArcAiState.Combat when target is { } prey:
                return Go(clock, prey, _profile.ChaseSpeed, _profile.StopDistance);
            case ArcAiState.Idle:
                return Settles ? Stand(null) : Patrol(clock);
            default:
                Double3? noticed = target ?? (perception.Stimulus is { } stimulus ? Double3.From(stimulus) : null);
                return noticed is { } spot && (target is not null || perception.Investigate) ? Go(clock, spot, _profile.AlertSpeed, _profile.StopDistance) : Stand(noticed);
        }
    }

    private ArcStrideOrder Stand(Double3? face)
    {
        _way.Clear();
        (_goal, _along, Wants) = (null, null, false);
        return ArcStrideOrder.Stand(face);
    }

    // To a place, up to some distance before it.
    private ArcStrideOrder Go(double clock, Double3 place, double speed, double stop)
    {
        if (Level(place - Stride.Ground) <= stop)
        {
            return Stand(place);
        }

        if (clock >= _planAt && (_goal is not { } last || Level(place - last) > MovedDistance || !_way.Exists || Strayed() || Stride.Blocked))
        {
            (_goal, _along) = (place, null);
            _way.Begin(Stride.Ground, Find(Stride.Start, place, ChaseReach));
            _astray = !_way.Exists && Stride.Astray;
            _planAt = clock + (_way.Exists ? _profile.ReplanSeconds : RetrySeconds);
        }

        if (!_way.Exists)
        {
            // Off its ground it is stuck; on it, there is only no way there.
            Wants = _astray;
            return ArcStrideOrder.Stand(place);
        }

        // Its way may end before the place, which is too near a wall for its size. It stops less far before that end then.
        double before = Math.Max(0, stop - Level(place - _way.End));
        double left = Level(_way.End - Stride.Ground) - before;
        // Where it can get no nearer on a small piece of ground, it is stuck there.
        Wants = left > Arrived || (Level(place - _way.End) > stop + Arrived && Stride.Astray);
        return (left > Reached ? Follow(speed, before) : null) ?? ArcStrideOrder.Stand(place);
    }

    // Along its route: it always knows its way a good piece ahead, so it does not stop between two stretches.
    private ArcStrideOrder Patrol(double clock)
    {
        if (_route is null)
        {
            return Stand(null);
        }

        bool blocked = Stride.Blocked && clock >= _planAt;
        if (_along is null || !_way.Exists || Strayed() || blocked)
        {
            _way.Clear();
            _along ??= _route.Distances[_route.Nearest(Stride.Ground.ToVector3D())];
        }

        if (clock >= _planAt && (!_way.Exists || _way.Follow(Stride.Ground, 0).Left < RouteAhead))
        {
            Lengthen(clock, _route, _along.Value);
            _planAt = blocked ? Math.Max(_planAt, clock + _profile.ReplanSeconds) : _planAt;
        }

        // Somewhere it cannot get to its route from, such as a roof it jumped onto, it is as stuck as in a hollow.
        Wants = true;
        return Follow(_profile.IdleSpeed, 0) ?? ArcStrideOrder.Stand();
    }

    // Adds the next stretch of its route to its way. It leaves out what it cannot reach, such as a part of the route it is
    // too wide for. Where that is a long piece, or the way around it is, it turns back and walks the part it is on.
    private void Lengthen(double clock, ArcHomePoints route, double from)
    {
        double direction = _direction;
        if (Extend(route, from, RouteGap, MostDetour))
        {
            return;
        }

        _direction = -direction;
        if (Extend(route, from, RouteGap, MostDetour) || Extend(route, from, 2 * route.Length, double.PositiveInfinity))
        {
            return;
        }

        // It can reach none of it: it looks again later.
        _planAt = clock + RetrySeconds;
    }

    // Goes on to the first stop within a distance along the route that it can reach by a way at most so many times as long as that.
    private bool Extend(ArcHomePoints route, double from, double most, double detour)
    {
        Double3 start = _way.Exists ? _way.End : Stride.Start;
        for (double tried = _stretch; tried <= most; tried += _stretch)
        {
            from = NextStop(route, from);
            if (Near(route.PointAt(from)) is not { } place || Level(place - start) < LookAhead || Find(start, place, StopReach) is not { Count: > 0 } corners
                || Length(start, corners) > tried * detour)
            {
                continue;
            }

            _along = from;
            if (_way.Exists)
            {
                _way.Append(corners);
            }
            else
            {
                _way.Begin(Stride.Ground, corners);
            }

            return true;
        }

        return false;
    }

    private static double Length(Double3 from, IReadOnlyList<Vector3D> corners)
    {
        double length = 0;
        foreach (Vector3D corner in corners)
        {
            Double3 to = Double3.From(corner);
            (length, from) = (length + Level(to - from), to);
        }

        return length;
    }

    // The next stop on its route; at the end of a route that is no loop it turns back.
    private double NextStop(ArcHomePoints route, double from)
    {
        double to = from + (_stretch * _direction);
        if (route.Closed || (to >= 0 && to <= route.Length))
        {
            return to;
        }

        double end = Math.Clamp(to, 0, route.Length);
        _direction = -_direction;

        // Not to the very end and straight back when it is nearly there already.
        return Math.Abs(end - from) > LookAhead ? end : Math.Clamp(from + (_stretch * _direction), 0, route.Length);
    }

    private ArcStrideOrder? Follow(double speed, double stop)
    {
        if (!_way.Exists)
        {
            return null;
        }

        // Beside its way it still has to go at least the straight line.
        (Double3 place, double left, _) = _way.Follow(Stride.Ground, LookAhead);
        left = Math.Max(left, Level(_way.End - Stride.Ground));
        return new ArcStrideOrder(place, _way.Pace(Stride.Ground, _profile.TurnRate, _profile.Acceleration, speed), left - stop, null);
    }

    private bool Strayed() => _way.Exists && _way.Follow(Stride.Ground, 0).Off > OffDistance;

    private Double3? Near(Vector3D place) => _paths is null ? Double3.From(place) : _paths.Nearest(place, RouteReach) is { } near ? Double3.From(near) : null;

    private IReadOnlyList<Vector3D> Find(Double3 from, Double3 to, double reach) => _paths is null ? [to.ToVector3D()] : _paths.Approach(from.ToVector3D(), to.ToVector3D(), reach);
}
