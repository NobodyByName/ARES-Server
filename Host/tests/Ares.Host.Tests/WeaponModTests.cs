using Ares.Common.Game.Inventory;
using Ares.Host.Services;
using Ares.Host.Services.Inventory;
using Ares.Structs.Backend.Progression;

namespace Ares.Host.Tests;

/// <summary>Equipping weapon mods: install/remove moves, projection, validation, recycling/sale and settlement.</summary>
public sealed class WeaponModTests : IDisposable
{
    private readonly TestDatabase _database = new();

    private static string Ferro => ItemTechnicalNames.FerroI;

    // The first mod the Ferro's first mod slot accepts, by technical name.
    private static string ModName()
    {
        LoadoutDefinitions definitions = TestCatalog.Definitions;
        long ferro = definitions.AssetIds[Ferro];
        StructuralItemSlots slots = (StructuralItemSlots)definitions.ByAsset[ferro].SlotConfig!;
        SingleItemSlot first = (SingleItemSlot)definitions.ByAsset[slots.SlotAssetIds[0]].SlotConfig!;
        return TestCatalog.Real.TechnicalName(first.AllowedSlotAssetIds[0]);
    }

    private static OwnedItem Item(string id, string type, int? slot = null) =>
        new(id, type, 1, OwnedItem.FullDurability, OwnedItem.FullDurability, "initial", 0) { Slot = slot };

    private static OwnedItem Mod(string id, int slot) => Item(id, ModName(), slot);

    private static OwnedItem Weapon(string id, params OwnedItem[] mods) =>
        Item(id, Ferro) with { Mods = mods.Length == 0 ? null : mods };

    [Fact]
    public void Installing_a_mod_moves_it_into_the_weapons_mod_slot()
    {
        OwnedItem weapon = Weapon("gun");
        OwnedItem mod = Item("mod", ModName());
        PlayerInventory inventory = PlayerInventory.Empty with
        {
            Stash = new PlayerStash(TestCatalog.StashContainer, [mod]),
            Loadout = PlayerInventory.Empty.Loadout with { MainWeapon = weapon },
        };
        string modSlot = ModSlotId(inventory, weapon.InstanceId, 0);

        PlayerInventory? placed = ParentMoveLayout.Apply(TestCatalog.Real, TestDatabase.UserId,
            new AppliedOperations(inventory, false, new HashSet<string>(StringComparer.Ordinal), new HashSet<string>(StringComparer.Ordinal)),
            [new SetItemParents(mod.InstanceId, [modSlot])], AugmentSlot(inventory), "moved", 1, out bool moved);

        Assert.NotNull(placed);
        Assert.True(moved);
        OwnedItem installed = Assert.Single(placed.Loadout.MainWeapon!.Mods!);
        Assert.Equal((mod.InstanceId, 0), (installed.InstanceId, installed.Slot));
        Assert.DoesNotContain(placed.Stash.Items, item => item.InstanceId == mod.InstanceId);
    }

    [Fact]
    public void Removing_a_mod_moves_it_back_to_the_stash()
    {
        OwnedItem mod = Mod("mod", 0);
        OwnedItem weapon = Weapon("gun", mod);
        PlayerInventory inventory = PlayerInventory.Empty with
        {
            Stash = new PlayerStash(TestCatalog.StashContainer, []),
            Loadout = PlayerInventory.Empty.Loadout with { MainWeapon = weapon },
        };
        string stashSlot = StashSlot(inventory, 0);

        PlayerInventory? placed = ParentMoveLayout.Apply(TestCatalog.Real, TestDatabase.UserId,
            new AppliedOperations(inventory, false, new HashSet<string>(StringComparer.Ordinal), new HashSet<string>(StringComparer.Ordinal)),
            [new SetItemParents(mod.InstanceId, [stashSlot])], AugmentSlot(inventory), "moved", 1, out bool moved);

        Assert.NotNull(placed);
        Assert.True(moved);
        Assert.Empty(placed.Loadout.MainWeapon!.Mods ?? []);
        Assert.Contains(placed.Stash.Items, item => item.InstanceId == mod.InstanceId);
    }

