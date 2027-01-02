using Ares.Raid.Transport;
using Ares.Raid.World.Actors;
using Ares.Raid.World.Replication;

namespace Ares.Raid.World.Players;

/// <summary>The devices inside the fallen Emperor on one player's connection, while their client has the level of each. The client moves the platforms on its own.</summary>
/// <param name="channels">The channels of the devices; none on a map without them.</param>
internal sealed class PlayerEmperorInterior(ChannelRange channels) : IPlayerFamily
{
    private PlacedDeviceChannels<EmperorDevice> _devices = new(channels);

    /// <summary>Devices this client has.</summary>
    public int Ready => _devices.Ready;

    /// <inheritdoc />
    public IPlayerFamily Copy()
    {
        PlayerEmperorInterior copy = (PlayerEmperorInterior)MemberwiseClone();
        copy._devices = _devices.Copy();
        return copy;
    }

    /// <inheritdoc />
    public bool ChannelFailed(IPlayerChannelsContext player, int channel) => _devices.Failed(channel);

    /// <inheritdoc />
    public void Service(IPlayerChannelsContext player, ReliableSender sender, double now)
    {
        if (player.Raid is not { Emperor: { } states, EmperorCatalog: { } catalog })
        {
            return;
        }

        for (int device = 0; device < catalog.Count; device++)
        {
            _devices.Service(sender, catalog, device, states.View(device), states.Told(device) && player.LevelVisible(catalog.Level(device)), player.PlacedLevelNames);
        }
    }
}
