namespace Ares.Common.Game.Enemies;

/// <summary>
/// How a flying ARC paths through the map's air navigation octree: the search's effort and preferences, and how the
/// path it flies is laid out. The game's own path search is native, so these are ARES's choices.
/// </summary>
/// <param name="HeuristicWeight">Weight of the straight-line distance to the goal in the search (1 finds the shortest path; more searches less).</param>
/// <param name="ClearanceCost">Cost of each centimetre through the smallest free cells, which lie next to geometry, as a multiple of the open-air cost (1 or more).</param>
/// <param name="Clearance">Room, in centimetres, a path keeps between the ARC's body and the map's collision.</param>
/// <param name="MaxExpansions">Most cells one search expands before it gives up.</param>
/// <param name="ExpansionsPerStep">Most cells an ARC's searches expand in one movement step, so a long search spreads over several steps.</param>
/// <param name="CornerSeconds">A path's corners are rounded to arcs whose radius is the speed it flies at times this many seconds.</param>
/// <param name="DetourMargin">Length of route, in centimetres, it keeps clear before and after a stretch that runs through blocked space, to join its detour smoothly.</param>
/// <param name="LookAhead">How far ahead along its route, in centimetres, it looks for blocked stretches.</param>
/// <param name="AvoidBlockers">
/// Whether it keeps clear of the map's bushes and tree canopies (its visibility blockers), which have no collision: its
/// route's stretches through them count as blocked, its paths go around or over them, and the points it pauses at lie
/// outside them.
/// </param>
/// <param name="BlockerMargin">Room, in centimetres, it keeps between its body and a bush or tree canopy.</param>
/// <param name="BlockerCost">Cost of each centimetre of a path through a bush or tree canopy, as a multiple of the open-air cost (1 or more); paths still go through where there is no other way.</param>
public sealed record ArcPathingProfile(double HeuristicWeight, double ClearanceCost, double Clearance, int MaxExpansions, int ExpansionsPerStep, double CornerSeconds, double DetourMargin,
    double LookAhead, bool AvoidBlockers, double BlockerMargin, double BlockerCost)
{
    /// <summary>The shipped Wasp values, for profiles made in code.</summary>
    public static ArcPathingProfile Default { get; } = new(1.2, 1.5, 40, 20000, 500, 1.25, 400, 3000, true, 40, 10);
}
