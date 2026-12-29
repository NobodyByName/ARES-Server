using System.Numerics;
using Ares.Common.GameData;
using Ares.Raid.World.Collision;
using Ares.Raid.World.Movement;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Movement;
using Ares.Structs.Game.Pendulum;

namespace Ares.Raid.Tests.World.Movement;

/// <summary>Running up a wall: how a run starts, climbs, costs and ends.</summary>
public sealed class WallRunMovementTests
{
    private const uint Start = 30;
    private const uint Jump = Start + 40;
    private const uint Last = Jump + 120;
    private const sbyte Full = 126;
    private const float WallFace = 1000;
    private const float Edge = 300;
    private const float Pit = -180;

    private static readonly MovementSkills s_runner = MovementSkills.None with { WallRun = true };

    // A wall far too high to vault, and one whose edge a run from the bottom of a pit brings within reach.
    private static readonly CollisionWorld s_high = Level(0, 1000);
    private static readonly CollisionWorld s_low = Level(Pit, Edge);

    [Fact]
    public void A_sprinting_jump_at_a_wall_runs_up_it_and_falls_off()
    {
        CharacterState[] run = Runs(Simulate(s_high, s_runner), out Dictionary<uint, CharacterState> states);
        Assert.InRange(run.Length, 10, 40);
        CharacterState before = states[run[0].Frame - 1];
        Assert.True(before.Body!.Value.Airborne);
        Assert.Equal(Math.Clamp(before.Velocity.Z, 0, WallRunParameters.FastestClimb), run[0].WallRun!.Value.EntryClimb, 1e-6);
        Assert.Equal(-1, run[0].WallRun!.Value.Normal.X, 1e-6);
        Assert.All(run, state => Assert.Equal((CharacterStance.InAir, LocoMode.Running), (state.Stance, state.Locomotion)));

        // It gets clearly higher than the jump alone, then gravity turns it back and pushes it off the wall.
        double top = states.Values.Max(state => state.Position.Z);
        double plain = Simulate(s_high, MovementSkills.None).Values.Max(state => state.Position.Z);
        Assert.InRange(top, plain + 50, plain + 400);
        Assert.True(run[^1].WallRun!.Value.Finished);
        Assert.All(run[..^1], state => Assert.False(state.WallRun!.Value.Finished));
        Assert.True(run[^2].Velocity.Z < 0);
        Assert.InRange(run[^1].Velocity.X, -WallRunParameters.FallOffSpeed, -1);
        CharacterState last = states[Last - 2];
        Assert.Equal((false, 0.0), (last.Body!.Value.Airborne, Math.Round(last.Position.Z)));
        ObservedNodes.AllHaveValues(states.Values);
        Assert.All(run, state =>
        {
            Dictionary<int, PendulumSlot> frame = ObservedNodes.Seen(state);
            PendulumSlot node = ObservedNodes.Only(frame, PawnWallRunState.DescriptorId);
            Assert.Equal((PawnWallRunState.NodeDataValue, PawnSlideState.TimeBias + ((ulong)run[0].Frame * PawnBlackboard.TimePerTick), (ulong)state.WallRun!.Value.LostTicks),
                (ObservedNodes.Field(node, PawnWallRunState.NodeDataField), ObservedNodes.Field(node, PawnWallRunState.StartTimeField),
                    ObservedNodes.Field(node, PawnWallRunState.LostTicksField)));
            Assert.Equal(-1, ObservedNodes.Vector(node, PawnWallRunState.NormalXField).X, 0.1);
            Assert.Equal(run[0].WallRun!.Value.EntryClimb, ObservedNodes.Field(node, PawnWallRunState.EntryClimbField) * WallRunParameters.FastestClimb / 1023, 0.5);
        });
        CharacterGraph graph = TestGameData.Data.Movement.Graph;
        Assert.Equal([graph.Transition(CharacterGraphTransitionKind.WallRunEntry)], ObservedNodes.Transitions(ObservedNodes.Seen(run[0])));
        Assert.Equal([graph.Transition(CharacterGraphTransitionKind.WallRunExit)], ObservedNodes.Transitions(ObservedNodes.Seen(run[^1])));
    }

