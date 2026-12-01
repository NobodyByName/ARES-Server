using Ares.Common.Game.Enemies;
using Ares.Common.Maps;
using Ares.Raid.World.Collision;
using Ares.Raid.World.Sight;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Collision;

namespace Ares.Raid.World.Navigation;

/// <summary>
/// A map's air navigation: its octrees (<see cref="MapAirNavigation"/>) ready for queries and path searches. Built once
/// from the game data and shared by every raid on the map; read-only.
/// </summary>
public sealed class AirNavigation
{
    private readonly AirOctree[] _octrees;

    /// <summary>Wraps a map's octrees.</summary>
    /// <param name="navigation">The map's octrees.</param>
    public AirNavigation(MapAirNavigation navigation)
    {
        ArgumentNullException.ThrowIfNull(navigation);
        _octrees = [.. navigation.Octrees.Select(octree => new AirOctree(octree))];
    }

    /// <summary>The octrees, ordered by voxel size.</summary>
    public IReadOnlyList<AirOctree> Octrees => _octrees;

    /// <summary>
    /// The octree for agents of a radius: the one with the smallest voxel size at least the radius, else the one with the
    /// largest voxel size; null without octrees.
    /// </summary>
    /// <param name="agentRadius">The agent's radius, in centimetres.</param>
    public AirOctree? For(double agentRadius) =>
        _octrees.FirstOrDefault(octree => octree.VoxelSize >= agentRadius) ?? (_octrees.Length == 0 ? null : _octrees[^1]);
}

/// <summary>
/// Finds smooth paths through free air for one kind of flying ARC: the API movers call for "a path from A to B for this
/// ARC". A search runs a budget of work at a time (<see cref="AirPathSearch.Continue"/>), or all at once with
/// <see cref="Find"/>. Given the map's collision, its paths also keep the ARC's body clear of it (sphere sweeps on the
/// <see cref="GameCollisionChannels.Minion"/> channel) and, with <see cref="ArcPathingProfile.AvoidBlockers"/>, of its
/// bushes and tree canopies (<see cref="CollisionWorld.Blockers"/>) where they can.
/// </summary>
public sealed class AirPathfinder
{
    // Radius of the thin line a path between the points its search went through must keep clear of the collision.
    private const double ThinRadius = 10;

    private readonly Func<Double3, Double3, bool, bool, bool>? _bodyClear;
    private readonly VisibilityBlockerIndex? _blockers;
    private readonly double _blockerMargin;

    /// <summary>A pathfinder over an octree with an ARC's pathing settings.</summary>
    /// <param name="octree">The octree for the ARC's size (<see cref="AirNavigation.For"/>).</param>
    /// <param name="settings">The ARC's pathing settings.</param>
    /// <param name="collision">The map's collision, which the ARC's body keeps clear of, with its bushes and tree canopies, or null to trust the octree alone.</param>
    /// <param name="bodyRadius">The radius of the ARC's body, in centimetres; its paths keep <see cref="ArcPathingProfile.Clearance"/> more where they can.</param>
    public AirPathfinder(AirOctree octree, ArcPathingProfile settings, CollisionWorld? collision = null, double bodyRadius = 0)
    {
        Octree = octree ?? throw new ArgumentNullException(nameof(octree));
        Settings = settings ?? throw new ArgumentNullException(nameof(settings));
        _bodyClear = collision is null ? null
            : (from, to, setOff, withBody) => BodyClear(collision, withBody ? bodyRadius + settings.Clearance : ThinRadius, from, to, setOff);
        _blockers = settings.AvoidBlockers ? collision?.Blockers : null;
        _blockerMargin = bodyRadius + settings.BlockerMargin;
    }

    /// <summary>The octree it searches.</summary>
    public AirOctree Octree { get; }

    /// <summary>The pathing settings.</summary>
    public ArcPathingProfile Settings { get; }

    /// <summary>Starts a search; run it with <see cref="AirPathSearch.Continue"/>.</summary>
    /// <param name="from">Where the path starts, in world centimetres.</param>
    /// <param name="to">Where it should end, in world centimetres.</param>
    /// <param name="speed">The speed the ARC flies the path at, in centimetres per second, which sizes the arcs of its corners.</param>
    public AirPathSearch Begin(Vector3D from, Vector3D to, double speed) => Begin(Double3.From(from), Double3.From(to), speed);

    /// <summary>Finds a path at once, expanding at most <see cref="ArcPathingProfile.MaxExpansions"/> cells.</summary>
    /// <param name="from">Where the path starts, in world centimetres.</param>
    /// <param name="to">Where it should end, in world centimetres.</param>
    /// <param name="speed">The speed the ARC flies the path at, in centimetres per second.</param>
    /// <returns>The path, or null when there is none.</returns>
    public AirPath? Find(Vector3D from, Vector3D to, double speed)
    {
        AirPathSearch search = Begin(from, to, speed);
        while (search.Continue(Settings.MaxExpansions) == AirPathStatus.Searching)
        {
        }

        return search.Path;
    }

    internal AirPathSearch Begin(Double3 from, Double3 to, double speed) => new(Octree, Settings, _bodyClear, _blockers, _blockerMargin, from, to, speed);

    // Whether a sphere flies straight from one point to another without touching anything (or, setting off, without running
    // into anything beyond what it already touches).
    private static bool BodyClear(CollisionWorld collision, double radius, Double3 from, Double3 to, bool setOff) =>
        collision.SweepSphere(from.ToVector3D(), (from == to ? to + new Double3(0, 0, 1) : to).ToVector3D(), radius, GameCollisionChannels.Minion, CollisionComplexity.Simple)
            is not { } hit || (setOff && hit.StartPenetrating);
}
