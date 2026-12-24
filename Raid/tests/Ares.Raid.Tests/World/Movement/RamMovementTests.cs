using Ares.Raid.World.Movement;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Movement;

namespace Ares.Raid.Tests.World.Movement;

/// <summary>How far a ram moves the character, what it looks for ahead, and what ends it.</summary>
public sealed class RamMovementTests
{
    private const double Tick = 1.0 / 30;

    // Its own animation covers 10 cm a frame for half a second, played twice as far; a reaction 3 cm a frame for ten frames.
    private static readonly RamSequence s_sequence = new(600, 300, 0.2, Clip("Ram", 15, 10), [Clip("Success", 10, 3), Clip("FailSmall", 10, 3), Clip("FailBig", 10, 3)]);

    [Fact]
    public void A_ram_that_hits_nothing_plays_its_animation_out_along_its_heading()
    {
        List<(RamState Ram, Vector3D Velocity)> steps = Run(new Vector3D(0, 500, 0), _ => null);
        Assert.Equal(15, steps.Count);
        Assert.All(steps, step =>
        {
            Assert.Equal(0, step.Velocity.X, 0.01);
            Assert.Equal(600, step.Velocity.Y, 0.01);
            Assert.Null(step.Ram.Reaction);
        });

        // The tick after the last step starts the blend, and nothing moves it any more.
        (RamState after, Vector3D velocity) = RamMovement.Step(s_sequence, steps[^1].Ram, default, default, againstWall: true, _ => Impact(), Tick);
        Assert.Equal((16, null, default(Vector3D)), (after.Ticks, after.Reaction, velocity));
    }

    [Fact]
    public void The_first_hit_starts_the_reaction_which_takes_over_during_its_blend_and_ends_the_ram()
    {
        int looks = 0;
        List<(RamState Ram, Vector3D Velocity)> steps = Run(new Vector3D(500, 0, 0), _ => ++looks == 4 ? Impact() : null);

        // The tick of the hit still moves like the ones before it; ten steps of the reaction follow.
        Assert.Equal((4, 14), (looks, steps.Count));
        Assert.Equal((RamReaction.Success, 0, Impact()), (steps[3].Ram.Reaction, steps[3].Ram.ReactionTicks, steps[3].Ram.Impact!.Value));
        Assert.Equal(600, steps[3].Velocity.X, 0.01);
        Assert.Equal(600 - (510 / 6.0), steps[4].Velocity.X, 0.01);
        Assert.Equal(90, steps[9].Velocity.X, 0.01);
        Assert.Equal(90, steps[13].Velocity.X, 0.01);
    }

    [Theory]
    [InlineData(100, false, RamReaction.FailSmall)]
    [InlineData(100, true, RamReaction.FailSmall)]
    [InlineData(39, false, RamReaction.FailBig)]
    public void A_wall_stops_the_ram_and_a_tired_character_falls_harder(double stamina, bool bursting, RamReaction reaction)
    {
        RamState ram = RamMovement.Begin(s_sequence, new Vector3D(500, 0, 0), 7, stamina, bursting);
        Assert.Equal((stamina < 40 || bursting, stamina < 40, 7U, 6), (ram.Weak, ram.Exhausting, ram.StartFrame, ram.BlendTicks));
        (RamState hit, Vector3D velocity) = RamMovement.Step(s_sequence, ram, default, new Vector3D(500, 0, 0), againstWall: true, null, Tick);
        Assert.Equal((reaction, null, default(Vector3D)), (hit.Reaction, hit.Impact, velocity));

        // Only the first tick at the wall stands still.
        Assert.True(RamMovement.Step(s_sequence, hit, default, default, againstWall: true, null, Tick).Velocity.X > 0);
    }

    [Fact]
    public void Who_stands_in_front_of_a_wall_is_hit_before_the_wall() =>
        Assert.Equal(RamReaction.Success, RamMovement.Step(s_sequence, RamMovement.Begin(s_sequence, new Vector3D(500, 0, 0), 1, 100, false), default,
            new Vector3D(500, 0, 0), againstWall: true, _ => Impact(), Tick).Ram.Reaction);

    [Theory]
    [InlineData(324, false)]
    [InlineData(326, true)]
    public void A_ram_needs_speed(double speed, bool fast) => Assert.Equal(fast, RamMovement.FastEnough(new Vector3D(0, speed, 900)));

    [Fact]
    public void A_ram_looks_ahead_further_the_faster_it_goes_but_hits_only_close_by()
    {
        RamSweep sweep = new(new Vector3D(10, 20, 5), new Vector3D(1, 0, 0), 600, Tick);
        Assert.Equal((40.0, 20.0, sweep.Centre.Z), (sweep.From.X, sweep.From.Y, sweep.From.Z));
        Assert.Equal(40 + (600 * 0.12), sweep.To.X, 1e-9);
        Assert.True(sweep.Reaches(new Vector3D(10 + 30 + 39, 20, 500)));
        Assert.False(sweep.Reaches(new Vector3D(10 + 30 + 41, 20, 5)));
        // Two ticks at 900 cm/s are 60 cm.
        Assert.True((sweep with { Speed = 900 }).Reaches(new Vector3D(10 + 30 + 59, 20, 5)));
    }

    [Fact]
    public void What_is_hit_off_centre_is_pushed_aside()
    {
        RamSweep sweep = new(default, new Vector3D(1, 0, 0), 600, Tick);
        Assert.Equal(new Vector3D(1, 0, 0), sweep.Push(new Vector3D(-1, 0, 0)));
        Vector3D aside = sweep.Push(new Vector3D(0, -1, 0));
        Assert.Equal(Math.Sqrt(0.5), aside.X, 1e-9);
        Assert.Equal((aside.X, 0), (aside.Y, aside.Z));
        // Touched from behind, no direction is left between the two.
        Assert.Equal(sweep.Heading, sweep.Push(new Vector3D(1, 0, 0)));
    }

    private static List<(RamState Ram, Vector3D Velocity)> Run(Vector3D velocity, Func<RamSweep, RamImpact?> hits)
    {
        List<(RamState Ram, Vector3D Velocity)> steps = [(RamMovement.Begin(s_sequence, velocity, 1, 100, bursting: false), velocity)];
        while (!steps[^1].Ram.Finished)
        {
            Assert.True(steps.Count < 100, "The ram never ended.");
            steps.Add(RamMovement.Step(s_sequence, steps[^1].Ram, default, steps[^1].Velocity, againstWall: false, hits, Tick));
        }

        return steps[1..];
    }

    private static RamImpact Impact() => new(3, 0, new Vector3D(60, 0, 90), new Vector3D(1, 0, 0));

    private static RootMotionClip Clip(string name, int frames, float step) =>
        new(name, 30, frames / 30f, [.. Enumerable.Range(0, frames + 1).Select(frame => new HeavyLandingRootPoint(Forward: step * frame, Right: 0))]);
}
