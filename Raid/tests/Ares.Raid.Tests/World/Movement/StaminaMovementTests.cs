using System.Numerics;
using Ares.Raid.World.Collision;
using Ares.Raid.World.Movement;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Movement;
using Ares.Structs.Game.World;

namespace Ares.Raid.Tests.World.Movement;

/// <summary>What a simulated character's moves do to its stamina, and what its stamina does to its moves.</summary>
public sealed class StaminaMovementTests
{
    private const uint Start = 30;
    private const float Precision = 1e-3f;
    private const sbyte Ahead = 126;
    private static readonly CollisionWorld s_floor = ScriptedClient.World((new Vector3D(0, 0, -10), new Vector3(8000, 8000, 10)));

    // Without a recharge a character's stamina shows its costs alone.
    private static readonly StaminaProfile s_noRecharge = StaminaProfile.Default with { RechargeMultiplier = 0 };

    [Fact]
    public void A_sprint_runs_out_the_character_runs_until_it_recovered_and_sprints_on()
    {
        StaminaProfile small = StaminaProfile.Default with { Maximum = 12, ExhaustedExitThreshold = 10 };
        Dictionary<uint, CharacterState> states = Run(Character(small), Start + 200, _ => new ScriptedFrame(default, Ahead, Buttons: MovementButtons.Sprint));

        uint exhausted = states.Values.First(state => state.Exhausted).Frame;
        Assert.True(states[exhausted - 1].Stamina.Stamina < 1);
        // The tick that marks the character exhausted still sprints: the movement reads the mark of the tick before.
        Assert.Equal(LocoMode.Sprinting, states[exhausted].Locomotion);
        uint recovered = states.Values.First(state => state.Frame > exhausted && !state.Exhausted).Frame;
        Assert.InRange(states[recovered - 1].Stamina.Stamina, 10, 12);
        Assert.All(Range(states, exhausted + 1, recovered), state =>
        {
            Assert.Equal(LocoMode.Running, state.Locomotion);
            Assert.Null(state.Stamina.Drain);
        });
        Assert.Equal(GroundMovementParameters.Unarmed.MaximumSpeed, Speed(states[recovered]), 1);
        Assert.Equal(LocoMode.Sprinting, states[recovered + 1].Locomotion);

        // Running recharges 5.5 a second.
        Assert.Equal(5.5f, states[recovered].Stamina.RechargeRate);
        Assert.InRange((recovered - exhausted) / 30.0, 9 / 5.5, 11 / 5.5);
    }

