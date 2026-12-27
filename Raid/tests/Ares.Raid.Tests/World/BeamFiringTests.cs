using Ares.Common.Game.Inventory;
using Ares.Common.Testing;
using Ares.Raid.World.Inventory;
using Ares.Raid.World.Inventory.Firing;
using Ares.Structs.Core.Assets;
using Ares.Structs.Game.Inventory;
using Ares.Structs.Game.Pendulum;
using static Ares.Raid.Tests.World.FirearmRig;

namespace Ares.Raid.Tests.World;

/// <summary>Edge cases of <see cref="BeamFiring"/> that do not need game data.</summary>
public sealed class BeamFiringTests
{
    private static readonly BeamMechanism s_mechanism = new(
        ChargeSeconds: 0.2,
        RampPerHit: 0.5,
        RampDecayPerSecond: 1.0);

    private static readonly FirearmStats s_stats = FirearmStats.Of(
        SyntheticFirearms.Ferro with
        {
            Damage = SyntheticFirearms.Ferro.Damage with
            {
                ByCharge = [new FloatCurveKey(0, 10, CurveInterpolation.Linear, 0, 0), new FloatCurveKey(1, 20, CurveInterpolation.Linear, 0, 0)],
            },
            Mechanism = s_mechanism,
        },
        quality: 0,
        mods: []);

    [Fact]
    public void An_out_of_order_frame_does_not_move_the_ramp_timestamp_backward()
    {
        BeamFiring firing = new(s_mechanism);
        HeldFirearm gun = new(Guid.NewGuid(), firing);
        LoadedMagazine magazine = new();

        firing.Update(new FiringTick(100, gun, s_stats, new WeaponInput(100, Fire, 0, 0), Zoomed: true, InCombat: false, Aim: null, magazine));
        firing.Landed();

        firing.Update(new FiringTick(70, gun, s_stats, new WeaponInput(70, Fire, 0, 0), Zoomed: true, InCombat: false, Aim: null, magazine));
        firing.Update(new FiringTick(100, gun, s_stats, new WeaponInput(100, Fire, 0, 0), Zoomed: true, InCombat: false, Aim: null, magazine));

        ulong ramp = Assert.Single(firing.NodeValues(), value => value.Field == FirearmNodes.BeamRampField) is PendulumIntegerValue integer
            ? integer.Value
            : throw new InvalidOperationException("Expected integer ramp field");
        Assert.Equal((ulong)FirearmProtocol.ChargeProgress(0.5), ramp);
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
