using System.Numerics;
using Ares.Common.Game.Skills;
using Ares.Common.GameData;
using Ares.Raid.World.Collision;
using Ares.Raid.World.Movement;
using Ares.Raid.World.Players;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game;
using Ares.Structs.Game.Movement;
using Ares.Structs.Game.Pendulum;

namespace Ares.Raid.Tests.World.Movement;

/// <summary>Leaving a vault: the jump off the wall, the jump on from the top and letting go.</summary>
public sealed class VaultJumpMovementTests
{
    private const uint Start = 30;
    private const uint Vault = Start + 12;
    private const sbyte Full = 126;
    private const sbyte Back = -126;

    private static readonly MovementSkills s_spring = MovementSkills.None with { VaultSpring = true };
    private static readonly VaultNode s_vault = new(CharacterGraphLayout.IdBias + 11, 180, default, 0, Over: true, StepUp: false, default);

    // A thin wall the character vaults over, and a high block it climbs.
    private static readonly CollisionWorld s_wall = Level(new Vector3D(100, 0, 57.5), new Vector3(10, 500, 57.5f));
    private static readonly CollisionWorld s_block = Level(new Vector3D(500, 0, 115), new Vector3(410, 500, 115));

    [Fact]
    public void With_the_skill_a_jump_press_on_top_springs_the_character_on()
    {
        Dictionary<uint, CharacterState> states = Run(s_wall, s_spring, Full, 0, MovementButtons.Jump, spring: true);
        CharacterState[] jump = Jump(states);
        Assert.Equal((true, false), (jump[0].Vault!.Value.Asked!.Value.Spring, jump[0].Vault!.Value.Asked!.Value.Drops));

        // It flies off at its launch speed, with some of the vault's own speed while the two still blend, and up.
        CharacterState launched = jump.First(state => state.Vault!.Value.Jump!.Launched);
        Assert.InRange(launched.Velocity.X, VaultJumpParameters.SpringSpeed, VaultJumpParameters.SpringSpeed + 200);
        Assert.InRange(launched.Velocity.Z, 200, 500);
        Assert.Equal((CharacterStance.InAir, LocoMode.Running), (launched.Stance, launched.Locomotion));
        Assert.True(jump[^1].VaultFinished);
        Assert.Equal((null, true), (states[jump[^1].Frame + 1].Vault, states[jump[^1].Frame + 1].Body!.Value.Airborne));

        // It comes down on the floor beyond the wall and moves on.
        CharacterState last = states.Values.MaxBy(state => state.Frame);
        Assert.Equal((false, 0.0), (last.Body!.Value.Airborne, Math.Round(last.Position.Z)));
        Assert.True(last.Position.X > 200);
    }

