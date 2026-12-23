using Ares.Raid.Transport;
using Ares.Raid.World.Inventory;
using Ares.Raid.World.Movement;
using Ares.Raid.World.Replication;
using Ares.Structs.Game.Characters;
using Ares.Structs.Game.Inventory;
using Ares.Structs.Net.Replication;

namespace Ares.Raid.World.Players;

/// <summary>
/// The slowdown of the worn shield for the character's own client: the shield's effects and the speed attributes they lower.
/// The character's simulation takes it once the client has it.
/// </summary>
public sealed partial class PlayerChannels
{
    // The slowdown the client was shown, the replication ids of its effects, and the last bunch of the change while the
    // client has not acknowledged it.
    private ShieldSlowdown _shieldShown = ShieldSlowdown.None;
    private int[] _shieldEffects = [];
    private ReliableKey? _shieldChange;

    // The classes of a shield's speed effects.
    private static string[] ShieldSpeedEffectClasses => [ShieldSpeedEffects.Run.EffectClass, ShieldSpeedEffects.Sprint.EffectClass];

    /// <summary>What the character's simulation takes its shield's slowdown for on its next frame.</summary>
    public ShieldSlowdown MovementShield => _frames.Movement is { } movement ? movement.ShieldAt(movement.Frame + 1) : ShieldSlowdown.None;

    private void ServiceShieldSlowdown(ReliableSender sender, double now)
    {
        if (!_abilitiesGranted)
        {
            return;
        }

        if (_shieldChange is { } change)
        {
            if (sender.Pending(change) || _frames.Movement is not { } movement)
            {
                return;
            }

            movement.SetShield(movement.Frame + 1, _shieldShown);
            _shieldChange = null;
        }

        ShieldSlowdown shield = WornShield();
        if (shield == _shieldShown)
        {
            return;
        }

        if (_shieldEffects.Length > 0)
        {
            (StableSubobjectContent removal, _effectKeys) = _raid.State.EffectsRemoved(_player, _shieldEffects, _effectKeys);
            sender.Queue(Bunches.Actor(ChannelLayout.Pawn, removal.Write));
            _shieldEffects = [];
        }

        _shieldShown = shield;
        _shieldChange = sender.Queue(Bunches.Actor(ChannelLayout.Pawn, _raid.State.ShieldSpeedContent(_player, shield).Write));
        if (shield != ShieldSlowdown.None)
        {
            SelfEffect[] effects =
            [
                Effect(ShieldSpeedEffects.Sprint) with { ModifierMagnitudes = [shield.Sprint] },
                Effect(ShieldSpeedEffects.Run) with { ModifierMagnitudes = [shield.Run] },
            ];
            (StableSubobjectContent addition, _effectKeys, _shieldEffects) = _raid.State.SelfEffectsAdded(_player, effects, _raid.WorldSeconds(now), _effectKeys);
            _shieldChange = sender.Queue(Bunches.Actor(ChannelLayout.Pawn, addition.Write));
        }
    }

    // What the shield the character wears does to its speed; a dead one wears nothing.
    private ShieldSlowdown WornShield()
    {
        RaidInventory inventory = _member.Inventory;
        return _member.Vitals.Status != PlayerStateStatus.Dead && inventory.Shield is { } worn && inventory.Items.Shields.TryGetValue(worn.AssetIndex, out ShieldDefinition? type)
            ? ShieldSlowdown.Of(type, SkilledCharacter.ShieldSlowdownShare(_member.Skills, _raid.GameData.Settings))
            : ShieldSlowdown.None;
    }
}
