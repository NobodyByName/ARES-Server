using System.Collections.Immutable;
using Ares.GameDataExtract.Packages;
using Ares.GameDataExtract.Properties;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Replication;
using Ares.Structs.Game.World;

namespace Ares.GameDataExtract.World;

/// <summary>
/// Reads the playable areas placed in a map's persistent level and generated cells (<see cref="PlayableAreaPlacement"/>):
/// actors of <see cref="ClassPaths.PlayableAreaLimiter"/>, each with its tags and world points (from the nearest object of
/// its archetype chain that sets them). Read every level with <see cref="ReadLevel"/>, then <see cref="Build"/>.
/// </summary>
internal sealed class PlayableAreaReader
{
    // Fewer corners enclose nothing.
    private const int FewestPoints = 3;

    private static readonly PackageObjectIndex s_class = PackageObjectIndex.FromScriptPath(ClassPaths.PlayableAreaLimiter);

    private readonly MapRuleSources _sources;
    private readonly List<PlayableAreaPlacement> _areas = [];

    /// <summary>A reader over <paramref name="sources"/>.</summary>
    public PlayableAreaReader(MapRuleSources sources)
    {
        _sources = sources;
    }

    /// <summary>Reads the playable areas placed in the level package <paramref name="level"/> (the map package or a cell package).</summary>
    /// <exception cref="InvalidDataException">An area's tags or points do not decode, or its points enclose nothing.</exception>
    public void ReadLevel(string level, CookedPackage package)
    {
        foreach (ZenExport actor in PlacedActors.Actors(package).Where(actor => actor.Class == s_class))
        {
            string path = package.Header.ExportPath(actor.Index);
            try
            {
                PropertyBag members = _sources.Members(new ExportRef(package, actor), PlayableAreaClasses.TagsMember, PlayableAreaClasses.PointsMember);
                ImmutableArray<Vector3D> points = [.. members.Get<object[]>(PlayableAreaClasses.PointsMember, []).Cast<Vector3D>()];
                _areas.Add(new PlayableAreaPlacement(level, actor.Name)
                {
                    Tags = [.. members.Get<string[]>(PlayableAreaClasses.TagsMember, [])],
                    Points = points.Length >= FewestPoints ? points : throw new InvalidDataException($"The area has {points.Length} points, which enclose nothing"),
                });
            }
            catch (InvalidDataException error)
            {
                throw new InvalidDataException($"{path}: {error.Message}", error);
            }
        }
    }

    /// <summary>The areas, ordered by level and actor name (ordinal).</summary>
    public ImmutableArray<PlayableAreaPlacement> Build() =>
        [.. _areas.OrderBy(area => area.Level, StringComparer.Ordinal).ThenBy(area => area.Actor, StringComparer.Ordinal)];
}
