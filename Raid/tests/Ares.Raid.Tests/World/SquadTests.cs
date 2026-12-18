using System.Globalization;
using Ares.Raid.World.Players;
using Ares.Raid.World.Replication;
using Ares.Structs.Core.Serialization;
using Ares.Structs.Game.Characters;
using Ares.Structs.Game.Replication;
using Ares.Structs.Net.Control;
using Ares.Structs.Net.Replication;
using Ares.Structs.Net.Session;

namespace Ares.Raid.Tests.World;

public sealed class SquadTests
{
    [Fact]
    public void The_squad_opens_before_the_pawn_and_all_references_resolve()
    {
        ScriptedPlayer session = new();
        session.Flush("start");
        Assert.Single(session.Sent, bunch => bunch is { Channel: 48, Opened: true });
        Assert.DoesNotContain(session.Sent, bunch => bunch.Channel == 6);

        WorldPlayer player = session.Player;
        Dictionary<ulong, string> objects = session.Raid.State.Objects([player.Controller, player.PlayerState, player.Pawn, player.Squad]);
        objects[player.SquadMember] = PlayerClasses.SquadMember;
        PropertyCodec codec = new(new ValueCodec(GameReplication.Catalog, [KnownEnums.NetRole], objects));
        ChannelBunch[] squadUpdates = [.. session.Sent.Where(bunch => bunch is { Channel: 48, Opened: false })];
        Assert.Equal(2, squadUpdates.Length);
        DynamicSubobjectContent member = DynamicSubobjectContent.Read(new BitReader(squadUpdates[0].Payload, squadUpdates[0].PayloadBits));
        Assert.Equal((player.SquadMember, session.Raid.Imports.Classes[PlayerClasses.SquadMember], null), (member.Guid, member.ClassGuid, member.OuterGuid));
        Dictionary<string, object?> memberValues = codec.Decode(new PropertyLayout(GameReplication.Catalog, PlayerClasses.SquadMember), member.Content);
        Assert.Equal(player.PlayerState, memberValues[PropertyNames.PlayerState]);
        Assert.Equal(new UniqueNetId(5, "42", "", false, false), memberValues[PropertyNames.UniqueId]);

        Dictionary<string, object?> squad = Decode(codec, PlayerClasses.Squad.Class, squadUpdates[1]);
        Assert.Equal([player.SquadMember], Assert.IsType<IReadOnlyList<object?>>(squad[PropertyNames.Members], exactMatch: false));
        Assert.Equal($"{player.Principal.MatchId}-0", squad[PropertyNames.SquadId]);
        Assert.Equal(false, squad[PropertyNames.IsGeneratedSquad]);
        ChannelBunch roster = Assert.Single(session.Sent, bunch => bunch is { Channel: ChannelLayout.GameState, Opened: false });
        Dictionary<string, object?> rosterValues = Decode(codec, session.Raid.State.GameState.ClassPath, roster);
        Assert.Equal([player.Squad], Assert.IsType<IReadOnlyList<object?>>(rosterValues[PropertyNames.AllSquads], exactMatch: false));
        Assert.Equal([player.PlayerState], Assert.IsType<IReadOnlyList<object?>>(rosterValues[PropertyNames.PlayerStates], exactMatch: false));
        Dictionary<string, object?> state = Decode(codec, PlayerClasses.PlayerState.Class, Assert.Single(session.Sent, bunch => bunch is { Channel: 3, Opened: false }));
        Assert.Equal(player.Squad, state[PropertyNames.Squad]);
        Assert.Equal(0, state[PropertyNames.SquadSlotIndex]);

        session.Call(FunctionNames.ServerNotifyHasLoadedInitialLevels, []);
        session.Flush("loaded");
        Assert.True(session.Sent.FindIndex(bunch => bunch is { Channel: 48, Opened: true })
            < session.Sent.FindIndex(bunch => bunch is { Channel: 6, Opened: true }));
    }

