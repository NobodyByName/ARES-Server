using Ares.Raid.Transport;
using Ares.Raid.World.Actors;
using Ares.Raid.World.Movement;
using Ares.Raid.World.Replication;

namespace Ares.Raid.World.Players;

/// <summary>
/// The raid's lightning on one player's connection (<see cref="RoundLightning"/>): each bolt once, as soon as it is on its
/// way. The client shows where a bolt's strikes will hit when it gets it, and the strikes at their time. The actor they
/// belong to opens with the world.
/// </summary>
internal sealed class PlayerLightning : IPlayerFamily
{
    // The number of the last bolt the client was sent.
    private int _sent;
    private bool _failed;

    /// <summary>A copy for speculative packet processing; it holds values only.</summary>
    /// <returns>The copy.</returns>
    public PlayerLightning Copy() => (PlayerLightning)MemberwiseClone();

    /// <inheritdoc />
    public bool ChannelFailed(IPlayerChannelsContext player, int channel)
    {
        if (player.Raid.State.LightningActor is not { } actor || channel != actor.Channel)
        {
            return false;
        }

        _failed = true;
        return true;
    }

    /// <inheritdoc />
    public bool TryHandle(IPlayerChannelsContext player, InteractionRequest request, bool repeated, double now) => false;

    /// <inheritdoc />
    public bool Usable(IPlayerChannelsContext player, ulong target) => false;

    /// <inheritdoc />
    public void Service(IPlayerChannelsContext player, ReliableSender sender, double now)
    {
        if (_failed || player.Raid.Lightning?.Storms.Bolts is not [.., { } newest] bolts || newest.Id <= _sent
            || player.Raid.State.LightningActor is not { } actor || !player.Mapped(actor.Guid))
        {
            return;
        }

        foreach (LightningBolt bolt in bolts.Where(bolt => bolt.Id > _sent))
        {
            sender.Queue(Bunches.Actor(actor.Channel, player.Raid.State.LightningContent(bolt)));
        }

        _sent = newest.Id;
    }
}
