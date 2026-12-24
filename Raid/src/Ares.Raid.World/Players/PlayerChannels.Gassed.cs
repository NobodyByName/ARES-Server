using Ares.Raid.Transport;
using Ares.Structs.Game.Characters;

namespace Ares.Raid.World.Players;

/// <summary>
/// The gas the character breathed, for its own client: an entry of its active effects from its first breath until the gas wears
/// off. That it cannot sprint meanwhile goes with the character's carried load (<see cref="ServiceCarriedLoad"/>), the stamina it
/// loses with the rest of its stamina (<see cref="FeedStamina"/>).
/// </summary>
public sealed partial class PlayerChannels
{
    // The gas the client was shown: when it began and its replication id, and the last bunch of the change.
    private (double Since, int[] Ids)? _gassedShown;
    private ReliableKey? _gassedChange;

    // The classes of the effects of gas.
    private static string[] GassedEffectClasses => [GassedEffects.StaminaDrain.EffectClass];

    // Shows the client that the character breathed gas, or that it wore off, since the last call.
    private void ServiceGassed(ReliableSender sender, double now)
    {
        double? since = _member.Gas.SinceAt(_raid.WorldSeconds(now));
        if (!_abilitiesGranted || Nullable.Equals(since, _gassedShown?.Since))
        {
            return;
        }

        if (_gassedShown is { } ended)
        {
            _gassedChange = _effects.Remove(sender, ended.Ids) ?? _gassedChange;
            _gassedShown = null;
        }

        if (since is not { } start)
        {
            return;
        }

        (int[] ids, _gassedChange) = _effects.Add(sender, [Effect(GassedEffects.StaminaDrain)], start);
        _gassedShown = (start, ids);
    }
}
