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
        string contentDir = FindContentDirectory();
        FreeLoadoutConfig config = FreeLoadoutConfig.LoadOrDefault(contentDir);
        InventoryCatalog catalog = TestCatalog.Real;

        Assert.Equal("DA_Item_Augment_Looting_FreeLoadout", config.Augment);
        Assert.Equal(1369416424, catalog.AssetId(config.Augment));
        Assert.Equal(1505999062, catalog.AssetId(config.Shield));
        Assert.All(config.QuickUse, item => Assert.True(catalog.AssetId(item.Item) != 0));
        Assert.All(config.Weapons, weapon =>
        {
            Assert.True(catalog.AssetId(weapon.Item) != 0);
            Assert.True(catalog.AssetId(weapon.AmmoItem) != 0);
            if (weapon.RareReplacements is { } replacements)
            {
                Assert.All(replacements, replacement =>
                {
                    Assert.True(catalog.AssetId(replacement.Item) != 0);
                    Assert.True(catalog.AssetId(replacement.AmmoItem) != 0);
                });
            }
        });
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
        FreeLoadoutConfig config = FreeLoadoutConfig.LoadOrDefault(FindContentDirectory());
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

        FreeLoadoutConfig config = FreeLoadoutConfig.LoadOrDefault(FindContentDirectory());
        Queue<int> rolls = new([1, 0]); // Stitcher bucket -> 1/10 Bobcat I
        PlayerLoadoutState generated = config.BuildLoadoutState(s_now, _ => rolls.Dequeue());
        PlayerLoadout reserved = store.Reserve(ticket, generated);

        Assert.Contains(reserved.Items, item => item.GameAssetId == catalog.AssetId("DA_Item_Augment_Looting_FreeLoadout"));
        Assert.Contains(reserved.Items, item => item.GameAssetId == catalog.AssetId("DA_Item_SMG_01"));
        Assert.Equal(before.Stash.Items.Select(i => i.InstanceId), store.Inventory.Stash.Items.Select(i => i.InstanceId));
        Assert.Equal(before.Loadout, store.Inventory.Loadout);

        RaidResult died = new(ticket, TestDatabase.UserId, reserved.Revision, RaidOutcomes.Lost, []) { Experience = 100, Seconds = 180 };
        Assert.Equal(RaidSettlement.Saved, store.Settle(died, s_now.AddMinutes(3)));

        Assert.Null(store.ReservedTicketId);
        Assert.Equal(before.Stash.Items.Select(i => i.InstanceId), store.Inventory.Stash.Items.Select(i => i.InstanceId));
        Assert.Equal(before.Loadout, store.Inventory.Loadout);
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

        FreeLoadoutConfig config = FreeLoadoutConfig.LoadOrDefault(FindContentDirectory());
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
        Assert.Equal(before.Loadout, store.Inventory.Loadout);
        Assert.Contains(store.Inventory.Stash.Items, item => item.InstanceId == extractedId && item.Quantity == 25);
        Assert.Equal(before.Experience + 250, store.Inventory.Experience);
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

    [Theory]
    [InlineData(null, false)]
    [InlineData("", false)]
    [InlineData("0", false)]
    [InlineData("false", false)]
    [InlineData("no", false)]
    [InlineData("1", true)]
    [InlineData("true", true)]
    [InlineData("TRUE", true)]
    [InlineData("yes", true)]
    [InlineData("on", true)]
    [InlineData(" 1 ", true)]
    public void ParseToggle_matches_env_flag_convention(string? value, bool expected)
    {
        Assert.Equal(expected, FreeLoadoutConfig.ParseToggle(value));
    }

    [Fact]
    public void Extended_toggle_off_uses_standard_kit_and_rare_weapon_rules()
    {
        FreeLoadoutConfig config = FreeLoadoutConfig.LoadOrDefault(FindContentDirectory());
        Queue<int> bobcatRolls = new([1, 0]); // Stitcher bucket -> 1/10 Bobcat I

        PlayerLoadoutState state = config.BuildLoadoutState(s_now, _ => bobcatRolls.Dequeue(), extended: false);

        Assert.Equal("DA_Item_SMG_01", state.MainWeapon?.Type);
        Assert.Single(state.Backpack.Items);
        Assert.Equal("DA_Item_LightAmmo", state.Backpack.Items[0].Type);
        Assert.Equal(50, state.Backpack.Items[0].Quantity);
        Assert.Equal(2, state.QuickUse.Items.Count);
        Assert.Equal("DA_Item_HealingHoT_Small", state.QuickUse.Items[0].Type);
        Assert.Equal(2, state.QuickUse.Items[0].Quantity);
        Assert.Equal("DA_Item_Consumable_ShieldOverTimePack", state.QuickUse.Items[1].Type);
        Assert.Equal(1, state.QuickUse.Items[1].Quantity);
    }

    [Fact]
    public void Extended_toggle_on_spawns_configured_bandages_rechargers_tier_weapons_and_ammo_stacks()
    {
        FreeLoadoutConfig config = FreeLoadoutConfig.LoadOrDefault(FindContentDirectory());
        Assert.NotNull(config.Extended);
        Assert.All(config.Extended.Weapons, weapon => Assert.InRange(weapon.Tier, 1, 5));
        Assert.Contains(config.Extended.Weapons, weapon => weapon.Tier == 1);
        Assert.Contains(config.Extended.Weapons, weapon => weapon.Tier == 5);

        // First roll (0) picks first weapon (Kettle T1, LightAmmo).
        // Next roll (2) -> 1 + 2 = 3 ammo stacks.
        // Bandages: roll 9 -> Sterilized Bandage (blue), qty roll 3 -> 2 + 3 = 5.
        // Shield rechargers: roll 0 -> Small Armor Patcher (green), qty roll 0 -> 2 + 0 = 2.
        // Utility: chance roll 0 (include), item roll 0 -> SmokeGrenade, qty roll 1 -> 1 + 1 = 2.
        Queue<int> rollsWithUtility = new([0, 2, 9, 3, 0, 0, 0, 0, 1]);
        PlayerLoadoutState state = config.BuildLoadoutState(s_now, _ => rollsWithUtility.Dequeue(), extended: true);

        Assert.Equal("DA_Item_AssaultRifle_Pneumatic_01", state.MainWeapon?.Type);
        Assert.Equal(3, state.Backpack.Items.Count);
        Assert.All(state.Backpack.Items, item =>
        {
            Assert.Equal("DA_Item_LightAmmo", item.Type);
            Assert.Equal(50, item.Quantity);
        });
        Assert.Equal(3, state.QuickUse.Items.Count);
        Assert.Equal("DA_Item_HealingHoT_Medium", state.QuickUse.Items[0].Type);
        Assert.Equal(5, state.QuickUse.Items[0].Quantity);
        Assert.Equal("DA_Item_Consumable_ShieldOverTimePack", state.QuickUse.Items[1].Type);
        Assert.Equal(2, state.QuickUse.Items[1].Quantity);
        Assert.Equal("DA_Item_SmokeGrenade", state.QuickUse.Items[2].Type);
        Assert.Equal(2, state.QuickUse.Items[2].Quantity);

        // Utility skipped when chance roll >= 1 (out of 2), and Herbal Bandage (green) + Base Armor Patcher.
        // Pick Rattler T5 (Ascended): compute its weight offset dynamically.
        int offsetToRattlerT5 = config.Extended.Weapons
            .TakeWhile(w => w.Item != "DA_Item_AssaultRifle_LowTier_01_Ascended")
            .Sum(w => w.Weight);
        // Weapon -> Ascended Rattler (MediumAmmo), stacks roll 0 -> 1 stack,
        // Bandages: roll 5 -> Herbal Bandage (green), qty roll 1 -> 3,
        // Rechargers: roll 4 -> Armorpack (base), qty roll 3 -> 5,
        // Utility: chance roll 1 -> skipped.
        Queue<int> rollsWithoutUtility = new([offsetToRattlerT5, 0, 5, 1, 4, 3, 1]);
        PlayerLoadoutState second = config.BuildLoadoutState(s_now, _ => rollsWithoutUtility.Dequeue(), extended: true);

        Assert.Equal("DA_Item_AssaultRifle_LowTier_01_Ascended", second.MainWeapon?.Type);
        Assert.Single(second.Backpack.Items);
        Assert.Equal("DA_Item_MediumAmmo", second.Backpack.Items[0].Type);
        Assert.Equal(40, second.Backpack.Items[0].Quantity);
        Assert.Equal(2, second.QuickUse.Items.Count);
        Assert.Equal("DA_Item_HealingHoT_Improvised", second.QuickUse.Items[0].Type);
        Assert.Equal(3, second.QuickUse.Items[0].Quantity);
        Assert.Equal("DA_Item_Armorpack", second.QuickUse.Items[1].Type);
        Assert.Equal(5, second.QuickUse.Items[1].Quantity);
    }

    private static string FindContentDirectory()
    {
        DirectoryInfo? directory = new(AppContext.BaseDirectory);
        while (directory is not null)
        {
            string candidate = Path.Combine(directory.FullName, "content");
            if (File.Exists(Path.Combine(candidate, FreeLoadoutConfig.FileName)))
            {
                return candidate;
            }

            directory = directory.Parent;
        }

        throw new DirectoryNotFoundException("Could not find content/free-loadout.json");
    }
}
