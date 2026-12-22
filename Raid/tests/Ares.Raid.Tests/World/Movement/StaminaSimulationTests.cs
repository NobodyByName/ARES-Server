using Ares.Raid.World.Movement;
using Ares.Structs.Game.Movement;

namespace Ares.Raid.Tests.World.Movement;

public sealed class StaminaSimulationTests
{
    [Fact]
    public void A_maximum_below_the_exit_threshold_still_ends_the_exhausted_state()
    {
        StaminaProfile weak = StaminaProfile.Default with { Maximum = 15 };
        StaminaState tired = StaminaState.Full(weak) with { Exhausted = true };
        Assert.False(StaminaSimulation.IsExhausted(tired, weak));
        Assert.True(StaminaSimulation.IsExhausted(tired with { Stamina = 14 }, weak));
        // A threshold below the one that starts the state does not flip it back at once.
        Assert.True(StaminaSimulation.IsExhausted(tired with { Stamina = 0 }, weak with { ExhaustedExitThreshold = 0 }));
    }

    private const float Precision = 1e-3f;
    private static readonly StaminaProfile s_profile = StaminaProfile.Default;
    private static readonly StaminaState s_full = StaminaState.Full(StaminaProfile.Default);
    private static readonly StaminaInput s_still = new(CharacterStance.Stand, LocoMode.Still);
    private static readonly StaminaInput s_sprinting = new(CharacterStance.Stand, LocoMode.Sprinting, StaminaDrainSource.GroundSprint);

    [Fact]
    public void A_new_character_starts_full_and_both_effects_run_every_six_ticks()
    {
        Assert.Equal(100f, s_full.Stamina);
        Assert.Equal(100f, s_full.Maximum);
        Assert.False(s_full.Exhausted);
        Assert.Equal(125f, StaminaState.Full(s_profile with { Maximum = 125 }).Stamina);
        Assert.Equal(6, StaminaSimulation.DrainPeriodTicks);
        Assert.Equal(6, StaminaSimulation.RechargePeriodTicks);
    }

    [Fact]
    public void A_sprint_drains_when_it_starts_then_seven_ticks_later_and_every_six_after_that()
    {
        StaminaState state = s_full;
        List<int> drained = [];
        for (int tick = 0; tick < 27; tick++)
        {
            StaminaState next = StaminaSimulation.Step(state, s_sprinting, s_profile);
            if (next.Stamina < state.Stamina)
            {
                Assert.Equal(1.2f, state.Stamina - next.Stamina, Precision);
                drained.Add(tick);
            }

            state = next;
        }

        Assert.Equal([0, 7, 13, 19, 25], drained);
        Assert.Equal(0f, state.RechargeRate);
    }

    [Fact]
    public void Every_new_sprint_costs_a_step_at_once()
    {
        StaminaState state = StaminaSimulation.Step(s_full, s_sprinting, s_profile);
        state = StaminaSimulation.Step(state, s_still, s_profile);
        Assert.Null(state.Drain);
        Assert.Equal(97.6f, StaminaSimulation.Step(state, s_sprinting, s_profile).Stamina, Precision);
    }

    [Fact]
    public void Standing_still_recharges_nine_per_second_on_the_recharge_period()
    {
        StaminaState state = Step(s_full with { Stamina = 50 }, s_still, 30);
        Assert.Equal(59f, state.Stamina, Precision);
        Assert.Equal(30, state.RechargeTicks);
    }

