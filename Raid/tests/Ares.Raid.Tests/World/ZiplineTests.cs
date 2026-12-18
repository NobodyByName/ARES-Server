using Ares.Raid.World.Actors;
using Ares.Raid.World.Replication;
using Ares.Structs.Core.Serialization;
using Ares.Structs.Game.World;
using Ares.Structs.Net.Replication;
using Ares.Structs.Net.Session;

namespace Ares.Raid.Tests.World;

public sealed class ZiplineTests
{
    [Theory]
    [InlineData(3783UL, CurrentInteractionState.Idle, "8f3afb5008c7009ad4e9c8e052c74454dad40100")]
    [InlineData(2205UL, CurrentInteractionState.SuccessIdle, "3b22fb5008c700fa11e9c86048c4c4543a120100")]
    public void A_line_opens_with_its_attach_interaction_as_the_game_server_opens_it(ulong actor, CurrentInteractionState state, string expected)
    {
        // The line, then its attach interaction: attached to the line's root, prompting from its prompt component.
        ScriptedPlayer session = new();
        PlacedZipline line = new(0, TestGameData.Dam.ZiplineLines[0].Cell, actor, actor + 2, actor + 4, actor + 6);

        ChannelBunch bunch = session.Raid.Ziplines.OpenBunch(line, 47, 1, state);

        Assert.True(bunch is { Opened: true, MustBeMapped: false });
        Assert.Equal(155, bunch.PayloadBits);
        Assert.Equal(Convert.FromHexString(expected), bunch.Payload);
    }

    [Fact]
    public void Every_placed_line_is_named_with_its_attach_interaction_and_never_loaded()
    {
        ScriptedPlayer session = new();
        ZiplineCatalog catalog = session.Raid.Ziplines;
        Assert.Equal(TestGameData.Dam.ZiplineLines.Length, catalog.Lines.Count);
        Assert.Equal(12, catalog.Lines.Count);
        Assert.All(catalog.Lines, line => Assert.Same(line, catalog.ByInteraction(line.AttachInteraction)));
        Assert.Null(catalog.ByInteraction(catalog.Lines[0].Guid));

        PlacedZipline first = catalog.Lines[0];
        (ObjectExports exports, IReadOnlyList<ulong> roots) = ObjectExports.Read(new BitReader(catalog.ExportBunch(first).Payload, catalog.ExportBunch(first).PayloadBits));
        Assert.Equal([first.AttachInteraction, first.SceneRoot, first.PromptProxy], roots);
        StaticObjectExport[] records = [.. exports.Records.Values.OfType<StaticObjectExport>()];
        Assert.Contains(records, record => record.Guid == first.Guid && record.Path == TestGameData.Dam.ZiplineLines[0].Actor);
        Assert.All(records, record => Assert.True(record.NoLoad, record.Path));
    }

    [Fact]
    public void Lines_of_visible_cells_open_take_attach_presses_and_close_with_their_cell()
    {
        ScriptedPlayer session = new();
        session.Possess();
        (uint frame, double at) = session.Settle(30, 100.0);
        PlacedZipline line = session.Raid.Ziplines.Lines[0];
        PlacedZipline[] visible = [.. session.Raid.Ziplines.Lines.Where(candidate => candidate.Cell == line.Cell)];
        session.ReportVisible((line.Cell, true, false));
        for (int step = 0; step < 6; step++)
        {
            session.Service(at += 0.5);
        }

        int first = session.Raid.Channels.Ziplines.First;
        Assert.Equal(visible.Length, session.Channels.ZiplinesReady);
        Assert.Equal(
            visible.Select(item => first + item.Index).Order(),
            session.Sent.Where(bunch => bunch is { Opened: true } && session.Raid.Channels.Ziplines.Contains(bunch.Channel)).Select(bunch => bunch.Channel).Order());

        // A press on the attach interaction is the zipline's: never a door request. The client sends only channel
        // bookkeeping on a line's channel.
        session.Input(frame, frame + 3, line.AttachInteraction, line.AttachInteraction);
        session.Service(at += 0.1);
        Assert.Equal((1, 0, 0), (session.Channels.ZiplineAttaches, session.Channels.DoorPresses, session.Channels.IgnoredDoorRequests));
        session.Channels.Receive(session.Io, new ChannelBunch(first + line.Index, [], 0) { Name = ChannelName.Actor });

        // Unloading the cell closes the lines' channels.
        session.Sent.Clear();
        session.ReportVisible((line.Cell, false, false));
        session.Service(at += 0.5);
        Assert.Equal(
            visible.Select(item => first + item.Index).Order(),
            session.Sent.Where(bunch => bunch.CloseReason == Bunches.LevelUnloaded && session.Raid.Channels.Ziplines.Contains(bunch.Channel)).Select(bunch => bunch.Channel).Order());
        session.Service(at + 0.5);
        Assert.Equal(0, session.Channels.ZiplinesReady);
    }
}
