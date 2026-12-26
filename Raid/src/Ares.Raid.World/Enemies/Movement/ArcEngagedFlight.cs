using Ares.Common.Game.Enemies;
using Ares.Raid.World.Collision;
using Ares.Raid.World.Sight;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Enemies;

namespace Ares.Raid.World.Enemies.Movement;

/// <summary>What an engaged ARC is doing (see <see cref="ArcEngagedFlight"/>).</summary>
public enum ArcEngagedMode
{
    /// <summary>It noticed something: it brakes and turns to face it.</summary>
    Notice,

    /// <summary>It hovers where it is, facing its target or what it heard, looking around while it senses nothing.</summary>
    Watch,

    /// <summary>It flies to a vantage point that sees a stimulus and looks around there.</summary>
    Investigate,

    /// <summary>
    /// It holds a stand-off point around its target with a line of sight, facing it; when no stand-off point sees it, it
    /// flies to a vantage point that does; when it cannot see it at all, it pursues it as it searches, from vantage point to
    /// vantage point around where it was headed.
    /// </summary>
    Combat,

    /// <summary>It looks where the latest noise came from, then searches around where it last knew its target to be.</summary>
    Search,

    /// <summary>It flies back to the point of its route it left.</summary>
    Return,
}

/// <summary>
/// An ARC's movement while it is aware of a player (see <see cref="ArcEngagementProfile"/>), flown on its body and hover
/// controller: it pilots an <see cref="ArcHitFlight"/> (<see cref="ArcHitFlight.Pilot"/>), so a hit pushes it as it pushes
/// an ARC reacting to hits, broken thrusters slow it the same way, and its collision sphere slides along what it touches.
/// Each <see cref="Advance"/> takes what the ARC perceives (<see cref="ArcPerception"/>) and picks a mode
/// (<see cref="ArcEngagedMode"/>); each step of its controller the mode gives a point to fly to and a heading, and its
/// pilot (<see cref="ArcEngagedPilot"/>) flies there smoothly, braking short of what it would run into. It flies straight
/// where the way is clear for its body with its clearance (<see cref="ArcFlightSafety"/>) and along a path of the air
/// navigation where it is not (<see cref="ArcEngagedPathing"/>). The points it looks from are vantage points
/// (<see cref="ArcVantageFinder"/>) that see what it looks at, such as through a door or a hole into a building, never
/// over a roof its target is under; one that is under cover itself also looks from points inside. Every point it flies to
/// while engaged lies within its leash of its home. Once it is idle again it flies back to its home, the point of its route it left, and <see cref="Returned"/> says when it is there to
/// hand back to its idle movement. It is deterministic for its seed.
/// </summary>
public sealed class ArcEngagedFlight : IArcPilot
{
    private const double ToRadians = Math.PI / 180;
    private const double ToDegrees = 180 / Math.PI;

    // Below this horizontal speed (cm/s) it keeps its heading where it faces its travel.
    private const double FacingSpeed = 30;

    // It counts as at a point it comes this close to (cm).
    private const double HoldDistance = 150;

    // Share of the way its estimate of how its point moves follows each move of the point, and how long (seconds) a point
    // stays put before it counts as still.
    private const double GoalVelocityBlend = 0.3;
    private const double GoalStillSeconds = 0.3;

    // Its stand-off bearing follows the side of its target it is on once the two are this far apart (degrees).
    private const double BearingSlack = 30;

    // It stops dashing to a stand-off point this share of its dash distance away.
    private const double DashEndShare = 0.5;

    // A stimulus, or a spot it seeks a vantage point for, this far (cm) from the one before is a new one.
    private const double NewSpotDistance = 300;

    // On a path it steers at least this far ahead (cm), and farther by its planned speed times these seconds.
    private const double MinPathAhead = 200;
    private const double PathAheadSeconds = 0.6;