    [Theory]
    [InlineData(false, true, true)]
    [InlineData(true, false, true)]
    [InlineData(true, true, false)]
    public void Without_the_skill_the_request_or_the_sprint_there_is_no_run(bool skilled, bool asks, bool sprints)
    {
        Dictionary<uint, CharacterState> states = Simulate(s_high, skilled ? s_runner : MovementSkills.None, asks: asks,
            airButtons: sprints ? MovementButtons.Sprint : MovementButtons.None);
        Assert.All(states.Values, state => Assert.Null(state.WallRun));
    }

    [Fact]
    public void An_exhausted_slow_or_falling_character_or_one_that_does_not_face_the_wall_starts_none()
    {
        Vector3D center = new(WallFace - 60, 0, 200);
        VaultCapsule capsule = new(36, 90, 90, 60);
        Vector3D ahead = new(1, 0, 0);
        Assert.NotNull(WallRunMovement.Start(s_high, center, capsule, new Vector3D(400, 0, 0), ahead));
        Assert.Null(WallRunMovement.Start(s_high, center, capsule, new Vector3D(399, 0, 300), ahead));
        Assert.Null(WallRunMovement.Start(s_high, center, capsule, new Vector3D(500, 0, -1), ahead));
        Assert.Null(WallRunMovement.Start(s_high, center with { X = WallFace - 200 }, capsule, new Vector3D(500, 0, 300), ahead));
        Assert.NotNull(WallRunMovement.Start(s_high, center, capsule, new Vector3D(500, 0, 300), Heading(44)));
        Assert.Null(WallRunMovement.Start(s_high, center, capsule, new Vector3D(500, 0, 300), Heading(46)));
        // Without an input the velocity shows the way, and the climb it starts with has a limit.
        Assert.Equal(WallRunParameters.FastestClimb, WallRunMovement.Start(s_high, center, capsule, new Vector3D(500, 0, 650), default)!.Value.EntryClimb);

        Dictionary<uint, CharacterState> tired = Simulate(s_high, s_runner, exhausted: true);
        Assert.All(tired.Values, state => Assert.Null(state.WallRun));
        return;

        static Vector3D Heading(double degrees) => new(Math.Cos(degrees * Math.PI / 180), Math.Sin(degrees * Math.PI / 180), 0);
    }

    [Fact]
    public void The_run_holds_its_climb_less_and_less()
    {
        WallRunState run = new(new Vector3D(-1, 0, 0), 400, Ticks: 1);
        const double Tick = PawnBlackboard.TickSeconds;
        Vector3D first = WallRunMovement.Velocity(run, new Vector3D(300, 60, 390), Tick);
        // The lost climb comes back, gravity takes its share, sideways speed fades and the character stays on the wall.
        const double Share = WallRunParameters.StartingGravityShare * (1 + Tick);
        Assert.Equal(400 - (AirMovementParameters.FallAcceleration * Share * Tick), first.Z, 1e-6);
        Assert.Equal(60 * (1 - (WallRunParameters.SidewaysDamping * Tick)), first.Y, 1e-6);
        Assert.Equal(300, first.X, 1e-6);
        Assert.Equal(WallRunParameters.HoldSpeed, WallRunMovement.Velocity(run, new Vector3D(0, 0, 390), Tick).X, 1e-6);

        Vector3D late = WallRunMovement.Velocity(run with { Ticks = 30 }, new Vector3D(0, 0, 100), Tick);
        Assert.Equal(100 - (AirMovementParameters.FallAcceleration * Tick), late.Z, 1e-6);
    }

    [Fact]
    public void A_wall_that_ends_or_turns_ends_the_run()
    {
        VaultCapsule capsule = new(36, 90, 90, 60);
        WallRunState run = new(new Vector3D(-1, 0, 0), 400, Ticks: 5);
        Vector3D beside = new(WallFace - 40, 0, 200);
        WallRunState followed = WallRunMovement.Follow(s_high, beside, capsule, run with { LostTicks = 2 })!.Value;
        Assert.Equal((0, -1.0), (followed.LostTicks, Math.Round(followed.Normal.X, 9)));
        Assert.Equal(run with { LostTicks = 1 }, WallRunMovement.Follow(s_high, beside with { Z = 2000 }, capsule, run));
        const double Turned = 20 * Math.PI / 180;
        Assert.Null(WallRunMovement.Follow(s_high, beside, capsule, run with { Normal = new Vector3D(-Math.Cos(Turned), Math.Sin(Turned), 0) }));
    }

