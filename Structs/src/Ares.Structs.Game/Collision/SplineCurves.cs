using Ares.Structs.Core.Assets;

namespace Ares.Structs.Game.Collision;

/// <summary>
/// The curves of a spline component (<c>FSplineCurves</c>): each a curve struct (<see cref="InterpCurveMembers"/>) of the
/// points' positions, rotations and scales, and a table from the distance along the spline to the curve parameter.
/// </summary>
public static class SplineCurvesMembers
{
    /// <summary><c>Position</c>: a vector curve, the points in the component's space.</summary>
    public const string Position = "Position";

    /// <summary><c>ReparamTable</c>: a float curve whose points' parameter is the distance along the spline.</summary>
    public const string ReparamTable = "ReparamTable";

    /// <summary>The struct.</summary>
    public static StructSchema Schema { get; } = new("SplineCurves",
    [
        new PropertyField(Position, PropertyType.StructOf(InterpCurveMembers.VectorCurve)),
        new PropertyField("Rotation", PropertyType.StructOf(InterpCurveMembers.QuatCurve)),
        new PropertyField("Scale", PropertyType.StructOf(InterpCurveMembers.VectorCurve)),
        new PropertyField(ReparamTable, PropertyType.StructOf(InterpCurveMembers.FloatCurve)),
        new PropertyField("Metadata", PropertyType.Object),
        new PropertyField("Version", PropertyType.UInt32),
    ]);
}

/// <summary>An interpolation curve (<c>FInterpCurve</c>) and its points (<c>FInterpCurvePoint</c>).</summary>
public static class InterpCurveMembers
{
    /// <summary><c>Points</c>: the curve's points.</summary>
    public const string Points = "Points";

    /// <summary><c>InVal</c> of a point: float, the curve parameter.</summary>
    public const string InVal = "InVal";

    /// <summary><c>OutVal</c> of a point: its value.</summary>
    public const string OutVal = "OutVal";

    /// <summary><c>InterpMode</c> of a point: one byte, how the curve goes on to the next point (<see cref="LinearMode"/> for a straight segment).</summary>
    public const string InterpMode = "InterpMode";

    /// <summary>The <see cref="InterpMode"/> of a straight segment (<c>CIM_Linear</c>).</summary>
    public const byte LinearMode = 0;

    /// <summary><c>FInterpCurveVector</c>.</summary>
    public static StructSchema VectorCurve { get; } = Curve("InterpCurveVector", PropertyType.StructOf(EngineStructs.Vector));

    /// <summary><c>FInterpCurveQuat</c>.</summary>
    public static StructSchema QuatCurve { get; } = Curve("InterpCurveQuat", PropertyType.StructOf(EngineStructs.Quat));

    /// <summary><c>FInterpCurveFloat</c>.</summary>
    public static StructSchema FloatCurve { get; } = Curve("InterpCurveFloat", PropertyType.Float);

    private static StructSchema Curve(string name, PropertyType value) => new(name,
    [
        new PropertyField(Points, PropertyType.ArrayOf(PropertyType.StructOf(new StructSchema($"{name}Point",
        [
            new PropertyField(InVal, PropertyType.Float),
            new PropertyField(OutVal, value),
            new PropertyField("ArriveTangent", value),
            new PropertyField("LeaveTangent", value),
            new PropertyField(InterpMode, PropertyType.ByteEnum),
        ])))),
        new PropertyField("bIsLooped", PropertyType.Bool),
        new PropertyField("LoopKeyOffset", PropertyType.Float),
    ]);
}
