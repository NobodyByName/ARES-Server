using Ares.Common.Game.Inventory;
using Ares.Common.Testing;
using Ares.Raid.World.Inventory;
using Ares.Raid.World.Inventory.Firing;
using Ares.Structs.Game.Inventory;

namespace Ares.Raid.Tests.World;

/// <summary>A double action revolver stops cocking and settles if it breaks before the hammer falls.</summary>
public sealed class DoubleActionFiringTests
{
    [Fact]
    public void A_broken_revolver_settles_while_cocking_instead_of_firing()
    {
        DoubleActionMechanism mechanism = new(TriggerSeconds: 0.2, AimedTriggerSeconds: 0.3, AimedSettleSeconds: 0.1);
        DoubleActionFiring firing = new(mechanism);
        HeldFirearm gun = new(Guid.NewGuid(), firing);
        FirearmStats stats = FirearmStats.Of(SyntheticFirearms.Ferro, 0, []);
        StubMagazine magazine = new(rounds: 1);
        WeaponInput pressed = new(Frame: 10, Flags: FirearmRig.Fire | FirearmRig.Pressed, EquipTarget: 0, EquipChange: 0);

        firing.Press(new FiringTick(10, gun, stats, pressed, Zoomed: false, InCombat: false, Aim: null, magazine));
        Assert.Equal(FirearmProtocol.ChargeState, gun.State);

        magazine.BrokenState = true;
        firing.Update(new FiringTick(11, gun, stats, pressed with { Frame = 11, Flags = 0 }, Zoomed: false, InCombat: false, Aim: null, magazine));

        Assert.Equal(WeaponProtocol.IdleState, gun.State);
        Assert.Equal(0, gun.Shots);
        Assert.Equal(1, magazine.Rounds(gun));
    }

    private sealed class StubMagazine(int rounds) : IFirearmMagazine
    {
        internal bool BrokenState { get; set; }

        public int Rounds(HeldFirearm gun) => rounds;

        public bool Broken(HeldFirearm gun) => BrokenState;

        public void Fired(in FiringTick tick, double charge) => rounds--;
    }
}
