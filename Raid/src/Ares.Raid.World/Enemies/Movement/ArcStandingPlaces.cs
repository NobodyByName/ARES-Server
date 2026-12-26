using Ares.Raid.World.Collision;
using Ares.Raid.World.Navigation;
using Ares.Raid.World.Sight;
using Ares.Structs.Core.Geometry;

namespace Ares.Raid.World.Enemies.Movement;

/// <summary>Finds places for a walking ARC to stand: on the ground its size can walk on, connected to where it is, best first.</summary>
/// <param name="sight">Tells what is in sight.</param>
/// <param name="paths">Finds ways over the map's ground for its size, or null where it goes straight.</param>
/// <param name="random">What turns the places it looks at.</param>
internal sealed class ArcStandingPlaces(SightLines sight, IGroundPaths? paths, Random random)
{
    // It looks at this many places on each of this many circles: near enough to each other to find the view through a doorway.
    private const int Circles = 4;
    private const int Turns = 32;

    // How far from a place the ground may be, how far from the ARC its own ground, and how near a place on the ground is on it, in centimetres.
    private const double GroundReach = 500;
    private const double OwnReach = 300;
    private const double OnGround = 20;

    // Of the best places, it takes the first of this many whose way is at most this many times as long as the straight line, and
    // this much longer (centimetres); when none is, the one with the shortest way, unless it is to make no detour.
    private const int Tries = 4;
    private const double MostDetour = 2;
    private const double DetourRoom = 1500;

    private readonly PriorityQueue<Double3, double> _best = new(Circles * Turns);

    /// <summary>Whether a target can be seen from a place.</summary>
    /// <param name="ground">The place on the ground.</param>
    /// <param name="eyes">How far above it the ARC sees from, in centimetres.</param>
    /// <param name="aim">What it is to see.</param>
    /// <returns>Whether nothing solid is in between.</returns>
    public bool Clear(Double3 ground, double eyes, Double3 aim) => sight.Clearness((ground with { Z = ground.Z + eyes }).ToVector3D(), aim.ToVector3D(), 0) > 0;

    /// <summary>Finds the best place around a point.</summary>
    /// <param name="start">Where the ARC starts, on the ground.</param>
    /// <param name="center">The point, on the ground.</param>
    /// <param name="least">Nearest to the point, in centimetres.</param>
    /// <param name="most">Farthest from the point, in centimetres.</param>
    /// <param name="worth">What a place is worth; one worth nothing or less is none.</param>
    /// <param name="skipped">Of the best places, the share that is left out by chance: 0 takes the best, 0.25 any of the best quarter.</param>
    /// <param name="detours">Whether it takes a place it only gets to by a long detour when there is no other.</param>
    /// <returns>The place and how long the way there is, in centimetres; null when there is none it gets to.</returns>
    public (Double3 Place, double Way)? Best(Double3 start, Double3 center, double least, double most, Func<Double3, double> worth, double skipped = 0, bool detours = true)
    {
        int? piece = null;
        if (paths is not null)
        {
            if (paths.Spot(start.ToVector3D(), OwnReach, null) is not { } own)
            {
                return null;
            }

            piece = own.Piece;
        }

        _best.Clear();
        for (int circle = 0; circle < Circles; circle++)
        {
            double first = random.NextDouble();
            double far = least + ((most - least) * circle / (Circles - 1));
            for (int turn = 0; turn < Turns; turn++)
            {
                (double sine, double cosine) = Math.SinCos((turn + first) * 2 * Math.PI / Turns);
                if (OnOwnGround(center + new Double3(cosine * far, sine * far, 0), piece) is { } place && worth(place) is > 0 and var value)
                {
                    _best.Enqueue(place, -value);
                }
            }
        }

        for (int left = random.Next((int)(_best.Count * skipped) + 1); left > 0; left--)
        {
            _ = _best.Dequeue();
        }

        (Double3 Place, double Way)? nearest = null;
        for (int tried = 0; tried < Tries && _best.TryDequeue(out Double3 place, out _); tried++)
        {
            double way = Way(start, place);
            if (way <= (Level(place - start) * MostDetour) + DetourRoom)
            {
                return (place, way);
            }

            if (detours && way < (nearest?.Way ?? double.PositiveInfinity))
            {
                nearest = (place, way);
            }
        }

        return nearest;
    }

    // The ground nearest a point, if the ARC gets there.
    private Double3? OnOwnGround(Double3 point, int? piece) =>
        paths is null ? point
        : paths.Nearest(point.ToVector3D(), GroundReach) is { } near && paths.Spot(near, OnGround, piece) is { } spot ? Double3.From(spot.Place)
        : null;

    // How long the way to a place is; infinite when there is none.
    private double Way(Double3 start, Double3 place)
    {
        if (paths is null)
        {
            return Level(place - start);
        }

        double length = 0;
        Double3 from = start;
        foreach (Vector3D corner in paths.Find(start.ToVector3D(), place.ToVector3D()))
        {
            Double3 to = Double3.From(corner);
            (length, from) = (length + Level(to - from), to);
        }

        return length > 0 ? length : double.PositiveInfinity;
    }

    private static double Level(Double3 way) => double.Hypot(way.X, way.Y);
}
