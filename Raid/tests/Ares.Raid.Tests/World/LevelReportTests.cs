using Ares.Common.GameData;
using Ares.Common.Testing;
using Ares.Raid.World;
using Ares.Raid.World.Players;
using Ares.Raid.World.Replication;
using Ares.Structs.Core.Serialization;
using Ares.Structs.Game.Characters;
using Ares.Structs.Game.Replication;
using Ares.Structs.Net.Replication;

namespace Ares.Raid.Tests.World;

/// <summary>The levels a client says it shows.</summary>
public sealed class LevelReportTests
{
    // A level a client loads a copy of by itself, which no list of the map has.
    private const string OwnCopy = "/Game/Maps/Cave_LevelInstance_3";

    // As many as fit into a packet on every map.
    private const int ReportsPerCall = 5;

    [Theory]
    [MemberData(nameof(MapRaidTests.Maps), MemberType = typeof(MapRaidTests))]
    public void Every_level_of_a_map_is_taken_and_answered(string name)
    {
        GameDataSet data = RealGameData.Require();
        ScriptedPlayer session = new(gameData: new RaidGameData(data, data.Map(name), ShippedContent.Value));
        session.Flush("start");
        string[] levels = [.. session.Raid.LevelPackages];
        foreach (string[] some in levels.Chunk(ReportsPerCall))
        {
            session.ReportVisible([.. some.Select(level => (level, true, true))]);
            session.Flush("levels");
        }

        IPlayerChannelsContext context = session.Channels;
        Assert.All(levels, level => Assert.True(context.LevelVisible(level)));
        Assert.Empty(session.Channels.TakeUnknownLevels());
        Assert.Equal(levels, Answers(session).Select(answer => answer.FullName));
    }

    [Fact]
    public void A_level_the_raid_does_not_know_is_answered_and_told_once_without_losing_the_others()
    {
        ScriptedPlayer session = new();
        session.Flush("start");
        string cell = session.Door.Cell;
        session.ReportVisible((OwnCopy, true, true), (cell, true, true));
        session.ReportVisible((OwnCopy, false, true));
        session.Flush("levels");

        IPlayerChannelsContext context = session.Channels;
        Assert.True(context.LevelVisible(cell));
        Assert.False(context.LevelVisible(OwnCopy));
        Assert.Equal([new NetworkName("/Game/Maps/Cave_LevelInstance", 4), NetworkName.Split(cell), new NetworkName("/Game/Maps/Cave_LevelInstance", 4)], Answers(session));
        Assert.Equal($"player {session.Member.Id}: {OwnCopy}", Assert.Single(session.Channels.TakeUnknownLevels()));

        session.ReportVisible((OwnCopy, true, false));
        Assert.Empty(session.Channels.TakeUnknownLevels());
    }

    [Fact]
    public void Only_so_many_unknown_levels_are_told()
    {
        ScriptedPlayer session = new();
        session.Flush("start");
        foreach (int[] some in Enumerable.Range(0, 100).Chunk(ReportsPerCall))
        {
            session.ReportVisible([.. some.Select(number => ($"/Game/Maps/Cave_{number}", true, false))]);
        }

        Assert.Equal(32, session.Channels.TakeUnknownLevels().Count);
    }

    // The levels the raid answered the client's own changes of, in order.
    private static List<NetworkName> Answers(ScriptedPlayer session)
    {
        RpcCodec calls = session.Raid.State.Replication.Calls(session.Raid.State.Objects([session.Player.Controller, session.Player.Pawn, session.Player.PlayerState]));
        List<NetworkName> answers = [];
        foreach (ActorContentBlock block in session.Sent.Where(bunch => bunch is { Channel: ChannelLayout.Controller, Opened: false, PackageExports: false })
            .Select(bunch => ActorContentBlock.Read(new BitReader(bunch.Payload, bunch.PayloadBits))).Where(block => !block.HasRepLayout))
        {
            if (calls.ReadFields(PlayerClasses.PlayerController.Class, block, RpcDirection.Client)[0].Field.Name != FunctionNames.ClientAckUpdateLevelVisibility)
            {
                continue;
            }

            Dictionary<string, object?> parameters = calls.ReadCall(PlayerClasses.PlayerController.Class, block, RpcDirection.Client).Parameters;
            Assert.Equal(true, parameters[PropertyNames.ClientAckCanMakeVisible]);
            answers.Add(Assert.IsType<NetworkName>(parameters[PropertyNames.PackageName]));
        }

        return answers;
    }
}
