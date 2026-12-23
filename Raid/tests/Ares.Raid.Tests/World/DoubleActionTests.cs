using Ares.Common.Game.Inventory;
using Ares.Raid.World.Inventory;
using Ares.Structs.Game.Inventory;
using static Ares.Raid.Tests.World.FirearmRig;

namespace Ares.Raid.Tests.World;

/// <summary>The double action revolver: its trigger cocks the hammer before each shot, longer while aiming.</summary>
public sealed class DoubleActionTests
{
    private const string Snubnose = "DA_Item_HandCannon_DoubleAction_Snubnose_01";

    [Fact]
    public void A_press_cocks_the_hammer_and_the_shot_follows_even_when_the_trigger_is_released()
    {
        (RaidInventory inventory, RaidWeapons weapons, ContainerItem gun) = Armed(Snubnose, 30);
        uint shot = 31 + (uint)Ceiling(Units(Mechanism(inventory, gun).TriggerSeconds));

        weapons.Apply(new WeaponInput(31, Fire | Pressed, 0, 0));
        Assert.Equal((ulong)FirearmProtocol.ChargeState, Read(weapons, WeaponProtocol.WeaponStateField, 31));
        Run(weapons, 32, shot - 1, 0);
        Assert.Equal(0, weapons.ShotsFired);

        weapons.Apply(new WeaponInput(shot, 0, 0, 0));
        Assert.Equal(1, weapons.ShotsFired);
        Assert.Equal(Stats(inventory, gun).ClipSize - 1, Loaded(inventory, gun).AmmoInClip);
        Assert.Equal((ulong)WeaponProtocol.FiringState, Read(weapons, WeaponProtocol.WeaponStateField, shot));
        Assert.Equal(Stats(inventory, gun).Firearm.Damage.Physical, weapons.Report(1, shot)!.Damage.Damage.Physical);
    }

    [Fact]
    public void An_aimed_shot_cocks_longer_and_settles_before_the_next_one()
    {
        (RaidInventory inventory, RaidWeapons weapons, ContainerItem gun) = Armed(Snubnose, 30);
        DoubleActionMechanism mechanism = Mechanism(inventory, gun);
        long cocking = Units(mechanism.AimedTriggerSeconds);
        uint shot = 31 + (uint)Ceiling(cocking);

        weapons.Apply(new WeaponInput(31, Fire | Pressed | Aim, 0, 0));
        Run(weapons, 32, shot - 1, Aim);
        Assert.Equal(0, weapons.ShotsFired);
        weapons.Apply(new WeaponInput(shot, Aim, 0, 0));
        Assert.Equal(1, weapons.ShotsFired);

        // The time between shots starts when the hammer fell, and the settle time comes on top.
        long left = Units(60 / Stats(inventory, gun).FireRate) + Units(mechanism.AimedSettleSeconds) - (Ceiling(cocking) * Tick) + cocking;
        Assert.Equal((ulong)left, Read(weapons, WeaponProtocol.WeaponFireCooldownField, shot));

        // A press inside that time does nothing; the first one after it cocks the hammer again.
        uint ready = shot + (uint)Ceiling(left);
        weapons.Apply(new WeaponInput(shot + 2, Fire | Pressed | Aim, 0, 0));
        Run(weapons, shot + 3, ready + 20, Aim);
        Assert.Equal(1, weapons.ShotsFired);
        weapons.Apply(new WeaponInput(ready + 21, Fire | Pressed | Aim, 0, 0));
        Run(weapons, ready + 22, ready + 21 + (uint)Ceiling(cocking), Aim);
        Assert.Equal(2, weapons.ShotsFired);
    }

    [Fact]
    public void An_empty_revolver_reloads_instead_of_cocking()
    {
        (RaidInventory inventory, RaidWeapons weapons, ContainerItem gun) = Armed(Snubnose, 30);
        FirearmStats stats = Stats(inventory, gun);
        uint frame = 31;
        for (int shot = 0; shot < stats.ClipSize; shot++)
        {
            weapons.Apply(new WeaponInput(frame, Fire | Pressed, 0, 0));
            Run(weapons, frame + 1, frame + 40, 0);
            frame += 41;
        }

        Assert.Equal(0, Loaded(inventory, gun).AmmoInClip);
        weapons.Apply(new WeaponInput(frame, Fire | Pressed, 0, 0));
        Assert.Equal((ulong)WeaponProtocol.DryFireState, Read(weapons, WeaponProtocol.WeaponStateField, frame));
        Run(weapons, frame + 1, frame + 1 + (uint)Ceiling(Units(stats.Firearm.AutoReloadDelaySeconds) + Units(stats.ReloadSeconds)), 0);
        Assert.Equal(stats.ClipSize, Loaded(inventory, gun).AmmoInClip);
        Assert.Equal(stats.ClipSize, weapons.ShotsFired);
    }

    private static DoubleActionMechanism Mechanism(RaidInventory inventory, ContainerItem gun) =>
        Assert.IsType<DoubleActionMechanism>(Stats(inventory, gun).Firearm.Mechanism);
}
