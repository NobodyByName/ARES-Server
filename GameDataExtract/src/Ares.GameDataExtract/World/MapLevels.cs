using System.Collections.Immutable;
using Ares.Common.Maps;
using Ares.GameDataExtract.Cells;
using Ares.GameDataExtract.Packages;
using Ares.Structs.Game.World;

namespace Ares.GameDataExtract.World;

/// <summary>The levels a map is made of, which the readers of its tables go through.</summary>
/// <param name="Persistent">The map package: its persistent level.</param>
/// <param name="StreamingCells">The map's generated cell packages, in ordinal order.</param>
/// <param name="DataLayers">The map's data layers, ordered by name.</param>
/// <param name="Placed">The levels the persistent level places as a whole. Only some tables list what they hold.</param>
/// <param name="Cells">The levels every table is read from: the persistent level first, then the others with their data layers.</param>
internal sealed record MapLevels(
    CookedPackage Persistent,
    ImmutableArray<string> StreamingCells,
    ImmutableArray<DataLayer> DataLayers,
    ImmutableArray<LevelInstance> Placed,
    ImmutableArray<MapCell> Cells)
{
    /// <summary>The map package's name.</summary>
    public string MapPackage => Persistent.Name;

    /// <summary>The map's name: the last segment of its package.</summary>
    public string MapName => MapPackage[(MapPackage.LastIndexOf('/') + 1)..];

    /// <summary>The packages of the levels every table is read from, the map package first.</summary>
    public IEnumerable<string> Packages => Cells.Select(cell => cell.PackageName);

    /// <summary>The levels of the World Partition map <paramref name="mapPackage"/> with the generated cells <paramref name="streamingCells"/>.</summary>
    /// <param name="packages">The game's packages.</param>
    /// <param name="mapPackage">The map package.</param>
    /// <param name="streamingCells">The map's generated cell packages, in ordinal order.</param>
    /// <exception cref="InvalidDataException">The map is not in the game archives, or its data layers, its cells or the levels it places do not decode.</exception>
    public static MapLevels Read(PackageCache packages, string mapPackage, IReadOnlyList<string> streamingCells)
    {
        CookedPackage persistent = packages.Load(mapPackage) ?? throw new InvalidDataException($"The map package {mapPackage} is not in the game archives");
        ImmutableArray<DataLayer> dataLayers = DataLayerReader.Read(packages, persistent);
        return new MapLevels(persistent, [.. streamingCells], dataLayers, PlacedLevelReader.Read(packages, persistent),
            [.. MapCellReader.ReadCells(persistent, [mapPackage, .. streamingCells], dataLayers)]);
    }
}
