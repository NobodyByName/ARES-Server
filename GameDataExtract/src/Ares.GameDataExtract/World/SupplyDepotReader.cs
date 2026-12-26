using Ares.Common.Maps;
using Ares.GameDataExtract.Components;
using Ares.GameDataExtract.Packages;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.World;
using C = Ares.Structs.Game.World.SupplyDepotClasses;

namespace Ares.GameDataExtract.World;

/// <summary>
/// Reads the supply depots a map places (<see cref="SupplyDepots"/>): where they are from the levels, how they work from their
/// Blueprint. Read the persistent level and every cell with <see cref="ReadLevel"/>, then <see cref="Build"/>.
/// </summary>
/// <param name="sources">The packages and script layouts.</param>
/// <param name="scenes">Resolves the depots' world transforms.</param>
internal sealed class SupplyDepotReader(MapRuleSources sources, SceneResolver scenes)
{
    private readonly DropBoxReader _hatches = new(sources, scenes);
    private readonly List<SupplyDepot> _placed = [];

    /// <summary>Reads the depots placed in <paramref name="package"/>, the level of <paramref name="cell"/>.</summary>
    /// <exception cref="InvalidDataException">A depot does not decode as expected.</exception>
    public void ReadLevel(MapCell cell, CookedPackage package)
    {
        foreach (ZenExport actor in PlacedActors.Actors(package).Where(actor => PoweredActors.Is(package, actor.Class, [C.Package])))
        {
            (Vector3D location, Rotator rotation) = PlacedRoot.Read(scenes, PoweredActors.Component(package, actor, C.SearchInteraction), tilted: true);
            _placed.Add(new SupplyDepot(cell.PackageName, MapCells.DataLayer(cell), actor.Name, _hatches.Read(package, actor, C.HatchComponent, C.DropInteraction), location, rotation.Yaw));
        }
    }

    /// <summary>The depots read so far; null on a map without any.</summary>
    /// <exception cref="InvalidDataException">Their Blueprint does not decode as expected.</exception>
    public SupplyDepots? Build()
    {
        if (_placed.Count == 0)
        {
            return null;
        }

        sources.CheckEnum(C.HatchEnum);
        CookedPackage blueprint = sources.Load(C.Package);
        BeaconContainerReader containers = new(sources, scenes);
        BeaconContainer container = containers.Read(blueprint, C.SearchQuests, alignedApart: false);
        ExportRef defaults = sources.Export(C.Package, C.ClassDefault);
        return container.LootType != C.LootType
            ? throw new InvalidDataException($"{blueprint.Name} holds {container.LootType}")
            : new SupplyDepots(
                SequenceLengthReader.Seconds(sources, BeaconContainerReader.Component(blueprint, C.HatchAnimation)),
                sources.Members(defaults, C.ReopenDelay).Get(C.ReopenDelay, C.DefaultReopenDelay),
                container,
                containers.Interactions(BeaconContainerReader.Component(blueprint, C.DeliveryQuests)),
                [.. _placed.OrderBy(depot => depot.Cell, StringComparer.Ordinal).ThenBy(depot => depot.Actor, StringComparer.Ordinal)]);
    }
}
