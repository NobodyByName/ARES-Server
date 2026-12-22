using Ares.Structs.Game.Physics;

namespace Ares.Common.Game.Enemies;

/// <summary>How fast a rolling ARC goes in one behaviour.</summary>
/// <param name="Speed">Top speed on level ground, in cm/s.</param>
/// <param name="Acceleration">Fastest it speeds up, in cm/s².</param>
/// <param name="Braking">Fastest it slows down on its way, in cm/s².</param>
public sealed record ArcRollingGait(double Speed, double Acceleration, double Braking);

/// <summary>What a slope does to a rolling ARC's speed.</summary>
/// <param name="Degrees">The slope along its travel, in degrees: positive uphill.</param>
/// <param name="Factor">What its top speed is multiplied by there.</param>
public sealed record ArcSlopeFactor(double Degrees, double Factor);

/// <summary>How an unaware rolling ARC roams around its home: it rolls to a random place it can reach, pauses, and goes on.</summary>
/// <param name="Radius">Farthest from its home it goes, and farthest one leg takes it, in centimetres.</param>
/// <param name="MinDistance">Shortest leg, in centimetres.</param>
/// <param name="MaxSeconds">It gives up on a place it has not reached after this many seconds.</param>
/// <param name="MinPauseSeconds">Shortest pause between two legs.</param>
/// <param name="MaxPauseSeconds">Longest pause between two legs.</param>
public sealed record ArcRoamProfile(double Radius, double MinDistance, double MaxSeconds, double MinPauseSeconds, double MaxPauseSeconds);

/// <summary>How a rolling ARC that lost its target looks for it: first where it last knew it to be, then at places around there.</summary>
/// <param name="Radius">How far around the last known place it searches, in centimetres.</param>
/// <param name="LookSeconds">How long it looks around at each place.</param>
/// <param name="TurnSeconds">Seconds between the turns it makes, on the spot, while it looks around.</param>
public sealed record ArcRollingSearchProfile(double Radius, double LookSeconds, double TurnSeconds);

