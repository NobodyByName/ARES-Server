using Ares.Raid.World.Inventory;
using Ares.Structs.Game.Inventory;

namespace Ares.Raid.Tests.World;

/// <summary>The slots and pages of guns and quick-use items, which must never overlap in the character state.</summary>
public sealed class InventorySlotsTests
{
    private const int First = WeaponProtocol.FirstWeaponSlot;
    private const int Page = WeaponProtocol.FirstWeaponPosition;

    private static readonly FirearmNodeLayout s_large = new(0, 4, []);

    [Fact]
    public void A_large_gun_moves_what_follows_it()
    {
        InventorySlots slots = new();
        slots.SetGun(0, FirearmNodes.Plain);
        slots.SetGun(1, FirearmNodes.Plain);
        int item = slots.Allocate(pages: 2, frame: 10, _ => false);
        int other = slots.Allocate(pages: 1, frame: 10, slot => slot == item);
        Assert.Equal((First + 2, First + 3), (item, other));
        Assert.Equal((Page, Page + 1, Page + 2, Page + 4), (slots.GunPosition(0), slots.GunPosition(1), slots.ItemPosition(item), slots.ItemPosition(other)));

        slots.SetGun(0, s_large);
        Assert.Equal((Page, Page + 4, Page + 5, Page + 7), (slots.GunPosition(0), slots.GunPosition(1), slots.ItemPosition(item), slots.ItemPosition(other)));
    }

    [Fact]
    public void An_emptied_slot_keeps_its_pages()
    {
        InventorySlots slots = new();
        slots.SetGun(0, s_large);
        slots.SetGun(1, FirearmNodes.Plain);
        slots.SetGun(0, null);

        Assert.False(slots.HoldsGun(First));
        Assert.Equal(Page + 4, slots.GunPosition(1));
        int item = slots.Allocate(pages: 1, frame: 10, _ => false);
        Assert.Equal(Page + 5, slots.ItemPosition(item));
        Assert.Equal((item, Page + 5, 1), Assert.Single(slots.Empty(10, _ => false)) is var empty ? (empty.Slot, empty.Position, empty.Size) : default);
        Assert.Empty(slots.Empty(9, _ => false));
        Assert.Empty(slots.Empty(10, slot => slot == item));
    }

    [Fact]
    public void A_gun_takes_the_slot_of_an_item_that_had_it()
    {
        InventorySlots slots = new();
        slots.SetGun(0, FirearmNodes.Plain);
        int item = slots.Allocate(pages: 1, frame: 10, _ => false);
        int next = slots.Allocate(pages: 1, frame: 10, slot => slot == item);
        Assert.Equal((First + 1, First + 2), (item, next));

        slots.SetGun(1, s_large);
        Assert.True(slots.HoldsGun(item));
        Assert.Equal(Page + 5, slots.ItemPosition(next));
        Assert.Equal(next, Assert.Single(slots.Empty(10, _ => false)).Slot);
    }

    [Fact]
    public void An_item_reuses_only_a_free_slot_of_its_size()
    {
        InventorySlots slots = new();
        slots.SetGun(0, FirearmNodes.Plain);
        int large = slots.Allocate(pages: 2, frame: 10, _ => false);
        int small = slots.Allocate(pages: 1, frame: 20, _ => false);

        Assert.NotEqual(large, small);
        Assert.Equal(large, slots.Allocate(pages: 2, frame: 30, _ => false));
        Assert.Equal(small, slots.Allocate(pages: 1, frame: 30, _ => false));
    }
}
