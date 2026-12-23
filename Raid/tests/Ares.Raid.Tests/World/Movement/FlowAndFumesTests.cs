using System.Numerics;
using Ares.Common.Game.Players;
using Ares.Common.Game.Skills;
using Ares.Raid.World.Collision;
using Ares.Raid.World.Movement;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game;
using Ares.Structs.Game.Enemies;
using Ares.Structs.Game.Inventory;
using Ares.Structs.Game.Movement;
using Ares.Structs.Game.Pendulum;

namespace Ares.Raid.Tests.World.Movement;

/// <summary>The two skills that keep a state of their own while the character moves: Sprinting On Fumes and In The Flow.</summary>
public sealed class FlowAndFumesTests
{
    private const uint Start = 30;
    private const sbyte Ahead = 126;
    private const int DrainPeriod = 6;
    private const double TickDrain = 1 / 30.0 / FlowStateParameters.FullDrainSeconds;

    private static readonly CollisionWorld s_floor = ScriptedClient.World((new Vector3D(0, 0, -10), new Vector3(40000, 40000, 10)));
    private static readonly StaminaProfile s_fumes = StaminaProfile.Default with { RunsOnFumes = true };
    private static readonly MovementSkills s_flowing = MovementSkills.None with { KeepsFlow = true };

    [Fact]
    public void A_sprint_goes_on_with_next_to_no_stamina_left_and_leaves_none_after_it()
    {
        const uint Release = Start + 230;
        Dictionary<uint, CharacterState> states = Run(Character(s_fumes, 8), Release + 200, Sprint);

        CharacterState first = states.Values.First(state => state.Stamina.Fumes is not null);
        Assert.InRange(first.Stamina.Stamina, 1, StaminaParameters.FumesStamina);
        CharacterState[] free = [.. Range(states, first.Frame, Release - 1)];
        Assert.All(free, state => Assert.Equal((LocoMode.Sprinting, first.Stamina.Stamina, false), (state.Locomotion, state.Stamina.Stamina, state.Exhausted)));
        Assert.All(free, state => Assert.Equal((int)(state.Frame - first.Frame), state.Stamina.Fumes));

        // The sprint ends: no stamina is left, and none comes back for two seconds and a quarter of the time it lasted.
        Assert.Equal((0f, null), (states[Release].Stamina.Stamina, states[Release].Stamina.Fumes));
        Assert.True(states[Release + 1].Exhausted);
        double blocked = 2 + (states[Release - 1].Stamina.Fumes!.Value / 30.0 / 4);
        CharacterState recharged = Range(states, Release, Release + 199).First(state => state.Stamina.Stamina > 0);
        Assert.InRange((recharged.Frame - Release) / 30.0, blocked, blocked + (DrainPeriod + 1.5) / 30);
        return;

        static ScriptedFrame Sprint(uint frame) => new(default, Ahead, Buttons: frame < Release ? MovementButtons.Sprint : MovementButtons.None);
    }

    [Fact]
    public void Without_the_skill_the_same_sprint_ends_exhausted()
    {
        Dictionary<uint, CharacterState> states = Run(Character(StaminaProfile.Default, 8), Start + 100, _ => new ScriptedFrame(default, Ahead, Buttons: MovementButtons.Sprint));
        Assert.Contains(states.Values, state => state.Exhausted);
        Assert.All(states.Values, state => Assert.False(state.Stamina.RechargeBlockedByFumes));
    }

    [Theory]
    [InlineData(MovementButtons.Jump)]
    [InlineData(MovementButtons.DodgeRoll)]
    public void Another_action_ends_the_run_on_fumes(MovementButtons action)
    {
        const uint Act = Start + 100;
        Dictionary<uint, CharacterState> states = Run(Character(s_fumes, 8), Act + 12,
            frame => new ScriptedFrame(default, Ahead, Buttons: MovementButtons.Sprint | (frame == Act ? action : MovementButtons.None)));
        Assert.NotNull(states[Act - 1].Stamina.Fumes);
        Assert.Equal((0f, null, true), (states[Act + 11].Stamina.Stamina, states[Act + 11].Stamina.Fumes, states[Act + 11].Stamina.FumesRechargeBlock > 0));
    }

