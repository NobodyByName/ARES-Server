using Ares.Common.Game.Enemies;
using Ares.Raid.World.Collision;

namespace Ares.Raid.World.Enemies.Movement;

/// <summary>
/// The spots a searching ARC (<see cref="ArcEngagedSearch"/>) still has to see around where it last knew its target to
/// be: <see cref="ArcEngagementProfile.SearchProbes"/> spots on the ground (indoors on the floor, not on the roof), the
/// centre first and the rest spread evenly over a disc of <see cref="ArcEngagementProfile.SearchRadius"/> around it (a
/// sunflower spiral turned at random for each search). A spot counts as seen once the ARC, facing within a right angle of it and no farther than
/// <see cref="ArcEngagementProfile.SearchSightRange"/>, has a sight line to a crouched player's height there at least
/// <see cref="ArcEngagementProfile.SightClearness"/> clear; the spots left are those behind walls, rocks, bushes and corners
/// it has yet to look behind. It checks a quarter of <see cref="ArcEngagementProfile.VantageChecksPerStep"/> spots every
/// third step.
/// </summary>
internal sealed class ArcSearchCoverage
{
    private const double ToRadians = Math.PI / 180;

    // Spots are dropped to the ground from this far above the centre, so that indoors they land on the floor under the
    // ceiling; where that starts inside the ground (uphill), from the higher height; at most this far down (cm).
    private const double FloorDropFrom = 150;
    private const double DropFrom = 400;
    private const double MaxDrop = 1200;

    // It checks spots every this many steps.
    private const int LookSteps = 3;

    // It sees spots within this horizontal angle of its heading (degrees).
    private const double ViewHalfAngle = 90;

    // The golden angle: the turn between neighbouring spots of the spiral.
    private static readonly double s_goldenAngle = Math.PI * (3 - Math.Sqrt(5));

    private readonly ArcEngagementProfile _settings;
    private readonly ArcEngagedSight _sight;
    private readonly ArcFlightSafety? _safety;
    private readonly Random _random;
    private readonly List<Double3> _unseen = [];
    private int _next;
    private int _step;

    /// <summary>The coverage of one ARC's searches.</summary>
    /// <param name="settings">How it moves while engaged.</param>
    /// <param name="sight">How it judges a sight line.</param>
    /// <param name="safety">What keeps it clear of the world (and finds the ground), or null to keep spots at the centre's height.</param>
    /// <param name="seed">Seed of the turn of its spirals.</param>
    public ArcSearchCoverage(ArcEngagementProfile settings, ArcEngagedSight sight, ArcFlightSafety? safety, int seed)
    {
        _settings = settings;
        _sight = sight;
        _safety = safety;
        _random = new Random(seed);
    }

    /// <summary>The centre of its search, or null before the first.</summary>
    public Double3? Center { get; private set; }

    /// <summary>The spots it has yet to see.</summary>
    public IReadOnlyList<Double3> Unseen => _unseen;

    /// <summary>Lays out the spots of a search around a centre (again, with a new turn, for the same centre).</summary>
    /// <param name="center">Where it last knew its target to be, in world centimetres.</param>
    public void Begin(Double3 center)
    {
        Center = center;
        _unseen.Clear();
        _next = 0;
        double turn = _random.NextDouble() * 2 * Math.PI;
        int count = _settings.SearchProbes;
        for (int index = 0; index < count; index++)
        {
            double radius = count > 1 ? _settings.SearchRadius * Math.Sqrt(index / (double)(count - 1)) : 0;
            double bearing = turn + (index * s_goldenAngle);
            Double3 above = center + new Double3(Math.Cos(bearing) * radius, Math.Sin(bearing) * radius, FloorDropFrom);
            _unseen.Add(_safety is null ? above with { Z = center.Z } : Floor(_safety, above) ?? _safety.Ground(above with { Z = center.Z + DropFrom }, MaxDrop) ?? above with { Z = center.Z });
        }
    }

    // The floor below a point, unless the point lies inside what it stands on.
    private static Double3? Floor(ArcFlightSafety safety, Double3 above) => safety.Ground(above, MaxDrop) is { } floor && floor.Z < above.Z - 1 ? floor : null;

    /// <summary>Forgets its search.</summary>
    public void Clear()
    {
        Center = null;
        _unseen.Clear();
    }

    /// <summary>Marks a spot seen (or given up on).</summary>
    /// <param name="spot">The spot.</param>
    public void Seen(Double3 spot) => _unseen.Remove(spot);

    /// <summary>Checks the next few spots against what the ARC sees from where it is now.</summary>
    /// <param name="eye">Where it is, in world centimetres.</param>
    /// <param name="yaw">Its heading, in degrees.</param>
    public void Look(Double3 eye, double yaw)
    {
        if (++_step % LookSteps != 0)
        {
            return;
        }

        int checks = Math.Min(_unseen.Count, Math.Max(1, _settings.VantageChecksPerStep / 4));
        for (int check = 0; check < checks && _unseen.Count > 0; check++)
        {
            _next %= _unseen.Count;
            Double3 spot = _unseen[_next];
            Double3 way = spot - eye;
            double off = Math.Abs(Math.IEEERemainder((Math.Atan2(way.Y, way.X) / ToRadians) - yaw, 360));
            if (way.Length() <= _settings.SearchSightRange && off <= ViewHalfAngle
                && _sight.Clearness(eye, spot, _sight.CrouchedHeight) >= _settings.SightClearness)
            {
                _unseen.RemoveAt(_next);
                continue;
            }

            _next++;
        }
    }
}
