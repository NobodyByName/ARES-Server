using Ares.Raid.World.Inventory;
using Ares.Structs.Game.Inventory;

namespace Ares.Raid.World.Loot;

/// <summary>Turns the stacks drawn for something raiders search into the slots of its item container.</summary>
internal static class LootSlots
{
    /// <summary>
    /// The slots: the stacks from the first slot on, or one placeholder rubber duck when there are none. The items come from
    /// a loot box (<see cref="ItemSource.PickupLootBox"/>) and keep that source wherever they go.
    /// </summary>
    /// <param name="stacks">The drawn stacks.</param>
    /// <param name="slotCount">Number of slots.</param>
    /// <param name="raidItems">The raid's items.</param>
    /// <returns>The slots.</returns>
    public static IReadOnlyList<ContainerItem?> Of(IReadOnlyList<LootStack> stacks, int slotCount, RaidItems raidItems)
    {
        ContainerItem?[] slots = new ContainerItem?[slotCount];
        if (stacks.Count == 0)
        {
            slots[0] = new ContainerItem(raidItems.RubberDuckIndex, Guid.NewGuid(), 1, 1) { Source = ItemSource.PickupLootBox };
        }

        for (int slot = 0; slot < stacks.Count && slot < slots.Length; slot++)
        {
            ushort asset = checked((ushort)stacks[slot].Item.UsableIndex);
            slots[slot] = new ContainerItem(asset, Guid.NewGuid(), stacks[slot].Amount, stacks[slot].Durability)
            {
                Quality = raidItems.LowestQuality(asset),
                Source = ItemSource.PickupLootBox,
            };
        }

        return Array.AsReadOnly(slots);
    }
}