    [Fact]
    public void A_run_drains_stamina_and_blocks_firing_and_equipping()
    {
        CharacterState[] run = Runs(Simulate(s_high, s_runner), out Dictionary<uint, CharacterState> states);
        CharacterState[] drained = [.. run.Where(state => state.Stamina.Drain is { Executes: true })];
        Assert.All(run[..^1], state => Assert.Equal(StaminaDrainSource.WallRun, state.Stamina.Drain!.Value.Source));
        Assert.Null(run[^1].Stamina.Drain);
        Assert.All(drained, state => Assert.Equal(states[state.Frame - 1].Stamina.Stamina + WallRunParameters.DrainMagnitude, state.Stamina.Stamina, 1e-3));

        ulong blocked = TestGameData.Data.Names.GraphFlags.WallRunning;
        Assert.All(run, state => Assert.Equal(blocked, state.GraphFlags(TestGameData.Data) & blocked));
        Assert.Equal(0UL, states[run[^1].Frame + 1].GraphFlags(TestGameData.Data) & blocked);
    }

    [Fact]
    public void A_run_that_reaches_the_edge_vaults_it_when_the_client_asks()
    {
        CharacterState[] unasked = Runs(Simulate(s_low, s_runner, floor: Pit), out Dictionary<uint, CharacterState> without);
        Assert.All(without.Values, state => Assert.Null(state.Vault));
        uint asked = unasked.First(state => Edge - state.Position.Z < 150).Frame;
        CharacterState[] run = Runs(Simulate(s_low, s_runner, floor: Pit, vaultAsked: asked), out Dictionary<uint, CharacterState> states);
        Assert.Equal(asked - 1, run[^1].Frame);
        CharacterState vault = states[asked];
        Assert.False(run[^1].WallRun!.Value.Finished);
        Assert.True(vault is { Vault.Ticks: 1, WallRun: null });
        Assert.Equal(WallRunParameters.VaultBlendSeconds, vault.Vault!.Value.EntryBlendSeconds);
        CharacterState last = states[Last - 2];
        Assert.Equal((Edge, false, null), (Math.Round(last.Position.Z), last.Body!.Value.Airborne, last.Nodes.WallRun));
        Assert.True(last.Position.X > WallFace);
        Assert.Equal(last.Nodes.GroundSlot, last.Nodes.ActiveSlot);
        ObservedNodes.AllHaveValues(states.Values);
        Assert.Contains(TestGameData.Data.Movement.Graph.Transition(CharacterGraphTransitionKind.WallRunToVault), ObservedNodes.Transitions(ObservedNodes.Seen(vault)));
    }

    [Fact]
    public void Grabbing_a_zipline_ends_the_run()
    {
        uint grab = Runs(Simulate(s_high, s_runner), out _)[5].Frame;
        CharacterState[] run = Runs(Simulate(s_high, s_runner, grab: grab), out Dictionary<uint, CharacterState> states);
        Assert.Equal((grab, true), (run[^1].Frame, run[^1].WallRun!.Value.Finished));
        Assert.Null(states[Last - 2].Nodes.WallRun);
    }

    [Theory]
    [InlineData(1)]
    [InlineData(4)]
    [InlineData(12)]
    public void Others_see_a_character_go_down_out_of_its_run(int ticks)
    {
        uint down = Runs(Simulate(s_high, s_runner), out _)[ticks].Frame;
        CharacterState[] run = Runs(Simulate(s_high, s_runner, down: down), out Dictionary<uint, CharacterState> states);
        Assert.Equal(down - 1, run[^1].Frame);
        Assert.Equal([TestGameData.Data.Movement.Graph.Transition(CharacterGraphTransitionKind.WallRunToDeath)],
            ObservedNodes.Transitions(ObservedNodes.Seen(states[down])));
        ObservedNodes.AllHaveValues(states.Values);
        CharacterState last = states[Last - 2];
        Assert.Equal((null, false, 0.0), (last.Nodes.WallRun, last.Body!.Value.Airborne, Math.Round(last.Position.Z)));
    }

