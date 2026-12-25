namespace Ares.Common.Game.Enemies;

/// <summary>
/// How a flying ARC moves while it is aware of a player, on its body and hover controller (see
/// <see cref="ArcPhysicsProfile"/>): it brakes and turns to what it noticed, flies to a vantage point that sees a stimulus
/// close enough, holds a stand-off point around its target in combat (strafing, dashing when the point moves far), flies
/// to a vantage point that sees where it last saw its target when it cannot see it, searches around there looking behind
/// what could hide it, and flies back to its route once it is idle again. It keeps its body clear of the map's collision,
/// foliage included, at all times. Distances are in centimetres, speeds in cm/s, angles in degrees and times in seconds.
/// </summary>
/// <param name="NoticeSeconds">How long it brakes and turns to face what it noticed before it does anything else.</param>
/// <param name="Acceleration">Fastest change of the velocity it flies at, in cm/s².</param>
/// <param name="Jerk">Fastest change of that acceleration, in cm/s³: how gently it starts and stops speeding up or braking.</param>
/// <param name="ArrivalResponse">Close to the point it flies to, its speed toward it is at most this many times the distance left, per second, so it settles there.</param>
/// <param name="HoverSpeed">Its controller's movement speed while engaged, as an index into <see cref="ArcPhysicsProfile.Speeds"/>.</param>
/// <param name="TransitHoverSpeed">Its controller's movement speed at <paramref name="TransitSpeed"/>, as an index into <see cref="ArcPhysicsProfile.Speeds"/>; between its reposition and transit speeds it blends from <paramref name="HoverSpeed"/> to this one.</param>
/// <param name="TransitSpeed">Top speed of its flights to a point to look from (investigating, seeking its target, searching), and of its flights to a stand-off point farther than <paramref name="TransitDistance"/>.</param>
/// <param name="TransitDistance">In combat it flies to a stand-off point farther than this at <paramref name="TransitSpeed"/>.</param>
/// <param name="StandOffDistance">Horizontal distance from its target it holds in combat.</param>
/// <param name="StandOffSpread">The stand-off distance of each fight is drawn this much either side of <paramref name="StandOffDistance"/>.</param>
/// <param name="MinHeight">Least height above its target it holds in combat.</param>
/// <param name="MaxHeight">Greatest height above its target it holds in combat.</param>
/// <param name="ProbeAngles">Bearings around its target, from the one it is on, tried in turn for a stand-off point with a line of sight.</param>
/// <param name="RepositionSeconds">Seconds between checks of its stand-off point's line of sight.</param>
/// <param name="RepositionSpeed">Fastest speed toward a stand-off point closer than <paramref name="DashDistance"/>.</param>
/// <param name="MinStrafeSpeed">Slowest speed its stand-off point slides sideways around its target.</param>
/// <param name="MaxStrafeSpeed">Fastest speed its stand-off point slides sideways around its target.</param>
/// <param name="StrafeSeconds">Average seconds between changes of its strafe speed and side.</param>
/// <param name="DashDistance">It dashes to a stand-off point farther than this.</param>
/// <param name="MinDashSpeed">Slowest top speed of a dash (each dash draws its own).</param>
/// <param name="MaxDashSpeed">Fastest top speed of a dash.</param>
/// <param name="MaxClimbSpeed">Fastest it climbs or sinks.</param>
/// <param name="MaxYawRate">Fastest it turns its heading, in degrees per second.</param>
/// <param name="YawAcceleration">Fastest change of its turn rate, in degrees per second².</param>
/// <param name="YawRateResponse">How fast its yaw rate follows the yaw rate its controller wants while engaged, per second (in place of <see cref="ArcPhysicsProfile.YawRateResponse"/>).</param>
/// <param name="Clearance">Room it keeps around its body from the map's collision: straight flights need it (else it follows a path), and the points it flies to have it.</param>
/// <param name="ReactionSeconds">Seconds of travel it looks ahead along its velocity beyond the distance it brakes in; it brakes and slides along what it would run into there.</param>
/// <param name="LookAroundSeconds">How long it looks around at a vantage point it investigates from (one sweep there and back).</param>
/// <param name="LookAroundAngle">How far it turns either way while it looks around.</param>
/// <param name="VantageRadii">Horizontal distances from a point it wants to see of the points it tries to see it from.</param>
/// <param name="VantageHeights">Heights above that point of the points it tries to see it from.</param>
/// <param name="VantageBearings">How many bearings around that point it tries at each distance and height.</param>
/// <param name="VantageChecksPerStep">How many sight lines and sweeps its search for a point to see from spends per step of its controller (a quarter of it checks the spots it searches, every third step).</param>
/// <param name="VantageTravelWeight">Score a point to see from loses per 10 m it lies from the ARC, against a clear sight worth 1.</param>
/// <param name="VantageHeightWeight">Score a point to see from loses per 10 m it lies above the point it wants to see.</param>
/// <param name="VantageTurnWeight">Score a point to see from loses for lying on the far side of the point it wants to see (in proportion to the bearing change, up to 180 degrees).</param>
/// <param name="StimulusLookSeconds">How long a searching ARC looks at the source of a new noise before it searches around.</param>
/// <param name="SearchRadius">Horizontal distance around where it last saw its target of the spots it searches.</param>
/// <param name="SearchProbes">How many spots on the ground around there it searches.</param>
/// <param name="SearchSightRange">A spot it searches counts as seen once it has a clear sight line to it from at most this far.</param>
/// <param name="SearchDwellSeconds">How long it pauses at each point it searches from, looking at what it reveals.</param>
/// <param name="PursuitLeadSeconds">
/// Seconds of its target's last seen velocity: a fighting ARC that lost sight of its target pursues it around the point that
/// far ahead of where it last saw the target, and seeks the spots nearest that point first.
/// </param>
/// <param name="LeashDistance">Greatest horizontal distance from its home area of the points it flies to while engaged; farther points are drawn back to it.</param>
/// <param name="ReturnDistance">Distance from the point of its route it left at which it hands back to its idle movement.</param>
/// <param name="SightClearness">Least clearness (0 to 1) of the sight line from a stand-off or vantage point to what it looks at: 1 less the share of bush that hides a player the line crosses.</param>
/// <param name="StopToShoot">Whether it brakes and hovers in place in combat from the start of a shot until its weapon has cooled down.</param>
/// <param name="ShotMoveAngle">How far around its target, either way at most, the new stand-off point lies that an ARC that stops to shoot flies to after each shot.</param>
public sealed record ArcEngagementProfile(
    double NoticeSeconds,
    double Acceleration,
    double Jerk,
    double ArrivalResponse,
    int HoverSpeed,
    int TransitHoverSpeed,
    double TransitSpeed,
    double TransitDistance,
    double StandOffDistance,
    double StandOffSpread,
    double MinHeight,
    double MaxHeight,
    IReadOnlyList<double> ProbeAngles,
    double RepositionSeconds,
    double RepositionSpeed,
    double MinStrafeSpeed,
    double MaxStrafeSpeed,
    double StrafeSeconds,
    double DashDistance,
    double MinDashSpeed,
    double MaxDashSpeed,
    double MaxClimbSpeed,
    double MaxYawRate,
    double YawAcceleration,
    double YawRateResponse,
    double Clearance,
    double ReactionSeconds,
    double LookAroundSeconds,
    double LookAroundAngle,
    IReadOnlyList<double> VantageRadii,
    IReadOnlyList<double> VantageHeights,
    int VantageBearings,
    int VantageChecksPerStep,
    double VantageTravelWeight,
    double VantageHeightWeight,
    double VantageTurnWeight,
    double StimulusLookSeconds,
    double SearchRadius,
    int SearchProbes,
    double SearchSightRange,
    double SearchDwellSeconds,
    double PursuitLeadSeconds,
    double LeashDistance,
    double ReturnDistance,
    double SightClearness,
    bool StopToShoot,
    double ShotMoveAngle)
{
    /// <summary>Whether an ARC that stops to shoot moves on as soon as its weapon cools down, not only once it has.</summary>
    public bool MovesInCoolDown { get; init; }

    /// <summary>The shipped Wasp values, for profiles made in code.</summary>
    public static ArcEngagementProfile Default { get; } = new(
        NoticeSeconds: 1,
        Acceleration: 800,
        Jerk: 3000,
        ArrivalResponse: 1.2,
        HoverSpeed: 2,
        TransitHoverSpeed: 3,
        TransitSpeed: 1000,
        TransitDistance: 2500,
        StandOffDistance: 1500,
        StandOffSpread: 150,
        MinHeight: 200,
        MaxHeight: 1000,
        ProbeAngles: [0, 15, -15],
        RepositionSeconds: 0.5,
        RepositionSpeed: 350,
        MinStrafeSpeed: 10,
        MaxStrafeSpeed: 200,
        StrafeSeconds: 3,
        DashDistance: 500,
        MinDashSpeed: 600,
        MaxDashSpeed: 1270,
        MaxClimbSpeed: 460,
        MaxYawRate: 45,
        YawAcceleration: 120,
        YawRateResponse: 20,
        Clearance: 50,
        ReactionSeconds: 0.3,
        LookAroundSeconds: 4,
        LookAroundAngle: 60,
        VantageRadii: [400, 700, 1100, 1600, 2200],
        VantageHeights: [150, 300, 550, 900],
        VantageBearings: 24,
        VantageChecksPerStep: 12,
        VantageTravelWeight: 0.15,
        VantageHeightWeight: 0.1,
        VantageTurnWeight: 0.1,
        StimulusLookSeconds: 1.5,
        SearchRadius: 1500,
        SearchProbes: 16,
        SearchSightRange: 3000,
        SearchDwellSeconds: 2,
        PursuitLeadSeconds: 1.5,
        LeashDistance: 12000,
        ReturnDistance: 300,
        SightClearness: 0.8,
        StopToShoot: true,
        ShotMoveAngle: 0)
    {
        MovesInCoolDown = true,
    };
}
