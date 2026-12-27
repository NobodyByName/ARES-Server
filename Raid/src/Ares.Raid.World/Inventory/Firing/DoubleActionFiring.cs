using Ares.Structs.Game.Inventory;
using static Ares.Raid.World.Inventory.SimulationUnits;

namespace Ares.Raid.World.Inventory.Firing;

/// <summary>
/// The trigger of a double action revolver (<c>UDoubleActionFirearm</c>): a press cocks the hammer, and the shot goes once
/// it is back, whether or not the trigger is still held. An aimed shot takes longer and settles before the next one.
/// </summary>
/// <param name="mechanism">The times of the trigger.</param>
internal sealed class DoubleActionFiring(DoubleActionMechanism mechanism) : TriggerFiring
{
    /// <inheritdoc/>
    internal override void Press(in FiringTick tick)
    {
        tick.Gun.State = FirearmProtocol.ChargeState;
        tick.Gun.SetTimer(tick.Frame, (long)Units(tick.Zoomed ? mechanism.AimedTriggerSeconds : mechanism.TriggerSeconds), beforeStep: false);
    }

    /// <inheritdoc/>
    internal override void Update(in FiringTick tick)
    {
        if (tick.Gun.State != FirearmProtocol.ChargeState)
        {
            return;
        }

        if (!tick.Loaded || tick.Broken)
        {
            tick.Gun.Settle(tick.Frame);
        }
        else if (tick.Gun.Remaining(tick.Frame) == 0)
        {
            // A shot whose cooldown still runs goes on the first tick after it.
            StartFire(tick);
        }
    }

    /// <inheritdoc/>
    private protected override void Shoot(in FiringTick tick)
    {
        base.Shoot(tick);
        if (!tick.Zoomed || mechanism.AimedSettleSeconds <= 0)
        {
            return;
        }

        HeldFirearm gun = tick.Gun;
        gun.SetTimer(tick.Frame, (long)(gun.Remaining(tick.Frame) + Units(mechanism.AimedSettleSeconds)), beforeStep: false);
        gun.FireCooldownUnits = gun.Remaining(tick.Frame);
    }
}
