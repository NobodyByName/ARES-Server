using Ares.Common.Game.Content;
using Ares.Common.Game.Inventory;
using Ares.Host.Services.Accounts;
using Ares.Host.Services.Inventory;
using Ares.Structs.Backend.Accounts;
using Ares.Structs.Backend.Progression;

namespace Ares.Host.Tests;

public sealed class FreeLoadoutTests
{
    private static readonly DateTimeOffset s_now = new(2026, 12, 25, 12, 0, 0, TimeSpan.Zero);

    [Fact]
    public void Content_free_loadout_file_loads_and_matches_known_catalog_items()
    {
        AresContent content = AresContent.Load(FindContentDirectory());
        FreeLoadoutRules rules = content.FreeLoadout;
        InventoryCatalog catalog = TestCatalog.Real;

        Assert.Equal("DA_Item_Augment_Looting_FreeLoadout", rules.Augment);
        Assert.Equal(1369416424, catalog.AssetId(rules.Augment));
        Assert.Equal(1505999062, catalog.AssetId(rules.Shield));
        Assert.All(rules.QuickUse, item => Assert.NotEqual(0, catalog.AssetId(item.Item)));
        Assert.All(rules.Weapons, weapon =>
        {
            Assert.NotEqual(0, catalog.AssetId(weapon.Item));
            Assert.NotEqual(0, catalog.AssetId(weapon.AmmoItem));
            Assert.All(weapon.RareReplacements, replacement =>
            {
                Assert.NotEqual(0, catalog.AssetId(replacement.Item));
                Assert.NotEqual(0, catalog.AssetId(replacement.AmmoItem));
            });
        });
    }

    [Fact]
    public void Load_throws_when_free_loadout_file_is_missing()
    {
        string emptyDir = Path.Combine(Path.GetTempPath(), $"ares-free-loadout-{Guid.NewGuid():N}");
        Directory.CreateDirectory(emptyDir);
        try
        {
            Assert.Throws<AresContentException>(() => AresContent.Load(emptyDir));
        }
        finally
        {
            Directory.Delete(emptyDir, recursive: true);
        }
    }

    [Fact]
    public void CheckItems_throws_when_free_loadout_names_unknown_item()
    {
        string tempDir = Path.Combine(Path.GetTempPath(), $"ares-free-loadout-bad-{Guid.NewGuid():N}");
        try
        {
            _ = SyntheticHost.Content(tempDir);
            File.WriteAllText(Path.Combine(tempDir, AresContent.FreeLoadoutFile), """
                {
                  "augment": "DA_Item_DoesNotExist",
                  "shield": "Wires",
                  "quickUse": [{ "item": "MetalParts", "quantity": 1 }],
                  "weapons": [{ "item": "MetalParts", "ammoItem": "Wires", "ammoQuantity": 10, "weight": 1 }]
                }
                """);
            AresContent content = AresContent.Load(tempDir);
            LoadoutDefinitions items = content.ItemDefinitions(SyntheticHost.Data);

            Assert.Throws<AresContentException>(() => content.CheckItems(SyntheticHost.Data, items));
        }
        finally
        {
            if (Directory.Exists(tempDir))
            {
                Directory.Delete(tempDir, recursive: true);
            }
        }
    }

    [Theory]
    [InlineData(0, 0, "DA_Item_AssaultRifle_Pneumatic_01", "DA_Item_LightAmmo", 50)]
    [InlineData(1, 1, "DA_Item_SMG_LowTier_01", "DA_Item_LightAmmo", 50)]
    [InlineData(1, 9, "DA_Item_SMG_LowTier_01", "DA_Item_LightAmmo", 50)]
    [InlineData(1, 0, "DA_Item_SMG_01", "DA_Item_LightAmmo", 50)]
    [InlineData(2, 1, "DA_Item_AssaultRifle_LowTier_01", "DA_Item_MediumAmmo", 40)]
    [InlineData(2, 9, "DA_Item_AssaultRifle_LowTier_01", "DA_Item_MediumAmmo", 40)]
    [InlineData(2, 0, "DA_Item_AssaultRifle_Bullpup_01", "DA_Item_MediumAmmo", 40)]
    public void RollWeapon_respects_deterministic_base_and_rare_replacement_rolls(
        int baseRoll, int rareRoll, string expectedWeapon, string expectedAmmo, long expectedAmmoQty)
    {
        FreeLoadoutConfig config = new(AresContent.Load(FindContentDirectory()).FreeLoadout);
        Queue<int> rolls = new([baseRoll, rareRoll]);

        RolledFreeWeapon rolled = config.RollWeapon(_ => rolls.Dequeue());

        Assert.Equal(expectedWeapon, rolled.WeaponItem);
        Assert.Equal(expectedAmmo, rolled.AmmoItem);
        Assert.Equal(expectedAmmoQty, rolled.AmmoQuantity);
    }

