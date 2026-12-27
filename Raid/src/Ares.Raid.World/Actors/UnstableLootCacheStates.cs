using Ares.Structs.Game.Inventory;
using Ares.Structs.Game.World;

namespace Ares.Raid.World.Actors;

/// <summary>Timing parameters of an unstable loot cache (<c>AUnstableLootContainer</c>).</summary>
/// <param name="TickingDurationMin">Minimum seconds spent ticking before fusing starts.</param>
/// <param name="TickingDurationMax">Maximum seconds spent ticking before fusing starts.</param>
/// <param name="FusingDuration">Seconds spent fusing before detonation.</param>
public readonly record struct UnstableLootCacheTiming(double TickingDurationMin, double TickingDurationMax, double FusingDuration);

/// <summary>An unstable loot cache as every client sees it.</summary>
/// <param name="State">Lifecycle state of the cache.</param>
/// <param name="TickingEndServerTime">Server world time when ticking ends and fusing begins; 0 while armed.</param>
/// <param name="FusingEndServerTime">Server world time when fusing ends and the cache detonates; 0 before fusing.</param>
/// <param name="Container">What is inside and who is searching it.</param>
public readonly record struct UnstableLootCacheView(
    UnstableLootContainerState State,
    double TickingEndServerTime,
    double FusingEndServerTime,
    SharedContainerState Container)
{
    /// <summary>Whether raiders can still start searching this cache.</summary>
    public bool Searchable => State != UnstableLootContainerState.Detonated;
}

/// <summary>
/// The self-destructing raider caches of an Uncovered Caches raid, shared by its connections.
/// A cache starts <see cref="UnstableLootContainerState.Armed"/>, begins <see cref="UnstableLootContainerState.Ticking"/>
/// when first triggered or searched, advances to <see cref="UnstableLootContainerState.Fusing"/> when the ticking timer
/// expires, and ends in <see cref="UnstableLootContainerState.Detonated"/> even if the raider leaves.
/// </summary>
public sealed class UnstableLootCacheStates
{
    // Keeps ticking durations drawn here apart from the raid's other random draws.
    private const int Salt = 0x43616368;

    private readonly Cache[] _caches;
    private readonly Queue<int> _detonated = [];

    /// <summary>Creates the cache states for one raid.</summary>
    /// <param name="timing">Ticking and fusing durations.</param>
    /// <param name="seed">The raid's seed.</param>
    /// <param name="contents">Initial items for each cache.</param>
    public UnstableLootCacheStates(UnstableLootCacheTiming timing, int seed, IReadOnlyList<IReadOnlyList<ContainerItem?>> contents)
    {
        ArgumentNullException.ThrowIfNull(contents);
        Timing = timing;
        Random random = new(seed ^ Salt);
        double span = timing.TickingDurationMax - timing.TickingDurationMin;
        _caches = [.. contents.Select(items => new Cache(items, timing.TickingDurationMin + (random.NextDouble() * span)))];
    }

    /// <summary>Timing parameters shared by these caches.</summary>
    public UnstableLootCacheTiming Timing { get; }

    /// <summary>Number of caches.</summary>
    public int Count => _caches.Length;

    /// <summary>A cache as it is now.</summary>
    /// <param name="cache">Cache index.</param>
    /// <returns>The view.</returns>
    public UnstableLootCacheView Get(int cache)
    {
        Cache entry = _caches[cache];
        return new UnstableLootCacheView(entry.State, entry.TickingEndServerTime, entry.FusingEndServerTime, entry.Container.State);
    }

    /// <summary>What is inside a cache.</summary>
    /// <param name="cache">Cache index.</param>
    /// <returns>Its slots.</returns>
    public IReadOnlyList<ContainerItem?> Items(int cache) => _caches[cache].Container.Items;

    /// <summary>Starts the ticking countdown on an armed cache (for example when a raider enters proximity).</summary>
    /// <param name="cache">Cache index.</param>
    /// <param name="world">Server world time.</param>
    /// <returns>True when the cache transitioned from armed to ticking.</returns>
    public bool TryTrigger(int cache, double world)
    {
        Cache entry = _caches[cache];
        if (entry.State != UnstableLootContainerState.Armed)
        {
            return false;
        }

        entry.State = UnstableLootContainerState.Ticking;
        entry.TickingEndServerTime = world + entry.TickingDuration;
        return true;
    }

    /// <summary>A raider starts to search a cache that has not detonated and nobody else is at.</summary>
    /// <param name="cache">Cache index.</param>
    /// <param name="player">User id of the raider.</param>
    /// <param name="holdStartsAt">Server world time their hold starts.</param>
    /// <param name="volume">How loud they search.</param>
    /// <returns>False when they cannot search it.</returns>
    public bool TrySearch(int cache, long player, double holdStartsAt, double volume)
    {
        Cache entry = _caches[cache];
        if (entry.State == UnstableLootContainerState.Detonated || !entry.Container.TrySearch(player, holdStartsAt, volume))
        {
            return false;
        }

        TryTrigger(cache, holdStartsAt);
        return true;
    }

    /// <summary>Whether a raider is searching a cache.</summary>
    /// <param name="cache">Cache index.</param>
    /// <param name="player">User id of the raider.</param>
    /// <returns>True while they are at it.</returns>
    public bool Searches(int cache, long player) => _caches[cache].Container.State.Player == player;

    /// <summary>The raider who is at a cache looks inside.</summary>
    /// <param name="cache">Cache index.</param>
    /// <param name="world">Server world time.</param>
    public void LookInside(int cache, double world) => _caches[cache].Container.LookInside(world);

    /// <summary>Keeps what a raider left inside a cache.</summary>
    /// <param name="cache">Cache index.</param>
    /// <param name="items">Its slots.</param>
    public void Store(int cache, IReadOnlyList<ContainerItem?> items) => _caches[cache].Container.Store(items);

    /// <summary>A raider lets go of a cache. The countdown keeps running.</summary>
    /// <param name="cache">Cache index.</param>
    /// <param name="player">User id of the raider.</param>
    public void Release(int cache, long player) => _caches[cache].Container.Release(player);

    /// <summary>Advances every ticking or fusing cache to the given server world time.</summary>
    /// <param name="world">Server world time.</param>
    public void Tick(double world)
    {
        for (int index = 0; index < _caches.Length; index++)
        {
            Cache entry = _caches[index];
            if (entry.State == UnstableLootContainerState.Ticking && world >= entry.TickingEndServerTime)
            {
                entry.State = UnstableLootContainerState.Fusing;
                entry.FusingEndServerTime = entry.TickingEndServerTime + Timing.FusingDuration;
            }

            if (entry.State == UnstableLootContainerState.Fusing && world >= entry.FusingEndServerTime)
            {
                entry.State = UnstableLootContainerState.Detonated;
                if (entry.Container.State.Player is long raider)
                {
                    entry.Container.Release(raider);
                }

                _detonated.Enqueue(index);
            }
        }
    }

    /// <summary>Returns and clears the caches that have detonated since the last call.</summary>
    /// <returns>Detonated cache indices in order.</returns>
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

    private sealed class Cache(IReadOnlyList<ContainerItem?> items, double tickingDuration)
    {
        public SharedContainer Container { get; } = new(items);

        public double TickingDuration { get; } = tickingDuration;

        public UnstableLootContainerState State { get; set; } = UnstableLootContainerState.Armed;

        public double TickingEndServerTime { get; set; }

        public double FusingEndServerTime { get; set; }
    }
}
