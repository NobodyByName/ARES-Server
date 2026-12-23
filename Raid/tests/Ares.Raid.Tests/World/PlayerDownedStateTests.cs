using Ares.Common.Game.Players;
using Ares.Common.Testing;
using Ares.Raid.World.Players;
using Ares.Structs.Game.Characters;
using Ares.Structs.Game.Enemies;

namespace Ares.Raid.Tests.World;

/// <summary>Going down, bleeding out, damage while down, death and revive (<see cref="PlayerDowning"/>, <see cref="PlayerDownedState"/>).</summary>
public sealed class PlayerDownedStateTests
{
    private const double Tolerance = 1e-4;
    private const double DownedAt = 763.918;

    // Crawl windows (movement bleed applied, removed) and bleed blocks (start, seconds) of a downed raider who bled out.
    private static readonly (double Start, double End)[] s_crawls =
    [
        (768.185, 797.702), (797.769, 798.335), (798.902, 799.202), (799.869, 800.769), (802.002, 802.202), (802.635, 802.802),
        (811.852, 818.103), (818.203, 870.955), (871.089, 872.655), (878.306, 878.672), (882.172, 914.557),
    ];

    private static readonly (double Start, double Seconds)[] s_blocks = [(810.719, 15), (827.920, 15), (845.154, 15), (862.538, 20)];

    private static readonly PlayerDownedDefinition s_data = SyntheticGameData.Create().PlayerDowned;
    private static readonly PlayerDamageRules s_lethal = new(true, 1, 1, 0.13, 0.4);

    [Fact]
    public void A_lethal_hit_downs_with_full_downed_health_and_drops_the_excess()
    {
        PlayerDamageOutcome hit = Outcome(43.21, 47.01);

        PlayerDowningOutcome downed = PlayerDowning.Hit(s_lethal, PlayerDownedSettings.Default, 175, hit);
        PlayerDowningOutcome carried = PlayerDowning.Hit(s_lethal, PlayerDownedSettings.Default with { CarryExcessDamage = true }, 175, hit);

        Assert.Equal((true, 0.0, 175.0), (downed.Downed, downed.Health, downed.DbnoHealth));
        Assert.Equal(3.8, downed.ExcessDamage, Tolerance);
        Assert.Equal(171.2, carried.DbnoHealth, Tolerance);
        Assert.False(carried.DiesOnDowning);
    }

    [Fact]
    public void Without_lethal_damage_or_with_health_left_the_raider_stays_up()
    {
        PlayerDowningOutcome floored = PlayerDowning.Hit(s_lethal with { Lethal = false }, PlayerDownedSettings.Default, 175, Outcome(43.21, 47.01) with { CurrentHealth = 1 });
        PlayerDowningOutcome wounded = PlayerDowning.Hit(s_lethal, PlayerDownedSettings.Default, 175, Outcome(43.21, 20));

        Assert.False(floored.Downed);
        Assert.Equal(1, floored.Health);
        Assert.False(wounded.Downed);
        Assert.Equal(23.21, wounded.Health, Tolerance);
    }

    [Fact]
    public void The_first_bleed_tick_comes_one_period_after_going_down()
    {
        PlayerDownedState state = new(s_data, PlayerDownedSettings.Default, DownedAt, 175);

        Assert.Empty(state.Advance(DownedAt + 0.999));
        DownedBleedTick tick = Assert.Single(state.Advance(DownedAt + 1));

        Assert.Equal(DownedAt + 1, tick.At, Tolerance);
        Assert.Equal(173.25, tick.DbnoHealth, Tolerance);
        Assert.Same(s_data.BleedEffect, tick.Effect);
    }

    [Fact]
    public void Crawling_adds_the_movement_bleed_every_period_from_its_start()
    {
        PlayerDownedState state = new(s_data, PlayerDownedSettings.Default, DownedAt, 175);
        state.SetCrawling(true, 768.185);

        DownedBleedTick[] ticks = [.. state.Advance(770.5)];

        Assert.Equal([764.918, 765.918, 766.918, 767.918, 768.918, 769.185, 769.918, 770.185], ticks.Select(tick => Math.Round(tick.At, 3)));
        Assert.Equal([-1.75, -1.75, -1.75, -1.75, -1.75, -0.35, -1.75, -0.35], ticks.Select(tick => Math.Round(tick.Magnitude, 4)));
        Assert.Equal(163.8, state.DbnoHealth, Tolerance);
    }