    private readonly ArcMovementProfile _profile;
    private readonly ArcEngagementProfile _settings;
    private readonly ArcEngagedSight _sight;
    private readonly ArcFlightSafety? _safety;
    private readonly ArcEngagedPathing? _pathing;
    private readonly ArcWayOut? _wayOut;
    private readonly ArcEngagedPilot _pilot;
    private readonly ArcVantageFinder _vantages;
    private readonly ArcEngagedSearch _search;
    private readonly ArcStuck _stuck = new(ArcEngagedSearch.NoProgressDistance, ArcEngagedSearch.NoProgressSeconds);
    private readonly Random _random;
    private readonly Double3 _home;
    private readonly double _stepSeconds;

    private ArcPerception _perception;
    private bool _started;
    private double _noticeUntil;
    private bool _hunted;
    private ulong _target;
    private Double3 _holdPoint;
    private Double3? _goal;
    private Double3 _goalVelocity;
    private Double3 _movedFrom;
    private double _movedAt;

    // Investigating: the stimulus, when it started looking around at its vantage point, and the last stimulus done.
    private Double3? _investigating;
    private double? _lookingSince;
    private Double3? _investigated;

    // Combat: its stand-off range and height for this fight, the bearing around its target, its strafe, whether no stand-off
    // point it probed sees its target, its dash.
    private bool _standOffSet;
    private double _range;
    private double _height;
    private double _bearing;
    private double _strafeRate;
    private double _strafeUntil;
    private double _evaluateAt;
    private bool _blind;
    private bool _dashing;
    private double _dashSpeed;

    // Combat: whether it stopped to shoot and has yet to pick its next stand-off point.
    private bool _stopped;

    // Combat: whether it pursues a target it lost sight of (its search carries on once it is no longer in combat).
    private bool _pursuing;

    // The vantage point it flies to (to investigate, or to see its target).
    private Double3? _vantage;

    /// <summary>Takes over the piloting of an ARC's body.</summary>
    /// <param name="profile">How it moves; its <see cref="ArcMovementProfile.Engagement"/> shapes this flight.</param>
    /// <param name="body">Its body and hover controller, a fresh one or one already reacting to hits; this flight becomes its pilot.</param>
    /// <param name="home">The point of its route it left, which it returns to and is leashed around, in world centimetres.</param>
    /// <param name="collision">The map's collision (and its air navigation), or null to fly through everything.</param>
    /// <param name="seed">Seed of its choices.</param>
    /// <param name="sight">How it judges the sight from a point; null for the AI visibility channel of <paramref name="collision"/> alone, to a point's own height.</param>
    public ArcEngagedFlight(ArcMovementProfile profile, ArcHitFlight body, Vector3D home, CollisionWorld? collision, int seed, ArcEngagedSight? sight = null)
    {
        _profile = profile ?? throw new ArgumentNullException(nameof(profile));
        Body = body ?? throw new ArgumentNullException(nameof(body));
        _settings = profile.Engagement;
        _sight = sight ?? new ArcEngagedSight(new SightLines(collision, null), 0, 0, 0);
        _safety = ArcFlightSafety.For(profile, collision);
        _pathing = ArcEngagedPathing.For(profile, _safety, collision, _settings.TransitSpeed);
        _wayOut = _safety is null ? null : new ArcWayOut(_safety, profile.BodyRadius);
        _vantages = new ArcVantageFinder(_settings, _sight, _safety, InLeash, seed);
        _search = new ArcEngagedSearch(_settings, _sight, _safety, InLeash, point => _pathing?.Failed(point) == true, seed + 2);
        _random = new Random(seed);
        _home = Double3.From(home);
        _stepSeconds = ArcHoverTuning.From(profile.Physics).StepSeconds;
        ArcPose pose = body.Pose;
        _holdPoint = Double3.From(pose.Location);
        _pilot = new ArcEngagedPilot(profile, _safety, _holdPoint, Double3.From(pose.Velocity), pose.Yaw * ToDegrees) { Map = collision };
        body.Pilot = this;
    }

    /// <summary>The body it flies; hits go to it (<see cref="ArcHitFlight.Hit"/>), and its pose is the ARC's.</summary>
    public ArcHitFlight Body { get; }

    /// <summary>How it gives way to other ARCs, or null to fly as if it were alone.</summary>
    internal ArcAvoidance? Avoidance
    {
        get => _pilot.Avoidance;
        init => _pilot.Avoidance = value;
    }

