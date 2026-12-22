using Ares.Raid.Transport;
using Ares.Raid.World.Movement;
using Ares.Raid.World.Replication;
using Ares.Structs.Game.Characters;
using Ares.Structs.Game.Inventory;
using Ares.Structs.Net.Replication;

namespace Ares.Raid.World.Players;

/// <summary>
/// The character's electric shock for its own client: the stun and the slow, then the immunity in its active effects, and
/// the speed attribute the slow replaces. While the character is stunned its weapons neither fire, reload, use nor equip
/// anything and no interaction starts; the ones it ran end as the stun starts.
/// </summary>
public sealed partial class PlayerChannels
{
    // The shock the client was shown: its phase, when its stun started, and the replication ids of the phase's effects.
    private ElectrifiedPhase _electrifiedShown;
    private double _electrifiedShownAt;
    private int[] _electrifiedEffects = [];

    // The classes of the effects of an electric shock.
    private static string[] ElectrifiedEffectClasses =>
        [ElectrifiedEffects.Stun.EffectClass, ElectrifiedEffects.Slow.EffectClass, ElectrifiedEffects.Immunity.EffectClass];

    private bool Stunned(double now) => _member.Electrification.IsStunned(_raid.WorldSeconds(now));

    // Shows the client each change of the character's shock: the effects of the phase that ended go, the speed attribute
    // follows the slow, and the effects of the new phase come with the time they started at. A client that gets here late is
    // shown the phase that runs then.
    private void ServiceElectrified(ReliableSender sender, double now)
    {
        if (!_abilitiesGranted)
        {
            return;
        }

        PlayerElectrification shock = _member.Electrification;
        ElectrifiedPhase phase = shock.PhaseAt(_raid.WorldSeconds(now));
        double stunnedAt = phase == ElectrifiedPhase.None ? 0 : shock.StunnedAt;
        if (phase == _electrifiedShown && stunnedAt.Equals(_electrifiedShownAt))
        {
            return;
        }

        if (phase == ElectrifiedPhase.Stunned)
        {
            InterruptInteractions(sender);
            _elevators.Interrupt(this);
            _hatches.Interrupt(this);
        }

        if (_electrifiedEffects.Length > 0)
        {
            (StableSubobjectContent removal, _effectKeys) = _raid.State.EffectsRemoved(_player, _electrifiedEffects, _effectKeys);
            sender.Queue(Bunches.Actor(ChannelLayout.Pawn, removal.Write));
            _electrifiedEffects = [];
        }

        bool slowed = phase == ElectrifiedPhase.Stunned;
        if (slowed != (_electrifiedShown == ElectrifiedPhase.Stunned))
        {
            sender.Queue(Bunches.Actor(ChannelLayout.Pawn, _raid.State.MaxSpeedContent(_player, slowed).Write));
        }

        SelfEffect[] effects = phase switch
        {
            ElectrifiedPhase.Stunned => [Effect(ElectrifiedEffects.Stun), Effect(ElectrifiedEffects.Slow) with { ModifierMagnitudes = [ElectrifiedEffects.SlowMaxSpeedModifier] }],
            ElectrifiedPhase.Immune => [Effect(ElectrifiedEffects.Immunity)],
            _ => [],
        };
        if (effects.Length > 0)
        {
            double startedAt = phase == ElectrifiedPhase.Immune ? shock.ImmuneAt : stunnedAt;
            (StableSubobjectContent addition, _effectKeys, _electrifiedEffects) = _raid.State.SelfEffectsAdded(_player, effects, startedAt, _effectKeys);
            sender.Queue(Bunches.Actor(ChannelLayout.Pawn, addition.Write));
        }

        (_electrifiedShown, _electrifiedShownAt) = (phase, stunnedAt);
    }

    // One input frame's weapon controls, with what the character's movement on the frame before blocks. A stun blocks
    // firing and using an item as the client's own fire block does, and equipping and reloading as the movement does.
    private void ApplyWeapons(WeaponInput input, PlayerMovement? movement, bool stunned)
    {
        WeaponInput controls = stunned ? input with { Flags = input.Flags | (1UL << WeaponProtocol.FireBlockedBit) } : input;
        _member.Weapons.Apply(controls, _frames.ItemObjects, stunned || (movement?.EquipBlocked ?? false), stunned || (movement?.ReloadBlocked ?? false),
            movement?.MoodInput ?? default);
    }
}
