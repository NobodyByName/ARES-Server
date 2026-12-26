using Ares.Raid.World.Actors;
using Ares.Raid.World.Collision;
using Ares.Raid.World.Movement;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Core.Serialization;
using Ares.Structs.Game.Replication;
using Ares.Structs.Game.World;
using Ares.Structs.Net.Replication;
using Ares.Structs.Net.Session;

namespace Ares.Raid.Tests.World;

/// <summary>The Dam's zipline launchers as its raiders see and use them.</summary>
public sealed class ZiplineLauncherTests
{
    private const long OtherId = 43;

    // The hold with its alignment, the moment until the line comes and a little to spare.
    private const double UntilLine = 4.5;

    [Fact]
    public void A_launcher_that_starts_deployed_has_its_line_in_every_raid()
    {
        ScriptedRaiders raid = new(Player());
        ScriptedPlayer player = raid.First;
        int launcher = Launcher(startDeployed: true);
        Assert.Equal(2, player.Raid.Launchers!.Lines);
        Show(raid, player, launcher);

        ChannelBunch opened = Opened(player, launcher);
        BitReader reader = new(opened.Payload, opened.PayloadBits);
        IReadOnlyList<ulong> required = MustMapGuids.Read(reader).Guids;
        Assert.Equal([LaunchedZiplines.Guid(launcher), required[0], 0UL], [NetGuid.Read(reader), NetGuid.Read(reader), NetGuid.Read(reader)]);
        Assert.Contains(player.Raid.LauncherCatalog!.Lines.Needs(launcher)[1], required);

        Ride(raid, player, launcher);
    }

    /// <summary>The client draws the cable from the line to the component of the launcher it ends at.</summary>
    [Fact]
    public void A_line_is_attached_to_its_launcher_at_its_own_place_and_names_where_it_ends()
    {
        ScriptedPlayer player = Player();
        int launcher = Launcher(startDeployed: true);
        ActivatableZiplinePlacement design = player.Raid.Launchers!.Design(launcher);
        LaunchedZiplines lines = player.Raid.LauncherCatalog!.Lines;
        ulong end = lines.Needs(launcher)[1];

        ChannelBunch bunch = lines.OpenBunch(launcher, 300, 1, player.Raid.Launchers.Get(launcher));
        BitReader reader = new(bunch.Payload, bunch.PayloadBits);
        IReadOnlyList<ulong> required = MustMapGuids.Read(reader).Guids;
        ulong parent = Assert.Single(required, id => id != end && id != lines.Needs(launcher)[0]);
        for (int id = 0; id < 3; id++)
        {
            _ = NetGuid.Read(reader);
        }

        // The place: a full vector; the line has no rotation, scale or velocity of its own.
        Assert.Equal((true, false), (reader.ReadBit(), reader.ReadBit()));
        Vector3D place = new(Component(), Component(), Component());
        Assert.Equal(design.LineStart, place);
        Assert.Equal(0UL, reader.ReadBits(3));

        ValueCodec values = new(GameReplication.Catalog, [KnownEnums.NetRole], new Dictionary<ulong, string> { [parent] = ClassPaths.Actor, [end] = ClassPaths.SceneComponent });
        Dictionary<string, object?> content = new PropertyCodec(values).Decode(new PropertyLayout(GameReplication.Catalog, ZiplineClasses.LineReplicationClass),
            ActorContentBlock.Read(reader), swapActorRoles: false);
        Assert.Equal((parent, end), (content[PropertyNames.EndAttachmentActor], content[PropertyNames.EndAttachmentComponent]));
        Assert.Equal(parent, content[$"{PropertyNames.AttachmentReplication}.{PropertyNames.AttachParent}"]);

        // What the client computes from the attachment is where the line is.
        Vector3D offset = Assert.IsType<Vector3D>(content[$"{PropertyNames.AttachmentReplication}.{PropertyNames.LocationOffset}"]);
        Double3 shown = Double3.From(design.Location) + Double3.From(design.Rotation.Rotate(offset));
        Assert.InRange((shown - Double3.From(design.LineStart)).Length(), 0, 0.1);
        Rotator turn = Assert.IsType<Rotator>(content[$"{PropertyNames.AttachmentReplication}.{PropertyNames.RotationOffset}"]);
        Assert.All((Vector3D[])[new Vector3D(1, 0, 0), new Vector3D(0, 1, 0)],
            axis => Assert.InRange((Double3.From(design.Rotation.Rotate(turn.Rotate(axis))) - Double3.From(axis)).Length(), 0, 0.01));
        return;

        double Component() => BitConverter.UInt64BitsToDouble(reader.ReadBits(64));
    }

    [Fact]
    public void Activating_a_launcher_gives_its_line_to_everybody_for_the_rest_of_the_raid()
    {
        ScriptedRaiders raid = new(Player());
        ScriptedPlayer player = raid.First;
        ScriptedPlayer other = raid.Join(OtherId);
        int launcher = Launcher(startDeployed: false);
        Show(raid, player, launcher);
        Show(raid, other, launcher);
        Assert.False(HasLine(player, launcher));

        raid.Press(player, player.Raid.LauncherCatalog!.Interaction(launcher));
        raid.Run(1);
        Assert.Equal(player.Member.Id, player.Raid.Launchers!.Get(launcher).Hold?.Player);

        // Somebody else at it gets nowhere meanwhile.
        raid.Press(other, player.Raid.LauncherCatalog.Interaction(launcher));
        raid.Run(UntilLine);
        Assert.Equal((true, 3), (player.Raid.Launchers.Get(launcher).Activated, player.Raid.Launchers.Lines));
        Assert.All((ScriptedPlayer[])[player, other], raider => Assert.True(HasLine(raider, launcher)));
        Assert.Contains("activated=1", player.Channels.ZiplineLaunchers, StringComparison.Ordinal);
        Assert.Contains("activated=0", other.Channels.ZiplineLaunchers, StringComparison.Ordinal);
        Ride(raid, other, launcher);

        ScriptedPlayer late = raid.Join(OtherId + 1);
        Show(raid, late, launcher);
        Assert.True(HasLine(late, launcher));
    }

