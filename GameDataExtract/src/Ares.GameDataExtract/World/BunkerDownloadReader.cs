using Ares.Common.Maps;
using Ares.GameDataExtract.Components;
using Ares.GameDataExtract.Packages;
using Ares.GameDataExtract.Properties;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.World;

namespace Ares.GameDataExtract.World;

/// <summary>
/// Reads the consoles of a Hidden Bunker that data is downloaded from (<see cref="BunkerDownloads"/>). Read every level with
/// <see cref="ReadLevel"/>, then <see cref="Build"/>.
/// </summary>
/// <param name="sources">The packages and script layouts.</param>
/// <param name="components">Reads scene components and their shapes.</param>
internal sealed class BunkerDownloadReader(MapRuleSources sources, ComponentReader components)
{
    private const int Digits = 4;

    private readonly List<BunkerDownloadPoint> _points = [];
    private readonly HashSet<(string Table, double CooldownSeconds)> _enemies = [];

    /// <summary>Reads the consoles placed in <paramref name="package"/>, the level of <paramref name="cell"/>.</summary>
    /// <returns>Whether it has any.</returns>
    /// <exception cref="InvalidDataException">A console does not decode as expected.</exception>
    public bool ReadLevel(MapCell cell, CookedPackage package)
    {
        int before = _points.Count;
        foreach (ZenExport actor in PlacedActors.Actors(package).Where(actor => IsConsole(package, actor.Class)))
        {
            ExportRef sphere = Component(BunkerDownloadClasses.ProximitySphere);
            Transform placed = components.Scenes.WorldTransform(package, sphere.Export);
            double radius = components.Shape(package, sphere.Export, CollisionComponentKind.Sphere).Radius * Math.Abs(placed.Scale3D.X);
            ExportRef enemies = Component(BunkerDownloadClasses.EnemyComponent);
            _enemies.Add((BunkerEnemyTable.Name(sources, enemies, BunkerDownloadClasses.EnemySequence),
                sources.Members(enemies, BunkerDownloadClasses.EnemyCooldown).Get(BunkerDownloadClasses.EnemyCooldown, BunkerDownloadClasses.DefaultEnemyCooldownSeconds)));
            _points.Add(new BunkerDownloadPoint(cell.PackageName, actor.Name, Place(BunkerDownloadClasses.Root), DecimalRounding.Round(placed.Translation, Digits),
                DecimalRounding.Round(radius, Digits), Place(BunkerDownloadClasses.EnemyLocation), Place(BunkerDownloadClasses.StartComponent)));
            continue;

            ExportRef Component(string name) =>
                new(package, package.Child(actor.Index, name) ?? throw new InvalidDataException($"{package.Name}: {actor.Name} has no {name}"));

            Vector3D Place(string name) => PlacedRoot.Read(components.Scenes, Component(name), tilted: true).Location;
        }

        return _points.Count > before;
    }

    /// <summary>The consoles read so far.</summary>
    /// <exception cref="InvalidDataException">There is none, they bring different ARCs, or their Blueprint does not decode as expected.</exception>
    public BunkerDownloads Build()
    {
        if (_enemies.Count != 1)
        {
            throw new InvalidDataException($"The bunker's {_points.Count} consoles bring ARCs in {_enemies.Count} ways");
        }

        (string table, double cooldown) = _enemies.Single();
        string archetype = BunkerDownloadClasses.Console.Archetype;
        string name = archetype[(archetype.LastIndexOf('.') + 1)..];
        PropertyBag times = sources.Members(sources.Export(BunkerDownloadClasses.Package, "." + name), BunkerDownloadClasses.DownloadSeconds,
            BunkerDownloadClasses.RetrieveSeconds, BunkerDownloadClasses.RebootAfterRetrievalSeconds, BunkerDownloadClasses.RebootAfterFailureSeconds);
        PropertyBag? noise = sources.Members(Template(BunkerDownloadClasses.NoiseComponent), BunkerDownloadClasses.Noise).Get<PropertyBag?>(BunkerDownloadClasses.Noise, null);
        return new BunkerDownloads(
            BunkerInteractionReader.Read(sources, Template(BunkerDownloadClasses.StartComponent)),
            BunkerInteractionReader.Read(sources, Template(BunkerDownloadClasses.RetrieveComponent)),
            times.Get(BunkerDownloadClasses.DownloadSeconds, BunkerDownloadClasses.DefaultDownloadSeconds),
            times.Get(BunkerDownloadClasses.RetrieveSeconds, BunkerDownloadClasses.DefaultRetrieveSeconds),
            times.Get(BunkerDownloadClasses.RebootAfterRetrievalSeconds, BunkerDownloadClasses.DefaultRebootAfterRetrievalSeconds),
            times.Get(BunkerDownloadClasses.RebootAfterFailureSeconds, BunkerDownloadClasses.DefaultRebootAfterFailureSeconds),
            noise?.Get(BunkerDownloadClasses.NoiseSeconds, BunkerDownloadClasses.DefaultNoiseSeconds) ?? BunkerDownloadClasses.DefaultNoiseSeconds,
            table,
            cooldown,
            [.. _points.OrderBy(point => point.Cell, StringComparer.Ordinal).ThenBy(point => point.Actor, StringComparer.Ordinal)]);

        ExportRef Template(string component) => sources.Export(BunkerDownloadClasses.Package, $".{name}:{component}");
    }

    private bool IsConsole(CookedPackage package, PackageObjectIndex index) =>
        index.Kind == PackageObjectKind.PackageImport
        && index.ImportedPackageIndex < package.Header.ImportedPackageNames.Count
        && package.Header.ImportedPackageNames[index.ImportedPackageIndex] == BunkerDownloadClasses.Package
        && sources.Packages.Resolve(package, index)?.Path == BunkerDownloadClasses.Console.Class;
}