    /// <summary>What it is doing.</summary>
    public ArcEngagedMode Mode { get; private set; } = ArcEngagedMode.Notice;

    /// <summary>The point it flies to or holds, or null while it brakes.</summary>
    public Vector3D? Goal => _goal?.ToVector3D();

    /// <summary>The open spot it backs out of a tight spot to before it goes on to its goal, or null.</summary>
    public Vector3D? BackingOut { get; private set; }

    /// <summary>
    /// Whether its weapon is running, from the start of a pattern to the end of its cool-down: an ARC that stops to shoot
    /// (<see cref="ArcEngagementProfile.StopToShoot"/>) hovers in place meanwhile, and flies to a new stand-off point after.
    /// </summary>
    public bool Shooting { get; set; }

    /// <summary>
    /// Whether its weapon only cools down any more: an ARC that need not wait for that
    /// (<see cref="ArcEngagementProfile.MovesInCoolDown"/>) moves on.
    /// </summary>
    public bool CoolingDown { get; set; }

    /// <summary>
    /// The height an ARC that leaves the raid flies straight up to, whatever it perceives, as fast as its hover controller
    /// takes it, and that controller's speed (an index of <see cref="ArcPhysicsProfile.Speeds"/>); null while it stays.
    /// </summary>
    public (double Height, int HoverSpeed)? Exit { get; set; }

    /// <summary>Whether it is back at its home, idle, to hand back to its idle movement (<see cref="ArcFlight"/>).</summary>
    public bool Returned { get; private set; }

    /// <summary>
    /// Whether an ARC perceiving this is engaged: it is alert or in combat, or it senses a target or has a stimulus to look
    /// at (an idle ARC turns to what it starts to notice or hears).
    /// </summary>
    /// <param name="perception">What it perceives.</param>
    public static bool Engages(ArcPerception perception) =>
        perception.Alertness > ArcAiState.Idle || perception.TargetLocation is not null || perception.Stimulus is not null;

    /// <summary>Gives its body back: from now on it pilots it no more (the body then holds or heads as a hit reaction does).</summary>
    public void Release() => Body.Pilot = null;

    /// <summary>Moves it on to a time on the raid clock with what it perceives now.</summary>
    /// <param name="now">Raid clock, in seconds.</param>
    /// <param name="perception">What it perceives this tick.</param>
    public void Advance(double now, ArcPerception perception)
    {
        _perception = perception;
        Decide(now);
        Body.Advance(now);
    }

    // Picks its mode for what it perceives.
    private void Decide(double now)
    {
        ArcPerception perception = _perception;
        if (!Engages(perception))
        {
            Enter(ArcEngagedMode.Return);
            return;
        }

        Returned = false;
        if (perception.Target != _target)
        {
            // A new target is one it has yet to hunt.
            (_target, _hunted) = (perception.Target, false);
        }

        if (perception.Alertness >= ArcAiState.Combat)
        {
            _started = _hunted = true;
            Enter(ArcEngagedMode.Combat);
            return;
        }

        _hunted |= perception.TargetVisible;
        if (!_started || Mode == ArcEngagedMode.Return)
        {
            _started = true;
            _noticeUntil = now + _settings.NoticeSeconds;
            Enter(ArcEngagedMode.Notice);
            return;
        }

        if (Mode == ArcEngagedMode.Notice && now < _noticeUntil)
        {
            return;
        }

        if (perception.TargetLocation is not null)
        {
            Enter(ArcEngagedMode.Watch);
            return;
        }

        Double3? stimulus = perception.Stimulus is { } heard ? Double3.From(heard) : null;
        if (perception.Investigate && stimulus is { } source && (_investigated is not { } done || (done - source).Length() > NewSpotDistance))
        {
            Investigate(source);
            return;
        }

        if (Mode == ArcEngagedMode.Investigate && _investigated is null)
        {
            return;
        }

        // It searches for a target it hunted, or around what it investigated, or where it was told its target is.
        bool told = perception.Target != 0 && perception.LastKnownLocation is not null;
        if ((_hunted || _investigated is not null || told) && (perception.LastKnownLocation ?? perception.Stimulus) is not null)
        {
            Enter(ArcEngagedMode.Search);
            return;
        }

        Enter(ArcEngagedMode.Watch);
    }

