using Ares.Common.Game.Inventory;
using Ares.Raid.World.Inventory.Handling;
using Ares.Raid.World.Movement;
using Ares.Structs.Game.Inventory;
using Ares.Structs.Game.Pendulum;

namespace Ares.Raid.World.Inventory;

/// <summary>
/// The spread and the recoil of the item in hand, simulated each tick after the item's own update as the client does. They
/// get no frame of their own, but each frame sent for something else holds them, and the client goes on from what it says.
/// </summary>
public sealed partial class RaidWeapons
{
    /// <summary>Ticks whose spread and recoil are kept for their frames.</summary>
    private const int KeptHandling = 64;

    private readonly (uint Frame, WeaponSpread Spread, WeaponRecoil Recoil)[] _handling = new (uint, WeaponSpread, WeaponRecoil)[KeptHandling];
    private (uint Frame, WeaponSpread Spread, WeaponRecoil Recoil) _latestHandling = (0, new WeaponSpread(), new WeaponRecoil());

    /// <summary>Whether the character aims after the latest applied input.</summary>
    private bool _zoomed;

    /// <summary>What the spread and the recoil read on the latest applied input.</summary>
    private HandlingTick _handlingTick;

    /// <summary>
    /// Advances the spread and the recoil over the latest input, and first over the frames the client skipped before it, on
    /// which all went on as on the input before them.
    /// </summary>
    /// <param name="input">The latest input.</param>
    /// <param name="first">The first frame after the input before it.</param>
    /// <param name="motion">What the character did on the tick before.</param>
    private void AdvanceHandling(WeaponInput input, uint first, MoodInput motion)
    {
        for (uint skipped = first; skipped < input.Frame; skipped++)
        {
            AdvanceHandling(skipped, _handlingTick with { Time = SnapHookUse.Time(skipped), Fired = false, AimPitch = 0, AimYaw = 0 });
        }

        ContainerItem? item = Active(Equipped(), _selected);
        HeldFirearm? gun = item is null ? null : Get(item);
        FirearmStats? stats = item is null ? null : Stats(item);
        _handlingTick = new HandlingTick(SnapHookUse.Time(input.Frame), stats, item?.Id, gun?.ModStatesVersion ?? 0, Fired: _firedFrame != 0 && _firedFrame == input.Frame,
            Firing: gun?.State == WeaponProtocol.FiringState && stats?.FiringMode is not (FiringMode.Single or FiringMode.BoltAction),
            ZoomedShot: motion.Zoom || _zoomed, _zoomed, motion.Carriage ?? SpreadState.Standing, motion.Speed, input.TurnPitch, input.TurnYaw);
        AdvanceHandling(input.Frame, _handlingTick);
    }

    private void AdvanceHandling(uint frame, in HandlingTick tick)
    {
        _latestHandling = (frame, _latestHandling.Spread.Advance(data.Items.SpreadSettings, tick), _latestHandling.Recoil.Advance(tick));
        _handling[frame % KeptHandling] = _latestHandling;
    }

    /// <summary>The inventory state's fields of the spread and the recoil at a frame, but for their flags. Only the owner's frames have them.</summary>
    /// <param name="frame">The frame.</param>
    /// <param name="itemObjects">Network ids of the held item objects the client knows.</param>
    private IEnumerable<PendulumIntegerValue> HandlingValues(uint frame, IReadOnlyDictionary<Guid, ulong>? itemObjects)
    {
        (WeaponSpread spread, WeaponRecoil recoil) = Handling(frame);
        return [.. spread.Values(gun => itemObjects?.GetValueOrDefault(gun) ?? 0), .. recoil.Values()];
    }

    /// <summary>The inventory state's flags with those of the spread and the recoil at a frame.</summary>
    /// <param name="frame">The frame.</param>
    /// <param name="flags">The other flags.</param>
    private ulong HandlingFlags(uint frame, ulong flags)
    {
        (WeaponSpread spread, WeaponRecoil recoil) = Handling(frame);
        return (flags & ~WeaponHandlingFields.Flags) | spread.Flags | recoil.Flags;
    }

    /// <summary>The spread and the recoil after a frame; the latest ones for a frame no longer kept.</summary>
    private (WeaponSpread Spread, WeaponRecoil Recoil) Handling(uint frame)
    {
        (uint keptFrame, WeaponSpread spread, WeaponRecoil recoil) = _handling[frame % KeptHandling];
        return keptFrame == frame && frame != 0 ? (spread, recoil) : (_latestHandling.Spread, _latestHandling.Recoil);
    }
}
