using System.Numerics;
using Ares.Common.Game.Players;
using Ares.Raid.Tests.World.Movement;
using Ares.Raid.World.Actors;
using Ares.Raid.World.Loot;
using Ares.Raid.World.Movement;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Enemies;
using Ares.Structs.Game.Movement;
using Ares.Structs.Game.Pendulum;
using Ares.Structs.Game.Physics;

namespace Ares.Raid.Tests.World;

/// <summary>Pushes on a player in the raid: the frame that shows the client one, and what the player's reports do then.</summary>
public sealed class PlayerKnockbackTests
{
    private static readonly Push s_push = new(ForceMagnitude.Medium, new Vector3D(0, 1, 0));

    public PlayerKnockbackTests() => Assert.SkipWhen(TestGameData.Data.Movement.KnockbackLevels.IsEmpty, "This game data holds no knockbacks.");

    [Fact]
    public void A_push_reaches_its_player_in_one_frame_and_the_character_ends_up_where_both_play_it_to()
    {
        Vector3D spawn = new ScriptedPlayer().Member.Spawn.Location;
        // Where the push takes the character: what the raid plays when no report says anything else.
        Dictionary<uint, Vector3D> moved = [];
        ScriptedPlayer silent = Session(spawn);
        (uint frame, double at) = silent.Settle(30, 100, spawn);
        silent.Member.Shove(s_push);
        for (int tick = 0; tick < 125; tick++)
        {
            silent.Input(frame, frame + 1);
            silent.Service(at);
            CharacterState state = Assert.NotNull(silent.Channels.SimulatedCharacter);
            moved[state.Frame] = state.Position;
            (frame, at) = (frame + 1, at + PawnBlackboard.TickSeconds);
        }

        ScriptedPlayer session = Session(spawn);
        (frame, at) = session.Settle(30, 100, spawn);
        int shown = 0;
        session.Member.Shove(s_push);
        CharacterState last = Assert.NotNull(session.Channels.SimulatedCharacter);
        for (int tick = 0; tick < 120; tick++)
        {
            int frames = session.Channels.BlackboardFrames;
            session.Sent.Clear();
            // The client stands where it is until it sees the push, which it then plays from the push's own tick.
            session.Input(frame, frame + 1, position: shown > 0 ? moved[frame] : spawn);
            session.Service(at);
            if (session.Channels.BlackboardFrames > frames)
            {
                shown += session.PawnFrame(session.SpawnState).Values.Count(slot => slot.DescriptorId == PawnKnockbackState.DescriptorId);
            }

            last = Assert.NotNull(session.Channels.SimulatedCharacter);
            (frame, at) = (frame + 1, at + PawnBlackboard.TickSeconds);
        }

        Assert.Equal(1, shown);
        Assert.True(last.Position.Y > spawn.Y + 50, $"pushed {last.Position.Y - spawn.Y:0.0} cm");
        Assert.InRange(Math.Abs(last.Position.Y - moved[last.Frame].Y), 0, PlayerMovement.PositionTolerance);
        Assert.False(last.Pushed);
    }

    [Fact]
    public void A_push_ends_a_search_shows_the_client_and_refuses_another_search_while_it_moves_the_player()
    {
        ScriptedPlayer session = new(loadout: InventoryTests.StandardLoadout());
        LootContainer container = LootTests.Cabinet(session);
        (uint frame, double at) = LootTests.Reach(session, container);
        Search(PendulumInput.PressRequest);
        Search(PendulumInput.PressRequest);
        Assert.Equal(session.Member.Id, session.Raid.LootStates.HoldOf(container.Index)?.Player);
        int frames = session.Channels.BlackboardFrames;

        session.Member.Shove(s_push);
        List<Dictionary<int, PendulumSlot>> shown = [];
        for (int step = 0; step < 3; step++)
        {
            session.Sent.Clear();
            Search(PendulumInput.PressRequest);
            if (session.Channels.BlackboardFrames == frames)
            {
                continue;
            }

            frames = session.Channels.BlackboardFrames;
            shown.Add(session.PawnFrame(session.SpawnState));
        }

        Assert.True(session.Channels.SimulatedCharacter is { Knockback.Running: true });
        Assert.Null(session.Raid.LootStates.HoldOf(container.Index));
        Assert.Contains(shown, state => state.Values.Any(slot => slot.DescriptorId == PawnKnockbackState.DescriptorId));

        // Another kind of press than the first one, which the scripted input repeats as held.
        Search(PendulumInput.PressRequest | PendulumInput.EquipToolRequestFlag);
        Assert.Null(session.Raid.LootStates.HoldOf(container.Index));
        Assert.StartsWith($"KnockedBack 0x{container.Interaction:x} ", session.Channels.RefusedInteractionRequests[^1], StringComparison.Ordinal);
        return;

        void Search(int request)
        {
            session.Input(frame, frame + 3, container.Interaction, container.Interaction, container.Prompt, request: request);
            session.Service(at += 0.1);
            frame += 3;
        }
    }

