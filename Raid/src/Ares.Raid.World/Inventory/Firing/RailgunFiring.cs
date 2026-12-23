using Ares.Structs.Game.Inventory;
using Ares.Structs.Game.Pendulum;
using static Ares.Raid.World.Inventory.SimulationUnits;

namespace Ares.Raid.World.Inventory.Firing;

/// <summary>
/// A shot that goes once the held trigger has charged it (<c>URailgunItem</c>), with a beam that shows the others where it
/// will go. A release before that fires nothing.
/// </summary>
/// <param name="mechanism">The times of the charge.</param>
internal sealed class RailgunFiring(RailgunMechanism mechanism) : WindupFiring(mechanism.HipWindupSeconds, mechanism.NoWindupInCombat)
{
    /// <inheritdoc/>
    internal override IEnumerable<PendulumValue> NodeValues() => BeamTarget is { } target
        ? AimProtocol.BeamTarget(FirearmNodes.Railgun.Descriptor, FirearmNodes.BeamTargetXField, target)
        : [];

    /// <inheritdoc/>
    internal override void Update(in FiringTick tick)
    {
        base.Update(tick);
        if (tick.Gun.State is FirearmProtocol.ChargeEnterState or FirearmProtocol.ChargeState)
        {
            BeamTarget = tick.Aim?.Target ?? BeamTarget;
        }
    }

    /// <summary>An aim does not start during the charge (<c>bBlockEnterAdsOnCharge</c>); one that runs goes on.</summary>
    internal override bool AllowsAim(int state, bool aiming) =>
        aiming || state is not (FirearmProtocol.ChargeEnterState or FirearmProtocol.ChargeState);

    /// <inheritdoc/>
    private protected override void StartCharge(in FiringTick tick)
    {
        base.StartCharge(tick);
        tick.Gun.SetTimer(tick.Frame, (long)Units(mechanism.ChargeSeconds), beforeStep: false);
    }

    /// <inheritdoc/>
    private protected override void Charging(in FiringTick tick) => FireOnceCharged(tick, mechanism.ChargeSeconds);
}
