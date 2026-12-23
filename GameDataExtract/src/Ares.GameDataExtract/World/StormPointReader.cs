using System.Collections.Immutable;
using Ares.Common.Maps;
using Ares.GameDataExtract.Components;
using Ares.GameDataExtract.Packages;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.World;

namespace Ares.GameDataExtract.World;

/// <summary>
/// Reads the places of a map a lightning storm stands over for the whole raid (<see cref="StormPoint"/>). Read the
/// persistent level and every cell with <see cref="ReadLevel"/>, then <see cref="Build"/>.
/// </summary>
/// <param name="sources">The packages and script layouts.</param>
/// <param name="scenes">Resolves scene components.</param>
internal sealed class StormPointReader(MapRuleSources sources, SceneResolver scenes)
{
    private readonly List<StormPoint> _points = [];

    /// <summary>Reads the storm points placed in <paramref name="cell"/>.</summary>
    /// <exception cref="InvalidDataException">A point does not decode as expected.</exception>
    public void ReadLevel(MapCell cell, CookedPackage package)
    {
        foreach (ZenExport actor in PlacedActors.Actors(package).Where(actor => IsPoint(package, actor.Class)))
        {
            ExportRef placed = new(package, actor);
            ZenExport root = package.Child(actor.Index, LightningStormMembers.PointRoot) ?? throw new InvalidDataException($"{placed.Path} has no {LightningStormMembers.PointRoot}");
            (Vector3D location, _) = PlacedRoot.Read(scenes, new ExportRef(package, root), tilted: true);
            double radius = sources.Members(placed, LightningStormMembers.PointRadius).Get(LightningStormMembers.PointRadius, StormPoint.DefaultRadius);
            _points.Add(new StormPoint(cell.PackageName, actor.Name, location, radius > 0 ? radius : throw new InvalidDataException($"{placed.Path} reaches {radius}"))
            {
                DataLayer = MapCells.DataLayer(cell),
            });
        }
    }

    /// <summary>The points, ordered by level and actor name (ordinal).</summary>
    public ImmutableArray<StormPoint> Build() =>
        [.. _points.OrderBy(point => point.Cell, StringComparer.Ordinal).ThenBy(point => point.Actor, StringComparer.Ordinal)];

    private bool IsPoint(CookedPackage package, PackageObjectIndex index) =>
        index.Kind == PackageObjectKind.PackageImport
            && index.ImportedPackageIndex < package.Header.ImportedPackageNames.Count
            && package.Header.ImportedPackageNames[index.ImportedPackageIndex] == LightningStormMembers.PointPackage
            && sources.Packages.Resolve(package, index)?.Path == LightningStormMembers.PointClass;
}
