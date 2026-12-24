using Ares.Structs.Game.Inventory;

namespace Ares.Raid.World.Inventory;

/// <summary>What an extraction makes of the items it brings home.</summary>
public sealed partial class RaidInventory
{
    // What a slot's stack comes home as. Items that are only good for their raid come home as others, new ones, of which one
    // stack takes the old one's place; the rest of them, if any, joins what still needs a place. So do all of them when the
    // slot does not take the new item, and the slot stays empty (null): Host refuses an item in a slot that is not for it, and
    // with it everything else the player brings home.
    private ContainerItem? Extracted(ContainerItem item, int container, int slot, Dictionary<ushort, int> unplaced)
    {
        if (Items.OnExtraction(item) is not { } made)
        {
            return item;
        }

        ContainerItem stack = new(made.Index, Guid.NewGuid(), Math.Min(made.Amount, Items.MaxAmounts[made.Index]), 1);
        bool fits = Allows(new ItemContainerSlot(new ItemContainerHandle(container, 0), checked((ushort)slot)), stack);
        int rest = fits ? made.Amount - stack.Amount : made.Amount;
        if (rest > 0)
        {
            unplaced[made.Index] = unplaced.GetValueOrDefault(made.Index) + rest;
        }

        return fits ? stack : null;
    }
}
