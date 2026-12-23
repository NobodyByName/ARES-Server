using System.Text.Json.Serialization;
using Ares.Structs.Core.Geometry;

namespace Ares.Structs.Game.World;

/// <summary>A box a map places to tell indoors from outdoors, in world space.</summary>
/// <param name="Cell">Package of the level that places it: the map package or a generated cell package.</param>
/// <param name="Actor">Name of its actor in that level.</param>
/// <param name="Kind">What being inside it means.</param>
/// <param name="Center">World location of the box centre, in centimetres.</param>
/// <param name="Rotation">World rotation of the box, in degrees.</param>
/// <param name="HalfExtent">Half the box size along each of its axes, in centimetres.</param>
public sealed record IndoorVolumePlacement(string Cell, string Actor, IndoorVolumeKind Kind, Vector3D Center, Rotator Rotation, Vector3D HalfExtent)
{
    /// <summary>Data layer that streams the box, or <see langword="null"/> (left out of the table) when it is always present.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? DataLayer { get; init; }
}

/// <summary>What being inside an indoor volume means.</summary>
public enum IndoorVolumeKind : byte
{
    /// <summary>Indoors, unless an override box says otherwise.</summary>
    Indoor = 0,

    /// <summary>Outdoors for the cold, whatever other boxes are there: an override box of a cold area.</summary>
    ColdOverride = 1,

    /// <summary>Indoors for the cold, whatever other boxes are there: an override box of a warm area.</summary>
    WarmOverride = 2,
}

/// <summary>The box components that tell indoors from outdoors, both script subclasses of the engine's box component.</summary>
public static class IndoorVolumeClasses
{
    /// <summary>Script path of the component that marks an indoor space (<c>USpatialDefinitionComponent</c>).</summary>
    public const string Indoor = "/Script/Angelscript.SpatialDefinitionComponent";

    /// <summary>Script path of the component that overrides the indoor spaces for the cold (<c>UColdsnapOverride</c>).</summary>
    public const string Override = "/Script/Angelscript.ColdsnapOverride";

    /// <summary>Number of members <see cref="Override"/> has before those of the box component: <see cref="ColdArea"/>.</summary>
    public const int OverrideMembers = 1;

    /// <summary><c>bColdArea</c> of <see cref="Override"/>, true by default: whether the box counts as outdoors.</summary>
    public const int ColdArea = 0;

    /// <summary>The class default's <c>BoxExtent</c> on every axis, of both classes: the boxes are sized by their scale.</summary>
    public const double DefaultBoxExtent = 0.5;
}
