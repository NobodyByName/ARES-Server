using Ares.Raid.World.Enemies;
using Ares.Raid.World.Players;
using Ares.Raid.World.Replication;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Core.Serialization;
using Ares.Structs.Game;
using Ares.Structs.Game.Enemies;
using Ares.Structs.Game.Replication;
using Ares.Structs.Net.GameplayTags;
using Ares.Structs.Net.Replication;
using Ares.Structs.Net.Session;

namespace Ares.Raid.Tests.World;

/// <summary>What clients are told of ARCs beside their state: the tags they pose them by and whom they hang on.</summary>
public sealed class ArcStatusTests
{
    private const double Step = 0.1;

    [Fact]
    public void Clients_see_a_tick_jump_hang_on_the_raider_it_reached_and_come_off()
    {
        Hold scene = new();
        int place = Assert.IsType<int>(scene.Raider.Member.Grabs.PlaceOf(scene.Tick.Index));
        int[] channels = [.. scene.Players.Select(scene.Channel)];
        Assert.All(scene.Players.Zip(channels), connection =>
        {
            (ScriptedPlayer player, int channel) = connection;
            List<ChannelBunch> told = Told(player, channel);
            int warned = told.FindIndex(bunch => Same(bunch, scene.Begins(channel, GameNames.ArcStatusTags.JumpBehavior)));
            int tookOff = told.FindIndex(bunch => Same(bunch, scene.Begins(channel, GameNames.ArcStatusTags.Jumping)));
            int attached = told.FindIndex(bunch => scene.AttachedTo(bunch) == (scene.Raider.Player.Pawn, place));
            Assert.True(warned >= 0 && warned < tookOff && tookOff < attached, $"{warned}, {tookOff}, {attached}");
            player.Sent.Clear();
        });

        scene.Raider.Member.Grabs.Release(scene.Tick.Index, scene.Raider.Raid.WorldSeconds(scene.Now));
        scene.Until(static () => false, 0.5, required: false);
        Assert.All(scene.Players.Zip(channels), connection =>
            Assert.Contains(Told(connection.First, connection.Second), bunch => Same(bunch, scene.Raider.Raid.Arcs.HoldBunch(scene.Tick, connection.Second, null, 0))));
    }

    [Fact]
    public void One_who_reconnects_while_held_is_told_only_once_they_have_their_character()
    {
        Hold scene = new();
        WorldArcs arcs = scene.Raider.Raid.Arcs;
        scene.Raider.Channels.Closed();
        ScriptedPlayer again = new(scene.Raider, scene.Raider.Principal.UserId, reserved: true);
        again.Flush("start");
        Serve();
        int channel = scene.Channel(again);
        Assert.DoesNotContain(Told(again, channel), bunch => scene.AttachedTo(bunch) is not null);

        again.Possess();
        Serve();
        Assert.Contains(Told(again, channel), bunch => scene.AttachedTo(bunch)?.Character == again.Player.Pawn);
        return;

        void Serve()
        {
            for (int step = 0; step < 10; step++)
            {
                scene.Now += Step;
                again.Service(scene.Now);
            }

            Assert.NotEqual(0UL, arcs.HeldBy(scene.Tick));
        }
    }

    // What the client was sent reliably on a channel it has open.
    private static List<ChannelBunch> Told(ScriptedPlayer player, int channel) =>
        [.. player.Sent.Where(bunch => bunch.Channel == channel && bunch is { Opened: false, CloseReason: null, PackageExports: false, Sequence: not null })];

    private static bool Same(ChannelBunch bunch, ChannelBunch expected) =>
        bunch.PayloadBits == expected.PayloadBits && bunch.Payload.AsSpan(0, expected.Payload.Length).SequenceEqual(expected.Payload);

    // A Tick that jumped at a raider and has held on to them for half a second, with another raider behind them.
    private sealed class Hold
    {
        private readonly Vector3D _at = new ScriptedPlayer().Member.Spawn.Location;
        private uint _frame = 30;