    [Fact]
    public void A_long_run_on_fumes_blocks_the_recharge_for_half_a_minute_at_most()
    {
        StaminaState running = StaminaState.Full(s_fumes) with { Stamina = 1.5f };
        Assert.Equal(running, running.EndRunOnFumes());
        Assert.Equal(2 * PawnBlackboard.TimePerSecond, (running with { Fumes = 0 }).EndRunOnFumes().FumesRechargeBlock);
        Assert.Equal(12 * PawnBlackboard.TimePerSecond, (running with { Fumes = 40 * 30 }).EndRunOnFumes().FumesRechargeBlock);
        Assert.Equal(30 * PawnBlackboard.TimePerSecond, (running with { Fumes = 600 * 30 }).EndRunOnFumes().FumesRechargeBlock);
    }

    [Fact]
    public void Damage_ends_the_run_on_fumes_and_the_flow_also_on_a_tick_that_runs_again()
    {
        const uint Hit = Start + 100;
        PlayerMovement movement = Character(s_fumes, 4, s_flowing, state => state with { FlowMeter = 1 });
        InputHistory history = new();
        while (movement.Frame < Hit)
        {
            PlayerMovementTests.Send(history, 0, movement.Frame + 2, _ => (Ahead, MovementButtons.Sprint, 0));
            movement.Advance(history, armed: false);
        }

        Assert.NotNull(movement.Latest.Stamina.Fumes);
        PlayerMovement unhurt = movement.Copy();
        movement.TakeHit(Hit);
        PlayerMovement copy = movement.Copy();

        Assert.Equal(Hit, movement.Revise(history));
        Assert.Equal((0f, null, 0.0), (movement.Latest.Stamina.Stamina, movement.Latest.Stamina.Fumes, movement.Latest.FlowMeter));
        Assert.True(movement.State(Hit - 1)!.Value.FlowMeter > 0.5);
        Assert.Equal(Hit, copy.Revise(history));
        Assert.Null(unhurt.Revise(history));
        Assert.True(unhurt.Latest.FlowMeter > 0.5);
    }

    [Fact]
    public void Vaults_fill_the_flow_which_empties_faster_while_not_sprinting()
    {
        const uint Vault = Start + 12;
        Dictionary<uint, CharacterState> states = Run(Vaulting(s_flowing), Vault + 90, frame => VaultScript(frame, Vault));
        CharacterState[] vault = [.. states.Values.Where(state => state.Vault is not null)];
        Assert.Equal(0, states[vault[0].Frame - 1].FlowMeter);
        Assert.Equal(FlowStateParameters.ChainGain, vault[0].FlowMeter);
        Assert.Equal(FlowStateParameters.ChainGain - TickDrain, vault[1].FlowMeter, 1e-9);

        // Standing still after it, the meter empties six times as fast.
        CharacterState last = states.Values.Last(state => state.FlowMeter > 0);
        Assert.InRange(last.Frame, vault[^1].Frame + 2, Vault + 88);
        Assert.Equal(6 * TickDrain, states[last.Frame - 1].FlowMeter - last.FlowMeter, 1e-9);
        Assert.All(Run(Vaulting(MovementSkills.None), Vault + 90, frame => VaultScript(frame, Vault)).Values, state => Assert.Equal(0, state.FlowMeter));
    }

