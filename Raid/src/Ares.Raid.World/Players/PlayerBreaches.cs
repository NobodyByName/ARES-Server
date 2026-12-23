using Ares.Common.Game.Loot;
using Ares.Structs.Game;
using Ares.Structs.Game.Inventory;
using Ares.Structs.Game.Loot;

namespace Ares.Raid.World.Players;

/// <summary>What a finished breach gives the raider who made it.</summary>
internal static class PlayerBreaches
{
    /// <summary>Gives a raider with the skill for it the items of a breach.</summary>
    /// <param name="player">The player's channels.</param>
    /// <param name="list">The items the door or container gives, or null for none.</param>
    /// <param name="now">Raid clock.</param>
    public static void GiveItems(IPlayerChannelsContext player, BreachItemList? list, double now)
    {
        if (list is null || !player.Member.Skills.Has(GameNames.SkillTags.BreachGeneratesResources))
        {
            return;
        }

        RaidWorld raid = player.Raid;
        foreach (ContainerItem stack in raid.BreachItems.Draw(list))
        {
            int carried = raid.BreachItems.Placement == BreachItemPlacement.Backpack ? player.Member.Inventory.PickUp(stack) : 0;
            if (carried < stack.Amount)
            {
                raid.Pickups.Spawn(player.Member.Id, stack with { Amount = stack.Amount - carried }, PlayerPickups.Release(player), raid.WorldSeconds(now));
            }
        }
    }
}
