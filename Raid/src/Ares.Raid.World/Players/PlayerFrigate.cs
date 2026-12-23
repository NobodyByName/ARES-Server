using Ares.Raid.Transport;
using Ares.Raid.World.Actors;
using Ares.Raid.World.Movement;
using Ares.Raid.World.Replication;

namespace Ares.Raid.World.Players;

/// <summary>
/// The raid's Frigate on one player's connection (<see cref="RoundFrigate"/>). Once the raid has started, the client is told
/// the level the ship is and when it arrives; once it has loaded that level, it gets the actor that flies the ship down,
/// unless the ship is down by then; and at the landing it is told so.
/// </summary>
internal sealed class PlayerFrigate : IPlayerFamily
{
    private bool _told;
    private bool _landed;
    private ReliableKey? _named;
    private bool _descends;
    private bool _failed;

    /// <summary>A copy for speculative packet processing; it holds values only.</summary>
    /// <returns>The copy.</returns>
    public PlayerFrigate Copy() => (PlayerFrigate)MemberwiseClone();

    /// <inheritdoc />
    public bool ChannelFailed(IPlayerChannelsContext player, int channel)
    {
        WorldState state = player.Raid.State;
        if (channel == state.FrigateDescent?.Channel)
        {
            // The client still has to learn of the landing, which is when it shows the whole ship.
            _descends = true;
            return true;
        }

        if (channel != state.FrigateManager?.Channel)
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
        if (_failed || _landed || player.Raid.Frigate is not { EntersAt: not null } frigate
            || player.Raid.State.FrigateManager is not { } manager || !player.Mapped(manager.Guid))
        {
            return;
        }

        WorldState state = player.Raid.State;
        bool landed = frigate.Landed(player.Raid.WorldSeconds(now));
        if (!_told)
        {
            sender.Queue(Bunches.Actor(manager.Channel, state.FrigateArrivalContent(frigate, landed)));
            _told = true;
        }
        else if (landed)
        {
            sender.Queue(Bunches.Actor(manager.Channel, state.FrigateLandedContent()));
        }
        else if (!_descends && player.LevelVisible(frigate.LevelPackage))
        {
            Descend(player.Raid, sender, frigate);
        }

        _landed = landed;
    }

    // Names the ship, which the client has with its level, then opens the actor that flies it down.
    private void Descend(RaidWorld raid, ReliableSender sender, RoundFrigate frigate)
    {
        if (_named is not { } named)
        {
            _named = sender.Queue(Bunches.Exports(raid.Imports.Exports, [raid.Imports.FrigateShip, raid.Imports.FrigateDescent]));
        }
        else if (!sender.Pending(named))
        {
            SpawnedWorldActor descent = raid.State.FrigateDescentActor(frigate);
            sender.Queue(descent.Open(sender.NextSequence(descent.Channel)));
            _descends = true;
        }
    }
}