/// <summary>
/// How an ARC that is a ball rolls over the ground. It speeds up, brakes and turns within its limits, slows down for turns
/// and slopes, climbs low steps and falls off ledges. A hit or a shove knocks it, and it steers again after a moment.
/// Distances are in centimetres, speeds in cm/s and angles in degrees unless a value says otherwise.
/// </summary>
/// <param name="BodyRadius">Radius of the ball: it rolls on it and collides with the world with it.</param>
/// <param name="Mass">Mass, in kilograms: how far hits and other ARCs push it.</param>
/// <param name="HitMultipliers">How much of each force class's force a hit gives it, by class.</param>
/// <param name="KnockSeconds">How long a hit or a hard shove leaves it rolling freely before it steers again.</param>
/// <param name="LinearDamping">Share of its velocity it loses per second while it rolls freely or falls.</param>
/// <param name="AngularDamping">Share of its spin it loses per second while it falls.</param>
/// <param name="Bounciness">Share of its speed into a surface it bounces back with when it falls on it or is knocked into it (0 to 1).</param>
/// <param name="MaxSlope">Steepest ground it can roll on; it slides down steeper ground.</param>
/// <param name="StepHeight">Highest step it rolls up.</param>
/// <param name="TurnRate">Fastest it turns, in radians per second.</param>
/// <param name="Grip">Largest sideways acceleration, in cm/s²: it turns wider the faster it is.</param>
/// <param name="MinTurnFactor">Least share of its speed it keeps in a sharp turn (0 to 1).</param>
/// <param name="SlopeFactors">What slopes do to its speed, from the steepest descent to the steepest climb; between two it blends, beyond them the nearest counts.</param>
/// <param name="Idle">How fast it roams.</param>
/// <param name="Alert">How fast it goes to look for something.</param>
/// <param name="Chase">How fast it chases a target.</param>
/// <param name="StopBraking">How hard it brakes to stop and hold where it is, in cm/s².</param>
/// <param name="Roam">How it roams.</param>
/// <param name="Search">How it searches.</param>
/// <param name="MaxIdleDrop">Deepest ledge it goes over by its own choice while it roams or searches.</param>
/// <param name="MaxChaseDrop">Deepest ledge it goes over by its own choice while it chases.</param>
/// <param name="StuckSeconds">It counts as stuck once it has wanted to move but stayed in place for this long.</param>
/// <param name="ReplanSeconds">Average seconds between two looks for a way to a target that moves.</param>
/// <param name="Contact">How it meets other ARCs.</param>
public sealed record ArcRollingProfile(
    double BodyRadius,
    double Mass,
    IReadOnlyDictionary<ForceMagnitude, double> HitMultipliers,
    double KnockSeconds,
    double LinearDamping,
    double AngularDamping,
    double Bounciness,
    double MaxSlope,
    double StepHeight,
    double TurnRate,
    double Grip,
    double MinTurnFactor,
    IReadOnlyList<ArcSlopeFactor> SlopeFactors,
    ArcRollingGait Idle,
    ArcRollingGait Alert,
    ArcRollingGait Chase,
    double StopBraking,
    ArcRoamProfile Roam,
    ArcRollingSearchProfile Search,
    double MaxIdleDrop,
    double MaxChaseDrop,
    double StuckSeconds,
    double ReplanSeconds,
    ArcContactProfile Contact) : IArcMovement
{
    double IArcMovement.IdleSpeed => Idle.Speed;

    /// <summary>The shipped Pop values, for profiles made in code.</summary>
    public static ArcRollingProfile Default { get; } = new(
        BodyRadius: 28.5,
        Mass: 80,
        HitMultipliers: new Dictionary<ForceMagnitude, double>
        {
            [ForceMagnitude.VerySmall] = 1,
            [ForceMagnitude.Small] = 0.6,
            [ForceMagnitude.Medium] = 0.25,
            [ForceMagnitude.Heavy] = 0.18,
            [ForceMagnitude.VeryHeavy] = 0.1,
        },
        KnockSeconds: 0.4,
        LinearDamping: 0.02,
        AngularDamping: 0.2,
        Bounciness: 0.3,
        MaxSlope: 50,
        StepHeight: 40,
        TurnRate: 3.2,
        Grip: 2000,
        MinTurnFactor: 0.1,
        SlopeFactors:
        [
            new ArcSlopeFactor(-45, 0.897), new ArcSlopeFactor(-28, 0.937), new ArcSlopeFactor(-15, 1), new ArcSlopeFactor(5, 1), new ArcSlopeFactor(10, 0.95),
            new ArcSlopeFactor(25, 0.9), new ArcSlopeFactor(40, 0.8),
        ],
        Idle: new ArcRollingGait(400, 300, 300),
        Alert: new ArcRollingGait(400, 600, 600),
        Chase: new ArcRollingGait(1200, 1400, 600),
        StopBraking: 1500,
        Roam: new ArcRoamProfile(2000, 300, 20, 5, 10),
        Search: new ArcRollingSearchProfile(1000, 3, 1),
        MaxIdleDrop: 100,
        MaxChaseDrop: 400,
        StuckSeconds: 3,
        ReplanSeconds: 0.5,
        Contact: ArcContactProfile.For(28.5) with { AvoidRadius = 0 });

    /// <summary>What its top speed is multiplied by on a slope (<see cref="SlopeFactors"/>).</summary>
    /// <param name="degrees">The slope along its travel, in degrees: positive uphill.</param>
    /// <returns>The factor; 1 without any factors.</returns>
    public double SlopeFactor(double degrees)
    {
        if (SlopeFactors.Count == 0)
        {
            return 1;
        }

        ArcSlopeFactor below = SlopeFactors[0];
        foreach (ArcSlopeFactor above in SlopeFactors)
        {
            if (degrees <= above.Degrees)
            {
                double width = above.Degrees - below.Degrees;
                return width > 0 && degrees > below.Degrees ? below.Factor + ((above.Factor - below.Factor) * (degrees - below.Degrees) / width) : above.Factor;
            }

            below = above;
        }

        return below.Factor;
    }

    /// <summary>The impulse a hit of a force class gives it: the class's force times its multiplier, applied at once.</summary>
    /// <param name="magnitude">The hit's force class.</param>
    /// <returns>The impulse, in kg·cm/s; 0 for a class without a fixed force.</returns>
    public double HitImpulse(ForceMagnitude magnitude) => ForceMagnitudes.Force(magnitude) * HitMultipliers.GetValueOrDefault(magnitude);
}
