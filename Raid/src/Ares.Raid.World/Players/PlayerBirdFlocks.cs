using Ares.Raid.Transport;
using Ares.Raid.World.Actors;
using Ares.Raid.World.Replication;

namespace Ares.Raid.World.Players;

/// <summary>
/// The raid's flocks of birds on one player's connection (<see cref="BirdFlockStates"/>): each from the first time it is scared,
/// while the client has its level.
/// </summary>
/// <param name="channels">The channels, one for each flock.</param>
internal sealed class PlayerBirdFlocks(ChannelRange channels) : IPlayerFamily
{
    private PlacedDeviceChannels<bool> _flocks = new(channels);

    /// <summary>Flocks this client has.</summary>
    public int Ready => _flocks.Ready;

    /// <inheritdoc />
    public IPlayerFamily Copy()
    {
        PlayerBirdFlocks copy = (PlayerBirdFlocks)MemberwiseClone();
        copy._flocks = _flocks.Copy();
        return copy;
    }

    /// <inheritdoc />
    public bool ChannelFailed(IPlayerChannelsContext player, int channel) => _flocks.Failed(channel);

    /// <inheritdoc />
    public void Service(IPlayerChannelsContext player, ReliableSender sender, double now)
    {
        if (player.Raid is not { BirdFlocks: { } flocks, BirdFlockCatalog: { } catalog })
        {
            return;
        }

        for (int flock = 0; flock < flocks.Count; flock++)
        {
            if (flocks.Known(flock))
            {
                _flocks.Service(sender, catalog, flock, flocks.Scared(flock), player.LevelVisible(flocks.Cell(flock)));
            }
        }
    }
}
