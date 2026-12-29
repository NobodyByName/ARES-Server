using Ares.Raid.World.Movement;
using Ares.Raid.World.Players;
using Ares.Raid.World.Replication;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Characters;
using Ares.Structs.Game.Enemies;
using Ares.Structs.Game.Movement;
using Ares.Structs.Game.Pendulum;
using Ares.Structs.Game.Replication;
using Ares.Structs.Game.World;
using Ares.Structs.Net.Session;

namespace Ares.Raid.Tests.World;

/// <summary>Players who pull ARCs off themselves or others with the interact button.</summary>
public sealed class GrabRemovalTests
{
    private const int Arc = 1;

    private static readonly GrabRemovalShown s_idle = new(CurrentInteractionState.Idle, GrabRemovalInteraction.HoldSeconds);
    private static readonly GrabRemovalShown s_ongoing = s_idle with { State = CurrentInteractionState.Ongoing };

    [Fact]
    public void A_held_raider_pulls_it_off_with_the_interact_button()
    {
        (ScriptedPlayer raider, _, double at) = Two();
        WorldState state = raider.Raid.State;
        raider.Sent.Clear();
        at = Grab(raider, at);
        Assert.Equal((1, 1), (Count(raider, Own(raider, s_idle, GrabRemovalShown.Disabled)), Count(raider, Status(state, PlayerStateStatus.Crabbed))));

        raider.Sent.Clear();
        double pressed = raider.Raid.WorldSeconds(at);
        Press(raider, raider);
        at = Run(raider, at, 3);
        GrabRemoval removal = Assert.IsType<GrabRemoval>(raider.Member.Grabs.Removal);
        Assert.Equal(raider.Member.Id, removal.By);
        Assert.InRange(removal.CompletesAt - pressed, GrabRemovalInteraction.HoldSeconds, GrabRemovalInteraction.HoldSeconds + 0.2);
        Assert.Equal(1, Count(raider, Own(raider, s_ongoing, s_idle)));
        Assert.True(((IPlayerChannelsContext)raider.Channels).InteractionRunning);

        // Neither walking nor a bite stops it.
        Vector3D there = Place(raider);
        uint frame = raider.Channels.InputFrame!.Value;
        raider.Input(frame, frame + 1, position: there, forward: 100);
        Assert.Equal(AdminRefusal.None, raider.Channels.Damage(2, ArcDamageType.Blunt, out _));
        at = Run(raider, at, 4);
        Assert.Equal(GrabbedPhase.Held, raider.Member.Grabs.PhaseAt(raider.Raid.WorldSeconds(at)));

        at = Run(raider, at, 8);
        Assert.Equal(GrabbedPhase.Released, raider.Member.Grabs.PhaseAt(raider.Raid.WorldSeconds(at)));
        Assert.Equal((1, 0), (raider.Channels.GrabRemovals, raider.Channels.InterruptedGrabRemovals));
        Assert.Equal((1, 1, 1), (Count(raider, Own(raider, GrabRemovalShown.Disabled, s_ongoing)), Count(raider, Status(state, PlayerStateStatus.Alive)),
            Count(raider, Ended(raider, raider, FunctionNames.ClientEndInteractionSuccessfullyImplementation))));
        Assert.False(((IPlayerChannelsContext)raider.Channels).InteractionRunning);
        Assert.Empty(raider.Channels.UnknownInteractionRequests);
    }

    [Fact]
    public void Another_raider_in_reach_pulls_it_off()
    {
        (ScriptedPlayer held, ScriptedPlayer helper, double at) = Two();
        at = Grab(held, at);
        at = Run(helper, at, 2);
        helper.Sent.Clear();
        Press(helper, held);
        at = Run(helper, at, 3);
        Assert.Equal(helper.Member.Id, held.Member.Grabs.Removal?.By);
        Assert.Contains(helper.Sent, bunch => Same(bunch, Bunches.Actor(PawnChannel(held), held.Raid.State.GrabRemovalContent(held.Player, s_ongoing, s_idle).Write)));

        // The held raider cannot pull at the same time.
        Press(held, held);
        at = Run(held, at, 2);
        Assert.Equal(helper.Member.Id, held.Member.Grabs.Removal?.By);

        at = Run(helper, at, 12);
        Assert.Equal(GrabbedPhase.Released, held.Member.Grabs.PhaseAt(held.Raid.WorldSeconds(at)));
        Assert.Equal((1, 0), (helper.Channels.GrabRemovals, held.Channels.GrabRemovals));
        Assert.Equal(1, Count(helper, Ended(helper, held, FunctionNames.ClientEndInteractionSuccessfullyImplementation)));
    }

