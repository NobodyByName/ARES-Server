namespace Ares.Common.Game.Enemies;

/// <summary>
/// When and how fast an ARC charges at its target, for what the game data does not hold (its timing, its reach and its damage
/// come from the game data, <see cref="Ares.Common.GameData.ArcRam"/>). It charges as soon as it sees its target in this
/// range with nothing in the way.
/// </summary>
/// <param name="MinDistance">Nearest target it charges at, in centimetres.</param>
/// <param name="MaxDistance">Farthest target it charges at, in centimetres.</param>
/// <param name="Gait">How fast it charges.</param>
public sealed record ArcRamProfile(double MinDistance, double MaxDistance, ArcRollingGait Gait)
{
    /// <summary>Whether it charges again each time it has wound down, and not just once each time it goes into combat.</summary>
    public bool Repeats { get; init; }

    /// <summary>How long after it has wound down it charges again at the earliest, in seconds.</summary>
    public double RestSeconds { get; init; }

    /// <summary>
    /// How far from its target it goes while it winds down from a charge, and when its target is nearer than
    /// <see cref="MinDistance"/>, in centimetres; 0 for one that goes after its target instead.
    /// </summary>
    public double AwayDistance { get; init; }
}
