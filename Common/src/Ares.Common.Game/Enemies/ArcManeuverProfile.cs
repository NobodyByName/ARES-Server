namespace Ares.Common.Game.Enemies;

/// <summary>
/// How a walking ARC moves about near its target in combat. Where it does not see its target it goes to a place around it
/// from which it does; it may also draw back from its target now and then, and stand for a moment while it sees it.
/// </summary>
/// <param name="MinDistance">Nearest to its target it looks for a place to stand, in centimetres.</param>
/// <param name="MaxDistance">Farthest from its target it looks for a place to stand, in centimetres.</param>
/// <param name="TargetHeights">How far above its target's feet it looks to tell whether a place is in sight, in centimetres: the more of them it sees, the better.</param>
/// <param name="UnseenSeconds">It looks for another place once it has not seen its target for this many seconds.</param>
/// <param name="Weights">What makes one place better than another.</param>
public sealed record ArcManeuverProfile(double MinDistance, double MaxDistance, IReadOnlyList<double> TargetHeights, double UnseenSeconds, ArcPlaceWeights Weights)
{
    /// <summary>How it draws back from its target, or null for an ARC that does not.</summary>
    public ArcRetreatProfile? Retreat { get; init; }

    /// <summary>How it stands for a moment, or null for an ARC that does not.</summary>
    public ArcPauseProfile? Pause { get; init; }
}

/// <summary>What makes a place to stand better than another: each number times how much of it the place has, from 0 to 1.</summary>
/// <param name="InSight">The target is in sight from there.</param>
/// <param name="Aside">It lies to the side as seen from the target, neither where the ARC comes from nor straight behind the target.</param>
/// <param name="NearTarget">It is near the target.</param>
/// <param name="NearSelf">It is near the ARC.</param>
public sealed record ArcPlaceWeights(double InSight, double Aside, double NearTarget, double NearSelf);

/// <summary>
/// How an ARC draws back from its target: to one of the farthest places around it. While the ARC runs, they lie around a point
/// ahead of the target instead, so that it runs on past it.
/// </summary>
/// <param name="Within">It does so when its target is at most this near, and runs no farther away than this, in centimetres.</param>
/// <param name="Ahead">How far from the target that point is, the way the ARC runs, in centimetres.</param>
/// <param name="MinDistance">Nearest to the target or that point it goes, in centimetres.</param>
/// <param name="MaxDistance">Farthest from it, in centimetres.</param>
/// <param name="RestSeconds">Seconds from the end of one such run to the next.</param>
public sealed record ArcRetreatProfile(double Within, double Ahead, double MinDistance, double MaxDistance, double RestSeconds);

/// <summary>How an ARC stands for a moment while it sees its target.</summary>
/// <param name="Within">It does so when its target is at most this near, in centimetres.</param>
/// <param name="Seconds">How long it stands.</param>
/// <param name="RestSeconds">Seconds from the end of one stand to the next.</param>
public sealed record ArcPauseProfile(double Within, double Seconds, double RestSeconds);
