using Ares.Raid.World.Inventory;
using Ares.Raid.World.Movement;
using Ares.Structs.Game.Inventory;
using Ares.Structs.Game.Movement;
using Ares.Structs.Game.Pendulum;
using static Ares.Raid.Tests.World.FirearmRig;

namespace Ares.Raid.Tests.World;

/// <summary>Aiming with the gun in hand: when it may, what it does to the movement, and what the inventory state says.</summary>
public sealed class AimingTests
{
    private const uint Press = Drawn + 60;

    [Fact]
    public void Aiming_a_gun_walks_its_holder_and_ends_with_the_control()
    {
        (_, RaidWeapons weapons, _) = Armed("DA_Item_AssaultRifle_LowTier_01", 60);
        Holder holder = new(weapons);
        Assert.False(holder.Step(Press, 0).Zoom);
        HeldItemState aiming = holder.Step(Press + 1, Aim);
        Assert.True(aiming is { Zoom: true, ZoomStarted: true, ForceWalk: true });
        Assert.True(holder.Step(Press + 2, Aim | Fire).Zoom);
        Assert.False(holder.Step(Press + 3, 0).Zoom);
        Assert.False(holder.State.ForceWalk);
    }

    [Fact]
    public void The_toggle_control_aims_until_its_next_press()
    {
        const ulong Toggle = 1UL << FirearmProtocol.ToggleAimDownBit;
        (_, RaidWeapons weapons, _) = Armed("DA_Item_AssaultRifle_LowTier_01", 60);
        Holder holder = new(weapons);
        Assert.True(holder.Step(Press, Toggle).Zoom);
        Assert.True(holder.Step(Press + 1, 0).Zoom);
        Assert.False(holder.Step(Press + 2, Toggle).Zoom);
    }

    [Fact]
    public void A_reload_ends_the_aim_and_a_held_control_aims_again_after_it()
    {
        (RaidInventory inventory, RaidWeapons weapons, ContainerItem gun) = Armed("DA_Item_AssaultRifle_LowTier_01", 60);
        Holder holder = new(weapons);
        holder.Run(Press, Press + 10, Aim | Fire);
        Assert.True(holder.State.Zoom);
        holder.Step(Press + 11, Aim | Reload);
        Assert.False(holder.Step(Press + 12, Aim).Zoom);
        uint done = Press + 13 + (uint)Ceiling(Units(Stats(inventory, gun).ReloadSeconds));
        holder.Run(Press + 13, done, Aim);
        Assert.True(holder.State.Zoom);
    }

    [Fact]
    public void A_sniper_rifle_waits_between_two_aims()
    {
        (RaidInventory inventory, RaidWeapons weapons, ContainerItem gun) = Armed("DA_Item_SniperRifle_BoltAction_Medium_01", 10);
        double wait = Stats(inventory, gun).Firearm.ZoomRetriggerSeconds;
        Assert.Equal(0.35, wait, 6);
        Holder holder = new(weapons);
        holder.Run(Press, Press + 5, Aim);
        Assert.False(holder.Step(Press + 6, 0).Zoom);
        uint again = Press + 6 + (uint)Math.Ceiling(wait / PawnBlackboard.TickSeconds);
        holder.Run(Press + 7, again - 1, Aim);
        Assert.False(holder.State.Zoom);
        Assert.True(holder.Step(again, Aim).Zoom);
    }

    [Fact]
    public void A_railgun_that_charges_keeps_an_aim_but_starts_none()
    {
        const string Railgun = "DA_Item_Special_Railgun_01";
        (_, RaidWeapons fromHip, _) = Armed(Railgun, 20);
        Holder hip = new(fromHip);
        hip.Step(Press, Fire | Pressed);
        hip.Step(Press + 1, Fire | Aim);
        Assert.False(hip.State.Zoom);

        (_, RaidWeapons aimed, _) = Armed(Railgun, 20);
        Holder scoped = new(aimed);
        scoped.Step(Press, Aim);
        scoped.Step(Press + 1, Aim | Fire | Pressed);
        scoped.Step(Press + 2, Aim | Fire);
        Assert.Equal((ulong)FirearmProtocol.ChargeState, Read(aimed, WeaponProtocol.WeaponStateField, Press + 2));
        Assert.True(scoped.State.Zoom);
    }

    [Fact]
    public void Movement_that_blocks_the_aim_ends_it()
    {
        HeldItemState aiming = new() { Zoom = true, ZoomStarted = true, ForceWalk = true };
        HeldItemState ended = HeldItemMovement.EndAim(aiming, 2);
        Assert.True(ended is { Zoom: false, ZoomStarted: false, ForceWalk: false, ZoomEndedAt: 2 });
        Assert.Equal(ended, HeldItemMovement.EndAim(ended, 3));
    }