    [Fact]
    public void A_player_who_disconnects_leaves_the_launcher_to_the_others()
    {
        ScriptedRaiders raid = new(Player());
        ScriptedPlayer player = raid.First;
        ScriptedPlayer other = raid.Join(OtherId);
        int launcher = Launcher(startDeployed: false);
        Show(raid, player, launcher);
        Show(raid, other, launcher);
        raid.Press(other, player.Raid.LauncherCatalog!.Interaction(launcher));
        Assert.Equal(OtherId, player.Raid.Launchers!.Get(launcher).Hold?.Player);
        raid.Disconnect(other);
        raid.Run(UntilLine);
        Assert.Equal(CurrentInteractionState.Idle, player.Raid.Launchers.Get(launcher).Interaction);
        raid.Press(player, player.Raid.LauncherCatalog.Interaction(launcher));
        raid.Run(UntilLine);
        Assert.True(HasLine(player, launcher));
    }

    [Fact]
    public void A_line_closes_with_the_level_of_its_launcher_and_comes_back_with_it()
    {
        ScriptedRaiders raid = new(Player());
        ScriptedPlayer player = raid.First;
        int launcher = Launcher(startDeployed: true);
        string cell = player.Raid.LauncherCatalog!.Cell(launcher);
        Assert.SkipWhen(cell == TestGameData.Dam.MapPackage, "the launcher is always loaded");
        Show(raid, player, launcher);
        player.Sent.Clear();

        player.ReportVisible((cell, false, false));
        raid.Run(1);
        int[] closed = [.. player.Sent.Where(bunch => bunch.CloseReason is not null).Select(bunch => bunch.Channel)];
        Assert.Contains(player.Raid.Channels.ZiplineLaunchers.First + launcher, closed);
        Assert.Contains(closed, player.Raid.Channels.LaunchedZiplines.Contains);

        player.Sent.Clear();
        player.ReportVisible((cell, true, false));
        raid.Run(1);
        Assert.True(HasLine(player, launcher));
    }

    [Fact]
    public void The_ids_of_the_lines_are_their_launchers()
    {
        ScriptedPlayer player = Player();
        ZiplineLauncherCatalog catalog = player.Raid.LauncherCatalog!;
        int count = TestGameData.Dam.ZiplineLaunchers.Length;
        Assert.All(Enumerable.Range(0, count), launcher =>
        {
            Assert.Equal(launcher, catalog.Find(catalog.Interaction(launcher)));
            Assert.Equal(launcher, catalog.Lines.Find(LaunchedZiplines.AttachInteraction(launcher)));
            Assert.Null(catalog.Lines.Find(LaunchedZiplines.Guid(launcher)));
        });
        Assert.Null(catalog.Lines.Find(LaunchedZiplines.AttachInteraction(count)));
        Assert.Null(catalog.Find(LaunchedZiplines.AttachInteraction(0)));
    }

    private static ScriptedPlayer Player()
    {
        _ = TestGameData.Raid;
        return new ScriptedPlayer();
    }

    private static int Launcher(bool startDeployed) =>
        TestGameData.Dam.ZiplineLaunchers.Index().First(entry => entry.Item.StartDeployed == startDeployed && entry.Item.DataLayer is null).Index;

    // Puts a player at a launcher, with its level.
    private static void Show(ScriptedRaiders raid, ScriptedPlayer player, int launcher)
    {
        raid.StandAt(player, player.Raid.Launchers!.Design(launcher).Interaction);
        player.ReportVisible((player.Raid.LauncherCatalog!.Cell(launcher), true, false));
        raid.Run(1);
    }

    // Whether the player's client was sent a launcher's line.
    private static bool HasLine(ScriptedPlayer player, int launcher) => Lines(player, launcher).Any();

    private static ChannelBunch Opened(ScriptedPlayer player, int launcher) => Assert.Single(Lines(player, launcher));

    private static IEnumerable<ChannelBunch> Lines(ScriptedPlayer player, int launcher) =>
        player.Sent.Where(bunch => bunch is { Opened: true } && player.Raid.Channels.LaunchedZiplines.Contains(bunch.Channel) && Actor(bunch) == LaunchedZiplines.Guid(launcher));

    private static ulong Actor(ChannelBunch opened)
    {
        BitReader reader = new(opened.Payload, opened.PayloadBits);
        _ = MustMapGuids.Read(reader);
        return NetGuid.Read(reader);
    }

    // The player takes hold of a launcher's line where it starts, and rides that line.
    private static void Ride(ScriptedRaiders raid, ScriptedPlayer player, int launcher)
    {
        ZiplineLine line = player.Raid.LauncherCatalog!.Lines.Line(launcher);
        Assert.Equal(player.Raid.Launchers!.Design(launcher).LineStart, line.Start);
        raid.StandAt(player, line.Start with { Z = line.Start.Z - 225 });
        raid.Press(player, LaunchedZiplines.AttachInteraction(launcher));
        raid.Run(0.1);
        Assert.Contains("attaches=1", player.Channels.ZiplineLaunchers, StringComparison.Ordinal);
        Assert.Equal(line, player.Channels.SimulatedCharacter?.Zipline?.Line);
    }
}
