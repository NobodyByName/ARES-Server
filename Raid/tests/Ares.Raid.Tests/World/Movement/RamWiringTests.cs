using System.Numerics;
using Ares.Raid.World.Collision;
using Ares.Raid.World.Movement;
using Ares.Raid.World.Players;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Inventory;
using Ares.Structs.Game.Movement;
using Ares.Structs.Game.Physics;

namespace Ares.Raid.Tests.World.Movement;

/// <summary>A sprinting character that presses for a ram: when it starts, what it costs, and what becomes of the client's reports.</summary>
public sealed class RamWiringTests
{
    private const uint Start = 30;

    // Past the burst a sprint begins with.
    private const uint Press = Start + 150;
    private const uint Last = Press + 90;
    private const ulong SkillDown = 1UL << WeaponBashProtocol.SkillDownBit;

    private static readonly MovementSkills s_skilled = MovementSkills.None with { BullRush = true };
    private static readonly CollisionWorld s_floor = ScriptedClient.World((new Vector3D(0, 0, -10), new Vector3(20000, 20000, 10)));

    public RamWiringTests() => Assert.SkipWhen(TestGameData.Data.Movement.Ram is null, "This game data holds no ram.");

    [Fact]
    public void A_ram_runs_straight_on_whatever_the_player_presses_and_costs_its_stamina_once()
    {
        List<CharacterState> states = Run(Movement(), frame => Sprint(frame) with { Right = frame > Press ? (sbyte)126 : (sbyte)0 });
        CharacterState pressed = At(states, Press);
        Assert.Equal((0, false), (pressed.Ram!.Value.Ticks, pressed.Ramming));
        Assert.Equal(At(states, Press - 1).Stamina.Stamina - RamParameters.StaminaCost, pressed.Stamina.Stamina, 1.0);

        CharacterState[] ramming = [.. states.Where(state => state.Ramming)];
        Assert.Equal(Press + 1, ramming[0].Frame);
        Assert.Equal(RootMotion.LastStep(TestGameData.Data.Movement.Ram!.Clip), ramming.Length);
        Assert.All(ramming, state => Assert.Equal(0, state.Velocity.Y, 1.0));
        Assert.All(ramming, state => Assert.Equal((null, null, null, LocoMode.Sprinting), (state.ReachableSpeed, state.Slide, state.Roll, state.Locomotion)));
        Assert.All(ramming, state => Assert.Equal(TestGameData.Flags.Ramming, state.GraphFlags(TestGameData.Data) & TestGameData.Flags.Ramming));
        Assert.True(ramming[^1].Position.X - pressed.Position.X > 200, $"ran {ramming[^1].Position.X - pressed.Position.X:0} cm");

        CharacterState after = states[^1];
        Assert.Equal((null, null, 0UL), (after.Ram, after.Nodes.Ram, after.GraphFlags(TestGameData.Data) & TestGameData.Tags.AbilityRam.Mask));
        ObservedNodes.AllHaveValues(states);
    }

    [Theory]
    [InlineData(false, true, false)]
    [InlineData(true, false, false)]
    [InlineData(true, true, true)]
    public void Only_a_character_with_the_skill_rams_and_only_out_of_a_sprint(bool skilled, bool sprints, bool rams)
    {
        List<CharacterState> states = Run(Movement(skilled ? s_skilled : MovementSkills.None), frame => Sprint(frame) with { Buttons = sprints ? MovementButtons.Sprint : MovementButtons.None });
        Assert.Equal(rams, states.Exists(state => state.Ramming));
    }

    [Theory]
    [InlineData(CarriedObject.None)]
    [InlineData(CarriedObject.Held)]
    [InlineData(CarriedObject.HeldVaulting)]
    public void A_character_with_a_weapon_or_an_object_in_its_hands_does_not_ram(CarriedObject carried)
    {
        PlayerMovement movement = Movement();
        // The object is there only as they press, so that they still sprint.
        movement.SetLoad(Press, CarriedMovement.None with { Object = carried });
        InputHistory history = new();
        for (uint packet = Start + 3; packet <= Press + 5; packet++)
        {
            history.Read(ScriptedClient.Payload(Sprint, packet));
            while (movement.Frame + 1 < packet)
            {
                Assert.Null(movement.Advance(history, armed: carried == CarriedObject.None).Ram);
            }
        }
    }

    [Fact]
    public void What_a_ram_hits_is_found_once_and_ends_it_in_a_reaction()
    {
        int hits = 0;
        List<CharacterState> states = Run(Movement(targets: sweep => sweep.Feet.X > 0 && ++hits > 0 ? new RamImpact(null, 7, sweep.To, sweep.Heading) : null), Sprint);
        Assert.Equal(1, hits);
        CharacterState hit = states.First(state => state.Ram?.Impact is not null);
        Assert.Equal((RamReaction.Success, 7UL), (hit.Ram!.Value.Reaction, hit.Ram!.Value.Impact!.Value.Player));
        Assert.Equal(1 + RootMotion.LastStep(TestGameData.Data.Movement.Ram!.Reactions[(int)RamReaction.Success]), states.Count(state => state is { Ramming: true }));
        Assert.Null(states[^1].Ram);
        ObservedNodes.AllHaveValues(states);
    }

