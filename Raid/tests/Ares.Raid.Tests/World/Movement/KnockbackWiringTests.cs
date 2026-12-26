using System.Numerics;
using Ares.Raid.World.Collision;
using Ares.Raid.World.Movement;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Movement;
using Ares.Structs.Game.Physics;

namespace Ares.Raid.Tests.World.Movement;

/// <summary>A pushed character: what moves it, and when the client's reports count again.</summary>
public sealed class KnockbackWiringTests
{
    private const uint Start = 30;
    private const uint Pushed = Start + 10;
    private const uint Last = Pushed + 150;
    private const MovementButtons Everything = MovementButtons.Jump | MovementButtons.Crouch | MovementButtons.DodgeRoll | MovementButtons.Sprint;

    private static readonly Vector3D s_spawn = new(0, 0, 0);
    private static readonly Push s_push = new(ForceMagnitude.Medium, new Vector3D(1, 0, 0));
    private static readonly CollisionWorld s_floor = ScriptedClient.World((new Vector3D(0, 0, -10), new Vector3(6000, 6000, 10)));

    public KnockbackWiringTests() => Assert.NotEmpty(TestGameData.Data.Movement.KnockbackLevels);

    [Fact]
    public void A_push_moves_the_character_along_it_and_ignores_all_input_until_its_animation_is_over()
    {
        List<CharacterState> pressing = Truth(s_push, _ => new ScriptedFrame(default, 126, 126, Everything));
        List<CharacterState> idle = Truth(s_push);
        CharacterState[] running = [.. pressing.Where(state => state.Knockback is { Running: true })];
        Assert.Equal(Pushed, running[0].Frame);
        Assert.Equal(KnockbackMovement.FinishStep(TestGameData.Data.Movement.KnockbackLevels[running[0].Knockback!.Value.Level], KnockbackSide.Forward), running.Length);
        foreach (CharacterState state in running)
        {
            Assert.Equal((null, null, null, LocoMode.Still), (state.Slide, state.Roll, state.Vault, state.Locomotion));
            Assert.Null(state.ReachableSpeed);
            Assert.True(state.Unsettled);
            Assert.Equal(TestGameData.Flags.KnockedBack, state.GraphFlags(TestGameData.Data) & TestGameData.Flags.KnockedBack);
        }

        // Standing still until the push, it ends up along it.
        CharacterState landed = idle.Last(state => state.Knockback is { Running: true });
        Assert.True(landed.Position.X > 50, $"pushed {landed.Position.X:0.0} cm");
        Assert.InRange(landed.Position.Y, -landed.Position.X / 4, landed.Position.X / 4);

        CharacterState after = idle[^1];
        Assert.Equal((false, null, 0UL), (after.Pushed, after.Nodes.Knockback, after.GraphFlags(TestGameData.Data) & TestGameData.Tags.AbilityKnockback.Mask));
        ObservedNodes.AllHaveValues(idle);
        ObservedNodes.AllHaveValues(pressing);
    }

    [Fact]
    public void A_jump_pressed_just_before_a_push_never_takes_off()
    {
        const uint Pressed = Pushed - 3;
        PlayerMovement alone = Movement(double.PositiveInfinity);
        Assert.Contains(ScriptedClient.Deliver(alone, Script, ScriptedClient.InOrder(Start + 3, Last)), state => state is { Frame: > Pushed, Body.Jumping: true });

        List<CharacterState> pushed = Truth(s_push, Script);

        Assert.Contains(pushed, state => state is { Frame: < Pushed, Body.JumpRequestedAt: not null });
        Assert.All(pushed.Where(state => state.Frame >= Pushed), state => Assert.Equal((false, (uint?)null), (state.Body!.Value.Airborne, state.Body.Value.JumpRequestedAt)));
        return;

        static ScriptedFrame Script(uint frame) => new(s_spawn, Buttons: frame == Pressed ? MovementButtons.Jump : MovementButtons.None);
    }

