using System.Collections.Concurrent;
using Ares.Common.Maps;
using Ares.Common.Testing;
using Ares.Raid.World;
using Ares.Raid.World.Collision;

namespace Ares.Raid.Tests;

/// <summary>
/// The extracted maps, each loaded once per test run and shared: reading a map's collision and building its search trees
/// takes far longer than most tests that need them. All of it is read-only, as raids share it too; what changes during a
/// raid is in each test's own <see cref="CollisionWorld"/> and <see cref="RaidWorld"/>. Read it only from a real-data test.
/// </summary>
internal static class RealMaps
{
    private static readonly ConcurrentDictionary<string, Lazy<CollisionTrees>> s_trees = new(StringComparer.Ordinal);
    private static readonly ConcurrentDictionary<string, Lazy<RaidGameData>> s_games = new(StringComparer.Ordinal);

    /// <summary>The raid rules of a map with the shipped content; skips the calling test when no directory is configured.</summary>
    /// <param name="map">The map's world name.</param>
    /// <returns>The rules.</returns>
    public static RaidGameData Game(string map)
    {
        _ = RealGameData.Require();
        return s_games.GetOrAdd(map, name => new Lazy<RaidGameData>(() => new RaidGameData(RealGameData.Data, RealGameData.Data.Map(name), ShippedContent.Value))).Value;
    }

    /// <summary>The static collision of a map.</summary>
    /// <param name="map">The map's world name.</param>
    /// <returns>The collision.</returns>
    public static MapCollision Collision(string map) => Trees(map).Map;

    /// <summary>The search trees over <see cref="Collision"/>.</summary>
    /// <param name="map">The map's world name.</param>
    /// <returns>The trees.</returns>
    public static CollisionTrees Trees(string map) => s_trees.GetOrAdd(map, name => new Lazy<CollisionTrees>(() => new CollisionTrees(
        MapCollisionLoader.Load(RealGameData.Directory, name, out string? problem) ?? throw new InvalidOperationException(problem)))).Value;

    /// <summary>The shared trees over a collision that came from <see cref="Collision"/>.</summary>
    /// <param name="collision">The collision.</param>
    /// <returns>The trees, or null for any other collision.</returns>
    public static CollisionTrees? SharedTrees(MapCollision collision) =>
        s_trees.Values.Where(trees => trees.IsValueCreated).Select(trees => trees.Value).FirstOrDefault(trees => ReferenceEquals(trees.Map, collision));
}
