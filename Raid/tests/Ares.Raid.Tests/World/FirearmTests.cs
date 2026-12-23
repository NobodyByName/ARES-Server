using Ares.Common.Game.Inventory;
using Ares.Raid.World.Inventory;
using Ares.Structs.Game.Inventory;
using Ares.Structs.Game.Pendulum;
using static Ares.Raid.Tests.World.FirearmRig;

namespace Ares.Raid.Tests.World;

/// <summary>
/// Firearms other than the Ferro I as the client's weapon update runs them: single, automatic, burst and bolt-action
/// triggers, magazine, looping and one-round reloads, and the ammunition index and reserve of each in the inventory state.
/// </summary>
public sealed class FirearmTests
{
    private const string Bettina = "DA_Item_AssaultRifle_Heavy_01";
    private const string LightRifle = "DA_Item_BattleRifle_SemiAuto_Light_01";
    private const string BurstRifle = "DA_Item_AssaultRifle_Burst_01";
    private const string EnergyBurstRifle = "DA_Item_BattleRifle_EnergyBurst_01";
    private const string PumpShotgun = "DA_Item_Shotgun_PumpAction_01";
    private const string BoltSniper = "DA_Item_SniperRifle_BoltAction_Medium_01";
    private const string LowTierRifle = "DA_Item_AssaultRifle_LowTier_01";
    private const string Compensator1 = "DA_Item_WeaponMod_Muzzle_Compensator_01";
    private const string Compensator3 = "DA_Item_WeaponMod_Muzzle_Compensator_03";
    private const string ExtendedBarrel1 = "DA_Item_WeaponMod_Muzzle_ExtendedBarrel_01";
    private const string AngledGrip1 = "DA_Item_WeaponMod_UnderBarrel_AngledGrip_01";
    private const string VerticalGrip1 = "DA_Item_WeaponMod_UnderBarrel_VerticalGrip_01";
    private const string LightweightStock = "DA_Item_WeaponMod_Stock_Lightweight_01";
    private const string StableStock = "DA_Item_WeaponMod_Stock_Stable_01";
    private const string LightMagazine1 = "DA_Item_WeaponMod_MagazineLight_Extended_01";

    [Fact]
    public void The_ammunition_list_matches_the_reserve_array_and_puts_heavy_ammo_where_the_client_counts_it()
    {
        PendulumArrayField reserve = (PendulumArrayField)PendulumRegistry.Descriptors[WeaponProtocol.InventoryDescriptor].Fields[WeaponProtocol.ReserveArrayField];

        Assert.Equal(reserve.Capacity, TestGameData.Items.AmmoTypes.Count);
        Assert.Equal(WeaponProtocol.HeavyAmmoIndex, TestGameData.Items.AmmoIndices[TestGameData.Items.HeavyAmmoIndex]);
        Assert.All(TestGameData.Items.HeldItemClasses.Keys.Where(TestGameData.Items.Firearms.ContainsKey),
            gun => Assert.Contains(checked((ushort)TestGameData.Items.Traits.Of(gun).Ammunition!.Value), TestGameData.Items.AmmoIndices.Keys));
    }

    [Theory]
    [InlineData(Bettina, FiringMode.Auto)]
    [InlineData(PumpShotgun, FiringMode.Single)]
    [InlineData(BoltSniper, FiringMode.BoltAction)]
    public void A_drawn_gun_names_its_ammunition_index_firing_mode_and_the_reserve_of_its_ammunition(string name, FiringMode mode)
    {
        (RaidInventory inventory, RaidWeapons weapons, ContainerItem gun) = Armed(name, 50);
        ushort ammo = Ammo(gun);
        int index = TestGameData.Items.AmmoIndices[ammo];

        Assert.Equal(name, weapons.Firearm);
        Assert.True(weapons.HeldItem.Weapon);
        Assert.Equal((ulong)index, Read(weapons, WeaponProtocol.WeaponAmmoIndexField, 30));
        Assert.Equal((ulong)mode, Read(weapons, WeaponProtocol.WeaponFiringModeField, 30));
        Assert.Equal((ulong)Stats(inventory, gun).ClipSize, Read(weapons, WeaponProtocol.WeaponClipSizeField, 30));
        Assert.Equal(inventory.Rounds(ammo), Reserve(weapons, 30, index));
        Assert.Equal(50 - Stats(inventory, gun).ClipSize, inventory.Rounds(ammo));
        Assert.All(Enumerable.Range(0, TestGameData.Items.AmmoTypes.Count).Where(other => other != index), other => Assert.Equal(0, Reserve(weapons, 30, other)));
    }

