using Ares.Structs.Game.Inventory;
using Ares.Structs.Game.Movement;
using static Ares.Raid.World.Inventory.SimulationUnits;

namespace Ares.Raid.World.Inventory;

/// <summary>One application of a spray that heals.</summary>
/// <param name="Spray">The spray.</param>
/// <param name="OnSelf">Whether it heals the raider who holds it (its primary use).</param>
/// <param name="Ahead">Whether it heals those in front of them (its secondary use).</param>
public readonly record struct SprayApplication(HealthSprayDefinition Spray, bool OnSelf, bool Ahead);

/// <summary>
/// A spray that heals in hand (<c>UHealthSpray</c>). Its two uses run for as long as their controls are held, also both at once, and
/// share one timer: an application comes with the first frame of a use and then once per period, and starting anew does not bring it
/// earlier. Each use wears the spray. An empty one ends its uses and stays in the inventory, where it does not start again.
/// </summary>
public sealed partial class RaidWeapons
{
    // Durability below this is none: the wear of many frames does not add up to exactly what the item had.
    private const double NoDurability = 1e-9;

    private readonly List<SprayApplication> _sprays = [];
    private uint _sprayedUntil;
    private uint _nextSpray;
    private uint _sprayWornAt;
    private double _sprayWear;

    /// <summary>The applications of the spray in hand since the last call, oldest first.</summary>
    /// <returns>The applications.</returns>
    public IReadOnlyList<SprayApplication> TakeSprays()
    {
        if (_sprays.Count == 0)
        {
            return [];
        }

        SprayApplication[] taken = [.. _sprays];
        _sprays.Clear();
        return taken;
    }

    /// <summary>The frames of the spray in use up to an input frame, those the client skipped included.</summary>
    private void Spray(uint frame)
    {
        if ((_using ?? _usingSecondary) is not { } node || UseOf(node) is not { Spray: { } spray })
        {
            return;
        }

        SprayApplication application = new(spray, _using is not null, _usingSecondary is not null);
        uint started = Math.Min(_using?.Uses[^1].Start ?? frame, _usingSecondary?.SecondaryUses[^1].Start ?? frame);
        if (started > _sprayedUntil)
        {
            _sprayedUntil = started - 1;
            _sprayWornAt = started;
        }

        double wear = ((application.OnSelf ? spray.WearPerSecond : 0) + (application.Ahead ? spray.SecondaryWearPerSecond : 0)) * PawnBlackboard.TickSeconds;
        double left = Belt(node.Item)?.Durability ?? 0;
        for (uint at = Math.Max(_sprayedUntil + 1, frame - Math.Min(frame, MostSkippedFrames)); at <= frame; at++)
        {
            _sprayedUntil = at;
            if (at >= _nextSpray)
            {
                _sprays.Add(application);
                _nextSpray = at + Math.Max(1, Frames(spray.ApplicationPeriod));
            }

            _sprayWear += wear;
            if (left - inventory.DurabilityLost(_sprayWear) <= NoDurability)
            {
                Empty(node, frame);
                return;
            }
        }

        if (frame >= _sprayWornAt + Frames(WearStepSeconds))
        {
            WearSpray(node.Item, frame);
            Version++;
        }
    }

    // Nothing is left: what was too little to count goes as well, and both uses end.
    private void Empty(ItemNode node, uint frame)
    {
        _sprayWear += NoDurability;
        WearSpray(node.Item, frame);
        if (_using is { } primary)
        {
            End(primary, primary.Uses[^1], frame, ItemEndUseReason.Cancelled, timed: false);
        }

        if (_usingSecondary is { } secondary)
        {
            EndSecondary(secondary, frame);
        }
    }

    // One of the uses of an item ended on a frame: a spray takes the wear it still owes.
    private void StopSpraying(ItemNode node, uint frame)
    {
        if (UseOf(node) is { Spray: not null })
        {
            WearSpray(node.Item, frame);
        }
    }

    private void WearSpray(Guid item, uint frame)
    {
        inventory.WearCarriedItem(item, _sprayWear);
        _sprayWear = 0;
        _sprayWornAt = frame;
    }
}
