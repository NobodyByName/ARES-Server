using System.Collections.Immutable;
using System.Numerics;

namespace Ares.Common.Maps;

/// <summary>
/// A place where something blocks AI sight but nothing else: a socket of a placed static mesh tagged below
/// <see cref="Ares.Structs.Game.GameNames.SocketTags.AiVisibilityBlocker"/> (a bush or a tree canopy). The game data
/// holds where it is, not its shape: what a tag stands for is server data.
/// </summary>
/// <param name="Tag">Index of the socket's tag in <see cref="MapVisibilityBlockers.Tags"/>.</param>
/// <param name="DataLayer">
/// Index of the data layer that streams the mesh in <see cref="MapVisibilityBlockers.DataLayers"/>, or
/// <see cref="MapVisibilityBlockers.BaseMap"/> when it is always present.
/// </param>
/// <param name="Location">World location of the socket, in centimetres.</param>
/// <param name="Scale">World scale of the socket: its own scale times the mesh's.</param>
public readonly record struct VisibilityBlocker(int Tag, int DataLayer, Vector3 Location, Vector3 Scale);

/// <summary>The visibility blockers of one map, with the tag and data layer names they index.</summary>
public sealed class MapVisibilityBlockers
{
    /// <summary>Data layer index of a blocker that is always present.</summary>
    public const int BaseMap = -1;

    /// <summary>Creates a map's blockers and checks their indices.</summary>
    /// <param name="gameBuildId">The game build they were read from.</param>
    /// <param name="mapName">The map's world name.</param>
    /// <param name="tags">The full tag names the blockers index, distinct.</param>
    /// <param name="dataLayers">The data layer names the blockers index, distinct.</param>
    /// <param name="blockers">The blockers.</param>
    /// <exception cref="ArgumentException">A name is empty or repeated, or a blocker has an index out of range or a value that is not finite.</exception>
    public MapVisibilityBlockers(int gameBuildId, string mapName, ImmutableArray<string> tags, ImmutableArray<string> dataLayers, ImmutableArray<VisibilityBlocker> blockers)
    {
        ArgumentException.ThrowIfNullOrEmpty(mapName);
        CheckNames(tags, nameof(tags));
        CheckNames(dataLayers, nameof(dataLayers));
        if (blockers.IsDefault)
        {
            throw new ArgumentException("The blockers are missing.", nameof(blockers));
        }

        foreach (VisibilityBlocker blocker in blockers.Where(candidate => (uint)candidate.Tag >= (uint)tags.Length || candidate.DataLayer < BaseMap || candidate.DataLayer >= dataLayers.Length
            || !float.IsFinite(candidate.Location.X + candidate.Location.Y + candidate.Location.Z) || !float.IsFinite(candidate.Scale.X + candidate.Scale.Y + candidate.Scale.Z)))
        {
            throw new ArgumentException($"Blocker {blocker} names a tag or data layer out of range or is not finite.", nameof(blockers));
        }

        GameBuildId = gameBuildId;
        MapName = mapName;
        Tags = tags;
        DataLayers = dataLayers;
        Blockers = blockers;
    }

    /// <summary>The game build they were read from.</summary>
    public int GameBuildId { get; }

    /// <summary>The map's world name.</summary>
    public string MapName { get; }

    /// <summary>The full tag names, by <see cref="VisibilityBlocker.Tag"/>.</summary>
    public ImmutableArray<string> Tags { get; }

    /// <summary>The data layer names, by <see cref="VisibilityBlocker.DataLayer"/>.</summary>
    public ImmutableArray<string> DataLayers { get; }

    /// <summary>The blockers.</summary>
    public ImmutableArray<VisibilityBlocker> Blockers { get; }

    private static void CheckNames(ImmutableArray<string> names, string parameter)
    {
        if (names.IsDefault || names.Any(string.IsNullOrEmpty) || names.Distinct(StringComparer.Ordinal).Count() != names.Length)
        {
            throw new ArgumentException("The names must be given, none empty or repeated.", parameter);
        }
    }
}