    [Fact]
    public void An_exhausted_character_is_marked_in_the_upper_graph_tags()
    {
        ulong mark = TestGameData.Tags.StatusExhausted.Mask;
        CharacterState rested = new(Start, default, false);
        Assert.Equal(0UL, rested.UpperGraphFlags(TestGameData.Data) & mark);
        CharacterState exhausted = rested with { Stamina = rested.Stamina with { Exhausted = true } };
        Assert.Equal(mark, exhausted.UpperGraphFlags(TestGameData.Data) & mark);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void An_exhausted_character_without_a_load_runs_crouches_and_aims_at_its_ordinary_speeds(bool armed)
    {
        MovementModifiers tired = MovementModifiers.From(CarriedMovement.None.Input(electrified: false) with { Exhausted = true });
        Assert.Equal(armed ? GroundMovementParameters.Armed : GroundMovementParameters.Unarmed, tired.Run(armed));
        Assert.Equal(GroundMovementParameters.Crouched.MaximumSpeed, tired.CrouchSpeed);
        Assert.Equal(GroundMovementParameters.Aiming.MaximumSpeed, tired.AimingSpeed);
        Assert.Equal((false, false, 0UL), (tired.WalkForced, tired.JumpBlocked, tired.GraphTags(TestGameData.Tags)));
    }

    [Theory]
    [InlineData(false, 20f, DodgeRollKind.Standard, 80f)]
    [InlineData(true, 40f, DodgeRollKind.Sprint, null)]
    public void A_roll_costs_its_stamina_on_its_first_tick(bool sprinting, float cost, DodgeRollKind kind, float? left)
    {
        const uint Roll = Start + 20;
        MovementButtons held = sprinting ? MovementButtons.Sprint : MovementButtons.None;
        Dictionary<uint, CharacterState> states = Run(Character(s_noRecharge), Roll + 10,
            frame => new ScriptedFrame(default, Ahead, Buttons: frame == Roll ? held | MovementButtons.DodgeRoll : held));

        Assert.Equal(kind, states[Roll].Roll!.Value.Kind);
        Assert.Equal(cost, states[Roll - 1].Stamina.Stamina - states[Roll].Stamina.Stamina, Precision);
        // Its other ticks cost nothing, and the roll's node holds the sprint's drain off.
        Assert.Equal(states[Roll].Stamina.Stamina, states[Roll + 9].Stamina.Stamina);
        Assert.Null(states[Roll].Stamina.Drain);
        Assert.Equal(left ?? states[Roll].Stamina.Stamina, states[Roll].Stamina.Stamina);
    }

    [Fact]
    public void A_melee_attack_costs_its_stamina_and_keeps_the_character_from_rolling_vaulting_and_equipping()
    {
        const uint Press = Start + 12;
        CollisionWorld wall = ScriptedClient.World((new Vector3D(0, 0, -10), new Vector3(4000, 4000, 10)), (new Vector3D(100, 0, 57.5), new Vector3(10, 500, 57.5f)));
        Vector3D before = new(-100, 0, 0);
        PlayerMovement movement = Character(s_noRecharge, world: wall, position: before);
        Dictionary<uint, CharacterState> states = Run(movement, Press + 4,
            frame => new ScriptedFrame(before, Ahead, Buttons: frame == Press ? MovementButtons.DodgeRoll : MovementButtons.None, Claims: frame == Press ? 1UL << VaultParameters.RequestBit : 0),
            new HeldItemInput(HeldItemMovementParameters.Default) { Melee = new MeleeMovement(BlocksActions: true, BlocksSprint: true, StaminaCost: 2) });

        Assert.Equal(2, states[Press - 1].Stamina.Stamina - states[Press].Stamina.Stamina, Precision);
        Assert.All(Range(states, Press, Press + 4), state => Assert.True(state is { Roll: null, Vault: null, VaultFollowedTicks: 0 }));
        ulong blocks = TestGameData.Flags.MeleeAttacking;
        Assert.Equal(blocks, states[Press].GraphFlags(TestGameData.Data) & blocks);
        Assert.True(movement.EquipBlocked);
    }

    [Fact]
    public void A_melee_attack_on_the_way_back_keeps_a_character_from_sprinting_only()
    {
        const uint Roll = Start + 12;
        PlayerMovement movement = Character(s_noRecharge);
        Dictionary<uint, CharacterState> states = Run(movement, Roll + 2,
            frame => new ScriptedFrame(default, Ahead, Buttons: MovementButtons.Sprint | (frame == Roll ? MovementButtons.DodgeRoll : MovementButtons.None)),
            new HeldItemInput(HeldItemMovementParameters.Default) { Melee = new MeleeMovement(BlocksActions: false, BlocksSprint: true, StaminaCost: 0) });

        Assert.Equal(LocoMode.Running, states[Roll - 1].Locomotion);
        Assert.False(states[Roll - 1].MeleeAttacking);
        Assert.NotNull(states[Roll].Roll);
    }

    [Fact]
    public void A_bash_costs_its_stamina_and_keeps_the_character_from_rolling_equipping_and_sprinting()
    {
        const uint Roll = Start + 12;
        GraphTagBits tags = TestGameData.Tags;
        PlayerMovement movement = Character(s_noRecharge);
        Dictionary<uint, CharacterState> bashing = Bash(movement, new BashMovement(Available: false, Running: true, BlocksSprint: true, StaminaCost: 2));

        Assert.Equal(2, bashing[Roll - 1].Stamina.Stamina - bashing[Roll].Stamina.Stamina, Precision);
        Assert.Equal((LocoMode.Running, null), (bashing[Roll].Locomotion, bashing[Roll].Roll));
        ulong blocks = TestGameData.Flags.MeleeAttacking | tags.AbilityBlockInputSprintFirearmBash.Mask;
        Assert.Equal(blocks, bashing[Roll].GraphFlags(TestGameData.Data) & blocks);
        Assert.Equal(tags.UiSkillStateActiveFirearmBash.Mask, bashing[Roll].UpperGraphFlags(TestGameData.Data));
        Assert.True(movement.EquipBlocked);

        // While it winds up the character goes on sprinting; a gun that only could bash blocks nothing.
        Dictionary<uint, CharacterState> windingUp = Bash(Character(s_noRecharge), new BashMovement(Available: false, Running: true, BlocksSprint: false, StaminaCost: 0));
        Assert.Equal(LocoMode.Sprinting, windingUp[Roll].Locomotion);
        Dictionary<uint, CharacterState> ready = Bash(Character(s_noRecharge), new BashMovement(Available: true, Running: false, BlocksSprint: false, StaminaCost: 0));
        Assert.Equal(0UL, ready[Roll - 1].GraphFlags(TestGameData.Data) & blocks);
        Assert.Equal(tags.UiSkillStateAvailableFirearmBash.Mask, ready[Roll - 1].UpperGraphFlags(TestGameData.Data));
        Assert.NotNull(ready[Roll].Roll);
        return;

        static Dictionary<uint, CharacterState> Bash(PlayerMovement movement, BashMovement bash) => Run(movement, Roll + 2,
            frame => new ScriptedFrame(default, Ahead, Buttons: MovementButtons.Sprint | (frame == Roll ? MovementButtons.DodgeRoll : MovementButtons.None)),
            new HeldItemInput(HeldItemMovementParameters.Default) { Weapon = true, Bash = bash });
    }

    [Fact]
    public void An_exhausted_character_rolls_shorter_and_vaults_slower()
    {
        const uint Move = Start + 12;
        CollisionWorld wall = ScriptedClient.World((new Vector3D(0, 0, -10), new Vector3(4000, 4000, 10)), (new Vector3D(100, 0, 57.5), new Vector3(10, 500, 57.5f)));
        Vector3D before = new(-100, 0, 0);

        Assert.Equal(DodgeRollKind.Standard, Roll(exhausted: false).Kind);
        Assert.Equal(DodgeRollKind.Exhausted, Roll(exhausted: true).Kind);
        VaultClip[] ordinary = [.. Clips(TestGameData.Data.Movement.UnarmedVaults)];
        VaultClip[] slower = [.. Clips(TestGameData.Data.Movement.UnarmedExhaustedVaults)];
        Assert.Contains(Vault(StaminaProfile.Default, exhausted: false).Clip, ordinary);
        VaultState tired = Vault(StaminaProfile.Default, exhausted: true);
        Assert.Contains(tired.Clip, slower);
        Assert.DoesNotContain(tired.Clip, ordinary);
        Assert.Contains(Vault(StaminaProfile.Default with { ExhaustedVaultsDisabled = true }, exhausted: true).Clip, ordinary);
        return;

        static IEnumerable<VaultClip> Clips(VaultDefinitionSet set) => set.Ground.SelectMany(row => row.Speeds).SelectMany(speed => (VaultClip[])[speed.Over, speed.Onto]);

        DodgeRollState Roll(bool exhausted) => Run(Character(StaminaProfile.Default, exhausted ? 3 : 100, exhausted), Move + 2,
            frame => new ScriptedFrame(default, Ahead, Buttons: frame == Move ? MovementButtons.DodgeRoll : MovementButtons.None))[Move].Roll!.Value;

        VaultState Vault(StaminaProfile profile, bool exhausted) => Run(Character(profile, exhausted ? 3 : 100, exhausted, wall, before), Move + 4,
            frame => new ScriptedFrame(before, Ahead, Claims: frame == Move ? 1UL << VaultParameters.RequestBit : 0)).Values.First(state => state.Vault is not null).Vault!.Value;
    }

    [Theory]
    [InlineData(false, 100f - (15 * 115 / 350f))]
    [InlineData(true, 100f)]
    public void A_vault_costs_stamina_for_its_height_once(bool free, float left)
    {
        const uint Vault = Start + 12;
        CollisionWorld wall = ScriptedClient.World((new Vector3D(0, 0, -10), new Vector3(4000, 4000, 10)), (new Vector3D(100, 0, 57.5), new Vector3(10, 500, 57.5f)));
        Vector3D before = new(-100, 0, 0);
        Dictionary<uint, CharacterState> states = Run(Character(s_noRecharge with { FreeVaults = free }, world: wall, position: before), Vault + 50,
            frame => new ScriptedFrame(before, frame <= Vault ? Ahead : (sbyte)0, Claims: frame == Vault ? 1UL << VaultParameters.RequestBit : 0));

        uint first = states.Values.First(state => state.Vault is not null).Frame;
        Assert.Equal(115, states[first].Vault!.Value.Height, 0);
        Assert.Equal(100f, states[first - 1].Stamina.Stamina);
        Assert.Equal(left, states[first].Stamina.Stamina, 0.05f);
        Assert.Equal(states[first].Stamina.Stamina, states[Vault + 49].Stamina.Stamina);
    }

    [Theory]
    [InlineData(10, false)]
    [InlineData(400, true)]
    public void A_sprint_drains_on_into_a_vault_onto_something_and_starts_anew_only_after_it(float depth, bool drainsOn)
    {
        const uint Vault = Start + 12;
        CollisionWorld wall = ScriptedClient.World((new Vector3D(0, 0, -10), new Vector3(4000, 4000, 10)), (new Vector3D(90 + depth, 0, 57.5), new Vector3(depth, 500, 57.5f)));
        Vector3D before = new(-100, 0, 0);
        Dictionary<uint, CharacterState> states = Run(Character(StaminaProfile.Default, world: wall, position: before), Vault + 60,
            frame => new ScriptedFrame(before, Ahead, Buttons: MovementButtons.Sprint, Claims: frame == Vault ? 1UL << VaultParameters.RequestBit : 0));

        CharacterState[] vault = [.. states.Values.Where(state => state.Vault is not null)];
        Assert.Equal(drainsOn, vault[0].Stamina.Drain is not null);
        Assert.Contains(vault, state => state.Stamina.Drain is null);
        Assert.DoesNotContain(vault, state => state.Stamina.Drain is { Ticks: 0 });
        Assert.Contains(Range(states, vault[^1].Frame + 1, Vault + 59), state => state.Stamina.Drain is { Ticks: 0 });
    }

    [Fact]
    public void A_jump_costs_five_as_it_takes_off_and_the_air_neither_drains_nor_recharges()
    {
        const uint Press = Start + 18;
        Dictionary<uint, CharacterState> states = Run(Character(StaminaProfile.Default, 50), Press + 15,
            frame => new ScriptedFrame(default, Ahead, Buttons: MovementButtons.Sprint | (frame >= Press ? MovementButtons.Jump : MovementButtons.None)));

        uint air = states.Values.First(state => state.Body!.Value.Airborne).Frame;
        Assert.Equal(Press + (uint)AirMovementParameters.JumpDelayTicks, air);
        Assert.Equal(5f, states[air - 2].Stamina.Stamina - states[air - 1].Stamina.Stamina, Precision);
        // Until then the press costs nothing but the sprint's drain.
        Assert.InRange(states[Press - 1].Stamina.Stamina - states[air - 2].Stamina.Stamina, 0, 1.2f + Precision);
        Assert.All(Range(states, air, Press + 14), state =>
        {
            Assert.Null(state.Stamina.Drain);
            Assert.Equal((states[air - 1].Stamina.Stamina, 0f), (state.Stamina.Stamina, state.Stamina.RechargeRate));
        });
    }

    [Fact]
    public void A_jump_off_an_edge_during_its_press_costs_once()
    {
        CollisionWorld ledge = ScriptedClient.World((new Vector3D(-4000 + 170, 0, -10), new Vector3(4000, 4000, 10)));
        uint edge = RunAhead(uint.MaxValue).Values.First(state => state.Body!.Value.Airborne).Frame;
        uint press = edge - 2;
        Dictionary<uint, CharacterState> states = RunAhead(press);

        Assert.Equal(edge, states.Values.First(state => state.Body!.Value.Jumping).Frame);
        Assert.Equal((100f, 95f, 95f), (states[edge - 1].Stamina.Stamina, states[edge].Stamina.Stamina, states[edge + 5].Stamina.Stamina));
        return;

        Dictionary<uint, CharacterState> RunAhead(uint jump) => Run(Character(s_noRecharge, world: ledge), Start + 60,
            frame => new ScriptedFrame(default, Ahead, Buttons: frame >= jump ? MovementButtons.Jump : MovementButtons.None));
    }

    [Fact]
    public void A_slide_costs_five_and_recharges_only_once_its_block_ends()
    {
        const uint Slide = Start + 40;
        Dictionary<uint, CharacterState> states = Run(Character(StaminaProfile.Default, 50), Slide + 24,
            frame => new ScriptedFrame(default, Ahead, Buttons: MovementButtons.Sprint | (frame >= Slide ? MovementButtons.Crouch : MovementButtons.None)));

        CharacterState first = states[Slide];
        Assert.Equal((0, Slide), (first.Slide!.Value.Ticks, first.Slide!.Value.StartFrame));
        Assert.InRange(states[Slide - 1].Stamina.Stamina - first.Stamina.Stamina, 5 - Precision, 5 + 1.2f + Precision);
        ulong block = TestGameData.Tags.AttributeStaminaBlockRechargePendulumMove.Mask;
        uint free = states.Values.First(state => state is { Frame: > Slide + 1, Slide: not null } && (state.GraphFlags(TestGameData.Data) & block) == 0).Frame;
        Assert.All(Range(states, Slide + 1, free - 1), state => Assert.True(state.Stamina.Stamina <= states[state.Frame - 1].Stamina.Stamina));
        Assert.Equal(4f, states[free].Stamina.RechargeRate);
        Assert.True(states[free + 7].Stamina.Stamina > states[free].Stamina.Stamina);
    }

    [Fact]
    public void Sprinting_up_a_ladder_drains_holding_still_on_it_recharges_and_an_exhausted_character_only_climbs()
    {
        int ladder = Enumerable.Range(0, TestGameData.Dam.Ladders.Length).MaxBy(index => LadderLine.From(TestGameData.Dam.Ladders[index]).Height);
        Vector3D foot = LadderLine.From(TestGameData.Dam.Ladders[ladder]).Origin;
        CollisionWorld world = ScriptedClient.World((foot with { Z = foot.Z - 10 }, new Vector3(600, 600, 10)));
        const uint Climb = Start + 3;

        Dictionary<uint, CharacterState> rested = OnLadder(50, exhausted: false);
        Assert.Equal((5.5f, null), (rested[Climb + 35].Stamina.RechargeRate, rested[Climb + 35].Stamina.Drain));
        Assert.True(rested[Climb + 39].Stamina.Stamina > rested[Climb + 25].Stamina.Stamina);
        Assert.Equal(StaminaDrainSource.LadderSprint, rested[Climb + 50].Stamina.Drain!.Value.Source);
        // One drain at once, then after 7, 13 and 19 ticks.
        Assert.Equal(4 * 1.2f, rested[Climb + 39].Stamina.Stamina - rested[Climb + 59].Stamina.Stamina, Precision);
        // Climbing without sprinting neither drains nor recharges.
        Assert.Equal(rested[Climb + 60].Stamina.Stamina, rested[Climb + 69].Stamina.Stamina);
        Assert.Null(rested[Climb + 65].Stamina.Drain);

        Dictionary<uint, CharacterState> tired = OnLadder(0, exhausted: true);
        Assert.Null(tired[Climb + 50].Stamina.Drain);
        Assert.Equal(LadderParameters.ClimbUpSpeed, tired[Climb + 50].Velocity.Z, 0);
        Assert.Equal(LadderParameters.SprintUpSpeed, rested[Climb + 50].Velocity.Z, 0);
        return;

        Dictionary<uint, CharacterState> OnLadder(float stamina, bool exhausted)
        {
            PlayerMovement movement = Character(StaminaProfile.Default, stamina, exhausted, world, foot);
            movement.Climb(Climb, ladder, topEntry: false);
            return Run(movement, Climb + 71, frame => (int)(frame - Climb) switch
            {
                < 40 => new ScriptedFrame(foot),
                < 60 => new ScriptedFrame(foot, Ahead, Buttons: MovementButtons.Sprint),
                _ => new ScriptedFrame(foot, Ahead),
            });
        }
    }

    [Fact]
    public void Riding_a_zipline_neither_drains_nor_recharges()
    {
        Dictionary<uint, CharacterState> states = OnZipline(null);
        Assert.All(states.Values, state =>
        {
            Assert.NotNull(state.Zipline);
            Assert.Equal((50f, 0f, null), (state.Stamina.Stamina, state.Stamina.RechargeRate, state.Stamina.Drain));
        });
    }

    [Theory]
    [InlineData(VitalStatus.Downed)]
    [InlineData(VitalStatus.Dead)]
    public void Going_down_on_a_zipline_ends_the_ride(VitalStatus status)
    {
        const uint Down = Start + 10;
        Dictionary<uint, CharacterState> states = OnZipline((Down, status));
        Assert.All(states, entry => Assert.Equal(entry.Key < Down, entry.Value.Zipline is not null));
        ObservedNodes.AllHaveValues([.. states.Values]);
    }

    // A character that hangs on the middle of the Dam's longest line, and maybe goes down there.
    private static Dictionary<uint, CharacterState> OnZipline((uint Frame, VitalStatus Status)? down)
    {
        (ZiplineLine line, int index) = TestGameData.Dam.ZiplineLines.Select((placement, at) => (Line: ZiplineLine.From(TestGameData.Data, placement), Index: at))
            .MaxBy(entry => entry.Line.Length);
        Vector3D hang = ZiplineMovement.HangOffset(TestGameData.Data);
        Vector3D hands = line.World(new Vector3D(line.Length / 2, 0, 0));
        Vector3D feet = new(hands.X + hang.X, hands.Y + hang.Y, hands.Z + hang.Z - PlayerStartCapsule.Group.HalfHeight);
        // Ground right under the feet, as at a line's end, is not walked on.
        CollisionWorld ground = ScriptedClient.World((feet with { Z = feet.Z - 11 }, new Vector3(4000, 4000, 10)));
        PlayerMovement movement = Character(StaminaProfile.Default, 50, world: ground, position: feet, tolerance: PlayerMovement.PositionTolerance);
        movement.Ride(Start + 1, index);
        if (down is { } hit)
        {
            movement.SetVitals(hit.Frame, new VitalInput(hit.Status));
        }

        return Run(movement, Start + 30, _ => new ScriptedFrame(feet, Ahead, Buttons: MovementButtons.Sprint));
    }

    [Fact]
    public void Walking_for_an_item_in_use_recharges_slower_than_running()
    {
        HeldItemInput healing = new(HeldItemMovementParameters.Default with { WalkOnPrimaryUse = true }) { UseDecidesWalk = true, BeingUsed = true };
        Dictionary<uint, CharacterState> walking = Run(Character(StaminaProfile.Default, 50), Start + 30, _ => new ScriptedFrame(default, Ahead), healing);
        Dictionary<uint, CharacterState> running = Run(Character(StaminaProfile.Default, 50), Start + 30, _ => new ScriptedFrame(default, Ahead));
        Assert.Equal((LocoMode.Walking, 4f), (walking[Start + 29].Locomotion, walking[Start + 29].Stamina.RechargeRate));
        Assert.Equal((LocoMode.Running, 5.5f), (running[Start + 29].Locomotion, running[Start + 29].Stamina.RechargeRate));
    }

    [Fact]
    public void A_character_that_goes_down_sprinting_stops_draining_and_recharges_lying()
    {
        const uint Down = Start + 30;
        PlayerMovement movement = Character(StaminaProfile.Default, 50);
        movement.SetVitals(Down, new VitalInput(VitalStatus.Downed));
        Dictionary<uint, CharacterState> states = Run(movement, Down + 90, _ => new ScriptedFrame(default, Ahead, Buttons: MovementButtons.Sprint));
        Assert.NotNull(states[Down - 1].Stamina.Drain);
        Assert.Null(states[Down + 1].Stamina.Drain);
        Assert.Equal((CharacterStance.Dbno, 9f), (states[Down + 80].Stance, states[Down + 80].Stamina.RechargeRate));
        Assert.True(states[Down + 80].Stamina.Stamina > states[Down + 1].Stamina.Stamina);
    }

    [Fact]
    public void A_shocked_character_that_cannot_roll_pays_nothing_for_trying()
    {
        const uint Roll = Start + 10;
        Dictionary<uint, CharacterState> states = Run(Character(s_noRecharge), Roll + 5, frame => new ScriptedFrame(default, Ahead,
            Buttons: frame == Roll ? MovementButtons.DodgeRoll : MovementButtons.None, Claims: 1UL << ZiplineParameters.ElectrifiedBit));
        Assert.All(states.Values, state => Assert.Equal((null, 100f), (state.Roll, state.Stamina.Stamina)));
    }

    [Fact]
    public void Leaving_a_ladder_the_character_sprinted_to_costs_nothing()
    {
        int ladder = Enumerable.Range(0, TestGameData.Dam.Ladders.Length).MaxBy(index => LadderLine.From(TestGameData.Dam.Ladders[index]).Height);
        Vector3D foot = LadderLine.From(TestGameData.Dam.Ladders[ladder]).Origin;
        const uint Climb = Start + 25;
        PlayerMovement movement = Character(s_noRecharge, world: ScriptedClient.World((foot with { Z = foot.Z - 10 }, new Vector3(4000, 4000, 10))), position: foot);
        movement.Climb(Climb, ladder, topEntry: false);
        Dictionary<uint, CharacterState> states = Run(movement, Climb + 90, frame => (int)(frame - Climb) switch
        {
            < 0 => new ScriptedFrame(foot, Ahead, Buttons: MovementButtons.Sprint),
            < 60 => new ScriptedFrame(foot, Ahead),
            _ => new ScriptedFrame(foot, Claims: 1UL << LadderParameters.CrouchButtonDownBit),
        });

        Assert.NotNull(states[Climb - 1].Stamina.Drain);
        Assert.Contains(Range(states, Climb + 60, Climb + 89), state => !state.OnLadder);
        Assert.All(Range(states, Climb, Climb + 89), state => Assert.Equal(states[Climb - 1].Stamina.Stamina, state.Stamina.Stamina));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(6)]
    public void A_vault_the_client_takes_a_little_off_its_simulated_path_costs_the_same(float off)
    {
        const uint Vault = Start + 12;
        CollisionWorld wall = ScriptedClient.World((new Vector3D(0, 0, -10), new Vector3(4000, 4000, 10)), (new Vector3D(100, 0, 57.5), new Vector3(10, 500, 57.5f)));
        Vector3D before = new(-100, 0, 0);
        Dictionary<uint, CharacterState> alone = Run(Character(s_noRecharge, world: wall, position: before), Vault + 30, Script);
        // The client reports where the character is alone, but beside it from the vault's first tick on.
        Dictionary<uint, CharacterState> followed = Run(Character(s_noRecharge, world: wall, position: before, tolerance: PlayerMovement.PositionTolerance), Vault + 4, frame =>
        {
            Vector3D at = alone.TryGetValue(frame - 1, out CharacterState state) ? state.Position : before;
            return Script(frame) with { Position = state.Vault is null ? at : at with { Y = at.Y + off } };
        });

        Assert.Equal(off > 0, followed.Values.Any(state => state.VaultFollowedTicks > 0));
        Assert.Equal(alone[Vault + 3].Stamina.Stamina, followed[Vault + 3].Stamina.Stamina, 0.05f);
        Assert.True(followed[Vault + 3].Stamina.Stamina < 96);
        return;

        ScriptedFrame Script(uint frame) =>
            new(before, frame <= Vault ? Ahead : (sbyte)0, Claims: frame == Vault ? 1UL << VaultParameters.RequestBit : 0);
    }

    [Fact]
    public void Ticks_a_teleport_runs_again_cost_once()
    {
        const uint Roll = Start + 4;
        PlayerMovement movement = Character(s_noRecharge);
        Run(movement, Roll + 2, frame => new ScriptedFrame(default, Ahead, Buttons: frame == Roll ? MovementButtons.DodgeRoll : MovementButtons.None));
        Assert.Equal(80f, movement.Latest.Stamina.Stamina);
        movement.Restart(Roll - 1, default, 0);
        Assert.Equal(100f, movement.Latest.Stamina.Stamina);
    }

    [Fact]
    public void A_dead_character_neither_recovers_nor_recharges()
    {
        PlayerMovement movement = Character(StaminaProfile.Default, 19.5f, exhausted: true);
        movement.SetVitals(Start + 3, new VitalInput(VitalStatus.Dead));
        Dictionary<uint, CharacterState> states = Run(movement, Start + 40, _ => new ScriptedFrame(default));
        Assert.Equal((states[Start + 2].Stamina.Stamina, true), (states[Start + 39].Stamina.Stamina, states[Start + 39].Exhausted));
    }

    [Fact]
    public void A_teleport_keeps_the_stamina_and_a_new_character_starts_full()
    {
        PlayerMovement movement = Character(StaminaProfile.Default, 3, exhausted: true);
        Run(movement, Start + 5, _ => new ScriptedFrame(default));
        StaminaState before = movement.Latest.Stamina;
        Assert.True(before.Exhausted);
        movement.Restart(movement.Frame + 10, new Vector3D(500, 0, 0), 0);
        Assert.Equal(before, movement.Latest.Stamina);

        PlayerMovement fresh = new(TestGameData.Data, TestGameData.Dam, Start, default, 0, stamina: StaminaProfile.Default with { Maximum = 125 });
        Assert.Equal((125f, false), (fresh.Latest.Stamina.Stamina, fresh.Latest.Exhausted));
        Assert.Equal(125f, fresh.StaminaAt(Start).Maximum);
    }

    [Fact]
    public void A_profile_given_for_a_past_frame_runs_its_ticks_again_and_a_copy_keeps_its_own()
    {
        PlayerMovement movement = Character(StaminaProfile.Default, 50);
        InputHistory history = new();
        PlayerMovementTests.Send(history, 0, Start + 3, _ => (Ahead, MovementButtons.None, 0));
        movement.Advance(history, armed: false);
        movement.Advance(history, armed: false);
        PlayerMovement copy = movement.Copy();
        StaminaProfile slower = StaminaProfile.Default with { RechargeMultiplier = 0.5 };
        movement.SetStamina(Start + 2, slower);

        Assert.Equal(Start + 2, movement.Revise(history));
        Assert.Equal((5.5f, 2.75f), (movement.State(Start + 1)!.Value.Stamina.RechargeRate, movement.Latest.Stamina.RechargeRate));
        Assert.Null(copy.Revise(history));
        Assert.Equal(5.5f, copy.Latest.Stamina.RechargeRate);
        Assert.Equal((StaminaProfile.Default, slower, StaminaProfile.Default), (movement.StaminaAt(Start + 1), movement.StaminaAt(Start + 9), copy.StaminaAt(Start + 9)));
    }

    [Fact]
    public void Given_stamina_counts_once_when_its_tick_runs_again_and_a_copy_keeps_its_own()
    {
        PlayerMovement movement = Character(s_noRecharge, 50);
        InputHistory history = new();
        PlayerMovementTests.Send(history, 0, Start + 3, _ => (Ahead, MovementButtons.None, 0));
        movement.Advance(history, armed: false);
        PlayerMovement untouched = movement.Copy();
        movement.GiveStamina(Start + 2, 20);
        PlayerMovement copy = movement.Copy();
        movement.Advance(history, armed: false);
        Assert.Equal(70f, movement.Latest.Stamina.Stamina);
        untouched.Advance(history, armed: false);
        Assert.Equal(50f, untouched.Latest.Stamina.Stamina);
        copy.Advance(history, armed: false);
        Assert.Equal(70f, copy.Latest.Stamina.Stamina);

        // The tick runs again, for a change it did not know of and after a teleport back.
        movement.SetStamina(Start + 1, StaminaProfile.Default with { RechargeMultiplier = 0, Maximum = 90 });
        Assert.NotNull(movement.Revise(history));
        Assert.Equal(70f, movement.Latest.Stamina.Stamina);
        movement.Restart(Start + 1, default, 0);
        Assert.Equal(50f, movement.Latest.Stamina.Stamina);
        movement.Advance(history, armed: false);
        Assert.Equal(70f, movement.Latest.Stamina.Stamina);
    }

    [Fact]
    public void Taken_stamina_leaves_no_less_than_none_and_adds_up_with_what_is_given()
    {
        PlayerMovement movement = Character(s_noRecharge, 50);
        InputHistory history = new();
        PlayerMovementTests.Send(history, 0, Start + 4, _ => (Ahead, MovementButtons.None, 0));
        movement.TakeStamina(Start + 1, 12);
        movement.GiveStamina(Start + 1, 2);
        movement.TakeStamina(Start + 2, 60);
        movement.Advance(history, armed: false);
        Assert.Equal(40f, movement.Latest.Stamina.Stamina);
        movement.Advance(history, armed: false);
        Assert.Equal(0f, movement.Latest.Stamina.Stamina);
        movement.Advance(history, armed: false);
        Assert.True(movement.Latest.Exhausted);
    }

    [Fact]
    public void Late_input_that_ends_a_sprint_takes_back_the_exhaustion_guessed_without_it()
    {
        uint ranOut = Run(Tired(), Start + 60, _ => new ScriptedFrame(default, Ahead, Buttons: MovementButtons.Sprint)).Values.First(state => state.Exhausted).Frame;
        uint release = ranOut - 5;
        Dictionary<uint, CharacterState> inOrder = Run(Tired(), ranOut + 30, Script);
        Assert.DoesNotContain(inOrder.Values, state => state.Exhausted);

        // The packets that show the release come after later ones, so the sprint is guessed to go on meanwhile.
        PlayerMovement movement = Tired();
        uint[] late = [.. ScriptedClient.InOrder(release, ranOut + 3)];
        IEnumerable<uint> packets = [.. ScriptedClient.InOrder(Start + 3, release - 1), ranOut + 6, .. late, .. ScriptedClient.InOrder(ranOut + 7, ranOut + 30)];
        bool guessed = false;
        List<CharacterState> settled = ScriptedClient.Deliver(movement, Script, packets, packet => guessed |= packet == release && movement.State(ranOut) is { Exhausted: true });

        Assert.True(guessed);
        Assert.Equal(inOrder.Values.Select(state => (state.Frame, state.Stamina)), settled.Select(state => (state.Frame, state.Stamina)));
        return;

        static PlayerMovement Tired() => Character(s_noRecharge, 5);

        ScriptedFrame Script(uint frame) => new(default, Ahead, Buttons: frame < release ? MovementButtons.Sprint : MovementButtons.None);
    }

    // A character at rest that nothing but its own input moves, with this stamina.
    private static PlayerMovement Character(StaminaProfile profile, float stamina = 100, bool exhausted = false, CollisionWorld? world = null, Vector3D position = default,
        double tolerance = double.PositiveInfinity)
    {
        CharacterState state = new(0, position, false) { Stamina = StaminaState.Full(profile) with { Stamina = Math.Min(stamina, profile.Maximum), Exhausted = exhausted } };
        PlayerMovement movement = PlayerMovement.From(TestGameData.Data, TestGameData.Dam, Start, state, 0, world ?? s_floor, tolerance);
        movement.SetStamina(Start + 1, profile);
        return movement;
    }

    private static Dictionary<uint, CharacterState> Run(PlayerMovement movement, uint last, Func<uint, ScriptedFrame> script, HeldItemInput? heldItem = null) =>
        ScriptedClient.Deliver(movement, script, ScriptedClient.InOrder(movement.Frame + 3, last), heldItem: heldItem).ToDictionary(state => state.Frame);

    private static IEnumerable<CharacterState> Range(Dictionary<uint, CharacterState> states, uint from, uint to) =>
        states.Values.Where(state => state.Frame >= from && state.Frame <= to);

    private static double Speed(CharacterState state) => Math.Sqrt((state.Velocity.X * state.Velocity.X) + (state.Velocity.Y * state.Velocity.Y));
}
