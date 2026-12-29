using Ares.Common.Game.Inventory;
using Ares.Raid.World.Inventory;
using Ares.Structs.Backend.Progression;
using Ares.Structs.Game.Inventory;

namespace Ares.Raid.Tests.World;

/// <summary>Where a picked-up item goes: the client counts all of these places as room before a pickup flies to its character.</summary>
public sealed class PickUpPlacesTests
{
    private const string Bandage = "DA_Item_HealingHoT_Small";
    private const string Mushroom = "DA_Item_Consumable_Mushroom";

    [Fact]
    public void A_quick_use_item_goes_into_the_quick_slots_first_and_then_into_the_backpack()
    {
        RaidInventory inventory = Empty();
        ContainerItem first = Item(Bandage);
        Assert.Equal(first.Amount, inventory.PickUp(first));
        Assert.Equal(first, inventory.Containers[inventory.Belt].Items[0]);

        int belt = inventory.Containers[inventory.Belt].Items.Count;
        for (int slot = 1; slot < belt; slot++)
        {
            Assert.Equal(first.Amount, inventory.PickUp(Item(Bandage)));
        }

        Assert.DoesNotContain(null, inventory.Containers[inventory.Belt].Items);
        Assert.All(inventory.Containers[inventory.Backpack].Items, Assert.Null);
        ContainerItem next = Item(Bandage);
        Assert.Equal(next.Amount, inventory.PickUp(next));
        Assert.Equal(next, inventory.Containers[inventory.Backpack].Items[0]);
    }

    [Theory]
    [InlineData(Mushroom)]
    [InlineData(ItemTechnicalNames.RubberDuck)]
    public void Improvised_items_and_loot_go_into_the_backpack_first(string name)
    {
        RaidInventory inventory = Empty();
        ContainerItem item = Item(name);
        Assert.Equal(item.Amount, inventory.PickUp(item));
        Assert.Equal(item, inventory.Containers[inventory.Backpack].Items[0]);
    }

    [Fact]
    public void Guns_and_a_shield_go_into_the_loadout_while_it_has_room()
    {
        RaidInventory inventory = Empty();
        ContainerItem[] found = [Item(ItemTechnicalNames.FerroI), Item(ItemTechnicalNames.FerroI), Item(ItemTechnicalNames.FerroI), Item(ItemTechnicalNames.LightShield), Item(ItemTechnicalNames.LightShield)];
        Assert.All(found, item => Assert.Equal(1, inventory.PickUp(item)));
        IReadOnlyList<ContainerItem?> loadout = inventory.Containers[inventory.Loadout].Items;
        Assert.Equal([found[0].Id, found[1].Id, found[3].Id],
            new[] { InventoryBlackboard.Firearm1Slot, InventoryBlackboard.Firearm2Slot, InventoryBlackboard.ArmorSlot }.Select(slot => loadout[slot]!.Id));
        Assert.Equal([found[2].Id, found[4].Id], inventory.Containers[inventory.Backpack].Items.OfType<ContainerItem>().Select(item => item.Id));
    }

    /// <summary>What the client lets fly to the character fits: with one slot left, an item goes in whenever the slot takes it.</summary>
    [Theory]
    [InlineData(Bandage, nameof(RaidInventory.Backpack), nameof(RaidInventory.Belt))]
    [InlineData(ItemTechnicalNames.RubberDuck, nameof(RaidInventory.Backpack), nameof(RaidInventory.SafePouch))]
    [InlineData(ItemTechnicalNames.FerroI, nameof(RaidInventory.Backpack), nameof(RaidInventory.Loadout))]
    [InlineData(ItemTechnicalNames.LightShield, nameof(RaidInventory.Backpack), nameof(RaidInventory.Loadout))]
    public void The_last_free_slot_is_used_wherever_it_is(string name, params string[] places)
    {
        HashSet<int> used = [];
        foreach (Func<RaidInventory, int> place in (Func<RaidInventory, int>[])[inventory => inventory.Loadout, inventory => inventory.Backpack, inventory => inventory.Belt, inventory => inventory.SafePouch])
        {
            // The item fills every slot that takes it, then one of them in this place is emptied.
            RaidInventory inventory = Empty();
            int container = place(inventory);
            for (int pick = 0; pick < 200 && inventory.PickUp(Item(name)) > 0; pick++)
            {
            }

            int slot = inventory.Containers[container].Items.ToList().FindIndex(item => item?.AssetIndex == Item(name).AssetIndex);
            Assert.Equal(0, inventory.PickUp(Item(name)));
            if (slot < 0)
            {
                continue;
            }

            Assert.True(inventory.Apply(InventoryTests.Drop(container, checked((ushort)slot))));
            ContainerItem last = Item(name);
            Assert.Equal(last.Amount, inventory.PickUp(last));
            Assert.Equal(last.Id, inventory.Containers[container].Items[slot]!.Id);
            used.Add(container);
        }

        RaidInventory any = Empty();
        Dictionary<string, int> containers = new()
        {
            [nameof(RaidInventory.Loadout)] = any.Loadout,
            [nameof(RaidInventory.Backpack)] = any.Backpack,
            [nameof(RaidInventory.Belt)] = any.Belt,
            [nameof(RaidInventory.SafePouch)] = any.SafePouch,
        };
        Assert.Subset(used, places.Select(place => containers[place]).ToHashSet());
    }

    [Fact]
    public void Carried_stacks_fill_up_in_the_quick_slots_before_the_backpack()
    {
        RaidInventory inventory = Empty();
        int maximum = Item(Bandage).Amount;
        for (int slot = 0; slot <= inventory.Containers[inventory.Belt].Items.Count; slot++)
        {
            Assert.Equal(maximum, inventory.PickUp(Item(Bandage)));
        }

        Assert.True(inventory.Apply(InventoryTests.Drop(inventory.Belt, 0, 1)));
        Assert.True(inventory.Apply(InventoryTests.Drop(inventory.Backpack, 0, 1)));
        Assert.Equal(1, inventory.PickUp(Item(Bandage) with { Amount = 1 }));
        Assert.Equal((maximum, maximum - 1), (inventory.Containers[inventory.Belt].Items[0]!.Amount, inventory.Containers[inventory.Backpack].Items[0]!.Amount));
    }

    private static RaidInventory Empty() => new(TestGameData.Items, new PlayerLoadout(43, 0, []));

    // A full stack of an item.
    private static ContainerItem Item(string name)
    {
        ushort index = checked((ushort)TestGameData.Data.Items.ByTechnicalName[name].UsableIndex);
        return new ContainerItem(index, Guid.NewGuid(), TestGameData.Items.MaxAmount(index), 1);
    }
}