        public Hold()
        {
            Raider = new ScriptedPlayer(loadout: InventoryTests.StandardLoadout(), collision: ArcWreckLootTests.Floor(_at));
            Players = [Raider, new ScriptedPlayer(Raider, 43)];
            Array.ForEach(Players, static player => player.Possess());
            Until(static () => false, 16, required: false);

            // It faces the raider: it only jumps at one it sees.
            WorldArcs arcs = Raider.Raid.Arcs;
            Tick = arcs.Spawn(Arcs.Tick, _at with { X = _at.X + 600 }, new Rotator(0, 180, 0))!;
            Assert.Equal(AdminRefusal.None, Raider.Operator.ForceArcAlertness(Tick.Index, ArcAiState.Combat, Raider.Channels));
            Until(() => arcs.HeldBy(Tick) != 0, 20);
            Until(static () => false, 0.5, required: false);
        }

        public ScriptedPlayer Raider { get; }

        public ScriptedPlayer[] Players { get; }

        public WorldArc Tick { get; }

        public double Now { get; set; } = 100;

        public void Until(Func<bool> done, double seconds, bool required = true)
        {
            for (double end = Now + seconds; Now < end && !done(); Now += Step)
            {
                // The other one stands out of the jump's way.
                Array.ForEach(Players, player =>
                {
                    player.Input(_frame, _frame + 3, position: player == Raider ? _at : _at with { X = _at.X - 400 });
                    player.Service(Now);
                });
                _frame += 3;
            }

            Assert.True(!required || done(), $"not reached within {seconds} s");
        }

        // The channel a client got the Tick on.
        public int Channel(ScriptedPlayer player) =>
            Assert.Single(player.Sent, bunch => bunch is { Opened: true, MustBeMapped: true } && ArcDamageTests.Opens(bunch, Tick)).Channel;

        public ChannelBunch Begins(int channel, string status)
        {
            NetGameplayTag tag = Assert.IsType<NetGameplayTag>(Raider.Raid.GameData.Data.GameplayTags.Find(status));
            return Bunches.Actor(channel, new StableSubobjectContent(Tick.AbilitySystem, WorldArcs.TagChangeContent([], [tag])).Write);
        }

        // Whom a bunch attaches the Tick to, and at which place; null for a bunch that does something else.
        public (ulong Character, int Place)? AttachedTo(ChannelBunch bunch)
        {
            BitReader reader = new(bunch.Payload, bunch.PayloadBits);
            if (reader.ReadBit() || reader.ReadBit())
            {
                return null;
            }

            reader = new BitReader(bunch.Payload, bunch.PayloadBits);
            StableSubobjectContent place = StableSubobjectContent.Read(reader);
            if (place.Guid != Tick.GrabAttachment)
            {
                return null;
            }

            Dictionary<ulong, string> objects = new() { [Raider.Player.Pawn] = ClassPaths.PioneerPlayerCharacter };
            (string function, Dictionary<string, object?> told) = Raider.Raid.State.Replication.Calls(objects).ReadCall(ArcGrabAttachment.ComponentClass, place.Content, RpcDirection.Multicast);
            Assert.Equal(ArcGrabAttachment.Attached, function);

            // The attachment itself follows, to the same character.
            Dictionary<string, object?> attached = new PropertyCodec(new ValueCodec(GameReplication.Catalog, [KnownEnums.NetRole], objects))
                .Decode(new PropertyLayout(GameReplication.Catalog, Arcs.ActorClass), ActorContentBlock.Read(reader));
            Assert.Equal(0, reader.Remaining);
            Assert.Equal(Vector3D.One, attached[$"{PropertyNames.AttachmentReplication}.{PropertyNames.RelativeScale3D}"]);
            ulong character = Assert.IsType<ulong>(told[PropertyNames.AttachedToCharacterIn]);
            Assert.Equal(character, attached[$"{PropertyNames.AttachmentReplication}.{PropertyNames.AttachParent}"]);
            return (character, Assert.IsType<int>(told[PropertyNames.AttachPointIndex]));
        }
    }
}
