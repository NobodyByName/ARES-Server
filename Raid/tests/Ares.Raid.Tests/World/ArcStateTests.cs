using Ares.Common.Game.Enemies;
using Ares.Raid.World.Enemies;
using Ares.Raid.World.Loot;
using Ares.Raid.World.Players;
using Ares.Raid.World.Replication;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Core.Serialization;
using Ares.Structs.Game.Enemies;
using Ares.Structs.Game.Pendulum;
using Ares.Structs.Game.Physics;
using Ares.Structs.Net.Replication;
using Ares.Structs.Net.Session;

namespace Ares.Raid.Tests.World;

/// <summary>
/// An ARC's state is built once for all clients. Each client still gets it coded against what that client has, and whatever
/// changes an ARC shows at once. <see cref="WorldArcs.DeathState"/> is built at every call and equals the state of an ARC that
/// is no emptied wreck, so it tells what the state has to be.
/// </summary>
public sealed class ArcStateTests
{
    private const ulong Shooter = 0x5151;

    private static readonly Dictionary<int, PendulumSlot> s_nothing = [];

    /// <summary>What changes an ARC between two ticks.</summary>
    public enum Change
    {
        /// <summary>A bullet pushes it.</summary>
        Push,

        /// <summary>A bullet damages it.</summary>
        Damage,

        /// <summary>An operator breaks a part.</summary>
        Break,

        /// <summary>It dies.</summary>
        Death,

        /// <summary>An operator orders it into combat.</summary>
        Order,

        /// <summary>A hit tells it of its shooter.</summary>
        Provocation,

        /// <summary>A hit on another ARC calls it for help.</summary>
        Distress,

        /// <summary>It hears a shot.</summary>
        Shot,

        /// <summary>It hears a door being breached.</summary>
        Breach,
    }

    [Fact]
    public void Clients_that_answer_differently_each_get_the_state_coded_against_what_they_have()
    {
        ScriptedPlayer first = new();
        ScriptedPlayer second = new(first, 43);
        ScriptedPlayer third = new(first, 44);
        ScriptedPlayer[] players = [first, second, third];
        ArcSpawner spawner = TestGameData.Raid.ArcSpawners.First(item => item is { EnemyTable: "EGT_StaticWorld_WaspSingle", Routes.Count: 1 });
        double at = 100;
        uint[] inputs = new uint[players.Length];
        for (int player = 0; player < players.Length; player++)
        {
            players[player].Possess();
            (inputs[player], at) = players[player].Settle(30, at, spawner.Location);
        }

        Assert.Equal(AdminRefusal.None, first.Operator.SpawnArcAt(Arcs.Wasp, spawner.Id, out WorldArc? spawned));
        WorldArc arc = Assert.IsType<WorldArc>(spawned);
        Assert.True(first.Raid.Arcs.ForceAlertness(arc, new ArcForcedAlertness(ArcAiState.Idle, 0)));

        // The channel each client has it on, and the states each was sent, by frame number.
        int[] channels = new int[players.Length];
        Dictionary<uint, IReadOnlyDictionary<int, PendulumSlot>>[] sent = [.. players.Select(_ => new Dictionary<uint, IReadOnlyDictionary<int, PendulumSlot>>())];
        HashSet<int> differing = [];
        int compared = 0;
        for (int step = 0; step < 300; step++)
        {
            at += 0.1;
            // The second client answers every fifth time only, the third loses every other packet.
            bool open = players.All(player => player.Channels.HasArc(arc.Index)) && step > 100;
            second.HoldAcknowledgements = open && step % 5 != 0;
            third.LoseNextPacket = open && step % 2 == 0;
            for (int player = 0; player < players.Length; player++)
            {
                players[player].Input(inputs[player], inputs[player] + 3, position: arc.Location);
                inputs[player] += 3;
                players[player].Sent.Clear();
            }

            first.Worlds.Tick(at);
            uint[] baselines = new uint[players.Length];
            for (int player = 0; player < players.Length; player++)
            {
                players[player].Service(at);
                IReadOnlyDictionary<int, PendulumSlot> now = first.Raid.Arcs.DeathState(arc);
                foreach (ChannelBunch bunch in players[player].Sent)
                {
                    if (Opens(bunch, arc))
                    {
                        channels[player] = bunch.Channel;
                        Assert.True(sent[player].TryAdd(ArcFrames.First, now));
                    }
                    else if (bunch.Channel == channels[player] && Header(bunch, arc) is { } header)
                    {
                        IReadOnlyDictionary<int, PendulumSlot> known = header.Baseline == 0 ? s_nothing : sent[player][header.Baseline];
                        ChannelBunch expected = Bunches.Actor(bunch.Channel, WorldArcs.Frame(arc, header.Baseline, header.Latest, now, known));
                        Assert.Equal((expected.PayloadBits, Convert.ToHexString(expected.Payload)), (bunch.PayloadBits, Convert.ToHexString(bunch.Payload)));
                        sent[player][header.Latest] = now;
                        baselines[player] = header.Latest - header.Baseline;
                        compared++;
                    }
                }
            }

            if (baselines.All(baseline => baseline > 0))
            {
                differing.Add(baselines.Distinct().Count());
            }
        }

        Assert.True(compared > 300, $"{compared} frames");
        Assert.Contains(differing, count => count > 1);
    }

