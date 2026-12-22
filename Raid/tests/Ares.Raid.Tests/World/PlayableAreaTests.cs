using Ares.Raid.World.Players;
using Ares.Raid.World.Replication;
using Ares.Structs.Core.Serialization;
using Ares.Structs.Game.Replication;
using Ares.Structs.Net.Replication;
using Ares.Structs.Net.Session;

namespace Ares.Raid.Tests.World;

public sealed class PlayableAreaTests
{
    [Fact]
    public void The_playable_area_opens_active_before_the_character()
    {
        ScriptedPlayer session = new();
        session.Flush("start");
        session.Call(FunctionNames.ServerNotifyHasLoadedInitialLevels, []);
        session.Flush("initial levels loaded");

        ChannelBunch open = Assert.Single(session.Sent, bunch => bunch is { Channel: ChannelLayout.PlayableArea, Opened: true });
        ChannelBunch pawn = Assert.Single(session.Sent, bunch => bunch is { Channel: ChannelLayout.Pawn, Opened: true });
        Assert.True(session.Sent.IndexOf(open) < session.Sent.IndexOf(pawn));

        StaticWorldActor area = Assert.Single(session.Raid.StaticActors, actor => actor.Channel == ChannelLayout.PlayableArea);
        Assert.Equal(area.Open(open.Sequence!.Value).Payload, open.Payload);
        Assert.Equal((session.Raid.Imports.PlayableAreaGuid, ClassPaths.PlayableAreaLimiter), (area.Guid, area.ClassPath));
        ReplicationCatalog catalog = session.Raid.State.Replication.Catalog;
        Dictionary<string, object?> values = new PropertyCodec(new ValueCodec(catalog, [KnownEnums.NetRole]))
            .Decode(new PropertyLayout(catalog, ClassPaths.PlayableAreaLimiter), Assert.Single(area.Content), swapActorRoles: false);
        Assert.True((bool)values[PropertyNames.PlayableAreaActive]!);
    }

    [Fact]
    public void The_character_is_registered_to_the_area_once_after_its_client_possessed_it()
    {
        ScriptedPlayer session = new();
        session.Flush("start");
        session.Call(FunctionNames.ServerNotifyHasLoadedInitialLevels, []);
        session.Flush("initial levels loaded");
        session.Service(101);
        Assert.Equal(0, Registrations(session));

        session.Call(FunctionNames.ServerAcknowledgePossession, new Dictionary<string, object?> { [PropertyNames.P] = session.Player.Pawn });
        for (int step = 0; step < 5; step++)
        {
            session.Service(102 + step);
        }

        Assert.Equal(DeliveryPhase.Possessed, session.Channels.Phase);
        Assert.Equal(1, Registrations(session));
        int named = session.Sent.FindIndex(bunch => bunch.PackageExports && Exports(bunch).Contains(session.Player.PlayableAreaAgent));
        int registered = session.Sent.FindIndex(bunch => IsRegistration(session, bunch));
        Assert.InRange(named, 0, registered - 1);

        StableSubobjectContent content = session.Raid.State.PlayableAreaRegistration(session.Player);
        RpcCodec calls = session.Raid.State.Replication.Calls(new Dictionary<ulong, string> { [session.Raid.Imports.PlayableAreaGuid] = ClassPaths.PlayableAreaLimiter });
        (string function, Dictionary<string, object?> parameters) = calls.ReadCall(ClassPaths.PlayableAreaAgentComponent, content.Content, RpcDirection.Client);
        IReadOnlyDictionary<string, object> areas = Assert.IsType<IReadOnlyDictionary<string, object>>(parameters[PropertyNames.InPlayableAreas], exactMatch: false);
        Assert.Equal(FunctionNames.ClientRegisterToPlayableAreas, function);
        Assert.Equal([session.Raid.Imports.PlayableAreaGuid], Assert.IsType<IReadOnlyList<object>>(areas[PropertyNames.Array], exactMatch: false));
    }

    private static int Registrations(ScriptedPlayer session) => session.Sent.Count(bunch => IsRegistration(session, bunch));

    private static bool IsRegistration(ScriptedPlayer session, ChannelBunch bunch)
    {
        BitWriter writer = new();
        session.Raid.State.PlayableAreaRegistration(session.Player).Write(writer);
        return bunch is { Channel: ChannelLayout.Pawn, Opened: false, PackageExports: false } && bunch.PayloadBits == writer.Length
            && bunch.Payload.AsSpan().SequenceEqual(writer.ToArray());
    }

    private static IReadOnlyList<ulong> Exports(ChannelBunch bunch) => ObjectExports.Read(new BitReader(bunch.Payload, bunch.PayloadBits)).Roots;
}