    [Fact]
    public void A_character_on_ground_only_its_reports_know_stays_on_it_while_it_is_pushed()
    {
        const uint RoundTrip = 12;
        const uint Hit = Pushed + 30;
        // What the raid spawned under the character is not in the level's collision, whose floor is far below.
        CollisionWorld below = ScriptedClient.World((new Vector3D(0, 0, -210), new Vector3(6000, 6000, 10)));
        List<CharacterState> truth = Truth(s_push);
        Dictionary<uint, Vector3D> moved = truth.ToDictionary(state => state.Frame + (Hit - Pushed), state => state.Position);
        PlayerMovement movement = new(TestGameData.Data, TestGameData.Dam, Start, s_spawn, 0, below);
        movement.KnockBack(Hit, s_push);
        int before = 0;
        List<CharacterState> states = ScriptedClient.Deliver(movement, frame => new ScriptedFrame(frame <= Hit + RoundTrip ? s_spawn : moved.GetValueOrDefault(frame - 1, s_spawn)),
            ScriptedClient.InOrder(Start + 3, Hit + 60), packet =>
            {
                switch (packet)
                {
                    case Hit:
                        before = movement.Reseeds;
                        break;
                    case Hit + RoundTrip:
                        movement.AnswerPush(Hit, packet);
                        break;
                }
            });

        CharacterState[] running = [.. states.Where(state => state.Knockback is { Running: true })];
        Assert.Equal(Hit, running[0].Frame);
        Assert.All(running, state => Assert.False(state.Body!.Value.Airborne));
        Assert.All(running, state => Assert.InRange(Distance(state.Position, moved[state.Frame]), 0, PlayerMovement.PositionTolerance));
        Assert.Equal(before, movement.Reseeds);
    }

    [Fact]
    public void Frames_wait_from_a_push_until_the_reports_show_it()
    {
        PlayerMovement movement = Movement();
        movement.KnockBack(Pushed, s_push);
        ScriptedClient.Deliver(movement, _ => new ScriptedFrame(s_spawn), ScriptedClient.InOrder(Start + 3, Pushed + 8));
        Assert.False(movement.WithoutReports(Pushed - 1));
        Assert.True(movement.WithoutReports(Pushed));
        Assert.True(movement.WithoutReports(Pushed + 6));

        movement.AnswerPush(Pushed, Pushed + 4);

        Assert.True(movement.WithoutReports(Pushed + 5));
        Assert.False(movement.WithoutReports(Pushed + 6));
    }

    [Fact]
    public void A_push_during_a_knockback_does_nothing_and_of_two_on_a_tick_the_harder_one_counts()
    {
        List<CharacterState> alone = Truth(s_push);
        List<CharacterState> both = Truth(s_push, also: movement =>
        {
            movement.KnockBack(Pushed, s_push with { Strength = ForceMagnitude.VerySmall, Direction = new Vector3D(0, 1, 0) });
            movement.KnockBack(Pushed + 5, new Push(ForceMagnitude.VeryHeavy, new Vector3D(0, 1, 0)));
        });
        Assert.Equal(alone.Select(state => state.Position), both.Select(state => state.Position));
    }

    [Theory]
    [InlineData(4)]
    [InlineData(12)]
    [InlineData(25)]
    public void The_clients_reports_count_again_once_it_has_seen_the_push(uint roundTrip)
    {
        List<CharacterState> truth = Truth(s_push);
        Dictionary<uint, Vector3D> moved = truth.ToDictionary(state => state.Frame, state => state.Position);
        PlayerMovement movement = Movement();
        movement.KnockBack(Pushed, s_push);
        uint seen = Pushed + roundTrip;
        List<CharacterState> states = ScriptedClient.Deliver(movement, frame => new ScriptedFrame(frame <= seen || !moved.TryGetValue(frame - 1, out Vector3D at) ? s_spawn : at),
            ScriptedClient.InOrder(Start + 3, Last), packet =>
            {
                if (packet == seen)
                {
                    movement.AnswerPush(Pushed, packet);
                }
            });

        Assert.Equal(0, movement.Reseeds);
        Assert.All(states, state => Assert.InRange(Distance(state.Position, moved[state.Frame]), 0, PlayerMovement.PositionTolerance));
        Assert.DoesNotContain(states, state => state.Knockback is { Followed: true });
    }

