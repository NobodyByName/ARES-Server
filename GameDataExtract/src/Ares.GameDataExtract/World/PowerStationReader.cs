using System.Collections.Immutable;
using Ares.Common.Maps;
using Ares.GameDataExtract.Components;
using Ares.GameDataExtract.Packages;
using Ares.Structs.Game.Replication;
using Ares.Structs.Game.World;

namespace Ares.GameDataExtract.World;

/// <summary>
/// Reads a map's power stations (<see cref="PowerStation"/>): single-slot (<c>BP_PowerStation</c>, <c>BP_PowerStation_Clean</c>)
/// and multi-slot (<c>BP_MultiPowerStation</c>) drop boxes that power doors directly. Read the persistent level and every cell
/// with <see cref="ReadLevel"/>, then <see cref="Build"/>.
/// </summary>
/// <param name="sources">The packages and script layouts.</param>
/// <param name="scenes">Resolves the stations' world transforms.</param>
internal sealed class PowerStationReader(MapRuleSources sources, SceneResolver scenes)
{
    private readonly PoweredActors _power = new(sources);
    private readonly DropBoxReader _boxes = new(sources, scenes);
    private readonly List<PowerStation> _stations = [];

    /// <summary>Reads the power stations placed in <paramref name="package"/>, the level of <paramref name="cell"/>.</summary>
    /// <exception cref="InvalidDataException">A station does not decode as expected, or powers nothing.</exception>
    public void ReadLevel(MapCell cell, CookedPackage package)
    {
        foreach (ZenExport actor in PlacedActors.Actors(package).Where(actor => PoweredActors.Is(package, actor.Class, PowerStationClasses.Stations)))
        {
            string blueprint = BlueprintPath(package, actor.Class);
            ExportRef[] doors = _power.Powers(PoweredActors.Component(package, actor, PowerStationClasses.Power));
            if (doors.Length == 0)
            {
                throw new InvalidDataException($"{package.Header.ExportPath(actor.Index)} powers nothing");
            }

            (int slots, DropBox box) = ReadBox(package, actor, blueprint);
            _stations.Add(new PowerStation(MapCells.DataLayer(cell), cell.PackageName, actor.Name, blueprint, slots, box, [.. doors.Select(_power.Door)]));
        }
    }

    /// <summary>The power stations read so far, ordered by level and actor name (ordinal).</summary>
    public ImmutableArray<PowerStation> Build() =>
        [.. _stations.OrderBy(station => station.Cell, StringComparer.Ordinal).ThenBy(station => station.Actor, StringComparer.Ordinal)];

    private (int Slots, DropBox Box) ReadBox(CookedPackage package, ZenExport actor, string blueprint)
    {
        if (blueprint != ClassPaths.BpMultiPowerStationC)
        {
            return (1, _boxes.Read(package, actor, PowerStationClasses.BoxComponent, PowerStationClasses.BoxInteraction));
        }

        int slots = 0;
        while (package.Child(actor.Index, $"{PowerStationClasses.MultiBoxPrefix}{slots + 1}") is not null)
        {
            slots++;
        }

        if (slots == 0)
        {
            throw new InvalidDataException($"{package.Header.ExportPath(actor.Index)} has no {PowerStationClasses.MultiBoxPrefix}1");
        }

        return (slots, _boxes.Read(package, actor, $"{PowerStationClasses.MultiBoxPrefix}1", PowerStationClasses.BoxInteraction));
    }

    internal static string BlueprintPath(CookedPackage package, PackageObjectIndex index)
    {
        string pkg = package.Header.ImportedPackageNames[index.ImportedPackageIndex];
        string name = pkg[(pkg.LastIndexOf('/') + 1)..];
        return $"{pkg}.{name}_C";
    }
}
