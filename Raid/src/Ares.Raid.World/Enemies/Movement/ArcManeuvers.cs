using Ares.Common.Game.Enemies;
using Ares.Raid.World.Collision;

namespace Ares.Raid.World.Enemies.Movement;

/// <summary>What a walking ARC does next in combat.</summary>
internal enum ArcManeuver
{
    /// <summary>It goes on toward its target, up to its stop distance.</summary>
    Approach,

    /// <summary>It stands and faces its target.</summary>
    Stand,

    /// <summary>It goes to <see cref="ArcManeuvers.Goal"/>.</summary>
    Move,
}

/// <summary>Where a walking ARC is when it chooses what to do in combat.</summary>
/// <param name="Ground">Where it stands on the ground.</param>
/// <param name="Start">Where its ways start.</param>
/// <param name="Heading">Which way it runs, level; zero while it stands.</param>
/// <param name="Eyes">How far above the ground it sees from, in centimetres.</param>
/// <param name="Speed">How fast it runs at most, in centimetres per second.</param>
/// <param name="Stuck">Whether it cannot get any nearer to where it goes.</param>
internal readonly record struct ArcFooted(Double3 Ground, Double3 Start, Double3 Heading, double Eyes, double Speed, bool Stuck);

/// <summary>
/// How a walking ARC moves about near its target in combat (<see cref="ArcManeuverProfile"/>). Near enough, it stands while it sees
/// its target; once it has not for a while, it goes to a place around the target from which it does, and stays there. One that
/// draws back runs away from its target now and then, and comes back. It only chooses the places; its body goes there.
/// </summary>
/// <param name="profile">How it moves about.</param>
/// <param name="stopDistance">How near to its target it stops, in centimetres.</param>
/// <param name="places">Finds the places.</param>
internal sealed class ArcManeuvers(ArcManeuverProfile profile, double stopDistance, ArcStandingPlaces places)
{
    // It is there this near to a place, in centimetres.
    private const double Arrived = 50;

    // It gives up on a place it does not reach within this many times as long as the way takes, and this many seconds more.
    private const double LatestShare = 2;
    private const double LatestSeconds = 5;

    // How long it looks from a new place before it looks for another, and how long it waits where it found none.
    private const double LookSeconds = 1.5;
    private const double RetrySeconds = 3;

    // Its target may get this much farther away before it leaves its place, and go this far from where it was before a place is no longer one, in centimetres.
    private const double Room = 300;
    private const double MovedDistance = 1000;

    // A place this near to where it stands is none, nor is one this near from which it does not see its target either, in centimetres.
    private const double LeastMove = 300;
    private const double LeastSearch = 800;

    // It goes on looking for a target that is not in sight where it takes it to be for this long after it last heard of it, in seconds.
    private const double FreshSeconds = 5;

    // To draw back it takes any of this share of the places farthest from its target.
    private const double RetreatShare = 0.25;

    // Where it last heard its target to be, once it saw that its target is not where it last saw it.
    private Double3? _heard;

    // Where its target was when it chose its place, and when it gives up on that.
    private Double3 _target;
    private double _until;
    private bool _retreats;

    // Whether it stands at a place it went to.
    private bool _placed;

    private double _seekAt;
    private double _retreatAt;
    private double _pauseAt;
    private double _pauseUntil;

    /// <summary>The place it goes to, or null while it goes to none.</summary>
    public Double3? Goal { get; private set; }

    /// <summary>Where it takes its target to be since the latest choice, on the ground.</summary>
    public Double3 Target { get; private set; }

    /// <summary>It no longer goes to a place or stands at one: it does something else, or no longer fights.</summary>
    public void Drop() => (Goal, _heard, _placed, _pauseUntil) = (null, null, false, 0);

