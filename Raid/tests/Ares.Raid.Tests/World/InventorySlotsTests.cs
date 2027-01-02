using Ares.Common.Game.Inventory;
using Ares.Raid.World.Inventory;
using Ares.Raid.World.Movement;
using Ares.Structs.Game.Inventory;
using Ares.Structs.Game.Pendulum;

namespace Ares.Raid.Tests.World;

/// <summary>The slots and pages of guns and quick-use items, which must never overlap in the character state.</summary>
public sealed class InventorySlotsTests
{
    private const int First = WeaponProtocol.FirstWeaponSlot;
    private const int Page = WeaponProtocol.FirstWeaponPosition;

    private static readonly FirearmNodeLayout s_plain = FirearmNodes.Plain;
    private static readonly FirearmNodeLayout s_large = new(0, 4, []);

    [Fact]
    public void Without_a_gun_items_start_at_the_first_weapon_slot()
    {
        InventorySlots slots = new();
        int item = slots.Allocate(pages: 1, frame: 10, _ => false);
        int next = slots.Allocate(pages: 1, frame: 10, slot => slot == item);
        Assert.Equal((First, Page, First + 1, Page + 1), (item, slots.Position(item), next, slots.Position(next)));
        Assert.Equal((null, null), Guns(slots));
    }

    [Fact]
    public void A_gun_leaves_the_item_in_the_first_slot_alone()
    {
        InventorySlots slots = new();
        int item = slots.Allocate(pages: 1, frame: 10, _ => false);
        slots.SetGuns([s_large, null], slot => slot == item);
        Assert.Equal((First + 1, null), Guns(slots));
        Assert.Equal((Page, Page + 1), (slots.Position(item), slots.Position(First + 1)));

        // The item is put away: the gun keeps its slot, and the next gun takes the item's.
        slots.SetGuns([s_large, s_plain], _ => false);
        Assert.Equal((First + 1, First), Guns(slots));
        Assert.Empty(slots.Empty(10, _ => false));
    }

    [Fact]
    public void A_gun_in_the_second_weapon_slot_only_takes_the_first_free_slot()
    {
        InventorySlots slots = new();
        slots.SetGuns([null, s_plain], _ => false);
        Assert.Equal((null, First), Guns(slots));
    }

    [Fact]
    public void Nothing_shares_a_page_while_a_raider_without_a_gun_uses_up_an_item_and_draws_another()
    {
        const ulong Unarmed = 34;
        const ulong UsedUp = 36;
        const ulong Next = 38;
        PlayerLoadout loadout = InventoryTests.StandardLoadout();
        for (int slot = 0; slot < 2; slot++)
        {
            string name = TestGameData.Data.Items.HealingItems[slot].TechnicalName;
            loadout = HealingItemUseTests.AddBeltItem(loadout, slot, TestGameData.Data.Items.ByTechnicalName[name].AssetId, 1);
        }

        RaidInventory inventory = new(TestGameData.Items, loadout);
        RaidWeapons weapons = new(inventory, TestGameData.Data);
        Guid usedUp = inventory.Containers[inventory.Belt].Items[0]!.Id;
        Dictionary<Guid, ulong> objects = new()
        {
            [inventory.Containers[inventory.Loadout].Items[InventoryBlackboard.UnarmedSlot]!.Id] = Unarmed,
            [usedUp] = UsedUp,
            [inventory.Containers[inventory.Belt].Items[1]!.Id] = Next,
        };
        List<bool> held = [];
        for (uint frame = 30; frame < 240; frame++)
        {
            if (frame == 100)
            {
                Assert.True(inventory.TakeFrom(usedUp, 1));
            }

            weapons.Apply(frame switch
            {
                < 40 => new WeaponInput(frame, 0, 0, 0),
                < 100 => new WeaponInput(frame, 0, UsedUp, 1),
                < 140 => new WeaponInput(frame, 0, Unarmed, 2),
                < 200 => new WeaponInput(frame, 0, Next, 3),
                _ => new WeaponInput(frame, 0, Unarmed, 4),
            }, objects);
            if (weapons.HoldsFrames(frame))
            {
                continue;
            }

            PendulumSlot[] slots = [.. PawnBlackboardFrames.State(TestGameData.Data, frame, new PawnMotion(default), 0, weapons: weapons.Variables(frame, objects),
                emptySlots: weapons.EmptyItemSlots(frame)).Values];
            int[] pages = [.. slots.SelectMany(slot => Enumerable.Range(slot.Position, slot.Size))];
            Assert.Equal(pages.Distinct().Order(), pages.Order());
            Assert.DoesNotContain(slots, slot => slot.DescriptorId == WeaponProtocol.WeaponDescriptor);
            bool holds = slots.Any(slot => slot.DescriptorId == QuickItemNodes.PlainItemNodeDescriptor);
            Assert.Equal(holds, slots.Any(slot => slot is { Slot: First, Position: Page, DescriptorId: QuickItemNodes.PlainItemNodeDescriptor }));
            if (held.Count == 0 || held[^1] != holds)
            {
                held.Add(holds);
            }
        }

        // The first item, nothing once it is used up, then the second one.
        Assert.Equal([false, true, false, true], held);
    }

    [Fact]
    public void A_dropped_guns_slot_keeps_its_pages_for_what_has_its_size()
    {
        InventorySlots slots = new();
        slots.SetGuns([s_large, s_plain], _ => false);
        slots.SetGuns([null, s_plain], _ => false);
        Assert.Equal((null, First + 1), Guns(slots));
        PendulumSlot empty = Assert.Single(slots.Empty(10, _ => false));
        Assert.Equal((First, Page, 4), (empty.Slot, empty.Position, empty.Size));

        int item = slots.Allocate(pages: 1, frame: 10, _ => false);
        Assert.Equal((First + 2, Page + 5), (item, slots.Position(item)));
        Assert.DoesNotContain(slots.Empty(9, _ => false), slot => slot.Slot == item);
        Assert.Contains(slots.Empty(10, _ => false), slot => slot.Slot == item);
        Assert.DoesNotContain(slots.Empty(10, slot => slot == item), slot => slot.Slot == item);

        slots.SetGuns([null, null], slot => slot == item);
        Assert.Equal(First + 1, slots.Allocate(pages: 1, frame: 20, slot => slot == item));
        slots.SetGuns([s_large, null], _ => false);
        Assert.Equal((First, null), Guns(slots));
    }

    [Fact]
    public void A_gun_that_moves_to_the_other_weapon_slot_keeps_its_slot()
    {
        InventorySlots slots = new();
        slots.SetGuns([s_plain, s_large], _ => false);
        slots.SetGuns([s_large, s_plain], _ => false);
        Assert.Equal((First + 1, First), Guns(slots));
        slots.SetGuns([null, s_large], _ => false);
        Assert.Equal((null, First + 1), Guns(slots));
    }

    [Fact]
    public void An_item_reuses_only_a_free_slot_of_its_size()
    {
        InventorySlots slots = new();
        slots.SetGuns([s_plain, null], _ => false);
        int large = slots.Allocate(pages: 2, frame: 10, _ => false);
        int small = slots.Allocate(pages: 1, frame: 20, _ => false);

        Assert.NotEqual(large, small);
        Assert.Equal(large, slots.Allocate(pages: 2, frame: 30, _ => false));
        Assert.Equal(small, slots.Allocate(pages: 1, frame: 30, _ => false));
    }

    private static (int? First, int? Second) Guns(InventorySlots slots) => (slots.Gun(0), slots.Gun(1));
}
