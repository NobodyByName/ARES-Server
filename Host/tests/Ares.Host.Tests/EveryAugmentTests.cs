using Ares.Common.Game.Inventory;
using Ares.Host.Services.Inventory;
using Ares.Structs.Backend.Progression;
using Ares.Structs.Game.Inventory;

namespace Ares.Host.Tests;

/// <summary>
/// Every augment of the game, of every tier: it equips into the frame it selects, that frame's own places and carrying
/// limit apply, and it goes into a raid and comes home still equipped.
/// </summary>
public sealed class EveryAugmentTests : IDisposable
{
    private readonly TestDatabase _database = new();

    private static IEnumerable<string> Augments => TestCatalog.Data.Items.Augments.Select(augment => augment.TechnicalName);

    [Fact]
    public void Every_augment_equips_into_its_own_frame_and_is_put_away()
    {
        InventoryStore store = new(_database.Store, TestDatabase.UserId, TestCatalog.Real);
        foreach (string name in Augments)
        {
            OwnedItem augment = Augment(name);
            store.Import(PlayerInventory.Empty with { Stash = new PlayerStash(TestCatalog.StashContainer, [augment]) }, store.Inventory.Revision);
            long frame = TestCatalog.AugmentFrames[TestCatalog.Asset(name)];

            Assert.True(Equip(store, augment.InstanceId) == 200, name);
            Assert.Equal(augment.InstanceId, store.Inventory.Loadout.Augment?.InstanceId);
            Assert.Equal(frame, SelectedFrame(store));
            Assert.Equal(TestCatalog.Data.Items.AugmentsByTechnicalName[name].MaxWeight, TestCatalog.Definitions.MaximumWeight(TestCatalog.Asset(name)));
            foreach (InventoryArea area in (InventoryArea[])[InventoryArea.Backpack, InventoryArea.QuickUse, InventoryArea.SafePockets])
            {
                Assert.Equal(TestCatalog.Definitions.ContainerSlots(frame, Branch(area)), TestCatalog.Real.LoadoutCapacity(store.Inventory.Loadout, area));
            }

            // Every place of the frame is served, the Auxiliary grenade place of the tiers above 1 included.
            InventoryItem selected = SelectedFrameItem(store);
            Assert.Equal(((StructuralItemSlots)TestCatalog.Definitions.ByAsset[frame].SlotConfig!).SlotAssetIds.Count, selected.Slots.Count);

            Assert.True(PutAway(store, augment.InstanceId) == 200, name);
            Assert.Null(store.Inventory.Loadout.Augment);
            Assert.Equal(TestCatalog.StandardFrame, SelectedFrame(store));
        }
    }

    [Fact]
    public void Every_augment_goes_into_a_raid_and_comes_home_equipped()
    {
        InventoryStore store = new(_database.Store, TestDatabase.UserId, TestCatalog.Real);
        foreach (string name in Augments)
        {
            OwnedItem augment = Augment(name);
            store.Import(PlayerInventory.Empty with { Loadout = PlayerInventory.Empty.Loadout with { Augment = augment } }, store.Inventory.Revision);
            long frame = TestCatalog.AugmentFrames[TestCatalog.Asset(name)];
            string ticket = Guid.NewGuid().ToString("D");

            PlayerLoadout loadout = store.Reserve(ticket);
            Assert.Contains(loadout.Items, item => item.InstanceId == augment.InstanceId);
            Assert.Contains(loadout.Items, item => item.GameAssetId == frame);
            Assert.DoesNotContain(loadout.Items, item => item.GameAssetId == TestCatalog.StandardFrame);

            // The raid reports the augment home in its own place, as it does for every equipped item.
            InventoryItem brought = loadout.Items.Single(item => item.InstanceId == augment.InstanceId);
            RaidResult result = new(ticket, TestDatabase.UserId, store.Snapshot.Revision, RaidOutcomes.Extracted,
                [new CarriedItem(CarriedPlaces.Augment, 0, brought)]);
            Assert.True(store.Settle(result, DateTimeOffset.UnixEpoch) == RaidSettlement.Saved, name);
            Assert.Equal(augment.InstanceId, store.Inventory.Loadout.Augment?.InstanceId);
            Assert.Equal(frame, SelectedFrame(store));
        }
    }