    [Fact]
    public void A_snap_hook_does_not_pull_a_character_off_its_run()
    {
        CharacterState[] plain = Runs(Simulate(s_high, s_runner), out _);
        SnapHookTarget target = new(new Vector3D(0, 0, 500), SnapHookUse.Time(plain[3].Frame), 1000, 0);
        Assert.Contains(Simulate(s_high, MovementSkills.None, target: target).Values, state => state.SnapHook.Pull is not null);
        CharacterState[] run = Runs(Simulate(s_high, s_runner, target: target), out _);
        Assert.Equal(plain.Length, run.Length);
        Assert.All(run, state => Assert.Null(state.SnapHook.Pull));
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void With_Vault_Spring_a_new_jump_press_away_from_the_wall_springs_off_it(bool springs)
    {
        MovementSkills skills = s_runner with { VaultSpring = springs };
        CharacterState[] plain = Runs(Simulate(s_high, skills), out _);
        uint press = plain[8].Frame;
        Dictionary<uint, CharacterState> states = Simulate(s_high, skills, press: press);
        CharacterState[] jump = [.. states.Values.Where(state => state.Vault?.Jump is not null).OrderBy(state => state.Frame)];
        if (!springs)
        {
            Assert.Empty(jump);
            return;
        }

        Assert.Equal((press, null), (jump[0].Frame, jump[0].WallRun));
        CharacterState launched = jump.First(state => state.Vault!.Value.Jump!.Launched);
        Assert.InRange(launched.Velocity.X, -VaultJumpParameters.SpringSpeed - 50, -VaultJumpParameters.SpringSpeed + 250);
        Assert.InRange(launched.Velocity.Z, 200, 700);
        CharacterState last = states[Last - 2];
        Assert.Equal((false, 0.0, null, null), (last.Body!.Value.Airborne, Math.Round(last.Position.Z), last.Nodes.WallRun, last.Nodes.VaultJump));
        Assert.True(last.Position.X < WallFace - 300);
        Assert.Equal(last.Nodes.GroundSlot, last.Nodes.ActiveSlot);
        ObservedNodes.AllHaveValues(states.Values);
        Dictionary<int, PendulumSlot> first = ObservedNodes.Seen(jump[0]);
        Assert.Contains(TestGameData.Data.Movement.Graph.Transition(CharacterGraphTransitionKind.WallRunToVaultJump), ObservedNodes.Transitions(first));
        Assert.Equal(PawnSlideState.TimeBias + ((ulong)press * PawnBlackboard.TimePerTick),
            ObservedNodes.Field(ObservedNodes.Only(first, PawnWallRunState.DescriptorId), PawnWallRunState.JumpTimeField));
    }

    [Theory]
    [InlineData(-1, 0, 180)]
    [InlineData(-1, 0.5, 153.4349)]
    [InlineData(-0.1, 1, 135)]
    [InlineData(-0.1, -1, -135)]
    public void A_jump_off_the_wall_stays_within_a_cone(double x, double y, double degrees)
    {
        Vector3D direction = WallRunMovement.JumpDirection(new WallRunState(new Vector3D(-1, 0, 0), 0), new Vector3D(x, y, 0));
        Assert.Equal(0, Math.IEEERemainder((Math.Atan2(direction.Y, direction.X) * 180 / Math.PI) - degrees, 360), 1e-3);
    }

    [Fact]
    public void Its_nodes_take_the_next_free_slots_and_end_with_the_transition_out_of_it()
    {
        int ground = NodeLayout.Initial.GroundSlot;
        NodeLayout layout = NodeLayout.Initial.Next(Start, null, 0, wallRun: WallRunNodeStep.Start);
        Assert.Equal((new WallRunSlots(12, ground, 13) { Start = Start }, 12, -1), (layout.WallRun, layout.ActiveSlot, layout.GroundSlot));
        for (uint tick = Start + 1; tick < Start + 9; tick++)
        {
            layout = layout.Next(tick, null, 0, wallRun: WallRunNodeStep.Running);
            Assert.Equal(12, layout.ActiveSlot);
        }

        layout = layout.Next(Start + 9, null, 0, wallRun: WallRunNodeStep.Running);
        Assert.Equal((13, -1), (layout.ActiveSlot, layout.WallRun!.Value.Ground));

        NodeLayout exit = layout.Next(Start + 20, null, 0, wallRun: WallRunNodeStep.Exit);
        Assert.Equal((NodeTransition.WallRunExit, (13, exit.GroundSlot), true), (exit.Transition, exit.TransitionSlots, exit.GroundAdded));
        layout = exit;
        for (uint tick = Start + 21; tick < Start + 29; tick++)
        {
            layout = layout.Next(tick, null, 0);
            Assert.NotNull(layout.WallRun);
        }

        layout = layout.Next(Start + 29, null, 0);
        Assert.Equal((null, -1, exit.GroundSlot), (layout.WallRun, layout.TransitionSlot, layout.ActiveSlot));
    }

    [Fact]
    public void A_run_that_starts_while_the_last_one_still_blends_out_names_only_nodes_others_see()
    {
        for (uint pause = 1; pause <= 12; pause++)
        {
            NodeLayout layout = NodeLayout.Initial;
            List<CharacterState> states = [];
            for (uint tick = 0; tick < 60; tick++)
            {
                uint second = 20 + pause;
                WallRunNodeStep step = tick == 0 || tick == second ? WallRunNodeStep.Start
                    : tick == 20 || tick == second + 15 ? WallRunNodeStep.Exit
                    : tick < 20 || (tick > second && tick < second + 15) ? WallRunNodeStep.Running : WallRunNodeStep.None;
                layout = layout.Next(Start + tick, null, 0, wallRun: step);
                states.Add(ObservedNodes.With(layout));
                Assert.True(layout.TransitionSlot < 0 || layout.TransitionSlots.From != layout.TransitionSlots.To);
            }

            ObservedNodes.AllHaveValues(states);
            Assert.Equal((null, layout.GroundSlot), (layout.WallRun, layout.ActiveSlot));
        }
    }

    [Fact]
    public void A_jump_off_a_run_started_out_of_a_vaults_exit_keeps_its_own_slots()
    {
        NodeLayout layout = NodeLayout.Initial.Next(Start, null, 0, vault: VaultNodeStep.Start,
            vaulted: new VaultNode(CharacterGraphLayout.IdBias + 11, 180, default, 0, Over: true, StepUp: false, default));
        layout = layout.Next(Start + 1, null, 0, vault: VaultNodeStep.Exit);
        layout = layout.Next(Start + 2, null, 0, wallRun: WallRunNodeStep.Start);
        WallRunSlots run = layout.WallRun!.Value;
        layout = layout.Next(Start + 3, null, 0, vault: VaultNodeStep.JumpOff);
        Assert.Equal((layout.VaultEntrySlot, run.Entry, layout.VaultJump!.Value.Entry, (run.Node, layout.VaultJump.Value.Node)),
            (layout.ActiveSlot, layout.VaultEntrySlots.To, layout.WallRun!.Value.EntryTo, layout.VaultJump.Value.EntrySlots));
        List<CharacterState> states = [ObservedNodes.With(layout)];
        uint tick = Start + 4;
        for (; tick < Start + 30; tick++)
        {
            layout = layout.Next(tick, null, 0, vault: VaultNodeStep.Vaulting);
            Assert.NotNull(layout.VaultJump);
            states.Add(ObservedNodes.With(layout));
        }

        layout = layout.Next(tick++, null, 0, vault: VaultNodeStep.Exit);
        Assert.True(layout.GroundAdded);
        for (int step = 0; step < 15; step++)
        {
            layout = layout.Next(tick++, null, 0);
            states.Add(ObservedNodes.With(layout));
        }

        ObservedNodes.AllHaveValues(states);
        Assert.Equal((null, null, -1, -1), (layout.VaultJump, layout.WallRun, layout.VaultSlot, layout.TransitionSlot));
        Assert.Equal(layout.GroundSlot, layout.ActiveSlot);
    }

    [Fact]
    public void A_character_that_leaves_the_simulated_run_is_followed()
    {
        // The client falls back to the floor while the simulation runs up the wall.
        Dictionary<uint, CharacterState> plain = Simulate(s_high, MovementSkills.None);
        Dictionary<uint, CharacterState> states = Simulate(s_high, s_runner,
            reported: frame => plain.TryGetValue(frame - 1, out CharacterState state) ? state.Position : new Vector3D(-100, 0, 0));
        Assert.Contains(states.Values, state => state.WallRun is not null);
        CharacterState last = states[Last - 2];
        Assert.Equal((null, false), (last.WallRun, last.Body!.Value.Airborne));
        Assert.InRange((last.Position.X - plain[Last - 2].Position.X) + (last.Position.Z - plain[Last - 2].Position.Z), -5, 5);
    }

    [Theory]
    [InlineData(0, 0)]
    [InlineData(2, 0)]
    [InlineData(-2, 0)]
    [InlineData(0, 2)]
    public void A_client_that_reports_the_run_keeps_it(double higher, double aside)
    {
        // The first half of a run climbs almost evenly, as a character does on something that moves.
        Dictionary<uint, CharacterState> client = Simulate(s_high, s_runner);
        Dictionary<uint, CharacterState> states = Simulate(s_high, s_runner,
            reported: frame => Beside(client.TryGetValue(frame - 1, out CharacterState state) ? state.Position : new Vector3D(100, 0, 0)));
        Assert.Equal(client.Values.Where(state => state.WallRun is not null).Select(state => state.Frame).Order(),
            states.Values.Where(state => state.WallRun is not null).Select(state => state.Frame).Order());
        Assert.All(states.Values.Where(state => state.WallRun is not null), state => Assert.InRange(state.Position.Z, client[state.Frame].Position.Z - 3, client[state.Frame].Position.Z + 3));
        return;

        Vector3D Beside(Vector3D at) => at with { Y = at.Y + aside, Z = at.Z + higher };
    }

    private static CharacterState[] Runs(Dictionary<uint, CharacterState> states, out Dictionary<uint, CharacterState> all)
    {
        all = states;
        CharacterState[] run = [.. states.Values.Where(state => state.WallRun is not null).OrderBy(state => state.Frame)];
        Assert.NotEmpty(run);
        return run;
    }

    // A character that sprints at the wall, jumps and asks for a run in the air; for a press it steers away a tick before.
    private static Dictionary<uint, CharacterState> Simulate(CollisionWorld world, MovementSkills skills, bool asks = true,
        MovementButtons airButtons = MovementButtons.Sprint, bool exhausted = false, uint? press = null, Func<uint, Vector3D>? reported = null, double floor = 0,
        uint? vaultAsked = null, uint? grab = null, SnapHookTarget? target = null, uint? down = null)
    {
        Vector3D from = new(100, 0, floor);
        CharacterState state = new(0, from, false) { SnapHook = SnapHookUse.None with { Target = target } };
        if (exhausted)
        {
            state = state with { Stamina = state.Stamina with { Stamina = 0, Exhausted = true } };
        }

        PlayerMovement movement = PlayerMovement.From(TestGameData.Data, TestGameData.Dam, Start, state, 0, world,
            reported is null ? double.PositiveInfinity : 3, skills);
        if (grab is { } grabbed)
        {
            movement.Ride(grabbed, ZiplineLine.From(TestGameData.Data, TestGameData.Dam.ZiplineLines[0]));
        }

        if (down is { } hit)
        {
            movement.SetVitals(hit, new VitalInput(VitalStatus.Downed));
        }

        return ScriptedClient.Deliver(movement, Script, ScriptedClient.InOrder(Start + 3, Last)).ToDictionary(after => after.Frame);

        ScriptedFrame Script(uint frame) => new(reported?.Invoke(frame) ?? from,
            press is { } away && frame + 1 >= away ? (sbyte)(frame <= away ? -Full : 0) : Full, 0,
            frame == press ? MovementButtons.Jump | MovementButtons.Sprint
                : frame == Jump ? MovementButtons.Jump | MovementButtons.Sprint
                : frame > Jump ? airButtons : MovementButtons.Sprint,
            (asks && frame > Jump ? 1UL << WallRunParameters.RequestBit : 0) | (frame == vaultAsked ? 1UL << VaultParameters.RequestBit : 0));
    }

    private static CollisionWorld Level(float floor, float edge) => ScriptedClient.World((new Vector3D(0, 0, floor - 10), new Vector3(8000, 8000, 10)),
        (new Vector3D(WallFace + 4000, 0, (floor + edge) / 2), new Vector3(4000, 4000, (edge - floor) / 2)));
}
