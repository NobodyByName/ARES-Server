using Ares.Common.Game.Loot;
using Ares.Common.GameData;
using Ares.Structs.Game.Inventory;
using Ares.Structs.Game.Loot;

namespace Ares.Raid.World.Loot;

/// <summary>
/// The items breaches give raiders with the skill for it. What a door or container can give is a list of the game data
/// (<see cref="BreachItemList"/>), from which each stack is drawn by weight.
/// </summary>
/// <param name="data">The game data.</param>
/// <param name="settings">How many stacks a breach draws, and where they go.</param>
/// <param name="seed">The raid's seed.</param>
public sealed class BreachItems(GameDataSet data, BreachItemSettings settings, int seed)
{
    // Turns the raid's seed into the seed of these draws, so they draw apart from the other loot.
    private const int SeedSalt = 0x42524348;

    private readonly Random _random = new(seed ^ SeedSalt);

    /// <summary>Where the items go.</summary>
    public BreachItemPlacement Placement => settings.Placement;

    /// <summary>Draws what one breach gives.</summary>
    /// <param name="list">The list to draw from.</param>
    /// <returns>The stacks.</returns>
    public IReadOnlyList<ContainerItem> Draw(BreachItemList list)
    {
        ArgumentNullException.ThrowIfNull(list);
        ContainerItem[] stacks = new ContainerItem[_random.Next(settings.Draws.Min, settings.Draws.Max + 1)];
        for (int index = 0; index < stacks.Length; index++)
        {
            BreachItem drawn = Pick(list.Items);
            stacks[index] = new ContainerItem(checked((ushort)data.Items.ByTechnicalName[drawn.Item].UsableIndex), Guid.NewGuid(), drawn.Amount, 1)
            {
                Source = ItemSource.PickupEnvironmentBreachGift,
            };
        }

        return stacks;
    }

    private BreachItem Pick(IReadOnlyList<BreachItem> items)
    {
        double roll = _random.NextDouble() * items.Sum(item => item.Weight);
        int picked = 0;
        while (picked < items.Count - 1 && roll >= items[picked].Weight)
        {
            roll -= items[picked].Weight;
            picked++;
        }

        return items[picked];
    }
}
