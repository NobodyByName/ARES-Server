namespace Ares.Common.GameData;

/// <summary>Which maps of a game data directory a server loads, and how much of each.</summary>
/// <param name="Map">World name of the only map to load, or null for every map.</param>
/// <param name="Navigation">Whether to read the maps' navigation, which only a server that runs raids needs.</param>
public sealed record MapSelection(string? Map = null, bool Navigation = true)
{
    /// <summary>Every map, whole.</summary>
    public static MapSelection All { get; } = new();

    /// <summary>Every map without its navigation.</summary>
    public static MapSelection WithoutNavigation { get; } = new(Navigation: false);

    /// <summary>One map, whole.</summary>
    /// <param name="worldName">The map's world name.</param>
    /// <returns>The selection.</returns>
    public static MapSelection Only(string worldName) => new(worldName);

    /// <summary>Whether a map is loaded.</summary>
    /// <param name="worldName">The map's world name.</param>
    /// <returns>Whether it is.</returns>
    public bool Includes(string worldName) => Map is null || Map == worldName;
}
