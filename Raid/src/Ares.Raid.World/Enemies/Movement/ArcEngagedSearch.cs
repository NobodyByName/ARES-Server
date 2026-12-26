using Ares.Common.Game.Enemies;
using Ares.Raid.World.Collision;

namespace Ares.Raid.World.Enemies.Movement;

/// <summary>What an engaged ARC steers for in a step (see <see cref="ArcEngagedFlight"/>).</summary>
/// <param name="Goal">The point it flies to or holds, or null to brake to a stop where it is.</param>
/// <param name="Facing">The heading it turns to, in degrees, or null to face its travel.</param>
/// <param name="Cap">Its top speed, in cm/s.</param>
internal readonly record struct ArcEngagedLeg(Double3? Goal, double? Facing, double Cap);

/// <summary>
/// The search of an engaged ARC that lost its target (<see cref="ArcEngagedMode.Search"/>). It first looks where the
/// latest noise came from: from where it is when it sees that spot, else from a vantage point that sees it
/// (<see cref="ArcVantageFinder"/>), for <see cref="ArcEngagementProfile.StimulusLookSeconds"/>. Then it searches around
/// where its target was headed (<see cref="ArcSearchCoverage"/>): the point <see cref="ArcEngagementProfile.PursuitLeadSeconds"/>
/// of the target's last seen velocity ahead of where it last knew the target to be. It takes the spot it has yet to see
/// nearest that point (counting half its own way to the spot too), flies (at its transit speed, pathed) to the vantage
/// point that sees that spot and as many other unseen spots as it can, facing the spot, and looks for
/// <see cref="ArcEngagementProfile.SearchDwellSeconds"/> once there; every other spot it sees on the way is done. A spot no
/// vantage point sees, or whose point it cannot reach within a while, is given up. Once it has seen every spot it lays them
/// out again and searches on, until its awareness runs out. Pursuing a target it fights but has lost sight of
/// (<see cref="Pursue"/>), it skips the look at the noise and goes straight for the spots.
/// </summary>
internal sealed class ArcEngagedSearch
{
    private const double ToDegrees = 180 / Math.PI;

    /// <summary>How near (cm) to where it was lately, and for how long (seconds), it gets nowhere: it then gives up the point it flies to.</summary>
    public const double NoProgressDistance = 400;

    /// <summary><inheritdoc cref="NoProgressDistance"/></summary>
    public const double NoProgressSeconds = 5;

    // It counts as at a point it comes this close to (cm).
    private const double ArriveDistance = 150;

    // A noise or a last known location this far (cm) from the one before is a new one.
    private const double NewSpotDistance = 300;

    // Share of its own distance to a spot that counts against the spot, next to the spot's distance from where its target
    // was headed.
    private const double TravelShare = 0.5;

    private readonly ArcEngagementProfile _settings;
    private readonly ArcEngagedSight _sight;
    private readonly ArcVantageFinder _finder;
    private readonly ArcSearchCoverage _coverage;
    private readonly Func<Double3, bool> _unreachable;

    // The noise it looks at, when it started looking, and the last noise it looked at.
    private Double3? _noise;
    private double? _lookingSince;
    private Double3? _looked;

    // The spot it seeks, the point it sees it from, whether it gets nowhere on its way there, and the end of its look there.
    private Double3? _spot;
    private Double3? _point;
    private readonly ArcStuck _stuck = new(NoProgressDistance, NoProgressSeconds);
    private double? _dwellUntil;

    // The point it holds while it looks for the next one (the last it flew to), or null to brake where it is.
    private Double3? _held;

    // Where its target was headed: the spots nearest it come first.
    private Double3 _ahead;

    // The spot it seeks a point for while it looks from the one before.
    private Double3? _next;