    // Switches to a mode, starting it over only when it changes.
    private void Enter(ArcEngagedMode mode)
    {
        if (Mode == mode)
        {
            return;
        }

        // A pursuit that ends with the fight goes on as the search.
        bool pursued = _pursuing && mode == ArcEngagedMode.Search;
        Mode = mode;
        _holdPoint = Double3.From(Body.Pose.Location);
        (_standOffSet, _dashing, _vantage, _pursuing) = (false, false, null, false);
        _vantages.Clear();
        if (pursued)
        {
            return;
        }

        _search.Reset();
        _pathing?.Reset();
    }

    // Starts (or carries on) investigating a stimulus: a new one gets a new search for a vantage point.
    private void Investigate(Double3 stimulus)
    {
        if (Mode == ArcEngagedMode.Investigate && _investigating is { } current && (current - stimulus).Length() <= NewSpotDistance)
        {
            return;
        }

        Enter(ArcEngagedMode.Investigate);
        (_investigating, _investigated, _lookingSince, _vantage) = (stimulus, null, null, null);
        _vantages.Begin(stimulus, Double3.From(Body.Pose.Location));
    }

    ArcHoverInput IArcPilot.Steer(ArcPilotState state)
    {
        Double3 location = state.Location;
        if (Exit is { } exit)
        {
            ArcHoverSpeedProfile speed = _profile.Physics.Speeds[exit.HoverSpeed];

            // Its controller aims past its destination by its own velocity: led by that, the destination stays straight above
            // it, so it climbs upright instead of leaning back and forth over the place it left from.
            Double3 lead = state.Velocity * (ArcHoverTuning.OvershootVelocityTime / 2);
            Vector3D above = new(location.X + lead.X, location.Y + lead.Y, exit.Height);
            return new ArcHoverInput(above, null, new ArcHoverSpeed(speed.MaxLean, speed.RotationSpeed, speed.AdditionalForce), true, PushesUp: true);
        }

        _pathing?.Step();
        _vantages.Step();
        ArcEngagedLeg leg = Mode switch
        {
            ArcEngagedMode.Notice => new ArcEngagedLeg(null, FacingFocus(location), 0),
            ArcEngagedMode.Watch => new ArcEngagedLeg(_holdPoint, Watching(location, state.Clock), _settings.RepositionSpeed),
            ArcEngagedMode.Investigate => Investigating(location, state.Clock),
            ArcEngagedMode.Combat => Fighting(location, state.Yaw, state.Clock),
            ArcEngagedMode.Search => _search.Step(location, state.Yaw, state.Clock, _perception),
            _ => Returning(location),
        };
        return Fly(state, leg.Goal, leg.Facing ?? Travel(), leg.Cap);
    }