    [Fact]
    public void A_full_flow_makes_vaults_faster_and_moves_cheaper()
    {
        const uint Move = Start + 12;
        Dictionary<uint, CharacterState> plain = Run(Vaulting(s_flowing), Move + 60, frame => VaultScript(frame, Move));
        Dictionary<uint, CharacterState> flowing = Run(Vaulting(s_flowing, 1), Move + 60, frame => VaultScript(frame, Move));
        int ordinary = plain.Values.Count(state => state.Vault is not null);
        Assert.InRange(flowing.Values.Count(state => state.Vault is not null), 1, ordinary - 1);
        // The meter drained a little on the way to the wall.
        double share = FlowState.CostMultiplier(FlowState.Drained(flowing[First(flowing) - 1]));
        Assert.InRange(share, 0.35, 0.45);
        Assert.Equal(Cost(plain) * share, Cost(flowing), 0.05);

        // A roll costs 20, a slide's five stay five.
        Dictionary<uint, CharacterState> rolling = Run(Character(s_noRecharge, 100, s_flowing, state => state with { FlowMeter = 1 }), Move + 3,
            frame => new ScriptedFrame(default, Ahead, Buttons: frame == Move ? MovementButtons.DodgeRoll : MovementButtons.None));
        Assert.Equal(20 * FlowState.CostMultiplier(rolling[Move].FlowMeter), 100 - rolling[Move].Stamina.Stamina, 0.05);
        Assert.Equal(7 + 5, new StaminaCosts(Traversal: 20, Slide: 5).For(StaminaProfile.Default, 0.35), 1e-9);
        // An attack with a melee item costs less with the skill for it, and less again in the flow.
        StaminaProfile effortless = StaminaProfile.Default with { MeleeCostMultiplier = 0.75 };
        Assert.Equal((20, 15, 7.5), (new StaminaCosts(Melee: 20).For(StaminaProfile.Default), new StaminaCosts(Melee: 20).For(effortless),
            new StaminaCosts(Melee: 20).For(effortless, 0.5)));
        // Only the flow makes a bash with a gun cheaper.
        Assert.Equal((20, 10), (new StaminaCosts(Bash: 20).For(effortless), new StaminaCosts(Bash: 20).For(effortless, 0.5)));
        return;

        static uint First(Dictionary<uint, CharacterState> states) => states.Values.First(state => state.Vault is not null).Frame;

        static double Cost(Dictionary<uint, CharacterState> states) => states[First(states) - 1].Stamina.Stamina - states[First(states)].Stamina.Stamina;
    }

    [Fact]
    public void A_sprint_keeps_the_price_it_started_with()
    {
        Dictionary<uint, CharacterState> states = Run(Character(s_noRecharge, 100, s_flowing, state => state with { FlowMeter = 0.5 }), Start + 60,
            _ => new ScriptedFrame(default, Ahead, Buttons: MovementButtons.Sprint));
        CharacterState first = states.Values.First(state => state.Stamina.Drain is not null);
        double price = first.Stamina.Drain!.Value.CostMultiplier;
        Assert.InRange(price, 0.67, 0.7);
        Assert.Equal(price, states[Start + 59].Stamina.Drain!.Value.CostMultiplier);
        Assert.True(states[Start + 59].FlowMeter < first.FlowMeter);
    }

    [Fact]
    public void An_exhausted_character_loses_its_flow()
    {
        CharacterState flowing = new(Start, default, false) { FlowMeter = 0.8 };
        Assert.InRange(FlowState.Drained(flowing), 0.7, 0.8);
        Assert.Equal(0, FlowState.Drained(flowing with { Stamina = flowing.Stamina with { Exhausted = true } }));
        Assert.Equal(1, FlowState.Chained(0.9));
    }

