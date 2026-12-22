using Ares.Common.GameData;
using Ares.Raid.World.Inventory;
using Ares.Structs.Game.World;

namespace Ares.Raid.World.Actors;

/// <summary>Resolves the items an unlock interaction asks for to the items players carry, and takes them.</summary>
/// <param name="items">The item catalogue, which names the unlock items' classes.</param>
public sealed class UnlockKeys(ItemCatalog items)
{
    private readonly Dictionary<string, HashSet<ushort>> _byClass = (items ?? throw new ArgumentNullException(nameof(items))).All
        .GroupBy(item => item.ItemClass, StringComparer.Ordinal)
        .ToDictionary(group => group.Key, group => group.Select(item => checked((ushort)item.UsableIndex)).ToHashSet(), StringComparer.Ordinal);

    /// <summary>The keys of an unlock interaction.</summary>
    /// <param name="unlockItems">The items it asks for.</param>
    /// <param name="owner">What it unlocks, for errors.</param>
    /// <returns>The keys, in item order.</returns>
    /// <exception cref="WorldPreparationException">An item's class is not in the catalogue.</exception>
    public IReadOnlyList<DoorKey> Of(IEnumerable<DoorUnlockItem> unlockItems, string owner) => [.. unlockItems.Select(item => new DoorKey(
        _byClass.TryGetValue(item.ItemClass, out HashSet<ushort>? indexes)
            ? indexes
            : throw new WorldPreparationException($"{owner} asks for the unknown item class {item.ItemClass}"),
        item.Amount, item.Consume))];

    /// <summary>Whether an inventory holds every key.</summary>
    /// <param name="inventory">The player's inventory.</param>
    /// <param name="keys">The keys.</param>
    /// <returns>True when none is missing.</returns>
    public static bool Carried(RaidInventory inventory, IReadOnlyList<DoorKey> keys)
    {
        ArgumentNullException.ThrowIfNull(inventory);
        return keys.All(key => inventory.Carrying(key.AssetIndexes) >= key.Amount);
    }

    /// <summary>Takes the keys the unlock consumes.</summary>
    /// <param name="inventory">The player's inventory, which holds every key.</param>
    /// <param name="keys">The keys.</param>
    /// <returns>Whether the inventory changed.</returns>
    public static bool Consume(RaidInventory inventory, IReadOnlyList<DoorKey> keys)
    {
        ArgumentNullException.ThrowIfNull(inventory);
        return keys.Where(key => key.Consume).Aggregate(false, (taken, key) => inventory.Take(key.AssetIndexes, key.Amount) | taken);
    }
}