    // Steers toward a point (along a path where it needs one), keeping up with how the point moves.
    private ArcHoverInput Fly(ArcPilotState state, Double3? goal, double? facing, double cap)
    {
        Double3 location = state.Location;
        // How its point moves, measured from one move to the next (it may move every step, or only when the ARC perceives
        // anew); a jump faster than twice its top dash speed counts as none, and a point still for a while has stopped. It
        // keeps up with that and closes the rest.
        if (goal is not { } next || _goal is not { } last)
        {
            (_goalVelocity, _movedFrom, _movedAt) = (default, goal ?? default, state.Clock);
        }
        else if (next != last)
        {
            Double3 moved = (next - _movedFrom) * (1 / Math.Max(_stepSeconds, state.Clock - _movedAt));
            _goalVelocity = moved.Length() > 2 * _settings.MaxDashSpeed ? default : _goalVelocity + ((moved - _goalVelocity) * GoalVelocityBlend);
            (_movedFrom, _movedAt) = (next, state.Clock);
        }
        else if (state.Clock - _movedAt > GoalStillSeconds)
        {
            _goalVelocity = default;
        }

        _goal = goal;
        (BackingOut, _pilot.BacksOut) = (null, false);
        if (goal is not { } point)
        {
            return _pilot.Steer(location, state.Velocity, state.Yaw, null, 0, default, facing, cap);
        }

        if (Avoidance?.Held(point) > 0 && At(point, location))
        {
            // Another ARC holds its point: it waits beside that one instead of circling it.
            return _pilot.Steer(location, state.Velocity, state.Yaw, location, 0, _goalVelocity, facing, cap);
        }

        Double3? spot = _wayOut?.Toward(location, point, _pathing?.Lost == true, Body.StuckSeconds, state.Clock);
        BackingOut = spot?.ToVector3D();
        _pilot.BacksOut = spot is not null;
        if (spot is { } open)
        {
            // In a tight spot it backs out before it goes on.
            return _pilot.Steer(location, state.Velocity, state.Yaw, open, (open - location).Length(), default, facing, _settings.RepositionSpeed);
        }

        if (_pathing is null)
        {
            return _pilot.Steer(location, state.Velocity, state.Yaw, point, (point - location).Length(), _goalVelocity, facing, cap);
        }

        // Without a way there (yet) it stops where it is.
        double ahead = Math.Max(MinPathAhead, _pilot.Planned.Length() * PathAheadSeconds);
        return _pathing.Toward(location, point, ahead) is { } way
            ? _pilot.Steer(location, state.Velocity, state.Yaw, way.Aim, way.Remaining, _goalVelocity, facing, cap)
            : _pilot.Steer(location, state.Velocity, state.Yaw, null, 0, default, facing, cap);
    }

    // Watching: it faces its target while it senses it, else looks around toward what it heard, sweeping from the time of
    // its last stimulus.
    private double? Watching(Double3 location, double clock)
    {
        if (FacingFocus(location) is not { } yaw)
        {
            return null;
        }

        double since = double.IsFinite(_perception.LastStimulusTime) ? _perception.LastStimulusTime : _noticeUntil;
        return _perception.TargetLocation is not null ? yaw : LookAround(yaw, since, clock);
    }

    // Investigating: to the vantage point that sees the stimulus, facing it, then a look around there; done after one sweep.
    // Without a vantage point it looks around from where it is.
    private ArcEngagedLeg Investigating(Double3 location, double clock)
    {
        if (_investigating is not { } stimulus)
        {
            return new ArcEngagedLeg(_holdPoint, null, _settings.RepositionSpeed);
        }

        double yaw = Yaw(stimulus - location);
        Double3? point = _lookingSince is null ? Vantage(location, clock) : _vantage;
        if (_lookingSince is null && (point is { } there ? At(there, location) : !_vantages.Searching))
        {
            _lookingSince = clock;
        }

        if (_lookingSince is not { } since)
        {
            return new ArcEngagedLeg(point, yaw, _settings.TransitSpeed);
        }

        if (clock - since >= _settings.LookAroundSeconds)
        {
            _investigated = stimulus;
        }

        return new ArcEngagedLeg(point, LookAround(yaw, since, clock), _settings.RepositionSpeed);
    }

    // Starts chasing a target it no longer sees, unless it is chasing already.
    private void BeginPursuit()
    {
        if (_pursuing)
        {
            return;
        }

        _pursuing = true;
        _search.Reset();
        _pathing?.Reset();
    }

