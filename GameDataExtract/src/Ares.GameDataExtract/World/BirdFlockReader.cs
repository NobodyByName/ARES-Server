using System.Collections.Immutable;
using Ares.Common.Maps;
using Ares.GameDataExtract.Components;
using Ares.GameDataExtract.Packages;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.World;
using C = Ares.Structs.Game.World.BirdFlockClasses;

namespace Ares.GameDataExtract.World;

/// <summary>
/// Reads the flocks of birds a map places (<see cref="BirdFlock"/>). Read the persistent level and every cell with
/// <see cref="ReadLevel"/>, then <see cref="Build"/>.
/// </summary>
/// <param name="sources">The packages and script layouts.</param>
/// <param name="scenes">Resolves the flocks' world transforms.</param>
internal sealed class BirdFlockReader(MapRuleSources sources, SceneResolver scenes)
{
    private readonly List<BirdFlock> _flocks = [];

    /// <summary>Reads the flocks placed in <paramref name="package"/>, the level of <paramref name="cell"/>.</summary>
    /// <exception cref="InvalidDataException">A flock does not decode as expected.</exception>
    public void ReadLevel(MapCell cell, CookedPackage package)
    {
        foreach (ZenExport actor in PlacedActors.Actors(package).Where(actor => PoweredActors.Is(package, actor.Class, C.Flocks)))
        {
            (Vector3D location, _) = PlacedRoot.Read(scenes, PoweredActors.Component(package, actor, C.Root), tilted: true);
            double radius = sources.Members(new ExportRef(package, actor), C.TriggerRadius).Get<double>(C.TriggerRadius);
            _flocks.Add(radius > 0
                ? new BirdFlock(cell.PackageName, MapCells.DataLayer(cell), actor.Name, location, radius)
                : throw new InvalidDataException($"{package.Header.ExportPath(actor.Index)} has a trigger radius of {radius}"));
        }
    }

    /// <summary>The flocks read so far, ordered by level and actor name (ordinal).</summary>
    public ImmutableArray<BirdFlock> Build() => [.. _flocks.OrderBy(flock => flock.Cell, StringComparer.Ordinal).ThenBy(flock => flock.Actor, StringComparer.Ordinal)];
}
