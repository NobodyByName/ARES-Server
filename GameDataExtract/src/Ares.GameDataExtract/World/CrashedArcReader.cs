using System.Collections.Immutable;
using Ares.GameDataExtract.Components;
using Ares.GameDataExtract.Packages;
using Ares.Structs.Game.World;

namespace Ares.GameDataExtract.World;

/// <summary>Reads the kinds of ARCs that lie crashed on the maps (<see cref="CrashedArc"/>) from their Blueprints.</summary>
/// <param name="sources">The packages and script layouts.</param>
internal sealed class CrashedArcReader(MapRuleSources sources)
{
    private readonly HuskModelReader _models = new(sources, new ComponentReader(sources.Packages).Scenes);

    /// <summary>The kinds, in the order of <see cref="CrashedArcClasses.Blueprints"/>.</summary>
    /// <exception cref="InvalidDataException">A Blueprint does not decode as expected, or its hatch needs no breach.</exception>
    public ImmutableArray<CrashedArc> Read() => [.. CrashedArcClasses.Blueprints.Select(path => Read(sources.Load(path)))];

    private CrashedArc Read(CookedPackage blueprint)
    {
        HuskModel model = _models.Read(blueprint);
        return model.Breach is null
            ? throw new InvalidDataException($"{blueprint.Name} is searched without a breach")
            : new CrashedArc(model, Place(HuskClasses.BreachInteraction), [.. model.Containers.Select(container => Place(container.Container.Interaction))]);

        HuskPlace Place(string component) => _models.Place(BeaconContainerReader.Component(blueprint, component));
    }
}
