using System.Collections.Immutable;
using Ares.GameDataExtract.Components;
using Ares.GameDataExtract.Packages;
using Ares.GameDataExtract.Properties;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.World;

namespace Ares.GameDataExtract.World;

/// <summary>
/// Reads the distant ARC activity actors placed in a map's persistent level and generated cells
/// (<see cref="DistantLandingsPlacement"/>), with their landings. Read every level with <see cref="ReadLevel"/>, then
/// <see cref="Build"/>.
/// </summary>
internal sealed class DistantLandingsReader
{
    private static readonly string s_package = DistantLandingClasses.Blueprint[..DistantLandingClasses.Blueprint.LastIndexOf('.')];

    private readonly MapRuleSources _sources;
    private readonly SceneResolver _scenes;
    private readonly List<DistantLandingsPlacement> _placements = [];

    /// <summary>A reader over <paramref name="sources"/> and <paramref name="scenes"/>.</summary>
    public DistantLandingsReader(MapRuleSources sources, SceneResolver scenes)
    {
        _sources = sources;
        _scenes = scenes;
    }

    /// <summary>Reads the actors placed in the level package <paramref name="level"/>.</summary>
    /// <exception cref="InvalidDataException">An actor's root or landings do not decode, or the actor is turned.</exception>
    public void ReadLevel(string level, CookedPackage package)
    {
        foreach (ZenExport actor in PlacedActors.Actors(package).Where(actor => IsManager(package, actor.Class)))
        {
            string path = package.Header.ExportPath(actor.Index);
            try
            {
                _placements.Add(Placement(level, new ExportRef(package, actor)));
            }
            catch (InvalidDataException error)
            {
                throw new InvalidDataException($"{path}: {error.Message}", error);
            }
        }
    }

    /// <summary>The actors, ordered by cell and actor name (ordinal).</summary>
    public ImmutableArray<DistantLandingsPlacement> Build() =>
        [.. _placements.OrderBy(placement => placement.Cell, StringComparer.Ordinal).ThenBy(placement => placement.Actor, StringComparer.Ordinal)];

    private DistantLandingsPlacement Placement(string level, ExportRef actor)
    {
        CookedPackage package = actor.Package;
        ZenExport root = package.Child(actor.Export.Index, DistantLandingClasses.RootComponent)
            ?? throw new InvalidDataException($"The actor has no {DistantLandingClasses.RootComponent}");

        // The landings' offsets are used as world offsets, which only holds for an actor that is not turned.
        SceneMembers scene = _scenes.Scene(package, root);
        if (scene is not { Location: { } location, Parent: null or 0, Rotation: null, Scale: null })
        {
            throw new InvalidDataException($"Unexpected root component {root.Name}");
        }

        PropertyBag members = _sources.Members(actor, DistantLandingClasses.LandingsMember, DistantLandingClasses.SmokeExclusionsMember);
        ImmutableArray<DistantLanding> landings = [.. members.Get<object[]>(DistantLandingClasses.LandingsMember, []).Cast<PropertyBag>().Select(Landing)];
        return new DistantLandingsPlacement(level, actor.Export.Name, location)
        {
            Landings = landings.Length > 0 ? landings : throw new InvalidDataException("The actor has no landing"),
            SmokeExclusions =
            [
                .. members.Get<object[]>(DistantLandingClasses.SmokeExclusionsMember, []).Cast<PropertyBag>()
                    .Select(range => new HorizonRange(range.Get(DistantLandingClasses.RangeFromMember, 0d), range.Get(DistantLandingClasses.RangeToMember, 0d))),
            ],
        };
    }

    private static DistantLanding Landing(PropertyBag landing) => new(
        landing.Get(DistantLandingClasses.OffsetMember, default(Vector3D)),
        landing.Get<double>(DistantLandingClasses.SecondsBeforeEndMember),
        landing.Get<double>(DistantLandingClasses.RadiusMember),
        landing.Get(DistantLandingClasses.InFrontOfPlayerMember, false),
        landing.Get<double>(DistantLandingClasses.FallSecondsMember));

    /// <summary>Whether <paramref name="index"/> names the actor's class.</summary>
    private bool IsManager(CookedPackage package, PackageObjectIndex index)
    {
        return index.Kind == PackageObjectKind.PackageImport
            && index.ImportedPackageIndex < package.Header.ImportedPackageNames.Count
            && package.Header.ImportedPackageNames[index.ImportedPackageIndex] == s_package
            && _sources.Packages.Resolve(package, index) is { Path: DistantLandingClasses.Blueprint };
    }
}
