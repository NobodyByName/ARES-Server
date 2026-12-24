using Ares.Raid.World.Movement;
using Ares.Structs.Game.Movement;
using Ares.Structs.Game.Pendulum;

namespace Ares.Raid.Tests.World.Movement;

public sealed class CarriedMovementTests
{
    private const uint Start = 100;

    [Theory]
    [InlineData(29.9f, CarriedLoad.Normal, 1f)]
    [InlineData(30f, CarriedLoad.OverEncumbered, 0.75f)]
    [InlineData(59.9f, CarriedLoad.OverEncumbered, 0.75f)]
    [InlineData(60f, CarriedLoad.SuperHeavy, 0.75f)]
    [InlineData(200f, CarriedLoad.SuperHeavy, 0.75f)]
    public void The_whole_slowdown_starts_at_the_limit_and_stays_the_same_above_it(float weight, CarriedLoad load, float multiplier) =>
        Assert.Equal(new CarriedMovement(load, multiplier), CarriedMovement.Of(weight, 30, 25));

    [Fact]
    public void A_heavy_load_slows_running_and_sprinting_without_the_sprint_burst_until_it_is_dropped()
    {
        PlayerMovement movement = new(TestGameData.Data, TestGameData.Dam, Start, default, 0);
        InputHistory history = new();
        movement.SetLoad(Start + 1, new CarriedMovement(CarriedLoad.OverEncumbered, 0.8f));
        double fastest = Move(movement, history, 60, MovementButtons.Sprint).Max(Speed);
        Assert.Equal(SprintMovementParameters.Unarmed.BaseSpeed * 0.8f, fastest, 2);
        Assert.Equal(TestGameData.Tags.AttributeMovementHeavy.Mask, movement.Latest.GraphFlags(TestGameData.Data) & TestGameData.Tags.AttributeMovementHeavy.Mask);

        Assert.Equal(GroundMovementParameters.Unarmed.MaximumSpeed * 0.8f, Speed(Move(movement, history, 60, MovementButtons.None)[^1]), 2);

        movement.SetLoad(movement.Frame + 1, CarriedMovement.None);
        Assert.Equal(GroundMovementParameters.Unarmed.MaximumSpeed, Speed(Move(movement, history, 60, MovementButtons.None)[^1]), 2);
        Assert.Equal(0UL, movement.Latest.LoadTags);
    }

    [Fact]
    public void A_super_heavy_load_only_walks_whatever_the_sprint_button_asks()
    {
        PlayerMovement movement = new(TestGameData.Data, TestGameData.Dam, Start, default, 0);
        movement.SetLoad(Start + 1, new CarriedMovement(CarriedLoad.SuperHeavy, 0.75f));
        List<CharacterState> states = Move(movement, new InputHistory(), 60, MovementButtons.Sprint);
        Assert.Equal(GroundMovementParameters.Walking.MaximumSpeed * 0.75, states.Max(Speed), 2);
        Assert.DoesNotContain(states, state => state.Locomotion == LocoMode.Sprinting);
        ulong tags = TestGameData.Tags.AttributeMovementHeavy.Mask | TestGameData.Tags.AttributeMovementSuperHeavy.Mask;
        Assert.Equal(tags, movement.Latest.LoadTags);
    }

    [Fact]
    public void A_character_with_gas_in_it_runs_but_does_not_sprint()
    {
        PlayerMovement movement = new(TestGameData.Data, TestGameData.Dam, Start, default, 0);
        InputHistory history = new();
        movement.SetLoad(Start + 1, CarriedMovement.None with { Gassed = true });
        List<CharacterState> states = Move(movement, history, 60, MovementButtons.Sprint);
        Assert.Equal(GroundMovementParameters.Unarmed.MaximumSpeed, states.Max(Speed), 2);
        Assert.DoesNotContain(states, state => state.Locomotion == LocoMode.Sprinting);

        movement.SetLoad(movement.Frame + 1, CarriedMovement.None);
        Assert.Equal(LocoMode.Sprinting, Move(movement, history, 60, MovementButtons.Sprint)[^1].Locomotion);
    }

    [Fact]
    public void A_load_given_for_a_past_frame_runs_its_ticks_again_and_a_copy_keeps_its_own()
    {
        PlayerMovement movement = new(TestGameData.Data, TestGameData.Dam, Start, default, 0);
        InputHistory history = new();
        Move(movement, history, 60, MovementButtons.None);
        PlayerMovement copy = movement.Copy();
        movement.SetLoad(Start + 31, new CarriedMovement(CarriedLoad.OverEncumbered, 0.8f));

        Assert.Equal(Start + 31, movement.Revise(history));
        Assert.Equal(GroundMovementParameters.Unarmed.MaximumSpeed * 0.8f, Speed(movement.Latest), 2);
        Assert.Null(copy.Revise(history));
        Assert.Equal(CarriedMovement.None, copy.LoadAt(copy.Frame));
        Assert.Equal(CarriedMovement.None, movement.LoadAt(Start + 30));
    }

    private static double Speed(CharacterState state) => Math.Sqrt((state.Velocity.X * state.Velocity.X) + (state.Velocity.Y * state.Velocity.Y));

    // Moves forward for this many ticks with these buttons held.
    private static List<CharacterState> Move(PlayerMovement movement, InputHistory history, uint ticks, MovementButtons buttons)
    {
        List<CharacterState> states = [];
        uint first = movement.Frame;
        // The first payload builds on the last frame sent before, with the buttons that one had.
        MovementButtons before = history.Movement(first)?.Buttons ?? buttons;
        for (uint latest = first + 3; latest <= first + ticks; latest += 3)
        {
            PlayerMovementTests.Send(history, latest == Start + 3 ? 0 : latest - 3, latest,
                frame => (PendulumInput.MovementAxisMaximum, frame == first ? before : buttons, 0));
            for (int frame = 0; frame < 3; frame++)
            {
                states.Add(movement.Advance(history, armed: false));
            }
        }

        return states;
    }
}