    [Theory]
    [InlineData(CharacterStance.Stand, LocoMode.Still, false, 9)]
    [InlineData(CharacterStance.Stand, LocoMode.Walking, false, 7)]
    [InlineData(CharacterStance.Stand, LocoMode.Walking, true, 4)]
    [InlineData(CharacterStance.Stand, LocoMode.Running, false, 5.5)]
    [InlineData(CharacterStance.Stand, LocoMode.Sprinting, false, 0)]
    [InlineData(CharacterStance.Crouch, LocoMode.Still, false, 7)]
    [InlineData(CharacterStance.Crouch, LocoMode.Walking, false, 2)]
    [InlineData(CharacterStance.Dbno, LocoMode.Walking, false, 9)]
    [InlineData(CharacterStance.Slide, LocoMode.Running, false, 4)]
    [InlineData(CharacterStance.InAir, LocoMode.Running, false, 0)]
    [InlineData(CharacterStance.Ladder, LocoMode.Still, false, 0)]
    [InlineData(CharacterStance.Uncontrolled, LocoMode.Still, false, 0)]
    public void The_recharge_rate_follows_the_stance_and_locomotion(CharacterStance stance, LocoMode locomotion, bool aimMoving, double rate) =>
        Assert.Equal(rate, StaminaSimulation.RechargeRate(new StaminaInput(stance, locomotion, AimMoving: aimMoving), s_profile));

    [Fact]
    public void Ladders_and_ropes_recharge_only_while_the_character_hangs_on_them()
    {
        Assert.Equal(5.5, StaminaSimulation.RechargeRate(new StaminaInput(CharacterStance.Ladder, LocoMode.Still, Hanging: true), s_profile));
        Assert.Equal(5.5, StaminaSimulation.RechargeRate(new StaminaInput(CharacterStance.Uncontrolled, LocoMode.Still, Hanging: true), s_profile));
    }

    [Fact]
    public void The_profile_changes_the_recharge_rates()
    {
        StaminaInput walking = new(CharacterStance.Stand, LocoMode.Walking);
        StaminaProfile walker = s_profile with { WalkingRechargesMore = true };
        Assert.Equal(9, StaminaSimulation.RechargeRate(walking, walker));
        Assert.Equal(7, StaminaSimulation.RechargeRate(walking with { AimMoving = true }, walker));

        StaminaProfile trained = s_profile with { RechargeMultiplier = 1.5, CrouchedRechargeMultiplier = 2 };
        Assert.Equal(13.5, StaminaSimulation.RechargeRate(s_still, trained));
        Assert.Equal(21, StaminaSimulation.RechargeRate(new StaminaInput(CharacterStance.Crouch, LocoMode.Still), trained));
    }

    [Theory]
    [InlineData(0, 0)]
    [InlineData(175, 7.5)]
    [InlineData(350, 15)]
    [InlineData(400, 15)]
    public void A_vault_costs_more_the_higher_it_goes(double height, double cost) => Assert.Equal(cost, StaminaSimulation.VaultCost(height));

    [Fact]
    public void The_profile_scales_the_cost_of_moves_and_sprints_but_not_of_slides()
    {
        StaminaProfile trained = s_profile with { TraversalCostMultiplier = 0.5, DodgeRollCostMultiplier = 0.25 };
        StaminaState state = StaminaSimulation.Step(s_full, s_still with { Costs = new StaminaCosts(Traversal: 10, DodgeRoll: 40, Slide: 5) }, trained);
        Assert.Equal(80f, state.Stamina, Precision);
        Assert.Equal(99.4f, StaminaSimulation.Step(s_full, s_sprinting, trained).Stamina, Precision);
    }

    [Fact]
    public void A_cost_never_takes_stamina_below_zero_and_the_recharge_never_above_the_maximum()
    {
        Assert.Equal(0f, StaminaSimulation.Step(s_full with { Stamina = 30 }, s_still with { Costs = new StaminaCosts(DodgeRoll: 40) }, s_profile).Stamina);
        Assert.Equal(100f, StaminaSimulation.Step(s_full with { Stamina = 99.5f, RechargeTicks = 5 }, s_still, s_profile).Stamina);
    }

    [Fact]
    public void A_lower_maximum_cuts_the_stamina_down_to_it()
    {
        StaminaState state = StaminaSimulation.Step(s_full, s_still, s_profile with { Maximum = 60 });
        Assert.Equal((60f, 60f), (state.Stamina, state.Maximum));
        state = StaminaSimulation.Step(state, s_still, s_profile);
        Assert.Equal((60f, 100f), (state.Stamina, state.Maximum));
    }