    [Fact]
    public void A_client_that_never_shows_the_push_is_believed_again_after_a_second_at_most()
    {
        List<CharacterState> truth = Truth(s_push);
        PlayerMovement movement = Movement();
        movement.KnockBack(Pushed, s_push);
        List<CharacterState> states = ScriptedClient.Deliver(movement, _ => new ScriptedFrame(s_spawn), ScriptedClient.InOrder(Start + 3, Last));

        // Until then the simulation alone moves the body, so the wait gives the client nothing: only before the push does
        // the body close in on its reports, which are a little off where it stands.
        Assert.All(states.Where(state => state.Frame < Pushed + 30), state => Assert.InRange(Distance(truth.Single(other => other.Frame == state.Frame).Position, state.Position), 0, 1));
        Assert.All(states.Where(state => state.Frame >= Pushed + 30), state => Assert.InRange(Distance(state.Position, s_spawn), 0, PlayerMovement.PositionTolerance));
        Assert.Equal(1, movement.Reseeds);
    }

    [Fact]
    public void A_client_that_plays_the_push_late_is_followed_only_until_its_own_is_over()
    {
        const uint Late = 12;
        List<CharacterState> truth = Truth(s_push);
        Dictionary<uint, Vector3D> moved = truth.ToDictionary(state => state.Frame, state => state.Position);
        uint over = truth.Last(state => state.Knockback is { Running: true }).Frame;
        PlayerMovement movement = Movement();
        movement.KnockBack(Pushed, s_push);
        List<CharacterState> states = ScriptedClient.Deliver(movement, frame => new ScriptedFrame(moved.GetValueOrDefault(frame - 1 - Late, s_spawn)),
            ScriptedClient.InOrder(Start + 3, Last), packet =>
            {
                if (packet == Pushed + Late)
                {
                    movement.AnswerPush(Pushed, packet);
                }
            });

        // It ends where the client does, and the client's last ticks of the push are the only ones that cost corrections of their own.
        Assert.InRange(Distance(states[^1].Position, moved[Last - Late]), 0, PlayerMovement.PositionTolerance);
        Assert.InRange(movement.Reseeds, 1, (int)Late + 2);
        Assert.True(movement.LastReseed!.Value.Frame <= over + Late + 2);
    }

    [Fact]
    public void A_client_too_far_from_the_body_is_believed_at_once()
    {
        PlayerMovement movement = Movement();
        movement.KnockBack(Pushed, s_push);
        Vector3D far = s_spawn with { Y = 5000 };
        List<CharacterState> states = ScriptedClient.Deliver(movement, frame => new ScriptedFrame(frame <= Pushed + 5 ? s_spawn : far), ScriptedClient.InOrder(Start + 3, Pushed + 25));
        Assert.All(states.Where(state => state.Frame >= Pushed + 5), state => Assert.InRange(Distance(state.Position, far), 0, PlayerMovement.PositionTolerance));
    }

    [Fact]
    public void A_push_on_a_tick_that_has_run_runs_it_again()
    {
        List<CharacterState> truth = Truth(s_push);
        PlayerMovement movement = Movement(double.PositiveInfinity);
        List<CharacterState> states = ScriptedClient.Deliver(movement, _ => new ScriptedFrame(s_spawn), ScriptedClient.InOrder(Start + 3, Last), packet =>
        {
            if (packet == Pushed + 12)
            {
                movement.KnockBack(Pushed, s_push);
            }
        });
        Assert.Equal(truth.Select(state => state.Position), states.Select(state => state.Position));
    }

