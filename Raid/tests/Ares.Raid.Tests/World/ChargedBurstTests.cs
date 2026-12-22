using Ares.Raid.World.Inventory;
using Ares.Structs.Game.Inventory;
using Ares.Structs.Game.Movement;
using static Ares.Raid.Tests.World.FirearmRig;

namespace Ares.Raid.Tests.World;

/// <summary>The rifle whose burst grows while the trigger is held and fires when it is released.</summary>
public sealed class ChargedBurstTests
{
    private const string ChargedRifle = "DA_Item_BattleRifle_EnergyBurst_01_ChargedBurst";

    /// <summary>Energy ammunition carried: a stack holds 5.</summary>
    private const int Rounds = 20;

    /// <summary>The press of the trigger.</summary>
    private const uint Press = Drawn + 1;

    [Theory]
    [InlineData(0, 1)]
    [InlineData(1, 2)]
    [InlineData(2, 3)]
    [InlineData(3, 4)]
    [InlineData(9, 4)]
    public void A_longer_hold_fires_a_longer_burst(int extraShots, int expected)
    {
        (RaidInventory inventory, RaidWeapons weapons, ContainerItem gun) = Armed(ChargedRifle, Rounds);
        ChargedBurstMechanism mechanism = Mechanism(inventory, gun);
        uint release = Press + (uint)Ceiling(Units(mechanism.FirstChargeSeconds + (extraShots * mechanism.SecondsPerExtraShot)));

        // Aiming, the charge starts with the press.
        weapons.Apply(new WeaponInput(Press, Fire | Pressed | Aim, 0, 0));
        Assert.Equal((ulong)FirearmProtocol.ChargeState, Read(weapons, WeaponProtocol.WeaponStateField, Press));
        Assert.Equal(PawnSlideState.TimeBias + (Press * (ulong)Tick), ReadOwn(weapons, FirearmNodes.ChargedBurstStartField, Press));
        Run(weapons, Press + 1, release - 1, Fire | Aim);
        Assert.Equal(0, weapons.ShotsFired);

        weapons.Apply(new WeaponInput(release, Aim, 0, 0));
        Assert.Equal(1, weapons.ShotsFired);
        Assert.Equal((ulong)expected, Read(weapons, WeaponProtocol.WeaponBurstSizeField, release));
        Run(weapons, release + 1, release + 60, Aim);
        Assert.Equal(expected, weapons.ShotsFired);
        Assert.Equal(Stats(inventory, gun).ClipSize - expected, Loaded(inventory, gun).AmmoInClip);
    }

    [Fact]
    public void A_release_before_the_first_shot_is_charged_fires_nothing()
    {
        (RaidInventory inventory, RaidWeapons weapons, ContainerItem gun) = Armed(ChargedRifle, Rounds);
        uint release = Press + (uint)Ceiling(Units(Mechanism(inventory, gun).FirstChargeSeconds)) - 1;

        Run(weapons, Press, release - 1, Fire | Aim);
        Assert.InRange(Read(weapons, FirearmProtocol.ChargeProgressField, release - 1), 1UL, 254UL);
        Run(weapons, release, release + 30, Aim);

        Assert.Equal(0, weapons.ShotsFired);
        Assert.Equal((ulong)WeaponProtocol.IdleState, Read(weapons, WeaponProtocol.WeaponStateField, release));
        Assert.Equal(0UL, Read(weapons, FirearmProtocol.ChargeProgressField, release));
    }

