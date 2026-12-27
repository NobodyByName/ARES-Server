using Ares.Common.Game.Inventory;
using Ares.Common.Testing;
using Ares.Raid.World.Inventory;
using Ares.Raid.World.Inventory.Firing;
using Ares.Structs.Game.Inventory;

namespace Ares.Raid.Tests.World;

/// <summary>Zero-duration charges through <see cref="WindupFiring"/> never produce NaN charge progress.</summary>
public sealed class WindupFiringTests
{
    [Fact]
    public void Zero_charge_seconds_does_not_produce_nan_charge_progress_and_fires_when_timer_ends()
    {
        RailgunMechanism mechanism = new(ChargeSeconds: 0, HipWindupSeconds: 0, NoWindupInCombat: true, MaxHits: 1, DamagePerHit: 1);
        RailgunFiring firing = new(mechanism);
        HeldFirearm gun = new(Guid.NewGuid(), firing);
        FirearmStats stats = FirearmStats.Of(SyntheticFirearms.Ferro, 0, []);
        StubMagazine magazine = new(rounds: 1);
        WeaponInput held = new(Frame: 10, Flags: FirearmRig.Fire | FirearmRig.Pressed, EquipTarget: 0, EquipChange: 0);

        firing.Press(new FiringTick(10, gun, stats, held, Zoomed: true, InCombat: true, Aim: null, magazine));
        Assert.Equal(FirearmProtocol.ChargeState, gun.State);

        firing.Update(new FiringTick(11, gun, stats, held with { Frame = 11 }, Zoomed: true, InCombat: true, Aim: null, magazine));

        Assert.False(double.IsNaN(firing.ChargeProgress));
        Assert.False(double.IsInfinity(firing.ChargeProgress));
        Assert.Equal(1, firing.ChargeProgress);
        Assert.Equal(1, gun.Shots);
        Assert.Equal(1, magazine.LastCharge);
    }

    private sealed class StubMagazine(int rounds) : IFirearmMagazine
    {
        internal double LastCharge { get; private set; } = double.NaN;

        public int Rounds(HeldFirearm gun) => rounds;

        public bool Broken(HeldFirearm gun) => false;

        public void Fired(in FiringTick tick, double charge)
        {
            rounds--;
            LastCharge = charge;
        }
    }
}
