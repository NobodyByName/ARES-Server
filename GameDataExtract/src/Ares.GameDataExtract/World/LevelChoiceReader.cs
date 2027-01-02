using System.Collections.Immutable;
using Ares.GameDataExtract.Components;
using Ares.GameDataExtract.Packages;
using Ares.GameDataExtract.Properties;
using Ares.GameDataExtract.Scripts;
using Ares.Structs.Core.Assets;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.World;
using M = Ares.Structs.Game.World.LevelInstanceSpawnerMembers;

namespace Ares.GameDataExtract.World;

/// <summary>
/// Reads the choices between levels in a map's activity trees (<see cref="LevelChoice"/>): the containers that list level
/// spawners, below the nodes <see cref="LevelChoiceNodes"/> names, each spawner with the world it loads and its own place.
/// </summary>
internal sealed class LevelChoiceReader
{
    private const string LevelPrefix = ExportChains.PersistentLevel + ".";

    private static readonly PackageObjectIndex s_container = PackageObjectIndex.FromScriptPath("/Script/Angelscript." + M.ContainerClass[1..]);

    private readonly MapRuleSources _sources;
    private readonly SceneResolver _scenes;
    private readonly string _mapPackage;
    private readonly ActivityTreeReader _trees;
    private readonly StructSchema _container;

    /// <summary>A reader for the levels of map package <paramref name="mapPackage"/>.</summary>
    /// <exception cref="InvalidDataException">A class or struct the reader needs changed.</exception>
    public LevelChoiceReader(MapRuleSources sources, ScriptLayouts layouts, string mapPackage)
    {
        _sources = sources;
        _scenes = new ComponentReader(sources.Packages).Scenes;
        _mapPackage = mapPackage;
        _trees = new ActivityTreeReader(layouts, mapPackage);
        ScriptMemberChain.ExpectReflected(layouts, M.ContainerClass, M.SpawnersMin, M.SpawnersMax, M.SpawnerConfigs);
        ScriptMemberChain.ExpectReflected(layouts, M.ConfigStruct, M.Spawner);
        ScriptMemberChain.ExpectReflected(layouts, M.ActorClass, M.Root, M.LevelInstance);
        _container = layouts.Schemas().Of(M.ContainerClass);
    }

    /// <summary>The choices in <paramref name="levels"/>, level by level, in export order.</summary>
    /// <param name="levels">The map package and its generated cells.</param>
    /// <exception cref="InvalidDataException">A choice does not decode, or a raid could not make it.</exception>
    public ImmutableArray<LevelChoice> Read(IEnumerable<CookedPackage> levels)
    {
        ImmutableArray<LevelChoice> choices =
        [
            .. levels.SelectMany(_trees.Activities)
                .Where(activity => activity.Container.Class == s_container && activity.Titles.Any(LevelChoiceNodes.Titles.Contains))
                .Select(Choice),
        ];

        // The tables name a level by its package, which would then be in two places.
        return choices.SelectMany(choice => choice.Levels).Distinct().GroupBy(level => level.Package, StringComparer.Ordinal).FirstOrDefault(same => same.Skip(1).Any()) is { } twice
            ? throw new InvalidDataException($"{_mapPackage} can load {twice.Key} in several places")
            : choices;
    }

    private LevelChoice Choice(Activity activity)
    {
        if (activity.Path.Any(entry => entry.Node.ActivationEvent is not null))
        {
            throw new InvalidDataException($"{activity.Id}: a node on its path waits for a session event, which the choice of a level cannot");
        }

        PropertyBag container = ActivityNodeReader.Properties(activity.Level, activity.Container, _container);
        ImmutableArray<ChosenLevel> levels =
        [
            .. container.Get<object[]>(M.SpawnerConfigs, []).Cast<PropertyBag>()
                .Select(config => Level(activity, config.Get(M.Spawner, SoftObjectPath.Null))),
        ];
        (int min, int max) = (container.Get(M.SpawnersMin, 0), container.Get(M.SpawnersMax, 0));
        return min >= 0 && min <= max && max <= levels.Length
            ? new LevelChoice(activity.Id, activity.Titles, activity.Rounds(), min, max, levels, activity.Selections())
            : throw new InvalidDataException($"{activity.Id}: container range {min}-{max} of {levels.Length}");
    }

    private ChosenLevel Level(Activity activity, SoftObjectPath path)
    {
        if (path.IsNull || !MapCells.IsLevel(path.PackageName, _mapPackage) || !path.SubPath.StartsWith(LevelPrefix, StringComparison.Ordinal))
        {
            throw new InvalidDataException($"{activity.Id}: {path.Path} is not an actor of the map");
        }

        CookedPackage package = _sources.Load(path.PackageName);
        string name = path.SubPath[LevelPrefix.Length..];
        ZenExport actor = PlacedActors.Actors(package).SingleOrDefault(candidate => candidate.Name == name)
            ?? throw new InvalidDataException($"{path.Path} is not in its level");
        SoftObjectPath world = _sources.Members(new ExportRef(package, actor), M.LevelInstance).Get(M.LevelInstance, SoftObjectPath.Null);
        ZenExport root = package.Child(actor.Index, M.Root) ?? throw new InvalidDataException($"{path.Path} has no root component");

        // The script hands on the actor's place and rotation, not its scale.
        (Vector3D location, Rotator rotation) = PlacedRoot.Composed(_scenes.WorldTransform(package, root));
        return world.IsNull
            ? throw new InvalidDataException($"{path.Path} names no world")
            : new ChosenLevel(world.PackageName, world.AssetName, location, rotation);
    }
}
