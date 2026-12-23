using Ares.Structs.Game.Inventory;
using Ares.Structs.Game.Pendulum;

namespace Ares.Raid.World.Inventory.Firing;

/// <summary>
/// A shotgun whose pellets reach their targets at once (<c>UAdjustableEnergyShotgunItem</c>). The client traces them itself
/// and says what they hit with its next input; until then the shot waits for its hits.
/// </summary>
/// <param name="mechanism">How the range follows the spread.</param>
internal sealed class EnergyShotgunFiring(EnergyShotgunMechanism mechanism) : TriggerFiring
{
    /// <summary>How the range falls from the narrowest to the widest spread: the client's own exponent.</summary>
    private const double RangeExponent = 0.25;

    private IReadOnlyList<PendulumValue> _latest = [];
    private bool _awaited;

    /// <inheritdoc/>
    internal override ulong NodeFlags => _awaited ? PelletHits.AwaitedMask : 0;

    /// <inheritdoc/>
    internal override IEnumerable<PendulumValue> NodeValues() => _latest;

    /// <inheritdoc/>
    internal override void Update(in FiringTick tick)
    {
        base.Update(tick);
        if (_awaited && tick.Pellets is { } pellets)
        {
            _awaited = false;
            _latest = pellets.NodeValues;
            Revision++;
            tick.Magazine.Struck(tick, pellets, double.Lerp(mechanism.NarrowRange, mechanism.WideRange, Math.Pow(pellets.Spread, RangeExponent)));
        }
    }

    /// <inheritdoc/>
    private protected override void Shoot(in FiringTick tick)
    {
        base.Shoot(tick);
        _awaited = true;
    }
}
