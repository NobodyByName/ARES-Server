using Ares.Structs.Game.Inventory;
using Ares.Structs.Game.Pendulum;

namespace Ares.Raid.World.Inventory;

/// <summary>
/// The slots and pages the nodes of a character's guns and quick-use items take in the character state, after the variables
/// it always has. A character without either has none. A new node takes the lowest slot that no other node holds and that was
/// laid out with its size, else a new one on the pages after the others. A slot keeps its place and size once it is laid out,
/// also while it is empty, so a gun can lie after a quick-use item that was there first.
/// </summary>
public sealed class InventorySlots
{
    private const int GunSlots = 2;

    private readonly int?[] _guns = new int?[GunSlots];

    // The slots laid out so far, in order from the first weapon slot on, each from the frame its first node starts.
    private readonly List<(int Position, int Pages, uint From)> _laidOut = [];

    /// <summary>Notes what the weapon slots hold. A gun takes a slot, and keeps it while its weapon slot holds one of the same size.</summary>
    /// <param name="nodes">The node of each weapon slot's gun, or null while it is empty.</param>
    /// <param name="held">Whether a quick-use item's node holds a slot.</param>
    public void SetGuns(IReadOnlyList<FirearmNodeLayout?> nodes, Func<int, bool> held)
    {
        // What no longer fits is let go first: a gun that moves to the other weapon slot finds its own slot free.
        for (int index = 0; index < GunSlots; index++)
        {
            if (_guns[index] is { } slot && nodes[index]?.Pages != Entry(slot).Pages)
            {
                _guns[index] = null;
            }
        }

        for (int index = 0; index < GunSlots; index++)
        {
            if (nodes[index] is { } node)
            {
                _guns[index] ??= Free(node.Pages, 0, held);
            }
        }
    }

    /// <summary>The slot of the gun in a weapon slot, or null while it is empty.</summary>
    /// <param name="index">The weapon slot, from 0.</param>
    public int? Gun(int index) => _guns[index];

    /// <summary>The first page of a slot's node.</summary>
    /// <param name="slot">A slot of a gun or one <see cref="Allocate"/> gave.</param>
    public int Position(int slot) => Entry(slot).Position;

    /// <summary>A slot for a new quick-use item node.</summary>
    /// <param name="pages">Pages the node takes.</param>
    /// <param name="frame">The node's first frame.</param>
    /// <param name="held">Whether another quick-use item's node holds a slot.</param>
    /// <returns>The slot.</returns>
    public int Allocate(int pages, uint frame, Func<int, bool> held) => Free(pages, frame, held);

    /// <summary>The slots laid out that hold no node, in slot order.</summary>
    /// <param name="frame">The frame.</param>
    /// <param name="held">Whether a quick-use item's node holds a slot at the frame.</param>
    public IReadOnlyList<PendulumSlot> Empty(uint frame, Func<int, bool> held) =>
    [
        .. _laidOut.Select((entry, index) => (Slot: WeaponProtocol.FirstWeaponSlot + index, Entry: entry))
            .Where(laid => laid.Entry.From <= frame && !_guns.Contains(laid.Slot) && !held(laid.Slot))
            .Select(laid => new PendulumSlot(laid.Slot, laid.Entry.Position, laid.Entry.Pages, null, [])),
    ];

    private (int Position, int Pages, uint From) Entry(int slot) => _laidOut[slot - WeaponProtocol.FirstWeaponSlot];

    private int Free(int pages, uint frame, Func<int, bool> held)
    {
        int slot = WeaponProtocol.FirstWeaponSlot;
        int end = slot + _laidOut.Count;
        while (slot < end && (Entry(slot).Pages != pages || _guns.Contains(slot) || held(slot)))
        {
            slot++;
        }

        if (slot == end)
        {
            _laidOut.Add((_laidOut.Count == 0 ? WeaponProtocol.FirstWeaponPosition : _laidOut[^1].Position + _laidOut[^1].Pages, pages, frame));
        }

        return slot;
    }
}