    // Combat: while it sees its target, its stand-off point around it, sliding sideways, checked for a line of sight now and
    // then; it dashes to a point far off and always faces its target. When no stand-off point sees its target, it flies to a
    // vantage point that sees it. When it does not see it, it pursues it at once, as it searches: from vantage point to
    // vantage point around where its target was headed, never waiting where its target is not; once it sees it again it
    // takes up its stand-off anew. One that stops to shoot brakes and hovers, facing its target, while its weapon runs, then
    // flies to a new bearing around its target.
    private ArcEngagedLeg Fighting(Double3 location, double yaw, double clock)
    {
        if (Shooting && _settings.StopToShoot && !(CoolingDown && _settings.MovesInCoolDown))
        {
            _stopped = true;
            return new ArcEngagedLeg(null, FacingFocus(location), 0);
        }

        ArcPerception perception = _perception;
        Vector3D? visible = perception.TargetLocation;
        if (visible is null && (perception.LastKnownLocation ?? perception.Stimulus) is not null)
        {
            BeginPursuit();
            return _search.Pursue(location, yaw, clock, perception);
        }

        if (_pursuing)
        {
            (_pursuing, _vantage) = (false, null);
            (_evaluateAt, _blind) = (clock, false);
        }

        if (visible is not { } seen)
        {
            return new ArcEngagedLeg(_holdPoint, null, _settings.RepositionSpeed);
        }

        Double3 target = Double3.From(seen);
        if (!_standOffSet)
        {
            _standOffSet = true;
            _range = _settings.StandOffDistance + (((_random.NextDouble() * 2) - 1) * _settings.StandOffSpread);
            _height = _settings.MinHeight + (_random.NextDouble() * (_settings.MaxHeight - _settings.MinHeight));
            _bearing = Bearing(target, location);
            (_evaluateAt, _strafeUntil, _blind) = (clock, clock, false);
        }

        if (_stopped)
        {
            _stopped = false;
            _bearing = Bearing(target, location) + (((_random.NextDouble() * 2) - 1) * _settings.ShotMoveAngle * ToRadians);
            _evaluateAt = clock;
        }

        if (clock >= _strafeUntil)
        {
            double strafe = _settings.MinStrafeSpeed + (_random.NextDouble() * (_settings.MaxStrafeSpeed - _settings.MinStrafeSpeed));
            _strafeRate = (_random.NextDouble() < 0.5 ? -1 : 1) * strafe / _range;
            _strafeUntil = clock + (_settings.StrafeSeconds * (0.5 + _random.NextDouble()));
        }

        _bearing += _strafeRate * _stepSeconds;
        if (clock >= _evaluateAt)
        {
            _evaluateAt = clock + _settings.RepositionSeconds;
            Position(target, location);
        }

        double facing = Yaw(target - location);
        if (_blind)
        {
            return new ArcEngagedLeg(Seek(target, location, clock), facing, _settings.TransitSpeed);
        }

        _vantage = null;
        Double3 goal = StandOff(target, _bearing);
        double distance = (goal - location).Length();
        switch (_dashing)
        {
            case false when distance > _settings.DashDistance:
                _dashing = true;
                _dashSpeed = _settings.MinDashSpeed + (_random.NextDouble() * (_settings.MaxDashSpeed - _settings.MinDashSpeed));
                break;
            case true when distance < _settings.DashDistance * DashEndShare:
                _dashing = false;
                break;
        }

        double cap = _dashing ? Math.Max(_dashSpeed, _settings.RepositionSpeed) : _settings.RepositionSpeed;
        return new ArcEngagedLeg(Leash(goal), facing, distance > _settings.TransitDistance ? Math.Max(cap, _settings.TransitSpeed) : cap);
    }

    // Keeps to the side of its target it is on, and finds a stand-off point there with a line of sight: its own, else the
    // first probed bearing that has one; with none it is blind (and seeks a vantage point). Its slack leaves it the way to
    // the bearing it flies to after a shot.
    private void Position(Double3 target, Double3 location)
    {
        double side = Bearing(target, location);
        if (Math.Abs(Math.IEEERemainder(side - _bearing, 2 * Math.PI)) > (BearingSlack + _settings.ShotMoveAngle) * ToRadians)
        {
            _bearing = side;
        }

        _blind = false;
        if (Usable(StandOff(target, _bearing), target))
        {
            return;
        }

        foreach (double angle in _settings.ProbeAngles)
        {
            double bearing = side + (angle * ToRadians);
            if (!Usable(StandOff(target, bearing), target))
            {
                continue;
            }

            _bearing = bearing;
            return;
        }

        _blind = true;
    }

