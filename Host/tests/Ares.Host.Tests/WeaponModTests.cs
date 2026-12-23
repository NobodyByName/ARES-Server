using Ares.Common.Game.Inventory;
using Ares.Host.Services;
using Ares.Host.Services.Inventory;
using Ares.Structs.Backend.Progression;

namespace Ares.Host.Tests;

/// <summary>Weapon mods in the menu inventory: install and remove moves, projection, validation, recycling, sale and settlement.</summary>
public sealed class WeaponModTests : IDisposable
{
    private readonly TestDatabase _database = new();

    // The first mod the Ferro's first mod slot accepts, by technical name.
    private static string ModName
    {
        get
        {
            StructuralItemSlots slots = (StructuralItemSlots)TestCatalog.Definitions.ByAsset[TestCatalog.Asset(ItemTechnicalNames.FerroI)].SlotConfig!;
            return TestCatalog.Real.TechnicalName(((SingleItemSlot)TestCatalog.Definitions.ByAsset[slots.SlotAssetIds[0]].SlotConfig!).AllowedSlotAssetIds[0]);
        }
    }

    [Fact]
    public void Installing_a_mod_moves_it_into_the_weapons_mod_slot()
    {
        PlayerInventory inventory = Inventory(Weapon("gun"), Item("mod", ModName));

        PlayerInventory placed = Placed(inventory, new SetItemParents("mod", [ModSlot(inventory, "gun", 0)]));

        OwnedItem installed = Assert.Single(placed.Loadout.MainWeapon!.Mods!);
        Assert.Equal(("mod", 0, "moved"), (installed.InstanceId, installed.Slot, installed.ETag));
        Assert.Empty(placed.Stash.Items);
    }

    [Fact]
    public void Removing_a_mod_moves_it_back_to_the_stash()
    {
        PlayerInventory inventory = Inventory(Weapon("gun", Mod("mod")));

        PlayerInventory placed = Placed(inventory, new SetItemParents("mod", [StashSlot(inventory, 0)]));

        Assert.Null(placed.Loadout.MainWeapon!.Mods);
        OwnedItem removed = Assert.Single(placed.Stash.Items);
        Assert.Equal(("mod", null, "moved"), (removed.InstanceId, removed.Slot, removed.ETag));
    }

    [Fact]
    public void Removing_a_mod_from_a_stash_weapon_moves_it_to_the_stash()
    {
        PlayerInventory inventory = Inventory(null, Weapon("gun", Mod("mod")));

        PlayerInventory placed = Placed(inventory, new SetItemParents("mod", [StashSlot(inventory, 1)]));

        Assert.Equal(2, placed.Stash.Items.Count);
        Assert.Null(Assert.Single(placed.Stash.Items, item => item.InstanceId == "gun").Mods);
        Assert.Null(Assert.Single(placed.Stash.Items, item => item.InstanceId == "mod").Slot);
    }

    [Fact]
    public void Removing_a_mod_to_the_backpack_slot_with_its_mod_slots_index_is_a_move()
    {
        PlayerInventory inventory = PlayerInventory.Empty with
        {
            Stash = new PlayerStash(TestCatalog.StashContainer, []),
            Loadout = PlayerInventory.Empty.Loadout with { Backpack = new PlayerItemContainer([Weapon("gun", Mod("mod")) with { Slot = 1 }]) },
        };

        PlayerInventory placed = Placed(inventory, new SetItemParents("mod", [BackpackSlot(inventory, 0)]));

        OwnedItem removed = Assert.Single(placed.Loadout.Backpack.Items, item => item.InstanceId == "mod");
        Assert.Equal((0, "moved"), (removed.Slot, removed.ETag));
        Assert.Null(Assert.Single(placed.Loadout.Backpack.Items, item => item.InstanceId == "gun").Mods);
    }