    [Fact]
    public void A_single_fire_rifle_fires_once_per_press_and_its_magazine_reload_refills_from_its_own_ammunition()
    {
        (RaidInventory inventory, RaidWeapons weapons, ContainerItem gun) = Armed(LightRifle, 30);
        FirearmStats stats = Stats(inventory, gun);
        long between = Units(60 / stats.FireRate);

        // Held, the trigger fires once; the next press waits for the time between shots.
        weapons.Apply(new WeaponInput(31, Fire, 0, 0));
        for (uint frame = 32; frame <= 45; frame++)
        {
            weapons.Apply(new WeaponInput(frame, Fire, 0, 0));
        }

        Assert.Equal(1, weapons.ShotsFired);
        uint ready = 31 + (uint)Ceiling(between - Tick);
        weapons.Apply(new WeaponInput(46, 0, 0, 0));
        weapons.Apply(new WeaponInput(Math.Max(47, ready), Fire, 0, 0));
        Assert.Equal(2, weapons.ShotsFired);
        Assert.Equal(stats.ClipSize - 2, Loaded(inventory, gun).AmmoInClip);

        // A press reloads the magazine from the gun's own ammunition.
        int reserve = inventory.Reserve(gun);
        uint press = Math.Max(47, ready) + 20;
        weapons.Apply(new WeaponInput(press, Reload, 0, 0));
        Assert.True(weapons.HeldItem.Reloading);
        uint done = press + (uint)Ceiling(Units(stats.ReloadSeconds) - Tick);
        weapons.Apply(new WeaponInput(done - 1, 0, 0, 0));
        Assert.Equal(0, weapons.ReloadsCompleted);
        weapons.Apply(new WeaponInput(done, 0, 0, 0));
        Assert.Equal(1, weapons.ReloadsCompleted);
        Assert.Equal((stats.ClipSize, reserve - 2), (Loaded(inventory, gun).AmmoInClip, inventory.Reserve(gun)));
        Assert.Equal(reserve - 2, Reserve(weapons, done, TestGameData.Items.AmmoIndices[Ammo(gun)]));
    }

    [Fact]
    public void A_press_between_two_shots_is_lost_until_the_next_shot_is_due()
    {
        (RaidInventory inventory, RaidWeapons weapons, ContainerItem gun) = Armed(LightRifle, 30);
        uint ready = 31 + (uint)Ceiling(Units(60 / Stats(inventory, gun).FireRate) - Tick);
        weapons.Apply(new WeaponInput(31, Fire, 0, 0));
        weapons.Apply(new WeaponInput(32, 0, 0, 0));
        weapons.Apply(new WeaponInput(33, Fire | Pressed, 0, 0));
        Run(weapons, 34, ready + 40, Fire);
        Assert.Equal(1, weapons.ShotsFired);

        // Pressed on the frame the time between shots ends, the shot goes on the next.
        uint second = ready + 42;
        uint due = second + ready - 31;
        weapons.Apply(new WeaponInput(second, Fire | Pressed, 0, 0));
        Run(weapons, second + 1, due - 1, 0);
        weapons.Apply(new WeaponInput(due, Fire | Pressed, 0, 0));
        Assert.Equal(2, weapons.ShotsFired);
        Run(weapons, due + 1, due + 40, Fire);
        Assert.Equal(3, weapons.ShotsFired);
    }

