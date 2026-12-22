using System.Numerics;
using Ares.Common.Maps;
using Ares.Raid.Tests.World.Collision;
using Ares.Raid.World.Collision;
using Ares.Raid.World.Movement;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Collision;
using Ares.Structs.Game.Movement;

namespace Ares.Raid.Tests.World.Movement;

/// <summary>What each movement skill changes, next to the same input of a character without it.</summary>
public sealed class MovementSkillsTests
{
    private const uint Start = 100;
    private const sbyte Ahead = 126;
    private const double SpeedPrecision = 0.5;

    private static readonly CollisionWorld s_floor = ScriptedClient.World((new Vector3D(0, 0, -10), new Vector3(20000, 20000, 10)));

    [Fact]
    public void The_crouch_skill_speeds_up_crouched_running()
    {
        Assert.Equal(GroundMovementParameters.Crouched.MaximumSpeed, Crouched(MovementSkills.None), SpeedPrecision);
        Assert.Equal(GroundMovementParameters.Crouched.MaximumSpeed * 1.15, Crouched(MovementSkills.None with { CrouchSpeedMultiplier = 1.15 }), SpeedPrecision);
        return;

        static double Crouched(MovementSkills skills) =>
            Speed(Run(Character(skills), Start + 60, _ => new ScriptedFrame(default, Ahead, Buttons: MovementButtons.Crouch))[Start + 59]);
    }

    [Theory]
    [InlineData(false, 1.0, true, 1f, 200.0, false)]
    [InlineData(true, 1.0, true, 1f, 650 * 0.525, true)]
    [InlineData(true, 1.0, false, 1f, 200.0, false)]
    [InlineData(false, 1.4, false, 1f, 280.0, false)]
    [InlineData(true, 1.4, true, 1f, 650 * 0.525 * 1.4, true)]
    // The slowdown of the load lowers the walk a sprint has to be faster than, too.
    [InlineData(false, 1.0, true, 0.75f, 150.0, false)]
    [InlineData(false, 1.1, true, 0.75f, 165.0, true)]
    [InlineData(false, 1.1, false, 0.75f, 165.0, false)]
    public void The_weight_skills_let_a_super_heavy_character_sprint_and_walk_faster(bool sprinting, double multiplier, bool sprintHeld, float slowdown, double speed,
        bool sprints)
    {
        PlayerMovement movement = Character(MovementSkills.None with { EncumberedSprinting = sprinting, EncumberedMoveSpeedMultiplier = multiplier });
        movement.SetLoad(Start + 1, new CarriedMovement(CarriedLoad.SuperHeavy, slowdown));
        CharacterState state = Run(movement, Start + 60,
            _ => new ScriptedFrame(default, Ahead, Buttons: sprintHeld ? MovementButtons.Sprint : MovementButtons.None))[Start + 59];
        Assert.Equal(speed, Speed(state), SpeedPrecision);
        Assert.Equal(sprints, state.Locomotion == LocoMode.Sprinting);
        // Only a real sprint keeps the held item from being used right after it.
        Assert.Equal(sprints, state.GroundNode.SprintTimer > 0);
    }

    [Fact]
    public void The_weight_skills_leave_a_character_below_the_super_heavy_load_alone()
    {
        MovementSkills skilled = MovementSkills.None with { EncumberedSprinting = true, EncumberedMoveSpeedMultiplier = 1.4 };
        foreach (CarriedMovement load in (CarriedMovement[])[CarriedMovement.None, new CarriedMovement(CarriedLoad.OverEncumbered, 0.8f)])
        {
            Assert.Equal(Positions(MovementSkills.None, load), Positions(skilled, load));
        }

        return;

        static IEnumerable<Vector3D> Positions(MovementSkills skills, CarriedMovement load)
        {
            PlayerMovement movement = Character(skills);
            movement.SetLoad(Start + 1, load);
            return [.. Run(movement, Start + 60, _ => new ScriptedFrame(default, Ahead, Buttons: MovementButtons.Sprint)).Values.Select(state => state.Position)];
        }
    }

