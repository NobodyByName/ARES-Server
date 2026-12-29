using System.Collections.Immutable;
using Ares.Common.Maps;
using Ares.GameDataExtract.Components;
using Ares.GameDataExtract.Packages;
using Ares.Structs.Game.World;
using C = Ares.Structs.Game.World.MovableBridgeClasses;

namespace Ares.GameDataExtract.World;

/// <summary>
/// Reads a map's bridges that move (<see cref="BridgeGroup"/>) from their levers: each names the bridges it moves, and the
/// levers of the same bridges make one group with them. Read the persistent level and every cell with <see cref="ReadLevel"/>,
/// then <see cref="Build"/>.
/// </summary>
/// <param name="sources">The packages and script layouts.</param>
/// <param name="scenes">Resolves the levers' world transforms.</param>
internal sealed class MovableBridgeReader(MapRuleSources sources, SceneResolver scenes)
{
    private readonly PoweredActors _power = new(sources);
    private readonly Dictionary<string, (ExportRef Actor, string? DataLayer)> _bridges = new(StringComparer.Ordinal);
    private readonly List<(PowerSwitchPlacement Lever, string? DataLayer, string[] Bridges)> _levers = [];

    /// <summary>Reads the bridges and the levers placed in <paramref name="package"/>, the level of <paramref name="cell"/>.</summary>
    /// <exception cref="InvalidDataException">A lever does not decode as expected.</exception>
    public void ReadLevel(MapCell cell, CookedPackage package)
    {
        foreach (ZenExport actor in PlacedActors.Actors(package))
        {
            if (PoweredActors.Is(package, actor.Class, C.Bridges))
            {
                ExportRef bridge = new(package, actor);
                _bridges.Add(bridge.Path, (bridge, MapCells.DataLayer(cell)));
            }
            else if (PoweredActors.Is(package, actor.Class, C.Levers))
            {
                ExportRef interaction = PoweredActors.Component(package, actor, PowerCircuitClasses.InteractionComponent);
                string[] bridges =
                [
                    .. _power.Powers(PoweredActors.Component(package, actor, PowerCircuitClasses.SwitchPower))
                        .Where(powered => PoweredActors.Is(powered.Package, powered.Export.Class, C.Bridges)).Select(powered => powered.Path).Order(StringComparer.Ordinal),
                ];
                if (bridges.Length > 0)
                {
                    _levers.Add((new PowerSwitchPlacement(cell.PackageName, actor.Name, PlacedRoot.Read(scenes, interaction, tilted: true).Location,
                        BunkerInteractionReader.Read(sources, interaction), InteractionItems.Read(sources, interaction)), MapCells.DataLayer(cell), bridges));
                }
            }
        }
    }

    /// <summary>The groups read so far, ordered by the level and actor name of their first bridge (ordinal). A bridge without a lever is in none.</summary>
    /// <exception cref="InvalidDataException">The bridges and levers of a group are not alike, or a bridge is in two groups.</exception>
    public ImmutableArray<BridgeGroup> Build()
    {
        if (_levers.Count > 0)
        {
            sources.CheckEnum(C.StateEnum);
        }

        BridgeGroup[] groups =
        [
            .. _levers.GroupBy(lever => string.Join('\n', lever.Bridges), StringComparer.Ordinal).Select(group => Group([.. group]))
                .OrderBy(group => group.Bridges[0].Cell, StringComparer.Ordinal).ThenBy(group => group.Bridges[0].Actor, StringComparer.Ordinal),
        ];
        return groups.SelectMany(group => group.Bridges).GroupBy(bridge => bridge).FirstOrDefault(same => same.Count() > 1) is { } shared
            ? throw new InvalidDataException($"The levers of {shared.Key} do not all move the same bridges")
            : [.. groups];
    }

    private BridgeGroup Group((PowerSwitchPlacement Lever, string? DataLayer, string[] Bridges)[] levers)
    {
        (ExportRef Actor, string? DataLayer)[] bridges =
        [
            .. levers[0].Bridges.Select(path => _bridges.TryGetValue(path, out (ExportRef Actor, string? DataLayer) bridge)
                ? bridge
                : throw new InvalidDataException($"A lever moves {path}, which is in none of the map's cells")),
        ];
        string?[] layers = [.. levers.Select(lever => lever.DataLayer).Concat(bridges.Select(bridge => bridge.DataLayer)).Distinct(StringComparer.Ordinal)];
        (bool Raised, double Seconds)[] moves = [.. bridges.Select(bridge => Move(bridge.Actor)).Distinct()];
        return (layers, moves) is ([var layer], [var move])
            ? new BridgeGroup(layer, move.Raised, move.Seconds,
                [
                    .. bridges.Select(bridge => new MovableBridge(bridge.Actor.Package.Name, bridge.Actor.Export.Name))
                        .OrderBy(bridge => bridge.Cell, StringComparer.Ordinal).ThenBy(bridge => bridge.Actor, StringComparer.Ordinal),
                ],
                [.. levers.Select(lever => lever.Lever).OrderBy(lever => lever.Cell, StringComparer.Ordinal).ThenBy(lever => lever.Actor, StringComparer.Ordinal)])
            : throw new InvalidDataException($"{bridges[0].Actor.Path} and what moves with it are in {layers.Length} data layers and move in {moves.Length} ways");
    }

    // Whether a bridge starts upright, and how long it takes from one state to the other.
    private (bool Raised, double Seconds) Move(ExportRef bridge)
    {
        MovablePlatformState state = (MovablePlatformState)sources.Members(bridge, C.StartState).Get(C.StartState, (byte)MovablePlatformState.Start);
        double seconds = DoorPartReader.MoveSeconds(sources, bridge.Package, bridge.Export, C.Animation) ?? throw new InvalidDataException($"{bridge.Path} does not move");
        return state is MovablePlatformState.Start or MovablePlatformState.End
            ? (state == MovablePlatformState.End, seconds)
            : throw new InvalidDataException($"{bridge.Path} starts on its way");
    }
}