    [Fact]
    public void A_party_shares_one_squad_with_a_slot_each_on_every_members_connection()
    {
        ScriptedPlayer leader = new(party: [42, 43]);
        leader.Possess();

        // The second member connects after the leader plays: both clients get the other's member and player state.
        ScriptedPlayer mate = new(leader, 43, reserved: true);
        mate.Possess();
        double at = 101;
        for (int step = 0; step < 8; step++)
        {
            leader.Service(at += 0.1);
            mate.Service(at += 0.1);
        }

        WorldPlayer first = leader.Player;
        WorldPlayer second = mate.Player;
        Assert.Equal(first.Squad, second.Squad);
        Assert.Equal((0, 1), (first.SquadSlot, second.SquadSlot));
        Assert.Equal([second], leader.Raid.State.Squadmates(first));
        Assert.Equal(leader.Member.Spawn.Start, mate.Member.Spawn.Start);
        Assert.Equal((0, 1), (leader.Member.Spawn.Slot, mate.Member.Spawn.Slot));
        foreach ((ScriptedPlayer session, WorldPlayer own, WorldPlayer other) in new[] { (leader, first, second), (mate, second, first) })
        {
            Dictionary<ulong, string> objects = session.Raid.State.Objects([first.PlayerState, second.PlayerState, first.Squad]);
            objects[first.SquadMember] = PlayerClasses.SquadMember;
            objects[second.SquadMember] = PlayerClasses.SquadMember;
            PropertyCodec codec = new(new ValueCodec(GameReplication.Catalog, [KnownEnums.NetRole], objects));

            // The squad opens once on each connection and ends up listing both members in slot order.
            Assert.Single(session.Sent, bunch => bunch is { Channel: ChannelLayout.Squad, Opened: true });
            ChannelBunch[] squadUpdates = [.. session.Sent.Where(bunch => bunch is { Channel: ChannelLayout.Squad, Opened: false })];
            Assert.Equal([first.SquadMember, second.SquadMember], Assert.IsType<IReadOnlyList<object?>>(
                Decode(codec, PlayerClasses.Squad.Class, squadUpdates.Last(IsActorContent))[PropertyNames.Members], exactMatch: false));

            // The squadmate's member is created once and names their player state, in its creation or a later update.
            DynamicSubobjectContent created = Assert.Single(squadUpdates.Where(bunch => !IsActorContent(bunch)).SelectMany(SubobjectCreations),
                member => member.Guid == other.SquadMember);
            Dictionary<string, object?> createdValues = codec.Decode(new PropertyLayout(GameReplication.Catalog, PlayerClasses.SquadMember), created.Content);
            Assert.Equal(new UniqueNetId(5, other.Principal.UserId.ToString(CultureInfo.InvariantCulture), "", false, false), createdValues[PropertyNames.UniqueId]);
            if (!createdValues.ContainsKey(PropertyNames.PlayerState))
            {
                StableSubobjectContent link = Assert.Single(squadUpdates.Where(bunch => !IsActorContent(bunch) && SubobjectCreations(bunch).Length == 0)
                    .Select(bunch => StableSubobjectContent.Read(new BitReader(bunch.Payload, bunch.PayloadBits))));
                Assert.Equal(other.SquadMember, link.Guid);
                Assert.Equal(other.PlayerState, codec.Decode(new PropertyLayout(GameReplication.Catalog, PlayerClasses.SquadMember), link.Content)[PropertyNames.PlayerState]);
            }

            // The roster names the squad and both player states.
            Dictionary<string, object?> roster = session.Sent.Where(bunch => bunch is { Channel: ChannelLayout.GameState, Opened: false } && IsActorContent(bunch))
                .Select(bunch => ActorContentBlock.Read(new BitReader(bunch.Payload, bunch.PayloadBits))).Where(block => block.HasRepLayout)
                .Select(block => codec.Decode(new PropertyLayout(GameReplication.Catalog, session.Raid.State.GameState.ClassPath), block))
                .Last(values => values.ContainsKey(PropertyNames.PlayerStates));
            Assert.Equal([first.Squad], Assert.IsType<IReadOnlyList<object?>>(roster[PropertyNames.AllSquads], exactMatch: false));
            Assert.Equal([own.PlayerState, other.PlayerState], Assert.IsType<IReadOnlyList<object?>>(roster[PropertyNames.PlayerStates], exactMatch: false));
        }

        // A squadmate's player state names the squad and the slot.
        Dictionary<ulong, string> stateObjects = leader.Raid.State.Objects([first.Squad]);
        PropertyCodec stateCodec = new(new ValueCodec(GameReplication.Catalog, [KnownEnums.NetRole], stateObjects));
        Dictionary<string, object?> observed = stateCodec.Decode(new PropertyLayout(GameReplication.Catalog, PlayerClasses.PlayerState.Class),
            leader.Raid.State.ObservedPlayerStateProperties(second, squadmate: true));
        Assert.Equal((first.Squad, 1), (observed[PropertyNames.Squad], observed[PropertyNames.SquadSlotIndex]));
        Assert.DoesNotContain(PropertyNames.Squad, stateCodec.Decode(new PropertyLayout(GameReplication.Catalog, PlayerClasses.PlayerState.Class),
            leader.Raid.State.ObservedPlayerStateProperties(second)).Keys);
    }

