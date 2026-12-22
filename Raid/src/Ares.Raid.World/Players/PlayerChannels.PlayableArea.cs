using Ares.Raid.Transport;
using Ares.Raid.World.Replication;

namespace Ares.Raid.World.Players;

/// <summary>
/// The character's registration to the raid's playable area on its own client: its component is named, then told the area
/// once. The area itself opens with the map's other static actors, before the character.
/// </summary>
public sealed partial class PlayerChannels
{
    private ReliableKey? _playableAreaKey;
    private bool _playableAreaRegistered;

    // Runs only for a possessed character: the client drops the registration of a character it does not control yet, and
    // a second one for the same area changes nothing.
    private void ServicePlayableArea(ReliableSender sender)
    {
        if (_playableAreaRegistered)
        {
            return;
        }

        if (_playableAreaKey is not { } named)
        {
            _playableAreaKey = sender.Queue(Bunches.Exports(_raid.State.PlayableAreaExports(_player), [_player.PlayableAreaAgent]));
            return;
        }

        if (sender.Pending(named))
        {
            return;
        }

        sender.Queue(Bunches.Actor(ChannelLayout.Pawn, _raid.State.PlayableAreaRegistration(_player).Write));
        _playableAreaRegistered = true;
    }
}