    [Fact]
    public void A_press_during_a_reload_fires_once_the_gun_is_loaded()
    {
        (RaidInventory inventory, RaidWeapons weapons, ContainerItem gun) = Armed(LightRifle, 30);
        weapons.Apply(new WeaponInput(31, Fire | Pressed, 0, 0));
        weapons.Apply(new WeaponInput(60, Reload, 0, 0));
        uint loaded = 60 + (uint)Ceiling(Units(Stats(inventory, gun).ReloadSeconds) - Tick);
        Run(weapons, 61, loaded - 3, 0);
        weapons.Apply(new WeaponInput(loaded - 2, Fire | Pressed, 0, 0));
        Run(weapons, loaded - 1, loaded, Fire);
        Assert.Equal((1, 1), (weapons.ShotsFired, weapons.ReloadsCompleted));

        Run(weapons, loaded + 1, loaded + 30, Fire);

        Assert.Equal(2, weapons.ShotsFired);
    }

    [Fact]
    public void An_automatic_rifle_fires_while_held_at_its_fire_rate_without_drifting_and_stops_when_empty()
    {
        (RaidInventory inventory, RaidWeapons weapons, ContainerItem gun) = Armed(Bettina, 60);
        FirearmStats stats = Stats(inventory, gun);
        long between = Units(60 / stats.FireRate);
        Assert.NotEqual(0, between % Tick);

        // The client counts the time between shots down in time units: shot k goes on the first tick its share has passed.
        List<uint> shots = [];
        for (uint frame = 31; frame <= 31 + 400; frame++)
        {
            int before = weapons.ShotsFired;
            weapons.Apply(new WeaponInput(frame, Fire, 0, 0));
            if (weapons.ShotsFired > before)
            {
                shots.Add(frame);
            }
        }

        Assert.Equal(stats.ClipSize, shots.Count);
        Assert.Equal(Enumerable.Range(0, stats.ClipSize).Select(shot => 31 + (uint)Ceiling((shot * between) - Tick)), shots);
        Assert.Equal(0, Loaded(inventory, gun).AmmoInClip);
        Assert.False(weapons.HeldItem.Firing);
    }

    [Fact]
    public void An_automatic_rifle_stops_when_released()
    {
        (_, RaidWeapons weapons, _) = Armed(Bettina, 60);
        for (uint frame = 31; frame <= 40; frame++)
        {
            weapons.Apply(new WeaponInput(frame, Fire, 0, 0));
        }

        int fired = weapons.ShotsFired;
        for (uint frame = 41; frame <= 80; frame++)
        {
            weapons.Apply(new WeaponInput(frame, 0, 0, 0));
        }

        Assert.Equal(2, fired);
        Assert.Equal(fired, weapons.ShotsFired);
    }

    [Fact]
    public void A_burst_rifle_fires_its_burst_size_per_press_then_waits_its_cooldown()
    {
        (RaidInventory inventory, RaidWeapons weapons, ContainerItem gun) = Armed(BurstRifle, 60);
        FirearmStats stats = Stats(inventory, gun);
        Assert.Equal(FiringMode.Burst, stats.FiringMode);
        for (uint frame = 31; frame <= 40; frame++)
        {
            weapons.Apply(new WeaponInput(frame, Fire, 0, 0));
        }

        Assert.Equal(stats.BurstSize, weapons.ShotsFired);
        Assert.Equal((ulong)stats.BurstSize, Read(weapons, FirearmProtocol.ConsecutiveShotsField, 40));
        Assert.Equal((ulong)stats.BurstSize, Read(weapons, WeaponProtocol.WeaponBurstSizeField, 40));

        // A press during the cooldown does nothing; one after it fires the next burst.
        weapons.Apply(new WeaponInput(41, 0, 0, 0));
        weapons.Apply(new WeaponInput(42, Fire, 0, 0));
        Assert.Equal(stats.BurstSize, weapons.ShotsFired);
        for (uint frame = 43; frame <= 60; frame++)
        {
            weapons.Apply(new WeaponInput(frame, 0, 0, 0));
        }

        for (uint frame = 61; frame <= 70; frame++)
        {
            weapons.Apply(new WeaponInput(frame, Fire, 0, 0));
        }

        Assert.Equal(2 * stats.BurstSize, weapons.ShotsFired);
    }

