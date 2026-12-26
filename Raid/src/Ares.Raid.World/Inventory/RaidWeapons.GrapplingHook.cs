using Ares.Raid.World.Movement;
using Ares.Structs.Game.Inventory;

namespace Ares.Raid.World.Inventory;

/// <summary>
/// The Grappling Hook in hand. Its use runs in the character's movement (<see cref="GrapplingHookUse"/>); the weapons say
/// when a use starts, whether the item still works, and wear it.
/// </summary>
public sealed partial class RaidWeapons
{
    // The Grappling Hook that was in hand last, and the frame a primary use of it started on that the movement has not run yet.
    private Guid? _grapplingHook;
    private uint _grapplingHookUsed;

    /// <summary>
    /// Wears the Grappling Hook that was in hand last, once for each time its hook let go of what it held on to. At no
    /// durability it can no longer be thrown.
    /// </summary>
    /// <param name="fraction">Durability lost, as a fraction of the maximum.</param>
    public void WearGrapplingHook(double fraction)
    {
        if (_grapplingHook is { } hook && inventory.WearCarriedItem(hook, fraction))
        {
            Version++;
        }
    }

    // The Grappling Hook in hand and not being put away, as the movement reads it.
    private GrapplingHookInHand? GrapplingHook(HandState hand) => GrapplingHookNode(hand) is { } node
        ? new GrapplingHookInHand(Belt(node.Item) is { Durability: > 0 }, _grapplingHookUsed != 0 && _grapplingHookUsed == _frame)
        : null;

    private ItemNode? GrapplingHookNode(HandState hand) =>
        hand.Current.Node is { } node && node.Asset == _items.GrapplingHookIndex && hand.Phase != WeaponProtocol.EquipPhaseUnequipping ? node : null;

    // The item in hand took a buffered press: with the Grappling Hook that starts its use.
    private void StartGrapplingHookUse(uint frame, HandState hand)
    {
        if (GrapplingHookNode(hand) is not null)
        {
            _grapplingHookUsed = frame;
        }
    }
}
