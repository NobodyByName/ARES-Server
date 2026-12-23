using Ares.Common.Game.Inventory;
using Ares.Raid.World.Inventory;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Inventory;
using Ares.Structs.Game.Movement;
using static Ares.Raid.Tests.World.FirearmRig;

namespace Ares.Raid.Tests.World;

/// <summary>The beam rifle, whose beam starts once the held trigger has charged it and lasts while it is held.</summary>
public sealed class BeamRifleTests
{
    private const string BeamRifle = "DA_Item_Special_BeamRifle_01";
    private const string RampingBeamRifle = "DA_Item_Special_BeamRifle_01_RampingDamage";

    /// <summary>Energy ammunition carried: a stack holds 5.</summary>
    private const int Rounds = 20;

    private const uint Press = Drawn + 1;

    [Fact]
    public void A_held_trigger_charges_the_beam_which_then_fires_until_the_release()
    {
        (RaidInventory inventory, RaidWeapons weapons, ContainerItem gun) = Armed(BeamRifle, Rounds);
        FirearmStats stats = Stats(inventory, gun);
        uint start = Press + (uint)Ceiling(Units(Mechanism(inventory, gun).ChargeSeconds));
        uint tenth = start + (uint)Ceiling(Units(9 * 60 / stats.FireRate));

        Run(weapons, Press, start - 1, Fire);
        Assert.Equal((0, (ulong)FirearmProtocol.ChargeState), (weapons.ShotsFired, Read(weapons, WeaponProtocol.WeaponStateField, start - 1)));
        Run(weapons, start, start, Fire);
        Assert.Equal((1, (ulong)WeaponProtocol.FiringState), (weapons.ShotsFired, Read(weapons, WeaponProtocol.WeaponStateField, start)));
        Run(weapons, start + 1, tenth, Fire);
        Assert.InRange(weapons.ShotsFired, 9, 11);

        int fired = weapons.ShotsFired;
        Run(weapons, tenth + 1, tenth + 60, 0);
        Assert.InRange(weapons.ShotsFired, fired, fired + 1);
        Assert.Equal((ulong)WeaponProtocol.IdleState, Read(weapons, WeaponProtocol.WeaponStateField, tenth + 60));
        Assert.Equal(stats.ClipSize - weapons.ShotsFired, Loaded(inventory, gun).AmmoInClip);
    }

    [Fact]
    public void A_release_before_the_beam_is_charged_fires_nothing()
    {
        (RaidInventory inventory, RaidWeapons weapons, ContainerItem gun) = Armed(BeamRifle, Rounds);
        uint start = Press + (uint)Ceiling(Units(Mechanism(inventory, gun).ChargeSeconds));

        Run(weapons, Press, start - 1, Fire);
        Run(weapons, start, start + 60, 0);

        Assert.Equal(0, weapons.ShotsFired);
        Assert.Equal((ulong)WeaponProtocol.IdleState, Read(weapons, WeaponProtocol.WeaponStateField, start));
    }

    [Fact]
    public void The_others_see_what_the_beam_points_at_while_it_fires()
    {
        (RaidInventory inventory, RaidWeapons weapons, ContainerItem gun) = Armed(BeamRifle, Rounds);
        uint start = Press + (uint)Ceiling(Units(Mechanism(inventory, gun).ChargeSeconds));
        Run(weapons, Press, start, Fire);
        uint version = weapons.Version;

        weapons.Apply(new WeaponInput(start + 1, Fire, 0, 0), aim: new WeaponAim(default, new Vector3D(1000, 2000, 3000), new Vector3D(1, 0, 0)));

        Assert.Equal(2000, ReadOwn(weapons, FirearmNodes.BeamTargetXField + 1, start + 1) - 1048576.0, 1.0);
        // It goes out with the character's movement, which the others get anyway; its own client needs no frame for it.
        Assert.Equal(version, weapons.Version);
    }

    [Fact]
    public void Hits_raise_the_damage_of_a_ramping_beam_and_time_lowers_it()
    {
        (RaidInventory inventory, RaidWeapons weapons, ContainerItem gun) = Armed(RampingBeamRifle, Rounds);
        FirearmStats stats = Stats(inventory, gun);
        BeamMechanism mechanism = Mechanism(inventory, gun);
        uint start = Press + (uint)Ceiling(Units(mechanism.ChargeSeconds));
        Run(weapons, Press, start, Fire);
        FiredShot first = weapons.Report(1, start)!;
        double cold = first.Damage.Damage.Physical;
        Assert.Equal(stats.Damage.At(0).Damage.Physical, cold, 1e-9);

        // Enough hits fill the ramp; the next shot deals the most.
        for (int hit = 0; hit < 20; hit++)
        {
            weapons.Landed(first);
        }

        uint next = start + 1;
        while (weapons.ShotsFired < 2)
        {
            Run(weapons, next, next, Fire);
            next++;
        }

        double most = stats.Damage.At(1).Damage.Physical;
        Assert.InRange(weapons.Report(2, next - 1)!.Damage.Damage.Physical, most * 0.98, most);
        Assert.True(most > cold);
        Assert.InRange(ReadOwn(weapons, FirearmNodes.BeamRampField, next - 1), 245UL, 255UL);
        Assert.Equal(PawnSlideState.TimeBias + ((next - 1) * (ulong)Tick), ReadOwn(weapons, FirearmNodes.BeamRampTimeField, next - 1));

        uint cooled = next + (uint)Ceiling(Units(1.1 / mechanism.RampDecayPerSecond));
        Run(weapons, next, cooled, 0);
        Assert.Equal(0UL, ReadOwn(weapons, FirearmNodes.BeamRampField, cooled));
    }

    [Fact]
    public void A_plain_beam_deals_its_damage_whatever_it_hit_before()
    {
        (RaidInventory inventory, RaidWeapons weapons, ContainerItem gun) = Armed(BeamRifle, Rounds);
        uint start = Press + (uint)Ceiling(Units(Mechanism(inventory, gun).ChargeSeconds));
        Run(weapons, Press, start, Fire);
        weapons.Landed(weapons.Report(1, start)!);
        Run(weapons, start + 1, start + 30, Fire);

        Assert.True(weapons.ShotsFired > 1);
        Assert.Equal(Stats(inventory, gun).Damage.Damage.Physical, weapons.Report(2, start + 30)!.Damage.Damage.Physical);
    }

    private static BeamMechanism Mechanism(RaidInventory inventory, ContainerItem gun) => Assert.IsType<BeamMechanism>(Stats(inventory, gun).Firearm.Mechanism);
}
