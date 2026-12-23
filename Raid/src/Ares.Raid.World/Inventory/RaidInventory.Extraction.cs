using Ares.Structs.Game.Inventory;

namespace Ares.Raid.World.Inventory;

/// <summary>What an extraction makes of the items it brings home.</summary>
public sealed partial class RaidInventory
{
    // The item a stack comes home as. Items that are only good for their raid come home as others, new ones, of which one stack
    // takes the old one's place; the rest of them, if any, joins what still needs a place.
    private ContainerItem Extracted(ContainerItem item, Dictionary<ushort, int> unplaced)
    {
        if (Items.OnExtraction(item) is not { } made)
        {
            return item;
        }

        int amount = Math.Min(made.Amount, Items.MaxAmounts[made.Index]);
        if (made.Amount > amount)
        {
            unplaced[made.Index] = unplaced.GetValueOrDefault(made.Index) + made.Amount - amount;
        }

        return new ContainerItem(made.Index, Guid.NewGuid(), amount, 1);
    }
}