    [Fact]
    public void The_inventory_state_keeps_a_held_aim_press_and_when_it_was_last_held()
    {
        (_, RaidWeapons weapons, _) = Armed("DA_Item_AssaultRifle_LowTier_01", 60);
        Run(weapons, Press, Press + 2, Aim);
        Run(weapons, Press + 3, Press + 4, 0);
        Assert.NotEqual(0UL, Inventory(weapons, InventoryStateFields.FlagsField, Press + 2) & InventoryStateFields.BufferedSecondaryFireFlag);
        Assert.Equal(0UL, Inventory(weapons, InventoryStateFields.FlagsField, Press + 3) & InventoryStateFields.BufferedSecondaryFireFlag);
        Assert.Equal(PawnSlideState.TimeBias + (ulong)SnapHookUse.Time(Press + 3), Inventory(weapons, InventoryStateFields.BufferedSecondaryFireStartTickField, Press + 4));
    }

    // Each frame of the character restarts the spread its client lets settle while it aims.
    [Theory]
    [MemberData(nameof(EveryFirearmTests.Firearms), MemberType = typeof(EveryFirearmTests))]
    public void A_held_aim_asks_for_no_frame_of_the_character(string gun)
    {
        (_, RaidWeapons weapons, _) = Armed(gun, 10);
        Holder holder = new(weapons);
        holder.Run(Press - 10, Press - 1, 0);
        uint version = weapons.Version;
        holder.Run(Press, Press + 90, Aim);
        Assert.True(holder.State.Zoom);
        Assert.Equal(version, weapons.Version);
    }

    [Theory]
    [InlineData("DA_Item_Special_Railgun_01")]
    [InlineData("DA_Item_Special_BeamRifle_01")]
    [InlineData("DA_Item_BattleRifle_EnergyBurst_01_ChargedBurst")]
    public void An_aimed_charge_asks_for_frames_only_when_the_gun_changes_state(string gun)
    {
        (_, RaidWeapons weapons, _) = Armed(gun, 20);
        Holder holder = new(weapons);
        holder.Run(Press, Press + 10, Aim);
        holder.Step(Press + 11, Aim | Fire | Pressed);
        uint frame = Press + 12;
        while (Read(weapons, WeaponProtocol.WeaponStateField, frame - 1) != FirearmProtocol.ChargeState)
        {
            Assert.True(frame < Press + 60, "it never charged");
            holder.Step(frame++, Aim | Fire);
        }

        uint version = weapons.Version;
        ulong charged = Read(weapons, FirearmProtocol.ChargeProgressField, frame - 1);
        holder.Step(frame, Aim | Fire);
        holder.Step(frame + 1, Aim | Fire);
        Assert.Equal((ulong)FirearmProtocol.ChargeState, Read(weapons, WeaponProtocol.WeaponStateField, frame + 1));
        Assert.True(Read(weapons, FirearmProtocol.ChargeProgressField, frame + 1) > charged, "its charge stood still");
        Assert.Equal(version, weapons.Version);
    }

    private static ulong Inventory(RaidWeapons weapons, int field, uint frame) => weapons.Variables(frame).Single(item => item.Slot == WeaponProtocol.InventorySlot)
        .Values.OfType<PendulumIntegerValue>().Last(value => value.Field == field).Value;

    /// <summary>The gun and the movement of the one who holds it, stepped together as a player's frames are.</summary>
    private sealed class Holder(RaidWeapons weapons)
    {
        private ulong _before;

        internal HeldItemState State { get; private set; }

        internal HeldItemState Step(uint frame, ulong flags)
        {
            const ulong Down = Aim | (1UL << FirearmProtocol.ToggleAimDownBit);
            double time = frame * PawnBlackboard.TickSeconds;
            // Each control's previous state sits in the bit above it.
            WeaponInput input = new(frame, flags | ((_before & Down) << 1), 0, 0);
            _before = flags;
            weapons.Apply(input, mood: new MoodInput(State.Zoom, false, false)
            {
                SecondsSinceAim = time - State.ZoomEndedAt,
            });
            State = HeldItemMovement.Step(State, weapons.HeldItem.With(input), time, PawnBlackboard.TickSeconds);
            return State;
        }

        internal void Run(uint from, uint to, ulong flags)
        {
            for (uint frame = from; frame <= to; frame++)
            {
                Step(frame, flags);
            }
        }
    }
}
