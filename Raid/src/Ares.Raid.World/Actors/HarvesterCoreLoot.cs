using System.Collections.Immutable;
using Ares.Raid.World.Loot;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Inventory;
using Ares.Structs.Game.World;

namespace Ares.Raid.World.Actors;

/// <summary>A container in a Harvester's core as all clients see it.</summary>
/// <param name="Player">User id of the raider who searches it, or null.</param>
/// <param name="HoldStartsAt">Server world time their hold starts.</param>
/// <param name="Volume">How loud they search.</param>
/// <param name="OpenedAt">Server world time someone looked inside first, or null before.</param>
/// <param name="Sound">The sound it makes.</param>
public readonly record struct HarvesterCoreLootState(
    long? Player = null,
    double HoldStartsAt = 0,
    double Volume = 1,
    double? OpenedAt = null,
    ItemContainerSoundState Sound = ItemContainerSoundState.None)
{
    /// <summary>What a player sees of the search.</summary>
    /// <param name="coreOpen">Whether the core is open; nobody searches a closed one.</param>
    /// <param name="itemContainer">Id of the container among their containers while they have it open, else null.</param>
    /// <returns>The view.</returns>
    public LootView Search(bool coreOpen, int? itemContainer) =>
        itemContainer is not null ? new LootView(CurrentInteractionState.Ongoing, null, OpenedAt, itemContainer, Sound, Volume)
        : !coreOpen ? new LootView(CurrentInteractionState.Disabled, null, null, null)
        : new LootView(Player is not null ? CurrentInteractionState.Ongoing : OpenedAt is null ? CurrentInteractionState.Idle : CurrentInteractionState.SuccessIdle,
            Player is null ? null : HoldStartsAt, OpenedAt, null, Sound, Volume);
}

/// <summary>
/// What is in the core of the Harvester of one raid, shared by its connections. Once the core is open, anyone can search its
/// containers, each one player at a time, and what they leave inside stays.
/// </summary>
public sealed class HarvesterCoreLoot
{
    // Keeps what is drawn here apart from the raid's other draws.
    private const int Salt = 0x436F7265;

    private readonly ImmutableArray<HarvesterCoreContainer> _containers;
    private readonly HarvesterCoreLootState[] _states;
    private readonly IReadOnlyList<ContainerItem?>[] _items;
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
        _containers = containers;
        _open = open;
        _states = [.. containers.Select(_ => new HarvesterCoreLootState())];
        _items = [.. containers.Select(container => fill(container, container.Location, random))];
    }

    /// <summary>Number of containers.</summary>
    public int Count => _states.Length;

    /// <summary>Whether they can be searched.</summary>
    public bool Open => _open();

    /// <summary>A container's state.</summary>
    /// <param name="container">Container index.</param>
    /// <returns>The state.</returns>
    public HarvesterCoreLootState Get(int container) => _states[container];

    /// <summary>What the map says about a container.</summary>
    /// <param name="container">Container index.</param>
    /// <returns>The container.</returns>
    public HarvesterCoreContainer Design(int container) => _containers[container];

    /// <summary>What is in a container.</summary>
    /// <param name="container">Container index.</param>
    /// <returns>Its slots.</returns>
    public IReadOnlyList<ContainerItem?> Items(int container) => _items[container];

    /// <summary>A raider starts to search a container nobody else is at.</summary>
    /// <param name="container">Container index.</param>
    /// <param name="player">User id of the raider.</param>
    /// <param name="holdStartsAt">Server world time their hold starts.</param>
    /// <param name="volume">How loud they search.</param>
    /// <returns>False when they can't.</returns>
    public bool TrySearch(int container, long player, double holdStartsAt, double volume)
    {
        HarvesterCoreLootState state = _states[container];
        if (!Open || state.Player is not null)
        {
            return false;
        }

        _states[container] = state with { Player = player, HoldStartsAt = holdStartsAt, Volume = volume };
        return true;
    }

    /// <summary>The raider who searches a container looks inside.</summary>
    /// <param name="container">Container index.</param>
    /// <param name="world">Server world time.</param>
    public void LookInside(int container, double world) => _states[container] = _states[container] with { OpenedAt = _states[container].OpenedAt ?? world };

    /// <summary>Keeps what a raider left in a container.</summary>
    /// <param name="container">Container index.</param>
    /// <param name="items">Its slots.</param>
    public void Store(int container, IReadOnlyList<ContainerItem?> items) => _items[container] = items;

    /// <summary>Sets the sound a container makes while someone is at it.</summary>
    /// <param name="container">Container index.</param>
    /// <param name="sound">The sound.</param>
    public void SetSound(int container, ItemContainerSoundState sound)
    {
        if (_states[container].Player is not null)
        {
            _states[container] = _states[container] with { Sound = sound };
        }
    }

    /// <summary>A raider lets go of a container.</summary>
    /// <param name="container">Container index.</param>
    /// <param name="player">User id of the raider.</param>
    public void Release(int container, long player)
    {
        if (_states[container].Player == player)
        {
            _states[container] = new HarvesterCoreLootState(OpenedAt: _states[container].OpenedAt);
        }
    }

    /// <summary>A raider lets go of every container they are at.</summary>
    /// <param name="player">User id of the raider.</param>
    public void ReleaseAll(long player)
    {
        for (int container = 0; container < _states.Length; container++)
        {
            Release(container, player);
        }
    }
}