    /// <summary>Chooses what it does now.</summary>
    /// <param name="clock">Raid clock, in seconds.</param>
    /// <param name="perception">What it knows of its target.</param>
    /// <param name="known">Where it sees its target, or last knew it to be.</param>
    /// <param name="self">Where it is.</param>
    /// <returns>What it does; <see cref="Goal"/> is set for <see cref="ArcManeuver.Move"/>.</returns>
    public ArcManeuver Next(double clock, ArcPerception perception, Double3 known, ArcFooted self)
    {
        _heard = perception.TargetVisible ? null : _heard;
        Target = _heard ?? known;
        double far = Level(Target - self.Ground);
        if (Goal is { } goal)
        {
            bool goesOn = _retreats ? far <= profile.Retreat!.Within : Level(Target - _target) <= MovedDistance;
            if (goesOn && clock < _until && !self.Stuck && Level(goal - self.Ground) > Arrived)
            {
                return ArcManeuver.Move;
            }

            Arrive(clock);
        }

        if (perception.TargetVisible && Pauses(clock, far))
        {
            return ArcManeuver.Stand;
        }

        if (far > stopDistance && !self.Stuck && !(_placed && far <= profile.MaxDistance + Room))
        {
            _placed = false;
            return ArcManeuver.Approach;
        }

        if (perception.TargetVisible || clock - (perception.LastSeenTime ?? double.NegativeInfinity) < profile.UnseenSeconds)
        {
            return Retreat(clock, far, self) ? ArcManeuver.Move : ArcManeuver.Stand;
        }

        if (clock < _seekAt)
        {
            return ArcManeuver.Stand;
        }

        if (Seek(clock, perception, self) || Retreat(clock, far, self))
        {
            return ArcManeuver.Move;
        }

        _seekAt = clock + RetrySeconds;
        return ArcManeuver.Stand;
    }

    private void Arrive(double clock)
    {
        (Goal, _placed, _seekAt) = (null, !_retreats, clock + LookSeconds);
        if (_retreats)
        {
            _retreatAt = clock + profile.Retreat!.RestSeconds;
        }
    }

    // Whether it stands for a moment.
    private bool Pauses(double clock, double far)
    {
        if (profile.Pause is not { } pause)
        {
            return false;
        }

        if (clock < _pauseAt || far > pause.Within)
        {
            return clock < _pauseUntil;
        }

        _pauseUntil = clock + pause.Seconds;
        _pauseAt = _pauseUntil + pause.RestSeconds;
        return true;
    }

    // Goes to where it sees its target from, or else to the best place there is.
    private bool Seek(double clock, ArcPerception perception, ArcFooted self)
    {
        if (InSight(self.Ground, self, Target) >= 1)
        {
            // Its target is not where it takes it to be. The latest noise or hit may tell where it is; without a new one it waits.
            if (perception.Stimulus is { } heard && Level(Double3.From(heard) - Target) > LeastMove)
            {
                _heard = Double3.From(heard);
                Target = _heard.Value;
            }
            else if (clock - perception.LastStimulusTime > FreshSeconds)
            {
                return false;
            }
        }

        Double3 target = Target;
        ArcPlaceWeights weights = profile.Weights;
        Double3 line = ArcHoverMath.SafeNormal((self.Ground - target) with { Z = 0 });
        double most = Level(self.Ground - target) + profile.MaxDistance;
        return Go(clock, false, places.Best(self.Start, target, profile.MinDistance, profile.MaxDistance, Worth), self);

        double Worth(Double3 place)
        {
            double move = Level(place - self.Ground);
            if (move < LeastMove)
            {
                return 0;
            }

            double seen = InSight(place, self, target);
            if (seen <= 0 && move < LeastSearch)
            {
                return 0;
            }

            Double3 way = (place - target) with { Z = 0 };
            return (weights.InSight * seen)
                + (weights.Aside * (1 - Math.Abs(Double3.Dot(line, ArcHoverMath.SafeNormal(way)))))
                + (weights.NearTarget * Math.Max(0, 1 - (way.Length() / profile.MaxDistance)))
                + (weights.NearSelf * Math.Max(0, 1 - (move / most)));
        }
    }

    // Draws back from its target.
    private bool Retreat(double clock, double far, ArcFooted self)
    {
        if (profile.Retreat is not { } retreat || clock < _retreatAt || far > retreat.Within)
        {
            return false;
        }

        _retreatAt = clock + retreat.RestSeconds;
        Double3 target = Target;
        return Go(clock, true,
            places.Best(self.Start, target + (self.Heading * retreat.Ahead), retreat.MinDistance, retreat.MaxDistance, place => Level(place - target), RetreatShare, detours: false), self);
    }

    private bool Go(double clock, bool retreats, (Double3 Place, double Way)? found, ArcFooted self)
    {
        if (found is not { } best)
        {
            return false;
        }

        (Goal, _target, _retreats, _placed, _until) = (best.Place, Target, retreats, false, clock + (LatestShare * best.Way / self.Speed) + LatestSeconds);
        return true;
    }

    // How much of its target it sees from a place, from 0 to 1.
    private double InSight(Double3 place, ArcFooted self, Double3 target)
    {
        int clear = profile.TargetHeights.Count(height => places.Clear(place, self.Eyes, target with { Z = target.Z + height }));
        return (double)clear / profile.TargetHeights.Count;
    }

    private static double Level(Double3 way) => double.Hypot(way.X, way.Y);
}