    [Fact]
    public void A_mod_cannot_join_an_occupied_mod_slot()
    {
        PlayerInventory inventory = Inventory(Weapon("gun", Mod("installed")), Item("spare", ModName));

        Assert.Null(Place(inventory, out _, new SetItemParents("spare", [ModSlot(inventory, "gun", 0)])));
    }

    [Fact]
    public void A_mod_slot_refuses_an_item_it_does_not_allow()
    {
        PlayerInventory inventory = Inventory(Weapon("gun"), Item("duck", ItemTechnicalNames.RubberDuck));

        Assert.Null(Place(inventory, out _, new SetItemParents("duck", [ModSlot(inventory, "gun", 0)])));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void An_installed_mod_swaps_with_a_stash_mod_in_one_batch(bool installFirst)
    {
        PlayerInventory inventory = Inventory(Weapon("gun", Mod("installed")), Item("spare", ModName));
        SetItemParents[] moves =
        [
            new("installed", [StashSlot(inventory, 0)]),
            new("spare", [ModSlot(inventory, "gun", 0)]),
        ];

        PlayerInventory placed = Placed(inventory, installFirst ? [.. moves.Reverse()] : moves);

        Assert.Equal("spare", Assert.Single(placed.Loadout.MainWeapon!.Mods!).InstanceId);
        Assert.Equal("installed", Assert.Single(placed.Stash.Items).InstanceId);
    }

    [Fact]
    public void A_mod_moves_from_one_weapon_to_another()
    {
        PlayerInventory inventory = Inventory(Weapon("gun", Mod("mod")), Weapon("other"));

        PlayerInventory placed = Placed(inventory, new SetItemParents("mod", [ModSlot(inventory, "other", 0)]));

        Assert.Null(placed.Loadout.MainWeapon!.Mods);
        Assert.Equal("mod", Assert.Single(Assert.Single(placed.Stash.Items).Mods!).InstanceId);
    }

    [Fact]
    public void A_mod_moved_to_the_mod_slot_it_is_in_stays_as_it_is()
    {
        PlayerInventory inventory = Inventory(Weapon("gun", Mod("mod")));

        PlayerInventory? placed = Place(inventory, out bool moved, new SetItemParents("mod", [ModSlot(inventory, "gun", 0)]));

        Assert.NotNull(placed);
        Assert.False(moved);
        Assert.Equal(Mod("mod"), Assert.Single(placed.Loadout.MainWeapon!.Mods!));
    }

    [Fact]
    public void A_moved_weapon_keeps_its_mods()
    {
        PlayerInventory inventory = Inventory(Weapon("gun", Mod("mod")));

        PlayerInventory placed = Placed(inventory, new SetItemParents("gun", [StashSlot(inventory, 0)]));

        Assert.Null(placed.Loadout.MainWeapon);
        Assert.Equal(Mod("mod"), Assert.Single(Assert.Single(placed.Stash.Items).Mods!));
    }

    [Fact]
    public void A_weapon_and_its_mod_move_apart_in_one_batch()
    {
        PlayerInventory inventory = Inventory(Weapon("gun", Mod("mod")));

        PlayerInventory placed = Placed(inventory, new SetItemParents("gun", [StashSlot(inventory, 0)]), new SetItemParents("mod", [StashSlot(inventory, 1)]));

        Assert.Equal(["gun", "mod"], placed.Stash.Items.Select(item => item.InstanceId).Order(StringComparer.Ordinal));
        Assert.All(placed.Stash.Items, item => Assert.Null(item.Mods));
        _ = InventoryProjection.Create(TestCatalog.Real, TestDatabase.UserId, placed);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void A_mod_is_installed_in_a_weapon_that_moves_in_the_same_batch(bool installFirst)
    {
        PlayerInventory inventory = Inventory(Weapon("gun"), Item("mod", ModName));
        SetItemParents[] moves =
        [
            new("gun", [StashSlot(inventory, 1)]),
            new("mod", [ModSlot(inventory, "gun", 0)]),
        ];

        PlayerInventory placed = Placed(inventory, installFirst ? [.. moves.Reverse()] : moves);

        OwnedItem weapon = Assert.Single(placed.Stash.Items);
        Assert.Equal("gun", weapon.InstanceId);
        Assert.Equal("mod", Assert.Single(weapon.Mods!).InstanceId);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void Projection_shows_an_installed_mod_in_its_slot(bool stash)
    {
        PlayerInventory inventory = stash ? Inventory(null, Weapon("gun", Mod("mod"))) : Inventory(Weapon("gun", Mod("mod")));
        InventorySnapshot snapshot = InventoryProjection.Create(TestCatalog.Real, TestDatabase.UserId, inventory).Snapshot;

        InventoryItem weapon = Assert.Single(snapshot.Items, item => item.InstanceId == "gun");
        Assert.Equal(["mod"], Assert.Single(snapshot.Items, item => item.InstanceId == weapon.Slots[0]).Slots);
        Assert.Equal(TestCatalog.Asset(ModName), Assert.Single(snapshot.Items, item => item.InstanceId == "mod").GameAssetId);
    }

    [Theory]
    [InlineData("missing slot")]
    [InlineData("shared slot")]
    [InlineData("shared id")]
    [InlineData("stack")]
    [InlineData("nested")]
    [InlineData("not a mod")]
    public void Invalid_installed_mods_are_refused(string problem)
    {
        OwnedItem mod = Mod("mod");
        OwnedItem[] mods = problem switch
        {
            "missing slot" => [mod with { Slot = 99 }],
            "shared slot" => [mod, Mod("other")],
            "shared id" => [Mod("gun")],
            "stack" => [mod with { Quantity = 2 }],
            "nested" => [mod with { Mods = [Mod("other")] }],
            _ => [Item("mod", ItemTechnicalNames.RubberDuck) with { Slot = 0 }],
        };

        Assert.Throws<InvalidDataException>(() => InventoryProjection.Create(TestCatalog.Real, TestDatabase.UserId, Inventory(Weapon("gun", mods))));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void A_sold_or_recycled_weapon_returns_its_mods_to_the_stash(bool recycle)
    {
        InventoryStore store = Create(Inventory(null, Weapon("gun", Mod("mod"))));

        Assert.Equal(200, Commit(store, recycle ? new RecycleItem("gun", null) : new ScrapItem("gun", null)).StatusCode);

        Assert.DoesNotContain(store.Inventory.Stash.Items, item => item.InstanceId == "gun");
        Assert.Null(Assert.Single(store.Inventory.Stash.Items, item => item.InstanceId == "mod").Slot);
    }

    [Theory]
    [InlineData(true, 200)]
    [InlineData(false, 400)]
    public void The_mod_of_a_sold_weapon_needs_a_stash_slot_which_a_stash_weapon_frees(bool stash, int status)
    {
        OwnedItem weapon = Weapon("gun", Mod("mod"));
        OwnedItem[] ducks = [.. Enumerable.Range(0, TestCatalog.StashSlotCount - (stash ? 1 : 0)).Select(index => Item("duck" + index, ItemTechnicalNames.RubberDuck))];
        InventoryStore store = Create(stash ? Inventory(null, [.. ducks, weapon]) : Inventory(weapon, ducks));

        Assert.Equal(status, Commit(store, new ScrapItem("gun", null)).StatusCode);

        Assert.Equal(stash, store.Inventory.Stash.Items.Any(item => item.InstanceId == "mod"));
        Assert.Equal(stash, store.Inventory.Loadout.MainWeapon is null);
        Assert.Equal(TestCatalog.StashSlotCount, store.Inventory.Stash.Items.Count);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void Selling_or_recycling_an_installed_mod_takes_it_out_of_its_weapon(bool recycle)
    {
        InventoryStore store = Create(Inventory(null, Weapon("gun", Mod("mod"))));

        Assert.Equal(200, Commit(store, recycle ? new RecycleItem("mod", null) : new ScrapItem("mod", null)).StatusCode);

        Assert.Null(Assert.Single(store.Inventory.Stash.Items, item => item.InstanceId == "gun").Mods);
        Assert.DoesNotContain(store.Inventory.Stash.Items, item => item.InstanceId == "mod");
    }

    [Fact]
    public void An_installed_mod_reaches_the_raid_loadout_and_an_unchanged_weapon_keeps_its_versions_home()
    {
        OwnedItem weapon = Weapon("gun", Mod("mod"));
        InventoryStore store = Create(Inventory(weapon));
        string ticket = Guid.NewGuid().ToString("D");
        PlayerLoadout loadout = store.Reserve(ticket);
        Assert.Contains(loadout.Items, item => item.InstanceId == "mod");

        Assert.Equal(RaidSettlement.Saved, store.Settle(Result(store, ticket, weapon, new CarriedMod(0, Record(Mod("mod")))), DateTimeOffset.UnixEpoch.AddDays(1)));

        OwnedItem home = store.Inventory.Loadout.MainWeapon!;
        Assert.Equal(weapon.ETag, home.ETag);
        Assert.Equal(Mod("mod"), Assert.Single(home.Mods!));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void A_returned_loadout_may_hold_a_brought_mod_outside_its_gun_but_not_twice(bool twice)
    {
        OwnedItem weapon = Weapon("gun", Mod("mod"));
        InventoryStore store = Create(Inventory(weapon));
        string ticket = Guid.NewGuid().ToString("D");
        store.Reserve(ticket);
        RaidResult result = Result(store, ticket, weapon, twice ? [new CarriedMod(0, Record(Mod("other")))] : []);
        result = result with { Outcome = RaidOutcomes.Returned, Items = [.. result.Items, new CarriedItem(CarriedPlaces.Backpack, 0, Record(Mod("mod")))] };

        if (twice)
        {
            Assert.Equal(RaidSettlement.SavedAsLost, store.Settle(result, DateTimeOffset.UnixEpoch));
            Assert.Null(store.Inventory.Loadout.MainWeapon);
            return;
        }

        Assert.Equal(RaidSettlement.Saved, store.Settle(result, DateTimeOffset.UnixEpoch));
        Assert.Null(store.Inventory.Loadout.MainWeapon!.Mods);
        Assert.Equal("mod", Assert.Single(store.Inventory.Loadout.Backpack.Items).InstanceId);
    }

    [Fact]
    public void Settlement_replaces_the_mods_with_the_ones_carried_home()
    {
        OwnedItem weapon = Weapon("gun", Mod("mod"));
        InventoryStore store = Create(Inventory(weapon));
        string ticket = Guid.NewGuid().ToString("D");
        store.Reserve(ticket);

        Assert.Equal(RaidSettlement.Saved, store.Settle(Result(store, ticket, weapon), DateTimeOffset.UnixEpoch));

        Assert.Null(store.Inventory.Loadout.MainWeapon!.Mods);
    }

    [Theory]
    [InlineData("missing slot")]
    [InlineData("not a mod")]
    [InlineData("stash id")]
    public void Settlement_refuses_a_mod_that_does_not_fit_and_saves_nothing(string problem)
    {
        OwnedItem weapon = Weapon("gun");
        InventoryStore store = Create(Inventory(weapon, Item("stored", ModName)));
        string ticket = Guid.NewGuid().ToString("D");
        store.Reserve(ticket);
        CarriedMod mod = problem switch
        {
            "missing slot" => new CarriedMod(99, Record(Mod("mod"))),
            "not a mod" => new CarriedMod(0, Record(Item("duck", ItemTechnicalNames.RubberDuck))),
            _ => new CarriedMod(0, Record(Mod("stored"))),
        };

        Assert.Throws<InvalidDataException>(() => store.Settle(Result(store, ticket, weapon, mod), DateTimeOffset.UnixEpoch));

        Assert.Equal(ticket, store.ReservedTicketId);
        Assert.Null(store.Inventory.Loadout.MainWeapon!.Mods);
    }

    private static OwnedItem Item(string id, string type) => new(id, type, 1, OwnedItem.FullDurability, OwnedItem.FullDurability, "initial", 0);

    private static OwnedItem Mod(string id) => Item(id, ModName) with { Slot = 0 };

    private static OwnedItem Weapon(string id, params OwnedItem[] mods) => Item(id, ItemTechnicalNames.FerroI).WithMods(mods);

    private static PlayerInventory Inventory(OwnedItem? mainWeapon, params OwnedItem[] stash) => PlayerInventory.Empty with
    {
        Stash = new PlayerStash(TestCatalog.StashContainer, stash),
        Loadout = PlayerInventory.Empty.Loadout with { MainWeapon = mainWeapon },
    };

    private static PlayerInventory Placed(PlayerInventory inventory, params SetItemParents[] moves)
    {
        PlayerInventory? placed = Place(inventory, out bool moved, moves);
        Assert.NotNull(placed);
        Assert.True(moved);
        return placed;
    }

    private static PlayerInventory? Place(PlayerInventory inventory, out bool moved, params SetItemParents[] moves) =>
        ParentMoveLayout.Apply(TestCatalog.Real, TestDatabase.UserId,
            new AppliedOperations(inventory, false, new HashSet<string>(StringComparer.Ordinal), new HashSet<string>(StringComparer.Ordinal)), moves,
            Snapshot(inventory).Items.Single(item => item.GameAssetId == TestCatalog.AugmentContentSlot).InstanceId, "moved", 1, out moved);

    private static InventorySnapshot Snapshot(PlayerInventory inventory) => InventoryProjection.Create(TestCatalog.Real, TestDatabase.UserId, inventory).Snapshot;

    private static string ModSlot(PlayerInventory inventory, string weaponId, int index) =>
        Snapshot(inventory).Items.Single(item => item.InstanceId == weaponId).Slots[index];

    private static string StashSlot(PlayerInventory inventory, int index) =>
        Snapshot(inventory).Items.Single(item => item.GameAssetId == TestCatalog.StashContainer).Slots[index];

    // A slot of the standard frame's backpack.
    private static string BackpackSlot(PlayerInventory inventory, int index)
    {
        InventorySnapshot snapshot = Snapshot(inventory);
        string container = snapshot.Items.Single(item => item.GameAssetId == TestCatalog.Branches.Backpack).Slots[0];
        return snapshot.Items.Single(item => item.InstanceId == container).Slots[index];
    }

    private static InventoryItem Record(OwnedItem item) =>
        new(item.InstanceId, TestCatalog.Asset(item.Type), item.Quantity, [], item.Durability, item.MaxDurability, "", item.ETag, item.UpdatedAt);

    private static RaidResult Result(InventoryStore store, string ticket, OwnedItem weapon, params CarriedMod[] mods) =>
        new(ticket, TestDatabase.UserId, store.Snapshot.Revision, RaidOutcomes.Extracted, [new CarriedItem(CarriedPlaces.MainWeapon, 0, Record(weapon)) { Mods = mods }]);

    private static ServiceReply Commit(InventoryStore store, InventoryOperation operation) =>
        store.Commit(new InventoryOperationsRequest([operation], ""), DateTimeOffset.UnixEpoch);

    private InventoryStore Create(PlayerInventory inventory)
    {
        InventoryStore store = new(_database.Store, TestDatabase.UserId, TestCatalog.Real);
        store.Import(inventory, store.Inventory.Revision);
        return store;
    }

    public void Dispose() => _database.Dispose();
}
