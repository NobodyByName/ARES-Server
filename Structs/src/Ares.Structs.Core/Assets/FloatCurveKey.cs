namespace Ares.Structs.Core.Assets;

/// <summary>A key of a float curve (<c>FRichCurveKey</c>) without weighted tangents.</summary>
/// <param name="Time">Where the key sits on the curve's axis.</param>
/// <param name="Value">The curve's value at <paramref name="Time"/>.</param>
/// <param name="Interpolation">How the curve runs from this key to the next.</param>
/// <param name="ArriveTangent">Slope arriving at the key (cubic interpolation).</param>
/// <param name="LeaveTangent">Slope leaving the key (cubic interpolation).</param>
public sealed record FloatCurveKey(float Time, float Value, CurveInterpolation Interpolation, float ArriveTangent, float LeaveTangent);

/// <summary>How a float curve runs from a key to the next (<c>ERichCurveInterpMode</c>).</summary>
public enum CurveInterpolation
{
    /// <summary>A straight line to the next key.</summary>
    Linear = 0,

    /// <summary>The key's value until the next key.</summary>
    Constant = 1,

    /// <summary>A cubic Bézier through both keys' tangents.</summary>
    Cubic = 2,

    /// <summary>No interpolation: the key's value, as <see cref="Constant"/>.</summary>
    None = 3,
}
