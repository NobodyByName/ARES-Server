using Ares.Raid.Transport;
using Ares.Raid.World.Replication;
using Ares.Structs.Game.Characters;
using Ares.Structs.Net.Replication;

namespace Ares.Raid.World.Players;

/// <summary>
/// The character's burns for its own client: each is an entry of its active effects from its start until it is put out.
/// The entry's tag makes the client show the fire; a burn kept going keeps its entry.
/// </summary>
public sealed partial class PlayerChannels
{
    // The burns the client was shown: each effect class's burn start and replication id.
    private Dictionary<string, (double StartedAt, int Id)> _burnsShown = new(StringComparer.Ordinal);

    // The classes of the effects that burn a character.
    private static IEnumerable<string> BurningEffectClasses => BurningEffects.All.Select(effect => effect.Definition.EffectClass);

    // Shows the client the burns that started or were put out since the last call.
    private void ServiceBurning(ReliableSender sender)
    {
        if (!_abilitiesGranted)
        {
            return;
        }

        IReadOnlyList<PlayerBurn> burns = _member.Burning.Burns;
        string[] ended = [.. _burnsShown.Where(shown => !burns.Any(burn => burn.Effect.Definition.EffectClass == shown.Key && burn.StartedAt.Equals(shown.Value.StartedAt)))
            .Select(shown => shown.Key)];
        if (ended.Length > 0)
        {
            (StableSubobjectContent removal, _effectKeys) = _raid.State.EffectsRemoved(_player, [.. ended.Select(effect => _burnsShown[effect].Id)], _effectKeys);
            sender.Queue(Bunches.Actor(ChannelLayout.Pawn, removal.Write));
            foreach (string effect in ended)
            {
                _burnsShown.Remove(effect);
            }
        }

        foreach (PlayerBurn burn in burns.Where(burn => !_burnsShown.ContainsKey(burn.Effect.Definition.EffectClass)))
        {
            (StableSubobjectContent addition, _effectKeys, int[] ids) = _raid.State.SelfEffectsAdded(_player, [Effect(burn.Effect.Definition)], burn.StartedAt, _effectKeys);
            sender.Queue(Bunches.Actor(ChannelLayout.Pawn, addition.Write));
            _burnsShown[burn.Effect.Definition.EffectClass] = (burn.StartedAt, ids[0]);
        }
    }
}