    [Fact]
    public void Solo_parties_keep_a_squad_of_their_own()
    {
        ScriptedPlayer first = new();
        ScriptedPlayer second = new(first, 43);
        first.Possess();
        second.Possess();
        first.Service(101);
        second.Service(101.1);
        Assert.NotEqual(first.Player.Squad, second.Player.Squad);
        Assert.Equal((0, 0), (first.Player.SquadSlot, second.Player.SquadSlot));
        Assert.Empty(first.Raid.State.Squadmates(first.Player));
        Assert.DoesNotContain(first.Sent, bunch => bunch.Channel == ChannelLayout.Squad && !IsActorContent(bunch) && SubobjectCreations(bunch).Any(member => member.Guid == second.Player.SquadMember));
    }

    private static bool IsActorContent(ChannelBunch bunch)
    {
        BitReader reader = new(bunch.Payload, bunch.PayloadBits);
        reader.ReadBit();
        return reader.ReadBit();
    }

    // The member creations of a squad bunch; none for a bunch of other content.
    private static DynamicSubobjectContent[] SubobjectCreations(ChannelBunch bunch)
    {
        BitReader reader = new(bunch.Payload, bunch.PayloadBits);
        List<DynamicSubobjectContent> found = [];
        try
        {
            while (reader.Remaining > 0)
            {
                found.Add(DynamicSubobjectContent.Read(reader));
            }
        }
        catch (InvalidPacketException)
        {
            return [];
        }

        return [.. found];
    }

    [Fact]
    public void Squad_profiles_are_sent_at_start_and_only_reserved_profiles_are_returned_on_request()
    {
        CompactPlayerProfile profile = new(new TenancyUserId(42), "Raider", "1234", "platform", "Raider");
        ScriptedPlayer session = new([profile]);
        session.Flush("start");
        Assert.Equal([profile], Assert.Single(ProfileReplies(session)));

        session.Sent.Clear();
        session.Call(FunctionNames.ServerRequestSquadPlayersProfiles, new Dictionary<string, object?>
        {
            [PropertyNames.TenancyUserIds] = new object?[] { new TenancyUserId(43) },
            [PropertyNames.AuthType] = "",
        });
        session.Flush("foreign profile");
        Assert.Empty(Assert.Single(ProfileReplies(session)));

        session.Sent.Clear();
        session.Call(FunctionNames.ServerRequestSquadPlayersProfiles, new Dictionary<string, object?>
        {
            [PropertyNames.TenancyUserIds] = new object?[] { new TenancyUserId(42) },
            [PropertyNames.AuthType] = "",
        });
        session.Flush("squad profile");
        Assert.Equal([profile], Assert.Single(ProfileReplies(session)));
    }

    private static IEnumerable<IReadOnlyList<object?>> ProfileReplies(ScriptedPlayer session)
    {
        RpcCodec calls = session.Raid.State.Replication.Calls(session.Raid.State.Objects([session.Player.Pawn]));
        foreach (ChannelBunch bunch in session.Sent.Where(bunch => bunch is { Channel: 2, Opened: false }))
        {
            ActorContentBlock block = ActorContentBlock.Read(new BitReader(bunch.Payload, bunch.PayloadBits));
            if (block.HasRepLayout)
            {
                continue;
            }

            (string function, Dictionary<string, object?> parameters) = calls.ReadCall(PlayerClasses.PlayerController.Class, block, RpcDirection.Client);
            if (function == FunctionNames.ClientReceiveSquadPlayersProfiles)
            {
                yield return Assert.IsType<IReadOnlyList<object?>>(parameters[PropertyNames.Profiles], exactMatch: false);
            }
        }
    }

    private static Dictionary<string, object?> Decode(PropertyCodec codec, string classPath, ChannelBunch bunch) =>
        codec.Decode(new PropertyLayout(GameReplication.Catalog, classPath), ActorContentBlock.Read(new BitReader(bunch.Payload, bunch.PayloadBits)));
}
