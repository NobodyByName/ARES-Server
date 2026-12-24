using Ares.Common.GameData;
using Ares.Raid.World.Loot;
using Ares.Structs.Game.World;
using Ares.Structs.Net.GameplayTags;

namespace Ares.Raid.World.Actors;

/// <summary>
/// The objects raiders can carry that stand on a map when the raid starts. Their spawners work like those of free-standing
/// loot (<see cref="DynamicLootRuns"/>): some run in every raid, the groups of the round pick the others, and only those
/// of the active data layers place anything.
/// </summary>
public static class CarryableSpawns
{
    // Salt of the random generator, so it differs from the raid's other draws of the same seed.
    private const int PickSalt = 0x43415252;

    // Objects a spawner places when it does not say how many (RandomActorCount).
    private const int DefaultCount = 1;

    /// <summary>What the spawners of a map place in a raid. The same seed gives the same objects.</summary>
    /// <param name="map">The map's data.</param>
    /// <param name="round">The content query of the raid's round.</param>
    /// <param name="activeDataLayers">Names of the raid's active data layers.</param>
    /// <param name="seed">The raid's seed.</param>
    /// <param name="volumes">Finds the places of objects that spawners put in volumes; null places none there.</param>
    /// <returns>The objects' classes and places.</returns>
    public static IReadOnlyList<DynamicLootPlacement> Pick(MapData map, GameplayTagQuery round, IReadOnlyCollection<string> activeDataLayers, int seed, LootVolumePlacer? volumes)
    {
        ArgumentNullException.ThrowIfNull(map);
        ArgumentNullException.ThrowIfNull(activeDataLayers);
        Random random = new(seed ^ PickSalt);
        IEnumerable<DynamicLootSpawner> atStart = map.CarryableSpawners.Where(spawner => spawner.RunsAtStart);
        List<DynamicLootPlacement> placements = [];
        foreach (DynamicLootSpawner spawner in atStart.Concat(DynamicLootRuns.Pick(map.CarryableGroups, round, random)).Distinct())
        {
            if (spawner.DataLayer is null || activeDataLayers.Contains(spawner.DataLayer))
            {
                placements.AddRange(DynamicLootRuns.Run(spawner, round, DefaultCount, volumes, random, out _));
            }
        }

        return placements;
    }
}
