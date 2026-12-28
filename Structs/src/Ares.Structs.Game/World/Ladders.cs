using System.Text.Json.Serialization;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Movement;

namespace Ares.Structs.Game.World;

/// <summary>
/// A climbable ladder placed in a map's persistent level or in the level of a World Partition cell: a spline of ladder
/// meshes. The client draws it, but only a server-spawned ladder actor attached to it makes it climbable.
/// </summary>
/// <param name="Cell">Generated cell package, or the map package for a ladder of the persistent level.</param>
/// <param name="Actor">Ladder actor name in the cell.</param>
/// <param name="SplineTop">Height of the ladder spline's last point in the spline's own space, in centimetres.</param>
/// <param name="Location">World location of the ladder (and of its climbable actor), in centimetres.</param>
/// <param name="Yaw">World yaw of the ladder (and of its climbable actor), in degrees, as stored: it may exceed a full turn.</param>
public readonly record struct LadderPlacement(string Cell, string Actor, double SplineTop, Vector3D Location, double Yaw)
{
    /// <summary>World pitch of the ladder, in degrees; stored only for a ladder that leans.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    public double Pitch { get; init; }

    /// <summary>World roll of the ladder, in degrees; stored only for a ladder that leans.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    public double Roll { get; init; }

    /// <summary>
    /// The class spawned for this ladder when it names its own logic data, stored only then; null for a ladder that uses
    /// the logic data of its Blueprint, like the others of the map.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public ArchetypeClass? Logic { get; init; }

    /// <summary>Data layer that streams the ladder, or <see langword="null"/> (left out of the table) when it is always present.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? DataLayer { get; init; }

    /// <summary>Whether climbing up past the top exit height leaves over the top (<c>bAllowAutoClimbOffTop</c>); stored only when false.</summary>
    [JsonIgnore]
    public bool AutoClimbOffTop { get; init; } = LadderParameters.AutoClimbOffTop;

    /// <summary>JSON backing property for <see cref="AutoClimbOffTop"/>, omitted when it keeps its default value (<c>true</c>).</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("autoClimbOffTop")]
    public bool? StoredAutoClimbOffTop
    {
        get => AutoClimbOffTop == LadderParameters.AutoClimbOffTop ? null : AutoClimbOffTop;
        init => AutoClimbOffTop = value ?? LadderParameters.AutoClimbOffTop;
    }

    /// <summary>World rotation of the ladder (and of its climbable actor).</summary>
    public Rotator Rotation => new(Pitch, Yaw, Roll);
}

/// <summary>
/// How the game sizes the climbable actor of a placed ladder (<c>ULadderLogicSpawningComponent</c>,
/// <c>AClimbableLadder</c>): the climb covers whole climb cycles up to the spline top and ends a fixed
/// distance below that height.
/// </summary>
public static class LadderLogic
{
    /// <summary>
    /// Height of one climb cycle (<c>ULadderLogicData.CycleHeight</c>), in centimetres: the script constructor default,
    /// which the ladders' logic data asset does not change.
    /// </summary>
    public const double CycleHeight = 132.0;

    /// <summary>
    /// Distance below the climbing height where the climb ends (<c>AClimbableLadder.EndLadderInteractionDistance</c>),
    /// in centimetres: the script constructor default of a member that is not reflected, so no asset changes it.
    /// </summary>
    public const double EndInteractionDistance = 100.0;

    /// <summary>Class whose replication layout the spawned Blueprint uses (it adds no replicated members).</summary>
    public const string ActorClass = "/Script/Angelscript.ClimbableLadder";

    /// <summary>Class of the climb interactions.</summary>
    public const string InteractionClass = "/Script/Angelscript.StandardInteractionComponent";

    /// <summary>
    /// Names of the climb interaction components (bottom and top entry: <c>AttachInteraction</c> from
    /// <c>ATraversableLine</c>, <c>TopEntryInteraction</c> from <c>AClimbableLadder</c>).
    /// </summary>
    public static IReadOnlyList<string> InteractionComponents { get; } = ["AttachInteraction", "TopEntryInteraction"];

    /// <summary>Class of the component of a placed ladder that spawns its climbable actor.</summary>
    public const string SpawningComponentClass = "/Script/Angelscript.LadderLogicSpawningComponent";

    /// <summary>The spawning component's reference to its logic data (<c>ULadderLogicData</c>).</summary>
    public const string LogicData = "LadderLogicData";

    /// <summary>The spawning component's <c>bAllowAutoClimbOffTop</c>, given to the climbable actor: a bool, set by default.</summary>
    public const string AllowAutoClimbOffTop = "bAllowAutoClimbOffTop";

    /// <summary>The logic data's class of the climbable actor, its first member (spelled as in the game).</summary>
    public const string LadderClass = "ClimableLadderBaseBP";

    /// <summary>The replicated <c>LadderHeight</c> of a ladder's climbable actor.</summary>
    /// <param name="splineTop">The spline top (<see cref="LadderPlacement.SplineTop"/>).</param>
    /// <param name="cycleHeight">Height of one climb cycle.</param>
    /// <param name="endInteractionDistance">Distance below the climbing height where the climb ends.</param>
    /// <returns>The height, in centimetres.</returns>
    public static double LadderHeight(double splineTop, double cycleHeight, double endInteractionDistance)
    {
        if (!double.IsFinite(splineTop) || !(cycleHeight > 0))
        {
            throw new ArgumentOutOfRangeException(nameof(splineTop), "Spline top and cycle height must be finite, the cycle height positive.");
        }

        // The script computes fmod, which C# % gives for doubles (the result has the dividend's sign).
        return splineTop - (splineTop % cycleHeight) - endInteractionDistance;
    }
}