    [Fact]
    public void AccountStore_IsFreeLoadoutSelected_handles_absent_false_malformed_and_true()
    {
        using TestDatabase database = new();
        AccountStore account = new(database.Store, TestDatabase.UserId);

        Assert.False(account.IsFreeLoadoutSelected());

        Assert.Null(account.SetKeys([new PersistentPlayerKeyWrite(MatchmakingPreferenceKeys.SearchSettings, "{\"generatedLoadout\":false}")]).Error);
        Assert.False(account.IsFreeLoadoutSelected());

        Assert.Null(account.SetKeys([new PersistentPlayerKeyWrite(MatchmakingPreferenceKeys.SearchSettings, "{not json")]).Error);
        Assert.False(account.IsFreeLoadoutSelected());

        Assert.Null(account.SetKeys([new PersistentPlayerKeyWrite(MatchmakingPreferenceKeys.SearchSettings, "{\"generatedLoadout\":true}")]).Error);
        Assert.True(account.IsFreeLoadoutSelected());
    }

    [Fact]
    public void Free_loadout_death_preserves_main_stash_and_equipped_loadout()
    {
        using TestDatabase database = new();
        InventoryCatalog catalog = TestCatalog.Real;
        InventoryStore store = new(database.Store, TestDatabase.UserId, catalog);
        store.InitializeLayout(s_now);
        store.AddItem("DA_Item_Augment_Looting_FreeLoadout", s_now);
        PlayerInventory before = store.Inventory;
        string ticket = Guid.NewGuid().ToString("D");

        FreeLoadoutConfig config = new(AresContent.Load(FindContentDirectory()).FreeLoadout);
        Queue<int> rolls = new([1, 0]); // Stitcher bucket -> 1/10 Bobcat I
        PlayerLoadoutState generated = config.BuildLoadoutState(s_now, _ => rolls.Dequeue());
        PlayerLoadout reserved = store.Reserve(ticket, generated);

        Assert.Contains(reserved.Items, item => item.GameAssetId == catalog.AssetId("DA_Item_Augment_Looting_FreeLoadout"));
        Assert.Contains(reserved.Items, item => item.GameAssetId == catalog.AssetId("DA_Item_SMG_01"));
        Assert.Equal(before.Stash.Items.Select(i => i.InstanceId), store.Inventory.Stash.Items.Select(i => i.InstanceId));
        AssertSameLoadout(before.Loadout, store.Inventory.Loadout);

        RaidResult died = new(ticket, TestDatabase.UserId, reserved.Revision, RaidOutcomes.Lost, []) { Experience = 100, Seconds = 180 };
        Assert.Equal(RaidSettlement.Saved, store.Settle(died, s_now.AddMinutes(3)));

        Assert.Null(store.ReservedTicketId);
        Assert.Equal(before.Stash.Items.Select(i => i.InstanceId), store.Inventory.Stash.Items.Select(i => i.InstanceId));
        AssertSameLoadout(before.Loadout, store.Inventory.Loadout);
        Assert.Equal(before.Experience + 100, store.Inventory.Experience);
        Assert.Equal(before.KnownRaidsPlayed + 1, store.Inventory.RaidsPlayed);
    }

    [Fact]
    public void Free_loadout_extraction_adds_loot_to_stash_and_preserves_equipped_loadout()
    {
        using TestDatabase database = new();
        InventoryCatalog catalog = TestCatalog.Real;
        InventoryStore store = new(database.Store, TestDatabase.UserId, catalog);
        store.InitializeLayout(s_now);
        PlayerInventory before = store.Inventory;
        string ticket = Guid.NewGuid().ToString("D");

        FreeLoadoutConfig config = new(AresContent.Load(FindContentDirectory()).FreeLoadout);
        Queue<int> rolls = new([2, 0]); // Rattler bucket -> 1/10 Tempest I
        PlayerLoadoutState generated = config.BuildLoadoutState(s_now, _ => rolls.Dequeue());
        PlayerLoadout reserved = store.Reserve(ticket, generated);

        Assert.Contains(reserved.Items, item => item.GameAssetId == catalog.AssetId("DA_Item_AssaultRifle_Bullpup_01"));

        string extractedId = Guid.NewGuid().ToString("D");
        CarriedItem loot = new(
            CarriedPlaces.Backpack,
            0,
            new InventoryItem(extractedId, catalog.AssetId("DA_Item_LightAmmo"), 25, [], OwnedItem.FullDurability, OwnedItem.FullDurability, "", "", 0));
        RaidResult extracted = new(ticket, TestDatabase.UserId, reserved.Revision, RaidOutcomes.Extracted, [loot]) { Experience = 250, Seconds = 300 };

        Assert.Equal(RaidSettlement.Saved, store.Settle(extracted, s_now.AddMinutes(5)));

        Assert.Null(store.ReservedTicketId);
        AssertSameLoadout(before.Loadout, store.Inventory.Loadout);
        Assert.Contains(store.Inventory.Stash.Items, item => item.InstanceId == extractedId && item.Quantity == 25);
        Assert.Equal(before.Experience + 250, store.Inventory.Experience);
        Assert.Equal(before.KnownRaidsPlayed + 1, store.Inventory.RaidsPlayed);
    }

