using Ares.Structs.Game.Inventory;
using Ares.Structs.Game.Movement;
using Ares.Structs.Game.Pendulum;

namespace Ares.Raid.World.Inventory.Firing;

/// <summary>
/// A burst that grows while the trigger is held and fires when it is released (<c>UChargedBurstWeapon</c>). Released
/// before its shortest burst is charged, it fires nothing.
/// </summary>
/// <param name="mechanism">The times and size of the burst.</param>
internal sealed class ChargedBurstFiring(ChargedBurstMechanism mechanism) : WindupFiring(mechanism.HipWindupSeconds, mechanism.NoWindupInCombat)
{
    /// <summary>Slack of the client's own rounding of the charged shots, and the shortest time it charges one in.</summary>
    private const double Tolerance = 1e-4;

    private uint? _chargeStart;

    /// <summary>The end time of the frame the charge started on.</summary>
    internal override IEnumerable<PendulumValue> NodeValues() => _chargeStart is { } start
        ? [new PendulumIntegerValue(FirearmNodes.ChargedBurstStartField, PawnSlideState.TimeBias + ((ulong)start * PawnBlackboard.TimePerTick))]
        : [];

    /// <inheritdoc/>
    private protected override void StartCharge(in FiringTick tick)
    {
        base.StartCharge(tick);
        _chargeStart = tick.Frame;
        Charging(tick);
    }

    /// <inheritdoc/>
    private protected override void Charging(in FiringTick tick)
    {
        tick.Gun.BurstSize = tick.Stats.BurstSize;
        ChargeProgress = Math.Clamp(Elapsed(tick) / Math.Max(FullChargeSeconds(tick.Stats.BurstSize), Tolerance), 0, 1);
    }

    /// <inheritdoc/>
    private protected override bool Release(in FiringTick tick)
    {
        HeldFirearm gun = tick.Gun;
        bool windingUp = gun.State == FirearmProtocol.ChargeEnterState;

        // During the windup the client still counts from the charge before, or from none, which was long ago.
        bool charged = (windingUp && _chargeStart is null) || Elapsed(tick) >= mechanism.FirstChargeSeconds;
        if (!tick.Loaded || !charged)
        {
            return false;
        }

        if (windingUp)
        {
            // It takes that for a charged burst and starts the charge, which the next tick finds too short.
            gun.State = FirearmProtocol.ChargeState;
            _chargeStart = tick.Frame;
            return true;
        }

        Charging(tick);
        gun.ClearTimer(tick.Frame);
        gun.FireCooldownUnits = 0;
        StartFire(tick);
        gun.BurstSize = Burst(tick.Stats.BurstSize);
        return true;
    }

    /// <summary>The shots of a burst charged as far as it is now.</summary>
    private int Burst(int longest)
    {
        double charged = (ChargeProgress * FullChargeSeconds(longest)) - mechanism.FirstChargeSeconds;
        int extra = (int)Math.Floor((charged / Math.Max(mechanism.SecondsPerExtraShot, Tolerance)) + Tolerance);
        return Math.Clamp(mechanism.MinBurst + extra, mechanism.MinBurst, Math.Max(mechanism.MinBurst, longest));
    }

    private double FullChargeSeconds(int longest) => mechanism.FirstChargeSeconds + (Math.Max(longest - mechanism.MinBurst, 0) * mechanism.SecondsPerExtraShot);

    private double Elapsed(in FiringTick tick) => _chargeStart is { } start && tick.Frame > start
        ? (tick.Frame - start) * PawnBlackboard.TickSeconds
        : 0;
}
