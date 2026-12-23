using System.Collections.Immutable;
using Ares.Structs.Game.World;

namespace Ares.Raid.World.Actors;

/// <summary>The doors of an entrance of the Hidden Bunker, by their index in the map's doors.</summary>
/// <param name="Main">The main door.</param>
/// <param name="Secondary">The doors that open with it.</param>
/// <param name="Entrance">How it opens.</param>
public sealed record BunkerDoors(int Main, ImmutableArray<int> Secondary, BunkerEntrance Entrance)
{
    /// <summary>The entrances of the bunker among a map's doors.</summary>
    /// <param name="placements">The doors, by index.</param>
    /// <returns>The entrances.</returns>
    public static IEnumerable<BunkerDoors> All(IReadOnlyList<DoorPlacement> placements)
    {
        ArgumentNullException.ThrowIfNull(placements);
        for (int index = 0; index < placements.Count; index++)
        {
            if (placements[index] is { Bunker: { } entrance, Cell: var cell })
            {
                yield return new BunkerDoors(index,
                    [.. Enumerable.Range(0, placements.Count).Where(other => placements[other].Cell == cell && entrance.SecondaryDoors.Contains(placements[other].Actor))], entrance);
            }
        }
    }
}
