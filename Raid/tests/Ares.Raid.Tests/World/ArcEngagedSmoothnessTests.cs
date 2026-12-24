using Ares.Common.Game.Enemies;
using Ares.Common.Testing;
using Ares.Raid.World.Enemies;
using Ares.Raid.World.Enemies.Movement;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Enemies;

namespace Ares.Raid.Tests.World;

/// <summary>
/// How steadily an engaged ARC flies (see <see cref="FlightSmoothness"/>), sampled every step of its controller. Before the
/// engaged pilot was reworked its heading swung ±5 degrees at 1.5 Hz in a limit cycle even while it hovered
/// (about 3 heading reversals a second), and its tilt swung about twice a second while it chased.
/// </summary>
public sealed class ArcEngagedSmoothnessTests
{
    private const double Tick = 1.0 / 30;
    private const ulong Player = 0x8318E15B;

    private static ArcMovementProfile Wasp => ShippedContent.Value.ArcProfiles[Arcs.Wasp].Flight!;

    // Sampled once it has turned to face the player (the farthest turn takes about 5 s).
    [Theory]
    [InlineData(1500, 300, 3)]
    [InlineData(300, 1500, 3)]
    [InlineData(-1500, -500, 3)]
    [InlineData(1500, 300, 9)]
    [InlineData(300, 1500, 9)]
    [InlineData(-1500, -500, 9)]
    public void Hovering_alert_it_holds_still_and_level_without_swinging(double x, double y, int seed)
    {
        Vector3D start = new(0, 0, 600);
        Vector3D player = new(x, y, 100);
        ArcEngagedFlight flight = Engage(start, default, seed);
        FlightSmoothness smoothness = new();
        for (double time = Tick; time <= 20 + 1e-9; time += Tick)
        {
            flight.Advance(time, new ArcPerception(ArcAiState.Alert, Player, player, true, player, time, null, false));
            if (time > 8)
            {
                smoothness.Add(flight.Body.Pose, Tick);
            }
        }

        Report($"hover {x} {y}: {smoothness}");
        Assert.InRange(smoothness.Tilt95, 0, 3);
        Assert.InRange(smoothness.TiltReversals, 0, 0.7);
        Assert.InRange(smoothness.YawReversals, 0, 0.2);
        Assert.InRange(smoothness.FastestSpeed, 0, 30);
    }

    [Fact]
    public void Chasing_a_walking_player_it_flies_without_swinging()
    {
        // The player walks 15 s east at 3 m/s, then 15 s north at 5 m/s: the samples from the sixth second on.
        Vector3D start = new(-1500, -300, 600);
        ArcEngagedFlight flight = Engage(start, default, 5);
        FlightSmoothness smoothness = new();
        for (double time = Tick; time <= 30 + 1e-9; time += Tick)
        {
            Vector3D target = time <= 15 ? new Vector3D(300 * time, 0, 100) : new Vector3D(4500, 500 * (time - 15), 100);
            flight.Advance(time, new ArcPerception(ArcAiState.Combat, Player, target, true, target, time, null, false));
            if (time >= 6)
            {
                smoothness.Add(flight.Body.Pose, Tick);
            }
        }

        Report($"chase: {smoothness}");
        Assert.InRange(smoothness.TiltReversals, 0, 1);
        Assert.InRange(smoothness.YawReversals, 0, 0.5);
        Assert.InRange(smoothness.SpeedReversals, 0, 0.5);
        Assert.InRange(smoothness.CourseReversals, 0, 0.5);
    }

    [Fact]
    public void Shot_at_from_60_m_it_comes_over_fast_at_a_steady_lean()
    {
        // Combat with a player standing 60 m off, from its idle cruise.
        Vector3D start = new(0, 0, 600);
        Vector3D target = new(6000, 0, 100);
        ArcEngagedFlight flight = Engage(start, new Vector3D(Wasp.CruiseSpeed, 0, 0), 6);
        FlightSmoothness cruise = new();
        double arrived = double.NaN;
        for (double time = Tick; time <= 8 + 1e-9; time += Tick)
        {
            flight.Advance(time, new ArcPerception(ArcAiState.Combat, Player, target, true, target, time, target, false));
            ArcPose pose = flight.Body.Pose;
            if (time is >= 1.6 and <= 3.4)
            {
                cruise.Add(pose, Tick);
            }

            double away = Math.Sqrt(((pose.Location.X - target.X) * (pose.Location.X - target.X)) + ((pose.Location.Y - target.Y) * (pose.Location.Y - target.Y)));
            if (double.IsNaN(arrived) && away < Wasp.Engagement.StandOffDistance + 300)
            {
                arrived = time;
            }
        }

        Report($"approach: arrived {arrived:0.0} s; cruise {cruise}");
        // 45 m to its stand-off range in under 5 s (it took 5.3 s with dashes that surged and pitched twice a second).
        Assert.InRange(arrived, 0, 5);
        Assert.InRange(cruise.FastestSpeed, Wasp.Engagement.TransitSpeed * 0.9, Wasp.Engagement.MaxDashSpeed + 100);
        Assert.InRange(cruise.TiltReversals, 0, 0.6);
        Assert.InRange(cruise.SpeedReversals, 0, 0.6);
    }

    private static ArcEngagedFlight Engage(Vector3D start, Vector3D velocity, int seed)
    {
        ArcHitFlight body = new(Wasp, new ArcPose(start, velocity, 0, 0, true), start, null, 0, seed);
        return new ArcEngagedFlight(Wasp, body, start, null, seed);
    }

    private static void Report(FormattableString text) => TestContext.Current.TestOutputHelper?.WriteLine(FormattableString.Invariant(text));
}
