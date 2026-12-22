using Ares.Raid.Transport;
using Ares.Raid.World.Replication;
using Ares.Structs.Net.Replication;

namespace Ares.Raid.World.Players;

/// <summary>
/// The character's skills for its own client: the effects of the skills that change an attribute, among the character's
/// active effects for the whole raid. The client reads the other skills from the pawn frames (<see cref="CharacterSkills.InFrames"/>).
/// </summary>
public sealed partial class PlayerChannels
{
    private bool _skillEffectsShown;

    // The classes of the skills' effects.
    private IEnumerable<string> SkillEffectClasses => _member.Skills.Effects.Select(effect => effect.Definition.EffectClass);

    private void ServiceSkillEffects(ReliableSender sender, double now)
    {
        if (_skillEffectsShown || !_abilitiesGranted)
        {
            return;
        }

        _skillEffectsShown = true;
        if (_member.Skills.Effects.Count == 0)
        {
            return;
        }

        SelfEffect[] effects =
        [
            .. _member.Skills.Effects.Select(effect => Effect(effect.Definition) with { ModifierMagnitudes = [.. effect.Magnitudes.Select(magnitude => (float)magnitude)] }),
        ];
        (StableSubobjectContent addition, _effectKeys, _) = _raid.State.SelfEffectsAdded(_player, effects, _raid.WorldSeconds(now), _effectKeys);
        sender.Queue(Bunches.Actor(ChannelLayout.Pawn, addition.Write));
    }
}