    [Fact]
    public void A_bolt_action_rifle_cycles_its_bolt_once_the_character_stops_aiming()
    {
        (RaidInventory inventory, RaidWeapons weapons, ContainerItem gun) = Armed(BoltSniper, 30);
        FirearmStats stats = Stats(inventory, gun);
        weapons.Apply(new WeaponInput(31, Fire | Aim, 0, 0));
        for (uint frame = 32; frame <= 70; frame++)
        {
            weapons.Apply(new WeaponInput(frame, Aim, 0, 0));
        }

        Assert.Equal((ulong)FirearmProtocol.WaitForBoltActionState, Read(weapons, WeaponProtocol.WeaponStateField, 70));
        weapons.Apply(new WeaponInput(71, 0, 0, 0));
        Assert.Equal((ulong)FirearmProtocol.BoltActionState, Read(weapons, WeaponProtocol.WeaponStateField, 71));

        // The cycle takes the cooldown time; a press before it ends does nothing.
        uint cycled = 71 + (uint)Ceiling(Units(stats.CooldownSeconds));
        weapons.Apply(new WeaponInput(80, Fire, 0, 0));
        weapons.Apply(new WeaponInput(81, 0, 0, 0));
        weapons.Apply(new WeaponInput(cycled, 0, 0, 0));
        Assert.Equal((ulong)WeaponProtocol.IdleState, Read(weapons, WeaponProtocol.WeaponStateField, cycled));
        weapons.Apply(new WeaponInput(cycled + 1, Fire, 0, 0));
        Assert.Equal(2, weapons.ShotsFired);
    }

    [Fact]
    public void A_bolt_cycle_put_away_early_is_done_again_after_the_next_draw()
    {
        (RaidInventory inventory, RaidWeapons weapons, ContainerItem gun) = Armed(BoltSniper, 30);
        ContainerItem unarmed = inventory.Containers[inventory.Loadout].Items[InventoryBlackboard.UnarmedSlot]!;
        Dictionary<Guid, ulong> objects = new() { [gun.Id] = 30, [unarmed.Id] = 34 };
        weapons.Apply(new WeaponInput(31, Fire, 0, 0), objects);
        weapons.Apply(new WeaponInput(32, 0, 0, 0), objects);
        Assert.Equal((ulong)FirearmProtocol.BoltActionState, Read(weapons, WeaponProtocol.WeaponStateField, 32));

        // Empty hands are drawn with most of the cycle left: the gun waits for its bolt again.
        for (uint frame = 33; frame <= 120; frame++)
        {
            weapons.Apply(new WeaponInput(frame, 0, 34, 1), objects);
        }

        Assert.Null(weapons.Firearm);
        Assert.Equal((ulong)FirearmProtocol.WaitForBoltActionState, Read(weapons, WeaponProtocol.WeaponStateField, 120));

        // Drawn again without aiming, it cycles the bolt before it can fire.
        List<ulong> states = [];
        for (uint frame = 121; frame <= 200; frame++)
        {
            weapons.Apply(new WeaponInput(frame, 0, 30, 2), objects);
            states.Add(Read(weapons, WeaponProtocol.WeaponStateField, frame));
        }

        Assert.Equal(BoltSniper, weapons.Firearm);
        Assert.Contains((ulong)FirearmProtocol.BoltActionState, states);
        Assert.Equal(1, weapons.ShotsFired);
    }