    [Fact]
    public void Free_loadout_extraction_drops_overflow_when_stash_is_full()
    {
        using TestDatabase database = new();
        InventoryCatalog catalog = TestCatalog.Real;
        InventoryStore store = new(database.Store, TestDatabase.UserId, catalog);
        store.InitializeLayout(s_now);
        int capacity = catalog.Capacity(store.Inventory, InventoryArea.Stash);
        while (store.Inventory.Stash.Items.Count < capacity)
        {
            store.AddItem("DA_Item_LightAmmo", s_now);
        }

        PlayerInventory before = store.Inventory;
        string ticket = Guid.NewGuid().ToString("D");
        FreeLoadoutConfig config = new(AresContent.Load(FindContentDirectory()).FreeLoadout);
        Queue<int> rolls = new([0, 0]);
        PlayerLoadout reserved = store.Reserve(ticket, config.BuildLoadoutState(s_now, _ => rolls.Dequeue()));

        string overflowId = Guid.NewGuid().ToString("D");
        CarriedItem loot = new(
            CarriedPlaces.Backpack,
            0,
            new InventoryItem(overflowId, catalog.AssetId("DA_Item_LightAmmo"), 25, [], OwnedItem.FullDurability, OwnedItem.FullDurability, "", "", 0));
        RaidResult extracted = new(ticket, TestDatabase.UserId, reserved.Revision, RaidOutcomes.Extracted, [loot]) { Experience = 150, Seconds = 240 };

        Assert.Equal(RaidSettlement.Saved, store.Settle(extracted, s_now.AddMinutes(4)));
        Assert.Null(store.ReservedTicketId);
        Assert.Equal(capacity, store.Inventory.Stash.Items.Count);
        Assert.DoesNotContain(store.Inventory.Stash.Items, item => item.InstanceId == overflowId);
        Assert.Equal(before.Experience + 150, store.Inventory.Experience);
        Assert.Equal(before.KnownRaidsPlayed + 1, store.Inventory.RaidsPlayed);
    }

    [Fact]
    public void Normal_reservation_without_free_loadout_uses_equipped_loadout()
    {
        using TestDatabase database = new();
        InventoryCatalog catalog = TestCatalog.Real;
        InventoryStore store = new(database.Store, TestDatabase.UserId, catalog);
        store.InitializeLayout(s_now);
        string ticket = Guid.NewGuid().ToString("D");

        PlayerLoadout reserved = store.Reserve(ticket);

        Assert.DoesNotContain(reserved.Items, item => item.GameAssetId == catalog.AssetId("DA_Item_SMG_01"));
        Assert.DoesNotContain(reserved.Items, item => item.GameAssetId == catalog.AssetId("DA_Item_Augment_Looting_FreeLoadout"));
        Assert.Equal(ticket, store.ReservedTicketId);
        store.Release(ticket);
        Assert.Null(store.ReservedTicketId);
    }

    private static void AssertSameLoadout(PlayerLoadoutState expected, PlayerLoadoutState actual)
    {
        Assert.Equal(expected.Augment, actual.Augment);
        Assert.Equal(expected.Shield, actual.Shield);
        Assert.Equal(expected.MainWeapon, actual.MainWeapon);
        Assert.Equal(expected.SecondaryWeapon, actual.SecondaryWeapon);
        Assert.Equal(expected.Backpack.Items, actual.Backpack.Items);
        Assert.Equal(expected.QuickUse.Items, actual.QuickUse.Items);
        Assert.Equal(expected.SafePockets.Items, actual.SafePockets.Items);
    }

    private static string FindContentDirectory()
    {
        DirectoryInfo? directory = new(AppContext.BaseDirectory);
        while (directory is not null)
        {
            string candidate = Path.Combine(directory.FullName, "content");
            if (File.Exists(Path.Combine(candidate, AresContent.FreeLoadoutFile)))
            {
                return candidate;
            }

            directory = directory.Parent;
        }

        throw new DirectoryNotFoundException("Could not find content/free-loadout.json");
    }
}
