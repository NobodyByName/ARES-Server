using System.Collections.Immutable;
using Ares.Common.Maps;
using Ares.GameDataExtract.Components;
using Ares.GameDataExtract.Packages;
using Ares.GameDataExtract.Properties;
using Ares.Structs.Game.World;

namespace Ares.GameDataExtract.World;

/// <summary>
/// Reads a map's power circuits (<see cref="PowerCircuit"/>) from their switches: each names the relay it powers, and the
/// relay names its doors. Read the persistent level and every cell with <see cref="ReadLevel"/>, then <see cref="Build"/>.
/// </summary>
/// <param name="sources">The packages and script layouts.</param>
/// <param name="scenes">Resolves the switches' world transforms.</param>
internal sealed class PowerCircuitReader(MapRuleSources sources, SceneResolver scenes)
{
    private const string LevelPrefix = "PersistentLevel.";

    private readonly List<(PowerSwitchPlacement Switch, string? DataLayer, SoftObjectPath Relay)> _switches = [];

    /// <summary>Reads the switches placed in <paramref name="package"/>, the level of <paramref name="cell"/>.</summary>
    /// <exception cref="InvalidDataException">A switch does not decode as expected, or does not power one actor.</exception>
    public void ReadLevel(MapCell cell, CookedPackage package)
    {
        foreach (ZenExport actor in PlacedActors.Actors(package).Where(actor => IsSwitch(package, actor.Class)))
        {
            string path = package.Header.ExportPath(actor.Index);
            ExportRef interaction = Component(package, actor, PowerCircuitClasses.InteractionComponent);
            SoftObjectPath[] powered = Powers(Component(package, actor, PowerCircuitClasses.SwitchPower));
            if (powered is not [var relay])
            {
                throw new InvalidDataException($"{path} powers {powered.Length} actors, not one relay");
            }

            PowerSwitchPlacement placed = new(cell.PackageName, actor.Name, PlacedRoot.Read(scenes, interaction, tilted: true).Location,
                BunkerInteractionReader.Read(sources, interaction), InteractionItems.Read(sources, interaction));
            _switches.Add((placed, MapCells.DataLayer(cell), relay));
        }
    }

    /// <summary>The circuits read so far, ordered by the level and actor name of their relay (ordinal).</summary>
    /// <exception cref="InvalidDataException">The switches of a relay are not in one data layer, or a relay does not decode as expected.</exception>
    public ImmutableArray<PowerCircuit> Build() =>
    [
        .. _switches.GroupBy(entry => entry.Relay.Path, StringComparer.Ordinal)
            .Select(group => Circuit(group.First().Relay, [.. group.Select(entry => entry.DataLayer).Distinct(StringComparer.Ordinal)], group.Select(entry => entry.Switch)))
            .OrderBy(circuit => circuit.Relay.Cell, StringComparer.Ordinal).ThenBy(circuit => circuit.Relay.Actor, StringComparer.Ordinal),
    ];

    private PowerCircuit Circuit(SoftObjectPath path, string?[] layers, IEnumerable<PowerSwitchPlacement> switches)
    {
        if (layers.Length != 1)
        {
            throw new InvalidDataException($"The switches of {path.Path} are in {layers.Length} data layers");
        }

        ExportRef relay = Placed(path);
        ExportRef power = Component(relay.Package, relay.Export, HiddenBunkerClasses.RelayPower);
        int required = sources.Members(power, HiddenBunkerClasses.ActivationsRequired).Get(HiddenBunkerClasses.ActivationsRequired, HiddenBunkerClasses.DefaultActivationsRequired);
        return new PowerCircuit(layers[0], new PowerRelay(path.PackageName, relay.Export.Name, required),
            [.. switches.OrderBy(entry => entry.Cell, StringComparer.Ordinal).ThenBy(entry => entry.Actor, StringComparer.Ordinal)],
            [.. Powers(power).Select(Door)]);
    }

    // A powered actor that is not a door has no such member, which is an error.
    private PoweredDoor Door(SoftObjectPath path)
    {
        ExportRef door = Placed(path);
        bool opens = sources.Flags(door, [PowerCircuitClasses.OpensWithPower]).GetValueOrDefault(PowerCircuitClasses.OpensWithPower, PowerCircuitClasses.DefaultOpensWithPower);
        return new PoweredDoor(path.PackageName, door.Export.Name, opens);
    }

    private static ExportRef Component(CookedPackage package, ZenExport actor, string name) =>
        new(package, package.Child(actor.Index, name) ?? throw new InvalidDataException($"{package.Header.ExportPath(actor.Index)} has no {name}"));

    private SoftObjectPath[] Powers(ExportRef component) =>
        [.. sources.Members(component, HiddenBunkerClasses.RelayPowers).Get<object[]>(HiddenBunkerClasses.RelayPowers, []).Cast<SoftObjectPath>()];

    // The placed actor a path names.
    private ExportRef Placed(SoftObjectPath path) => path.SubPath.StartsWith(LevelPrefix, StringComparison.Ordinal)
        ? sources.Export(path.PackageName, ":" + path.SubPath)
        : throw new InvalidDataException($"{path.Path} is not an actor of a level");

    private static bool IsSwitch(CookedPackage package, PackageObjectIndex index) =>
        index.Kind == PackageObjectKind.PackageImport
        && index.ImportedPackageIndex < package.Header.ImportedPackageNames.Count
        && PowerCircuitClasses.Switches.Contains(package.Header.ImportedPackageNames[index.ImportedPackageIndex], StringComparer.Ordinal);
}
