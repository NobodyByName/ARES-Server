using System.Numerics;
using Ares.Raid.World.Collision;
using Ares.Raid.World.Movement;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Movement;

namespace Ares.Raid.Tests.World.Movement;

/// <summary>A crouch press in the air while sprinting starts a slide, which goes on when the character lands.</summary>
public sealed class AirSlideTests
{
    private const uint Start = 100;
    private const uint Jump = Start + 45;
    private const uint Press = Jump + 10;

    [Fact]
    public void A_crouch_press_in_a_jump_starts_a_slide_that_goes_on_after_landing()
    {
        Dictionary<uint, CharacterState> states = Run(Script, 0, Press + 40);
        uint landed = Landed(states);

        Assert.True(landed > Press + 3, $"landed on {landed}");
        Assert.Equal((CharacterStance.InAir, 0), (states[Press].Stance, states[Press].Slide?.Ticks));
        for (uint frame = Press + 1; frame <= landed + 10; frame++)
        {
            Assert.Equal((frame, CharacterStance.Slide), (frame, states[frame].Stance));
        }

        // It neither gains nor loses speed at the press, and it slides on at more than a crouched run.
        Assert.Equal(Speed(states[Press - 1]), Speed(states[Press]), 5.0);
        Assert.True(Speed(states[landed + 5]) > GroundMovementParameters.Crouched.MaximumSpeed * 1.5, $"{Speed(states[landed + 5])}");
        return;

        static MovementButtons Script(uint frame) => MovementButtons.Sprint | (frame == Jump ? MovementButtons.Jump : MovementButtons.None)
            | (frame >= Press ? MovementButtons.Crouch : MovementButtons.None);
    }

    [Fact]
    public void A_crouch_press_in_a_jump_without_sprint_starts_no_slide()
    {
        Dictionary<uint, CharacterState> states = Run(frame => (frame == Jump ? MovementButtons.Jump : MovementButtons.None)
            | (frame >= Press ? MovementButtons.Crouch : MovementButtons.None), 0, Press + 40);

        Assert.DoesNotContain(states.Values, state => state.Slide is not null);
        Assert.Equal(CharacterStance.Crouch, states[Landed(states) + 2].Stance);
    }

    [Fact]
    public void A_steep_fall_ends_the_slide()
    {
        // Off a high edge at a run: the fall soon is more than three times as fast.
        Dictionary<uint, CharacterState> states = Run(frame => MovementButtons.Sprint | (frame >= Start + 65 ? MovementButtons.Crouch : MovementButtons.None), 9000, Start + 130);

        Assert.Equal(CharacterStance.Slide, states[Start + 66].Stance);
        uint ended = states.Values.Where(state => state.Frame > Start + 66 && state.Stance != CharacterStance.Slide).Min(state => state.Frame);
        CharacterState last = states[ended - 1];
        Assert.InRange(-last.Velocity.Z / Speed(last), SlideMovementParameters.CancelFallRatio, SlideMovementParameters.CancelFallRatio + 0.3);
        Assert.Equal((CharacterStance.InAir, true), (states[ended].Stance, states[ended].Body!.Value.Airborne));
        Assert.Null(states[ended + 1].SlideStartedAt);
    }

    [Fact]
    public void A_heavy_landing_ends_the_slide()
    {
        // High enough for a heavy landing, and not so high that the fall gets steep enough to end the slide first.
        Dictionary<uint, CharacterState> states = Run(frame => MovementButtons.Sprint | (frame >= Start + 72 ? MovementButtons.Crouch : MovementButtons.None), 650, Start + 200);

        CharacterState landed = states.Values.First(state => state.Landing is not null);
        Assert.Equal(CharacterStance.Slide, states[landed.Frame - 1].Stance);
        Assert.All(states.Values.Where(state => state.Frame >= landed.Frame).Select(state => (state.Slide, state.SlideStartedAt)), slide => Assert.Equal((null, null), slide));
    }

    // Runs ahead from the start, on ground this high that ends after 1,000 units.
    private static Dictionary<uint, CharacterState> Run(Func<uint, MovementButtons> buttons, double height, uint last)
    {
        CollisionWorld world = height > 0
            ? ScriptedClient.World((new Vector3D(0, 0, -10), new Vector3(20000, 20000, 10)), (new Vector3D(-9000, 0, height - 10), new Vector3(10000, 2000, 10)))
            : ScriptedClient.World((new Vector3D(0, 0, -10), new Vector3(20000, 20000, 10)));
        PlayerMovement movement = new(TestGameData.Data, TestGameData.Dam, Start, new Vector3D(0, 0, height), 0, world, double.PositiveInfinity);
        return ScriptedClient.Deliver(movement, frame => new ScriptedFrame(new Vector3D(0, 0, height), 126, Buttons: buttons(frame)), ScriptedClient.InOrder(Start + 3, last + 1))
            .ToDictionary(state => state.Frame);
    }

    private static uint Landed(Dictionary<uint, CharacterState> states) =>
        states.Values.First(state => state is { Frame: > Press, Body.Airborne: false }).Frame;

    private static double Speed(CharacterState state) => Math.Sqrt((state.Velocity.X * state.Velocity.X) + (state.Velocity.Y * state.Velocity.Y));
}
