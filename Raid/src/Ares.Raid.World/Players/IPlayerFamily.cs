using Ares.Raid.Transport;

namespace Ares.Raid.World.Players;

/// <summary>
/// One family of world actors on a player's connection (doors, ladders, loot, pickups, ARCs, elevators): it owns what
/// the client has of them and sends them. One the player can use is an <see cref="IUsableFamily"/>; one whose use takes
/// time an <see cref="ITimedFamily"/>. <see cref="PlayerFamilies"/> lists them.
/// </summary>
internal interface IPlayerFamily
{
    /// <summary>A copy for speculative packet processing, which shares nothing the family changes in place with the original.</summary>
    /// <returns>The copy.</returns>
    IPlayerFamily Copy();

    /// <summary>Sends the family's actors and their changes to the client.</summary>
    /// <param name="player">The player's channels.</param>
    /// <param name="sender">The connection's sender.</param>
    /// <param name="now">Raid clock.</param>
    void Service(IPlayerChannelsContext player, ReliableSender sender, double now);

    /// <summary>The client closed a channel; when it is one of the family's, nothing more goes to the actor on it.</summary>
    /// <param name="player">The player's channels.</param>
    /// <param name="channel">The channel.</param>
    /// <returns>True when the channel is one of the family's.</returns>
    bool ChannelFailed(IPlayerChannelsContext player, int channel);
}
