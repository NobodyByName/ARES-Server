using Ares.Raid.Transport;
using Ares.Raid.World.Replication;
using Ares.Structs.Game.Characters;
using Ares.Structs.Net.Replication;

namespace Ares.Raid.World.Players;

/// <summary>
/// The cold that hurts the character, for its own client: an entry of its active effects from when it starts to freeze
/// until it finds shelter, dies or leaves. The entry's tag makes the client show the freezing status.
/// </summary>
public sealed partial class PlayerChannels
{
    // The freezing the client was shown: when it started and its replication id.
    private (double Since, int Id)? _freezingShown;

    // Shows the client that the character started or stopped freezing since the last call.
    private void ServiceFreezing(ReliableSender sender)
    {
        double? freezing = _member.Cold?.FreezingSince;
        if (!_abilitiesGranted || Nullable.Equals(freezing, _freezingShown?.Since))
        {
            return;
        }

        if (_freezingShown is { } shown)
        {
            (StableSubobjectContent removal, _effectKeys) = _raid.State.EffectsRemoved(_player, [shown.Id], _effectKeys);
            sender.Queue(Bunches.Actor(ChannelLayout.Pawn, removal.Write));
            _freezingShown = null;
        }

        if (freezing is not { } since)
        {
            return;
        }

        (StableSubobjectContent addition, _effectKeys, int[] ids) = _raid.State.SelfEffectsAdded(_player, [Effect(FreezingEffect.Definition)], since, _effectKeys);
        sender.Queue(Bunches.Actor(ChannelLayout.Pawn, addition.Write));
        _freezingShown = (since, ids[0]);
    }
}
