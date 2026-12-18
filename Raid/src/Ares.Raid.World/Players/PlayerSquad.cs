using Ares.Raid.Transport;
using Ares.Raid.World.Movement;
using Ares.Raid.World.Replication;

namespace Ares.Raid.World.Players;

/// <summary>
/// The player's squadmates in the player's squad, once the join sequence delivered the squad with the player's own
/// member: each squadmate who joins the raid gets a member, then the squad lists it and the game state's roster names
/// its player state. A member links to its player state once the client has that player state.
/// </summary>
internal sealed class PlayerSquad : IPlayerFamily
{
    // Squadmates whose member the client has, in slot order; those whose member names their player state; how many
    // members the squad's list and how many player states the roster names.
    private List<WorldPlayer> _members = [];
    private HashSet<long> _linked = [];
    private int _listed;
    private int _rostered;
    private ReliableKey[] _keys = [];

    /// <summary>A copy for speculative packet processing.</summary>
    /// <returns>The copy.</returns>
    public PlayerSquad Copy()
    {
        PlayerSquad copy = (PlayerSquad)MemberwiseClone();
        copy._members = [.. _members];
        copy._linked = [.. _linked];
        copy._keys = [.. _keys];
        return copy;
    }

    /// <inheritdoc />
    public void Service(IPlayerChannelsContext player, ReliableSender sender, double now)
    {
        if (player.Phase < DeliveryPhase.PlayerPropertiesPending || _keys.Any(sender.Pending))
        {
            return;
        }

        WorldState state = player.Raid.State;
        WorldPlayer[] joined = [.. state.Squadmates(player.Player).Where(mate => !_members.Exists(member => member.Principal.UserId == mate.Principal.UserId))];
        if (joined.Length > 0)
        {
            // A member is listed only once the client created it.
            ulong[] states = [.. joined.Where(mate => player.Mapped(mate.PlayerState)).Select(mate => mate.PlayerState)];
            _keys = [sender.Queue(Bunches.Actor(ChannelLayout.Squad, writer =>
            {
                foreach (WorldPlayer mate in joined)
                {
                    state.SquadMemberContent(mate, states).Write(writer);
                }
            }))];
            _members = [.. _members.Concat(joined).OrderBy(member => member.SquadSlot)];
            _linked.UnionWith(joined.Where(mate => states.Contains(mate.PlayerState)).Select(mate => mate.Principal.UserId));
            return;
        }

        List<ReliableKey> keys = [];
        if (_listed != _members.Count)
        {
            WorldPlayer[] members = [.. _members.Append(player.Player).OrderBy(member => member.SquadSlot)];
            keys.Add(sender.Queue(Bunches.Actor(ChannelLayout.Squad, state.SquadMembers(player.Player, members, []))));
            _listed = _members.Count;
        }

        WorldPlayer[] linking = [.. _members.Where(mate => !_linked.Contains(mate.Principal.UserId) && player.Mapped(mate.PlayerState))];
        if (linking.Length > 0)
        {
            keys.Add(sender.Queue(Bunches.Actor(ChannelLayout.Squad, writer =>
            {
                foreach (WorldPlayer mate in linking)
                {
                    state.SquadMemberLink(mate).Write(writer);
                }
            })));
            _linked.UnionWith(linking.Select(mate => mate.Principal.UserId));
        }

        if (_rostered != _linked.Count)
        {
            ulong[] states = [player.Player.PlayerState, .. _members.Where(mate => _linked.Contains(mate.Principal.UserId)).Select(mate => mate.PlayerState)];
            keys.Add(sender.Queue(Bunches.Actor(ChannelLayout.GameState, state.SquadRoster(player.Player, states, [player.Player.Squad, .. states]))));
            _rostered = _linked.Count;
        }

        _keys = [.. keys];
    }

    /// <inheritdoc />
    public bool TryHandle(IPlayerChannelsContext player, InteractionRequest request, bool repeated, double now) => false;

    /// <inheritdoc />
    public bool Usable(IPlayerChannelsContext player, ulong target) => false;

    /// <inheritdoc />
    public bool ChannelFailed(IPlayerChannelsContext player, int channel) => false;
}
