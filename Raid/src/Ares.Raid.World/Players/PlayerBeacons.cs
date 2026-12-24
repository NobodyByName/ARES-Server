using Ares.Raid.Transport;
using Ares.Raid.World.Actors;
using Ares.Raid.World.Replication;

namespace Ares.Raid.World.Players;

/// <summary>The Emperor Beacons raiders set down as one player sees them, wherever they are: their beam and their place on the map show from afar.</summary>
/// <param name="channels">The channels the beacons share.</param>
internal sealed class PlayerBeacons(ChannelRange channels) : IPlayerFamily
{
    private SpawnedActorChannels<BeaconView> _beacons = new(channels);

    /// <summary>Beacons this client has.</summary>
    public int Ready => _beacons.Ready;

    /// <inheritdoc />
    public IPlayerFamily Copy() => new PlayerBeacons(channels) { _beacons = _beacons.Copy() };

    /// <inheritdoc />
    public bool ChannelFailed(IPlayerChannelsContext player, int channel) => _beacons.Failed(channel);

    /// <inheritdoc />
    public void Service(IPlayerChannelsContext player, ReliableSender sender, double now)
    {
        double world = player.Raid.WorldSeconds(now);
        foreach (RaidBeacon beacon in player.Raid.Beacons.All)
        {
            _beacons.Service(sender, player.Raid.BeaconBunches, beacon.Index, world < beacon.LandsAt ? new BeaconView(beacon.StateAt(world)) : null);
        }
    }
}