    [Fact]
    public void A_push_over_an_edge_ends_in_the_heavy_landing_of_the_fall()
    {
        CollisionWorld ledge = ScriptedClient.World((new Vector3D(-1000, 0, -10), new Vector3(1010, 1000, 10)), (new Vector3D(0, 0, -1510), new Vector3(6000, 6000, 10)));
        PlayerMovement movement = new(TestGameData.Data, TestGameData.Dam, Start, s_spawn, 0, ledge, double.PositiveInfinity);
        movement.KnockBack(Pushed, new Push(ForceMagnitude.VeryHeavy, new Vector3D(1, 0, 0)));
        List<CharacterState> states = ScriptedClient.Deliver(movement, _ => new ScriptedFrame(s_spawn), ScriptedClient.InOrder(Start + 3, Last + 100));

        Assert.Contains(states, state => state is { Knockback.Running: true, Body.Airborne: true });
        Assert.Contains(states, state => state.Landing is not null);
        ObservedNodes.AllHaveValues(states);
        Assert.Equal((null, null), (states[^1].Nodes.Knockback, states[^1].Nodes.HeavyLanding));
    }

    [Fact]
    public void A_throw_launches_the_character_which_falls_until_it_lands()
    {
        List<CharacterState> states = Truth(Push.Throw(new Vector3D(500, 0, 500)), frame => new ScriptedFrame(s_spawn, Buttons: frame > Pushed ? Everything : MovementButtons.None));
        CharacterState[] running = [.. states.Where(state => state.Knockback is { Running: true })];
        Assert.Equal(Pushed, running[0].Frame);

        // It leaves at the throw's speed, still near the ground on its second tick too, and falls from then on.
        Assert.Equal([500, 500], running.Take(2).Select(state => Math.Round(state.Velocity.X, 6)));
        Assert.Equal([500, 500, 434.533333], running.Take(3).Select(state => Math.Round(state.Velocity.Z, 6)));
        double start = states.Last(state => state.Frame < Pushed).Position.Z;
        Assert.InRange(running.Max(state => state.Position.Z) - start, 85, 92);
        Assert.InRange(running.Length, 15, 19);
        Assert.InRange(running[^1].Position.X, 240, 320);
        Assert.All(running, state => Assert.Equal((CharacterStance.InAir, false), (state.Stance, state.Body!.Value.Jumping)));
        ObservedNodes.AllHaveValues(states);
        Assert.Null(states[^1].Nodes.Knockback);
    }

    [Fact]
    public void A_long_fall_after_a_throw_is_an_ordinary_one_after_a_second()
    {
        CollisionWorld pillar = ScriptedClient.World((new Vector3D(-90, 0, -10), new Vector3(100, 100, 10)), (new Vector3D(0, 0, -3010), new Vector3(6000, 6000, 10)));
        PlayerMovement movement = new(TestGameData.Data, TestGameData.Dam, Start, s_spawn, 0, pillar, double.PositiveInfinity);
        movement.KnockBack(Pushed, Push.Throw(new Vector3D(500, 0, 500)));
        List<CharacterState> states = ScriptedClient.Deliver(movement, _ => new ScriptedFrame(s_spawn), ScriptedClient.InOrder(Start + 3, Last + 100));

        CharacterState[] running = [.. states.Where(state => state.Knockback is { Running: true })];
        Assert.Equal(31, running.Length);
        Assert.True(states.Single(state => state.Frame == running[^1].Frame + 5).Body!.Value.Airborne);
        Assert.Contains(states, state => state.Landing is not null);
        ObservedNodes.AllHaveValues(states);
    }

    private static PlayerMovement Movement(double tolerance = PlayerMovement.PositionTolerance) =>
        new(TestGameData.Data, TestGameData.Dam, Start, s_spawn, 0, s_floor, tolerance);

    // How a push moves a character by the simulation alone.
    private static List<CharacterState> Truth(Push push, Func<uint, ScriptedFrame>? script = null, Action<PlayerMovement>? also = null)
    {
        PlayerMovement movement = Movement(double.PositiveInfinity);
        movement.KnockBack(Pushed, push);
        also?.Invoke(movement);
        return ScriptedClient.Deliver(movement, script ?? (static _ => new ScriptedFrame(s_spawn)), ScriptedClient.InOrder(Start + 3, Last));
    }

    private static double Distance(Vector3D one, Vector3D other) => Math.Sqrt(Math.Pow(one.X - other.X, 2) + Math.Pow(one.Y - other.Y, 2) + Math.Pow(one.Z - other.Z, 2));
}
