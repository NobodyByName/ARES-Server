using Ares.Common.Game.Inventory;
using Ares.Common.Testing;
using Ares.Raid.World.Inventory;
using Ares.Raid.World.Inventory.Firing;
using Ares.Structs.Game.Inventory;
using static Ares.Raid.Tests.World.FirearmRig;

namespace Ares.Raid.Tests.World;

/// <summary>Edge cases of <see cref="ChargedBurstFiring"/> that do not need game data.</summary>
public sealed class ChargedBurstFiringTests
{
    private static readonly ChargedBurstMechanism s_mechanism = new(
        MinBurst: 1,
        FirstChargeSeconds: 0.5,
        SecondsPerExtraShot: 0.25,
        HipWindupSeconds: 0.2,
        NoWindupInCombat: true);

    private static readonly FirearmStats s_stats = FirearmStats.Of(
        SyntheticFirearms.Ferro with
        {
            BurstSize = 4,
            FiringMode = FiringMode.Burst,
            Mechanism = s_mechanism,
        },
        quality: 0,
        mods: []);

    [Fact]
    public void An_out_of_order_frame_before_charge_start_does_not_underflow_progress_or_fire()
    {
        ChargedBurstFiring firing = new(s_mechanism);
        HeldFirearm gun = new(Guid.NewGuid(), firing);
        LoadedMagazine magazine = new();

        firing.Press(new FiringTick(100, gun, s_stats, new WeaponInput(100, Fire | Pressed | Aim, 0, 0), Zoomed: true, InCombat: false, Aim: null, magazine));
        Assert.Equal(FirearmProtocol.ChargeState, gun.State);
        Assert.Equal(0, firing.ChargeProgress);

        firing.Update(new FiringTick(99, gun, s_stats, new WeaponInput(99, Fire | Aim, 0, 0), Zoomed: true, InCombat: false, Aim: null, magazine));
        Assert.Equal(0, firing.ChargeProgress);

        firing.Update(new FiringTick(99, gun, s_stats, new WeaponInput(99, Aim, 0, 0), Zoomed: true, InCombat: false, Aim: null, magazine));
        Assert.Equal(0, gun.Shots);
        Assert.Equal(WeaponProtocol.IdleState, gun.State);
        Assert.Equal(0, firing.ChargeProgress);
    }

    private sealed class LoadedMagazine : IFirearmMagazine
    {
        public int Rounds(HeldFirearm gun) => 10;

        public bool Broken(HeldFirearm gun) => false;

        public void Fired(in FiringTick tick, double charge)
        {
        }
    }
}
