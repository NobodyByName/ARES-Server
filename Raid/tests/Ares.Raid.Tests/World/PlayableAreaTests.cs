using Ares.Raid.World.Replication;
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
}
