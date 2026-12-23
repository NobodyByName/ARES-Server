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

    // How long each reveal takes in the container opened last.
    private ItemRevealTime _revealTime = ItemRevealTime.Default;

    // The set as the client sees it.
    private PendulumVariable EncodeContainers(uint mutation, uint? dirtyCount = null) => _worldContainerId is { } id && OpenLoot is { } open
        ? ItemContainerState.Encode([.. Containers.Select(container => container.Id == open ? container with { Id = id } : container)], mutation, id, _revealTime, dirtyCount)
        : ItemContainerState.Encode(Containers, mutation, OpenLoot, _revealTime, dirtyCount);

    // A client's request with the container ids of this set.
    private InventoryCommand Resolve(InventoryCommand command)
    {
        if (_worldContainerId is not { } id || OpenLoot is not { } open)
        {
            return command;
        }

        return command with { From = Slot(command.From), To = Slot(command.To), Target = Handle(command.Target) };

        ItemContainerSlot Slot(ItemContainerSlot slot) => slot with { Parent = Handle(slot.Parent) };

        ItemContainerHandle Handle(ItemContainerHandle handle) => handle.Id == id ? handle with { Id = open }
            : handle.Id == open ? handle with { Id = NoContainer }
            : handle;
    }
}
