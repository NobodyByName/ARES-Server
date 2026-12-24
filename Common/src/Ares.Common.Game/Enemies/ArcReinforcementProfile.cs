using Ares.Structs.Game.Enemies;

namespace Ares.Common.Game.Enemies;

/// <summary>
/// How an unarmed ARC scans for players, alerts the ARCs around it and calls others in. Once it fights a player it repeats
/// its alert, and when the player is close enough under open sky it stops, calls, and then leaves for good.
/// </summary>
/// <param name="RoamRadius">How far one placed by hand, and the ARCs it calls, wander around where they appeared while idle, in centimetres.</param>
/// <param name="Scan">How its scanner sweeps the ground.</param>
/// <param name="Alert">How it alerts the ARCs around its target.</param>
/// <param name="Call">When and how it calls others in, null for an ARC that cannot; it never does with <see cref="ArcCallProfile.CallsPerArc"/> 0.</param>
/// <param name="Arrival">How the ARCs it calls arrive, null for an ARC that calls none.</param>
/// <param name="Leave">How and when it leaves.</param>
public sealed record ArcReinforcementProfile(double RoamRadius, ArcScanProfile Scan, ArcAlertSignalProfile Alert, ArcCallProfile? Call, ArcArrivalProfile? Arrival, ArcLeaveProfile Leave);

/// <summary>
/// How a scanner sweeps the ground: in circles around a point ahead of the ARC, each circle another size, starting over
/// after the last. Its sight cone points where the scanner does.
/// </summary>
/// <param name="ConeAngle">Angle from straight down to the point ahead that the circles go around, in degrees.</param>
/// <param name="DegreesPerSecond">How fast it goes around a circle.</param>
/// <param name="Circles">How many sizes of circle it goes through.</param>
/// <param name="CircleSize">Radius each size adds, as a share of the way to the point ahead.</param>
/// <param name="Response">Share of the way to where it should point that it covers per second.</param>
/// <param name="StampPerSecond">How fast the stamp of its aim rises.</param>
public sealed record ArcScanProfile(double ConeAngle, double DegreesPerSecond, int Circles, double CircleSize, double Response, double StampPerSecond);

/// <summary>How an ARC alerts the ARCs around its target.</summary>
/// <param name="WindUpSeconds">Seconds before the alert goes out.</param>
/// <param name="WindDownSeconds">Seconds it winds down after.</param>
/// <param name="MinRepeatSeconds">Fewest seconds from the start of an alert to the next.</param>
/// <param name="MaxRepeatSeconds">Most seconds from the start of an alert to the next.</param>
/// <param name="Range">Distance from its target within which ARCs hear it, in centimetres.</param>
/// <param name="Awareness">Awareness of the target it raises them to.</param>
/// <param name="AlertsBeforeCall">Alerts it finishes before it calls others in, while it can alert.</param>
public sealed record ArcAlertSignalProfile(double WindUpSeconds, double WindDownSeconds, double MinRepeatSeconds, double MaxRepeatSeconds, double Range, double Awareness,
    int AlertsBeforeCall)
{
    /// <summary>Farthest target it alerts others to, in centimetres.</summary>
    public double MaxTargetDistance { get; init; } = double.PositiveInfinity;

    /// <summary>Whether it alerts others only while it sees its target.</summary>
    public bool NeedsSight { get; init; }
}

/// <summary>When and how an ARC calls others in.</summary>
/// <param name="CallsPerArc">Calls one ARC makes in its life; 0 turns calling off.</param>
/// <param name="MaxTargetDistance">Farthest target it calls on, measured level, in centimetres.</param>
/// <param name="SensedSeconds">It calls only on a target it sensed at most this many seconds ago.</param>
/// <param name="NeedsOpenSky">Whether it calls only with nothing above it.</param>
/// <param name="HoldSeconds">Seconds it hovers in place before the call.</param>
/// <param name="WindUpSeconds">Seconds the call takes to go out; whoever breaks it before then stops it.</param>
/// <param name="WindDownSeconds">Seconds it winds down after; after its last call it already leaves meanwhile.</param>
public sealed record ArcCallProfile(int CallsPerArc, double MaxTargetDistance, double SensedSeconds, bool NeedsOpenSky, double HoldSeconds, double WindUpSeconds, double WindDownSeconds);

/// <summary>How called ARCs arrive.</summary>
/// <param name="MinDelaySeconds">Fewest seconds from the call to an ARC's arrival, drawn for each.</param>
/// <param name="MaxDelaySeconds">Most seconds from the call to an ARC's arrival.</param>
/// <param name="Spacing">Distance between the places they arrive at, in centimetres.</param>
/// <param name="Height">Height above the ground at which flying ones arrive, in centimetres.</param>
/// <param name="Awareness">Awareness of the caller's target they arrive with.</param>
/// <param name="Groups">The groups a call can bring, one drawn by weight.</param>
public sealed record ArcArrivalProfile(double MinDelaySeconds, double MaxDelaySeconds, double Spacing, double Height, double Awareness, IReadOnlyList<ArcCalledGroup> Groups)
{
    /// <summary>How far from the ARC that calls them, toward its target, they arrive, in centimetres; 0 for around the ARC.</summary>
    public double TowardTarget { get; init; }
}

/// <summary>A group of ARCs a call can bring.</summary>
/// <param name="Weight">How often it is drawn, against the other groups' weights.</param>
/// <param name="Arcs">Its ARCs, one entry for each.</param>
public sealed record ArcCalledGroup(double Weight, IReadOnlyList<ArcClass> Arcs);

/// <summary>How an ARC leaves: straight up, until it is gone.</summary>
/// <param name="HoverSpeed">The hover controller speed it flies at, as an index of <see cref="ArcPhysicsProfile.Speeds"/>.</param>
/// <param name="Height">How far up it flies before it is taken out of the raid, in centimetres.</param>
/// <param name="MaxSeconds">Seconds after which it is taken out of the raid wherever it is.</param>
public sealed record ArcLeaveProfile(int HoverSpeed, double Height, double MaxSeconds)
{
    /// <summary>
    /// It leaves when it fights while the other ARCs of its group together are at most this dangerous
    /// (<see cref="ArcThreat"/>); null for one that leaves only after its last call.
    /// </summary>
    public int? GroupThreat { get; init; }
}