    [Fact]
    public void Blocking_costs_keeps_the_stamina_but_a_sprint_still_stops_the_recharge()
    {
        StaminaState state = s_full with { Stamina = 50, RechargeTicks = 5 };
        StaminaState next = StaminaSimulation.Step(state, s_sprinting with { Costs = new StaminaCosts(Traversal: 5) }, s_profile with { CostsBlocked = true });
        Assert.Equal(50f, next.Stamina);
        Assert.NotNull(next.Drain);
    }

    [Fact]
    public void The_slides_recharge_block_skips_a_recharge_execution()
    {
        StaminaState state = s_full with { Stamina = 50, RechargeTicks = 5 };
        StaminaInput sliding = new(CharacterStance.Slide, LocoMode.Running, RechargeBlocked: true);
        Assert.Equal(50f, StaminaSimulation.Step(state, sliding, s_profile).Stamina);
        Assert.Equal(50.8f, StaminaSimulation.Step(state, sliding with { RechargeBlocked = false }, s_profile).Stamina, Precision);
    }

    [Theory]
    [InlineData(0, 0, 1)]
    [InlineData(50, 0, 0.5)]
    [InlineData(50, 100, 0.75)]
    [InlineData(150, 0, 0)]
    public void Weight_above_the_limit_slows_the_recharge(float excess, float buffer, float share)
    {
        StaminaProfile loaded = s_profile with { CarryingLimit = 100, ExcessWeight = excess, RechargeWeightBuffer = buffer };
        Assert.Equal(share, loaded.RechargeShare, Precision);
        StaminaState state = StaminaSimulation.Step(s_full with { Stamina = 50, RechargeTicks = 5 }, s_still, loaded);
        Assert.Equal(50 + (1.8f * share), state.Stamina, Precision);
        // The attribute keeps the rate of the stance: the load only slows what an execution adds.
        Assert.Equal(9f, state.RechargeRate);
    }

    [Fact]
    public void A_character_without_a_carrying_limit_recharges_nothing_with_any_load() =>
        Assert.Equal(0f, (s_profile with { CarryingLimit = 0, ExcessWeight = 1 }).RechargeShare);

    [Fact]
    public void Moving_from_a_ground_sprint_to_a_ladder_sprint_applies_a_new_drain()
    {
        StaminaState state = StaminaSimulation.Step(s_full, s_sprinting, s_profile);
        state = StaminaSimulation.Step(state, new StaminaInput(CharacterStance.Ladder, LocoMode.Sprinting, StaminaDrainSource.LadderSprint), s_profile);
        Assert.Equal(new StaminaDrain(StaminaDrainSource.LadderSprint, 0), state.Drain);
        Assert.Equal(97.6f, state.Stamina, Precision);
    }

    [Fact]
    public void A_character_is_exhausted_from_the_tick_after_it_ran_out_until_the_tick_after_it_recovered()
    {
        StaminaState state = StaminaSimulation.Step(s_full with { Stamina = 2 }, s_sprinting, s_profile);
        Assert.Equal((0.8f, false), (MathF.Round(state.Stamina, 3), state.Exhausted));
        state = StaminaSimulation.Step(state, s_still, s_profile);
        Assert.True(state.Exhausted);

        while (state.Stamina < 20)
        {
            Assert.True(state.Exhausted);
            state = StaminaSimulation.Step(state, s_still, s_profile);
        }

        Assert.True(state.Exhausted);
        Assert.False(StaminaSimulation.Step(state, s_still, s_profile).Exhausted);
    }

    [Theory]
    [InlineData(1f, false, false)]
    [InlineData(0.99f, false, true)]
    [InlineData(9.99f, true, true)]
    [InlineData(10f, true, false)]
    public void The_exhausted_state_starts_below_one_and_ends_at_the_profiles_threshold(float stamina, bool before, bool after) =>
        Assert.Equal(after, StaminaSimulation.IsExhausted(s_full with { Stamina = stamina, Exhausted = before }, s_profile with { ExhaustedExitThreshold = 10 }));

    private static StaminaState Step(StaminaState state, StaminaInput input, int ticks)
    {
        for (int tick = 0; tick < ticks; tick++)
        {
            state = StaminaSimulation.Step(state, input, s_profile);
        }

        return state;
    }
}
