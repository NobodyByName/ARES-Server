using Ares.Raid.World.Movement;
using Ares.Structs.Game.Inventory;
using Ares.Structs.Game.Movement;
using Ares.Structs.Game.Pendulum;

namespace Ares.Raid.World.Inventory;

/// <summary>
/// The inventory state's primary fire buffer (<c>bBufferedPrimaryFire</c>, <c>BufferedFireStartTick</c>). A press of the
/// primary control buffers it, and every frame the control stays held keeps it with that frame as its start; released,
/// it lasts until <see cref="InventoryStateFields.MaxFireBufferTime"/> after its start. Every held item buffers its
/// presses. The item in hand takes the buffer when its primary use starts: a quick-use or hand item on a frame after the
/// hand settled (the draw's last frame does not run the item) with the use allowed and possible, the firearm when it is
/// idle and ready with its fire allowed. A buffered press is how a press made during a draw starts the use once the draw
/// is over.
/// </summary>
public sealed partial class RaidWeapons
{
    private readonly Dictionary<uint, FireBuffer> _bufferByFrame = [];
    private FireBuffer _buffer;

    /// <summary>The fire buffer after a frame's item update.</summary>
    /// <param name="Buffered">Whether a press waits for the item in hand.</param>
    /// <param name="Start">The latest frame that buffered the control, or null before any.</param>
    private readonly record struct FireBuffer(bool Buffered, uint? Start);

    /// <summary>Buffers a press, keeps a held one, or lets a released one run out (the inventory state's update, before the item's).</summary>
    private void BufferFire(WeaponInput input, uint frame)
    {
        if (input.FirePressed || (_buffer.Buffered && input.FireDown))
        {
            _buffer = new FireBuffer(true, frame);
        }
        else if (_buffer is { Buffered: true, Start: { } start } && (ulong)(frame - start) * PawnBlackboard.TimePerTick > InventoryStateFields.MaxFireBufferTime)
        {
            _buffer = _buffer with { Buffered = false };
        }
    }

    /// <summary>The item in hand starts its primary use from the buffered press.</summary>
    private void TakeBufferedFire() => _buffer = _buffer with { Buffered = false };

    /// <summary>
    /// Whether the item in hand runs its update this frame: the hand is settled, and was already on the frame before (the
    /// frame a draw ends on still counts its time down).
    /// </summary>
    private bool ItemUpdates(uint frame, HandState hand) => hand.Phase == WeaponProtocol.EquipPhaseIdle && State(frame - 1).Left == 0;

    /// <summary>
    /// A buffered press a hand item or a quick-use item other than a healing item takes: such items start their primary use
    /// whenever it is allowed (their own rules are the client's).
    /// </summary>
    private void TakeBufferedFireForHandItem(WeaponInput input, uint frame, HandState hand)
    {
        bool plainItem = hand.Current.Node is { } node ? _items.Traits.Of(node.Asset).Healing is null : Active(Equipped(), hand.Current.Item) is null;
        if (_buffer.Buffered && plainItem && ItemUpdates(frame, hand) && input is { AllowPrimary: true, FireBlocked: false })
        {
            TakeBufferedFire();
        }
    }

    /// <summary>A buffered press the firearm in hand takes: idle, ready, not broken and its fire allowed (it fires on a new press).</summary>
    private void TakeBufferedFireForGun(HeldFirearm gun, WeaponInput input, uint frame, HandState hand)
    {
        if (_buffer.Buffered && gun.State == WeaponProtocol.IdleState && Loaded(gun).Durability > 0 && ItemUpdates(frame, hand)
            && input is { AllowPrimary: true, FireBlocked: false })
        {
            TakeBufferedFire();
        }
    }

    /// <summary>Keeps the buffer of a frame for its inventory state; a changed buffer gets a frame.</summary>
    private void RecordFireBuffer(uint frame, FireBuffer before)
    {
        _bufferByFrame[frame] = _buffer;
        _bufferByFrame.Remove(frame - 64);
        if (_buffer != before)
        {
            Version++;
        }
    }

    /// <summary>
    /// The inventory state's buffer fields at a frame: its flag in the flags field (whose other flags keep
    /// <paramref name="flags"/>) and its start, the end time of the frame that last buffered the control (the default
    /// before any).
    /// </summary>
    private List<PendulumIntegerValue> FireBufferValues(uint frame, ulong flags)
    {
        FireBuffer buffer = _bufferByFrame.GetValueOrDefault(frame, _buffer);
        List<PendulumIntegerValue> values =
        [
            new(InventoryStateFields.FlagsField, buffer.Buffered ? flags | InventoryStateFields.BufferedPrimaryFireFlag : flags & ~InventoryStateFields.BufferedPrimaryFireFlag),
        ];
        if (buffer.Start is { } start)
        {
            values.Add(new PendulumIntegerValue(InventoryStateFields.BufferedFireStartTickField, PawnSlideState.TimeBias + (ulong)SnapHookUse.Time(start + 1)));
        }

        return values;
    }
}