    [Fact]
    public void The_sprint_skill_keeps_the_burst_up_for_longer()
    {
        const double Bonus = 2.5;
        double burst = TestGameData.Data.Movement.SprintBurstCurve[^1].Time;
        uint plainEnd = Start + (uint)((burst + 0.5) * 30);
        uint skilledEnd = Start + (uint)((burst + Bonus + 0.5) * 30);
        Dictionary<uint, CharacterState> plain = Sprint(MovementSkills.None);
        Dictionary<uint, CharacterState> skilled = Sprint(MovementSkills.None with { SprintBurstSeconds = Bonus });

        Assert.Equal(SprintMovementParameters.Unarmed.BaseSpeed, Speed(plain[plainEnd]), SpeedPrecision);
        Assert.True(Speed(skilled[plainEnd]) > SprintMovementParameters.Unarmed.BaseSpeed + SpeedPrecision);
        Assert.Equal(SprintMovementParameters.Unarmed.BaseSpeed, Speed(skilled[skilledEnd]), SpeedPrecision);
        return;

        Dictionary<uint, CharacterState> Sprint(MovementSkills skills) =>
            Run(Character(skills), skilledEnd + 2, _ => new ScriptedFrame(default, Ahead, Buttons: MovementButtons.Sprint));
    }

    [Theory]
    [InlineData(15, true)]
    [InlineData(0, false)]
    public void The_slide_skill_slows_a_slide_down_a_slope_less_and_changes_nothing_on_level_ground(double degrees, bool further)
    {
        // Friction builds up a slowdown that takes away from what the slope adds; level ground adds nothing.
        const uint Slide = Start + 45;
        double plain = Travelled(MovementSkills.None);
        double skilled = Travelled(MovementSkills.None with { SlideFrictionMultiplier = 0.75 });
        Assert.True(further ? skilled > plain + 10 : skilled.Equals(plain), $"{skilled} against {plain}");
        return;

        double Travelled(MovementSkills skills)
        {
            Dictionary<uint, CharacterState> states = Run(Character(skills, Slope(degrees)), Slide + 91, frame => new ScriptedFrame(default, Ahead,
                Buttons: frame < Slide ? MovementButtons.Sprint : MovementButtons.Sprint | MovementButtons.Crouch));
            Vector3D[] slide = [.. states.Values.Where(state => state.Slide is not null).Select(state => state.Position)];
            Assert.True(slide.Length >= 30, $"{slide.Length} ticks");
            return slide[^1].X - slide[0].X;
        }
    }

    [Fact]
    public void The_climb_skill_plays_vaults_faster_and_climbs_ladders_faster_but_not_sprinting()
    {
        const uint Vault = Start + 12;
        const double Multiplier = 1.15;
        MovementSkills skilled = MovementSkills.None with { ClimbSpeedMultiplier = Multiplier };
        CollisionWorld wall = ScriptedClient.World((new Vector3D(0, 0, -10), new Vector3(4000, 4000, 10)), (new Vector3D(100, 0, 57.5), new Vector3(10, 500, 57.5f)));
        Vector3D before = new(-100, 0, 0);
        int plain = VaultTicks(MovementSkills.None);
        int faster = VaultTicks(skilled);
        Assert.InRange(faster, 1, plain - 1);
        Assert.Equal(plain / Multiplier, faster, 1.5);

        int ladder = Enumerable.Range(0, TestGameData.Dam.Ladders.Length).MaxBy(index => LadderLine.From(TestGameData.Dam.Ladders[index]).Height);
        Vector3D foot = LadderLine.From(TestGameData.Dam.Ladders[ladder]).Origin;
        CollisionWorld ground = ScriptedClient.World((foot with { Z = foot.Z - 10 }, new Vector3(600, 600, 10)));
        Assert.Equal(LadderParameters.ClimbUpSpeed, ClimbSpeed(MovementSkills.None, MovementButtons.None), SpeedPrecision);
        Assert.Equal(LadderParameters.ClimbUpSpeed * Multiplier, ClimbSpeed(skilled, MovementButtons.None), SpeedPrecision);
        Assert.Equal(LadderParameters.SprintUpSpeed, ClimbSpeed(skilled, MovementButtons.Sprint), SpeedPrecision);
        return;

        int VaultTicks(MovementSkills skills) => Run(Character(skills, wall, before), Vault + 70, frame => new ScriptedFrame(before, frame <= Vault ? Ahead : (sbyte)0,
            Claims: frame == Vault ? 1UL << VaultParameters.RequestBit : 0)).Values.Count(state => state.Vault is not null);

        double ClimbSpeed(MovementSkills skills, MovementButtons buttons)
        {
            PlayerMovement movement = Character(skills, ground, foot);
            movement.Climb(Start + 3, ladder, topEntry: false);
            return Run(movement, Start + 60, frame => new ScriptedFrame(foot, frame < Start + 40 ? (sbyte)0 : Ahead, Buttons: buttons))[Start + 59].Velocity.Z;
        }
    }

