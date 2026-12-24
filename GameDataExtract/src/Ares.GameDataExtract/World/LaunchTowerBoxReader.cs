using Ares.Common.Maps;
using Ares.GameDataExtract.Components;
using Ares.GameDataExtract.Packages;
using Ares.GameDataExtract.Properties;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.World;

namespace Ares.GameDataExtract.World;

/// <summary>
/// Reads the boxes on a map's launch towers (<see cref="LaunchTowerBoxes"/>), which spawners place. Read the persistent level and
/// every cell with <see cref="ReadLevel"/>, then <see cref="Build"/>.
/// </summary>
/// <param name="sources">The packages and script layouts.</param>
/// <param name="scenes">Resolves the spawners' world transforms and the places in the box.</param>
internal sealed class LaunchTowerBoxReader(MapRuleSources sources, SceneResolver scenes)
{
    private const int Digits = 4;

    private static readonly PackageObjectIndex s_spawner = PackageObjectIndex.FromScriptPath(LaunchTowerBoxClasses.SpawnerClass);

    private readonly List<LaunchTowerBoxSpot> _spots = [];

    /// <summary>Reads the spawners of boxes placed in <paramref name="package"/>, the level of <paramref name="cell"/>.</summary>
    /// <exception cref="InvalidDataException">A spawner does not decode as expected, or may place the box elsewhere or something else.</exception>
    public void ReadLevel(MapCell cell, CookedPackage package)
    {
        foreach (ZenExport actor in PlacedActors.Actors(package).Where(actor => actor.Class == s_spawner))
        {
            ExportRef placed = new(package, actor);
            PropertyBag bag = sources.Own(placed, [LaunchTowerBoxClasses.SpawnerRotation, HiddenBunkerClasses.SpawnedTypes]);
            bool[] boxes =
            [
                .. bag.Get<object[]>(HiddenBunkerClasses.SpawnedTypes, []).Cast<PropertyBag>()
                    .Select(type => sources.Packages.Reference(package, type.Get(HiddenBunkerClasses.SpawnedType, default(ObjectReference)).Value)?.Path == LaunchTowerBoxClasses.Box.Class),
            ];
            if (!boxes.Contains(true))
            {
                continue;
            }

            if (boxes.Length != 1 || bag.Get(LaunchTowerBoxClasses.SpawnerRotation, (byte)0) != 0)
            {
                throw new InvalidDataException($"{placed.Path} does not always place the box of a launch tower, turned like itself");
            }

            ExportRef root = PoweredActors.Component(package, actor, HiddenBunkerClasses.SpawnerRoot);
            (Vector3D location, Rotator rotation) = PlacedRoot.Read(scenes, root, tilted: true);
            _spots.Add(new LaunchTowerBoxSpot(cell.PackageName, actor.Name, location, rotation));
        }
    }

    /// <summary>The boxes read so far; null on a map without any.</summary>
    /// <exception cref="InvalidDataException">The box's Blueprint does not decode as expected.</exception>
    public LaunchTowerBoxes? Build()
    {
        if (_spots.Count == 0)
        {
            return null;
        }

        CookedPackage blueprint = sources.Load(LaunchTowerBoxClasses.Package);
        ExportRef unlock = Component(LaunchTowerBoxClasses.UnlockInteraction);
        ExportRef state = Component(LaunchTowerBoxClasses.LootState);
        PropertyBag opening = sources.Members(state, LaunchTowerBoxClasses.Waits, LaunchTowerBoxClasses.WaitSeconds);
        if (!opening.Get(LaunchTowerBoxClasses.Waits, false) || !opening.Contains(LaunchTowerBoxClasses.WaitSeconds))
        {
            throw new InvalidDataException($"{state.Path} does not wait before the box opens");
        }

        BeaconContainer container = new BeaconContainerReader(sources, scenes).Read(blueprint, LaunchTowerBoxClasses.Quests, LaunchTowerBoxClasses.SearchInteraction);
        return container.LootType != LaunchTowerBoxClasses.LootType
            ? throw new InvalidDataException($"{blueprint.Name} holds {container.LootType}")
            : new LaunchTowerBoxes(
                BunkerInteractionReader.Read(sources, unlock),
                Place(unlock),
                opening.Get<double>(LaunchTowerBoxClasses.WaitSeconds),
                Waves(Component(LaunchTowerBoxClasses.WaveComponent), Place(Component(LaunchTowerBoxClasses.WaveLocation))),
                container,
                [.. _spots.OrderBy(spot => spot.Cell, StringComparer.Ordinal).ThenBy(spot => spot.Actor, StringComparer.Ordinal)]);

        ExportRef Component(string name) => BeaconContainerReader.Component(blueprint, name);
    }

    private Vector3D Place(ExportRef component) => DecimalRounding.Round(PlacedRoot.Read(scenes, component, tilted: true).Location, Digits);

    private BunkerWaves Waves(ExportRef component, Vector3D location)
    {
        PropertyBag settings = sources.Members(component, HiddenBunkerClasses.WaveSettings).Get<PropertyBag>(HiddenBunkerClasses.WaveSettings);
        return new BunkerWaves(settings.Get<int>(HiddenBunkerClasses.WaveCount), settings.Get<double>(HiddenBunkerClasses.WaveDelay),
            BunkerEnemyTable.Name(sources, component, HiddenBunkerClasses.WaveSequence), location);
    }
}
