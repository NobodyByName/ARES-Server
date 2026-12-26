using Ares.Raid.World.Enemies;
using Ares.Structs.Game.Enemies;
using Ares.Structs.Game.Pendulum;

namespace Ares.Raid.Tests.World;

/// <summary>The animations clients are told to play: those an ARC's alertness plays, and its ball.</summary>
public class ArcAnimatorTests
{
    private const int Combat = 0;
    private const int Alerted = 1;
    private const int Calm = 2;

    [Fact]
    public void An_alertness_plays_its_animation_and_leaving_it_plays_it_back()
    {
        ArcAnimator animator = new(new ArcAnimationSet(0, 3,
            [new ArcAlertnessAnimation(Combat, ArcAiState.Combat, Reverts: true), new ArcAlertnessAnimation(Alerted, ArcAiState.Alert, ArcAiState.Idle)]));
        Assert.Equal([ArcAnimationPlayMode.Stopped, ArcAnimationPlayMode.Stopped, ArcAnimationPlayMode.Stopped], Modes(animator));

        animator.Update(1, ArcAiState.Alert);
        Assert.Equal([ArcAnimationPlayMode.Stopped, ArcAnimationPlayMode.Forward, ArcAnimationPlayMode.Stopped], Modes(animator));
        animator.Update(2, ArcAiState.Combat);
        Assert.Equal([ArcAnimationPlayMode.Forward, ArcAnimationPlayMode.Forward, ArcAnimationPlayMode.Stopped], Modes(animator));
        animator.Update(3, ArcAiState.Idle);
        Assert.Equal([ArcAnimationPlayMode.Backward, ArcAnimationPlayMode.Forward, ArcAnimationPlayMode.Stopped], Modes(animator));
    }

    [Fact]
    public void An_arc_that_fights_at_once_was_alert_on_its_way_there()
    {
        ArcAnimator animator = new(new ArcAnimationSet(0, 3, [new ArcAlertnessAnimation(Alerted, ArcAiState.Alert, ArcAiState.Idle)]));
        animator.Update(1, ArcAiState.Combat);
        Assert.Equal(ArcAnimationPlayMode.Forward, Modes(animator)[Alerted]);
    }

    [Fact]
    public void One_that_restarts_counts_up_each_time_it_plays_again()
    {
        ArcAnimator animator = new(new ArcAnimationSet(0, 3,
            [new ArcAlertnessAnimation(Combat, ArcAiState.Combat, Restarts: true), new ArcAlertnessAnimation(Calm, ArcAiState.Idle)]));
        foreach (int alertness in (int[])[ArcAiState.Combat, ArcAiState.Alert, ArcAiState.Combat, ArcAiState.Idle, ArcAiState.Combat, ArcAiState.Idle])
        {
            animator.Update(1, alertness);
        }

        IReadOnlyList<ArcAnimation> played = Played(animator);
        Assert.Equal((ArcAnimationPlayMode.Forward, 2), (played[Combat].PlayMode, played[Combat].RestartCounter));
        Assert.Equal((ArcAnimationPlayMode.Forward, 0), (played[Calm].PlayMode, played[Calm].RestartCounter));
    }

    [Fact]
    public void A_ball_folds_a_moment_after_it_was_alerted_and_only_unfolds_once_it_folded()
    {
        ArcAnimator animator = new(new ArcAnimationSet(0, 3, []) { Fold = Combat });
        animator.Update(10, ArcAiState.Idle);
        Assert.Equal(ArcAnimationPlayMode.Stopped, Modes(animator)[Combat]);
        animator.Update(20, ArcAiState.Alert);
        Assert.Equal(ArcAnimationPlayMode.Stopped, Modes(animator)[Combat]);
        animator.Update(20.4, ArcAiState.Combat);
        Assert.Equal(ArcAnimationPlayMode.Stopped, Modes(animator)[Combat]);
        animator.Update(20.5, ArcAiState.Combat);
        Assert.Equal(ArcAnimationPlayMode.Forward, Modes(animator)[Combat]);
        animator.Update(30, ArcAiState.Idle);
        animator.Update(30.5, ArcAiState.Idle);
        Assert.Equal(ArcAnimationPlayMode.Backward, Modes(animator)[Combat]);
    }

    [Fact]
    public void A_core_is_open_for_as_long_as_a_shockwave_runs_and_at_most_its_time()
    {
        ArcAnimator animator = new(new ArcAnimationSet(0, 3, []) { CoreCover = new ArcCoreCover(Calm, ShockwaveSeconds: 3) });
        animator.CoverCore(9, false, true);
        Assert.Equal(ArcAnimationPlayMode.Stopped, Modes(animator)[Calm]);

        // One that is cut short, and one that goes on for longer.
        foreach ((double now, bool shockwave, ArcAnimationPlayMode mode) in (ReadOnlySpan<(double, bool, ArcAnimationPlayMode)>)
            [(10, true, ArcAnimationPlayMode.Forward), (11, false, ArcAnimationPlayMode.Backward), (20, true, ArcAnimationPlayMode.Forward),
                (22.9, true, ArcAnimationPlayMode.Forward), (23, true, ArcAnimationPlayMode.Backward), (30, true, ArcAnimationPlayMode.Backward)])
        {
            animator.CoverCore(now, shockwave, false);
            Assert.Equal(mode, Modes(animator)[Calm]);
        }
    }

    private static ArcAnimationPlayMode[] Modes(ArcAnimator animator) => [.. Played(animator).Select(animation => animation.PlayMode)];

    private static IReadOnlyList<ArcAnimation> Played(ArcAnimator animator) =>
        ArcAnimations.Read(PendulumCodec.Default.Value(ArcAnimations.DescriptorId, animator.Values())).Animations;
}
