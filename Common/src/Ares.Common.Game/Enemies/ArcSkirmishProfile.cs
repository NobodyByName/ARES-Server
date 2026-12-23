namespace Ares.Common.Game.Enemies;

/// <summary>
/// How a crawling ARC with a gun fights: it stands and shoots where it sees its target, and after each burst slips to a place
/// out of the target's sight, waits there, and comes back to where it sees the target again.
/// </summary>
/// <param name="MinDistance">Nearest to its target it looks for a place to shoot from, in centimetres.</param>
/// <param name="MaxDistance">Farthest from its target it shoots and looks for a place to shoot from, in centimetres.</param>
/// <param name="FacingAngle">It shoots only at a target at most this far off where it faces, in degrees.</param>
/// <param name="TargetHeight">How far above its target's feet it looks to tell whether a place is in sight, in centimetres.</param>
/// <param name="PatienceSeconds">Without a clear shot, or without shooting, it leaves its place after this many seconds.</param>
/// <param name="MoveSeconds">It gives up on a place it does not reach in this many seconds.</param>
/// <param name="Hide">Where it slips to after a burst.</param>
public sealed record ArcSkirmishProfile(double MinDistance, double MaxDistance, double FacingAngle, double TargetHeight, double PatienceSeconds, double MoveSeconds,
    ArcHideProfile Hide);

/// <summary>Where and for how long a crawling ARC hides after it shot (see <see cref="ArcSkirmishProfile"/>).</summary>
/// <param name="Chance">How often it hides, from 0 to 1; else it goes straight to another place to shoot from.</param>
/// <param name="MinDistance">Nearest hiding place, in centimetres from where it is.</param>
/// <param name="MaxDistance">Farthest hiding place, in centimetres from where it is.</param>
/// <param name="MinSeconds">Shortest it waits there, in seconds.</param>
/// <param name="MaxSeconds">Longest it waits there, in seconds.</param>
public sealed record ArcHideProfile(double Chance, double MinDistance, double MaxDistance, double MinSeconds, double MaxSeconds);
