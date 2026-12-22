using Ares.Common.Game.Inventory;
using Ares.Raid.World.Inventory;
using Ares.Structs.Game.Inventory;
using Ares.Structs.Game.Movement;
using Ares.Structs.Game.Pendulum;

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
    private const ulong Fire = (1UL << WeaponProtocol.FireDownBit) | (1UL << WeaponProtocol.AllowPrimaryBit);
    private const ulong Pressed = 1UL << WeaponProtocol.FirePressedBit;
    private const ulong Reload = 1UL << WeaponProtocol.ReloadDownBit;
    private const ulong Aim = 1UL << WeaponProtocol.SecondaryDownBit;
    private const long Tick = PawnBlackboard.TimePerTick;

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
        Assert.Equal(FiringMode.Burst, stats.Firearm.FiringMode);
        for (uint frame = 31; frame <= 40; frame++)
        {
            weapons.Apply(new WeaponInput(frame, Fire, 0, 0));
        }

        Assert.Equal(stats.Firearm.BurstSize, weapons.ShotsFired);
        Assert.Equal((ulong)stats.Firearm.BurstSize, Read(weapons, FirearmProtocol.ConsecutiveShotsField, 40));
        Assert.Equal((ulong)stats.Firearm.BurstSize, Read(weapons, WeaponProtocol.WeaponBurstSizeField, 40));

        // A press during the cooldown does nothing; one after it fires the next burst.
        weapons.Apply(new WeaponInput(41, 0, 0, 0));
        weapons.Apply(new WeaponInput(42, Fire, 0, 0));
        Assert.Equal(stats.Firearm.BurstSize, weapons.ShotsFired);
        for (uint frame = 43; frame <= 60; frame++)
        {
            weapons.Apply(new WeaponInput(frame, 0, 0, 0));
        }

        for (uint frame = 61; frame <= 70; frame++)
        {
            weapons.Apply(new WeaponInput(frame, Fire, 0, 0));
        }

        Assert.Equal(2 * stats.Firearm.BurstSize, weapons.ShotsFired);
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
        uint cycled = 71 + (uint)Ceiling(Units(stats.Firearm.CooldownSeconds));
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

    /// <summary>
    /// A loadout gun in hand after the first input, with <paramref name="rounds"/> of its own ammunition carried: one
    /// stack in the loadout, which loads the gun at the raid's start, and the rest picked up.
    /// </summary>
    private static (RaidInventory Inventory, RaidWeapons Weapons, ContainerItem Gun) Armed(string name, int rounds)
    {
        ItemDefinition gun = TestGameData.Data.Items.ByTechnicalName[name];
        ushort ammo = checked((ushort)TestGameData.Items.Traits.Of(gun.UsableIndex).Ammunition!.Value);
        int stack = Math.Min(rounds, TestGameData.Items.MaxAmount(ammo));
        PlayerLoadout loadout = WeaponTests.WithWeapons(weapon: gun.AssetId);
        loadout = loadout with
        {
            Items = [.. loadout.Items.Select(item => item.GameAssetId == TestGameData.Items.HeavyAmmo.AssetId ? item with { GameAssetId = TestGameData.Items.AssetIds[ammo], Amount = stack } : item)],
        };
        RaidInventory inventory = new(TestGameData.Items, loadout);
        for (int left = rounds - stack; left > 0; left -= TestGameData.Items.MaxAmount(ammo))
        {
            int amount = Math.Min(left, TestGameData.Items.MaxAmount(ammo));
            Assert.Equal(amount, inventory.PickUp(new ContainerItem(ammo, Guid.NewGuid(), amount, 1)));
        }

        RaidWeapons weapons = new(inventory, TestGameData.Data);
        weapons.Apply(new WeaponInput(30, 0, 0, 0));
        return (inventory, weapons, inventory.Containers[inventory.Loadout].Items[InventoryBlackboard.Firearm1Slot]!);
    }

    /// <summary>Applies one input per frame from <paramref name="from"/> to <paramref name="to"/>, as the client sends them.</summary>
    private static void Run(RaidWeapons weapons, uint from, uint to, ulong flags)
    {
        for (uint frame = from; frame <= to; frame++)
        {
            weapons.Apply(new WeaponInput(frame, flags, 0, 0));
        }
    }

    private static ushort Ammo(ContainerItem gun) => checked((ushort)TestGameData.Items.Traits.Of(gun.AssetIndex).Ammunition!.Value);

    private static FirearmStats Stats(RaidInventory inventory, ContainerItem gun) => inventory.Firearm(gun)!;

    private static ContainerItem Loaded(RaidInventory inventory, ContainerItem gun) =>
        inventory.Containers[inventory.Loadout].Items.Single(item => item?.Id == gun.Id)!;

    /// <summary>Seconds as the client's time units.</summary>
    private static long Units(double seconds) => (long)Math.Round(seconds * Tick / PawnBlackboard.TickSeconds);

    /// <summary>Ticks a time in units spans, rounded up.</summary>
    private static long Ceiling(long units) => (units + Tick - 1) / Tick;

    private static ulong Read(RaidWeapons weapons, int field, uint frame)
    {
        PendulumVariable node = weapons.Variables(frame).Single(item => item.Slot == WeaponProtocol.FirstWeaponSlot);
        byte[] bytes = PendulumCodec.Default.Value(node.DescriptorId, node.Values);
        return PendulumCodec.Integer(PendulumRegistry.Descriptors[node.DescriptorId].Fields[field], bytes);
    }

    /// <summary>The inventory state's reserve of one ammunition, after encoding the state (the array fits its field).</summary>
    private static int Reserve(RaidWeapons weapons, uint frame, int index)
    {
        PendulumVariable node = weapons.Variables(frame).Single(item => item.Slot == WeaponProtocol.InventorySlot);
        _ = PendulumCodec.Default.Value(node.DescriptorId, node.Values);
        PendulumArrayValue reserve = node.Values.OfType<PendulumArrayValue>().Single(value => value.Field == WeaponProtocol.ReserveArrayField);
        ulong value = ((PendulumIntegerValue)reserve.Elements.Single(element => element.Index == index).Values[0]).Value;
        return unchecked((int)(uint)(value ^ 0x80000000UL));
    }
}
