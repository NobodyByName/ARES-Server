using System.Collections.Immutable;
using Ares.Common.Maps;
using Ares.GameDataExtract.Components;
using Ares.GameDataExtract.Packages;
using Ares.GameDataExtract.Properties;
using Ares.Structs.Game.World;

namespace Ares.GameDataExtract.World;

/// <summary>
/// Reads a map's generators (<see cref="PowerGenerator"/>): their drop box, their switch and the doors they power. Read the
/// persistent level and every cell with <see cref="ReadLevel"/>, then <see cref="Build"/>.
/// </summary>
/// <param name="sources">The packages and script layouts.</param>
/// <param name="scenes">Resolves the generators' world transforms.</param>
internal sealed class PowerGeneratorReader(MapRuleSources sources, SceneResolver scenes)
{
    private readonly PoweredActors _power = new(sources);
    private readonly DropBoxReader _boxes = new(sources, scenes);
    private readonly List<PowerGenerator> _generators = [];

    /// <summary>Reads the generators placed in <paramref name="package"/>, the level of <paramref name="cell"/>.</summary>
    /// <exception cref="InvalidDataException">A generator does not decode as expected, or powers nothing.</exception>
    public void ReadLevel(MapCell cell, CookedPackage package)
    {
        foreach (ZenExport actor in PlacedActors.Actors(package).Where(actor => PoweredActors.Is(package, actor.Class, PowerGeneratorClasses.Generators)))
        {
            ExportRef interaction = PoweredActors.Component(package, actor, PowerGeneratorClasses.SwitchInteraction);
            ExportRef[] doors = _power.Powers(PoweredActors.Component(package, actor, PowerGeneratorClasses.Power));
            if (doors.Length == 0)
            {
                throw new InvalidDataException($"{package.Header.ExportPath(actor.Index)} powers nothing");
            }

            _generators.Add(new PowerGenerator(MapCells.DataLayer(cell), cell.PackageName, actor.Name,
                _boxes.Read(package, actor, PowerGeneratorClasses.BoxComponent, PowerGeneratorClasses.BoxInteraction),
                PlacedRoot.Read(scenes, interaction, tilted: true).Location, BunkerInteractionReader.Read(sources, interaction), [.. doors.Select(_power.Door)]));
        }
    }

    /// <summary>The generators read so far, ordered by level and actor name (ordinal).</summary>
    public ImmutableArray<PowerGenerator> Build() =>
        [.. _generators.OrderBy(generator => generator.Cell, StringComparer.Ordinal).ThenBy(generator => generator.Actor, StringComparer.Ordinal)];
}

/// <summary>Reads a drop box of a placed actor (<see cref="DropBox"/>).</summary>
/// <param name="sources">The packages and script layouts.</param>
/// <param name="scenes">Resolves world transforms.</param>
internal sealed class DropBoxReader(MapRuleSources sources, SceneResolver scenes)
{
    /// <summary>The drop box of <paramref name="actor"/> whose component and interaction have these names.</summary>
    /// <exception cref="InvalidDataException">It does not take exactly one kind of object, or that names no tag or no mesh.</exception>
    public DropBox Read(CookedPackage package, ZenExport actor, string component, string interaction)
    {
        ExportRef box = PoweredActors.Component(package, actor, component);
        ExportRef use = PoweredActors.Component(package, actor, interaction);
        if (sources.Nearest(box, DropBoxClasses.AcceptedCarryables) is not { } stored
            || stored.Values.Get<object[]>(DropBoxClasses.AcceptedCarryables, []) is not [PropertyBag accepted])
        {
            throw new InvalidDataException($"{box.Path} does not take one kind of object");
        }

        string[] tags = accepted.Get<string[]>(DropBoxClasses.AcceptedTags, []);

        // The mesh is resolved in the package of the object that lists it.
        ObjectReference mesh = accepted.Get(DropBoxClasses.PreviewMesh, default(ObjectReference));
        return tags.Length > 0 && !mesh.IsNull && sources.Packages.Reference(stored.Package, mesh.Value) is { } shown
            ? new DropBox(PlacedRoot.Read(scenes, use, tilted: true).Location, BunkerInteractionReader.Read(sources, use), [.. tags], shown.Path)
            : throw new InvalidDataException($"{box.Path}: the object it takes has no tag or no mesh");
    }
}
