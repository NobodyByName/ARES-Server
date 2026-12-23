using Ares.Structs.Core.Geometry;

namespace Ares.Structs.Game.World;

/// <summary>A container class a dynamic loot spawner can place and the weight its draw has.</summary>
/// <param name="Class">Blueprint class path of the container.</param>
/// <param name="Weight">Relative chance of the class among the spawner's classes.</param>
public sealed record DynamicLootClass(string Class, double Weight);

/// <summary>A place where a dynamic loot spawner can put a container.</summary>
/// <param name="Location">World location.</param>
/// <param name="Rotation">World rotation in degrees (used unless the spawner randomises it).</param>
/// <param name="Weight">Relative chance of the point among the spawner's points.</param>
public sealed record DynamicLootPoint(Vector3D Location, Rotator Rotation, double Weight);

/// <summary>The classes and count a dynamic loot spawner uses in some rounds instead of its own.</summary>
/// <param name="Rounds">Round configurations the option is for.</param>
/// <param name="Classes">Container classes the spawner then draws from.</param>
/// <param name="Count">Containers one run then places; null when the option does not set it.</param>
public sealed record DynamicLootRoundOption(IReadOnlyList<string> Rounds, IReadOnlyList<DynamicLootClass> Classes, int? Count);

/// <summary>The outline of a volume a dynamic loot spawner places containers in (<c>EActorSpawnerVolumeType</c>).</summary>
public enum DynamicLootVolumeShape
{
    /// <summary>An upright cylinder; its radius is the larger of the two horizontal half sizes.</summary>
    Cylinder,

    /// <summary>A box turned around its vertical axis.</summary>
    Box,
}

/// <summary>A volume a dynamic loot spawner places containers in.</summary>
/// <param name="Shape">Its outline.</param>
/// <param name="Location">World location of its centre.</param>
/// <param name="Yaw">Rotation of a box around the vertical axis, in degrees.</param>
/// <param name="HalfSize">Half its size along each axis.</param>
public sealed record DynamicLootVolume(DynamicLootVolumeShape Shape, Vector3D Location, double Yaw, Vector3D HalfSize);

/// <summary>
/// How a dynamic loot spawner finds a place in its volumes: a volume drawn by its floor area, a random point of it, then
/// the ground below that point. A try without ground, on ground too steep or in a taken place is made again.
/// </summary>
/// <param name="Volumes">The volumes; never empty.</param>
/// <param name="OnNavigationMesh">True when the point is a random one of the navigation mesh inside a cylinder instead of any point of the volume.</param>
/// <param name="MaxTilt">Steepest ground that takes a container, in degrees from level.</param>
/// <param name="Attempts">Most tries per container; without a place after them it is not spawned.</param>
/// <param name="AvoidOverlap">True when a place where the container would touch something solid is taken.</param>
/// <param name="AlignToGround">True when the container stands along the ground's normal instead of using the spawner's rotation method.</param>
public sealed record DynamicLootVolumePlacement(
    IReadOnlyList<DynamicLootVolume> Volumes,
    bool OnNavigationMesh,
    double MaxTilt,
    int Attempts,
    bool AvoidOverlap,
    bool AlignToGround);

/// <summary>
/// A spawner the map places for free-standing loot containers. When it runs it places <see cref="Count"/> containers:
/// each draws a class by weight and a point by weight, and a point already used by this run is not drawn again. It runs
/// when a group picks it (<see cref="DynamicLootGroup"/>), or in every raid (<see cref="RunsAtStart"/>).
/// </summary>
/// <param name="Cell">
/// Generated World Partition cell that places the spawner (the last segment of its package name), or empty for the
/// map's persistent level.
/// </param>
/// <param name="Actor">The spawner actor.</param>
/// <param name="DataLayer">Data layer that streams the spawner, or null when it is always present.</param>
/// <param name="Classes">Container classes the spawner draws from.</param>
/// <param name="Points">
/// Candidate points: the spawner's own place, or the points of its point list. Empty exactly when it places in
/// <paramref name="VolumePlacement"/>.
/// </param>
/// <param name="Count">Containers one run places, never more than the number of points; null when the spawner does not set it.</param>
/// <param name="RandomRotation">
/// The spawner's rotation method: true when a container at the spawner's own place or in a volume gets a random yaw (0 to
/// 360 degrees). A container at one of several points has the point's rotation either way.
/// </param>
/// <param name="RunsAtStart">True when the spawner runs at the start of every raid, whether a group picks it or not.</param>
/// <param name="RoundOptions">Classes and counts that replace the spawner's own in the rounds they are for; null for none.</param>
/// <param name="VolumePlacement">How the spawner finds places in volumes; null when it uses its points.</param>
public sealed record DynamicLootSpawner(
    string Cell,
    string Actor,
    string? DataLayer,
    IReadOnlyList<DynamicLootClass> Classes,
    IReadOnlyList<DynamicLootPoint> Points,
    int? Count,
    bool RandomRotation,
    bool RunsAtStart = false,
    IReadOnlyList<DynamicLootRoundOption>? RoundOptions = null,
    DynamicLootVolumePlacement? VolumePlacement = null);

