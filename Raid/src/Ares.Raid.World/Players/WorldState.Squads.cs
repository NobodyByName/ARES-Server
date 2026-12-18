using Ares.Structs.Game.Characters;
using Ares.Structs.Game.Replication;
using Ares.Structs.Net.Replication;

namespace Ares.Raid.World.Players;

/// <summary>
/// The squads: one per party, holding a member for each of its players who joined, in slot order. Each client gets its
/// own squad and its squadmates' members as their players join.
/// </summary>
public sealed partial class WorldState
{
    /// <summary>The players who share a player's squad, without the player, in slot order.</summary>
    /// <param name="player">The player.</param>
    /// <returns>The squadmates who joined the world.</returns>
    public IReadOnlyList<WorldPlayer> Squadmates(WorldPlayer player)
    {
        ArgumentNullException.ThrowIfNull(player);
        lock (_lock)
        {
            return [.. _players.Values.Where(other => other.Squad == player.Squad && other.Principal.UserId != player.Principal.UserId).OrderBy(other => other.SquadSlot)];
        }
    }

    /// <summary>
    /// Creates a squad member: its unique id, and its player state once the receiving client has that player state.
    /// </summary>
    /// <param name="member">The member's player.</param>
    /// <param name="mapped">Actors the receiving client has.</param>
    /// <returns>The member's construction and initial properties.</returns>
    public DynamicSubobjectContent SquadMemberContent(WorldPlayer member, IReadOnlyCollection<ulong> mapped)
    {
        ArgumentNullException.ThrowIfNull(member);
        ArgumentNullException.ThrowIfNull(mapped);
        Dictionary<string, object?> values = new()
        {
            [PropertyNames.UniqueId] = Actor(member.PlayerState).Properties[PropertyNames.UniqueId],
        };
        if (mapped.Contains(member.PlayerState))
        {
            values[PropertyNames.PlayerState] = member.PlayerState;
        }

        return new DynamicSubobjectContent(member.SquadMember, _imports.Classes[PlayerClasses.SquadMember],
            Replication.Encode(PlayerClasses.SquadMember, values, Objects(mapped)), null);
    }

    /// <summary>Links a created squad member to its player state, once the receiving client has that player state.</summary>
    /// <param name="member">The member's player.</param>
    /// <returns>The member's update.</returns>
    public StableSubobjectContent SquadMemberLink(WorldPlayer member)
    {
        ArgumentNullException.ThrowIfNull(member);
        return new StableSubobjectContent(member.SquadMember, Replication.Encode(PlayerClasses.SquadMember,
            new Dictionary<string, object?> { [PropertyNames.PlayerState] = member.PlayerState }, Objects([member.PlayerState])));
    }

    /// <summary>The squad's initial properties, listing the members the receiving client has.</summary>
    /// <param name="player">The receiving player.</param>
    /// <param name="members">Players whose members the receiving client has, in slot order.</param>
    /// <param name="mapped">Actors the receiving client has.</param>
    /// <returns>The squad's properties.</returns>
    public ActorContentBlock SquadContent(WorldPlayer player, IReadOnlyList<WorldPlayer> members, IReadOnlyCollection<ulong> mapped)
    {
        ArgumentNullException.ThrowIfNull(player);
        ArgumentNullException.ThrowIfNull(members);
        WorldActor squad = Actor(player.Squad);
        Dictionary<string, object?> values = new(squad.Properties)
        {
            [PropertyNames.Members] = MemberList(members),
        };
        return Replication.Encode(squad.ClassPath, values, MemberObjects(members, mapped));
    }

    /// <summary>The squad's member list after the receiving client got more members.</summary>
    /// <param name="player">The receiving player.</param>
    /// <param name="members">Players whose members the receiving client has, in slot order.</param>
    /// <param name="mapped">Actors the receiving client has.</param>
    /// <returns>The squad's update.</returns>
    public ActorContentBlock SquadMembers(WorldPlayer player, IReadOnlyList<WorldPlayer> members, IReadOnlyCollection<ulong> mapped)
    {
        ArgumentNullException.ThrowIfNull(player);
        ArgumentNullException.ThrowIfNull(members);
        return Replication.Encode(Actor(player.Squad).ClassPath, new Dictionary<string, object?> { [PropertyNames.Members] = MemberList(members) },
            MemberObjects(members, mapped));
    }

    /// <summary>Lists the player's squad and the player states of its members the client has in the game state.</summary>
    /// <param name="player">The receiving player.</param>
    /// <param name="playerStates">Player states of the squad the receiving client has, the player's own first.</param>
    /// <param name="mapped">Actors the receiving client has.</param>
    /// <returns>The game state roster.</returns>
    public ActorContentBlock SquadRoster(WorldPlayer player, IReadOnlyList<ulong> playerStates, IReadOnlyCollection<ulong> mapped)
    {
        ArgumentNullException.ThrowIfNull(player);
        ArgumentNullException.ThrowIfNull(playerStates);
        return Replication.Encode(GameState.ClassPath, new Dictionary<string, object?>
        {
            [PropertyNames.AllSquads] = new object?[] { player.Squad },
            [PropertyNames.PlayerStates] = playerStates.Select(state => (object?)state).ToArray(),
        }, Objects(mapped));
    }

    // The party's squad, created by its first player to join. Called under the lock.
    private WorldActor SquadOf(long leader)
    {
        if (_squads.TryGetValue(leader, out WorldActor? squad))
        {
            return squad;
        }

        squad = Add(PlayerClasses.Squad.Class, default, new Dictionary<string, object?>
        {
            [PropertyNames.Role] = (ulong)NetRole.Authority,
            [PropertyNames.RemoteRole] = (ulong)NetRole.SimulatedProxy,
            [PropertyNames.SquadId] = $"{MatchId}-{_squads.Count}",
            [PropertyNames.IsGeneratedSquad] = false,
        });
        _squads[leader] = squad;
        return squad;
    }

    private static object?[] MemberList(IReadOnlyList<WorldPlayer> members) => [.. members.Select(member => (object?)member.SquadMember)];

    private Dictionary<ulong, string> MemberObjects(IReadOnlyList<WorldPlayer> members, IReadOnlyCollection<ulong> mapped)
    {
        Dictionary<ulong, string> objects = Objects(mapped);
        foreach (WorldPlayer member in members)
        {
            objects[member.SquadMember] = PlayerClasses.SquadMember;
        }

        return objects;
    }
}
