using Ares.Structs.Core.Geometry;

namespace Ares.Structs.Game.World;

/// <summary>
/// A level only some raids have (<c>ALevelInstanceSpawner</c>): the server loads it when the raid picks it and tells every
/// client to load it too. What the map's tables and its collision hold of it stands where the raid would put it, in a data
/// layer that has the level's package as its name.
/// </summary>
/// <param name="Package">The level's package, by which the tables name the level and its data layer.</param>
/// <param name="WorldName">Name of the world in it, which its persistent level and actors are in.</param>
/// <param name="Location">Where its origin is in the world, in centimetres.</param>
/// <param name="Rotation">How it is turned.</param>
public sealed record ChosenLevel(string Package, string WorldName, Vector3D Location, Rotator Rotation);

/// <summary>
/// A choice between levels in the map's activity tree (<c>ULevelInstanceSpawnerActivityContainer</c>): a raid that activates it
/// loads between <see cref="Min"/> and <see cref="Max"/> of <see cref="Levels"/>, at random.
/// </summary>
/// <param name="Id">Activity node and position of the choice within it.</param>
/// <param name="Path">Titles of the activity nodes from the root down to the choice's node.</param>
/// <param name="Rounds">Round configurations in which the choice is made.</param>
/// <param name="Min">Fewest levels loaded.</param>
/// <param name="Max">Most levels loaded.</param>
/// <param name="Levels">The levels, in the order the map lists them.</param>
/// <param name="ParentSelections">Partial choices of subnodes above it that decide whether it is active at all.</param>
public sealed record LevelChoice(
    string Id,
    IReadOnlyList<string> Path,
    IReadOnlyList<string> Rounds,
    int Min,
    int Max,
    IReadOnlyList<ChosenLevel> Levels,
    IReadOnlyList<DynamicLootSelection> ParentSelections) : IDynamicLootActivity;

/// <summary>The activity nodes whose levels a raid knows what to do with.</summary>
public static class LevelChoiceNodes
{
    /// <summary>
    /// Titles of those nodes; the levels of any node below one count too. The others, such as the layouts of the puzzle in Pendola
    /// Pass's church, would put devices in front of raiders that nothing in the raid answers for.
    /// </summary>
    public static IReadOnlyList<string> Titles { get; } = ["CollectorRoutes", "Collector Blocker"];

    /// <summary>How the server names the levels it loads, by a running number (<c>FPioneerGameModeDynamicLevelInstanceManager</c>).</summary>
    public const string InstancePrefix = "PDI_";
}

/// <summary>Members of the actor that loads a level when a raid picks it, and of the activity container that lists such actors.</summary>
public static class LevelInstanceSpawnerMembers
{
    /// <summary>Script class of the actor.</summary>
    public const string ActorClass = "ALevelInstanceSpawner";

    /// <summary>Script class of the container.</summary>
    public const string ContainerClass = "ULevelInstanceSpawnerActivityContainer";

    /// <summary>Script struct of the container's entries.</summary>
    public const string ConfigStruct = "FLevelInstanceSpawnerContainerConfig";

    /// <summary><c>LevelInstance</c>: the world the actor loads.</summary>
    public const string LevelInstance = "LevelInstance";

    /// <summary><c>Root</c>: the actor's root component, whose place is the level's.</summary>
    public const string Root = "Root";

    /// <summary><c>SpawnersMin</c>: fewest actors a raid uses.</summary>
    public const string SpawnersMin = "SpawnersMin";

    /// <summary><c>SpawnersMax</c>: most actors a raid uses.</summary>
    public const string SpawnersMax = "SpawnersMax";

    /// <summary><c>SpawnerConfigs</c>: the actors, each in an entry of its own.</summary>
    public const string SpawnerConfigs = "SpawnerConfigs";

    /// <summary><c>Spawner</c>: an entry's actor.</summary>
    public const string Spawner = "Spawner";
}