    [Fact]
    public void A_mod_cannot_join_an_occupied_mod_slot()
    {
        OwnedItem weapon = Weapon("gun", Mod("installed", 0));
        OwnedItem spare = Item("spare", ModName());
        PlayerInventory inventory = PlayerInventory.Empty with
        {
            Stash = new PlayerStash(TestCatalog.StashContainer, [spare]),
            Loadout = PlayerInventory.Empty.Loadout with { MainWeapon = weapon },
        };
        string modSlot = ModSlotId(inventory, weapon.InstanceId, 0);

        PlayerInventory? placed = ParentMoveLayout.Apply(TestCatalog.Real, TestDatabase.UserId,
            new AppliedOperations(inventory, false, new HashSet<string>(StringComparer.Ordinal), new HashSet<string>(StringComparer.Ordinal)),
            [new SetItemParents(spare.InstanceId, [modSlot])], AugmentSlot(inventory), "moved", 1, out _);

        Assert.Null(placed);
    }

    [Fact]
    public void Projection_shows_an_installed_mod_in_its_slot()
    {
        OwnedItem mod = Mod("mod", 0);
        OwnedItem weapon = Weapon("gun", mod);
        PlayerInventory inventory = PlayerInventory.Empty with
        {
            Stash = new PlayerStash(TestCatalog.StashContainer, []),
            Loadout = PlayerInventory.Empty.Loadout with { MainWeapon = weapon },
        };
        InventorySnapshot snapshot = InventoryProjection.Create(TestCatalog.Real, TestDatabase.UserId, inventory).Snapshot;

        InventoryItem projectedWeapon = Assert.Single(snapshot.Items, item => item.InstanceId == weapon.InstanceId);
        string modSlot = projectedWeapon.Slots[0];
        InventoryItem slotNode = Assert.Single(snapshot.Items, item => item.InstanceId == modSlot);
        Assert.Equal([mod.InstanceId], slotNode.Slots);
        Assert.Contains(snapshot.Items, item => item.InstanceId == mod.InstanceId);
    }

    [Fact]
    public void Recycling_a_modded_weapon_returns_its_mods_to_the_stash()
    {
        InventoryStore store = Create();
        OwnedItem mod = Mod("mod", 0);
        OwnedItem weapon = Weapon("gun", mod);
        store.Import(PlayerInventory.Empty with { Stash = new PlayerStash(TestCatalog.StashContainer, [weapon]) }, store.Inventory.Revision);

        ServiceReply reply = store.Commit(new InventoryOperationsRequest([new RecycleItem(weapon.InstanceId, null)], ""), DateTimeOffset.UnixEpoch);

        Assert.Equal(200, reply.StatusCode);
        Assert.DoesNotContain(store.Inventory.Stash.Items, item => item.InstanceId == weapon.InstanceId);
        OwnedItem returned = Assert.Single(store.Inventory.Stash.Items, item => item.InstanceId == mod.InstanceId);
        Assert.Null(returned.Slot);
    }

    [Fact]
    public void Selling_a_modded_weapon_returns_its_mods_to_the_stash()
    {
        InventoryStore store = Create();
        OwnedItem mod = Mod("mod", 0);
        OwnedItem weapon = Weapon("gun", mod);
        store.Import(PlayerInventory.Empty with { Stash = new PlayerStash(TestCatalog.StashContainer, [weapon]) }, store.Inventory.Revision);

        ServiceReply reply = store.Commit(new InventoryOperationsRequest([new ScrapItem(weapon.InstanceId, null)], ""), DateTimeOffset.UnixEpoch);

        Assert.Equal(200, reply.StatusCode);
        Assert.DoesNotContain(store.Inventory.Stash.Items, item => item.InstanceId == weapon.InstanceId);
        Assert.Contains(store.Inventory.Stash.Items, item => item.InstanceId == mod.InstanceId);
    }

    [Fact]
    public void Recycling_an_installed_mod_by_its_id_lifts_it_out_of_the_weapon()
    {
        InventoryStore store = Create();
        OwnedItem mod = Mod("mod", 0);
        OwnedItem weapon = Weapon("gun", mod);
        store.Import(PlayerInventory.Empty with { Stash = new PlayerStash(TestCatalog.StashContainer, [weapon]) }, store.Inventory.Revision);

        ServiceReply reply = store.Commit(new InventoryOperationsRequest([new RecycleItem(mod.InstanceId, null)], ""), DateTimeOffset.UnixEpoch);

        Assert.Equal(200, reply.StatusCode);
        OwnedItem kept = Assert.Single(store.Inventory.Stash.Items, item => item.InstanceId == weapon.InstanceId);
        Assert.Empty(kept.Mods ?? []);
        Assert.DoesNotContain(store.Inventory.Stash.Items, item => item.InstanceId == mod.InstanceId);
    }

