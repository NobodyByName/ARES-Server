using Ares.Raid.Transport;
using Ares.Raid.World.Loot;
using Ares.Raid.World.Replication;

namespace Ares.Raid.World.Players;

/// <summary>
/// The loot values of the raid's areas on one player's map (<see cref="AreaLootValues"/>): sent once the client has loaded the
/// areas, and again when it loads them anew, since it then has the map's own values again.
/// </summary>
internal sealed class PlayerAreaLootValues : IPlayerFamily
{
    private SpawnedActorChannels<AreaLootValues> _actor = new(new ChannelRange(ChannelLayout.AreaLootValues, 1));

    /// <inheritdoc />
    public IPlayerFamily Copy()
    {
        PlayerAreaLootValues copy = (PlayerAreaLootValues)MemberwiseClone();
        copy._actor = _actor.Copy();
        return copy;
    }

    /// <inheritdoc />
    public bool ChannelFailed(IPlayerChannelsContext player, int channel) => _actor.Failed(channel);

    /// <inheritdoc />
    public void Service(IPlayerChannelsContext player, ReliableSender sender, double now)
    {
        if (player.Raid is { AreaLootValueCatalog: { } catalog, AreaLootValues: { Areas.Count: > 0 } values })
        {
            _actor.Service(sender, catalog, 0, catalog.Cells.All(player.LevelVisible) ? values : null);
        }
    }
}
