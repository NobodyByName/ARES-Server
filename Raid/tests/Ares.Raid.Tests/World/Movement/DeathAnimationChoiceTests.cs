using Ares.Raid.World.Movement;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Movement;

namespace Ares.Raid.Tests.World.Movement;

public sealed class DeathAnimationChoiceTests
{
    [Fact]
    public void The_random_stream_draws_like_the_game()
    {
        Assert.Equal(0, DeathAnimationChoice.RandomRange(454140, 4));
        Assert.Equal(1, DeathAnimationChoice.RandomRange(454081, 4));
        Assert.Equal(3, DeathAnimationChoice.RandomRange(454200, 4));
        Assert.Equal(0, DeathAnimationChoice.RandomRange(12345, 1));
    }

    [Theory]
    [InlineData(100, 0, DeathHitDirection.Front)]
    [InlineData(-100, 0, DeathHitDirection.Behind)]
    [InlineData(0, 100, DeathHitDirection.Right)]
    [InlineData(0, -100, DeathHitDirection.Left)]
    public void The_hit_direction_is_where_the_attack_came_from_relative_to_the_heading(double originX, double originY, DeathHitDirection expected) =>
        Assert.Equal(expected, DeathAnimationChoice.HitDirection(default, new Vector3D(originX, originY, 0), 0));

    [Theory]
    [InlineData(100, 0, DeathMoveDirection.Forward)]
    [InlineData(-100, 0, DeathMoveDirection.Backward)]
    [InlineData(0, 100, DeathMoveDirection.Right)]
    [InlineData(0, -100, DeathMoveDirection.Left)]
    [InlineData(0, 0, DeathMoveDirection.None)]
    public void The_move_direction_is_the_velocity_relative_to_the_heading(double x, double y, DeathMoveDirection expected) =>
        Assert.Equal(expected, DeathAnimationChoice.MoveDirection(new Vector3D(x, y, 0), 0));

    [Fact]
    public void A_character_downed_in_the_air_plays_a_catch_all_animation_drawn_from_the_start_time()
    {
        DeathAnimationTable table = TestGameData.Data.Movement.DeathAnimations;
        Assert.SkipWhen(table.Clips.Count == 0, "The game data has no death animation database");
        int animation = DeathAnimationChoice.Pick(table, new DeathAnimationQuery(null, false, CharacterStance.InAir, LocoMode.Running, 0.96, new Vector3D(134, 219, 178), 454140));
        DeathAnimationClip clip = table.Clips[animation];
        Assert.Equal("HM_Death_A_UA_StandStill_02", clip.Name);

        // It hands over after 83 ticks, its root having moved about 173 units.
        int finish = DeathMovement.FinishStep(clip);
        Assert.Equal(83, finish);
        HeavyLandingRootPoint end = clip.Root[finish];
        Assert.InRange(Math.Sqrt((end.Right * end.Right) + (end.Forward * end.Forward)), 170, 176);
    }

    [Fact]
    public void A_character_killed_by_a_fall_plays_the_fall_damage_animation()
    {
        DeathAnimationTable table = TestGameData.Data.Movement.DeathAnimations;
        Assert.SkipWhen(table.Clips.Count == 0, "The game data has no death animation database");
        int animation = DeathAnimationChoice.Pick(table, new DeathAnimationQuery(null, true, CharacterStance.Stand, LocoMode.Still, 0, default, 1000));
        Assert.Contains("FallDamage", table.Clips[animation].Name, StringComparison.Ordinal);
    }
}
