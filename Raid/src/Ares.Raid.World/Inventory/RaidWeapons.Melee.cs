using Ares.Raid.World.Movement;
using Ares.Structs.Game.Inventory;
using Ares.Structs.Game.Movement;
using Ares.Structs.Game.Pendulum;
using static Ares.Raid.World.Inventory.SimulationUnits;

namespace Ares.Raid.World.Inventory;

/// <summary>
/// The Raider Tool's attack (<see cref="MeleeSwing"/>): it runs while the tool is settled in the character's hand, and the
/// owner and everyone who sees it get it with the tool's node.
/// </summary>
public sealed partial class RaidWeapons
{
    private readonly Dictionary<uint, MeleeSwing> _swingByFrame = [];
    private MeleeSwing _swing = MeleeSwing.Resting;
    private MeleeStroke? _stroke;
    private uint _swungFrame;

    // Stamina of the attacks that started since a tick of the movement last took it.
    private double _swingCost;

    /// <summary>The Raider Tool's attack after the latest applied input.</summary>
    public MeleeSwing Swing => _swing;

    /// <summary>What the Raider Tool hits along with the latest applied input, once: a repeated input hits nothing again.</summary>
    /// <returns>The stroke, or null when the tool does not hit or its stroke was taken.</returns>
    public MeleeStroke? TakeStroke()
    {
        MeleeStroke? stroke = _stroke;
        _stroke = null;
        return stroke;
    }

    /// <summary>
    /// Something keeps the character from attacking at all (it went down, died, was stunned or an ARC holds on to it): the
    /// attack of the item in hand ends without hitting anything more, and none that waits for it starts.
    /// </summary>
    public void EndAttack()
    {
        (_stroke, _bashStroke) = (null, null);
        MeleeSwing ended = _swing.Interrupt();
        if (ended != _swing)
        {
            _swing = ended;
            _swingByFrame[_frame] = ended;
            Version++;
        }

        if (_active is { } active && _guns.TryGetValue(active, out HeldFirearm? gun) && gun.Bash.Running)
        {
            EndBash(gun, _frame);
        }
    }

    // What the attack does to its holder's movement: nothing while the tool does not run.
    private MeleeMovement? SwingMovement => _swungFrame != 0 && _swungFrame == _frame
        ? new MeleeMovement(_swing.BlocksActions, _swing.BlocksSprint, _swingCost)
        : null;

    /// <summary>One tick of the tool: it attacks while it is in hand and ends its attack when it has left it.</summary>
    private void UpdateSwing(WeaponInput input, uint frame, HandState hand, MoodInput mood)
    {
        MeleeSwing before = _swing;
        _stroke = null;
        if (!ToolInHand(hand))
        {
            _swing = _swing.PutAway();
        }
        else if (ItemUpdates(frame, hand))
        {
            MeleeInput controls = new(SnapHookUse.Time(frame + 1), input.FirePressed, input.AnySecondaryPressed, input.FireBlocked || mood.FireBlocked, mood.Exhausted);
            _swing = _swing.Step(controls, _items.RaiderToolAttacks);
            _stroke = _swing.Stroke(controls.Time, _items.RaiderToolAttacks);
            _swingCost += _swing.StaminaCost;
            _swungFrame = frame;
        }

        _swingByFrame[frame] = _swing;
        _swingByFrame.Remove(frame - 64);
        if (_swing with { StaminaCost = 0 } != before with { StaminaCost = 0 })
        {
            Version++;
        }
    }

    /// <summary>Whether the Raider Tool is in hand, also while it is being put away.</summary>
    private bool ToolInHand(HandState hand) => hand.Current is { Node: null, Item: { } item } && item == Hand(InventoryBlackboard.MeleeSlot)?.Id;

    /// <summary>The attack in the tool's node at a frame; nothing before the first one.</summary>
    private IEnumerable<PendulumValue> SwingValues(uint frame)
    {
        MeleeSwing swing = _swingByFrame.GetValueOrDefault(frame, _swing);
        if (swing.PrimaryBuffered || swing.SecondaryBuffered)
        {
            yield return new PendulumIntegerValue(HandItemFields.RaiderToolFlagsField,
                (swing.PrimaryBuffered ? HandItemFields.RaiderToolBufferedPrimaryFlag : 0) | (swing.SecondaryBuffered ? HandItemFields.RaiderToolBufferedSecondaryFlag : 0));
        }

        if (swing.Attack is not { } attack)
        {
            yield break;
        }

        yield return new PendulumIntegerValue(HandItemFields.RaiderToolAttackTimeField, PawnSlideState.TimeBias + (ulong)swing.StartedAt);
        yield return new PendulumIntegerValue(HandItemFields.RaiderToolAttackOffsetField, Signed(swing.Offset));
        yield return new PendulumIntegerValue(HandItemFields.RaiderToolAttackPhaseField, (ulong)swing.Phase);
        yield return new PendulumIntegerValue(HandItemFields.RaiderToolAttackField, PendulumNames.Value(attack));
    }
}