    /// <summary>The search of one ARC.</summary>
    /// <param name="settings">How it moves while engaged.</param>
    /// <param name="sight">How it judges a sight line.</param>
    /// <param name="safety">What keeps it clear of the world, or null.</param>
    /// <param name="allowed">Whether it may fly to a point (its leash).</param>
    /// <param name="unreachable">Whether its pathing found no way to a point.</param>
    /// <param name="seed">Seed of its choices.</param>
    public ArcEngagedSearch(ArcEngagementProfile settings, ArcEngagedSight sight, ArcFlightSafety? safety, Func<Double3, bool> allowed, Func<Double3, bool> unreachable,
        int seed)
    {
        _settings = settings;
        _sight = sight;
        _finder = new ArcVantageFinder(settings, sight, safety, allowed, seed) { Fallbacks = false };
        _coverage = new ArcSearchCoverage(settings, sight, safety, seed + 1);
        _unreachable = unreachable;
    }

    /// <summary>Starts over: the next step looks at the latest noise again and lays out its spots anew.</summary>
    public void Reset()
    {
        (_noise, _lookingSince, _looked, _spot, _point, _dwellUntil, _held, _next) = (null, null, null, null, null, null, null, null);
        _finder.Clear();
        _coverage.Clear();
    }

    /// <summary>What it steers for this step.</summary>
    /// <param name="location">Where it is, in world centimetres.</param>
    /// <param name="yaw">Its heading, in degrees.</param>
    /// <param name="clock">Raid clock, in seconds.</param>
    /// <param name="perception">What it perceives.</param>
    public ArcEngagedLeg Step(Double3 location, double yaw, double clock, ArcPerception perception)
    {
        Lay(location, yaw, perception);
        Hear(perception, location);
        return _noise is { } source ? LookAt(source, location, clock) : Cover(location, clock);
    }

    /// <summary>
    /// What it steers for this step while it fights a target it has lost sight of: the search without the look at the
    /// latest noise, which counts as looked at, spending twice the checks on its points.
    /// </summary>
    /// <param name="location">Where it is, in world centimetres.</param>
    /// <param name="yaw">Its heading, in degrees.</param>
    /// <param name="clock">Raid clock, in seconds.</param>
    /// <param name="perception">What it perceives.</param>
    public ArcEngagedLeg Pursue(Double3 location, double yaw, double clock, ArcPerception perception)
    {
        Lay(location, yaw, perception);
        _finder.Step();
        if (_noise is not null)
        {
            (_noise, _point) = (null, null);
            _finder.Clear();
        }

        _looked = perception.Stimulus is { } heard ? Double3.From(heard) : _looked;
        return Cover(location, clock);
    }

    // Its spots around where its target was headed (laid anew when that moved), then what it sees of them from here.
    private void Lay(Double3 location, double yaw, ArcPerception perception)
    {
        _finder.Step();
        _ahead = perception.LastKnownLocation is { } known ? Double3.From(known) : perception.Stimulus is { } heard ? Double3.From(heard) : location;
        if (perception.LastSeenVelocity is { } velocity)
        {
            Double3 lead = new Double3(velocity.X, velocity.Y, 0) * _settings.PursuitLeadSeconds;
            double length = lead.Length();
            _ahead += length > _settings.SearchRadius ? lead * (_settings.SearchRadius / length) : lead;
        }

        if (_coverage.Center is not { } laid || (laid - _ahead).Length() > NewSpotDistance)
        {
            _coverage.Begin(_ahead);
            (_spot, _point, _next) = (null, null, null);
        }

        _coverage.Look(location, yaw);
    }

    // Takes up a new noise to look at: one far enough from the last it looked at.
    private void Hear(ArcPerception perception, Double3 location)
    {
        if (perception.Stimulus is not { } heard || _noise is not null)
        {
            return;
        }

        Double3 noise = Double3.From(heard);
        if (_looked is { } done && (done - noise).Length() <= NewSpotDistance)
        {
            return;
        }

        (_noise, _lookingSince, _point, _next) = (noise, null, null, null);
        _finder.Begin(noise, location);
    }