    [Fact]
    public void A_bleed_block_skips_the_ticks_it_covers_and_the_period_runs_on()
    {
        PlayerDownedState state = new(s_data, PlayerDownedSettings.Default, DownedAt, 175);
        state.AddBleedBlock(810.719);
        state.SetCrawling(true, 818.203);
        DownedBleedTick[] before = [.. state.Advance(825.719)];
        state.RemoveBleedBlock(825.719);

        Assert.True(before.Length > 0);
        Assert.All(before, tick => Assert.True(tick.At < 810.719));
        DownedBleedTick[] after = [.. state.Advance(827.5)];
        Assert.Equal([825.918, 826.203, 826.918, 827.203], after.Select(tick => Math.Round(tick.At, 3)));
    }

    [Fact]
    public void A_downed_raider_bleeds_out_through_crawls_and_blocks_in_about_152_seconds()
    {
        PlayerDownedState state = new(s_data, PlayerDownedSettings.Default, DownedAt, 175);
        List<(double At, Action Change)> changes =
        [
            .. s_crawls.SelectMany(crawl => new (double, Action)[] { (crawl.Start, () => state.SetCrawling(true, crawl.Start)), (crawl.End, () => state.SetCrawling(false, crawl.End)) }),
            .. s_blocks.SelectMany(block => new (double, Action)[] { (block.Start, () => state.AddBleedBlock(block.Start)), (block.Start + block.Seconds, () => state.RemoveBleedBlock(block.Start + block.Seconds)) }),
        ];
        List<DownedBleedTick> ticks = [];
        foreach ((double at, Action change) in changes.OrderBy(entry => entry.At))
        {
            ticks.AddRange(state.Advance(at));
            change();
        }

        ticks.AddRange(state.Advance(1000));

        Assert.True(state.IsDead);
        Assert.Equal(0, state.DbnoHealth);
        Assert.Equal(916.19, state.DiedAt!.Value, 1.0);
        Assert.InRange(ticks.Count, 153, 155);
        Assert.Equal(state.DiedAt, ticks[^1].At);
        Assert.DoesNotContain(ticks, tick => s_blocks.Any(block => tick.At > block.Start && tick.At < block.Start + block.Seconds));
        Assert.All(ticks.Where(tick => tick.Effect == s_data.MovementBleedEffect), tick => Assert.Contains(s_crawls, crawl => tick.At > crawl.Start && tick.At <= crawl.End));
    }

    [Fact]
    public void Damage_while_down_takes_downed_health_after_the_immunity_and_can_kill()
    {
        PlayerDownedState state = new(s_data, PlayerDownedSettings.Default with { DownedImmunitySeconds = 0.5 }, DownedAt, 175);

        Assert.Equal(0, state.TakeDamage(50, DownedAt + 0.2));
        Assert.Equal(25, state.TakeDamage(50, DownedAt + 0.6, 0.5));
        Assert.Equal(150, state.DbnoHealth, Tolerance);
        Assert.Equal(150, state.TakeDamage(500, DownedAt + 0.7));
        Assert.True(state.IsDead);
        Assert.Equal(DownedAt + 0.7, state.DiedAt);
        Assert.Empty(state.Advance(DownedAt + 10));
    }

    [Fact]
    public void A_reset_period_policy_restarts_the_period_when_the_block_ends()
    {
        PlayerDownedDefinition reset = s_data with { BleedEffect = s_data.BleedEffect with { PeriodInhibitionPolicy = GameplayPeriodInhibitionPolicy.ResetPeriod } };
        PlayerDownedState state = new(reset, PlayerDownedSettings.Default, 0, 175);
        state.AddBleedBlock(0.5);
        state.RemoveBleedBlock(2.25);

        Assert.Equal([3.25, 4.25], state.Advance(4.5).Select(tick => tick.At));
    }

    [Fact]
    public void Revives_take_the_base_time_over_the_speed_multiplier_and_give_back_some_health()
    {
        Assert.Equal(6, PlayerDowning.ReviveSeconds(s_data.TimeToReviveFromDbno));
        Assert.Equal(3, PlayerDowning.ReviveSeconds(s_data.TimeToReviveFromDbno, 2));
        Assert.Equal(600, PlayerDowning.ReviveSeconds(s_data.TimeToReviveFromDbno, 0));
        Assert.Equal(PlayerDownedDefaults.ReviveWithHealth, PlayerDowning.ReviveHealth(100));
        Assert.Equal(10, PlayerDowning.ReviveHealth(10));
    }

    private static PlayerDamageOutcome Outcome(double health, double damage) =>
        new(ArcDamageType.Blunt, damage, damage, 0, health, Math.Max(0, health - damage), health - damage < 0, 0, 0, 0);
}
