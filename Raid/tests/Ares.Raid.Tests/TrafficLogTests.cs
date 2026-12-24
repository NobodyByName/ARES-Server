using System.Text.Json.Nodes;
using Ares.Common.Control;
using Ares.Common.Logging;
using Ares.Raid.Transport;
using Ares.Raid.World;
using Ares.Structs.Net.Session;
using ScenarioNames = Ares.Structs.Backend.Matchmaking.ScenarioNames;

namespace Ares.Raid.Tests;

/// <summary>Messages that could not be sent to a player show up in the log.</summary>
public sealed class TrafficLogTests : IDisposable
{
    private const int Channel = 3;

    private readonly StringWriter _output = new();
    private readonly ReliableSender _sender = new(0);
    private readonly TrafficLog _log;

    public TrafficLogTests()
    {
        RaidWorlds worlds = new(TestGameData.Raid, () => 0);
        RaidAllocations allocations = new(new GameServerEndpoint("ares-raid", "127.0.0.1", 7777, "", false, "LOCAL"), ScenarioNames.TheDam, worlds, () => 0);
        RaidConnections connections = new(new HandshakeServer(0, 0, clock: () => 0), new RoutingAuthenticator(allocations), worlds, packet => packet, () => 0);
        _log = new TrafficLog(new JsonEventLog(_output), connections, () => 0, () => null, null);
        _sender.Queue(new ChannelBunch(Channel, [0], 8) { Name = ChannelName.Actor, Opened = true });
    }

    public void Dispose() => _output.Dispose();

    /// <summary>One line for each kind, however often it happens; the summary counts every one.</summary>
    [Fact]
    public void What_could_not_be_sent_gets_a_line_once_and_is_counted_in_every_summary()
    {
        Assert.Null(Summary()["not_sent"]);
        Assert.Empty(Lines());

        QueueTooLarge(UnreliableContent.ArcFrame, 2);
        JsonObject first = Summary();
        Assert.Equal(2, (int?)first["oversized"]);
        Assert.Equal("""{"ArcFrame":2}""", first["not_sent"]?.ToJsonString());
        Assert.Equal("""{"unreliable_not_sent":"ArcFrame: 2 not sent to a player (2 updates too large, 0 with too many others waiting)"}""", Assert.Single(Lines()));

        QueueTooLarge(UnreliableContent.ArcFrame, 1);
        QueueTooLarge(UnreliableContent.CharacterFrame, 1);
        Assert.Equal("""{"ArcFrame":1,"CharacterFrame":1}""", Summary()["not_sent"]?.ToJsonString());
        Assert.Equal(2, Lines().Length);
        Assert.Contains("CharacterFrame: 1 not sent", Lines()[1], StringComparison.Ordinal);

        Assert.Null(Summary()["not_sent"]);
        Assert.Equal(2, Lines().Length);
    }

    private JsonObject Summary() => _log.Delivery(_sender.TakeTimings());

    private string[] Lines() => _output.ToString().Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

    private void QueueTooLarge(UnreliableContent content, int count)
    {
        byte[] payload = new byte[(64 * 1024) + 1];
        for (int index = 0; index < count; index++)
        {
            _sender.QueueUnreliable(new ChannelBunch(Channel, payload, payload.Length * 8L), content);
        }
    }
}