    [Fact]
    public void A_player_who_reports_where_it_stands_gets_the_frame_with_the_knockback()
    {
        Vector3D spawn = new ScriptedPlayer().Member.Spawn.Location;
        ScriptedPlayer session = Session(spawn);
        (uint frame, double at) = session.Settle(30, 100, spawn);
        session.Member.Shove(s_push);
        List<Dictionary<int, PendulumSlot>> shown = [];
        for (int tick = 0; tick < 12; tick++)
        {
            int frames = session.Channels.BlackboardFrames;
            session.Sent.Clear();
            session.Input(frame, frame + 1, position: spawn);
            session.Service(at);
            if (session.Channels.BlackboardFrames > frames)
            {
                shown.Add(session.PawnFrame(session.SpawnState));
            }

            (frame, at) = (frame + 1, at + PawnBlackboard.TickSeconds);
        }

        PendulumSlot node = Assert.Single(Assert.Single(shown).Values, slot => slot.DescriptorId == PawnKnockbackState.DescriptorId);
        Assert.Equal((ulong)ForceMagnitude.Medium, PendulumCodec.Integer(PendulumRegistry.Descriptors[PawnKnockbackState.DescriptorId].Fields[PawnKnockbackState.StrengthField], node.Value));
    }

    [Fact]
    public void An_arcs_blast_and_charge_push_the_player_they_hit()
    {
        Vector3D spawn = new ScriptedPlayer().Member.Spawn.Location;
        ScriptedPlayer session = Session(spawn);
        session.Settle(30, 100, spawn);
        Vector3D place = spawn with { X = spawn.X + 300, Z = spawn.Z + 100 };
        WorldArc comet = session.Raid.Arcs.Spawn(Arcs.Comet, place, default)!;
        PlayerHit hit = new([new PlayerDamagePart(ArcDamageType.Blunt, 1)], Zone: null);

        Assert.NotNull(session.Raid.ApplyArcRam(new ArcRamLanding(comet, session.Player.AiTarget, place, spawn, hit) { Push = s_push with { Strength = ForceMagnitude.Small } }));
        Assert.NotNull(session.Raid.ApplyArcBlast(new ArcBlastLanding(comet, place, new ArcBlastPlayerHit(session.Player.AiTarget, 1, hit, new Vector3D(-1, 0, 0)) { Push = s_push })));
        Assert.Equal(s_push, session.Member.TakePush());
        Assert.Equal(Push.None, session.Member.TakePush());
    }

    [Fact]
    public void A_push_does_not_wait_for_a_client_that_connects_later_or_is_still_loading()
    {
        Vector3D spawn = new ScriptedPlayer().Member.Spawn.Location;
        ScriptedPlayer session = new(collision: ScriptedClient.Map((spawn with { Z = spawn.Z - 11 }, new Vector3(5000, 5000, 10))));
        session.Member.Shove(s_push);
        session.Member.NewClient();
        Assert.Equal(Push.None, session.Member.TakePush());

        session.Member.Shove(s_push);
        session.Possess();
        session.Settle(30, 100, spawn);
        Assert.Null(Assert.NotNull(session.Channels.SimulatedCharacter).Knockback);
    }

    [Fact]
    public void After_the_frame_with_a_push_the_next_one_waits_for_the_clients_answer()
    {
        ScriptedPlayer session = new(loadout: InventoryTests.StandardLoadout());
        LootContainer container = LootTests.Cabinet(session);
        (uint frame, double at) = LootTests.Reach(session, container);
        for (int tick = 0; tick < 30; tick++)
        {
            Tick(container.Interaction);
        }

        session.Member.Shove(s_push);
        int ticks = 0;
        while (!Tick(container.Interaction))
        {
            Assert.True(ticks++ < 10, "no frame showed the push");
        }

        // The focus changes, which a frame shows the client.
        int waited = 1;
        while (!Tick(0))
        {
            Assert.True(waited++ < 20, "no frame followed the one with the push");
        }

        Assert.True(waited >= 4, $"the next frame came {waited} ticks later");
        return;

        // One tick of the client; whether the raid sent it a frame.
        bool Tick(ulong focus)
        {
            int frames = session.Channels.BlackboardFrames;
            session.Input(frame, frame + 1, focus: focus, position: container.Prompt);
            session.Service(at);
            (frame, at) = (frame + 1, at + PawnBlackboard.TickSeconds);
            return session.Channels.BlackboardFrames > frames;
        }
    }

    private static ScriptedPlayer Session(Vector3D spawn)
    {
        ScriptedPlayer session = new(collision: ScriptedClient.Map((spawn with { Z = spawn.Z - 11 }, new Vector3(5000, 5000, 10))));
        session.Possess();
        return session;
    }
}
