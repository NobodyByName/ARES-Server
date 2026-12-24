using Ares.Common.GameData;
using Ares.Common.Maps;

namespace Ares.Raid.World.Collision;

/// <summary>Loads a map's collision from the operator's game data directory.</summary>
public static class MapCollisionLoader
{
    /// <summary>
    /// Reads the collision file of a map, or explains why there is none. Raids run without collision when it is
    /// missing or damaged, so those problems are returned instead of thrown. A file another ARES version wrote is no such
    /// problem: every raid would quietly lose its walls after an update.
    /// </summary>
    /// <param name="directory">The configured game data directory, or null when none is configured.</param>
    /// <param name="mapName">The map's world name; the file's path (<see cref="GameDataFiles.CollisionPath"/>) is derived from it.</param>
    /// <param name="problem">Why no collision was loaded, or null when it was.</param>
    /// <returns>The map's collision, or null.</returns>
    /// <exception cref="GameDataException">The file has the format of another ARES version.</exception>
    public static MapCollision? Load(string? directory, string mapName, out string? problem)
    {
        if (directory is null)
        {
            problem = "game-data-dir is not set; raids run without map collision. Write the game data with ARES-GameDataExtract and set game-data-dir.";
            return null;
        }

        string fullDirectory = Path.GetFullPath(directory);
        if (Directory.Exists(fullDirectory))
        {
            return Read(Path.Combine(fullDirectory, GameDataFiles.CollisionPath(mapName)), "raids run without map collision", out problem);
        }

        problem = $"Game data directory not found: {fullDirectory}; raids run without map collision.";
        return null;
    }

    /// <summary>Reads the shapes of what comes down during raids (<see cref="Arrival"/>), or explains why there are none, as <see cref="Load"/> does.</summary>
    /// <param name="directory">The game data directory.</param>
    /// <param name="problem">Why none were loaded, or null when they were.</param>
    /// <returns>The shapes, a cell for each package, or null.</returns>
    /// <exception cref="GameDataException">The file has the format of another ARES version.</exception>
    public static MapCollision? LoadArrivals(string directory, out string? problem) =>
        Read(Path.Combine(Path.GetFullPath(directory), GameDataFiles.ArrivalCollision), "nothing collides with what lands during a raid", out problem);

    /// <summary>Says that the shapes of what comes down lack those of the raid's Frigate, as in game data from an earlier version of ARES.</summary>
    /// <param name="arrivals">The shapes (<see cref="LoadArrivals"/>).</param>
    /// <param name="ship">Package of the ship's level, or null for a raid without a Frigate.</param>
    /// <returns>The problem, or null when there is none.</returns>
    public static string? MissingShip(MapCollision arrivals, string? ship)
    {
        ArgumentNullException.ThrowIfNull(arrivals);
        return ship is null || arrivals.Cells.Any(cell => cell.PackageName == ship)
            ? null
            : $"{GameDataFiles.ArrivalCollision} holds no shapes of the Frigate ({ship}); shots and ARCs pass through it. Run ARES-GameDataExtract again, the one of this version.";
    }

    private static MapCollision? Read(string path, string consequence, out string? problem)
    {
        if (!File.Exists(path))
        {
            problem = $"Collision file not found: {path}; {consequence}. Write it with ARES-GameDataExtract.";
            return null;
        }

        try
        {
            using FileStream stream = File.OpenRead(path);
            MapCollision map = MapCollisionFile.Read(stream);
            problem = null;
            return map;
        }
        catch (MapCollisionFormatException error) when (error.Error == MapCollisionFileError.UnsupportedFormatVersion)
        {
            throw new GameDataException($"Collision file {path} was written by another ARES version: {error.Message} Run ARES-GameDataExtract again, the one of this version.", error);
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException)
        {
            problem = $"Collision file {path} cannot be used: {error.Message} So {consequence}.";
            return null;
        }
    }
}