    [Fact]
    public void From_the_hip_the_charge_waits_for_the_windup_unless_the_character_fights()
    {
        (RaidInventory inventory, RaidWeapons weapons, ContainerItem gun) = Armed(ChargedRifle, Rounds);
        ChargedBurstMechanism mechanism = Mechanism(inventory, gun);
        uint charge = Press + (uint)Ceiling(Units(mechanism.HipWindupSeconds));

        Run(weapons, Press, charge - 1, Fire);
        Assert.Equal((ulong)FirearmProtocol.ChargeEnterState, Read(weapons, WeaponProtocol.WeaponStateField, charge - 1));
        weapons.Apply(new WeaponInput(charge, Fire, 0, 0));
        Assert.Equal((ulong)FirearmProtocol.ChargeState, Read(weapons, WeaponProtocol.WeaponStateField, charge));

        uint release = charge + (uint)Ceiling(Units(mechanism.FirstChargeSeconds));
        Run(weapons, charge + 1, release - 1, Fire);
        weapons.Apply(new WeaponInput(release, 0, 0, 0));
        Assert.Equal(1, weapons.ShotsFired);

        // The shot put the character in combat: the next charge starts with its press.
        uint again = release + (uint)Ceiling(Units(60 / Stats(inventory, gun).FireRate) + Units(Stats(inventory, gun).CooldownSeconds)) + 3;
        Run(weapons, release + 1, again - 1, 0);
        weapons.Apply(new WeaponInput(again, Fire | Pressed, 0, 0));
        Assert.Equal((ulong)FirearmProtocol.ChargeState, Read(weapons, WeaponProtocol.WeaponStateField, again));
    }

    [Fact]
    public void Released_during_the_windup_it_charges_for_one_tick_and_fires_nothing()
    {
        (_, RaidWeapons weapons, _) = Armed(ChargedRifle, Rounds);
        Run(weapons, Press, Press + 1, Fire);
        Assert.Equal((ulong)FirearmProtocol.ChargeEnterState, Read(weapons, WeaponProtocol.WeaponStateField, Press + 1));

        weapons.Apply(new WeaponInput(Press + 2, 0, 0, 0));
        Assert.Equal((ulong)FirearmProtocol.ChargeState, Read(weapons, WeaponProtocol.WeaponStateField, Press + 2));
        Assert.Equal(PawnSlideState.TimeBias + ((Press + 2) * (ulong)Tick), ReadOwn(weapons, FirearmNodes.ChargedBurstStartField, Press + 2));
        Assert.Equal(0UL, Read(weapons, FirearmProtocol.ChargeProgressField, Press + 2));

        weapons.Apply(new WeaponInput(Press + 3, 0, 0, 0));
        Assert.Equal((ulong)WeaponProtocol.IdleState, Read(weapons, WeaponProtocol.WeaponStateField, Press + 3));
        Run(weapons, Press + 4, Press + 30, 0);
        Assert.Equal(0, weapons.ShotsFired);
    }

    [Fact]
    public void A_reload_stops_the_charge_and_fills_the_magazine()
    {
        (RaidInventory inventory, RaidWeapons weapons, ContainerItem gun) = Armed(ChargedRifle, Rounds);
        uint release = Press + (uint)Ceiling(Units(Mechanism(inventory, gun).FirstChargeSeconds));
        Run(weapons, Press, release - 1, Fire | Aim);
        Run(weapons, release, release + 60, Aim);
        Assert.Equal(Stats(inventory, gun).ClipSize - 1, Loaded(inventory, gun).AmmoInClip);

        uint charge = release + 61;
        Run(weapons, charge, charge + 4, Fire | Aim);
        weapons.Apply(new WeaponInput(charge + 5, Fire | Aim | Reload, 0, 0));
        Assert.True(weapons.HeldItem.Reloading);
        Assert.Equal(0UL, Read(weapons, FirearmProtocol.ChargeProgressField, charge + 5));
        Run(weapons, charge + 6, charge + 6 + (uint)Ceiling(Units(Stats(inventory, gun).ReloadSeconds)), 0);
        Assert.Equal(Stats(inventory, gun).ClipSize, Loaded(inventory, gun).AmmoInClip);
        Assert.Equal(1, weapons.ShotsFired);
    }

    private static ChargedBurstMechanism Mechanism(RaidInventory inventory, ContainerItem gun) =>
        Assert.IsType<ChargedBurstMechanism>(Stats(inventory, gun).Firearm.Mechanism);
}