    [Fact]
    public void A_pump_shotgun_reloads_one_shell_per_loop_from_its_own_ammunition_until_full()
    {
        (RaidInventory inventory, RaidWeapons weapons, ContainerItem gun) = Armed(PumpShotgun, 20);
        FirearmStats stats = Stats(inventory, gun);
        LoopingReload looping = stats.Firearm.LoopingReload!;
        Assert.True(inventory.SetChamber(gun.Id, 0));
        int index = TestGameData.Items.AmmoIndices[Ammo(gun)];
        int reserve = inventory.Reserve(gun);

        weapons.Apply(new WeaponInput(100, Reload, 0, 0));
        Assert.Equal((ulong)FirearmProtocol.ReloadEnterState, Read(weapons, WeaponProtocol.WeaponStateField, 100));
        uint load = 100 + (uint)Ceiling(Units(looping.EntrySeconds) - Tick) + (uint)Ceiling(Units(looping.LoopSeconds));
        uint loop = (uint)Ceiling(Units(looping.LoopSeconds));
        Run(weapons, 101, load - 1, 0);
        for (int shell = 1; shell <= stats.ClipSize; shell++)
        {
            uint at = load + ((uint)(shell - 1) * loop);
            Run(weapons, at - loop + 1, at - 1, 0);
            Assert.Equal(shell - 1, Loaded(inventory, gun).AmmoInClip);
            weapons.Apply(new WeaponInput(at, 0, 0, 0));
            Assert.Equal((shell, reserve - shell), (Loaded(inventory, gun).AmmoInClip, inventory.Reserve(gun)));
            Assert.Equal(reserve - shell, Reserve(weapons, at, index));
        }

        uint exit = load + ((uint)(stats.ClipSize - 1) * loop);
        Assert.Equal((ulong)FirearmProtocol.ReloadExitState, Read(weapons, WeaponProtocol.WeaponStateField, exit));
        Run(weapons, exit + 1, exit + (uint)Ceiling(Units(looping.ExitSeconds)), 0);
        Assert.False(weapons.HeldItem.Reloading);
        Assert.Equal(1, weapons.ReloadsCompleted);
    }

    [Fact]
    public void A_shot_press_during_a_looping_reload_stops_it_after_the_current_shell()
    {
        (RaidInventory inventory, RaidWeapons weapons, ContainerItem gun) = Armed(PumpShotgun, 20);
        LoopingReload looping = Stats(inventory, gun).Firearm.LoopingReload!;
        Assert.True(inventory.SetChamber(gun.Id, 0));
        weapons.Apply(new WeaponInput(100, Reload, 0, 0));
        uint first = 100 + (uint)Ceiling(Units(looping.EntrySeconds) - Tick) + (uint)Ceiling(Units(looping.LoopSeconds));
        Run(weapons, 101, first + 2, 0);
        weapons.Apply(new WeaponInput(first + 3, Fire, 0, 0));
        Assert.Equal(FirearmProtocol.WantExitReloadMask, Read(weapons, WeaponProtocol.WeaponFlagsField, first + 3) & FirearmProtocol.WantExitReloadMask);
        Assert.Equal(0, weapons.ShotsFired);

        uint second = first + (uint)Ceiling(Units(looping.LoopSeconds));
        Run(weapons, first + 4, second, 0);
        Assert.Equal(2, Loaded(inventory, gun).AmmoInClip);
        Assert.Equal((ulong)FirearmProtocol.ReloadExitState, Read(weapons, WeaponProtocol.WeaponStateField, second));
        Assert.Equal(0UL, Read(weapons, WeaponProtocol.WeaponFlagsField, second) & FirearmProtocol.WantExitReloadMask);
    }

    [Fact]
    public void A_gun_whose_one_round_fills_the_magazine_starts_full_and_keeps_its_rounds()
    {
        (RaidInventory inventory, _, ContainerItem gun) = Armed(EnergyBurstRifle, 15);
        double loaded = inventory.Weight;

        Assert.Equal((Stats(inventory, gun).ClipSize, 15), (gun.AmmoInClip, inventory.Reserve(gun)));
        Assert.True(inventory.SetChamber(gun.Id, 1));
        Assert.Equal(loaded, inventory.Weight, precision: 6);

        // Its magazine cannot be unloaded, so an extraction brings home the rounds outside it alone.
        IReadOnlyList<CarriedItem> home = inventory.CarriedHome(RaidOutcomes.Extracted, out int lost);
        Assert.Equal((15L, 0), (home.Where(item => item.Item.GameAssetId == TestGameData.Items.AssetIds[Ammo(gun)]).Sum(item => item.Item.Amount), lost));
    }