    // Looking at the noise: from where it is when it sees it, else from a vantage point that does; done after its look.
    private ArcEngagedLeg LookAt(Double3 noise, Double3 location, double clock)
    {
        double facing = Yaw(noise - location);
        if (_lookingSince is null)
        {
            Double3? point = Vantage(location, clock);
            if (_sight.Clearness(location, noise, _sight.TargetHeight) >= _settings.SightClearness || (point is { } there && (there - location).Length() <= ArriveDistance)
                || (point is null && !_finder.Searching))
            {
                _lookingSince = clock;
            }
            else
            {
                return new ArcEngagedLeg(point, facing, _settings.TransitSpeed);
            }
        }

        if (clock - _lookingSince < _settings.StimulusLookSeconds)
        {
            return new ArcEngagedLeg(_point, facing, _settings.RepositionSpeed);
        }

        // Looked: on to its search, holding where it is meanwhile.
        (_looked, _noise, _held, _point) = (noise, null, _point, null);
        _finder.Clear();
        return new ArcEngagedLeg(_held, facing, _settings.RepositionSpeed);
    }

    // Covering the spots around where its target was headed, one vantage point at a time; while it looks from one, it seeks
    // the point for the next, and while it still seeks one it holds the point it is at.
    private ArcEngagedLeg Cover(Double3 location, double clock)
    {
        if (_spot is null)
        {
            if (_coverage.Unseen.Count == 0)
            {
                _coverage.Begin(_coverage.Center ?? location);
            }

            Double3 nearest = _next is { } prepared && _coverage.Unseen.Contains(prepared) ? prepared : Seek(location, null);
            _held = _point ?? _held;
            (_spot, _point, _dwellUntil, _next) = (nearest, null, null, null);
        }

        Double3 target = _spot.Value;
        double facing = Yaw(target - location);
        if (_dwellUntil is { } until)
        {
            if (_next is null && _coverage.Unseen.Any(spot => spot != target))
            {
                _next = Seek(location, target);
            }

            if (clock < until)
            {
                return new ArcEngagedLeg(_point, facing, _settings.RepositionSpeed);
            }

            _coverage.Seen(target);
            (_held, _spot, _point, _dwellUntil) = (_point, null, null, null);
            return new ArcEngagedLeg(_held, facing, _settings.RepositionSpeed);
        }

        if (Vantage(location, clock) is not { } point)
        {
            if (_finder.Searching)
            {
                return new ArcEngagedLeg(_held, facing, _settings.RepositionSpeed);
            }

            // No point sees it: given up.
            _coverage.Seen(target);
            _spot = null;
            return new ArcEngagedLeg(_held, facing, _settings.RepositionSpeed);
        }

        if ((point - location).Length() <= ArriveDistance)
        {
            _dwellUntil = clock + _settings.SearchDwellSeconds;
        }

        return new ArcEngagedLeg(point, facing, _settings.TransitSpeed);
    }

    // Starts the search for a point that sees the unseen spot nearest where its target was headed (counting part of the way
    // there from where it is), other than one it is about to see, and as many other unseen spots as it can.
    private Double3 Seek(Double3 location, Double3? seeing)
    {
        Double3 ahead = _ahead;
        Double3 nearest = _coverage.Unseen.Where(spot => spot != seeing).MinBy(spot => (spot - ahead).Length() + (TravelShare * (spot - location).Length()));
        _finder.Begin(nearest, location, _coverage.Unseen.Where(spot => spot != nearest && spot != seeing));
        return nearest;
    }

    // The vantage point it flies to: its finder's best, the next best when that one is out of reach or not reached in
    // time; null while its finder searches or when it found none.
    private Double3? Vantage(Double3 location, double clock)
    {
        if (_point is { } point)
        {
            // The next point has its own time to be reached.
            bool unreachable = _unreachable(point);
            if (_stuck.Update(clock, location, !unreachable && (point - location).Length() > ArriveDistance) || unreachable)
            {
                _finder.Reject(point);
                _point = null;
            }
        }

        if (_point is null && _finder.Best is { } best)
        {
            _point = best;
        }

        return _point;
    }

    private static double Yaw(Double3 way) => Math.Atan2(way.Y, way.X) * ToDegrees;
}