    [Fact]
    public void Settlement_keeps_the_mods_when_the_raid_reports_no_layout()
    {
        InventoryStore store = Create();
        OwnedItem mod = Mod("mod", 0);
        OwnedItem weapon = Weapon("gun", mod);
        store.Import(PlayerInventory.Empty with { Loadout = PlayerInventory.Empty.Loadout with { MainWeapon = weapon } }, store.Inventory.Revision);
        string ticket = Guid.NewGuid().ToString("D");
        store.Reserve(ticket);

        RaidResult result = new(ticket, TestDatabase.UserId, store.Snapshot.Revision, RaidOutcomes.Extracted,
            [Carried(weapon, null)]);
        Assert.Equal(RaidSettlement.Saved, store.Settle(result, DateTimeOffset.UnixEpoch));

        OwnedItem home = Assert.Single(store.Inventory.Loadout.MainWeapon!.Mods!);
        Assert.Equal(mod.InstanceId, home.InstanceId);
    }

    [Fact]
    public void Settlement_replaces_the_mods_with_the_reported_layout()
    {
        InventoryStore store = Create();
        OwnedItem mod = Mod("mod", 0);
        OwnedItem weapon = Weapon("gun", mod);
        store.Import(PlayerInventory.Empty with { Loadout = PlayerInventory.Empty.Loadout with { MainWeapon = weapon } }, store.Inventory.Revision);
        string ticket = Guid.NewGuid().ToString("D");
        store.Reserve(ticket);

        RaidResult result = new(ticket, TestDatabase.UserId, store.Snapshot.Revision, RaidOutcomes.Extracted,
            [Carried(weapon, [])]);
        Assert.Equal(RaidSettlement.Saved, store.Settle(result, DateTimeOffset.UnixEpoch));

        Assert.Empty(store.Inventory.Loadout.MainWeapon!.Mods ?? []);
    }

    [Fact]
    public void Settlement_rejects_a_mod_that_does_not_fit_the_weapons_mod_slot()
    {
        InventoryStore store = Create();
        OwnedItem weapon = Weapon("gun");
        store.Import(PlayerInventory.Empty with { Loadout = PlayerInventory.Empty.Loadout with { MainWeapon = weapon } }, store.Inventory.Revision);
        string ticket = Guid.NewGuid().ToString("D");
        store.Reserve(ticket);

        // A mod in a slot index the weapon does not have.
        CarriedMod bad = new(99, Record(Mod("mod", 0)));
        RaidResult result = new(ticket, TestDatabase.UserId, store.Snapshot.Revision, RaidOutcomes.Extracted,
            [Carried(weapon, [bad])]);

        Assert.Throws<InvalidDataException>(() => store.Settle(result, DateTimeOffset.UnixEpoch));
    }

    private static CarriedItem Carried(OwnedItem weapon, IReadOnlyList<CarriedMod>? mods) =>
        new(CarriedPlaces.MainWeapon, 0, Record(weapon), mods);

    private static InventoryItem Record(OwnedItem item) =>
        new(item.InstanceId, TestCatalog.Asset(item.Type), item.Quantity, [], item.Durability, item.MaxDurability, "", item.ETag, item.UpdatedAt);

    private static string ModSlotId(PlayerInventory inventory, string weaponId, int index) =>
        InventoryProjection.Create(TestCatalog.Real, TestDatabase.UserId, inventory).Snapshot.Items
            .Single(item => item.InstanceId == weaponId).Slots[index];

    private static string StashSlot(PlayerInventory inventory, int index) =>
        InventoryProjection.Create(TestCatalog.Real, TestDatabase.UserId, inventory).Snapshot.Items
            .Single(item => item.GameAssetId == TestCatalog.StashContainer).Slots[index];

    private static string AugmentSlot(PlayerInventory inventory) =>
        InventoryProjection.Create(TestCatalog.Real, TestDatabase.UserId, inventory).Snapshot.Items
            .Single(item => item.GameAssetId == TestCatalog.AugmentContentSlot).InstanceId;

    private InventoryStore Create()
    {
        InventoryStore store = new(_database.Store, TestDatabase.UserId, TestCatalog.Real);
        store.InitializeLayout(DateTimeOffset.UnixEpoch);
        return store;
    }

    public void Dispose() => _database.Dispose();
}