    // The vantage point that sees a spot (its search starting over when the spot moved), or, with none, a point close
    // around the spot to search from, or with none of those within its leash the point above the spot drawn back to its
    // leash; while it searches, the point it was flying to.
    private Double3? Seek(Double3 spot, Double3 location, double clock)
    {
        if (_vantages.Focus is not { } focus || (focus - spot).Length() > NewSpotDistance)
        {
            _vantages.Begin(spot, location);
            _vantage = null;
        }

        if ((Vantage(location, clock) ?? _vantages.Fallback) is { } point)
        {
            return point;
        }

        // Nothing around the spot within its leash: as near it as its leash allows; while it searches, where it was going.
        return _vantages.Searching ? _goal : Leash(spot + new Double3(0, 0, _height));
    }

    // The vantage point it flies to: its finder's best, the next best when that one is out of reach or not reached in time;
    // null while its finder searches or when it found none.
    private Double3? Vantage(Double3 location, double clock)
    {
        if (_vantage is { } point)
        {
            // The next point has its own time to be reached.
            bool unreachable = _pathing?.Failed(point) == true;
            if (_stuck.Update(clock, location, !unreachable && !At(point, location)) || unreachable)
            {
                _vantages.Reject(point);
                _vantage = null;
            }
        }

        if (_vantage is null && _vantages.Best is { } best)
        {
            _vantage = best;
        }

        return _vantage;
    }

    // Returning: back to its home at its idle cruise speed; there it is returned, or where it is when there is no way home.
    private ArcEngagedLeg Returning(Double3 location)
    {
        Returned |= (_home - location).Length() <= _settings.ReturnDistance || _pathing?.Failed(_home) == true;
        return new ArcEngagedLeg(_home, null, _profile.CruiseSpeed);
    }

    // Whether it is at a point, or beside another ARC that holds it.
    private bool At(Double3 point, Double3 location) => (point - location).Length() <= HoldDistance + (Avoidance?.Held(point) ?? 0);

    // The heading toward what it attends to: its target while sensed, else what it heard, else where it last knew its target.
    private double? FacingFocus(Double3 location)
    {
        ArcPerception perception = _perception;
        return (perception.TargetLocation ?? perception.Stimulus ?? perception.LastKnownLocation) is { } focus ? Yaw(Double3.From(focus) - location) : null;
    }

    // The heading of its planned travel, or null (keep its heading) while it barely moves.
    private double? Travel()
    {
        Double3 planned = _pilot.Planned;
        return Math.Sqrt((planned.X * planned.X) + (planned.Y * planned.Y)) > FacingSpeed ? Yaw(planned) : null;
    }

    // A heading swept either way around a heading: one sweep there and back each look-around time.
    private double LookAround(double yaw, double since, double clock) =>
        yaw + (_settings.LookAroundAngle * Math.Sin(2 * Math.PI * (clock - since) / _settings.LookAroundSeconds));

    // The stand-off point at a bearing around its target.
    private Double3 StandOff(Double3 target, double bearing) => target + (Direction(bearing) * _range) + new Double3(0, 0, _height);

    // Whether a point is one to fly to and look from: a spot its body fits with its clearance, seeing a standing player's
    // height at a spot clearly enough.
    private bool Usable(Double3 point, Double3 spot) =>
        _safety?.IsSpot(point) != false && _sight.Clearness(point, spot, _sight.TargetHeight) >= _settings.SightClearness;

    // Whether a point lies horizontally within its leash of its home.
    private bool InLeash(Double3 point) => ((point - _home) with { Z = 0 }).Length() <= _settings.LeashDistance;

    // A point drawn back horizontally within its leash of its home.
    private Double3 Leash(Double3 point)
    {
        Double3 away = (point - _home) with { Z = 0 };
        double length = away.Length();
        double leash = _settings.LeashDistance;
        return length <= leash ? point : _home + (away * (leash / length)) + new Double3(0, 0, point.Z - _home.Z);
    }

    private static double Bearing(Double3 from, Double3 to) => Math.Atan2(to.Y - from.Y, to.X - from.X);

    private static Double3 Direction(double bearing) => new(Math.Cos(bearing), Math.Sin(bearing), 0);

    private static double Yaw(Double3 way) => Math.Atan2(way.Y, way.X) * ToDegrees;
}
