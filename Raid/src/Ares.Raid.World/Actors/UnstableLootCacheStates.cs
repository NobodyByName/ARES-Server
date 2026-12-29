using Ares.Structs.Game.Inventory;
using Ares.Structs.Game.World;

namespace Ares.Raid.World.Actors;

/// <summary>An exploding raider cache (<c>AExplodingSimpleLootActivity</c>) as every client sees it.</summary>
/// <param name="Exploded">Whether the cache has exploded (<c>bExploded</c>).</param>
/// <param name="ServerExplosionTime">Server world time when the cache explodes (<c>ServerExplosionTime</c>).</param>
/// <param name="Container">What is inside and who is searching it.</param>
public readonly record struct UnstableLootCacheView(
    bool Exploded,
    double ServerExplosionTime,
    SharedContainerState Container)
{
    /// <summary>Whether raiders can still start searching this cache.</summary>
    public bool Searchable => !Exploded;
}

/// <summary>
/// The self-destructing raider caches of an Uncovered Caches raid (<c>AExplodingSimpleLootActivity</c>), shared by its
/// connections. Each cache receives its deterministic <c>ServerExplosionTime</c> drawn from
/// <see cref="ExplodingSimpleLootActivityDefaults"/> when the raid starts and explodes on its own when that time is reached,
/// whether or not anyone approaches or searches it.
/// </summary>
public sealed class UnstableLootCacheStates
{
    // Keeps explosion times drawn here apart from the raid's other random draws.
    private const int Salt = 0x43616368;

    private readonly Cache[] _caches;
    private readonly Queue<int> _detonated = [];

    /// <summary>Creates the cache states for one raid.</summary>
    /// <param name="defaults">Explosion time interval and safe-zone radius read from the activity Blueprints.</param>
    /// <param name="seed">The raid's seed.</param>
    /// <param name="startServerTime">Server world time when the caches start their timers.</param>
    /// <param name="contents">Initial items for each cache.</param>
    public UnstableLootCacheStates(
        ExplodingSimpleLootActivityDefaults defaults,
        int seed,
        double startServerTime,
        IReadOnlyList<IReadOnlyList<ContainerItem?>> contents)
    {
        ArgumentNullException.ThrowIfNull(contents);
        Defaults = defaults;
        Random random = new(seed ^ Salt);
        double span = defaults.ExplosionTimeMax - defaults.ExplosionTimeMin;
        _caches = [.. contents.Select(items => new Cache(items, startServerTime + defaults.ExplosionTimeMin + (random.NextDouble() * span)))];
    }

    /// <summary>The activity defaults governing these caches.</summary>
    public ExplodingSimpleLootActivityDefaults Defaults { get; }

    /// <summary>Whether a distance in centimetres lies inside the cache's safe zone.</summary>
    /// <param name="distanceCm">Distance from the cache in centimetres.</param>
    /// <returns>True when within <see cref="ExplodingSimpleLootActivityDefaults.ExplosionSafezoneRadius"/>.</returns>
    public bool IsInSafezone(double distanceCm) => distanceCm <= Defaults.ExplosionSafezoneRadius;

    /// <summary>A cache as it is now.</summary>
    /// <param name="cache">Cache index.</param>
    /// <returns>The view.</returns>
    public UnstableLootCacheView Get(int cache)
    {
        Cache entry = _caches[cache];
        return new UnstableLootCacheView(entry.Exploded, entry.ServerExplosionTime, entry.Container.State);
    }

    /// <summary>A raider starts to search a cache that has not exploded and nobody else is at.</summary>
    /// <param name="cache">Cache index.</param>
    /// <param name="player">User id of the raider.</param>
    /// <param name="holdStartsAt">Server world time their hold starts.</param>
    /// <param name="volume">How loud they search.</param>
    /// <returns>False when they cannot search it.</returns>
    public bool TrySearch(int cache, long player, double holdStartsAt, double volume)
    {
        Cache entry = _caches[cache];
        return !entry.Exploded && entry.Container.TrySearch(player, holdStartsAt, volume);
    }

    /// <summary>Whether a raider is searching a cache.</summary>
    /// <param name="cache">Cache index.</param>
    /// <param name="player">User id of the raider.</param>
    /// <returns>True while they are at it.</returns>
    public bool Searches(int cache, long player) => _caches[cache].Container.State.Player == player;

    /// <summary>A raider lets go of a cache. Its explosion timer keeps running unchanged.</summary>
    /// <param name="cache">Cache index.</param>
    /// <param name="player">User id of the raider.</param>
    public void Release(int cache, long player) => _caches[cache].Container.Release(player);

    /// <summary>Explodes every cache whose <see cref="UnstableLootCacheView.ServerExplosionTime"/> has been reached.</summary>
    /// <param name="world">Server world time.</param>
    public void Tick(double world)
    {
        for (int index = 0; index < _caches.Length; index++)
        {
            Cache entry = _caches[index];
            if (entry.Exploded || world < entry.ServerExplosionTime)
            {
                continue;
            }

            entry.Exploded = true;
            if (entry.Container.State.Player is { } raider)
            {
                entry.Container.Release(raider);
            }

            _detonated.Enqueue(index);
        }
    }

    /// <summary>Returns and clears the caches that have exploded since the last call.</summary>
    /// <returns>Exploded cache indices in order.</returns>
    public IReadOnlyList<int> TakeDetonations()
    {
        if (_detonated.Count == 0)
        {
            return [];
        }

        List<int> result = [.. _detonated];
        _detonated.Clear();
        return result;
    }

    private sealed class Cache(IReadOnlyList<ContainerItem?> items, double serverExplosionTime)
    {
        public SharedContainer Container { get; } = new(items);

        public double ServerExplosionTime { get; } = serverExplosionTime;

        public bool Exploded { get; set; }
    }
}