    [Fact]
    public void A_gun_whose_one_round_fills_the_magazine_takes_one_round_from_the_reserve()
    {
        (RaidInventory inventory, RaidWeapons weapons, ContainerItem gun) = Armed(EnergyBurstRifle, 15);
        FirearmStats stats = Stats(inventory, gun);
        Assert.True(stats.Firearm.OneAmmoReloadsFullClip);
        Assert.True(inventory.SetChamber(gun.Id, 0));
        int reserve = inventory.Reserve(gun);

        weapons.Apply(new WeaponInput(100, Reload, 0, 0));
        weapons.Apply(new WeaponInput(100 + (uint)Ceiling(Units(stats.ReloadSeconds) - Tick), 0, 0, 0));
        Assert.Equal((stats.ClipSize, reserve - 1), (Loaded(inventory, gun).AmmoInClip, inventory.Reserve(gun)));
    }

    [Theory]
    [InlineData(Bettina, 3, new[] { Compensator3, VerticalGrip1, LightweightStock }, 32, 1800, 70, 22, new ulong[] { 5, 4, 1 })]
    [InlineData(LowTierRifle, 0, new[] { Compensator1, AngledGrip1, StableStock }, 51, 1800, 360, 12, new ulong[] { 3, 0, 3 })]
    [InlineData(LowTierRifle, 0, new string[0], 51, 1800, 360, 12, new ulong[] { 255, 255, 255 })]
    [InlineData("DA_Item_HandCannon_SingleAction_01", 1, new[] { ExtendedBarrel1 }, 5, 1500, 240, 6, new ulong[] { 6 })]
    [InlineData("DA_Item_Pistol_01", 1, new[] { LightMagazine1 }, 51, 1500, 120, 17, new ulong[] { 255, 0 })]
    public void A_gun_tells_the_clients_its_tier_and_mods_and_the_values_they_give_it(string name, int quality, string[] mods, int fireRate, int reload, int zoom, int clip, ulong[] states)
    {
        (_, RaidWeapons weapons, _) = Armed(name, 60, quality, mods);

        Assert.Equal((ulong)(WeaponProtocol.QualityBias + quality), Read(weapons, WeaponProtocol.WeaponQualityField, Drawn));
        Assert.Equal((ulong)fireRate, Read(weapons, WeaponProtocol.WeaponFireRateField, Drawn));
        Assert.Equal((ulong)reload, Read(weapons, WeaponProtocol.WeaponReloadTimeField, Drawn));
        Assert.Equal((ulong)zoom, Read(weapons, WeaponProtocol.WeaponZoomTimeField, Drawn));
        Assert.Equal((ulong)clip, Read(weapons, WeaponProtocol.WeaponClipSizeField, Drawn));
        Assert.Equal((ulong)states.Length, Read(weapons, WeaponProtocol.WeaponModSlotCountField, Drawn));
        Assert.Equal(states, ModStates(weapons, Drawn));
    }

    [Fact]
    public void A_gun_whose_mods_change_tells_the_client_to_work_its_values_out_again()
    {
        (RaidInventory inventory, RaidWeapons weapons, ContainerItem gun) = Armed(Bettina, 60, 0, Compensator1);
        Assert.Equal(0UL, Read(weapons, FirearmProtocol.ModStatesVersionField, Drawn));
        Run(weapons, 31, 33, 0);
        Assert.Equal(0UL, Read(weapons, FirearmProtocol.ModStatesVersionField, 33));

        Assert.True(inventory.Apply(ShieldTests.Swap(gun.ModContainerId!.Value, 0, inventory.Backpack, 0)));
        weapons.Apply(new WeaponInput(34, 0, 0, 0));

        Assert.Equal(1UL, Read(weapons, FirearmProtocol.ModStatesVersionField, 34));
        Assert.Equal([255UL, 255UL, 255UL], ModStates(weapons, 34));
    }

