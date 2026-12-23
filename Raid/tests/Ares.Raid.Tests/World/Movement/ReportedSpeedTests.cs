using System.Numerics;
using Ares.Raid.World.Actors;
using Ares.Raid.World.Collision;
using Ares.Raid.World.Movement;
using Ares.Structs.Core.Assets;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Movement;
using Ares.Structs.Game.World;

namespace Ares.Raid.Tests.World.Movement;

public sealed class ReportedSpeedTests
{
    private const uint Start = 100;
    private const uint Last = Start + 75;

    // The tick of the crouch or roll press in the scripts that have one.
    private const uint Press = Start + 40;
    private const double Step = 0.76;
    private const double Reach = 600;

    // How far a followed speed can be off along an axis: half a grid step per tick.
    private const double Rounding = Step / 2 / PawnBlackboard.TickSeconds;

    /// <summary>What the client's character does in a scripted run.</summary>
    public enum Move
    {
        Run,
        Crouch,
        Sprint,
        Slide,
        Roll,
        Fall,
    }

    [Theory]
    // The reports show another speed: 300 and 450 units per second, and a character that brakes.
    [InlineData(420, 10, 10, 300)]
    [InlineData(320, 15, 15, 450)]
    [InlineData(450, 15, 11, 330)]
    // A greater difference takes more than one tick.
    [InlineData(500, 10, 10, 350)]
    [InlineData(100, 15, 15, 250)]
    // They show about the body's own.
    [InlineData(305, 10, 10, 305)]
    // A report that came twice, the one after it, and the first even one behind them.
    [InlineData(300, 10, 0, 300)]
    [InlineData(300, 0, 20, 300)]
    [InlineData(300, 20, 10, 300)]
    // Faster than the movement reaches, for a body below that speed and for one already above it.
    [InlineData(500, 40, 40, Reach)]
    [InlineData(700, 40, 40, 700)]
    public void A_body_takes_the_speed_of_even_reports_as_far_as_its_movement_reaches(double own, double earlier, double last, double expected)
    {
        Vector3D velocity = ReportedSpeed.Follow(new Vector3D(own, 0, -50), new Vector3D(0, 0, 0), new Vector3D(earlier, 0, 0), new Vector3D(earlier + last, 0, 0), Step, Reach);

        Assert.InRange(velocity.X, expected - Rounding - 1e-6, expected + Rounding + 1e-6);
        Assert.InRange(velocity.X, 0, Math.Max(own, Reach) + 1e-6);
        Assert.Equal(0, velocity.Y, 6);
        Assert.Equal(-50, velocity.Z);
    }

    [Fact]
    public void A_body_keeps_its_speed_where_a_report_is_missing()
    {
        Vector3D own = new(500, 0, 0);

        Assert.Equal(own, ReportedSpeed.Follow(own, null, new Vector3D(10, 0, 0), new Vector3D(20, 0, 0), Step, Reach));
        Assert.Equal(own, ReportedSpeed.Follow(own, new Vector3D(0, 0, 0), null, new Vector3D(20, 0, 0), Step, Reach));
    }

    [Theory]
    [InlineData(Move.Run)]
    [InlineData(Move.Crouch)]
    [InlineData(Move.Sprint)]
    [InlineData(Move.Slide)]
    [InlineData(Move.Roll)]
    [InlineData(Move.Fall)]
    public void Reports_of_a_faster_character_never_make_it_faster_than_its_movement_is(Move move)
    {
        // The same moves, once by themselves and once with a client that reports going two and a half times as far.
        Dictionary<uint, CharacterState> honest = Deliver(move, double.PositiveInfinity, _ => From(move), out _);
        Dictionary<uint, CharacterState> claimed = Deliver(move, PlayerMovement.PositionTolerance, frame => Reported(honest, frame, 2.5), out int reseeds);

        Assert.True(reseeds > 20, $"{reseeds} re-seeds");
        Assert.All(claimed.Values.Where(state => state.Frame > Start + 1), state => Assert.Equal(move == Move.Fall, state.Body!.Value.Airborne));
        // The fall is over before the character reaches its top speed by itself; the reports take it there sooner, but no further.
        double fastest = move == Move.Fall ? GroundMovementParameters.Unarmed.MaximumSpeed : honest.Values.Max(Speed);
        Assert.All(claimed.Values.Select(Speed), speed => Assert.InRange(speed, 0, fastest + 0.5));
    }

    [Fact]
    public void A_client_that_something_holds_back_slows_the_body_down_evenly()
    {
        Dictionary<uint, CharacterState> free = Deliver(Move.Run, double.PositiveInfinity, _ => default, out _);
        Dictionary<uint, CharacterState> held = Deliver(Move.Run, PlayerMovement.PositionTolerance, frame => Reported(free, frame, 0.6), out int reseeds);

        double[] settled = [.. held.Values.Where(state => state.Frame > Press).Select(Speed)];
        double expected = Speed(free[Last - 5]) * 0.6;
        Assert.All(settled, speed => Assert.InRange(speed, expected - 30, expected + 90));
        Assert.All(settled.Zip(settled.Skip(1)), pair => Assert.InRange(Math.Abs(pair.Second - pair.First), 0, 90));
        Assert.InRange(reseeds, 1, settled.Length);
    }

