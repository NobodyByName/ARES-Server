using Ares.Common.Game.Content;
using Ares.Common.Game.Inventory;
using Ares.Raid.World.Inventory;
using Ares.Structs.Backend.Progression;
using Ares.Structs.Game.Inventory;

namespace Ares.Raid.Tests.World;

/// <summary>Items that become others on extraction come home in places Host keeps them in.</summary>
public sealed class ExtractedItemsTests
{
    /// <summary>
    /// Every item that changes, whole and broken, from every kind of slot that takes it, with every augment. The slots of a
    /// container all take the same items, so its last one stands for them.
    /// </summary>
    [Fact]
    public void What_an_item_becomes_finds_a_slot_that_takes_it()
    {
        long?[] augments = [null, .. TestGameData.Data.Items.All.Select(item => item.AssetId).Where(TestGameData.Items.Definitions.SupportsAugment)];
        Assert.True(augments.Length > 1);
        int kept = 0;
        int moved = 0;
        foreach (long? augment in augments)
        {
            PlayerLoadout loadout = InventoryTests.StandardLoadout(augment);
            foreach ((ContainerItem item, (ushort Index, int Amount) made) in Changing())
            {
                RaidInventory empty = new(TestGameData.Items, loadout);
                foreach (int container in (int[])[empty.Backpack, empty.Belt, empty.SafePouch])
                {
                    RaidInventory inventory = new(TestGameData.Items, loadout);
                    int slot = inventory.Containers[container].Items.Count - 1;
                    if (slot < 0 || !Put(inventory, item, container, slot))
                    {
                        continue;
                    }

                    IReadOnlyList<CarriedItem> home = inventory.CarriedHome(RaidOutcomes.Extracted, out int lost);

                    AssertKept(home);
                    Assert.Equal(0, lost);
                    long asset = TestGameData.Items.AssetIds[made.Index];
                    Assert.Equal(made.Amount, home.Where(carried => carried.Item.GameAssetId == asset).Sum(carried => carried.Item.Amount));
                    if (Put(new RaidInventory(TestGameData.Items, loadout), new ContainerItem(made.Index, Guid.NewGuid(), 1, 1), container, slot))
                    {
                        kept++;
                    }
                    else
                    {
                        moved++;
                    }
                }
            }
        }

        Assert.True(kept > 0 && moved > 0, $"{kept} stay in their slot, {moved} move");
    }

    [Fact]
    public void What_finds_no_slot_stays_behind_and_the_rest_comes_home()
    {
        PlayerLoadout loadout = InventoryTests.StandardLoadout();
        int belt = new RaidInventory(TestGameData.Items, loadout).Belt;
        (ContainerItem item, (ushort Index, int Amount) made) = Changing().First(entry =>
            Put(new RaidInventory(TestGameData.Items, loadout), entry.Item, belt, 0)
            && !Put(new RaidInventory(TestGameData.Items, loadout), new ContainerItem(entry.Made.Index, Guid.NewGuid(), 1, 1), belt, 0));
        RaidInventory inventory = new(TestGameData.Items, loadout);
        Assert.True(Put(inventory, item, belt, 0));
        ushort duck = checked((ushort)TestGameData.RubberDuck.UsableIndex);
        int maximum = TestGameData.Items.MaxAmount(duck);
        while (inventory.PickUp(new ContainerItem(duck, Guid.NewGuid(), maximum, 1)) == maximum)
        {
        }

        int ducks = inventory.Carrying(new HashSet<ushort> { duck });
        IReadOnlyList<CarriedItem> home = inventory.CarriedHome(RaidOutcomes.Extracted, out int lost);

        AssertKept(home);
        Assert.Equal(made.Amount, lost);
        Assert.Equal(ducks, home.Where(carried => carried.Item.GameAssetId == TestGameData.RubberDuck.AssetId).Sum(carried => carried.Item.Amount));
        Assert.DoesNotContain(home, carried => carried.Item.GameAssetId == TestGameData.Items.AssetIds[item.AssetIndex]);
    }

    // The items an extraction changes, whole and broken, with what one of each becomes.
    private static IEnumerable<(ContainerItem Item, (ushort Index, int Amount) Made)> Changing()
    {
        foreach (ItemDefinition definition in TestGameData.Items.Definitions.CarriedItems)
        {
            foreach (double durability in (double[])[1, 0])
            {
                ContainerItem item = new(checked((ushort)definition.UsableIndex), Guid.NewGuid(), 1, durability);
                if (TestGameData.Items.OnExtraction(item) is { } made)
                {
                    yield return (item, made);
                }
            }
        }
    }

    // Puts an item into a slot, as from a loot container; false when the slot does not take it.
    private static bool Put(RaidInventory inventory, ContainerItem item, int container, int slot)
    {
        int loot = inventory.OpenWorldContainer([item], new Dictionary<ushort, double> { [item.AssetIndex] = 0 });
        bool put = inventory.Apply(ShieldTests.Swap(loot, 0, container, slot));
        inventory.CloseWorldContainer();
        return put;
    }

    // Host saves what comes home only when it is well formed and every item is in a slot that is for it, which it checks by
    // building the player's item tree.
    private static void AssertKept(IReadOnlyList<CarriedItem> home)
    {
        RaidResults.Validate(new RaidResult(Guid.NewGuid().ToString("D"), 42, 7, RaidOutcomes.Extracted, home));
        LoadoutBranches places = TestGameData.Loadout.Branches;
        Dictionary<string, long> branches = new(StringComparer.Ordinal)
        {
            [CarriedPlaces.Backpack] = places.Backpack,
            [CarriedPlaces.QuickUse] = places.QuickUse,
            [CarriedPlaces.SafePockets] = places.SafePockets,
            [CarriedPlaces.MainWeapon] = places.MainWeapon,
            [CarriedPlaces.SecondaryWeapon] = places.SecondaryWeapon,
            [CarriedPlaces.Shield] = places.Shield,
        };
        LoadoutContents contents = new(home.SingleOrDefault(carried => carried.Place == CarriedPlaces.Augment)?.Item,
            home.Where(carried => carried.Place != CarriedPlaces.Augment).GroupBy(carried => branches[carried.Place]).ToDictionary(place => place.Key, Slots));
        LoadoutTree tree = LoadoutTree.Build(TestGameData.Items.Definitions, contents,
            (asset, path, children) => new InventoryItem(path, asset, 1, children, 1, 1, "", "structure", 0));
        Assert.All(home, carried => Assert.Contains(tree.Items, item => item.InstanceId == carried.Item.InstanceId));
        return;

        static IReadOnlyList<InventoryItem?> Slots(IEnumerable<CarriedItem> place)
        {
            Dictionary<int, InventoryItem> items = place.ToDictionary(carried => carried.Slot, carried => carried.Item);
            return [.. Enumerable.Range(0, items.Keys.Max() + 1).Select(items.GetValueOrDefault)];
        }
    }
}