    [Fact]
    public void The_roll_skill_changes_the_ordinary_roll_but_neither_the_sprint_roll_nor_the_exhausted_one()
    {
        const uint Roll = Start + 20;
        MovementSkills skilled = MovementSkills.None with { QuickRoll = true };
        Assert.Equal(DodgeRollKind.Standard, Kind(MovementSkills.None, MovementButtons.None, exhausted: false));
        Assert.Equal(DodgeRollKind.Ninja, Kind(skilled, MovementButtons.None, exhausted: false));
        Assert.Equal(DodgeRollKind.Sprint, Kind(skilled, MovementButtons.Sprint, exhausted: false));
        Assert.Equal(DodgeRollKind.Exhausted, Kind(skilled, MovementButtons.None, exhausted: true));
        return;

        static DodgeRollKind Kind(MovementSkills skills, MovementButtons held, bool exhausted) => Run(Character(skills, exhausted: exhausted), Roll + 2,
            frame => new ScriptedFrame(default, Ahead, Buttons: frame == Roll ? held | MovementButtons.DodgeRoll : held))[Roll].Roll!.Value.Kind;
    }

    [Fact]
    public void The_downed_skill_speeds_up_the_crawl()
    {
        MovementSkills skilled = MovementSkills.None with { CrawlSpeedMultiplier = MovementSkills.None.CrawlSpeedMultiplier * 1.5 };
        double plain = Crawled(MovementSkills.None);
        Assert.True(plain > 0);
        Assert.Equal(plain * 1.5, Crawled(skilled), plain * 0.05);
        return;

        static double Crawled(MovementSkills skills)
        {
            PlayerMovement movement = Character(skills);
            movement.SetVitals(Start + 5, new VitalInput(VitalStatus.Downed));
            Dictionary<uint, CharacterState> states = Run(movement, Start + 200, _ => new ScriptedFrame(default, Ahead));
            return states[Start + 199].Position.X - states[Start + 120].Position.X;
        }
    }

    [Theory]
    [InlineData(0, false)]
    [InlineData(150, true)]
    public void The_landing_skill_rolls_out_of_falls_too_high_for_others(double addend, bool rolls)
    {
        const double Height = 1050;
        uint press = (uint)(Math.Sqrt(2 * Height / AirMovementParameters.FallAcceleration) * 30) - 5;
        CharacterState landed = Land(MovementSkills.None with { RecoveryRollHeightAddend = addend }, Height, press);
        Assert.InRange(landed.Landing!.Value.FallHeight, HeavyLandingParameters.RecoveryRollMaximumHeight, HeavyLandingParameters.RecoveryRollMaximumHeight + 150);
        Assert.Equal(rolls, landed.Landing.Value.Recovery);
    }

