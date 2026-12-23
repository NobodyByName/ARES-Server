using Ares.Common.Game.Inventory;
using Ares.Raid.World.Inventory;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Inventory;
using static Ares.Raid.Tests.World.FirearmRig;

namespace Ares.Raid.Tests.World;

/// <summary>The railgun, whose shot goes once the held trigger has charged it and goes through what it hits.</summary>
public sealed class RailgunTests
{
    private const string Railgun = "DA_Item_Special_Railgun_01";

    /// <summary>Energy ammunition carried: a stack holds 5.</summary>
    private const int Rounds = 20;

    private const uint Press = Drawn + 1;

    [Fact]
    public void A_held_trigger_charges_the_shot_and_fires_it()
    {
        (RaidInventory inventory, RaidWeapons weapons, ContainerItem gun) = Armed(Railgun, Rounds);
        FirearmStats stats = Stats(inventory, gun);
        uint shot = Press + (uint)Ceiling(Units(Mechanism(inventory, gun).ChargeSeconds));

        Run(weapons, Press, shot - 1, Fire | Aim);
        Assert.Equal(0, weapons.ShotsFired);
        Assert.Equal((ulong)FirearmProtocol.ChargeState, Read(weapons, WeaponProtocol.WeaponStateField, shot - 1));
        Assert.InRange(Read(weapons, FirearmProtocol.ChargeProgressField, shot - 1), 240UL, 255UL);

        Run(weapons, shot, shot, Fire | Aim);
        Assert.Equal(1, weapons.ShotsFired);
        Assert.Equal(stats.ClipSize - 1, Loaded(inventory, gun).AmmoInClip);

        // The trigger still held fires nothing more: each shot needs its own press.
        Run(weapons, shot + 1, shot + 200, Fire | Aim);
        Assert.Equal(1, weapons.ShotsFired);
        Assert.Equal(0UL, Read(weapons, FirearmProtocol.ChargeProgressField, shot + 200));
    }

    [Fact]
    public void A_release_before_the_shot_is_charged_fires_nothing_and_the_next_press_charges_anew()
    {
        (RaidInventory inventory, RaidWeapons weapons, ContainerItem gun) = Armed(Railgun, Rounds);
        uint charge = (uint)Ceiling(Units(Mechanism(inventory, gun).ChargeSeconds));

        Run(weapons, Press, Press + charge - 1, Fire | Aim);
        Run(weapons, Press + charge, Press + charge, Aim);
        Assert.Equal((ulong)WeaponProtocol.IdleState, Read(weapons, WeaponProtocol.WeaponStateField, Press + charge));

        uint again = Press + charge + 1;
        Run(weapons, again, again + charge - 1, Fire | Aim);
        Assert.Equal(0, weapons.ShotsFired);
        Run(weapons, again + charge, again + charge, Fire | Aim);
        Assert.Equal(1, weapons.ShotsFired);
    }

    [Fact]
    public void From_the_hip_the_charge_waits_for_the_windup()
    {
        (RaidInventory inventory, RaidWeapons weapons, ContainerItem gun) = Armed(Railgun, Rounds);
        RailgunMechanism mechanism = Mechanism(inventory, gun);
        uint charge = Press + (uint)Ceiling(Units(mechanism.HipWindupSeconds));
        uint shot = charge + (uint)Ceiling(Units(mechanism.ChargeSeconds));

        Run(weapons, Press, charge - 1, Fire);
        Assert.Equal((ulong)FirearmProtocol.ChargeEnterState, Read(weapons, WeaponProtocol.WeaponStateField, charge - 1));
        Run(weapons, charge, shot - 1, Fire);
        Assert.Equal(0, weapons.ShotsFired);
        Run(weapons, shot, shot, Fire);
        Assert.Equal(1, weapons.ShotsFired);
    }

    [Fact]
    public void The_charge_shows_the_others_what_it_points_at()
    {
        (_, RaidWeapons weapons, _) = Armed(Railgun, Rounds);
        Vector3D target = new(424000, -513000, -38000);

        weapons.Apply(new WeaponInput(Press, Fire | Aim, 0, 0), aim: new WeaponAim(default, target, new Vector3D(1, 0, 0)));

        double[] axes = [target.X, target.Y, target.Z];
        for (int axis = 0; axis < axes.Length; axis++)
        {
            // The fields hold whole centimetres either side of the world origin, half a step off.
            Assert.Equal(axes[axis], ReadOwn(weapons, FirearmNodes.BeamTargetXField + axis, Press) - 1048576.0, 1.0);
        }
    }

    [Fact]
    public void A_shot_deals_less_to_each_target_behind_the_first_and_stops_after_the_last()
    {
        (RaidInventory inventory, RaidWeapons weapons, ContainerItem gun) = Armed(Railgun, Rounds);
        RailgunMechanism mechanism = Mechanism(inventory, gun);
        FiredShot? fired = null;
        weapons.Fired = first => fired ??= first;
        Run(weapons, Press, Press + 200, Fire | Aim);
        FiredShot shot = fired!;

        Assert.Equal(Stats(inventory, gun).Damage.Damage.Physical, shot.Damage.Damage.Physical);
        Assert.Equal(shot.Damage.Damage.Physical, shot.Behind(0)!.Damage.Damage.Physical);
        Assert.Equal(shot.Damage.Damage.Physical * mechanism.DamagePerHit * mechanism.DamagePerHit, shot.Behind(2)!.Damage.Damage.Physical, 1e-9);
        Assert.NotNull(shot.Behind(mechanism.MaxHits - 1));
        Assert.Null(shot.Behind(mechanism.MaxHits));
    }

    [Fact]
    public void One_round_reloads_the_whole_magazine()
    {
        (RaidInventory inventory, RaidWeapons weapons, ContainerItem gun) = Armed(Railgun, Rounds);
        FirearmStats stats = Stats(inventory, gun);
        Assert.True(inventory.SetChamber(gun.Id, 1));

        Run(weapons, Press, Press, Reload);
        Run(weapons, Press + 1, Press + (uint)Ceiling(Units(stats.ReloadSeconds)), 0);

        Assert.Equal((stats.ClipSize, Rounds - 1), (Loaded(inventory, gun).AmmoInClip, inventory.Reserve(gun)));
    }

    private static RailgunMechanism Mechanism(RaidInventory inventory, ContainerItem gun) => Assert.IsType<RailgunMechanism>(Stats(inventory, gun).Firearm.Mechanism);
}