    [Fact]
    public void Other_players_see_the_nodes_of_a_jump()
    {
        Dictionary<uint, CharacterState> spring = Run(s_wall, s_spring, Full, 0, MovementButtons.Jump, spring: true);
        ObservedNodes.AllHaveValues(spring.Values);
        CharacterState[] jump = Jump(spring);
        CharacterGraph graph = TestGameData.Data.Movement.Graph;
        Assert.Contains(graph.Transition(CharacterGraphTransitionKind.VaultToVaultJump), ObservedNodes.Transitions(ObservedNodes.Seen(jump[0])));
        Assert.All(jump, state =>
        {
            Dictionary<int, PendulumSlot> frame = ObservedNodes.Seen(state);
            VaultJumpState shown = state.Vault!.Value.Jump!;
            PendulumSlot node = ObservedNodes.Only(frame, PawnVaultJumpState.DescriptorId);
            PendulumSlot clip = ObservedNodes.Only(frame, PawnVaultJumpState.ClipDescriptorId);
            Assert.Equal((PawnVaultJumpState.NodeDataValue, PawnSlideState.TimeBias + ((ulong)jump[0].Frame * PawnBlackboard.TimePerTick), (ulong)clip.Slot),
                (ObservedNodes.Field(node, PawnVaultJumpState.NodeDataField), ObservedNodes.Field(node, PawnVaultJumpState.StartTimeField),
                    ObservedNodes.Field(node, PawnVaultJumpState.ClipSlotField)));
            Assert.Equal(1, ObservedNodes.Vector(node, PawnVaultJumpState.DirectionXField).X, 0.1);
            Assert.Equal((graph.FirstClip(CharacterGraphClips.VaultJumpOff) + (ulong)VaultJumpOffClip.SpringForwards, shown.Launched ? PawnVaultJumpState.LaunchedFlag : 0),
                (ObservedNodes.Field(clip, PawnVaultJumpState.ClipIdField), ObservedNodes.Field(clip, PawnVaultJumpState.ClipFlagsField)));
            Vector3D velocity = ObservedNodes.Vector(clip, PawnVaultJumpState.ClipVelocityXField);
            Assert.Equal((VaultJumpParameters.SpringSpeed, 0.0, VaultJumpParameters.SpringRise), (Math.Round(velocity.X), Math.Round(velocity.Y), Math.Round(velocity.Z)));
            Vector3D place = ObservedNodes.Vector(clip, PawnVaultJumpState.ClipLocationXField, PawnBlackboard.PositionRange);
            Assert.Equal(shown.Path.Anchor.X, place.X, 0.1);
            Assert.Equal(shown.Path.Anchor.Z, place.Z, 0.1);
        });
        ObservedNodes.AllHaveValues(Run(s_block, MovementSkills.None, Back, 0, MovementButtons.Jump, spring: false).Values);
        ObservedNodes.AllHaveValues(Run(s_block, MovementSkills.None, 0, 0, MovementButtons.Crouch, spring: false).Values);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void Others_see_a_character_go_down_out_of_its_vault_or_its_jump(bool jumped)
    {
        CharacterState[] moving = [.. Run(s_wall, s_spring, Full, 0, MovementButtons.Jump, spring: true).Values.Where(state => state.Vault is { } vault && vault.Jump is not null == jumped)];
        Assert.True(moving.Length > 5);
        foreach (uint down in new[] { moving[0].Frame + 1, moving[^1].Frame })
        {
            Dictionary<uint, CharacterState> states = Run(s_wall, s_spring, Full, 0, MovementButtons.Jump, spring: true, down: down);
            Assert.Equal([TestGameData.Data.Movement.Graph.Transition(jumped ? CharacterGraphTransitionKind.VaultJumpToDeath : CharacterGraphTransitionKind.VaultToDeath)],
                ObservedNodes.Transitions(ObservedNodes.Seen(states[down])));
            ObservedNodes.AllHaveValues(states.Values);
            CharacterState last = states.Values.MaxBy(state => state.Frame);
            Assert.Equal((-1, null), (last.Nodes.VaultSlot, last.Nodes.VaultJump));
        }
    }

    [Fact]
    public void Without_the_skill_a_jump_press_on_top_does_nothing()
    {
        Dictionary<uint, CharacterState> states = Run(s_wall, MovementSkills.None, Full, 0, MovementButtons.Jump, spring: true);
        Assert.Empty(Jump(states));
        Assert.All(states.Values, state => Assert.Null(state.Vault?.Asked));
    }

    [Theory]
    [InlineData(Back, 0, -1, 0)]
    [InlineData(0, Full, 0, 1)]
    [InlineData(0, Back, 0, -1)]
    public void A_jump_press_away_from_the_wall_leaps_off_it(sbyte forward, sbyte right, int x, int y)
    {
        CharacterState plain = Launched(MovementSkills.None);
        Assert.Equal((x * VaultJumpParameters.WallSpeed, y * VaultJumpParameters.WallSpeed), (Math.Round(plain.Velocity.X), Math.Round(plain.Velocity.Y)));
        Assert.Equal(VaultJumpParameters.WallRise, plain.Velocity.Z, 1e-6);

        // The skill only makes the leap faster along the ground.
        CharacterState skilled = Launched(MovementSkills.None with { WallLeapSpeedMultiplier = 1.5 });
        Assert.Equal((plain.Velocity.X * 1.5, plain.Velocity.Y * 1.5, plain.Velocity.Z), (skilled.Velocity.X, skilled.Velocity.Y, skilled.Velocity.Z));
        return;

        CharacterState Launched(MovementSkills skills) =>
            Jump(Run(s_block, skills, forward, right, MovementButtons.Jump, spring: false)).First(state => state.Vault!.Value.Jump!.Launched);
    }

    [Fact]
    public void A_crouch_press_lets_go_of_the_wall()
    {
        Dictionary<uint, CharacterState> states = Run(s_block, MovementSkills.None, Full, 0, MovementButtons.Crouch, spring: false);
        CharacterState[] jump = Jump(states);
        CharacterState asked = states.Values.First(state => state.Vault?.Asked is not null);
        Assert.Equal((true, 9), (asked.Vault!.Value.Asked!.Value.Drops, asked.CrouchBlockTicks));
        Assert.Equal(8, states[asked.Frame + 1].CrouchBlockTicks);

        CharacterState launched = jump.First(state => state.Vault!.Value.Jump!.Launched);
        Assert.Equal(-VaultJumpParameters.DropSpeed, launched.Velocity.Z, 1e-6);
        CharacterState last = states.Values.MaxBy(state => state.Frame);
        Assert.Equal((false, 0.0), (last.Body!.Value.Airborne, Math.Round(last.Position.Z)));
        Assert.True(last.Position.X < 90);
    }

    [Fact]
    public void A_jump_off_a_vault_costs_no_stamina_and_chains_the_flow()
    {
        Dictionary<uint, CharacterState> states = Run(s_wall, s_spring with { KeepsFlow = true }, Full, 0, MovementButtons.Jump, spring: true);
        CharacterState[] jump = Jump(states);
        Assert.Equal(states[jump[0].Frame - 1].FlowMeter + FlowStateParameters.ChainGain, jump[0].FlowMeter, 0.01);
        Assert.True(jump[1].FlowMeter < jump[0].FlowMeter);
        Assert.All(jump, state => Assert.True(state.Stamina.Stamina >= states[state.Frame - 1].Stamina.Stamina));
    }

    [Fact]
    public void A_character_that_leaves_the_simulated_jump_is_followed()
    {
        // The client stays on the block while the simulation leaps off it.
        Dictionary<uint, CharacterState> plain = Run(s_block, MovementSkills.None, Back, 0, MovementButtons.Jump, spring: false);
        CharacterState launched = Jump(plain).First(state => state.Vault!.Value.Jump!.Launched);
        Dictionary<uint, CharacterState> states = Run(s_block, MovementSkills.None, Back, 0, MovementButtons.Jump, spring: false,
            frame => plain.TryGetValue(Math.Min(frame, launched.Frame) - 1, out CharacterState state) ? state.Position : new Vector3D(-100, 0, 0));
        CharacterState followed = states.Values.First(state => state is { Frame: > Vault, VaultFollowedTicks: > 0 });
        Assert.InRange(followed.Frame, launched.Frame, launched.Frame + 3);
        Assert.Equal(launched.Position.X, states.Values.MaxBy(state => state.Frame).Position.X, 30.0);
    }

    [Fact]
    public void Jumps_are_placed_against_the_obstacle_and_springs_ahead()
    {
        // The vault kept the direction the character came from, at an angle to the obstacle.
        IReadOnlyList<VaultJumpOff> jumpOffs = TestGameData.Data.Movement.UnarmedVaults.JumpOffs;
        VaultState vault = new(jumpOffs[(int)VaultJumpOffClip.Left].Clip, VaultKind.Over, new Vector3D(100, 0, 100), 0.6, 1, 0, default) { ObstacleHeading = 0.1 };
        Vector3D feet = new(60, 0, 20);
        VaultState leap = Path(new VaultJumpRequest(new Vector3D(0, 1, 0), Spring: false));
        Assert.Equal(0.1, leap.Heading, 1e-9);
        VaultState ahead = Path(new VaultJumpRequest(new Vector3D(Math.Cos(0.1), Math.Sin(0.1), 0), Spring: true));
        VaultState aside = Path(new VaultJumpRequest(new Vector3D(Math.Cos(0.8), Math.Sin(0.8), 0), Spring: true));
        Assert.Equal((0.1, 0.8), (Math.Round(ahead.Heading, 9), Math.Round(aside.Heading, 9)));
        Assert.Equal(ahead.StartTime, aside.StartTime, 1e-9);
        return;

        VaultState Path(VaultJumpRequest asked) => VaultJumpMovement.Begin(vault with { Asked = asked }, jumpOffs, feet, default, 0.1, 1).Path;
    }

    [Fact]
    public void A_press_counts_only_while_the_animation_takes_it()
    {
        Dictionary<uint, CharacterState> states = Run(s_block, s_spring, Full, 0, MovementButtons.None, spring: false);
        VaultState[] vault = [.. states.Values.Where(state => state.Vault is not null).Select(state => state.Vault!.Value)];
        VaultJumpWindow wall = vault[0].Clip.Sequence.JumpWindows.First(window => window is { Kind: VaultJumpKind.JumpOff, Phase: VaultJumpPhase.Press });
        foreach (VaultState state in vault)
        {
            double time = VaultMovement.AnimationSeconds(state, state.Ticks);
            VaultJumpRequest? back = VaultJumpMovement.Press(state, new MovementInput(1, Back, 0, MovementButtons.Jump), 0, canSpring: false);
            Assert.Equal(time >= wall.Start && time <= wall.End, back is { Spring: false, Drops: false });
            Assert.Null(VaultJumpMovement.Press(state, new MovementInput(1, Back, 0, MovementButtons.None), 0, canSpring: true));
            Assert.Null(VaultJumpMovement.Press(state, new MovementInput(1, Back, 0, MovementButtons.Jump | MovementButtons.PreviousJump), 0, canSpring: true));
        }

        // On top, a press backwards springs back with the skill and lets go without it.
        VaultState top = vault.First(state => VaultJumpMovement.Press(state, new MovementInput(1, Back, 0, MovementButtons.Jump), 0, true) is { Spring: true });
        Assert.Equal(new VaultJumpRequest(new Vector3D(0, 0, -1), Spring: true), VaultJumpMovement.Press(top, new MovementInput(1, Back, 0, MovementButtons.Jump), 0, false));
        Assert.Equal(-1, VaultJumpMovement.Press(top, new MovementInput(1, Back, 0, MovementButtons.Jump), 0, true)!.Value.Direction.X, 1e-9);
    }

    [Fact]
    public void Its_nodes_take_the_next_free_slots_and_end_with_the_transition_out_of_it()
    {
        NodeLayout layout = NodeLayout.Initial.Next(Start, null, 0, vault: VaultNodeStep.Start, vaulted: s_vault);
        for (uint tick = Start + 1; tick < Start + 10; tick++)
        {
            layout = layout.Next(tick, null, 0, vault: VaultNodeStep.Vaulting);
        }

        // Ground 8 and the vault's 12, 13 and 14 are taken; the transition into the vault blends into the new one.
        NodeLayout jump = layout.Next(Start + 10, null, 0, vault: VaultNodeStep.JumpOff);
        Assert.Equal((new VaultJumpSlots(15, 16, 17) { EntrySlots = (13, 16), Start = Start + 10 }, (8, 15), 12),
            (jump.VaultJump, jump.VaultEntrySlots, jump.ActiveSlot));
        layout = jump;
        for (uint tick = Start + 11; tick < Start + 19; tick++)
        {
            layout = layout.Next(tick, null, 0, vault: VaultNodeStep.Vaulting);
        }

        Assert.Equal((13, 15), (layout.VaultSlot, layout.ActiveSlot));
        layout = layout.Next(Start + 19, null, 0, vault: VaultNodeStep.Vaulting);
        Assert.Equal((-1, 16, true), (layout.VaultSlot, layout.ActiveSlot, layout.VaultRunning));

        NodeLayout exit = layout.Next(Start + 26, null, 0, vault: VaultNodeStep.Exit);
        Assert.Equal((NodeTransition.VaultJumpExit, (16, exit.GroundSlot), false, true), (exit.Transition, exit.TransitionSlots, exit.VaultRunning, exit.GroundAdded));
        layout = exit;
        for (uint tick = Start + 27; tick < Start + 41; tick++)
        {
            layout = layout.Next(tick, null, 0);
            Assert.NotNull(layout.VaultJump);
        }

        layout = layout.Next(Start + 41, null, 0);
        Assert.Equal((null, -1, exit.GroundSlot), (layout.VaultJump, layout.TransitionSlot, layout.ActiveSlot));
    }

    [Fact]
    public void A_jump_that_lands_before_it_took_over_blends_on_into_its_landing()
    {
        NodeLayout layout = NodeLayout.Initial.Next(Start, null, 0, vault: VaultNodeStep.Start, vaulted: s_vault).Next(Start + 1, null, 0, vault: VaultNodeStep.JumpOff);
        VaultJumpSlots jump = layout.VaultJump!.Value;
        NodeLayout landed = layout.Next(Start + 2, null, 0, vault: VaultNodeStep.Land);
        Assert.Equal((NodeTransition.VaultJumpLanding, (jump.Node, landed.GroundSlot), (layout.VaultSlot, landed.TransitionSlot), layout.VaultEntrySlot),
            (landed.Transition, landed.TransitionSlots, landed.VaultJump!.Value.EntrySlots, landed.ActiveSlot));
        CharacterState[] states = new CharacterState[25];
        for (uint tick = 0; tick < states.Length; tick++)
        {
            states[tick] = ObservedNodes.With(landed);
            landed = landed.Next(Start + 3 + tick, null, 0);
        }

        ObservedNodes.AllHaveValues(states);
        Assert.Equal((null, -1), (landed.VaultJump, landed.TransitionSlot));
    }

    [Theory]
    [InlineData(GameNames.SkillTags.VaultSpring)]
    [InlineData(GameNames.SkillTags.WallLeapSpeed)]
    public void The_skills_reach_the_movement(string tag)
    {
        SkillRank[] ranks = [PlayerSkillTests.Highest(PlayerSkillTests.Skill(tag))];
        MovementSkills skills = SkilledCharacter.Movement(new CharacterSkills(TestGameData.Data, TestGameData.Raid.Skills, ranks));
        Assert.Equal((tag == GameNames.SkillTags.VaultSpring, tag == GameNames.SkillTags.WallLeapSpeed), (skills.VaultSpring, skills.WallLeapSpeedMultiplier > 1.4));
    }

    private static CharacterState[] Jump(Dictionary<uint, CharacterState> states) => [.. states.Values.Where(state => state.Vault?.Jump is not null).OrderBy(state => state.Frame)];

    // A character that walks at the obstacle, vaults it, and presses a button in the first window that takes the press.
    private static Dictionary<uint, CharacterState> Run(CollisionWorld world, MovementSkills skills, sbyte forward, sbyte right, MovementButtons button, bool spring,
        Func<uint, Vector3D>? reported = null, uint? down = null)
    {
        CharacterState vaulting = Simulate(null).Values.First(state => state is { Vault: { } vault, VaultFinished: false }
            && vault.Clip.Sequence.JumpWindows.Any(window => window.Kind == (spring ? VaultJumpKind.Spring : VaultJumpKind.JumpOff) && window.Phase == VaultJumpPhase.Press
                && window.Start < VaultMovement.AnimationSeconds(vault, vault.Ticks)));
        return Simulate(vaulting.Frame);

        Dictionary<uint, CharacterState> Simulate(uint? press)
        {
            CharacterState state = new(0, new Vector3D(-100, 0, 0), false);
            PlayerMovement movement = PlayerMovement.From(TestGameData.Data, TestGameData.Dam, Start, state, 0, world,
                reported is null ? double.PositiveInfinity : 3, skills);
            if (press is not null && down is { } hit)
            {
                movement.SetVitals(hit, new VitalInput(VitalStatus.Downed));
            }

            return ScriptedClient.Deliver(movement, Script, ScriptedClient.InOrder(Start + 3, Vault + 150)).ToDictionary(after => after.Frame);

            ScriptedFrame Script(uint frame) => new(reported?.Invoke(frame) ?? new Vector3D(-100, 0, 0), frame <= Vault ? Full : frame == press ? forward : (sbyte)0,
                frame == press ? right : (sbyte)0, frame == press ? button : MovementButtons.None, frame == Vault ? 1UL << VaultParameters.RequestBit : 0);
        }
    }

    private static CollisionWorld Level(Vector3D center, Vector3 halfExtents) =>
        ScriptedClient.World((new Vector3D(0, 0, -10), new Vector3(4000, 4000, 10)), (center, halfExtents));
}