/// <summary>A group of the activity tree: what decides whether a raid activates it, and how many of its members it then picks.</summary>
public interface IDynamicLootActivity
{
    /// <summary>Titles of the activity nodes from the root down to the group's node.</summary>
    IReadOnlyList<string> Path { get; }

    /// <summary>Round configurations in which the group is active.</summary>
    IReadOnlyList<string> Rounds { get; }

    /// <summary>Fewest members picked.</summary>
    int Min { get; }

    /// <summary>Most members picked.</summary>
    int Max { get; }

    /// <summary>Partial choices of subnodes above the group that decide whether it is active at all.</summary>
    IReadOnlyList<DynamicLootSelection> ParentSelections { get; }
}

/// <summary>A partial choice of subnodes on the path to a group: fewer of its children are active than it has.</summary>
/// <param name="Node">The activity node.</param>
/// <param name="Min">Fewest children chosen.</param>
/// <param name="Max">Most children chosen.</param>
/// <param name="Of">Children the node has.</param>
/// <param name="Weighted">True when the choice favours children by weight.</param>
public sealed record DynamicLootSelection(string Node, int Min, int Max, int Of, bool Weighted);

/// <summary>
/// A set of dynamic loot spawners of which a run activates a random number: between <see cref="Min"/> and
/// <see cref="Max"/> of <see cref="Spawners"/>, chosen at random without repeats.
/// </summary>
/// <param name="Id">Activity node and position of the group within it.</param>
/// <param name="Path">Titles of the activity nodes from the root down to the group's node.</param>
/// <param name="Rounds">
/// Round configurations in which the group is active (every node on the path applies to them); a group runs only when
/// the round's configuration is listed.
/// </param>
/// <param name="Min">Fewest spawners activated.</param>
/// <param name="Max">Most spawners activated.</param>
/// <param name="Spawners">The group's spawners (a spawner can belong to several groups).</param>
/// <param name="ParentSelections">Partial choices of subnodes above the group that decide whether it is active at all.</param>
public sealed record DynamicLootGroup(
    string Id,
    IReadOnlyList<string> Path,
    IReadOnlyList<string> Rounds,
    int Min,
    int Max,
    IReadOnlyList<DynamicLootSpawner> Spawners,
    IReadOnlyList<DynamicLootSelection> ParentSelections) : IDynamicLootActivity;

/// <summary>
/// A <see cref="DynamicLootGroup"/> as a table row stores it: its spawners by index into the map's spawner table
/// (the dynamic loot spawners of the map's game data), so that a spawner several groups share stays one object.
/// </summary>
/// <param name="Id">Activity node and position of the group within it.</param>
/// <param name="Path">Titles of the activity nodes from the root down to the group's node.</param>
/// <param name="Rounds">Round configurations in which the group is active.</param>
/// <param name="Min">Fewest spawners activated.</param>
/// <param name="Max">Most spawners activated.</param>
/// <param name="Spawners">Indices of the group's spawners in the spawner table, ascending.</param>
/// <param name="ParentSelections">Partial choices of subnodes above the group that decide whether it is active at all.</param>
public sealed record DynamicLootGroupEntry(
    string Id,
    IReadOnlyList<string> Path,
    IReadOnlyList<string> Rounds,
    int Min,
    int Max,
    IReadOnlyList<int> Spawners,
    IReadOnlyList<DynamicLootSelection> ParentSelections)
{
    /// <summary>The group with its spawners taken from <paramref name="spawners"/>, the table <see cref="Spawners"/> indexes.</summary>
    /// <exception cref="ArgumentOutOfRangeException">An index is outside <paramref name="spawners"/>.</exception>
    public DynamicLootGroup Resolve(IReadOnlyList<DynamicLootSpawner> spawners)
    {
        ArgumentNullException.ThrowIfNull(spawners);
        return new DynamicLootGroup(Id, Path, Rounds, Min, Max, [.. Spawners.Select(index => spawners[index])], ParentSelections);
    }
}
