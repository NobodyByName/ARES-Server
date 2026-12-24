using Ares.Common.Maps;
using Ares.GameDataExtract.Components;
using Ares.GameDataExtract.Packages;
using Ares.GameDataExtract.Properties;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Loot;
using Ares.Structs.Game.World;

namespace Ares.GameDataExtract.World;

/// <summary>
/// Reads a map's panels that hold an Emperor Beacon (<see cref="BeaconPanels"/>). Read the persistent level and every cell with
/// <see cref="ReadLevel"/>, then <see cref="Build"/>.
/// </summary>
/// <param name="sources">The packages and script layouts.</param>
/// <param name="components">Resolves the panels' world transforms and boxes.</param>
internal sealed class BeaconPanelReader(MapRuleSources sources, ComponentReader components)
{
    private const int ScaleDigits = 6;

    private readonly List<BeaconPanel> _panels = [];
    private readonly List<(ExportRef Actor, string? DataLayer)> _handlers = [];

    /// <summary>Reads the panels placed in <paramref name="package"/>, the level of <paramref name="cell"/>, and the actor that opens them.</summary>
    /// <exception cref="InvalidDataException">A panel does not decode as expected, or is in a data layer.</exception>
    public void ReadLevel(MapCell cell, CookedPackage package)
    {
        foreach (ZenExport actor in PlacedActors.Actors(package))
        {
            if (PoweredActors.Is(package, actor.Class, BeaconPanelClasses.Handlers))
            {
                _handlers.Add((new ExportRef(package, actor), MapCells.DataLayer(cell)));
            }
            else if (PoweredActors.Is(package, actor.Class, BeaconPanelClasses.Panels))
            {
                _panels.Add(MapCells.DataLayer(cell) is null ? Panel(package, actor) : throw new InvalidDataException($"{package.Name} places panels in a data layer"));
            }
        }
    }

    /// <summary>The panels read so far; null on a map without any.</summary>
    /// <exception cref="InvalidDataException">Not exactly one actor opens them, or their Blueprint does not decode as expected.</exception>
    public BeaconPanels? Build()
    {
        if (_panels.Count == 0)
        {
            return null;
        }

        if (_handlers is not [var (handler, layer)])
        {
            throw new InvalidDataException($"{_handlers.Count} actors open the map's {_panels.Count} panels");
        }

        PropertyBag times = sources.Members(handler, BeaconPanelClasses.ShortestWait, BeaconPanelClasses.LongestWait, BeaconPanelClasses.OpenDuration);
        CookedPackage blueprint = sources.Load(BeaconPanelClasses.Panels[0]);
        return new BeaconPanels(
            layer,
            times.Get(BeaconPanelClasses.ShortestWait, BeaconPanelClasses.DefaultShortestWait),
            times.Get(BeaconPanelClasses.LongestWait, BeaconPanelClasses.DefaultLongestWait),
            times.Get(BeaconPanelClasses.OpenDuration, BeaconPanelClasses.DefaultOpenDuration),
            SequenceLengthReader.Seconds(sources, BeaconContainerReader.Component(blueprint, BeaconPanelClasses.LidAnimation)),
            new BeaconContainerReader(sources, components.Scenes).Read(blueprint, LootContainerBlueprintMembers.QuestComponent),
            [.. _panels.OrderBy(panel => panel.Actor, StringComparer.Ordinal)]);
    }

    private BeaconPanel Panel(CookedPackage package, ZenExport actor)
    {
        ExportRef placed = new(package, actor);
        ExportRef root = PoweredActors.Component(package, actor, LootContainerBlueprintMembers.RootComponent);
        (Vector3D location, Rotator rotation) = PlacedRoot.Read(components.Scenes, root, tilted: true);
        Vector3D scale = DecimalRounding.Round(components.Scenes.WorldTransform(package, root.Export).Scale3D, ScaleDigits);
        return scale.X > 0 && scale == new Vector3D(scale.X, scale.X, scale.X)
            ? new BeaconPanel(actor.Name, MapRuleSources.Tag(sources.Members(placed, BeaconPanelClasses.Group).Get<PropertyBag>(BeaconPanelClasses.Group)), location, rotation, scale.X,
                PlacedRoot.Read(components.Scenes, PoweredActors.Component(package, actor, LootContainerBlueprintMembers.InteractionComponent), tilted: true).Location,
                TriggerBoxReader.Read(components, package, PoweredActors.Component(package, actor, BeaconPanelClasses.LidBox).Export))
            : throw new InvalidDataException($"{placed.Path} has the scale {scale}, not the same along each axis");
    }
}
