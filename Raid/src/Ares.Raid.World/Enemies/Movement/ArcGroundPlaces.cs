using Ares.Raid.World.Collision;
using Ares.Raid.World.Navigation;

namespace Ares.Raid.World.Enemies.Movement;

/// <summary>Draws places on the ground an ARC can go to.</summary>
/// <param name="body">Its body, which knows the ground it can walk on.</param>
/// <param name="paths">The map's ground, or null for a map without ways.</param>
/// <param name="random">What it draws with.</param>
internal sealed class ArcGroundPlaces(ArcCrawlerBody body, IGroundPaths? paths, Random random)
{
    // How far from a place it drew the ground may be, in centimetres.
    private const double GroundDistance = 300;

    /// <summary>Draws a place around another.</summary>
    /// <param name="center">The other place.</param>
    /// <param name="least">Nearest to it, in centimetres.</param>
    /// <param name="most">Farthest from it, in centimetres.</param>
    /// <returns>The place on the ground, or null when there is no ground where it drew.</returns>
    public Double3? Draw(Double3 center, double least, double most)
    {
        double angle = 2 * Math.PI * random.NextDouble();
        double distance = Math.Sqrt((least * least) + (((most * most) - (least * least)) * random.NextDouble()));
        Double3 place = center + new Double3(distance * Math.Cos(angle), distance * Math.Sin(angle), 0);
        if (paths is null)
        {
            return Ground(place);
        }

        return paths.Nearest(place.ToVector3D(), GroundDistance) is { } near ? Ground(Double3.From(near)) : null;
    }

    // The ground at a place, or null when there is none near it.
    private Double3? Ground(Double3 place) => body.Floor(place with { Z = place.Z + (GroundDistance / 2) }, GroundDistance, out _);
}
