using Ares.Raid.Transport;
using Ares.Structs.Game.Characters;

namespace Ares.Raid.World.Players;

/// <summary>
/// The seat of an extraction capsule, for the client of the character in it: an entry of its active effects from when it sits
/// until it is out, which takes its movement, jumps, weapons and item changes.
/// </summary>
public sealed partial class PlayerChannels
{
    // The replication ids of the seat's effect the client was shown; null while it has none.
    private int[]? _seatedShown;

    // The classes of the effects of a seat.
    private static string[] SeatedEffectClasses => [ExtractingEffects.Immobilized.EffectClass];

    // Shows the client that the character sat down in a capsule, or got out of it, since the last call.
    private void ServiceSeated(ReliableSender sender, double now)
    {
        bool seated = _member.Seated;
        if (!_abilitiesGranted || seated == (_seatedShown is not null))
        {
            return;
        }

        if (_seatedShown is { } ended)
        {
            _effects.Remove(sender, ended);
            _seatedShown = null;
            return;
        }

        (_seatedShown, _) = _effects.Add(sender, [Effect(ExtractingEffects.Immobilized)], _raid.WorldSeconds(now));
    }
}