    [Theory]
    [InlineData(Move.Run, 1)]
    [InlineData(Move.Run, -1)]
    [InlineData(Move.Sprint, 1)]
    [InlineData(Move.Sprint, -1)]
    [InlineData(Move.Fall, 1)]
    [InlineData(Move.Fall, -1)]
    public void A_corrected_character_keeps_what_the_wind_does_to_its_speed(Move move, int along)
    {
        StormWind wind = new(new WindExposure([new FloatCurveKey(0, 1, CurveInterpolation.Linear, 0, 0), new FloatCurveKey(900, 1, CurveInterpolation.Linear, 0, 0)]),
            new IndoorSpaces([], []), 1);
        Vector3D push = wind.On(default, false, 0).Push;
        (sbyte forward, sbyte right) = ((sbyte)Math.Round(126 * along * push.X), (sbyte)Math.Round(126 * along * push.Y));
        Dictionary<uint, CharacterState> calm = Blown(null, double.PositiveInfinity, _ => From(move), out _);
        Dictionary<uint, CharacterState> blown = Blown(wind, double.PositiveInfinity, _ => From(move), out _);

        // The client's character is in the same wind, but something pushes it slowly aside, for four of every twelve ticks.
        Dictionary<uint, CharacterState> followed = Blown(wind, PlayerMovement.PositionTolerance, frame =>
        {
            Vector3D at = Reported(blown, frame, 1);
            uint ticks = frame - Start;
            uint pushed = (ticks / 12 * 4) + Math.Min(ticks % 12, 4);
            double aside = 1.5 * pushed;
            return at with { X = at.X - (push.Y * aside), Y = at.Y + (push.X * aside) };
        }, out int reseeds);

        Assert.True(reseeds >= 3, $"{reseeds} re-seeds");
        Assert.All(followed.Values.Where(state => state.Frame > Start + 1), state => Assert.Equal(move == Move.Fall, state.Body!.Value.Airborne));
        double downwind = Downwind(blown[Last - 5]);
        Assert.True(downwind - Downwind(calm[Last - 5]) > 50, $"{downwind} against {Downwind(calm[Last - 5])}");
        Assert.All(followed.Values.Select(state => Speed(state) - Speed(blown[state.Frame])), off => Assert.InRange(off, -1.5 * Rounding, 1.5 * Rounding));
        // On the ground the wind changes the top speed; in the air it only pushes.
        double reach = Math.Sign(downwind) * (blown[Last - 5].ReachableSpeed!.Value - calm[Last - 5].ReachableSpeed!.Value);
        Assert.True(move == Move.Fall || reach > 50, $"{reach}");
        return;

        double Downwind(CharacterState state) => (state.Velocity.X * push.X) + (state.Velocity.Y * push.Y);

        Dictionary<uint, CharacterState> Blown(StormWind? storm, double tolerance, Func<uint, Vector3D> reported, out int corrections)
        {
            PlayerMovement movement = new(TestGameData.Data, TestGameData.Dam, Start, From(move), 0, Floor(), tolerance) { Wind = storm };
            Dictionary<uint, CharacterState> states = ScriptedClient.Deliver(movement, frame => new ScriptedFrame(reported(frame), forward, right, Buttons(move, frame)),
                ScriptedClient.InOrder(Start + 3, Last)).ToDictionary(state => state.Frame);
            corrections = movement.Reseeds;
            return states;
        }
    }

    private static Vector3D From(Move move) => new(0, 0, move == Move.Fall ? 10000 : 0);

    private static CollisionWorld Floor() => ScriptedClient.World((new Vector3D(0, 0, -10), new Vector3(20000, 20000, 10)));

    // Where a client reports its character, that goes this many times as far as the simulated one.
    private static Vector3D Reported(Dictionary<uint, CharacterState> states, uint frame, double share)
    {
        // The position reported for a frame is the one the tick before it left.
        Vector3D at = states.TryGetValue(frame - 1, out CharacterState state) ? state.Position : states[frame <= Start + 1 ? states.Keys.Min() : states.Keys.Max()].Position;
        return at with { X = at.X * share };
    }

    private static Dictionary<uint, CharacterState> Deliver(Move move, double tolerance, Func<uint, Vector3D> reported, out int reseeds)
    {
        PlayerMovement movement = PlayerMovement.From(TestGameData.Data, TestGameData.Dam, Start, new CharacterState(0, From(move), false), 0, Floor(), tolerance);
        Dictionary<uint, CharacterState> states = ScriptedClient.Deliver(movement, frame => new ScriptedFrame(reported(frame), 126, Buttons: Buttons(move, frame)),
            ScriptedClient.InOrder(Start + 3, Last)).ToDictionary(state => state.Frame);
        reseeds = movement.Reseeds;
        return states;
    }

    private static MovementButtons Buttons(Move move, uint frame) => move switch
    {
        Move.Crouch => MovementButtons.Crouch,
        Move.Sprint => MovementButtons.Sprint,
        Move.Slide => frame < Press ? MovementButtons.Sprint : MovementButtons.Sprint | MovementButtons.Crouch,
        Move.Roll => frame == Press ? MovementButtons.DodgeRoll : MovementButtons.None,
        _ => MovementButtons.None,
    };

    private static double Speed(CharacterState state) => Math.Sqrt((state.Velocity.X * state.Velocity.X) + (state.Velocity.Y * state.Velocity.Y));
}
