using System.Collections.Immutable;
using Ares.Structs.Core.Geometry;

namespace Ares.Structs.Game.World;

/// <summary>
/// A playable area (<c>APlayableAreaLimiter</c>) placed in the persistent level or a World Partition cell's persistent
/// level: the outline players are kept inside. While it is active, each client puts invisible walls along the outline.
/// </summary>
/// <param name="Level">Package of the level that places the area: the map package or a generated cell package.</param>
/// <param name="Actor">Area actor name in its level.</param>
public sealed record PlayableAreaPlacement(string Level, string Actor)
{
    /// <summary>The area's gameplay tags (<see cref="PlayableAreaClasses.TagsMember"/>), in stored order: the game modes it is for.</summary>
    public ImmutableArray<string> Tags { get; init; } = [];

    /// <summary>
    /// World locations of the outline's corners (<see cref="PlayableAreaClasses.PointsMember"/>), in centimetres, in order;
    /// straight edges join them and the last joins the first.
    /// </summary>
    public ImmutableArray<Vector3D> Points { get; init; } = [];
}

/// <summary>The playable area actors the map tables list and what the server needs to name and read them.</summary>
public static class PlayableAreaClasses
{
    /// <summary>Script member holding the area's gameplay tags.</summary>
    public const string TagsMember = "PlayableAreaTags";

    /// <summary>Script member holding the world locations of the area's spline points.</summary>
    public const string PointsMember = "SplinePoints";

    /// <summary>
    /// Name of the character's component that learns which areas to stay in and shows the player's client when it left them
    /// (<c>UPlayableAreaAgentComponent</c>).
    /// </summary>
    public const string AgentComponentName = "PlayableAreaAgentComponent";
}
