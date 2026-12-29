using Ares.Common.Game.Enemies;
using Ares.Raid.World.Collision;

namespace Ares.Raid.World.Enemies.Movement;

/// <summary>
/// Finds a point for an engaged ARC (<see cref="ArcEngagedFlight"/>) to look at a spot from (a vantage point): it tries
/// points in free air around the spot, on rings of <see cref="ArcEngagementProfile.VantageRadii"/> at
/// <see cref="ArcEngagementProfile.VantageHeights"/> above it and <see cref="ArcEngagementProfile.VantageBearings"/> bearings
/// around it (the bearings turned by a random share of their spacing for each search), keeps those it may fly to (a spot of
/// <see cref="ArcFlightSafety.IsSpot"/> within its leash, and not under cover unless the ARC is itself:
/// <see cref="ArcFlightSafety.Covered"/>) that see
/// the spot clearly enough (a sight line to a standing player's height there at least
/// <see cref="ArcEngagementProfile.SightClearness"/> clear, see <see cref="ArcEngagedSight"/>), and scores them: a clear
/// sight is worth 1 (shared between a standing and a crouched player's height), each other spot it also sees adds its share
/// of a further 1, and it loses <see cref="ArcEngagementProfile.VantageTravelWeight"/> per 10 m from the ARC and per 10 m
/// from the spot, <see cref="ArcEngagementProfile.VantageHeightWeight"/> per 10 m above the spot and
/// <see cref="ArcEngagementProfile.VantageTurnWeight"/> for lying on the far side of the spot. So a point low in front of a
/// door or a hole that sees into a building wins over one above its roof, which sees nothing inside. It tries the points
/// in the order of what they lose, so it stops once no point left can beat the best found; it spends
/// <see cref="ArcEngagementProfile.VantageChecksPerStep"/> sight lines and sweeps per step of the ARC's controller, the
/// cheapest checks first. Once done it offers the best, and the next best when the ARC finds one out of reach
/// (<see cref="Reject"/>); with none, a fallback: a spot it may fly to low and close around the spot.
/// </summary>
internal sealed class ArcVantageFinder
{
    // Distances in the score are counted in these units (cm).
    private const double ScoreDistance = 1000;

    // Most other spots, the nearest the spot, it checks each point against.
    private const int MaxAlso = 6;

    private readonly ArcEngagementProfile _settings;
    private readonly ArcEngagedSight _sight;
    private readonly ArcFlightSafety? _safety;
    private readonly Func<Double3, bool> _allowed;
    private readonly Random _random;
    private readonly List<Candidate> _candidates = [];
    private readonly List<(double Score, Double3 Point)> _found = [];
    private readonly List<Double3> _also = [];
    private (double Cost, Double3 Point)? _fallback;
    private Double3 _focus;
    private bool _indoors;
    private int _next;
    private int _carried;
    private bool _stepped;

    // The bearings of its search: their cosine and sine, and how far each lies from the ARC's side (0 to 1).
    private readonly (double Cos, double Sin, double Away)[] _bearings;

    /// <summary>A finder for one ARC.</summary>
    /// <param name="settings">How it moves while engaged.</param>
    /// <param name="sight">How it judges a sight line.</param>
    /// <param name="safety">What keeps it clear of the world, or null to take every point as free.</param>
    /// <param name="allowed">Whether it may fly to a point (its leash).</param>
    /// <param name="seed">Seed of the turn of its bearings.</param>
    public ArcVantageFinder(ArcEngagementProfile settings, ArcEngagedSight sight, ArcFlightSafety? safety, Func<Double3, bool> allowed, int seed)
    {
        _settings = settings;
        _sight = sight;
        _safety = safety;
        _allowed = allowed;
        _random = new Random(seed);
        _bearings = new (double, double, double)[settings.VantageBearings];
    }

    /// <summary>Whether it keeps a fallback (<see cref="Fallback"/>); without, a point that does not see the spot costs it one sight line only.</summary>
    public bool Fallbacks { get; init; } = true;

    /// <summary>The spot it looks for a point to see, or null before its first search.</summary>
    public Double3? Focus { get; private set; }

    /// <summary>
    /// Whether its search is still trying points: some are left, and the best of them could beat the best found. It takes at
    /// least one step, also without any point to try.
    /// </summary>
    public bool Searching => Focus is not null && (!_stepped || PointsLeft);

    private bool PointsLeft => _next < _candidates.Count && (_found.Count == 0 || _found.Max(found => found.Score) < MostSight - _candidates[_next].Loss);

    /// <summary>The best point found that is not rejected, once the search is done; else null.</summary>
    public Double3? Best => Searching || _found.Count == 0 ? null : _found.MaxBy(found => found.Score).Point;

    /// <summary>
    /// Once the search is done, the point to fly to when none sees the spot: a spot it may fly to low and close around the
    /// spot and near the ARC, to search from; null while it searches or when there is none.
    /// </summary>
    public Double3? Fallback => Searching ? null : _fallback?.Point;