    [Fact]
    public void A_returned_loadout_holds_the_brought_rounds_out_of_the_gun_and_a_mod_taken_off_it()
    {
        // Fewer rounds than the magazine takes: the raid starts with all of them in the gun and their stack gone.
        const int Brought = 5;
        (RaidInventory inventory, RaidWeapons _, ContainerItem gun) = Armed(Bettina, Brought, 0, Compensator1);
        Assert.Equal((Brought, 0), (Loaded(inventory, gun).AmmoInClip, inventory.Rounds(Ammo(gun))));
        ContainerItem mod = inventory.Containers[gun.ModContainerId!.Value].Items[0]!;
        Assert.True(inventory.Apply(ShieldTests.Swap(gun.ModContainerId!.Value, 0, inventory.Backpack, 0)));

        IReadOnlyList<CarriedItem> home = inventory.CarriedHome(RaidOutcomes.Returned);
        Assert.Empty(home.Single(item => item.Place == CarriedPlaces.MainWeapon).Mods);
        Assert.Contains(home, item => item.Item.InstanceId == mod.Id.ToString("D"));
        Assert.Equal(Brought, home.Where(item => item.Item.GameAssetId == TestGameData.Items.AssetIds[Ammo(gun)]).Sum(item => item.Item.Amount));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(3)]
    public void Each_shot_wears_the_gun_by_the_burn_rate_of_its_tier(int quality)
    {
        (RaidInventory inventory, RaidWeapons weapons, ContainerItem gun) = Armed(LightRifle, 30, quality);
        double wear = Stats(inventory, gun).BurnRate;
        Assert.True(wear > 0);

        weapons.Apply(new WeaponInput(31, Fire, 0, 0));

        Assert.Equal(1, weapons.ShotsFired);
        Assert.Equal(gun.Durability - wear, Loaded(inventory, gun).Durability, precision: 9);
    }

    [Fact]
    public void A_shot_keeps_the_damage_of_the_gun_that_fired_it_after_another_is_drawn()
    {
        (RaidInventory inventory, RaidWeapons weapons, ContainerItem gun) = Armed(LightRifle, 30);
        ContainerItem unarmed = inventory.Containers[inventory.Loadout].Items[InventoryBlackboard.UnarmedSlot]!;
        Dictionary<Guid, ulong> objects = new() { [gun.Id] = 30, [unarmed.Id] = 34 };
        weapons.Apply(new WeaponInput(31, Fire, 0, 0), objects);
        for (uint frame = 32; frame <= 120; frame++)
        {
            weapons.Apply(new WeaponInput(frame, 0, 34, 1), objects);
        }

        Assert.Null(weapons.Firearm);
        FiredShot shot = weapons.Report(1, 120)!;
        Assert.Equal((LightRifle, 1), (shot.Firearm, shot.Number));
        Assert.Equal(Stats(inventory, gun).Damage.Damage.Physical, shot.Damage.Damage.Physical);
    }

    [Fact]
    public void A_gun_moved_out_of_its_slot_is_no_longer_in_hand_before_the_next_input()
    {
        (RaidInventory inventory, RaidWeapons weapons, _) = Armed(LightRifle, 30);
        Assert.True(weapons.HeldItem.Weapon);

        int free = inventory.Containers[inventory.Backpack].Items.ToList().IndexOf(null);
        Assert.True(inventory.Apply(ShieldTests.Swap(inventory.Loadout, InventoryBlackboard.Firearm1Slot, inventory.Backpack, free), out string? rejection), rejection);

        Assert.False(weapons.HeldItem.Weapon);
        weapons.Apply(new WeaponInput(Drawn + 1, Fire, 0, 0));
        Assert.Equal(0, weapons.ShotsFired);
    }
}