    [Fact]
    public void The_recovery_skill_shortens_a_heavy_landing_over_the_same_distance_but_not_a_recovery_roll()
    {
        MovementSkills skilled = MovementSkills.None with { FastLandingRecovery = true };
        HeavyLandingState plain = Land(MovementSkills.None, 900, null).Landing!.Value;
        HeavyLandingState faster = Land(skilled, 900, null).Landing!.Value;
        Assert.Equal(plain.Clip, faster.Clip);
        Assert.Equal((1, HeavyLandingParameters.FastRecoverySpeed), (plain.PlaySpeed, faster.PlaySpeed));

        int ordinary = HeavyLandingMovement.Duration(plain.Clip);
        int shorter = HeavyLandingMovement.Duration(faster.Clip, faster.PlaySpeed);
        Assert.Equal((int)Math.Ceiling(ordinary / HeavyLandingParameters.FastRecoverySpeed), shorter, 1.0);
        Assert.Equal(1, (faster with { Recovery = true }).PlaySpeed);
        Assert.Equal(1, (faster with { Fatal = true }).PlaySpeed);

        // Halfway through a moving animation the faster one is as far as the ordinary one is a quarter later.
        HeavyLandingClip moving = TestGameData.Data.Movement.HeavyLandingLevels.Select(level => level.Forward).OfType<HeavyLandingClip>().First(clip => clip.Root.Count > 20);
        Assert.Equal(Travelled(moving, fast: false, ticks: 10), Travelled(moving, fast: true, ticks: 8), 0.01);
        return;

        static double Travelled(HeavyLandingClip clip, bool fast, int ticks)
        {
            HeavyLandingState state = new(0, clip, 0, Recovery: false) { FastRecovery = fast };
            double travelled = 0;
            for (int tick = 0; tick < ticks; tick++)
            {
                HeavyLandingStep step = HeavyLandingMovement.Step(state, default, onGround: true, 0, 1.0 / 30);
                (state, travelled) = (step.State, travelled + (step.Velocity.X / 30));
            }

            return travelled;
        }
    }

    // A floor through the origin that goes down ahead by this angle.
    private static CollisionWorld Slope(double degrees)
    {
        const double Thickness = 10;
        double radians = degrees * Math.PI / 180;
        MapCollisionBuilder builder = SyntheticMaps.Builder();
        CollisionBody floor = SyntheticMaps.Body("slope", boxes: [SyntheticMaps.Box(new Vector3(40000, 4000, (float)Thickness))]) with { TraceFlag = CollisionTraceFlag.SimpleAsComplex };
        builder.AddPlacement(builder.AddBody(floor), builder.AddCell("/Game/Cell", []),
            SyntheticMaps.At(-Thickness * Math.Sin(radians), 0, -Thickness * Math.Cos(radians), SyntheticMaps.Rotation(degrees, 0, 1, 0)), PlacementFlags.BlocksPawn);
        return new CollisionWorld(builder.Build());
    }

    // Lets a character fall from this height and returns its state on the landing's first tick.
    private static CharacterState Land(MovementSkills skills, double height, uint? press)
    {
        CharacterSimulation simulation = CharacterSimulation.From(TestGameData.Data, new CharacterState(0, new Vector3D(0, 0, height), false), s_floor, skills);
        for (uint frame = 1; frame < 200; frame++)
        {
            MovementButtons buttons = frame == press ? MovementButtons.DodgeRoll : MovementButtons.None;
            CharacterState state = simulation.StepOnGround(new CharacterInput(frame, 0), new MovementInput(frame, 0, 0, buttons), 0, 1.0 / 30, GroundMovementParameters.Unarmed,
                steerAboveMaximum: true, fixBrakingOvershoot: true);
            if (state.Landing is not null)
            {
                return state;
            }
        }

        throw new InvalidOperationException("The character never landed");
    }

    private static PlayerMovement Character(MovementSkills skills, CollisionWorld? world = null, Vector3D position = default, bool exhausted = false)
    {
        StaminaState stamina = StaminaState.Full(StaminaProfile.Default) with { Exhausted = exhausted };
        CharacterState state = new(0, position, false) { Stamina = exhausted ? stamina with { Stamina = 3 } : stamina };
        return PlayerMovement.From(TestGameData.Data, TestGameData.Dam, Start, state, 0, world ?? s_floor, double.PositiveInfinity, skills);
    }

    private static Dictionary<uint, CharacterState> Run(PlayerMovement movement, uint last, Func<uint, ScriptedFrame> script) =>
        ScriptedClient.Deliver(movement, script, ScriptedClient.InOrder(movement.Frame + 3, last)).ToDictionary(state => state.Frame);

    private static double Speed(CharacterState state) => Math.Sqrt((state.Velocity.X * state.Velocity.X) + (state.Velocity.Y * state.Velocity.Y));
}
