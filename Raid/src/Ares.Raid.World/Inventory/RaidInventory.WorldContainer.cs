using Ares.Structs.Game.Inventory;
using Ares.Structs.Game.Pendulum;

namespace Ares.Raid.World.Inventory;

/// <summary>
/// The id clients know the open world container by. Its place in the set is its id, except for a container the world names
/// itself (a destroyed ARC's): the client is told that id, and its requests on it come back with it.
/// </summary>
public sealed partial class RaidInventory
{
    // An id no container has.
    private const int NoContainer = -1;

    private int? _worldContainerId;

    // Whether the open container takes no items.
    private bool _takeOnly;

    // How long each reveal takes in the container opened last.
    private ItemRevealTime _revealTime = ItemRevealTime.Default;

    /// <summary>
    /// Whether a world container can open now: only one is open at a time, and the client needs room for its slots and the
    /// mod slots of its weapons and armor. A player with very many weapons has to drop some first.
    /// </summary>
    /// <param name="items">The container's slots.</param>
    /// <returns>Whether <see cref="OpenWorldContainer"/> opens it.</returns>
    public bool CanOpen(IReadOnlyList<ContainerItem?> items)
    {
        ArgumentNullException.ThrowIfNull(items);
        return OpenLoot is null && ItemContainerState.Fit(WithWorldContainer(items).Containers);
    }

    /// <summary>How many of a world container's slots there is room for now, from its first one (see <see cref="CanOpen"/>).</summary>
    /// <param name="items">The container's slots.</param>
    /// <returns>The number of slots; 0 while another container is open.</returns>
    public int RoomFor(IReadOnlyList<ContainerItem?> items)
    {
        ArgumentNullException.ThrowIfNull(items);
        int slots = items.Count;
        while (slots > 0 && !CanOpen([.. items.Take(slots)]))
        {
            slots--;
        }

        return slots;
    }

    // The set with a world container, and how many of its containers were there before. When it would not fit, the empty mod
    // containers, such as those of dropped weapons, make room: those at the end of the set go, any other holds the mods of
    // an item in the world container.
    private (List<ItemContainerState> Containers, int Kept) WithWorldContainer(IReadOnlyList<ContainerItem?> items)
    {
        List<int> free = FreeModContainers(Containers);
        List<ItemContainerState> whole = Joined(Containers.Count, crowded: false);
        if (ItemContainerState.Fit(whole))
        {
            return (whole, Containers.Count);
        }

        int inUse = CountInUse(Containers, free);
        return (Joined(inUse, crowded: true), inUse);

        // Its weapons and armor items get their mod containers before it, so it stays the last container.
        List<ItemContainerState> Joined(int kept, bool crowded)
        {
            List<ItemContainerState> containers = [.. Containers.Take(kept)];
            List<int> reusable = [.. free.Where(id => id < kept)];
            ContainerItem?[] slots = [.. items.Select(item => item is null ? null : WithModContainer(item, containers, reusable, crowded))];
            containers.Add(new ItemContainerState(containers.Count, Array.AsReadOnly(slots)) { Flags = InventoryBlackboard.LootContainerFlags });
            return containers;
        }
    }

    // The set as the client sees it.
    private PendulumVariable EncodeContainers(uint mutation, uint? dirtyCount = null) => _worldContainerId is { } id && OpenLoot is { } open
        ? ItemContainerState.Encode([.. Containers.Select(container => container.Id == open ? container with { Id = id } : container)], mutation, id, _revealTime, dirtyCount)
        : ItemContainerState.Encode(Containers, mutation, OpenLoot, _revealTime, dirtyCount);

    // A client's request with the container ids of this set.
    private InventoryCommand Resolve(InventoryCommand command) =>
        command with { From = Resolve(command.From), To = Resolve(command.To), Target = Resolve(command.Target) };

    // A slot a client names, with the container ids of this set.
    private ItemContainerSlot Resolve(ItemContainerSlot slot) => slot with { Parent = Resolve(slot.Parent) };

    private ItemContainerHandle Resolve(ItemContainerHandle handle) => _worldContainerId is not { } id || OpenLoot is not { } open ? handle
        : handle.Id == id ? handle with { Id = open }
        : handle.Id == open ? handle with { Id = NoContainer }
        : handle;
}