    [Fact]
    public void Frames_show_the_flow_and_the_run_on_fumes()
    {
        CharacterState state = new(Start, default, false) { FlowMeter = 0.6 };
        Assert.Equal((0UL, 0UL, 153UL, 0UL), Shown(state));
        ulong recharge = TestGameData.Tags.AttributeStaminaBlockRechargeForrestRun.Mask;
        Assert.Equal((PawnBlackboard.FumesActionFlag, 0UL, 153UL, recharge | TestGameData.Tags.AttributeStaminaBlockDrainForrestRun.Mask),
            Shown(state with { Stamina = state.Stamina with { Fumes = 3 } }));
        Assert.Equal((0UL, 1200UL, 0UL, recharge), Shown(state with { FlowMeter = 0, Stamina = state.Stamina with { FumesRechargeBlock = 1200 } }));
        return;

        static (ulong Flag, ulong Block, ulong Flow, ulong Tags) Shown(CharacterState state)
        {
            IReadOnlyDictionary<int, PendulumSlot> frame = PawnBlackboardFrames.State(TestGameData.Data, Start, new PawnMotion(state.Position, state.Velocity, 0, state), 0);
            ulong tags = TestGameData.Tags.AttributeStaminaBlockRechargeForrestRun.Mask | TestGameData.Tags.AttributeStaminaBlockDrainForrestRun.Mask;
            return (Value(PawnBlackboard.ActionStateSlot, PawnBlackboard.ActionFlagsField) & PawnBlackboard.FumesActionFlag,
                Value(PawnBlackboard.ActionStateSlot, PawnBlackboard.FumesRechargeBlockField), Value(PawnBlackboard.ActionStateSlot, PawnBlackboard.FlowMeterField),
                Value(PawnBlackboard.GraphStateSlot, PawnBlackboard.GraphTagsField) & tags);

            ulong Value(int slot, int field) => PendulumCodec.Integer(PendulumRegistry.Descriptors[frame[slot].DescriptorId!.Value].Fields[field], frame[slot].Value);
        }
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void In_a_raid_a_hit_ends_the_run_on_fumes_and_gives_no_stamina(bool skilled)
    {
        SkillRank boost = PlayerSkillTests.Highest(PlayerSkillTests.Skill(GameNames.SkillTags.DamageStaminaBoost));
        SkillRank[] skills = skilled ? [boost, PlayerSkillTests.Highest(PlayerSkillTests.Skill(GameNames.SkillTags.RunOnFumes))] : [boost];
        ScriptedPlayer session = new(loadout: InventoryTests.StandardLoadout() with { Skills = skills });
        session.Possess();
        (uint frame, double at) = session.Settle(30, 100);
        for (int step = 0; step < 700 && session.Channels.SimulatedCharacter!.Value is { Exhausted: false, Stamina.Fumes: not > 20 }; step++)
        {
            Move();
        }

        Assert.Equal(!skilled, session.Channels.SimulatedCharacter!.Value.Exhausted);
        session.Member.Vitals.ApplyDamage(new PlayerHit(ArcDamageType.ArmorBypass, 5, ArmorZone.Body));
        Move();
        Move();
        StaminaState after = session.Channels.SimulatedCharacter!.Value.Stamina;
        Assert.Equal((skilled, skilled), (after.Stamina < 1, after.FumesRechargeBlock > 0));
        return;

        void Move()
        {
            session.Input(frame, frame + 1, position: session.Member.Spawn.Location, forward: Ahead, buttons: MovementButtons.Sprint);
            frame++;
            session.Service(at += PawnBlackboard.TickSeconds);
        }
    }

    // Without a recharge a character's stamina shows its costs alone.
    private static readonly StaminaProfile s_noRecharge = StaminaProfile.Default with { RechargeMultiplier = 0 };

    // A character in front of a low wall.
    private static PlayerMovement Vaulting(MovementSkills skills, double meter = 0) => Character(s_noRecharge, 100, skills,
        state => state with { FlowMeter = meter, Position = new Vector3D(-100, 0, 0) },
        ScriptedClient.World((new Vector3D(0, 0, -10), new Vector3(4000, 4000, 10)), (new Vector3D(100, 0, 57.5), new Vector3(10, 500, 57.5f))));

    private static ScriptedFrame VaultScript(uint frame, uint vault) =>
        new(new Vector3D(-100, 0, 0), frame <= vault ? Ahead : (sbyte)0, Claims: frame == vault ? 1UL << VaultParameters.RequestBit : 0);

    private static PlayerMovement Character(StaminaProfile profile, float stamina, MovementSkills? skills = null, Func<CharacterState, CharacterState>? change = null,
        CollisionWorld? world = null)
    {
        CharacterState state = new(0, default, false) { Stamina = StaminaState.Full(profile) with { Stamina = stamina } };
        PlayerMovement movement = PlayerMovement.From(TestGameData.Data, TestGameData.Dam, Start, change?.Invoke(state) ?? state, 0, world ?? s_floor,
            double.PositiveInfinity, skills ?? MovementSkills.None);
        movement.SetStamina(Start + 1, profile);
        return movement;
    }

    private static Dictionary<uint, CharacterState> Run(PlayerMovement movement, uint last, Func<uint, ScriptedFrame> script) =>
        ScriptedClient.Deliver(movement, script, ScriptedClient.InOrder(movement.Frame + 3, last)).ToDictionary(state => state.Frame);

    private static IEnumerable<CharacterState> Range(Dictionary<uint, CharacterState> states, uint from, uint to) =>
        states.Values.Where(state => state.Frame >= from && state.Frame <= to);
}