    [Fact]
    public void One_out_of_reach_does_not_pull_it_off()
    {
        (ScriptedPlayer held, ScriptedPlayer helper, double at) = Two();
        at = Grab(held, at);
        Vector3D there = Place(held);
        uint frame = helper.Channels.InputFrame!.Value;
        ulong interaction = held.Raid.State.GrabRemovalOf(held.Player);
        helper.Input(frame, frame + 1, interaction, interaction, there with { X = there.X + 1000 });
        Run(helper, at, 3);
        Assert.Null(held.Member.Grabs.Removal);
    }

    [Theory]
    [InlineData("downed")]
    [InlineData("stunned")]
    [InlineData("pushed")]
    public void What_stops_the_player_stops_the_pull(string what)
    {
        (ScriptedPlayer held, ScriptedPlayer helper, double at) = Two();
        at = Grab(held, at);
        Press(helper, held);
        at = Run(helper, at, 3);
        Assert.NotNull(held.Member.Grabs.Removal);

        helper.Suffer(what);
        uint frame = helper.Channels.InputFrame!.Value;
        helper.Input(frame, frame + 2, position: Place(held));
        at = Run(helper, at, 12);
        Assert.Null(held.Member.Grabs.Removal);
        Assert.Equal(GrabbedPhase.Held, held.Member.Grabs.PhaseAt(held.Raid.WorldSeconds(at)));
        Assert.Equal((0, 1), (helper.Channels.GrabRemovals, helper.Channels.InterruptedGrabRemovals));
    }

    [Fact]
    public void One_that_lets_go_by_itself_ends_the_pull_unsuccessfully()
    {
        (ScriptedPlayer raider, _, double at) = Two();
        at = Grab(raider, at);
        Press(raider, raider);
        at = Run(raider, at, 3);
        raider.Sent.Clear();
        raider.Member.Grabs.Release(Arc, raider.Raid.WorldSeconds(at));
        Run(raider, at, 3);
        Assert.Equal((0, 1), (raider.Channels.GrabRemovals, raider.Channels.InterruptedGrabRemovals));
        Assert.Equal(1, Count(raider, Ended(raider, raider, FunctionNames.ClientEndInteractionUnsuccessfullyImplementation)));
    }

    [Fact]
    public void A_helper_who_leaves_makes_room_for_the_next()
    {
        (ScriptedPlayer held, ScriptedPlayer helper, double at) = Two();
        at = Grab(held, at);
        Press(helper, held);
        at = Run(helper, at, 3);
        Assert.NotNull(held.Member.Grabs.Removal);
        helper.Channels.Closed();
        Assert.Null(held.Member.Grabs.Removal);
        Press(held, held);
        Run(held, at, 3);
        Assert.Equal(held.Member.Id, held.Member.Grabs.Removal?.By);
    }

    [Fact]
    public void One_who_goes_down_while_held_is_shown_downed_and_up_again_once_revived()
    {
        (ScriptedPlayer raider, _, double at) = Two();
        WorldState state = raider.Raid.State;
        at = Grab(raider, at);
        raider.Sent.Clear();
        Assert.True(raider.Member.Vitals.Down());
        at = Run(raider, at, 3);
        Assert.Equal((1, 1, 0), (Count(raider, Status(state, PlayerStateStatus.Dbno)), Count(raider, Own(raider, GrabRemovalShown.Disabled, s_idle)),
            Count(raider, Status(state, PlayerStateStatus.Alive))));

        Assert.True(raider.Member.Vitals.Revive());
        Run(raider, at, 3);
        Assert.Equal((1, 0), (Count(raider, Status(state, PlayerStateStatus.Alive)), Count(raider, Status(state, PlayerStateStatus.Crabbed))));
    }

    [Theory]
    [InlineData(GrabSides.None, 0)]
    [InlineData(GrabSides.Front, PawnBlackboard.TickFrontActionFlag)]
    [InlineData(GrabSides.Left | GrabSides.Right, PawnBlackboard.TickLeftActionFlag | PawnBlackboard.TickRightActionFlag)]
    public void Pawn_frames_say_where_they_hold_on(GrabSides sides, ulong flags)
    {
        Vector3D at = new(100, 200, 300);
        PawnMotion motion = new(at, Character: new CharacterState(40, at, false));
        ulong free = ActionFlags(PawnBlackboardFrames.State(TestGameData.Data, 40, motion, 0));
        Assert.Equal(free | flags, ActionFlags(PawnBlackboardFrames.State(TestGameData.Data, 40, motion with { Grabbed = sides }, 0)));
    }