    [Fact]
    public void Host_refuses_a_loadout_move_that_exceeds_the_raid_container_or_slot_limit()
    {
        InventoryStore store = new(_database.Store, TestDatabase.UserId, TestCatalog.Real);
        (long gunAsset, _) = TestCatalog.Definitions.CarriedItems
            .Where(item => item.Category == ItemCategory.Rifle)
            .Select(item => (item.AssetId, Slots: TestCatalog.Definitions.ByAsset[item.AssetId].SlotConfig is StructuralItemSlots modSlots ? modSlots.SlotAssetIds.Count : 0))
            .MaxBy(item => item.Slots);
        string gunType = TestCatalog.Real.TechnicalName(gunAsset);

        OwnedItem augment = Augment("DA_Item_Augment_Looting_T2");
        int backpackSlots = TestCatalog.Definitions.ContainerSlots(TestCatalog.AugmentFrames[TestCatalog.Asset(augment.Type)], TestCatalog.Branches.Backpack);
        OwnedItem[] backpackGuns = [.. Enumerable.Range(0, backpackSlots - 1).Select(slot => Weapon(slot))];
        OwnedItem extraGun = Weapon();
        store.Import(PlayerInventory.Empty with
        {
            Stash = new PlayerStash(TestCatalog.StashContainer, [extraGun]),
            Loadout = new PlayerLoadoutState(augment, null, Weapon(), Weapon(),
                new PlayerItemContainer(backpackGuns),
                new PlayerItemContainer([]),
                new PlayerItemContainer([])),
        }, store.Inventory.Revision);

        InventoryItem backpackNode = store.Snapshot.Items.Single(item => item.GameAssetId == TestCatalog.Branches.Backpack);
        string targetSlot = backpackNode.Slots[0];
        int status = Move(store, extraGun.InstanceId, targetSlot);
        Assert.Equal(400, status);
        return;

        OwnedItem Weapon(int? slot = null) => new(Guid.NewGuid().ToString("D"), gunType, 1, OwnedItem.FullDurability, OwnedItem.FullDurability, "initial", 0) { Slot = slot };
    }

    private static OwnedItem Augment(string type) => new(Guid.NewGuid().ToString("D"), type, 1, OwnedItem.FullDurability, OwnedItem.FullDurability, "initial", 0);

    private static long Branch(InventoryArea area) => area switch
    {
        InventoryArea.Backpack => TestCatalog.Branches.Backpack,
        InventoryArea.QuickUse => TestCatalog.Branches.QuickUse,
        _ => TestCatalog.Branches.SafePockets,
    };

    private static InventoryItem SelectedFrameItem(InventoryStore store)
    {
        // The store builds a new snapshot at every read, so one is read for both lookups.
        IReadOnlyList<InventoryItem> items = store.Snapshot.Items;
        string frameId = items.Single(item => item.GameAssetId == TestCatalog.FrameSlot).Slots[0];
        return items.Single(item => item.InstanceId == frameId);
    }

    private static long SelectedFrame(InventoryStore store) => SelectedFrameItem(store).GameAssetId;

    private static int Equip(InventoryStore store, string augment) => Move(store, augment,
        store.Snapshot.Items.Single(item => item.GameAssetId == TestCatalog.AugmentContentSlot).InstanceId);

    private static int PutAway(InventoryStore store, string augment) => Move(store, augment,
        store.Snapshot.Items.Single(item => item.GameAssetId == TestCatalog.StashContainer).Slots[0]);

    private static int Move(InventoryStore store, string item, string slot) =>
        store.Commit(new InventoryOperationsRequest([new SetItemParents(item, [slot])], Guid.NewGuid().ToString("D")), DateTimeOffset.UnixEpoch).StatusCode;

    public void Dispose() => _database.Dispose();
}
