using Ares.Raid.Transport;
using Ares.Raid.World.Actors;
using Ares.Raid.World.Replication;

namespace Ares.Raid.World.Players;

/// <summary>
/// The raid's flash freezes on one player's connection (<see cref="FlashFreezeStates"/>): the actor that brings them and the
/// lamps on the shelters, each while the client has its level. A client that joins during one gets it as it is by then.
/// </summary>
internal sealed class PlayerFlashFreezes : IPlayerFamily
{
    private PlacedDeviceChannels<FlashFreezeView> _freezes;
    private PlacedDeviceChannels<bool> _lamps;

    /// <summary>Creates the flash freezes of a connection that has nothing of them yet.</summary>
    /// <param name="freezes">The channel of the actor that brings them; none in a raid without any.</param>
    /// <param name="lamps">The channels of the lamps.</param>
    public PlayerFlashFreezes(ChannelRange freezes, ChannelRange lamps)
    {
        _freezes = new PlacedDeviceChannels<FlashFreezeView>(freezes);
        _lamps = new PlacedDeviceChannels<bool>(lamps);
    }

    /// <summary>Whether the client has the actor that brings them.</summary>
    public bool Ready => _freezes.Ready > 0;

    /// <summary>Lamps this client has.</summary>
    public int Lamps => _lamps.Ready;

    /// <inheritdoc />
    public IPlayerFamily Copy()
    {
        PlayerFlashFreezes copy = (PlayerFlashFreezes)MemberwiseClone();
        copy._freezes = _freezes.Copy();
        copy._lamps = _lamps.Copy();
        return copy;
    }

    /// <inheritdoc />
    public bool ChannelFailed(IPlayerChannelsContext player, int channel) => _freezes.Failed(channel) || _lamps.Failed(channel);

    /// <inheritdoc />
    public void Service(IPlayerChannelsContext player, ReliableSender sender, double now)
    {
        if (player.Raid is not { FlashFreezes: { } freezes, FlashFreezeCatalog: { } catalog })
        {
            return;
        }

        _freezes.Service(sender, catalog, 0, freezes.View, player.LevelVisible(catalog.Cell));
        for (int lamp = 0; lamp < freezes.Lamps; lamp++)
        {
            _lamps.Service(sender, catalog.Lamps, lamp, freezes.Lit(lamp), player.LevelVisible(catalog.Lamps.Cell(lamp)));
        }
    }
}