    [Fact]
    public void The_raiders_own_frames_show_the_hold_and_its_end()
    {
        (ScriptedPlayer raider, _, double at) = Two();
        int frames = raider.Channels.BlackboardFrames;
        raider.Member.Grabs.Grab(Arc, raider.Raid.WorldSeconds(at));
        at = Stand(raider, at);
        Assert.True(raider.Channels.BlackboardFrames > frames);

        frames = raider.Channels.BlackboardFrames;
        at = Stand(raider, at);
        Assert.Equal(frames, raider.Channels.BlackboardFrames);

        // Until a frame shows the end, the client would refuse every other interaction.
        raider.Member.Grabs.Release(Arc, raider.Raid.WorldSeconds(at));
        Stand(raider, at);
        Assert.True(raider.Channels.BlackboardFrames > frames);
    }

    // Two settled players who see each other, the first with the spawn-in effect behind them.
    private static (ScriptedPlayer First, ScriptedPlayer Second, double At) Two()
    {
        ScriptedPlayer first = new(loadout: InventoryTests.StandardLoadout());
        ScriptedPlayer second = new(first, 43);
        first.Possess();
        second.Possess();
        (_, double at) = first.Settle(30, 101);
        (_, at) = second.Settle(30, at);
        at += SpawnInEffect.Seconds;
        at = Run(first, at, 10);
        return (first, second, Run(second, at, 10));
    }

    private static double Grab(ScriptedPlayer held, double at)
    {
        Assert.True(held.Member.Grabs.Grab(Arc, held.Raid.WorldSeconds(at)));
        return Run(held, at, 4);
    }

    // Presses the interaction of the held player from next to them.
    private static void Press(ScriptedPlayer player, ScriptedPlayer held)
    {
        ulong interaction = held.Raid.State.GrabRemovalOf(held.Player);
        uint frame = player.Channels.InputFrame!.Value;
        player.Input(frame, frame + 1, interaction, interaction, Place(held));
    }

    private static double Run(ScriptedPlayer player, double at, int steps)
    {
        for (int step = 0; step < steps; step++)
        {
            player.Service(at += 0.1);
        }

        return at;
    }

    // Standing input, served after each frame.
    private static double Stand(ScriptedPlayer player, double at)
    {
        for (int step = 0; step < 6; step++)
        {
            uint frame = player.Channels.InputFrame!.Value;
            player.Input(frame, frame + 2, position: Place(player));
            player.Service(at += 0.1);
        }

        return at;
    }

    private static Vector3D Place(ScriptedPlayer player) => player.Member.Motion!.Motion.Position;

    private static ChannelBunch Own(ScriptedPlayer player, GrabRemovalShown shown, GrabRemovalShown before) =>
        Bunches.Actor(ChannelLayout.Pawn, player.Raid.State.GrabRemovalContent(player.Player, shown, before).Write);

    private static ChannelBunch Status(WorldState state, PlayerStateStatus status) => Bunches.Actor(ChannelLayout.PlayerState, state.PlayerStateStatusContent(status));

    private static ChannelBunch Ended(ScriptedPlayer player, ScriptedPlayer held, string function) => Bunches.Actor(ChannelLayout.Pawn,
        player.Raid.State.InteractorCall(player.Player, function, player.Raid.State.GrabRemovalOf(held.Player), GrabRemovalInteraction.InteractionClass).Write);

    // The channel of the first raid player's character on the other players' connections.
    private static int PawnChannel(ScriptedPlayer session) => session.Raid.Channels.ObservedState(0) + 1;

    private static ulong ActionFlags(IReadOnlyDictionary<int, PendulumSlot> state)
    {
        PendulumSlot slot = state[PawnBlackboard.ActionStateSlot];
        return PendulumCodec.Integer(PendulumRegistry.Descriptors[slot.DescriptorId!.Value].Fields[PawnBlackboard.ActionFlagsField], slot.Value);
    }

    private static int Count(ScriptedPlayer session, ChannelBunch expected) => session.Sent.Count(bunch => Same(bunch, expected));

    private static bool Same(ChannelBunch bunch, ChannelBunch expected) =>
        !bunch.PackageExports && bunch.Channel == expected.Channel && bunch.PayloadBits == expected.PayloadBits
        && bunch.Payload.AsSpan(0, expected.Payload.Length).SequenceEqual(expected.Payload);
}