    [Fact]
    public void A_wall_ends_a_ram_in_a_stumble()
    {
        double stood = At(Run(Movement(), Sprint), Press).Position.X;
        CollisionWorld wall = ScriptedClient.World((new Vector3D(0, 0, -10), new Vector3(20000, 20000, 10)), (new Vector3D(stood + 250, 0, 300), new Vector3(50, 2000, 300)));
        List<CharacterState> states = Run(Movement(world: wall), Sprint);
        Assert.Contains(states, state => state.Ram is { Reaction: RamReaction.FailSmall });
        Assert.All(states, state => Assert.True(state.Position.X < stood + 200));
        ObservedNodes.AllHaveValues(states);
    }

    [Fact]
    public void A_push_ends_a_ram()
    {
        Assert.SkipWhen(TestGameData.Data.Movement.KnockbackLevels.IsEmpty, "This game data holds no knockbacks.");
        PlayerMovement movement = Movement();
        movement.KnockBack(Press + 5, new Push(ForceMagnitude.Medium, new Vector3D(0, 1, 0)));
        List<CharacterState> states = Run(movement, Sprint);
        Assert.True(At(states, Press + 4).Ramming);
        Assert.Equal((true, null), (At(states, Press + 5).Pushed, At(states, Press + 5).Ram));
        ObservedNodes.AllHaveValues(states);
    }

    [Fact]
    public void A_client_that_runs_into_someone_the_raid_did_not_see_is_followed_and_counts_once()
    {
        // The client's ram stops early in the reaction; the raid's own finds nobody, and takes it from the client that it stands.
        List<CharacterState> client = Run(Movement(targets: static sweep => new RamImpact(null, 7, sweep.To, sweep.Heading)), Sprint);
        Dictionary<uint, Vector3D> moved = client.ToDictionary(state => state.Frame, state => state.Position);
        PlayerMovement movement = Movement(tolerance: PlayerMovement.PositionTolerance);
        List<CharacterState> states = Run(movement, frame => Sprint(frame) with { Position = moved.GetValueOrDefault(frame - 1) });
        Assert.Contains(states, state => state is { Ramming: true, Ram: { Followed: true, Reaction: RamReaction.Success } });
        Assert.All(states, state => Assert.Null(state.Ram?.Impact));
        Assert.Equal(client.Count(state => state.Ramming), states.Count(state => state.Ramming));
        ObservedNodes.AllHaveValues(states);
        Assert.All(states, state => Assert.InRange(Math.Abs(state.Position.X - moved[state.Frame].X), 0, PlayerMovement.PositionTolerance));
        Assert.InRange(movement.Reseeds, 1, 2);
    }

    [Fact]
    public void A_ram_is_no_move_too_fast_for_a_character()
    {
        CharacterState ramming = Run(Movement(), Sprint).First(state => state.Ramming);
        MoveLimit limit = MoveLimit.Of(MoveLimit.KindOf(ramming, MoveKind.OnFoot));
        double fastest = Enumerable.Range(1, RootMotion.LastStep(TestGameData.Data.Movement.Ram!.Clip))
            .Max(step => RamMovement.Velocity(TestGameData.Data.Movement.Ram!, ramming.Ram!.Value with { Ticks = step }, PawnBlackboard.TickSeconds).X);
        Assert.InRange(fastest, RamParameters.LeastSpeed, limit.Along);
        Assert.InRange(fastest * PawnBlackboard.TickSeconds, 0, limit.AlongStep);
    }

    private static ScriptedFrame Sprint(uint frame) => new(default, 126, Buttons: MovementButtons.Sprint, WeaponFlags: frame == Press ? SkillDown : 0);

    private static PlayerMovement Movement(MovementSkills? skills = null, CollisionWorld? world = null, Func<RamSweep, RamImpact?>? targets = null, double tolerance = double.PositiveInfinity) =>
        new(TestGameData.Data, TestGameData.Dam, Start, default, 0, world ?? s_floor, tolerance, skills: skills ?? s_skilled) { RamTargets = targets };

    private static List<CharacterState> Run(PlayerMovement movement, Func<uint, ScriptedFrame> script) => ScriptedClient.Deliver(movement, script, ScriptedClient.InOrder(Start + 3, Last));

    private static CharacterState At(List<CharacterState> states, uint frame) => states.Single(state => state.Frame == frame);
}
