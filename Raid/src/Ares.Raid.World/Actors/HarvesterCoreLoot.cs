using System.Collections.Immutable;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Inventory;
using Ares.Structs.Game.World;

namespace Ares.Raid.World.Actors;

/// <summary>
/// What is in the core of the Harvester of one raid, shared by its connections. Once the core is open, anyone can search its
/// containers, each one player at a time, and what they leave inside stays.
/// </summary>
public sealed class HarvesterCoreLoot
{
    // Keeps what is drawn here apart from the raid's other draws.
    private const int Salt = 0x436F7265;

    private readonly ImmutableArray<HarvesterCoreContainer> _designs;
    private readonly SharedContainer[] _containers;
    private readonly Func<bool> _open;

    /// <summary>What is in the core at the start of a raid.</summary>
    /// <param name="containers">Its containers.</param>
    /// <param name="seed">The raid's seed.</param>
    /// <param name="fill">Draws what is in a container at a place.</param>
    /// <param name="open">Whether the core is open now.</param>
    public HarvesterCoreLoot(ImmutableArray<HarvesterCoreContainer> containers, int seed, Func<HarvesterCoreContainer, Vector3D, Random, IReadOnlyList<ContainerItem?>> fill, Func<bool> open)
    {
        ArgumentNullException.ThrowIfNull(fill);
        Random random = new(seed ^ Salt);
        _designs = containers;
        _open = open;
        _containers = [.. containers.Select(container => new SharedContainer(fill(container, container.Location, random)))];
    }

    /// <summary>Whether they can be searched.</summary>
    public bool Open => _open();

    /// <summary>A container's state.</summary>
    /// <param name="container">Container index.</param>
    /// <returns>The state.</returns>
    public SharedContainerState Get(int container) => _containers[container].State;

    /// <summary>What the map says about a container.</summary>
    /// <param name="container">Container index.</param>
    /// <returns>The container.</returns>
    public HarvesterCoreContainer Design(int container) => _designs[container];

    /// <summary>What is in a container.</summary>
    /// <param name="container">Container index.</param>
    /// <returns>Its slots.</returns>
    public IReadOnlyList<ContainerItem?> Items(int container) => _containers[container].Items;

    /// <summary>A raider starts to search a container nobody else is at.</summary>
    /// <param name="container">Container index.</param>
    /// <param name="player">User id of the raider.</param>
    /// <param name="holdStartsAt">Server world time their hold starts.</param>
    /// <param name="volume">How loud they search.</param>
    /// <returns>False when they can't.</returns>
    public bool TrySearch(int container, long player, double holdStartsAt, double volume) => Open && _containers[container].TrySearch(player, holdStartsAt, volume);

    /// <summary>The raider who searches a container looks inside.</summary>
    /// <param name="container">Container index.</param>
    /// <param name="world">Server world time.</param>
    public void LookInside(int container, double world) => _containers[container].LookInside(world);

    /// <summary>Keeps what a raider left in a container.</summary>
    /// <param name="container">Container index.</param>
    /// <param name="items">Its slots.</param>
    public void Store(int container, IReadOnlyList<ContainerItem?> items) => _containers[container].Store(items);

    /// <summary>Sets the sound a container makes while someone is at it.</summary>
    /// <param name="container">Container index.</param>
    /// <param name="sound">The sound.</param>
    public void SetSound(int container, ItemContainerSoundState sound) => _containers[container].SetSound(sound);

    /// <summary>A raider lets go of a container.</summary>
    /// <param name="container">Container index.</param>
    /// <param name="player">User id of the raider.</param>
    public void Release(int container, long player) => _containers[container].Release(player);

    /// <summary>A raider lets go of every container they are at.</summary>
    /// <param name="player">User id of the raider.</param>
    public void ReleaseAll(long player) => Array.ForEach(_containers, container => container.Release(player));
}
