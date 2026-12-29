using Ares.Raid.World.Movement;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Movement;
using Ares.Structs.Game.Physics;

namespace Ares.Raid.Tests.World.Movement;

/// <summary>Which animation a push plays, how long and which way it moves the character.</summary>
public sealed class KnockbackMovementTests
{
    private const double Tick = 1.0 / 30;

    [Theory]
    [InlineData(0, KnockbackSide.Forward, 0)]
    [InlineData(45, KnockbackSide.Forward, 45)]
    [InlineData(-30, KnockbackSide.Forward, -30)]
    [InlineData(60, KnockbackSide.Right, -30)]
    [InlineData(-100, KnockbackSide.Left, -10)]
    [InlineData(135, KnockbackSide.Backward, -45)]
    [InlineData(-170, KnockbackSide.Backward, 10)]
    [InlineData(180, KnockbackSide.Backward, 0)]
    public void The_side_of_a_push_is_seen_from_the_heading_and_its_animation_turns_to_play_along_it(double degrees, KnockbackSide side, double turn)
    {
        const double Heading = 2.5;
        double way = Heading + (degrees * Math.PI / 180);
        (KnockbackSide found, double turned) = KnockbackMovement.SideOf(new Vector3D(300 * Math.Cos(way), 300 * Math.Sin(way), 20), Heading);

        Assert.Equal(side, found);
        Assert.Equal(turn * Math.PI / 180, turned, 1e-9);
    }

    [Fact]
    public void A_push_straight_down_keeps_the_heading() =>
        Assert.Equal((KnockbackSide.Downward, 0.0), KnockbackMovement.SideOf(new Vector3D(0.05, 0, -1), 1));

    [Theory]
    [InlineData(ForceMagnitude.Small, 0)]
    [InlineData(ForceMagnitude.Medium, 1)]
    [InlineData(ForceMagnitude.VeryHeavy, 2)]
    [InlineData(ForceMagnitude.VerySmall, 0)]
    [InlineData(ForceMagnitude.Heavy, 1)]
    public void A_strength_without_a_level_of_its_own_plays_one_next_to_it(ForceMagnitude strength, int level) =>
        Assert.Equal(level, KnockbackMovement.LevelOf(strength, [Level(ForceMagnitude.Small), Level(ForceMagnitude.Medium), Level(ForceMagnitude.VeryHeavy)]));

    [Fact]
    public void A_knockback_ends_with_its_time_or_its_animation_whichever_is_first()
    {
        Assert.Equal(30, KnockbackMovement.FinishStep(Level(ForceMagnitude.Small, duration: 5), KnockbackSide.Forward));
        Assert.Equal(15, KnockbackMovement.FinishStep(Level(ForceMagnitude.Small, duration: 0.5), KnockbackSide.Forward));
        // The time of a level does not cut a push into the ground short.
        Assert.Equal(30, KnockbackMovement.FinishStep(Level(ForceMagnitude.Small, duration: 0.5), KnockbackSide.Downward));
        Assert.Equal(1, KnockbackMovement.FinishStep(Level(ForceMagnitude.Small), KnockbackSide.Left));
    }

    [Fact]
    public void The_animation_moves_the_character_along_its_heading()
    {
        KnockbackLevel level = Level(ForceMagnitude.Small);
        KnockbackState knockback = new(0, KnockbackSide.Forward, Math.PI / 2, new Push(ForceMagnitude.Small, new Vector3D(0, 1, 0)), 1);
        Vector3D velocity = KnockbackMovement.Velocity(level, knockback, 1, Tick);
        Assert.Equal(0, velocity.X, 0.01);
        Assert.Equal(300, velocity.Y, 0.01);
        Assert.Equal(0, velocity.Z);
        Assert.Equal(default, KnockbackMovement.Velocity(level, knockback, 100, Tick));
        Assert.Equal(default, KnockbackMovement.Velocity(level, knockback with { Side = KnockbackSide.Right }, 1, Tick));
    }

    [Fact]
    public void Of_two_pushes_the_harder_one_counts_and_the_first_of_equals()
    {
        Push first = new(ForceMagnitude.Small, new Vector3D(1, 0, 0));
        Push harder = new(ForceMagnitude.Heavy, new Vector3D(0, 1, 0));
        Assert.Equal(harder, first.Or(harder));
        Assert.Equal(harder, harder.Or(first));
        Assert.Equal(first, first.Or(first with { Direction = new Vector3D(0, 0, 1) }));
        Assert.Equal(first, Push.None.Or(first));
        Assert.Equal(first, first.Or(Push.None));
        Assert.Equal(first, first.Or(new Push(ForceMagnitude.Custom, new Vector3D(1, 0, 0))));
        Assert.False(new Push(ForceMagnitude.Heavy, default).Counts);

        // A throw has a speed of its own, which counts more than any level.
        Push thrown = Push.Throw(new Vector3D(300, 0, 400));
        Assert.Equal((500.0, true), (thrown.Speed, thrown.Counts));
        Assert.Equal(thrown, harder.Or(thrown));
        Assert.Equal(thrown, thrown.Or(harder));
        Assert.False(Push.Throw(default).Counts);
    }

    // A level whose forward animation covers 10 cm a frame for a second, and whose downward one does not move.
    private static KnockbackLevel Level(ForceMagnitude strength, double duration = 2) => new(strength, duration,
    [
        new RootMotionClip("Down", 30, 1, []),
        null,
        new RootMotionClip("Forward", 30, 1, [.. Enumerable.Range(0, 31).Select(frame => new HeavyLandingRootPoint(Forward: 10 * frame, Right: 0))]),
        null,
        null,
    ]);
}
