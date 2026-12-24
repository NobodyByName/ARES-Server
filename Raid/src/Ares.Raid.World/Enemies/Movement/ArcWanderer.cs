using Ares.Common.Game.Enemies;
using Ares.Raid.World.Collision;
using Ares.Raid.World.Navigation;
using Ares.Structs.Core.Geometry;

namespace Ares.Raid.World.Enemies.Movement;

/// <summary>
/// Chooses where a walking ARC without a route wanders to next: some place around where it came to that it can walk to, and
/// that is not near where it is already. It makes the same choices for the same seed.
/// </summary>
internal sealed class ArcWanderer
{
    // How many places it looks at before it gives up for now.
    private const int Tries = 4;

    // How far beside a place its ground may be, in centimetres.
    private const double Beside = 2500;

    // The places around where it came to that tell which ground there it can wander about on: so many, this share of the radius away.
    private const int Around = 12;
    private const double AroundShare = 0.6;

    private readonly ArcWandering _profile;
    private readonly IGroundPaths? _paths;
    private readonly Random _random;

    /// <summary>A wanderer.</summary>
    /// <param name="profile">How it wanders.</param>
    /// <param name="paths">Finds ways over the map's ground for its size, or null to go straight.</param>
    /// <param name="ground">The ground where it came to, in world centimetres.</param>
    /// <param name="seed">Seed of its choices.</param>
    public ArcWanderer(ArcWandering profile, IGroundPaths? paths, Double3 ground, int seed)
    {
        (_profile, _paths, _random) = (profile, paths, new Random(seed));
        Home = HomeOf(profile, paths, ground);
    }

    /// <summary>The middle of where it wanders: the ground where it came to, or ground nearby that most of what is around can be reached from.</summary>
    public Double3 Home { get; }

    /// <summary>Works out <see cref="Home"/>, where the ARC also starts.</summary>
    /// <param name="profile">How it wanders.</param>
    /// <param name="paths">Finds ways over the map's ground for its size, or null to go straight.</param>
    /// <param name="ground">The ground where it is to come to, in world centimetres.</param>
    /// <returns>The place on the ground.</returns>
    public static Double3 HomeOf(ArcWandering profile, IGroundPaths? paths, Double3 ground)
    {
        Vector3D[] around = [.. Enumerable.Range(0, Around).Select(place => Beyond(ground, 2 * Math.PI * place / Around, profile.Radius * AroundShare).ToVector3D())];
        return paths?.Start(ground.ToVector3D(), around, Beside) is { } start ? Double3.From(start) : ground;
    }

    /// <summary>Chooses the next place.</summary>
    /// <param name="from">Where it is.</param>
    /// <returns>The corners of the way there; empty when it found none this time.</returns>
    public IReadOnlyList<Vector3D> Next(Double3 from)
    {
        for (int tried = 0; tried < Tries; tried++)
        {
            // Every piece of the ground around is as likely as any other.
            Double3 place = Beyond(Home, 2 * Math.PI * _random.NextDouble(), _profile.Radius * Math.Sqrt(_random.NextDouble()));
            IReadOnlyList<Vector3D> corners = _paths is null ? [place.ToVector3D()] : _paths.Approach(from.ToVector3D(), place.ToVector3D(), Beside);
            if (corners.Count > 0 && ((Double3.From(corners[^1]) - from) with { Z = 0 }).Length() >= _profile.Least)
            {
                return corners;
            }
        }

        return [];
    }

    private static Double3 Beyond(Double3 place, double angle, double distance) => place + new Double3(Math.Cos(angle) * distance, Math.Sin(angle) * distance, 0);
}