    [Fact]
    public void A_state_is_built_once_until_the_arcs_advance()
    {
        (WorldArcs arcs, WorldArc arc, _) = Raid();
        IReadOnlyDictionary<int, PendulumSlot> state = arcs.State(arc);
        Assert.Same(state, arcs.State(arc));
        arcs.Advance(101);
        Assert.NotSame(state, arcs.State(arc));
        Assert.Equal(Bytes(arc, arcs.DeathState(arc)), Bytes(arc, arcs.State(arc)));
    }

    [Theory]
    [InlineData(Change.Push)]
    [InlineData(Change.Damage)]
    [InlineData(Change.Break)]
    [InlineData(Change.Death)]
    [InlineData(Change.Order)]
    [InlineData(Change.Provocation)]
    [InlineData(Change.Distress)]
    [InlineData(Change.Shot)]
    [InlineData(Change.Breach)]
    public void Whatever_changes_an_arc_between_two_ticks_is_in_its_state_at_once(Change change)
    {
        (WorldArcs arcs, WorldArc arc, WorldArc other) = Raid();
        IReadOnlyDictionary<int, PendulumSlot> before = arcs.State(arc);
        Vector3D from = arc.Location with { X = arc.Location.X + 2000 };
        switch (change)
        {
            case Change.Push:
                Assert.True(arcs.ApplyBulletHit(arc, arc.Location, new Vector3D(1, 0, 0), ForceMagnitude.Heavy));
                break;
            case Change.Damage:
                arcs.Shoot(arc, "Frame_01", ArcDamageSamples.FerroI, 300, arc.Location, 7);
                break;
            case Change.Break:
                Assert.NotNull(arcs.Break(arc, "Thruster_L_01"));
                break;
            case Change.Death:
                Assert.True(arcs.Kill(arc));
                break;
            case Change.Order:
                Assert.True(arcs.ForceAlertness(arc, new ArcForcedAlertness(ArcAiState.Combat, Shooter)));
                break;
            case Change.Provocation:
                arcs.Provoke(arc, Shooter, from, 100);
                break;
            case Change.Distress:
                arcs.Provoke(other, Shooter, from, 100);
                break;
            case Change.Shot:
                arcs.HearShot(Shooter, from, GunshotLoudness.Ordinary, 100);
                break;
            case Change.Breach:
                arcs.HearWorldNoise(ArcWorldNoise.DoorBreach, from, 100);
                break;
        }

        string after = Bytes(arc, arcs.State(arc));
        Assert.Equal(Bytes(arc, arcs.DeathState(arc)), after);
        Assert.NotEqual(Bytes(arc, before), after);
    }

    [Fact]
    public void A_wreck_left_empty_shows_its_part_gone_at_once()
    {
        (WorldArcs arcs, WorldArc arc, _) = Raid();
        Assert.True(arcs.Kill(arc));
        string full = Bytes(arc, arcs.State(arc));
        Assert.Equal(Bytes(arc, arcs.DeathState(arc)), full);

        Assert.True(arcs.WreckLoot!.TryHold(new WreckPart(arc.Index, 0), 42));
        arcs.WreckLoot.Open(new WreckPart(arc.Index, 0), 100);
        arcs.WreckLoot.Close(new WreckPart(arc.Index, 0), 42, [], 100);
        Assert.True(arcs.WreckEmptied(arc));
        Assert.NotEqual(full, Bytes(arc, arcs.State(arc)));
    }

    // Two wasps of a raid, 10 m from each other and awake without a player.
    private static (WorldArcs Arcs, WorldArc Arc, WorldArc Other) Raid()
    {
        ScriptedPlayer session = new();
        WorldArcs arcs = session.Raid.Arcs;
        arcs.Dormancy = false;
        Vector3D place = session.Member.Spawn.Location;
        Vector3D at = place with { Z = place.Z + 3000 };
        WorldArc arc = arcs.Spawn(Arcs.Wasp, at, default)!;
        WorldArc other = arcs.Spawn(Arcs.Wasp, at with { Y = at.Y + 1000 }, default)!;
        arcs.Advance(100);
        return (arcs, arc, other);
    }

    private static string Bytes(WorldArc arc, IReadOnlyDictionary<int, PendulumSlot> state) =>
        Convert.ToHexString(WorldArcs.Frame(arc, 0, ArcFrames.First, state, s_nothing).Payload);

    private static bool Opens(ChannelBunch bunch, WorldArc arc)
    {
        if (!bunch.Opened || bunch.CloseReason is not null || !bunch.MustBeMapped)
        {
            return false;
        }

        BitReader reader = new(bunch.Payload, bunch.PayloadBits);
        MustMapGuids.Read(reader);
        return NetGuid.Read(reader) == arc.Guid;
    }

    // The header of an unreliable bunch of an ARC's channel that is a frame; null for any other bunch.
    private static BlackboardUpdateHeader? Header(ChannelBunch bunch, WorldArc arc)
    {
        if (bunch is not { Sequence: null, Opened: false, CloseReason: null })
        {
            return null;
        }

        ActorContentBlock block = ActorContentBlock.Read(new BitReader(bunch.Payload, bunch.PayloadBits));
        ActorFieldPayload payload = ActorFieldPayload.Read(new BitReader(block.Payload, block.PayloadBits), arc.Class.Blackboard.FieldCount);
        if (payload.Index != arc.Class.Blackboard.Field)
        {
            return null;
        }

        BitReader reader = new(payload.Payload, payload.PayloadBits);
        Assert.True(reader.ReadBit());
        return BlackboardUpdate.ReadHeader(reader);
    }
}