    // The most a point's sight can score.
    private double MostSight => _also.Count > 0 ? 2 : 1;

    /// <summary>Starts a search for a point to see a spot from.</summary>
    /// <param name="focus">The spot: a player's feet, a noise, a spot on the ground, in world centimetres.</param>
    /// <param name="from">Where the ARC is.</param>
    /// <param name="also">Other spots worth seeing as well (the six nearest the spot count), or none.</param>
    public void Begin(Double3 focus, Double3 from, IEnumerable<Double3>? also = null)
    {
        (Focus, _focus, _next, _carried, _fallback, _stepped) = (focus, focus, 0, 0, null, false);
        _indoors = _safety?.Covered(from) == true;
        _found.Clear();
        _also.Clear();
        if (also is not null)
        {
            _also.AddRange(also.OrderBy(spot => (spot - focus).Length()).Take(MaxAlso));
        }

        double turn = _random.NextDouble() * 2 * Math.PI / _settings.VantageBearings;
        double side = Math.Atan2(from.Y - focus.Y, from.X - focus.X);
        bool apart = (from - focus).Length() > 1;
        for (int index = 0; index < _bearings.Length; index++)
        {
            double bearing = turn + (index * 2 * Math.PI / _bearings.Length);
            _bearings[index] = (Math.Cos(bearing), Math.Sin(bearing), Math.Abs(Math.IEEERemainder(bearing - side, 2 * Math.PI)) / Math.PI);
        }

        // Only the points it may fly to: around a spot far outside an ARC's leash there are none, and an ARC that searches
        // there takes up spot after spot.
        _candidates.Clear();
        for (int ring = 0; ring < _settings.VantageRadii.Count; ring++)
        {
            double radius = _settings.VantageRadii[ring];
            foreach (double height in _settings.VantageHeights)
            {
                foreach ((double cos, double sin, double away) in _bearings)
                {
                    Double3 point = focus + new Double3(cos * radius, sin * radius, height);
                    if (!_allowed(point))
                    {
                        continue;
                    }

                    double loss = (_settings.VantageTravelWeight * ((point - from).Length() + radius) / ScoreDistance)
                        + (_settings.VantageHeightWeight * Math.Max(0, height) / ScoreDistance) + (apart ? _settings.VantageTurnWeight * away : 0);
                    double fallback = (2 * radius) + height + ((point - from).Length() / 2);
                    _candidates.Add(new Candidate(point, ring, loss, fallback));
                }
            }
        }

        _candidates.Sort((left, right) => left.Loss.CompareTo(right.Loss));
    }

    /// <summary>Forgets its search.</summary>
    public void Clear()
    {
        Focus = null;
        _candidates.Clear();
        _found.Clear();
    }

    /// <summary>Drops a point it offered (out of reach), so that it offers the next best (searching on when one left could be).</summary>
    /// <param name="point">The point.</param>
    public void Reject(Double3 point) => _found.RemoveAll(found => found.Point == point);

    /// <summary>Tries the next points of its search, spending at most its checks per step.</summary>
    public void Step()
    {
        int budget = _settings.VantageChecksPerStep + _carried;
        while (budget > 0 && PointsLeft)
        {
            budget -= Try(_candidates[_next++]);
        }

        _stepped = true;

        // A point that cost more than the step's budget takes it from the next step's.
        _carried = Math.Min(0, budget);
    }

    // Tries one point, cheapest checks first; returns how many sight lines and sweeps it took. A point of the nearest ring
    // may be the fallback even when it does not see the spot.
    private int Try(Candidate candidate)
    {
        Double3 point = candidate.Point;
        if (_safety?.IsOpen(point) == false)
        {
            return 0;
        }

        double standing = _sight.Clearness(point, _focus, _sight.TargetHeight);
        bool sees = standing >= _settings.SightClearness;
        if (!sees && (candidate.Ring > 0 || !Fallbacks))
        {
            return 1;
        }

        if (_safety is not null && (!_safety.IsSpot(point) || (!_indoors && _safety.Covered(point))))
        {
            return 3;
        }

        if (_fallback is not { } fallback || candidate.Fallback < fallback.Cost)
        {
            _fallback = (candidate.Fallback, point);
        }

        if (!sees)
        {
            return 3;
        }

        double crouched = _sight.Clearness(point, _focus, _sight.CrouchedHeight);
        double score = (standing + (crouched >= _settings.SightClearness ? crouched : 0)) / 2;
        if (_also.Count > 0)
        {
            score += AlsoSeen(point) / (double)_also.Count;
        }

        _found.Add((score - candidate.Loss, point));
        return 4 + _also.Count;
    }

    // How many of the other spots a point sees. Apart from Try, where the predicate would allocate for every point.
    private int AlsoSeen(Double3 point) => _also.Count(spot => _sight.Clearness(point, spot, _sight.CrouchedHeight) >= _settings.SightClearness);

    // A point to try: where it is, its ring, the score it loses for where it lies, and its cost as a fallback.
    private readonly record struct Candidate(Double3 Point, int Ring, double Loss, double Fallback);
}
