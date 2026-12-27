using System.Collections.Immutable;
using Ares.Common.Maps;
using Ares.GameDataExtract.Components;
using Ares.GameDataExtract.Packages;
using Ares.Structs.Game.World;
using C = Ares.Structs.Game.World.MovableLiftClasses;

namespace Ares.GameDataExtract.World;

/// <summary>
/// Reads a map's lifts and other non-bridge moving platforms (<see cref="LiftGroup"/>) from their switches: each names the
/// platforms it moves, and the switches of the same platforms make one group with them. Read the persistent level and every
/// cell with <see cref="ReadLevel"/>, then <see cref="Build"/>.
/// </summary>
/// <param name="sources">The packages and script layouts.</param>
/// <param name="scenes">Resolves the switches' world transforms.</param>
internal sealed class MovableLiftReader(MapRuleSources sources, SceneResolver scenes)
{
    private readonly PoweredActors _power = new(sources);
    private readonly Dictionary<string, (ExportRef Actor, string? DataLayer)> _lifts = new(StringComparer.Ordinal);
    private readonly List<(PowerSwitchPlacement Switch, string? DataLayer, string[] Lifts)> _switches = [];

    /// <summary>Reads the lifts and switches placed in <paramref name="package"/>, the level of <paramref name="cell"/>.</summary>
    /// <exception cref="InvalidDataException">A switch does not decode as expected.</exception>
    public void ReadLevel(MapCell cell, CookedPackage package)
    {
        foreach (ZenExport actor in PlacedActors.Actors(package))
        {
            if (PoweredActors.Is(package, actor.Class, C.Lifts))
            {
                ExportRef lift = new(package, actor);
                _lifts.Add(lift.Path, (lift, MapCells.DataLayer(cell)));
            }
            else if (PoweredActors.Is(package, actor.Class, C.Switches))
            {
                ExportRef interaction = PoweredActors.Component(package, actor, PowerCircuitClasses.InteractionComponent);
                string[] lifts =
                [
                    .. _power.Powers(PoweredActors.Component(package, actor, PowerCircuitClasses.SwitchPower))
                        .Where(powered => PoweredActors.Is(powered.Package, powered.Export.Class, C.Lifts))
                        .Select(powered => powered.Path)
                        .Order(StringComparer.Ordinal),
                ];
                if (lifts.Length > 0)
                {
                    _switches.Add((
                        new PowerSwitchPlacement(
                            cell.PackageName,
                            actor.Name,
                            PlacedRoot.Read(scenes, interaction, tilted: true).Location,
                            BunkerInteractionReader.Read(sources, interaction),
                            InteractionItems.Read(sources, interaction)),
                        MapCells.DataLayer(cell),
                        lifts));
                }
            }
        }
    }

    /// <summary>The groups read so far, ordered by the level and actor name of their first lift (ordinal). A lift without a switch is in none.</summary>
    /// <exception cref="InvalidDataException">The lifts and switches of a group are not alike, or a lift is in two groups.</exception>
    // ReSharper disable once UnusedMember.Global
    public ImmutableArray<LiftGroup> Build()
    {
        if (_switches.Count > 0)
        {
            sources.CheckEnum(C.StateEnum);
        }

        LiftGroup[] groups =
        [
            .. _switches
                .GroupBy(entry => string.Join('\n', entry.Lifts), StringComparer.Ordinal)
                .Select(group => Group([.. group]))
                .OrderBy(group => group.Lifts[0].Cell, StringComparer.Ordinal)
                .ThenBy(group => group.Lifts[0].Actor, StringComparer.Ordinal),
        ];
        return groups.SelectMany(group => group.Lifts).GroupBy(lift => lift).FirstOrDefault(same => same.Count() > 1) is { } shared
            ? throw new InvalidDataException($"The switches of {shared.Key} do not all move the same lifts")
            : [.. groups];
    }

    private LiftGroup Group((PowerSwitchPlacement Switch, string? DataLayer, string[] Lifts)[] switches)
    {
        (ExportRef Actor, string? DataLayer)[] lifts =
        [
            .. switches[0].Lifts.Select(path => _lifts.TryGetValue(path, out (ExportRef Actor, string? DataLayer) lift)
                ? lift
                : throw new InvalidDataException($"A switch moves {path}, which is in none of the map's cells")),
        ];
        string?[] layers = [.. switches.Select(entry => entry.DataLayer).Concat(lifts.Select(lift => lift.DataLayer)).Distinct(StringComparer.Ordinal)];
        (MovablePlatformState StartState, double Seconds)[] moves = [.. lifts.Select(lift => Move(lift.Actor)).Distinct()];
        return (layers, moves) is ([var layer], [var move])
            ? new LiftGroup(
                layer,
                move.StartState,
                move.Seconds,
                [
                    .. lifts.Select(lift => new MovableLift(lift.Actor.Package.Name, lift.Actor.Export.Name))
                        .OrderBy(lift => lift.Cell, StringComparer.Ordinal)
                        .ThenBy(lift => lift.Actor, StringComparer.Ordinal),
                ],
                [
                    .. switches.Select(entry => entry.Switch)
                        .OrderBy(sw => sw.Cell, StringComparer.Ordinal)
                        .ThenBy(sw => sw.Actor, StringComparer.Ordinal),
                ])
            : throw new InvalidDataException($"{lifts[0].Actor.Path} and what moves with it are in {layers.Length} data layers and move in {moves.Length} ways");
    }

    private (MovablePlatformState StartState, double Seconds) Move(ExportRef lift)
    {
        MovablePlatformState state = (MovablePlatformState)sources.Members(lift, C.StartState).Get(C.StartState, (byte)MovablePlatformState.Start);
        double seconds = DoorPartReader.MoveSeconds(sources, lift.Package, lift.Export, C.Animation)
            ?? throw new InvalidDataException($"{lift.Path} does not move");
        return state is MovablePlatformState.Start or MovablePlatformState.End
            ? (state, seconds)
            : throw new InvalidDataException($"{lift.Path} starts on its way");
    }
}
